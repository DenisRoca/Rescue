using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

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
    private SplineContainer cami;private SplineAnimate animacio;
    private float puntCami,mostraRail,longitud,limitVida,tempsProper;
    private float DistanciaCami => cami!=null&&animacio!=null&&animacio.enabled&&animacio.IsPlaying?(puntCami-animacio.NormalizedTime)*longitud+offsetCami.z:local.z;private Vector3 offsetCami;
    private float inici, absorcio;
    private readonly Collider[] propers=new Collider[48];
    private Collider colliderJugador;
    private float properControlRuta;
    private Vector2 desti;
    private bool preparat,posat,hiHaPas;
    private float tempsEspera,retirarFins;
    public bool EsperantPas { get; private set; }
    private readonly RaycastHit[] impactes=new RaycastHit[48];
    private static readonly float[] laterals={-1.8f,-1.2f,-.6f,0,.6f,1.2f,1.8f},altures={-.8f,-.4f,0,.5f,1};
    private TMPro.TMP_Text etiqueta;
    private void LateUpdate()
    {
        if (etiqueta == null || rail == null) return;
        float z = local.z;
        float visibilitat = Mathf.Min(Mathf.InverseLerp(4,9,z),Mathf.InverseLerp(32,21,z));
        etiqueta.alpha = Recollit ? 0 : visibilitat;
    }
    private void Awake()
    {
        sessio = SessioPartida.Instancia;
        etiqueta = GetComponentInChildren<TMPro.TMP_Text>();
        if (visual == null) visual = transform;
        escala = visual.localScale;rotacioVisual=visual.localRotation;
    }
    public void Preparar(Transform marc, ObjectesCombat espai, Vector3 origen)
    {
        rail = marc; objectes = espai;
        colliderJugador=sessio.JugadorActual.GetComponent<Collider>();
        transform.SetPositionAndRotation(origen,rail.rotation);local=rail.InverseTransformPoint(origen);
        var seq=FindAnyObjectByType<SequenciaRiu>();cami=seq!=null?seq.riu.cami:null;animacio=seq!=null?seq.Rail:null;
        longitud=cami!=null?cami.CalculateLength():1;
        if(cami!=null)
        {
            SplineUtility.GetNearestPoint(cami.Spline,(float3)cami.transform.InverseTransformPoint(origen),out float3 _,out puntCami);
            offsetCami=Quaternion.Inverse(RotacioCami(puntCami))*(origen-(Vector3)cami.EvaluatePosition(puntCami));
        }
        mostraRail=animacio!=null?animacio.NormalizedTime:0;
        float velocitat=seq!=null?seq.VelocitatRail:0;
        limitVida=Mathf.Clamp(Mathf.Max(durada,Mathf.Max(0,Mathf.Max(local.z,DistanciaCami))/Mathf.Max(5,velocitat)+8),8,30);
        preparat=posat=true;inici=Time.time;hiHaPas=true;
    }
    private Quaternion RotacioCami(float t)
    {
        Vector3 d=cami.EvaluateTangent(t),up=cami.EvaluateUpVector(t);
        return d.sqrMagnitude>.00001f?Quaternion.LookRotation(d,up):rail.rotation;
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
        local=rail.InverseTransformPoint(transform.position);
        if(DistanciaCami<18)tempsProper+=Time.deltaTime;
        if(Time.time>=properControlRuta)
        {properControlRuta=Time.time+.15f;hiHaPas=IntentarTriarPas(local,out desti);}
        Vector3 seguent=transform.position;float nouPunt=puntCami;
        Vector3 nouOffset=offsetCami;
        if(cami!=null&&animacio!=null&&animacio.enabled&&animacio.IsPlaying)
        {
            // Lluny: restes ancorades al recorregut. A prop: deriva suau i finestra de recollida limitada.
            float deltaRail=animacio.NormalizedTime-mostraRail;
            float seguir=Mathf.SmoothStep(0,.96f,Mathf.InverseLerp(30,18,DistanciaCami));
            nouPunt=Mathf.Clamp01(puntCami+Mathf.Max(0,deltaRail)*seguir-12*Time.deltaTime/Mathf.Max(1,longitud));
            Vector2 objectiu=new Vector2(Mathf.Clamp(offsetCami.x,-1.8f,1.8f),Mathf.Clamp(offsetCami.y,-.8f,1));
            if(DistanciaCami<24&&local.z<24&&hiHaPas)
            {
                Vector3 franja=rail.TransformPoint(new Vector3(desti.x,desti.y,local.z));
                Vector3 offsetDesti=Quaternion.Inverse(RotacioCami(nouPunt))*(franja-(Vector3)cami.EvaluatePosition(nouPunt));
                objectiu=new Vector2(Mathf.Clamp(offsetDesti.x,-2.2f,2.2f),Mathf.Clamp(offsetDesti.y,-1.2f,1.2f));
            }
            nouOffset.x=Mathf.MoveTowards(offsetCami.x,objectiu.x,Time.deltaTime*2);
            nouOffset.y=Mathf.MoveTowards(offsetCami.y,objectiu.y,Time.deltaTime*2);
            seguent=(Vector3)cami.EvaluatePosition(nouPunt)+RotacioCami(nouPunt)*nouOffset;
        }
        else
        {
            Vector3 rel=local;rel.x=Mathf.MoveTowards(rel.x,desti.x,Time.deltaTime*2);rel.y=Mathf.MoveTowards(rel.y,desti.y,Time.deltaTime*2);
            rel.z-=2.5f*Time.deltaTime;seguent=rail.TransformPoint(rel);
        }
        mostraRail=animacio!=null?animacio.NormalizedTime:0;
        Physics.SyncTransforms();bool moure=temps>.12f&&hiHaPas&&TransicioLliure(transform.position,seguent);
        EsperantPas=temps>.12f&&!moure;
        if(moure)
        {
            puntCami=nouPunt;offsetCami=nouOffset;
            transform.SetPositionAndRotation(seguent,cami!=null?RotacioCami(puntCami):rail.rotation);
        }
        else if(EsperantPas)tempsEspera+=Time.deltaTime;
        local=rail.InverseTransformPoint(transform.position);
        if(tempsEspera>=3||temps>=limitVida||tempsProper>=7||DistanciaCami< -4)
        {retirarFins=Time.time+.3f;foreach(var c in GetComponentsInChildren<Collider>())c.enabled=false;return;}
        visual.localRotation=rotacioVisual*Quaternion.Euler(0,versioVisual>0?Mathf.Sin(temps*.8f)*25:0,temps*60);
        visual.localScale=escala*(1+Mathf.Sin(temps*(EsperantPas?9:5))*(EsperantPas?.14f:.08f));
        Vector3 proper=colliderJugador.ClosestPoint(transform.position);
        if(Vector3.Distance(proper,transform.position)<=radiRecollida)IntentarRecollir(jugador);
    }
    private bool IntentarTriarPas(Vector3 punt,out Vector2 resultat)
    {
        Vector2 preferit=new Vector2(Mathf.Clamp(punt.x,-1.8f,1.8f),Mathf.Clamp(punt.y,-.8f,1));resultat=preferit;
        if(DistanciaCami>24||punt.z>24)return PuntLliure(transform.position);
        if(Lliure(new Vector3(preferit.x,preferit.y,punt.z)))return true;
        float millor=float.PositiveInfinity;bool trobat=false;
        foreach(float x in laterals)foreach(float y in altures)
        {
            Vector2 c=new Vector2(x,y);float cost=(c-preferit).sqrMagnitude;
            if(cost>=millor||!Lliure(new Vector3(x,y,punt.z)))continue;
            millor=cost;resultat=c;trobat=true;
        }
        return trobat;
    }
    private bool Perill(Collider c)=>!c.transform.IsChildOf(transform)&&c.GetComponentInParent<Jugador>()==null&&(c.GetComponentInParent<ZonaDany>()!=null||c.GetComponentInParent<DestrueixPont>()!=null||!c.isTrigger&&DanyCombat.Receptor(c)==null);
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
        if(colliderJugador==null||Vector3.Distance(colliderJugador.ClosestPoint(transform.position),transform.position)>radiRecollida)return false;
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
        sessio.MostrarPremi(text, color);
        return true;
    }
}
