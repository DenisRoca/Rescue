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
public static class ValidacioBoss
{
    private const string Activa = "Rescue.ProvaBoss", Sortida = "Rescue.ProvaBoss.Sortida";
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
    static ValidacioBoss()
    {
        EditorApplication.playModeStateChanged += CanviMode;
        if (SessionState.GetBool(Activa, false)) Application.logMessageReceived += LlegirLog;
    }
    [MenuItem("Rescue/Validacio/Validar boss victoria i pantalles")]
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
        Camera camera = Jugador.Combat.cameraApuntat;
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
    private static bool Solapa(Vector3 pos, Collider feix)
    {
        Collider player = Jugador.GetComponent<Collider>();
        return Physics.ComputePenetration(player, pos, player.transform.rotation, feix, feix.transform.position, feix.transform.rotation, out _, out _);
    }
    private static IEnumerator Provar()
    {
        SessioPartida sessio = SessioPartida.Instancia;
        yield return Esperar(() => !sessio.Carregant && sessio.Estat.Fase == FasePartida.Menu, "Menú inicial");
        entradaOriginal = InputSystem.settings; entradaProva = UnityEngine.Object.Instantiate(entradaOriginal);
        entradaProva.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        entradaProva.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings = entradaProva; teclat = InputSystem.AddDevice<Keyboard>("BossTestKeyboard"); ratoli = InputSystem.AddDevice<Mouse>("BossTestMouse");
        MenuPrincipal menu = UnityEngine.Object.FindAnyObjectByType<MenuPrincipal>();
        Exigir(menu != null && menu.inici.activeSelf && !menu.credits.activeSelf && !menu.ajuda.activeSelf, "Menú inicial mostra opcions i amaga ajuda/crèdits");
        yield return Tecla(Key.DownArrow);
        yield return Tecla(Key.DownArrow);
        Exigir(UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject == menu.inici.transform.Find("Ajuda").gameObject,
            "Dues pulsacions de fletxa seleccionen ajuda sense saltar opcions");
        menu.MostrarInici();
        menu.inici.transform.Find("Credits").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        Exigir(menu.credits.activeSelf && !menu.inici.activeSelf && menu.credits.GetComponentInChildren<TMPro.TMP_Text>().text == "CRÈDITS", "Botó real de crèdits connectat");
        string text = string.Join(" ", menu.credits.GetComponentsInChildren<TMPro.TMP_Text>().Select(t => t.text));
        Exigir(text.Contains("Adam Ziani Hassun") && text.Contains("Denis Roca Socias") && text.Contains("Kevin MacLeod") && text.Contains("CC BY 4.0"), "Crèdits amb integrants confirmats i atribució musical");
        yield return Tecla(Key.Escape);
        Exigir(menu.inici.activeSelf && !menu.credits.activeSelf, "Escape torna dels crèdits al menú");
        menu.inici.transform.Find("Ajuda").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        Exigir(menu.ajuda.activeSelf, "Botó real d'ajuda connectat");
        menu.tornarAjuda.onClick.Invoke();
        Exigir(menu.inici.activeSelf && !menu.ajuda.activeSelf, "Tornar de l'ajuda conserva el menú usable");
        yield return Tecla(Key.Digit3); yield return Destinacio("PlanetaBoss");
        Exigir(Boss != null && Boss.Salut.Vida == 4000 && sessio.Estat.Checkpoint == PuntControl.Espai && sessio.Estat.Vides == 3, "Accés 3 crea un únic boss complet i CP2");
        Exigir(!Boss.Salut.RebreImpacte(new ImpacteCombat(20, Boss.nucli.position, EquipCombat.Jugador, Jugador.gameObject)), "Presentació no admet impactes prematurs");
        sessio.AcabarTram();
        Exigir(sessio.Estat.Fase == FasePartida.Jugant && !sessio.FinalitzarBoss(Boss), "Arribar al planeta o cridar fi de tram no dona victòria amb boss viu");
        yield return Esperar(() => Boss.Fase == FaseBoss.AvisRafega, "Avís de ràfega");
        Vector3 objectiu = Boss.PuntFixat;
        Jugador.transform.localPosition = new Vector3(2.2f, 0, 0);
        yield return Tecla(Key.Escape);
        Vector3 pos = Boss.transform.position; int trets = Boss.TretsEmesos;
        yield return new WaitForSecondsRealtime(0.25f);
        Exigir(sessio.Estat.Fase == FasePartida.Pausa && Boss.transform.position == pos && Boss.TretsEmesos == trets, "Pausa congela boss i atacs");
        sessio.Continuar(); yield return null;
        Exigir(Boss.PuntFixat == objectiu && Boss.avis.enabled, "Ràfega fixa objectiu després de l'avís sense perseguir");
        yield return Esperar(() => Boss.TretsEmesos >= 3, "Ràfega real"); yield return new WaitForSeconds(1.25f);
        Exigir(Jugador.escut == 100 && Boss.TretsEmesos >= 3, "Ràfega real es pot esquivar lateralment");
        yield return Esperar(() => Boss.Salut.AdmetDany, "Nucli obert");
        int vida = Boss.Salut.Vida;
        Jugador.Combat.objectes.Explosio(Boss.nucli.position, 4.5f, 80, EquipCombat.Jugador, Jugador.gameObject);
        Exigir(Boss.Salut.Vida == vida - 80, "Bomba amb diversos colliders del nucli aplica 80 una sola vegada");
        vida = Boss.Salut.Vida;
        var armadura = Boss.GetComponentInChildren<EscutBoss>();
        Exigir(!armadura.RebreImpacte(new ImpacteCombat(999, armadura.transform.position, EquipCombat.Jugador, Jugador.gameObject)) && Boss.Salut.Vida == vida,
            "Cuirassa separada absorbeix impactes sense reduir la vida del nucli");
        yield return Esperar(() => Boss.Fase == FaseBoss.AvisBarrido, "Avís d'escombrat");
        Exigir(!Boss.feix.Actiu && !Boss.Salut.AdmetDany && Boss.feix.guia.enabled,
            "Feix anticipat sense dany, amb guia d'altura i nucli tancat");
        int escut = Jugador.escut;
        Exigir(!Boss.feix.IntentarImpacte(Jugador,18,Boss.gameObject) && Jugador.escut==escut,"Avís no aplica dany");
        Jugador.transform.localPosition = new Vector3(0, Boss.AlturaFeix>=0?-1.15f:1.15f, 0);
        yield return ValidacioPresentacio.Capturar("avis",1280,720,"6e");
        yield return Esperar(() => Boss.Fase == FaseBoss.Barrido, "Feix actiu");
        yield return new WaitForSeconds(.25f);
        var frameFeix=Jugador.transform.parent;
        Vector3 oLocal=frameFeix.InverseTransformPoint(Boss.feix.Origen),dLocal=frameFeix.InverseTransformPoint(Boss.feix.Desti);
        Vector3 centreLocal=Vector3.Lerp(oLocal,dLocal,-oLocal.z/(dLocal.z-oLocal.z));
        Exigir(Solapa(frameFeix.TransformPoint(centreLocal+Vector3.up*.55f),Boss.feix.volum)
            &&!Solapa(frameFeix.TransformPoint(centreLocal+Vector3.up*.75f),Boss.feix.volum),
            "Vora física estreta: hitbox real a 0,55 m toca, a 0,75 m no toca");
        Exigir(Vector3.Distance(Boss.feix.centre.GetPosition(0),Boss.feix.Origen)<.001f
            &&Vector3.Distance(Boss.feix.centre.GetPosition(1),Boss.feix.Desti)<.001f
            &&Mathf.Abs(Boss.feix.centre.startWidth-2*Boss.feix.volum.radius)<.001f,
            "Origen, extrems i diàmetre lluminós coincideixen amb la càpsula física");
        int idPasse=Boss.feix.Passada;
        Exigir(Jugador.escut==escut && Boss.feix.Actiu,"Fora del gruix del feix no hi ha dany");
        yield return Tecla(Key.Escape);
        Vector3 iniciFeix=Boss.feix.Origen, finalFeix=Boss.feix.Desti;
        yield return new WaitForSecondsRealtime(.15f);
        Exigir(Boss.feix.Origen==iniciFeix&&Boss.feix.Desti==finalFeix&&AudioListener.pause,"Pausa congela geometria i àudio del feix");
        int lasers=Jugador.Combat.objectes.LasersCreats;
        InputSystem.QueueStateEvent(ratoli,new MouseState{position=new Vector2(2,2)}.WithButton(MouseButton.Left));
        sessio.Continuar(); yield return new WaitForSeconds(.15f);
        Exigir(Boss.Fase==FaseBoss.AvisBarrido&&!Boss.feix.Actiu&&Boss.feix.Passada==idPasse&&Jugador.Combat.objectes.LasersCreats==lasers,
            "Continuar reavisa el feix i no arrossega el clic al làser");
        InputSystem.QueueStateEvent(ratoli,new MouseState{position=new Vector2(2,2)});
        yield return Esperar(()=>Boss.Fase==FaseBoss.Barrido,"Feix després de continuar");
        Vector2 velocitat=Jugador.VelocitatLocal;
        Jugador.transform.localPosition=new Vector3(Boss.XFeix,Boss.AlturaFeix,0);
        Physics.SyncTransforms(); Boss.feix.IntentarImpacte(Jugador,18,Boss.gameObject);
        Exigir(Jugador.escut==escut-18 && Boss.feix.ImpacteConsumit && Jugador.VelocitatLocal==velocitat,
            "Contacte físic real: 18 per passe sense empenta artificial");
        var doble=Jugador.gameObject.AddComponent<BoxCollider>();doble.size=new Vector3(.7f,.9f,1);
        float finsContacte=Time.time+.65f,properaFoto=0;int foto=0;
        while(Time.time<finsContacte)
        {
            Jugador.transform.localPosition=new Vector3(Boss.XFeix,Boss.AlturaFeix,0);
            if(Time.time>=properaFoto){properaFoto=Time.time+1f/12;yield return ValidacioPresentacio.Capturar("contacte-"+(foto++).ToString("D3"),1280,720,"6e");}
            yield return null;
        }
        UnityEngine.Object.Destroy(doble);
        Exigir(Jugador.escut==escut-18,"Mantenir contacte amb dues hitboxes més de 0,5 s no repeteix el cop");
        yield return ValidacioPresentacio.Capturar("impacte",1280,720,"6e");
        yield return Tecla(Key.W);float fiEscape=Time.time+.3f;
        InputSystem.QueueStateEvent(teclat,new KeyboardState(Key.W));
        foto=0;properaFoto=0;
        while(Time.time<fiEscape)
        {
            if(Time.time>=properaFoto){properaFoto=Time.time+1f/12;yield return ValidacioPresentacio.Capturar("escape-"+(foto++).ToString("D3"),1280,720,"6e");}
            yield return null;
        }
        InputSystem.QueueStateEvent(teclat,new KeyboardState());
        Exigir(Jugador.transform.localPosition.y>Boss.AlturaFeix+.5f,"W permet sortir físicament del feix després del cop");
        yield return Esperar(()=>Boss.Fase==FaseBoss.Descans,"Recuperació del feix");
        // Fixture de contacte amb el mateix prefab; el combat x1 posterior no altera posicions/salut.
        var fixture=UnityEngine.Object.Instantiate(Boss.feix);fixture.Ocultar();
        Transform marc=Jugador.transform.parent;
        void ApuntarFixture(bool actiu)
        {
            Vector3 p=Jugador.transform.position;
            fixture.Presentar(p+marc.forward*10,p-marc.forward,marc,Jugador.transform.localPosition.y,actiu,1);
            Physics.SyncTransforms();
        }
        fixture.IniciarPassada();ApuntarFixture(true);
        Exigir(Jugador.Combat.IniciarRoll(1)&&Jugador.Combat.ImmuneRoll,"Roll activa finestra real de protecció");
        escut=Jugador.escut;
        Exigir(!fixture.IntentarImpacte(Jugador,18,Boss.gameObject)&&!fixture.ImpacteConsumit&&Jugador.escut==escut,
            "Roll rebutja el contacte sense consumir l'impacte del passe");
        yield return new WaitForSeconds(.24f);ApuntarFixture(true);
        Exigir(fixture.IntentarImpacte(Jugador,18,Boss.gameObject)&&Jugador.escut==escut-18,
            "Acabada la immunitat del roll, el mateix passe pot causar dany");
        fixture.IniciarPassada();ApuntarFixture(true);
        Exigir(!fixture.IntentarImpacte(Jugador,18,Boss.gameObject)&&!fixture.ImpacteConsumit,"Protecció postimpacte tampoc consumeix el passe nou");
        yield return new WaitForSeconds(.55f);ApuntarFixture(true);
        Exigir(fixture.IntentarImpacte(Jugador,18,Boss.gameObject)&&Jugador.escut==escut-36,"Un passe següent pot tornar a fer 18 de dany");
        Exigir(DanyCombat.Receptor(fixture.volum).Equip==EquipCombat.Neutral&&!DanyCombat.Solid(fixture.volum),"El volum del feix no es converteix en nucli ni barrera per als projectils");
        fixture.Ocultar();UnityEngine.Object.Destroy(fixture.gameObject);
        Jugador.SendMessage("ProvarMort"); yield return Destinacio("Espai");
        Exigir(sessio.Estat.Vides == 2 && sessio.Estat.Checkpoint == PuntControl.Espai && Boss == null && Jugador.escut==100 && !sessio.Estat.LaserDoble, "Mort durant atac torna a CP2 i elimina el boss anterior");

        yield return Tecla(Key.Digit3); yield return Destinacio("PlanetaBoss");
        yield return Esperar(() => Boss.Salut.AdmetDany, "Prova de morts simultànies");
        BossFinal anticBoss = Boss; Jugador anticJugador = Jugador;
        Jugador.SendMessage("ProvarMort");
        Exigir(!anticBoss.Salut.RebreImpacte(new ImpacteCombat(int.MaxValue, anticBoss.nucli.position, EquipCombat.Jugador, anticJugador.gameObject))
            && sessio.Estat.Fase == FasePartida.Morint && sessio.Estat.Vides == 2, "Jugador mor primer: impacte tardà al boss no activa victòria");
        yield return Destinacio("Espai");
        yield return Tecla(Key.Digit3); yield return Destinacio("PlanetaBoss");
        yield return Esperar(() => Boss.Salut.AdmetDany, "Boss mor primer");
        anticBoss = Boss; anticJugador = Jugador;
        Boss.Salut.RebreImpacte(new ImpacteCombat(int.MaxValue, Boss.nucli.position, EquipCombat.Jugador, Jugador.gameObject));
        Exigir(sessio.Estat.Fase == FasePartida.Rescat && !Jugador.RebreDany(int.MaxValue, Jugador.transform.position) && sessio.Estat.Vides == 3,
            "Boss mor primer: rescat bloqueja dany i no consumeix una vida");
        // Clip de destrucció: fixture de mort del boss, no s'atribueix al pilot de dificultat.
        float finsDestruccio=Time.time+.6f;foto=0;properaFoto=0;
        while(Time.time<finsDestruccio)
        {
            if(Time.time>=properaFoto){properaFoto=Time.time+1f/12;yield return ValidacioPresentacio.Capturar("destruccio-fixture-"+(foto++).ToString("D3"),1280,720,"6e");}
            yield return null;
        }
        yield return Tecla(Key.Digit0); yield return Destinacio("Riu"); yield return new WaitForSeconds(3.5f);
        Exigir(sessio.Estat.Fase == FasePartida.Jugant && SceneManager.GetActiveScene().name == "Riu" && sessio.Estat.Vides == 3,
            "Accés durant rescat cancel·la victòria antiga i deixa nova partida coherent");

        yield return Tecla(Key.Digit3); yield return Destinacio("PlanetaBoss");
        sessio.Estat.GastarBomba(); sessio.Estat.GastarBomba();
        yield return PilotProvaBoss.Vencer(teclat, ratoli);
        Exigir(sessio.Estat.Fase == FasePartida.Victoria && !sessio.Estat.LaserDoble && sessio.Estat.Bombes == 0 && sessio.Estat.Vides == 3,
            "Integració x4 amb posició assignada: làser bàsic sense bombes ni modificar salut");
        Exigir(PilotProvaBoss.HaVistFaseDos && PilotProvaBoss.DuradaUltimCombat > 45 && PilotProvaBoss.DuradaUltimCombat < 90,
            "Combat automàtic mesurat amb canvi de fase: " + PilotProvaBoss.DuradaUltimCombat.ToString("F2") + " s de joc");
        Exigir(Boss.Salut.Destruit && Vector3.Distance(Boss.amic.position, Jugador.transform.position) < 5f,
            "El rescat treu l'amic de la càpsula i el porta al protagonista abans de victòria");
        Capturar("boss-amic-rescatat");
        escut = Jugador.escut;
        Exigir(!sessio.FinalitzarBoss(Boss) && !Jugador.RebreDany(999, Jugador.transform.position) && Jugador.escut == escut
            && Jugador.Combat.objectes.ProjectilsVius == 0 && !Boss.feix.Actiu && !Boss.feix.centre.enabled && !Boss.feix.carrega.enabled,
            "Victòria única sense dany, projectils o feixos residuals");
        sessio.IniciarNovaPartida(); yield return Destinacio("Riu");
        Exigir(sessio.Estat.Vides == 3 && sessio.Estat.Checkpoint == PuntControl.Inici && Jugador.escut == 100
            && sessio.Estat.Bombes == 2 && !sessio.Estat.LaserDoble && Boss == null, "Nova partida després de guanyar restaura tots els recursos i progrés zero");
        for (int vides = 2; vides >= 0; --vides)
        {
            Jugador anterior = Jugador; anterior.SendMessage("ProvarMort");
            if (vides > 0) yield return Esperar(() => sessio.PermetControl && Jugador != null && Jugador != anterior, "Reaparició derrota", 25);
            else yield return Esperar(() => sessio.Estat.Fase == FasePartida.Derrota, "Derrota real", 25);
            Exigir(sessio.Estat.Vides == vides, "Consum únic de vides després de victòria i nova partida: " + vides);
        }
        Exigir(!sessio.PermetControl && !Jugador.RebreDany(999, Jugador.transform.position), "Derrota bloqueja control i dany");
        sessio.TornarAlMenu();
        yield return Esperar(() => SceneManager.GetActiveScene().name == "MainMenu" && !sessio.Carregant, "Menú després de derrota", 25);
        menu = UnityEngine.Object.FindAnyObjectByType<MenuPrincipal>(); menu.MostrarCredits(); menu.tornarCredits.onClick.Invoke();
        menu.botoInici.onClick.Invoke(); yield return Destinacio("Riu");
        Exigir(sessio.Estat.Vides == 3 && UnityEngine.Object.FindObjectsByType<SessioPartida>().Length == 1, "Crèdits, menú i començar després de derrota sense reiniciar Editor");
        yield return Tecla(Key.Escape); sessio.TornarAlMenu();
        yield return Esperar(() => SceneManager.GetActiveScene().name == "MainMenu" && !sessio.Carregant, "Sortida final", 25);
        Exigir(Time.timeScale == 1 && !AudioListener.pause && Boss == null && UnityEngine.Object.FindObjectsByType<ProjectilCombat>().Length == 0,
            "Sortir des de pausa deixa temps, àudio i amenaces nets");
        Acabar(true, "Boss, patrons, rescat, victòria, derrota i pantalles comprovats");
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
        File.WriteAllText("output/logs/validacio-boss.json", JsonUtility.ToJson(new Informe { correcte = correcte, unity = Application.unityVersion,
            plataforma = Application.platform.ToString(), detall = detall, comprovacions = proves.ToArray(), incidenciesEditor = incidencies.ToArray() }, true));
        SessionState.SetBool(Activa, false);
        if (Application.isBatchMode) { SessionState.SetBool(Sortida, true); SessionState.SetInt(Sortida + ".codi", correcte ? 0 : 1); }
        Debug.Log("Rescue BOSS " + (correcte ? "OK: " : "FALLIDA: ") + detall);
        EditorApplication.ExitPlaymode();
    }
}
