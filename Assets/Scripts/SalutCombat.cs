using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

// Salut comuna per a diana, enemic i boss. Un collider fill resol la mateixa entitat.
public sealed class SalutCombat : MonoBehaviour, ReceptorDany
{
    public EquipCombat equip = EquipCombat.Hostil;
    [Min(1)] public int vidaMaxima = 60;
    public bool retirarEnMorir = true;
    public bool gestionarFlaix = true;
    public bool respostaMortGenerica = true;
    public bool EnImpacte => Time.time < flaixFins;
    public bool AdmetDany { get; set; } = true;
    public UnityEvent enMorir = new UnityEvent();
    public event Action<SalutCombat> Mort;
    public event Action<ImpacteCombat> DanyRebut;
    public EquipCombat Equip => equip;
    public int Vida { get; private set; }
    public bool Destruit => Vida <= 0;
    private Renderer[] renderers;
    private MaterialPropertyBlock color;
    private float flaixFins;
    private Color[] colorsBase;
    private bool restaurarFlaix;
    private TextMeshPro indicador;
    private ObjectesCombat espai;

    private void Awake()
    {
        Vida = Mathf.Max(1, vidaMaxima);
        renderers = GetComponentsInChildren<Renderer>();
        color = new MaterialPropertyBlock();
        colorsBase=new Color[renderers.Length];
        for(int i=0;i<renderers.Length;i++)colorsBase[i]=renderers[i].sharedMaterial!=null&&renderers[i].sharedMaterial.HasProperty("_BaseColor")?renderers[i].sharedMaterial.GetColor("_BaseColor"):Color.white;
        espai = FindAnyObjectByType<ObjectesCombat>();
        Transform etiqueta = transform.Find("Vida");
        if (etiqueta != null) indicador = etiqueta.GetComponent<TextMeshPro>();
        ActualitzarEtiqueta();
    }
    public bool RebreImpacte(ImpacteCombat impacte)
    {
        if (Destruit || !AdmetDany || impacte.Dany <= 0 || !DanyCombat.Oposats(impacte.Equip, equip)
            || !SessioPartida.Instancia.PermetControl) return false;
        Vida = Mathf.Max(0, Vida - impacte.Dany);
        flaixFins = Time.time + 0.1f;
        ActualitzarEtiqueta();
        DanyRebut?.Invoke(impacte);
        if (Destruit)
        {
            foreach (Collider col in GetComponentsInChildren<Collider>()) col.enabled = false;
            if(respostaMortGenerica)
            {
                espai?.Efecte(transform.position, new Color(1f, 0.55f, 0.15f), 1.4f, 0.45f);
                espai?.So(ObjectesCombat.SoCombat.Destruccio);
            }
            Mort?.Invoke(this);
            enMorir.Invoke();
            if (retirarEnMorir) Destroy(gameObject);
        }
        return true;
    }
    private void ActualitzarEtiqueta() { if (indicador != null) indicador.text = Vida + " / " + vidaMaxima; }
    private void LateUpdate()
    {
        if(gestionarFlaix&&(EnImpacte||restaurarFlaix))
        {
            for(int i=0;i<renderers.Length;i++)
            {
                Renderer rend=renderers[i];if(rend==null||rend is ParticleSystemRenderer||rend.GetComponent<TMP_Text>()!=null)continue;
                rend.GetPropertyBlock(color);
                color.SetColor("_BaseColor",EnImpacte?Color.white:colorsBase[i]);rend.SetPropertyBlock(color);
            }
            restaurarFlaix=EnImpacte;
        }
        if (indicador != null && Camera.main != null) indicador.transform.rotation = Camera.main.transform.rotation;
    }
}
