using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using static ArtRescueAssets;

public static class EscenariHistoriaEditor
{
    public static GameObject Crear(GuioHistoria guio)
    {
        var root = new GameObject("HistoriaRescue"); var p = root.AddComponent<PlaHistoria>(); p.guio = guio;
        p.captius = Instanciar(ActorsHistoria.Captius(),root.transform).GetComponent<CaptiusHistoria>();
        p.protagonistaActor = Instanciar(ActorsHistoria.Persona(false),root.transform).GetComponent<PersonaHistoria>();
        p.tentacleActor = Instanciar(ActorsHistoria.Tentacle(),root.transform).GetComponent<TentacleHistoria>();
        p.ovniActor = Instanciar(ActorsHistoria.Ovni(),root.transform).GetComponent<VisualOvniHistoria>();
        p.submarí = Vehicle("Submari",root.transform); p.avio = Vehicle("Avio",root.transform); p.nau = Vehicle("NauEspacial",root.transform);
        p.heliceSub = new[] {p.submarí.Find("Helice0"),p.submarí.Find("Helice1")};
        p.alesAvio = new[] {p.avio.Find("Ala0"),p.avio.Find("Ala1")};
        p.aletesNau = p.nau.Find("AletesOrbitals").Cast<Transform>().Where(t=>t.name.StartsWith("Aleta")).ToArray();
        p.capsula = Instanciar(ActorsHistoria.Capsula(),root.transform).transform;
        p.moll = CrearMoll(root.transform);
        p.aigua = Instanciar(AssetDatabase.LoadAssetAtPath<GameObject>(Arrel+"/Escenaris/SuperficieRiu.prefab"),root.transform).transform;
        p.aigua.localPosition = new Vector3(0,-0.35f,-35); p.aigua.localScale = new Vector3(8,1,10);
        p.terra = Instanciar(EscenarisArt.Arena(),root.transform).transform; p.terra.localPosition = new Vector3(0,5.6f,-34);
        p.fonsRiu = Node("HoritzonsRiu",root.transform,Vector3.zero).gameObject;
        for(int i=0;i<5;++i)
        {
            Transform bank = Instanciar(AssetDatabase.LoadAssetAtPath<GameObject>(Arrel+"/Escenaris/RiuRec.prefab"),p.fonsRiu.transform).transform;
            bank.localPosition = new Vector3(0,-6.0f,9+i*12);
        }
        p.fonsCel = Node("HoritzonsCel",root.transform,Vector3.zero).gameObject;
        Transform cel = Instanciar(EscenarisArt.Fons(true),p.fonsCel.transform).transform; cel.localScale = Vector3.one * 0.19f; cel.localPosition = new Vector3(0,13,0);
        for(int i=0;i<4;++i)
        {
            Vector3 pos=new Vector3(i%2==0?-20:22,8+i%2*4,35+i*12);
            Forma("NuvolRiu",Malla("NuvolCompost",Nuvol),p.fonsRiu.transform,Material("NuvolPerla",new Color(0.88f,0.91f,0.86f)),pos,new Vector3(6,3,4));
            Forma("NuvolCel",Malla("NuvolCompost",Nuvol),p.fonsCel.transform,Material("NuvolPerla",new Color(0.88f,0.91f,0.86f)),pos,new Vector3(8,4,5));
        }
        p.fonsPlaneta = Instanciar(EscenarisArt.Fons(false),root.transform); p.fonsPlaneta.transform.localScale=Vector3.one*0.14f;
        Transform camera = Node("CameraPla",root.transform,Vector3.zero); p.cameraPla=camera.gameObject.AddComponent<Camera>();
        p.cameraPla.clearFlags=CameraClearFlags.SolidColor; p.cameraPla.nearClipPlane=0.1f; p.cameraPla.farClipPlane=180; p.cameraPla.cullingMask=1<<31;
        p.llumPrincipal=Node("LlumHistoria",root.transform,Vector3.zero).gameObject.AddComponent<Light>();
        p.llumPrincipal.type=LightType.Directional; p.llumPrincipal.intensity=1.4f; p.llumPrincipal.color=new Color(1,0.87f,0.73f);
        p.llumPrincipal.cullingMask=1<<31; p.llumPrincipal.shadows=LightShadows.Soft; p.llumPrincipal.shadowStrength=0.4f; p.llumPrincipal.transform.localRotation=Quaternion.Euler(45,-25,0);
        p.raig=Node("RaigAbduccio",root.transform,Vector3.zero).gameObject.AddComponent<LineRenderer>();
        p.raig.sharedMaterial=MaterialTransparent(); p.raig.positionCount=2; p.raig.useWorldSpace=true; p.raig.startWidth=0.65f; p.raig.endWidth=5.8f; p.raig.enabled=false;
        p.canviVehicle=Node("AnellsTransformacio",root.transform,Vector3.zero);
        for(int i=0;i<2;++i)
            Forma("Anell",Malla("AnellCanviHistoria",()=>Anell(1,0.025f,32)),p.canviVehicle,Material("EnergiaCian",new Color(0.19f,0.86f,0.9f),0.4f,0.1f,true),Vector3.zero,Vector3.one).transform.localRotation=Quaternion.Euler(i*90,0,0);
        ConfigurarAncoratges(p,root.transform); CrearEfectes(p,root.transform); AjustarComposicio(p);
        foreach(Transform t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
        return root;
    }
    public static GameObject Instanciar(GameObject prefab, Transform pare) => (GameObject)PrefabUtility.InstantiatePrefab(prefab,pare);
    private static Transform Vehicle(string nom, Transform pare)
    {
        Transform t=Instanciar(AssetDatabase.LoadAssetAtPath<GameObject>(Arrel+"/Vehicles/"+nom+".prefab"),pare).transform;
        t.localScale=Vector3.one*2.3f;
        foreach(var rotor in t.GetComponentsInChildren<RotacioVisual>(true))rotor.enabled=false;
        return t;
    }
    private static Transform CrearMoll(Transform pare)
    {
        Transform root=Node("Moll",pare,Vector3.zero); Material fusta=Material("FustaMoll",new Color(0.36f,0.22f,0.13f));
        GameObject model=Instanciar(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Terrain/Riu/moll.obj"),root);
        var renderers=model.GetComponentsInChildren<Renderer>();Bounds b=renderers[0].bounds;foreach(Renderer r in renderers)b.Encapsulate(r.bounds);
        float s=4.8f/Mathf.Max(b.size.x,b.size.z);model.transform.localScale=Vector3.one*s;model.transform.localPosition=new Vector3(-3.2f,0,3)-b.center*s;
        foreach(Renderer r in renderers)r.sharedMaterials=Enumerable.Repeat(fusta,r.sharedMaterials.Length).ToArray();
        for(int i=0;i<13;++i)Forma("Taulo",PrimitiveType.Cube,root,fusta,new Vector3(-4.6f+i*0.31f,0.06f,0),new Vector3(0.3f,0.12f,2.0f));
        for(int i=0;i<4;++i)
        {
            Forma("Pilar",PrimitiveType.Cylinder,root,fusta,new Vector3(-4.4f+i*1.1f,-0.9f,0.65f),new Vector3(0.18f,1.0f,0.18f));
            Forma("Banda",PrimitiveType.Cube,root,Material("MetallPetroli",new Color(0.045f,0.15f,0.2f)),new Vector3(-4.4f+i*1.1f,0.14f,0.65f),new Vector3(0.3f,0.08f,0.3f));
        }
        return root;
    }
    private static void ConfigurarAncoratges(PlaHistoria p,Transform root)
    {
        Transform punts=Node("Ancoratges",root,Vector3.zero);
        Transform A(string nom,Vector3 pos,float yaw=180){Transform t=Node(nom,punts,pos);t.localRotation=Quaternion.Euler(0,yaw,0);return t;}
        var m=p.plaMoll;
        m.llocAmic=A("MollAmic",new Vector3(-1.3f,0.13f,0));m.llocProtagonista=A("MollProtagonista",new Vector3(-3.3f,0.13f,-0.1f),90);
        m.subInici=A("SubInici",new Vector3(1.7f,0.1f,-0.2f),0);m.subFi=A("SubFi",new Vector3(1.7f,0.1f,9),0);
        m.tentacleInici=A("TentacleMoll",new Vector3(1,-2.2f,0.7f),0);m.agafar=A("AmicElevat",new Vector3(0.3f,1.3f,0.4f));m.enfonsar=A("AmicSotaAigua",new Vector3(1.4f,-1.2f,0.9f));m.salt=A("SaltMoll",new Vector3(-0.4f,0.13f,-0.1f),35);
        var d=p.plaDrac;
        d.sortidaAmic=A("AmicLlancat",new Vector3(-2.8f,1.9f,0.8f));d.tentacleInici=A("TentacleRiu",new Vector3(-3,-2.2f,0.7f),0);
        d.dracInici=A("DracInici",new Vector3(6,1,4),-90);d.dracBoca=A("DracCaptura",new Vector3(3,0.5f,1.5f),-90);d.dracFi=A("DracFugida",new Vector3(8,5,12),0);
        d.vehicleInici=A("SubSortidaRiu",new Vector3(-3.7f,0.1f,-0.3f),0);d.vehicleFi=A("AvioEnlairament",new Vector3(-1,4,9),-8);
        var a=p.plaAbduccio;
        a.dracInici=A("DracVol",new Vector3(2.4f,1.5f,4),-90);a.ovniInici=A("OvniArribada",new Vector3(3,9,7),0);a.ovniFi=A("OvniFugida",new Vector3(7,11,26),0);
        a.vehicleInici=A("AvioVol",new Vector3(-4,1,-1),0);a.vehicleFi=A("NauEnlairament",new Vector3(-1,6,9),-8);
        var r=p.plaReencontre;
        r.ovniInici=A("OvniVençut",new Vector3(3,5.3f,5),0);r.ovniFi=A("OvniCaiguda",new Vector3(10,-10,24),25);
        r.dracLliure=A("DracLliure",new Vector3(1.8f,0.7f,1.5f),180);r.capsulaFinal=A("CapsulaFinal",new Vector3(-0.2f,0.18f,-1),0);
        r.dracMarxa=A("DracMarxa",new Vector3(4,3.8f,11),20);
        r.protagonistaSalt=A("ProtagonistaBaixada",new Vector3(-2.7f,0.13f,-1),180);r.protagonistaFinal=A("ProtagonistaReunio",new Vector3(-0.8f,0.34f,-1),180);r.vehicleFinal=A("NauAturada",new Vector3(-5,1,-1),0);
    }
    public static void AjustarComposicio(PlaHistoria p)
    {
        p.terra.localPosition=new Vector3(0,1.5f,-34);
        if(p.terra.Find("TerrassaReencontre")==null)
            Forma("TerrassaReencontre",PrimitiveType.Cylinder,p.terra,Material("MetallIvori",new Color(0.56f,0.67f,0.64f)),new Vector3(0,-1.45f,33),new Vector3(16,0.05f,12));
        if(p.fonsRiu.transform.Find("RibesIArbres")==null)
        {
            Transform root=Node("RibesIArbres",p.fonsRiu.transform,Vector3.zero);
            for(int i=0;i<5;++i)for(int costat=-1;costat<=1;costat+=2)
            {
                Vector3 pos=new Vector3(costat*(11+i*1.3f),0,9+i*13);
                Forma("Ribera",Malla("Roca0",()=>Roca(0,false)),root,Material("Herba",new Color(0.17f,0.43f,0.25f)),pos,new Vector3(7+i*0.8f,4+i*0.6f,13));
                Vector3 arbre=pos+new Vector3(-costat*2,2.1f,0);
                Forma("Tronc",PrimitiveType.Cylinder,root,Material("FustaMoll",new Color(0.36f,0.22f,0.13f)),arbre+Vector3.up,new Vector3(0.35f,1,0.35f));
                Forma("Capçada",Malla("Roca1",()=>Roca(1,false)),root,Material("Herba",new Color(0.17f,0.43f,0.25f)),arbre+Vector3.up*2.8f,new Vector3(2,3,2));
            }
        }
        if(p.plaReencontre.dracMarxa==null)
        {
            p.plaReencontre.dracMarxa=Node("DracMarxa",p.transform.Find("Ancoratges"),new Vector3(4,3.8f,11));p.plaReencontre.dracMarxa.localRotation=Quaternion.Euler(0,20,0);
        }
        p.plaReencontre.protagonistaFinal.localPosition=new Vector3(-0.8f,0.34f,-1);
        p.plaMoll.subInici.localPosition=new Vector3(1.7f,0.1f,-0.2f);p.plaMoll.subFi.localPosition=new Vector3(1.7f,0.1f,9);
        p.plaDrac.vehicleInici.localPosition=new Vector3(-3.7f,0.1f,-0.3f);
        foreach(var rotor in p.GetComponentsInChildren<RotacioVisual>(true))rotor.enabled=false;
        foreach(Transform t in p.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
    }
    private static Material MaterialTransparent()
    {
        const string path="Assets/Historia/RaigCaptura.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(mat!=null)return mat;
        mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.SetColor("_BaseColor",new Color(0.2f,0.85f,1,0.18f));
        mat.SetFloat("_Surface",1);mat.SetFloat("_ZWrite",0);mat.SetFloat("_Cull",0);mat.SetFloat("_SrcBlend",5);mat.SetFloat("_DstBlend",10);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.SetOverrideTag("RenderType","Transparent");mat.renderQueue=3000;AssetDatabase.CreateAsset(mat,path);return mat;
    }
    private static void CrearEfectes(PlaHistoria p,Transform root)
    {
        p.efectes=Node("EfectesHistoria",root,Vector3.zero).gameObject.AddComponent<EfectesHistoria>();
        p.efectes.font=p.efectes.gameObject.AddComponent<AudioSource>();p.efectes.font.playOnAwake=false;p.efectes.font.volume=0.6f;p.efectes.font.spatialBlend=0;
        ParticleSystem Crear(string nom, bool aigua)
        {
            var ps=Node(nom,p.efectes.transform,Vector3.zero).gameObject.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var m=ps.main;m.playOnAwake=false;m.loop=false;m.maxParticles=64;m.startLifetime=aigua?0.65f:0.35f;m.startSpeed=aigua?2.8f:1.6f;m.startSize=aigua?0.08f:0.035f;m.gravityModifier=aigua?0.5f:0;m.simulationSpace=ParticleSystemSimulationSpace.World;
            var e=ps.emission;e.enabled=false;var s=ps.shape;s.shapeType=ParticleSystemShapeType.Sphere;s.radius=0.12f;
            var rend=ps.GetComponent<ParticleSystemRenderer>();rend.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Combat/Ona.mat");rend.renderMode=ParticleSystemRenderMode.Billboard;
            return ps;
        }
        p.efectes.aigua=Crear("Escuma",true);p.efectes.energia=Crear("Espurnes",false);
    }
}
