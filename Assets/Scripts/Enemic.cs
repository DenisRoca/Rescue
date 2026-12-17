using UnityEngine;
using System.Collections.Generic;

public enum TipusEnemic { Torreta, Patruller, Embestidor }
public enum FaseEnemic { Presentacio, Avis, Rafega, Recarrega, Carrega, Retirat }

[RequireComponent(typeof(SalutCombat))]
public sealed class Enemic : MonoBehaviour
{
    [HideInInspector] public int versioAfinacio;
    [HideInInspector] public int versioModelVol;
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
    public Vector3 PuntTretPrevist => PreveurePunt(emissor.position,tipus==TipusEnemic.Embestidor);
    public Transform MarcRail => rail;
    public Vector3 DireccioCarrega { get; private set; }
    public int TretsEmesos { get; private set; }
    public float VelocitatActual { get; private set; }
    public bool RecompensaEmesa { get; private set; }
    private Transform rail;
    private ObjectesCombat objectes;
    private SalutCombat salut;
    private SessioPartida sessio;
    private Vector3 localInicial, objectiuLocal, velocitatRail;
    private float temps, tempsFase, properTret;
    private int tretsPendents;
    private bool preparat,entradaSpline;
    private Matrix4x4 matriuMostra;
    private float tempsMostra,tempsVisible,properControlVisibilitat;
    private bool visibleAnterior;
    private MeshRenderer[] oclusors;
    private static readonly Dictionary<Mesh,(Vector3[] v,int[] t)> mallesOclusio=new Dictionary<Mesh,(Vector3[],int[])>();
    private SequenciaRiu sequencia;

