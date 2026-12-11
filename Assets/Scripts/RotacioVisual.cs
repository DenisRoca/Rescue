using UnityEngine;

public sealed class RotacioVisual : MonoBehaviour
{
    public Vector3 grausPerSegon = new Vector3(0, 0, 360);
    private void Update() => transform.Rotate(grausPerSegon * Time.deltaTime, Space.Self);
}
