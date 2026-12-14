using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Jugador))]
public sealed class CombatJugador : MonoBehaviour
{
    public Camera cameraApuntat;
    public ObjectesCombat objectes;
    public Transform armes, sortidaEsquerra, sortidaDreta;
    [Min(0.05f)] public float intervalLaser = 0.16f;
    [Min(1)] public int danyLaser = 20, danyBomba = 80;
    [Min(1f)] public float velocitatLaser = 140f, velocitatBomba = 65f, profunditatMira = 28f;
    [Min(5f)] public float abastAdquisicio = 150f;
    [Min(0.1f)] public float radiBomba = 4.5f;
    [Min(0.1f)] public float duradaRoll = 0.55f, recarregaRoll = 1.2f;
    [Min(0f)] public float immunitatRoll = 0.22f;
    public Vector3 PuntApuntat { get; private set; }
    public Vector2 MiraPantalla { get; private set; }
    public Quaternion OrientacioApuntat { get; private set; } = Quaternion.identity;
    public float AngleRoll { get; private set; }
    public bool FentRoll => Time.time < fiRoll;
    public bool ImmuneRoll => FentRoll && Time.time < immuneFins;
    public float RollDisponible => Mathf.Clamp01(1f - (properRoll - Time.time) / Mathf.Max(0.1f, recarregaRoll));
    public bool BlancApuntat { get; private set; }
    public bool BlancProtegit { get; private set; }
    public bool BloqueigRecent => Time.time < bloqueigFins;
    private float bloqueigFins;
    public bool ImpacteRecent => Time.time < impacteFins;
    public bool MiraVisible => sessio != null && sessio.PermetControl && TeFocus;
    public bool EntradaPreparada => !esperarAlliberament;
    private bool TeFocus => Application.isBatchMode || Application.isFocused;
    private SessioPartida sessio;
    private InputActionMap mapa;
    private InputAction punter, laser, bomba, rollEsq, rollDre;
    private float properLaser, iniciRoll, fiRoll, properRoll, immuneFins, impacteFins;
    private int sentitRoll;
    private bool properCanoDret;
    private bool esperarAlliberament = true;

