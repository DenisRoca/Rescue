using System;
using UnityEngine;

public sealed class ProjectilCombat : MonoBehaviour
{
    [Min(0.01f)] public float radi = 0.06f;
    [Min(0.1f)] public float duradaMaxima = 2.2f;
    [Min(30)] public float abastBomba=120;
    public EquipCombat Equip => equip;
    public Vector3 VelocitatMundial => direccio * velocitat;
    private ObjectesCombat espai;
    private Vector3 direccio;
    private EquipCombat equip;
    private GameObject emissor;
    private int dany;
    private float velocitat, distanciaRestant, final, radiExplosio;
    private bool acabat;
    public void Preparar(ObjectesCombat objectes, Vector3 desti, EquipCombat bandol,
        GameObject autor, int quantitat, float rapidesa, float explosio)
    {
        espai = objectes; equip = bandol; emissor = autor; dany = quantitat;
        Vector3 delta = desti - transform.position;
        direccio = delta.normalized; velocitat = Mathf.Max(1f, rapidesa);
        radiExplosio = explosio; distanciaRestant = explosio > 0 ? abastBomba : float.PositiveInfinity;
        final = Time.time + (explosio>0?Mathf.Max(duradaMaxima,abastBomba/velocitat+.1f):duradaMaxima);
    }
    private bool Ignorar(Collider col)
    {
        if (emissor != null && col.transform.IsChildOf(emissor.transform)) return true;
        ReceptorDany receptor = DanyCombat.Receptor(col);
        return receptor != null ? !DanyCombat.Oposats(equip, receptor.Equip) : !DanyCombat.Solid(col);
    }
    private void FixedUpdate()
    {
        if (acabat || espai == null || !SessioPartida.Instancia.PermetControl) return;
        if (Time.time >= final) { Finalitzar(transform.position, null); return; }
        float pas = Mathf.Min(velocitat * Time.fixedDeltaTime, distanciaRestant);
        Physics.SyncTransforms();
        // El solapament inicial també cobreix un blanc que entra a la punta del tret.
        foreach (Collider col in Physics.OverlapSphere(transform.position, radi, ~0, QueryTriggerInteraction.Collide))
            if (!Ignorar(col)) { Finalitzar(transform.position, col); return; }
        RaycastHit[] hits = Physics.SphereCastAll(transform.position, radi, direccio, pas, ~0, QueryTriggerInteraction.Collide);
        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (RaycastHit hit in hits)
            if (!Ignorar(hit.collider)) { Finalitzar(hit.point, hit.collider); return; }
        transform.position += direccio * pas;
        distanciaRestant -= pas;
        if (distanciaRestant <= 0.001f) Finalitzar(transform.position, null);
    }
    private void Finalitzar(Vector3 punt, Collider col)
    {
        if (acabat) return;
        acabat = true;
        if (radiExplosio > 0) espai.Explosio(punt, radiExplosio, dany, equip, emissor);
        else if (col != null)
        {
            bool impacte = DanyCombat.Receptor(col)?.RebreImpacte(new ImpacteCombat(dany, punt, equip, emissor)) ?? false;
            espai.Efecte(punt, impacte ? Color.cyan : Color.white, 0.3f, 0.16f);
            espai.So(ObjectesCombat.SoCombat.Impacte);
            if (emissor != null && equip == EquipCombat.Jugador)
            {
                var combat = emissor.GetComponent<CombatJugador>();
                if (impacte) combat?.ConfirmarImpacte();
                else if (col.GetComponentInParent<EscutBoss>() != null || col.GetComponentInParent<SalutCombat>() != null) combat?.ConfirmarBloqueig();
            }
        }
        Destroy(gameObject);
    }
}
