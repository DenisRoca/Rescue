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
public static class ValidacioEnemics
{
    private const string Activa = "Rescue.ProvaEnemics", Sortida = "Rescue.ProvaEnemics.Sortida";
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
    static ValidacioEnemics()
    {
        EditorApplication.playModeStateChanged += CanviMode;
        if (SessionState.GetBool(Activa, false)) Application.logMessageReceived += LlegirLog;
    }
    [MenuItem("Rescue/Validacio/Validar enemics drops i obstacles")]
    public static void Comencar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        SessionState.SetBool(Activa, true);
        EditorSceneManager.OpenScene("Assets/Scenes/Riu.unity", OpenSceneMode.Single);
        EditorApplication.EnterPlaymode();
    }
    private static void CanviMode(PlayModeStateChange mode)
    {
        if (mode == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Activa, false))
        {
            Application.runInBackground = true;
            limit = EditorApplication.timeSinceStartup + 300;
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
    private static Enemic Buscar(TipusEnemic tipus) => UnityEngine.Object.FindObjectsByType<Enemic>().FirstOrDefault(e => e.tipus == tipus);
    private static IEnumerator Saltar(SplineAnimate rail, float progres)
    {
        rail.enabled = true; rail.NormalizedTime = progres; rail.Play();
        yield return null; yield return null;
        rail.Pause(); rail.enabled = false;
    }
    private static bool Solapa(Collider jugador, Vector3 pos, Quaternion rot, Collider altre)
        => Physics.ComputePenetration(jugador, pos, rot, altre, altre.transform.position, altre.transform.rotation, out _, out _);
    private static IEnumerator Provar()
    {
        SessioPartida sessio = SessioPartida.Instancia;
        yield return Esperar(() => sessio.PermetControl && sessio.JugadorActual != null, "Entrada a Riu");
        Jugador jugador = sessio.JugadorActual; jugador.moveAction.Disable();
        entradaOriginal = InputSystem.settings; entradaProva = UnityEngine.Object.Instantiate(entradaOriginal);
        entradaProva.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        entradaProva.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings = entradaProva; teclat = InputSystem.AddDevice<Keyboard>("EnemicsTestKeyboard");
        ratoli = InputSystem.AddDevice<Mouse>("EnemicsTestMouse");
        SequenciaRiu seq = UnityEngine.Object.FindAnyObjectByType<SequenciaRiu>();
        // Fixtures d'atac amb raíl aturat: retirar obstacles automàtics de la línia de visió.
        foreach(var z in seq.riu.GetComponentsInChildren<ZonaDany>())z.gameObject.SetActive(false);
        foreach(var z in seq.riu.GetComponentsInChildren<DestrueixPont>())z.gameObject.SetActive(false);
        // Aïllar fases/recollides de la geometria a34–70m amb raíl aturat.
        // Oclusió i corbes reals es revaliden després a ProvesPersecucio/ProvesPrecisio.
        foreach(var c in seq.riu.GetComponentsInChildren<Collider>())c.enabled=false;
        foreach(var r in seq.riu.GetComponentsInChildren<MeshRenderer>())r.enabled=false;
        ObjectesCombat objectes = seq.objectes;
        SplineAnimate rail = jugador.GetComponentInParent<SplineAnimate>();
        Transform marc = rail.transform;
        Exigir(seq.onades.Length == 19 && seq.onades.Select(o => o.prefab.tipus).Distinct().Count() == 3, "Dinou aparicions en grups inclouen els tres arquetips");
        Exigir(seq.riu.riu.Count(v => v.z == 0) == 10 && seq.riu.riu.Count(v => v.z == 1) == 6, "Deu ponts i sis marcs del recorregut de Denis integrats");
        Exigir(seq.decoracions.Any(d => d.prefab.GetComponent<ZonaDany>() != null) && seq.decoracions.Any(d => d.prefab.GetComponent<Collider>() == null),
            "Decoració dins/fora de la zona: col·lisionable i purament visual separades");
        yield return Esperar(() => Buscar(TipusEnemic.Torreta) != null, "Primera onada automàtica");
        Enemic torreta = Buscar(TipusEnemic.Torreta);
        yield return Esperar(() => torreta.Fase == FaseEnemic.Avis, "Avís de torreta");
        rail.Pause(); rail.enabled = false;
        Vector3 fixat = torreta.PuntFixat, ancoratge = torreta.transform.position;
        Vector2 pantalla = jugador.Combat.cameraApuntat.WorldToScreenPoint(torreta.transform.position);
        InputSystem.QueueStateEvent(ratoli, new MouseState { position = pantalla });
        yield return new WaitForSeconds(0.1f);
        Exigir(jugador.Combat.BlancApuntat && Vector3.Distance(jugador.Combat.PuntApuntat, torreta.transform.position) < 2f,
            "Ratolí adquireix enemics llunyans, més enllà del pla de mira del bloc 2");
        jugador.transform.localPosition = new Vector3(2.2f, 0, 0);
        yield return new WaitForSeconds(0.2f);
        Exigir(torreta.PuntFixat == fixat && torreta.transform.position == ancoratge, "Torreta ancorada i avís fix que no persegueix el jugador");
        Exigir(torreta.trajectoria.enabled && torreta.avis.gameObject.activeSelf, "Avís visible amb emissor i trajectòria");
        yield return Esperar(() => torreta.TretsEmesos > 0, "Dispar de torreta");
        yield return new WaitForSeconds(1.5f);
        Exigir(objectes.TretsHostilsCreats > 0 && jugador.escut == 100, "Tret hostil real i esquiva lateral possible després de l'avís");
        jugador.transform.localPosition = new Vector3(-2.2f, 0, 0);
        int vida = torreta.GetComponent<SalutCombat>().Vida;
        objectes.Disparar(false, jugador.Combat.sortidaEsquerra.position, torreta.transform.position, EquipCombat.Jugador, jugador.gameObject, 20, 140);
        yield return Esperar(() => torreta.GetComponent<SalutCombat>().Vida < vida, "Làser contra torreta");
        Exigir(torreta.GetComponent<SalutCombat>().Vida == vida - 20, "Enemic rep dany del làser compartit una vegada");
        jugador.RebreDany(25, jugador.transform.position);
        torreta.transform.position=marc.TransformPoint(new Vector3(.5f,0,10));ancoratge=torreta.transform.position;
        int premis = objectes.RecompensesCreades;
        objectes.Explosio(torreta.transform.position, 4.5f, 80, EquipCombat.Jugador, jugador.gameObject);
        Exigir(objectes.RecompensesCreades == premis + 1, "Mort de torreta emet un únic Supply Ring");
        objectes.Explosio(ancoratge, 4.5f, 80, EquipCombat.Jugador, jugador.gameObject);
        Exigir(objectes.RecompensesCreades == premis + 1, "Impactes coincidents no dupliquen mort ni drop");
        RecollibleCombat premi = UnityEngine.Object.FindAnyObjectByType<RecollibleCombat>();
        Exigir(premi.tipus==TipusRecollible.Escut&&Vector3.Distance(premi.transform.position,ancoratge)<.01f,
            "Fixture de recollida aturada: mort a10m crea drop al punt mundial exacte");
        // El cop anterior encara empeny lateralment: estabilitzar abans d'alinear
        // aquesta prova de recollida, sense canviar-ne el collider ni el radi.
        yield return new WaitForSeconds(0.65f);
        jugador.transform.localPosition = new Vector3(premi.PosicioLocal.x, premi.PosicioLocal.y, 0);
        yield return Esperar(() => objectes.RecompensesRecollides == 1, "Recollida física de Supply Ring");
        Exigir(jugador.escut == 100 && !premi.IntentarRecollir(jugador), "Supply Ring cura amb límit màxim i no es pot recollir dues vegades");
        yield return new WaitForSeconds(0.3f);

        jugador.transform.localPosition = Vector3.zero;
        yield return Saltar(rail, 0.16f);
        Enemic patruller = Buscar(TipusEnemic.Patruller);
        Exigir(patruller != null && seq.OnadesIniciades == 2, "Segona onada de patruller lligada al progrés del raíl");
        Vector3 localAbans = marc.InverseTransformPoint(patruller.transform.position);
        yield return new WaitForSeconds(0.35f);
        Vector3 localDespres = marc.InverseTransformPoint(patruller.transform.position);
        Exigir(Mathf.Abs(localDespres.x - localAbans.x) > 0.15f && localDespres.z<localAbans.z&&localDespres.z>=28f, "Patruller travessa lateralment, mantenint distància útil al raíl");
        Quaternion rotacio = marc.rotation; marc.rotation = Quaternion.Euler(0, 90, 0) * rotacio;
        yield return null;
        Exigir(Mathf.Abs(marc.InverseTransformPoint(patruller.transform.position).z - localDespres.z)<2f,
            "Patrulla conserva el seu marc local quan gira el raíl");
        marc.rotation = rotacio;
        InputSystem.QueueStateEvent(teclat, new KeyboardState(Key.Escape));
        yield return new WaitForSecondsRealtime(0.1f);
        Vector3 pausat = patruller.transform.position; int trets = objectes.TretsHostilsCreats;
        yield return new WaitForSecondsRealtime(0.2f);
        Exigir(sessio.Estat.Fase == FasePartida.Pausa && patruller.transform.position == pausat && objectes.TretsHostilsCreats == trets,
            "Pausa atura moviment i atacs dels enemics");
        InputSystem.QueueStateEvent(teclat, new KeyboardState()); sessio.Continuar();
        yield return Esperar(() => patruller.TretsEmesos >= 3, "Ràfega de patruller");
        yield return new WaitForSeconds(0.9f);
        Exigir(jugador.escut < 100 && patruller.TretsEmesos >= 3, "Ràfega hostil real pot fer mal al jugador");
        patruller.transform.position=marc.TransformPoint(new Vector3(.5f,0,10));
        premis = objectes.RecompensesCreades;
        objectes.Explosio(patruller.transform.position, 4.5f, 100, EquipCombat.Jugador, jugador.gameObject);
        Exigir(objectes.RecompensesCreades == premis + 1, "Patruller destruït deixa una sola millora làser");
        premi = UnityEngine.Object.FindObjectsByType<RecollibleCombat>().First(p => !p.Recollit);
        Exigir(premi.tipus == TipusRecollible.Laser, "Segon drop determinista és Laser upgrade");
        jugador.transform.localPosition = new Vector3(premi.PosicioLocal.x, premi.PosicioLocal.y, 0);
        yield return Esperar(() => objectes.RecompensesRecollides == 2, "Recollida física de Laser upgrade");
        Exigir(sessio.Estat.LaserDoble, "Recollir el drop activa el làser doble al mateix inventari del bloc 2");
        yield return new WaitForSeconds(0.3f);

        jugador.transform.localPosition = Vector3.zero;
        yield return Saltar(rail, 0.315f);
        Enemic ariet = Buscar(TipusEnemic.Embestidor);
        Exigir(ariet != null && seq.OnadesIniciades == 3, "Tercer arquetip integrat en la tercera onada");
        yield return Esperar(() => ariet.Fase == FaseEnemic.Avis, "Avís d'embestidor");
        fixat = ariet.PuntFixat; jugador.transform.localPosition = new Vector3(2.2f, 0, 0);
        yield return Esperar(() => ariet.Fase == FaseEnemic.Carrega, "Càrrega d'embestidor");
        Vector3 direccio = ariet.DireccioCarrega, pos = ariet.transform.position;
        jugador.transform.localPosition = new Vector3(-2.2f, 0, 0);
        yield return new WaitForSeconds(0.12f);
        Exigir(ariet.PuntFixat == fixat && ariet.DireccioCarrega == direccio && ariet.VelocitatActual > 0 && Vector3.Distance(pos, ariet.transform.position) > 0.5f,
            "Embestidor accelera en línia fixada i no persegueix el jugador després de comprometre's");
        sessio.Estat.GastarBomba(); sessio.Estat.GastarBomba();
        ariet.transform.position=marc.TransformPoint(new Vector3(.5f,0,10));
        premis = objectes.RecompensesCreades;
        objectes.Explosio(ariet.transform.position, 4.5f, 100, EquipCombat.Jugador, jugador.gameObject);
        Exigir(objectes.RecompensesCreades == premis + 1, "Embestidor pot morir durant càrrega i deixa una Bomb supply");
        premi = UnityEngine.Object.FindObjectsByType<RecollibleCombat>().First(p => !p.Recollit);
        Exigir(premi.tipus == TipusRecollible.Bomba && sessio.Estat.Bombes == 0, "Tercer drop determinista és munició de bomba");
        jugador.transform.localPosition = new Vector3(premi.PosicioLocal.x, premi.PosicioLocal.y, 0);
        yield return Esperar(() => objectes.RecompensesRecollides == 3, "Recollida física de Bomb supply");
        Exigir(sessio.Estat.Bombes == 1, "Drop de bomba incrementa una sola unitat");
        yield return new WaitForSeconds(0.3f);

        etapa = "Límits i retirades";
        foreach (RecollibleCombat prefab in new[] {
            AssetDatabase.LoadAssetAtPath<RecollibleCombat>("Assets/Enemics/SupplyRing.prefab"),
            AssetDatabase.LoadAssetAtPath<RecollibleCombat>("Assets/Enemics/LaserUpgrade.prefab"),
            AssetDatabase.LoadAssetAtPath<RecollibleCombat>("Assets/Enemics/BombSupply.prefab") })
        {
            jugador.RecuperarEscut(1000); sessio.Estat.ReposarBombes(int.MaxValue);
            var extra = objectes.CrearRecompensa(prefab, marc, jugador.transform.position);
            Exigir(extra.IntentarRecollir(jugador) && !extra.IntentarRecollir(jugador), "Recurs al màxim/duplicat es consumeix una vegada: " + prefab.tipus);
            Exigir(jugador.escut == 100 && sessio.Estat.Bombes == 5 && sessio.Estat.LaserDoble, "Recollida al màxim no supera límits ni acumula millores: " + prefab.tipus);
        }
        Enemic temporal = UnityEngine.Object.Instantiate(seq.onades[1].prefab, marc.TransformPoint(new Vector3(0, 0, 24)), marc.rotation, objectes.transform);
        temporal.Preparar(marc, objectes); premis = objectes.RecompensesCreades;
        temporal.Retirar(); yield return null;
        Exigir(objectes.RecompensesCreades == premis, "Retirar o netejar un enemic sense matar-lo no genera recompensa");
        yield return new WaitForSeconds(0.6f);
        jugador.transform.localPosition = Vector3.zero;
        Enemic contacte = UnityEngine.Object.Instantiate(seq.onades.First(o=>o.prefab.tipus==TipusEnemic.Embestidor).prefab, marc.TransformPoint(new Vector3(0, 0, 20)), marc.rotation, objectes.transform);
        contacte.Preparar(marc, objectes); premis = objectes.RecompensesCreades;
        yield return Esperar(() => jugador.escut < 100, "Contacte físic d'embestidor");
        Exigir(jugador.escut == 75 && objectes.RecompensesCreades == premis && (contacte == null || contacte.Fase == FaseEnemic.Retirat),
            "Càrrega real pot fer 25 de dany, es retira i no concedeix drop per contacte");
        yield return new WaitForSeconds(0.6f);

        etapa = "Col·lisions i corredors";
        jugador.transform.localPosition = Vector3.zero;
        GameObject pont = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pont.prefab"),
            marc.TransformPoint(new Vector3(0, -2.2f, -5.656f)), marc.rotation);
        Collider pilar = pont.GetComponentInChildren<ZonaDany>().GetComponent<Collider>();
        Physics.SyncTransforms();
        Exigir(Solapa(jugador.GetComponent<Collider>(), marc.position, marc.rotation, pilar)
            && !Solapa(jugador.GetComponent<Collider>(), marc.TransformPoint(new Vector3(-2f, 0, 0)), marc.rotation, pilar),
            "Pont: pilar central col·lisionable i corredor lateral suficient per a la hitbox real");
        int abansEscut = jugador.escut;
        yield return new WaitForSeconds(0.15f);
        Exigir(jugador.escut == abansEscut - 10 && pont.GetComponentInChildren<DestrueixPont>().trossos.All(t => !t.GetComponent<Rigidbody>().isKinematic),
            "Contacte físic amb pont resta 10 i allibera els fragments");
        UnityEngine.Object.Destroy(pont); jugador.PrepararReaparicio();
        yield return new WaitForSeconds(1.1f);
        GameObject roca = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Enemics/RocaBaixa.prefab"),
            marc.TransformPoint(new Vector3(0, -2.2f, -6f)), marc.rotation);
        var pas=roca.GetComponent<MarcPas>();
        float migBarra=pas.obertura.x/2+.225f;
        roca.transform.position=marc.position-marc.rotation*new Vector3(pas.centre.x,pas.centre.y,pas.profunditat);
        Collider[] barres=roca.GetComponentsInChildren<Collider>();Physics.SyncTransforms();
        Exigir(!barres.Any(c=>Solapa(jugador.GetComponent<Collider>(),marc.position,marc.rotation,c))
            &&barres.Any(c=>Solapa(jugador.GetComponent<Collider>(),marc.TransformPoint(new Vector3(migBarra,0,0)),marc.rotation,c)),
            "Marc resistent: centre lliure i lateral amb contacte real");
        jugador.transform.localPosition=new Vector3(migBarra,0,0);abansEscut=jugador.escut;
        yield return new WaitForSeconds(.15f);
        Exigir(jugador.escut==abansEscut-15&&roca!=null&&roca.GetComponent<DestrueixObstacle>()==null,"Marc fa 15 de dany sense destruir-se");
        SalutCombat darrere=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<SalutCombat>("Assets/Combat/Diana.prefab"),
            marc.TransformPoint(new Vector3(migBarra,0,5)),marc.rotation);
        objectes.Disparar(false,marc.TransformPoint(new Vector3(migBarra,0,-3)),darrere.transform.position,EquipCombat.Jugador,jugador.gameObject,20,140);
        yield return new WaitForSeconds(.15f);
        Exigir(darrere.Vida==60,"La barra resistent atura projectils sense tapar l'obertura");
        UnityEngine.Object.Destroy(darrere.gameObject);
        UnityEngine.Object.Destroy(roca);
        yield return new WaitForSeconds(0.6f);

        etapa = "Reinici i neteja";
        jugador.SendMessage("ProvarMort");
        Exigir(sessio.Estat.Vides == 2 && !sessio.Estat.LaserDoble && objectes.GetComponentsInChildren<Enemic>().Length == 0
            && objectes.GetComponentsInChildren<RecollibleCombat>().Length == 0, "Mort perd millora i retira enemics/pickups actius");
        yield return Esperar(() => sessio.PermetControl && sessio.JugadorActual != null && sessio.JugadorActual != jugador, "Reaparició amb seqüència neta");
        seq = UnityEngine.Object.FindAnyObjectByType<SequenciaRiu>();
        Exigir(seq.OnadesIniciades == 0 && UnityEngine.Object.FindObjectsByType<SequenciaRiu>().Length == 1
            && sessio.Estat.Bombes == 2 && sessio.JugadorActual.escut == 100, "Reaparició reconstrueix una seqüència i recursos inicials correctes");
        yield return Esperar(() => Buscar(TipusEnemic.Torreta) != null, "Primera onada després de reapareixer");
        Exigir(UnityEngine.Object.FindObjectsByType<Enemic>().Length == 1, "Repetir no duplica onades, enemics ni subscripcions");
        sessio.TornarAlMenu();
        yield return Esperar(() => SceneManager.GetActiveScene().name == "MainMenu" && !sessio.Carregant, "Neteja de menú");
        Exigir(UnityEngine.Object.FindObjectsByType<Enemic>().Length == 0 && UnityEngine.Object.FindObjectsByType<RecollibleCombat>().Length == 0
            && UnityEngine.Object.FindObjectsByType<ProjectilCombat>().Length == 0, "Menú net d'enemics, drops i projectils");
        yield return ProvesPersecucio.Executar(teclat,ratoli,Exigir);
        yield return ProvesPrecisio.Executar(teclat,ratoli,Exigir);
        Acabar(true, "Enemics, drops, marcs, precisió i persecució comprovats en Play Mode");
    }
    private static void Acabar(bool correcte, string detall)
    {
        acabant = true; EditorApplication.update -= Bucle; Application.logMessageReceived -= LlegirLog;
        if (teclat != null && teclat.added) InputSystem.RemoveDevice(teclat);
        if (ratoli != null && ratoli.added) InputSystem.RemoveDevice(ratoli);
        if (entradaOriginal != null) InputSystem.settings = entradaOriginal;
        if (entradaProva != null) UnityEngine.Object.Destroy(entradaProva);
        Directory.CreateDirectory("output/logs");
        File.WriteAllText("output/logs/validacio-enemics.json", JsonUtility.ToJson(new Informe { correcte = correcte, unity = Application.unityVersion,
            plataforma = Application.platform.ToString(), detall = detall, comprovacions = proves.ToArray(), incidenciesEditor = incidencies.ToArray() }, true));
        SessionState.SetBool(Activa, false);
        if (Application.isBatchMode) { SessionState.SetBool(Sortida, true); SessionState.SetInt(Sortida + ".codi", correcte ? 0 : 1); }
        Debug.Log("Rescue ENEMICS " + (correcte ? "OK: " : "FALLIDA: ") + detall);
        EditorApplication.ExitPlaymode();
    }
}
