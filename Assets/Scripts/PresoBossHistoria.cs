using UnityEngine;

[RequireComponent(typeof(BossFinal))]
public sealed class PresoBossHistoria : MonoBehaviour
{
    public VisualOvniHistoria ovni;
    public CaptiusHistoria captius;
    private BossFinal boss;
    private float temps;
    private void Awake() { boss = GetComponent<BossFinal>(); captius.Posar(0, 0.9f); ovni.Posar(0); }
    private void LateUpdate()
    {
        var sessio = SessioPartida.Instancia;
        if (boss.Salut == null || sessio.Historia.Activa) return;
        if (!sessio.PermetControl)
        {
            if (boss.Salut.Destruit && sessio.Estat.Fase == FasePartida.Rescat) ovni.Posar(temps, 1);
            return;
        }
        temps += Time.deltaTime; captius.Posar(temps, 0.9f); ovni.Posar(temps);
    }
}
