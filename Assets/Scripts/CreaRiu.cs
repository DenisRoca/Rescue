using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Splines;

[DefaultExecutionOrder(-200)]
public class CreaRiu : MonoBehaviour
{
    public GameObject[] riuPrefabs;
    public GameObject[] obstaclePrefabs;
    public GameObject aiguaPrefab;
    public GameObject submari;
    public int segmentsInicials = 10;
    public Vector3[] riu;
    public SplineContainer cami;
    public Vector3 offsetSub;
    public bool generarAigua = true;
    [Tooltip("El prefab representa una superfície contínua de 12 m en lloc de 60 rajoles.")]
    public bool aiguaPerSegment;
    [Min(0)] public float duradaObjectiu;
    [Min(0)] public int segmentsFinalsDecoratius;
    [SerializeField] private Transform previsualitzacio;
    [SerializeField] private bool avisarSessioAlFinal = true;
    [SerializeField] private UnityEvent alFinalDelTram = new UnityEvent();

    public event Action<CreaRiu> TramAcabat;
    public bool Preparat { get; private set; }
    public int NombreSegments => segments.Count;
    public IReadOnlyList<Transform> Segments => segments;
    private readonly List<Transform> segments = new List<Transform>();
    private readonly List<Vector3> puntsInici = new List<Vector3>();
    private readonly List<Transform> grupsAigua = new List<Transform>();
    private SplineAnimate animacio;
    private int segmentActual, primerActiu, finestra;
    private bool acabat;

    private void Awake()
    {
        if (previsualitzacio != null)
        {
            previsualitzacio.gameObject.SetActive(false);
            Destroy(previsualitzacio.gameObject);
        }
        if (submari != null) animacio = submari.GetComponentInParent<SplineAnimate>();
        if (cami == null)
        {
            Fallar("Falta la referència al contenidor del camí.");
            return;
        }
        cami.Spline.Clear();
        cami.Spline.Closed = false;
        if (riu == null || riuPrefabs == null)
        {
            Fallar("Falta la llista de segments o de prefabs.");
            return;
        }

        Vector3 pos = transform.position;
        Quaternion rot = transform.rotation;
        Vector3 puntFinal = pos;
        for (int i = 0; i < riu.Length; ++i)
        {
            Vector3 entrada = riu[i];
            if (!EnterNoNegatiu(entrada.x) || !EnterNoNegatiu(entrada.y) || !EsEnter(entrada.z)
                || entrada.x >= riuPrefabs.Length || riuPrefabs[(int)entrada.x] == null)
            {
                Debug.LogWarning($"Riu: entrada {i} invàlida; s'omet sense generar-la.", this);
                continue;
            }
            GameObject original = riuPrefabs[(int)entrada.x];
            if (original.transform.Find("Fi") == null)
            {
                Debug.LogWarning($"Riu: {original.name} no té marcador Fi; s'omet l'entrada {i}.", this);
                continue;
            }
            int obstacle = (int)entrada.z;
            bool obstacleValid = obstacle < 0 || (obstaclePrefabs != null && obstacle < obstaclePrefabs.Length
                && obstaclePrefabs[obstacle] != null);
            if (!obstacleValid)
                Debug.LogWarning($"Riu: obstacle {obstacle} inexistent a l'entrada {i}; es genera només el terreny.", this);

            for (int j = 0; j < (int)entrada.y; ++j)
            {
                // El mirall de la malla no s'ha d'heretar als colliders, obstacles o aigua.
                Transform marc = new GameObject($"Segment_{segments.Count:D3}").transform;
                marc.SetParent(transform, false);
                marc.SetPositionAndRotation(pos, rot);
                GameObject obj = Instantiate(original, marc, false);
                obj.transform.localPosition = Vector3.zero;
                obj.transform.localRotation = Quaternion.identity;
                Transform sortida = obj.transform.Find("Fi");
                // L'offset pertany al marc del raïl, no al mirall visual de Dre.
                Vector3 escala = marc.lossyScale;
                Vector3 offset = Vector3.Scale(offsetSub,
                    new Vector3(Mathf.Abs(escala.x), Mathf.Abs(escala.y), Mathf.Abs(escala.z)));
                Vector3 inici = marc.position + marc.rotation * offset;
                puntsInici.Add(inici);
                cami.Spline.Add(new BezierKnot(cami.transform.InverseTransformPoint(inici)));
                segments.Add(marc);
                if (j == 0 && obstacle >= 0 && obstacleValid)
                    Instantiate(obstaclePrefabs[obstacle], marc, false);
                pos = sortida.position;
                rot = sortida.rotation;
                puntFinal = pos + rot * offset;
            }
        }
        if (segments.Count == 0)
        {
            Fallar("El recorregut és buit; no s'inicia l'animació del raïl.");
            return;
        }
        cami.Spline.Add(new BezierKnot(cami.transform.InverseTransformPoint(puntFinal)));
        cami.Spline.SetTangentMode(TangentMode.AutoSmooth);
        Preparat = true;
        finestra = Mathf.Clamp(segmentsInicials, 1, segments.Count);
        if (generarAigua && aiguaPrefab != null)
            for (int i = 0; i < finestra; ++i) grupsAigua.Add(CrearGrupAigua(segments[i]));
        else if (generarAigua) Debug.LogWarning("Riu: falta el prefab d'aigua; el terreny continua disponible.", this);
        // Continuació visual més enllà de l'extrem del raíl: el canvi de tram
        // es produeix abans de mostrar un tall de terreny o d'aigua a càmera.
        for (int i = 0; i < segmentsFinalsDecoratius; ++i)
        {
            Transform marc = new GameObject("SortidaDecorativa_" + i).transform;
            marc.SetParent(transform, false); marc.SetPositionAndRotation(pos, rot);
            GameObject obj = Instantiate(riuPrefabs[0], marc, false);
            Transform fi = obj.transform.Find("Fi");
            pos = fi.position; rot = fi.rotation;
            if (generarAigua && aiguaPrefab != null) CrearGrupAigua(marc);
        }
    }

