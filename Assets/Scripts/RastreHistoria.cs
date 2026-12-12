using UnityEngine;
using UnityEngine.Splines;

public sealed class RastreHistoria : MonoBehaviour
{
    public Transform figura;
    public TentacleHistoria actorTentacle;
    public CaptiusHistoria captius;
    public VisualOvniHistoria visualOvni;
    public EntornNivell entorn;
    public Vector2[] finestres = {new Vector2(0.01f,0.18f),new Vector2(0.38f,0.53f),new Vector2(0.81f,0.95f)};
    private SessioPartida sessio;
    private SplineAnimate rail;
    private float temps;
    private void Start()=>sessio=SessioPartida.Instancia;
    private void Update()
    {
        if(!sessio.PermetControl||sessio.JugadorActual==null)return;
        if(rail==null)rail=sessio.JugadorActual.GetComponentInParent<SplineAnimate>();
        temps+=Time.deltaTime;float progres=rail.NormalizedTime;int finestra=-1;
        for(int i=0;i<finestres.Length;++i)if(progres>=finestres[i].x&&progres<=finestres[i].y){finestra=i;break;}
        figura.gameObject.SetActive(finestra>=0);if(finestra<0)return;
        float fase=Mathf.InverseLerp(finestres[finestra].x,finestres[finestra].y,progres);
        float costat=finestra%2==0?1:-1;
        float sortir=PlaHistoria.Pas(fase,0.72f,1);
        Vector3 pos=new Vector3(costat*(8+Mathf.Sin(fase*Mathf.PI)*2+sortir*45),4.7f,Mathf.Lerp(66,86,fase));
        if(entorn==EntornNivell.Riu)pos=new Vector3(costat*(3.1f+sortir*3.5f),-1.1f,Mathf.Lerp(66,86,fase));
        transform.SetPositionAndRotation(rail.transform.TransformPoint(pos),rail.transform.rotation);
        if(actorTentacle!=null)actorTentacle.Posar(transform.TransformPoint(new Vector3(0,3.0f+Mathf.Sin(temps*2)*0.2f,0)),0,temps);
        if(captius!=null)captius.Posar(temps,visualOvni!=null?0.9f:0);
        if(visualOvni!=null)visualOvni.Posar(temps);
    }
}
