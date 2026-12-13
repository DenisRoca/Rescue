using UnityEngine;

public enum FaseBoss { Entrada, AvisRafega, Rafega, Descans, AvisBarrido, Barrido, Destruccio, Finalitzat }

[RequireComponent(typeof(SalutCombat))]
public sealed class BossFinal : MonoBehaviour
{
    public Transform visual, nucli, emissorEsquerre, emissorDret, amic, capsula;
    // Dades antigues conservades només per a la migració limitada del prefab.
    [HideInInspector] public BoxCollider feixEsquerre, feixDret;
    public FeixBoss feix;
    public LineRenderer avis;
    [HideInInspector] public VisualEscombrat visualEscombrat;
    [Min(0.5f)] public float tempsEntrada = 1.6f, tempsAvisRafega = 0.9f, tempsAvisBarrido = 1.25f, tempsBarrido = 1.8f;
    [Min(1)] public int danyRafega = 15, danyBarrido = 18;
    public SalutCombat Salut { get; private set; }
    public FaseBoss Fase { get; private set; }
    public bool Enrabiat => Salut.Vida <= Salut.vidaMaxima / 2;
    public float AlturaFeix { get; private set; }
    public float XFeix { get; private set; }
    public Vector3 PuntFixat { get; private set; }
    public int TretsEmesos { get; private set; }
    public int BarridosCompletats { get; private set; }
    private SessioPartida sessio;
    private ObjectesCombat objectes;
    private Transform marc;
    private Material materialNucli;
    private float temps, tempsFase, properTret, properEfecte;
    private int tretsPendents, sentit = 1, passadesPendents;
    private Transform emissorFeix;
    private bool properBarrido, estavaPausat;
    private Vector3 escalaNucli;

