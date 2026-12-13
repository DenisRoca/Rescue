using UnityEngine;

public enum EquipCombat { Neutral, Jugador, Hostil }

public readonly struct ImpacteCombat
{
    public readonly int Dany;
    public readonly Vector3 Punt;
    public readonly EquipCombat Equip;
    public readonly GameObject Emissor;
    public readonly bool Empenta;
    public ImpacteCombat(int dany, Vector3 punt, EquipCombat equip, GameObject emissor, bool empenta = true)
    { Dany = dany; Punt = punt; Equip = equip; Emissor = emissor; Empenta = empenta; }
}

public interface ReceptorDany
{
    EquipCombat Equip { get; }
    bool RebreImpacte(ImpacteCombat impacte);
}

public static class DanyCombat
{
    public static bool Oposats(EquipCombat emissor, EquipCombat receptor)
        => emissor != receptor && receptor != EquipCombat.Neutral;
    public static ReceptorDany Receptor(Collider col) => col.GetComponentInParent<ReceptorDany>();
    public static bool Solid(Collider col) => !col.isTrigger || col.GetComponentInParent<ZonaDany>() != null;
}
