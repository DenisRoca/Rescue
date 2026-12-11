using UnityEngine;

public enum TipusRecollible { Escut, Laser, Bomba }

public sealed class RecollibleCombat : MonoBehaviour
{
    public TipusRecollible tipus;
    [Min(1)] public int quantitat = 35;
    [Min(1)] public float durada = 6f;
    [Min(0.1f)] public float radiRecollida = 0.65f;
    public Transform visual;
    public Color color = Color.green;
    public bool Recollit { get; private set; }
    public Vector3 PosicioLocal => rail != null ? rail.InverseTransformPoint(transform.position) : transform.position;
    private Transform rail;
    private ObjectesCombat objectes;
    private SessioPartida sessio;
    private Vector3 local, escala, origenAbsorcio;
    private float inici, absorcio;
    private readonly Collider[] propers=new Collider[48];
    private Collider colliderJugador;
    private float properControlRuta;
    private Vector2 desti;
    private bool preparat;
    private void Awake()
    {
        sessio = SessioPartida.Instancia;
        if (visual == null) visual = transform;
        escala = visual.localScale;
    }
    public void Preparar(Transform marc, ObjectesCombat espai, Vector3 origen)
    {
        rail = marc; objectes = espai;
        Vector3 rel = rail.InverseTransformPoint(origen);
        colliderJugador=sessio.JugadorActual.GetComponent<Collider>();
        local=new Vector3(Mathf.Clamp(rel.x,-1.9f,1.9f),Mathf.Clamp(rel.y,-0.8f,1f),12f);
        desti=TriarPas(local);local.x=desti.x;local.y=desti.y;
        transform.SetPositionAndRotation(rail.TransformPoint(local), rail.rotation);
        inici = Time.time; preparat = true;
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
        float temps = Time.time - inici;
        if (temps >= durada) { Destroy(gameObject); return; }
        local.z = Mathf.Lerp(12f, -4f, temps / durada);
        if(local.z>4&&Time.time>=properControlRuta){properControlRuta=Time.time+0.25f;desti=TriarPas(local);}
        local.x=Mathf.MoveTowards(local.x,desti.x,Time.deltaTime*2);
        local.y=Mathf.MoveTowards(local.y,desti.y,Time.deltaTime*2);
        transform.SetPositionAndRotation(rail.TransformPoint(local), rail.rotation);
        visual.localRotation = Quaternion.Euler(0, 0, temps * 60f);
        visual.localScale = escala * (1f + Mathf.Sin(temps * 5f) * 0.08f);
        Physics.SyncTransforms();
        Vector3 proper = colliderJugador.ClosestPoint(transform.position);
        if (Vector3.Distance(proper, transform.position) <= radiRecollida) IntentarRecollir(jugador);
    }
    private Vector2 TriarPas(Vector3 punt)
    {
        Vector2 preferit=new Vector2(punt.x,punt.y);
        if(Lliure(punt))return preferit;
        Vector2[] candidats={new Vector2(-1.9f,1.05f),new Vector2(1.9f,1.05f),new Vector2(0,1.05f),new Vector2(-1.9f,-0.8f),new Vector2(1.9f,-0.8f)};
        float millor=float.PositiveInfinity;Vector2 resultat=preferit;
        foreach(var c in candidats)
        {
            float cost=(c-preferit).sqrMagnitude;
            if(cost<millor&&Lliure(new Vector3(c.x,c.y,punt.z))){millor=cost;resultat=c;}
        }
        return resultat;
    }
    private bool Lliure(Vector3 punt)
    {
        int n=Physics.OverlapBoxNonAlloc(rail.TransformPoint(punt-Vector3.forward*2),new Vector3(0.65f,0.6f,3.8f),propers,rail.rotation,~0,QueryTriggerInteraction.Collide);
        for(int i=0;i<n;i++)if(propers[i].GetComponentInParent<ZonaDany>()!=null||propers[i].GetComponentInParent<DestrueixPont>()!=null)return false;
        return n<propers.Length;
    }
    private void OnTriggerEnter(Collider col)
    {
        Jugador jugador = col.GetComponentInParent<Jugador>();
        if (jugador != null) IntentarRecollir(jugador);
    }
    public bool IntentarRecollir(Jugador jugador)
    {
        if (!preparat || Recollit || !sessio.PermetControl || jugador != sessio.JugadorActual || jugador.escut <= 0) return false;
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
