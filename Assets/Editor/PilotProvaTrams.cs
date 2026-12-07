using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Recorregut sense curar ni saltar: entrades reals cap al pas superior/lateral segur.
public static class PilotProvaTrams
{
    public static void Actualitzar(Keyboard teclat, Mouse ratoli)
    {
        var s = SessioPartida.Instancia;
        if (!s.PermetControl || s.JugadorActual == null)
        {
            InputSystem.QueueStateEvent(teclat, new KeyboardState());
            InputSystem.QueueStateEvent(ratoli, new MouseState()); return;
        }
        Jugador j = s.JugadorActual; Vector3 pos = j.transform.localPosition;
        var keys = new System.Collections.Generic.List<Key>();
        if (pos.x > -2.2f) keys.Add(Key.A); else if (pos.x < -2.4f) keys.Add(Key.D);
        if (pos.y < 1.15f) keys.Add(Key.W); else if (pos.y > 1.35f) keys.Add(Key.S);
        InputSystem.QueueStateEvent(teclat, new KeyboardState(keys.ToArray()));
        Enemic blanc = Object.FindObjectsByType<Enemic>().Where(e => !e.GetComponent<SalutCombat>().Destruit
            && j.transform.parent.InverseTransformPoint(e.transform.position).z > 0)
            .OrderBy(e => Vector3.SqrMagnitude(e.transform.position - j.transform.position)).FirstOrDefault();
        var mouse = new MouseState { position = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f) };
        if (blanc != null)
        {
            mouse.position = j.Combat.cameraApuntat.WorldToScreenPoint(blanc.transform.position);
            mouse = mouse.WithButton(MouseButton.Left);
        }
        InputSystem.QueueStateEvent(ratoli, mouse);
    }
}
