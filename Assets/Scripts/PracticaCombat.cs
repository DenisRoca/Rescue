using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Galeria accessible des del menú; no es compta com a IA o drop del bloc 3.
public sealed class PracticaCombat : MonoBehaviour
{
    public SalutCombat dianaPrefab;
    public bool renovarDianes = true;
    private readonly List<SalutCombat> dianes = new List<SalutCombat>();
    private SessioPartida sessio;
    private float regenerarFins;
    private bool iniciada;
    public IReadOnlyList<SalutCombat> Dianes => dianes;
    private void Start() { sessio = SessioPartida.Instancia; }
    private void Update()
    {
        if (!sessio.PermetControl || sessio.JugadorActual == null) return;
        if (!iniciada) { CrearDianes(); iniciada = true; }
        dianes.RemoveAll(d => d == null);
        if (dianes.Count == 0 && renovarDianes && Time.time >= regenerarFins) CrearDianes();
        if (dianes.Count > 0) regenerarFins = Time.time + 1.5f;
        Keyboard teclat = Keyboard.current;
        if (teclat == null) return;
        if (teclat.tKey.wasPressedThisFrame) sessio.JugadorActual.Combat.MillorarLaser();
        if (teclat.rKey.wasPressedThisFrame) sessio.JugadorActual.Combat.ReposarBombes(sessio.Estat.MaximBombes);
        if (teclat.hKey.wasPressedThisFrame)
            sessio.JugadorActual.RebreDany(teclat.leftShiftKey.isPressed || teclat.rightShiftKey.isPressed ? 10000 : 25,
                sessio.JugadorActual.transform.position + sessio.JugadorActual.transform.right);
    }
    public void CrearDianes()
    {
        if (dianaPrefab == null) return;
        Transform marc = sessio.JugadorActual.transform.parent;
        for (int i = 0; i < 3; ++i)
        {
            Vector3 local = new Vector3((i - 1) * 2.8f, i == 1 ? 0.7f : -0.5f, 20f);
            SalutCombat diana = Instantiate(dianaPrefab, marc.TransformPoint(local), marc.rotation, transform);
            diana.name = "Diana_" + (i + 1);
            dianes.Add(diana);
        }
    }
}
