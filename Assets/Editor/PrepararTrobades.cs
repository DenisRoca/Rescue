using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;
using static ArtRescueAssets;

// Migració acotada. Les escenes i els prefabs guardats continuen sent editables.
public static class PrepararTrobades
{
    [MenuItem("Rescue/Preparar/Integrar trobades i combat")]
    public static void Executar()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Atura Play Mode.");
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var setup=EditorSceneManager.GetSceneManagerSetup();
        try
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Riu.unity");
            bool novaInstalacio=Object.FindAnyObjectByType<SequenciaRiu>().versioTrobades==0;
            foreach(TipusEnemic t in Enum.GetValues(typeof(TipusEnemic)))IntegrarEnemic(t);
            if(novaInstalacio)foreach(string nom in new[]{"SupplyRing","LaserUpgrade","BombSupply"})
            {
                string path="Assets/Enemics/"+nom+".prefab";var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if(asset.GetComponent<RecollibleCombat>().durada>=8)continue;
                var root=PrefabUtility.LoadPrefabContents(path);
                try{root.GetComponent<RecollibleCombat>().durada=8;PrefabUtility.SaveAsPrefabAsset(root,path);}
                finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            IntegrarBoss();IntegrarObstacles();
            foreach(string nom in new[]{"Riu","Cel","Espai"})
            {
                var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+nom+".unity");var seq=Object.FindAnyObjectByType<SequenciaRiu>();
                if(seq.versioTrobades>0)continue;
                seq.versioTrobades=1;
                // Migra la primera instalación de este bloque sin reconstruir datos ya guardados.
                if(seq.onades.Length>0&&seq.onades[0].missatge.StartsWith("SECTOR")){EditorSceneManager.SaveScene(scene);continue;}
                seq.riu.duradaObjectiu=nom=="Espai"?80:100;
                seq.onades=CrearOnades(nom);EditorUtility.SetDirty(seq);EditorSceneManager.SaveScene(scene);
            }
        }
        finally
        {
            if(setup.Any(s=>s.isLoaded&&s.isActive))EditorSceneManager.RestoreSceneManagerSetup(setup);
            else EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        }
    }
    private static SequenciaRiu.Onada[] CrearOnades(string nom)
    {
        var l=new List<SequenciaRiu.Onada>();
        void A(float p,TipusEnemic t,float x,float y,string m="")=>l.Add(new SequenciaRiu.Onada{progres=p,prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Enemics/"+t+".prefab").GetComponent<Enemic>(),posicio=new Vector2(x,y),missatge=m});
        const TipusEnemic T=TipusEnemic.Torreta,P=TipusEnemic.Patruller,E=TipusEnemic.Embestidor;
        if(nom=="Riu")
        {
            A(.025f,T,-1.7f,.3f,"SECTOR 1 · DISPARA I ESQUIVA DESPRÉS DE L'AVÍS");A(.14f,P,2,.25f,"PATRULLER · MILLORA LÀSER");A(.24f,E,-1.5f,.5f,"CÀRREGA · CANVIA DE COSTAT DESPRÉS DE L'AVÍS");
            A(.35f,T,1.7f,.3f,"TRET I CREUAMENT");A(.35f,P,-2,.7f);A(.47f,P,2,-.4f);
            A(.57f,E,1.7f,-.2f);A(.66f,T,-1.8f,.3f,"ESCUT A L'ESQUERRA");A(.66f,P,2,.8f);
            A(.79f,T,1.8f,.3f);A(.89f,E,-2,.6f,"DOBLE CÀRREGA · BUSCA ESPAI");A(.89f,E,2,-.6f);
        }
        else if(nom=="Cel")
        {
            A(.04f,P,-2,.8f,"SECTOR 2 · CREUAMENTS I ALÇADES");A(.04f,T,1.8f,-.2f);A(.14f,E,2,.7f);A(.23f,P,2,-.7f);A(.23f,P,-2,.8f,"FORMACIÓ · UNA BOMBA POT OBRIR PAS");
            A(.34f,T,-1.8f,.4f);A(.34f,E,1.8f,-.6f);A(.44f,P,2,.4f);A(.53f,T,1.8f,-.3f,"RECUPERA ESCUT");
            A(.63f,E,-2,.8f);A(.63f,E,2,-.7f);A(.73f,P,-2,-.5f);A(.73f,T,1.8f,.8f);A(.84f,P,2,.6f);A(.84f,T,-1.8f,-.4f);A(.93f,E,0,0);
        }
        else
        {
            A(.04f,P,2,.7f,"SECTOR 3 · ÚLTIMA PERSECUCIÓ");A(.12f,T,-1.8f,.3f);A(.22f,E,-2,.8f);A(.22f,P,2,-.5f);
            A(.33f,T,1.8f,-.2f);A(.33f,P,-2,.7f);A(.44f,E,2,-.8f);A(.44f,E,-2,.8f,"CÀRREGUES · MOU-TE AMB L'AVÍS");
            A(.57f,T,-1.8f,.3f,"RECUPERA ESCUT ABANS DE L'OVNI");A(.57f,P,2,.4f);A(.69f,P,-2,-.6f);A(.79f,T,1.8f,.3f);A(.88f,E,-1.8f,0);A(.88f,P,2,.8f);
        }
        return l.ToArray();
    }
    public static void RefinarPresentacio()
    {
        foreach(TipusEnemic t in Enum.GetValues(typeof(TipusEnemic)))
        {
            string path="Assets/Enemics/"+t+".prefab";var root=PrefabUtility.LoadPrefabContents(path);
            try{
                var fusellatge=root.GetComponentsInChildren<Transform>().FirstOrDefault(t=>t.name=="Fusellatge");
                if(fusellatge!=null)fusellatge.localScale=new Vector3(.7f,.7f,.45f);
                var v=root.GetComponent<VisualEnemic>();
                if(v.torreta!=null)
                {
                    var suport=root.GetComponentsInChildren<Transform>().First(t=>t.name=="Suport");suport.localPosition=new Vector3(0,-1.35f,0);suport.localScale=new Vector3(.3f,1.15f,.3f);
                    v.fragments=new[]{v.fragments[0],v.torreta};
                }
                root.GetComponent<SalutCombat>().respostaMortGenerica=false;root.GetComponent<Enemic>().emissor.SetParent(root.GetComponent<VisualEnemic>().cano,true);PrefabUtility.SaveAsPrefabAsset(root,path);}
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/ArtRescue/Materials/LimitsEscombrat.mat");
        mat.shader=Shader.Find("Universal Render Pipeline/Unlit");EditorUtility.SetDirty(mat);AssetDatabase.SaveAssetIfDirty(mat);
    }
    private static void IntegrarEnemic(TipusEnemic tipus)
    {
        string path="Assets/Enemics/"+tipus+".prefab";
        if(AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<VisualEnemic>()!=null)return;
        var root=PrefabUtility.LoadPrefabContents(path);
        try
        {
            var e=root.GetComponent<Enemic>();var v=root.AddComponent<VisualEnemic>();root.GetComponent<SalutCombat>().gestionarFlaix=false;root.GetComponent<SalutCombat>().respostaMortGenerica=false;
            e.tempsAvis=tipus==TipusEnemic.Embestidor?1.05f:.95f;e.intervalAtac=2;e.danyTret=12;e.duradaPatrulla=8.5f;
            foreach(Transform t in e.visual.Cast<Transform>().Where(t=>t!=e.avis).ToArray())Object.DestroyImmediate(t.gameObject);
            var metall=Material("EnemicMetall",new Color(.06f,.16f,.2f),.4f,.55f);
            var blanc=Material("EnemicMarfil",new Color(.82f,.86f,.77f),.35f,.2f);
            var paleta=Material("Enemic"+tipus,tipus==TipusEnemic.Torreta?new Color(.9f,.27f,.04f):tipus==TipusEnemic.Patruller?new Color(.12f,.46f,.72f):new Color(.7f,.08f,.23f),.35f,.3f);
            var energia=Material("EnemicVisor",Color.cyan,.3f,0,true);
            Transform F(string n,PrimitiveType p,Transform parent,Material m,Vector3 pos,Vector3 size)=>Forma(n,p,parent,m,pos,size).transform;
            Transform body=Node("CosArticulat",e.visual,Vector3.zero);var parts=new List<Transform>{body};
            if(tipus==TipusEnemic.Torreta)
            {
                F("Peanya",PrimitiveType.Cylinder,body,metall,new Vector3(0,-.55f,0),new Vector3(1.3f,.14f,1.3f));
                F("Suport",PrimitiveType.Cylinder,body,blanc,new Vector3(0,-1.35f,0),new Vector3(.3f,1.15f,.3f));
                v.torreta=Node("TorreOrientable",body,Vector3.zero);F("Cuirassa",PrimitiveType.Sphere,v.torreta,paleta,Vector3.zero,new Vector3(1.3f,.8f,1));
                parts.Add(v.torreta);
                for(int i=-1;i<=1;i+=2)F("Pistons",PrimitiveType.Cylinder,body,metall,new Vector3(i*.48f,-.3f,0),new Vector3(.12f,.3f,.12f));
            }
            else
            {
                F("Fusellatge",PrimitiveType.Capsule,body,paleta,Vector3.zero,new Vector3(.7f,.7f,.45f)).localRotation=Quaternion.Euler(90,0,0);
                v.ales=Node("Ales",e.visual,Vector3.zero);parts.Add(v.ales);
                for(int i=-1;i<=1;i+=2)
                {
                    var a=F("Ala",PrimitiveType.Cube,v.ales,blanc,new Vector3(i*.65f,0,.2f),new Vector3(.8f,.12f,tipus==TipusEnemic.Patruller?.75f:1.2f));a.localRotation=Quaternion.Euler(0,i*28,0);
                    F("Motor",PrimitiveType.Cylinder,v.ales,metall,new Vector3(i*.85f,0,.15f),new Vector3(.25f,.3f,.25f)).localRotation=Quaternion.Euler(90,0,0);
                }
                if(tipus==TipusEnemic.Embestidor)
                {
                    var mesh=Malla("PuntaAriet",()=>ArtRescueAssets.Roca(42,false));
                    Forma("Esperó",mesh,body,blanc,new Vector3(0,0,-.8f),new Vector3(.38f,.38f,.9f));
                    for(int i=-1;i<=1;i+=2)F("Placa",PrimitiveType.Cube,body,metall,new Vector3(i*.35f,.18f,-.25f),new Vector3(.18f,.6f,.9f));
                }
            }
            v.cano=F("Cano",PrimitiveType.Cylinder,v.torreta!=null?v.torreta:body,metall,new Vector3(0,0,-.7f),new Vector3(.22f,.4f,.22f));v.cano.localRotation=Quaternion.Euler(90,0,0);
            v.visor=F("Visor",PrimitiveType.Sphere,v.torreta!=null?v.torreta:body,energia,new Vector3(0,.15f,-.47f),new Vector3(.6f,.2f,.17f)).GetComponent<Renderer>();
            v.reactor=F("Reactor",PrimitiveType.Sphere,body,energia,new Vector3(0,0,.75f),new Vector3(.28f,.28f,.4f));
            v.fragments=parts.ToArray();e.emissor.SetParent(v.cano,true);
            // Se conservan el aviso, el emisor y la hitbox de la familia.
            PrefabUtility.SaveAsPrefabAsset(root,path);
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
    }
    private static void IntegrarObstacles()
    {
        foreach(string path in new[]{"Assets/Enemics/RocaBaixa.prefab","Assets/Enemics/BalisaColisionable.prefab","Assets/Nivell/AgullaCel.prefab","Assets/Nivell/RocaVolBaixa.prefab","Assets/Nivell/PilarRestes.prefab","Assets/Nivell/BarreraRestes.prefab"})
        {
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(asset.GetComponent<ZonaDany>().visual!=null)continue;
            var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var zona=root.GetComponent<ZonaDany>();var col=root.GetComponent<BoxCollider>();
                foreach(var r in root.GetComponentsInChildren<MeshRenderer>())if(r.GetComponent<TMPro.TMP_Text>()==null)r.enabled=false;
                var v=Node("VisualObstacle",root.transform,col.center);zona.visual=v;
                var roca=Material("RocaObstacle",new Color(.25f,.37f,.36f),.2f,.15f);
                var metall=Material("MarcObstacle",new Color(.08f,.18f,.24f),.4f,.5f);
                var llum=Material("AvisObstacle",new Color(1,.65f,.08f),.2f,0,true);
                // El nucli ple coincideix amb el collider: cap cantonada buida però letal.
                Forma("Nucli",PrimitiveType.Cube,v,roca,Vector3.zero,col.size);
                var m=Malla("RocaObstacle6C",()=>Roca(61,false));var escala=Vector3.Scale(col.size,new Vector3(1/m.bounds.size.x,1/m.bounds.size.y,1/m.bounds.size.z));
                Forma("Relleu",m,v,roca,-Vector3.Scale(m.bounds.center,escala),escala);
                for(int i=-1;i<=1;i+=2)
                {
                    Vector3 mida=col.size.x>4?new Vector3(col.size.x,.09f,.12f):new Vector3(col.size.x,.09f,col.size.z+.04f);
                    Forma("MarcaPerill",PrimitiveType.Cube,v,llum,new Vector3(0,i*col.size.y*.46f,-col.size.z*.51f),mida);
                    Forma("Cantonada",PrimitiveType.Cube,v,metall,new Vector3(i*col.size.x*.47f,0,-col.size.z*.51f),new Vector3(.12f,col.size.y,.12f));
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
    }
    private static void IntegrarBoss()
    {
        const string path="Assets/Boss/OVNI.prefab";
        if(AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<VisualEscombrat>()!=null)return;
        var root=PrefabUtility.LoadPrefabContents(path);
        try
        {
            var b=root.GetComponent<BossFinal>();root.GetComponent<SalutCombat>().gestionarFlaix=false;
            var v=root.AddComponent<VisualEscombrat>();v.boss=b;b.visualEscombrat=v;
            LineRenderer Linia(string nom,Color c)
            {
                var l=Node(nom,root.transform,Vector3.zero).gameObject.AddComponent<LineRenderer>();
                l.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Boss/Feix.mat");l.useWorldSpace=true;l.startWidth=l.endWidth=.045f;
                l.startColor=l.endColor=c;l.enabled=false;return l;
            }
            v.esquerra=Linia("LimitsEsquerra",Color.red);v.dreta=Linia("LimitsDreta",Color.red);v.corredor=Linia("PasSegur",Color.cyan);
            // Material blanc: el tint i l'alfa els controla cada línia.
            var mat=Material("LimitsEscombrat",Color.white,.2f,0,true);v.esquerra.sharedMaterial=v.dreta.sharedMaterial=v.corredor.sharedMaterial=mat;
            PrefabUtility.SaveAsPrefabAsset(root,path);
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
    }
}
