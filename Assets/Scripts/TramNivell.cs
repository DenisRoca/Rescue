using UnityEngine;

public enum EntornNivell { Riu, Cel, Espai, Planeta }

// Dades de cada tram; la sessió conserva recursos i resol les càrregues.
public sealed class TramNivell : MonoBehaviour
{
    public EntornNivell entorn;
    public PuntControl checkpoint;
    public string escenaSeguent;
    public string nom = "RIU · SUBMARÍ";
    public string missatgeEntrada;
}
