using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ValidacioActorsHistoria
{
    private static readonly List<string> proves=new List<string>();
    [Serializable] private class Informe { public bool correcte;public string unity,detall;public string[] comprovacions; }
    private static void Exigir(bool valor,string text){if(!valor)throw new InvalidOperationException(text);proves.Add(text);}
    [MenuItem("Rescue/Validacio/Validar actors guio i persistencia")]
    public static void Executar()
    {
        var setup=EditorSceneManager.GetSceneManagerSetup();proves.Clear();
        try
        {
            foreach(string nom in new[]{"Amic","Protagonista"})
            {
                var p=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Historia/"+nom+".prefab").GetComponent<PersonaHistoria>();
                Exigir(p.cap!=null&&p.cintura!=null&&p.tronc!=null&&p.maEsquerra!=null&&p.maDreta!=null&&p.bracEsquerre!=null&&p.bracDret!=null
                    &&p.colzeEsquerre!=null&&p.colzeDret!=null&&p.genollEsquerre!=null&&p.genollDret!=null
                    &&p.ulls.Length==2&&p.celles.Length==2&&p.bufanda.All(t=>t!=null),nom+": articulacions i expressió amb referències explícites");
            }
            var drac=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Historia/Drac.prefab").GetComponent<DracHistoria>();
            Exigir(drac.boca!=null&&drac.mandibula!=null&&drac.ales.Length==2&&drac.cua.Length>=4,"Drac: boca, mandíbula, ales i cua assignades");
            var tentacle=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Historia/Tentacle.prefab").GetComponent<TentacleHistoria>();
            var pell=tentacle.GetComponentInChildren<SkinnedMeshRenderer>();
            Exigir(tentacle.agafada!=null&&pell!=null&&pell.bones.Length==tentacle.ossos.Length&&pell.sharedMesh.bindposes.Length==pell.bones.Length
                &&pell.sharedMesh.boneWeights.Length==pell.sharedMesh.vertexCount,"Tentacle: pell contínua, pesos i ossos complets");
            var pH=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/HistoriaRescue.prefab").GetComponent<PlaHistoria>();
            Exigir(pH.captius!=null&&pH.protagonistaActor!=null&&pH.tentacleActor!=null&&pH.ovniActor.badia!=null&&pH.ovniActor.campCaptura.Length==3&&pH.capsula!=null
                &&pH.plaReencontre.dracMarxa!=null,"Escenari narratiu connecta tots els actors i ancoratges de resolució");
            foreach(MomentHistoria moment in Enum.GetValues(typeof(MomentHistoria)))
            {
                var pla=pH.guio.Llegir(moment);
                Exigir(pla.durada>0&&pla.preses.Length>=3&&pla.preses[0].inici==0&&pla.preses.Select(p=>p.inici).SequenceEqual(pla.preses.Select(p=>p.inici).OrderBy(t=>t))
                    &&pla.sons.Select(p=>p.progres).SequenceEqual(pla.sons.Select(p=>p.progres).OrderBy(t=>t)),moment+": plans i senyals ordenats en dades editables");
            }
            Exigir(pH.GetComponentsInChildren<Collider>(true).Length==0&&pH.GetComponentsInChildren<AudioListener>(true).Length==0,
                "Escenari sense colliders ni listeners addicionals");
            var b=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Boss/OVNI.prefab").GetComponent<BossFinal>();var preso=b.GetComponent<PresoBossHistoria>();
            Exigir(preso!=null&&preso.captius!=null&&b.amic.GetComponent<PersonaHistoria>()!=null&&b.nucli.GetComponent<Collider>()!=null
                &&b.emissorEsquerre!=null&&b.emissorDret!=null&&b.feixEsquerre!=null&&b.feixDret!=null,
                "Prefab base del boss usa actors canònics i conserva nucli, emissores i feixos");
            foreach(string nom in new[]{"Riu","Cel","Espai","PlanetaBoss"})
            {
                EditorSceneManager.OpenScene("Assets/Scenes/"+nom+".unity");
                if(nom=="PlanetaBoss")Exigir(UnityEngine.Object.FindAnyObjectByType<BossFinal>().GetComponents<PresoBossHistoria>().Length==1,"Planeta: una única presó visual, sense duplicació heretada");
                else
                {
                    var r=UnityEngine.Object.FindAnyObjectByType<RastreHistoria>();
                    Exigir(r!=null&&(nom=="Riu"?r.actorTentacle!=null:nom=="Cel"?r.captius!=null:r.visualOvni!=null&&r.captius!=null),nom+": rastre amb el mateix actor canònic");
                }
            }
            string abans=Empremta();PrepararHistoria.Executar();Exigir(abans==Empremta(),"Repetir prepare-history conserva tots els assets i escenes de joc");
            ProvarEdicio();
            Escriure(true,"Actors, dades, integració i persistència verificats; la qualitat visual es revisa per separat.");
        }
        catch(Exception e){Escriure(false,e.ToString());throw;}
        finally
        {
            if(setup.Any(s=>s.isLoaded&&s.isActive))EditorSceneManager.RestoreSceneManagerSetup(setup);
            else EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        }
    }
    private static void ProvarEdicio()
    {
        string[] paths={"Assets/Historia/GuioHistoria.asset","Assets/Historia/Amic.prefab"};var bytes=paths.Select(File.ReadAllBytes).ToArray();
        string abans=Empremta();
        try
        {
            var guio=AssetDatabase.LoadAssetAtPath<GuioHistoria>(paths[0]);var presa=guio.plans[0].preses[0];presa.cameraInici.x+=0.12f;
            guio.plans[0].preses[0]=presa;EditorUtility.SetDirty(guio);AssetDatabase.SaveAssetIfDirty(guio);
            GameObject root=PrefabUtility.LoadPrefabContents(paths[1]);
            try{root.GetComponent<PersonaHistoria>().cap.localPosition+=Vector3.up*0.01f;PrefabUtility.SaveAsPrefabAsset(root,paths[1]);}
            finally{PrefabUtility.UnloadPrefabContents(root);}
            string editat=Empremta();PrepararHistoria.Executar();PrepararHistoria.Executar();
            Exigir(editat==Empremta(),"Edicions manuals de càmera i actor sobreviuen a dues preparacions");
        }
        finally
        {
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
            for(int i=0;i<paths.Length;i++){File.WriteAllBytes(paths[i],bytes[i]);AssetDatabase.ImportAsset(paths[i],ImportAssetOptions.ForceUpdate);}
        }
        Exigir(abans==Empremta(),"Fixture retorna exactament els bytes originals");
    }
    private static string Empremta()
    {
        string[] carpetes={"Assets/ArtRescue","Assets/Historia","Assets/Resources","Assets/Boss","Assets/Scenes"};
        using(var sha=SHA256.Create())
        {
            foreach(string path in carpetes.SelectMany(c=>Directory.GetFiles(c,"*",SearchOption.AllDirectories)).OrderBy(p=>p))
            {byte[] bytes=File.ReadAllBytes(path);sha.TransformBlock(bytes,0,bytes.Length,bytes,0);}
            sha.TransformFinalBlock(Array.Empty<byte>(),0,0);return BitConverter.ToString(sha.Hash);
        }
    }
    private static void Escriure(bool correcte,string detall)
    {
        Directory.CreateDirectory("output/logs");File.WriteAllText("output/logs/validacio-actors-historia.json",JsonUtility.ToJson(new Informe{
            correcte=correcte,unity=Application.unityVersion,detall=detall,comprovacions=proves.ToArray()},true));
    }
}
