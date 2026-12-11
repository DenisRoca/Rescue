using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

public static class ValidacioArt
{
    private static readonly List<string> proves = new List<string>();
    private static readonly string[] escenes = { "Riu", "PracticaCombat", "Cel", "Espai", "PlanetaBoss" };
    [Serializable] private class Informe { public bool correcte; public string unity, plataforma, detall; public string[] comprovacions; }
    private static void Exigir(bool valor, string text)
    { if (!valor) throw new InvalidOperationException(text); proves.Add(text); }
    [MenuItem("Rescue/Validacio/Validar assets i persistencia de l'art")]
    public static void Executar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        SceneSetup[] setup = EditorSceneManager.GetSceneManagerSetup(); proves.Clear();
        try
        {
            foreach (string nom in escenes) ComprovarEscena(nom);
            GameObject historia = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/HistoriaRescue.prefab");
            var pla = historia.GetComponent<PlaHistoria>();
            Exigir(new[] { pla.submarí, pla.avio, pla.nau }.All(t => t.GetComponent<VisualVehicle>() != null
                && t.GetComponentsInChildren<Collider>(true).Length == 0 && t.GetComponentsInChildren<AudioListener>(true).Length == 0),
                "Història reutilitza els tres prefabs canònics sense col·lisions o listeners de joc");
            foreach (string nom in new[] { "Submari", "Avio", "NauEspacial" })
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ArtRescueAssets.Arrel + "/Vehicles/" + nom + ".prefab");
                var visual = prefab.GetComponent<VisualVehicle>();
                Exigir(visual != null && visual.cabina != null && visual.canoEsquerre != null && visual.canoDret != null && visual.motors.All(m => m != null), nom + ": ancoratges assignats");
            }
            foreach (GameObject prefab in AssetDatabase.FindAssets("t:Prefab", new[] { ArtRescueAssets.Arrel + "/Fites", ArtRescueAssets.Arrel + "/Fons" })
                .Select(g => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g))))
                Exigir(prefab.GetComponentsInChildren<Collider>(true).Length == 0, prefab.name + ": decoració sense col·lisions ocultes");

            string abans = Empremta(); PrepararArt.Executar(); Exigir(abans == Empremta(), "Repetir prepare-art no altera assets o escenes ja editables");
            ProvarEdicions();
            string protegits = Empremta();
            bool rebutjat = false;
            try { PrepararNivell.Executar(); } catch (InvalidOperationException e) { rebutjat = e.Message.Contains("sobreescriuria"); }
            Exigir(rebutjat && protegits == Empremta(), "Reconstrucció històrica rebutjada abans de modificar els recursos");
            Escriure(true, "Assets, escenes, ancoratges i persistència verificats. Qualitat visual i control es revisen en execució.");
        }
        catch (Exception e) { Escriure(false, e.ToString()); throw; }
        finally
        {
            if (setup.Any(s => s.isActive && s.isLoaded)) EditorSceneManager.RestoreSceneManagerSetup(setup);
            else EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        }
    }
    private static void ComprovarEscena(string nom)
    {
        var escena = EditorSceneManager.OpenScene("Assets/Scenes/" + nom + ".unity");
        var ruta = Object.FindAnyObjectByType<CreaRiu>(); var jugador = Object.FindAnyObjectByType<Jugador>();
        var combat = jugador.GetComponent<CombatJugador>(); var visual = jugador.Visual.GetComponentInChildren<VisualVehicle>();
        Exigir(escena.GetRootGameObjects().Count(o => o.name == "AmbientRescue") == 1, nom + ": una instal·lació visual");
        Exigir(visual != null && combat.sortidaEsquerra == visual.canoEsquerre && combat.sortidaDreta == visual.canoDret
            && visual.GetComponentsInChildren<Collider>(true).Length == 0, nom + ": armes alineades amb prefab visual independent de la hitbox");
        Exigir(jugador.GetComponent<BoxCollider>().size == new Vector3(0.7f, 0.9f, 1), nom + ": hitbox preservada");
        Exigir(ruta.riuPrefabs.All(p => p != null && p.transform.Find("Fi") != null), nom + ": marcadors Fi assignats");
        if (nom == "Riu" || nom == "PracticaCombat")
        {
            Exigir(ruta.generarAigua && ruta.aiguaPerSegment && ruta.aiguaPrefab.GetComponentsInChildren<AnimaAigua>(true).Length == 0
                && ruta.aiguaPrefab.GetComponent<MeshRenderer>().sharedMaterial.shader.name == "Rescue/SuperficieAigua", nom + ": aigua contínua, animació a GPU");
            foreach (string tipus in new[] { "Rec", "Esq", "Dre" })
            {
                GameObject original = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/" + tipus + ".prefab");
                GameObject actual = ruta.riuPrefabs.First(p => p.name == "Riu" + tipus);
                Exigir(Vector3.Distance(original.transform.Find("Fi").position, actual.transform.Find("Fi").position) < 0.001f
                    && Quaternion.Angle(original.transform.Find("Fi").rotation, actual.transform.Find("Fi").rotation) < 0.01f,
                    nom + ": " + tipus + " conserva la geometria del raíl i el mirall");
            }
        }
        else if (nom != "PlanetaBoss") Exigir(ruta.riuPrefabs.All(p => p.GetComponent<VariacioEscenari>() != null), nom + ": composició determinista per segment");
        if (nom != "PlanetaBoss")
        {
            var fites = Object.FindAnyObjectByType<FitesRecorregut>();
            Exigir(fites != null && fites.recorregut == ruta && fites.fites.Length >= 3 && fites.fites.All(f => f.prefab != null), nom + ": fites integrades en la ruta real");
        }
    }
    private static void ProvarEdicions()
    {
        string prefabPath = ArtRescueAssets.Arrel + "/Vehicles/Submari.prefab";
        string matPath = ArtRescueAssets.Arrel + "/Materials/CascIvori.mat", escenaPath = "Assets/Scenes/Cel.unity";
        string[] paths = { prefabPath, matPath, escenaPath };
        byte[][] originals = paths.Select(File.ReadAllBytes).ToArray();
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        try
        {
            mat.SetColor("_BaseColor", new Color(0.23f, 0.35f, 0.47f)); EditorUtility.SetDirty(mat);
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try { ArtRescueAssets.Node("ProvaPersistenciaArt", root.transform, Vector3.up); PrefabUtility.SaveAsPrefabAsset(root, prefabPath); }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            var escena = EditorSceneManager.OpenScene("Assets/Scenes/Cel.unity");
            ArtRescueAssets.Node("ProvaPersistenciaArt", GameObject.Find("AmbientRescue").transform, Vector3.zero);
            EditorSceneManager.SaveScene(escena); AssetDatabase.SaveAssetIfDirty(mat);
            string editat = Empremta(); PrepararArt.Executar(); PrepararArt.Executar();
            Exigir(editat == Empremta(), "Edició manual de material, prefab i escena conservada després de dues preparacions");
        }
        finally
        {
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
            for (int i = 0; i < paths.Length; ++i)
            {
                File.WriteAllBytes(paths[i], originals[i]);
                AssetDatabase.ImportAsset(paths[i], ImportAssetOptions.ForceUpdate);
            }
        }
    }
    private static string Empremta()
    {
        var paths = Directory.GetFiles(ArtRescueAssets.Arrel, "*", SearchOption.AllDirectories)
            .Concat(escenes.Select(n => "Assets/Scenes/" + n + ".unity")).Concat(new[] { "Assets/Resources/HistoriaRescue.prefab" }).OrderBy(p => p);
        using (var sha = SHA256.Create())
        {
            foreach (string path in paths) { byte[] bytes = File.ReadAllBytes(path); sha.TransformBlock(bytes, 0, bytes.Length, bytes, 0); }
            sha.TransformFinalBlock(Array.Empty<byte>(), 0, 0); return BitConverter.ToString(sha.Hash);
        }
    }
    private static void Escriure(bool correcte, string detall)
    {
        Directory.CreateDirectory("output/logs"); File.WriteAllText("output/logs/validacio-art.json", JsonUtility.ToJson(new Informe {
            correcte = correcte, unity = Application.unityVersion, plataforma = Application.platform.ToString(), detall = detall, comprovacions = proves.ToArray()
        }, true));
    }
}
