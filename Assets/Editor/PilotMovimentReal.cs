using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Només Editor: moviment exclusiu per WASD, apuntat ideal. No cura, teletransporta ni canvia el rellotge.
public static class PilotMovimentReal
{
    private static Jugador anterior;
    private static Collider[] obstacles;
    private static Vector3 posMarc;
    private static Vector3 velocitatMarc;
    public static int MaxProjectils,MaxEnemics;
    public static bool Disparar=true,Recollir=true;
    public static float ErrorApuntatPixels;
    public static Vector2? PosicioFixada;
    public static void Actualitzar(Keyboard teclat,Mouse ratoli)
    {
        var s=SessioPartida.Instancia;var j=s.JugadorActual;
        if(!s.PermetControl||j==null){InputSystem.QueueStateEvent(teclat,new KeyboardState());InputSystem.QueueStateEvent(ratoli,new MouseState());return;}
        // Combat exigeix alliberar els botons després d'una càrrega. Respectar aquest contracte.
        if(!j.Combat.EntradaPreparada)
        {
            InputSystem.QueueStateEvent(teclat,new KeyboardState());
            InputSystem.QueueStateEvent(ratoli,new MouseState{position=new Vector2(Screen.width/2f,Screen.height/2f)});return;
        }
        var marc=j.transform.parent;
        if(j!=anterior)
        {
            anterior=j;posMarc=marc.position;
            var r=Object.FindAnyObjectByType<CreaRiu>();
            obstacles=r.GetComponentsInChildren<Collider>(true).Where(c=>c.GetComponentInParent<ZonaDany>()!=null||c.GetComponentInParent<DestrueixPont>()!=null).ToArray();
        }
        velocitatMarc=Enemic.VelocitatDesplacament(marc.position-posMarc,Time.deltaTime);posMarc=marc.position;
        Vector2 preferida=new Vector2(-2.15f,1.08f);var boss=s.BossActual;
        var enemics=Object.FindObjectsByType<Enemic>().Where(e=>e.Fase!=FaseEnemic.Retirat).ToArray();
        var projectils=Object.FindObjectsByType<ProjectilCombat>().Where(p=>p.Equip==EquipCombat.Hostil).ToArray();
        MaxProjectils=Mathf.Max(MaxProjectils,projectils.Length);MaxEnemics=Mathf.Max(MaxEnemics,enemics.Length);
        if(boss!=null)
        {
            if(boss.Fase==FaseBoss.AvisBarrido||boss.Fase==FaseBoss.Barrido)preferida=new Vector2(j.transform.localPosition.x,boss.AlturaFeix>=0?-1.08f:1.08f);
            else if(boss.Fase==FaseBoss.AvisRafega||boss.Fase==FaseBoss.Rafega)
            {float x=marc.InverseTransformPoint(boss.PuntFixat).x;preferida=new Vector2(x>=0?-2.1f:2.1f,0);}
            else preferida=new Vector2(j.transform.localPosition.x,0);
        }
        else if(Recollir)
        {
            var p=Object.FindObjectsByType<RecollibleCombat>().Where(p=>!p.Recollit&&p.PosicioLocal.z>-.5f&&p.PosicioLocal.z<24).OrderBy(p=>p.PosicioLocal.z).FirstOrDefault();
            if(p!=null)preferida=new Vector2(p.PosicioLocal.x,p.PosicioLocal.y);
        }
        Vector2 desti=preferida;
        if(boss==null)
        {
            var candidats=new List<Vector2>{preferida};
            foreach(float x in new[]{-2.15f,0,2.15f})foreach(float y in new[]{-1.08f,0,1.08f})candidats.Add(new Vector2(x,y));
            float millor=float.PositiveInfinity;
            foreach(var c in candidats)
            {
                float cost=(c-preferida).sqrMagnitude*.3f+(c-(Vector2)j.transform.localPosition).sqrMagnitude*.1f;
                foreach(var e in enemics)
                    if(e.Fase==FaseEnemic.Avis||e.Fase==FaseEnemic.Rafega||e.Fase==FaseEnemic.Carrega)
                    {Vector2 p=(Vector2)marc.InverseTransformPoint(e.PuntFixat);cost+=Mathf.Max(0,1.7f-Vector2.Distance(c,p))*12;}
                foreach(var col in obstacles)
                {
                    if(col==null||!col.enabled||!col.gameObject.activeInHierarchy)continue;
                    Vector3 local=marc.InverseTransformPoint(col.bounds.center);if(local.z< -3||local.z>50)continue;
                    for(float z=0;z<=38;z+=3)
                    {Vector3 p=marc.TransformPoint(new Vector3(c.x,c.y,z));if(Vector3.Distance(col.ClosestPoint(p),p)<.65f){cost+=1000;break;}}
                }
                if(!Recollir)
                    foreach(var premi in Object.FindObjectsByType<RecollibleCombat>())
                    {
                        Vector3 p=premi.PosicioLocal;
                        if(!premi.Recollit&&p.z>=-1&&p.z<5)cost+=Mathf.Max(0,1.8f-Vector2.Distance(c,(Vector2)p))*40;
                    }
                foreach(var p in projectils)
                {
                    Vector3 origen=marc.InverseTransformPoint(p.transform.position),v=marc.InverseTransformDirection(p.VelocitatMundial-velocitatMarc);
                    if(v.z>=-.1f)continue;float t=-origen.z/v.z;
                    if(t>0&&t<1.4f)cost+=Mathf.Max(0,1.0f-Vector2.Distance(c,(Vector2)(origen+v*t)))*15;
                }
                if(cost<millor){millor=cost;desti=c;}
            }
        }
        if(PosicioFixada.HasValue)desti=PosicioFixada.Value;
        Vector2 error=desti-(Vector2)j.transform.localPosition-j.VelocitatLocal*.08f;
        var keys=new List<Key>();if(error.x<-.08f)keys.Add(Key.A);if(error.x>.08f)keys.Add(Key.D);if(error.y<-.08f)keys.Add(Key.S);if(error.y>.08f)keys.Add(Key.W);
        InputSystem.QueueStateEvent(teclat,new KeyboardState(keys.ToArray()));
        Vector3? blanc=boss!=null?(Vector3?)boss.nucli.position:enemics.Where(e=>marc.InverseTransformPoint(e.transform.position).z>0).OrderBy(e=>(e.transform.position-j.transform.position).sqrMagnitude).Select(e=>(Vector3?)e.transform.position).FirstOrDefault();
        var mouse=new MouseState{position=new Vector2(Screen.width/2f,Screen.height/2f)};
        if(blanc.HasValue){mouse.position=(Vector2)j.Combat.cameraApuntat.WorldToScreenPoint(blanc.Value)+new Vector2(Mathf.Sin(Time.time*.7f),Mathf.Cos(Time.time*.9f))*ErrorApuntatPixels;if(Disparar)mouse=mouse.WithButton(MouseButton.Left);}
        InputSystem.QueueStateEvent(ratoli,mouse);
    }
}
