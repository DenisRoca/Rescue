using UnityEngine;

// Fill de la sessió: una pista continua, també al menú, sense reinicis entre escenes.
[RequireComponent(typeof(AudioSource))]
public sealed class MusicaRescue : MonoBehaviour
{
    private AudioSource font;
    private void Awake() { font = GetComponent<AudioSource>(); font.volume = 0; font.Play(); }
    private void Update()
    {
        var s = SessioPartida.Instancia;
        float nivell = s.Historia.Activa ? .275f : s.Estat.Fase == FasePartida.Menu ? .24f : .215f;
        font.volume = Mathf.MoveTowards(font.volume, nivell*BancSoRescue.Actual.musica, Time.unscaledDeltaTime * .15f);
        //augmentar pitch a mesura que avança la partida
        if (s.Estat.Fase == FasePartida.Jugant || s.Estat.Fase == FasePartida.Pausa)
        { 
            float pitch = 1f + Mathf.Clamp((float)s.Estat.Checkpoint, 0f, 2f) * .1f;
            font.pitch = Mathf.MoveTowards(font.pitch, pitch, Time.unscaledDeltaTime * .05f);
        }
        else font.pitch = Mathf.MoveTowards(font.pitch, 1f, Time.unscaledDeltaTime * .05f);
    }
}
