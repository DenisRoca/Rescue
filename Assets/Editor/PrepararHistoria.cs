using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class PrepararHistoria
{
    private const string Carpeta = "Assets/Historia";
    private static Material blau, corall, pell, groc, fosc, blanc, violeta, verd, aigua, terra;
    [MenuItem("Rescue/Preparar/Integrar historia i acabat")]
    public static void Executar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!AssetDatabase.IsValidFolder(Carpeta)) AssetDatabase.CreateFolder("Assets", "Historia");
        if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
        blau = Mat("AmicBlau", new Color(0.1f, 0.65f, 1)); corall = Mat("Protagonista", new Color(1, 0.3f, 0.14f));
        pell = Mat("Pell", new Color(1, 0.73f, 0.42f)); groc = Mat("Bufanda", new Color(1, 0.9f, 0.15f));
        fosc = Mat("Fosc", new Color(0.035f, 0.07f, 0.12f)); blanc = Mat("Blanc", new Color(0.95f, 1, 1));
        violeta = Mat("Tentacle", new Color(0.65f, 0.18f, 0.54f)); verd = Mat("Drac", new Color(0.18f, 0.75f, 0.5f));
        aigua = Mat("Aigua", new Color(0.06f, 0.32f, 0.6f)); terra = Mat("Planeta", new Color(0.26f, 0.1f, 0.35f));
        CrearAla();
        var drac = CrearDrac(null); PrefabUtility.SaveAsPrefabAsset(drac.gameObject, Carpeta + "/Drac.prefab"); Object.DestroyImmediate(drac.gameObject);
        var amic = Persona("Amic", null, blau, true); PrefabUtility.SaveAsPrefabAsset(amic.gameObject, Carpeta + "/Amic.prefab"); Object.DestroyImmediate(amic.gameObject);
        var tentacle = CrearTentacle(null); PrefabUtility.SaveAsPrefabAsset(tentacle.gameObject, Carpeta + "/Tentacle.prefab"); Object.DestroyImmediate(tentacle.gameObject);
        CrearPla();
        foreach (string nom in new[] { "Riu", "Cel", "Espai", "PlanetaBoss" }) IntegrarEscena(nom);
        var menu = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        foreach (Button b in Object.FindObjectsByType<Button>(FindObjectsInactive.Include))
            if (b.GetComponent<BotoResposta>() == null) b.gameObject.AddComponent<BotoResposta>();
        var control = Object.FindAnyObjectByType<MenuPrincipal>();
        var ajuda = control.ajuda.transform.Find("Text").GetComponent<TMP_Text>();
        if (!ajuda.text.Contains("cinemàtiques")) ajuda.text += "\nEspai / Esc: ometre cinemàtiques. 0–3 entren directament al joc.";
        ajuda.fontSize = 20;
        EditorSceneManager.SaveScene(menu); AssetDatabase.SaveAssets();
        Debug.Log("Rescue: quatre plans narratius, rastre, personatges i resposta audiovisual integrats.");
    }
    private static void CrearPla()
    {
        var root = new GameObject("HistoriaRescue"); var pla = root.AddComponent<PlaHistoria>();
        pla.amic = Persona("Amic", root.transform, blau, true);
        pla.protagonista = Persona("Protagonista", root.transform, corall, false);
        pla.drac = CrearDrac(root.transform); pla.mandibula = pla.drac.Find("Mandibula");
        pla.ales = new[] { pla.drac.Find("AlaEsquerra"), pla.drac.Find("AlaDreta") };
        pla.tentacle = CrearTentacle(root.transform);
        pla.articulacions = pla.tentacle.GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("Articulacio")).ToArray();
        pla.ovni = OVNI(root.transform); pla.ovni.localScale = Vector3.one * 0.4f;
        pla.submarí = Vehicle("Submari", "Assets/Models/sub.obj", root.transform);
        pla.avio = Vehicle("Avio", "Assets/Models/pla.obj", root.transform);
        pla.nau = Vehicle("Nau", "Assets/Models/spa.obj", root.transform);
        pla.canviVehicle = Forma("CanviVehicle", PrimitiveType.Sphere, root.transform, Mat("Canvi", new Color(0.25f, 0.9f, 1, 0.3f), true), Vector3.zero, Vector3.one).transform;
        pla.canviVehicle.gameObject.SetActive(false);
        pla.capsula = Forma("CapsulaSegura", PrimitiveType.Cylinder, root.transform, blanc, Vector3.zero, new Vector3(3.1f, 0.3f, 2.4f)).transform;
        Forma("Vora", PrimitiveType.Cylinder, pla.capsula, blau, new Vector3(0, -0.5f, 0), new Vector3(1.05f, 0.3f, 1.05f));
        pla.aigua = Forma("Aigua", PrimitiveType.Cube, root.transform, aigua, new Vector3(0, -0.8f, 2), new Vector3(70, 0.2f, 30)).transform;
        for (int i = 0; i < 7; ++i)
        {
            Forma("Illa" + i, PrimitiveType.Sphere, pla.aigua, verd, new Vector3((i - 3) * 0.16f, 1.2f, 0.43f), new Vector3(0.11f, 6, 0.25f));
            Forma("Nuvol" + i, PrimitiveType.Sphere, root.transform, blanc, new Vector3(-19 + i * 6, 8.5f + i % 2, 18), new Vector3(4.5f, 0.8f, 1.8f));
        }
        for (int i = 0; i < 16; ++i)
            Forma("Escuma" + i, PrimitiveType.Cube, pla.aigua, blanc, new Vector3((i * 13 % 47 - 23) / 70f, 0.7f, (i * 7 % 17 - 8) / 30f), new Vector3(0.035f, 0.04f, 0.006f));
        pla.terra = Forma("Planeta", PrimitiveType.Sphere, root.transform, terra, new Vector3(0, -2.6f, 3), new Vector3(42, 4, 22)).transform;
        for (int i = 0; i < 9; ++i)
            Forma("Cristall" + i, PrimitiveType.Capsule, pla.terra, violeta, new Vector3((i - 4) * 0.065f, 0.4f, 0.25f), new Vector3(0.02f, 0.5f + (i % 3) * 0.15f, 0.03f));
        pla.moll = Nou("Moll", root.transform);
        Forma("Passera", PrimitiveType.Cube, pla.moll, Mat("Fusta", new Color(0.46f, 0.26f, 0.13f)), new Vector3(-3.7f, -0.2f, 0), new Vector3(7, 0.3f, 2));
        Transform original = Model("MollOriginal", "Assets/Models/Terrain/Riu/moll.obj", pla.moll, AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/SubColor.mat"));
        Normalitzar(original, 11); original.localPosition += new Vector3(-4, 0.8f, 5);
        for (int i = 0; i < 4; ++i) Forma("Pilar" + i, PrimitiveType.Cylinder, pla.moll, fosc, new Vector3(-6 + i * 1.8f, -1.1f, 0.5f), new Vector3(0.18f, 1, 0.18f));
        var c = new GameObject("CameraPla"); c.transform.SetParent(root.transform, false);
        pla.cameraPla = c.AddComponent<Camera>(); pla.cameraPla.clearFlags = CameraClearFlags.SolidColor;
        pla.cameraPla.fieldOfView = 48; pla.cameraPla.nearClipPlane = 0.1f; pla.cameraPla.farClipPlane = 120;
        pla.cameraPla.cullingMask = 1 << 31;
        pla.raig = Nou("RaigAbduccio", root.transform).gameObject.AddComponent<LineRenderer>();
        pla.raig.sharedMaterial = Mat("Raig", new Color(0.18f, 0.9f, 1, 0.22f), true);
        pla.raig.positionCount = 2; pla.raig.startWidth = 0.5f; pla.raig.endWidth = 5; pla.raig.enabled = false;
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 31;
        PrefabUtility.SaveAsPrefabAsset(root, "Assets/Resources/HistoriaRescue.prefab"); Object.DestroyImmediate(root);
    }
    private static void IntegrarEscena(string nom)
    {
        var escena = EditorSceneManager.OpenScene("Assets/Scenes/" + nom + ".unity", OpenSceneMode.Single);
        Transform antic = escena.GetRootGameObjects().Select(g => g.transform).FirstOrDefault(t => t.name == "RastreHistoria");
        if (antic != null) Object.DestroyImmediate(antic.gameObject);
        if (nom != "PlanetaBoss")
        {
            var root = new GameObject("RastreHistoria"); var rastre = root.AddComponent<RastreHistoria>();
            rastre.entorn = nom == "Riu" ? EntornNivell.Riu : nom == "Cel" ? EntornNivell.Cel : EntornNivell.Espai;
            if (nom == "Riu") { rastre.figura = CrearTentacle(root.transform); rastre.figura.localScale = Vector3.one * 1.4f; }
            else if (nom == "Cel")
            {
                rastre.figura = CrearDrac(root.transform); rastre.figura.localScale = Vector3.one * 2;
                rastre.ales = new[] { rastre.figura.Find("AlaEsquerra"), rastre.figura.Find("AlaDreta") };
                Transform amic = Persona("Amic", rastre.figura, blau, true); amic.localPosition = new Vector3(-2, 0, -0.65f); amic.localScale = Vector3.one * 0.3f;
            }
            else { rastre.figura = OVNI(root.transform); rastre.figura.localScale = Vector3.one * 1.2f; }
            root.transform.position = new Vector3(1000, 1000, 1000);
        }
        else
        {
            BossFinal boss = Object.FindAnyObjectByType<BossFinal>();
            Transform anticDrac = boss.visual.Find("DracCaptiu"); if (anticDrac != null) Object.DestroyImmediate(anticDrac.gameObject);
            Transform drac = CrearDrac(boss.visual); drac.name = "DracCaptiu"; drac.localPosition = new Vector3(0, 3.8f, -1.7f); drac.localScale = Vector3.one * 0.7f;
            // Es conserva l'amic real del boss per a la reunió; durant el combat es veu dins el drac.
            Transform presoner = Persona("AmicDinsDrac", drac, blau, true); presoner.localPosition = new Vector3(-2, 0, -0.65f); presoner.localScale = Vector3.one * 0.3f;
            boss.capsula.gameObject.SetActive(false); boss.amic.gameObject.SetActive(false);
            if (boss.amic.Find("Bufanda") == null)
            {
                Forma("Bufanda", PrimitiveType.Cylinder, boss.amic, groc, new Vector3(0, 0.37f, 0), new Vector3(0.5f, 0.07f, 0.45f));
                Forma("CuaBufanda", PrimitiveType.Cube, boss.amic, groc, new Vector3(0.25f, 0.2f, -0.25f), new Vector3(0.15f, 0.4f, 0.1f));
            }
        }
        // La mateixa pista heretada, una font per escena; s'abaixa per donar espai als efectes.
        foreach (AudioSource font in Object.FindObjectsByType<AudioSource>()) if (font.clip != null) font.volume = 0.18f;
        EditorSceneManager.SaveScene(escena);
    }
    private static Transform Persona(string nom, Transform pare, Material roba, bool bufanda)
    {
        Transform obj = Nou(nom, pare);
        Forma("Cos", PrimitiveType.Capsule, obj, roba, Vector3.zero, new Vector3(0.65f, 0.58f, 0.5f));
        Forma("Cap", PrimitiveType.Sphere, obj, pell, new Vector3(0, 0.8f, 0), Vector3.one * 0.57f);
        for (int i = -1; i <= 1; i += 2)
        {
            Forma("Ull" + i, PrimitiveType.Sphere, obj, fosc, new Vector3(i * 0.13f, 0.86f, -0.25f), Vector3.one * 0.08f);
            Forma("Brac" + i, PrimitiveType.Capsule, obj, roba, new Vector3(i * 0.47f, 0.04f, 0), new Vector3(0.2f, 0.42f, 0.22f));
            Forma("Peu" + i, PrimitiveType.Cube, obj, fosc, new Vector3(i * 0.2f, -0.55f, -0.08f), new Vector3(0.23f, 0.2f, 0.4f));
        }
        if (bufanda)
        {
            Forma("Bufanda", PrimitiveType.Cylinder, obj, groc, new Vector3(0, 0.51f, 0), new Vector3(0.6f, 0.08f, 0.5f));
            Forma("CuaBufanda", PrimitiveType.Cube, obj, groc, new Vector3(0.35f, 0.28f, -0.3f), new Vector3(0.19f, 0.6f, 0.1f));
        }
        return obj;
    }
    private static Transform CrearDrac(Transform pare)
    {
        Transform obj = Nou("Drac", pare);
        Forma("Cos", PrimitiveType.Sphere, obj, verd, Vector3.zero, new Vector3(3.2f, 1.7f, 1.4f));
        Forma("Cap", PrimitiveType.Sphere, obj, verd, new Vector3(-1.6f, 0.5f, 0), new Vector3(1.5f, 1.6f, 1.4f));
        Forma("Boca", PrimitiveType.Cube, obj, fosc, new Vector3(-2, 0, -0.15f), new Vector3(1.2f, 0.55f, 1.1f));
        Forma("Musell", PrimitiveType.Capsule, obj, verd, new Vector3(-2.2f, 0.45f, 0), new Vector3(1.5f, 0.33f, 1.25f));
        Transform jaw = Nou("Mandibula", obj); jaw.localPosition = new Vector3(-1.5f, -0.1f, 0);
        Forma("Barbeta", PrimitiveType.Cube, jaw, verd, new Vector3(-0.7f, -0.1f, 0), new Vector3(1.6f, 0.25f, 1.2f));
        for (int i = -1; i <= 1; i += 2)
        {
            Forma("UllBlanc" + i, PrimitiveType.Sphere, obj, blanc, new Vector3(-1.8f, 0.8f, i * 0.62f), Vector3.one * 0.55f);
            Forma("Pupila" + i, PrimitiveType.Sphere, obj, fosc, new Vector3(-1.96f, 0.82f, i * 0.84f), Vector3.one * 0.23f);
            Forma("Banya" + i, PrimitiveType.Capsule, obj, groc, new Vector3(-1, 1.3f, i * 0.4f), new Vector3(0.18f, 0.45f, 0.18f));
            Transform ala = Nou(i < 0 ? "AlaEsquerra" : "AlaDreta", obj); ala.localPosition = new Vector3(i * 0.5f, 0.5f, 0.5f);
            var membrana = Nou("Membrana", ala); membrana.gameObject.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(Carpeta + "/Ala.asset");
            membrana.gameObject.AddComponent<MeshRenderer>().sharedMaterial = violeta; membrana.localScale = new Vector3(i, 1, 1);
        }
        Forma("Cua", PrimitiveType.Capsule, obj, verd, new Vector3(2, 0.1f, 0), new Vector3(2.7f, 0.3f, 0.4f)).transform.localRotation = Quaternion.Euler(0, 0, 65);
        return obj;
    }
    private static void CrearAla()
    {
        string path = Carpeta + "/Ala.asset"; Mesh malla = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (malla == null) { malla = new Mesh { name = "AlaDrac" }; AssetDatabase.CreateAsset(malla, path); }
        malla.Clear(); malla.vertices = new[] { Vector3.zero, new Vector3(0.7f, 2.8f, 0), new Vector3(2.6f, 1.9f, 0), new Vector3(1.8f, 0.5f, 0), new Vector3(0.8f, 0.7f, 0) };
        malla.triangles = new[] { 0, 1, 4, 1, 2, 4, 2, 3, 4, 4, 1, 0, 4, 2, 1, 4, 3, 2 };
        malla.RecalculateNormals(); malla.RecalculateBounds(); EditorUtility.SetDirty(malla);
    }
    private static Transform CrearTentacle(Transform pare)
    {
        Transform obj = Nou("Tentacle", pare), ultim = obj;
        for (int i = 0; i < 7; ++i)
        {
            Transform art = Nou("Articulacio" + i, ultim); art.localPosition = i == 0 ? Vector3.zero : new Vector3(-0.12f, 0.7f, 0);
            float ample = Mathf.Lerp(0.85f, 0.25f, i / 6f);
            Forma("Segment", PrimitiveType.Capsule, art, violeta, new Vector3(0, 0.33f, 0), new Vector3(ample, 0.55f, ample));
            Forma("Ventosa", PrimitiveType.Sphere, art, pell, new Vector3(0, 0.4f, -ample * 0.45f), Vector3.one * ample * 0.4f);
            ultim = art;
        }
        return obj;
    }
    private static Transform OVNI(Transform pare)
    {
        Transform obj = Nou("OVNI", pare);
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Boss/OVNI.prefab");
        foreach (string nom in new[] { "VisualOVNI/Cuirassa", "Nucli" })
        {
            var copia = Object.Instantiate(prefab.transform.Find(nom).gameObject, obj).transform;
            foreach (Collider col in copia.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(col);
            foreach (MonoBehaviour script in copia.GetComponentsInChildren<MonoBehaviour>()) Object.DestroyImmediate(script);
        }
        return obj;
    }
    private static Transform Vehicle(string nom, string path, Transform pare)
    {
        Transform obj = Nou(nom, pare);
        Transform malla = Model(nom, path, obj, AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/SubColor.mat"));
        Normalitzar(malla, 4.5f); obj.localRotation = Quaternion.Euler(0, 55, 0); return obj;
    }
    private static Transform Model(string nom, string path, Transform pare, Material mat)
    {
        var obj = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path), pare); obj.name = nom;
        foreach (Renderer r in obj.GetComponentsInChildren<Renderer>()) r.sharedMaterials = Enumerable.Repeat(mat, r.sharedMaterials.Length).ToArray();
        return obj.transform;
    }
    private static void Normalitzar(Transform obj, float mida)
    {
        Renderer[] rends = obj.GetComponentsInChildren<Renderer>(); Bounds bounds = rends[0].bounds;
        foreach (Renderer r in rends) bounds.Encapsulate(r.bounds);
        obj.localScale = Vector3.one * (mida / Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z));
        obj.localPosition = -bounds.center * obj.localScale.x;
    }
    private static Transform Nou(string nom, Transform pare) { var obj = new GameObject(nom); obj.transform.SetParent(pare, false); return obj.transform; }
    private static GameObject Forma(string nom, PrimitiveType tipus, Transform pare, Material mat, Vector3 pos, Vector3 escala)
    {
        var obj = GameObject.CreatePrimitive(tipus); obj.name = nom; Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.transform.SetParent(pare, false); obj.transform.localPosition = pos; obj.transform.localScale = escala;
        obj.GetComponent<Renderer>().sharedMaterial = mat; obj.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; return obj;
    }
    private static Material Mat(string nom, Color color, bool transparent = false)
    {
        string path = Carpeta + "/" + nom + ".mat"; Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(mat, path); }
        mat.SetColor("_BaseColor", color);
        if (transparent)
        {
            mat.SetFloat("_Surface", 1); mat.SetFloat("_ZWrite", 0); mat.SetFloat("_Cull", 0);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); mat.SetOverrideTag("RenderType", "Transparent"); mat.renderQueue = 3000;
        }
        EditorUtility.SetDirty(mat); return mat;
    }
}
