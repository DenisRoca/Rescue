using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Preparación acotada a actores, escenario narrativo y sus conexiones; conserva el arte de nivel.
public static class PrepararHistoria
{
    public static void RefinarComposicioInicial()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Atura Play Mode.");
        string path="Assets/Historia/Drac.prefab";GameObject drac=PrefabUtility.LoadPrefabContents(path);
        try{ActorsHistoria.AjustarAnatomiaDrac(drac);PrefabUtility.SaveAsPrefabAsset(drac,path);}finally{PrefabUtility.UnloadPrefabContents(drac);}
        path="Assets/Resources/HistoriaRescue.prefab";GameObject root=PrefabUtility.LoadPrefabContents(path);
        try{EscenariHistoriaEditor.AjustarComposicio(root.GetComponent<PlaHistoria>());PrefabUtility.SaveAsPrefabAsset(root,path);}finally{PrefabUtility.UnloadPrefabContents(root);}
        var guio=AssetDatabase.LoadAssetAtPath<GuioHistoria>("Assets/Historia/GuioHistoria.asset");
        var presa=guio.plans[2].preses[1];presa.cameraInici=new Vector3(-2,6.7f,-8);presa.cameraFi=new Vector3(-1,7.2f,-10);guio.plans[2].preses[1]=presa;
        EditorUtility.SetDirty(guio);AssetDatabase.SaveAssetIfDirty(guio);
    }
    [MenuItem("Rescue/Preparar/Integrar historia i personatges")]
    public static void Executar()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Atura Play Mode.");
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        SceneSetup[] setup=EditorSceneManager.GetSceneManagerSetup();
        try
        {
            ActorsHistoria.Persona(true);ActorsHistoria.Persona(false);ActorsHistoria.Drac();ActorsHistoria.Tentacle();ActorsHistoria.Ovni();ActorsHistoria.Captius();
            IntegrarCampCaptura();
            GuioHistoria guio=GuioHistoriaEditor.Crear();
            bool bossActualitzat=IntegrarPrefabBoss();
            const string path="Assets/Resources/HistoriaRescue.prefab";
            var existent=AssetDatabase.LoadAssetAtPath<PlaHistoria>(path);
            if(existent==null||existent.guio==null||existent.captius==null)
            {
                GameObject root=EscenariHistoriaEditor.Crear(guio);
                try{PrefabUtility.SaveAsPrefabAsset(root,path);}finally{Object.DestroyImmediate(root);}
            }
            foreach(string nom in new[]{"Riu","Cel","Espai","PlanetaBoss"})
            {
                var escena=EditorSceneManager.OpenScene("Assets/Scenes/"+nom+".unity");
                bool canvi=nom=="PlanetaBoss"?IntegrarBoss(bossActualitzat):IntegrarRastre(nom);
                if(canvi)EditorSceneManager.SaveScene(escena);
            }
            Debug.Log("Rescue: actors canònics, guió editable i història integrats sense reconstruir escenaris, menú o combat.");
        }
        finally
        {
            if(setup.Any(s=>s.isLoaded&&s.isActive))EditorSceneManager.RestoreSceneManagerSetup(setup);
            else EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        }
    }
    private static bool IntegrarRastre(string nom)
    {
        var r=Object.FindAnyObjectByType<RastreHistoria>();
        if(r==null)r=new GameObject("RastreHistoria").AddComponent<RastreHistoria>();
        if(nom=="Riu"&&r.actorTentacle!=null||nom=="Cel"&&r.captius!=null||nom=="Espai"&&r.visualOvni!=null)return false;
        if(r.figura!=null)Object.DestroyImmediate(r.figura.gameObject);
        r.entorn=nom=="Riu"?EntornNivell.Riu:nom=="Cel"?EntornNivell.Cel:EntornNivell.Espai;
        if(nom=="Riu")
        {
            r.actorTentacle=EscenariHistoriaEditor.Instanciar(ActorsHistoria.Tentacle(),r.transform).GetComponent<TentacleHistoria>();r.figura=r.actorTentacle.transform;
        }
        else if(nom=="Cel")
        {
            r.captius=EscenariHistoriaEditor.Instanciar(ActorsHistoria.Captius(),r.transform).GetComponent<CaptiusHistoria>();r.figura=r.captius.transform;
            r.captius.drac.transform.localRotation=Quaternion.Euler(0,-90,0);r.captius.Posar(0);
        }
        else
        {
            r.visualOvni=EscenariHistoriaEditor.Instanciar(ActorsHistoria.Ovni(),r.transform).GetComponent<VisualOvniHistoria>();r.figura=r.visualOvni.transform;
            r.captius=EscenariHistoriaEditor.Instanciar(ActorsHistoria.Captius(),r.visualOvni.badia).GetComponent<CaptiusHistoria>();
            r.captius.drac.transform.localRotation=Quaternion.Euler(0,180,0);r.captius.Posar(0,0.9f);
        }
        r.transform.position=new Vector3(1000,1000,1000);return true;
    }
    private static void IntegrarCampCaptura()
    {
        const string path="Assets/Historia/OvniVisual.prefab";
        var visual=AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<VisualOvniHistoria>();
        if(visual.campCaptura!=null&&visual.campCaptura.Length>0)return;
        GameObject root=PrefabUtility.LoadPrefabContents(path);
        try{ActorsHistoria.AssignarCampCaptura(root);PrefabUtility.SaveAsPrefabAsset(root,path);}
        finally{PrefabUtility.UnloadPrefabContents(root);}
    }
    private static bool IntegrarPrefabBoss()
    {
        const string path="Assets/Boss/OVNI.prefab";
        if(AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<PresoBossHistoria>()!=null)return false;
        GameObject root=PrefabUtility.LoadPrefabContents(path);
        try{ConnectarBoss(root.GetComponent<BossFinal>());PrefabUtility.SaveAsPrefabAsset(root,path);}
        finally{PrefabUtility.UnloadPrefabContents(root);}
        return true;
    }
    private static bool IntegrarBoss(bool prefabActualitzat)
    {
        BossFinal b=Object.FindAnyObjectByType<BossFinal>();
        if(!prefabActualitzat&&b.GetComponent<PresoBossHistoria>()!=null)return false;
        // Migració única de la instància anterior; conserva els paràmetres de joc i el marc del raíl.
        Transform t=b.transform;Transform pare=t.parent;Vector3 pos=t.localPosition,escala=t.localScale;Quaternion rot=t.localRotation;string nom=b.name;
        var salut=b.GetComponent<SalutCombat>();
        var nou=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Boss/OVNI.prefab"),pare);
        BossFinal desti=nou.GetComponent<BossFinal>();var novaSalut=nou.GetComponent<SalutCombat>();
        desti.tempsEntrada=b.tempsEntrada;desti.tempsAvisRafega=b.tempsAvisRafega;desti.tempsAvisBarrido=b.tempsAvisBarrido;desti.tempsBarrido=b.tempsBarrido;
        desti.danyRafega=b.danyRafega;desti.danyBarrido=b.danyBarrido;
        novaSalut.vidaMaxima=salut.vidaMaxima;novaSalut.equip=salut.equip;novaSalut.retirarEnMorir=salut.retirarEnMorir;
        nou.name=nom;nou.transform.SetLocalPositionAndRotation(pos,rot);nou.transform.localScale=escala;
        Object.DestroyImmediate(b.gameObject);return true;
    }
    private static void ConnectarBoss(BossFinal b)
    {
        Transform vell=b.visual.Find("DracCaptiu");if(vell!=null)Object.DestroyImmediate(vell.gameObject);
        Transform cuirassa=b.visual.GetComponentsInChildren<EscutBoss>().First().transform;
        var collider=cuirassa.GetComponent<BoxCollider>();collider.center=new Vector3(0,0.65f,0);collider.size=new Vector3(12,4.9f,5.5f);
        foreach(Transform t in cuirassa.Cast<Transform>().ToArray())Object.DestroyImmediate(t.gameObject);
        var v=EscenariHistoriaEditor.Instanciar(ActorsHistoria.Ovni(),cuirassa).GetComponent<VisualOvniHistoria>();v.energia.gameObject.SetActive(false);
        var c=EscenariHistoriaEditor.Instanciar(ActorsHistoria.Captius(),v.badia).GetComponent<CaptiusHistoria>();c.drac.transform.localRotation=Quaternion.Euler(0,180,0);c.Posar(0,0.9f);
        if(b.amic!=null)Object.DestroyImmediate(b.amic.gameObject);if(b.capsula!=null)Object.DestroyImmediate(b.capsula.gameObject);
        b.amic=EscenariHistoriaEditor.Instanciar(ActorsHistoria.Persona(true),b.transform).transform;b.amic.gameObject.SetActive(false);
        b.capsula=EscenariHistoriaEditor.Instanciar(ActorsHistoria.Capsula(),b.transform).transform;b.capsula.gameObject.SetActive(false);
        var preso=b.gameObject.AddComponent<PresoBossHistoria>();preso.ovni=v;preso.captius=c;EditorUtility.SetDirty(b);
    }
}
