using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Captures de càmera comparables. No són una prova de dificultat ni inclouen el Canvas.
[InitializeOnLoad]
public static class RevisioArt
{
    private const string Clau = "Rescue.RevisioArt";
    private static double limit;
    private static bool acabant;
    private static readonly List<string> errors = new List<string>();
    private static readonly List<string> mostres = new List<string>();
    [Serializable] private class Informe
    {
        public string unity, plataforma, versio, modalitat;
        public bool correcte;
        public string[] captures, errors;
    }
    static RevisioArt()
    {
        EditorApplication.playModeStateChanged += CanviMode;
    }
    public static void CapturarAbans() => Comencar("abans");
    [MenuItem("Rescue/Validacio/Revisar art i capturar escenaris")]
    public static void CapturarDespres() => Comencar("despres");
    private static void Comencar(string versio)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        SessionState.SetString(Clau, versio);
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        EditorApplication.EnterPlaymode();
    }
    private static void CanviMode(PlayModeStateChange mode)
    {
        if (mode == PlayModeStateChange.EnteredPlayMode && SessionState.GetString(Clau, "") != "")
        {
            acabant = false; errors.Clear(); mostres.Clear();
            Application.runInBackground = true;
            limit = EditorApplication.timeSinceStartup + 150;
            Application.logMessageReceived += LlegirLog;
            EditorApplication.update += Bucle;
            SessioPartida.Instancia.StartCoroutine(Capturar());
        }
        if (mode == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(Clau + ".sortir", false))
        {
            SessionState.EraseBool(Clau + ".sortir");
            if (Application.isBatchMode) EditorApplication.Exit(SessionState.GetInt(Clau + ".codi", 1));
        }
    }
    private static void Bucle()
    {
        EditorApplication.QueuePlayerLoopUpdate();
        if (!acabant && EditorApplication.timeSinceStartup > limit) Acabar("Temps excedit.");
    }
    private static void LlegirLog(string missatge, string stack, LogType tipus)
    {
        if (stack.Contains("UnityEditor.Search.SearchDatabase") && !stack.Contains("Assets/")) return;
        if (!acabant && (tipus == LogType.Exception || tipus == LogType.Error || tipus == LogType.Assert))
            EditorApplication.delayCall += () => Acabar(missatge + "\n" + stack);
    }
    private static IEnumerator Capturar()
    {
        var sessio = SessioPartida.Instancia;
        for (int acces = 0; acces < 4; ++acces)
        {
            sessio.AnarAAcces(acces);
            float fins = Time.realtimeSinceStartup + 25;
            while (!sessio.PermetControl || sessio.JugadorActual == null)
            {
                if (Time.realtimeSinceStartup > fins) throw new TimeoutException("Accés " + acces);
                yield return null;
            }
            yield return new WaitForSeconds(0.1f);
            CreaRiu riu = UnityEngine.Object.FindAnyObjectByType<CreaRiu>();
            var rail = sessio.JugadorActual.GetComponentInParent<SplineAnimate>();
            foreach (float progres in acces == 0 ? new[] { 0.001f, 0.32f } : acces == 3 ? new[] { 0f } : new[] { 0.001f, 0.4f })
            {
                if (rail.enabled) { rail.NormalizedTime = progres; rail.Play(); }
                yield return new WaitForSeconds(0.06f);
                rail.Pause();
                yield return null;
                Camera camera = sessio.JugadorActual.Combat.cameraApuntat;
                var renderers = riu.GetComponentsInChildren<MeshRenderer>();
                if (renderers.Any(r => r.sharedMaterials.Any(m => m == null || m.shader == null || m.shader.name == "Hidden/InternalErrorShader")))
                    throw new InvalidOperationException("Material absent a " + SceneManager.GetActiveScene().name);
                string nom = SceneManager.GetActiveScene().name + "-" + Mathf.RoundToInt(progres * 100);
                CapturarCamera(camera, nom);
            }
        }
        Acabar(null);
    }
    private static void CapturarCamera(Camera camera, string nom)
    {
        var rt = new RenderTexture(1280, 720, 24); rt.Create();
        var anterior = RenderTexture.active;
        var textura = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        try
        {
            RenderPipeline.SubmitRenderRequest(camera, new UniversalRenderPipeline.SingleCameraRequest { destination = rt });
            RenderTexture.active = rt; textura.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); textura.Apply();
            string path = "output/captures/6a-" + SessionState.GetString(Clau, "despres") + "/" + nom + ".png";
            Directory.CreateDirectory(Path.GetDirectoryName(path)); File.WriteAllBytes(path, textura.EncodeToPNG());
            mostres.Add(path);
        }
        finally { RenderTexture.active = anterior; rt.Release(); UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(textura); }
    }
    private static void Acabar(string error)
    {
        if (acabant) return; acabant = true;
        if (error != null) errors.Add(error);
        string versio = SessionState.GetString(Clau, "despres");
        Directory.CreateDirectory("output/logs");
        File.WriteAllText("output/logs/revisio-art-" + versio + ".json", JsonUtility.ToJson(new Informe {
            correcte = errors.Count == 0, unity = Application.unityVersion, plataforma = Application.platform.ToString(),
            versio = versio, modalitat = "Càmera URP 1280x720 sense Canvas. Accessos i salts de progrés de fixture; no és partida normal.",
            captures = mostres.ToArray(), errors = errors.ToArray()
        }, true));
        Application.logMessageReceived -= LlegirLog; EditorApplication.update -= Bucle;
        SessionState.SetString(Clau, ""); SessionState.SetBool(Clau + ".sortir", true);
        SessionState.SetInt(Clau + ".codi", errors.Count == 0 ? 0 : 1);
        EditorApplication.ExitPlaymode();
    }
}
