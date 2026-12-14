using UnityEngine;

// Propietari del color i l'actuació de les peces de cada família mecànica.
[RequireComponent(typeof(Enemic))]
public sealed class VisualEnemic : MonoBehaviour
{
    [HideInInspector] public int versioGuia;
    public Transform torreta, cano, ales, reactor;
    public Renderer visor;
    public Transform[] fragments;
    private Enemic enemic;
    private SalutCombat salut;
    private ObjectesCombat objectes;
    private MaterialPropertyBlock bloc;
    private float copFins, tretFins;
    private int trets;
    private Vector3 posCano, escalaReactor;
    private Gradient gradientAvis;
    private readonly GradientColorKey[] colorsAvis=new GradientColorKey[2];
    private readonly GradientAlphaKey[] alfaAvis={new GradientAlphaKey(.85f,0),new GradientAlphaKey(.8f,.9f),new GradientAlphaKey(0,1)};
    private void Awake()
    {
        objectes=GetComponentInParent<ObjectesCombat>();
        enemic=GetComponent<Enemic>();salut=GetComponent<SalutCombat>();bloc=new MaterialPropertyBlock();
        posCano=cano.localPosition;escalaReactor=reactor.localScale;
        gradientAvis=new Gradient();
    }
    private void OnEnable(){salut=GetComponent<SalutCombat>();salut.DanyRebut+=Cop;salut.Mort+=Mort;}
    private void OnDisable(){salut.DanyRebut-=Cop;salut.Mort-=Mort;}
    private void Cop(ImpacteCombat impacte){copFins=Time.time+0.12f;}
    private void LateUpdate()
    {
        if(!SessioPartida.Instancia.PermetControl)return;
        bool avis=enemic.Fase==FaseEnemic.Avis;
        if(trets!=enemic.TretsEmesos){trets=enemic.TretsEmesos;tretFins=Time.time+0.16f;}
        if(torreta!=null&&avis)
        {
            Vector3 direccio=enemic.PuntTretPrevist-torreta.position;
            if(direccio.sqrMagnitude>0.01f)torreta.rotation=Quaternion.LookRotation(-direccio,transform.up);
        }
        cano.localPosition=posCano+Vector3.forward*(Time.time<tretFins?0.18f:0);
        ActualitzarGuia(avis);
        if(ales!=null)ales.localRotation=Quaternion.Euler(0,0,Mathf.Sin(Time.time*3)*6);
        reactor.localScale=Vector3.Scale(escalaReactor,new Vector3(1,1,enemic.Fase==FaseEnemic.Carrega?2.2f:avis?1.5f:1));
        visor.GetPropertyBlock(bloc);
        Color c=Time.time<copFins?Color.white:avis?new Color(1,0.65f,0.08f):enemic.tipus==TipusEnemic.Torreta?Color.red:Color.cyan;
        bloc.SetColor("_BaseColor",c);bloc.SetColor("_EmissionColor",c*(avis?1.6f:0.6f));visor.SetPropertyBlock(bloc);
    }
    // Prolonga el mateix raig balístic: l'extrem d'intercepció futura no talla l'avís a mig camí.
    public static Vector3 FinalGuia(Vector3 origen,Vector3 desti,Transform rail)
    {
        Vector3 direccio=(desti-origen).normalized;
        if(rail!=null)
        {
            Vector3 o=rail.InverseTransformPoint(origen),d=rail.InverseTransformDirection(direccio);
            if(d.z<-.001f)
            {
                float t=(-1.5f-o.z)/d.z;
                if(t>0&&t<180)return origen+direccio*t;
            }
        }
        return origen+direccio*Mathf.Min(180,Vector3.Distance(origen,desti)+6);
    }
    private void ActualitzarGuia(bool activa)
    {
        if(!activa)return;
        Vector3 origen=enemic.emissor.position,desti=enemic.PuntTretPrevist;
        float t=Mathf.Clamp01(enemic.TempsFase/enemic.tempsAvis);
        Color c=enemic.tipus==TipusEnemic.Embestidor?new Color(1,.25f,.48f):new Color(1,.64f,.12f);
        c=Color.Lerp(c,new Color(1,.94f,.7f),t*t*.6f);
        var linia=enemic.trajectoria;
        if(linia!=null)
        {
            linia.SetPosition(0,origen);linia.SetPosition(1,FinalGuia(origen,desti,enemic.MarcRail));
            colorsAvis[0]=new GradientColorKey(c,0);colorsAvis[1]=new GradientColorKey(c,1);
            gradientAvis.SetKeys(colorsAvis,alfaAvis);linia.colorGradient=gradientAvis;
            linia.startWidth=Mathf.Lerp(.022f,.038f,t);linia.endWidth=.008f;
        }
        if(enemic.avis!=null)
        {
            enemic.avis.position=origen+(desti-origen).normalized*.03f;
            if(Camera.main!=null)enemic.avis.rotation=Camera.main.transform.rotation;
            enemic.avis.localScale=Vector3.one*(.22f+.08f*t+Mathf.Sin(enemic.TempsFase*18)*.015f);
        }
    }
    private void Mort(SalutCombat mort)
    {
        // La salut ha retirat tots els colliders abans de desprendre la geometria.
        objectes.Efecte(transform.position,enemic.tipus==TipusEnemic.Torreta?new Color(1,.5f,.1f):enemic.tipus==TipusEnemic.Patruller?Color.cyan:new Color(1,.1f,.3f),enemic.tipus==TipusEnemic.Embestidor?1.1f:.8f,.3f);
        objectes.So(enemic.tipus==TipusEnemic.Torreta?ObjectesCombat.SoCombat.TorretaTrencada:enemic.tipus==TipusEnemic.Patruller?ObjectesCombat.SoCombat.PatrullaTrencada:ObjectesCombat.SoCombat.ArietTrencat);
        Transform v=enemic.visual;v.SetParent(transform.parent,true);
        var retirada=v.gameObject.AddComponent<RetiradaEnemic>();retirada.Preparar(fragments,enemic.tipus);
    }
}
