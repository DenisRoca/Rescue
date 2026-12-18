using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class MenuPrincipal : MonoBehaviour
{
    [HideInInspector] public int versioPresentacio;
    public GameObject inici, ajuda, credits;
    public Button botoInici, tornarAjuda, tornarCredits;
    private void Start()
    {
        var targeta = inici.transform.Find("TargetaNavegacio");
        InstrumentCabina.FonsDe(targeta, InstrumentCabina.Forma.Portada);
        targeta.Find("Vora").gameObject.SetActive(false);
        foreach (var t in GetComponentsInChildren<TMPro.TMP_Text>(true))
        {
            if (t.name == "Titol")
            {
                t.fontStyle |= TMPro.FontStyles.Bold | TMPro.FontStyles.Italic;
                t.characterSpacing = 3;
                if (t.transform.IsChildOf(inici.transform))
                {
                    t.fontSize = 69;
                    t.rectTransform.anchoredPosition = new Vector2(17,225);
                }
            }
            if (t.name == "Objectiu") { t.characterSpacing = 4; t.color = EstilInterficie.Cian; }
            if (t.name == "Missio" || (t.name=="Text" && t.GetComponentInParent<Button>()==null))
            {
                if (t.transform.parent == ajuda.transform) t.lineSpacing = 10;
                var pare = t.transform.parent;
                var placa = InstrumentCabina.FonsDe(pare);
                pare.GetComponent<Image>().color = new Color(.01f,.035f,.09f,.89f);
                var r = placa.rectTransform;
                EstilInterficie.Situar(r,t.rectTransform.anchoredPosition,t.rectTransform.sizeDelta+new Vector2(32,16),Vector2.one*.5f);
            }
        }
        MostrarInici();
    }
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame
            && (ajuda.activeSelf || credits.activeSelf)) MostrarInici();
    }
    public void MostrarInici() => Mostrar(inici, botoInici);
    public void MostrarAjuda() => Mostrar(ajuda, tornarAjuda);
    public void MostrarCredits() => Mostrar(credits, tornarCredits);
    private void Mostrar(GameObject desti, Button seleccio)
    {
        inici.SetActive(desti == inici); ajuda.SetActive(desti == ajuda); credits.SetActive(desti == credits);
        EventSystem.current?.SetSelectedGameObject(seleccio.gameObject);
    }
}
