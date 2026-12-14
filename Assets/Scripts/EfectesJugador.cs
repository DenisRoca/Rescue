using UnityEngine;

public sealed class EfectesJugador : MonoBehaviour
{
    public Material MaterialParticules { get; set; }
    private AudioSource audioEfectes;
    private AudioClip impacte, mort, reentrada, escutBaix;
    private ParticleSystem particules;
    private float properAvis;
    private AudioSource motor;
    private AudioClip soMotor;

    private void Awake()
    {
        audioEfectes = gameObject.AddComponent<AudioSource>();
        audioEfectes.playOnAwake = false;
        audioEfectes.spatialBlend = 0f;
        audioEfectes.volume = 0.28f;
        impacte = CrearSo("Impacte", 0.16f, 160f, 50f, 0.4f);
        mort = CrearSo("Destruccio", 0.65f, 95f, 25f, 0.75f);
        reentrada = CrearSo("Reentrada", 0.25f, 300f, 650f, 0f);
        escutBaix = CrearSo("EscutBaix", 0.35f, 800, 400, 0.02f);
        GameObject obj = new GameObject("ParticulesJugador");
        obj.transform.SetParent(transform, false);
        particules = obj.AddComponent<ParticleSystem>();
        particules.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = particules.main;
        main.playOnAwake = false;
        main.loop = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.6f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 3f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.12f);
        main.maxParticles = 90;
        main.startColor = new ParticleSystem.MinMaxGradient(EstilInterficie.Cian, Color.white);
        motor = gameObject.AddComponent<AudioSource>(); motor.playOnAwake = false; motor.loop = true; motor.volume = .025f;
        const int hz=22050;var dades=new float[hz];
        for(int i=0;i<hz;i++){float t=i/(float)hz;dades[i]=.4f*Mathf.Sin(t*2*Mathf.PI*80)+.15f*Mathf.Sin(t*2*Mathf.PI*160);}
        soMotor=AudioClip.Create("Propulsio",hz,1,hz,false);soMotor.SetData(dades,0);motor.clip=soMotor;motor.Play();
        var emission = particules.emission;
        emission.enabled = false;
        var shape = particules.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.2f;
    }
    public void Impacte() { Emetre(12); audioEfectes.PlayOneShot(impacte); }
    public void Mort() { Emetre(55); audioEfectes.PlayOneShot(mort); }
    public void Reaparicio() { Emetre(18); audioEfectes.PlayOneShot(reentrada, 0.6f); }
    public void AvisEscut() { if(Time.time>=properAvis){properAvis=Time.time+2;audioEfectes.PlayOneShot(escutBaix,.5f);} }
    private void Update()
    {
        if(motor!=null) motor.volume=SessioPartida.Instancia.PermetControl?.025f:0;
    }
    private void Emetre(int quantitat)
    {
        if (MaterialParticules != null)
            particules.GetComponent<ParticleSystemRenderer>().sharedMaterial = MaterialParticules;
        particules.Play();
        particules.Emit(quantitat);
    }
    public static AudioClip CrearSo(string nom, float durada, float freqInicial, float freqFinal, float soroll)
    {
        const int frequencia = 22050;
        float[] dades = new float[Mathf.CeilToInt(durada * frequencia)];
        float fase = 0f;
        uint llavor = 1234567;
        for (int i = 0; i < dades.Length; ++i)
        {
            float t = i / (float)dades.Length;
            fase += 2f * Mathf.PI * Mathf.Lerp(freqInicial, freqFinal, t) / frequencia;
            llavor = unchecked(llavor * 1664525u + 1013904223u);
            float aleatori = (llavor & 65535) / 32767.5f - 1f;
            float envolupant = Mathf.Min(1f, t * 80f) * (1f - t) * (1f - t);
            dades[i] = (Mathf.Sin(fase) * (1f - soroll) + aleatori * soroll) * envolupant * 0.7f;
        }
        AudioClip clip = AudioClip.Create(nom, dades.Length, 1, frequencia, false);
        clip.SetData(dades, 0);
        return clip;
    }
    private void OnDestroy()
    {
        if (soMotor != null) Destroy(soMotor);
        if (impacte != null) Destroy(impacte);
        if (mort != null) Destroy(mort);
        if (reentrada != null) Destroy(reentrada);
        if (escutBaix != null) Destroy(escutBaix);
    }
}
