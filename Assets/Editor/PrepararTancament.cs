using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;
using static ArtRescueAssets;

// Ajustos concrets de la revisió del grup; només assets pendents d'aquesta migració.
public static class PrepararTancament
{
    public static void Executar()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Atura Play Mode.");
        foreach(string path in new[]{"Assets/Enemics/RocaBaixa.prefab","Assets/Nivell/RocaVolBaixa.prefab","Assets/Nivell/BarreraRestes.prefab"})
        {
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<MarcPas>();if(asset.versioGeometria>=1)continue;
            var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var p=root.GetComponent<MarcPas>();p.obertura=new Vector2(3.2f,2.4f);p.gruix=.65f;p.versioGeometria=1;
                Transform v=root.GetComponent<ZonaDany>().visual;float w=p.obertura.x,h=p.obertura.y,b=.45f;
                void Barra(string nom,Vector3 pos,Vector3 mida){var t=v.Find(nom);t.localPosition=pos;t.localScale=mida;}
                Barra("Esquerra",new Vector3(-w/2-b/2,0,0),new Vector3(b,h+2*b,p.gruix));
                Barra("Dreta",new Vector3(w/2+b/2,0,0),new Vector3(b,h+2*b,p.gruix));
                Barra("Superior",new Vector3(0,h/2+b/2,0),new Vector3(w,b,p.gruix));
                Barra("Inferior",new Vector3(0,-h/2-b/2,0),new Vector3(w,b,p.gruix));
                foreach(Transform t in v)
                {
                    if(t.name=="GuiaVertical"){t.localPosition=new Vector3(Mathf.Sign(t.localPosition.x)*w/2,0,-p.gruix/2-.025f);t.localScale=new Vector3(.06f,h,.04f);}
                    if(t.name=="GuiaHoritzontal"){t.localPosition=new Vector3(0,Mathf.Sign(t.localPosition.y)*h/2,-p.gruix/2-.025f);t.localScale=new Vector3(w,.06f,.04f);}
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        Premi("SupplyRing");Premi("LaserUpgrade");Premi("BombSupply");
        foreach(TipusEnemic tipus in Enum.GetValues(typeof(TipusEnemic)))
        {
            string path="Assets/Enemics/"+tipus+".prefab";var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var e=root.GetComponent<Enemic>();
                if(e.versioAfinacio>=1)continue;
                e.tempsAvis=tipus==TipusEnemic.Embestidor?.9f:.8f;e.intervalAtac=tipus==TipusEnemic.Torreta?1.25f:1.35f;
                e.velocitatTret=tipus==TipusEnemic.Torreta?48:44;e.versioAfinacio=1;
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        AssetDatabase.SaveAssets();
    }
    private static void Premi(string nom)
    {
        string path="Assets/Enemics/"+nom+".prefab";
        if(AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<RecollibleCombat>().versioVisual>=1)return;
        var root=PrefabUtility.LoadPrefabContents(path);
        try
        {
            var p=root.GetComponent<RecollibleCombat>();Transform v=p.visual;
            foreach(Transform t in v.Cast<Transform>().ToArray())Object.DestroyImmediate(t.gameObject);
            var metall=Material("ModulMetall",new Color(.12f,.18f,.23f),.65f,.7f);
            var coure=Material("ModulConductor",new Color(.85f,.55f,.19f),.5f,.5f);
            var energia=Material(nom=="SupplyRing"?"ModulEscut":nom=="BombSupply"?"ModulBomba":"ModulLaser",nom=="SupplyRing"?new Color(.15f,.95f,.48f):nom=="BombSupply"?new Color(1,.57f,.08f):new Color(.1f,.75f,1),.6f,.15f,true);
            Mesh aro=Malla("CollaretModul",()=>Anell(.5f,.09f,20));
            if(nom=="SupplyRing")
            {
                Forma("CarcassaAnular",aro,v,metall,Vector3.zero,Vector3.one*.78f);
                Forma("BobinaEnergia",aro,v,energia,new Vector3(0,0,-.045f),Vector3.one*.61f);
                Forma("NucliEscut",PrimitiveType.Sphere,v,energia,Vector3.zero,new Vector3(.42f,.42f,.19f));
                for(int i=0;i<4;i++)
                {
                    float a=i*Mathf.PI/2;Vector3 punt=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*.32f;
                    var t=Forma("BraçSuport",PrimitiveType.Cube,v,coure,punt,new Vector3(.14f,.08f,.18f)).transform;t.localRotation=Quaternion.Euler(0,0,i*90);
                    Forma("Cargol",PrimitiveType.Sphere,v,metall,punt+Vector3.back*.11f,Vector3.one*.075f);
                }
                v.localRotation=Quaternion.Euler(12,18,0);
            }
            else if(nom=="LaserUpgrade")
            {
                Forma("Connector",PrimitiveType.Cube,v,metall,new Vector3(0,-.13f,.06f),new Vector3(.61f,.17f,.25f));
                Forma("Acumulador",PrimitiveType.Cube,v,coure,new Vector3(0,0,.15f),new Vector3(.2f,.34f,.23f));
                foreach(int costat in new[]{-1,1})
                {
                    var cano=Forma("EmissorDoble",PrimitiveType.Cylinder,v,metall,new Vector3(costat*.19f,0,0),new Vector3(.17f,.27f,.17f)).transform;
                    cano.localRotation=Quaternion.Euler(90,0,0);
                    Forma("BocaEmissor",aro,v,energia,new Vector3(costat*.19f,0,-.29f),Vector3.one*.18f);
                    Forma("CelEnergia",PrimitiveType.Cube,v,energia,new Vector3(costat*.19f,.09f,.04f),new Vector3(.07f,.04f,.32f));
                    for(int i=0;i<3;i++)Forma("Dissipador",PrimitiveType.Cube,v,coure,new Vector3(costat*.19f,.02f,-.1f+i*.1f),new Vector3(.2f,.05f,.035f));
                }
                v.localRotation=Quaternion.Euler(15,20,0);
            }
            else
            {
                var cos=Forma("CarcassaTorpede",PrimitiveType.Capsule,v,metall,Vector3.zero,new Vector3(.43f,.43f,.43f)).transform;
                cos.localRotation=Quaternion.Euler(90,0,0);
                Forma("CapExplosiu",PrimitiveType.Sphere,v,coure,new Vector3(0,0,-.28f),new Vector3(.4f,.4f,.32f));
                Forma("AnellCarrega",aro,v,energia,new Vector3(0,0,-.12f),Vector3.one*.43f);
                Forma("AnellPosterior",aro,v,coure,new Vector3(0,0,.2f),Vector3.one*.43f);
                Forma("NucliPosterior",PrimitiveType.Sphere,v,energia,new Vector3(0,0,.39f),new Vector3(.17f,.17f,.09f));
                for(int i=0;i<4;i++)
                {
                    float a=i*Mathf.PI/2;
                    var aleta=Forma("AletaEstabilitzadora",PrimitiveType.Cube,v,coure,new Vector3(Mathf.Cos(a)*.23f,Mathf.Sin(a)*.23f,.27f),new Vector3(.22f,.055f,.26f)).transform;
                    aleta.localRotation=Quaternion.Euler(0,0,i*90);
                }
                v.localRotation=Quaternion.Euler(18,30,0);
            }
            p.versioVisual=1;PrefabUtility.SaveAsPrefabAsset(root,path);
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
    }
}
