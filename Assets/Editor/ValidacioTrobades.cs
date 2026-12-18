using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class ValidacioTrobades
{
    private static readonly List<string> proves=new List<string>();
    [Serializable] private class Informe{public bool correcte;public string unity,detall;public string[] comprovacions;}
    private static void Exigir(bool b,string text){if(!b)throw new InvalidOperationException(text);proves.Add(text);}
    public static void Executar()
    {
        var setup=EditorSceneManager.GetSceneManagerSetup();proves.Clear();
        try
        {
            foreach(var cas in new[]{("Riu",19,100f),("Cel",25,100f),("Espai",22,80f)})
            {
                EditorSceneManager.OpenScene("Assets/Scenes/"+cas.Item1+".unity");var seq=UnityEngine.Object.FindAnyObjectByType<SequenciaRiu>();
                Exigir(seq.onades.Length==cas.Item2&&seq.riu.duradaObjectiu==cas.Item3,cas.Item1+": dades de campanya i durada guardades");
                Exigir(seq.onades.All(o=>o.prefab!=null)&&seq.onades.Select(o=>o.progres).SequenceEqual(seq.onades.Select(o=>o.progres).OrderBy(t=>t))
                    &&seq.onades.Select(o=>o.prefab.tipus).Distinct().Count()==3,cas.Item1+": tres comportaments, seqüència ordenada i completa");
                Exigir(seq.onades.GroupBy(o=>o.progres).Any(g=>g.Count()==2)&&seq.onades.GroupBy(o=>o.progres).All(g=>g.Count()<=2),cas.Item1+": combinacions amb màxim dos enemics simultanis per grup");
                Exigir(seq.onades.All(o=>Mathf.Abs(o.posicio.x)<=2&&Mathf.Abs(o.posicio.y)<=1),cas.Item1+": aparicions dins les altures i laterals accessibles");
            }
            foreach(TipusEnemic t in Enum.GetValues(typeof(TipusEnemic)))
            {
                var e=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Enemics/"+t+".prefab").GetComponent<Enemic>();var v=e.GetComponent<VisualEnemic>();var salut=e.GetComponent<SalutCombat>();
                Exigir(v!=null&&v.visor!=null&&v.cano!=null&&v.reactor!=null&&v.fragments.All(p=>p!=null)&&!salut.gestionarFlaix&&!salut.respostaMortGenerica,t+": actuació i mort amb propietari únic");
                Exigir(e.tempsAvis>=.8f&&e.recompensaPrefab!=null&&e.recompensaPrefab.durada>=8&&e.visual.GetComponentsInChildren<Collider>(true).Length==0,t+": avís, recompensa i geometria sense col·lisions afegides");
            }
            var boss=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Boss/OVNI.prefab").GetComponent<BossFinal>();
            Exigir(boss.GetComponent<SalutCombat>().vidaMaxima==4000&&boss.GetComponent<PresoBossHistoria>()!=null&&boss.feix!=null
                &&boss.feix.centre!=null&&boss.feix.halo!=null&&boss.feix.guia!=null&&boss.feix.volum!=null
                &&boss.feixEsquerre==null&&boss.feixDret==null&&boss.visualEscombrat==null,"Boss: salut, presó 6B i línies de física compartida conservats");
            Exigir(Vector3.Distance(Enemic.PredirIntercepcio(new Vector3(0,0,60),Vector3.zero,new Vector3(0,0,20),40),new Vector3(0,0,20))<.001f,"Intercepció té en compte l'avanç del raíl sense modificar el punt lateral fixat");
            Exigir(Enemic.PredirIntercepcio(new Vector3(0,0,60),new Vector3(2,1,0),Vector3.zero,40)==new Vector3(2,1,0),"Raíl aturat conserva exactament l'objectiu del pla de control");
            string abans=Empremta();PrepararTrobades.Executar();PrepararPersecucio.Executar();PrepararRetocs.Executar();PrepararTrobades.Executar();PrepararPersecucio.Executar();PrepararRetocs.Executar();Exigir(abans==Empremta(),"Preparacions de trobades, persecució i retocs repetides conserven assets i escenes instal·lats");
            ProvarEdicio();Provar6H();Escriure(true,"Contingut, responsables visuals i persistència verificats");
        }
        catch(Exception e){Escriure(false,e.ToString());throw;}
        finally{if(setup.Any(s=>s.isLoaded&&s.isActive))EditorSceneManager.RestoreSceneManagerSetup(setup);else EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");}
    }
    private static void ProvarEdicio()
    {
        string[] paths={"Assets/Scenes/Riu.unity","Assets/Enemics/Patruller.prefab","Assets/Enemics/LaserUpgrade.prefab","Assets/Enemics/RocaBaixa.prefab"};var bytes=paths.Select(File.ReadAllBytes).ToArray();
        try
        {
            var scene=EditorSceneManager.OpenScene(paths[0]);UnityEngine.Object.FindAnyObjectByType<SequenciaRiu>().onades[0].missatge="Prova d'edició manual";EditorSceneManager.SaveScene(scene);
            var root=PrefabUtility.LoadPrefabContents(paths[1]);
            try{root.GetComponent<VisualEnemic>().cano.localPosition+=Vector3.up*.01f;PrefabUtility.SaveAsPrefabAsset(root,paths[1]);}
            finally{PrefabUtility.UnloadPrefabContents(root);}
            for(int i=2;i<paths.Length;i++)
            {
                var objecte=PrefabUtility.LoadPrefabContents(paths[i]);
                try{objecte.GetComponentsInChildren<MeshRenderer>()[0].transform.localPosition+=Vector3.up*.01f;PrefabUtility.SaveAsPrefabAsset(objecte,paths[i]);}
                finally{PrefabUtility.UnloadPrefabContents(objecte);}
            }
            string editat=Empremta();PrepararTrobades.Executar();PrepararPersecucio.Executar();PrepararRetocs.Executar();Exigir(editat==Empremta(),"Edicions manuals de missatge, peça, premi i marc sobreviuen a la preparació");
        }
        finally
        {
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
            for(int i=0;i<paths.Length;i++){File.WriteAllBytes(paths[i],bytes[i]);AssetDatabase.ImportAsset(paths[i],ImportAssetOptions.ForceUpdate);}
        }
    }
    private static void Provar6H()
    {
        string[] paths={"Assets/Nivell/TorretaCel.prefab","Assets/Resources/BancSoRescue.asset"};var bytes=paths.Select(File.ReadAllBytes).ToArray();
        try
        {
            var root=PrefabUtility.LoadPrefabContents(paths[0]);
            try{root.GetComponent<Enemic>().visual.localPosition+=Vector3.up*.01f;PrefabUtility.SaveAsPrefabAsset(root,paths[0]);}
            finally{PrefabUtility.UnloadPrefabContents(root);}
            var banc=AssetDatabase.LoadAssetAtPath<BancSoRescue>(paths[1]);banc.efectes+=.01f;EditorUtility.SetDirty(banc);AssetDatabase.SaveAssets();
            string editat=Empremta();Preparar6H.Executar();Preparar6H.Executar();PrepararPassos.Executar();PrepararPassos.Executar();
            Exigir(editat==Empremta(),"6H repetit conserva edicions manuals de variant i banc sonor sense duplicar recursos");
        }
        finally
        {
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
            for(int i=0;i<paths.Length;i++){File.WriteAllBytes(paths[i],bytes[i]);AssetDatabase.ImportAsset(paths[i],ImportAssetOptions.ForceUpdate);}
        }
    }

    private static string Empremta()
    {
        using(var sha=SHA256.Create())
        {
            foreach(string path in new[]{"Assets/Audio","Assets/Prefabs","Assets/Nivell","Assets/ArtRescue","Assets/Historia","Assets/Resources","Assets/Boss","Assets/Enemics","Assets/Scenes"}.SelectMany(c=>Directory.GetFiles(c,"*",SearchOption.AllDirectories)).OrderBy(p=>p))
            {byte[] bytes=File.ReadAllBytes(path);sha.TransformBlock(bytes,0,bytes.Length,bytes,0);}
            sha.TransformFinalBlock(Array.Empty<byte>(),0,0);return BitConverter.ToString(sha.Hash);
        }
    }
    private static void Escriure(bool b,string detall)
    {
        Directory.CreateDirectory("output/logs");File.WriteAllText("output/logs/validacio-trobades.json",JsonUtility.ToJson(new Informe{correcte=b,unity=Application.unityVersion,detall=detall,comprovacions=proves.ToArray()},true));
    }
}
