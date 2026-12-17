using System;
using UnityEngine;
using UnityEngine.Splines;

// La seqüència avança pel progrés del raíl, no per un rellotge global de partida.
public sealed class SequenciaRiu : MonoBehaviour
{
    [Serializable] public sealed class Onada
    {
        [Range(0, 1)] public float progres;
        public Enemic prefab;
        [Min(0),Tooltip("0: distància de la família. Ajust puntual per oclusió del recorregut.")] public float distanciaAparicio;
        public Vector2 posicio;
        public string missatge;
    }
    [Serializable] public sealed class Decoracio
    {
        public int segment;
        public GameObject prefab;
        public Vector3 posicio;
    }
    [HideInInspector] public int versioTrobades;
    [HideInInspector] public int versio6H;
    public CreaRiu riu;
    public ObjectesCombat objectes;
    public Onada[] onades = Array.Empty<Onada>();
    public Decoracio[] decoracions = Array.Empty<Decoracio>();
    [Min(40)] public float distanciaTorreta=140;
    [Min(30)] public float distanciaPatrulla=65,distanciaAriet=70;
    public float VelocitatRail => rail!=null?longitud/Mathf.Max(1,rail.Duration):0;
    public SplineAnimate Rail => rail;
    public int OnadesIniciades { get; private set; }
    public float Progres => rail != null ? rail.NormalizedTime : 0;
    private SplineAnimate rail;
    private SessioPartida sessio;
    private float longitud;
    private MarcPas[] passos;
    public bool PasProxim
    {
        get
        {
            if(rail==null||passos==null)return false;
            foreach(var p in passos)if(p!=null&&p.gameObject.activeInHierarchy)
            {Vector3 q=rail.transform.InverseTransformPoint(p.CentreMon);if(q.z> -3&&q.z<38&&Mathf.Abs(q.x)<12&&Mathf.Abs(q.y)<5)return true;}
            return false;
        }
    }
    public bool RailActiu=>rail!=null&&rail.enabled&&rail.IsPlaying;
    public Quaternion RotacioFutura(float segons)
    {
        if(!RailActiu)return rail!=null?rail.transform.rotation:Quaternion.identity;
        float t=Mathf.Clamp01(rail.NormalizedTime+segons/Mathf.Max(.1f,rail.Duration));
        Vector3 tangent=riu.cami.EvaluateTangent(t),up=riu.cami.EvaluateUpVector(t);
        return tangent.sqrMagnitude>.0001f?Quaternion.LookRotation(tangent,up):rail.transform.rotation;
    }
    public Vector3 PuntFutur(Vector3 local,float segons)
    {
        if(!RailActiu)return rail!=null?rail.transform.TransformPoint(local):local;
        float t=Mathf.Clamp01(rail.NormalizedTime+segons/Mathf.Max(.1f,rail.Duration));
        return (Vector3)riu.cami.EvaluatePosition(t)+RotacioFutura(segons)*local;
    }
    private void Start()
    {
        sessio = SessioPartida.Instancia;
        if (riu == null || objectes == null || riu.submari == null || !riu.Preparat)
        { Debug.LogError("SequenciaRiu: falten referències o un recorregut vàlid.", this); enabled = false; return; }
        rail = riu.submari.GetComponentInParent<SplineAnimate>();
        longitud = riu.cami.CalculateLength();
        passos=riu.GetComponentsInChildren<MarcPas>(true);
        if (rail == null || longitud <= 0) { Debug.LogError("SequenciaRiu: falta el raíl.", this); enabled = false; return; }
        foreach (Decoracio entrada in decoracions)
        {
            if (entrada.prefab == null || entrada.segment < 0 || entrada.segment >= riu.Segments.Count) continue;
            GameObject obj = Instantiate(entrada.prefab, riu.Segments[entrada.segment], false);
            obj.transform.localPosition = entrada.posicio;
        }
    }
    private void Update()
    {
        if (!sessio.PermetControl) return;
        while (OnadesIniciades < onades.Length && Progres >= onades[OnadesIniciades].progres)
        {
            Onada onada = onades[OnadesIniciades++];
            if (onada.prefab == null) continue;
            Transform marc = rail.transform;
            Vector3 pos; Quaternion rot = marc.rotation;Vector3? entradaCami=null;
            if (onada.prefab.tipus == TipusEnemic.Torreta)
            {
                float distancia=onada.distanciaAparicio>0?Mathf.Clamp(onada.distanciaAparicio,70,250):Mathf.Clamp(Mathf.Max(distanciaTorreta,VelocitatRail*4.4f),70,165);
                riu.cami.Spline.GetPointAtLinearDistance(Progres,distancia/Mathf.Max(.01f,riu.cami.transform.lossyScale.x),out float t);
                pos = riu.cami.EvaluatePosition(t);
                Vector3 tangent = riu.cami.EvaluateTangent(t);
                if (tangent.sqrMagnitude > 0.001f) rot = Quaternion.LookRotation(tangent, riu.cami.EvaluateUpVector(t));
                pos += rot * new Vector3(onada.posicio.x, onada.posicio.y, 0);
            }
            else
            {
                float distancia=onada.prefab.tipus==TipusEnemic.Patruller?distanciaPatrulla:distanciaAriet;
                entradaCami=new Vector3(onada.posicio.x,onada.posicio.y,distancia);
                float segons=distancia/Mathf.Max(1,VelocitatRail);
                pos=PuntFutur(new Vector3(onada.posicio.x,onada.posicio.y,0),segons);rot=RotacioFutura(segons);
            }
            Enemic enemic = Instantiate(onada.prefab, pos, rot, objectes.transform);
            enemic.Preparar(marc, objectes, entradaCami);
            if (!string.IsNullOrEmpty(onada.missatge)) sessio.MostrarAvis(onada.missatge, new Color(1f, 0.75f, 0.25f), 2.5f);
        }
    }
}
