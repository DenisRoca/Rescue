using UnityEngine;

// Flaix curt, espurnes i contorn obert: mai una esfera opaca davant dels perills.
public sealed class EfecteCombat : MonoBehaviour
{
    [HideInInspector] public bool presentacioInstalada;
    private float inici, durada, radi;
    private LineRenderer ona;
    private readonly Vector3[] punts = new Vector3[24];
    private Color tint;
    private MaterialPropertyBlock bloc;
    public void Preparar(Color color, float mida, float temps)
    {
        bloc=new MaterialPropertyBlock();inici=Time.time;durada=Mathf.Max(.05f,temps);radi=mida;tint=color;
        var rend=GetComponent<Renderer>();rend.enabled=false;
        transform.localScale=Vector3.one;
        ona=gameObject.AddComponent<LineRenderer>();ona.sharedMaterial=rend.sharedMaterial;ona.useWorldSpace=false;
        ona.loop=true;ona.positionCount=24;ona.startWidth=ona.endWidth=radi<.2f?.025f:.045f;
        // Contorn al pla de la pantalla; la bomba té un anell horitzontal de radi real.
        if(radi>=2)transform.rotation=Quaternion.Euler(90,0,0);
        else if(Camera.main!=null)transform.rotation=Camera.main.transform.rotation;
        var obj=new GameObject("Espurnes");obj.transform.SetParent(transform,false);
        var ps=obj.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=ps.main;main.playOnAwake=false;main.loop=false;main.simulationSpace=ParticleSystemSimulationSpace.World;
        main.startLifetime=Mathf.Min(temps,.45f);main.startSpeed=Mathf.Clamp(radi*3,1,6);
        main.startSize=Mathf.Clamp(radi*.055f,.025f,.10f);main.startColor=new ParticleSystem.MinMaxGradient(color,Color.white);main.maxParticles=32;
        var em=ps.emission;em.enabled=false;var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.03f;
        var pr=ps.GetComponent<ParticleSystemRenderer>();pr.sharedMaterial=rend.sharedMaterial;pr.renderMode=ParticleSystemRenderMode.Stretch;pr.lengthScale=1.6f;pr.velocityScale=.05f;
        ps.Play();ps.Emit(radi<.2f?3:radi<1?9:24);
    }
    private void Update()
    {
        float t=(Time.time-inici)/durada;if(t>=1){Destroy(gameObject);return;}
        float r=Mathf.Lerp(.04f,radi,1-(1-t)*(1-t));
        for(int i=0;i<punts.Length;i++){float a=i*Mathf.PI*2/punts.Length;punts[i]=new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a)*r,0);}
        ona.SetPositions(punts);Color c=tint;c.a*=1-t;ona.startColor=ona.endColor=c;bloc.SetColor("_BaseColor",Color.white);ona.SetPropertyBlock(bloc);ona.widthMultiplier=Mathf.Lerp(.045f,.006f,t);
    }
}
