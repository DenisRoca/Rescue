using UnityEngine;

// Variacions de composició deterministes; no alteren Fi, hitboxes ni el corredor del raíl.
public sealed class VariacioEscenari : MonoBehaviour
{
    public bool espai;
    public Transform[] masses;
    public Transform nuvols;
    private void Awake()
    {
        Transform segment = transform.parent;
        string nom = segment != null ? segment.name : "";
        int separador = nom.LastIndexOf('_');
        int index = separador >= 0 && int.TryParse(nom.Substring(separador + 1), out int valor) ? valor : 0;
        float ona = Mathf.Sin(index * 2.37f), segona = Mathf.Cos(index * 1.71f);
        Quaternion rot = Quaternion.Euler(0, espai ? ona * 9 : 0, espai ? segona * 30 : segona * 3);
        Vector3 mida = espai ? new Vector3(1 + segona * 0.13f, 1 + ona * 0.17f, 0.8f + (segona + 1) * 0.2f)
            : new Vector3(1.05f + (ona + 1) * 0.09f, 0.85f + (segona + 1) * 0.13f, 0.8f + (ona + 1) * 0.16f);
        foreach (Transform massa in masses)
        {
            if (massa == null) continue;
            massa.localRotation = rot * massa.localRotation;
            massa.localScale = Vector3.Scale(massa.localScale, mida);
            massa.localPosition += new Vector3(0, espai ? 0 : -1.5f, ona * 6);
        }
        if (nuvols != null)
        {
            nuvols.gameObject.SetActive(index % 4 == 1 || index % 4 == 3);
            nuvols.localPosition += new Vector3(ona * 8, segona * 9, ona * 10);
            nuvols.localRotation *= Quaternion.Euler(0, segona * 17, ona * 6);
            nuvols.localScale = Vector3.Scale(nuvols.localScale, new Vector3(0.85f, 0.65f + (ona + 1) * 0.22f, 0.8f));
        }
    }
}
