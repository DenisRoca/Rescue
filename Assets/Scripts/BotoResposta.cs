using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class BotoResposta : MonoBehaviour, ISelectHandler, IPointerEnterHandler
{
    private Vector3 escala;
    private float fins;
    private UnityEngine.UI.Outline contorn;
    private Button boto;
    private void Awake()
    {
        escala = transform.localScale; boto = GetComponent<Button>(); boto.onClick.AddListener(Confirmar);
        contorn = gameObject.GetComponent<UnityEngine.UI.Outline>() ?? gameObject.AddComponent<UnityEngine.UI.Outline>();
        contorn.effectColor = EstilInterficie.Cian; contorn.effectDistance = new Vector2(2, -2);
    }
    private void Confirmar() { SessioPartida.Instancia.SonsUI.Confirmar(); fins = Time.unscaledTime + 0.18f; }
    public void OnSelect(BaseEventData dades) => SessioPartida.Instancia.SonsUI.Seleccionar();
    public void OnPointerEnter(PointerEventData dades) => SessioPartida.Instancia.SonsUI.Seleccionar();
    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, escala * (Time.unscaledTime < fins ? .97f : 1f), 1f - Mathf.Exp(-25f * Time.unscaledDeltaTime));
        contorn.enabled = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
    }
    private void OnDisable() => transform.localScale = escala;
}
