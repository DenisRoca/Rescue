using UnityEngine;

public class DestrueixPont : MonoBehaviour, DestrueixObstacle
{
    public GameObject[] trossos;
    private bool destruit;
    public void DestroyObstacle(bool esquerra)
    {
        if (destruit) return;
        destruit = true;
        foreach(var col in GetComponentsInChildren<Collider>())col.enabled=false;
        Destroy(gameObject,3f); /*
        if (trossos == null) return;
        for (int i = 0; i < trossos.Length; ++i)
        {
            if (trossos[i] == null || !trossos[i].TryGetComponent<Rigidbody>(out var rb)) continue;
            rb.isKinematic = false;
            float lateral = esquerra ? 600f : -600f;
            float altura = i - (trossos.Length - 1) / 2f;
            rb.AddForce(transform.forward * 1500f + lateral * transform.right + altura * 200f * transform.up);
            rb.AddTorque(transform.up * 100f + altura * transform.right * 100f);
        }*/
    }
}
