using UnityEngine;

// Propietari del color i l'actuació de les peces de cada família mecànica.
[RequireComponent(typeof(Enemic))]
public sealed class VisualEnemic : MonoBehaviour
{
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
    private void Awake()
    {
        objectes=GetComponentInParent<ObjectesCombat>();
        enemic=GetComponent<Enemic>();salut=GetComponent<SalutCombat>();bloc=new MaterialPropertyBlock();
        posCano=cano.localPosition;escalaReactor=reactor.localScale;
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
            Vector3 direccio=enemic.PuntFixat-torreta.position;
            if(direccio.sqrMagnitude>0.01f)torreta.rotation=Quaternion.LookRotation(-direccio,transform.up);
        }
        cano.localPosition=posCano+Vector3.forward*(Time.time<tretFins?0.18f:0);
        if(ales!=null)ales.localRotation=Quaternion.Euler(0,0,Mathf.Sin(Time.time*3)*6);
        reactor.localScale=Vector3.Scale(escalaReactor,new Vector3(1,1,enemic.Fase==FaseEnemic.Carrega?2.2f:avis?1.5f:1));
        visor.GetPropertyBlock(bloc);
        Color c=Time.time<copFins?Color.white:avis?new Color(1,0.65f,0.08f):enemic.tipus==TipusEnemic.Torreta?Color.red:Color.cyan;
        bloc.SetColor("_BaseColor",c);bloc.SetColor("_EmissionColor",c*(avis?1.6f:0.6f));visor.SetPropertyBlock(bloc);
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
