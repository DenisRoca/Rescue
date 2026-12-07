using UnityEngine;

// La cuirassa atura els projectils; només el nucli comparteix la salut del boss.
public sealed class EscutBoss : MonoBehaviour, ReceptorDany
{
    public EquipCombat Equip => EquipCombat.Hostil;
    public bool RebreImpacte(ImpacteCombat impacte) => false;
}
