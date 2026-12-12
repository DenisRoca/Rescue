using UnityEngine;

public sealed class VisualOvniHistoria : MonoBehaviour
{
    public Transform badia, corona;
    public Renderer energia;
    public Renderer[] campCaptura;
    public Transform[] plaques;
    private MaterialPropertyBlock color;
    public void Posar(float temps, float avaria = 0)
    {
        corona.localRotation = Quaternion.Euler(0, Mathf.Sin(temps * 0.8f) * 4, 0);
        if (color == null) color = new MaterialPropertyBlock();
        energia.GetPropertyBlock(color);
        Color to = Color.Lerp(new Color(0.12f, 0.85f, 0.95f), new Color(0.1f, 0.12f, 0.18f), avaria);
        color.SetColor("_BaseColor", to); color.SetColor("_EmissionColor", to * (1 - avaria)); energia.SetPropertyBlock(color);
        foreach (Renderer part in campCaptura) part.enabled = avaria < 0.6f;
        for (int i = 0; i < plaques.Length; ++i) plaques[i].localRotation = Quaternion.Euler(avaria * (25 + i * 7), i * 90, avaria * Mathf.Sin(temps * 6 + i) * 12);
    }
}
