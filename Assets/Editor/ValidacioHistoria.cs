using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;

[InitializeOnLoad]
public static class ValidacioHistoria
{
    private const string Activa = "Rescue.ProvaHistoria", Sortida = "Rescue.ProvaHistoria.Sortida";
    private static readonly List<string> proves = new List<string>(), incidencies = new List<string>();
    private static double limit;
    private static bool acabant;
    private static string etapa;
    private static Keyboard teclat;
    private static Mouse ratoli;
    private static InputSettings entradaOriginal, entradaProva;
    [Serializable] private class Informe
    {
        public bool correcte;
        public string unity, plataforma, detall;
        public string[] comprovacions, incidenciesEditor;
    }
    static ValidacioHistoria()
    {
        EditorApplication.playModeStateChanged += CanviMode;
        if (SessionState.GetBool(Activa, false)) Application.logMessageReceived += LlegirLog;
    }
    [MenuItem("Rescue/Validacio/Validar historia feedback i transicions")]
    public static void Comencar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        SessionState.SetBool(Activa, true);
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        EditorApplication.EnterPlaymode();
    }
    private static void CanviMode(PlayModeStateChange mode)
    {
        if (mode == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Activa, false))
        {
            Application.runInBackground = true;
            limit = EditorApplication.timeSinceStartup + 400;
            Application.logMessageReceived -= LlegirLog; Application.logMessageReceived += LlegirLog;
            EditorApplication.update += Bucle;
            SessioPartida.Instancia.StartCoroutine(Provar());
        }
        if (mode == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(Sortida, false))
        { SessionState.EraseBool(Sortida); EditorApplication.Exit(SessionState.GetInt(Sortida + ".codi", 1)); }
    }
    private static void Bucle()
    {
        EditorApplication.QueuePlayerLoopUpdate();
        if (!acabant && EditorApplication.timeSinceStartup > limit) Acabar(false, "Temps excedit: " + etapa);
    }
    private static void LlegirLog(string text, string stack, LogType tipus)
    {
        if (stack.Contains("UnityEditor.Search.SearchDatabase") && !stack.Contains("Assets/"))
        { incidencies.Add(text + "\n" + stack); return; }
        if (!acabant && (tipus == LogType.Exception || tipus == LogType.Error || tipus == LogType.Assert))
        {
            acabant = true;
            EditorApplication.delayCall += () => Acabar(false, etapa + ": " + text + "\n" + stack);
        }
    }
    private static void Exigir(bool condicio, string text)
    { if (!condicio) throw new InvalidOperationException(text); proves.Add(text); }
    private static IEnumerator Esperar(Func<bool> condicio, string pas, float segons = 12f)
    {
        etapa = pas; float fins = Time.realtimeSinceStartup + segons;
        while (!condicio())
        { if (Time.realtimeSinceStartup > fins) throw new TimeoutException(pas); yield return null; }
    }
    private static Jugador Jugador => SessioPartida.Instancia.JugadorActual;
    private static BossFinal Boss => SessioPartida.Instancia.BossActual;
    private static IEnumerator Tecla(Key key)
    {
        InputSystem.QueueStateEvent(teclat, new KeyboardState(key)); yield return null; yield return null;
        InputSystem.QueueStateEvent(teclat, new KeyboardState()); yield return null;
    }
    private static IEnumerator Destinacio(string escena)
    {
        yield return Esperar(() => SceneManager.GetActiveScene().name == escena && SessioPartida.Instancia.PermetControl && Jugador != null, "Entrada " + escena, 25);
    }
    private static void Capturar(string nom)
    {
        Camera camera = SessioPartida.Instancia.Historia.Activa ? SessioPartida.Instancia.Historia.Pla.cameraPla : Jugador.Combat.cameraApuntat;
        var rt = new RenderTexture(1280, 720, 24); rt.Create();
        var anterior = RenderTexture.active; var texture = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        try
        {
            UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,
                new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest { destination = rt });
            RenderTexture.active = rt; texture.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); texture.Apply();
            Directory.CreateDirectory("output/captures"); File.WriteAllBytes("output/captures/" + nom + ".png", texture.EncodeToPNG());
        }
        finally { RenderTexture.active = anterior; rt.Release(); UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(texture); }
    }
    private static IEnumerator Pla(MomentHistoria moment)
    {
        yield return Esperar(() => SessioPartida.Instancia.Historia.Activa && SessioPartida.Instancia.Historia.Moment == moment, "Pla " + moment, 25);
    }
    private static IEnumerator Provar()
    {
        SessioPartida s = SessioPartida.Instancia;
        yield return Esperar(() => !s.Carregant && s.Estat.Fase == FasePartida.Menu, "Menú inicial");
        entradaOriginal = InputSystem.settings; entradaProva = UnityEngine.Object.Instantiate(entradaOriginal);
        entradaProva.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        entradaProva.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings = entradaProva; teclat = InputSystem.AddDevice<Keyboard>("HistoriaTestKeyboard"); ratoli = InputSystem.AddDevice<Mouse>("HistoriaTestMouse");
        UnityEngine.Object.FindAnyObjectByType<MenuPrincipal>().botoInici.onClick.Invoke();
        yield return Pla(MomentHistoria.Muelle);
        Exigir(!s.PermetControl && !Jugador.Combat.cameraApuntat.enabled && s.Historia.Pla.cameraPla.enabled, "Introducció des de començar bloqueja armes i substitueix càmera temporalment");
        Exigir(!RenderSettings.fog, "Pla narratiu no hereta boira blava del riu que altera els colors dels personatges");
        Exigir(!Jugador.RebreDany(999, Jugador.transform.position) && s.Estat.Vides == 3 && s.Estat.Bombes == 2, "Introducció no consumeix escut, vides ni bombes");
        Exigir(s.Historia.Pla.amic.Find("Bufanda") != null && s.Historia.Pla.moll.gameObject.activeSelf && s.Historia.Pla.tentacle.gameObject.activeSelf, "Amic blau amb bufanda groga, moll original i tentacle integrats");
        yield return Esperar(() => s.Historia.Temps >= 1, "Pla obert muelle"); Capturar("historia-moll");
        yield return Esperar(() => s.Historia.Temps >= 3.8f, "Segrest"); Capturar("historia-segrest");
        Exigir(s.Historia.Pla.amic.localPosition.x > -0.5f, "Tentacle arrossega l'amic fora del moll");
        yield return Tecla(Key.Space); yield return Destinacio("Riu");
        Exigir(!s.Historia.Activa && Jugador.Combat.cameraApuntat.enabled && s.Historia.SequenciesOmeses == 1 && RenderSettings.fog, "Espai omet introducció i restaura càmera, boira i control");
        Exigir(UnityEngine.Object.FindAnyObjectByType<RastreHistoria>() != null, "Riu manté rastre visual de la persecució fora del corredor");
        yield return new WaitForSeconds(1.05f);
        Jugador antic = Jugador; Jugador.SendMessage("ProvarMort");
        yield return Esperar(() => s.PermetControl && Jugador != null && Jugador != antic, "Mort després d'ometre", 25);
        Exigir(s.Estat.Vides == 2 && !s.Historia.Activa && s.Historia.SequenciesAcabades == 1, "Reaparició no repeteix introducció ni retorna vides");
        yield return Tecla(Key.Digit0); yield return Destinacio("Riu");
        yield return MostraRendiment.Mesurar(teclat, ratoli);
        Jugador.escut = 63; s.Estat.MillorarLaser(); s.Estat.GastarBomba(); s.Estat.GastarBomba();
        s.AcabarTram(); yield return Pla(MomentHistoria.Drac);
        Exigir(!s.PermetControl && s.Estat.LaserDoble && s.Estat.Bombes == 0, "Final de riu inicia escena amb recursos conservats i combat aturat");
        yield return Esperar(() => s.Historia.Temps > 4, "Drac atrapa amic"); Capturar("historia-drac");
        Exigir(Vector3.Distance(s.Historia.Pla.amic.localPosition, s.Historia.Pla.drac.localPosition) < 3.5f, "Trajectòria del llançament arriba a la boca del drac");
        yield return Tecla(Key.Escape); yield return Destinacio("Cel");
        Exigir(s.Estat.Checkpoint == PuntControl.Cel && Jugador.escut == 63 && s.Estat.LaserDoble && s.Estat.Bombes == 0 && s.Estat.Vides == 3, "Ometre transició conserva escut/armes/vides i activa CP1");
        yield return null;
        Exigir(Jugador.Combat.objectes.GetComponentsInChildren<EfecteCombat>().Length > 0,
            "Confirmació visual de checkpoint sobreviu la neteja de càrrega");
        Exigir(UnityEngine.Object.FindAnyObjectByType<RastreHistoria>().figura.Find("Amic") != null, "Drac de la persecució conserva l'amic identificable");
        yield return new WaitForSeconds(1.05f); antic = Jugador; Jugador.SendMessage("ProvarMort");
        yield return Esperar(() => s.PermetControl && Jugador != null && Jugador != antic, "Mort CP1 després de cinema", 25);
        Exigir(s.Estat.Vides == 2 && SceneManager.GetActiveScene().name == "Cel" && !s.Estat.LaserDoble && s.Estat.Bombes == 2, "Mort després de transició reapareix a CP1 amb regla normal");
        s.AcabarTram(); yield return Pla(MomentHistoria.Abduccio);
        yield return Esperar(() => s.Historia.Temps > 3, "Abducció"); Capturar("historia-abduccio");
        Exigir(s.Historia.Pla.raig.enabled && s.Historia.Pla.drac.localPosition.y > 4, "Raig de l'OVNI eleva el drac i l'amic");
        yield return Destinacio("Espai");
        Exigir(!s.Historia.Activa && s.Estat.Checkpoint == PuntControl.Espai && s.Estat.Vides == 2, "Transició sense ometre completa canvi a nau i CP2");
        s.AcabarTram(); yield return Destinacio("PlanetaBoss");
        Exigir(Boss.visual.Find("DracCaptiu/AmicDinsDrac/Bufanda") != null && !Boss.amic.gameObject.activeSelf, "OVNI reté el drac amb l'amic a dins durant el combat final");
        Capturar("historia-boss-captiu");
        // Accés durant introducció: es cancel·len pla, càmera i àudio antics.
        s.IniciarPartida("Riu"); yield return Pla(MomentHistoria.Muelle);
        yield return Tecla(Key.Digit2); yield return Destinacio("Espai");
        Exigir(!s.Historia.Activa && UnityEngine.Object.FindObjectsByType<PlaHistoria>().Length == 0 && Jugador.Combat.cameraApuntat.enabled && s.Estat.Vides == 3, "Accés 2 durant introducció elimina el pla antic i restaura estat");
        yield return Tecla(Key.Digit3); yield return Destinacio("PlanetaBoss");
        bool captura = false, reunio = false;
        var pilot = PilotProvaBoss.Vencer(teclat, ratoli);
        while (pilot.MoveNext())
        {
            if (s.Historia.Activa && s.Historia.Moment == MomentHistoria.Reencontre)
            {
                if (s.Historia.Temps > 4.5f && !captura) { Capturar("historia-rescat"); captura = true; }
                if (s.Historia.Temps > 6.6f) reunio = Vector3.Distance(s.Historia.Pla.amic.position, s.Historia.Pla.protagonista.position) < 1.6f;
            }
            yield return pilot.Current;
        }
        Exigir(captura && reunio && s.Estat.Fase == FasePartida.Victoria, "Victòria real després d'alliberar drac, deixar amic en suport segur i retrobar protagonista");
        Exigir(!s.Historia.Activa && Jugador.Combat.cameraApuntat.enabled && !Jugador.RebreDany(999, Jugador.transform.position), "Final retorna càmera i manté dany bloquejat");
        // Cancel·lar el pla final ja actiu tampoc permet victòria d'una sessió antiga.
        yield return Tecla(Key.Digit3); yield return Destinacio("PlanetaBoss");
        yield return Esperar(() => Boss.Salut.AdmetDany, "Nucli obert");
        Boss.Salut.RebreImpacte(new ImpacteCombat(int.MaxValue, Boss.nucli.position, EquipCombat.Jugador, Jugador.gameObject));
        yield return Pla(MomentHistoria.Reencontre); yield return Tecla(Key.Digit1); yield return Destinacio("Cel");
        yield return new WaitForSeconds(0.5f);
        Exigir(s.Estat.Fase == FasePartida.Jugant && s.Estat.Vides == 3 && !s.Historia.Activa, "Accés durant reencuentre cancel·la victòria antiga");
        ObjectesCombat obj = Jugador.Combat.objectes;
        obj.Efecte(Jugador.transform.position, Color.cyan, 1, 0.5f); yield return null;
        var ps = obj.GetComponentsInChildren<ParticleSystem>();
        Exigir(ps.Length > 0 && ps.All(p => p.main.maxParticles <= 90), "Feedback compartit inclou partícules amb quantitat limitada");
        Exigir(UnityEngine.Object.FindObjectsByType<Renderer>().All(r => r.sharedMaterials.All(m => m == null || m.shader.isSupported)), "Materials de trams, personatges i efectes compatibles amb el renderer actual");
        Exigir(UnityEngine.Object.FindObjectsByType<AudioSource>().Count(a => a.clip != null && a.clip.name == "Mesmerizing Galaxy Loop") == 1, "Una música de fons després de totes les transicions");
        s.TornarAlMenu(); yield return Esperar(() => !s.Carregant && s.Estat.Fase == FasePartida.Menu, "Menú final", 25);
        var botons = UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Include);
        Exigir(botons.All(b => b.GetComponent<BotoResposta>() != null), "Botons de menú i resultats tenen confirmació sonora i pols visual");
        Exigir(Time.timeScale == 1 && !AudioListener.pause && UnityEngine.Object.FindObjectsByType<PlaHistoria>().Length == 0, "Final net de plans, temps i àudio");
        Acabar(true, "Historia omissible, recursos, checkpoints, rescat i feedback integrats");
    }
    private static void Acabar(bool correcte, string detall)
    {
        Time.timeScale = 1; AudioListener.pause = false;
        acabant = true; EditorApplication.update -= Bucle; Application.logMessageReceived -= LlegirLog;
        if (teclat != null && teclat.added) InputSystem.RemoveDevice(teclat);
        if (ratoli != null && ratoli.added) InputSystem.RemoveDevice(ratoli);
        if (entradaOriginal != null) InputSystem.settings = entradaOriginal;
        if (entradaProva != null) UnityEngine.Object.Destroy(entradaProva);
        Directory.CreateDirectory("output/logs");
        File.WriteAllText("output/logs/validacio-historia.json", JsonUtility.ToJson(new Informe { correcte = correcte, unity = Application.unityVersion,
            plataforma = Application.platform.ToString(), detall = detall, comprovacions = proves.ToArray(), incidenciesEditor = incidencies.ToArray() }, true));
        SessionState.SetBool(Activa, false);
        if (Application.isBatchMode) { SessionState.SetBool(Sortida, true); SessionState.SetInt(Sortida + ".codi", correcte ? 0 : 1); }
        Debug.Log("Rescue HISTORIA " + (correcte ? "OK: " : "FALLIDA: ") + detall);
        EditorApplication.ExitPlaymode();
    }
}