    private void Start()
    {
        if (!Preparat || animacio == null) return;
        animacio.Container = cami;
        animacio.Loop = SplineAnimate.LoopMode.Once;
        if (duradaObjectiu > 0)
        {
            animacio.AnimationMethod = SplineAnimate.Method.Time;
            animacio.Duration = duradaObjectiu;
        }
        animacio.Completed += NotificarFinal;
        animacio.Restart(false);
    }
    private void OnDestroy()
    {
        if (animacio != null) animacio.Completed -= NotificarFinal;
    }
    private void FixedUpdate()
    {
        if (!Preparat || animacio == null || acabat) return;
        Vector3 observador = animacio.transform.position;
        // S'avança pel següent pla del recorregut; mai pel pla lateral del jugador.
        while (segmentActual + 1 < puntsInici.Count)
        {
            Vector3 direccio = puntsInici[segmentActual + 1] - puntsInici[segmentActual];
            if (Vector3.Dot(observador - puntsInici[segmentActual + 1], direccio) < 0f) break;
            ++segmentActual;
        }
        int desti = Mathf.Clamp(segmentActual - 1, 0, segments.Count - finestra);
        while (primerActiu < desti)
        {
            int seguent = primerActiu + finestra;
            if (grupsAigua.Count > 0)
            {
                Transform aigua = grupsAigua[primerActiu % grupsAigua.Count];
                aigua.SetParent(segments[seguent], false);
                aigua.localPosition = Vector3.up * 5f;
                aigua.localRotation = Quaternion.identity;
                aigua.localScale = Vector3.one;
            }
            segments[primerActiu].gameObject.SetActive(false);
            ++primerActiu;
        }
    }

    private Transform CrearGrupAigua(Transform segment)
    {
        Transform grup = new GameObject("GrupAigua").transform;
        grup.SetParent(segment, false);
        grup.localPosition = Vector3.up * 5f;
        if (aiguaPerSegment)
        {
            Instantiate(aiguaPrefab, grup, false);
            return grup;
        }
        for (int j = 0; j < 5; ++j)
            for (int k = 0; k < 12; ++k)
            {
                GameObject unitat = Instantiate(aiguaPrefab, grup, false);
                unitat.transform.localPosition = new Vector3((-2 + j) * 2f, 0f, k);
                unitat.transform.localRotation = Quaternion.identity;
                AnimaAigua ona = unitat.GetComponentInChildren<AnimaAigua>();
                if (ona != null) ona.offset = UnityEngine.Random.Range(0.7f, 1.3f) - k / 12f;
            }
        return grup;
    }
    private void NotificarFinal()
    {
        if (acabat) return;
        acabat = true;
        animacio.Pause();
        if (avisarSessioAlFinal) SessioPartida.Instancia.AcabarTram();
        alFinalDelTram.Invoke();
        TramAcabat?.Invoke(this);
    }
    private void Fallar(string missatge)
    {
        Debug.LogWarning($"Riu: {missatge}", this);
        if (animacio != null) { animacio.Pause(); animacio.enabled = false; }
    }
    private static bool EsEnter(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor)
        && valor >= int.MinValue && valor < int.MaxValue && valor == Mathf.Floor(valor);
    private static bool EnterNoNegatiu(float valor) => EsEnter(valor) && valor >= 0;
}
