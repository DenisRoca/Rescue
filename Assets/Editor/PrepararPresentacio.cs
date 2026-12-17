using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using static EstilInterficie;

// Integració limitada: no regenera art, narrativa, enemics ni dades de trobades.
public static class PrepararPresentacio
{
    [MenuItem("Rescue/Preparar/Integrar interficie i audio")]
    public static void Executar()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Atura Play Mode.");
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        string music="Assets/Resources/MusicaRescue.prefab";
        var clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Estela.wav");
        if(AssetDatabase.LoadAssetAtPath<GameObject>(music)==null)
        {
            var g=new GameObject("MusicaRescue");var a=g.AddComponent<AudioSource>();a.clip=clip;a.playOnAwake=false;a.loop=true;a.volume=.115f;a.priority=80;
            g.AddComponent<MusicaRescue>().impuls=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Impuls.wav");PrefabUtility.SaveAsPrefabAsset(g,music);Object.DestroyImmediate(g);
        }
        bool editarEtiquetes=false;
        foreach(string nom in new[]{"MainMenu","Riu","Cel","Espai","PlanetaBoss","PracticaCombat"})
        {
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+nom+".unity");
            bool canvi = false;
            // La pista persistent té la referència original; es retiren només les fonts antigues d'aquesta pista.
            foreach(var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include))
                if(a.clip==clip){Object.DestroyImmediate(a);canvi=true;}
            if(nom=="MainMenu"){editarEtiquetes=Object.FindAnyObjectByType<MenuPrincipal>().versioPresentacio<4;Menu();}
            if(canvi || nom=="MainMenu" && editarEtiquetes) EditorSceneManager.SaveScene(scene);
        }
        if(editarEtiquetes)foreach(string nom in new[]{"Torreta","Patruller","Embestidor"})
        {
            string path="Assets/Enemics/"+nom+".prefab";var g=PrefabUtility.LoadPrefabContents(path);
            try{foreach(var t in g.GetComponentsInChildren<TMP_Text>(true))t.gameObject.SetActive(false);PrefabUtility.SaveAsPrefabAsset(g,path);}
            finally{PrefabUtility.UnloadPrefabContents(g);}
        }
        string pathEfecte="Assets/Combat/EfecteImpacte.prefab";
        if(!System.IO.File.Exists(pathEfecte))pathEfecte=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/Combat"}).Select(g=>AssetDatabase.GUIDToAssetPath(g)).First(p=>AssetDatabase.LoadAssetAtPath<GameObject>(p).GetComponent<EfecteCombat>()!=null);
        string pathMaterial="Assets/ArtRescue/Materials/RespostaParticules.mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(pathMaterial);
        if(material==null)
        {
            material=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));material.SetColor("_BaseColor",Color.white);
            material.SetFloat("_Surface",1);material.SetFloat("_ZWrite",0);material.SetFloat("_SrcBlend",5);material.SetFloat("_DstBlend",10);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");material.renderQueue=3000;AssetDatabase.CreateAsset(material,pathMaterial);
        }
        var efecte=PrefabUtility.LoadPrefabContents(pathEfecte);
        try{if(!efecte.GetComponent<EfecteCombat>().presentacioInstalada) {efecte.GetComponent<EfecteCombat>().presentacioInstalada=true;efecte.GetComponent<Renderer>().sharedMaterial=material;PrefabUtility.SaveAsPrefabAsset(efecte,pathEfecte);}}
        finally{PrefabUtility.UnloadPrefabContents(efecte);}
        AssetDatabase.SaveAssets();Debug.Log("Rescue: presentació integrada; art i dades conservats.");
    }
    private static void Colocar(TMP_Text t,string text,int size,Vector2 pos,Vector2 mida)
    {t.text=text;t.fontSize=size;t.color=Tinta;t.alignment=TextAlignmentOptions.Left;Situar(t.rectTransform,pos,mida,Vector2.one*.5f);}
    private static void Menu()
    {
        var menu=Object.FindAnyObjectByType<MenuPrincipal>();if(menu.versioPresentacio>=4)return;
        foreach(string nom in new[]{"TargetaNavegacio","Viatge"}){var node=menu.inici.transform.Find(nom);if(node!=null)Object.DestroyImmediate(node.gameObject);}
        var missio=menu.ajuda.transform.Find("Missio");if(missio!=null)Object.DestroyImmediate(missio.gameObject);
        var composicio=GameObject.Find("ComposicioMenu");if(composicio!=null)Object.DestroyImmediate(composicio);
        var canvas=menu.GetComponentInParent<Canvas>();var scaler=canvas.GetComponent<CanvasScaler>();scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
        foreach(var p in new[]{menu.inici,menu.ajuda,menu.credits})p.GetComponent<Image>().color=new Color(.01f,.025f,.045f,p==menu.inici?.22f:.94f);
        var lateral=Panell(menu.inici.transform,"TargetaNavegacio",new Vector2(22,0),new Vector2(450,650),new Vector2(0,.5f),Fons);lateral.transform.SetAsFirstSibling();
        Panell(lateral.transform,"Vora",Vector2.zero,new Vector2(3,650),Vector2.zero,Cian);
        Colocar(menu.inici.transform.Find("Titol").GetComponent<TMP_Text>(),"RESCUE",70,new Vector2(-393,218),new Vector2(390,100));
        Colocar(menu.inici.transform.Find("Objectiu").GetComponent<TMP_Text>(),"UN AMIC EN PERILL.\nTRES VEHICLES. UNA MISSIÓ.",20,new Vector2(-393,130),new Vector2(390,75));
        var botons=menu.inici.GetComponentsInChildren<Button>(true).OrderByDescending(b=>((RectTransform)b.transform).anchoredPosition.y).ToArray();
        for(int i=0;i<botons.Length;i++)
        {Situar((RectTransform)botons[i].transform,new Vector2(-393,30-i*68),new Vector2(390,54),Vector2.one*.5f);PintarBoto(botons[i]);}
        Colocar(menu.inici.transform.Find("Accessos").GetComponent<TMP_Text>(),"FLETXES / ENTER  ·  RATOLÍ\n0 inici · 1 cel · 2 espai · 3 boss",16,new Vector2(-393,-267),new Vector2(390,58));
        Text(menu.inici.transform,"Viatge","DEL RIU A LES ESTRELLES",18,new Vector2(245,-266),new Vector2(470,36),Vector2.one*.5f,TextAlignmentOptions.Center).color=Cian;
        foreach(var p in new[]{menu.ajuda,menu.credits})
        {
            Colocar(p.transform.Find("Titol").GetComponent<TMP_Text>(),p==menu.ajuda?"COM ES JUGA":"CRÈDITS",38,new Vector2(0,258),new Vector2(1040,62));
            foreach(var b in p.GetComponentsInChildren<Button>(true)){PintarBoto(b);Situar((RectTransform)b.transform,new Vector2(0,-270),new Vector2(340,54),Vector2.one*.5f);}
        }
        Colocar(menu.ajuda.transform.Find("Text").GetComponent<TMP_Text>(),"CONTROLS\n\nWASD · moure\nRatolí · apuntar\nClic esquerre · làser\nClic dret · bomba\nQ / E · roll amb protecció breu\nEsc · pausa / continuar\nEspai / Esc · ometre la història\n\nACCESSOS DIRECTES\n0 inici · 1 cel · 2 espai · 3 boss\nDisponibles també en pausa o mort.",20,new Vector2(-270,-1),new Vector2(490,410));
        Text(menu.ajuda.transform,"Missio","LA MISSIÓ\n\nRescata l'amic i derrota l'OVNI.\nDispara al nucli cian quan s'obri.\nLa cuirassa atura els trets.\nFeix: canvia d'altura durant l'avís.\n\nTens tres vides i dos checkpoints:\nCP1 al cel, CP2 a l'espai.\nMorir al boss et torna a CP2.\n\nReaparèixer restaura escut i dues\nbombes, i elimina el làser doble.\nEls canvis de vehicle conserven recursos.\n\nEscut: +35 · Bombes: màxim 5.\nRecorregut d'uns cinc minuts de joc.",20,new Vector2(270,-1),new Vector2(490,410),Vector2.one*.5f);
        var credits=menu.credits.transform.Find("Text").GetComponent<TMP_Text>();credits.fontSize=21;Situar(credits.rectTransform,Vector2.zero,new Vector2(1040,420),Vector2.one*.5f);
        var cam=Camera.main;cam.transform.position=new Vector3(5,4,-10);cam.transform.LookAt(new Vector3(1,1,6));cam.fieldOfView=48;
        var escenari=new GameObject("ComposicioMenu");
        var vehicle=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ArtRescue/Vehicles/Submari.prefab");
        if(vehicle==null)vehicle=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/ArtRescue/Vehicles"}).Select(g=>AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g))).First();
        var v=(GameObject)PrefabUtility.InstantiatePrefab(vehicle,escenari.transform);v.transform.position=new Vector3(4,1.3f,6);v.transform.rotation=Quaternion.Euler(0,155,0);v.transform.localScale=Vector3.one*2.7f;
        // Actualitza només la composició del menú amb els mateixos recursos del riu.
        var antic=GameObject.Find("Riu");if(antic!=null)antic.SetActive(false);
        var previ=GameObject.Find("ComposicioMenu");
        if(previ!=escenari)Object.DestroyImmediate(previ);
        for(int i=0;i<3;i++)
        {
            var modul=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ArtRescue/Escenaris/RiuRec.prefab"),escenari.transform);
            modul.transform.position=new Vector3(3,-1,i*16);
            foreach(var col in modul.GetComponentsInChildren<Collider>())Object.DestroyImmediate(col);
        }
        var ruina=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ArtRescue/Fites/RuinaSubmergida.prefab"),escenari.transform);
        ruina.transform.position=new Vector3(7,0,24);
        var aigua=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ArtRescue/Escenaris/SuperficieRiu.prefab"),escenari.transform);
        aigua.transform.position=new Vector3(3,5,0);aigua.transform.localScale=new Vector3(1,1,5);
        cam.transform.position=new Vector3(3,2,-8);cam.transform.LookAt(new Vector3(1,1.2f,12));
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.045f,.27f,.29f);
        RenderSettings.skybox=null;RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=cam.backgroundColor;
        RenderSettings.fogStartDistance=12;RenderSettings.fogEndDistance=65;RenderSettings.ambientLight=new Color(.45f,.58f,.48f);
        foreach(var t in menu.GetComponentsInChildren<RectTransform>(true)){var pos=t.localPosition;pos.z=0;t.localPosition=pos;}
        foreach(var t in menu.ajuda.GetComponentsInChildren<TMP_Text>(true))if(t.name=="Text"||t.name=="Missio")t.alignment=TextAlignmentOptions.TopLeft;
        foreach(var r in menu.inici.GetComponentsInChildren<RectTransform>(true))
            if(Mathf.Approximately(r.anchoredPosition.x,-393))
            {float y=r.anchoredPosition.y;r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,.5f);r.anchoredPosition3D=new Vector3(52,y,0);}
        menu.versioPresentacio=4;
    }
}
