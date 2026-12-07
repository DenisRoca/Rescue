using UnityEngine;

// Fons distant sense col·lisions: acompanya el raíl, no la malla que fa roll.
public sealed class FonsTram : MonoBehaviour
{
    public Transform rail;
    private void LateUpdate()
    {
        if (rail != null) transform.SetPositionAndRotation(rail.position, rail.rotation);
    }
}
