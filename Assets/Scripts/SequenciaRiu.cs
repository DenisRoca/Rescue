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
    public CreaRiu riu;
    public ObjectesCombat objectes;
    public Onada[] onades = Array.Empty<Onada>();
    public Decoracio[] decoracions = Array.Empty<Decoracio>();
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
    public Vector3 PuntFutur(Vector3 local,float segons)
    {
        if(!RailActiu)return rail!=null?rail.transform.TransformPoint(local):local;
        float t=Mathf.Clamp01(rail.NormalizedTime+segons/Mathf.Max(.1f,rail.Duration));
        Vector3 tangent=riu.cami.EvaluateTangent(t),up=riu.cami.EvaluateUpVector(t);
        Quaternion rot=tangent.sqrMagnitude>.0001f?Quaternion.LookRotation(tangent,up):rail.transform.rotation;
        return (Vector3)riu.cami.EvaluatePosition(t)+rot*local;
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
            Vector3 pos; Quaternion rot = marc.rotation;
            if (onada.prefab.tipus == TipusEnemic.Torreta)
            {
                riu.cami.Spline.GetPointAtLinearDistance(Progres,44f/Mathf.Max(.01f,riu.cami.transform.lossyScale.x),out float t);
                pos = riu.cami.EvaluatePosition(t);
                Vector3 tangent = riu.cami.EvaluateTangent(t);
                if (tangent.sqrMagnitude > 0.001f) rot = Quaternion.LookRotation(tangent, Vector3.up);
                pos += rot * new Vector3(onada.posicio.x, onada.posicio.y, 0);
            }
            else pos = marc.TransformPoint(new Vector3(onada.posicio.x, onada.posicio.y,
                onada.prefab.tipus == TipusEnemic.Patruller ? 24f : 28f));
            Enemic enemic = Instantiate(onada.prefab, pos, rot, objectes.transform);
            enemic.Preparar(marc, objectes);
            if (!string.IsNullOrEmpty(onada.missatge)) sessio.MostrarAvis(onada.missatge, new Color(1f, 0.75f, 0.25f), 2.5f);
        }
    }
}
