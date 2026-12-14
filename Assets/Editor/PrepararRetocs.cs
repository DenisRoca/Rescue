using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using System.Linq;

// Migració acotada: preserva el contingut instal·lat i les edicions posteriors.
public static class PrepararRetocs
{
    public static void Executar()
    {
        PrepararTancament.Executar();
        var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/ArtRescue/Materials/RespostaParticules.mat");
        foreach(TipusEnemic tipus in System.Enum.GetValues(typeof(TipusEnemic)))
        {
            string path="Assets/Enemics/"+tipus+".prefab";var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var v=root.GetComponent<VisualEnemic>();if(v.versioGuia>=1)continue;
                var l=root.GetComponent<Enemic>().trajectoria;l.sharedMaterial=mat;l.numCapVertices=4;l.alignment=LineAlignment.View;
                l.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;l.receiveShadows=false;
                v.versioGuia=1;PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        var setup=EditorSceneManager.GetSceneManagerSetup();
        try
        {
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
            var menu=Object.FindAnyObjectByType<MenuPrincipal>();
            var text=menu.ajuda.transform.Find("Text").GetComponent<TMP_Text>();
            if(text.text.Contains("Clic dret · bomba\n"))
            {
                text.text=text.text.Replace("Clic dret · bomba\n","Clic dret · bomba d'àrea (grups)\n");
                EditorSceneManager.SaveScene(scene);
            }
        }
        finally{if(setup.Any(s=>s.isLoaded&&s.isActive))EditorSceneManager.RestoreSceneManagerSetup(setup);else EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");}
        AssetDatabase.SaveAssets();
    }
}
