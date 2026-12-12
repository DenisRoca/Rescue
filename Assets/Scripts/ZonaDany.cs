using UnityEngine;

// Decoració que pot fer mal sense haver de trencar-se.
public sealed class ZonaDany : MonoBehaviour
{
    [Min(1)] public int dany = 10;
    public bool consumirEnContacte;
    public Transform visual;
    private Vector3 posVisual;
    private float copFins;
    private void Awake()
    {
        if(visual!=null)posVisual=visual.localPosition;
        Collider[] colliders = GetComponentsInChildren<Collider>();
        if (colliders.Length == 0)
            Debug.LogWarning("La zona de dany necessita almenys un collider.", this);
        foreach (Collider col in colliders) col.isTrigger = true;
    }
    public void Respondre(){copFins=Time.time+.22f;}
    private void LateUpdate()
    {
        if(visual==null)return;
        visual.localPosition=posVisual+(Time.time<copFins?Vector3.right*Mathf.Sin(Time.time*80)*.035f:Vector3.zero);
    }
}
