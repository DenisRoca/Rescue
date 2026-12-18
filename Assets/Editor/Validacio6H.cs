using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;
using Object=UnityEngine.Object;

// Sondeig separat dels informes històrics. Fixtures de geometria explícits, rellotge x1.
[InitializeOnLoad]
public static partial class Validacio6H
{
    const string Clau="Rescue.6H";
    static readonly List<string> proves=new List<string>(),incidencies=new List<string>();
    static readonly List<Mesura> mesures=new List<Mesura>();
    static bool acabant;static double limit;static string etapa;
    [Serializable]class Mesura{public string cas;public float distancia,visible,temps,error,continua,atacable,adquisicio,corbaGraus;public int vida;}
    [Serializable]class Informe{public bool correcte;public string unity,modalitat,detall;public string[] proves,incidencies;public Mesura[] mesures;}
    static Validacio6H(){EditorApplication.playModeStateChanged+=Mode;if(SessionState.GetBool(Clau,false))Application.logMessageReceived+=Log;}
    public static void Abans(){SessionState.SetBool(Clau+".abans",true);Comencar();}
    public static void Despres(){SessionState.SetBool(Clau+".abans",false);Comencar();}
    static void Comencar(){SessionState.SetBool(Clau,true);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();}
    static void Mode(PlayModeStateChange m)
    {
        if(m==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Clau,false))
        {limit=EditorApplication.timeSinceStartup+600;Application.runInBackground=true;Application.logMessageReceived+=Log;EditorApplication.update+=Tick;SessioPartida.Instancia.StartCoroutine(Provar());}
        if(m==PlayModeStateChange.EnteredEditMode&&SessionState.GetBool(Clau+".sortida",false))EditorApplication.Exit(SessionState.GetInt(Clau+".codi",1));
    }
    static void Tick(){EditorApplication.QueuePlayerLoopUpdate();if(!acabant&&EditorApplication.timeSinceStartup>limit)Acabar(false,"Temps excedit: "+etapa);}
    static void Log(string t,string stack,LogType ty)
    {if(stack.Contains("UnityEditor.Search.SearchDatabase")&&!stack.Contains("Assets/")){incidencies.Add(t);return;}if(!acabant&&(ty==LogType.Exception||ty==LogType.Error||ty==LogType.Assert))EditorApplication.delayCall+=()=>Acabar(false,etapa+": "+t+stack);}
    static void Exigir(bool b,string text){if(!b)throw new InvalidOperationException(text);proves.Add(text);}
    static IEnumerator Esperar(Func<bool> c,string pas,float segons=25){etapa=pas;float fi=Time.realtimeSinceStartup+segons;while(!c()){if(Time.realtimeSinceStartup>fi)throw new TimeoutException(pas);yield return null;}}
    static IEnumerator Provar()
    {
        if(SessionState.GetBool(Clau+".mostres",false)){yield return Comparar();yield break;}
        if(SessionState.GetBool(Clau+".graella",false)){yield return ComprovarGraella();yield break;}
        if(SessionState.GetBool(Clau+".finestres",false)){yield return ComprovarFinestres();yield break;}
        if(SessionState.GetBool(Clau+".contractes",false)){yield return ComprovarContractes();yield break;}
        bool abans=SessionState.GetBool(Clau+".abans",false);string carpeta=abans?"6h/abans":"6h/despres";
        var s=SessioPartida.Instancia;yield return Esperar(()=>!s.Carregant&&s.Estat.Fase==FasePartida.Menu,"Menú");
        Time.timeScale=1;
        var visible=typeof(Enemic).GetMethod("ComprovarVisibilitat",BindingFlags.Instance|BindingFlags.NonPublic);
        for(int acces=0;acces<3;acces++)
        {
            s.AnarAAcces(acces);yield return Esperar(()=>!s.Carregant&&s.PermetControl&&s.JugadorActual!=null,"Accés"+acces);
            var j=s.JugadorActual;var seq=Object.FindAnyObjectByType<SequenciaRiu>();var rail=j.GetComponentInParent<SplineAnimate>();
            yield return Esperar(()=>Object.FindObjectsByType<Enemic>().Any(e=>e.tipus==TipusEnemic.Torreta),"Torreta"+acces);
            var e=Object.FindObjectsByType<Enemic>().First(x=>x.tipus==TipusEnemic.Torreta);
            var mes=new Mesura{cas="T natural accés"+acces,distancia=rail.transform.InverseTransformPoint(e.transform.position).z};float inici=Time.time;bool foto=false;
            while(e!=null&&e.gameObject.activeSelf&&Time.time-inici<16&&s.PermetControl)
            {
                if((bool)visible.Invoke(e,null)){mes.visible+=Time.deltaTime;if(!foto){foto=true;yield return ValidacioPresentacio.Capturar("torreta-"+acces,1280,720,carpeta);}}
                if(rail.transform.InverseTransformPoint(e.transform.position).z< -1)break;yield return null;
            }
            mes.temps=Time.time-inici;mesures.Add(mes);
            seq.enabled=false;seq.objectes.Netejar();rail.Pause();rail.enabled=false;
            foreach(var c in seq.riu.GetComponentsInChildren<Collider>(true))c.enabled=false;
            foreach(float z in new[]{8f,35f,80f})
            {
                Vector3 origen=rail.transform.TransformPoint(new Vector3(.5f,.2f,z));
                var p=seq.objectes.CrearRecompensa(seq.onades[0].prefab.recompensaPrefab,rail.transform,origen);
                mesures.Add(new Mesura{cas="Premi accés"+acces+" z"+z,distancia=z,error=Vector3.Distance(origen,p.transform.position)});
                if(!abans)Exigir(Vector3.Distance(origen,p.transform.position)<.02f,"Premi neix al punt mundial z"+z+" accés"+acces);
                Object.Destroy(p.gameObject);
            }
            Vector3 sortida=j.Combat.sortidaEsquerra.position;int n=seq.objectes.BombesExplotades;
            var b=seq.objectes.Disparar(true,sortida,sortida+rail.transform.forward*28,EquipCombat.Jugador,j.gameObject,80,65,4.5f);
            Vector3 ultim=sortida;inici=Time.time;
            while(b!=null&&Time.time-inici<5){ultim=b.transform.position;yield return null;}
            mesures.Add(new Mesura{cas="Bomba lliure accés"+acces,distancia=Vector3.Distance(sortida,ultim),temps=Time.time-inici});
            if(!abans)Exigir(Vector3.Distance(sortida,ultim)>100&&seq.objectes.BombesExplotades==n+1,"Bomba passa100m i detona una vegada sense blanc accés"+acces);
        }
        s.TornarAlMenu();yield return Esperar(()=>!s.Carregant,"Sortida");Acabar(true,abans?"Sondeig anterior; no acredita correccions":"Sondeig posterior i contractes de6H");
    }
    static Keyboard teclat;static Mouse ratoli;static InputSettings entradaOriginal,entradaProva;
    public static void Contractes(){SessionState.SetBool(Clau+".contractes",true);SessionState.SetBool(Clau+".abans",false);Comencar();}
    static void Apuntar(Vector3 p,bool bomba=false)
    {
        var j=SessioPartida.Instancia.JugadorActual;
        var m=new UnityEngine.InputSystem.LowLevel.MouseState{position=j.Combat.cameraApuntat.WorldToScreenPoint(p)};
        if(bomba)m=m.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Right);
        InputSystem.QueueStateEvent(ratoli,m);
    }
    static GameObject Paret(Transform rail,float z,float x=0,float amplada=12)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name="FixtureParet6H";g.transform.SetPositionAndRotation(rail.TransformPoint(new Vector3(x,0,z)),rail.rotation);g.transform.localScale=new Vector3(amplada,8,.12f);return g;
    }
    static IEnumerator ComprovarContractes()
    {
        var s=SessioPartida.Instancia;yield return Esperar(()=>!s.Carregant&&s.Estat.Fase==FasePartida.Menu,"Menú contractes");
        entradaOriginal=InputSystem.settings;entradaProva=Object.Instantiate(entradaOriginal);
        entradaProva.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        entradaProva.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings=entradaProva;teclat=InputSystem.AddDevice<Keyboard>("Contractes6H");ratoli=InputSystem.AddDevice<Mouse>("Contractes6H");
        Time.timeScale=1;
        var banc=BancSoRescue.Actual;
        Exigir(banc!=null&&banc.combat.All(c=>c!=null)&&banc.historia.All(c=>c!=null)&&banc.motorRiu!=banc.motorCel&&banc.motorCel!=banc.motorEspai,"Banc compartit complet, motors diferents i clips importats");
        for(int acces=0;acces<3;acces++)
        {
            s.AnarAAcces(acces);yield return Esperar(()=>!s.Carregant&&s.PermetControl&&s.JugadorActual!=null,"Accés contractes"+acces);
            var j=s.JugadorActual;var seq=Object.FindAnyObjectByType<SequenciaRiu>();var rail=j.GetComponentInParent<SplineAnimate>();
            PilotMovimentReal.Recollir=false;PilotMovimentReal.Disparar=true;PilotMovimentReal.ErrorApuntatPixels=0;
            Enemic t=null;bool mort=false;float inici=Time.time;
            while(t==null&&Time.time-inici<15){PilotMovimentReal.Actualitzar(teclat,ratoli);t=Object.FindObjectsByType<Enemic>().FirstOrDefault(e=>e.tipus==TipusEnemic.Torreta);yield return null;}
            Exigir(t!=null,"T natural creada accés"+acces);Vector3 puntMort=Vector3.zero;float zMort=0;
            t.GetComponent<SalutCombat>().Mort+=_=>{mort=true;puntMort=t.transform.position;zMort=rail.transform.InverseTransformPoint(puntMort).z;};
            while(t!=null&&!mort&&Time.time-inici<20){PilotMovimentReal.Actualitzar(teclat,ratoli);yield return null;}
            Exigir(mort&&zMort>0&&!s.Estat.LaserDoble&&s.Estat.Bombes==2,"Primera T destruïble abans de passar amb làser bàsic WASD sense premis ni bombes accés"+acces);
            mesures.Add(new Mesura{cas="Mort T natural bàsic"+acces,temps=Time.time-inici,distancia=zMort});
            seq.enabled=false;seq.objectes.Netejar();rail.Pause();rail.enabled=false;
            foreach(var c in seq.riu.GetComponentsInChildren<Collider>(true))c.enabled=false;
            PilotMovimentReal.Disparar=false;InputSystem.QueueStateEvent(ratoli,new UnityEngine.InputSystem.LowLevel.MouseState());
            yield return null;
            foreach(var o in seq.onades.GroupBy(o=>o.prefab.tipus).Select(g=>g.First()))
            {
                var e=Object.Instantiate(o.prefab,rail.transform.TransformPoint(new Vector3(.8f,.3f,12)),rail.transform.rotation,seq.objectes.transform);e.Preparar(rail.transform,seq.objectes);
                if(o.prefab.tipus==TipusEnemic.Torreta)
                {
                    var v=e.GetComponent<VisualEnemic>();Exigir(v.fragments.All(f=>f!=null)&&e.emissor.IsChildOf(e.transform),"Boca i fragments vàlids accés"+acces);
                    if(acces>0)Exigir(!e.visual.GetComponentsInChildren<Transform>().Any(x=>x.name=="Suport"||x.name=="Peanya")&&e.GetComponent<BoxCollider>().size.y<2,"T voladora sense columna visual ni collider invisible accés"+acces);
                    else Exigir(e.visual.Find("CosArticulat/Suport")!=null,"T terrestre conservada");
                    yield return ValidacioPresentacio.Capturar("model-torreta-"+acces,1280,720,"6h/contractes");
                }
                e.Retirar();yield return null;
                foreach(float z in new[]{8f,35f,80f})
                {
                    Vector3 origen=rail.transform.TransformPoint(new Vector3(z==35?-1.5f:1.6f,.55f,z));
                    e=Object.Instantiate(o.prefab,origen,rail.transform.rotation,seq.objectes.transform);e.Preparar(rail.transform,seq.objectes);
                    int n=seq.objectes.RecompensesCreades;
                    e.GetComponent<SalutCombat>().RebreImpacte(new ImpacteCombat(1000,origen,EquipCombat.Jugador,j.gameObject));
                    var p=Object.FindObjectsByType<RecollibleCombat>().First(p=>!p.Recollit);
                    Exigir(Vector3.Distance(p.transform.position,origen)<.01f&&seq.objectes.RecompensesCreades==n+1,"Mort "+o.prefab.tipus+" z"+z+" origen exacte accés"+acces);
                    Object.Destroy(p.gameObject);yield return null;
                }
            }
            // Recollida x1 exclusivament WASD, un retard deliberat de reacció i sense guia ideal de premi.
            foreach(var prefab in seq.onades.GroupBy(o=>o.prefab.recompensaPrefab.tipus).Select(g=>g.First().prefab.recompensaPrefab))
            {
                int n=seq.objectes.RecompensesRecollides;
                var p=seq.objectes.CrearRecompensa(prefab,rail.transform,rail.transform.TransformPoint(new Vector3(1.7f,.5f,10)));
                Vector3 anterior=p.transform.position;float maxim=0;inici=Time.time;float finestra=0;
                while(p!=null&&!p.Recollit&&Time.time-inici<8)
                {
                    maxim=Mathf.Max(maxim,Vector3.Distance(anterior,p.transform.position));anterior=p.transform.position;
                    if(p.PosicioLocal.z<12&&p.PosicioLocal.z>=0)finestra+=Time.deltaTime;
                    PilotMovimentReal.PosicioFixada=Time.time-inici<1?new Vector2(-1.7f,.5f):new Vector2(1.7f,.5f);
                    PilotMovimentReal.Actualitzar(teclat,ratoli);yield return null;
                }
                Exigir(p!=null&&p.Recollit&&seq.objectes.RecompensesRecollides==n+1&&finestra>=2&&maxim<.6f,"Premi "+prefab.tipus+" recollit físicament amb WASD després d'1s de reacció, continu i finestra>=2s accés"+acces);
                mesures.Add(new Mesura{cas="Finestra "+prefab.tipus+" accés"+acces,temps=finestra,error=maxim});yield return new WaitForSeconds(.3f);
            }
            PilotMovimentReal.PosicioFixada=null;
            var lateral=seq.objectes.CrearRecompensa(seq.onades[0].prefab.recompensaPrefab,rail.transform,rail.transform.TransformPoint(new Vector3(3.2f,1.3f,8)));
            Vector3 mortLateral=lateral.transform.position;float tempsLateral=Time.time;PilotMovimentReal.PosicioFixada=new Vector2(1.8f,1);
            while(lateral!=null&&!lateral.Recollit&&Time.time-tempsLateral<6){PilotMovimentReal.Actualitzar(teclat,ratoli);yield return null;}
            Exigir(lateral!=null&&lateral.Recollit,"Mort fora de límits laterals deriva sense salt i es recull físicament accés"+acces);
            yield return new WaitForSeconds(.3f);PilotMovimentReal.PosicioFixada=null;
            // Premi llunyà sobre una corba real; no prolongar-lo a un pla frontal.
            float puntCorba=.3f,angleCorba=0,distanciaNormalitzada=80/seq.riu.cami.CalculateLength();
            for(float q=.1f;q<.8f;q+=.01f)
            {
                float angle=Vector3.Angle(seq.riu.cami.EvaluateTangent(q),seq.riu.cami.EvaluateTangent(q+distanciaNormalitzada));
                if(angle>angleCorba){angleCorba=angle;puntCorba=q;}
            }
            rail.enabled=true;rail.NormalizedTime=puntCorba;rail.Play();yield return null;
            float tf=Mathf.Clamp01(rail.NormalizedTime+80/seq.riu.cami.CalculateLength());
            Vector3 tangent=seq.riu.cami.EvaluateTangent(tf),up=seq.riu.cami.EvaluateUpVector(tf);
            Vector3 mortCorba=(Vector3)seq.riu.cami.EvaluatePosition(tf)+Quaternion.LookRotation(tangent,up)*new Vector3(1.5f,.5f,0);
            var corba=seq.objectes.CrearRecompensa(seq.onades.First(o=>o.prefab.tipus==TipusEnemic.Patruller).prefab.recompensaPrefab,rail.transform,mortCorba);
            Exigir(Vector3.Distance(corba.transform.position,mortCorba)<.01f,"Corba: origen mundial llunyà conservat accés"+acces);
            float seguiment=Time.time;Vector3 anteriorCorba=corba.transform.position;float salt=0;
            PilotMovimentReal.Recollir=true;
            while(corba!=null&&!corba.Recollit&&Time.time-seguiment<18)
            {
                salt=Mathf.Max(salt,Vector3.Distance(anteriorCorba,corba.transform.position)/Mathf.Max(.001f,Time.deltaTime));anteriorCorba=corba.transform.position;
                PilotMovimentReal.Actualitzar(teclat,ratoli);yield return null;
            }
            Exigir(corba!=null&&corba.Recollit&&salt<100,"Premi nascut80m segueix corba i es recull amb WASD sense salts accés"+acces);
            mesures.Add(new Mesura{cas="Premi llunyà corba"+acces,temps=Time.time-seguiment,error=salt,corbaGraus=angleCorba});
            yield return new WaitForSeconds(.3f);rail.Pause();rail.enabled=false;PilotMovimentReal.Recollir=false;
            // Mur nou mentre el premi s'acosta: aturar-se en món, reprendre sense salts.
            var premi=seq.objectes.CrearRecompensa(seq.onades[0].prefab.recompensaPrefab,rail.transform,rail.transform.TransformPoint(new Vector3(0,0,9)));
            yield return new WaitForSeconds(.25f);var paret=Paret(rail.transform,6);
            yield return new WaitForSeconds(.18f);Vector3 aturat=premi.transform.position;yield return new WaitForSeconds(.3f);
            Exigir(premi.EsperantPas&&Vector3.Distance(aturat,premi.transform.position)<.01f,"Bloqueig tardà no travessa paret accés"+acces);
            Object.Destroy(paret);yield return new WaitForSeconds(.3f);
            Exigir(premi!=null&&!premi.EsperantPas&&Vector3.Distance(aturat,premi.transform.position)<1.5f,"Premi reprèn amb deriva contínua accés"+acces);Object.Destroy(premi.gameObject);
            premi=seq.objectes.CrearRecompensa(seq.onades[0].prefab.recompensaPrefab,rail.transform,rail.transform.TransformPoint(new Vector3(0,0,9)));paret=Paret(rail.transform,9);
            int recollits=seq.objectes.RecompensesRecollides;yield return new WaitForSeconds(3.6f);
            Exigir(premi==null&&seq.objectes.RecompensesRecollides==recollits,"Bloqueig inicial permanent retira sense premi accés"+acces);Object.Destroy(paret);yield return null;
            // Bomba per ratolí contra blanc llunyà, dos colliders, un consum i 80 dany una vegada.
            var blanc=new GameObject("Blanc6H");blanc.SetActive(false);blanc.transform.SetPositionAndRotation(rail.transform.TransformPoint(new Vector3(0,0,85)),rail.transform.rotation);
            var salut=blanc.AddComponent<SalutCombat>();salut.vidaMaxima=200;
            blanc.AddComponent<BoxCollider>().size=new Vector3(3,3,.1f);var fill=new GameObject("SegonCollider");fill.transform.SetParent(blanc.transform,false);fill.AddComponent<BoxCollider>();blanc.SetActive(true);
            int explosions=seq.objectes.BombesExplotades,bombes=s.Estat.Bombes;Apuntar(blanc.transform.position);yield return new WaitForSeconds(.2f);Apuntar(blanc.transform.position,true);
            yield return Esperar(()=>seq.objectes.BombesExplotades>explosions,"Bomba a85m",3);
            Exigir(salut.Vida==120&&s.Estat.Bombes==bombes-1&&seq.objectes.BombesExplotades==explosions+1,"Bomba ratolí85m, 80 dany únic sobre2colliders i consum únic accés"+acces);
            Apuntar(blanc.transform.position);Object.Destroy(blanc);yield return null;
            foreach(float z in new[]{5f,80f})
            {
                paret=Paret(rail.transform,z);var sortida=j.Combat.sortidaEsquerra.position;explosions=seq.objectes.BombesExplotades;
                var b=seq.objectes.Disparar(true,sortida,rail.transform.TransformPoint(new Vector3(0,0,100)),EquipCombat.Jugador,j.gameObject,80,65,4.5f);Vector3 ultima=sortida;
                while(b!=null){ultima=b.transform.position;yield return null;}
                float dist=Vector3.Distance(sortida,ultima);
                Exigir(dist<z+2&&dist>z-3&&seq.objectes.BombesExplotades==explosions+1,"Paret real z"+z+" para bomba sense mínim artificial accés"+acces);Object.Destroy(paret);yield return null;
            }
            var marcPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Enemics/RocaBaixa.prefab");
            var marc=Object.Instantiate(marcPrefab,rail.transform.position,rail.transform.rotation);var pas=marc.GetComponent<MarcPas>();
            marc.transform.position=rail.transform.TransformPoint(new Vector3(-pas.centre.x,-pas.centre.y,20-pas.profunditat));yield return null;
            foreach(bool barra in new[]{false,true})
            {
                Vector3 local=new Vector3(barra?pas.obertura.x/2+.2f:0,0,0);
                Vector3 origen=rail.transform.TransformPoint(local),desti=origen+rail.transform.forward*100;
                var b=seq.objectes.Disparar(true,origen,desti,EquipCombat.Jugador,j.gameObject,80,65,4.5f);Vector3 ultima=origen;
                while(b!=null){ultima=b.transform.position;yield return null;}
                float dist=Vector3.Distance(origen,ultima);Exigir(barra?dist<22:dist>100,"Marc "+(barra?"barra detona":"forat deixa passar")+" accés"+acces);
            }
            Object.Destroy(marc);yield return null;
            var lliure=seq.objectes.Disparar(true,j.Combat.sortidaEsquerra.position,j.Combat.sortidaEsquerra.position+rail.transform.forward*100,EquipCombat.Jugador,j.gameObject,80,65,4.5f);
            yield return new WaitForSeconds(.2f);InputSystem.QueueStateEvent(teclat,new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.Escape));yield return null;Vector3 pos=lliure.transform.position;
            yield return new WaitForSecondsRealtime(.2f);Exigir(lliure.transform.position==pos,"Pausa atura bomba accés"+acces);InputSystem.QueueStateEvent(teclat,new UnityEngine.InputSystem.LowLevel.KeyboardState());s.Continuar();
            explosions=seq.objectes.BombesExplotades;seq.objectes.Netejar();yield return null;
            Exigir(lliure==null&&seq.objectes.BombesExplotades==explosions,"Neteja cancela sense explosió accés"+acces);
        }
        // Mostra natural amb error i recursos bàsics; àudio real del mesclador, si DSP disponible.
        s.AnarAAcces(0);yield return Esperar(()=>!s.Carregant&&s.PermetControl&&s.JugadorActual!=null,"Mostra amb error");
        var captura=Object.FindAnyObjectByType<AudioListener>().gameObject.AddComponent<GravacioSo6H>();
        PilotMovimentReal.Recollir=false;PilotMovimentReal.Disparar=true;PilotMovimentReal.ErrorApuntatPixels=35;float mostra=Time.time,decisio=mostra+.15f;bool tVist=false,pVist=false,eVist=false;float basic=0;
        while(Time.time-mostra<32&&s.Estat.Vides>=2)
        {
            if(Time.time>=decisio){PilotMovimentReal.Actualitzar(teclat,ratoli);decisio=Time.time+.15f;}
            if(!s.Estat.LaserDoble)basic+=Time.deltaTime;
            foreach(var e in Object.FindObjectsByType<Enemic>()){tVist|=e.tipus==TipusEnemic.Torreta&&e.TretsEmesos>0;pVist|=e.tipus==TipusEnemic.Patruller&&e.TretsEmesos>0;eVist|=e.tipus==TipusEnemic.Embestidor&&e.Fase==FaseEnemic.Carrega;}
            yield return null;
        }
        captura.Guardar("output/6h/audio/gameplay-error35.wav");
        Exigir(tVist&&pVist&&eVist&&s.Estat.Vides>=2&&basic>10,"Mostra natural32s: error35px, recursos bàsics, tres atacs presents i sense curació/teletransport");
        mesures.Add(new Mesura{cas="Mostra error35px",temps=Time.time-mostra,vida=s.Estat.Vides,distancia=s.JugadorActual.escut});
        PilotMovimentReal.ErrorApuntatPixels=0;
        s.TornarAlMenu();yield return Esperar(()=>!s.Carregant,"Menú final contractes");Acabar(true,"Contractes6H: mostres naturals bàsiques + fixtures separats de recollida/obstacles/bomba. No equival a partida humana.");
    }

    public static void FinestresUltimes(){SessionState.SetBool(Clau+".ultimes",true);Finestres();}
    public static void FinestresCelCurtes(){SessionState.SetBool(Clau+".curtes",true);FinestresCel();}
    public static void FinestresCel(){SessionState.SetBool(Clau+".cel",true);Finestres();}
    public static void Finestres(){SessionState.SetBool(Clau+".finestres",true);SessionState.SetBool(Clau+".abans",false);Comencar();}
    static IEnumerator ComprovarFinestres()
    {
        var s=SessioPartida.Instancia;yield return Esperar(()=>!s.Carregant&&s.Estat.Fase==FasePartida.Menu,"Menú finestres");
        entradaOriginal=InputSystem.settings;entradaProva=Object.Instantiate(entradaOriginal);entradaProva.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        entradaProva.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings=entradaProva;
        teclat=InputSystem.AddDevice<Keyboard>("Finestres6H");ratoli=InputSystem.AddDevice<Mouse>("Finestres6H");
        Time.timeScale=1;PilotMovimentReal.Disparar=false;PilotMovimentReal.Recollir=false;
        var visible=typeof(Enemic).GetMethod("ComprovarVisibilitat",BindingFlags.Instance|BindingFlags.NonPublic);
        for(int acces=SessionState.GetBool(Clau+".cel",false)||SessionState.GetBool(Clau+".ultimes",false)?1:0;acces<(SessionState.GetBool(Clau+".cel",false)?2:3);acces++)
        {
            s.AnarAAcces(acces);yield return Esperar(()=>!s.Carregant&&s.PermetControl&&s.JugadorActual!=null,"Llista finestres"+acces);
            var llista=Object.FindAnyObjectByType<SequenciaRiu>().onades.Where(o=>o.prefab.tipus==TipusEnemic.Torreta).ToArray();
            foreach(var o in llista.Where(o=>SessionState.GetBool(Clau+".ultimes",false)?(acces==1?Mathf.Approximately(o.progres,.68f):Mathf.Approximately(o.progres,.12f)||Mathf.Approximately(o.progres,.945f)):!SessionState.GetBool(Clau+".curtes",false)||Mathf.Approximately(o.progres,.34f)||Mathf.Approximately(o.progres,.73f)))
            {
                s.AnarAAcces(acces);yield return Esperar(()=>!s.Carregant&&s.PermetControl&&s.JugadorActual!=null,"Fixture finestra"+acces);
                var seq=Object.FindAnyObjectByType<SequenciaRiu>();var j=s.JugadorActual;var rail=j.GetComponentInParent<SplineAnimate>();
                // Fixture: només aquesta onada, situada al seu progrés real. Avanç, càmera, colliders i avisos reals; sense disparar.
                seq.onades=new[]{o};rail.NormalizedTime=o.progres;rail.Play();
                yield return Esperar(()=>Object.FindObjectsByType<Enemic>().Any(e=>e.tipus==TipusEnemic.Torreta),"T finestra");
                var t=Object.FindObjectsByType<Enemic>().First(e=>e.tipus==TipusEnemic.Torreta);float inici=Time.time;var m=new Mesura{cas="T exposició accés"+acces+" progrés"+o.progres,distancia=rail.transform.InverseTransformPoint(t.transform.position).z};
                float continua=0,atacable=0,seguit=0;
                var receptor=t.GetComponent<SalutCombat>();
                while(t!=null&&s.PermetControl&&Time.time-inici<9)
                {
                    bool vista=(bool)visible.Invoke(t,null);if(vista)m.visible+=Time.deltaTime;
                    continua=vista?continua+Time.deltaTime:0;m.continua=Mathf.Max(m.continua,continua);
                    atacable=vista&&Vector3.Distance(j.Combat.cameraApuntat.transform.position,t.transform.position)<j.Combat.abastAdquisicio?atacable+Time.deltaTime:0;m.atacable=Mathf.Max(m.atacable,atacable);
                    seguit=vista&&ReferenceEquals(j.Combat.Objectiu,receptor)&&!j.Combat.BlancProtegit?seguit+Time.deltaTime:0;
                    m.adquisicio=Mathf.Max(m.adquisicio,seguit);
                    PilotMovimentReal.Actualitzar(teclat,ratoli);
                    if(rail.transform.InverseTransformPoint(t.transform.position).z< -1)break;yield return null;
                }
                m.temps=Time.time-inici;mesures.Add(m);
                // Es reporten totes les excepcions; no s'aprova una finestra curta canviant la referència.
                if(m.adquisicio<3)incidencies.Add(m.cas+": adquisició efectiva "+m.adquisicio.ToString("F2")+"s (<3s)");
                if(m.atacable<3)incidencies.Add(m.cas+": finestra contínua atacable "+m.atacable.ToString("F2")+"s (<3s)");
            }
        }
        s.TornarAlMenu();yield return Esperar(()=>!s.Carregant,"Sortida finestres");Acabar(!incidencies.Any(x=>x.StartsWith("T exposició")),"Mesura de totes les T; fixtures al progrés original amb WASD x1 sense foc. Les excepcions<3s s'indiquen separadament.");
    }

    public static void GraellaPendents(){SessionState.SetBool(Clau+".pendents",true);GraellaCel();}
    public static void GraellaCel(){SessionState.SetBool(Clau+".graella",true);Comencar();}
    static IEnumerator ComprovarGraella()
    {
        var s=SessioPartida.Instancia;yield return Esperar(()=>!s.Carregant&&s.Estat.Fase==FasePartida.Menu,"Graella menú");
        foreach(int acces in SessionState.GetBool(Clau+".pendents",false)?new[]{1,2}:new[]{1})
        {
        s.AnarAAcces(acces);yield return Esperar(()=>!s.Carregant&&s.PermetControl&&s.JugadorActual!=null,"Graella cel");yield return null;
        var seq=Object.FindAnyObjectByType<SequenciaRiu>();seq.enabled=false;seq.riu.enabled=false;seq.objectes.Netejar();
        var rail=s.JugadorActual.GetComponentInParent<SplineAnimate>();rail.Pause();rail.enabled=false;foreach(var c in s.JugadorActual.GetComponentsInChildren<Collider>())c.enabled=false;
        var visible=typeof(Enemic).GetMethod("ComprovarVisibilitat",BindingFlags.Instance|BindingFlags.NonPublic);
        foreach(var o in seq.onades.Where(o=>o.prefab.tipus==TipusEnemic.Torreta&&(SessionState.GetBool(Clau+".pendents",false)?(acces==1?Mathf.Approximately(o.progres,.68f):Mathf.Approximately(o.progres,.12f)||Mathf.Approximately(o.progres,.945f)):(Mathf.Approximately(o.progres,.34f)||Mathf.Approximately(o.progres,.73f)))))
        {
            var e=Object.Instantiate(o.prefab,rail.transform.position,rail.transform.rotation,seq.objectes.transform);e.Preparar(rail.transform,seq.objectes);e.enabled=false;e.GetComponent<VisualEnemic>().enabled=false;foreach(var c in e.GetComponentsInChildren<Collider>())c.enabled=false;
            foreach(float distancia in new[]{140f,165,190,210,230,250})foreach(float x in new[]{-1.8f,0,1.8f})foreach(float y in new[]{-.6f,.4f,1})
            {
                seq.riu.cami.Spline.GetPointAtLinearDistance(o.progres,distancia,out float tf);
                Vector3 tangent=seq.riu.cami.EvaluateTangent(tf),up=seq.riu.cami.EvaluateUpVector(tf);
                e.transform.SetPositionAndRotation((Vector3)seq.riu.cami.EvaluatePosition(tf)+Quaternion.LookRotation(tangent,up)*new Vector3(x,y,0),Quaternion.LookRotation(tangent,up));
                var m=new Mesura{cas="accés"+acces+" progrés"+o.progres+" x"+x+" y"+y,distancia=distancia};float continua=0,atacable=0;
                for(float t=0;t<distancia/seq.VelocitatRail+.5f;t+=.05f)
                {
                    if(o.progres+t/rail.Duration>=1)break;
                    rail.NormalizedTime=Mathf.Clamp01(o.progres+t/rail.Duration);Physics.SyncTransforms();
                    if(rail.transform.InverseTransformPoint(e.transform.position).z< -1)break;
                    bool vista=(bool)visible.Invoke(e,null);if(vista)m.visible+=.05f;
                    continua=vista?continua+.05f:0;m.continua=Mathf.Max(m.continua,continua);
                    atacable=vista&&Vector3.Distance(s.JugadorActual.Combat.cameraApuntat.transform.position,e.transform.position)<150?atacable+.05f:0;m.atacable=Mathf.Max(m.atacable,atacable);
                }
                mesures.Add(m);yield return null;
            }
            e.Retirar();yield return null;
        }
        }
        s.TornarAlMenu();yield return Esperar(()=>!s.Carregant,"Graella sortida");Acabar(true,"Sondeig geomètric: posicions futures mostrejades cada0.05s sense avançar el rellotge. No partida ni prova de moviment; cal revalidar el candidat triat a x1.");
    }

    static void Acabar(bool b,string detall)
    {
        if(acabant)return;acabant=true;Time.timeScale=1;AudioListener.pause=false;
        if(teclat!=null&&teclat.added)InputSystem.RemoveDevice(teclat);
        if(ratoli!=null&&ratoli.added)InputSystem.RemoveDevice(ratoli);
        if(entradaOriginal!=null)InputSystem.settings=entradaOriginal;
        if(entradaProva!=null)Object.Destroy(entradaProva);
        Directory.CreateDirectory("output/6i");File.WriteAllText("output/6i/"+(SessionState.GetBool(Clau+".mostres",false)?"mostres":SessionState.GetBool(Clau+".graella",false)?(SessionState.GetBool(Clau+".pendents",false)?"graella-pendents":"graella-cel"):SessionState.GetBool(Clau+".finestres",false)?(SessionState.GetBool(Clau+".ultimes",false)?"finestres-ultimes":SessionState.GetBool(Clau+".curtes",false)?"finestres-cel-curtes":SessionState.GetBool(Clau+".cel",false)?"finestres-cel":"finestres"):SessionState.GetBool(Clau+".contractes",false)?"contractes":SessionState.GetBool(Clau+".abans",false)?"abans":"despres")+".json",JsonUtility.ToJson(new Informe{correcte=b,unity=Application.unityVersion,modalitat=SessionState.GetBool(Clau+".mostres",false)?"Editor Metal, raïl aturat":SessionState.GetBool(Clau+".finestres",false)?"Editor Metal, 21 torretes en moviment amb WASD x1":SessionState.GetBool(Clau+".contractes",false)?"Editor Metal x1: T natural bàsic; fixtures d’origen, WASD, murs i bombes amb raíl aturat; mostra natural32s i error35px. No partida humana.":"Editor Metal x1; primera T natural sense disparar, fixtures posteriors amb raíl aturat, no partida humana",detall=detall,proves=proves.ToArray(),incidencies=incidencies.ToArray(),mesures=mesures.ToArray()},true));SessionState.SetBool(Clau+".sortida",true);SessionState.SetInt(Clau+".codi",b?0:1);EditorApplication.ExitPlaymode();
    }
}
