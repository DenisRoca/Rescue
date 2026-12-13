using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Fixture d’integració a ×4: assigna posició directament. No prova dificultat física.
public static class PilotProvaBoss
{
    public static float DuradaUltimCombat { get; private set; }
    public static bool HaVistFaseDos { get; private set; }
    public static IEnumerator Vencer(Keyboard teclat, Mouse ratoli)
    {
        SessioPartida sessio = SessioPartida.Instancia;
        BossFinal boss = sessio.BossActual; Jugador jugador = sessio.JugadorActual;
        if (boss == null || jugador == null) throw new InvalidOperationException("Falta boss o jugador.");
        InputSystem.QueueStateEvent(teclat, new KeyboardState());
        InputSystem.QueueStateEvent(ratoli, new MouseState { position = new Vector2(Screen.width / 2f, Screen.height / 2f) });
        yield return null; yield return null;
        float inici = Time.time, limit = Time.realtimeSinceStartup + 80; float x = 0, y = 0;
        HaVistFaseDos = false;
        while (sessio.PermetControl && !boss.Salut.Destruit)
        {
            if (Time.realtimeSinceStartup > limit) throw new TimeoutException("No es derrota el boss amb làser bàsic.");
            if (boss.Fase == FaseBoss.AvisRafega)
            {
                float objectiu = jugador.transform.parent.InverseTransformPoint(boss.PuntFixat).x;
                x = objectiu > 0 ? -2.2f : 2.2f;
            }
            if (boss.Fase == FaseBoss.AvisBarrido || boss.Fase == FaseBoss.Barrido) y = boss.AlturaFeix >= 0 ? -1.08f : 1.08f;
            jugador.transform.localPosition = new Vector3(x, y, 0);
            Vector2 punt = jugador.Combat.cameraApuntat.WorldToScreenPoint(boss.nucli.position);
            InputSystem.QueueStateEvent(ratoli, new MouseState { position = punt }.WithButton(MouseButton.Left));
            HaVistFaseDos |= boss.Enrabiat;
            Time.timeScale = 4;
            yield return null;
        }
        DuradaUltimCombat = Time.time - inici; Time.timeScale = 1;
        InputSystem.QueueStateEvent(ratoli, new MouseState());
        if (!boss.Salut.Destruit || sessio.Estat.Fase != FasePartida.Rescat || jugador.escut <= 0)
            throw new InvalidOperationException("La prova de combat no ha acabat en rescat amb el jugador viu.");
        float fins = Time.realtimeSinceStartup + 16;
        while (sessio.Estat.Fase == FasePartida.Rescat && Time.realtimeSinceStartup < fins) yield return null;
        if (sessio.Estat.Fase != FasePartida.Victoria) throw new InvalidOperationException("Rescat sense pantalla de victòria.");
    }
}
