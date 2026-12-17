using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;

// Exercita les escenes reals en Play Mode; no modifica ni desa les escenes.
[InitializeOnLoad]
public static class ValidacioExecucio
{
    private const string Activa = "Rescue.ValidacioExecucio.Activa";
    private const string Sortida = "Rescue.ValidacioExecucio.Sortida";
    private const string IniciMenu = "Rescue.ValidacioExecucio.IniciMenu";
    private static readonly List<string> comprovacions = new List<string>();
    private static readonly List<string> incidenciesEditor = new List<string>();
    private static int etapa, finals;
    private static Jugador jugadorAnterior;
    private static SessioPartida sessioOriginal;
    private static double limit, esperar;
    private static string error;
    private static Keyboard teclat;
    private static InputSettings configuracioEntradaOriginal, configuracioEntradaProva;
    private static SplineAnimate rail;
    private static Quaternion rotacioRail;
    private static bool acabant;

    [Serializable]
    private class Informe
    {
        public bool correcte;
        public string unity, plataforma, detall;
        public string[] comprovacions;
        public string[] incidenciesEditor;
    }

    static ValidacioExecucio()
    {
        EditorApplication.playModeStateChanged += CanviMode;
        if (SessionState.GetBool(Activa, false)) Application.logMessageReceived += LlegirLog;
    }

    [MenuItem("Rescue/Validacio/Validar cicle complet en Play Mode")]
    public static void Comencar()
    {
        ComencarDesde(false);
    }

    [MenuItem("Rescue/Validacio/Validar arrencada des del menu")]
    public static void ComencarMenu()
    {
        ComencarDesde(true);
    }

