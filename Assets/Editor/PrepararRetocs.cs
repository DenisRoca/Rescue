using UnityEditor;
using UnityEngine;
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
        AssetDatabase.SaveAssets();
    }
}
