using UnityEngine;

public sealed class EfecteCombat : MonoBehaviour
{
    private float inici, durada, mida;
    private Renderer rend;
    private Color tint;
    private MaterialPropertyBlock propietats;
    public void Preparar(Color color, float radi, float temps)
    {
        inici = Time.time; durada = Mathf.Max(0.05f, temps); mida = radi * 2f; tint = color;
        rend = GetComponent<Renderer>(); propietats = new MaterialPropertyBlock();
        transform.localScale = Vector3.one * 0.05f;
        // Partícules a escala mundial: l'ona s'expandeix sense arrossegar les espurnes.
        var obj = new GameObject("Espurnes"); obj.transform.SetParent(transform, false);
        var ps = obj.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main; main.playOnAwake = false; main.loop = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World; main.scalingMode = ParticleSystemScalingMode.Shape;
        main.startLifetime = Mathf.Min(temps, 0.45f); main.startSpeed = Mathf.Clamp(radi * 4, 1, 8);
        main.startSize = Mathf.Clamp(radi * 0.09f, 0.03f, 0.16f); main.maxParticles = 36;
        var emission = ps.emission; emission.enabled = false;
        var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Sphere; shape.radius = 0.03f;
        var renderer = ps.GetComponent<ParticleSystemRenderer>(); renderer.sharedMaterial = rend.sharedMaterial;
        var bloc = new MaterialPropertyBlock(); bloc.SetColor("_BaseColor", color); renderer.SetPropertyBlock(bloc);
        ps.Play(); ps.Emit(radi < 0.2f ? 3 : radi < 1 ? 12 : 32);
    }
    private void Update()
    {
        float t = (Time.time - inici) / durada;
        if (t >= 1f) { Destroy(gameObject); return; }
        transform.localScale = Vector3.one * Mathf.Lerp(0.05f, mida, t);
        Color c = tint; c.a *= (1f - t) * 0.65f;
        propietats.SetColor("_BaseColor", c);
        rend.SetPropertyBlock(propietats);
    }
}
