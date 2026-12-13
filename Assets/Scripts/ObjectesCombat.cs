using System.Collections.Generic;
using UnityEngine;

// Contenidor d'escena: cap projectil és fill del vehicle o persisteix entre trams.
public sealed class ObjectesCombat : MonoBehaviour
{
    public ProjectilCombat laserPrefab, bombaPrefab;
    public ProjectilCombat projectilHostilPrefab;
    public EfecteCombat efectePrefab;
    public enum SoCombat { Laser, Bomba, Impacte, Destruccio, Roll, Millora, Buit, Avis, Hostil, Recollida, Escut, Municio, Xoc, TorretaTrencada, PatrullaTrencada, ArietTrencat, Checkpoint, Feix }
    private readonly Dictionary<SoCombat, AudioClip> clips = new Dictionary<SoCombat, AudioClip>();
    private AudioSource[] veus;
    private readonly Dictionary<SoCombat,float> properSo = new Dictionary<SoCombat,float>();
    private SessioPartida sessio;
    public int ProjectilsVius => GetComponentsInChildren<ProjectilCombat>().Length;
    public int BombesExplotades { get; private set; }
    public int LasersCreats { get; private set; }
    public int TretsHostilsCreats { get; private set; }
    public int RecompensesCreades { get; private set; }
    public int RecompensesRecollides { get; private set; }
    private void Awake()
    {
        sessio = SessioPartida.Instancia;
        clips[SoCombat.Laser] = EfectesJugador.CrearSo("Laser", 0.09f, 1050, 360, 0.05f);
        clips[SoCombat.Bomba] = EfectesJugador.CrearSo("Bomba", 0.32f, 230, 60, 0.2f);
        clips[SoCombat.Impacte] = EfectesJugador.CrearSo("ImpacteLaser", 0.09f, 250, 90, 0.4f);
        clips[SoCombat.Destruccio] = EfectesJugador.CrearSo("Explosio", 0.45f, 100, 25, 0.8f);
        clips[SoCombat.Roll] = EfectesJugador.CrearSo("Roll", 0.4f, 200, 700, 0.15f);
        clips[SoCombat.Millora] = EfectesJugador.CrearSo("Millora", 0.25f, 600, 1100, 0f);
        clips[SoCombat.Buit] = EfectesJugador.CrearSo("SenseBombes", 0.08f, 80, 60, 0.1f);
        clips[SoCombat.Avis] = EfectesJugador.CrearSo("AvisEnemic", 0.2f, 440, 880, 0.05f);
        clips[SoCombat.Hostil] = EfectesJugador.CrearSo("TretHostil", 0.14f, 480, 150, 0.12f);
        clips[SoCombat.Recollida] = EfectesJugador.CrearSo("Recollida", 0.24f, 500, 1000, 0.02f);
        clips[SoCombat.Escut] = EfectesJugador.CrearSo("AnellEscut", 0.3f, 300, 650, 0);
        clips[SoCombat.Municio] = EfectesJugador.CrearSo("Municio", 0.18f, 180, 400, 0.1f);
        clips[SoCombat.Xoc] = EfectesJugador.CrearSo("XocObstacle", 0.26f, 170, 45, 0.7f);
        clips[SoCombat.TorretaTrencada]=EfectesJugador.CrearSo("MetallTorreta",.35f,180,35,.7f);
        clips[SoCombat.PatrullaTrencada]=EfectesJugador.CrearSo("MotorPatrulla",.5f,550,70,.5f);
        clips[SoCombat.Checkpoint] = RespostaInterficie.Motiu("Checkpoint", new float[]{440,554.37f,659.25f}, .13f);
        clips[SoCombat.Feix] = EfectesJugador.CrearSo("FeixOVNI", .38f, 160, 650, .12f);
        veus = new AudioSource[6];
        for (int i=0;i<veus.Length;i++) { veus[i]=gameObject.AddComponent<AudioSource>(); veus[i].playOnAwake=false; veus[i].spatialBlend=0; }
        clips[SoCombat.ArietTrencat]=EfectesJugador.CrearSo("CascAriet",.28f,270,45,.85f);
        sessio.EstatCanviat += CanviEstat;
    }
    private void CanviEstat()
    {
        if (!sessio.PermetControl && sessio.Estat.Fase != FasePartida.Pausa) Netejar();
    }
    public void Netejar()
    {
        foreach (Transform fill in transform) { fill.gameObject.SetActive(false); Destroy(fill.gameObject); }
        if (veus != null) foreach(var veu in veus) veu.Stop();
        properSo.Clear();
    }
    public ProjectilCombat Disparar(bool bomba, Vector3 origen, Vector3 desti, EquipCombat equip,
        GameObject emissor, int dany, float velocitat, float radiExplosio = 0)
    {
        ProjectilCombat prefab = bomba ? bombaPrefab : laserPrefab;
        if (!bomba && equip == EquipCombat.Hostil && projectilHostilPrefab != null) prefab = projectilHostilPrefab;
        if (prefab == null || !sessio.PermetControl) return null;
        var projectil = Instantiate(prefab, origen, Quaternion.LookRotation((desti - origen).normalized), transform);
        projectil.Preparar(this, desti, equip, emissor, dany, velocitat, radiExplosio);
        if (!bomba && equip == EquipCombat.Jugador) ++LasersCreats;
        if (equip == EquipCombat.Hostil) ++TretsHostilsCreats;
        return projectil;
    }
    public void Efecte(Vector3 punt, Color color, float radi, float temps)
    {
        if (efectePrefab == null) return;
        Instantiate(efectePrefab, punt, Quaternion.identity, transform).Preparar(color, radi, temps);
    }
    public void So(SoCombat so)
    {
        if (veus == null || !clips.TryGetValue(so,out var clip)) return;
        if (properSo.TryGetValue(so,out float t) && Time.time < t) return;
        properSo[so] = Time.time + (so == SoCombat.Avis ? .12f : so == SoCombat.Impacte ? .07f : .045f);
        int canal = so == SoCombat.Laser ? 0 : so == SoCombat.Impacte || so == SoCombat.Hostil ? 1 : so == SoCombat.Avis ? 2 : 3;
        if (canal == 3) { for(int i=3;i<veus.Length;i++) if(!veus[i].isPlaying) {canal=i;break;} }
        var veu=veus[canal]; veu.Stop(); veu.clip=clip;
        veu.volume=so==SoCombat.Laser?.085f:so==SoCombat.Hostil?.11f:so==SoCombat.Avis?.30f:.23f;
        veu.priority=so==SoCombat.Avis?32:so==SoCombat.Laser?160:100; veu.Play();
    }
    public RecollibleCombat CrearRecompensa(RecollibleCombat prefab, Transform rail, Vector3 origen)
    {
        if (prefab == null || rail == null || !sessio.PermetControl) return null;
        var premi = Instantiate(prefab, transform);
        premi.Preparar(rail, this, origen);
        ++RecompensesCreades;
        return premi;
    }
    public void ComptarRecollida() { ++RecompensesRecollides; }
    public int Explosio(Vector3 punt, float radi, int dany, EquipCombat equip, GameObject emissor)
    {
        if (!sessio.PermetControl) return 0;
        ++BombesExplotades;
        var afectats = new HashSet<ReceptorDany>();
        bool impacte=false;
        Physics.SyncTransforms();
        foreach (Collider col in Physics.OverlapSphere(punt, radi, ~0, QueryTriggerInteraction.Collide))
        {
            ReceptorDany receptor = DanyCombat.Receptor(col);
            if (receptor != null && DanyCombat.Oposats(equip, receptor.Equip) && afectats.Add(receptor))
                impacte|=receptor.RebreImpacte(new ImpacteCombat(dany, punt, equip, emissor));
        }
        if(impacte&&equip==EquipCombat.Jugador&&emissor!=null)emissor.GetComponent<CombatJugador>()?.ConfirmarImpacte();
        Efecte(punt, new Color(1f, 0.4f, 0.08f), radi, 0.5f);
        So(SoCombat.Destruccio);
        return afectats.Count;
    }
    private void OnDestroy()
    {
        if (sessio != null) sessio.EstatCanviat -= CanviEstat;
        foreach (AudioClip clip in clips.Values) if (clip != null) Destroy(clip);
    }
}
