using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class MenuPrincipal : MonoBehaviour
{
    [HideInInspector] public int versioPresentacio;
    public GameObject inici, ajuda, credits;
    public Button botoInici, tornarAjuda, tornarCredits;
    private void Start() => MostrarInici();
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
