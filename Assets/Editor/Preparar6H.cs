using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using static ArtRescueAssets;
using Object=UnityEngine.Object;

public static class Preparar6H
{
    public static void Executar()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Atura Play Mode");
        AudioClip Clip(string nom)=>AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/RescueSFX/"+nom+".wav");
        string path="Assets/Resources/BancSoRescue.asset";
        if(AssetDatabase.LoadAssetAtPath<BancSoRescue>(path)==null)
        {
            var b=ScriptableObject.CreateInstance<BancSoRescue>();
            b.combat=Enum.GetValues(typeof(ObjectesCombat.SoCombat)).Cast<ObjectesCombat.SoCombat>().Select(s=>Clip(s.ToString())).ToArray();
            b.historia=Enum.GetValues(typeof(SoHistoria)).Cast<SoHistoria>().Select(s=>Clip("Historia"+s)).ToArray();
            b.copJugador=Clip("CopJugador");b.mortJugador=Clip("MortJugador");b.reentrada=Clip("Reentrada");b.escutBaix=Clip("EscutBaix");
            b.seleccio=Clip("Seleccionar");b.confirmar=Clip("Confirmar");b.victoria=Clip("Victoria");b.derrota=Clip("Derrota");
            b.motorRiu=Clip("MotorRiu");b.motorCel=Clip("MotorCel");b.motorEspai=Clip("MotorEspai");
            if(b.combat.Any(c=>c==null)||b.historia.Any(c=>c==null))throw new InvalidOperationException("Clips absents");
            AssetDatabase.CreateAsset(b,path);
        }
        foreach(string entorn in new[]{"Cel","Espai"})Variant(entorn);
        var setup=EditorSceneManager.GetSceneManagerSetup();
        try
        {
            foreach(string nom in new[]{"Riu","Cel","Espai"})
            {
                var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+nom+".unity");var seq=Object.FindAnyObjectByType<SequenciaRiu>();
                if(seq.versio6H>=5)continue;
                if(seq.versio6H<1)
                {
                seq.distanciaTorreta=140;seq.distanciaPatrulla=65;seq.distanciaAriet=70;
                foreach(var o in seq.onades)
                    if(o.prefab.tipus==TipusEnemic.Torreta)
                    {
                        if(nom!="Riu")o.prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Nivell/Torreta"+nom+".prefab").GetComponent<Enemic>();
                        else o.posicio=new Vector2(Mathf.Clamp(o.posicio.x,-.75f,.75f),.3f);
                    }
                if(seq.riu.generarAigua&&seq.riu.aiguaPerSegment)seq.riu.segmentsInicials=Mathf.Max(seq.riu.segmentsInicials,16);
                }
                if(nom=="Cel")foreach(var o in seq.onades)
                    if(o.prefab.tipus==TipusEnemic.Torreta&&(Mathf.Approximately(o.progres,.34f)||Mathf.Approximately(o.progres,.73f)))
                        {o.posicio.x=-1.8f;o.distanciaAparicio=Mathf.Approximately(o.progres,.34f)?210:140;}
                foreach(var o in seq.onades.Where(o=>o.prefab.tipus==TipusEnemic.Torreta))
                {
                    if(nom=="Cel"&&Mathf.Approximately(o.progres,.68f)){o.posicio=new Vector2(1.8f,.4f);o.distanciaAparicio=140;}
                    if(nom=="Espai"&&Mathf.Approximately(o.progres,.12f)){o.posicio=new Vector2(1.8f,.4f);o.distanciaAparicio=190;}
                    if(nom=="Espai"&&Mathf.Approximately(o.progres,.945f)){o.posicio=new Vector2(-1.8f,.4f);o.distanciaAparicio=165;}
                }
                seq.versio6H=5;EditorSceneManager.SaveScene(scene);
            }
            var menuScene=EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");var menu=Object.FindAnyObjectByType<MenuPrincipal>();
            var text=menu.ajuda.transform.Find("Text").GetComponent<TMP_Text>();
            if(!text.text.Contains("contacte")){text.text=text.text.Replace("Clic dret · bomba d'àrea (grups)","Clic dret · bomba: contacte o abast");EditorSceneManager.SaveScene(menuScene);}
        }
        finally{if(setup.Any(s=>s.isLoaded&&s.isActive))EditorSceneManager.RestoreSceneManagerSetup(setup);else EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");}
        AssetDatabase.SaveAssets();
    }
    static void Variant(string entorn)
    {
        string path="Assets/Nivell/Torreta"+entorn+".prefab";
        var antic=AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<Enemic>();if(antic.versioModelVol>=1)return;
        var root=PrefabUtility.LoadPrefabContents("Assets/Enemics/Torreta.prefab");root.name="Torreta"+entorn;
        try
        {
            var e=root.GetComponent<Enemic>();var v=root.GetComponent<VisualEnemic>();var cos=e.visual.Find("CosArticulat");
            foreach(Transform t in cos.Cast<Transform>().Where(t=>t.name=="Suport"||t.name=="Peanya").ToArray())Object.DestroyImmediate(t.gameObject);
            var metall=Material("ModulMetall",new Color(.12f,.18f,.23f));var energia=Material("EnemicVisor",Color.cyan,.3f,0,true);
            var carcassa=Material(entorn=="Cel"?"DefensaAeria":"DefensaOrbital",entorn=="Cel"?new Color(.72f,.81f,.85f):new Color(.33f,.25f,.53f),.45f,.5f);
            Forma("PlataformaSustentada",PrimitiveType.Sphere,cos,carcassa,new Vector3(0,-.55f,.08f),new Vector3(2.2f,.45f,1.8f));
            for(int i=-1;i<=1;i+=2)
            {
                Forma("Propulsor",PrimitiveType.Cylinder,cos,metall,new Vector3(i*.78f,-.7f,.1f),new Vector3(.42f,.22f,.42f));
                Forma("NucliPropulsor",PrimitiveType.Sphere,cos,energia,new Vector3(i*.78f,-.94f,.1f),new Vector3(.32f,.11f,.32f));
                if(entorn=="Espai")Forma("Estabilitzador",PrimitiveType.Cube,cos,carcassa,new Vector3(i*1.03f,-.45f,.2f),new Vector3(.12f,.45f,.85f));
            }
            var c=root.GetComponent<BoxCollider>();c.center=new Vector3(0,-.15f,0);c.size=new Vector3(2.2f,1.5f,1.8f);
            e.versioModelVol=1;PrefabUtility.SaveAsPrefabAsset(root,path);
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
    }
}
