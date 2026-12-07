using UnityEngine;

public sealed class PropulsioVisual : MonoBehaviour
{
    public Transform flama;
    private Vector3 escala;
    private void Awake() { if (flama != null) escala = flama.localScale; }
    private void Update()
    {
        if (flama != null) flama.localScale = Vector3.Scale(escala,
            new Vector3(1, 1, 1f + Mathf.Sin(Time.time * 32f) * 0.18f));
    }
}
