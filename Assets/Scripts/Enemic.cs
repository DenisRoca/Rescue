using UnityEngine;

public enum TipusEnemic { Torreta, Patruller, Embestidor }
public enum FaseEnemic { Presentacio, Avis, Rafega, Recarrega, Carrega, Retirat }

[RequireComponent(typeof(SalutCombat))]
public sealed class Enemic : MonoBehaviour
{
    public TipusEnemic tipus;
    public Transform visual, emissor, avis;
    public LineRenderer trajectoria;
    public RecollibleCombat recompensaPrefab;
    [Min(0.1f)] public float tempsAvis = 0.7f, intervalAtac = 1.6f;
    [Min(1)] public int danyTret = 15, danyContacte = 25;
    [Min(1)] public float velocitatTret = 38f, velocitatCarrega = 100f, acceleracioCarrega = 350f;
    [Min(1)] public float duradaPatrulla = 7f;
    public FaseEnemic Fase { get; private set; }
    public Vector3 PuntFixat { get; private set; }
    public Vector3 DireccioCarrega { get; private set; }
    public int TretsEmesos { get; private set; }
    public float VelocitatActual { get; private set; }
    public bool RecompensaEmesa { get; private set; }
    private Transform rail;
    private ObjectesCombat objectes;
    private SalutCombat salut;
    private SessioPartida sessio;
    private Vector3 localInicial;
    private float temps, tempsFase, properTret;
    private int tretsPendents;
    private bool preparat;

