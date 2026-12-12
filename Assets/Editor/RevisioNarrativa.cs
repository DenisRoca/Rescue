using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Evalúa el controlador real en intervalos regulares para inspeccionar contactos y montaje.
[InitializeOnLoad]
public static class RevisioNarrativa
{
    private const string Clau = "Rescue.RevisioNarrativa";
    private static double limit;
    private static bool acabant;
    private static readonly List<string> errors = new List<string>();
    private static readonly List<string> captures = new List<string>();
    [Serializable] private class Informe
    {
        public bool correcte;
        public string unity, modalitat;
        public string[] errors, captures;
        public float errorAgafada, errorBoca;
    }
    private static float errorAgafada, errorBoca;
    static RevisioNarrativa() => EditorApplication.playModeStateChanged += CanviMode;
    [MenuItem("Rescue/Validacio/Capturar poses i moviment de la historia")]
    public static void Comencar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        SessionState.SetBool(Clau, true); EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity"); EditorApplication.EnterPlaymode();
    }
    private static void CanviMode(PlayModeStateChange mode)
    {
        if (mode == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Clau, false))
        {
            acabant = false; errors.Clear(); captures.Clear(); errorAgafada = errorBoca = 0;
            Application.runInBackground = true; limit = EditorApplication.timeSinceStartup + 240;
            EditorApplication.update += Bucle; Application.logMessageReceived += LlegirLog;
            SessioPartida.Instancia.StartCoroutine(Capturar());
        }
        if (mode == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(Clau + ".sortir", false))
        { SessionState.EraseBool(Clau + ".sortir"); if (Application.isBatchMode) EditorApplication.Exit(SessionState.GetInt(Clau + ".codi", 1)); }
    }
    private static void Bucle()
    {
        EditorApplication.QueuePlayerLoopUpdate();
        if (!acabant && EditorApplication.timeSinceStartup > limit) Acabar("Temps excedit");
    }
    private static void LlegirLog(string text, string stack, LogType tipus)
    {
        if (stack.Contains("UnityEditor.Search.SearchDatabase") && !stack.Contains("Assets/")) return;
        if (!acabant && (tipus == LogType.Exception || tipus == LogType.Error)) EditorApplication.delayCall += () => Acabar(text + "\n" + stack);
    }
    private static IEnumerator Capturar()
    {
        yield return null;
        PlaHistoria p = UnityEngine.Object.Instantiate(Resources.Load<PlaHistoria>("HistoriaRescue")); p.transform.position = new Vector3(8000, 8000, 0);
        p.efectes.enabled = false; RenderSettings.fog = false; RenderSettings.sun = p.llumPrincipal;
        RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.62f, 0.67f, 0.72f);
        for (int moment = 0; moment < 4; ++moment)
        {
            p.Preparar((MomentHistoria)moment);
            int total = Mathf.CeilToInt(p.Dades.durada * 15);
            string carpeta = "output/captures/6b-frames/" + ((MomentHistoria)moment); Directory.CreateDirectory(carpeta);
            for (int i = 0; i <= total; ++i)
            {
                float t = i / (float)total; p.Animar(t); yield return null;
                if (moment == 0 && t >= p.plaMoll.presa.y && t <= p.plaMoll.capAigua.y)
                    errorAgafada = Mathf.Max(errorAgafada, Vector3.Distance(p.captius.amic.cintura.position, p.tentacleActor.agafada.position));
                if (moment == 1 && t >= p.plaDrac.llançament.y || moment == 2)
                    errorBoca = Mathf.Max(errorBoca, Vector3.Distance(p.captius.amic.cintura.position, p.captius.drac.boca.position));
                Render(p.cameraPla, carpeta + "/" + i.ToString("D4") + ".png", 640, 360);
                if (i == 0 || i == Mathf.RoundToInt(total * 0.25f) || i == Mathf.RoundToInt(total * 0.4f)
                    || i == Mathf.RoundToInt(total * 0.55f) || i == Mathf.RoundToInt(total * 0.75f) || i == Mathf.RoundToInt(total * 0.93f))
                {
                    string path = "output/captures/6b-despres/" + (MomentHistoria)moment + "-" + Mathf.RoundToInt(t * 100) + ".png";
                    Render(p.cameraPla, path, 1280, 720); captures.Add(path);
                }
                if (i == Mathf.RoundToInt(total * 0.4f)) Render(p.cameraPla, "output/captures/6b-despres/" + (MomentHistoria)moment + "-16x10.png", 1280, 800);
            }
        }
        UnityEngine.Object.Destroy(p.gameObject);
        if (errorAgafada > 0.02f || errorBoca > 0.02f) throw new InvalidOperationException("El contacte se separa de l'ancoratge.");
        Acabar(null);
    }
    private static void Render(Camera camera, string path, int ample, int alt)
    {
        float aspecte = camera.aspect; camera.aspect = ample / (float)alt;
        var rt = new RenderTexture(ample, alt, 24); rt.Create(); var anterior = RenderTexture.active;
        var imatge = new Texture2D(ample, alt, TextureFormat.RGB24, false);
        try
        {
            RenderPipeline.SubmitRenderRequest(camera, new UniversalRenderPipeline.SingleCameraRequest { destination = rt });
            RenderTexture.active = rt; imatge.ReadPixels(new Rect(0, 0, ample, alt), 0, 0); imatge.Apply();
            Directory.CreateDirectory(Path.GetDirectoryName(path)); File.WriteAllBytes(path, imatge.EncodeToPNG());
        }
        finally { camera.aspect = aspecte; RenderTexture.active = anterior; rt.Release(); UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(imatge); }
    }
    private static void Acabar(string error)
    {
        if (acabant) return; acabant = true; if (error != null) errors.Add(error);
        Directory.CreateDirectory("output/logs"); File.WriteAllText("output/logs/revisio-narrativa.json", JsonUtility.ToJson(new Informe {
            correcte = errors.Count == 0, unity = Application.unityVersion,
            modalitat = "Editor: avaluació del controlador real a 15 fps, sense Canvas ni àudio/partícules. No és gravació d'una partida humana.",
            errors = errors.ToArray(), captures = captures.ToArray(), errorAgafada = errorAgafada, errorBoca = errorBoca
        }, true));
        EditorApplication.update -= Bucle; Application.logMessageReceived -= LlegirLog;
        SessionState.SetBool(Clau, false); SessionState.SetBool(Clau + ".sortir", true); SessionState.SetInt(Clau + ".codi", errors.Count == 0 ? 0 : 1); EditorApplication.ExitPlaymode();
    }
}
