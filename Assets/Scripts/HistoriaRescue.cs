using System.Collections;
using UnityEngine.Rendering;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum MomentHistoria { Muelle, Drac, Abduccio, Reencontre }

// Una sola representació temporal: cancel·lar una càrrega també retorna la càmera.
public sealed class HistoriaRescue : MonoBehaviour
{
    public bool Activa => Pla != null;
    public PlaHistoria Pla { get; private set; }
    public MomentHistoria Moment { get; private set; }
    public float Temps { get; private set; }
    public int SequenciesAcabades { get; private set; }
    public int SequenciesOmeses { get; private set; }
    private Camera cameraJoc;
    private GameObject pantalla;
    private bool ometre;
    private bool boiraAnterior, restablirBoira, cameraActiva;
    private AmbientMode ambientMode;
    private Color celAnterior, equadorAnterior, terraAnterior;
    private Light solAnterior;
    private Light[] llumsJoc;
    private int[] mascares;
    private int versio;
    public IEnumerator Reproduir(MomentHistoria moment)
    {
        Cancelar();
        PlaHistoria prefab = Resources.Load<PlaHistoria>("HistoriaRescue");
        if (prefab == null) { Debug.LogError("Falta el prefab narratiu HistoriaRescue."); yield break; }
        int actual = versio;
        Moment = moment; Temps = 0; ometre = false;
        try
        {
            boiraAnterior = RenderSettings.fog; ambientMode = RenderSettings.ambientMode;
            celAnterior = RenderSettings.ambientSkyColor; equadorAnterior = RenderSettings.ambientEquatorColor; terraAnterior = RenderSettings.ambientGroundColor;
            solAnterior = RenderSettings.sun; restablirBoira = true;
            RenderSettings.fog = false; RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.62f, 0.67f, 0.72f);
            llumsJoc = FindObjectsByType<Light>(); mascares = new int[llumsJoc.Length];
            for (int i = 0; i < llumsJoc.Length; ++i) { mascares[i] = llumsJoc[i].cullingMask; llumsJoc[i].cullingMask &= ~(1 << 31); }
            cameraJoc = SessioPartida.Instancia.JugadorActual.Combat.cameraApuntat;
            cameraActiva = cameraJoc.enabled; cameraJoc.enabled = false;
            Pla = Instantiate(prefab, transform); Pla.transform.position = new Vector3(8000, 8000, 0);
            RenderSettings.sun = Pla.llumPrincipal; Pla.Preparar(moment); CrearSubtitols();
            float durada = Pla.Dades.durada;
            // Presenta el primer fotograma antes de contar tiempo de animación.
            yield return null;
            while (actual == versio && Pla != null && !ometre && Temps < durada)
            {
                Keyboard k = Keyboard.current;
                if (k != null && (k.spaceKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame)) ometre = true;
                // Una carga lenta o recuperar el foco no debe saltarse una acción completa.
                Temps += Mathf.Min(Time.unscaledDeltaTime, 0.1f); Pla.Animar(Temps / durada); yield return null;
            }
            if (actual == versio)
            {
                if (ometre) ++SequenciesOmeses;
                ++SequenciesAcabades;
            }
        }
        finally { if (actual == versio) Cancelar(); }
    }
    private void CrearSubtitols()
    {
        pantalla = new GameObject("HistoriaUI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        pantalla.transform.SetParent(transform, false); pantalla.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        pantalla.GetComponent<Canvas>().sortingOrder = 200;
        var scaler = pantalla.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720); scaler.matchWidthOrHeight = 0.5f;
        Text("Titol", Pla.Dades.titol, 27, 1, -22, 48);
        Text("Relat", Pla.Dades.relat, 22, 0, 65, 45);
        Text("Ometre", "ESPAI / ESC · OMETRE     |     0–3 · ACCESSOS", 17, 0, 24, 30);
    }
    private void Text(string nom, string text, int mida, float ancoratge, float y, float alt)
    {
        var obj = new GameObject(nom, typeof(RectTransform), typeof(Image)); obj.transform.SetParent(pantalla.transform, false);
        var rect = obj.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0, ancoratge); rect.anchorMax = new Vector2(1, ancoratge);
        rect.pivot = new Vector2(0.5f, ancoratge); rect.anchoredPosition = new Vector2(0, y); rect.sizeDelta = new Vector2(0, alt);
        obj.GetComponent<Image>().color = new Color(0.01f, 0.03f, 0.07f, 0.87f); obj.GetComponent<Image>().raycastTarget = false;
        var fill = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI)); fill.transform.SetParent(obj.transform, false);
        var r = fill.GetComponent<RectTransform>(); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = new Vector2(24, 0); r.offsetMax = new Vector2(-24, 0);
        var tmp = fill.GetComponent<TextMeshProUGUI>(); tmp.font = TMP_Settings.defaultFontAsset; tmp.fontSize = mida;
        tmp.text = text; tmp.alignment = TextAlignmentOptions.Center; tmp.color = Color.white; tmp.raycastTarget = false;
    }
    public void Ometre() => ometre = true;
    public void Cancelar()
    {
        ++versio;
        if (restablirBoira)
        {
            RenderSettings.fog = boiraAnterior; RenderSettings.ambientMode = ambientMode;
            RenderSettings.ambientSkyColor = celAnterior; RenderSettings.ambientEquatorColor = equadorAnterior; RenderSettings.ambientGroundColor = terraAnterior;
            RenderSettings.sun = solAnterior; restablirBoira = false;
            if (llumsJoc != null) for (int i = 0; i < llumsJoc.Length; ++i) if (llumsJoc[i] != null) llumsJoc[i].cullingMask = mascares[i];
        }
        llumsJoc = null; mascares = null;
        if (cameraJoc != null) cameraJoc.enabled = cameraActiva;
        cameraJoc = null;
        if (Pla != null) { Pla.gameObject.SetActive(false); Destroy(Pla.gameObject); }
        Pla = null;
        if (pantalla != null) { pantalla.SetActive(false); Destroy(pantalla); }
        pantalla = null;
    }
    private void OnDestroy() => Cancelar();
}
