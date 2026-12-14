using System.Collections.Generic;
using UnityEngine;

// Geometria, presentació i contacte d'un únic passe. BossFinal governa les fases.
public sealed class FeixBoss : MonoBehaviour, ReceptorDany
{
    // El volum no és un objectiu ni un escut: els trets el travessen.
    public EquipCombat Equip => EquipCombat.Neutral;
    public bool RebreImpacte(ImpacteCombat impacte) => false;
    public CapsuleCollider volum;
    public LineRenderer centre, halo, guia;
    public Renderer carrega;
    [Min(.05f)] public float radi = .18f;
    public bool Actiu => volum.enabled;
    public bool ImpacteConsumit { get; private set; }
    public int Passada { get; private set; }
    public Vector3 Origen { get; private set; }
    public Vector3 Desti { get; private set; }
    private MaterialPropertyBlock colorCarrega;
    private readonly List<Collider> hitboxes = new List<Collider>(4);

    public void IniciarPassada() { ++Passada; ImpacteConsumit = false; }
    public void Presentar(Vector3 origen, Vector3 desti, Transform marc, float altura, bool actiu, float progres)
    {
        Origen = origen; Desti = desti;
        Vector3 segment = desti - origen;
        transform.SetPositionAndRotation((origen + desti) * .5f, Quaternion.LookRotation(segment));
        volum.direction = 2; volum.center = Vector3.zero;
        volum.radius = radi; volum.height = segment.magnitude + radi * 2; volum.enabled = actiu;
        Color color = actiu ? new Color(1f, .26f, .12f) : new Color(1f, .72f, .18f);
        Linia(centre, origen, desti, actiu ? radi * 2 : .035f, color);
        Linia(halo, origen, desti, radi * 3.2f, new Color(1, .2f, .08f, .12f)); halo.enabled = actiu;
        // Anticipació plana: altura fixada en iniciar el passe. No té volum de dany.
        Linia(guia, marc.TransformPoint(new Vector3(-2.5f, altura, -.6f)),
            marc.TransformPoint(new Vector3(2.5f, altura, -.6f)), .035f, new Color(1, .72f, .18f, .8f));
        guia.enabled = !actiu;
        carrega.enabled = true; carrega.transform.position = origen;
        carrega.transform.localScale = Vector3.one * (actiu ? .5f : Mathf.Lerp(.22f, .65f, progres));
        if (colorCarrega == null) colorCarrega = new MaterialPropertyBlock();
        colorCarrega.SetColor("_BaseColor", color); colorCarrega.SetColor("_EmissionColor", color * 1.4f);
        carrega.SetPropertyBlock(colorCarrega);
    }
    private static void Linia(LineRenderer l, Vector3 a, Vector3 b, float ample, Color color)
    {
        l.enabled = true; l.positionCount = 2; l.startWidth = l.endWidth = ample;
        l.startColor = l.endColor = color; l.SetPosition(0, a); l.SetPosition(1, b);
    }
    public bool IntentarImpacte(Jugador jugador, int dany, GameObject emissor)
    {
        if (!Actiu || ImpacteConsumit || jugador == null) return false;
        // Diverses hitboxes de la mateixa nau continuen sent un sol receptor.
        jugador.GetComponentsInChildren(false, hitboxes);
        foreach (Collider col in hitboxes)
        {
            if (!col.enabled || !col.gameObject.activeInHierarchy || !object.ReferenceEquals(DanyCombat.Receptor(col), jugador)) continue;
            if (Physics.ComputePenetration(col, col.transform.position, col.transform.rotation,
                volum, volum.transform.position, volum.transform.rotation, out _, out _)
                && jugador.RebreImpacte(new ImpacteCombat(dany, Origen, EquipCombat.Hostil, emissor, empenta: false)))
            { ImpacteConsumit = true; return true; }
        }
        return false;
    }
    public void Ocultar()
    {
        volum.enabled = false; centre.enabled = halo.enabled = guia.enabled = false; carrega.enabled = false;
    }
}
