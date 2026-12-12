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
public static class ValidacioDificultat
{
    private const string Activa = "Rescue.ProvaDificultat", Sortida = "Rescue.ProvaDificultat.Sortida";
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
        public Mesura[] mesures;public float margeMinim;public int maxEnemics,maxProjectils;
    }
    static ValidacioDificultat()
    {
        EditorApplication.playModeStateChanged += CanviMode;
        if (SessionState.GetBool(Activa, false)) Application.logMessageReceived += LlegirLog;
    }
    [MenuItem("Rescue/Validacio/Validar combat amb moviment real a x1")]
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
            limit = EditorApplication.timeSinceStartup + 1500;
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
    [Serializable] private class Mesura {public string cas;public float joc,real,cinema;public float carregues,altres;public int vides,escut,recollides;public bool laserDoble;}
    private static readonly List<Mesura> mesures=new List<Mesura>();
    private static float margeMinim=100;
    private static readonly HashSet<string> fotos=new HashSet<string>();
    public static void ComencarBoss(){SessionState.SetBool(Activa+".boss",true);Comencar();}
    public static void ComencarVisual(){SessionState.SetBool(Activa+".visual",true);Comencar();}
    public static void ComencarRuta(){SessionState.SetBool(Activa+".ruta",true);Comencar();}
    private static IEnumerator Provar()
    {
        var s=SessioPartida.Instancia;yield return Esperar(()=>!s.Carregant&&s.Estat.Fase==FasePartida.Menu,"Menu");
        entradaOriginal=InputSystem.settings;entradaProva=UnityEngine.Object.Instantiate(entradaOriginal);
        entradaProva.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        entradaProva.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings=entradaProva;teclat=InputSystem.AddDevice<Keyboard>("DificultatKeyboard");ratoli=InputSystem.AddDevice<Mouse>("DificultatMouse");
        Time.timeScale=1;PilotMovimentReal.PosicioFixada=null;PilotMovimentReal.Disparar=true;PilotMovimentReal.Recollir=true;
        if(SessionState.GetBool(Activa+".visual",false))
        {
            s.AnarAAcces(0);yield return Destinacio("Riu");var seq=UnityEngine.Object.FindAnyObjectByType<SequenciaRiu>();seq.enabled=false;
            var rail=Jugador.GetComponentInParent<SplineAnimate>();rail.Pause();rail.enabled=false;
            foreach(var onada in seq.onades.GroupBy(o=>o.prefab.tipus).Select(g=>g.First()))
            {
                var e=UnityEngine.Object.Instantiate(onada.prefab,rail.transform.TransformPoint(new Vector3(0,0,10)),rail.transform.rotation,seq.objectes.transform);
                e.Preparar(rail.transform,seq.objectes);yield return new WaitForSeconds(1.05f);Capturar("6c-detall-"+e.tipus);e.Retirar();yield return null;
            }
            var obstacle=UnityEngine.Object.Instantiate(seq.riu.obstaclePrefabs[1],rail.transform.TransformPoint(new Vector3(0,-2.2f,6)),rail.transform.rotation);
            yield return null;Capturar("6c-detall-obstacle");UnityEngine.Object.Destroy(obstacle);
            s.TornarAlMenu();yield return Esperar(()=>!s.Carregant,"Menu detall",25);Acabar(true,"Fixture visual de prefabs canònics amb raíl aturat, sense Canvas");yield break;
        }
        bool curt=SessionState.GetBool(Activa+".ruta",false);float inici,real;
        if(!curt)
        {
        s.AnarAAcces(3);yield return Destinacio("PlanetaBoss");s.Estat.GastarBomba();s.Estat.GastarBomba();
        inici=Time.time;real=Time.realtimeSinceStartup;
        Boss.Salut.Mort+=_=>mesures.Add(new Mesura{cas="Boss basic entrada i combat fins mort x1",joc=Time.time-inici,vides=s.Estat.Vides,escut=Jugador.escut});
        bool fase2=false;int frames=0;float propera=0;
        while(s.Estat.Fase!=FasePartida.Victoria)
        {
            etapa="Boss bàsic WASD x1";if(Time.realtimeSinceStartup-real>150)throw new TimeoutException(etapa);
            ExigirRellotge();if(s.Estat.Vides!=3)throw new InvalidOperationException("Mort al boss amb moviment normal");
            PilotMovimentReal.Actualitzar(teclat,ratoli);
            if(Boss!=null&&s.PermetControl)
            {
                fase2|=Boss.Enrabiat;
                if(Boss.Fase==FaseBoss.Barrido)margeMinim=Mathf.Min(margeMinim,Boss.AmpladaCorredor/2-.35f-Mathf.Abs(Jugador.transform.localPosition.x-Boss.CentreCorredor));
                if(Time.time>=propera&&frames<140){propera=Time.time+.5f;if(frames%10==0)Debug.Log("Dificultat boss: vida="+Boss.Salut.Vida+" lasers="+Jugador.Combat.objectes.LasersCreats+" pos="+Jugador.transform.localPosition+" fase="+Boss.Fase);Capturar("6c-boss-"+(frames++).ToString("D3"));}
            }
            yield return null;
        }
        Exigir(fase2&&margeMinim>=-.02f,"Boss bàsic sense bombes vençut amb WASD a x1; marge físic positiu al barrido en ambdues fases");
        mesures.Add(new Mesura{cas="Boss basic WASD x1 (inclou rescat)",joc=Time.time-inici,real=Time.realtimeSinceStartup-real,vides=s.Estat.Vides,escut=Jugador.escut});
        if(SessionState.GetBool(Activa+".boss",false)){Acabar(true,"Boss bàsic WASD x1 amb temps de combat separat del rescat");yield break;}
        foreach(var pos in new[]{new Vector2(-2.2f,1.2f),Vector2.zero,new Vector2(2.2f,-1.2f)})
        {
            s.AnarAAcces(0);yield return Destinacio("Riu");PilotMovimentReal.PosicioFixada=pos;PilotMovimentReal.Disparar=false;PilotMovimentReal.Recollir=false;
            inici=Time.time;real=Time.realtimeSinceStartup;
            while(s.Estat.Vides==3&&Time.time-inici<40){etapa="Sonda posició "+pos;PilotMovimentReal.Actualitzar(teclat,ratoli);yield return null;}
            mesures.Add(new Mesura{cas="Riu posició constant "+pos+" sense foc",joc=Time.time-inici,real=Time.realtimeSinceStartup-real,vides=s.Estat.Vides,escut=Jugador!=null?Jugador.escut:0});
        }
        }
        if(curt)
        {
            s.AnarAAcces(0);yield return Destinacio("Riu");PilotMovimentReal.Disparar=false;PilotMovimentReal.Recollir=false;
            PilotMovimentReal.PosicioFixada=new Vector2(1.5f,0);inici=Time.time;
            while(Jugador.transform.localPosition.x<1.05f){PilotMovimentReal.Actualitzar(teclat,ratoli);if(Time.time-inici>2)throw new TimeoutException("Fugida lateral");yield return null;}
            mesures.Add(new Mesura{cas="Sortir 1,05 m des de repòs amb WASD",joc=Time.time-inici,escut=Jugador.escut});
        }
        PilotMovimentReal.PosicioFixada=null;PilotMovimentReal.Disparar=true;PilotMovimentReal.Recollir=true;
        s.AnarAAcces(0);yield return Destinacio("Riu");inici=Time.time;real=Time.realtimeSinceStartup;float cinema=0,jugable=0,carregues=0,altres=0;bool perfilat=false;string escena="";float iniciTram=Time.time;
        while(s.Estat.Fase!=FasePartida.Victoria)
        {
            etapa="Recorregut complet WASD x1 "+SceneManager.GetActiveScene().name;
            if(Time.realtimeSinceStartup-real>650)throw new TimeoutException(etapa);
            if(s.Estat.Vides!=3)throw new InvalidOperationException("Recorregut reactiu perd una vida a "+SceneManager.GetActiveScene().name);
            ExigirRellotge();PilotMovimentReal.Actualitzar(teclat,ratoli);
            if(!perfilat&&SceneManager.GetActiveScene().name=="Riu"&&s.PermetControl&&UnityEngine.Object.FindAnyObjectByType<SequenciaRiu>().Progres>.35f)
            {perfilat=true;float abans=Time.time;yield return MostraRendiment.Mesurar(teclat,ratoli,"Riu: grup torreta i patrulla a progrés .35, pilot WASD x1");jugable+=Time.time-abans;}
            if(s.Historia.Activa)cinema+=Time.unscaledDeltaTime;
            else if(s.Carregant)carregues+=Time.unscaledDeltaTime;
            else if(s.PermetControl)jugable+=Time.deltaTime;
            else altres+=Time.unscaledDeltaTime;
            string actual=SceneManager.GetActiveScene().name;
            if(s.PermetControl&&actual!="PlanetaBoss")
            {
                var seq=UnityEngine.Object.FindAnyObjectByType<SequenciaRiu>();
                foreach(float t in new[]{.145f,.245f,.355f,.475f,.665f,.895f})
                {string foto="6c-"+actual+"-"+Mathf.RoundToInt(t*1000);if(seq.Progres>=t&&fotos.Add(foto))Capturar(foto);}
            }
            if(actual!=escena&&s.PermetControl)
            {
                if(escena!="")mesures.Add(new Mesura{cas=escena+" WASD x1 fins a següent entorn",joc=Time.time-iniciTram,vides=s.Estat.Vides,escut=Jugador.escut});
                escena=actual;iniciTram=Time.time;Capturar("6c-"+actual);
                var cami=UnityEngine.Object.FindAnyObjectByType<CreaRiu>();var obj=Jugador.Combat.objectes;string nom=actual;float t0=Time.time;
                if(actual!="PlanetaBoss")cami.TramAcabat+=_=>mesures.Add(new Mesura{cas=nom+" actiu fins final raíl",joc=Time.time-t0,vides=s.Estat.Vides,escut=Jugador.escut,recollides=obj.RecompensesRecollides,laserDoble=s.Estat.LaserDoble});
            }
            yield return null;
        }
        mesures.Add(new Mesura{cas="Recorregut complet access 0 x1",joc=jugable,real=Time.realtimeSinceStartup-real,cinema=cinema,carregues=carregues,altres=altres,vides=s.Estat.Vides,escut=Jugador.escut,laserDoble=s.Estat.LaserDoble});
        Exigir(s.Estat.Checkpoint==PuntControl.Espai&&s.Estat.Vides==3,"Ruta completa vençuda a x1 amb moviment físic, sense curació o salts; només CP1/CP2");
        Exigir(s.Estat.LaserDoble,"La ruta real permet recollir la millora i arribar al boss amb ella");
        s.TornarAlMenu();yield return Esperar(()=>!s.Carregant&&s.Estat.Fase==FasePartida.Menu,"Retorn final",25);
        Exigir(UnityEngine.Object.FindObjectsByType<Enemic>().Length==0&&UnityEngine.Object.FindObjectsByType<RetiradaEnemic>().Length==0,"Retorn elimina enemics i fragments visuals");
        Acabar(true,"Fixtures a x1 amb WASD, apuntat ideal; no és una partida humana");
    }
    private static void ExigirRellotge(){if(Time.timeScale!=1)throw new InvalidOperationException("La prova exigeix x1");}
    private static void Acabar(bool correcte, string detall)
    {
        Time.timeScale = 1; AudioListener.pause = false;
        acabant = true; EditorApplication.update -= Bucle; Application.logMessageReceived -= LlegirLog;
        if (teclat != null && teclat.added) InputSystem.RemoveDevice(teclat);
        if (ratoli != null && ratoli.added) InputSystem.RemoveDevice(ratoli);
        if (entradaOriginal != null) InputSystem.settings = entradaOriginal;
        if (entradaProva != null) UnityEngine.Object.Destroy(entradaProva);
        Directory.CreateDirectory("output/logs");
        File.WriteAllText(SessionState.GetBool(Activa+".boss",false)?"output/logs/validacio-boss-real.json":SessionState.GetBool(Activa+".visual",false)?"output/logs/revisio-combat.json":SessionState.GetBool(Activa+".ruta",false)?"output/logs/validacio-dificultat-ruta.json":"output/logs/validacio-dificultat.json", JsonUtility.ToJson(new Informe { correcte = correcte, unity = Application.unityVersion,
            plataforma = Application.platform.ToString(), detall = detall, comprovacions = proves.ToArray(), incidenciesEditor = incidencies.ToArray(),mesures=mesures.ToArray(),margeMinim=margeMinim,maxEnemics=PilotMovimentReal.MaxEnemics,maxProjectils=PilotMovimentReal.MaxProjectils }, true));
        SessionState.SetBool(Activa, false);
        if (Application.isBatchMode) { SessionState.SetBool(Sortida, true); SessionState.SetInt(Sortida + ".codi", correcte ? 0 : 1); }
        Debug.Log("Rescue DIFICULTAT " + (correcte ? "OK: " : "FALLIDA: ") + detall);
        EditorApplication.ExitPlaymode();
    }
}
