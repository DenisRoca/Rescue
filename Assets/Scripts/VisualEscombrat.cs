using UnityEngine;

// Contenidor de migració dels recursos anteriors. No genera ni activa amenaces.
public sealed class VisualEscombrat : MonoBehaviour
{
    public BossFinal boss;
    public LineRenderer esquerra, dreta, corredor;
    public void Ocultar()
    {
        if (esquerra != null) esquerra.enabled = false;
        if (dreta != null) dreta.enabled = false;
        if (corredor != null) corredor.enabled = false;
    }
}
