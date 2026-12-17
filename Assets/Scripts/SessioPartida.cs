using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-500)]
public sealed class SessioPartida : MonoBehaviour
{
    public const string EscenaMenu = "MainMenu", EscenaInici = "Riu";
    private static SessioPartida instancia;
    public static SessioPartida Instancia
    {
        get
        {
            if (instancia == null)
            {
                instancia = FindAnyObjectByType<SessioPartida>();
                if (instancia == null) instancia = new GameObject("SessioPartida").AddComponent<SessioPartida>();
            }
            return instancia;
        }
    }
    public EstatPartida Estat { get; } = new EstatPartida();
    public Jugador JugadorActual { get; private set; }
    public TramNivell TramActual { get; private set; }
    public BossFinal BossActual { get; private set; }
    public bool Carregant { get; private set; }
    public bool PermetControl => !Carregant && !Historia.Activa && Estat.Fase == FasePartida.Jugant;
    public HistoriaRescue Historia { get; private set; }
    public RespostaInterficie SonsUI { get; private set; }
    public event Action EstatCanviat;
    public event Action JugadorReaparegut;
    private InterficiePartida interficie;
    private Coroutine transicio;
    private string escenaReaparicio = EscenaInici, escenaPartida = EscenaInici;
    private bool carregadorActiu;
    private enum Entrada { Nova, Canvi, Mort, Menu, Acces }
    private sealed class Peticio
    {
        public string escena;
        public Entrada entrada;
        public PuntControl checkpoint;
        public int escut = -1;
    }
    private Peticio pendent;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstatics() => instancia = null;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void PrepararSessio() { _ = Instancia; }
    private void Awake()
    {
        if (instancia != null && instancia != this) { Destroy(gameObject); return; }
        instancia = this; DontDestroyOnLoad(gameObject);
        Historia = gameObject.AddComponent<HistoriaRescue>();
        SonsUI = gameObject.AddComponent<RespostaInterficie>();
        interficie = gameObject.AddComponent<InterficiePartida>();
        var musica = Resources.Load<MusicaRescue>("MusicaRescue");
        if (musica != null) Instantiate(musica, transform);
        SceneManager.sceneLoaded += EscenaCarregada;
        RestablirTemps();
    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= EscenaCarregada;
        if (instancia == this) { RestablirTemps(); instancia = null; }
    }
    private void Start()
    {
        if (!Carregant && SceneManager.GetActiveScene().name == EscenaMenu)
        {
            Estat.TornarAlMenu(); interficie.AlfaFos = 0f; NotificarEstat();
        }
    }
    private void Update()
    {
        Keyboard teclat = Keyboard.current;
        if (teclat == null) return;
        // Accessos d'avaluació disponibles també en menú, mort, pausa i càrrega.
        if (teclat.digit0Key.wasPressedThisFrame || teclat.numpad0Key.wasPressedThisFrame) { AnarAAcces(0); return; }
        if (teclat.digit1Key.wasPressedThisFrame || teclat.numpad1Key.wasPressedThisFrame) { AnarAAcces(1); return; }
        if (teclat.digit2Key.wasPressedThisFrame || teclat.numpad2Key.wasPressedThisFrame) { AnarAAcces(2); return; }
        if (teclat.digit3Key.wasPressedThisFrame || teclat.numpad3Key.wasPressedThisFrame) { AnarAAcces(3); return; }
        if (Historia.Activa) return;
        if (!teclat.escapeKey.wasPressedThisFrame || Carregant) return;
        if (Estat.Fase == FasePartida.Pausa) Continuar();
        else if (Estat.Pausar()) { Time.timeScale = 0f; AudioListener.pause = true; NotificarEstat(); }
    }
    public void RegistrarJugador(Jugador jugador)
    {
        JugadorActual = jugador;
        TramActual = FindAnyObjectByType<TramNivell>();
        if (Estat.Fase == FasePartida.Menu && !Carregant)
        {
            Estat.NovaPartida();
            escenaPartida = jugador.gameObject.scene.name == "PracticaCombat" ? "PracticaCombat" : EscenaInici;
            escenaReaparicio = TramActual != null ? EscenaCheckpoint(TramActual.checkpoint) : jugador.gameObject.scene.name;
        }
        if (!Carregant && Estat.Fase == FasePartida.Reapareixent && transicio == null)
            transicio = StartCoroutine(EntrarAlTram(-1));
    }
    private void EscenaCarregada(Scene escena, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single || Carregant) return;
        if (escena.name == EscenaMenu)
        {
            Estat.TornarAlMenu(); JugadorActual = null; TramActual = null; BossActual = null;
            interficie.AlfaFos = 0f; NotificarEstat();
        }
        else if (JugadorActual != null && transicio == null) transicio = StartCoroutine(EntrarAlTram(-1));
    }
    public void IniciarNovaPartida() => IniciarPartida(escenaPartida);
    public void IniciarPartida(string escena)
    {
        if (escena == EscenaMenu) return;
        Sollicitar(new Peticio { escena = escena, entrada = Entrada.Nova });
    }
    public void AnarAAcces(int acces)
    {
        if (acces < 0 || acces > 3) return;
        string escena = acces == 0 ? EscenaInici : acces == 1 ? "Cel" : acces == 2 ? "Espai" : "PlanetaBoss";
        Sollicitar(new Peticio { escena = escena, entrada = Entrada.Acces,
            checkpoint = acces == 0 ? PuntControl.Inici : acces == 1 ? PuntControl.Cel : PuntControl.Espai });
    }
    public void TornarAlMenu() => Sollicitar(new Peticio { escena = EscenaMenu, entrada = Entrada.Menu });
    public void Continuar()
    {
        if (Carregant || !Estat.Continuar()) return;
        RestablirTemps(); NotificarEstat();
    }
    public void DestruirJugador(Jugador jugador)
    {
        if (!PermetControl || jugador != JugadorActual || !Estat.IniciarMort()) return;
        NotificarEstat(); jugador.PresentarMort();
        transicio = StartCoroutine(SequenciaMort());
    }
    private IEnumerator SequenciaMort()
    {
        yield return new WaitForSecondsRealtime(0.7f);
        yield return Fondre(1f, 0.3f);
        Estat.CompletarMort(); NotificarEstat();
        if (Estat.Fase == FasePartida.Derrota)
        { SonsUI.Resultat(false); yield return Fondre(0f, 0.3f); transicio = null; }
        else
        {
            // La mort ja està resolta. La mateixa cua carrega el checkpoint.
            transicio = null;
            Sollicitar(new Peticio { escena = escenaReaparicio, entrada = Entrada.Mort });
        }
    }
    public bool RegistrarCheckpoint(PuntControl punt, string escena)
    {
        if (!EscenaDisponible(escena) || !Estat.MarcarCheckpoint(punt)) return false;
        escenaReaparicio = escena; NotificarEstat();
        return true;
    }
    public void AcabarTram()
    {
        if (TramActual != null && TramActual.entorn == EntornNivell.Planeta) return;
        if (!Estat.AcabarTram()) return;
        NotificarEstat();
        if (TramActual != null && !string.IsNullOrEmpty(TramActual.escenaSeguent))
            transicio = StartCoroutine(ConcloureTram());
    }
    private IEnumerator ConcloureTram()
    {
        var peticio = new Peticio { escena = TramActual.escenaSeguent, entrada = Entrada.Canvi, escut = JugadorActual.escut };
        if (TramActual.entorn == EntornNivell.Riu || TramActual.entorn == EntornNivell.Cel)
            yield return PresentarHistoria(TramActual.entorn == EntornNivell.Riu ? MomentHistoria.Drac : MomentHistoria.Abduccio);
        transicio = null; Sollicitar(peticio);
    }
    private IEnumerator PresentarHistoria(MomentHistoria moment)
    {
        IEnumerator pla = Historia.Reproduir(moment);
        // El primer pas crea la càmera abans d'actualitzar la interfície i els controls.
        try
        {
            if (pla.MoveNext())
            {
                NotificarEstat();
                do { yield return pla.Current; } while (pla.MoveNext());
            }
        }
        finally { (pla as System.IDisposable)?.Dispose(); }
        NotificarEstat();
    }
    public void RegistrarBoss(BossFinal boss) { BossActual = boss; }
    public void RetirarBoss(BossFinal boss) { if (BossActual == boss) BossActual = null; }
    public bool FinalitzarBoss(BossFinal boss)
    {
        if (Carregant || boss == null || boss != BossActual || !boss.Salut.Destruit
            || SceneManager.GetActiveScene().name != "PlanetaBoss" || !Estat.IniciarRescat()) return false;
        boss.CessarAtacs();
        NotificarEstat();
        MostrarAvis("CAMP DE CAPTURA DESACTIVAT", Color.cyan, 0.65f);
        transicio = StartCoroutine(SequenciaVictoria(boss));
        return true;
    }
    private IEnumerator SequenciaVictoria(BossFinal boss)
    {
        yield return new WaitForSeconds(0.65f);
        if (boss == null || BossActual != boss || Carregant) yield break;
        yield return PresentarHistoria(MomentHistoria.Reencontre);
        if (boss == null || BossActual != boss || Carregant || !Estat.Guanyar()) yield break;
        boss.PresentarAmicRescatat();
        SonsUI.Resultat(true);
        NotificarEstat(); transicio = null;
    }
    public void MostrarPremi(string text, Color color) => interficie.MostrarPremi(text, color);
    public void MostrarAvis(string text, Color color, float durada = 2f) => interficie.MostrarAvis(text, color, durada);
    private void Sollicitar(Peticio peticio)
    {
        if (!EscenaDisponible(peticio.escena)) return;
        pendent = peticio;
        Historia.Cancelar();
        SonsUI.Netejar();
        RestablirTemps();
        if (carregadorActiu) return;
        if (transicio != null) StopCoroutine(transicio);
        transicio = StartCoroutine(ProcessarCarregues());
    }
    private IEnumerator ProcessarCarregues()
    {
        carregadorActiu = Carregant = true;
        NotificarEstat();
        yield return Fondre(1f, 0.25f);
        while (pendent != null)
        {
            Peticio peticio = pendent; pendent = null;
            if (peticio.entrada == Entrada.Menu) Estat.TornarAlMenu();
            else if (peticio.entrada == Entrada.Nova || peticio.entrada == Entrada.Acces)
            {
                if (peticio.entrada == Entrada.Acces) Estat.PrepararAcces(peticio.checkpoint);
                else Estat.NovaPartida();
                escenaPartida = peticio.escena == "PracticaCombat" ? peticio.escena : EscenaInici;
                escenaReaparicio = peticio.escena == "PracticaCombat" ? peticio.escena
                    : EscenaCheckpoint(peticio.entrada == Entrada.Acces ? peticio.checkpoint : PuntDeEscena(peticio.escena));
            }
            else if (peticio.entrada == Entrada.Canvi) Estat.PrepararSeguentTram();
            NotificarEstat(); JugadorActual = null; TramActual = null; BossActual = null;
            AsyncOperation operacio = SceneManager.LoadSceneAsync(peticio.escena, LoadSceneMode.Single);
            if (operacio == null) { Debug.LogError("No es pot carregar " + peticio.escena, this); break; }
            yield return operacio;
            // Unity no cancel·la una càrrega asíncrona. No s'encavalquen: s'acaba
            // sota el fundit i s'aplica l'última petició abans de donar control.
            if (pendent != null) continue;
            if (peticio.entrada == Entrada.Menu)
            { NotificarEstat(); yield return Fondre(0f, 0.3f); }
            else yield return EntrarAlTram(peticio.escut, peticio.entrada == Entrada.Nova && peticio.escena == EscenaInici);
            if (pendent != null) yield return Fondre(1f, 0.15f);
        }
        Carregant = carregadorActiu = false; transicio = null;
        NotificarEstat();
    }
    private IEnumerator EntrarAlTram(int escutEntrada, bool introduccio = false)
    {
        yield return null;
        if (JugadorActual == null)
        { Debug.LogError("L'escena jugable no conté cap Jugador actiu.", this); yield break; }
        yield return Fondre(0f, 0.3f);
        if (pendent != null) yield break;
        if (introduccio) yield return PresentarHistoria(MomentHistoria.Muelle);
        if (pendent != null) yield break;
        if (Estat.ComencarTram())
        {
            JugadorActual.PrepararReaparicio(escutEntrada);
            if (TramActual != null)
            {
                string escenaCP = EscenaCheckpoint(TramActual.checkpoint);
                bool checkpointNou = RegistrarCheckpoint(TramActual.checkpoint, escenaCP);
                if (!string.IsNullOrEmpty(TramActual.missatgeEntrada))
                    MostrarAvis((checkpointNou ? "CHECKPOINT · " : "") + TramActual.missatgeEntrada, Color.cyan, 3f);
                if (checkpointNou)
                    StartCoroutine(ConfirmarCheckpoint(JugadorActual));
            }
            NotificarEstat(); JugadorReaparegut?.Invoke();
        }
        if (!carregadorActiu) transicio = null;
    }
    private IEnumerator ConfirmarCheckpoint(Jugador jugador)
    {
        // El canvi d'estat de càrrega neteja amenaces/àudio; la confirmació va després.
        while (Carregant) yield return null;
        if (jugador == null || jugador != JugadorActual || !PermetControl) yield break;
        jugador.Combat.objectes.So(ObjectesCombat.SoCombat.Checkpoint);
        jugador.Combat.objectes.Efecte(jugador.transform.position, Color.cyan, 1.4f, 0.6f);
    }
    private IEnumerator Fondre(float desti, float durada)
    {
        float inicial = interficie.AlfaFos;
        for (float temps = 0; temps < durada; temps += Time.unscaledDeltaTime)
        { interficie.AlfaFos = Mathf.Lerp(inicial, desti, temps / durada); yield return null; }
        interficie.AlfaFos = desti;
    }
    private void NotificarEstat()
    {
        Cursor.lockState = CursorLockMode.None; Cursor.visible = !PermetControl;
        interficie.Actualitzar(Estat, Carregant || Historia.Activa); EstatCanviat?.Invoke();
    }
    private static PuntControl PuntDeEscena(string escena) => escena == "Cel" ? PuntControl.Cel
        : escena == "Espai" || escena == "PlanetaBoss" ? PuntControl.Espai : PuntControl.Inici;
    private static string EscenaCheckpoint(PuntControl punt) => punt == PuntControl.Cel ? "Cel" : punt == PuntControl.Espai ? "Espai" : EscenaInici;
    private static void RestablirTemps() { Time.timeScale = 1f; AudioListener.pause = false; }
    private void OnApplicationFocus(bool focus)
    {
        if (!focus && !Application.isEditor && !Application.isBatchMode && !Carregant && Estat.Pausar())
        { Time.timeScale = 0; AudioListener.pause = true; NotificarEstat(); }
    }
    private static bool EscenaDisponible(string escena)
    {
        if (!string.IsNullOrWhiteSpace(escena) && Application.CanStreamedLevelBeLoaded(escena)) return true;
        Debug.LogError($"L'escena '{escena}' no està habilitada a Build Settings."); return false;
    }
}
