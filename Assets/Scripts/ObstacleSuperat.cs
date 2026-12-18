using UnityEngine;

// La càmera segueix uns metres enrere. Retirem només la imatge quan ha passat la cua.
public sealed class ObstacleSuperat : MonoBehaviour
{
    public Vector3 centre;
    public float semigruix;
    private bool proper, superat;
    public static bool Darrere(Collider c)
    {
        var o = c.GetComponentInParent<ObstacleSuperat>();
        return o != null && o.superat;
    }

    private void LateUpdate()
    {
        var j = SessioPartida.Instancia.JugadorActual;
        if (j == null) return;
        Vector3 p = transform.InverseTransformPoint(j.transform.position) - centre;
        if (p.sqrMagnitude > 400) return;
        if (p.z <= semigruix + 1.08f) { proper = true; return; }
        if (!proper) return;
        superat = true;
        foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = false;
        enabled = false;
    }
}
