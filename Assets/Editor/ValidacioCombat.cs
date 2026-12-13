using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
public static class ValidacioCombat
{
    private const string Activa = "Rescue.ProvaCombat", Sortida = "Rescue.ProvaCombat.Sortida";
    private static readonly List<string> proves = new List<string>(), incidencies = new List<string>();
    private static int etapa, lasers, explosions, danyDianes, escut;
    private static double esperar, limit;
    private static float temps;
    private static bool acabant;
    private static string error;
    private static Mouse ratoli;
    private static Keyboard teclat;
    private static InputSettings entradaOriginal, entradaProva;
    private static Jugador jugador;
    private static CombatJugador combat;
    private static ObjectesCombat objectes;
    private static Vector2 punter;
    private static Vector3 posicio;
    private static Quaternion rotacioRail;
    private static SalutCombat prima;
    [Serializable] private class Informe
    {
        public bool correcte;
        public string unity, plataforma, detall;
        public string[] comprovacions, incidenciesEditor;
    }
    static ValidacioCombat()
    {
        EditorApplication.playModeStateChanged += CanviMode;
        if (SessionState.GetBool(Activa, false)) Application.logMessageReceived += LlegirLog;
    }
    [MenuItem("Rescue/Validacio/Validar combat en Play Mode")]
    public static void Comencar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ComprovarInventari();
        SessionState.SetBool(Activa, true);
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        EditorApplication.EnterPlaymode();
    }
    private static void ComprovarInventari()
    {
        var estat = new EstatPartida(); estat.NovaPartida(); estat.ComencarTram();
        if (!estat.GastarBomba() || !estat.GastarBomba() || estat.GastarBomba() || estat.Bombes != 0)
            throw new InvalidOperationException("Inventari: consum o límit inferior incorrecte.");
        estat.ReposarBombes(int.MaxValue);
        if (estat.Bombes != estat.MaximBombes || estat.ReposarBombes(1)) throw new InvalidOperationException("Inventari: màxim incorrecte.");
        estat.MillorarLaser(); estat.Pausar();
        if (!estat.LaserDoble || estat.GastarBomba()) throw new InvalidOperationException("Inventari durant pausa.");
        estat.Continuar(); estat.IniciarMort();
        if (estat.LaserDoble || estat.Bombes != 2 || estat.Vides != 2) throw new InvalidOperationException("Recursos després de mort.");
        estat.TornarAlMenu();
        if (estat.Bombes != 0 || estat.LaserDoble) throw new InvalidOperationException("Neteja de menú.");
    }
    private static void CanviMode(PlayModeStateChange mode)
    {
        if (mode == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Activa, false))
        {
            Application.runInBackground = true; etapa = 0;
            limit = EditorApplication.timeSinceStartup + 25;
            Application.logMessageReceived -= LlegirLog;
            Application.logMessageReceived += LlegirLog;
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
        if (stack.Contains("UnityEditor.Search.SearchDatabase") && !stack.Contains("Assets/"))
        { incidencies.Add(text + "\n" + stack); return; }
        if (!acabant && (tipus == LogType.Exception || tipus == LogType.Error || tipus == LogType.Assert)) error = text + "\n" + stack;
    }
    private static void Exigir(bool condicio, string text)
    { if (!condicio) throw new InvalidOperationException(text); proves.Add(text); }
    private static void Seguent(int nova, double pausa = 0)
    { etapa = nova; esperar = EditorApplication.timeSinceStartup + pausa; limit = esperar + 25; }
    private static void Mouse(bool esquerre = false, bool dret = false)
        => InputSystem.QueueStateEvent(ratoli, new MouseState { position = punter }.WithButton(MouseButton.Left, esquerre).WithButton(MouseButton.Right, dret));
    private static void Key(params UnityEngine.InputSystem.Key[] keys) => InputSystem.QueueStateEvent(teclat, new KeyboardState(keys));
    private static void Referencies()
    {
        jugador = SessioPartida.Instancia.JugadorActual; combat = jugador.Combat; objectes = combat.objectes;
    }
    private static SalutCombat Blanc(Vector3 punt, int vida, Vector3 mida)
    {
        GameObject obj = new GameObject("BlancTemporalValidacio"); obj.SetActive(false);
        obj.transform.position = punt;
        SalutCombat salut = obj.AddComponent<SalutCombat>(); salut.vidaMaxima = vida;
        obj.AddComponent<BoxCollider>().size = mida;
        for (int i = 0; i < 2; ++i)
        {
            GameObject fill = new GameObject("Collider" + i); fill.transform.SetParent(obj.transform, false);
            fill.AddComponent<BoxCollider>().size = mida;
        }
        obj.SetActive(true); return salut;
    }
    private static void ProvarProjeccio()
    {
        GameObject prova = new GameObject("CameraProvaFormats");
        Camera cam = prova.AddComponent<Camera>(); cam.CopyFrom(combat.cameraApuntat); cam.enabled = false;
        cam.transform.SetPositionAndRotation(combat.cameraApuntat.transform.position, combat.cameraApuntat.transform.rotation);
        foreach (Vector2 format in new[] { new Vector2(1920, 1080), new Vector2(1280, 1024), new Vector2(2560, 1080) })
        {
            RenderTexture pantalla = new RenderTexture((int)format.x, (int)format.y, 0);
            cam.targetTexture = pantalla; cam.rect = new Rect(0, 0, 1, 1); cam.aspect = format.x / format.y;
            foreach (Vector2 normal in new[] { new Vector2(0.05f, 0.1f), new Vector2(0.5f, 0.5f), new Vector2(0.95f, 0.9f) })
            {
                Vector2 pixel = Vector2.Scale(format, normal);
                Vector3 mon = CombatJugador.ProjectarMira(cam, pixel, jugador.transform.position, 28);
                if (Vector2.Distance(cam.WorldToScreenPoint(mon), pixel) > 0.1f)
                    throw new InvalidOperationException($"Retícula desalineada: format={format}, rect={cam.pixelRect}, pixel={pixel}, retorn={cam.WorldToScreenPoint(mon)}, mon={mon}");
            }
            cam.targetTexture = null; UnityEngine.Object.Destroy(pantalla);
        }
        UnityEngine.Object.Destroy(prova);
        Exigir(true, "Projecció de retícula coherent en 16:9, 5:4 i ultrapanoràmic, centre i extrems");
    }
    private static void Avancar()
    {
        if (!SessionState.GetBool(Activa, false) || !Application.isPlaying) return;
        EditorApplication.QueuePlayerLoopUpdate();
        try
        {
            if (error != null) throw new InvalidOperationException(error);
            double ara = EditorApplication.timeSinceStartup;
            if (ara > limit) throw new TimeoutException("Etapa combat " + etapa);
            if (ara < esperar) return;
            SessioPartida sessio = SessioPartida.Instancia;
            switch (etapa)
            {
                case 0:
                    entradaOriginal = InputSystem.settings; entradaProva = UnityEngine.Object.Instantiate(entradaOriginal);
                    entradaProva.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                    entradaProva.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                    InputSystem.settings = entradaProva;
                    teclat = InputSystem.AddDevice<Keyboard>("CombatTestKeyboard"); ratoli = InputSystem.AddDevice<Mouse>("CombatTestMouse");
                    punter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f); Mouse(true);
                    Button boto = UnityEngine.Object.FindObjectsByType<Button>().First(b => b.name == "PracticaCombat");
                    Exigir(boto.onClick.GetPersistentEventCount() == 1, "Pràctica accessible amb botó de menú connectat");
                    boto.onClick.Invoke(); Seguent(1); break;
                case 1:
                    if (!sessio.PermetControl || sessio.JugadorActual == null) return;
                    Referencies();
                    PracticaCombat camp = UnityEngine.Object.FindAnyObjectByType<PracticaCombat>();
                    if (camp == null || camp.Dianes.Count != 3) return;
                    camp.renovarDianes = false;
                    Exigir(jugador.Combat != null && sessio.Estat.Bombes == 2, "Combat i dues bombes integrats en escena jugable");
                    Exigir(camp.Dianes.All(d => d.GetComponentsInChildren<Collider>().Length == 3), "Dianes reals amb tres colliders cadascuna");
                    Seguent(2, 0.25); break;
                case 2:
                    Exigir(objectes.LasersCreats == 0, "El clic mantingut de començar no dispara en entrar");
                    sessio.SendMessage("OnApplicationFocus", false);
                    Exigir(sessio.PermetControl, "Seleccionar eines de l'Editor no activa la pausa automàtica de l'executable");
                    ProvarProjeccio(); Mouse(); Seguent(3, 0.15); break;
                case 3:
                    SalutCombat diana = UnityEngine.Object.FindAnyObjectByType<PracticaCombat>().Dianes[0];
                    diana.DanyRebut += i => danyDianes += i.Dany;
                    punter = combat.cameraApuntat.WorldToScreenPoint(diana.transform.position);
                    posicio = jugador.transform.localPosition; lasers = objectes.LasersCreats; temps = Time.time;
                    Mouse(true); Key(UnityEngine.InputSystem.Key.D); Seguent(4, 0.42); break;
                case 4:
                    Transform reticula = sessio.transform.Find("InterficieSessio/HUDCombat/Reticula");
                    Exigir(Vector2.Distance(RectTransformUtility.WorldToScreenPoint(null, reticula.position), combat.MiraPantalla) < 1f,
                        "Retícula del Canvas coincideix amb el punt de mira en píxels");
                    Exigir(jugador.transform.localPosition.x > posicio.x + 0.1f && combat.PuntApuntat.x < jugador.transform.position.x,
                        "Apuntar a l'esquerra mentre WASD desplaça el submarí a la dreta");
                    Exigir(danyDianes > 0, "Làser real impacta una diana lateral prima");
                    Exigir(objectes.LasersCreats - lasers >= 2 && objectes.LasersCreats - lasers <= Mathf.CeilToInt((Time.time - temps) / combat.intervalLaser) + 1,
                        "Mantenir clic respecta la cadència del làser");
                    Exigir(jugador.escut == 100, "El làser propi no danya el jugador");
                    Mouse(); Key();
                    SalutCombat centre = UnityEngine.Object.FindAnyObjectByType<PracticaCombat>().Dianes[1];
                    punter = combat.cameraApuntat.WorldToScreenPoint(centre.transform.position);
                    Seguent(5, 0.15); break;
                case 5:
                    explosions = objectes.BombesExplotades; Mouse(false, true); Seguent(6, 0.8); break;
                case 6:
                    Exigir(sessio.Estat.Bombes == 1 && objectes.BombesExplotades == explosions + 1,
                        "Bomba real arriba a la retícula, explota i consumeix una unitat");
                    Exigir(UnityEngine.Object.FindAnyObjectByType<PracticaCombat>().Dianes.All(d => d == null), "Explosió de radi afecta les dianes de la galeria");
                    Seguent(7, 0.3); break;
                case 7:
                    Exigir(sessio.Estat.Bombes == 1, "Mantenir botó dret no consumeix una bomba per frame");
                    Mouse(); Seguent(8, 0.1); break;
                case 8:
                    Mouse(false, true); Seguent(9, 0.8); break;
                case 9:
                    Exigir(sessio.Estat.Bombes == 0 && objectes.BombesExplotades == explosions + 2, "Segona pulsació consumeix l'última bomba");
                    Mouse(); Seguent(10, 0.1); break;
                case 10:
                    Mouse(false, true); Seguent(11, 0.25); break;
                case 11:
                    Exigir(sessio.Estat.Bombes == 0 && objectes.BombesExplotades == explosions + 2, "Sense bombes no hi ha explosió ni inventari negatiu");
                    Mouse();
                    Exigir(objectes.ProjectilsVius == 0, "Els projectils antics caduquen i les bombes es retiren després d'explotar");
                    SalutCombat multi = Blanc(new Vector3(100, 100, 100), 200, Vector3.one);
                    int afectats = objectes.Explosio(multi.transform.position, 2, 20, EquipCombat.Jugador, jugador.gameObject);
                    Exigir(afectats == 1 && multi.Vida == 180, "Àrea sobre tres colliders aplica una sola quantitat de dany a l'entitat");
                    Exigir(combat.ImpacteRecent,"Bomba confirma a la retícula el dany real de l'explosió");
                    Exigir(!multi.RebreImpacte(new ImpacteCombat(30, multi.transform.position, EquipCombat.Hostil, null)) && multi.Vida == 180,
                        "El foc hostil no danya una entitat del mateix equip");
                    Exigir(!jugador.RebreImpacte(new ImpacteCombat(30, jugador.transform.position, EquipCombat.Jugador, null)), "El jugador rebutja foc amic");
                    UnityEngine.Object.Destroy(multi.gameObject);
                    prima = Blanc(combat.cameraApuntat.ViewportToWorldPoint(new Vector3(0.85f, 0.6f, 20)), 200, new Vector3(0.5f, 0.5f, 0.002f));
                    objectes.Disparar(false, combat.sortidaEsquerra.position, prima.transform.position, EquipCombat.Jugador, jugador.gameObject, 20, 2000);
                    Seguent(12, 0.15); break;
                case 12:
                    Exigir(prima.Vida == 180, "Escombratge de projectil a 2000 u/s no travessa una hitbox de 2 mm");
                    UnityEngine.Object.Destroy(prima.gameObject);
                    Exigir(jugador.RebreDany(5, jugador.transform.position), "Fora de proteccions el jugador rep dany");
                    escut = jugador.escut;
                    Exigir(combat.IniciarRoll(1) && !jugador.RebreDany(5, jugador.transform.position), "Roll activa immunitat breu i rebutja dany");
                    Exigir(!combat.IniciarRoll(-1), "No es pot iniciar un segon roll durant el primer");
                    Seguent(13, 0.3); break;
                case 13:
                    Exigir(!combat.ImmuneRoll && !jugador.RebreDany(5, jugador.transform.position),
                        "Acabar immunitat de roll no cancel·la la protecció d'un impacte anterior");
                    Seguent(14, 0.32); break;
                case 14:
                    Exigir(!combat.FentRoll && jugador.RebreDany(5, jugador.transform.position) && jugador.escut == escut - 5,
                        "Després dels temporitzadors torna el dany normal");
                    Seguent(15, 0.7); break;
                case 15:
                    rotacioRail = jugador.transform.parent.rotation;
                    Key(UnityEngine.InputSystem.Key.Q); Seguent(16, 0.1); break;
                case 16:
                    Exigir(combat.FentRoll && combat.ImmuneRoll && !jugador.RebreDany(5, jugador.transform.position), "Q real inicia gir i finestra immune");
                    Exigir(jugador.transform.localRotation == Quaternion.identity && jugador.transform.parent.rotation == rotacioRail
                        && Mathf.Abs(combat.AngleRoll) > 1, "Roll visible separat de hitbox, càmera i raíl");
                    Exigir(combat.sortidaEsquerra.IsChildOf(jugador.Visual) && combat.sortidaDreta.IsChildOf(jugador.Visual),
                        "Canons i malla comparteixen el mateix pivot visual durant el roll");
                    Seguent(17, 0.19); break;
                case 17:
                    Exigir(combat.FentRoll && !combat.ImmuneRoll && jugador.RebreDany(5, jugador.transform.position), "La immunitat acaba abans que el gir visual");
                    Seguent(18, 0.5); break;
                case 18:
                    Exigir(!combat.FentRoll, "Mantenir Q no encadena girs ni immunitat permanent"); Key();
                    Exigir(combat.MillorarLaser() && !combat.MillorarLaser(), "Operació de millora única activa làser doble");
                    lasers = objectes.LasersCreats; Mouse(true); Seguent(19, 0.08); break;
                case 19:
                    Exigir(objectes.LasersCreats == lasers + 2, "Làser millorat crea dos projectils per tret");
                    Key(UnityEngine.InputSystem.Key.Escape); Seguent(20, 0.1); break;
                case 20:
                    Exigir(sessio.Estat.Fase == FasePartida.Pausa && Time.timeScale == 0 && sessio.Estat.LaserDoble, "Pausa conserva millora i atura el combat");
                    lasers = objectes.LasersCreats; Key(); sessio.Continuar(); Seguent(21, 0.25); break;
                case 21:
                    Exigir(objectes.LasersCreats == lasers, "Continuar amb clic mantingut exigeix alliberar abans de disparar");
                    Mouse(); Seguent(22, 0.12); break;
                case 22:
                    Mouse(true); Seguent(23, 0.08); break;
                case 23:
                    Exigir(objectes.ProjectilsVius > 0, "Disparar torna a funcionar després d'alliberar el clic");
                    jugador.SendMessage("ProvarMort");
                    Exigir(sessio.Estat.Vides == 2 && !sessio.Estat.LaserDoble && sessio.Estat.Bombes == 2,
                        "Morir perd làser doble i restaura dues bombes, sense reposar vides");
                    Exigir(objectes.ProjectilsVius == 0, "Mort retira immediatament projectils actius");
                    Seguent(24); break;
                case 24:
                    if (!sessio.PermetControl || sessio.JugadorActual == null || sessio.JugadorActual == jugador) return;
                    Referencies(); Seguent(25, 0.2); break;
                case 25:
                    Exigir(SceneManager.GetActiveScene().name == "PracticaCombat" && jugador.escut == 100 && sessio.Estat.Bombes == 2,
                        "Reaparició reconstrueix pràctica i recursos correctes");
                    Exigir(objectes.LasersCreats == 0, "Reaparèixer amb clic mantingut no dispara automàticament");
                    Exigir(UnityEngine.Object.FindObjectsByType<CombatJugador>().Length == 1, "Cap controlador ni acció de combat duplicats després de recarregar");
                    sessio.IniciarNovaPartida(); Seguent(26); break;
                case 26:
                    if (!sessio.PermetControl || sessio.JugadorActual == null || sessio.JugadorActual == jugador) return;
                    Referencies();
                    Exigir(sessio.Estat.Vides == 3 && sessio.Estat.Bombes == 2 && !sessio.Estat.LaserDoble, "Nova partida crea inventari inicial net");
                    sessio.TornarAlMenu(); Seguent(27); break;
                case 27:
                    if (SceneManager.GetActiveScene().name != "MainMenu" || sessio.Carregant) return;
                    Exigir(UnityEngine.Object.FindObjectsByType<ProjectilCombat>().Length == 0
                        && UnityEngine.Object.FindObjectsByType<ObjectesCombat>().Length == 0,
                        "Tornar al menú elimina projectils, efectes i àudio de combat d'escena");
                    Acabar(true, "Combat real en Play Mode completat"); break;
            }
        }
        catch (Exception ex) { Acabar(false, "Etapa " + etapa + ": " + ex); }
    }
    private static void Acabar(bool correcte, string detall)
    {
        acabant = true; EditorApplication.update -= Avancar; Application.logMessageReceived -= LlegirLog;
        if (ratoli != null && ratoli.added) InputSystem.RemoveDevice(ratoli);
        if (teclat != null && teclat.added) InputSystem.RemoveDevice(teclat);
        if (entradaOriginal != null) InputSystem.settings = entradaOriginal;
        if (entradaProva != null) UnityEngine.Object.Destroy(entradaProva);
        Directory.CreateDirectory("output/logs");
        File.WriteAllText("output/logs/validacio-combat.json", JsonUtility.ToJson(new Informe
        { correcte = correcte, unity = Application.unityVersion, plataforma = Application.platform.ToString(), detall = detall,
            comprovacions = proves.ToArray(), incidenciesEditor = incidencies.ToArray() }, true));
        SessionState.SetBool(Activa, false);
        if (Application.isBatchMode) { SessionState.SetBool(Sortida, true); SessionState.SetInt(Sortida + ".codi", correcte ? 0 : 1); }
        Debug.Log("Rescue COMBAT " + (correcte ? "OK: " : "FALLIDA: ") + detall);
        EditorApplication.ExitPlaymode();
    }
}
