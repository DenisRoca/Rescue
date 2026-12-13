using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class Jugador : MonoBehaviour, ReceptorDany
{
    // Es conserva el camp serialitzat per compatibilitat; el comptador viu a SessioPartida.
    public int vides = 3;
    public int escut = 100;
    public GameObject textEscut;
    public float danyatTime = 0.5f;
    public Material materialDanyat;
    public InputAction moveAction;
    public float acceleracio = 60f, friccio = 0.8f;
    public float maxHoritzontalVel = 10f, maxVerticalVel = 10f;
    public float maxHoritzontalPos = 2.5f, maxVerticalPos = 1.4f;
    [SerializeField] private Transform visual;
    [SerializeField, Min(0f)] private float proteccioReaparicio = 1f;

    public int EscutMaxim { get; private set; }
    public Vector2 VelocitatLocal => velocitat;
    public Transform Visual => visual;
    public EquipCombat Equip => EquipCombat.Jugador;
    public CombatJugador Combat { get; private set; }
    private SessioPartida sessio;
    private SplineAnimate animacio;
    private EfectesJugador efectes;
    private Vector2 velocitat;
    private Vector3 posicioInicial;
    private Quaternion rotacioVisual;
    private Quaternion inclinacioSuau = Quaternion.identity;
    private float invulnerableFins, flaixVisualFins;
    private Renderer[] renderers;
    private Material[][] materialsNormals;
    private bool materialCanviat;

    private void Awake()
    {
        EscutMaxim = Mathf.Max(1, escut);
        Combat = GetComponent<CombatJugador>();
        posicioInicial = transform.localPosition;
        if (visual == null) visual = transform.Find("sub");
        if (visual != null)
        {
            rotacioVisual = visual.localRotation;
            renderers = visual.GetComponentsInChildren<Renderer>(true);
            materialsNormals = new Material[renderers.Length][];
            for (int i = 0; i < renderers.Length; ++i) materialsNormals[i] = renderers[i].sharedMaterials;
        }
        else renderers = new Renderer[0];

        Rigidbody cos = GetComponent<Rigidbody>();
        // El raïl i la posició local són l'única autoritat del moviment, sense forces externes.
        cos.useGravity = false;
        cos.isKinematic = true;
        cos.interpolation = RigidbodyInterpolation.None;
        cos.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        transform.localRotation = Quaternion.identity;
        animacio = GetComponentInParent<SplineAnimate>();
        efectes = gameObject.AddComponent<EfectesJugador>();
        efectes.MaterialParticules = Combat != null && Combat.objectes != null && Combat.objectes.efectePrefab != null
            ? Combat.objectes.efectePrefab.GetComponent<Renderer>().sharedMaterial : materialDanyat;
        sessio = SessioPartida.Instancia;
        sessio.RegistrarJugador(this);
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        if (sessio != null) sessio.EstatCanviat += ActualitzarControl;
    }
    private void OnDisable()
    {
        moveAction?.Disable();
        if (sessio != null) sessio.EstatCanviat -= ActualitzarControl;
    }
    private void Start() { MostrarEscut(); ActualitzarControl(); }

    private void ActualitzarControl()
    {
        vides = sessio.Estat.Vides;
        if (!sessio.PermetControl)
        {
            velocitat = Vector2.zero;
            if (animacio != null) animacio.Pause();
        }
        else if (animacio != null && animacio.enabled) animacio.Play();
    }

    private void FixedUpdate()
    {
        if (!sessio.PermetControl) return;
        Vector2 input = moveAction == null ? Vector2.zero : Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
        float dt = Time.fixedDeltaTime;
        velocitat += input * Mathf.Max(0f, acceleracio) * dt;
        velocitat.x = Mathf.Clamp(velocitat.x, -Mathf.Abs(maxHoritzontalVel), Mathf.Abs(maxHoritzontalVel));
        velocitat.y = Mathf.Clamp(velocitat.y, -Mathf.Abs(maxVerticalVel), Mathf.Abs(maxVerticalVel));
        Vector3 seguent = LimitarPosicio(transform.localPosition, velocitat, dt,
            maxHoritzontalPos, maxVerticalPos, posicioInicial.z);
        if (Mathf.Abs(seguent.x) >= Mathf.Abs(maxHoritzontalPos) && Mathf.Sign(seguent.x) == Mathf.Sign(velocitat.x)) velocitat.x = 0f;
        if (Mathf.Abs(seguent.y) >= Mathf.Abs(maxVerticalPos) && Mathf.Sign(seguent.y) == Mathf.Sign(velocitat.y)) velocitat.y = 0f;
        transform.localPosition = seguent;
        velocitat *= Mathf.Pow(Mathf.Clamp01(friccio), dt / 0.02f);
    }

    private void LateUpdate()
    {
        if (visual != null && sessio.PermetControl)
        {
            Quaternion apuntat = Combat != null ? Combat.OrientacioApuntat : Quaternion.identity;
            inclinacioSuau = Quaternion.Slerp(inclinacioSuau,
                apuntat * Quaternion.Euler(-velocitat.y, 0f, -velocitat.x * 2f), 1f - Mathf.Exp(-10f * Time.deltaTime));
            // L'angle explícit garanteix una volta completa; Slerp sol prendria el camí curt.
            visual.localRotation = inclinacioSuau * Quaternion.AngleAxis(Combat != null ? Combat.AngleRoll : 0f, Vector3.forward) * rotacioVisual;
        }
        if (materialCanviat && Time.time >= flaixVisualFins) RestaurarMaterials();
    }

    public static Vector3 LimitarPosicio(Vector3 posicio, Vector2 velocitat, float dt, float limitX, float limitY, float z)
    {
        return new Vector3(Mathf.Clamp(posicio.x + velocitat.x * dt, -Mathf.Abs(limitX), Mathf.Abs(limitX)),
            Mathf.Clamp(posicio.y + velocitat.y * dt, -Mathf.Abs(limitY), Mathf.Abs(limitY)), z);
    }

    private void OnTriggerEnter(Collider other)=>ContactarObstacle(other);
    public void ContactarObstacle(Collider other)
    {
        ZonaDany zona = other.GetComponentInParent<ZonaDany>();
        if (zona == null && !other.CompareTag("Obstacle")) return;
        MarcPas marcPas=other.GetComponentInParent<MarcPas>();
        bool cop=marcPas!=null?marcPas.IntentarDany(this,zona!=null?zona.dany:15,other.bounds.center)
            :RebreDany(zona!=null?zona.dany:10,other.bounds.center);
        if(!cop)return;
        zona?.Respondre();
        Combat?.objectes.Efecte(other.ClosestPoint(transform.position), new Color(1, 0.65f, 0.2f), 0.8f, 0.35f);
        Combat?.objectes.So(ObjectesCombat.SoCombat.Xoc);
        DestrueixObstacle destructible = other.GetComponent<DestrueixObstacle>();
        if (destructible != null)
        {
            bool esquerra = CoordenadaLocal(other.bounds.center).x >= transform.localPosition.x;
            destructible.DestroyObstacle(esquerra);
            other.enabled = false;
        }
        if (zona != null && zona.consumirEnContacte) zona.gameObject.SetActive(false);
    }

    private Vector3 CoordenadaLocal(Vector3 punt) => transform.parent != null
        ? transform.parent.InverseTransformPoint(punt) : punt;

    public bool RebreDany(int dany, Vector3 origen, bool empenta = true)
    {
        if (dany <= 0 || !sessio.PermetControl || escut <= 0 || Time.time < invulnerableFins
            || (Combat != null && Combat.ImmuneRoll)) return false;
        escut = Mathf.Max(0, escut - dany);
        invulnerableFins = Time.time + Mathf.Max(0f, danyatTime);
        if (empenta) velocitat.x = CoordenadaLocal(origen).x < transform.localPosition.x ? maxHoritzontalVel : -maxHoritzontalVel;
        MostrarEscut();
        efectes.Impacte();
        if (escut > 0 && escut <= 25) efectes.AvisEscut();
        MostrarDany();
        if (escut == 0) sessio.DestruirJugador(this);
        return true;
    }
    public bool RebreImpacte(ImpacteCombat impacte) => DanyCombat.Oposats(impacte.Equip, Equip)
        && RebreDany(impacte.Dany, impacte.Punt, impacte.Empenta);

    public void RecuperarEscut(int guany)
    {
        if (guany <= 0 || !sessio.PermetControl || escut <= 0) return;
        escut = Mathf.Min(EscutMaxim, escut + Mathf.Min(guany, EscutMaxim));
        MostrarEscut();
    }

    public void PrepararReaparicio(int escutEntrada = -1)
    {
        escut = escutEntrada < 0 ? EscutMaxim : Mathf.Clamp(escutEntrada, 1, EscutMaxim);
        vides = sessio.Estat.Vides;
        velocitat = Vector2.zero;
        inclinacioSuau = Quaternion.identity;
        transform.localPosition = posicioInicial;
        invulnerableFins = Time.time + Mathf.Max(0f, proteccioReaparicio);
        if (visual != null) { visual.gameObject.SetActive(true); visual.localRotation = rotacioVisual; }
        RestaurarMaterials();
        MostrarEscut();
        efectes.Reaparicio();
    }
    public void PresentarMort()
    {
        velocitat = Vector2.zero;
        efectes.Mort();
        if (visual != null) visual.gameObject.SetActive(false);
    }
    private void MostrarEscut()
    {
        if (textEscut != null && textEscut.TryGetComponent<TMPro.TextMeshProUGUI>(out var text))
            text.text = escut.ToString();
    }
    private void MostrarDany()
    {
        flaixVisualFins = Time.time + .11f;
        if (materialDanyat == null) return;
        for (int i = 0; i < renderers.Length; ++i)
        {
            Material[] materials = new Material[materialsNormals[i].Length];
            for (int j = 0; j < materials.Length; ++j) materials[j] = materialDanyat;
            renderers[i].sharedMaterials = materials;
        }
        materialCanviat = true;
    }
    private void RestaurarMaterials()
    {
        for (int i = 0; i < renderers.Length; ++i)
            if (renderers[i] != null) renderers[i].sharedMaterials = materialsNormals[i];
        materialCanviat = false;
    }
#if UNITY_EDITOR
    [ContextMenu("Proves/Impacte letal")]
    private void ProvarMort()
    {
        if (!Application.isPlaying || !sessio.PermetControl) return;
        invulnerableFins = 0f;
        // La prova letal respecta el roll: esperar que acabi abans d'executar-la.
        RebreDany(int.MaxValue, transform.position);
    }
#endif
}
