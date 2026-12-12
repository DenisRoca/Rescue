using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class PrepararEnemics
{
    private const string Carpeta = "Assets/Enemics";
    [MenuItem("Rescue/Preparar/Integrar enemics i recompenses")]
    public static void Executar()
    {
        PreparacioSegura.Comprovar("PrepararEnemics");
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!AssetDatabase.IsValidFolder(Carpeta)) AssetDatabase.CreateFolder("Assets", "Enemics");
        Material fosc = Material("Metall", new Color(0.13f, 0.18f, 0.22f));
        Material taronja = Material("Torreta", new Color(1f, 0.32f, 0.08f));
        Material blau = Material("Patruller", new Color(0.2f, 0.6f, 1f));
        Material vermell = Material("Embestidor", new Color(1f, 0.12f, 0.34f));
        Material verd = Material("Escut", new Color(0.2f, 1f, 0.35f));
        Material cian = Material("Laser", new Color(0.1f, 0.95f, 1f));
        Material groc = Material("Bomba", new Color(1f, 0.8f, 0.1f));
        Material roca = Material("Roca", new Color(0.28f, 0.35f, 0.33f));
        Mesh anell = CrearAnell();
        RecollibleCombat escut = Premi("SupplyRing", TipusRecollible.Escut, verd, anell, 35, "ESCUT");
        RecollibleCombat laser = Premi("LaserUpgrade", TipusRecollible.Laser, cian, anell, 1, "LÀSER");
        RecollibleCombat bomba = Premi("BombSupply", TipusRecollible.Bomba, groc, anell, 1, "BOMBA");
        Enemic torreta = CrearEnemic(TipusEnemic.Torreta, taronja, fosc, groc, anell, escut);
        Enemic patruller = CrearEnemic(TipusEnemic.Patruller, blau, fosc, groc, anell, laser);
        Enemic embestidor = CrearEnemic(TipusEnemic.Embestidor, vermell, fosc, groc, anell, bomba);
        GameObject barrera = CrearRocaBaixa(roca, groc);
        GameObject decorativa = new GameObject("RocaDecorativa");
        Malla("Base", PrimitiveType.Cube, decorativa.transform, roca, new Vector3(0, 0.6f, 0), new Vector3(1.4f, 1.2f, 1.7f));
        Malla("Cim", PrimitiveType.Cube, decorativa.transform, verd, new Vector3(0.3f, 1.3f, 0.2f), new Vector3(0.9f, 0.35f, 0.8f));
        decorativa = Desar(decorativa, "RocaDecorativa");
        GameObject balisa = new GameObject("BalisaColisionable");
        Malla("Pilar", PrimitiveType.Cube, balisa.transform, fosc, new Vector3(0, 1.8f, 0), new Vector3(0.6f, 1.2f, 0.65f));
        Malla("Llum", PrimitiveType.Cube, balisa.transform, groc, new Vector3(0, 2.3f, -0.02f), new Vector3(0.64f, 0.15f, 0.7f));
        BoxCollider colBalisa = balisa.AddComponent<BoxCollider>(); colBalisa.center = new Vector3(0, 1.8f, 0); colBalisa.size = new Vector3(0.6f, 1.2f, 0.65f); colBalisa.isTrigger = true;
        balisa.AddComponent<ZonaDany>().dany = 10;
        balisa = Desar(balisa, "BalisaColisionable");
        ProjectilCombat baseLaser = AssetDatabase.LoadAssetAtPath<ProjectilCombat>("Assets/Combat/Laser.prefab");
        GameObject tret = UnityEngine.Object.Instantiate(baseLaser.gameObject); tret.name = "ProjectilHostil";
        foreach (Renderer rend in tret.GetComponentsInChildren<Renderer>()) rend.sharedMaterial = taronja;
        tret.transform.GetChild(0).localScale = new Vector3(0.13f, 0.28f, 0.13f);
        tret.GetComponent<ProjectilCombat>().radi = 0.14f; tret.GetComponent<ProjectilCombat>().duradaMaxima = 3.5f;
        ProjectilCombat hostil = Desar(tret, "ProjectilHostil").GetComponent<ProjectilCombat>();

        var escena = EditorSceneManager.OpenScene("Assets/Scenes/Riu.unity", OpenSceneMode.Single);
        CreaRiu riu = UnityEngine.Object.FindAnyObjectByType<CreaRiu>();
        riu.obstaclePrefabs = new[] { AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pont.prefab"), barrera };
        for (int i = 0; i < riu.riu.Length; ++i) { Vector3 entrada = riu.riu[i]; entrada.z = -1; riu.riu[i] = entrada; }
        foreach (int i in new[] { 2, 8, 13, 17, 23, 31 }) { Vector3 entrada = riu.riu[i]; entrada.z = 0; riu.riu[i] = entrada; }
        foreach (int i in new[] { 4, 11, 16, 28 }) { Vector3 entrada = riu.riu[i]; entrada.z = 1; riu.riu[i] = entrada; }
        ObjectesCombat objectes = UnityEngine.Object.FindAnyObjectByType<ObjectesCombat>(); objectes.projectilHostilPrefab = hostil;
        SequenciaRiu seq = UnityEngine.Object.FindAnyObjectByType<SequenciaRiu>();
        if (seq == null) seq = new GameObject("SequenciaRiu").AddComponent<SequenciaRiu>();
        seq.riu = riu; seq.objectes = objectes;
        seq.onades = new[] {
            Onada(0.025f, torreta, -1.7f, 0.3f, "TORRETA · ESQUIVA EL TRET DESPRÉS DE L'AVÍS"),
            Onada(0.155f, patruller, 2f, 0.2f, "PATRULLER · TRAVESSA EL RIU DISPARANT"),
            Onada(0.31f, embestidor, -1.5f, 0, "EMBESTIDOR · APARTA'T QUAN PREPARI LA CÀRREGA"),
            Onada(0.45f, torreta, 1.7f, 0.3f, "TORRETA A LA DRETA"),
            Onada(0.65f, patruller, -2f, 0.3f, "PATRULLER · BUSCA LA MILLORA LÀSER"),
            Onada(0.86f, embestidor, 1.5f, 0, "EMBESTIDOR · LA RECOMPENSA ÉS UNA BOMBA") };
        var decoracions = new List<SequenciaRiu.Decoracio>();
        for (int i = 2; i < 138; i += 5)
            decoracions.Add(new SequenciaRiu.Decoracio { segment = i, prefab = decorativa, posicio = new Vector3(i % 2 == 0 ? -5.7f : 5.7f, 0, 4) });
        int j = 0;
        foreach (int i in new[] { 12, 41, 70, 105 })
            decoracions.Add(new SequenciaRiu.Decoracio { segment = i, prefab = balisa, posicio = new Vector3(j++ % 2 == 0 ? -2.2f : 2.2f, 0, 4) });
        seq.decoracions = decoracions.ToArray();
        EditorSceneManager.SaveScene(escena);
        var practica = EditorSceneManager.OpenScene("Assets/Scenes/PracticaCombat.unity", OpenSceneMode.Single);
        UnityEngine.Object.FindAnyObjectByType<ObjectesCombat>().projectilHostilPrefab = hostil;
        EditorSceneManager.SaveScene(practica);
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        Debug.Log("Rescue: sis onades de tres arquetips, tres drops, sis ponts distribuïts, quatre roques baixes i decoració integrats a Riu.");
    }
    private static SequenciaRiu.Onada Onada(float progres, Enemic enemic, float x, float y, string missatge)
        => new SequenciaRiu.Onada { progres = progres, prefab = enemic, posicio = new Vector2(x, y), missatge = missatge };
    private static Enemic CrearEnemic(TipusEnemic tipus, Material color, Material fosc, Material groc, Mesh anell, RecollibleCombat premi)
    {
        GameObject obj = new GameObject(tipus.ToString());
        obj.AddComponent<SalutCombat>().vidaMaxima = tipus == TipusEnemic.Embestidor ? 80 : 60;
        Enemic enemic = obj.AddComponent<Enemic>(); enemic.tipus = tipus; enemic.recompensaPrefab = premi;
        enemic.tempsAvis = tipus == TipusEnemic.Embestidor ? 0.85f : 0.7f;
        Transform visual = new GameObject("Visual").transform; visual.SetParent(obj.transform, false); enemic.visual = visual;
        if (tipus == TipusEnemic.Torreta)
        {
            Malla("Suport", PrimitiveType.Cylinder, visual, fosc, new Vector3(0, -1.35f, 0), new Vector3(0.4f, 1.15f, 0.4f));
            Malla("Base", PrimitiveType.Cylinder, visual, fosc, new Vector3(0, -0.5f, 0), new Vector3(1.7f, 0.2f, 1.7f));
            Malla("Cap", PrimitiveType.Cube, visual, color, Vector3.zero, new Vector3(1.2f, 0.8f, 1.0f));
        }
        else if (tipus == TipusEnemic.Patruller)
        {
            Malla("Cos", PrimitiveType.Capsule, visual, color, Vector3.zero, new Vector3(0.7f, 0.7f, 0.7f)).transform.localRotation = Quaternion.Euler(90, 0, 0);
            Malla("Ales", PrimitiveType.Cube, visual, fosc, Vector3.zero, new Vector3(2.2f, 0.18f, 0.65f));
            for (int i = -1; i <= 1; i += 2) Malla("Motor" + i, PrimitiveType.Sphere, visual, color, new Vector3(i * 0.9f, 0, 0), Vector3.one * 0.4f);
        }
        else
        {
            Malla("Cos", PrimitiveType.Cube, visual, color, Vector3.zero, new Vector3(0.9f, 0.9f, 1.3f)).transform.localRotation = Quaternion.Euler(0, 0, 45);
            Malla("Punta", PrimitiveType.Sphere, visual, groc, new Vector3(0, 0, -0.8f), new Vector3(0.4f, 0.4f, 0.8f));
            Malla("Aleta", PrimitiveType.Cube, visual, fosc, Vector3.zero, new Vector3(1.7f, 0.12f, 0.7f));
        }
        GameObject cano = Malla("Cano", PrimitiveType.Cylinder, visual, fosc, new Vector3(0, 0, -0.7f), new Vector3(0.2f, 0.4f, 0.2f));
        cano.transform.localRotation = Quaternion.Euler(90, 0, 0);
        Transform emissor = new GameObject("Emissor").transform; emissor.SetParent(obj.transform, false); emissor.localPosition = new Vector3(0, 0, -1.1f); enemic.emissor = emissor;
        GameObject av = new GameObject("Avis", typeof(MeshFilter), typeof(MeshRenderer)); av.transform.SetParent(visual, false);
        av.GetComponent<MeshFilter>().sharedMesh = anell; av.GetComponent<Renderer>().sharedMaterial = groc;
        av.transform.localPosition = new Vector3(0, 0, -0.9f); av.SetActive(false); enemic.avis = av.transform;
        LineRenderer linia = obj.AddComponent<LineRenderer>(); linia.sharedMaterial = groc;
        linia.positionCount = 2; linia.useWorldSpace = true; linia.startWidth = linia.endWidth = 0.045f; linia.enabled = false; enemic.trajectoria = linia;
        BoxCollider col = obj.AddComponent<BoxCollider>(); col.isTrigger = true;
        col.size = tipus == TipusEnemic.Patruller ? new Vector3(2.1f, 0.8f, 1.4f) : new Vector3(1.3f, 1.3f, 1.7f);
        Etiqueta(obj.transform, tipus.ToString().ToUpperInvariant(), new Vector3(0, 1.1f, 0), 2.6f);
        return Desar(obj, tipus.ToString()).GetComponent<Enemic>();
    }
    private static RecollibleCombat Premi(string nom, TipusRecollible tipus, Material color, Mesh anell, int quantitat, string text)
    {
        GameObject obj = new GameObject(nom);
        RecollibleCombat premi = obj.AddComponent<RecollibleCombat>(); premi.tipus = tipus; premi.quantitat = quantitat;
        premi.color = color.GetColor("_BaseColor");
        Transform visual = new GameObject("Visual").transform; visual.SetParent(obj.transform, false); premi.visual = visual;
        if (tipus == TipusRecollible.Escut)
        {
            GameObject forma = new GameObject("Anell", typeof(MeshFilter), typeof(MeshRenderer)); forma.transform.SetParent(visual, false);
            forma.GetComponent<MeshFilter>().sharedMesh = anell; forma.GetComponent<Renderer>().sharedMaterial = color;
        }
        else if (tipus == TipusRecollible.Laser)
        {
            for (int i = -1; i <= 1; i += 2) Malla("Laser" + i, PrimitiveType.Cube, visual, color, new Vector3(i * 0.22f, 0, 0), new Vector3(0.14f, 1.1f, 0.2f));
        }
        else Malla("Bomba", PrimitiveType.Cube, visual, color, Vector3.zero, Vector3.one * 0.8f).transform.localRotation = Quaternion.Euler(0, 25, 30);
        obj.AddComponent<SphereCollider>().radius = premi.radiRecollida; obj.GetComponent<Collider>().isTrigger = true;
        Etiqueta(obj.transform, text, new Vector3(0, -0.95f, 0), 3f);
        return Desar(obj, nom).GetComponent<RecollibleCombat>();
    }
    private static GameObject CrearRocaBaixa(Material roca, Material groc)
    {
        GameObject obj = new GameObject("RocaBaixa");
        Malla("Roca", PrimitiveType.Cube, obj.transform, roca, new Vector3(0, 1.2f, 6), new Vector3(6.4f, 2.4f, 1.8f));
        for (int i = -3; i <= 3; ++i) Malla("Vora" + i, PrimitiveType.Cube, obj.transform, groc, new Vector3(i * 0.9f, 2.36f, 5.05f), new Vector3(0.35f, 0.08f, 0.08f));
        BoxCollider col = obj.AddComponent<BoxCollider>(); col.center = new Vector3(0, 1.2f, 6); col.size = new Vector3(6.4f, 2.4f, 1.8f); col.isTrigger = true;
        obj.AddComponent<ZonaDany>().dany = 15;
        Etiqueta(obj.transform, "PUJA", new Vector3(0, 3.3f, 5.8f), 4f);
        return Desar(obj, "RocaBaixa");
    }
    private static void Etiqueta(Transform pare, string text, Vector3 pos, float mida)
    {
        GameObject obj = new GameObject("Etiqueta", typeof(TextMeshPro)); obj.transform.SetParent(pare, false); obj.transform.localPosition = pos;
        TextMeshPro tmp = obj.GetComponent<TextMeshPro>(); tmp.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        tmp.fontSize = mida; tmp.text = text; tmp.alignment = TextAlignmentOptions.Center; tmp.color = Color.white;
        tmp.rectTransform.sizeDelta = new Vector2(6, 0.8f);
    }
    private static Material Material(string nom, Color color)
    {
        string path = Carpeta + "/" + nom + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(mat, path); }
        mat.SetColor("_BaseColor", color); EditorUtility.SetDirty(mat); return mat;
    }
    private static GameObject Malla(string nom, PrimitiveType tipus, Transform pare, Material mat, Vector3 pos, Vector3 escala)
    {
        GameObject obj = GameObject.CreatePrimitive(tipus); obj.name = nom; UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.transform.SetParent(pare, false); obj.transform.localPosition = pos; obj.transform.localScale = escala;
        obj.GetComponent<Renderer>().sharedMaterial = mat; obj.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; return obj;
    }
    private static GameObject Desar(GameObject obj, string nom)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(obj, Carpeta + "/" + nom + ".prefab"); UnityEngine.Object.DestroyImmediate(obj); return prefab;
    }
    private static Mesh CrearAnell()
    {
        const int n = 20, m = 6;
        var vertexs = new Vector3[n * m]; var triangles = new int[n * m * 6];
        for (int i = 0; i < n; ++i)
            for (int j = 0; j < m; ++j)
            {
                float a = i * 2f * Mathf.PI / n, b = j * 2f * Mathf.PI / m;
                float r = 0.65f + Mathf.Cos(b) * 0.12f;
                vertexs[i * m + j] = new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, Mathf.Sin(b) * 0.12f);
                int k = (i * m + j) * 6, x = i * m + j, y = ((i + 1) % n) * m + j;
                int z = i * m + (j + 1) % m, w = ((i + 1) % n) * m + (j + 1) % m;
                triangles[k] = x; triangles[k + 1] = y; triangles[k + 2] = z;
                triangles[k + 3] = y; triangles[k + 4] = w; triangles[k + 5] = z;
            }
        Mesh mesh = new Mesh { name = "AnellRescue", vertices = vertexs, triangles = triangles }; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        string path = Carpeta + "/Anell.asset"; Mesh existent = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existent == null) { AssetDatabase.CreateAsset(mesh, path); return mesh; }
        EditorUtility.CopySerialized(mesh, existent); UnityEngine.Object.DestroyImmediate(mesh); EditorUtility.SetDirty(existent); return existent;
    }
}
