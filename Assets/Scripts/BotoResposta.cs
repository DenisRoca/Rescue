using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class BotoResposta : MonoBehaviour, ISelectHandler, IPointerEnterHandler, IPointerExitHandler
{
    private Vector3 escala;
    private float fins;
    private InstrumentCabina placa;
    private bool dins;
    private Button boto;
    private void Awake()
    {
        escala = transform.localScale; boto = GetComponent<Button>(); boto.onClick.AddListener(Confirmar);
        placa = InstrumentCabina.FonsDe(transform, InstrumentCabina.Forma.Boto);
        var text = GetComponentInChildren<TMPro.TMP_Text>();
        if (text != null) { text.fontStyle |= TMPro.FontStyles.Bold; text.characterSpacing = 2; }
    }
    private void Confirmar() { SessioPartida.Instancia.SonsUI.Confirmar(); fins = Time.unscaledTime + 0.18f; }
    public void OnSelect(BaseEventData dades) => SessioPartida.Instancia.SonsUI.Seleccionar();
    public void OnPointerEnter(PointerEventData dades) { dins = true; SessioPartida.Instancia.SonsUI.Seleccionar(); }
    public void OnPointerExit(PointerEventData dades) => dins = false;
    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, escala * (Time.unscaledTime < fins ? .97f : 1f), 1f - Mathf.Exp(-25f * Time.unscaledDeltaTime));
        bool actiu = dins || (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject);
        placa.Dibuixar(actiu ? InstrumentCabina.Forma.Seleccio : InstrumentCabina.Forma.Boto, EstilInterficie.Cian);
    }
    private void OnDisable() { dins = false; transform.localScale = escala; }
}
