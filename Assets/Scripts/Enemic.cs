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
    public float TempsFase => tempsFase;
    public FaseEnemic Fase { get; private set; }
    public Vector3 PuntFixat => rail!=null?rail.TransformPoint(objectiuLocal):Vector3.zero;
    public Vector3 DireccioCarrega { get; private set; }
    public int TretsEmesos { get; private set; }
    public float VelocitatActual { get; private set; }
    public bool RecompensaEmesa { get; private set; }
    private Transform rail;
    private ObjectesCombat objectes;
    private SalutCombat salut;
    private SessioPartida sessio;
    private Vector3 localInicial, objectiuLocal, posRail, velocitatRail;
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
        rail = marc; posRail=marc.position; objectes = espai; localInicial = rail.InverseTransformPoint(transform.position);
        Fase = FaseEnemic.Presentacio; preparat = true;
    }
    private void Update()
    {
        if (!preparat || !sessio.PermetControl || salut.Destruit || Fase == FaseEnemic.Retirat) return;
        if (rail == null || sessio.JugadorActual == null) { Retirar(); return; }
        velocitatRail=(rail.position-posRail)/Mathf.Max(.001f,Time.deltaTime);posRail=rail.position;
        temps += Time.deltaTime; tempsFase += Time.deltaTime;
        if (tipus == TipusEnemic.Patruller)
        {
            Vector3 local = localInicial;
            float costat=localInicial.x<0?-1:1;
            float entrada=Mathf.SmoothStep(0,1,Mathf.Clamp01(temps/0.8f));
            float creuar=Mathf.SmoothStep(0,1,Mathf.Clamp01((temps-0.8f)/(duradaPatrulla-2)));
            local.x=costat*Mathf.Lerp(4.5f,2.2f,entrada)-costat*4.4f*creuar;
            if(temps>duradaPatrulla-1)local.x-=costat*(temps-duradaPatrulla+1)*5;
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
                if (tempsFase >= 0.8f && Visible() && (tipus != TipusEnemic.Torreta || rel.z < 65f)) ComencarAvis();
                break;
            case FaseEnemic.Avis:
                if (tempsFase < tempsAvis) break;
                if(!Visible()){CanviarFase(FaseEnemic.Recarrega);break;}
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
                    if(!Visible()){CanviarFase(FaseEnemic.Recarrega);break;}
                    Vector3 origen = emissor != null ? emissor.position : transform.position;
                    objectes.Disparar(false, origen, PredirIntercepcio(origen,PuntFixat,velocitatRail,velocitatTret), EquipCombat.Hostil, gameObject, danyTret, velocitatTret);
                    objectes.So(ObjectesCombat.SoCombat.Hostil);
                    ++TretsEmesos; --tretsPendents; properTret = Time.time + 0.18f;
                    if (tretsPendents <= 0) CanviarFase(FaseEnemic.Recarrega);
                }
                break;
            case FaseEnemic.Recarrega:
                if (tempsFase >= intervalAtac && Visible()) ComencarAvis();
                break;
        }
    }
    private bool Visible()
    {
        var p=sessio.JugadorActual.Combat.cameraApuntat.WorldToViewportPoint(transform.position);
        if(!(p.z>0&&p.x>.04f&&p.x<.96f&&p.y>.06f&&p.y<.92f))return false;
        var j=sessio.JugadorActual;Vector3 origen=j.Combat.cameraApuntat.transform.position,delta=transform.position-origen;
        foreach(var hit in Physics.RaycastAll(origen,delta.normalized,Mathf.Max(0,delta.magnitude-.8f),~0,QueryTriggerInteraction.Collide))
            if(!hit.transform.IsChildOf(transform)&&!hit.transform.IsChildOf(j.transform)&&DanyCombat.Solid(hit.collider))return false;
        return true;
    }
    // Es fixa X/Y durant l'avís. Només s'anticipa la translació imposada pel raíl;
    // ni el destí ni el projectil corregeixen els moviments WASD posteriors.
    public static Vector3 PredirIntercepcio(Vector3 origen,Vector3 punt,Vector3 velocitat,float rapidesa)
    {
        Vector3 delta=punt-origen;float a=velocitat.sqrMagnitude-rapidesa*rapidesa,b=2*Vector3.Dot(delta,velocitat),c=delta.sqrMagnitude;
        float t=0;
        if(Mathf.Abs(a)<.001f){if(Mathf.Abs(b)>.001f)t=-c/b;}
        else
        {
            float d=b*b-4*a*c;
            if(d>=0){float arrel=Mathf.Sqrt(d),t1=(-b-arrel)/(2*a),t2=(-b+arrel)/(2*a);t=t1>0&&t2>0?Mathf.Min(t1,t2):Mathf.Max(t1,t2);}
        }
        return punt+velocitat*Mathf.Clamp(t,0,2);
    }
    private void ComencarAvis()
    {
        // Aquest punt no es torna a corregir fins a la pròxima ràfega/càrrega.
        objectiuLocal = rail.InverseTransformPoint(sessio.JugadorActual.transform.position);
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
