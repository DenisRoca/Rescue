using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;

public static class MostraRendiment
{
    [Serializable] private class Informe
    {
        public string unity, plataforma, gpu, cpu, resolucio, condicions;
        public int mostres, aiguaActiva, scriptsAiguaActius, llums, projectils;
        public double cpuMitjanaMs, cpuP95Ms, gcMitjanaBytes, batchesMitjana;
        public bool cpuDisponible, gcDisponible, batchesDisponible;
    }
    public static IEnumerator Mesurar(Keyboard teclat, Mouse ratoli, string context="Inici de riu")
    {
        using (var cpu = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 1))
        using (var gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame", 1))
        using (var batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count", 1))
        {
            var temps = new List<double>(); var memoria = new List<double>(); var dibuixos = new List<double>();
            for (int i = 0; i < 160; ++i)
            {
                PilotProvaTrams.Actualitzar(teclat, ratoli); yield return null;
                if (i < 40) continue;
                if (cpu.Valid && cpu.LastValue > 0) temps.Add(cpu.LastValue * 0.000001);
                if (gc.Valid) memoria.Add(gc.LastValue);
                if (batches.Valid) dibuixos.Add(batches.LastValue);
            }
            temps.Sort();
            var informe = new Informe { unity = Application.unityVersion, plataforma = Application.platform.ToString(),
                gpu = SystemInfo.graphicsDeviceName, cpu = SystemInfo.processorType, resolucio = Screen.width + "x" + Screen.height,
                condicions = context+". Editor batch amb Metal, raïl de riu i armes reals, timeScale 1. Mostra curta; Main Thread inclou cost de l'Editor i no equival a FPS de la build ni Windows.",
                mostres = 120, cpuDisponible = temps.Count > 0, gcDisponible = gc.Valid, batchesDisponible = batches.Valid,
                cpuMitjanaMs = temps.Count > 0 ? temps.Average() : 0, cpuP95Ms = temps.Count > 0 ? temps[Math.Min(temps.Count - 1, (int)(temps.Count * 0.95))] : 0,
                gcMitjanaBytes = memoria.Count > 0 ? memoria.Average() : 0, batchesMitjana = dibuixos.Count > 0 ? dibuixos.Average() : 0,
                aiguaActiva = UnityEngine.Object.FindObjectsByType<MeshRenderer>().Count(r => r.sharedMaterial != null && r.sharedMaterial.shader.name == "Rescue/SuperficieAigua")
                    + UnityEngine.Object.FindObjectsByType<AnimaAigua>().Length,
                scriptsAiguaActius = UnityEngine.Object.FindObjectsByType<AnimaAigua>().Length, llums = UnityEngine.Object.FindObjectsByType<Light>().Length,
                projectils = UnityEngine.Object.FindObjectsByType<ProjectilCombat>().Length };
            Directory.CreateDirectory("output/logs"); File.WriteAllText("output/logs/rendiment-editor.json", JsonUtility.ToJson(informe, true));
        }
    }
}