    private static void ComencarDesde(bool menu)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Atura Play Mode abans de començar la validació.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        SessionState.SetBool(Activa, true);
        SessionState.SetBool(IniciMenu, menu);
        Application.logMessageReceived -= LlegirLog;
        Application.logMessageReceived += LlegirLog;
        EditorSceneManager.OpenScene(menu ? "Assets/Scenes/MainMenu.unity" : "Assets/Scenes/Riu.unity", OpenSceneMode.Single);
        EditorApplication.EnterPlaymode();
    }

    private static void CanviMode(PlayModeStateChange mode)
    {
        if (mode == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Activa, false))
        {
            Application.runInBackground = true;
            etapa = SessionState.GetBool(IniciMenu, false) ? -1 : 0;
            limit = EditorApplication.timeSinceStartup + 20;
            comprovacions.Clear();
            EditorApplication.update += Avancar;
        }
        if (mode == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(Sortida, false))
        {
            SessionState.EraseBool(Sortida);
            EditorApplication.Exit(SessionState.GetInt(Sortida + ".codi", 1));
        }
    }
    private static void LlegirLog(string text, string stack, LogType tipus)
    {
        // El primer arrencat en batch pot fallar a l'indexador de Search del mateix Editor.
        // Es conserva a l'informe, separat de les excepcions del joc que sí aturen la prova.
        if (stack.Contains("UnityEditor.Search.SearchDatabase") && !stack.Contains("/Assets/"))
        {
            incidenciesEditor.Add(text + "\n" + stack);
            return;
        }
        if (!acabant && (tipus == LogType.Exception || tipus == LogType.Error || tipus == LogType.Assert))
            error = text + "\n" + stack;
    }
    private static void Exigir(bool condicio, string text)
    {
        if (!condicio) throw new InvalidOperationException(text);
        comprovacions.Add(text);
    }
    private static void Seguent(int nova, double pausa = 0)
    {
        etapa = nova;
        esperar = EditorApplication.timeSinceStartup + pausa;
        limit = EditorApplication.timeSinceStartup + 20;
    }
    private static void Premer(params Key[] tecles) => InputSystem.QueueStateEvent(teclat, new KeyboardState(tecles));
    private static void ImpacteLetal(SessioPartida sessio, int restants)
    {
        jugadorAnterior = sessio.JugadorActual;
        sessio.JugadorActual.SendMessage("ProvarMort");
        sessio.JugadorActual.SendMessage("ProvarMort");
        Exigir(sessio.Estat.Vides == restants && sessio.Estat.Fase == FasePartida.Morint,
            "Mort única: vides restants " + restants);
    }
    private static void PrepararGir(SessioPartida sessio, float graus)
    {
        rail = sessio.JugadorActual.GetComponentInParent<SplineAnimate>();
        rail.Pause(); rail.enabled = false;
        rail.transform.rotation = Quaternion.Euler(0, graus, 0);
        sessio.JugadorActual.PrepararReaparicio();
        sessio.JugadorActual.transform.localPosition = Vector3.zero;
        Premer(Key.D);
    }

    private static void Avancar()
    {
        if (!SessionState.GetBool(Activa, false) || !Application.isPlaying) return;
        EditorApplication.QueuePlayerLoopUpdate();
        try
        {
            if (!string.IsNullOrEmpty(error)) throw new InvalidOperationException(error);
            double ara = EditorApplication.timeSinceStartup;
            if (ara > limit)
            {
                SessioPartida actual = SessioPartida.Instancia;
                throw new TimeoutException($"Etapa {etapa}: escena={SceneManager.GetActiveScene().name}, "
                    + $"fase={actual.Estat.Fase}, carregant={actual.Carregant}, jugador={actual.JugadorActual}, "
                    + $"temps={Time.time}, escala={Time.timeScale}, pausaEditor={EditorApplication.isPaused}");
            }
            if (ara < esperar) return;
            SessioPartida sessio = SessioPartida.Instancia;
            switch (etapa)
            {
                case -1:
                    Exigir(SceneManager.GetActiveScene().name == SessioPartida.EscenaMenu
                        && sessio.Estat.Fase == FasePartida.Menu
                        && UnityEngine.Object.FindAnyObjectByType<InterficiePartida>().AlfaFos == 0f,
                        "Arrencada en MainMenu: menú visible sense coberta negra");
                    UnityEngine.Object.FindAnyObjectByType<CarregaEscena>().CarregarEscena("Riu");
                    Seguent(0);
                    break;
                case 0:
                    if (!sessio.PermetControl || sessio.JugadorActual == null) return;
                    Exigir(sessio.Estat.Vides == 3 && sessio.JugadorActual.escut == 100,
                        SessionState.GetBool(IniciMenu, false) ? "Entrada des del menú: tres vides i escut complet" : "Inici directe en Riu: tres vides i escut complet");
                    Exigir(UnityEngine.Object.FindObjectsByType<SessioPartida>().Length == 1, "Una única sessió persistent");
                    CreaRiu riu = UnityEngine.Object.FindAnyObjectByType<CreaRiu>();
                    int segments = 0;
                    foreach (var entrada in riu.riu) segments += (int)entrada.y;
                    Exigir(riu.Preparat && segments > 0 && riu.NombreSegments == segments && riu.cami.Spline.Count == segments + 1,
                        $"Riu real generat segons les repeticions del nivell: {segments} segments i {segments+1} knots");
                    Exigir(EditorApplication.ExecuteMenuItem("Rescue/Validacio/Comprovar rius curts en Play Mode"), "Generació real de rius curts executada");
                    sessioOriginal = sessio;
                    configuracioEntradaOriginal = InputSystem.settings;
                    configuracioEntradaProva = UnityEngine.Object.Instantiate(configuracioEntradaOriginal);
                    configuracioEntradaProva.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                    configuracioEntradaProva.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                    InputSystem.settings = configuracioEntradaProva;
                    teclat = InputSystem.AddDevice<Keyboard>("RescueTestKeyboard");
                    rail = sessio.JugadorActual.GetComponentInParent<SplineAnimate>();
                    rotacioRail = rail.transform.rotation;
                    PrepararGir(sessio, 0);
                    Seguent(1, 0.4);
                    break;
                case 1:
                case 2:
                case 3:
                    Exigir(sessio.JugadorActual.transform.localPosition.x > 0.1f,
                        "WASD real: D mou a la dreta local a " + ((etapa - 1) * 90) + " graus; pos="
                        + sessio.JugadorActual.transform.localPosition + "; entrada=" + sessio.JugadorActual.moveAction.ReadValue<Vector2>());
                    Premer();
                    if (etapa < 3) { PrepararGir(sessio, etapa * 90); Seguent(etapa + 1, 0.4); }
                    else
                    {
                        rail.transform.rotation = rotacioRail;
                        ImpacteLetal(sessio, 2);
                        Seguent(4);
                    }
                    break;
                case 4:
                case 5:
                    if (!sessio.PermetControl || sessio.JugadorActual == null || ReferenceEquals(sessio.JugadorActual, jugadorAnterior)) return;
                    Exigir(ReferenceEquals(sessio, sessioOriginal) && sessio.JugadorActual.escut == 100, "Reaparició amb la mateixa sessió i escut restaurat");
                    ImpacteLetal(sessio, etapa == 4 ? 1 : 0);
                    Seguent(etapa + 1);
                    break;
                case 6:
                    if (sessio.Estat.Fase != FasePartida.Derrota) return;
                    Exigir(sessio.Estat.Vides == 0 && !sessio.PermetControl, "Tres morts porten a derrota amb zero vides");
                    sessio.IniciarNovaPartida();
                    Seguent(7);
                    break;
                case 7:
                    if (!sessio.PermetControl) return;
                    Exigir(sessio.Estat.Vides == 3 && sessio.JugadorActual.escut == 100, "Reinici després de derrota crea una partida neta");
                    Premer(Key.Escape);
                    Seguent(8, 0.2);
                    break;
                case 8:
                    Exigir(sessio.Estat.Fase == FasePartida.Pausa && Time.timeScale == 0 && AudioListener.pause, "Escape pausa control, temps i àudio");
                    Premer(); sessio.Continuar();
                    Exigir(sessio.PermetControl && Time.timeScale == 1 && !AudioListener.pause, "Continuar restaura control, temps i àudio");
                    sessio.TornarAlMenu();
                    Seguent(9);
                    break;
                case 9:
                    if (SceneManager.GetActiveScene().name != SessioPartida.EscenaMenu || sessio.Carregant) return;
                    Exigir(sessio.Estat.Fase == FasePartida.Menu && sessio.Estat.Vides == 0, "Tornar al menú elimina la partida anterior");
                    UnityEngine.Object.FindAnyObjectByType<CarregaEscena>().CarregarEscena("Scenes/Riu");
                    Seguent(10);
                    break;
                case 10:
                    if (!sessio.PermetControl) return;
                    Exigir(sessio.Estat.Vides == 3 && UnityEngine.Object.FindObjectsByType<SessioPartida>().Length == 1,
                        "Menú a Riu normalitza la ruta i no duplica la sessió");
                    CreaRiu actual = UnityEngine.Object.FindAnyObjectByType<CreaRiu>();
                    actual.TramAcabat += _ => ++finals;
                    rail = sessio.JugadorActual.GetComponentInParent<SplineAnimate>();
                    rail.NormalizedTime = 0.999f;
                    rail.Play();
                    Seguent(11);
                    break;
                case 11:
                    if (!sessio.PermetControl || SceneManager.GetActiveScene().name != "Cel") return;
                    Exigir(finals == 1 && sessio.Estat.Checkpoint == PuntControl.Cel, "El riu acaba una sola vegada i continua al cel amb CP1, sense declarar victòria");
                    Exigir(UnityEngine.Object.FindObjectsByType<Jugador>().Length == 1, "No queden jugadors duplicats després de les recàrregues");
                    Acabar(true, "Cicle real en Play Mode completat");
                    break;
            }
        }
        catch (Exception ex) { Acabar(false, ex.ToString()); }
    }
    private static void Acabar(bool correcte, string detall)
    {
        acabant = true;
        EditorApplication.update -= Avancar;
        Application.logMessageReceived -= LlegirLog;
        if (teclat != null && teclat.added) InputSystem.RemoveDevice(teclat);
        if (configuracioEntradaOriginal != null) InputSystem.settings = configuracioEntradaOriginal;
        if (configuracioEntradaProva != null) UnityEngine.Object.Destroy(configuracioEntradaProva);
        Directory.CreateDirectory("output/logs");
        string informe = SessionState.GetBool(IniciMenu, false) ? "validacio-menu.json" : "validacio-execucio.json";
        File.WriteAllText("output/logs/" + informe, JsonUtility.ToJson(new Informe
        {
            correcte = correcte, unity = Application.unityVersion,
            plataforma = Application.platform.ToString(), detall = detall,
            comprovacions = comprovacions.ToArray(), incidenciesEditor = incidenciesEditor.ToArray()
        }, true));
        SessionState.SetBool(Activa, false);
        if (Application.isBatchMode)
        {
            SessionState.SetBool(Sortida, true);
            SessionState.SetInt(Sortida + ".codi", correcte ? 0 : 1);
        }
        Debug.Log("Rescue VALIDACIO " + (correcte ? "OK: " : "FALLIDA: ") + detall);
        EditorApplication.ExitPlaymode();
    }
}
