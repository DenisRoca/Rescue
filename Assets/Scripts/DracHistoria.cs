using UnityEngine;

public sealed class DracHistoria : MonoBehaviour
{
    public Transform coll, cap, mandibula, boca;
    public Transform[] ales, puntesAla, cua, potes;
    public Transform ullEsquerre, ullDret;
    public void Posar(float temps, float obrirBoca, float plegarAles = 0, float inclinarCap = 0)
    {
        coll.localRotation = Quaternion.Euler(inclinarCap, 0, Mathf.Sin(temps * 2) * 2);
        cap.localRotation = Quaternion.Euler(-inclinarCap * 0.35f, Mathf.Sin(temps * 1.4f) * 3, 0);
        mandibula.localRotation = Quaternion.Euler(Mathf.Lerp(9, 48, Mathf.Clamp01(obrirBoca)), 0, 0);
        for (int i = 0; i < ales.Length; ++i)
        {
            float signe = i == 0 ? -1 : 1;
            ales[i].localRotation = Quaternion.Euler(0, signe * plegarAles * 42, signe * (Mathf.Sin(temps * 6) * 20 * (1 - plegarAles * 0.85f) + plegarAles * -58));
            puntesAla[i].localRotation = Quaternion.Euler(0, signe * (plegarAles * 42 + Mathf.Sin(temps * 6 - 0.6f) * 8), 0);
        }
        for (int i = 0; i < cua.Length; ++i) cua[i].localRotation = Quaternion.Euler(Mathf.Sin(temps * 3.3f - i * 0.6f) * 8, Mathf.Sin(temps * 2.4f - i * 0.7f) * 9, 0);
        for (int i = 0; i < potes.Length; ++i) potes[i].localRotation = Quaternion.Euler(-25 + Mathf.Sin(temps * 6 + i) * 8, 0, i % 2 == 0 ? -12 : 12);
        float blink = Mathf.Repeat(temps, 4.3f) < 0.12f ? 0.18f : 1;
        ullEsquerre.localScale = ullDret.localScale = new Vector3(1, blink, 1);
    }
}
