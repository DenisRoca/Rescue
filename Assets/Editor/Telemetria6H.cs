using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

// Mesura independent del pilot i les captures; mai modifica entitats del joc.
[InitializeOnLoad]
public static class Telemetria6H
{
    [Serializable]class Fila {public string escena,tipus;public float naixement,primeraVista=-1,primerTret=-1,final=-1,visible,finestra;public bool mort,recollit;public float zInicial;}
    [Serializable]class Informe{public string modalitat="Ruta menú-victòria x1 amb WASD i apuntat ideal; temps absolut des de Play Mode. Finestra de premi: Z−1..12 dins X/Y; si es recull aviat és un límit inferior, no la finestra potencial.";public Fila[] enemics,premis;}
    static readonly Dictionary<Object,Fila> enemics=new Dictionary<Object,Fila>(),premis=new Dictionary<Object,Fila>();
    static readonly MethodInfo visible=typeof(Enemic).GetMethod("ComprovarVisibilitat",BindingFlags.Instance|BindingFlags.NonPublic);
    static float proper;static int frame=-1;
    static Telemetria6H(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Mode;}
    static void Mode(PlayModeStateChange m)
    {
        if(m!=PlayModeStateChange.ExitingPlayMode||!Tancament6G.Nou)return;
        Directory.CreateDirectory("output/6h");File.WriteAllText(SessionState.GetBool("Rescue.AudioBoss6H",false)?"output/6h/cronologia-boss-basico.json":"output/6h/cronologia.json",JsonUtility.ToJson(new Informe{enemics=enemics.Values.ToArray(),premis=premis.Values.ToArray()},true));
    }
    static GravacioSo6H gravacio;static string etiquetaAudio;
    static void Gravar(SessioPartida s)
    {
        string etiqueta=s.Historia.Activa?"historia-"+s.Historia.Moment:s.PermetControl&&s.BossActual!=null&&!s.BossActual.Salut.Destruit?(SessionState.GetBool("Rescue.AudioBoss6H",false)?"boss-basico-fase":"boss-fase")+(s.BossActual.Enrabiat?2:1):"";
        if(etiqueta==etiquetaAudio&&gravacio!=null)return;
        if(gravacio!=null){gravacio.Guardar(gravacio.Ruta);Object.Destroy(gravacio);}
        gravacio=null;etiquetaAudio=etiqueta;
        if(etiqueta=="")return;var listener=Object.FindAnyObjectByType<AudioListener>();
        if(listener==null)return;
        gravacio=listener.gameObject.AddComponent<GravacioSo6H>();
        string nom="output/6h/audio/"+etiqueta;
        gravacio.Ruta=nom+".wav";
        for(int i=2;File.Exists(gravacio.Ruta);i++)gravacio.Ruta=nom+"-"+i+".wav";
    }
    static void Tick()
    {
        if(!Tancament6G.Nou||!EditorApplication.isPlaying||frame==Time.frameCount)return;frame=Time.frameCount;
        if(Time.time<proper)return;float pas=.05f;proper=Time.time+pas;
        var s=SessioPartida.Instancia;if(s==null)return;Gravar(s);if(!s.PermetControl)return;
        string escena=SceneManager.GetActiveScene().name;
        foreach(var e in Object.FindObjectsByType<Enemic>())
        {
            Object id=e;if(!enemics.TryGetValue(id,out var f))
            {
                f=new Fila{escena=escena,tipus=e.tipus.ToString(),naixement=Time.time,zInicial=e.MarcRail.InverseTransformPoint(e.transform.position).z};enemics[id]=f;
                e.GetComponent<SalutCombat>().Mort+=_=>{f.mort=true;f.final=Time.time;};
            }
            if((bool)visible.Invoke(e,null)){f.visible+=pas;if(f.primeraVista<0)f.primeraVista=Time.time;}
            if(e.TretsEmesos>0&&f.primerTret<0)f.primerTret=Time.time;
            if(!f.mort)f.final=Time.time;
        }
        foreach(var p in Object.FindObjectsByType<RecollibleCombat>())
        {
            Object id=p;if(!premis.TryGetValue(id,out var f)){f=new Fila{escena=escena,tipus=p.tipus.ToString(),naixement=Time.time,zInicial=p.PosicioLocal.z};premis[id]=f;}
            f.final=Time.time;f.recollit=p.Recollit;var q=p.PosicioLocal;
            if(!p.Recollit&&q.z>=-1&&q.z<12&&Mathf.Abs(q.x)<2.5f&&Mathf.Abs(q.y)<1.4f){f.finestra+=pas;if(f.primeraVista<0)f.primeraVista=Time.time;}
        }
    }
}
