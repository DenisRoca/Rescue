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
public static class ValidacioNivell
{
    private const string Activa = "Rescue.ProvaNivell", Sortida = "Rescue.ProvaNivell.Sortida";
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
    static ValidacioNivell()
    {
        EditorApplication.playModeStateChanged += CanviMode;
        if (SessionState.GetBool(Activa, false)) Application.logMessageReceived += LlegirLog;
    }
    [MenuItem("Rescue/Validacio/Validar nivell vehicles i checkpoints")]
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
            limit = EditorApplication.timeSinceStartup + 420;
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
    private static bool Solapa(Collider jugador, Vector3 pos, Quaternion rot, Collider altre)
        => Physics.ComputePenetration(jugador, pos, rot, altre, altre.transform.position, altre.transform.rotation, out _, out _);
    private static Jugador Jugador => SessioPartida.Instancia.JugadorActual;
    private static IEnumerator Tecla(Key key)
    {
        InputSystem.QueueStateEvent(teclat, new KeyboardState(key));
        yield return null; yield return null;
        InputSystem.QueueStateEvent(teclat, new KeyboardState());
        yield return null;
    }
    private static IEnumerator Destinacio(string escena)
    {
        yield return Esperar(() => SceneManager.GetActiveScene().name == escena
            && SessioPartida.Instancia.PermetControl && Jugador != null, "Entrada a " + escena, 25);
        InputSystem.QueueStateEvent(ratoli, new MouseState { position = new Vector2(Screen.width / 2f, Screen.height / 2f) });
        yield return null;
        Exigir(Time.timeScale == 1 && !AudioListener.pause, escena + ": temps i àudio restaurats");
        Exigir(UnityEngine.Object.FindObjectsByType<Jugador>().Length == 1 && UnityEngine.Object.FindObjectsByType<SessioPartida>().Length == 1
            && UnityEngine.Object.FindObjectsByType<ObjectesCombat>().Length == 1, escena + ": un jugador, una sessió i un contenidor de combat");
        Exigir(UnityEngine.Object.FindObjectsByType<AudioSource>().Count(a => a.clip != null && a.clip.name == "Mesmerizing Galaxy Loop") == 1,
            escena + ": una sola font de música de fons");
    }
    private static void Capturar(string nom)
    {
        Camera camera = Jugador.Combat.cameraApuntat;
        var rt = new RenderTexture(1280, 720, 24); rt.Create();
        var anterior = RenderTexture.active;
        var textura = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        try
        {
            UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,
                new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest { destination = rt });
            RenderTexture.active = rt; textura.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); textura.Apply();
            Directory.CreateDirectory("output/captures");
            File.WriteAllBytes("output/captures/" + nom + ".png", textura.EncodeToPNG());
        }
        finally { RenderTexture.active = anterior; rt.Release(); UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(textura); }
    }
    private static IEnumerator ComprovarVehicle(string model)
    {
        Jugador jugador = Jugador; Transform visual = jugador.Visual;
        var malles = visual.GetComponentsInChildren<MeshFilter>();
        Exigir(malles.Any(m => AssetDatabase.GetAssetPath(m.sharedMesh) == "Assets/Models/" + model + ".obj"), model + ": model original present");
        Transform forma = visual.Find(model == "pla" ? "Avio" : "NauEspacial");
        VisualVehicle ancoratges = forma.GetComponent<VisualVehicle>();
        Exigir(ancoratges != null && ancoratges.cabina != null && ancoratges.motors.Length == 2
            && ancoratges.canoEsquerre == jugador.Combat.sortidaEsquerra && ancoratges.canoDret == jugador.Combat.sortidaDreta,
            model + ": prefab visual canònic amb cabina, dos motors i sortides reals");
        var rend = forma.Find("ModelClasse").GetComponentsInChildren<Renderer>();
        Bounds limits = new Bounds(visual.InverseTransformPoint(rend[0].bounds.center), Vector3.zero);
        foreach (Renderer r in rend) limits.Encapsulate(visual.InverseTransformPoint(r.bounds.center));
        Exigir(limits.center.magnitude < 0.06f && forma.GetComponentsInChildren<Renderer>().All(r => r.sharedMaterials.All(m => m != null && m.shader != null
            && m.shader.name != "Hidden/InternalErrorShader")), model + ": centre corregit i materials vàlids");
        Exigir(jugador.GetComponent<BoxCollider>().size == new Vector3(0.7f, 0.9f, 1f)
            && jugador.Combat.sortidaEsquerra.IsChildOf(visual) && jugador.Combat.sortidaDreta.IsChildOf(visual), model + ": hitbox comuna i canons units al visual");
        SplineAnimate rail = jugador.GetComponentInParent<SplineAnimate>(); rail.Pause(); rail.enabled = false;
        InputSystem.QueueStateEvent(teclat, new KeyboardState(Key.D));
        yield return new WaitForSeconds(0.2f);
        InputSystem.QueueStateEvent(teclat, new KeyboardState());
        Exigir(jugador.transform.localPosition.x > 0.3f && jugador.transform.localPosition.x <= jugador.maxHoritzontalPos, model + ": WASD real conserva direcció i límits");
        jugador.transform.localPosition = Vector3.zero;
        int lasers = jugador.Combat.objectes.LasersCreats;
        yield return new WaitForSeconds(0.1f);
        InputSystem.QueueStateEvent(ratoli, new MouseState { position = new Vector2(Screen.width / 2f, Screen.height / 2f) }.WithButton(MouseButton.Left));
        yield return new WaitForSeconds(0.4f);
        InputSystem.QueueStateEvent(ratoli, new MouseState { position = new Vector2(Screen.width / 2f, Screen.height / 2f) });
        Exigir(jugador.Combat.objectes.LasersCreats >= lasers + 2, model + ": clic real dispara amb el mateix combat");
        Vector3 camera = jugador.Combat.cameraApuntat.transform.localPosition;
        yield return Tecla(Key.Q); yield return new WaitForSeconds(0.06f);
        Exigir(jugador.Combat.FentRoll && jugador.Combat.ImmuneRoll && jugador.Combat.cameraApuntat.transform.localPosition == camera,
            model + ": roll real i càmera independent del gir visual");
        yield return new WaitForSeconds(0.65f);
        Capturar(model + "-vehicle");
        // La prova del patró usa el seqüenciador real, amb progrés controlat.
        var seq = UnityEngine.Object.FindAnyObjectByType<SequenciaRiu>();
        float patro = seq.onades.First(o => o.prefab.tipus == TipusEnemic.Patruller).progres;
        rail.enabled = true; rail.NormalizedTime = patro + 0.005f; rail.Play();
        yield return null; yield return null; rail.Pause(); rail.enabled = false;
        yield return new WaitForSeconds(0.3f);
        Exigir(UnityEngine.Object.FindObjectsByType<Enemic>().Any(e => e.tipus == TipusEnemic.Patruller), model + ": enemics reals distribuïts al nou entorn");
        Capturar(model + "-enemics");
        foreach (GameObject prefab in seq.riu.obstaclePrefabs)
        {
            GameObject obstacle = UnityEngine.Object.Instantiate(prefab, rail.transform.TransformPoint(new Vector3(0, 0, -16)), rail.transform.rotation);
            Physics.SyncTransforms();var pas=obstacle.GetComponent<MarcPas>();
            if(pas!=null)
            {
                Vector3 centre=pas.CentreMon;var cols=obstacle.GetComponentsInChildren<Collider>();
                Exigir(!cols.Any(c=>Solapa(jugador.GetComponent<Collider>(),centre,obstacle.transform.rotation,c))
                    &&cols.Any(c=>Solapa(jugador.GetComponent<Collider>(),centre+obstacle.transform.right*(pas.obertura.x/2+.3f),obstacle.transform.rotation,c)),
                    model+": centre de l'obertura lliure i marc físic real "+prefab.name);
            }
            else
            {
                Collider col=obstacle.GetComponent<Collider>();Vector3 segura=rail.transform.TransformPoint(new Vector3(-2,0,0));
                Exigir(Solapa(jugador.GetComponent<Collider>(),rail.transform.position,rail.transform.rotation,col)
                    &&!Solapa(jugador.GetComponent<Collider>(),segura,rail.transform.rotation,col),model+": obstacle lateral amb espai segur "+prefab.name);
            }
            UnityEngine.Object.Destroy(obstacle);
        }
    }
    private static IEnumerator Provar()
    {
        SessioPartida sessio = SessioPartida.Instancia;
        yield return Esperar(() => !sessio.Carregant && sessio.Estat.Fase == FasePartida.Menu, "Menú inicial");
        entradaOriginal = InputSystem.settings; entradaProva = UnityEngine.Object.Instantiate(entradaOriginal);
        entradaProva.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        entradaProva.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings = entradaProva; teclat = InputSystem.AddDevice<Keyboard>("NivellTestKeyboard"); ratoli = InputSystem.AddDevice<Mouse>("NivellTestMouse");
        yield return Tecla(Key.Digit0); yield return Destinacio("Riu");
        Exigir(sessio.Estat.Checkpoint == PuntControl.Inici && sessio.Estat.Vides == 3 && Jugador.escut == 100, "Accés 0 des del menú crea estat complet");
        yield return new WaitForSeconds(1.05f);
        Jugador.RebreDany(27, Jugador.transform.position); sessio.Estat.GastarBomba(); sessio.Estat.MillorarLaser();
        int escut = Jugador.escut; Capturar("riu-inici");
        var rail = Jugador.GetComponentInParent<SplineAnimate>(); rail.NormalizedTime = 0.999f; rail.Play();
        yield return Destinacio("Cel");
        Exigir(escut == 73 && Jugador.escut == escut && sessio.Estat.Vides == 3 && sessio.Estat.Bombes == 1 && sessio.Estat.LaserDoble,
            "Canvi normal submarí a avió conserva escut, vides, bombes i millora");
        Exigir(sessio.Estat.Checkpoint == PuntControl.Cel, "Entrada normal al cel activa CP1");
        yield return ComprovarVehicle("pla");
        Jugador antic = Jugador; Jugador.SendMessage("ProvarMort");
        yield return Esperar(() => sessio.PermetControl && Jugador != null && Jugador != antic, "Mort al cel i reaparició", 25);
        Exigir(SceneManager.GetActiveScene().name == "Cel" && sessio.Estat.Vides == 2 && sessio.Estat.Checkpoint == PuntControl.Cel
            && Jugador.escut == 100 && sessio.Estat.Bombes == 2 && !sessio.Estat.LaserDoble, "Mort després de CP1 torna al cel, perd una vida i restaura recursos");
        yield return new WaitForSeconds(1.05f);
        Jugador.RebreDany(44, Jugador.transform.position); sessio.Estat.GastarBomba(); sessio.Estat.GastarBomba(); sessio.Estat.MillorarLaser();
        rail = Jugador.GetComponentInParent<SplineAnimate>(); rail.NormalizedTime = 0.999f; rail.Play();
        yield return Destinacio("Espai");
        Exigir(Jugador.escut == 56 && sessio.Estat.Vides == 2 && sessio.Estat.Bombes == 0 && sessio.Estat.LaserDoble,
            "Canvi normal avió a nau conserva recursos inclosa munició zero");
        Exigir(sessio.Estat.Checkpoint == PuntControl.Espai, "Entrada normal a espai activa CP2");
        yield return ComprovarVehicle("spa");
        antic = Jugador; Jugador.SendMessage("ProvarMort");
        yield return Esperar(() => sessio.PermetControl && Jugador != null && Jugador != antic, "Mort a espai", 25);
        Exigir(SceneManager.GetActiveScene().name == "Espai" && sessio.Estat.Vides == 1 && sessio.Estat.Checkpoint == PuntControl.Espai
            && Jugador.escut == 100 && !sessio.Estat.LaserDoble && sessio.Estat.Bombes == 2, "Mort després de CP2 torna a espai sense reiniciar vides");
        yield return Tecla(Key.Escape);
        Exigir(sessio.Estat.Fase == FasePartida.Pausa && Time.timeScale == 0, "Pausa real abans de saltar");
        yield return Tecla(Key.Digit3); yield return Destinacio("PlanetaBoss");
        Exigir(sessio.Estat.Checkpoint == PuntControl.Espai && sessio.Estat.Vides == 3 && Jugador.escut == 100 && sessio.Estat.Bombes == 2 && !sessio.Estat.LaserDoble,
            "Accés 3 des de pausa crea arena amb recursos bàsics i CP2, sense tercer checkpoint");
        Exigir(!Jugador.GetComponentInParent<SplineAnimate>().enabled && sessio.Estat.Fase == FasePartida.Jugant && sessio.BossActual != null,
            "Arena atura avanç i inicia el boss sense declarar victòria");
        Capturar("planeta-arribada");
        antic = Jugador; Jugador.SendMessage("ProvarMort");
        yield return Destinacio("Espai");
        Exigir(sessio.Estat.Vides == 2 && Jugador != antic && sessio.Estat.Checkpoint == PuntControl.Espai,
            "Mort a l'arena torna a CP2 i consumeix una sola vida");
        Jugador.SendMessage("ProvarMort");
        yield return Tecla(Key.Digit0); yield return Destinacio("Riu");
        yield return new WaitForSeconds(1.2f);
        Exigir(sessio.Estat.Vides == 3 && sessio.Estat.Checkpoint == PuntControl.Inici && SceneManager.GetActiveScene().name == "Riu",
            "Accés durant mort cancel·la la seqüència antiga sense càrrega tardana");
        yield return Tecla(Key.Digit1); yield return Tecla(Key.Digit2); yield return Tecla(Key.Digit3);
        yield return Destinacio("PlanetaBoss"); yield return new WaitForSeconds(0.5f);
        Exigir(SceneManager.GetActiveScene().name == "PlanetaBoss" && UnityEngine.Object.FindObjectsByType<SequenciaRiu>().Length == 1
            && UnityEngine.Object.FindObjectsByType<ProjectilCombat>().Length == 0, "Accessos repetits durant càrrega: últim destí, seqüència única i cap projectil anterior");
        yield return Tecla(Key.Digit1); yield return Destinacio("Cel");
        Exigir(sessio.Estat.Checkpoint == PuntControl.Cel && sessio.Estat.Vides == 3, "Accés 1 reconstrueix CP1 independentment del progrés anterior");
        yield return Tecla(Key.Digit2); yield return Destinacio("Espai");
        Exigir(sessio.Estat.Checkpoint == PuntControl.Espai && sessio.Estat.Vides == 3, "Accés 2 reconstrueix CP2 independentment del progrés anterior");

        // Recorregut automàtic complet amb teclat/ratolí: sense curar ni saltar progrés.
        yield return Tecla(Key.Digit0); yield return Destinacio("Riu");
        etapa = "Recorregut complet automàtic";
        var durades = new Dictionary<string, float>(); var onades = new Dictionary<string, int>();
        string registrada = ""; float limitReal = Time.realtimeSinceStartup + 155;
        while (SceneManager.GetActiveScene().name != "PlanetaBoss" || !sessio.PermetControl)
        {
            if (Time.realtimeSinceStartup > limitReal) throw new TimeoutException("Recorregut complet");
            string escena = SceneManager.GetActiveScene().name;
            if (sessio.PermetControl && Jugador != null)
            {
                if (escena != registrada)
                {
                    registrada = escena;
                    CreaRiu cami = UnityEngine.Object.FindAnyObjectByType<CreaRiu>();
                    SequenciaRiu seq = UnityEngine.Object.FindAnyObjectByType<SequenciaRiu>();
                    float inici = Time.time; string nom = escena;
                    cami.TramAcabat += _ => { durades[nom] = Time.time - inici; onades[nom] = seq.OnadesIniciades; };
                }
                Time.timeScale = 4;
            }
            PilotProvaTrams.Actualitzar(teclat, ratoli);
            yield return null;
        }
        Time.timeScale = 1;
        foreach (var parella in new[] { ("Riu", 100f, 19), ("Cel", 100f, 25), ("Espai", 80f, 22) })
        {
            Exigir(durades.ContainsKey(parella.Item1) && Mathf.Abs(durades[parella.Item1] - parella.Item2) < 1f,
                parella.Item1 + ": durada de joc mesurada automàticament " + (durades.ContainsKey(parella.Item1) ? durades[parella.Item1].ToString("F2") : "absent") + " s");
            Exigir(onades[parella.Item1] == parella.Item3, parella.Item1 + ": totes les onades apareixen en recorregut sense salts");
        }
        Exigir(sessio.Estat.Vides == 3 && sessio.Estat.Checkpoint == PuntControl.Espai && sessio.Estat.Fase == FasePartida.Jugant,
            "Recorregut continu Riu-Cel-Espai-arena amb teclat/ratolí, sense curació, salts ni eines d'aparició");
        yield return PilotProvaBoss.Vencer(teclat, ratoli);
        Exigir(sessio.Estat.Fase == FasePartida.Victoria && sessio.BossActual.Salut.Destruit,
            "Recorregut complet de principi a victòria: boss vençut amb armes reals en " + PilotProvaBoss.DuradaUltimCombat.ToString("F2") + " s de combat");
        sessio.TornarAlMenu();
        yield return Esperar(() => SceneManager.GetActiveScene().name == "MainMenu" && !sessio.Carregant, "Neteja final", 25);
        Exigir(UnityEngine.Object.FindObjectsByType<Jugador>().Length == 0 && UnityEngine.Object.FindObjectsByType<Enemic>().Length == 0
            && UnityEngine.Object.FindObjectsByType<ProjectilCombat>().Length == 0 && UnityEngine.Object.FindObjectsByType<RecollibleCombat>().Length == 0,
            "Menú final sense jugadors, amenaces o recompenses dels trams anteriors");
        Acabar(true, "Nivell, recursos, vehicles, checkpoints i accessos comprovats");
    }
    private static void Acabar(bool correcte, string detall)
    {
        acabant = true; EditorApplication.update -= Bucle; Application.logMessageReceived -= LlegirLog;
        if (teclat != null && teclat.added) InputSystem.RemoveDevice(teclat);
        if (ratoli != null && ratoli.added) InputSystem.RemoveDevice(ratoli);
        if (entradaOriginal != null) InputSystem.settings = entradaOriginal;
        if (entradaProva != null) UnityEngine.Object.Destroy(entradaProva);
        Directory.CreateDirectory("output/logs");
        File.WriteAllText("output/logs/validacio-nivell.json", JsonUtility.ToJson(new Informe { correcte = correcte, unity = Application.unityVersion,
            plataforma = Application.platform.ToString(), detall = detall, comprovacions = proves.ToArray(), incidenciesEditor = incidencies.ToArray() }, true));
        SessionState.SetBool(Activa, false);
        if (Application.isBatchMode) { SessionState.SetBool(Sortida, true); SessionState.SetInt(Sortida + ".codi", correcte ? 0 : 1); }
        Debug.Log("Rescue NIVELL " + (correcte ? "OK: " : "FALLIDA: ") + detall);
        EditorApplication.ExitPlaymode();
    }
}
