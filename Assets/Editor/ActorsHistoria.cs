using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using static ArtRescueAssets;

public static class ActorsHistoria
{
    public static GameObject Persona(bool amic) => Desar<PersonaHistoria>(amic ? "Amic" : "Protagonista", () => CrearPersona(amic));
    public static GameObject Drac() => Desar<DracHistoria>("Drac", CrearDrac);
    public static GameObject Tentacle() => Desar<TentacleHistoria>("Tentacle", CrearTentacle);
    public static GameObject Ovni() => Desar<VisualOvniHistoria>("OvniVisual", CrearOvni);
    public static GameObject Captius() => Desar<CaptiusHistoria>("Captius", () => {
        var root = new GameObject("Captius"); var rig = root.AddComponent<CaptiusHistoria>();
        rig.drac = ((GameObject)PrefabUtility.InstantiatePrefab(Drac(), root.transform)).GetComponent<DracHistoria>();
        rig.amic = ((GameObject)PrefabUtility.InstantiatePrefab(Persona(true), root.transform)).GetComponent<PersonaHistoria>();
        return root;
    });
    public static GameObject Capsula() => Prefab("Fites", "CapsulaRescat", () => {
        var root = new GameObject("CapsulaRescat");
        Forma("Base", PrimitiveType.Cylinder, root.transform, Fosc, Vector3.zero, new Vector3(2.4f, 0.1f, 1.8f));
        Forma("Coberta", PrimitiveType.Cylinder, root.transform, Blanc, new Vector3(0,0.12f,0), new Vector3(2.2f,0.04f,1.65f));
        Forma("Vora", Malla("VoraCapsula",()=>Anell(1,0.035f,32)), root.transform,Energia,new Vector3(0,0.12f,0),new Vector3(1.2f,0.9f,1)).transform.localRotation=Quaternion.Euler(90,0,0);
        return root;
    });
    private static GameObject Desar<T>(string nom, Func<GameObject> crear) where T : Component
    {
        string path = "Assets/Historia/" + nom + ".prefab"; Carpeta("Assets/Historia");
        var existent = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existent != null && existent.GetComponent<T>() != null) return existent;
        GameObject root = crear(); root.name = nom;
        try { return PrefabUtility.SaveAsPrefabAsset(root, path); }
        finally { Object.DestroyImmediate(root); }
    }
    private static Material Pell => Material("PellHistoria", new Color(0.85f, 0.53f, 0.31f), 0.2f);
    private static Material Fosc => Material("DetallsGrafit", new Color(0.025f, 0.045f, 0.065f), 0.3f);
    private static Material Blanc => Material("MarfilHistoria", new Color(0.88f, 0.9f, 0.82f), 0.28f);
    private static Material Groc => Material("BufandaDaurada", new Color(1, 0.7f, 0.12f), 0.18f);
    private static Material Energia => Material("EnergiaCian", new Color(0.19f, 0.86f, 0.9f), 0.4f, 0.1f, true);
    private static Mesh Anella => Malla("AnellaPersonatge", () => Anell(0.5f, 0.085f, 20));
    private static Transform Bola(string nom, Transform pare, Material mat, Vector3 pos, Vector3 mida)
        => Forma(nom, PrimitiveType.Sphere, pare, mat, pos, mida).transform;
    private static void Barra(string nom, Transform pare, Material mat, Vector3 a, Vector3 b, float gruix)
    {
        Transform t = Forma(nom, PrimitiveType.Cylinder, pare, mat, (a + b) * 0.5f, new Vector3(gruix, Vector3.Distance(a, b) * 0.5f, gruix)).transform;
        t.localRotation = Quaternion.FromToRotation(Vector3.up, b - a);
    }
    private static GameObject CrearPersona(bool amic)
    {
        var root = new GameObject("Persona"); var rig = root.AddComponent<PersonaHistoria>();
        Material roba = Material(amic ? "JaquetaBlava" : "JaquetaCoral", amic ? new Color(0.05f, 0.4f, 0.7f) : new Color(0.88f, 0.21f, 0.1f), 0.16f);
        Material pantalons = Material("PantalonsPilot", new Color(0.1f, 0.17f, 0.23f), 0.1f);
        Material cuir = Material("CuirPilot", new Color(0.24f, 0.12f, 0.065f), 0.2f);
        rig.cintura = Node("Cintura", root.transform, new Vector3(0, 0.72f, 0));
        Bola("Malucs", rig.cintura, pantalons, Vector3.zero, new Vector3(0.34f, 0.22f, 0.25f));
        rig.tronc = Node("Tronc", rig.cintura, Vector3.zero);
        Bola("Jaqueta", rig.tronc, roba, new Vector3(0, 0.2f, 0), new Vector3(0.47f, 0.52f, 0.29f));
        Forma("Cremallera", PrimitiveType.Cube, rig.tronc, Groc, new Vector3(0, 0.18f, 0.147f), new Vector3(0.018f, 0.34f, 0.018f));
        Forma("Cinturo", PrimitiveType.Cube, rig.tronc, cuir, new Vector3(0, -0.015f, 0), new Vector3(0.36f, 0.06f, 0.27f));
        Forma("Sivella", PrimitiveType.Cube, rig.tronc, Groc, new Vector3(0, -0.015f, 0.15f), Vector3.one * 0.065f);
        for (int i = -1; i <= 1; i += 2)
            Forma("Butxaca", PrimitiveType.Cube, rig.tronc, roba, new Vector3(i * 0.12f, 0.18f, 0.135f), new Vector3(0.11f, 0.12f, 0.04f));
        rig.cap = Node("Cap", rig.tronc, new Vector3(0, 0.58f, 0));
        Bola("Coll", rig.tronc, Pell, new Vector3(0, 0.43f, 0), new Vector3(0.15f, 0.16f, 0.15f));
        Bola("Cara", rig.cap, Pell, Vector3.zero, new Vector3(0.38f, 0.43f, 0.35f));
        Bola("Nas", rig.cap, Pell, new Vector3(0, -0.01f, 0.19f), new Vector3(0.09f, 0.1f, 0.09f));
        rig.ulls = new Transform[2]; rig.celles = new Transform[2];
        for (int i = 0; i < 2; ++i)
        {
            float signe = i == 0 ? -1 : 1;
            Bola("Orella", rig.cap, Pell, new Vector3(signe * 0.19f, -0.015f, 0), new Vector3(0.07f, 0.12f, 0.085f));
            Transform ull = Node("Ull" + i, rig.cap, new Vector3(signe * 0.085f, 0.035f, 0.153f)); rig.ulls[i] = ull;
            Bola("Blanc", ull, Blanc, Vector3.zero, new Vector3(0.1f, 0.12f, 0.055f));
            Bola("Pupilla", ull, Fosc, new Vector3(0, -0.004f, 0.028f), new Vector3(0.045f, 0.066f, 0.025f));
            Bola("Reflex", ull, Blanc, new Vector3(-0.009f, 0.015f, 0.042f), Vector3.one * 0.012f);
            rig.celles[i] = Forma("Cella" + i, PrimitiveType.Cube, rig.cap, cuir, new Vector3(signe * 0.087f, 0.115f, 0.153f), new Vector3(0.11f, 0.025f, 0.035f)).transform;
        }
        rig.somriure = Forma("Somriure", Malla("SomriurePersona", () => ArcSomriure()), rig.cap, Fosc, new Vector3(0, -0.1f, 0.163f), Vector3.one);
        rig.bocaOberta = Bola("BocaOberta", rig.cap, Fosc, new Vector3(0, -0.1f, 0.174f), new Vector3(0.085f, 0.1f, 0.025f)).gameObject;
        rig.bocaOberta.SetActive(false);
        if (amic)
        {
            Bola("Cabells", rig.cap, cuir, new Vector3(0, 0.15f, -0.035f), new Vector3(0.41f, 0.22f, 0.37f));
            Bola("Serrell", rig.cap, cuir, new Vector3(-0.055f, 0.14f, 0.12f), new Vector3(0.27f, 0.12f, 0.14f)).localRotation = Quaternion.Euler(0, 0, -20);
            Transform scarf = Node("Bufanda", rig.tronc, new Vector3(0, 0.42f, 0));
            Forma("VoltaColl", PrimitiveType.Cylinder, scarf, Groc, Vector3.zero, new Vector3(0.24f, 0.04f, 0.23f));
            Bola("Nus", scarf, Groc, new Vector3(-0.13f, -0.01f, 0.02f), Vector3.one * 0.12f);
            rig.bufanda = new Transform[3]; Transform anterior = scarf;
            for (int i = 0; i < 3; ++i)
            {
                Transform b = Node("Plec" + i, anterior, i == 0 ? new Vector3(-0.12f, 0, -0.07f) : new Vector3(0, -0.14f, 0));
                Forma("Tela", PrimitiveType.Cube, b, Groc, new Vector3(0, -0.07f, 0), new Vector3(0.13f - i * 0.015f, 0.155f, 0.025f));
                rig.bufanda[i] = b; anterior = b;
            }
        }
        else
        {
            rig.bufanda = Array.Empty<Transform>();
            Bola("CascPilot", rig.cap, cuir, new Vector3(0, 0.13f, -0.045f), new Vector3(0.42f, 0.27f, 0.39f));
            for (int i = -1; i <= 1; i += 2)
            {
                Forma("Ullera", Anella, rig.cap, Groc, new Vector3(i * 0.085f, 0.17f, 0.16f), Vector3.one * 0.14f);
                Bola("VidreUllera", rig.cap, Material("VidreCabina", new Color(0.045f, 0.42f, 0.48f), 0.75f, 0.35f), new Vector3(i * 0.085f, 0.17f, 0.16f), new Vector3(0.11f, 0.09f, 0.025f));
            }
        }
        for (int i = 0; i < 2; ++i)
        {
            float signe = i == 0 ? -1 : 1;
            Transform brac = Node("Espatlla" + i, rig.tronc, new Vector3(signe * 0.25f, 0.33f, 0));
            Forma("Maniga", PrimitiveType.Capsule, brac, roba, new Vector3(0, -0.14f, 0), new Vector3(0.15f, 0.18f, 0.15f));
            Transform colze = Node("Colze" + i, brac, new Vector3(0, -0.28f, 0));
            Forma("Avantbraç", PrimitiveType.Capsule, colze, roba, new Vector3(0, -0.1f, 0), new Vector3(0.13f, 0.14f, 0.13f));
            Transform ma = Node("Ma" + i, colze, new Vector3(0, -0.26f, 0));
            Bola("Guant", ma, amic ? Pell : cuir, Vector3.zero, new Vector3(0.14f, 0.15f, 0.12f));
            Bola("Polze", ma, amic ? Pell : cuir, new Vector3(-signe * 0.065f, 0.01f, 0.025f), Vector3.one * 0.06f);
            Transform cama = Node("Maluc" + i, rig.cintura, new Vector3(signe * 0.115f, -0.02f, 0));
            Forma("Cuixa", PrimitiveType.Capsule, cama, pantalons, new Vector3(0, -0.15f, 0), new Vector3(0.17f, 0.18f, 0.18f));
            Transform genoll = Node("Genoll" + i, cama, new Vector3(0, -0.32f, 0));
            Forma("Cama", PrimitiveType.Capsule, genoll, pantalons, new Vector3(0, -0.12f, 0), new Vector3(0.15f, 0.16f, 0.16f));
            Forma("Bota", PrimitiveType.Cube, genoll, cuir, new Vector3(0, -0.29f, 0.045f), new Vector3(0.18f, 0.17f, 0.31f));
            Forma("Sola", PrimitiveType.Cube, genoll, Fosc, new Vector3(0, -0.365f, 0.055f), new Vector3(0.19f, 0.035f, 0.32f));
            if (i == 0) { rig.bracEsquerre = brac; rig.colzeEsquerre = colze; rig.maEsquerra = ma; rig.camaEsquerra = cama; rig.genollEsquerre = genoll; }
            else { rig.bracDret = brac; rig.colzeDret = colze; rig.maDreta = ma; rig.camaDreta = cama; rig.genollDret = genoll; }
        }
        return root;
    }
    private static Mesh ArcSomriure()
    {
        var vertices = new Vector3[18]; var triangles = new int[48];
        for (int i = 0; i < 9; ++i)
        {
            float x = (i / 8f - 0.5f) * 0.105f, y = x * x * 7;
            vertices[i * 2] = new Vector3(x, y, 0); vertices[i * 2 + 1] = new Vector3(x, y + 0.014f, 0);
            if (i == 8) continue; int j = i * 6, k = i * 2;
            triangles[j] = k; triangles[j + 1] = k + 2; triangles[j + 2] = k + 1; triangles[j + 3] = k + 1; triangles[j + 4] = k + 2; triangles[j + 5] = k + 3;
        }
        var m = new Mesh { vertices = vertices, triangles = triangles }; m.RecalculateNormals(); return m;
    }
    private static GameObject CrearDrac()
    {
        var root = new GameObject("Drac"); var rig = root.AddComponent<DracHistoria>();
        Material verd = Material("DracJade", new Color(0.13f, 0.47f, 0.33f), 0.2f);
        Material clar = Material("DracVentre", new Color(0.62f, 0.74f, 0.38f), 0.18f);
        Material ala = Material("MembranaDrac", new Color(0.37f, 0.17f, 0.47f), 0.15f);
        Bola("Tòrax", root.transform, verd, new Vector3(0, 1.25f, 0), new Vector3(1.45f, 1.7f, 2.45f));
        Bola("Ventre", root.transform, clar, new Vector3(0, 0.95f, 0.63f), new Vector3(1.0f, 1.35f, 1.15f));
        for (int i = 0; i < 4; ++i) Bola("EscataVentre", root.transform, verd, new Vector3(0, 0.65f + i * 0.2f, 1.14f - i * 0.06f), new Vector3(0.8f - i * 0.07f, 0.035f, 0.04f));
        rig.coll = Node("Coll", root.transform, new Vector3(0, 1.7f, 0.95f));
        Forma("CollJade", PrimitiveType.Capsule, rig.coll, verd, new Vector3(0, 0.15f, 0.22f), new Vector3(0.74f, 0.65f, 0.8f)).transform.localRotation = Quaternion.Euler(50, 0, 0);
        rig.cap = Node("Cap", rig.coll, new Vector3(0, 0.4f, 0.65f));
        Bola("Crani", rig.cap, verd, new Vector3(0, 0.25f, 0.1f), new Vector3(1.06f, 0.8f, 1.1f));
        Bola("Musell", rig.cap, verd, new Vector3(0, 0.15f, 0.69f), new Vector3(1.12f, 0.36f, 0.8f));
        Bola("SostreBoca", rig.cap, Fosc, new Vector3(0, -0.005f, 0.66f), new Vector3(0.95f, 0.08f, 0.75f));
        rig.mandibula = Node("Mandibula", rig.cap, new Vector3(0, -0.04f, -0.08f));
        Bola("MandibulaJade", rig.mandibula, verd, new Vector3(0, -0.1f, 0.62f), new Vector3(1.08f, 0.22f, 1.25f));
        Bola("InteriorBoca", rig.mandibula, Material("BocaDrac", new Color(0.33f, 0.11f, 0.16f)), new Vector3(0, 0.02f, 0.65f), new Vector3(0.9f, 0.05f, 1.0f));
        rig.boca = Node("AmicABoca", rig.cap, new Vector3(0.05f, -0.17f, 0.99f));
        for (int i = -1; i <= 1; i += 2)
        {
            Transform ull = Node("Ull" + i, rig.cap, new Vector3(i * 0.44f, 0.37f, 0.35f));
            Bola("BlancUll", ull, Blanc, Vector3.zero, new Vector3(0.31f, 0.36f, 0.28f));
            Bola("Pupilla", ull, Fosc, new Vector3(0, -0.015f, 0.125f), new Vector3(0.12f, 0.22f, 0.06f));
            Bola("ReflexUll", ull, Blanc, new Vector3(-0.03f, 0.045f, 0.16f), Vector3.one * 0.04f);
            if (i < 0) rig.ullEsquerre = ull; else rig.ullDret = ull;
            Bola("Cella", rig.cap, verd, new Vector3(i * 0.45f, 0.61f, 0.32f), new Vector3(0.44f, 0.12f, 0.32f));
            Forma("Banya", Malla("BanyaDrac", () => Roca(9, true)), rig.cap, Groc, new Vector3(i * 0.43f, 0.74f, -0.14f), new Vector3(0.18f, 0.85f, 0.2f)).transform.localRotation = Quaternion.Euler(-22, 0, i * -15);
            Bola("Nariu", rig.cap, Fosc, new Vector3(i * 0.29f, 0.25f, 1.05f), new Vector3(0.1f, 0.065f, 0.025f));
            for (int j = 0; j < 3; ++j)
                Forma("Dent", Malla("DentDrac", () => Roca(2, true)), rig.mandibula, Blanc, new Vector3(i * 0.42f, 0.06f, 0.3f + j * 0.26f), new Vector3(0.08f, 0.2f, 0.08f));
        }
        rig.ales = new Transform[2]; rig.puntesAla = new Transform[2]; rig.potes = new Transform[4];
        for (int i = 0; i < 2; ++i)
        {
            float s = i == 0 ? -1 : 1; Transform a = Node("EspatllaAla" + i, root.transform, new Vector3(s * 0.55f, 1.9f, -0.3f)); rig.ales[i] = a;
            Barra("BraçAla", a, verd, Vector3.zero, new Vector3(s * 1.0f, 0.3f, -0.2f), 0.14f);
            Transform punta = Node("ColzeAla" + i, a, new Vector3(s * 1.0f, 0.3f, -0.2f)); rig.puntesAla[i] = punta;
            Forma("Membrana", Malla("Membrana" + i, () => Membrana(s)), punta, ala, Vector3.zero, Vector3.one);
            foreach (Vector3 extrem in new[] { new Vector3(s * 1.6f, 0.05f, -0.4f), new Vector3(s * 1.1f, -0.2f, -1.6f), new Vector3(s * 0.2f, -0.3f, -1.45f) })
                Barra("DitAla", punta, verd, Vector3.zero, extrem, 0.065f);
            for (int j = 0; j < 2; ++j)
            {
                Transform p = Node("Pota" + (i * 2 + j), root.transform, new Vector3(s * 0.6f, 1.0f, j == 0 ? 0.7f : -0.75f));
                Forma("Cuixa", PrimitiveType.Capsule, p, verd, new Vector3(0, -0.27f, 0), new Vector3(0.35f, 0.32f, 0.36f));
                Bola("Peu", p, verd, new Vector3(0, -0.55f, 0.15f), new Vector3(0.42f, 0.22f, 0.6f));
                for (int k = 0; k < 3; ++k) Bola("Urpa", p, Blanc, new Vector3((k - 1) * 0.11f, -0.55f, 0.39f), new Vector3(0.07f, 0.07f, 0.18f));
                rig.potes[i * 2 + j] = p;
            }
        }
        rig.cua = new Transform[5]; Transform darrer = root.transform;
        for (int i = 0; i < 5; ++i)
        {
            Transform c = Node("Cua" + i, darrer, i == 0 ? new Vector3(0, 1.0f, -1.0f) : new Vector3(0, 0, -0.45f));
            Bola("Escata", c, verd, new Vector3(0, 0, -0.2f), new Vector3(0.55f - i * 0.085f, 0.5f - i * 0.075f, 0.65f));
            rig.cua[i] = c; darrer = c;
        }
        Forma("PuntaCua", Malla("PuntaCua", () => Roca(4, true)), darrer, Groc, new Vector3(0, 0, -0.6f), new Vector3(0.35f, 0.45f, 0.5f));
        AjustarAnatomiaDrac(root);
        return root;
    }
    public static void AjustarAnatomiaDrac(GameObject root)
    {
        var rig=root.GetComponent<DracHistoria>();
        rig.boca.localPosition=new Vector3(-0.48f,-0.30f,0.75f);rig.boca.localRotation=Quaternion.Euler(0,-55,0);
        foreach(Transform t in rig.cap)
        {
            float? y=t.name=="Crani"?0.55f:t.name=="Musell"?0.45f:t.name=="SostreBoca"?0.28f:t.name.StartsWith("Ull")?0.67f:t.name=="Cella"?0.91f:t.name=="Banya"?1.04f:t.name=="Nariu"?0.55f:(float?)null;
            if(y.HasValue)t.localPosition=new Vector3(t.localPosition.x,y.Value,t.localPosition.z);
            if(t.name=="Banya")t.GetComponent<MeshFilter>().sharedMesh=Malla("CornDrac",Con);
        }
        foreach(MeshFilter f in rig.mandibula.GetComponentsInChildren<MeshFilter>())
            if(f.name=="Dent")f.sharedMesh=Malla("CornDrac",Con);
    }
    private static Mesh Con()
    {
        var punts=new Vector3[27];var tr=new int[27];
        for(int i=0;i<9;++i)
        {
            float a=i*Mathf.PI*2/9,b=(i+1)*Mathf.PI*2/9;int k=i*3;
            punts[k]=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));punts[k+1]=Vector3.up;punts[k+2]=new Vector3(Mathf.Cos(b),0,Mathf.Sin(b));tr[k]=k;tr[k+1]=k+1;tr[k+2]=k+2;
        }
        var m=new Mesh{vertices=punts,triangles=tr};m.RecalculateNormals();return m;
    }
    private static Mesh Membrana(float s)
    {
        Vector3[] p = { Vector3.zero, new Vector3(s * 1.6f, 0.05f, -0.4f), new Vector3(s * 1.1f, -0.2f, -1.6f), new Vector3(s * 0.65f, -0.1f, -1.25f), new Vector3(s * 0.2f, -0.3f, -1.45f) };
        int[] front = { 0, 1, 2, 0, 2, 3, 0, 3, 4 }; var tr = front.Concat(front.Reverse().Select(i => i + p.Length)).ToArray();
        var mesh = new Mesh { vertices = p.Select(v => v + Vector3.up * 0.012f).Concat(p.Select(v => v - Vector3.up * 0.012f)).ToArray(), triangles = tr }; mesh.RecalculateNormals(); return mesh;
    }
    private static GameObject CrearTentacle()
    {
        const int anelles = 19, costats = 10;
        var root = new GameObject("Tentacle"); var rig = root.AddComponent<TentacleHistoria>();
        rig.ossos = new Transform[anelles]; var bind = new Matrix4x4[anelles];
        var vertices = new Vector3[anelles * costats]; var pes = new BoneWeight[vertices.Length];
        var triangles = new int[(anelles - 1) * costats * 6];
        for (int i = 0; i < anelles; ++i)
        {
            rig.ossos[i] = Node("Os" + i, i == 0 ? root.transform : rig.ossos[i - 1], new Vector3(0, i == 0 ? 0 : 0.3f, 0));
            bind[i] = rig.ossos[i].worldToLocalMatrix * root.transform.localToWorldMatrix;
            float radi = Mathf.Lerp(0.33f, 0.055f, i / (float)(anelles - 1));
            for (int j = 0; j < costats; ++j)
            {
                float a = j * Mathf.PI * 2 / costats; int k = i * costats + j;
                vertices[k] = new Vector3(Mathf.Cos(a) * radi, i * 0.3f, Mathf.Sin(a) * radi);
                pes[k] = new BoneWeight { boneIndex0 = i, weight0 = 0.8f, boneIndex1 = Mathf.Max(0, i - 1), weight1 = 0.2f };
                if (i == anelles - 1) continue;
                int n = i * costats + (j + 1) % costats, o = (i * costats + j) * 6;
                triangles[o] = k; triangles[o + 1] = k + costats; triangles[o + 2] = n + costats;
                triangles[o + 3] = k; triangles[o + 4] = n + costats; triangles[o + 5] = n;
            }
            if (i > 4 && i % 2 == 0)
                Forma("Ventosa", PrimitiveType.Cylinder, rig.ossos[i], Material("Ventoses", new Color(0.91f, 0.48f, 0.6f)), new Vector3(0, 0, -radi), new Vector3(radi * 1.1f, 0.025f, radi * 1.1f)).transform.localRotation = Quaternion.Euler(90, 0, 0);
        }
        Mesh mesh = Malla("TentacleArticulat", () => {
            var m = new Mesh { vertices = vertices, triangles = triangles, boneWeights = pes, bindposes = bind }; m.RecalculateNormals(); return m;
        });
        var renderer = root.AddComponent<SkinnedMeshRenderer>(); renderer.sharedMesh = mesh; renderer.bones = rig.ossos; renderer.rootBone = rig.ossos[0];
        renderer.sharedMaterial = Material("TentacleVioleta", new Color(0.4f, 0.12f, 0.37f), 0.45f);
        renderer.localBounds = new Bounds(Vector3.up * 2, Vector3.one * 13); renderer.updateWhenOffscreen = true;
        Bola("Punta", rig.ossos[anelles - 1], renderer.sharedMaterial, Vector3.zero, Vector3.one * 0.11f);
        rig.agafada = Node("CentreAgafada", root.transform, Vector3.up * 4);
        return root;
    }
    private static GameObject CrearOvni()
    {
        var root = new GameObject("OvniVisual"); var rig = root.AddComponent<VisualOvniHistoria>();
        Material metall = Material("MetallPetroli", new Color(0.045f, 0.15f, 0.2f), 0.4f, 0.45f);
        Material vora = Material("CuirassaVioleta", new Color(0.3f, 0.15f, 0.46f), 0.45f, 0.5f);
        Bola("Carena", root.transform, metall, new Vector3(0, 1.0f, 0), new Vector3(12, 1.6f, 5.9f));
        Bola("PontComandament", root.transform, vora, new Vector3(0, 2.05f, 0.3f), new Vector3(4.7f, 2.0f, 3.8f));
        rig.corona = Node("Corona", root.transform, new Vector3(0, 0.95f, 0));
        Forma("Vora", Malla("VoraOvni", () => Anell(1, 0.035f, 48)), rig.corona, Blanc, Vector3.zero, new Vector3(6, 3, 1)).transform.localRotation = Quaternion.Euler(90, 0, 0);
        for (int i = 0; i < 12; ++i)
        {
            float a = i * Mathf.PI / 6;
            Bola("Finestra", rig.corona, Energia, new Vector3(Mathf.Cos(a) * 5.2f, 0.07f, Mathf.Sin(a) * 2.45f), new Vector3(0.25f, 0.2f, 0.25f));
        }
        rig.energia = Bola("NucliVisual", root.transform, Energia, new Vector3(0, 0, -3.1f), Vector3.one * 2.35f).GetComponent<Renderer>();
        Forma("MarcNucli", Malla("MarcNucliOvni", () => Anell(1.3f, 0.16f, 24)), root.transform, vora, new Vector3(0, 0, -3.03f), Vector3.one);
        rig.badia = Node("BadiaCaptius", root.transform, new Vector3(1.7f, -3.5f, 0.7f));
        rig.plaques = new Transform[4];
        for (int i = 0; i < 4; ++i)
        {
            float a = i * Mathf.PI / 2; Transform p = Node("Placa" + i, root.transform, new Vector3(Mathf.Cos(a) * 3.2f, 1.15f, Mathf.Sin(a) * 1.8f));
            Forma("Cuirassa", PrimitiveType.Cube, p, vora, Vector3.zero, new Vector3(2.5f, 0.18f, 1.3f)); rig.plaques[i] = p;
        }
        for (int i = -1; i <= 1; i += 2)
        {
            Bola("Motor", root.transform, metall, new Vector3(i * 4, 0, -1), new Vector3(1.3f, 1.4f, 1.5f));
            Bola("SortidaMotor", root.transform, Groc, new Vector3(i * 4, -0.5f, -1), new Vector3(0.8f, 0.4f, 0.8f));
            Forma("BarraPreso", PrimitiveType.Cylinder, root.transform, Energia, new Vector3(1.7f + i * 2.7f, -1.7f, 0.7f), new Vector3(0.07f, 1.8f, 0.07f));
        }
        Forma("PresoInferior", Malla("PresoOvni", () => Anell(1, 0.04f, 32)), root.transform, Energia, new Vector3(1.7f, -3.6f, 0.7f), new Vector3(2.7f, 1.9f, 1)).transform.localRotation = Quaternion.Euler(90, 0, 0);
        AssignarCampCaptura(root);
        return root;
    }
    public static void AssignarCampCaptura(GameObject root)
    {
        root.GetComponent<VisualOvniHistoria>().campCaptura=root.GetComponentsInChildren<Renderer>(true)
            .Where(r=>r.name=="BarraPreso"||r.name=="PresoInferior").ToArray();
    }
}
