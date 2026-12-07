using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class BotoResposta : MonoBehaviour, ISelectHandler, IPointerEnterHandler
{
    private Vector3 escala;
    private float fins;
    private void Awake() { escala = transform.localScale; GetComponent<Button>().onClick.AddListener(Confirmar); }
    private void Confirmar() { SessioPartida.Instancia.SonsUI.Confirmar(); fins = Time.unscaledTime + 0.18f; }
    public void OnSelect(BaseEventData dades) => SessioPartida.Instancia.SonsUI.Seleccionar();
    public void OnPointerEnter(PointerEventData dades) => SessioPartida.Instancia.SonsUI.Seleccionar();
    private void Update() => transform.localScale = escala * (Time.unscaledTime < fins ? 0.97f : 1f);
    private void OnDisable() => transform.localScale = escala;
}