    private void Awake()
    {
        salut = GetComponent<SalutCombat>(); sessio = SessioPartida.Instancia;
        if (avis != null) avis.gameObject.SetActive(false);
        if (trajectoria != null) trajectoria.enabled = false;
    }
    private void OnEnable() { if (salut == null) salut = GetComponent<SalutCombat>(); salut.Mort += Morir; }
    private void OnDisable() { if (salut != null) salut.Mort -= Morir; }
    public void Preparar(Transform marc, ObjectesCombat espai)
    {
        rail = marc; objectes = espai; localInicial = rail.InverseTransformPoint(transform.position);
        Fase = FaseEnemic.Presentacio; preparat = true;
    }
    private void Update()
    {
        if (!preparat || !sessio.PermetControl || salut.Destruit || Fase == FaseEnemic.Retirat) return;
        if (rail == null || sessio.JugadorActual == null) { Retirar(); return; }
        temps += Time.deltaTime; tempsFase += Time.deltaTime;
        if (tipus == TipusEnemic.Patruller)
        {
            Vector3 local = localInicial;
            local.x = Mathf.Sin(temps * 1.35f + (localInicial.x < 0 ? -1.1f : 1.1f)) * 2.25f;
            local.y += Mathf.Sin(temps * 1.7f) * 0.25f;
            transform.SetPositionAndRotation(rail.TransformPoint(local), rail.rotation);
            if (visual != null) visual.localRotation = Quaternion.Euler(0, 0, Mathf.Cos(temps * 1.35f) * 15f);
            if (temps >= duradaPatrulla) { Retirar(); return; }
        }
        else if (tipus == TipusEnemic.Embestidor && Fase != FaseEnemic.Carrega)
        {
            if (Fase == FaseEnemic.Presentacio)
            {
                Vector3 jugador = rail.InverseTransformPoint(sessio.JugadorActual.transform.position);
                localInicial.x = Mathf.MoveTowards(localInicial.x, jugador.x, Time.deltaTime * 1.8f);
                localInicial.y = Mathf.MoveTowards(localInicial.y, jugador.y, Time.deltaTime * 1.8f);
            }
            transform.SetPositionAndRotation(rail.TransformPoint(localInicial), rail.rotation);
        }
        Vector3 rel = rail.InverseTransformPoint(transform.position);
        if (rel.z < -10f || Mathf.Abs(rel.x) > 20f || temps > 16f) { Retirar(); return; }
        if (avis != null && Fase == FaseEnemic.Avis) avis.localScale = Vector3.one * (1f + Mathf.Sin(tempsFase * 24f) * 0.2f);
        if (trajectoria != null && trajectoria.enabled)
        {
            trajectoria.SetPosition(0, emissor != null ? emissor.position : transform.position);
            trajectoria.SetPosition(1, PuntFixat);
        }
        switch (Fase)
        {
            case FaseEnemic.Presentacio:
                if (tempsFase >= 0.6f && (tipus != TipusEnemic.Torreta || rel.z < 65f)) ComencarAvis();
                break;
            case FaseEnemic.Avis:
                if (tempsFase < tempsAvis) break;
                if (tipus == TipusEnemic.Embestidor)
                {
                    DireccioCarrega = (PuntFixat - transform.position).normalized;
                    transform.rotation = Quaternion.LookRotation(-DireccioCarrega, rail.up);
                    CanviarFase(FaseEnemic.Carrega);
                }
                else { tretsPendents = tipus == TipusEnemic.Patruller ? 3 : 1; properTret = Time.time; CanviarFase(FaseEnemic.Rafega); }
                break;
            case FaseEnemic.Rafega:
                if (Time.time >= properTret)
                {
                    Vector3 origen = emissor != null ? emissor.position : transform.position;
                    objectes.Disparar(false, origen, PuntFixat, EquipCombat.Hostil, gameObject, danyTret, velocitatTret);
                    objectes.So(ObjectesCombat.SoCombat.Hostil);
                    ++TretsEmesos; --tretsPendents; properTret = Time.time + 0.18f;
                    if (tretsPendents <= 0) CanviarFase(FaseEnemic.Recarrega);
                }
                break;
            case FaseEnemic.Recarrega:
                if (tempsFase >= intervalAtac) ComencarAvis();
                break;
        }
    }
    private void ComencarAvis()
    {
        // Aquest punt no es torna a corregir fins a la pròxima ràfega/càrrega.
        PuntFixat = sessio.JugadorActual.transform.position;
        CanviarFase(FaseEnemic.Avis);
        objectes.So(ObjectesCombat.SoCombat.Avis);
    }
    private void CanviarFase(FaseEnemic fase)
    {
        Fase = fase; tempsFase = 0;
        if (avis != null) avis.gameObject.SetActive(fase == FaseEnemic.Avis);
        if (trajectoria != null) trajectoria.enabled = fase == FaseEnemic.Avis;
    }
    private void FixedUpdate()
    {
        if (!preparat || Fase != FaseEnemic.Carrega || !sessio.PermetControl || salut.Destruit) return;
        VelocitatActual = Mathf.MoveTowards(VelocitatActual, velocitatCarrega, acceleracioCarrega * Time.fixedDeltaTime);
        float pas = VelocitatActual * Time.fixedDeltaTime;
        Physics.SyncTransforms();
        foreach (Collider col in Physics.OverlapSphere(transform.position, 0.5f, ~0, QueryTriggerInteraction.Collide))
            if (Contactar(col)) return;
        foreach (RaycastHit hit in Physics.SphereCastAll(transform.position, 0.5f, DireccioCarrega, pas, ~0, QueryTriggerInteraction.Collide))
            if (Contactar(hit.collider)) return;
        transform.position += DireccioCarrega * pas;
    }
    private void OnTriggerEnter(Collider col)
    {
        if (preparat && sessio.PermetControl && !salut.Destruit && Fase != FaseEnemic.Retirat) Contactar(col);
    }
    private bool Contactar(Collider col)
    {
        Jugador jugador = col.GetComponentInParent<Jugador>();
        if (jugador == null) return false;
        jugador.RebreImpacte(new ImpacteCombat(danyContacte, transform.position, EquipCombat.Hostil, gameObject));
        objectes.Efecte(transform.position, new Color(1f, 0.5f, 0.15f), 1.1f, 0.35f);
        objectes.So(ObjectesCombat.SoCombat.Destruccio);
        // Esquivar amb roll també deixa passar la càrrega, però no concedeix un drop gratuït.
        Retirar(); return true;
    }
    private void Morir(SalutCombat mort)
    {
        if (Fase == FaseEnemic.Retirat || RecompensaEmesa) return;
        CanviarFase(FaseEnemic.Retirat);
        if (preparat && sessio.PermetControl && recompensaPrefab != null)
        {
            RecompensaEmesa = objectes.CrearRecompensa(recompensaPrefab, rail, transform.position) != null;
        }
    }
    public void Retirar()
    {
        if (Fase == FaseEnemic.Retirat) return;
        CanviarFase(FaseEnemic.Retirat);
        gameObject.SetActive(false); Destroy(gameObject);
    }
}
