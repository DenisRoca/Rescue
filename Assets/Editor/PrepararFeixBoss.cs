using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Només migra l'atac i el seu text d'ajuda; no regenera art, presó, menú o recorregut.
public static class PrepararFeixBoss
{
    [MenuItem("Rescue/Preparar/Integrar feix del boss")]
    public static void Executar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        var setup = EditorSceneManager.GetSceneManagerSetup();
        try
        {
            MigrarPrefab();
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity"); bool canvi = false;
            foreach (var t in Object.FindAnyObjectByType<MenuPrincipal>().ajuda.GetComponentsInChildren<TMPro.TMP_Text>(true))
            {
                string nou = t.text.Replace("segueix el passadís durant l'escombrat", "canvia d'altura quan carrega el feix")
                    .Replace("Segueix el passadís", "Canvia d'altura amb el feix");
                // La versió 6D presenta l'ajuda en dues columnes.
                nou = nou.Replace("Passadís mòbil: segueix-lo", "Feix: canvia d'altura durant l'avís");
                nou = nou.Replace("La cuirassa atura els trets.", "La cuirassa atura els trets.\nFeix: canvia d'altura durant l'avís.");
                // No duplicar la línia en una segona execució.
                nou = nou.Replace("Feix: canvia d'altura durant l'avís.\nFeix: canvia d'altura durant l'avís.", "Feix: canvia d'altura durant l'avís.");
                if (nou != t.text) { t.text = nou; EditorUtility.SetDirty(t); canvi = true; }
            }
            if (canvi) EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }
        finally { if (Array.Exists(setup, s => s.isLoaded)) EditorSceneManager.RestoreSceneManagerSetup(setup); }
    }
    public static void MigrarPrefab()
    {
        const string path = "Assets/Boss/OVNI.prefab";
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<BossFinal>();
        if (asset.feix != null && asset.visualEscombrat == null && asset.feixEsquerre == null && asset.feixDret == null) return;
        var root = PrefabUtility.LoadPrefabContents(path);
        try { Integrar(root.GetComponent<BossFinal>()); PrefabUtility.SaveAsPrefabAsset(root, path); }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }
    public static void Integrar(BossFinal boss)
    {
        if (boss.visualEscombrat != null)
        {
            var v = boss.visualEscombrat;
            foreach (var l in new[] { v.esquerra, v.dreta, v.corredor }) if (l != null) Object.DestroyImmediate(l.gameObject);
            Object.DestroyImmediate(v); boss.visualEscombrat = null;
        }
        // El node antic contenia només les dues parets i EscutBoss, cap actor o emisor.
        if (boss.feixEsquerre != null)
        {
            Transform pare = boss.feixEsquerre.transform.parent;
            if (pare != boss.transform && pare.childCount == 2 && boss.feixDret != null && boss.feixDret.transform.parent == pare)
                Object.DestroyImmediate(pare.gameObject);
            else { Object.DestroyImmediate(boss.feixEsquerre.gameObject); if (boss.feixDret != null) Object.DestroyImmediate(boss.feixDret.gameObject); }
        }
        boss.feixEsquerre = boss.feixDret = null;
        if (boss.feix != null) return;
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/ArtRescue/Materials/RespostaParticules.mat");
        if (mat == null) throw new InvalidOperationException("Falta el material de resposta integrat en 6D.");
        var g = new GameObject("FeixEnergia"); g.transform.SetParent(boss.transform, false);
        var f = g.AddComponent<FeixBoss>(); boss.feix = f;
        f.volum = g.AddComponent<CapsuleCollider>(); f.volum.direction = 2; f.volum.radius = f.radi; f.volum.isTrigger = true; f.volum.enabled = false;
        LineRenderer Linia(string nom)
        {
            var n = new GameObject(nom); n.transform.SetParent(g.transform, false);
            var l = n.AddComponent<LineRenderer>(); l.sharedMaterial = mat; l.useWorldSpace = true;
            l.numCapVertices = 6; l.positionCount = 2; l.enabled = false; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return l;
        }
        f.centre = Linia("Energia"); f.halo = Linia("Halo"); f.guia = Linia("AlturaFixada");
        var c = GameObject.CreatePrimitive(PrimitiveType.Sphere); c.name = "CarregaEmissor"; c.transform.SetParent(g.transform, false);
        Object.DestroyImmediate(c.GetComponent<Collider>()); f.carrega = c.GetComponent<Renderer>(); f.carrega.sharedMaterial = mat; f.carrega.enabled = false;
        boss.tempsAvisBarrido = 1.25f; boss.tempsBarrido = 1.8f; boss.danyBarrido = 18;
    }
}
