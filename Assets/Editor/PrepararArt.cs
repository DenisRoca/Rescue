using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
using static ArtRescueAssets;

public static class PrepararArt
{
    [MenuItem("Rescue/Art/Recalcular malla procedural de superficie")]
    public static void RecalcularSuperficie()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        string path = ArtRescueAssets.Arrel + "/Malles/SuperficieRiu.asset";
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh == null) throw new InvalidOperationException("Integra primer la direcció artística.");
        Mesh nova = ArtRescueAssets.Superficie(); nova.name = mesh.name;
        EditorUtility.CopySerialized(nova, mesh); Object.DestroyImmediate(nova);
        EditorUtility.SetDirty(mesh); AssetDatabase.SaveAssetIfDirty(mesh);
    }
    [MenuItem("Rescue/Preparar/Integrar direccio artistica")]
    public static void Executar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        SceneSetup[] abans = EditorSceneManager.GetSceneManagerSetup();
        try
        {
            GameObject[] vehicles = { VehiclesArt.Crear("Submari", "Assets/Models/sub.obj", 0),
                VehiclesArt.Crear("Avio", "Assets/Models/pla.obj", 1), VehiclesArt.Crear("NauEspacial", "Assets/Models/spa.obj", 2) };
            GameObject[] riu = { EscenarisArt.ModulRiu("Rec", 0), EscenarisArt.ModulRiu("Esq", 1), EscenarisArt.ModulRiu("Dre", 2) };
            GameObject[] cel = { EscenarisArt.ModulVol("CelRecte", 0, 0, false), EscenarisArt.ModulVol("CelEsq", -3, 1, false), EscenarisArt.ModulVol("CelDre", 3, 2, false) };
            GameObject[] espai = { EscenarisArt.ModulVol("EspaiRecte", 0, 0, true), EscenarisArt.ModulVol("EspaiEsq", -3, 1, true), EscenarisArt.ModulVol("EspaiDre", 3, 2, true) };
            foreach (GameObject prefab in cel.Concat(espai))
            {
                if (prefab.GetComponent<VariacioEscenari>() != null) continue;
                string path = AssetDatabase.GetAssetPath(prefab);
                GameObject root = PrefabUtility.LoadPrefabContents(path);
                try { EscenarisArt.VincularVariacio(root, prefab.name.StartsWith("Espai")); PrefabUtility.SaveAsPrefabAsset(root, path); }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            foreach (string escena in new[] { "Riu", "PracticaCombat", "Cel", "Espai", "PlanetaBoss" })
                AplicarEscena(escena, vehicles, riu, cel, espai);
            IntegrarVehiclesHistoria(vehicles);
            Debug.Log("Rescue: direcció artística integrada. Assets existents i escenes ja preparades es conserven; edita'ls directament.");
        }
        finally
        {
            if (abans.Any(s => s.isActive && s.isLoaded)) EditorSceneManager.RestoreSceneManagerSetup(abans);
            else EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        }
    }
    private static void AplicarEscena(string nom, GameObject[] vehicles, GameObject[] riu, GameObject[] cel, GameObject[] espai)
    {
        Scene escena = EditorSceneManager.OpenScene("Assets/Scenes/" + nom + ".unity");
        // El marcador delimita la instal·lació inicial, no és una dependència del joc en execució.
        if (escena.GetRootGameObjects().Any(o => o.name == "AmbientRescue"))
        {
            if (nom == "PlanetaBoss" && Object.FindAnyObjectByType<CreaRiu>().riuPrefabs[0].name != "BaseArena")
            {
                Object.FindAnyObjectByType<CreaRiu>().riuPrefabs = new[] { EscenarisArt.BaseArena() };
                EditorSceneManager.SaveScene(escena);
            }
            return;
        }
        CreaRiu ruta = Object.FindAnyObjectByType<CreaRiu>();
        Jugador jugador = Object.FindAnyObjectByType<Jugador>();
        bool esRiu = nom == "Riu" || nom == "PracticaCombat", esCel = nom == "Cel", planeta = nom == "PlanetaBoss";
        foreach (FonsTram antic in Object.FindObjectsByType<FonsTram>()) Object.DestroyImmediate(antic.gameObject);
        Transform arrel = new GameObject("AmbientRescue").transform;
        ruta.riuPrefabs = esRiu ? riu : esCel ? cel : planeta ? new[] { EscenarisArt.BaseArena() } : espai;
        if (esRiu) { ruta.aiguaPrefab = EscenarisArt.Aigua(); ruta.aiguaPerSegment = true; ruta.segmentsInicials = 16; }
        IntegrarVehicle(jugador, vehicles[esRiu ? 0 : esCel ? 1 : 2]);
        ConfigurarLlum(jugador.GetComponent<CombatJugador>().cameraApuntat, esRiu, esCel, arrel);
        if (nom == "PracticaCombat") { RenderSettings.fogEndDistance = 85; jugador.GetComponent<CombatJugador>().cameraApuntat.farClipPlane = 100; }
        Transform rail = jugador.transform.parent;
        if (!esRiu)
        {
            GameObject fons = (GameObject)PrefabUtility.InstantiatePrefab(EscenarisArt.Fons(esCel), arrel);
            var seguidor = fons.AddComponent<FonsTram>(); seguidor.rail = rail;
            seguidor.parallax = esCel ? 0.06f : 0.12f; seguidor.desplacamentMaxim = 95;
        }
        if (planeta)
        {
            GameObject arena = (GameObject)PrefabUtility.InstantiatePrefab(EscenarisArt.Arena(), arrel);
            arena.transform.SetPositionAndRotation(rail.position, rail.rotation);
        }
        else
        {
            var fites = arrel.gameObject.AddComponent<FitesRecorregut>(); fites.recorregut = ruta;
            if (esRiu)
                fites.fites = new[] { Fita(0.005f, EscenarisArt.Moll(), Vector3.zero), Fita(0.25f, EscenarisArt.RuinaRiu(), Vector3.zero),
                    Fita(0.55f, EscenarisArt.RuinaRiu(), new Vector3(0, 0, 2)), Fita(0.82f, EscenarisArt.RuinaRiu(), Vector3.zero) };
            else if (esCel)
                fites.fites = new[] { Fita(0.04f, EscenarisArt.FarCel(), new Vector3(-28, -2, 0)),
                    Fita(0.32f, EscenarisArt.PortaCel(), Vector3.zero), Fita(0.64f, EscenarisArt.FarCel(), new Vector3(32, -4, 0)),
                    Fita(0.87f, EscenarisArt.PortaCel(), Vector3.zero) };
            else
                fites.fites = new[] { Fita(0.06f, EscenarisArt.Estacio(), Vector3.zero),
                    Fita(0.38f, EscenarisArt.Cristalls(), new Vector3(-22, -9, 0)),
                    Fita(0.67f, EscenarisArt.Estacio(), new Vector3(0, 0, 5)), Fita(0.88f, EscenarisArt.Cristalls(), new Vector3(24, -10, 0)) };
        }
        EditorSceneManager.SaveScene(escena);
    }
    private static FitesRecorregut.Fita Fita(float progres, GameObject prefab, Vector3 pos)
        => new FitesRecorregut.Fita { progres = progres, prefab = prefab, posicio = pos };

    private static void IntegrarVehicle(Jugador jugador, GameObject prefab)
    {
        Transform visual = jugador.Visual;
        if (visual.GetComponentInChildren<VisualVehicle>() != null) return;
        foreach (Transform antic in visual.Cast<Transform>().ToArray()) Object.DestroyImmediate(antic.gameObject);
        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab, visual); obj.name = prefab.name;
        var anclatges = obj.GetComponent<VisualVehicle>();
        CombatJugador combat = jugador.GetComponent<CombatJugador>();
        combat.armes = obj.transform; combat.sortidaEsquerra = anclatges.canoEsquerre; combat.sortidaDreta = anclatges.canoDret;
        EditorUtility.SetDirty(combat);
    }
    private static void ConfigurarLlum(Camera camera, bool riu, bool cel, Transform arrel)
    {
        Color fons = riu ? new Color(0.045f, 0.27f, 0.29f) : cel ? new Color(0.48f, 0.7f, 0.79f) : new Color(0.016f, 0.023f, 0.055f);
        camera.clearFlags = cel ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
        camera.backgroundColor = fons; camera.farClipPlane = riu ? 210 : 1100;
        Skybox cameraSky = camera.GetComponent<Skybox>(); if (cameraSky != null) cameraSky.enabled = false;
        RenderSettings.skybox = cel ? Cel() : null;
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = fons;
        RenderSettings.fogStartDistance = riu ? 28 : cel ? 180 : 260;
        RenderSettings.fogEndDistance = riu ? 175 : cel ? 820 : 1200;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = riu ? new Color(0.45f, 0.58f, 0.48f) : cel ? new Color(0.65f, 0.72f, 0.76f) : new Color(0.42f, 0.48f, 0.62f);
        Light principal = Object.FindObjectsByType<Light>().FirstOrDefault(l => l.type == LightType.Directional);
        if (principal == null) principal = Node("LlumPrincipal", arrel, Vector3.zero).gameObject.AddComponent<Light>();
        principal.color = riu ? new Color(0.76f, 0.92f, 0.79f) : new Color(1, 0.87f, 0.72f);
        principal.intensity = riu ? 1.15f : 1.4f;
        principal.transform.rotation = Quaternion.Euler(38, -40, 0);
        principal.shadows = LightShadows.Soft; principal.shadowStrength = 0.45f;
        var farciment = Node("LlumRebot", arrel, Vector3.zero).gameObject.AddComponent<Light>();
        farciment.type = LightType.Directional; farciment.color = new Color(0.3f, 0.65f, 0.82f); farciment.intensity = 0.32f;
        farciment.transform.rotation = Quaternion.Euler(-22, 145, 0); farciment.shadows = LightShadows.None;
        RenderSettings.sun = principal;
    }
    private static Material Cel()
    {
        string path = Arrel + "/Materials/CelAtmosfera.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat != null) return mat;
        mat = new Material(Shader.Find("Skybox/Procedural"));
        mat.SetColor("_SkyTint", new Color(0.55f, 0.65f, 0.7f));
        mat.SetColor("_GroundColor", new Color(0.28f, 0.4f, 0.48f));
        mat.SetFloat("_AtmosphereThickness", 0.8f); mat.SetFloat("_Exposure", 1.1f); mat.SetFloat("_SunSize", 0.035f);
        AssetDatabase.CreateAsset(mat, path); return mat;
    }
    private static void IntegrarVehiclesHistoria(GameObject[] vehicles)
    {
        const string path = "Assets/Resources/HistoriaRescue.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            var pla = root.GetComponent<PlaHistoria>();
            if (new[] { pla.submarí, pla.avio, pla.nau }.All(t => t != null && t.GetComponent<VisualVehicle>() != null)) return;
            pla.submarí = Substituir(pla.submarí, vehicles[0]);
            pla.avio = Substituir(pla.avio, vehicles[1]);
            pla.nau = Substituir(pla.nau, vehicles[2]);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }
    private static Transform Substituir(Transform antic, GameObject prefab)
    {
        if (antic.GetComponentInChildren<VisualVehicle>() != null) return antic;
        var nou = ((GameObject)PrefabUtility.InstantiatePrefab(prefab, antic.parent)).transform;
        nou.name = antic.name; nou.localPosition = antic.localPosition; nou.localRotation = antic.localRotation;
        // Escala de col·locació del pla, sense una segona versió del model.
        nou.localScale = Vector3.one * 2.3f;
        foreach (Transform t in nou.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 31;
        Object.DestroyImmediate(antic.gameObject); return nou;
    }
}
