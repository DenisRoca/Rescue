using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Integració: pilot reactiu amb WASD. El runner pot accelerar el rellotge; dificultat es mesura a part a x1.
public static class PilotProvaTrams
{
    public static void Actualitzar(Keyboard teclat, Mouse ratoli)
    {
        PilotMovimentReal.Actualitzar(teclat,ratoli);
    }
}
