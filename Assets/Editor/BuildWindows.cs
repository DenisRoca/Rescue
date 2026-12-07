using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildWindows
{
    [MenuItem("Rescue/Build/Windows x64")]
    public static void Construir()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            throw new InvalidOperationException("Atura Play Mode i espera que acabi la compilació.");
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
            throw new BuildFailedException("Falta Windows Build Support en aquesta instal·lació de Unity 6000.5.0f1.");
        string[] escenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (!escenes.Contains("Assets/Scenes/MainMenu.unity") || !escenes.Contains("Assets/Scenes/Riu.unity"))
            throw new BuildFailedException("MainMenu i Riu han d'estar habilitades a Build Settings.");
        string ruta = Path.GetFullPath("output/windows/Rescue.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(ruta));
        BuildReport informe = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = escenes, locationPathName = ruta,
            target = BuildTarget.StandaloneWindows64, options = BuildOptions.None
        });
        string resum = $"Resultat: {informe.summary.result}; errors: {informe.summary.totalErrors}; "
            + $"avisos: {informe.summary.totalWarnings}; bytes: {informe.summary.totalSize}.";
        File.WriteAllText("output/windows/build-result.txt", resum + Environment.NewLine);
        if (informe.summary.result != BuildResult.Succeeded) throw new BuildFailedException(resum);
        Debug.Log($"Rescue: build creada a {ruta}. {resum} Encara cal executar-la en Windows.");
    }
}
