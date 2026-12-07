using UnityEngine;

// Variació determinista del mateix mòdul; no altera Fi, obstacles ni el raíl.
public sealed class DecoracioVol : MonoBehaviour
{
    private void Awake()
    {
        string[] nom = transform.parent != null ? transform.parent.name.Split('_') : new string[0];
        int index = nom.Length > 1 && int.TryParse(nom[nom.Length - 1], out int valor) ? valor : 0;
        foreach (Transform fill in transform)
        {
            if (fill.name == "Fi" || fill.name.StartsWith("Guia")) continue;
            float signe = fill.localPosition.x < 0 ? -1 : 1;
            float ona = Mathf.Sin(index * 2.37f + signe);
            fill.localPosition += new Vector3(signe * ona * 4f, Mathf.Cos(index * 1.71f + signe) * 3f, ona * 6f);
            fill.localRotation *= Quaternion.Euler(index * 13f % 35, ona * 35, ona * 15);
            fill.localScale *= 0.75f + (Mathf.Sin(index * 1.13f + signe) + 1f) * 0.25f;
        }
    }
}
