using UnityEngine;
using UnityEngine.Splines;

public sealed class RastreHistoria : MonoBehaviour
{
    public Transform figura;
    public TentacleHistoria actorTentacle;
    public CaptiusHistoria captius;
    public VisualOvniHistoria visualOvni;
    public EntornNivell entorn;
    public Vector2[] finestres = {new Vector2(.07f,.12f),new Vector2(.57f,.63f)};
    public float Visibilitat { get; private set; }
    public float ParametreSpline { get; private set; }
    public Vector3 PuntSpline { get; private set; }
    private SessioPartida sessio;
    private SplineAnimate rail;
    private SplineContainer cami;
    private float temps;
    private readonly Collider[] propers=new Collider[16];
    private void Awake(){if(figura!=null)figura.gameObject.SetActive(false);}
    private void Start(){sessio=SessioPartida.Instancia;cami=FindAnyObjectByType<CreaRiu>().cami;}
    private void OnDisable(){if(figura!=null)figura.gameObject.SetActive(false);}
    private void Update()
    {
        if(!sessio.PermetControl||sessio.JugadorActual==null)
        {if(sessio.Estat.Fase!=FasePartida.Pausa){figura.gameObject.SetActive(false);Visibilitat=0;}return;}
        if(rail==null)rail=sessio.JugadorActual.GetComponentInParent<SplineAnimate>();
        temps+=Time.deltaTime;float progres=rail.NormalizedTime;int finestra=-1;
        for(int i=0;i<finestres.Length;++i)if(progres>=finestres[i].x&&progres<=finestres[i].y){finestra=i;break;}
        float fase=finestra<0?0:Mathf.InverseLerp(finestres[finestra].x,finestres[finestra].y,progres);
        float envolupant=finestra<0?0:Mathf.SmoothStep(0,1,Mathf.Clamp01(fase/.25f))*Mathf.SmoothStep(0,1,Mathf.Clamp01((1-fase)/.25f));
        // Spline real, també en corbes; cap projecció llarga per la tangent del jugador.
        cami.Spline.GetPointAtLinearDistance(progres,66f/Mathf.Max(.01f,cami.transform.lossyScale.x),out float t);
        ParametreSpline=t;PuntSpline=cami.EvaluatePosition(t);
        Vector3 tangent=cami.EvaluateTangent(t);Quaternion rot=tangent.sqrMagnitude>.001f?Quaternion.LookRotation(tangent,Vector3.up):rail.transform.rotation;
        if(entorn==EntornNivell.Riu)
        {
            int n=Physics.OverlapBoxNonAlloc(PuntSpline,new Vector3(1.7f,2,9),propers,rot,~0,QueryTriggerInteraction.Collide);
            for(int i=0;i<n;i++)if(propers[i].GetComponentInParent<ZonaDany>()!=null||propers[i].GetComponentInParent<DestrueixPont>()!=null){envolupant=0;break;}
        }
        Visibilitat=Mathf.MoveTowards(Visibilitat,envolupant,Time.deltaTime*3);
        if(Visibilitat<.001f&&envolupant==0){figura.gameObject.SetActive(false);return;}
        float costat=finestra%2==0?1:-1;
        Vector3 offset=entorn==EntornNivell.Riu?new Vector3(-.7f,-3.4f-(1-Visibilitat)*5,0):new Vector3(costat*(8+(1-Visibilitat)*12),6+(1-Visibilitat)*16,0);
        transform.SetPositionAndRotation(PuntSpline+rot*offset,rot);figura.gameObject.SetActive(true);
        if(actorTentacle!=null)actorTentacle.Posar(transform.TransformPoint(new Vector3(0,3+Mathf.Sin(temps*2)*.15f,0)),0,temps);
        if(captius!=null)captius.Posar(temps,visualOvni!=null?.9f:0);
        if(visualOvni!=null)visualOvni.Posar(temps);
    }
}
