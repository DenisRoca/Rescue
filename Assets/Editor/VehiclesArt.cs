using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using static ArtRescueAssets;

public static class VehiclesArt
{
    public static GameObject Crear(string nom, string model, int tipus)
    {
        GameObject prefab = Prefab("Vehicles", nom, () => Construir(nom, model, tipus));
        if (tipus == 2 && prefab.transform.Find("AletesOrbitals") == null)
        {
            string path = AssetDatabase.GetAssetPath(prefab); var root = PrefabUtility.LoadPrefabContents(path);
            try { DetallsNau(root); PrefabUtility.SaveAsPrefabAsset(root, path); }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        return prefab;
    }
    private static void DetallsNau(GameObject root)
    {
        Material blau = Material("MetallPetroli", new Color(0.045f, 0.15f, 0.2f), 0.4f, 0.45f);
        Material blanc = Material("CascIvori", new Color(0.82f, 0.87f, 0.78f), 0.35f, 0.15f);
        foreach (Renderer r in root.transform.Find("ModelClasse").GetComponentsInChildren<Renderer>()) r.sharedMaterials = Enumerable.Repeat(blau, r.sharedMaterials.Length).ToArray();
        Transform timo = root.transform.Find("Timó"); if (timo != null) Object.DestroyImmediate(timo.gameObject);
        Transform aletes = Node("AletesOrbitals", root.transform, Vector3.zero);
        for (int i = -1; i <= 1; i += 2)
        {
            Transform aleta = Forma("Aleta" + i, PrimitiveType.Cube, aletes, blanc, new Vector3(i * 0.55f, 0.18f, -0.5f), new Vector3(0.08f, 0.46f, 0.4f)).transform;
            aleta.localRotation = Quaternion.Euler(-22, 0, i * -28);
            Forma("CarenaOrbital" + i, PrimitiveType.Capsule, aletes, blanc, new Vector3(i * 0.57f, -0.06f, -0.24f), new Vector3(0.32f, 0.25f, 0.32f)).transform.localRotation = Quaternion.Euler(90, 0, 0);
        }
    }

    private static GameObject Construir(string nom, string pathModel, int tipus)
    {
        var root = new GameObject(nom); var vehicle = root.AddComponent<VisualVehicle>();
        Material casc = Material("CascIvori", new Color(0.82f, 0.87f, 0.78f), 0.35f, 0.15f);
        Material blau = Material("MetallPetroli", new Color(0.045f, 0.15f, 0.2f), 0.4f, 0.45f);
        Material corall = Material("CorallAliat", new Color(0.9f, 0.24f, 0.12f), 0.3f, 0.2f);
        Material or = Material("OcreAliat", new Color(0.96f, 0.61f, 0.12f), 0.3f, 0.25f);
        Material vidre = Material("VidreCabina", new Color(0.045f, 0.42f, 0.48f), 0.75f, 0.35f);
        Material llum = Material("EnergiaCian", new Color(0.19f, 0.86f, 0.9f), 0.4f, 0.1f, true);
        GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(pathModel), root.transform);
        model.name = "ModelClasse";
        var rend = model.GetComponentsInChildren<Renderer>();
        if (rend.Length == 0) throw new InvalidOperationException(pathModel + ": sense geometria.");
        Bounds bounds = rend[0].bounds;
        foreach (Renderer r in rend) { bounds.Encapsulate(r.bounds); r.sharedMaterials = Enumerable.Repeat(casc, r.sharedMaterials.Length).ToArray(); }
        float escala = Mathf.Min(1.3f / bounds.size.z, 0.74f / bounds.size.y, 1.3f / bounds.size.x);
        model.transform.localScale = Vector3.one * escala;
        model.transform.localPosition = -bounds.center * escala;

        Forma("Quilla", PrimitiveType.Cube, root.transform, blau, new Vector3(0, -0.29f, -0.03f), new Vector3(0.43f, 0.12f, 1.35f));
        Forma("FranjaSuperior", PrimitiveType.Cube, root.transform, tipus == 0 ? or : corall, new Vector3(0, 0.29f, -0.2f), new Vector3(0.18f, 0.09f, 0.7f));
        vehicle.cabina = Node("AncoratgeCabina", root.transform, new Vector3(0, 0.24f, 0.22f));
        Forma("Cabina", PrimitiveType.Sphere, root.transform, vidre, new Vector3(0, 0.23f, 0.17f), new Vector3(0.46f, 0.3f, 0.65f));
        Forma("MarcCabina", PrimitiveType.Cube, root.transform, or, new Vector3(0, 0.2f, -0.1f), new Vector3(0.51f, 0.07f, 0.06f));
        var motors = new Transform[2];
        Mesh aro = Malla("AnellVehicle", () => Anell(0.5f, 0.1f, 16));
        for (int i = 0; i < 2; ++i)
        {
            float signe = i == 0 ? -1 : 1;
            float x = signe * (tipus == 0 ? 0.48f : 0.57f);
            GameObject motor = Forma("GondolaMotor" + i, PrimitiveType.Cylinder, root.transform, blau,
                new Vector3(x, -0.12f, -0.28f), new Vector3(0.27f, 0.44f, 0.27f));
            motor.transform.localRotation = Quaternion.Euler(90, 0, 0);
            Forma("CarenaMotor" + i, PrimitiveType.Cube, root.transform, tipus == 0 ? or : corall,
                new Vector3(x, -0.12f, -0.25f), new Vector3(0.3f, 0.18f, 0.48f));
            Forma("Tovera" + i, aro, root.transform, casc, new Vector3(x, -0.12f, -0.75f), Vector3.one * 0.27f);
            motors[i] = Node("AncoratgeMotor" + i, root.transform, new Vector3(x, -0.12f, -0.81f));
            if (tipus == 0)
            {
                Transform helice = Node("Helice" + i, root.transform, new Vector3(x, -0.12f, -0.8f));
                helice.gameObject.AddComponent<RotacioVisual>().grausPerSegon = new Vector3(0, 0, signe * 720);
                for (int b = 0; b < 3; ++b)
                {
                    Transform pala = Forma("Pala" + b, PrimitiveType.Cube, helice, or, new Vector3(0, 0, -0.01f), new Vector3(0.035f, 0.34f, 0.035f)).transform;
                    pala.localRotation = Quaternion.Euler(0, 0, b * 60);
                }
                Forma("Portell" + i, PrimitiveType.Sphere, root.transform, vidre, new Vector3(signe * 0.33f, 0.08f, 0.06f), new Vector3(0.08f, 0.23f, 0.23f));
            }
            else
            {
                Transform flama = Forma("Flama" + i, PrimitiveType.Sphere, motors[i], llum, new Vector3(0, 0, -0.12f), new Vector3(0.14f, 0.14f, 0.38f)).transform;
                flama.gameObject.AddComponent<PropulsioVisual>().flama = flama;
                Mesh ala = Malla("Ala" + (i == 0 ? "E" : "D"), () => Ala(signe));
                Forma("Ala" + i, ala, root.transform, tipus == 1 ? corall : blau, new Vector3(0, -0.05f, tipus == 1 ? 0.02f : -0.18f), Vector3.one);
                Forma("LlumNavegacio" + i, PrimitiveType.Cube, root.transform, llum, new Vector3(signe * 0.94f, -0.01f, -0.39f - (tipus == 2 ? 0.18f : 0)), new Vector3(0.055f, 0.045f, 0.16f));
            }
            float canoX = signe * 0.34f;
            Transform cano = Forma("Cano" + i, PrimitiveType.Cylinder, root.transform, blau, new Vector3(canoX, -0.08f, 0.67f), new Vector3(0.09f, 0.24f, 0.09f)).transform;
            cano.localRotation = Quaternion.Euler(90, 0, 0);
            Transform sortida = Node(i == 0 ? "SortidaEsquerra" : "SortidaDreta", root.transform, new Vector3(canoX, -0.08f, 0.94f));
            Forma("BocaCano" + i, aro, sortida, llum, Vector3.zero, Vector3.one * 0.08f);
            if (i == 0) vehicle.canoEsquerre = sortida; else vehicle.canoDret = sortida;
        }
        vehicle.motors = motors;
        if (tipus != 0)
        {
            Transform cua = Forma("Timó", PrimitiveType.Cube, root.transform, corall, new Vector3(0, 0.34f, -0.53f), new Vector3(0.08f, 0.35f, 0.38f)).transform;
            cua.localRotation = Quaternion.Euler(-20, 0, 0);
            Forma("Estabilitzador", PrimitiveType.Cube, root.transform, casc, new Vector3(0, 0.24f, -0.64f), new Vector3(0.67f, 0.055f, 0.2f));
        }
        if (tipus == 2) DetallsNau(root);
        return root;
    }
}