    private void Awake()
    {
        Salut = GetComponent<SalutCombat>(); Salut.AdmetDany = false;
        sessio = SessioPartida.Instancia; objectes = FindAnyObjectByType<ObjectesCombat>();
        marc = transform.parent;
        materialNucli = nucli.GetComponent<Renderer>().material;
        escalaNucli = nucli.localScale;
        Fase = FaseBoss.Entrada;
        CessarAtacs();
    }
    private void OnEnable() { if (Salut == null) Salut = GetComponent<SalutCombat>(); Salut.Mort += Morir; if (sessio != null) sessio.EstatCanviat += CanviEstat; }
    private void OnDisable() { CessarAtacs(); if (Salut != null) Salut.Mort -= Morir; if (sessio != null) { sessio.EstatCanviat -= CanviEstat; sessio.RetirarBoss(this); } }
    private void Start()
    {
        if (feix == null) { Debug.LogError("OVNI sense FeixBoss integrat.", this); enabled = false; return; }
        sessio.RegistrarBoss(this);
    }
    private void CanviEstat()
    {
        bool continuar = estavaPausat && sessio.PermetControl;
        estavaPausat = sessio.Estat.Fase == FasePartida.Pausa;
        if (continuar && (Fase == FaseBoss.AvisBarrido || Fase == FaseBoss.Barrido))
        {
            // Reprendre dona de nou l'avís complet, sense regalar un altre impacte al mateix passe.
            XFeix = -2.5f * sentit; CanviarFase(FaseBoss.AvisBarrido);
            objectes.So(ObjectesCombat.SoCombat.Avis);
            sessio.MostrarAvis("FEIX CARREGANT · CANVIA D'ALTURA", new Color(1, .72f, .18f), tempsAvisBarrido);
        }
        else if (!sessio.PermetControl && !estavaPausat) CessarAtacs();
    }
    private void Update()
    {
        if (Fase == FaseBoss.Destruccio) { ActualitzarRescat(); return; }
        if (!sessio.PermetControl || Salut.Destruit || sessio.JugadorActual == null) return;
        temps += Time.deltaTime; tempsFase += Time.deltaTime;
        transform.localPosition = new Vector3(Mathf.Sin(temps * 0.42f), Mathf.Sin(temps * 0.65f) * 0.25f,
            Fase == FaseBoss.Entrada ? Mathf.Lerp(65, 32, Mathf.SmoothStep(0, 1, tempsFase / tempsEntrada)) : 32);
        if (visual != null) visual.localRotation = Quaternion.Euler(0, Mathf.Sin(temps * 0.6f) * 8, Mathf.Sin(temps * 0.8f) * 3);
        nucli.localScale = escalaNucli * (1f + Mathf.Sin(temps * 5) * 0.05f);
        materialNucli.SetColor("_BaseColor", Salut.EnImpacte ? Color.white : Salut.AdmetDany ? new Color(0.1f, 0.95f, 1f) : new Color(1f, 0.25f, 0.15f));
        if (avis.enabled) { avis.SetPosition(0, nucli.position); avis.SetPosition(1, PuntFixat); }
        switch (Fase)
        {
            case FaseBoss.Entrada:
                if (tempsFase >= tempsEntrada) ComencarRafega();
                break;
            case FaseBoss.AvisRafega:
                if (tempsFase >= tempsAvisRafega)
                {
                    tretsPendents = Enrabiat ? 5 : 3; properTret = Time.time;
                    CanviarFase(FaseBoss.Rafega);
                }
                break;
            case FaseBoss.Rafega:
                if (Time.time >= properTret)
                {
                    Transform emissor = tretsPendents % 2 == 0 ? emissorEsquerre : emissorDret;
                    Vector3 desti = PuntFixat + marc.right * ((tretsPendents % 3 - 1) * 0.4f);
                    objectes.Disparar(false, emissor.position, desti, EquipCombat.Hostil, gameObject, danyRafega, 28);
                    objectes.So(ObjectesCombat.SoCombat.Hostil);
                    ++TretsEmesos; --tretsPendents; properTret = Time.time + (Enrabiat ? 0.16f : 0.2f);
                    if (tretsPendents == 0) { properBarrido = true; CanviarFase(FaseBoss.Descans); }
                }
                break;
            case FaseBoss.Descans:
                if (tempsFase >= (Enrabiat ? 1.3f : 1.6f))
                {
                    if (properBarrido)
                    {
                        passadesPendents = Enrabiat ? 2 : 1;
                        ComencarFeix();
                    }
                    else ComencarRafega();
                }
                break;
            case FaseBoss.AvisBarrido:
                ActualitzarFeix(false);
                if (tempsFase >= tempsAvisBarrido)
                { CanviarFase(FaseBoss.Barrido); objectes.So(ObjectesCombat.SoCombat.Feix); }
                break;
            case FaseBoss.Barrido:
                XFeix = Mathf.Lerp(-2.5f, 2.5f, Mathf.Clamp01(tempsFase / tempsBarrido)) * sentit;
                ActualitzarFeix(true);
                if (tempsFase >= tempsBarrido)
                {
                    ++BarridosCompletats;
                    if (--passadesPendents > 0) ComencarFeix();
                    else { properBarrido = false; CanviarFase(FaseBoss.Descans); }
                }
                break;
        }
    }
    private void ComencarRafega()
    {
        PuntFixat = sessio.JugadorActual.transform.position;
        CanviarFase(FaseBoss.AvisRafega);
        objectes.So(ObjectesCombat.SoCombat.Avis);
        sessio.MostrarAvis("RÀFEGA DIRIGIDA · MOU-TE DESPRÉS DE L'AVÍS", Color.cyan, 1.5f);
    }
    private void ComencarFeix()
    {
        sentit = -sentit; XFeix = -2.5f * sentit;
        AlturaFeix = Mathf.Clamp(sessio.JugadorActual.transform.localPosition.y, -1.4f, 1.4f);
        emissorFeix = sentit > 0 ? emissorEsquerre : emissorDret;
        feix.IniciarPassada(); CanviarFase(FaseBoss.AvisBarrido);
        objectes.So(ObjectesCombat.SoCombat.Avis);
        sessio.MostrarAvis("FEIX CARREGANT · CANVIA D'ALTURA", new Color(1, .72f, .18f), tempsAvisBarrido);
    }
    private void CanviarFase(FaseBoss fase)
    {
        Fase = fase; tempsFase = 0;
        CessarAtacs();
        avis.enabled = fase == FaseBoss.AvisRafega;
        Salut.AdmetDany = fase == FaseBoss.AvisRafega || fase == FaseBoss.Rafega || fase == FaseBoss.Descans;
        if (fase == FaseBoss.AvisBarrido || fase == FaseBoss.Barrido) ActualitzarFeix(fase == FaseBoss.Barrido);
    }
    private void ActualitzarFeix(bool actiu)
    {
        feix.Presentar(emissorFeix.position, marc.TransformPoint(new Vector3(XFeix, AlturaFeix, -.6f)),
            marc, AlturaFeix, actiu, Mathf.Clamp01(tempsFase / tempsAvisBarrido));
    }
    private void FixedUpdate()
    {
        if (Fase != FaseBoss.Barrido || !sessio.PermetControl || sessio.JugadorActual == null) return;
        Physics.SyncTransforms(); feix.IntentarImpacte(sessio.JugadorActual, danyBarrido, gameObject);
    }
    public void CessarAtacs()
    {
        if (avis != null) avis.enabled = false;
        if (feix != null) feix.Ocultar();
        if (feixEsquerre != null) feixEsquerre.gameObject.SetActive(false);
        if (feixDret != null) feixDret.gameObject.SetActive(false);
        if(visualEscombrat!=null)visualEscombrat.Ocultar();
    }
    private void Morir(SalutCombat salut)
    {
        if (!sessio.FinalitzarBoss(this)) return;
        Fase = FaseBoss.Destruccio; tempsFase = 0; properEfecte = 0;
        if (capsula != null) capsula.gameObject.SetActive(false);
    }
    private void ActualitzarRescat()
    {
        if (sessio.Estat.Fase != FasePartida.Rescat || sessio.BossActual != this) return;
        tempsFase += Time.deltaTime;
        if (tempsFase < 0.65f)
        {
            if (tempsFase >= properEfecte)
            {
                objectes.Efecte(transform.position + marc.right * Mathf.Sin(tempsFase * 15) * 3, new Color(1, 0.4f, 0.1f), 3f, 0.5f);
                objectes.So(ObjectesCombat.SoCombat.Destruccio); properEfecte += 0.25f;
            }
        }
    }
    public void PresentarAmicRescatat()
    {
        if (!Salut.Destruit || sessio.BossActual != this || sessio.Estat.Fase != FasePartida.Victoria) return;
        visual.gameObject.SetActive(false); nucli.gameObject.SetActive(false);
        Vector3 suport = sessio.JugadorActual.transform.position + marc.forward * 4.2f - marc.up * 0.45f;
        capsula.SetPositionAndRotation(suport, marc.rotation); capsula.gameObject.SetActive(true);
        amic.SetPositionAndRotation(suport + marc.up * 0.16f, marc.rotation * Quaternion.Euler(0, 180, 0));
        amic.gameObject.SetActive(true); amic.GetComponent<PersonaHistoria>().Posar(GestPersona.Saludar, 0);
    }
    private void OnDestroy() { if (materialNucli != null) Destroy(materialNucli); }
}