    private void Awake()
    {
        salut = GetComponent<SalutCombat>(); sessio = SessioPartida.Instancia;
        if (avis != null) avis.gameObject.SetActive(false);
        if (trajectoria != null) trajectoria.enabled = false;
    }
    private void OnEnable() { if (salut == null) salut = GetComponent<SalutCombat>(); salut.Mort += Morir; }
    private void OnDisable() { if (salut != null) salut.Mort -= Morir; }
    public void Preparar(Transform marc, ObjectesCombat espai, Vector3? entradaCami=null)
    {
        rail = marc; objectes = espai; localInicial = entradaCami??rail.InverseTransformPoint(transform.position);entradaSpline=entradaCami.HasValue;
        matriuMostra=rail.localToWorldMatrix;tempsMostra=0;
        sequencia=FindAnyObjectByType<SequenciaRiu>();
        oclusors=FindAnyObjectByType<CreaRiu>().GetComponentsInChildren<MeshRenderer>(true);
        foreach(var r in oclusors)
        {
            var f=r.GetComponent<MeshFilter>();var m=f!=null?f.sharedMesh:null;
            if(m!=null&&m.isReadable&&!mallesOclusio.ContainsKey(m))mallesOclusio.Add(m,(m.vertices,m.triangles));
        }
        Fase = FaseEnemic.Presentacio; preparat = true;
    }
    private void SituarEntrada(Vector3 local)
    {
        if(entradaSpline&&sequencia!=null&&sequencia.RailActiu)
        {
            float segons=local.z/Mathf.Max(1,sequencia.VelocitatRail);
            transform.SetPositionAndRotation(sequencia.PuntFutur(new Vector3(local.x,local.y,0),segons),sequencia.RotacioFutura(segons));
        }
        else transform.SetPositionAndRotation(rail.TransformPoint(local),rail.rotation);
    }
    private void Update()
    {
        if (!preparat || !sessio.PermetControl || salut.Destruit || Fase == FaseEnemic.Retirat) return;
        if (rail == null || sessio.JugadorActual == null) { Retirar(); return; }
        tempsMostra+=Time.deltaTime;
        if(tempsMostra>=1f/120f)
        {
            velocitatRail=VelocitatDesplacament(rail.TransformPoint(objectiuLocal)-matriuMostra.MultiplyPoint3x4(objectiuLocal),tempsMostra);
            matriuMostra=rail.localToWorldMatrix;tempsMostra=0;
        }
        bool pas=sequencia!=null&&sequencia.PasProxim;
        if(pas&&(Fase==FaseEnemic.Avis||Fase==FaseEnemic.Rafega))CanviarFase(FaseEnemic.Recarrega);
        tempsVisible=Visible()?tempsVisible+Time.deltaTime:0;
        temps += Time.deltaTime; tempsFase += Time.deltaTime;
        if (tipus == TipusEnemic.Patruller)
        {
            Vector3 local = localInicial;
            local.z=Mathf.Lerp(localInicial.z,Mathf.Min(localInicial.z,28f),Mathf.SmoothStep(0,1,Mathf.Clamp01(temps/2.5f)));
            float costat=localInicial.x<0?-1:1;
            float entrada=Mathf.SmoothStep(0,1,Mathf.Clamp01(temps/0.8f));
            float creuar=Mathf.SmoothStep(0,1,Mathf.Clamp01((temps-0.8f)/(duradaPatrulla-2)));
            local.x=costat*Mathf.Lerp(4.5f,2.2f,entrada)-costat*4.4f*creuar;
            local.y += Mathf.Sin(temps * 1.7f) * 0.25f;
            SituarEntrada(local);
            if (visual != null) visual.localRotation = Quaternion.Euler(0, 0, Mathf.Cos(temps * 1.35f) * 15f);
            float sortida = temps - duradaPatrulla + 1;
            if (sortida > 0)
            {
                if (temps >= duradaPatrulla) { Retirar(); return; }
                if (Fase != FaseEnemic.Recarrega) CanviarFase(FaseEnemic.Recarrega);
                var cam = sessio.JugadorActual.Combat.cameraApuntat;
                var punt = cam.WorldToViewportPoint(transform.position);
                punt.x = costat > 0 ? -.18f : 1.18f;
                transform.position = Vector3.Lerp(transform.position, cam.ViewportToWorldPoint(punt),
                    Mathf.SmoothStep(0, 1, sortida));
                return;
            }
        }
        else if (tipus == TipusEnemic.Embestidor && Fase != FaseEnemic.Carrega)
        {
            if (Fase == FaseEnemic.Presentacio)
            {
                Vector3 jugador = rail.InverseTransformPoint(sessio.JugadorActual.transform.position);
                localInicial.x = Mathf.MoveTowards(localInicial.x, jugador.x, Time.deltaTime * 1.8f);
                localInicial.y = Mathf.MoveTowards(localInicial.y, jugador.y, Time.deltaTime * 1.8f);
            }
            Vector3 local=localInicial;local.z=Mathf.Lerp(localInicial.z,Mathf.Min(localInicial.z,34f),Mathf.SmoothStep(0,1,Mathf.Clamp01(temps/2.5f)));
            SituarEntrada(local);
        }
        Vector3 rel = rail.InverseTransformPoint(transform.position);
        if ((rel.z < -10f && (tipus == TipusEnemic.Torreta || Fase == FaseEnemic.Carrega)) || (Fase == FaseEnemic.Carrega && Mathf.Abs(rel.x) > 20f) || temps > 16f) { Retirar(); return; }
        switch (Fase)
        {
            case FaseEnemic.Presentacio:
                if (!pas && tempsVisible >= .65f && (tipus != TipusEnemic.Torreta || rel.z < 90f)) ComencarAvis();
                break;
            case FaseEnemic.Avis:
                if (tempsFase < tempsAvis) break;
                if(!Visible(true)){CanviarFase(FaseEnemic.Recarrega);break;}
                if (tipus == TipusEnemic.Embestidor)
                {
                    DireccioCarrega = (PreveurePunt(transform.position,true) - transform.position).normalized;
                    transform.rotation = Quaternion.LookRotation(-DireccioCarrega, rail.up);
                    CanviarFase(FaseEnemic.Carrega);
                }
                else { tretsPendents = tipus == TipusEnemic.Patruller ? 3 : 1; properTret = Time.time; CanviarFase(FaseEnemic.Rafega); }
                break;
            case FaseEnemic.Rafega:
                if (Time.time >= properTret)
                {
                    if(!Visible(true)){CanviarFase(FaseEnemic.Recarrega);break;}
                    Vector3 origen = emissor != null ? emissor.position : transform.position;
                    objectes.Disparar(false, origen, PreveurePunt(origen,false), EquipCombat.Hostil, gameObject, danyTret, velocitatTret);
                    objectes.So(ObjectesCombat.SoCombat.Hostil);
                    ++TretsEmesos; --tretsPendents; properTret = Time.time + 0.18f;
                    if (tretsPendents <= 0) CanviarFase(FaseEnemic.Recarrega);
                }
                break;
            case FaseEnemic.Recarrega:
                if (!pas && tempsFase >= intervalAtac && Visible()) ComencarAvis();
                break;
        }
    }
    private Vector3 PreveurePunt(Vector3 origen,bool carrega)
    {
        if(sequencia==null||!sequencia.RailActiu)return PredirIntercepcio(origen,PuntFixat,velocitatRail,carrega?velocitatCarrega:velocitatTret);
        Vector3 punt=PuntFixat;
        // Iteració acotada de temps de vol sobre la spline real. El WASD fixat no es torna a mostrejar.
        for(int i=0;i<8;i++)
        {
            float distancia=Vector3.Distance(origen,punt),t;
            if(carrega)
            {
                float a=Mathf.Max(1,acceleracioCarrega),v=Mathf.Max(1,velocitatCarrega),d=v*v/(2*a);
                t=distancia<=d?Mathf.Sqrt(2*distancia/a):v/a+(distancia-d)/v;
            }
            else t=distancia/Mathf.Max(1,velocitatTret);
            punt=sequencia.PuntFutur(objectiuLocal,Mathf.Clamp(t,0,2));
        }
        return punt;
    }
    public static Vector3 VelocitatDesplacament(Vector3 delta,float dt)=>dt>0?delta/dt:Vector3.zero;
    public bool EnVista => preparat && Visible();
    private bool Visible(bool immediat=false)
    {
        if(!immediat&&Time.time<properControlVisibilitat)return visibleAnterior;
        properControlVisibilitat=Time.time+.1f;visibleAnterior=ComprovarVisibilitat();return visibleAnterior;
    }
    private bool ComprovarVisibilitat()
    {
        var p=sessio.JugadorActual.Combat.cameraApuntat.WorldToViewportPoint(emissor.position);
        if(!(p.z>0&&p.x>.04f&&p.x<.96f&&p.y>.06f&&p.y<.92f))return false;
        var j=sessio.JugadorActual;Vector3 origen=j.Combat.cameraApuntat.transform.position,delta=emissor.position-origen;
        foreach(var hit in Physics.RaycastAll(origen,delta.normalized,Mathf.Max(0,delta.magnitude-.8f),~0,QueryTriggerInteraction.Collide))
            if(!hit.transform.IsChildOf(transform)&&!ObstacleSuperat.Darrere(hit.collider)&&!hit.transform.IsChildOf(j.transform)&&DanyCombat.Solid(hit.collider))return false;
        Ray raig=new Ray(origen,delta.normalized);
        // Límits de geometria opaca: comprovació conservadora també sense collider.
        foreach(var r in oclusors)
        {
            if(r==null||!r.enabled||!r.gameObject.activeInHierarchy)continue;
            var mat=r.sharedMaterial;if(mat==null||mat.renderQueue>=3000||mat.HasProperty("_Surface")&&mat.GetFloat("_Surface")>.5f)continue;
            if(!r.bounds.IntersectRay(raig,out float dist)||dist>=delta.magnitude-.8f)continue;
            var filtre=r.GetComponent<MeshFilter>();var mesh=filtre!=null?filtre.sharedMesh:null;
            if(mesh==null||!mallesOclusio.TryGetValue(mesh,out var dades))
            {if(dist>.1f)return false;continue;}
            Vector3 a=r.transform.InverseTransformPoint(origen),d=r.transform.InverseTransformVector(delta.normalized);
            for(int i=0;i<dades.t.Length;i+=3)
                if(TriangleOcult(a,d,dades.v[dades.t[i]],dades.v[dades.t[i+1]],dades.v[dades.t[i+2]],delta.magnitude-.8f))return false;
        }
        return true;
    }
    private static bool TriangleOcult(Vector3 o,Vector3 d,Vector3 a,Vector3 b,Vector3 c,float limit)
    {
        Vector3 e=b-a,f=c-a,p=Vector3.Cross(d,f);float det=Vector3.Dot(e,p);
        if(Mathf.Abs(det)<.000001f)return false;
        Vector3 v=o-a;float u=Vector3.Dot(v,p)/det;if(u<0||u>1)return false;
        Vector3 q=Vector3.Cross(v,e);float w=Vector3.Dot(d,q)/det;if(w<0||u+w>1)return false;
        float t=Vector3.Dot(f,q)/det;return t>.05f&&t<limit;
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
