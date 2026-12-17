using System;
using UnityEngine;

// Sons propis, sense mostres externes. Una font i dos emissors limitats per escenari temporal.
public sealed class EfectesHistoria : MonoBehaviour
{
    public AudioSource font;
    public ParticleSystem aigua, energia;
    private AudioClip[] clips;
    private void Awake() { if (font != null) font.volume = .38f*BancSoRescue.Actual.efectes; }
    public void Emetre(SoHistoria so, Vector3 punt)
    {
        if (!enabled || !Application.isPlaying) return;
        if (clips == null)
        {
            clips=BancSoRescue.Actual.historia;
        }
        font.PlayOneShot(clips[(int)so]);
        ParticleSystem sistema = so == SoHistoria.Aigua ? aigua : energia;
        sistema.transform.position = punt;
        var principal = sistema.main;
        principal.startColor = so == SoHistoria.Aigua ? new Color(0.65f, 0.9f, 0.9f) : so == SoHistoria.Avaria ? new Color(1, 0.45f, 0.12f) : new Color(0.3f, 0.9f, 1);
        sistema.Emit(so == SoHistoria.Aigua ? 28 : so == SoHistoria.Reunio ? 12 : 20);
    }

    private void OnDestroy()
    {
        if (font != null) font.Stop();

    }
}
