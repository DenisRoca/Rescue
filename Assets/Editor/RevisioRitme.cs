using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Mostreig de revisió exclusiu d'Editor. No forma part del joc ni decideix dificultat.
[InitializeOnLoad]
public static class RevisioRitme
{
    const string Clau="Rescue.Ritme6F";
    [Serializable] public class Mostra {public string escena;public float segon;public int enemics,perills,premis,projectils;public bool decisio;public float rastre;public Vector3 posRastre,puntSpline;}
    [Serializable] class Informe {public string versio,criteri,modalitat;public Mostra[] mostres;}
    static readonly List<Mostra> mostres=new List<Mostra>();
    [Serializable] class Foto {public string fitxer,escena;public float segon;}
    [Serializable] class Fotos {public Foto[] fotogrames;}
    static readonly List<Foto> fotos=new List<Foto>();
    static bool capturant;static float properaFoto;
    static int frame=-1;static float proper;
    public static bool Activa=>SessionState.GetString(Clau,"")!="";
    static RevisioRitme(){EditorApplication.update+=Mostrejar;EditorApplication.playModeStateChanged+=Mode;}
    public static void Abans(){SessionState.SetString(Clau,"abans");ValidacioDificultat.ComencarRuta();}
    public static void Despres(){SessionState.SetString(Clau,"despres");ValidacioDificultat.ComencarRuta();}
    static void Mode(PlayModeStateChange mode)
    {
        if(mode!=PlayModeStateChange.ExitingPlayMode||!Activa)return;
        Directory.CreateDirectory("output/logs");File.WriteAllText("output/logs/ritme-6f-"+SessionState.GetString(Clau,"")+".json",JsonUtility.ToJson(new Informe{
            versio=SessionState.GetString(Clau,""),modalitat="Editor WASD x1, apuntat ideal i recollides, sense canviar salut/posició",
            criteri="Mostres cada 0,25 s: enemic amb centre al frustum (.02-.98); collider actiu de perill a Z -2..38; premi Z -1..12 dins X/Y; projectil hostil Z -2..45. És disponibilitat geomètrica aproximada, no percepció/diversió humana.",mostres=mostres.ToArray()},true));
        if(SessionState.GetString(Clau,"")=="despres")File.WriteAllText("output/captures/6f/moviment.json",JsonUtility.ToJson(new Fotos{fotogrames=fotos.ToArray()},true));
        SessionState.EraseString(Clau);
    }
    static void Mostrejar()
    {
        if(!Activa||!EditorApplication.isPlaying||frame==Time.frameCount)return;frame=Time.frameCount;
        var s=SessioPartida.Instancia;if(s==null||!s.PermetControl||s.JugadorActual==null)return;
        string nom=SceneManager.GetActiveScene().name;if(nom!="Riu"&&nom!="Cel"&&nom!="Espai")return;
        var seq=UnityEngine.Object.FindAnyObjectByType<SequenciaRiu>();var j=s.JugadorActual;var marc=j.transform.parent;var cam=j.Combat.cameraApuntat;
        float segon=seq.Progres*seq.riu.duradaObjectiu;var rastre=UnityEngine.Object.FindAnyObjectByType<RastreHistoria>();
        if(SessionState.GetString(Clau,"")=="despres"&&!capturant&&Time.time>=properaFoto)
        {
            bool historia=rastre!=null&&rastre.Visibilitat>.005f;
            if(historia||seq.PasProxim)
            {
                properaFoto=Time.time+(historia&&nom=="Riu"?.1f:.5f);capturant=true;
                string fitxer=(historia?"rastre-":"marc-")+nom+"-"+fotos.Count.ToString("D4");
                fotos.Add(new Foto{fitxer=fitxer+"-1280x720.png",escena=nom,segon=segon});s.StartCoroutine(Fotografiar(fitxer));
            }
        }
        if(Time.time<proper)return;proper=Time.time+.25f;
        var m=new Mostra{escena=nom,segon=segon,rastre=rastre!=null?rastre.Visibilitat:0,posRastre=rastre!=null?rastre.transform.position:Vector3.zero,puntSpline=rastre!=null?rastre.PuntSpline:Vector3.zero};
        foreach(var e in UnityEngine.Object.FindObjectsByType<Enemic>())
        {var v=cam.WorldToViewportPoint(e.transform.position);if(e.Fase!=FaseEnemic.Retirat&&v.z>0&&v.x>.02f&&v.x<.98f&&v.y>.02f&&v.y<.98f)++m.enemics;}
        foreach(var c in seq.riu.GetComponentsInChildren<Collider>())
        {var p=marc.InverseTransformPoint(c.bounds.center);if(c.enabled&&p.z>=-2&&p.z<=38&&(c.GetComponentInParent<ZonaDany>()!=null||c.GetComponentInParent<DestrueixPont>()!=null))++m.perills;}
        foreach(var p in UnityEngine.Object.FindObjectsByType<RecollibleCombat>())
        {var v=p.PosicioLocal;if(!p.Recollit&&v.z>=-1&&v.z<=12&&Mathf.Abs(v.x)<=2.5f&&Mathf.Abs(v.y)<=1.4f)++m.premis;}
        foreach(var p in UnityEngine.Object.FindObjectsByType<ProjectilCombat>())
        {float z=marc.InverseTransformPoint(p.transform.position).z;if(p.Equip==EquipCombat.Hostil&&z>=-2&&z<=45)++m.projectils;}
        m.decisio=m.enemics+m.perills+m.premis+m.projectils>0;mostres.Add(m);
    }    static System.Collections.IEnumerator Fotografiar(string fitxer)
    {
        try{yield return ValidacioPresentacio.Capturar(fitxer,1280,720,"6f");}
        finally{capturant=false;}
    }

}
