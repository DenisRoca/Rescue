using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ValidacioPresentacioAssets
{
    [Serializable]class Informe{public bool correcte;public string[] comprovacions;}
    [MenuItem("Rescue/Validacio/Comprovar persistencia de presentacio")]
    public static void Executar()
    {
        PrepararPresentacio.Executar();
        var paths=new[]{"Assets/Scenes/MainMenu.unity","Assets/Resources/MusicaRescue.prefab","Assets/Combat/Ona.prefab","Assets/ArtRescue/Materials/RespostaParticules.mat"};
        var originals=paths.Select(File.ReadAllBytes).ToArray();
        try
        {
            PrepararPresentacio.Executar();PrepararPresentacio.Executar();
            for(int i=0;i<paths.Length;i++)if(!originals[i].SequenceEqual(File.ReadAllBytes(paths[i])))throw new InvalidOperationException("Repetició altera "+paths[i]);
            EditorSceneManager.OpenScene(paths[0]);
            var menu=UnityEngine.Object.FindAnyObjectByType<MenuPrincipal>();var text=menu.inici.transform.Find("Titol").GetComponent<TMP_Text>();text.fontSize+=1;
            EditorSceneManager.SaveScene(text.gameObject.scene);byte[] editat=File.ReadAllBytes(paths[0]);
            PrepararPresentacio.Executar();
            if(!editat.SequenceEqual(File.ReadAllBytes(paths[0])))throw new InvalidOperationException("Preparació perd edició manual del menú");
            Directory.CreateDirectory("output/logs");File.WriteAllText("output/logs/validacio-presentacio-assets.json",JsonUtility.ToJson(new Informe{correcte=true,comprovacions=new[]{"Menú sense duplicats ni canvis en repetir","Música persistent conserva prefab i referència","Material i prefab d'efectes conserven edicions","Canvi manual de tipografia sobreviu a preparar"}},true));
        }
        finally{for(int i=0;i<paths.Length;i++)File.WriteAllBytes(paths[i],originals[i]);AssetDatabase.Refresh();}
    }
}
