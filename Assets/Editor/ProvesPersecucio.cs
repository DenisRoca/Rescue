using System;
using System.Collections;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Splines;
using Object=UnityEngine.Object;

// Fixtures identificats; la ruta comparativa x1 es fa separadament a RevisioRitme.
public static class ProvesPersecucio
{
    static IEnumerator Esperar(Func<bool> condicio,string cas,float limit=15)
    {float fi=Time.realtimeSinceStartup+limit;while(!condicio()){if(Time.realtimeSinceStartup>fi)throw new TimeoutException(cas);yield return null;}}
    public static IEnumerator Executar(Keyboard teclat,Mouse ratoli,Action<bool,string> exigir)
    {
        var s=SessioPartida.Instancia;s.AnarAAcces(0);
        yield return Esperar(()=>!s.Carregant&&s.PermetControl&&s.JugadorActual!=null,"Fixtures 6F");
        var j=s.JugadorActual;var marc=j.transform.parent;var seq=Object.FindAnyObjectByType<SequenciaRiu>();seq.enabled=false;
        var rail=j.GetComponentInParent<SplineAnimate>();rail.Pause();rail.enabled=false;
        foreach(var z in seq.riu.GetComponentsInChildren<ZonaDany>())z.gameObject.SetActive(false);
        foreach(var z in seq.riu.GetComponentsInChildren<DestrueixPont>())z.gameObject.SetActive(false);
        foreach(var e in Object.FindObjectsByType<Enemic>())e.Retirar();
        yield return new WaitForSeconds(1.05f);
        foreach(float dt in new[]{.0001f,.0005f,1f/144,1f/60,1f/30})
            exigir(Vector3.Distance(Enemic.VelocitatDesplacament(new Vector3(3,0,20)*dt,dt),new Vector3(3,0,20))<.001f,"Velocitat imposada coherent amb dt="+dt+" (matemàtica, no FPS)");
        exigir(Enemic.VelocitatDesplacament(Vector3.one,0)==Vector3.zero,"Delta nul no crea velocitat infinita");
        GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Enemics/RocaBaixa.prefab");
        var gate=Object.Instantiate(prefab);var pas=gate.GetComponent<MarcPas>();
        void PosarGate(Vector3 centre,Quaternion rot)
        {gate.transform.SetPositionAndRotation(centre-rot*new Vector3(pas.centre.x,pas.centre.y,pas.profunditat),rot);Physics.SyncTransforms();}
        var cols=gate.GetComponentsInChildren<Collider>();var box=j.GetComponent<Collider>();
        bool Toca(Vector3 p,Quaternion rot)=>cols.Any(c=>Physics.ComputePenetration(box,p,rot,c,c.transform.position,c.transform.rotation,out _,out _));
        exigir(gate.GetComponent<Collider>()==null&&cols.Length==4,"Marc guardat amb quatre barres, sense collider pare");
        foreach(float angle in new[]{0f,90f,180f})
        {
            var rot=Quaternion.Euler(0,angle,0);Vector3 centre=marc.position+marc.forward*100;
            PosarGate(centre,rot);
            exigir(!Toca(centre,rot)&&!Toca(centre+rot*new Vector3(.8f,.4f,0),rot)
                &&Toca(centre+rot*new Vector3(1.8f,0,0),rot),"Centre/marge lliures i barra sòlida a "+angle+" graus");
        }
        gate.transform.localScale=new Vector3(-1,1,1);PosarGate(marc.position+marc.forward*100,marc.rotation);
        exigir(!Toca(pas.CentreMon,marc.rotation),"El mirall visual no omple l'obertura física");gate.transform.localScale=Vector3.one;
        j.transform.localPosition=new Vector3(-2.2f,1.08f,0);int escut=j.escut;
        PilotMovimentReal.PosicioFixada=Vector2.zero;PilotMovimentReal.Disparar=false;PilotMovimentReal.Recollir=false;
        float inici=Time.time;while(Time.time-inici<2)
        {
            PosarGate(marc.TransformPoint(new Vector3(0,0,32-(Time.time-inici)*20)),marc.rotation);
            PilotMovimentReal.Actualitzar(teclat,ratoli);yield return null;
        }
        exigir(j.escut==escut&&Mathf.Abs(j.transform.localPosition.x)<.2f&&Mathf.Abs(j.transform.localPosition.y)<.2f,"Obertura creuada amb WASD, acceleració i hitbox reals (fixture de marc mòbil)");
        PosarGate(marc.position,marc.rotation);j.transform.localPosition=new Vector3(1.8f,0,0);
        InputSystem.QueueStateEvent(teclat,new KeyboardState());yield return new WaitForSeconds(.15f);
        exigir(j.escut==escut-15,"Contacte físic amb barra causa 15");
        yield return new WaitForSeconds(.6f);j.transform.localPosition=new Vector3(-1.8f,0,0);yield return new WaitForSeconds(.15f);
        exigir(j.escut==escut-15,"Una altra barra del mateix marc no repeteix el càstig després de 0,5 s");
        Object.Destroy(gate);j.transform.localPosition=Vector3.zero;yield return null;
        // Oclusió sense collider: s'afegeix abans de preparar l'enemic i queda al seu conjunt visual.
        var paret=GameObject.CreatePrimitive(PrimitiveType.Cube);paret.transform.SetParent(seq.riu.transform,true);
        paret.transform.SetPositionAndRotation(marc.TransformPoint(new Vector3(0,0,8)),marc.rotation);paret.transform.localScale=new Vector3(12,10,2);
        Object.Destroy(paret.GetComponent<Collider>());yield return null;
        var torreta=Object.Instantiate(seq.onades.First(o=>o.prefab.tipus==TipusEnemic.Torreta).prefab,marc.TransformPoint(new Vector3(0,0,25)),marc.rotation,seq.objectes.transform);
        torreta.Preparar(marc,seq.objectes);yield return new WaitForSeconds(2.1f);
        exigir(torreta.TretsEmesos==0&&torreta.Fase==FaseEnemic.Presentacio,"Decoració opaca sense collider impedeix preparar un atac ocult");
        Object.Destroy(paret);yield return Esperar(()=>torreta.TretsEmesos>0,"Torreta visible",5);
        exigir(torreta.TretsEmesos>0,"Retirar oclusió recupera avís i tret, sense invulnerabilitat afegida");torreta.Retirar();seq.objectes.Netejar();yield return null;
        // Els cinc candidats antics estan ocupats, però el centre inferior és físicament lliure.
        var blocs=new GameObject("CandidatsBloquejats");
        void Bloc(Vector3 p,Vector3 mida)
        {
            var g=new GameObject("PerillFixture");g.transform.SetParent(blocs.transform,false);g.transform.SetPositionAndRotation(marc.TransformPoint(p),marc.rotation);
            var c=g.AddComponent<BoxCollider>();c.size=mida;c.isTrigger=true;g.AddComponent<ZonaDany>();
        }
        foreach(var p in new[]{new Vector2(-1.9f,1.05f),new Vector2(1.9f,1.05f),new Vector2(0,1.05f),new Vector2(-1.9f,-.8f),new Vector2(1.9f,-.8f)})Bloc(new Vector3(p.x,p.y,6),new Vector3(.35f,.3f,1));
        var supply=AssetDatabase.LoadAssetAtPath<RecollibleCombat>("Assets/Enemics/SupplyRing.prefab");
        var premi=seq.objectes.CrearRecompensa(supply,marc,marc.TransformPoint(new Vector3(0,1.05f,10)));
        yield return new WaitForSeconds(.65f);
        exigir(premi.PosicioLocal.y<.5f&&!premi.EsperantPas,"Cinc candidats antics bloquejats: es troba un corredor nou real");
        PilotMovimentReal.PosicioFixada=new Vector2(premi.PosicioLocal.x,premi.PosicioLocal.y);
        float fi=Time.time+8;while(premi!=null&&!premi.Recollit&&Time.time<fi){PilotMovimentReal.Actualitzar(teclat,ratoli);yield return null;}
        exigir(premi!=null&&premi.Recollit,"Premi del corredor alternatiu recollit físicament amb WASD");
        Object.Destroy(blocs);seq.objectes.Netejar();yield return null;
        blocs=new GameObject("PasTotalmentBloquejat");Bloc(new Vector3(0,0,6),new Vector3(8,6,1));Physics.SyncTransforms();
        premi=seq.objectes.CrearRecompensa(supply,marc,marc.TransformPoint(new Vector3(0,0,10)));Vector3 abans=premi.transform.position;int recollides=seq.objectes.RecompensesRecollides;
        yield return new WaitForSeconds(.3f);
        exigir(premi.EsperantPas&&Vector3.Distance(abans,premi.transform.position)<.001f&&!premi.Recollit&&seq.objectes.RecompensesRecollides==recollides,"Bloqueig complet: espera visible al món, sense travessar paret ni regalar recurs");
        Object.Destroy(blocs);fi=Time.time+8;
        while(premi!=null&&!premi.Recollit&&Time.time<fi){PilotMovimentReal.Actualitzar(teclat,ratoli);yield return null;}
        exigir(premi!=null&&premi.Recollit,"Aproximació ajornada reprèn trajecte i es recull una vegada en alliberar el pas");
        seq.objectes.Netejar();yield return null;
        premi=seq.objectes.CrearRecompensa(supply,marc,marc.TransformPoint(new Vector3(0,0,10)));
        while(premi!=null&&premi.PosicioLocal.z>3){PilotMovimentReal.Actualitzar(teclat,ratoli);yield return null;}
        blocs=new GameObject("BloqueigTarda");Bloc(new Vector3(0,0,2),new Vector3(8,6,1));
        yield return new WaitForSeconds(.3f);abans=premi.transform.position;yield return new WaitForSeconds(.2f);
        exigir(premi.EsperantPas&&!premi.Recollit&&Vector3.Distance(abans,premi.transform.position)<.001f,"Bloqueig tardà frena el premi abans de travessar el perill, sense saltar darrere la nau");
        Object.Destroy(blocs);fi=Time.time+5;
        while(premi!=null&&!premi.Recollit&&Time.time<fi){PilotMovimentReal.Actualitzar(teclat,ratoli);yield return null;}
        exigir(premi!=null&&premi.Recollit,"Premi ajornat tard reprèn una aproximació contínua i es recull físicament");
        seq.objectes.Netejar();PilotMovimentReal.PosicioFixada=null;PilotMovimentReal.Disparar=true;PilotMovimentReal.Recollir=true;
        // Sonda de recorregut bàsic sense recollides, amb error d'apuntat explícit. No és una partida humana.
        s.AnarAAcces(0);yield return Esperar(()=>!s.Carregant&&s.PermetControl&&s.JugadorActual!=j,"Mostra de pressió");
        bool tVist=false,pVist=false,eVist=false;float segonsBasic=0;inici=Time.time;PilotMovimentReal.Recollir=false;PilotMovimentReal.ErrorApuntatPixels=35;
        while(Time.time-inici<32&&s.Estat.Vides>=2)
        {
            PilotMovimentReal.Actualitzar(teclat,ratoli);
            if(!s.Estat.LaserDoble)segonsBasic+=Time.deltaTime;
            foreach(var e in Object.FindObjectsByType<Enemic>())
            {tVist|=e.tipus==TipusEnemic.Torreta&&e.TretsEmesos>0;pVist|=e.tipus==TipusEnemic.Patruller&&e.TretsEmesos>0;eVist|=e.tipus==TipusEnemic.Embestidor&&e.Fase==FaseEnemic.Carrega;}
            yield return null;
        }
        exigir(tVist&&pVist&&eVist,"Mostra natural de 32 s amb error de ratolí: torreta/patrulla disparen i ariet carrega");
        var recursos=s.JugadorActual.Combat.objectes;
        exigir(s.Estat.Vides>=2&&segonsBasic>10&&!PilotMovimentReal.Recollir&&recursos.RecompensesRecollides<=recursos.RecompensesCreades,
            "Mostra amb error: "+segonsBasic.ToString("F2")+" s bàsics, vides="+s.Estat.Vides+", premis="+recursos.RecompensesRecollides+"/"+recursos.RecompensesCreades+"; sense perseguir subministraments (es poden recollir incidentalment en passar-hi)");
        PilotMovimentReal.ErrorApuntatPixels=0;PilotMovimentReal.Recollir=true;
        s.TornarAlMenu();yield return Esperar(()=>!s.Carregant&&s.Estat.Fase==FasePartida.Menu,"Neteja 6F");
        exigir(Object.FindObjectsByType<MarcPas>().Length==0&&Object.FindObjectsByType<RastreHistoria>().Length==0,"Menú sense marcs ni rastre de l'intent anterior");
    }
}
