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
        float nivell = s.Historia.Activa ? .075f : s.Estat.Fase == FasePartida.Menu ? .14f : .115f;
        font.volume = Mathf.MoveTowards(font.volume, nivell*BancSoRescue.Actual.musica, Time.unscaledDeltaTime * .15f);
    }
}
