using UnityEngine;

public sealed class TentacleHistoria : MonoBehaviour
{
    public Transform[] ossos;
    public Transform agafada;
    public void Posar(Vector3 contacteMon, float embolcall, float temps)
    {
        Vector3 contacte = transform.InverseTransformPoint(contacteMon);
        const float radi = 0.33f;
        Vector3 entrada = contacte + new Vector3(radi, -0.07f, 0);
        Vector3 primer = new Vector3(1.5f + Mathf.Sin(temps * 2) * 0.1f, 2.4f, 0.1f);
        Vector3 segon = entrada + new Vector3(0.7f, -0.8f, 0.35f);
        for (int i = 0; i < ossos.Length; ++i)
        {
            float t = i / (float)(ossos.Length - 1);
            Vector3 p = Punt(t), proper = Punt(Mathf.Min(1, t + 0.015f));
            if (i == ossos.Length - 1) proper = p + (p - Punt(t - 0.015f));
            ossos[i].SetPositionAndRotation(transform.TransformPoint(p), transform.rotation * Quaternion.FromToRotation(Vector3.up, proper - p));
        }
        agafada.position = contacteMon;
        Vector3 Punt(float t)
        {
            if (t <= 0.7f)
            {
                float u = t / 0.7f, v = 1 - u;
                return 3 * v * v * u * primer + 3 * v * u * u * segon + u * u * u * entrada;
            }
            float f = (t - 0.7f) / 0.3f, angle = f * Mathf.PI * Mathf.Lerp(0.25f, 1.7f, embolcall);
            return contacte + new Vector3(Mathf.Cos(angle) * radi, -0.07f + f * 0.13f, Mathf.Sin(angle) * radi);
        }
    }
}
