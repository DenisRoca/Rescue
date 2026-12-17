using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;
using UnityEngine.UI;
using Object=UnityEngine.Object;

// Captura els Canvas reals amb la càmera a textura; no és una captura de finestra nativa.
[InitializeOnLoad]
public static class ValidacioPresentacio
{
    const string Clau="Rescue.Presentacio6D";
    static readonly List<string> proves=new List<string>(), incidencies=new List<string>();
    static bool acabant;static string etapa;static double limit;
    static Keyboard teclat;static Mouse ratoli;static InputSettings original,config;
    static readonly List<double> frames=new List<double>();static readonly float[] mostra=new float[1024];
    static float picAudio;static int mostresAudio;static float actiu,cinema,carrega;
    [Serializable]class Informe{public bool correcte;public string unity,plataforma,detall,modalitat;public string[] comprovacions,incidenciesEditor;public float actiu,cinema,carrega,picAudio;public int mostresAudio,frames;public double frameMitjaMs,frameP95Ms;}
    static ValidacioPresentacio(){EditorApplication.playModeStateChanged+=Mode;}
    [MenuItem("Rescue/Validacio/Revisar interficie audio i ruta a x1")]
    public static void Comencar()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Atura Play Mode.");
        SessionState.SetBool(Clau,true);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();
    }
    public static void ComencarCurt(){SessionState.SetBool(Clau+".curt",true);Comencar();}
    static void Mode(PlayModeStateChange m)
    {
        if(m==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Clau,false))
        {limit=EditorApplication.timeSinceStartup+1000;Application.runInBackground=true;Application.logMessageReceived+=Log;EditorApplication.update+=Bucle;SessioPartida.Instancia.StartCoroutine(Provar());}
        if(m==PlayModeStateChange.EnteredEditMode&&SessionState.GetBool(Clau+".fi",false))
        {SessionState.EraseBool(Clau+".fi");EditorApplication.Exit(SessionState.GetInt(Clau+".codi",1));}
    }
    static void Bucle(){EditorApplication.QueuePlayerLoopUpdate();if(!acabant&&EditorApplication.timeSinceStartup>limit)Acabar(false,"Temps excedit: "+etapa);}
    static void Log(string t,string stack,LogType tipus)
    {
        if(stack.Contains("UnityEditor.Search.SearchDatabase")&&!stack.Contains("Assets/")){incidencies.Add(t+stack);return;}
        if(!acabant&&(tipus==LogType.Exception||tipus==LogType.Error||tipus==LogType.Assert))EditorApplication.delayCall+=()=>Acabar(false,etapa+": "+t+stack);
    }
    static void Exigir(bool b,string text){if(!b)throw new InvalidOperationException(text);proves.Add(text);}
    static IEnumerator Esperar(Func<bool> b,string nom,float segons=25)
    {etapa=nom;float fi=Time.realtimeSinceStartup+segons;while(!b()){if(Time.realtimeSinceStartup>fi)throw new TimeoutException(nom);yield return null;}}
    static IEnumerator Tecla(Key k)
    {InputSystem.QueueStateEvent(teclat,new KeyboardState(k));yield return null;yield return null;InputSystem.QueueStateEvent(teclat,new KeyboardState());yield return null;}
    public static IEnumerator Capturar(string nom,int w=1280,int h=720,string carpeta="6d")
    {
        yield return Esperar(()=>SessioPartida.Instancia.GetComponent<InterficiePartida>().AlfaFos<.01f,"Fos abans captura "+nom,8);
        etapa="Captura "+nom;var cam=Camera.main;
        if(SessioPartida.Instancia.Historia.Activa)cam=SessioPartida.Instancia.Historia.Pla.cameraPla;
        var canvases=Object.FindObjectsByType<Canvas>().Where(c=>c.isRootCanvas&&c.renderMode==RenderMode.ScreenSpaceOverlay).ToArray();
        var modes=canvases.Select(c=>c.renderMode).ToArray();var cameras=canvases.Select(c=>c.worldCamera).ToArray();
        var dist=canvases.Select(c=>c.planeDistance).ToArray();var vell=cam.targetTexture;float aspecte=cam.aspect;
        var rt=new RenderTexture(w,h,24);rt.Create();var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
        var act=RenderTexture.active;int mascares=cam.cullingMask;
        var objectesUI=canvases.SelectMany(c=>c.GetComponentsInChildren<Transform>(true)).Select(t=>t.gameObject).Distinct().ToArray();
        var capes=objectesUI.Select(g=>g.layer).ToArray();
        var j=SessioPartida.Instancia.JugadorActual;
        var reticula=canvases.SelectMany(c=>c.GetComponentsInChildren<RectTransform>(true)).FirstOrDefault(t=>t.name=="Reticula");
        Vector2 posReticula=reticula!=null?reticula.anchoredPosition:Vector2.zero;
        try
        {
            cam.targetTexture=rt;cam.aspect=w/(float)h;cam.cullingMask|=1<<5;
            foreach(var g in objectesUI)g.layer=5;
            foreach(var c in canvases){c.renderMode=RenderMode.ScreenSpaceCamera;c.worldCamera=cam;c.planeDistance=cam.nearClipPlane+.01f;}
            // No deixar avançar la simulació amb una resolució temporal de càmera: alteraria el ratolí.
            Canvas.ForceUpdateCanvases();
            foreach(var g in Object.FindObjectsByType<InstrumentCabina>())
                if(g.canvasRenderer.GetMesh()==null || g.canvasRenderer.GetMesh().vertexCount==0)
                    throw new InvalidOperationException("Instrument sense geometria: "+g.transform.parent.name);
            if(reticula!=null&&j!=null&&j.Combat!=null)
            {
                Vector3 v=cam.WorldToViewportPoint(j.Combat.PuntApuntat);Vector2 mida=((RectTransform)reticula.parent).rect.size;
                reticula.anchoredPosition=new Vector2((v.x-.5f)*mida.x,(v.y-.5f)*mida.y);
            }
            foreach(var c in canvases)foreach(var t in c.GetComponentsInChildren<TextMeshProUGUI>())
            {t.ForceMeshUpdate();if(t.isTextOverflowing || (t.GetComponentInParent<Button>() != null && t.textInfo.lineCount>1))throw new InvalidOperationException("Text desbordat: "+nom+" / "+t.name+" / "+t.text);}
            UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});
            RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();
            Directory.CreateDirectory("output/captures/"+carpeta);File.WriteAllBytes("output/captures/"+carpeta+"/"+nom+"-"+w+"x"+h+".png",tex.EncodeToPNG());
        }
        finally
        {
            for(int i=0;i<canvases.Length;i++)if(canvases[i]!=null){canvases[i].renderMode=modes[i];canvases[i].worldCamera=cameras[i];canvases[i].planeDistance=dist[i];}
            for(int i=0;i<objectesUI.Length;i++)if(objectesUI[i]!=null)objectesUI[i].layer=capes[i];
            if(reticula!=null)reticula.anchoredPosition=posReticula;
            cam.cullingMask=mascares;cam.targetTexture=vell;cam.aspect=aspecte;RenderTexture.active=act;rt.Release();Object.Destroy(rt);Object.Destroy(tex);
        }
    }
    static IEnumerator Formats(string nom)
    {foreach(var mida in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(1280,800)})yield return Capturar(nom,mida.x,mida.y);proves.Add(nom+": Canvas real a 720p, 1080p i 16:10 sense text desbordat");}
    static IEnumerator Provar()
    {
        var s=SessioPartida.Instancia;yield return Esperar(()=>!s.Carregant&&s.Estat.Fase==FasePartida.Menu,"Menu");
        original=InputSystem.settings;config=Object.Instantiate(original);config.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        config.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings=config;
        teclat=InputSystem.AddDevice<Keyboard>("PresentacioTeclat");ratoli=InputSystem.AddDevice<Mouse>("PresentacioRatoli");
        var musica=Object.FindAnyObjectByType<MusicaRescue>();var font=musica.GetComponent<AudioSource>();
        Exigir(font.clip!=null&&font.loop&&font.isPlaying,"Música persistent activa des del menú");
        var menu=Object.FindAnyObjectByType<MenuPrincipal>();yield return Formats("menu");
        menu.MostrarAjuda();yield return Formats("ajuda");yield return Tecla(Key.Escape);Exigir(menu.inici.activeSelf,"Escape retorna de l'ajuda");
        menu.MostrarCredits();yield return Formats("credits");yield return Tecla(Key.Escape);
        yield return Tecla(Key.DownArrow);Exigir(EventSystem.current.currentSelectedGameObject!=menu.botoInici.gameObject,"Navegació de teclat canvia selecció al menú");
        var capa=musica.GetComponents<AudioSource>().Single(a=>a.clip==musica.impuls);
        Exigir(capa.isPlaying&&capa.clip.samples==font.clip.samples&&capa.clip.frequency==font.clip.frequency&&capa.loop&&font.loop,"Tema i percussió sincronitzables amb bucles de la mateixa durada");
        s.SonsUI.Confirmar();s.AnarAAcces(3);Exigir(s.SonsUI.GetComponent<AudioSource>().isPlaying,"Confirmació UI no es talla en iniciar la càrrega");yield return Esperar(()=>!s.Carregant&&s.PermetControl&&s.BossActual!=null,"Boss");
        Exigir(Object.FindAnyObjectByType<MusicaRescue>()==musica&&Object.FindObjectsByType<AudioSource>().Count(a=>a.clip==font.clip)==1,"Canvi d'escena conserva la mateixa música sense duplicats");
        yield return new WaitForSeconds(1.7f);
        var b=s.BossActual;var j=s.JugadorActual;
        Exigir(j.Combat!=null,"HUD amb jugador i combat reals");
        InputSystem.QueueStateEvent(ratoli,new MouseState{position=j.Combat.cameraApuntat.WorldToScreenPoint(b.transform.TransformPoint(new Vector3(4,1,-1)))});
        yield return null;yield return null;yield return null;
        Exigir(j.Combat.BlancProtegit,"Retícula identifica cuirassa protegida sense confirmar dany");
        InputSystem.QueueStateEvent(ratoli,new MouseState{position=j.Combat.MiraPantalla}.WithButton(MouseButton.Left));
        float bloqueigFins=Time.time+1.5f;
        while(!j.Combat.BloqueigRecent&&Time.time<bloqueigFins)yield return null;
        Exigir(j.Combat.BloqueigRecent&&!j.Combat.ImpacteRecent,"Projectil real a cuirassa confirma bloqueig i no impacte de dany");
        InputSystem.QueueStateEvent(ratoli,new MouseState{position=j.Combat.MiraPantalla});
        yield return Formats("boss");
        yield return Tecla(Key.Escape);Exigir(s.Estat.Fase==FasePartida.Pausa&&AudioListener.pause,"Pausa atura el temps i l'àudio de joc");
        Exigir(s.SonsUI.GetComponent<AudioSource>().ignoreListenerPause,"Font UI configurada per continuar durant pausa");
        var seleccionat=EventSystem.current.currentSelectedGameObject;yield return Tecla(Key.RightArrow);
        Exigir(EventSystem.current.currentSelectedGameObject!=seleccionat,"Pausa permet seleccionar menú amb teclat");yield return Capturar("pausa");
        yield return Tecla(Key.Escape);
        // Fixture explícit de màxims/escut crític/fase 2; no compta com a prova de dificultat.
        j.escut=20;s.Estat.ReposarBombes(99);j.Combat.MillorarLaser();b.Salut.RebreImpacte(new ImpacteCombat(2100,b.nucli.position,EquipCombat.Jugador,j.gameObject));
        s.MostrarAvis("BOMBES AL MÀXIM",EstilInterficie.Cian,3);yield return Formats("boss-critic-maxims");
        var sons=j.Combat.objectes;for(int i=0;i<50;i++)sons.So(ObjectesCombat.SoCombat.Laser);
        Exigir(sons.GetComponents<AudioSource>().Length==6,"Sis veus de combat limitades sense crear fonts per tret");
        s.TornarAlMenu();yield return Esperar(()=>!s.Carregant&&s.Estat.Fase==FasePartida.Menu,"Retorn");
        Exigir(Object.FindObjectsByType<ProjectilCombat>().Length==0&&Object.FindObjectsByType<EfecteCombat>().Length==0,"Retorn retira projectils i efectes");
        // Derrota per perills reals, sense tocar salut: reposició fixa amb WASD i sense disparar.
        s.AnarAAcces(3);yield return Esperar(()=>!s.Carregant&&s.PermetControl,"Intent derrota");
        PilotMovimentReal.PosicioFixada=Vector2.zero;PilotMovimentReal.Disparar=false;PilotMovimentReal.Recollir=false;
        float t=Time.realtimeSinceStartup;
        while(s.Estat.Fase!=FasePartida.Derrota){if(Time.realtimeSinceStartup-t>320)throw new TimeoutException("Derrota sense disparar");PilotMovimentReal.Actualitzar(teclat,ratoli);yield return null;}
        Exigir(s.Estat.Vides==0,"Derrota real sense modificar salut o vides");yield return Formats("derrota");
        // Botó real seleccionat de nova partida.
        EventSystem.current.currentSelectedGameObject.GetComponent<Button>().onClick.Invoke();
        yield return Esperar(()=>s.Historia.Activa,"Introducció de la nova partida");
        Exigir(s.Estat.Vides==3&&!s.Estat.LaserDoble&&s.Estat.Bombes==2,"Botó de reinici restaura recursos inicials");
        if(SessionState.GetBool(Clau+".curt",false))
        {
            Acabar(true,"Marges, navegació, derrota i reinici en tres formats, sense repetir la ruta");
            yield break;
        }
        yield return Formats("historia");s.Historia.Ometre();
        yield return Esperar(()=>s.PermetControl,"Joc després intro");
        s.AnarAAcces(0);yield return Esperar(()=>!s.Carregant&&s.PermetControl,"Inici ruta");
        PilotMovimentReal.PosicioFixada=null;PilotMovimentReal.Disparar=true;PilotMovimentReal.Recollir=true;
        var fotos=new HashSet<string>();t=Time.realtimeSinceStartup;
        while(s.Estat.Fase!=FasePartida.Victoria)
        {
            if(Time.realtimeSinceStartup-t>650)throw new TimeoutException("Ruta x1");
            if(Time.timeScale!=1)throw new InvalidOperationException("Cal velocitat x1");
            if(s.Carregant)carrega+=Time.unscaledDeltaTime;else if(s.Historia.Activa)cinema+=Time.unscaledDeltaTime;else if(s.PermetControl)actiu+=Time.unscaledDeltaTime;
            if(s.PermetControl)
            {
                PilotMovimentReal.Actualitzar(teclat,ratoli);
                if(s.Estat.Vides!=3)throw new InvalidOperationException("Mort en ruta x1");
                string escena=SceneManager.GetActiveScene().name;
                var rail=s.JugadorActual.GetComponentInParent<SplineAnimate>();
                if((rail==null||!rail.enabled||rail.NormalizedTime>.35f)&&fotos.Add(escena))
                {
                    var etiqueta=s.transform.Find("InterficieSessio/HUDCombat/Tram").GetComponent<TMP_Text>();
                    Exigir(etiqueta.text.EndsWith("CP "+(int)s.Estat.Checkpoint),escena+": HUD reflecteix checkpoint real després del canvi de tram");
                    yield return Formats(escena);
                }
                // Temps observat de l'Editor amb dibuix continu; no equival al temps GPU o a FPS de build.
                if(!Application.isBatchMode&&((escena=="Riu"&&rail.NormalizedTime>.30f&&rail.NormalizedTime<.48f)||escena=="PlanetaBoss"))frames.Add(Time.unscaledDeltaTime*1000);
                AudioListener.GetOutputData(mostra,0);for(int i=0;i<mostra.Length;i++)picAudio=Mathf.Max(picAudio,Mathf.Abs(mostra[i]));++mostresAudio;
            }
            yield return null;
        }
        Exigir(s.Estat.Vides==3&&s.Estat.Checkpoint==PuntControl.Espai,"Ruta x1 amb WASD arriba a victòria sense morts i només dos CP");
        yield return Formats("victoria");
        s.TornarAlMenu();yield return Esperar(()=>!s.Carregant&&s.Estat.Fase==FasePartida.Menu,"Menu final");
        Exigir(Object.FindAnyObjectByType<MusicaRescue>()==musica&&Object.FindObjectsByType<ObjectesCombat>().Length==0,"Sessió final sense duplicar música ni deixar combat");
        Acabar(true,"Revisió integrada completa; falta valoració humana, escolta i Windows");
    }
    static void Acabar(bool correcte,string detall)
    {
        if(acabant)return;acabant=true;SessionState.SetBool(Clau,false);Application.logMessageReceived-=Log;EditorApplication.update-=Bucle;
        Time.timeScale=1;AudioListener.pause=false;if(teclat!=null&&teclat.added)InputSystem.RemoveDevice(teclat);if(ratoli!=null&&ratoli.added)InputSystem.RemoveDevice(ratoli);
        if(original!=null)InputSystem.settings=original;if(config!=null)Object.Destroy(config);frames.Sort();
        Directory.CreateDirectory("output/logs");File.WriteAllText(SessionState.GetBool(Clau+".curt",false)?"output/logs/validacio-presentacio-retocs.json":"output/logs/validacio-presentacio.json",JsonUtility.ToJson(new Informe{correcte=correcte,unity=Application.unityVersion,plataforma=Application.platform.ToString(),detall=detall,
            modalitat="WASD/Input System x1 amb apuntat ideal i coneixement d'amenaces; sense teletransport ni curació durant ruta/derrota. Fixture crític/màxims separat. Captures amb Canvas reals temporalment en ScreenSpaceCamera/RenderTexture, no finestra nativa. Frames només Editor GUI, no build. Pic d'àudio mostrejat, no escolta ni prova completa de saturació.",comprovacions=proves.ToArray(),incidenciesEditor=incidencies.ToArray(),actiu=actiu,cinema=cinema,carrega=carrega,picAudio=picAudio,mostresAudio=mostresAudio,frames=frames.Count,frameMitjaMs=frames.Count>0?frames.Average():0,frameP95Ms=frames.Count>0?frames[(int)((frames.Count-1)*.95)]:0},true));
        SessionState.EraseBool(Clau+".curt");SessionState.SetBool(Clau+".fi",true);SessionState.SetInt(Clau+".codi",correcte?0:1);Debug.Log("Rescue PRESENTACIO "+correcte+": "+detall);EditorApplication.ExitPlaymode();
    }
}
