using UnityEngine;

public sealed class RespostaInterficie : MonoBehaviour
{
    private AudioSource font;
    private AudioClip seleccio, confirmar, victoria, derrota;
    private float properSo, confirmarFins;
    private void Awake()
    {
        font = gameObject.AddComponent<AudioSource>(); font.playOnAwake = false; font.ignoreListenerPause = true; font.volume = 0.18f;
        seleccio = EfectesJugador.CrearSo("Seleccionar", 0.045f, 600, 800, 0);
        confirmar = Motiu("Confirmar", new float[]{523.25f,783.99f},.06f);
        victoria = Motiu("Victoria", new float[]{261.63f,329.63f,392f,523.25f,659.25f},.16f);
        derrota = Motiu("Derrota", new float[]{293.66f,261.63f,220f,146.83f},.19f);
    }
    public void Seleccionar()
    { if (Time.unscaledTime >= properSo) { font.PlayOneShot(seleccio, 0.6f); properSo = Time.unscaledTime + 0.08f; } }
    public void Confirmar() { font.Stop(); font.PlayOneShot(confirmar); confirmarFins=Time.unscaledTime+.15f; }
    public void Netejar() { if(Time.unscaledTime>=confirmarFins)font.Stop(); }
    public void Resultat(bool guanyat) => font.PlayOneShot(guanyat ? victoria : derrota);
    public static AudioClip Motiu(string nom, float[] notes, float pas)
    {
        const int hz=22050; int n=Mathf.CeilToInt(notes.Length*pas*hz);var dades=new float[n];
        for(int i=0;i<n;i++)
        {
            float t=i/(float)hz;int nota=Mathf.Min(notes.Length-1,(int)(t/pas));float local=t-nota*pas;
            float env=Mathf.Min(1,local/.008f)*Mathf.Pow(1-local/pas,1.8f);
            dades[i]=(Mathf.Sin(local*notes[nota]*2*Mathf.PI)+.18f*Mathf.Sin(local*notes[nota]*4*Mathf.PI))*env*.42f;
        }
        var clip=AudioClip.Create(nom,n,1,hz,false);clip.SetData(dades,0);return clip;
    }
    private void OnDestroy()
    { Destroy(seleccio); Destroy(confirmar); Destroy(victoria); Destroy(derrota); }
}
