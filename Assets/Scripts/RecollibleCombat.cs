using UnityEngine;

public enum TipusRecollible { Escut, Laser, Bomba }

public sealed class RecollibleCombat : MonoBehaviour
{
    public TipusRecollible tipus;
    [Min(1)] public int quantitat = 35;
    [Min(1)] public float durada = 6f;
    [Min(0.1f)] public float radiRecollida = 0.65f;
    [HideInInspector] public int versioVisual;
    public Transform visual;
    public Color color = Color.green;
    public bool Recollit { get; private set; }
    public Vector3 PosicioLocal => rail != null ? rail.InverseTransformPoint(transform.position) : transform.position;
    private Quaternion rotacioVisual;
    private Transform rail;
    private ObjectesCombat objectes;
    private SessioPartida sessio;
    private Vector3 local, escala, origenAbsorcio;
    private float inici, absorcio;
    private readonly Collider[] propers=new Collider[48];
    private Collider colliderJugador;
    private float properControlRuta;
    private Vector2 desti;
    private bool preparat,posat,hiHaPas;
    private float tempsAproximacio,tempsEspera,retirarFins;
    public bool EsperantPas { get; private set; }
    private readonly RaycastHit[] impactes=new RaycastHit[48];
    private static readonly float[] laterals={-1.8f,-1.2f,-.6f,0,.6f,1.2f,1.8f},altures={-.8f,-.4f,0,.5f,1};
    private void Awake()
    {
        sessio = SessioPartida.Instancia;
        if (visual == null) visual = transform;
        escala = visual.localScale;rotacioVisual=visual.localRotation;
    }
    public void Preparar(Transform marc, ObjectesCombat espai, Vector3 origen)
    {
        rail = marc; objectes = espai;
        Vector3 rel = rail.InverseTransformPoint(origen);
        colliderJugador=sessio.JugadorActual.GetComponent<Collider>();
        local=new Vector3(Mathf.Clamp(rel.x,-1.9f,1.9f),Mathf.Clamp(rel.y,-0.8f,1f),12f);
        preparat=true;inici=Time.time;
        hiHaPas=IntentarTriarPas(local,out desti);
        if(hiHaPas){local.x=desti.x;local.y=desti.y;}
        posat=ColocarInicial();EsperantPas=!hiHaPas;
        visual.gameObject.SetActive(posat);
        foreach(var c in GetComponentsInChildren<Collider>(true))c.enabled=posat;
    }
    private void Update()
    {
        if (!preparat || !sessio.PermetControl || rail == null) return;
        Jugador jugador = sessio.JugadorActual;
        if (jugador == null) return;
        if (Recollit)
        {
            float t = (Time.time - absorcio) / 0.2f;
            transform.position = Vector3.Lerp(origenAbsorcio, jugador.transform.position, t);
            visual.localScale = escala * Mathf.Max(0, 1f - t);
            if (t >= 1) Destroy(gameObject);
            return;
        }
        float temps = Time.time-inici;
        if(retirarFins>0)
        {
            visual.localScale=escala*Mathf.Clamp01((retirarFins-Time.time)/.3f);
            if(Time.time>=retirarFins)Destroy(gameObject);return;
        }
        if(!posat)
        {
            tempsEspera+=Time.deltaTime;posat=ColocarInicial();visual.gameObject.SetActive(posat);
            foreach(var c in GetComponentsInChildren<Collider>(true))c.enabled=posat;
            if(!posat){if(tempsEspera>=3)Destroy(gameObject);return;}
        }
        if(EsperantPas)local=rail.InverseTransformPoint(transform.position);
        if(Time.time>=properControlRuta)
        {properControlRuta=Time.time+.15f;hiHaPas=IntentarTriarPas(local,out desti);}
        Vector3 seguent=local;
        seguent.x=Mathf.MoveTowards(local.x,desti.x,Time.deltaTime*2);
        seguent.y=Mathf.MoveTowards(local.y,desti.y,Time.deltaTime*2);
        seguent.z-=16f/Mathf.Max(1,durada)*Time.deltaTime;
        Physics.SyncTransforms();
        bool moure=hiHaPas&&TransicioLliure(transform.position,rail.TransformPoint(seguent));
        EsperantPas=!moure;
        if(moure)
        {
            tempsAproximacio+=Time.deltaTime;local=seguent;
            transform.SetPositionAndRotation(rail.TransformPoint(local),rail.rotation);
        }
        else tempsEspera+=Time.deltaTime; // espera al món, no travessa el marc quan avança el raíl.
        if(tempsEspera>=3||tempsAproximacio>=durada||local.z< -4)
        {retirarFins=Time.time+.3f;foreach(var c in GetComponentsInChildren<Collider>())c.enabled=false;return;}
        visual.localRotation=rotacioVisual*Quaternion.Euler(0,versioVisual>0?Mathf.Sin(temps*.8f)*25:0,temps*60);
        visual.localScale=escala*(1+Mathf.Sin(temps*(EsperantPas?9:5))*(EsperantPas?.14f:.08f));
        Vector3 proper=colliderJugador.ClosestPoint(transform.position);
        if(Vector3.Distance(proper,transform.position)<=radiRecollida)IntentarRecollir(jugador);
    }
    private bool ColocarInicial()
    {
        if(PuntLliure(rail.TransformPoint(local)))
        {transform.SetPositionAndRotation(rail.TransformPoint(local),rail.rotation);return true;}
        foreach(float z in new[]{12f,16f,20f})foreach(float x in laterals)foreach(float y in altures)
        {
            Vector3 p=new Vector3(x,y,z);if(!PuntLliure(rail.TransformPoint(p)))continue;
            local=p;transform.SetPositionAndRotation(rail.TransformPoint(local),rail.rotation);return true;
        }
        return false;
    }
    private bool IntentarTriarPas(Vector3 punt,out Vector2 resultat)
    {
        Vector2 preferit=new Vector2(punt.x,punt.y);resultat=preferit;
        if(Lliure(punt))return true;
        float millor=float.PositiveInfinity;bool trobat=false;
        foreach(float x in laterals)foreach(float y in altures)
        {
            Vector2 c=new Vector2(x,y);float cost=(c-preferit).sqrMagnitude;
            if(cost>=millor||!Lliure(new Vector3(x,y,punt.z)))continue;
            millor=cost;resultat=c;trobat=true;
        }
        return trobat;
    }
    private static bool Perill(Collider c)=>c.GetComponentInParent<ZonaDany>()!=null||c.GetComponentInParent<DestrueixPont>()!=null;
    private bool Lliure(Vector3 punt)
    {
        float fi=Mathf.Max(0,punt.z);
        int n=Physics.OverlapBoxNonAlloc(rail.TransformPoint(new Vector3(punt.x,punt.y,(fi-2)*.5f)),
            new Vector3(.6f,.6f,(fi+2)*.5f+.45f),propers,rail.rotation,~0,QueryTriggerInteraction.Collide);
        for(int i=0;i<n;i++)if(Perill(propers[i]))return false;
        return n<propers.Length;
    }
    private bool PuntLliure(Vector3 p)
    {
        int n=Physics.OverlapSphereNonAlloc(p,.4f,propers,~0,QueryTriggerInteraction.Collide);
        for(int i=0;i<n;i++)if(Perill(propers[i]))return false;return n<propers.Length;
    }
    private bool TransicioLliure(Vector3 a,Vector3 b)
    {
        if(!PuntLliure(a)||!PuntLliure(b))return false;
        Vector3 d=b-a;if(d.sqrMagnitude<.000001f)return true;
        int n=Physics.SphereCastNonAlloc(a,.4f,d.normalized,impactes,d.magnitude,~0,QueryTriggerInteraction.Collide);
        for(int i=0;i<n;i++)if(Perill(impactes[i].collider))return false;return n<impactes.Length;
    }
    private void OnTriggerEnter(Collider col)
    {
        Jugador jugador = col.GetComponentInParent<Jugador>();
        if (jugador != null) IntentarRecollir(jugador);
    }
    public bool IntentarRecollir(Jugador jugador)
    {
        if (!preparat || !posat || retirarFins>0 || Recollit || !sessio.PermetControl || jugador != sessio.JugadorActual || jugador.escut <= 0) return false;
        Recollit = true; absorcio = Time.time; origenAbsorcio = transform.position;
        foreach (Collider col in GetComponentsInChildren<Collider>()) col.enabled = false;
        string text;
        switch (tipus)
        {
            case TipusRecollible.Escut:
                int abans = jugador.escut;
                jugador.RecuperarEscut(quantitat);
                text = jugador.escut > abans ? "ESCUT +" + (jugador.escut - abans) : "ESCUT AL MÀXIM";
                break;
            case TipusRecollible.Laser:
                text = jugador.Combat.MillorarLaser() ? "LÀSER DOBLE" : "LÀSER JA MILLORAT";
                break;
            default:
                int bombes = sessio.Estat.Bombes;
                jugador.Combat.ReposarBombes(quantitat);
                text = sessio.Estat.Bombes > bombes ? "BOMBA +" + (sessio.Estat.Bombes - bombes) : "BOMBES AL MÀXIM";
                break;
        }
        // També es consumeix al màxim: una sola resposta, sense acumular beneficis.
        objectes.ComptarRecollida();
        objectes.Efecte(transform.position, color, 0.75f, 0.25f);
        objectes.So(tipus == TipusRecollible.Escut ? ObjectesCombat.SoCombat.Escut
            : tipus == TipusRecollible.Laser ? ObjectesCombat.SoCombat.Recollida : ObjectesCombat.SoCombat.Municio);
        sessio.MostrarAvis(text, color);
        return true;
    }
}
