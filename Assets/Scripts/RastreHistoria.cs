using UnityEngine;

// Referència visual de la persecució fora del corredor; mai és un enemic ni tapa la mira.
public sealed class RastreHistoria : MonoBehaviour
{
    public Transform figura, mandibula;
    public Transform[] ales = System.Array.Empty<Transform>();
    public EntornNivell entorn;
    private SessioPartida sessio;
    private float temps;
    private void Start() => sessio = SessioPartida.Instancia;
    private void Update()
    {
        if (!sessio.PermetControl || sessio.JugadorActual == null) return;
        temps += Time.deltaTime;
        Transform rail = sessio.JugadorActual.transform.parent;
        transform.SetPositionAndRotation(rail.TransformPoint(new Vector3(7 + Mathf.Sin(temps * 0.18f) * 2, 5 + Mathf.Sin(temps) * 0.25f, 72)), rail.rotation);
        foreach (Transform ala in ales) ala.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(temps * 4) * 17 * (ala.localPosition.x < 0 ? 1 : -1));
        if (entorn == EntornNivell.Riu) figura.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(temps * 1.5f) * 12);
    }
}
