using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

// Les fàbriques creen valors inicials. Un asset existent és l'original editable i no es reemplaça.
public static class ArtRescueAssets
{
    public const string Arrel = "Assets/ArtRescue";
    public static void Carpeta(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        Carpeta(Path.GetDirectoryName(path).Replace('\\', '/'));
        AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
    }
    public static Material Material(string nom, Color color, float lluentor = 0.18f, float metall = 0, bool emissiu = false)
    {
        string path = Arrel + "/Materials/" + nom + ".mat";
        var existent = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existent != null) return existent;
        Carpeta(Arrel + "/Materials");
        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = nom, enableInstancing = true };
        mat.SetColor("_BaseColor", color); mat.SetFloat("_Smoothness", lluentor); mat.SetFloat("_Metallic", metall);
        if (emissiu) { mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", color * 0.6f); }
        AssetDatabase.CreateAsset(mat, path); return mat;
    }
    public static Mesh Malla(string nom, Func<Mesh> crear)
    {
        string path = Arrel + "/Malles/" + nom + ".asset";
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh != null) return mesh;
        Carpeta(Arrel + "/Malles"); mesh = crear(); mesh.name = nom;
        AssetDatabase.CreateAsset(mesh, path); return mesh;
    }
    public static GameObject Prefab(string categoria, string nom, Func<GameObject> crear)
    {
        string carpeta = Arrel + "/" + categoria;
        var existent = AssetDatabase.LoadAssetAtPath<GameObject>(carpeta + "/" + nom + ".prefab");
        if (existent != null) return existent;
        Carpeta(carpeta); GameObject obj = crear(); obj.name = nom;
        try { return PrefabUtility.SaveAsPrefabAsset(obj, carpeta + "/" + nom + ".prefab"); }
        finally { Object.DestroyImmediate(obj); }
    }
    public static Transform Node(string nom, Transform pare, Vector3 pos)
    {
        var obj = new GameObject(nom); obj.transform.SetParent(pare, false); obj.transform.localPosition = pos; return obj.transform;
    }
    public static GameObject Forma(string nom, PrimitiveType tipus, Transform pare, Material mat, Vector3 pos, Vector3 escala)
    {
        var obj = GameObject.CreatePrimitive(tipus); Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.name = nom; obj.transform.SetParent(pare, false); obj.transform.localPosition = pos; obj.transform.localScale = escala;
        AcabarRenderer(obj.GetComponent<MeshRenderer>(), mat); return obj;
    }
    public static GameObject Forma(string nom, Mesh mesh, Transform pare, Material mat, Vector3 pos, Vector3 escala)
    {
        var obj = Node(nom, pare, pos).gameObject; obj.transform.localScale = escala;
        obj.AddComponent<MeshFilter>().sharedMesh = mesh; AcabarRenderer(obj.AddComponent<MeshRenderer>(), mat); return obj;
    }
    private static void AcabarRenderer(MeshRenderer r, Material mat)
    {
        r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.On; r.receiveShadows = true;
    }
    private sealed class Triangles
    {
        private readonly List<Vector3> punts = new List<Vector3>();
        private readonly List<int> indexs = new List<int>();
        public void Afegir(Vector3 a, Vector3 b, Vector3 c)
        {
            int n = punts.Count; punts.Add(a); punts.Add(b); punts.Add(c); indexs.Add(n); indexs.Add(n + 1); indexs.Add(n + 2);
        }
        public Mesh Acabar()
        {
            var m = new Mesh(); m.SetVertices(punts); m.SetTriangles(indexs, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }
    }
    public static Mesh Roca(int llavor, bool illa)
    {
        int costats = 9;
        float[] altures = illa ? new[] { -0.85f, -0.4f, 0.1f, 0.3f } : new[] { -0.5f, -0.25f, 0.25f, 0.5f };
        float[] radis = illa ? new[] { 0.13f, 0.6f, 1f, 0.73f } : new[] { 0.4f, 0.93f, 0.84f, 0.35f };
        var p = new Vector3[4, costats]; var t = new Triangles();
        for (int j = 0; j < 4; ++j)
            for (int i = 0; i < costats; ++i)
            {
                float a = i * Mathf.PI * 2 / costats + j * 0.14f;
                float r = radis[j] * (1 + Mathf.Sin(i * 7.7f + j * 4.3f + llavor) * 0.13f);
                p[j, i] = new Vector3(Mathf.Cos(a) * r, altures[j] + Mathf.Sin(i * 3.3f + llavor) * 0.06f, Mathf.Sin(a) * r);
            }
        for (int j = 0; j < 3; ++j)
            for (int i = 0; i < costats; ++i)
            {
                int n = (i + 1) % costats;
                t.Afegir(p[j, i], p[j + 1, i], p[j + 1, n]); t.Afegir(p[j, i], p[j + 1, n], p[j, n]);
            }
        for (int i = 0; i < costats; ++i)
        {
            int n = (i + 1) % costats;
            t.Afegir(new Vector3(0, altures[3], 0), p[3, n], p[3, i]);
            t.Afegir(new Vector3(0, altures[0], 0), p[0, i], p[0, n]);
        }
        return t.Acabar();
    }
    public static Mesh Anell(float radi, float gruix, int costats = 32)
    {
        var t = new Triangles(); const int seccio = 6;
        Vector3 Punt(int i, int j)
        {
            float a = i * Mathf.PI * 2 / costats, b = j * Mathf.PI * 2 / seccio;
            return new Vector3(Mathf.Cos(a) * (radi + Mathf.Cos(b) * gruix), Mathf.Sin(a) * (radi + Mathf.Cos(b) * gruix), Mathf.Sin(b) * gruix);
        }
        for (int i = 0; i < costats; ++i)
            for (int j = 0; j < seccio; ++j)
            {
                Vector3 a = Punt(i, j), b = Punt(i + 1, j), c = Punt(i + 1, j + 1), d = Punt(i, j + 1);
                t.Afegir(a, b, c); t.Afegir(a, c, d);
            }
        return t.Acabar();
    }
    public static Mesh Ala(float signe)
    {
        Vector3[] p = { new Vector3(0.13f, 0, 0.32f), new Vector3(signe * 0.98f, 0, -0.28f),
            new Vector3(signe * 0.94f, 0, -0.54f), new Vector3(0.13f, 0, -0.38f) };
        p[0].x *= signe; p[3].x *= signe;
        if (signe < 0) Array.Reverse(p);
        var t = new Triangles(); Vector3 h = Vector3.up * 0.04f;
        t.Afegir(p[0] + h, p[1] + h, p[2] + h); t.Afegir(p[0] + h, p[2] + h, p[3] + h);
        t.Afegir(p[0] - h, p[2] - h, p[1] - h); t.Afegir(p[0] - h, p[3] - h, p[2] - h);
        for (int i = 0; i < 4; ++i)
        {
            int n = (i + 1) % 4;
            t.Afegir(p[i] - h, p[n] - h, p[n] + h); t.Afegir(p[i] - h, p[n] + h, p[i] + h);
        }
        return t.Acabar();
    }
    public static Mesh Nuvol()
    {
        var esfera = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Mesh baseMesh = esfera.GetComponent<MeshFilter>().sharedMesh; Object.DestroyImmediate(esfera);
        var combina = new CombineInstance[6];
        Vector3[] pos = { new Vector3(-1.3f, 0, 0), new Vector3(-0.3f, 0.3f, 0), new Vector3(0.6f, 0.1f, 0.1f),
            new Vector3(1.35f, -0.1f, 0), new Vector3(0, -0.2f, 0.5f), new Vector3(-0.7f, -0.2f, 0.65f) };
        for (int i = 0; i < combina.Length; ++i)
            combina[i] = new CombineInstance { mesh = baseMesh, transform = Matrix4x4.TRS(pos[i], Quaternion.identity, new Vector3(1.8f, 1.15f + i % 2 * 0.4f, 1.9f)) };
        var mesh = new Mesh(); mesh.CombineMeshes(combina); return mesh;
    }
    public static Mesh Superficie()
    {
        var t = new Triangles();
        for (int z = 0; z < 12; ++z)
            for (int x = 0; x < 12; ++x)
            {
                Vector3 a = new Vector3(-6 + x, 0, z * (12.16f / 12) - 0.08f), b = a + Vector3.right, c = b + Vector3.forward * (12.16f / 12), d = a + Vector3.forward * (12.16f / 12);
                t.Afegir(a, c, b); t.Afegir(a, d, c);
            }
        Mesh mesh = t.Acabar(); Bounds bounds = mesh.bounds; bounds.Expand(new Vector3(0, 0.3f, 0)); mesh.bounds = bounds; return mesh;
    }
    public static void CombinarDecoracio(Transform root, string nom)
    {
        var fonts = root.GetComponentsInChildren<MeshFilter>();
        foreach (var grup in fonts.GroupBy(f => f.GetComponent<MeshRenderer>().sharedMaterial))
        {
            CombineInstance[] peces = grup.Select(f => new CombineInstance { mesh = f.sharedMesh,
                transform = root.worldToLocalMatrix * f.transform.localToWorldMatrix }).ToArray();
            Mesh mesh = Malla(nom + "_" + grup.Key.name, () => {
                var resultat = new Mesh { indexFormat = IndexFormat.UInt32 }; resultat.CombineMeshes(peces); return resultat;
            });
            Forma(grup.Key.name, mesh, root, grup.Key, Vector3.zero, Vector3.one);
        }
        foreach (MeshFilter f in fonts) Object.DestroyImmediate(f.gameObject);
    }
}
