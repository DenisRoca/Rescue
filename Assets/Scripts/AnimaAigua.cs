using UnityEngine;

public class AnimaAigua : MonoBehaviour
{
    public float offset;
    private Vector3 posicioBase;
    private void Awake() => posicioBase = transform.localPosition;
    private void FixedUpdate()
    {
        transform.localPosition = posicioBase + Mathf.Sin(offset * 2f * Mathf.PI) * 0.2f * Vector3.up;
        offset += Time.fixedDeltaTime;
    }
}
