using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Splines;
using static EstilInterficie;
using static InstrumentCabina;
using Forma = InstrumentCabina.Forma;

public sealed class InterficiePartida : MonoBehaviour
{
    private CanvasGroup fos;
    private Canvas canvasHud;
    private GameObject finestra, hud, hudBoss, missatge;
    private TextMeshProUGUI vides, escut, bombes, laser, roll, lloc, avis, nomBoss, ajuda, titol, descripcio, textAccio, estatCurt;
    private RectTransform barraEscut, barraBoss, barraRoll, barraProgres, mira;
    private Image escutColor, centreMira;
    private InstrumentCabina simbolAvis, placaAvis, simbolPremi;
    private TextMeshProUGUI premi;
    private CanvasGroup grupAvis;
    private float premiFins, iniciAvis;
    private GameObject marcaImpacte, marcaBloqueig, marcaBlanc;
    private Button botoAccio;
    private FasePartida fase;
    private float avisFins, entrada;
    private Jugador anterior;
    private SplineAnimate rail;
    private int ultimEscut = -1, ultimesVides = -1, ultimesBombes = -1, ultimaVidaBoss = -1, ultimEstatBoss = -1;
    private bool? doble;
    private string ultimRoll;
    private int ultimCP = -1;
    private TramNivell tramPrevi;
    private bool carregava;
    public float AlfaFos { get => fos.alpha; set { fos.alpha = Mathf.Clamp01(value); fos.blocksRaycasts = fos.alpha > .001f; } }
    private void Awake()
    {
        var pantalla = Nou(transform, "InterficieSessio", Vector2.zero, Vector2.zero, Vector2.one * .5f);
        Omplir(pantalla); var c = pantalla.gameObject.AddComponent<Canvas>(); canvasHud=c; c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 100;
        var sc = pantalla.gameObject.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1280,720); sc.matchWidthOrHeight = .5f; pantalla.gameObject.AddComponent<GraphicRaycaster>();
        hud = Nou(pantalla,"HUDCombat",Vector2.zero,Vector2.zero,Vector2.one*.5f).gameObject; Omplir((RectTransform)hud.transform);
        var esquerra = Panell(hud.transform,"EscutPanell",new Vector2(24,-22),new Vector2(256,86),Vector2.up,Fons).transform;
        FonsDe(esquerra);
        Icona(esquerra,Forma.Escut,new Vector2(13,-11),24);
        Text(esquerra,"Etiqueta","ESCUT",15,new Vector2(42,-11),new Vector2(100,24),Vector2.up).color=Suau;
        escut=Text(esquerra,"Valor","",26,new Vector2(-16,-8),new Vector2(142,36),Vector2.one,TextAlignmentOptions.Right);
        barraEscut=Barra(esquerra,"Escut",new Vector2(16,-56),new Vector2(224,6),Cian); escutColor=barraEscut.GetComponent<Image>();
        estatCurt=Text(esquerra,"EstatEscut","SISTEMES OPERATIUS",12,new Vector2(16,-66),new Vector2(224,18),Vector2.up);
        var dreta=Panell(hud.transform,"RecursosPanell",new Vector2(-24,-22),new Vector2(190,86),Vector2.one,Fons).transform;
        FonsDe(dreta);
        Icona(dreta,Forma.Nau,new Vector2(12,-11),21);
        Icona(dreta,Forma.Bomba,new Vector2(12,-41),21).color = new Color(1,.74f,.25f);
        vides=Text(dreta,"Vides","",18,new Vector2(40,-9),new Vector2(145,28),Vector2.up);
        bombes=Text(dreta,"Bombes","",18,new Vector2(40,-39),new Vector2(145,26),Vector2.up);
        Text(dreta,"BombaControl","CLIC DRET · ÀREA",11,new Vector2(16,-68),new Vector2(158,15),Vector2.up).color=Suau;
        var peu=Panell(hud.transform,"EquipPanell",new Vector2(24,22),new Vector2(256,80),Vector2.zero,Fons).transform;
        FonsDe(peu);
        Icona(peu,Forma.Laser,new Vector2(13,-12),19);
        laser=Text(peu,"Laser","",17,new Vector2(40,-9),new Vector2(207,25),Vector2.up);
        roll=Text(peu,"Roll","",15,new Vector2(16,-37),new Vector2(224,22),Vector2.up);
        barraRoll=Barra(peu,"RecarregaRoll",new Vector2(16,-64),new Vector2(224,4),Cian);
        FonsDe(Panell(hud.transform,"Navegacio",new Vector2(-14,12),new Vector2(235,64),Vector2.right,Fons).transform);
        lloc=Text(hud.transform,"Tram","",15,new Vector2(-24,43),new Vector2(245,28),Vector2.right,TextAlignmentOptions.Right);
        barraProgres=Barra(hud.transform,"Progres",new Vector2(-24,22),new Vector2(190,3),Cian,Vector2.right);
        var consell = Panell(hud.transform,"AjudaBreu",new Vector2(0,25),new Vector2(555,38),new Vector2(.5f,0),Fons);
        FonsDe(consell.transform);
        ajuda=Text(consell.transform,"Controls","",16,Vector2.zero,new Vector2(521,38),Vector2.one*.5f,TextAlignmentOptions.Center);
        consell.gameObject.SetActive(false);
        missatge=Panell(hud.transform,"Missatge",new Vector2(0,91),new Vector2(640,45),new Vector2(.5f,0),Fons).gameObject;
        grupAvis=missatge.AddComponent<CanvasGroup>();
        placaAvis=FonsDe(missatge.transform);
        simbolAvis=Icona(missatge.transform,Forma.Objectiu,new Vector2(14,-10),25);
        var recurs=Panell(hud.transform,"Recurs",new Vector2(-24,-116),new Vector2(223,35),Vector2.one,Fons).transform;
        FonsDe(recurs);
        simbolPremi=Icona(recurs,Forma.Premi,new Vector2(12,-9),17);
        premi=Text(recurs,"Premi","",15,new Vector2(35,-2),new Vector2(182,31),Vector2.up);
        recurs.gameObject.SetActive(false);
        avis=Text(missatge.transform,"Avis","",19,Vector2.zero,Vector2.zero,Vector2.one*.5f,TextAlignmentOptions.Center);
        Omplir(avis.rectTransform); avis.rectTransform.offsetMin=new Vector2(43,3); avis.rectTransform.offsetMax=new Vector2(-14,-3);
        hudBoss=Panell(hud.transform,"HUDBoss",new Vector2(0,-22),new Vector2(440,65),new Vector2(.5f,1),Fons).gameObject;
        FonsDe(hudBoss.transform).color = Coral;
        nomBoss=Text(hudBoss.transform,"NomBoss","",17,new Vector2(14,-6),new Vector2(412,30),Vector2.up,TextAlignmentOptions.Center);
        barraBoss=Barra(hudBoss.transform,"VidaBoss",new Vector2(14,-45),new Vector2(412,5),Coral);
        mira=Nou(hud.transform,"Reticula",Vector2.zero,new Vector2(24,24),Vector2.one*.5f);
        for(int i=0;i<4;i++)
        {
            var l=Panell(mira,"Braç"+i,Vector2.zero,new Vector2(6,2),Vector2.one*.5f,Cian).rectTransform;
            l.anchoredPosition=Quaternion.Euler(0,0,i*90)*new Vector3(10,0,0); l.localRotation=Quaternion.Euler(0,0,i*90);
        }
        centreMira=Panell(mira,"Centre",Vector2.zero,new Vector2(2,2),Vector2.one*.5f,Cian);
        marcaImpacte=Nou(mira,"ImpacteConfirmat",Vector2.zero,Vector2.zero,Vector2.one*.5f).gameObject;
        for(int i=0;i<4;i++)
        {
            var l=Panell(marcaImpacte.transform,"Traç"+i,Vector2.zero,new Vector2(7,2),Vector2.one*.5f,Color.white).rectTransform;
            l.anchoredPosition=Quaternion.Euler(0,0,45+i*90)*new Vector3(7,0,0);l.localRotation=Quaternion.Euler(0,0,45+i*90);
        }
        marcaBloqueig=Nou(mira,"Bloquejat",Vector2.zero,Vector2.zero,Vector2.one*.5f).gameObject;
        for(int i=0;i<2;i++)Panell(marcaBloqueig.transform,"Placa"+i,new Vector2(0,i==0?5:-5),new Vector2(9,2),Vector2.one*.5f,Coral);
        marcaBlanc=Nou(mira,"BlancAdquirit",Vector2.zero,Vector2.zero,Vector2.one*.5f).gameObject;
        for(int i=0;i<2;i++)Panell(marcaBlanc.transform,"Claudator"+i,new Vector2(i==0?-16:16,0),new Vector2(2,10),Vector2.one*.5f,Cian);
        finestra=Panell(pantalla,"Finestra",Vector2.zero,Vector2.zero,Vector2.one*.5f,new Color(.01f,.025f,.045f,.90f)).gameObject; Omplir((RectTransform)finestra.transform);
        var modal=Panell(finestra.transform,"Targeta",Vector2.zero,new Vector2(840,380),Vector2.one*.5f,Fons).transform;
        FonsDe(modal);
        titol=Text(modal,"Titol","",42,new Vector2(0,105),new Vector2(780,64),Vector2.one*.5f,TextAlignmentOptions.Center);
        titol.fontStyle = FontStyles.Bold | FontStyles.Italic;
        titol.characterSpacing = 4;
        titol.color = Cian;
        descripcio=Text(modal,"Descripcio","",20,new Vector2(0,8),new Vector2(760,116),Vector2.one*.5f,TextAlignmentOptions.Center);
        botoAccio=Boto(modal,"Accio","",new Vector2(-198,-115),new Vector2(376,54));textAccio=botoAccio.GetComponentInChildren<TextMeshProUGUI>();botoAccio.onClick.AddListener(AccioPrincipal);
        var menu=Boto(modal,"Menu","MENÚ PRINCIPAL",new Vector2(198,-115),new Vector2(376,54));menu.onClick.AddListener(()=>SessioPartida.Instancia.TornarAlMenu());
        // Reservem els laterals per a la fletxa i la marca de selecció.
        foreach (var b in new[] { botoAccio, menu })
        {
            var text = b.GetComponentInChildren<TextMeshProUGUI>();
            text.fontSize = 19;
            text.margin = new Vector4(42,0,42,0);
        }
        botoAccio.navigation=new Navigation{mode=Navigation.Mode.Explicit,selectOnRight=menu,selectOnLeft=menu};
        menu.navigation=new Navigation{mode=Navigation.Mode.Explicit,selectOnRight=botoAccio,selectOnLeft=botoAccio};
        var coberta=Panell(pantalla,"Fos",Vector2.zero,Vector2.zero,Vector2.one*.5f,Color.black);Omplir(coberta.rectTransform);
        fos=coberta.gameObject.AddComponent<CanvasGroup>();coberta.raycastTarget=true;AlfaFos=1;finestra.SetActive(false);hud.SetActive(false);
    }
    private static RectTransform Barra(Transform pare,string nom,Vector2 pos,Vector2 mida,Color tint,Vector2? ancora=null)
    {
        var f=Panell(pare,nom+"Fons",pos,mida,ancora??Vector2.up,new Color(.12f,.23f,.28f)).rectTransform;
        var b=Panell(f,nom+"Actual",Vector2.zero,Vector2.zero,Vector2.zero,tint).rectTransform;Omplir(b);return b;
    }
    public void Actualitzar(EstatPartida estat,bool carregant)
    {
        fase=estat.Fase;
        hud.SetActive(fase!=FasePartida.Menu&&!carregant);
        bool mostrar=!carregant&&(fase==FasePartida.Pausa||fase==FasePartida.Derrota||fase==FasePartida.FiTram||fase==FasePartida.Victoria);
        bool nou=mostrar&&!finestra.activeSelf;finestra.SetActive(mostrar);
        if((carregant&&!carregava)||fase==FasePartida.Menu)avisFins=premiFins=0;
        carregava=carregant;
        if(!mostrar)return;
        switch(fase)
        {
            case FasePartida.Victoria:titol.text="AMIC RESCATAT!";descripcio.text="L'OVNI ha caigut. El teu amic torna amb tu.\nGràcies per arribar fins al final de Rescue.";textAccio.text="NOVA PARTIDA";break;
            case FasePartida.Derrota:titol.text="MISSIÓ INTERROMPUDA";descripcio.text="No queden vides.\nTorna a començar i recupera el teu amic.";textAccio.text="TORNAR-HO A INTENTAR";break;
            case FasePartida.FiTram:titol.text="FINAL DEL TRAM";descripcio.text="Has arribat al final del recorregut.";textAccio.text="REPETIR";break;
            default:titol.text="PAUSA";descripcio.text="WASD · moure     Ratolí · apuntar     Clic · làser\nClic dret · bomba     Q/E · roll     Esc · continuar\n\nAccessos: 0 inici · 1 cel · 2 espai · 3 boss";textAccio.text="CONTINUAR";break;
        }
        if(nou)EventSystem.current?.SetSelectedGameObject(botoAccio.gameObject);
    }
    private void Update()
    {
        var s=SessioPartida.Instancia;var j=s.JugadorActual;
        if(j!=anterior)
        {
            anterior=j;entrada=Time.time;rail=j!=null?j.GetComponentInParent<SplineAnimate>():null;
            ultimEscut=ultimesVides=ultimesBombes=ultimCP=-1;doble=null;
        }
        bool cinema=s.Historia.Activa;
        hud.SetActive(s.Estat.Fase!=FasePartida.Menu&&!s.Carregant&&!cinema);
        if(j==null||!hud.activeSelf){mira.gameObject.SetActive(false);return;}
        if(ultimCP!=(int)s.Estat.Checkpoint||tramPrevi!=s.TramActual)
        {
            ultimCP=(int)s.Estat.Checkpoint;tramPrevi=s.TramActual;
            lloc.text=tramPrevi!=null?tramPrevi.nom+"  /  CP "+ultimCP:"PRÀCTICA";
        }
        var c=j.Combat;
        if(ultimEscut!=j.escut){ultimEscut=j.escut;escut.SetText("{0} / {1}",j.escut,j.EscutMaxim);}
        if(ultimesVides!=s.Estat.Vides){ultimesVides=s.Estat.Vides;vides.SetText("VIDES    {0}",ultimesVides);}
        if(ultimesBombes!=s.Estat.Bombes){ultimesBombes=s.Estat.Bombes;bombes.SetText("BOMBES   {0} / {1}",ultimesBombes,s.Estat.MaximBombes);}
        if(doble!=s.Estat.LaserDoble){doble=s.Estat.LaserDoble;laser.text=doble.Value?"LÀSER  II   /   DOBLE":"LÀSER  I   /   BÀSIC";laser.color=doble.Value?Cian:Tinta;}
        barraEscut.anchorMax=new Vector2(j.escut/(float)j.EscutMaxim,1);
        bool baix=j.escut<=25;escutColor.color=baix?Coral:Cian;estatCurt.text=baix?"!  ESCUT CRÍTIC":"SISTEMES OPERATIUS";estatCurt.color=baix?Coral:Suau;
        if(c!=null)
        {
            string estat=c.FentRoll?"ROLL  /  PROTECCIÓ BREU":c.RollDisponible>=1?"Q / E   ROLL PREPARAT":"ROLL  /  RECARREGANT";
            if(ultimRoll!=estat){ultimRoll=estat;roll.text=estat;}barraRoll.anchorMax=new Vector2(c.RollDisponible,1);
            mira.gameObject.SetActive(c.MiraVisible);
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)hud.transform,c.MiraPantalla,canvasHud.renderMode==RenderMode.ScreenSpaceOverlay?null:canvasHud.worldCamera,out var p);mira.anchoredPosition=p;
            marcaImpacte.SetActive(c.ImpacteRecent);marcaBloqueig.SetActive(!c.ImpacteRecent&&(c.BloqueigRecent||c.BlancProtegit));marcaBlanc.SetActive(c.BlancApuntat&&!c.BlancProtegit);
            centreMira.color=c.ImpacteRecent?Color.white:c.BlancProtegit?Coral:Cian;
        }
        var boss=s.BossActual;hudBoss.SetActive(boss!=null&&!boss.Salut.Destruit);
        if(boss!=null)
        {
            barraBoss.anchorMax=new Vector2(boss.Salut.Vida/(float)boss.Salut.vidaMaxima,1);
            int estat=(boss.Enrabiat?2:0)+(boss.Salut.AdmetDany?1:0);
            if(ultimaVidaBoss!=boss.Salut.Vida||ultimEstatBoss!=estat){ultimaVidaBoss=boss.Salut.Vida;ultimEstatBoss=estat;nomBoss.text="OVNI"+(boss.Enrabiat?"  /  FASE 2":"")+(boss.Salut.AdmetDany?"  /  NUCLI OBERT":"  =  NUCLI PROTEGIT");}
        }
        barraProgres.anchorMax=new Vector2(rail!=null?rail.NormalizedTime:0,1);
        missatge.SetActive(Time.time<avisFins);
        premi.transform.parent.gameObject.SetActive(Time.time<premiFins);
        if(missatge.activeSelf)
        {
            float t = Mathf.Clamp01(Mathf.Min(Time.time-iniciAvis,avisFins-Time.time)*8);
            grupAvis.alpha = t;
            ((RectTransform)missatge.transform).anchoredPosition = new Vector2(0,81+10*t);
        }
        bool practica=j.gameObject.scene.name=="PracticaCombat";
        string consell=practica?"PRÀCTICA · T: doble / R: bombes / H: dany / Maj+H: letal":s.PermetControl&&Time.time-entrada<2?"WASD · moure   /   Ratolí · apuntar   /   Clic · làser":"";
        if(practica&&(Time.time-entrada)%8>=4)consell="BOMBA · contacte o 120 m: explosió d’àrea / R: reposar";
        if(s.Estat.Fase==FasePartida.Morint)consell="NAU DESTRUÏDA · REENTRANT AL CHECKPOINT";
        if(ajuda.text!=consell)
        {
            ajuda.text=consell;
            ajuda.transform.parent.gameObject.SetActive(consell.Length>0);
        }
    }
    public void MostrarPremi(string text, Color color)
    {
        premi.text = text;
        simbolPremi.color = color;
        premiFins = Time.time + 1.25f;
    }

    public void MostrarAvis(string text, Color color, float durada)
    {
        avis.text = text;
        placaAvis.color = color;
        simbolAvis.Dibuixar(text.StartsWith("CHECKPOINT") ? Forma.Punt :
            color.r>.7f || text.StartsWith("RÀFEGA") ? Forma.Alerta : Forma.Objectiu, color);
        iniciAvis = Time.time;
        avisFins = iniciAvis + Mathf.Max(.1f,durada);
    }
    private void AccioPrincipal(){if(fase==FasePartida.Pausa)SessioPartida.Instancia.Continuar();else SessioPartida.Instancia.IniciarNovaPartida();}
}
