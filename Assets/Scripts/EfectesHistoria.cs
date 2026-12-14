using System;
using UnityEngine;

// Sons propis, sense mostres externes. Una font i dos emissors limitats per escenari temporal.
public sealed class EfectesHistoria : MonoBehaviour
{
    public AudioSource font;
    public ParticleSystem aigua, energia;
    private AudioClip[] clips;
    private void Awake() { if (font != null) font.volume = .38f; }
    public void Emetre(SoHistoria so, Vector3 punt)
    {
        if (!enabled || !Application.isPlaying) return;
        if (clips == null)
        {
            clips = new AudioClip[Enum.GetValues(typeof(SoHistoria)).Length];
            for (int i = 0; i < clips.Length; ++i) clips[i] = Crear((SoHistoria)i);
        }
        font.PlayOneShot(clips[(int)so]);
        ParticleSystem sistema = so == SoHistoria.Aigua ? aigua : energia;
        sistema.transform.position = punt;
        var principal = sistema.main;
        principal.startColor = so == SoHistoria.Aigua ? new Color(0.65f, 0.9f, 0.9f) : so == SoHistoria.Avaria ? new Color(1, 0.45f, 0.12f) : new Color(0.3f, 0.9f, 1);
        sistema.Emit(so == SoHistoria.Aigua ? 28 : so == SoHistoria.Reunio ? 12 : 20);
    }
    private static AudioClip Crear(SoHistoria so)
    {
        const int frequencia = 22050;
        float durada = so == SoHistoria.Motor || so == SoHistoria.Raig ? 0.8f : so == SoHistoria.Reunio ? 0.9f : 0.4f;
        float[] dades = new float[Mathf.CeilToInt(durada * frequencia)];
        var soroll = new System.Random(472 + (int)so);
        float fase = 0, filtre = 0;
        for (int i = 0; i < dades.Length; ++i)
        {
            float t = i / (float)frequencia, p = t / durada;
            float f = so == SoHistoria.Motor ? Mathf.Lerp(90, 260, p) : so == SoHistoria.Raig ? 180 + p * 750
                : so == SoHistoria.Agafar ? 140 - p * 70 : so == SoHistoria.Boca ? 290 + Mathf.Sin(p * Mathf.PI) * 230
                : so == SoHistoria.Llancar ? 220 + p * 850 : so == SoHistoria.Canvi ? 360 + p * 500
                : so == SoHistoria.Avaria ? 100 - p * 65 : so == SoHistoria.Aterrar ? 95 : 440;
            fase += 2 * Mathf.PI * f / frequencia;
            filtre = Mathf.Lerp(filtre, (float)soroll.NextDouble() * 2 - 1, so == SoHistoria.Aigua ? 0.16f : 0.4f);
            float senyal = Mathf.Sin(fase) * 0.55f + Mathf.Sin(fase * 2.01f) * 0.1f;
            if (so == SoHistoria.Aigua || so == SoHistoria.Avaria) senyal = filtre;
            else if (so == SoHistoria.Reunio) senyal = (Mathf.Sin(t * 2 * Mathf.PI * 523.25f) + Mathf.Sin(t * 2 * Mathf.PI * 659.25f) + Mathf.Sin(t * 2 * Mathf.PI * 783.99f)) / 3;
            else senyal += filtre * 0.14f;
            dades[i] = senyal * Mathf.Min(1, p * 30) * Mathf.Pow(1 - p, 1.4f) * 0.25f;
        }
        AudioClip clip = AudioClip.Create("Historia_" + so, dades.Length, 1, frequencia, false); clip.SetData(dades, 0); return clip;
    }
    private void OnDestroy()
    {
        if (font != null) font.Stop();
        if (clips != null) foreach (AudioClip clip in clips) if (clip != null) Destroy(clip);
    }
}
