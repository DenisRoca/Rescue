using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Rellotge d'auditoria independent dels yields de captures/perfil. Exclusiu d'Editor.
[InitializeOnLoad]
public static class Tancament6G
{
    const string Clau="Rescue.Final6G";
    public static bool Nou=>SessionState.GetBool("Rescue.Final6H",false);
    public static string Etiqueta=>Nou?"6h":"6g";
    public static bool Actiu=>SessionState.GetBool(Clau,false);
    public static float Joc,Cinema,Carregues,Altres;
    static readonly Dictionary<MomentHistoria,float> moments=new Dictionary<MomentHistoria,float>();
    static int frame=-1;static bool mesurar;
    [Serializable]class Moment{public string nom;public float segons;}
    [Serializable]class Informe{public string modalitat;public float joc,cinema,carregues,altres;public Moment[] moments;}
    static Tancament6G(){EditorApplication.update+=Mostrejar;}
    public static void MostraBoss6H(){SessionState.SetBool("Rescue.Final6H",true);SessionState.SetBool("Rescue.AudioBoss6H",true);ValidacioDificultat.ComencarBoss();}
    public static void Comencar6H(){SessionState.SetBool("Rescue.Final6H",true);Comencar();}
    public static void Comencar(){SessionState.SetBool(Clau,true);ValidacioDificultat.ComencarTancament();}
    public static void IniciarRellotge(){Joc=Cinema=Carregues=Altres=0;moments.Clear();mesurar=true;}
    static void Mostrejar()
    {
        if(!Actiu||!mesurar||!EditorApplication.isPlaying||frame==Time.frameCount)return;frame=Time.frameCount;
        var s=SessioPartida.Instancia;if(s==null)return;
        if(s.Estat.Fase==FasePartida.Victoria){mesurar=false;return;}
        if(s.Historia.Activa)
        {
            Cinema+=Time.unscaledDeltaTime;var m=s.Historia.Moment;
            moments[m]=(moments.TryGetValue(m,out float t)?t:0)+Time.unscaledDeltaTime;
        }
        else if(s.Carregant)Carregues+=Time.unscaledDeltaTime;
        else if(s.PermetControl)Joc+=Time.deltaTime;
        else Altres+=Time.unscaledDeltaTime;
    }
    public static void Guardar()
    {
        mesurar=false;var l=new List<Moment>();foreach(var m in moments)l.Add(new Moment{nom=m.Key.ToString(),segons=m.Value});
        Directory.CreateDirectory("output/logs");File.WriteAllText("output/logs/rellotge-"+Etiqueta+".json",JsonUtility.ToJson(new Informe{
            modalitat="Ruta des del botó de menú amb introducció completa, WASD x1 i apuntat ideal; comptador cada frame independent de captures",joc=Joc,cinema=Cinema,carregues=Carregues,altres=Altres,moments=l.ToArray()},true));
    }
    public static int MomentsVistos=>moments.Count;
}
