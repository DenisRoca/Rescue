using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-500)]
public sealed class SessioPartida : MonoBehaviour
{
    public const string EscenaMenu = "MainMenu";
    public const string EscenaInici = "Riu";
    private static SessioPartida instancia;
    public static SessioPartida Instancia
    {
        get
        {
            if (instancia == null)
            {
                instancia = FindAnyObjectByType<SessioPartida>();
                if (instancia == null)
                    instancia = new GameObject("SessioPartida").AddComponent<SessioPartida>();
            }
            return instancia;
        }
    }
    public EstatPartida Estat { get; } = new EstatPartida();
    public Jugador JugadorActual { get; private set; }
    public bool Carregant { get; private set; }
    public bool PermetControl => !Carregant && Estat.Fase == FasePartida.Jugant;
    public event Action EstatCanviat;
    public event Action JugadorReaparegut;
    private InterficiePartida interficie;
    private Coroutine transicio;
    private string escenaReaparicio = EscenaInici;
    private string escenaPartida = EscenaInici;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstatics() => instancia = null;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void PrepararSessio() { _ = Instancia; }

    private void Awake()
    {
        if (instancia != null && instancia != this) { Destroy(gameObject); return; }
        instancia = this;
        DontDestroyOnLoad(gameObject);
        interficie = gameObject.AddComponent<InterficiePartida>();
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
        // La primera escena del player no sempre notifica sceneLoaded com Single.
        // També cal destapar el menú quan és l'escena d'arrencada de l'executable.
        if (!Carregant && SceneManager.GetActiveScene().name == EscenaMenu)
        {
            Estat.TornarAlMenu();
            interficie.AlfaFos = 0f;
            NotificarEstat();
        }
    }
    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame || Carregant) return;
        if (Estat.Fase == FasePartida.Pausa) Continuar();
        else if (Estat.Pausar())
        {
            Time.timeScale = 0f;
            AudioListener.pause = true;
            NotificarEstat();
        }
    }
    public void RegistrarJugador(Jugador jugador)
    {
        JugadorActual = jugador;
        if (Estat.Fase == FasePartida.Menu)
        {
            Estat.NovaPartida();
            escenaReaparicio = escenaPartida = jugador.gameObject.scene.name;
        }
        // En entrar en Play Mode amb una escena ja oberta, sceneLoaded no sempre
        // arriba com una càrrega Single. El jugador també inicia la seva reentrada.
        if (!Carregant && Estat.Fase == FasePartida.Reapareixent && transicio == null)
            transicio = StartCoroutine(EntrarAlTram());
    }
    private void EscenaCarregada(Scene escena, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single || Carregant) return;
        if (escena.name == EscenaMenu)
        {
            Estat.TornarAlMenu();
            JugadorActual = null;
            interficie.AlfaFos = 0f;
            NotificarEstat();
        }
        else if (JugadorActual != null && transicio == null)
            transicio = StartCoroutine(EntrarAlTram());
    }
    public void IniciarNovaPartida()
    {
        IniciarPartida(escenaPartida);
    }
    public void IniciarPartida(string escena)
    {
        if (Carregant || !EscenaDisponible(escena) || escena == EscenaMenu) return;
        CancelarTransicio();
        Estat.NovaPartida();
        escenaReaparicio = escenaPartida = escena;
        transicio = StartCoroutine(Carregar(escena));
    }
    public void TornarAlMenu()
    {
        if (Carregant || !EscenaDisponible(EscenaMenu)) return;
        CancelarTransicio();
        Estat.TornarAlMenu();
        transicio = StartCoroutine(Carregar(EscenaMenu));
    }
    public void Continuar()
    {
        if (!Estat.Continuar()) return;
        RestablirTemps();
        NotificarEstat();
    }
    public void DestruirJugador(Jugador jugador)
    {
        if (Carregant || jugador != JugadorActual || !Estat.IniciarMort()) return;
        NotificarEstat();
        jugador.PresentarMort();
        transicio = StartCoroutine(SequenciaMort());
    }
    private IEnumerator SequenciaMort()
    {
        yield return new WaitForSecondsRealtime(0.7f);
        yield return Fondre(1f, 0.3f);
        Estat.CompletarMort();
        NotificarEstat();
        if (Estat.Fase == FasePartida.Derrota)
        {
            yield return Fondre(0f, 0.3f);
            transicio = null;
        }
        else yield return Carregar(escenaReaparicio);
    }
    // Els punts de cel i espai es registraran quan els seus trams existeixin.
    public bool RegistrarCheckpoint(PuntControl punt, string escena)
    {
        if (!EscenaDisponible(escena) || !Estat.MarcarCheckpoint(punt)) return false;
        escenaReaparicio = escena;
        NotificarEstat();
        return true;
    }
    public void AcabarTram()
    {
        if (Estat.AcabarTram()) NotificarEstat();
    }
    public void MostrarAvis(string text, Color color, float durada = 2f) => interficie.MostrarAvis(text, color, durada);
    private IEnumerator Carregar(string escena)
    {
        Carregant = true;
        RestablirTemps();
        NotificarEstat();
        yield return Fondre(1f, 0.25f);
        JugadorActual = null;
        AsyncOperation operacio = SceneManager.LoadSceneAsync(escena, LoadSceneMode.Single);
        if (operacio == null)
        {
            Carregant = false;
            Debug.LogError($"No s'ha pogut carregar l'escena {escena}.", this);
            yield return Fondre(0f, 0.25f);
            NotificarEstat();
            transicio = null;
            yield break;
        }
        yield return operacio;
        Carregant = false;
        if (escena == EscenaMenu)
        {
            Estat.TornarAlMenu();
            NotificarEstat();
            yield return Fondre(0f, 0.3f);
        }
        else yield return EntrarAlTram();
        transicio = null;
    }
    private IEnumerator EntrarAlTram()
    {
        // Deixa acabar Start dels components que generen el camí abans de moure'l.
        yield return null;
        if (JugadorActual == null)
        {
            Debug.LogError("L'escena jugable no conté cap Jugador actiu.", this);
            yield break;
        }
        NotificarEstat();
        yield return Fondre(0f, 0.3f);
        if (Estat.ComencarTram())
        {
            JugadorActual.PrepararReaparicio();
            NotificarEstat();
            JugadorReaparegut?.Invoke();
        }
        transicio = null;
    }
    private IEnumerator Fondre(float desti, float durada)
    {
        float inicial = interficie.AlfaFos;
        for (float temps = 0f; temps < durada; temps += Time.unscaledDeltaTime)
        {
            interficie.AlfaFos = Mathf.Lerp(inicial, desti, temps / durada);
            yield return null;
        }
        interficie.AlfaFos = desti;
    }
    private void CancelarTransicio()
    {
        if (transicio != null) StopCoroutine(transicio);
        transicio = null;
        RestablirTemps();
    }
    private void NotificarEstat()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = !PermetControl;
        interficie.Actualitzar(Estat, Carregant);
        EstatCanviat?.Invoke();
    }
    private static void RestablirTemps() { Time.timeScale = 1f; AudioListener.pause = false; }
    private void OnApplicationFocus(bool focus)
    {
        // A l'Editor, seleccionar Inspector/menús no ha de bloquejar les proves de joc.
        if (!focus && !Application.isEditor && !Application.isBatchMode && Estat.Pausar())
        {
            Time.timeScale = 0f;
            AudioListener.pause = true;
            NotificarEstat();
        }
    }
    private static bool EscenaDisponible(string escena)
    {
        if (!string.IsNullOrWhiteSpace(escena) && Application.CanStreamedLevelBeLoaded(escena)) return true;
        Debug.LogError($"L'escena '{escena}' no està habilitada a Build Settings.");
        return false;
    }
}
