using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Mateixa escala, paleta i components per a menú, HUD i pantalles de sessió.
public static class EstilInterficie
{
    public static readonly Color Fons = new Color(.025f, .065f, .10f, .94f);
    public static readonly Color Tinta = new Color(.90f, .95f, .94f);
    public static readonly Color Suau = new Color(.53f, .69f, .73f);
    public static readonly Color Cian = new Color(.19f, .88f, .89f);
    public static readonly Color Coral = new Color(1f, .43f, .31f);
    public static RectTransform Nou(Transform pare, string nom, Vector2 pos, Vector2 mida, Vector2 ancora)
    {
        var r = new GameObject(nom, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(pare, false); Situar(r, pos, mida, ancora); return r;
    }
    public static void Situar(RectTransform r, Vector2 pos, Vector2 mida, Vector2 ancora)
    { r.anchorMin = r.anchorMax = ancora; r.pivot = ancora; r.anchoredPosition3D = new Vector3(pos.x,pos.y,0); r.sizeDelta = mida; }
    public static void Omplir(RectTransform r)
    { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
    public static Image Panell(Transform pare, string nom, Vector2 pos, Vector2 mida, Vector2 ancora, Color color)
    {
        var r = Nou(pare, nom, pos, mida, ancora); var i = r.gameObject.AddComponent<Image>();
        i.color = color; i.raycastTarget = false; return i;
    }
    public static TextMeshProUGUI Text(Transform pare, string nom, string contingut, int mida, Vector2 pos, Vector2 caixa, Vector2 ancora, TextAlignmentOptions alineacio = TextAlignmentOptions.Left)
    {
        var t = Nou(pare, nom, pos, caixa, ancora).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = TMP_Settings.defaultFontAsset != null ? TMP_Settings.defaultFontAsset : Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        t.text = contingut; t.fontSize = mida; t.color = Tinta; t.alignment = alineacio;
        t.raycastTarget = false; t.textWrappingMode = TextWrappingModes.Normal; return t;
    }
    public static void PintarBoto(Button b)
    {
        b.targetGraphic.color = Color.white;
        var c = b.colors; c.normalColor = new Color(.08f,.23f,.29f); c.highlightedColor = new Color(.14f,.42f,.47f);
        c.selectedColor = c.highlightedColor; c.pressedColor = new Color(.12f,.58f,.59f); c.fadeDuration = .12f; b.colors = c;
        if (b.GetComponent<BotoResposta>() == null) b.gameObject.AddComponent<BotoResposta>();
        foreach (var t in b.GetComponentsInChildren<TMP_Text>(true)) { t.color = Tinta; t.fontSize = 21; }
    }
    public static Button Boto(Transform pare, string nom, string text, Vector2 pos, Vector2 mida)
    {
        var i = Panell(pare, nom, pos, mida, Vector2.one * .5f, Color.white); i.raycastTarget = true;
        var b = i.gameObject.AddComponent<Button>(); b.targetGraphic = i;
        var t = Text(i.transform, "Text", text, 21, Vector2.zero, Vector2.zero, Vector2.one * .5f, TextAlignmentOptions.Center);
        Omplir(t.rectTransform); PintarBoto(b); return b;
    }
}
