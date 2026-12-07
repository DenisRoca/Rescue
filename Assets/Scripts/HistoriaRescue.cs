using System.Collections;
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
    private bool boiraAnterior, restablirBoira;
    public IEnumerator Reproduir(MomentHistoria moment)
    {
        Cancelar();
        PlaHistoria prefab = Resources.Load<PlaHistoria>("HistoriaRescue");
        if (prefab == null) { Debug.LogError("Falta el prefab narratiu HistoriaRescue."); yield break; }
        Moment = moment; Temps = 0; ometre = false;
        boiraAnterior = RenderSettings.fog; restablirBoira = true; RenderSettings.fog = false;
        cameraJoc = SessioPartida.Instancia.JugadorActual.Combat.cameraApuntat;
        cameraJoc.enabled = false;
        Pla = Instantiate(prefab, transform); Pla.transform.position = new Vector3(8000, 8000, 0);
        Pla.Preparar(moment);
        CrearSubtitols();
        float durada = moment == MomentHistoria.Abduccio ? 6 : 7;
        while (Pla != null && !ometre && Temps < durada)
        {
            Keyboard k = Keyboard.current;
            if (k != null && (k.spaceKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame)) ometre = true;
            Temps += Time.unscaledDeltaTime;
            Pla.Animar(Temps / durada);
            yield return null;
        }
        if (ometre) ++SequenciesOmeses;
        ++SequenciesAcabades;
        Cancelar();
    }
    private void CrearSubtitols()
    {
        pantalla = new GameObject("HistoriaUI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        pantalla.transform.SetParent(transform, false); pantalla.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        pantalla.GetComponent<Canvas>().sortingOrder = 200;
        var scaler = pantalla.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720); scaler.matchWidthOrHeight = 0.5f;
        Text("Titol", Moment == MomentHistoria.Muelle ? "UN AMIC EN PERILL" : Moment == MomentHistoria.Drac ? "UNA PERSECUCIÓ INESPERADA"
            : Moment == MomentHistoria.Abduccio ? "RUMB A LES ESTRELLES" : "DE TORNADA JUNTS", 28, 1, -28, 55);
        string[] frases = { "Un tentacle s'emporta el teu amic. Segueix-lo pel riu!", "El pop el llança... i el drac se l'empassa sense voler! Enlaira't!",
            "L'OVNI abdueix el drac amb el teu amic a dins. Canvia a nau i segueix-los!", "El drac és lliure! Deixa el teu amic a la càpsula i us retrobeu." };
        Text("Relat", frases[(int)Moment], 23, 0, 75, 58);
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
        if (restablirBoira) { RenderSettings.fog = boiraAnterior; restablirBoira = false; }
        if (cameraJoc != null) cameraJoc.enabled = true;
        cameraJoc = null;
        if (Pla != null) { Pla.gameObject.SetActive(false); Destroy(Pla.gameObject); }
        Pla = null;
        if (pantalla != null) { pantalla.SetActive(false); Destroy(pantalla); }
        pantalla = null;
    }
    private void OnDestroy() => Cancelar();
}
