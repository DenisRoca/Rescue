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
