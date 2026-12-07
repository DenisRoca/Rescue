using UnityEngine;

// Decoració que pot fer mal sense haver de trencar-se.
public sealed class ZonaDany : MonoBehaviour
{
    [Min(1)] public int dany = 10;
    public bool consumirEnContacte;
    private void Awake()
    {
        Collider[] colliders = GetComponentsInChildren<Collider>();
        if (colliders.Length == 0)
            Debug.LogWarning("La zona de dany necessita almenys un collider.", this);
        foreach (Collider col in colliders) col.isTrigger = true;
    }
}