    private void Awake()
    {
        sessio = SessioPartida.Instancia;
        mapa = new InputActionMap("CombatRescue");
        punter = mapa.AddAction("Apuntar", InputActionType.Value, "<Mouse>/position");
        laser = mapa.AddAction("Laser", InputActionType.Button, "<Mouse>/leftButton");
        bomba = mapa.AddAction("Bomba", InputActionType.Button, "<Mouse>/rightButton");
        rollEsq = mapa.AddAction("RollEsquerra", InputActionType.Button, "<Keyboard>/q");
        rollDre = mapa.AddAction("RollDreta", InputActionType.Button, "<Keyboard>/e");
    }
    private void OnEnable() { mapa.Enable(); sessio.EstatCanviat += CanviEstat; }
    private void OnDisable() { mapa.Disable(); if (sessio != null) sessio.EstatCanviat -= CanviEstat; }
    private void OnDestroy() { mapa.Dispose(); }
    private void Start()
    {
        if (cameraApuntat == null) cameraApuntat = Camera.main;
        if (objectes == null || cameraApuntat == null || armes == null || sortidaEsquerra == null || sortidaDreta == null)
        { Debug.LogError("CombatJugador: falten càmera, sortides o prefabs de combat.", this); enabled = false; }
    }
    private void CanviEstat()
    {
        esperarAlliberament = true;
        if (sessio.Estat.Fase != FasePartida.Jugant && sessio.Estat.Fase != FasePartida.Pausa)
        { fiRoll = immuneFins = properRoll = 0; AngleRoll = 0; }
    }
    private void OnApplicationFocus(bool focus) { esperarAlliberament = true; }
    private void Update()
    {
        if (!sessio.PermetControl || !TeFocus) { esperarAlliberament = true; return; }
        ActualitzarApuntat(punter.ReadValue<Vector2>());
        if (FentRoll) AngleRoll = sentitRoll * 360f * Mathf.SmoothStep(0f, 1f, (Time.time - iniciRoll) / duradaRoll);
        else AngleRoll = 0f;
        // Alliberar tots els botons evita trets arrossegats del menú, pausa o canvi de focus.
        if (esperarAlliberament)
        {
            if (!laser.IsPressed() && !bomba.IsPressed() && !rollEsq.IsPressed() && !rollDre.IsPressed())
                esperarAlliberament = false;
            return;
        }
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        if (laser.IsPressed() && Time.time >= properLaser) DispararLaser();
        if (bomba.WasPressedThisFrame()) LlançarBomba();
        if (rollEsq.WasPressedThisFrame()) IniciarRoll(-1);
        else if (rollDre.WasPressedThisFrame()) IniciarRoll(1);
    }
    public static Vector3 ProjectarMira(Camera camera, Vector2 pantalla, Vector3 centre, float distancia)
    {
        Rect rect = camera.pixelRect;
        pantalla.x = Mathf.Clamp(pantalla.x, rect.xMin + rect.width * 0.04f, rect.xMax - rect.width * 0.04f);
        pantalla.y = Mathf.Clamp(pantalla.y, rect.yMin + rect.height * 0.06f, rect.yMax - rect.height * 0.08f);
        Ray raig = camera.ScreenPointToRay(pantalla);
        Plane pla = new Plane(camera.transform.forward, centre + camera.transform.forward * Mathf.Max(5f, distancia));
        return pla.Raycast(raig, out float metres) ? raig.GetPoint(metres) : centre + camera.transform.forward * distancia;
    }
    private void ActualitzarApuntat(Vector2 pantalla)
    {
        PuntApuntat = ProjectarMira(cameraApuntat, pantalla, transform.position, profunditatMira);
        Ray raig = cameraApuntat.ScreenPointToRay(cameraApuntat.WorldToScreenPoint(PuntApuntat));
        BlancApuntat = false; BlancProtegit = false;
        RaycastHit[] hits = Physics.RaycastAll(raig, Mathf.Max(abastAdquisicio, Vector3.Distance(raig.origin, PuntApuntat) + 1f), ~0, QueryTriggerInteraction.Collide);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (RaycastHit hit in hits)
        {
            ReceptorDany receptor = DanyCombat.Receptor(hit.collider);
            if (receptor == null && DanyCombat.Solid(hit.collider)) { PuntApuntat = hit.point; break; }
            if (receptor == null || !DanyCombat.Oposats(EquipCombat.Jugador, receptor.Equip)) continue;
            PuntApuntat = hit.point; BlancApuntat = true;
            BlancProtegit = receptor is EscutBoss || (receptor is SalutCombat salut && !salut.AdmetDany); break;
        }
        MiraPantalla = cameraApuntat.WorldToScreenPoint(PuntApuntat);
        Vector3 local = transform.InverseTransformDirection(PuntApuntat - transform.position).normalized;
        if (local.z < 0.1f) local.z = 0.1f;
        OrientacioApuntat = Quaternion.LookRotation(local, Vector3.up);
    }
    private void DispararLaser()
    {
        properLaser = Time.time + Mathf.Max(0.05f, intervalLaser);
        if (sessio.Estat.LaserDoble)
        {
            CrearLaser(sortidaEsquerra.position); CrearLaser(sortidaDreta.position);
        }
        else
        {
            CrearLaser(properCanoDret ? sortidaDreta.position : sortidaEsquerra.position);
            properCanoDret = !properCanoDret;
        }
        objectes.So(ObjectesCombat.SoCombat.Laser);
    }
    private void CrearLaser(Vector3 origen)
    {
        objectes.Disparar(false, origen, PuntApuntat, EquipCombat.Jugador, gameObject, danyLaser, velocitatLaser);
        objectes.Efecte(origen, Color.cyan, 0.12f, 0.07f);
    }
    private void LlançarBomba()
    {
        if (!sessio.Estat.GastarBomba()) { objectes.So(ObjectesCombat.SoCombat.Buit); return; }
        Vector3 origen = (sortidaEsquerra.position + sortidaDreta.position) * 0.5f;
        objectes.Disparar(true, origen, PuntApuntat, EquipCombat.Jugador, gameObject, danyBomba, velocitatBomba, radiBomba);
        objectes.So(ObjectesCombat.SoCombat.Bomba);
    }
    public bool IniciarRoll(int sentit)
    {
        if (!sessio.PermetControl || !TeFocus || FentRoll || Time.time < properRoll) return false;
        sentitRoll = sentit < 0 ? 1 : -1;
        iniciRoll = Time.time; fiRoll = iniciRoll + duradaRoll;
        immuneFins = iniciRoll + Mathf.Min(immunitatRoll, duradaRoll);
        properRoll = iniciRoll + Mathf.Max(recarregaRoll, duradaRoll + 0.1f);
        objectes.So(ObjectesCombat.SoCombat.Roll);
        objectes.Efecte(transform.position, new Color(0.2f, 0.8f, 1f), 0.9f, immunitatRoll);
        return true;
    }
    public bool MillorarLaser()
    {
        if (!sessio.Estat.MillorarLaser()) return false;
        objectes.So(ObjectesCombat.SoCombat.Millora);
        objectes.Efecte(transform.position, Color.cyan, 0.9f, 0.35f);
        return true;
    }
    public bool ReposarBombes(int quantitat) => sessio.Estat.ReposarBombes(quantitat);
    public void ConfirmarBloqueig() { bloqueigFins = Time.time + 0.18f; }
    public void ConfirmarImpacte() { impacteFins = Time.time + 0.12f; }
}
