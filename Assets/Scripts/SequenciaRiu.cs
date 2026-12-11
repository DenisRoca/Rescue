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
    private void Start()
    {
        sessio = SessioPartida.Instancia;
        if (riu == null || objectes == null || riu.submari == null || !riu.Preparat)
        { Debug.LogError("SequenciaRiu: falten referències o un recorregut vàlid.", this); enabled = false; return; }
        rail = riu.submari.GetComponentInParent<SplineAnimate>();
        longitud = riu.cami.CalculateLength();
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
                float t = Mathf.Clamp01(Progres + 72f / longitud);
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
