using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;
using UnityEngine.UI;

public static class PrepararCombat
{
    private const string Carpeta = "Assets/Combat";
    private const string Practica = "Assets/Scenes/PracticaCombat.unity";
    [MenuItem("Rescue/Preparar/Integrar combat i practica")]
    public static void Executar()
    {
        PreparacioSegura.Comprovar("PrepararCombat");
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException("Atura Play Mode.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!AssetDatabase.IsValidFolder(Carpeta)) AssetDatabase.CreateFolder("Assets", "Combat");
        Material laser = Material("Laser", new Color(0.1f, 0.9f, 1f));
        Material bomba = Material("Bomba", new Color(1f, 0.45f, 0.08f));
        Material metall = Material("Metall", new Color(0.13f, 0.23f, 0.3f));
        Material blanc = Material("Nucli", new Color(0.85f, 1f, 1f));
        Material efecte = Material("Ona", new Color(0.2f, 0.9f, 1f, 0.3f), true);
        ProjectilCombat laserPrefab = Projectil("Laser", laser, false);
        ProjectilCombat bombaPrefab = Projectil("Bomba", bomba, true);
        GameObject ona = Malla("Ona", PrimitiveType.Sphere, null, efecte, Vector3.zero, Vector3.one);
        ona.AddComponent<EfecteCombat>();
        EfecteCombat efectePrefab = Desar(ona, "Ona").GetComponent<EfecteCombat>();
        GameObject diana = new GameObject("Diana");
        SalutCombat salut = diana.AddComponent<SalutCombat>(); salut.vidaMaxima = 60;
        GameObject disc = Malla("Disc", PrimitiveType.Cylinder, diana.transform, bomba, Vector3.zero, new Vector3(1.4f, 0.06f, 1.4f));
        disc.transform.localRotation = Quaternion.Euler(90, 0, 0);
        Malla("Nucli", PrimitiveType.Sphere, diana.transform, blanc, new Vector3(0, 0, -0.15f), Vector3.one * 0.42f);
        BoxCollider hitbox = diana.AddComponent<BoxCollider>(); hitbox.size = new Vector3(1.4f, 1.4f, 0.16f); hitbox.isTrigger = true;
        for (int i = 0; i < 2; ++i)
        {
            GameObject lateral = new GameObject("HitboxLateral" + i); lateral.transform.SetParent(diana.transform, false);
            lateral.transform.localPosition = new Vector3(i == 0 ? -0.4f : 0.4f, 0, 0);
            lateral.AddComponent<SphereCollider>().radius = 0.3f;
            lateral.GetComponent<Collider>().isTrigger = true;
        }
        GameObject text = new GameObject("Vida", typeof(TextMeshPro)); text.transform.SetParent(diana.transform, false);
        text.transform.localPosition = new Vector3(0, -1.05f, 0);
        TextMeshPro etiqueta = text.GetComponent<TextMeshPro>();
        etiqueta.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        etiqueta.text = "60 / 60"; etiqueta.fontSize = 3; etiqueta.alignment = TextAlignmentOptions.Center;
        etiqueta.rectTransform.sizeDelta = new Vector2(3, 0.6f); etiqueta.color = Color.cyan;
        SalutCombat dianaPrefab = Desar(diana, "Diana").GetComponent<SalutCombat>();

        Scene riu = EditorSceneManager.OpenScene("Assets/Scenes/Riu.unity", OpenSceneMode.Single);
        IntegrarEscena(laserPrefab, bombaPrefab, efectePrefab, metall, laser);
        EditorSceneManager.SaveScene(riu);
        if (!File.Exists(Practica)) EditorSceneManager.SaveScene(riu, Practica, true);
        Scene practica = EditorSceneManager.OpenScene(Practica, OpenSceneMode.Single);
        IntegrarEscena(laserPrefab, bombaPrefab, efectePrefab, metall, laser);
        CreaRiu generador = Object.FindAnyObjectByType<CreaRiu>();
        generador.riu = new[] { new Vector3(0, 8, -1) }; generador.segmentsInicials = 8;
        Object.FindAnyObjectByType<SplineAnimate>().enabled = false;
        PracticaCombat camp = Object.FindAnyObjectByType<PracticaCombat>();
        if (camp == null) camp = new GameObject("PracticaCombat").AddComponent<PracticaCombat>();
        camp.dianaPrefab = dianaPrefab;
        EditorSceneManager.SaveScene(practica);

        Scene menu = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        CarregaEscena carregador = Object.FindAnyObjectByType<CarregaEscena>();
        Button jugar = Object.FindObjectsByType<Button>().First(b => b.name != "PracticaCombat");
        RectTransform jugarRect = jugar.GetComponent<RectTransform>();
        jugarRect.anchorMin = jugarRect.anchorMax = new Vector2(0.5f, 0.5f);
        jugarRect.anchoredPosition = new Vector2(0, -75); jugarRect.sizeDelta = new Vector2(285, 58);
        Transform existent = jugar.transform.parent.Find("PracticaCombat");
        Button boto = existent != null ? existent.GetComponent<Button>() : Object.Instantiate(jugar, jugar.transform.parent);
        boto.name = "PracticaCombat";
        boto.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -148);
        boto.GetComponentInChildren<TMP_Text>().text = "PRÀCTICA DE COMBAT";
        for (int i = boto.onClick.GetPersistentEventCount() - 1; i >= 0; --i) UnityEventTools.RemovePersistentListener(boto.onClick, i);
        UnityEventTools.AddStringPersistentListener(boto.onClick, carregador.CarregarEscena, "PracticaCombat");
        EditorUtility.SetDirty(boto);
        EditorSceneManager.SaveScene(menu);
        var escenes = EditorBuildSettings.scenes.ToList();
        if (!escenes.Any(e => e.path == Practica)) escenes.Add(new EditorBuildSettingsScene(Practica, true));
        EditorBuildSettings.scenes = escenes.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("Rescue: combat integrat a Riu i PracticaCombat; prefabs creats i pràctica accessible al menú.");
    }
    private static void IntegrarEscena(ProjectilCombat laser, ProjectilCombat bomba, EfecteCombat efecte, Material metall, Material llum)
    {
        Jugador jugador = Object.FindAnyObjectByType<Jugador>();
        ObjectesCombat espai = Object.FindAnyObjectByType<ObjectesCombat>();
        if (espai == null) espai = new GameObject("ObjectesCombat").AddComponent<ObjectesCombat>();
        espai.laserPrefab = laser; espai.bombaPrefab = bomba; espai.efectePrefab = efecte;
        CombatJugador combat = jugador.GetComponent<CombatJugador>();
        if (combat == null) combat = jugador.gameObject.AddComponent<CombatJugador>();
        combat.objectes = espai; combat.cameraApuntat = Camera.main;
        combat.cameraApuntat.transform.localPosition = new Vector3(0, 0.9f, -7.2f);
        Transform visual = jugador.Visual;
        if (visual.name != "VisualNau")
        {
            Transform marc = new GameObject("VisualNau").transform; marc.SetParent(jugador.transform, false);
            // Conserva l'offset de la malla, però gira al voltant del centre de la hitbox.
            visual.SetParent(marc, false);
            var serialitzat = new SerializedObject(jugador);
            serialitzat.FindProperty("visual").objectReferenceValue = marc; serialitzat.ApplyModifiedPropertiesWithoutUndo();
            visual = marc;
        }
        Transform armes = visual.Find("Armes");
        if (armes == null) armes = jugador.transform.Find("Armes");
        if (armes == null) armes = new GameObject("Armes").transform;
        armes.SetParent(visual, false); armes.localPosition = Vector3.zero; armes.localRotation = Quaternion.identity;
        combat.armes = armes;
        for (int i = 0; i < 2; ++i)
        {
            string nom = i == 0 ? "SortidaEsquerra" : "SortidaDreta";
            Transform sortida = armes.Find(nom);
            if (sortida == null)
            {
                float x = i == 0 ? -0.34f : 0.34f;
                GameObject cano = Malla("Cano" + i, PrimitiveType.Cylinder, armes, metall, new Vector3(x, 0, 0.6f), new Vector3(0.1f, 0.23f, 0.1f));
                cano.transform.localRotation = Quaternion.Euler(90, 0, 0);
                Malla("Llum" + i, PrimitiveType.Sphere, armes, llum, new Vector3(x, 0, 0.84f), Vector3.one * 0.09f);
                sortida = new GameObject(nom).transform; sortida.SetParent(armes, false); sortida.localPosition = new Vector3(x, 0, 0.93f);
            }
            if (i == 0) combat.sortidaEsquerra = sortida; else combat.sortidaDreta = sortida;
        }
        if (jugador.textEscut != null) jugador.textEscut.SetActive(false);
        EditorUtility.SetDirty(combat); EditorUtility.SetDirty(espai);
    }
    private static Material Material(string nom, Color color, bool transparent = false)
    {
        string path = Carpeta + "/" + nom + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(mat, path); }
        mat.SetColor("_BaseColor", color);
        if (transparent)
        {
            mat.SetFloat("_Surface", 1); mat.SetFloat("_ZWrite", 0); mat.SetFloat("_Cull", 0);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); mat.SetOverrideTag("RenderType", "Transparent"); mat.renderQueue = 3000;
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }
    private static GameObject Malla(string nom, PrimitiveType tipus, Transform pare, Material mat, Vector3 pos, Vector3 escala)
    {
        GameObject obj = GameObject.CreatePrimitive(tipus); obj.name = nom;
        Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.transform.SetParent(pare, false); obj.transform.localPosition = pos; obj.transform.localScale = escala;
        obj.GetComponent<Renderer>().sharedMaterial = mat;
        obj.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        return obj;
    }
    private static GameObject Desar(GameObject obj, string nom)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(obj, Carpeta + "/" + nom + ".prefab");
        Object.DestroyImmediate(obj); return prefab;
    }
    private static ProjectilCombat Projectil(string nom, Material mat, bool bomba)
    {
        GameObject obj = new GameObject(nom);
        ProjectilCombat projectil = obj.AddComponent<ProjectilCombat>(); projectil.radi = bomba ? 0.15f : 0.06f;
        GameObject malla = Malla("Cos", bomba ? PrimitiveType.Sphere : PrimitiveType.Cylinder, obj.transform, mat,
            Vector3.zero, bomba ? Vector3.one * 0.3f : new Vector3(0.045f, 0.4f, 0.045f));
        if (!bomba) malla.transform.localRotation = Quaternion.Euler(90, 0, 0);
        TrailRenderer estela = obj.AddComponent<TrailRenderer>(); estela.sharedMaterial = mat;
        estela.time = bomba ? 0.15f : 0.06f; estela.startWidth = bomba ? 0.15f : 0.06f; estela.endWidth = 0;
        estela.minVertexDistance = 0.1f;
        return Desar(obj, nom).GetComponent<ProjectilCombat>();
    }
}
