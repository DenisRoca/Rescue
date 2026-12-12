using UnityEngine;

// Fons distant sense col·lisions: acompanya el raíl, no la malla que fa roll.
public sealed class FonsTram : MonoBehaviour
{
    public Transform rail;
    [Range(0, 1)] public float parallax;
    [Min(0)] public float desplacamentMaxim = 120f;
    private Vector3 origen;
    private void Start() { if (rail != null) origen = rail.position; }
    private void LateUpdate()
    {
        if (rail == null) return;
        Vector3 retard = Vector3.ClampMagnitude((rail.position - origen) * parallax, desplacamentMaxim);
        transform.SetPositionAndRotation(rail.position - retard, rail.rotation);
    }
}
