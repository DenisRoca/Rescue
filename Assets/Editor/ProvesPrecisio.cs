using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;
using Object=UnityEngine.Object;

// Prova física de la predicció en un tram corbat real; el jugador es mou només per Input System.
public static class ProvesPrecisio
{
    static IEnumerator Esperar(Func<bool> condicio,Keyboard k,Mouse m,string cas,float limit=8)
    {
        float fi=Time.realtimeSinceStartup+limit;
        while(!condicio()){if(Time.realtimeSinceStartup>fi)throw new TimeoutException(cas);PilotMovimentReal.Actualitzar(k,m);yield return null;}
    }
    public static IEnumerator Executar(Keyboard k,Mouse m,Action<bool,string> exigir)
    {
        var s=SessioPartida.Instancia;s.AnarAAcces(0);
        yield return Esperar(()=>!s.Carregant&&s.PermetControl&&s.JugadorActual!=null,k,m,"Inici precisió",25);
        var j=s.JugadorActual;var seq=Object.FindAnyObjectByType<SequenciaRiu>();seq.enabled=false;
        foreach(var z in seq.riu.GetComponentsInChildren<ZonaDany>())z.gameObject.SetActive(false);
        foreach(var z in seq.riu.GetComponentsInChildren<DestrueixPont>())z.gameObject.SetActive(false);
        seq.objectes.Netejar();var rail=j.GetComponentInParent<SplineAnimate>();rail.NormalizedTime=.15f;rail.Play();
        PilotMovimentReal.Disparar=false;PilotMovimentReal.Recollir=false;PilotMovimentReal.PosicioFixada=Vector2.zero;
        yield return null;yield return null;
        float fins=Time.time+.5f;
        while(Time.time<fins){PilotMovimentReal.Actualitzar(k,m);yield return null;}
        exigir(Vector3.Distance(seq.PuntFutur(Vector3.zero,0),rail.transform.position)<.05f,"Predicció usa el mateix punt/tangent de spline que el raíl executat (corba real)");
        var prefab=seq.onades.First(o=>o.prefab.tipus==TipusEnemic.Patruller).prefab;
        Enemic Crear()
        {
            var e=Object.Instantiate(prefab,rail.transform.TransformPoint(new Vector3(1,.4f,24)),rail.transform.rotation,seq.objectes.transform);
            e.Preparar(rail.transform,seq.objectes);return e;
        }
        var primer=Crear();int escut=j.escut;
        yield return Esperar(()=>primer.Fase==FaseEnemic.Avis,k,m,"Guia en corba");
        yield return null;
        yield return ValidacioPresentacio.Capturar("guia-corba",1280,720,"retocs");
        yield return Esperar(()=>j.escut<escut,k,m,"Tret intercepta posició mantinguda en corba");
        exigir(primer.TretsEmesos>0&&j.escut<escut,"Amb X/Y mantinguts, el tret previst intercepta físicament el jugador en moviment forçat corbat");
        seq.objectes.Netejar();yield return null;j.PrepararReaparicio();var segon=Crear();
        yield return Esperar(()=>segon.Fase==FaseEnemic.Avis,k,m,"Avís per esquivar");
        Vector3 fixat=segon.PuntFixat;PilotMovimentReal.PosicioFixada=new Vector2(-2.1f,0);
        yield return Esperar(()=>segon.TretsEmesos>=3,k,m,"Ràfega corba compromesa");
        fins=Time.time+1.3f;
        while(Time.time<fins){PilotMovimentReal.Actualitzar(k,m);yield return null;}
        exigir(j.escut==100&&j.transform.localPosition.x< -1.5f,"El mateix atac precís en corba es pot esquivar amb WASD després de fixar, sense roll ni homing");
        yield return ValidacioPresentacio.Capturar("atac-corba-esquivat",1280,720,"retocs");
        seq.objectes.Netejar();PilotMovimentReal.PosicioFixada=null;PilotMovimentReal.Disparar=true;PilotMovimentReal.Recollir=true;
        s.TornarAlMenu();yield return Esperar(()=>!s.Carregant&&s.Estat.Fase==FasePartida.Menu,k,m,"Sortida precisió",25);
    }
}
