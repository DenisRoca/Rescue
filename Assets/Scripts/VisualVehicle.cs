using UnityEngine;

// Prefab exclusivament visual: anclatges en metres, +Z endavant i +Y amunt.
public sealed class VisualVehicle : MonoBehaviour
{
    public Transform cabina;
    public Transform canoEsquerre, canoDret;
    public Transform[] motors;
}
