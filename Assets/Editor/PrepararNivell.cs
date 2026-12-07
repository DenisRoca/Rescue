using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;
using Object = UnityEngine.Object;

public static class PrepararNivell
{
    private const string Carpeta = "Assets/Nivell";
    [MenuItem("Rescue/Preparar/Integrar nivell complet i checkpoints")]
    public static void Executar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!AssetDatabase.IsValidFolder(Carpeta)) AssetDatabase.CreateFolder("Assets", "Nivell");
        Material roca = Material("RocaCel", new Color(0.48f, 0.32f, 0.24f));
        Material nuvol = Material("Nuvol", new Color(0.88f, 0.94f, 1f));
        Material metall = Material("Restes", new Color(0.25f, 0.32f, 0.45f));
        Material asteroide = Material("Asteroide", new Color(0.35f, 0.28f, 0.44f));
        Material alerta = Material("VoraPerill", new Color(1f, 0.65f, 0.12f));
        Material flama = Material("Propulsio", new Color(0.1f, 0.85f, 1f));
        Material violeta = Material("Planeta", new Color(0.42f, 0.12f, 0.48f));
        Material estel = Material("Estel", new Color(0.7f, 0.85f, 1f));
        GameObject[] modulsCel = new[] { Modul("CelRecte", 0, roca, nuvol, false), Modul("CelEsq", -3, roca, nuvol, false), Modul("CelDre", 3, roca, nuvol, false) };
        GameObject[] modulsEspai = new[] { Modul("EspaiRecte", 0, asteroide, metall, true), Modul("EspaiEsq", -3, asteroide, metall, true), Modul("EspaiDre", 3, asteroide, metall, true) };
        GameObject[] obstaclesCel = new[] { Obstacle("AgullaCel", roca, alerta, false), Obstacle("RocaVolBaixa", roca, alerta, true) };
        GameObject[] obstaclesEspai = new[] { Obstacle("PilarRestes", metall, alerta, false), Obstacle("BarreraRestes", asteroide, alerta, true) };
        Enemic[] enemicsCel = Variants("Cel", roca, false), enemicsEspai = Variants("Espai", asteroide, true);

        Scene riuEscena = EditorSceneManager.OpenScene("Assets/Scenes/Riu.unity", OpenSceneMode.Single);
        CreaRiu riu = Object.FindAnyObjectByType<CreaRiu>(); riu.duradaObjectiu = 85; riu.segmentsFinalsDecoratius = 12;
        ConfigurarTram(EntornNivell.Riu, PuntControl.Inici, "Cel", "RIU · SUBMARÍ", "SEGUEIX EL RASTRE DEL TEU AMIC");
        EditorSceneManager.SaveScene(riuEscena);
        CrearVol("Cel", EntornNivell.Cel, PuntControl.Cel, "Espai", "CEL · AVIÓ", "AVIÓ · PERSECUCIÓ AÈRIA",
            modulsCel, obstaclesCel, enemicsCel, 80, 85, flama, violeta, estel);
        CrearVol("Espai", EntornNivell.Espai, PuntControl.Espai, "PlanetaBoss", "ESPAI · NAU", "NAU ESPACIAL · SEGUEIX L'OVNI",
            modulsEspai, obstaclesEspai, enemicsEspai, 60, 65, flama, violeta, estel);
        CrearVol("PlanetaBoss", EntornNivell.Planeta, PuntControl.Espai, "", "PLANETA · ARRIBADA", "ARRIBADA AL PLANETA · COMBAT FINAL PENDENT",
            modulsEspai, obstaclesEspai, enemicsEspai, 12, 0, flama, violeta, estel);
        var scenes = EditorBuildSettings.scenes.ToList();
        foreach (string nom in new[] { "Cel", "Espai", "PlanetaBoss" })
        {
            string path = "Assets/Scenes/" + nom + ".unity";
            int index = scenes.FindIndex(s => s.path == path);
            if (index >= 0) scenes[index] = new EditorBuildSettingsScene(path, true);
            else scenes.Add(new EditorBuildSettingsScene(path, true));
        }
        EditorBuildSettings.scenes = scenes.ToArray();
        // Les instruccions dels accessos són visibles també abans de començar.
        Scene menu = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        var canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null) throw new InvalidOperationException("MainMenu no conté Canvas.");
        Transform ajuda = canvas.transform.Find("AccessosNivell");
        if (ajuda == null)
        {
            GameObject text = new GameObject("AccessosNivell", typeof(RectTransform), typeof(TextMeshProUGUI));
            text.transform.SetParent(canvas.transform, false); ajuda = text.transform;
        }
        TextMeshProUGUI tmp = ajuda.GetComponent<TextMeshProUGUI>(); tmp.font = Font(); tmp.fontSize = 20;
        tmp.text = "AVALUACIÓ: 0 inici · 1 cel · 2 espai · 3 boss"; tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center; tmp.raycastTarget = false;
        RectTransform rect = tmp.rectTransform; rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0);
        rect.anchoredPosition = new Vector2(0, 40); rect.sizeDelta = new Vector2(1000, 45);
        EditorSceneManager.SaveScene(menu); AssetDatabase.SaveAssets();
        if (AssetDatabase.LoadAssetAtPath<PlaHistoria>("Assets/Resources/HistoriaRescue.prefab") != null) PrepararHistoria.Executar();
        Debug.Log("Rescue: Riu, Cel, Espai i PlanetaBoss guardats i habilitats; models originals, checkpoints i accessos integrats.");
    }
    private static void ConfigurarTram(EntornNivell entorn, PuntControl cp, string seguent, string nom, string entrada)
    {
        TramNivell tram = Object.FindAnyObjectByType<TramNivell>();
        if (tram == null) tram = new GameObject("TramNivell").AddComponent<TramNivell>();
        tram.entorn = entorn; tram.checkpoint = cp; tram.escenaSeguent = seguent; tram.nom = nom; tram.missatgeEntrada = entrada;
    }
    private static void CrearVol(string nom, EntornNivell entorn, PuntControl cp, string seguent, string titol, string entrada,
        GameObject[] moduls, GameObject[] obstacles, Enemic[] enemics, int quantitat, float durada, Material propulsio, Material planeta, Material estel)
    {
        // Cada execució reconstrueix només les escenes pròpies a partir del riu integrat.
        Scene escena = EditorSceneManager.OpenScene("Assets/Scenes/Riu.unity", OpenSceneMode.Single);
        ConfigurarTram(entorn, cp, seguent, titol, entrada);
        CreaRiu riu = Object.FindAnyObjectByType<CreaRiu>();
        riu.riuPrefabs = moduls; riu.obstaclePrefabs = obstacles; riu.generarAigua = false; riu.offsetSub = Vector3.zero;
        riu.duradaObjectiu = durada; riu.segmentsInicials = 12;
        var dades = new List<Vector3>();
        for (int i = 0; i < quantitat; ++i)
        {
            int tipus = i % 20 < 12 ? 0 : i % 20 < 16 ? 1 : 2;
            int obstacle = entorn == EntornNivell.Planeta || i < 4 || i > quantitat - 5 || i % 7 != 4 ? -1 : (i / 7) % 2;
            dades.Add(new Vector3(tipus, 1, obstacle));
        }
        riu.riu = dades.ToArray();
        SplineAnimate rail = Object.FindAnyObjectByType<SplineAnimate>();
        rail.enabled = entorn != EntornNivell.Planeta;
        Jugador jugador = Object.FindAnyObjectByType<Jugador>();
        CombatJugador combat = jugador.GetComponent<CombatJugador>();
        Transform visual = combat.armes.parent;
        foreach (Transform fill in visual.Cast<Transform>().ToArray()) if (fill.name != "Armes") Object.DestroyImmediate(fill.gameObject);
        string modelPath = entorn == EntornNivell.Cel ? "Assets/Models/pla.obj" : "Assets/Models/spa.obj";
        GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(modelPath), visual);
        model.name = entorn == EntornNivell.Cel ? "Avio" : "NauEspacial";
        Material paleta = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/SubColor.mat");
        if (paleta == null) throw new InvalidOperationException("Falta la paleta original dels vehicles.");
        foreach (Renderer rend in model.GetComponentsInChildren<Renderer>())
            rend.sharedMaterials = Enumerable.Repeat(paleta, rend.sharedMaterials.Length).ToArray();
        CentrarModel(model, visual);
        GameObject motor = Malla("Propulsor", PrimitiveType.Sphere, visual, propulsio, new Vector3(0, -0.08f, -0.9f), new Vector3(0.2f, 0.2f, 0.55f));
        PropulsioVisual anim = motor.AddComponent<PropulsioVisual>(); anim.flama = motor.transform;
        // Càmera i canons comparteixen les mateixes coordenades que el submarí.
        Camera camera = combat.cameraApuntat; camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = entorn == EntornNivell.Cel ? new Color(0.27f, 0.62f, 0.85f) : new Color(0.012f, 0.008f, 0.045f);
        camera.farClipPlane = 700;
        Skybox sky = camera.GetComponent<Skybox>(); if (sky != null) sky.enabled = false;
        RenderSettings.skybox = null; RenderSettings.fog = entorn == EntornNivell.Cel;
        RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = camera.backgroundColor;
        RenderSettings.fogStartDistance = 100; RenderSettings.fogEndDistance = 330;
        RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.gray;
        Light llum = Object.FindObjectsByType<Light>().FirstOrDefault(l => l.type == LightType.Directional);
        if (llum == null) llum = new GameObject("LlumTram").AddComponent<Light>();
        llum.type = LightType.Directional; llum.intensity = 1.1f;
        llum.transform.rotation = Quaternion.Euler(45, -35, 0);
        SequenciaRiu seq = Object.FindAnyObjectByType<SequenciaRiu>();
        if (entorn == EntornNivell.Planeta) seq.onades = Array.Empty<SequenciaRiu.Onada>();
        else
        {
            int n = entorn == EntornNivell.Cel ? 9 : 7;
            var onades = new List<SequenciaRiu.Onada>();
            for (int i = 0; i < n; ++i)
                onades.Add(new SequenciaRiu.Onada { progres = 0.04f + i * (0.86f / (n - 1)), prefab = enemics[i % 3],
                    posicio = new Vector2(i % 2 == 0 ? -1.7f : 1.7f, i % 3 == 2 ? 0 : 0.2f),
                    missatge = i < 3 ? (i % 3 == 0 ? "TORRETA · ESQUIVA DESPRÉS DE L'AVÍS" : i % 3 == 1 ? "PATRULLER · RÀFEGA ENCREUADA" : "EMBESTIDOR · PREPARA EL ROLL") : "" });
            seq.onades = onades.ToArray();
        }
        seq.decoracions = Array.Empty<SequenciaRiu.Decoracio>();
        GameObject fons = new GameObject("FonsDistant"); fons.AddComponent<FonsTram>().rail = rail.transform;
        if (entorn != EntornNivell.Cel)
        {
            Malla("Planeta", PrimitiveType.Sphere, fons.transform, planeta, new Vector3(85, 42, 350), Vector3.one * 115);
            for (int i = 0; i < 70; ++i)
            {
                float x = Mathf.Sin(i * 2.4f) * 280, y = Mathf.Cos(i * 1.71f) * 180;
                Malla("Estel" + i, PrimitiveType.Quad, fons.transform, estel, new Vector3(x, y, 480), Vector3.one * (0.4f + i % 3 * 0.3f));
            }
        }
        else
            Malla("Sol", PrimitiveType.Sphere, fons.transform, Material("Sol", new Color(1f, 0.85f, 0.48f)), new Vector3(-120, 110, 430), Vector3.one * 65);
        if (entorn == EntornNivell.Planeta)
        {
            Malla("SuperficiePlaneta", PrimitiveType.Sphere, fons.transform, planeta, new Vector3(0, -130, 170), new Vector3(350, 240, 450));
            if (AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Boss/OVNI.prefab") != null) PrepararBoss.IntegrarArena();
            else Etiqueta(fons.transform, "ARRIBADA AL PLANETA\nL'OVNI ÉS AQUÍ · COMBAT FINAL PENDENT", new Vector3(0, 3, 24), 3);
            // Una arribada estable i jugable; cap objecte falsament presentat com boss derrotat.
        }
        EditorSceneManager.SaveScene(escena, "Assets/Scenes/" + nom + ".unity");
    }
    private static void CentrarModel(GameObject model, Transform visual)
    {
        model.transform.localPosition = Vector3.zero; model.transform.localRotation = Quaternion.identity; model.transform.localScale = Vector3.one;
        Renderer[] rend = model.GetComponentsInChildren<Renderer>();
        if (rend.Length == 0) throw new InvalidOperationException("Model sense geometria: " + model.name);
        Bounds limits = new Bounds(visual.InverseTransformPoint(rend[0].bounds.center), Vector3.zero);
        foreach (Renderer r in rend)
            for (int i = 0; i < 8; ++i)
            {
                Vector3 v = r.bounds.center + Vector3.Scale(r.bounds.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                limits.Encapsulate(visual.InverseTransformPoint(v));
            }
        float escala = 1.65f / Mathf.Max(limits.size.x, limits.size.y, limits.size.z);
        model.transform.localScale = Vector3.one * escala; model.transform.localPosition = -limits.center * escala;
    }
    private static GameObject Modul(string nom, float gir, Material roca, Material segon, bool espai)
    {
        GameObject obj = new GameObject(nom);
        obj.AddComponent<DecoracioVol>();
        Transform fi = new GameObject("Fi").transform; fi.SetParent(obj.transform, false);
        fi.localPosition = new Vector3(gir * 0.25f, 0, 32); fi.localRotation = Quaternion.Euler(0, gir, 0);
        for (int i = -1; i <= 1; i += 2)
        {
            Malla("Roca" + i, espai ? PrimitiveType.Sphere : PrimitiveType.Cube, obj.transform, roca,
                new Vector3(i * 11, -7, 12), new Vector3(5, 6, 8)).transform.localRotation = Quaternion.Euler(15, 25 * i, 20 * i);
            Malla(espai ? "Restes" + i : "Nuvol" + i, espai ? PrimitiveType.Cube : PrimitiveType.Sphere, obj.transform, segon,
                new Vector3(i * 22, espai ? 8 : -9, 20), new Vector3(12, 3, 9));
            Malla("Guia" + i, PrimitiveType.Cube, obj.transform, segon,
                new Vector3(i * 5, -2.6f, 2), new Vector3(0.12f, 0.12f, 2));
        }
        return Desar(obj, nom);
    }
    private static GameObject Obstacle(string nom, Material cos, Material vora, bool baix)
    {
        GameObject obj = new GameObject(nom);
        Vector3 mida = baix ? new Vector3(6.4f, 2.4f, 1.8f) : new Vector3(1.05f, 5.2f, 1.8f);
        Vector3 pos = new Vector3(0, baix ? -1 : 0, 16);
        Malla("Cos", PrimitiveType.Cube, obj.transform, cos, pos, mida);
        BoxCollider col = obj.AddComponent<BoxCollider>(); col.center = pos; col.size = mida; col.isTrigger = true;
        obj.AddComponent<ZonaDany>().dany = 15;
        if (baix)
            for (int i = -3; i <= 3; ++i) Malla("Avis" + i, PrimitiveType.Cube, obj.transform, vora, new Vector3(i * 0.9f, 0.24f, 15.05f), new Vector3(0.35f, 0.1f, 0.1f));
        else
            for (int i = -1; i <= 1; i += 2) Malla("Avis" + i, PrimitiveType.Cube, obj.transform, vora, new Vector3(i * 0.55f, 0, 15.05f), new Vector3(0.1f, 5.2f, 0.1f));
        Etiqueta(obj.transform, baix ? "PUJA" : "PASSA PEL COSTAT", new Vector3(0, 3.2f, 15.8f), 3);
        return Desar(obj, nom);
    }
    private static Enemic[] Variants(string entorn, Material plataforma, bool espai)
    {
        var resultat = new List<Enemic>();
        foreach (string tipus in new[] { "Torreta", "Patruller", "Embestidor" })
        {
            GameObject obj = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Enemics/" + tipus + ".prefab")); obj.name = tipus + entorn;
            Enemic enemic = obj.GetComponent<Enemic>();
            if (enemic.tipus == TipusEnemic.Torreta)
            {
                Transform suport = enemic.visual.Find("Suport"); if (suport != null) Object.DestroyImmediate(suport.gameObject);
                Malla("Plataforma", espai ? PrimitiveType.Cube : PrimitiveType.Sphere, enemic.visual, plataforma, new Vector3(0, -1.1f, 0), new Vector3(2.4f, 1, 2));
            }
            else Malla("Propulsor", PrimitiveType.Sphere, enemic.visual, plataforma, new Vector3(0, 0, 0.9f), new Vector3(0.5f, 0.5f, 0.3f));
            resultat.Add(Desar(obj, obj.name).GetComponent<Enemic>());
        }
        return resultat.ToArray();
    }
    private static Material Material(string nom, Color color)
    {
        string path = Carpeta + "/" + nom + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        string shader = nom == "RocaCel" || nom == "Asteroide" || nom == "Restes" || nom == "Planeta"
            ? "Universal Render Pipeline/Lit" : "Universal Render Pipeline/Unlit";
        if (mat == null) { mat = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(mat, path); }
        else mat.shader = Shader.Find(shader);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.1f);
        mat.SetColor("_BaseColor", color); EditorUtility.SetDirty(mat); return mat;
    }
    private static GameObject Malla(string nom, PrimitiveType tipus, Transform pare, Material material, Vector3 pos, Vector3 escala)
    {
        GameObject obj = GameObject.CreatePrimitive(tipus); obj.name = nom; Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.transform.SetParent(pare, false); obj.transform.localPosition = pos; obj.transform.localScale = escala;
        obj.GetComponent<Renderer>().sharedMaterial = material; obj.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; return obj;
    }
    private static GameObject Desar(GameObject obj, string nom)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(obj, Carpeta + "/" + nom + ".prefab"); Object.DestroyImmediate(obj); return prefab;
    }
    private static TMP_FontAsset Font() => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
    private static void Etiqueta(Transform pare, string text, Vector3 pos, float mida)
    {
        GameObject obj = new GameObject("Etiqueta", typeof(TextMeshPro)); obj.transform.SetParent(pare, false); obj.transform.localPosition = pos;
        TextMeshPro tmp = obj.GetComponent<TextMeshPro>(); tmp.font = Font(); tmp.text = text; tmp.fontSize = mida;
        tmp.alignment = TextAlignmentOptions.Center; tmp.color = Color.white; tmp.rectTransform.sizeDelta = new Vector2(16, 3);
    }
}
