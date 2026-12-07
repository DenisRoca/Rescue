using UnityEngine;

public sealed class RespostaInterficie : MonoBehaviour
{
    private AudioSource font;
    private AudioClip seleccio, confirmar, victoria, derrota;
    private float properSo;
    private void Awake()
    {
        font = gameObject.AddComponent<AudioSource>(); font.playOnAwake = false; font.ignoreListenerPause = true; font.volume = 0.18f;
        seleccio = EfectesJugador.CrearSo("Seleccionar", 0.045f, 600, 800, 0);
        confirmar = EfectesJugador.CrearSo("Confirmar", 0.13f, 500, 1000, 0);
        victoria = EfectesJugador.CrearSo("Victoria", 0.9f, 400, 1200, 0);
        derrota = EfectesJugador.CrearSo("Derrota", 0.7f, 280, 65, 0.1f);
    }
    public void Seleccionar()
    { if (Time.unscaledTime >= properSo) { font.PlayOneShot(seleccio, 0.6f); properSo = Time.unscaledTime + 0.08f; } }
    public void Confirmar() => font.PlayOneShot(confirmar);
    public void Netejar() => font.Stop();
    public void Resultat(bool guanyat) => font.PlayOneShot(guanyat ? victoria : derrota);
    private void OnDestroy()
    { Destroy(seleccio); Destroy(confirmar); Destroy(victoria); Destroy(derrota); }
}
