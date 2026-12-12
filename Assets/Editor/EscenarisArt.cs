using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using static ArtRescueAssets;

public static class EscenarisArt
{
    private static Material Pedra => Material("PedraCalcaria", new Color(0.52f, 0.4f, 0.27f));
    private static Material Sorra => Material("LlitRiu", new Color(0.4f, 0.53f, 0.43f));
    private static Material Herba => Material("Herba", new Color(0.17f, 0.43f, 0.25f));
    private static Material Fulla => Material("Algues", new Color(0.08f, 0.34f, 0.26f), 0.12f);
    private static Material NuvolMat => Material("NuvolPerla", new Color(0.88f, 0.91f, 0.86f));
    private static Material Basalt => Material("BasaltEspai", new Color(0.24f, 0.25f, 0.36f), 0.12f);
    private static Material Metall => Material("MetallRuines", new Color(0.18f, 0.28f, 0.34f), 0.28f, 0.45f);
    private static Material MetallClar => Material("MetallIvori", new Color(0.56f, 0.67f, 0.64f), 0.25f, 0.3f);
    private static Material Energia => Material("EnergiaCian", new Color(0.19f, 0.86f, 0.9f), 0.4f, 0.1f, true);
    private static Material Cristall => Material("CristallLavanda", new Color(0.48f, 0.26f, 0.64f), 0.5f, 0.2f);
    private static Mesh Roca(int seed, bool illa = false) => Malla((illa ? "Illa" : "Roca") + seed, () => ArtRescueAssets.Roca(seed, illa));
    private static Mesh Nuvol => Malla("NuvolCompost", ArtRescueAssets.Nuvol);

    public static GameObject ModulRiu(string original, int variant)
        => Prefab("Escenaris", "Riu" + original, () => {
            var root = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/" + original + ".prefab"));
            foreach (Renderer r in root.GetComponentsInChildren<Renderer>()) r.sharedMaterials = Enumerable.Repeat(Sorra, r.sharedMaterials.Length).ToArray();
            Transform deco = Node("VegetacioRibera", root.transform, Vector3.zero);
            for (int i = 0; i < 3; ++i)
            {
                float signe = i % 2 == 0 ? -1 : 1;
                Vector3 p = new Vector3(signe * (3.4f + i % 2 * 0.3f), 0.5f, 1 + i * 4 + variant * 0.2f);
                Forma("Còdol", Roca(variant), deco, Pedra, p + Vector3.down * 0.4f, new Vector3(0.6f, 0.7f, 0.8f));
                for (int j = 0; j < 3; ++j)
                {
                    Transform fulla = Forma("Alga", PrimitiveType.Capsule, deco, Fulla, p + new Vector3(j * 0.12f, 0.4f + j * 0.15f, 0), new Vector3(0.12f, 0.6f + j * 0.18f, 0.08f)).transform;
                    fulla.localRotation = Quaternion.Euler(12 + j * 9, j * 35, signe * (12 + j * 13));
                }
            }
            CombinarDecoracio(deco, "Ribera" + original); return root;
        });

