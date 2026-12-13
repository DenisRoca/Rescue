using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;
using static ArtRescueAssets;

// Migració de contingut 6F. No reconstrueix nivells, actors ni boss i respecta la versió ja instal·lada.
public static class PrepararPersecucio
{
    public static void Executar()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Atura Play Mode.");
        var setup=EditorSceneManager.GetSceneManagerSetup();
        try
        {
            Marc("Assets/Enemics/RocaBaixa.prefab",new Vector2(-.2f,2.2f),6);
            Marc("Assets/Nivell/RocaVolBaixa.prefab",new Vector2(-.3f,.15f),16);
            Marc("Assets/Nivell/BarreraRestes.prefab",new Vector2(.3f,-.15f),16);
            foreach(string nom in new[]{"Riu","Cel","Espai"})
            {
                var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+nom+".unity");var seq=Object.FindAnyObjectByType<SequenciaRiu>();
                foreach(var prefab in seq.riu.riuPrefabs.Concat(seq.decoracions.Select(d=>d.prefab)))
                {
                    if(prefab==null)continue;
                    foreach(var f in prefab.GetComponentsInChildren<MeshFilter>(true))
                    {
                        if(f.sharedMesh==null||f.sharedMesh.isReadable)continue;
                        string origen=AssetDatabase.GetAssetPath(f.sharedMesh);
                        if(AssetImporter.GetAtPath(origen) is ModelImporter model&&!model.isReadable)
                        {model.isReadable=true;model.SaveAndReimport();Debug.Log("Oclusió: lectura de geometria activada en "+origen);}
                    }
                }
                if(seq.versioTrobades>=2)continue;
                var r=Object.FindAnyObjectByType<RastreHistoria>();
                r.finestres=nom=="Riu"?new[]{new Vector2(.07f,.12f),new Vector2(.57f,.63f)}:new[]{new Vector2(.12f,.22f),new Vector2(.55f,.67f),new Vector2(.82f,.92f)};
                r.figura.gameObject.SetActive(false);
                var l=new List<SequenciaRiu.Onada>(seq.onades);
                void A(float p,TipusEnemic t,float x,float y)=>l.Add(new SequenciaRiu.Onada{progres=p,prefab=seq.onades.First(o=>o.prefab.tipus==t).prefab,posicio=new Vector2(x,y),missatge=""});
                const TipusEnemic T=TipusEnemic.Torreta,P=TipusEnemic.Patruller,E=TipusEnemic.Embestidor;
                if(nom=="Riu")
                {
                    var canvis=new[]{(.35f,.32f),(.47f,.42f),(.57f,.51f),(.66f,.60f),(.79f,.70f),(.89f,.82f)};
                    foreach(var o in l)foreach(var c in canvis)if(Mathf.Abs(o.progres-c.Item1)<.0001f){o.progres=c.Item2;break;}
                    A(.38f,P,2,-.5f);A(.47f,T,-1.7f,.5f);A(.56f,P,-2,.6f);A(.66f,E,-1.8f,-.4f);
                    A(.75f,P,2,.7f);A(.89f,T,-1.7f,.4f);A(.95f,E,1.8f,.3f);
                }
                else if(nom=="Cel")
                {
                    A(.09f,P,2,-.6f);A(.185f,T,-1.8f,.5f);A(.285f,E,-1.6f,-.5f);A(.39f,P,-2,.7f);
                    A(.485f,T,-1.8f,-.3f);A(.58f,P,2,.8f);A(.68f,T,1.8f,.3f);A(.785f,E,1.7f,-.6f);A(.885f,P,-2,.6f);
                }
                else
                {
                    A(.175f,P,2,-.7f);A(.275f,T,-1.8f,.5f);A(.385f,E,-1.8f,.6f);A(.505f,P,-2,-.5f);
                    A(.635f,E,1.8f,.5f);A(.745f,T,-1.8f,.4f);A(.835f,P,-2,.7f);A(.945f,T,1.8f,-.3f);
                }
                seq.onades=l.OrderBy(o=>o.progres).ToArray();seq.versioTrobades=2;
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();
        }
        finally{if(setup.Any(s=>s.isLoaded&&s.isActive))EditorSceneManager.RestoreSceneManagerSetup(setup);else EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");}
    }
    private static void Marc(string path,Vector2 centre,float z)
    {
        if(AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<MarcPas>()!=null)return;
        var root=PrefabUtility.LoadPrefabContents(path);
        try
        {
            foreach(var col in root.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(col);
            foreach(Transform fill in root.transform.Cast<Transform>().ToArray())Object.DestroyImmediate(fill.gameObject);
            foreach(var rend in root.GetComponents<Renderer>())rend.enabled=false;
            var pas=root.AddComponent<MarcPas>();pas.centre=centre;pas.profunditat=z;
            var zona=root.GetComponent<ZonaDany>();zona.dany=15;zona.consumirEnContacte=false;
            Transform visual=Node("MarcAmbObertura",root.transform,new Vector3(centre.x,centre.y,z));zona.visual=visual;
            var cos=AssetDatabase.LoadAssetAtPath<Material>("Assets/ArtRescue/Materials/MarcObstacle.mat");
            var llum=AssetDatabase.LoadAssetAtPath<Material>("Assets/ArtRescue/Materials/AvisObstacle.mat");
            float w=pas.obertura.x,h=pas.obertura.y;
            void Barra(string nom,Vector3 p,Vector3 mida)
            {
                var obj=Forma(nom,PrimitiveType.Cube,visual,cos,p,mida);obj.AddComponent<BoxCollider>().isTrigger=true;
            }
            Barra("Esquerra",new Vector3(-w/2-.5f,0,0),new Vector3(1,h+2,1.2f));
            Barra("Dreta",new Vector3(w/2+.5f,0,0),new Vector3(1,h+2,1.2f));
            Barra("Superior",new Vector3(0,h/2+.5f,0),new Vector3(w,1,1.2f));
            Barra("Inferior",new Vector3(0,-h/2-.5f,0),new Vector3(w,1,1.2f));
            // Vores fines, sense cap panell o etiqueta que tapi el pas.
            foreach(int costat in new[]{-1,1})
            {
                Forma("GuiaVertical",PrimitiveType.Cube,visual,llum,new Vector3(costat*w/2,0,-.63f),new Vector3(.06f,h,.04f));
                Forma("GuiaHoritzontal",PrimitiveType.Cube,visual,llum,new Vector3(0,costat*h/2,-.63f),new Vector3(w,.06f,.04f));
            }
            PrefabUtility.SaveAsPrefabAsset(root,path);
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
    }
}
