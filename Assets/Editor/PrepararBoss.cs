using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Splines;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class PrepararBoss
{
    private const string Carpeta = "Assets/Boss";
    [MenuItem("Rescue/Preparar/Integrar boss pantalles i final")]
    public static void Executar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Atura Play Mode.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!AssetDatabase.IsValidFolder(Carpeta)) AssetDatabase.CreateFolder("Assets", "Boss");
        CrearOVNI();
        var arena = EditorSceneManager.OpenScene("Assets/Scenes/PlanetaBoss.unity", OpenSceneMode.Single);
        IntegrarArena(); EditorSceneManager.SaveScene(arena);
        PrepararMenu();
        PlayerSettings.productName = "Rescue";
        AssetDatabase.SaveAssets();
        if (AssetDatabase.LoadAssetAtPath<PlaHistoria>("Assets/Resources/HistoriaRescue.prefab") != null) PrepararHistoria.Executar();
        Debug.Log("Rescue: OVNI, patrons, rescat, menú, ajuda i crèdits integrats.");
    }
    public static void IntegrarArena()
    {
        TramNivell tram = Object.FindAnyObjectByType<TramNivell>();
        tram.nom = "PLANETA · OVNI"; tram.missatgeEntrada = "DERROTA L'OVNI I RESCATA EL TEU AMIC";
        foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>())
            if (text.text.Contains("COMBAT FINAL PENDENT")) Object.DestroyImmediate(text.gameObject);
        CreaRiu riu = Object.FindAnyObjectByType<CreaRiu>();
        riu.riu = new[] { new Vector3(0, 1, -1) }; riu.segmentsInicials = 1; riu.segmentsFinalsDecoratius = 0;
        SplineAnimate rail = Object.FindAnyObjectByType<SplineAnimate>(); rail.enabled = false;
        BossFinal antic = Object.FindAnyObjectByType<BossFinal>();
        if (antic != null) Object.DestroyImmediate(antic.gameObject);
        GameObject boss = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Carpeta + "/OVNI.prefab"), rail.transform);
        boss.name = "OVNI"; boss.transform.localPosition = new Vector3(0, 0, 65);
    }
    private static void CrearOVNI()
    {
        Material metall = Mat("Cuirassa", new Color(0.13f, 0.18f, 0.27f), true);
        Material vora = Mat("Vora", new Color(0.55f, 0.22f, 0.8f));
        Material nucli = Mat("Nucli", Color.cyan);
        Material avis = Mat("Avis", new Color(1f, 0.65f, 0.15f));
        Material feix = Mat("Feix", new Color(1f, 0.15f, 0.1f, 0.22f), false, true);
        Material blau = Mat("Amic", new Color(0.1f, 0.65f, 1f));
        Material pell = Mat("Pell", new Color(1f, 0.72f, 0.4f));
        Material vidre = Mat("Capsula", new Color(0.2f, 0.9f, 1f, 0.2f), false, true);
        GameObject obj = new GameObject("OVNI");
        SalutCombat salut = obj.AddComponent<SalutCombat>(); salut.vidaMaxima = 4000; salut.retirarEnMorir = false;
        BossFinal boss = obj.AddComponent<BossFinal>();
        Transform visual = Nou("VisualOVNI", obj.transform); boss.visual = visual;
        Transform armadura = Nou("Cuirassa", visual); armadura.gameObject.AddComponent<EscutBoss>();
        Forma("Plat", PrimitiveType.Sphere, armadura, metall, new Vector3(0, 0.9f, 0), new Vector3(12, 1.6f, 6));
        Forma("Corona", PrimitiveType.Cylinder, armadura, vora, new Vector3(0, 0.8f, 0), new Vector3(12.2f, 0.15f, 6.2f));
        Forma("Cupula", PrimitiveType.Sphere, armadura, metall, new Vector3(0, 1.9f, 0), new Vector3(5, 2.7f, 4));
        BoxCollider col = armadura.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 1.2f, 0); col.size = new Vector3(12, 2.5f, 5.5f); col.isTrigger = true;
        GameObject cor = Forma("Nucli", PrimitiveType.Sphere, obj.transform, nucli, new Vector3(0, 0, -3.1f), Vector3.one * 2.4f);
        boss.nucli = cor.transform;
        cor.AddComponent<SphereCollider>().radius = 0.5f; cor.GetComponent<Collider>().isTrigger = true;
        for (int i = -1; i <= 1; i += 2)
        {
            Transform hit = Nou("HitboxNucli" + i, obj.transform); hit.localPosition = new Vector3(i * 0.5f, 0, -3.1f);
            hit.gameObject.AddComponent<BoxCollider>().size = new Vector3(0.6f, 1.4f, 0.6f); hit.GetComponent<Collider>().isTrigger = true;
            Forma("Emissor" + i, PrimitiveType.Cylinder, armadura, avis, new Vector3(i * 4, 0, -2.2f), new Vector3(0.65f, 0.5f, 0.65f));
            Transform sortida = Nou("Sortida" + i, obj.transform); sortida.localPosition = new Vector3(i * 4, 0, -3.2f);
            if (i < 0) boss.emissorEsquerre = sortida; else boss.emissorDret = sortida;
        }
        Transform feixos = Nou("Feixos", obj.transform); feixos.gameObject.AddComponent<EscutBoss>();
        for (int i = 0; i < 2; ++i)
        {
            GameObject beam = Forma("Feix" + i, PrimitiveType.Cube, feixos, feix, Vector3.zero, Vector3.one);
            BoxCollider hit = beam.AddComponent<BoxCollider>();
            if (i == 0) boss.feixEsquerre = hit; else boss.feixDret = hit;
            beam.SetActive(false);
        }
        LineRenderer linia = obj.AddComponent<LineRenderer>(); linia.sharedMaterial = avis; linia.positionCount = 2;
        linia.startWidth = linia.endWidth = 0.06f; linia.useWorldSpace = true; linia.enabled = false; boss.avis = linia;
        GameObject capsula = Forma("CapsulaAmic", PrimitiveType.Sphere, visual, vidre, new Vector3(0, 2.8f, -1.6f), new Vector3(1.7f, 2.4f, 1.7f)); boss.capsula = capsula.transform;
        Transform amic = Nou("Amic", obj.transform); amic.localPosition = new Vector3(0, 2.5f, -1.7f); boss.amic = amic;
        Forma("Cos", PrimitiveType.Capsule, amic, blau, Vector3.zero, new Vector3(0.55f, 0.5f, 0.4f));
        Forma("Cap", PrimitiveType.Sphere, amic, pell, new Vector3(0, 0.55f, 0), Vector3.one * 0.4f);
        Forma("Brac", PrimitiveType.Cube, amic, blau, new Vector3(-0.4f, 0.25f, 0), new Vector3(0.15f, 0.55f, 0.2f)).transform.localRotation = Quaternion.Euler(0, 0, -30);
        Etiqueta(amic, "EL TEU AMIC", new Vector3(0, 1, 0), 2f, new Vector2(5, 0.6f));
        PrefabUtility.SaveAsPrefabAsset(obj, Carpeta + "/OVNI.prefab"); Object.DestroyImmediate(obj);
    }
    private static void PrepararMenu()
    {
        var escena = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        Canvas canvas = Object.FindAnyObjectByType<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720); scaler.matchWidthOrHeight = 0.5f;
        Button jugar = Object.FindObjectsByType<Button>(FindObjectsInactive.Include).First(b => b.name != "PracticaCombat" && b.GetComponentInChildren<TMP_Text>().text == "COMENÇAR");
        Button practica = Object.FindObjectsByType<Button>(FindObjectsInactive.Include).First(b => b.name == "PracticaCombat");
        Transform root = canvas.transform.Find("MenuRescue");
        // S'extreuen els dos botons originals abans de reconstruir només els panells propis.
        jugar.transform.SetParent(canvas.transform, false); practica.transform.SetParent(canvas.transform, false);
        if (root != null) Object.DestroyImmediate(root.gameObject);
        foreach (TMP_Text antic in canvas.GetComponentsInChildren<TMP_Text>(true))
            if (antic.text.Trim() == "RESCUE") antic.gameObject.SetActive(false);
        Transform accessos = canvas.transform.Find("AccessosNivell"); if (accessos != null) accessos.gameObject.SetActive(false);
        root = RectNou("MenuRescue", canvas.transform); Omplir((RectTransform)root);
        MenuPrincipal menu = root.gameObject.AddComponent<MenuPrincipal>();
        menu.inici = Panell("Inici", root); menu.ajuda = Panell("Ajuda", root); menu.credits = Panell("Credits", root);
        TextUI(menu.inici.transform, "Titol", "RESCUE", 64, new Vector2(0, 225), new Vector2(900, 90));
        TextUI(menu.inici.transform, "Objectiu", "RECUPERA EL TEU AMIC · DERROTA L'OVNI", 20, new Vector2(0, 158), new Vector2(900, 40));
        ColocarBoto(jugar, menu.inici.transform, 65); ColocarBoto(practica, menu.inici.transform, -5);
        menu.botoInici = jugar;
        Button ajuda = BotoUI(menu.inici.transform, "Ajuda", "COM ES JUGA", -75);
        UnityEventTools.AddPersistentListener(ajuda.onClick, menu.MostrarAjuda);
        Button credits = BotoUI(menu.inici.transform, "Credits", "CRÈDITS", -145);
        UnityEventTools.AddPersistentListener(credits.onClick, menu.MostrarCredits);
        Button[] opcions = { jugar, practica, ajuda, credits };
        for (int i = 0; i < opcions.Length; ++i)
        {
            var navegacio = new Navigation { mode = Navigation.Mode.Explicit,
                selectOnUp = opcions[(i + opcions.Length - 1) % opcions.Length],
                selectOnDown = opcions[(i + 1) % opcions.Length] };
            opcions[i].navigation = navegacio;
        }
        TextUI(menu.inici.transform, "Accessos", "0 inici · 1 cel · 2 espai · 3 boss", 18, new Vector2(0, -230), new Vector2(900, 35));
        TextUI(menu.ajuda.transform, "Titol", "COM ES JUGA", 38, new Vector2(0, 245), new Vector2(900, 60));
        TextUI(menu.ajuda.transform, "Text", "Rescata el teu amic del plat volador.\n\nWASD: moure · Ratolí: apuntar · Clic esquerre: làser\nClic dret: bomba · Q/E: roll amb protecció breu · Esc: pausa\n\nTres vides. Escut a zero: perds una vida. Sense vides, derrota.\nReaparèixer restaura escut i dues bombes, i elimina la millora.\nCP1: cel · CP2: espai. Morir al boss torna a CP2.\nEls canvis de vehicle conserven els recursos.\n\nOVNI: dispara al nucli cian; la cuirassa atura els trets.\nEsquiva la ràfega i segueix el passadís durant l'escombrat.\nNomés derrotar l'OVNI i recuperar l'amic dona la victòria.\n\n0–3: accessos d'avaluació amb recursos inicials, també en pausa/mort.", 21,
            new Vector2(0, 0), new Vector2(1060, 410));
        menu.tornarAjuda = BotoUI(menu.ajuda.transform, "Tornar", "TORNAR AL MENÚ", -260);
        UnityEventTools.AddPersistentListener(menu.tornarAjuda.onClick, menu.MostrarInici);
        TextUI(menu.credits.transform, "Titol", "CRÈDITS", 38, new Vector2(0, 245), new Vector2(900, 60));
        TextUI(menu.credits.transform, "Text", "INTEGRANTS\nAdam Ziani Hassun\nDenis Roca Socias\n\nModels i escenari base: recursos del projecte de classe.\nEfectes de so: síntesi del joc.\n\nMÚSICA\n«Mesmerizing Galaxy» — Kevin MacLeod (incompetech.com)\nCC BY 4.0 · creativecommons.org/licenses/by/4.0/\nPista conservada del projecte original com Mesmerizing Galaxy Loop.\n\nTIPOGRAFIA\nLiberation Sans · SIL Open Font License 1.1", 22,
            new Vector2(0, 0), new Vector2(1060, 420));
        menu.tornarCredits = BotoUI(menu.credits.transform, "Tornar", "TORNAR AL MENÚ", -260);
        UnityEventTools.AddPersistentListener(menu.tornarCredits.onClick, menu.MostrarInici);
        menu.ajuda.SetActive(false); menu.credits.SetActive(false);
        EditorSceneManager.SaveScene(escena);
    }
    private static GameObject Panell(string nom, Transform pare)
    {
        RectTransform rect = RectNou(nom, pare); Omplir(rect);
        rect.gameObject.AddComponent<Image>().color = new Color(0.015f, 0.04f, 0.08f, 0.88f);
        return rect.gameObject;
    }
    private static RectTransform RectNou(string nom, Transform pare)
    {
        var obj = new GameObject(nom, typeof(RectTransform)); obj.transform.SetParent(pare, false); return obj.GetComponent<RectTransform>();
    }
    private static void Omplir(RectTransform rect) { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; }
    private static TMP_FontAsset Font() => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
    private static void Posicio(RectTransform rect, Vector2 pos, Vector2 mida)
    { rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f); rect.anchoredPosition = pos; rect.sizeDelta = mida; }
    private static void TextUI(Transform pare, string nom, string text, int mida, Vector2 pos, Vector2 extensio)
    {
        var rect = RectNou(nom, pare); Posicio(rect, pos, extensio);
        var tmp = rect.gameObject.AddComponent<TextMeshProUGUI>(); tmp.font = Font(); tmp.text = text; tmp.fontSize = mida;
        tmp.alignment = TextAlignmentOptions.Center; tmp.color = new Color(0.92f, 0.98f, 1); tmp.raycastTarget = false;
    }
    private static void ColocarBoto(Button boto, Transform pare, float y)
    {
        boto.transform.SetParent(pare, false); Posicio(boto.GetComponent<RectTransform>(), new Vector2(0, y), new Vector2(350, 54));
        boto.GetComponent<Image>().color = Color.white;
        TMP_Text tmp = boto.GetComponentInChildren<TMP_Text>(); tmp.fontSize = 23; tmp.color = Color.white;
        var colors = boto.colors; colors.normalColor = new Color(0.08f, 0.3f, 0.4f); colors.highlightedColor = new Color(0.1f, 0.45f, 0.6f); colors.selectedColor = colors.highlightedColor; colors.pressedColor = new Color(0.04f, 0.18f, 0.25f); boto.colors = colors;
    }
    private static Button BotoUI(Transform pare, string nom, string text, float y)
    {
        var rect = RectNou(nom, pare); rect.gameObject.AddComponent<Image>(); Button boto = rect.gameObject.AddComponent<Button>();
        boto.targetGraphic = rect.GetComponent<Image>();
        TextUI(rect, "Text", text, 23, Vector2.zero, new Vector2(340, 50));
        ColocarBoto(boto, pare, y); return boto;
    }
    private static Transform Nou(string nom, Transform pare)
    { var obj = new GameObject(nom); obj.transform.SetParent(pare, false); return obj.transform; }
    private static GameObject Forma(string nom, PrimitiveType tipus, Transform pare, Material mat, Vector3 pos, Vector3 escala)
    {
        var obj = GameObject.CreatePrimitive(tipus); obj.name = nom; Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.transform.SetParent(pare, false); obj.transform.localPosition = pos; obj.transform.localScale = escala;
        obj.GetComponent<Renderer>().sharedMaterial = mat; obj.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; return obj;
    }
    private static Material Mat(string nom, Color color, bool lit = false, bool transparent = false)
    {
        string path = Carpeta + "/" + nom + ".mat"; Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null) { mat = new Material(Shader.Find(lit ? "Universal Render Pipeline/Lit" : "Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(mat, path); }
        mat.SetColor("_BaseColor", color);
        if (transparent)
        {
            mat.SetFloat("_Surface", 1); mat.SetFloat("_ZWrite", 0); mat.SetFloat("_Cull", 0);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); mat.SetOverrideTag("RenderType", "Transparent"); mat.renderQueue = 3000;
        }
        EditorUtility.SetDirty(mat); return mat;
    }
    private static void Etiqueta(Transform pare, string text, Vector3 pos, float mida, Vector2 size)
    {
        var obj = new GameObject("Etiqueta", typeof(TextMeshPro)); obj.transform.SetParent(pare, false); obj.transform.localPosition = pos;
        var tmp = obj.GetComponent<TextMeshPro>(); tmp.font = Font(); tmp.text = text; tmp.fontSize = mida; tmp.alignment = TextAlignmentOptions.Center; tmp.color = Color.white; tmp.rectTransform.sizeDelta = size;
    }
}
