using UnityEngine;

public sealed class RespostaInterficie : MonoBehaviour
{
    private AudioSource font;
    private AudioClip seleccio, confirmar, victoria, derrota;
    private float properSo, confirmarFins;
    private void Awake()
    {
        font = gameObject.AddComponent<AudioSource>(); font.playOnAwake = false; font.ignoreListenerPause = true; font.volume = 0.18f;
        var banc=BancSoRescue.Actual;font.volume*=banc.interficie;
        seleccio=banc.seleccio;confirmar=banc.confirmar;victoria=banc.victoria;derrota=banc.derrota;
    }
    public void Seleccionar()
    { if (Time.unscaledTime >= properSo) { font.PlayOneShot(seleccio, 0.6f); properSo = Time.unscaledTime + 0.08f; } }
    public void Confirmar() { font.Stop(); font.PlayOneShot(confirmar); confirmarFins=Time.unscaledTime+.15f; }
    public void Netejar() { if(Time.unscaledTime>=confirmarFins)font.Stop(); }
    public void Resultat(bool guanyat) => font.PlayOneShot(guanyat ? victoria : derrota);


}
