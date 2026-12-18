using UnityEngine;

// Les dues pistes comparteixen compàs, durada i rellotge fins i tot entre escenes.
[RequireComponent(typeof(AudioSource))]
public sealed class MusicaRescue : MonoBehaviour
{
    public AudioClip impuls;
    private AudioSource tema, ritme;

    private void Awake()
    {
        tema = GetComponent<AudioSource>();
        ritme = gameObject.AddComponent<AudioSource>();
        ritme.playOnAwake = false;
        ritme.clip = impuls;
        ritme.loop = true;
        ritme.priority = tema.priority;
        tema.volume = ritme.volume = 0;
        double inici = AudioSettings.dspTime + .1;
        tema.PlayScheduled(inici);
        ritme.PlayScheduled(inici);
    }

    private void Update()
    {
        var s = SessioPartida.Instancia;
        bool accio = !s.Historia.Activa && (s.Estat.Fase == FasePartida.Jugant || s.Estat.Fase == FasePartida.Pausa);
        float intensitat = .12f + (int)s.Estat.Checkpoint * .09f;
        if (s.BossActual != null) intensitat = s.BossActual.Enrabiat ? .55f : .4f;
        float volum = BancSoRescue.Actual.musica;
        float pas = Time.unscaledDeltaTime * .25f;
        tema.volume = Mathf.MoveTowards(tema.volume, (accio ? .20f : .245f) * volum, pas);
        ritme.volume = Mathf.MoveTowards(ritme.volume, accio ? intensitat * volum : 0, pas);
    }
}
