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
        var banc=BancSoRescue.Actual;audioEfectes.volume*=banc.efectes;
        impacte=banc.copJugador;mort=banc.mortJugador;reentrada=banc.reentrada;escutBaix=banc.escutBaix;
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
        var tram=FindAnyObjectByType<TramNivell>();
        soMotor=tram!=null&&tram.entorn==EntornNivell.Cel?banc.motorCel:tram!=null&&(tram.entorn==EntornNivell.Espai||tram.entorn==EntornNivell.Planeta)?banc.motorEspai:banc.motorRiu;
        motor.clip=soMotor;motor.Play();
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
        if(motor!=null) motor.volume=SessioPartida.Instancia.PermetControl?BancSoRescue.Actual.motors:0;
    }
    private void Emetre(int quantitat)
    {
        if (MaterialParticules != null)
            particules.GetComponent<ParticleSystemRenderer>().sharedMaterial = MaterialParticules;
        particules.Play();
        particules.Emit(quantitat);
    }

}