    public static GameObject Aigua()
        => Prefab("Escenaris", "SuperficieRiu", () => {
            Carpeta(Arrel + "/Materials");
            string path = Arrel + "/Materials/SuperficieAigua.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Rescue/SuperficieAigua")); AssetDatabase.CreateAsset(mat, path);
            }
            return Forma("SuperficieRiu", Malla("SuperficieRiu", Superficie), null, mat, Vector3.zero, Vector3.one);
        });

    public static GameObject ModulVol(string nom, float gir, int variant, bool espai)
        => Prefab("Escenaris", nom, () => {
            var root = new GameObject(nom);
            Transform fi = Node("Fi", root.transform, new Vector3(gir * 0.25f, 0, 32)); fi.localRotation = Quaternion.Euler(0, gir, 0);
            Transform deco = Node("Decoracio", root.transform, Vector3.zero);
            for (int costat = -1; costat <= 1; costat += 2)
            {
                if (!espai)
                {
                    // Tres plans: ribera elevada, illes baixes i bancs de núvols llunyans.
                    Vector3 p = new Vector3(costat * (13 + variant * 2), -15 - variant * 2, 14 + costat * 3);
                    Illa(deco, p, new Vector3(8, 24 + variant * 3, 13), variant + (costat > 0 ? 1 : 0));
                    Forma("NuvolBaix", Nuvol, deco, NuvolMat, new Vector3(costat * 34, -22 - variant * 3, 20), new Vector3(13, 7, 11));
                    Forma("NuvolAlt", Nuvol, deco, NuvolMat, new Vector3(costat * 62, 16 + variant * 8, 22), new Vector3(16, 9, 14));
                    if (variant == 1) Illa(deco, new Vector3(costat * 43, -30, 27), new Vector3(18, 38, 22), 2);
                }
                else
                {
                    for (int j = 0; j < 3; ++j)
                    {
                        Vector3 p = new Vector3(costat * (11 + j * 13 + variant * 2), (j % 2 == 0 ? -1 : 1) * (8 + j * 6), 6 + j * 10);
                        Transform roca = Forma("Asteroide", Roca(variant + j), deco, Basalt, p, new Vector3(4 + j * 3, 6 + j * 4, 5 + j * 3)).transform;
                        roca.localRotation = Quaternion.Euler(j * 23, variant * 19, costat * 22);
                    }
                    Vector3 restes = new Vector3(costat * (15 + variant * 3), 9, 18);
                    Forma("BigaTrencada", PrimitiveType.Cube, deco, Metall, restes, new Vector3(8, 0.7f, 1.2f)).transform.localRotation = Quaternion.Euler(25, 30, costat * 35);
                    Forma("PanellTrencat", PrimitiveType.Cube, deco, MetallClar, restes + Vector3.up * 2, new Vector3(3.6f, 0.35f, 4.5f)).transform.localRotation = Quaternion.Euler(15, variant * 40, 35);
                }
            }
            CombinarDecoracio(deco, nom); VincularVariacio(root, espai); return root;
        });

    public static void VincularVariacio(GameObject root, bool espai)
    {
        if (root.GetComponent<VariacioEscenari>() != null) return;
        var variacio = root.AddComponent<VariacioEscenari>(); variacio.espai = espai;
        Transform deco = root.transform.Find("Decoracio");
        variacio.nuvols = deco.Find("NuvolPerla");
        variacio.masses = deco.Cast<Transform>().Where(t => t != variacio.nuvols).ToArray();
    }

    public static GameObject BaseArena()
        => Prefab("Escenaris", "BaseArena", () => {
            var root = new GameObject("BaseArena"); Node("Fi", root.transform, new Vector3(0, 0, 32)); return root;
        });

    private static void Illa(Transform root, Vector3 pos, Vector3 mida, int seed)
    {
        Forma("IllaFlotant", Roca(seed, true), root, Pedra, pos, mida);
        Forma("PratSuperior", Roca(seed), root, Herba, pos + Vector3.up * (mida.y * 0.3f), new Vector3(mida.x * 0.8f, 0.8f, mida.z * 0.8f));
        for (int i = 0; i < 3; ++i)
        {
            Vector3 p = pos + new Vector3((i - 1) * mida.x * 0.25f, mida.y * 0.3f + 1.8f, i * 1.4f);
            Forma("Arbre", PrimitiveType.Cylinder, root, Pedra, p, new Vector3(0.35f, 1.5f, 0.35f));
            Forma("Capçada", Roca(seed), root, Herba, p + Vector3.up * 1.8f, new Vector3(1.7f, 2.4f, 1.7f));
        }
    }

    public static GameObject Moll()
        => Prefab("Fites", "MollRiu", () => {
            var root = new GameObject("MollRiu");
            Material fusta = Material("FustaMoll", new Color(0.36f, 0.22f, 0.13f));
            // Conserva el model de classe, situat sobre el marge: des de sota es llegeixen pilars i passera.
            var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Terrain/Riu/moll.obj"), root.transform);
            model.transform.localPosition = new Vector3(-5, 5, 1);
            foreach (Renderer r in model.GetComponentsInChildren<Renderer>()) r.sharedMaterial = fusta;
            for (int i = 0; i < 4; ++i)
            {
                Forma("PilarMoll", PrimitiveType.Cylinder, root.transform, fusta, new Vector3(-4.2f, 2.6f, i * 2), new Vector3(0.22f, 2.6f, 0.22f));
                Forma("Reforç", PrimitiveType.Cube, root.transform, Metall, new Vector3(-4.2f, 4.6f, i * 2), new Vector3(0.35f, 0.18f, 0.35f));
            }
            Forma("Balisa", PrimitiveType.Cube, root.transform, Energia, new Vector3(-3.9f, 3.2f, 1), new Vector3(0.2f, 0.5f, 0.2f));
            return root;
        });

    public static GameObject RuinaRiu()
        => Prefab("Fites", "RuinaSubmergida", () => {
            var root = new GameObject("RuinaSubmergida");
            for (int i = -1; i <= 1; i += 2)
            {
                Forma("Pilar", Roca(2), root.transform, Pedra, new Vector3(i * 4, 1.6f, 2), new Vector3(0.65f, 3.7f, 0.75f));
                Forma("Capitell", PrimitiveType.Cube, root.transform, Pedra, new Vector3(i * 4, 3.3f, 2), new Vector3(1.4f, 0.4f, 1.2f));
                Forma("Cristall", Roca(3), root.transform, Energia, new Vector3(i * 3.6f, 0.7f, 3), new Vector3(0.2f, 0.8f, 0.2f));
            }
            Forma("LlindaTrencada", PrimitiveType.Cube, root.transform, Pedra, new Vector3(-2.8f, 3.6f, 2), new Vector3(2.5f, 0.5f, 0.8f)).transform.localRotation = Quaternion.Euler(0, 0, -12);
            CombinarDecoracio(root.transform, "RuinaRiu"); return root;
        });

    public static GameObject PortaCel()
        => Prefab("Fites", "PortaCel", () => {
            var root = new GameObject("PortaCel");
            Illa(root.transform, new Vector3(-15, -12, 4), new Vector3(8, 31, 14), 0);
            Illa(root.transform, new Vector3(15, -14, 4), new Vector3(9, 35, 14), 2);
            for (int i = 0; i < 7; ++i)
            {
                float a = Mathf.PI * (0.12f + i * 0.126f);
                Forma("ArcNatural", Roca(i % 3), root.transform, Pedra, new Vector3(Mathf.Cos(a) * 13, Mathf.Sin(a) * 12 - 2, 7), new Vector3(3.3f, 3, 3.5f));
            }
            CombinarDecoracio(root.transform, "PortaCel"); return root;
        });

    public static GameObject FarCel()
        => Prefab("Fites", "FarCel", () => {
            var root = new GameObject("FarCel");
            Illa(root.transform, new Vector3(0, -10, 0), new Vector3(13, 32, 18), 1);
            Forma("BaseFar", PrimitiveType.Cylinder, root.transform, MetallClar, new Vector3(0, 2.5f, 0), new Vector3(5, 3, 5));
            Forma("Llanterna", PrimitiveType.Cylinder, root.transform, Energia, new Vector3(0, 6, 0), new Vector3(2.7f, 0.6f, 2.7f));
            Forma("Coberta", Roca(0), root.transform, Pedra, new Vector3(0, 7.1f, 0), new Vector3(3, 1.5f, 3));
            CombinarDecoracio(root.transform, "FarCel"); return root;
        });

    public static GameObject Estacio()
        => Prefab("Fites", "EstacioOrbital", () => {
            var root = new GameObject("EstacioOrbital");
            Mesh anell = Malla("AnellEstacio", () => Anell(12, 0.75f, 24));
            Forma("Estructura", anell, root.transform, Metall, Vector3.zero, Vector3.one);
            Forma("BandaEnergia", Malla("BandaEstacio", () => Anell(12.1f, 0.12f, 24)), root.transform, Energia, new Vector3(0, 0, -0.65f), Vector3.one);
            for (int i = 0; i < 6; ++i)
            {
                float a = i * Mathf.PI / 3;
                Vector3 p = new Vector3(Mathf.Cos(a) * 14, Mathf.Sin(a) * 14, 0);
                Transform brac = Forma("BraçEstacio", PrimitiveType.Cube, root.transform, MetallClar, p, new Vector3(4, 1.2f, 2)).transform;
                brac.localRotation = Quaternion.Euler(0, 0, i * 60);
                Forma("ModulEstacio", PrimitiveType.Cube, root.transform, Metall, p * 1.24f, new Vector3(3, 3, 6));
            }
            CombinarDecoracio(root.transform, "EstacioOrbital"); return root;
        });

    public static GameObject Cristalls()
        => Prefab("Fites", "JardiCristalls", () => {
            var root = new GameObject("JardiCristalls");
            for (int i = 0; i < 8; ++i)
            {
                Vector3 p = new Vector3((i % 3 - 1) * 3, i % 2 * 0.7f, i * 2);
                Forma("Basalt", Roca(i % 3), root.transform, Basalt, p + Vector3.down * 3, new Vector3(5, 6, 6));
                Forma("Cristall", Roca(i % 3, true), root.transform, Cristall, p, new Vector3(1.2f, 7 + i % 3 * 2, 1.6f));
            }
            CombinarDecoracio(root.transform, "JardiCristalls"); return root;
        });

    public static GameObject Arena()
        => Prefab("Fites", "ArenaPlaneta", () => {
            var root = new GameObject("ArenaPlaneta");
            Forma("Massis", Roca(1), root.transform, Basalt, new Vector3(0, -33, 75), new Vector3(180, 54, 180));
            Forma("Terrassa", PrimitiveType.Cylinder, root.transform, Metall, new Vector3(0, -6.5f, 34), new Vector3(65, 1, 100));
            Mesh cercle = Malla("CercleArena", () => Anell(17, 0.16f, 48));
            Forma("CercleEnergia", cercle, root.transform, Energia, new Vector3(0, -5.44f, 34), new Vector3(1, 1.65f, 1)).transform.localRotation = Quaternion.Euler(90, 0, 0);
            for (int costat = -1; costat <= 1; costat += 2)
                for (int i = 0; i < 5; ++i)
                {
                    float x = costat * (17 + i % 2 * 8), z = 14 + i * 22;
                    Forma("Espira", Roca(i % 3, true), root.transform, Cristall, new Vector3(x, -1.5f, z), new Vector3(2, 11 + i * 2, 2.5f));
                    Forma("PilarAntic", PrimitiveType.Cube, root.transform, MetallClar, new Vector3(costat * 30, -0.4f, z + 4), new Vector3(2.5f, 10 + i, 3));
                }
            CombinarDecoracio(root.transform, "ArenaPlaneta"); return root;
        });

    public static GameObject Fons(bool cel)
        => Prefab("Fons", cel ? "HoritzonsCel" : "OrbitaPlaneta", () => {
            var root = new GameObject("Fons");
            if (cel)
            {
                for (int i = 0; i < 9; ++i)
                {
                    Vector3 p = new Vector3((i - 4) * 85, -70 + i % 3 * 12, 430 + i % 2 * 70);
                    Forma("BancNuvols", Nuvol, root.transform, NuvolMat, p, new Vector3(40, 12, 30));
                    Forma("MuntanyaDistant", Roca(i % 3, true), root.transform, Material("HoritzóBlau", new Color(0.27f, 0.44f, 0.52f)),
                        p + new Vector3(20, -40, 60), new Vector3(65, 90 + i % 3 * 20, 70));
                }
            }
            else
            {
                Material planeta = Material("PlanetaVioleta", new Color(0.32f, 0.2f, 0.46f), 0.12f);
                Forma("Planeta", PrimitiveType.Sphere, root.transform, planeta, new Vector3(155, 60, 560), Vector3.one * 245);
                Forma("Lluna", Roca(3), root.transform, Material("Lluna", new Color(0.55f, 0.56f, 0.67f)), new Vector3(-185, 110, 640), Vector3.one * 70);
                Transform anell = Forma("AnellsPlaneta", Malla("AnellsPlaneta", () => Anell(1, 0.045f, 64)), root.transform, MetallClar, new Vector3(155, 60, 560), new Vector3(190, 75, 4)).transform;
                anell.localRotation = Quaternion.Euler(22, 30, -22);
                Material estel = Material("EstelSuau", new Color(0.66f, 0.81f, 0.89f), 0, 0, true);
                for (int i = 0; i < 135; ++i)
                {
                    Vector3 p = new Vector3(Mathf.Sin(i * 2.4f) * 650, Mathf.Cos(i * 1.71f) * 380, 850);
                    Forma("Estel", PrimitiveType.Quad, root.transform, estel, p, Vector3.one * (0.4f + i % 5 * 0.22f));
                }
            }
            CombinarDecoracio(root.transform, cel ? "HoritzonsCel" : "OrbitaPlaneta"); return root;
        });
}
