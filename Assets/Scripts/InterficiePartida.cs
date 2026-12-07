using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class InterficiePartida : MonoBehaviour
{
    private CanvasGroup fos;
    private GameObject finestra;
    private TextMeshProUGUI vides, titol, descripcio, textAccio;
    private Button botoAccio;
    private FasePartida fase;
    private GameObject hud;
    private RectTransform barraEscut, mira;
    private Image colorMira;
    private TextMeshProUGUI recursos, ajuda;
    private TextMeshProUGUI avis;
    private float avisFins;
    private GameObject hudBoss;
    private RectTransform barraBoss;
    private TextMeshProUGUI nomBoss;
    public float AlfaFos
    {
        get => fos.alpha;
        set { fos.alpha = Mathf.Clamp01(value); fos.blocksRaycasts = fos.alpha > 0.001f; }
    }
    private void Awake()
    {
        GameObject pantalla = new GameObject("InterficieSessio", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        pantalla.transform.SetParent(transform, false);
        Canvas canvas = pantalla.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = pantalla.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        vides = Text(pantalla.transform, "Vides", 25, TextAlignmentOptions.TopRight);
        Rect(vides.gameObject).anchorMin = new Vector2(0.5f, 1f);
        Rect(vides.gameObject).anchorMax = Vector2.one;
        Rect(vides.gameObject).offsetMin = new Vector2(24, -65);
        Rect(vides.gameObject).offsetMax = new Vector2(-30, -22);
        vides.gameObject.SetActive(false);
        hud = new GameObject("HUDCombat", typeof(RectTransform));
        hud.transform.SetParent(pantalla.transform, false);
        Omplir(Rect(hud));
        recursos = Text(hud.transform, "Recursos", 23, TextAlignmentOptions.TopLeft);
        Rect(recursos.gameObject).anchorMin = Rect(recursos.gameObject).anchorMax = new Vector2(0, 1);
        Rect(recursos.gameObject).pivot = new Vector2(0, 1);
        Rect(recursos.gameObject).anchoredPosition = new Vector2(28, -22);
        Rect(recursos.gameObject).sizeDelta = new Vector2(600, 85);
        RectTransform fonsBarra = Imatge(hud.transform, "EscutFons", new Color(0.02f, 0.1f, 0.16f), new Vector2(240, 8));
        fonsBarra.anchorMin = fonsBarra.anchorMax = new Vector2(0, 1);
        fonsBarra.pivot = new Vector2(0, 1); fonsBarra.anchoredPosition = new Vector2(28, -100);
        barraEscut = Imatge(fonsBarra, "EscutActual", new Color(0.2f, 0.9f, 1f), Vector2.zero);
        Omplir(barraEscut);
        hudBoss = new GameObject("HUDBoss", typeof(RectTransform)); hudBoss.transform.SetParent(hud.transform, false);
        Omplir(Rect(hudBoss));
        nomBoss = Text(hudBoss.transform, "NomBoss", 21, TextAlignmentOptions.Center);
        Rect(nomBoss.gameObject).anchorMin = Rect(nomBoss.gameObject).anchorMax = new Vector2(0.5f, 1);
        Rect(nomBoss.gameObject).anchoredPosition = new Vector2(0, -126); Rect(nomBoss.gameObject).sizeDelta = new Vector2(780, 32);
        RectTransform fonsBoss = Imatge(hudBoss.transform, "VidaBossFons", new Color(0.04f, 0.02f, 0.1f), new Vector2(440, 9));
        fonsBoss.anchorMin = fonsBoss.anchorMax = new Vector2(0.5f, 1); fonsBoss.anchoredPosition = new Vector2(0, -149);
        barraBoss = Imatge(fonsBoss, "VidaBossActual", new Color(1f, 0.35f, 0.45f), Vector2.zero); Omplir(barraBoss);
        hudBoss.SetActive(false);
        ajuda = Text(hud.transform, "Controls", 17, TextAlignmentOptions.BottomLeft);
        avis = Text(hud.transform, "Avis", 22, TextAlignmentOptions.Center);
        Rect(avis.gameObject).anchorMin = Rect(avis.gameObject).anchorMax = new Vector2(0.5f, 0);
        Rect(avis.gameObject).anchoredPosition = new Vector2(0, 140);
        Rect(avis.gameObject).sizeDelta = new Vector2(950, 60);
        Rect(ajuda.gameObject).anchorMin = Vector2.zero; Rect(ajuda.gameObject).anchorMax = new Vector2(1, 0);
        Rect(ajuda.gameObject).pivot = new Vector2(0.5f, 0);
        Rect(ajuda.gameObject).offsetMin = new Vector2(28, 20); Rect(ajuda.gameObject).offsetMax = new Vector2(-28, 88);
        mira = new GameObject("Reticula", typeof(RectTransform)).GetComponent<RectTransform>();
        mira.SetParent(hud.transform, false); mira.sizeDelta = new Vector2(30, 30);
        for (int i = 0; i < 4; ++i)
        {
            RectTransform linia = Imatge(mira, "Braç" + i, Color.cyan, new Vector2(8, 2));
            linia.anchoredPosition = Quaternion.Euler(0, 0, i * 90) * new Vector3(12, 0, 0);
            linia.localRotation = Quaternion.Euler(0, 0, i * 90);
        }
        colorMira = Imatge(mira, "Centre", Color.cyan, new Vector2(3, 3)).GetComponent<Image>();
        hud.SetActive(false);
        finestra = new GameObject("Finestra", typeof(RectTransform), typeof(Image));
        finestra.transform.SetParent(pantalla.transform, false);
        Omplir(Rect(finestra));
        finestra.GetComponent<Image>().color = new Color(0.015f, 0.035f, 0.07f, 0.92f);
        titol = Text(finestra.transform, "Titol", 43, TextAlignmentOptions.Center);
        Posicionar(Rect(titol.gameObject), new Vector2(0, 108), new Vector2(1000, 70));
        descripcio = Text(finestra.transform, "Descripcio", 23, TextAlignmentOptions.Center);
        Posicionar(Rect(descripcio.gameObject), new Vector2(0, 30), new Vector2(950, 75));
        botoAccio = Boto(finestra.transform, "Accio", new Vector2(-140, -90), out textAccio);
        botoAccio.onClick.AddListener(AccioPrincipal);
        Button menu = Boto(finestra.transform, "Menu", new Vector2(140, -90), out var textMenu);
        textMenu.text = "MENÚ PRINCIPAL";
        menu.onClick.AddListener(() => SessioPartida.Instancia.TornarAlMenu());
        GameObject coberta = new GameObject("Fos", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        coberta.transform.SetParent(pantalla.transform, false);
        Omplir(Rect(coberta));
        coberta.GetComponent<Image>().color = Color.black;
        fos = coberta.GetComponent<CanvasGroup>();
        AlfaFos = 1f;
        finestra.SetActive(false);
    }
    public void Actualitzar(EstatPartida estat, bool carregant)
    {
        fase = estat.Fase;
        vides.text = $"VIDES  {estat.Vides}";
        vides.gameObject.SetActive(fase != FasePartida.Menu && !carregant);
        hud.SetActive(fase != FasePartida.Menu && !carregant);
        bool mostrar = !carregant && (fase == FasePartida.Pausa || fase == FasePartida.Derrota || fase == FasePartida.FiTram || fase == FasePartida.Victoria);
        finestra.SetActive(mostrar);
        if (!mostrar) return;
        switch (fase)
        {
            case FasePartida.Victoria:
                titol.text = "AMIC RESCATAT!";
                descripcio.text = "Has derrotat l'OVNI i el teu amic torna amb tu.\nMissió completada!";
                textAccio.text = "NOVA PARTIDA";
                break;
            case FasePartida.Derrota:
                titol.text = "NAU DESTRUÏDA";
                descripcio.text = "No queden vides. Torna-ho a intentar!";
                textAccio.text = "NOVA PARTIDA";
                break;
            case FasePartida.FiTram:
                titol.text = "FINAL DEL TRAM";
                descripcio.text = "Has arribat al final del recorregut.";
                textAccio.text = "REPETIR";
                break;
            default:
                titol.text = "PAUSA";
                descripcio.text = "WASD: moviment · Ratolí: apuntar · Q/E: roll\nAccessos: 0 inici · 1 cel · 2 espai · 3 boss";
                textAccio.text = "CONTINUAR";
                break;
        }
        UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(botoAccio.gameObject);
    }
    private void Update()
    {
        avis.gameObject.SetActive(Time.time < avisFins);
        SessioPartida sessio = SessioPartida.Instancia;
        BossFinal boss = sessio.BossActual;
        hudBoss.SetActive(boss != null && !boss.Salut.Destruit);
        if (boss != null)
        {
            barraBoss.anchorMax = new Vector2(boss.Salut.Vida / (float)boss.Salut.vidaMaxima, 1);
            nomBoss.text = "OVNI" + (boss.Enrabiat ? " · FASE 2" : "") + "  " + boss.Salut.Vida + " / " + boss.Salut.vidaMaxima
                + (boss.Salut.AdmetDany ? "  ·  NUCLI VULNERABLE" : "  ·  ESCUT ACTIU");
        }
        Jugador jugador = sessio.JugadorActual;
        if (jugador == null || !hud.activeSelf) { mira.gameObject.SetActive(false); return; }
        CombatJugador combat = jugador.Combat;
        string tram = sessio.TramActual != null ? sessio.TramActual.nom : "PRÀCTICA";
        recursos.text = $"ESCUT  {jugador.escut} / {jugador.EscutMaxim}\nBOMBES  {sessio.Estat.Bombes} / {sessio.Estat.MaximBombes}    LÀSER  {(sessio.Estat.LaserDoble ? "DOBLE" : "BÀSIC")}\n{tram}  ·  CP {(int)sessio.Estat.Checkpoint}";
        barraEscut.anchorMax = new Vector2(jugador.escut / (float)jugador.EscutMaxim, 1);
        bool practica = jugador.gameObject.scene.name == "PracticaCombat";
        ajuda.text = "WASD: moure · Ratolí: apuntar · Clic: làser · Clic dret: bomba · Q/E: roll · Esc: pausa";
        if (practica) ajuda.text += "\nPRÀCTICA  |  T: làser doble · R: reposar bombes · H: dany 25 · Maj+H: letal. Les dianes es renoven.";
        if (combat != null) ajuda.text += (combat.RollDisponible >= 1 ? "\nROLL PREPARAT" : $"\nROLL  {Mathf.RoundToInt(combat.RollDisponible * 100)} %")
            + "  ·  0: inici / 1: cel / 2: espai / 3: boss";
        mira.gameObject.SetActive(combat != null && combat.MiraVisible);
        if (combat == null) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(Rect(hud), combat.MiraPantalla, null, out Vector2 pos);
        mira.anchoredPosition = pos;
        mira.localRotation = Quaternion.Euler(0, 0, combat.ImpacteRecent ? 45 : 0);
        colorMira.color = combat.ImpacteRecent ? Color.white : combat.BlancApuntat ? new Color(1f, 0.6f, 0.15f) : Color.cyan;
    }
    public void MostrarAvis(string text, Color color, float durada)
    {
        avis.text = text; avis.color = color; avisFins = Time.time + Mathf.Max(0.1f, durada);
    }
    private static RectTransform Imatge(Transform pare, string nom, Color color, Vector2 mida)
    {
        GameObject obj = new GameObject(nom, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(pare, false);
        obj.GetComponent<Image>().color = color; obj.GetComponent<Image>().raycastTarget = false;
        Rect(obj).sizeDelta = mida;
        return Rect(obj);
    }
    private void AccioPrincipal()
    {
        if (fase == FasePartida.Pausa) SessioPartida.Instancia.Continuar();
        else SessioPartida.Instancia.IniciarNovaPartida();
    }
    private static TextMeshProUGUI Text(Transform parent, string nom, int mida, TextAlignmentOptions alineacio)
    {
        GameObject obj = new GameObject(nom, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        TextMeshProUGUI text = obj.GetComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset != null ? TMP_Settings.defaultFontAsset
            : Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        text.fontSize = mida;
        text.alignment = alineacio;
        text.color = new Color(0.91f, 0.97f, 1f);
        text.raycastTarget = false;
        return text;
    }
    private static Button Boto(Transform parent, string nom, Vector2 pos, out TextMeshProUGUI text)
    {
        GameObject obj = new GameObject(nom, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        Posicionar(Rect(obj), pos, new Vector2(250, 58));
        Image image = obj.GetComponent<Image>();
        image.color = new Color(0.08f, 0.28f, 0.36f);
        Button button = obj.GetComponent<Button>();
        obj.AddComponent<BotoResposta>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(0.6f, 1f, 1f);
        colors.selectedColor = colors.highlightedColor;
        button.colors = colors;
        text = Text(obj.transform, "Text", 20, TextAlignmentOptions.Center);
        Omplir(Rect(text.gameObject));
        return button;
    }
    private static RectTransform Rect(GameObject obj) => obj.GetComponent<RectTransform>();
    private static void Omplir(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
    private static void Posicionar(RectTransform rect, Vector2 pos, Vector2 mida)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos; rect.sizeDelta = mida;
    }
}
