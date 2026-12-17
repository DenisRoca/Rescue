using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;

// Render continu a textura a resolució definida. No és un perfil del Player ni FPS natius.
public static class PerfilTancament
{
    [Serializable]class Informe
    {
        public string context,unity,plataforma,cpu,gpu,modalitat,resolucio;
        public int memoriaMB,frames,maxEnemics,maxProjectils,maxVeus;
        public float joc,real;public double renderCpuMitjaMs,renderCpuP95Ms,mainThreadMitjaMs,gcMitjaBytes;
        public bool mainDisponible,gcDisponible;public string[] fases;
    }
    public static IEnumerator Mesurar(Keyboard k,Mouse m,string context)
    {
        var rt=new RenderTexture(1280,720,24);rt.Create();var render=new List<double>();var cpuTemps=new List<double>();var gcBytes=new List<double>();var fases=new HashSet<string>();
        float inici=Time.time,real=Time.realtimeSinceStartup;int enemics=0,projectils=0,veus=0;
        try
        {
            using(var cpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread",1))
            using(var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame",1))
            {
                while(Time.time-inici<6&&SessioPartida.Instancia.PermetControl)
                {
                    PilotMovimentReal.Actualitzar(k,m);var cam=SessioPartida.Instancia.JugadorActual.Combat.cameraApuntat;
                    float aspect=cam.aspect;var cron=Stopwatch.StartNew();
                    try
                    {
                        cam.aspect=1280f/720;
                        UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});
                    }
                    finally{cam.aspect=aspect;cron.Stop();}
                    render.Add(cron.Elapsed.TotalMilliseconds);
                    if(cpu.Valid&&cpu.LastValue>0)cpuTemps.Add(cpu.LastValue*.000001);
                    if(gc.Valid)gcBytes.Add(gc.LastValue);
                    enemics=Mathf.Max(enemics,UnityEngine.Object.FindObjectsByType<Enemic>().Length);
                    projectils=Mathf.Max(projectils,UnityEngine.Object.FindObjectsByType<ProjectilCombat>().Length);
                    veus=Mathf.Max(veus,UnityEngine.Object.FindObjectsByType<AudioSource>().Count(a=>a.isPlaying));
                    var boss=SessioPartida.Instancia.BossActual;if(boss!=null)fases.Add(boss.Fase.ToString());
                    yield return null;
                }
                render.Sort();Directory.CreateDirectory("output/logs");
                File.WriteAllText("output/logs/perfil-"+Tancament6G.Etiqueta+"-"+context+".json",JsonUtility.ToJson(new Informe{
                    context=context,unity=Application.unityVersion,plataforma=Application.platform.ToString(),cpu=SystemInfo.processorType,gpu=SystemInfo.graphicsDeviceName,memoriaMB=SystemInfo.systemMemorySize,
                    modalitat="Editor batch Metal, WASD x1 i apuntat ideal, render URP continu extra a RT sense Canvas. CPU inclou Editor/automatització i submissió; GC inclou pilot/consultes. No GPU/temps de presentació ni FPS/Player/Windows.",resolucio="1280x720 RT",frames=render.Count,joc=Time.time-inici,real=Time.realtimeSinceStartup-real,
                    maxEnemics=enemics,maxProjectils=projectils,maxVeus=veus,fases=fases.ToArray(),renderCpuMitjaMs=render.Count>0?render.Average():0,renderCpuP95Ms=render.Count>0?render[(int)((render.Count-1)*.95)]:0,
                    mainDisponible=cpuTemps.Count>0,gcDisponible=gc.Valid,mainThreadMitjaMs=cpuTemps.Count>0?cpuTemps.Average():0,gcMitjaBytes=gcBytes.Count>0?gcBytes.Average():0},true));
            }
        }
        finally{rt.Release();UnityEngine.Object.Destroy(rt);}
    }
}
