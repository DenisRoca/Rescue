using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

// Mostres reproduïbles de pas, visió i abast. Escena real, raïl aturat.
public static partial class Validacio6H
{
    public static void Mostres()
    {
        SessionState.SetBool(Clau+".mostres",true);
        Comencar();
    }

    static IEnumerator Comparar()
    {
        var s=SessioPartida.Instancia;
        yield return Esperar(()=>!s.Carregant&&s.Estat.Fase==FasePartida.Menu,"Menú");
        entradaOriginal=InputSystem.settings;
        entradaProva=Object.Instantiate(entradaOriginal);
        entradaProva.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        entradaProva.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings=entradaProva;
        ratoli=InputSystem.AddDevice<Mouse>("Mostres");
        for(int i=0;i<3;i++)
        {
            s.AnarAAcces(i);
            yield return Esperar(()=>!s.Carregant&&s.PermetControl&&s.JugadorActual!=null,"Accés"+i);
            var j=s.JugadorActual;
            var seq=Object.FindAnyObjectByType<SequenciaRiu>();
            var rail=seq.Rail;
            seq.enabled=false;
            rail.Pause();rail.enabled=false;
            seq.objectes.Netejar();
            var cam=j.Combat.cameraApuntat;
            Apuntar(rail.transform.TransformPoint(Vector3.forward*40));
            yield return new WaitForSeconds(.65f);
            var b=new Bounds(Vector3.zero,Vector3.zero);
            foreach(var r in j.Visual.GetComponentsInChildren<MeshRenderer>())
            {
                if(!r.enabled)continue;
                var m=rail.transform.worldToLocalMatrix*r.localToWorldMatrix;
                var box=r.localBounds;
                for(int k=0;k<8;k++) b.Encapsulate(m.MultiplyPoint3x4(box.center+Vector3.Scale(box.extents,new Vector3((k&1)==0?-1:1,(k&2)==0?-1:1,(k&4)==0?-1:1))));
            }
            Debug.Log($"MOSTRA {i} silueta {b} velocitat {seq.VelocitatRail} camera {rail.transform.InverseTransformPoint(cam.transform.position)}");
            foreach(var p in seq.riu.obstaclePrefabs)
            {
                var g=Object.Instantiate(p,rail.transform.position,rail.transform.rotation);
                var pas=g.GetComponent<MarcPas>();
                var centre=pas!=null?pas.CentreMon:g.GetComponentInChildren<Collider>().bounds.center;
                Vector3 origen=rail.transform.position-centre;
                foreach(int z in new[]{10,3,-2})
                {
                    g.transform.position=rail.transform.position+origen+rail.transform.forward*z;
                    Physics.SyncTransforms();yield return null;
                    yield return ValidacioPresentacio.Capturar(p.name+"-"+z,1280,720,"mostres");
                    bool visible=g.GetComponentsInChildren<MeshRenderer>().Any(r=>r.enabled);
                    Exigir(visible==(z>0),p.name+" visibilitat z="+z);
                    if(z==3&&pas!=null)
                    {
                        int escut=j.escut;
                        g.transform.position=rail.transform.position+origen;
                        Physics.SyncTransforms();
                        yield return new WaitForSeconds(.1f);
                        Exigir(j.escut==escut,p.name+" centre lliure");
                        Apuntar(rail.transform.TransformPoint(new Vector3(7,3,28)));
                        Exigir(j.Combat.IniciarRoll(1),"Inici del roll amb inclinació");
                        yield return new WaitForSeconds(.35f);
                        Exigir(Quaternion.Angle(Quaternion.identity,j.Combat.OrientacioApuntat)<30,"El marc no desvia els canons cap enrere");
                        yield return new WaitForSeconds(.3f);
                        Exigir(j.escut==escut,p.name+" inclinat i roll centrat sense dany");
                        Apuntar(rail.transform.TransformPoint(Vector3.forward*40));
                        yield return new WaitForSeconds(.35f);
                        g.transform.position-=rail.transform.right*(pas.obertura.x/2-b.extents.x+.12f);
                        Physics.SyncTransforms();
                        yield return new WaitForSeconds(.2f);
                        Exigir(j.escut==escut-15,p.name+" fregament de l'ala una sola vegada");
                    }
                }
                Object.Destroy(g);yield return null;
            }
            foreach(var col in seq.riu.GetComponentsInChildren<Collider>(true))col.enabled=false;
            var diana=AssetDatabase.LoadAssetAtPath<SalutCombat>("Assets/Combat/Diana.prefab");
            foreach(int z in new[]{130,80})
            {
                var d=Object.Instantiate(diana,rail.transform.TransformPoint(Vector3.forward*z),rail.transform.rotation);
                Apuntar(d.transform.position);yield return null;yield return null;yield return null;
                Debug.Log($"MOSTRA {i} z={z} adquirit={j.Combat.BlancApuntat} punt={Vector3.Distance(j.transform.position,j.Combat.PuntApuntat)}");
                yield return ValidacioPresentacio.Capturar("abast-"+i+"-"+z,1280,720,"mostres");
                var c=j.Combat;
                Exigir(ReferenceEquals(c.Objectiu,d)&&c.ViaBomba==(z==130?CombatJugador.Trajectoria.ForaAbast:CombatJugador.Trajectoria.Lliure),"Abast "+z+" accés "+i);
                if(z==80)
                {
                    var obstacle=GameObject.CreatePrimitive(PrimitiveType.Cube);
                    obstacle.transform.localScale=Vector3.one*.25f;
                    Vector3 boca=(c.sortidaEsquerra.position+c.sortidaDreta.position)/2;
                    obstacle.transform.position=Vector3.MoveTowards(boca,c.PuntApuntat,3);
                    Physics.SyncTransforms();yield return null;yield return null;
                    Exigir(ReferenceEquals(c.Objectiu,d)&&c.ViaBomba==CombatJugador.Trajectoria.Bloquejada,"Boca obstruïda amb càmera lliure "+i);
                    obstacle.transform.position=Vector3.MoveTowards(cam.transform.position,d.transform.position,10);
                    Physics.SyncTransforms();yield return null;yield return null;
                    Exigir(!c.BlancApuntat&&c.ViaBomba==CombatJugador.Trajectoria.Bloquejada,"Càmera obstruïda "+i);
                    Object.Destroy(obstacle);
                }
                Object.Destroy(d);yield return null;
            }
            if(i==1)
            {
                var patrol=seq.onades.First(o=>o.prefab.tipus==TipusEnemic.Patruller).prefab;
                var e=Object.Instantiate(patrol,rail.transform.TransformPoint(new Vector3(1,0,28)),rail.transform.rotation,seq.objectes.transform);
                e.Preparar(rail.transform,seq.objectes);
                yield return new WaitForSeconds(e.duradaPatrulla-.1f);
                Exigir(e!=null&&cam.WorldToViewportPoint(e.transform.position).x<0&&e.Fase==FaseEnemic.Recarrega&&!e.RecompensaEmesa,"Patrulla fora de pantalla sense atac ni premi");
                if(e!=null)Debug.Log("MOSTRA patruller -0.1s "+cam.WorldToViewportPoint(e.transform.position));
                yield return ValidacioPresentacio.Capturar("sortida",1280,720,"mostres");
                yield return new WaitForSeconds(.2f);
                Exigir(e==null,"Patrulla retirada");
            }
        }
        s.TornarAlMenu();yield return Esperar(()=>!s.Carregant,"Fi");
        Acabar(true,"Mostres visuals amb raïl aturat");
    }
}
