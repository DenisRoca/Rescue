using UnityEngine;

// Director del escenario. Las secuencias evalúan poses; SessioPartida conserva el flujo del juego.
public sealed class PlaHistoria : MonoBehaviour
{
    public GuioHistoria guio;
    public Camera cameraPla;
    public Light llumPrincipal;
    public CaptiusHistoria captius;
    public PersonaHistoria protagonistaActor;
    public TentacleHistoria tentacleActor;
    public VisualOvniHistoria ovniActor;
    public Transform submarí, avio, nau, moll, aigua, terra, capsula, canviVehicle;
    public GameObject fonsRiu, fonsCel, fonsPlaneta;
    public LineRenderer raig;
    public EfectesHistoria efectes;
    public PlaMoll plaMoll = new PlaMoll();
    public PlaDrac plaDrac = new PlaDrac();
    public PlaAbduccio plaAbduccio = new PlaAbduccio();
    public PlaReencontre plaReencontre = new PlaReencontre();
    public Transform[] heliceSub, alesAvio, aletesNau;
    public Transform amic => captius.amic.transform;
    public Transform protagonista => protagonistaActor.transform;
    public Transform drac => captius.drac.transform;
    public Transform mandibula => captius.drac.mandibula;
    public Transform tentacle => tentacleActor.transform;
    public Transform ovni => ovniActor.transform;
    public MomentHistoria Moment { get; private set; }
    public float Progres { get; private set; }
    public GuioHistoria.Pla Dades { get; private set; }
    private VisualVehicle subVisual, avioVisual, nauVisual;
    private Transform[] parts;
    private Quaternion[] rotacions;
    private Vector3[] escales;
    private int properSo;
    public void Preparar(MomentHistoria moment)
    {
        Moment = moment; Dades = guio.Llegir(moment); properSo = 0;
        if (parts == null)
        {
            subVisual = submarí.GetComponentInChildren<VisualVehicle>(); avioVisual = avio.GetComponentInChildren<VisualVehicle>(); nauVisual = nau.GetComponentInChildren<VisualVehicle>();
            parts = new Transform[heliceSub.Length + alesAvio.Length + aletesNau.Length];
            heliceSub.CopyTo(parts, 0); alesAvio.CopyTo(parts, heliceSub.Length); aletesNau.CopyTo(parts, heliceSub.Length + alesAvio.Length);
            rotacions = new Quaternion[parts.Length]; escales = new Vector3[parts.Length];
            for (int i = 0; i < parts.Length; ++i) { rotacions[i] = parts[i].localRotation; escales[i] = parts[i].localScale; }
        }
        moll.gameObject.SetActive(moment == MomentHistoria.Muelle);
        aigua.gameObject.SetActive(moment == MomentHistoria.Muelle || moment == MomentHistoria.Drac);
        terra.gameObject.SetActive(moment == MomentHistoria.Reencontre);
        fonsRiu.SetActive(moment == MomentHistoria.Muelle || moment == MomentHistoria.Drac);
        fonsCel.SetActive(moment == MomentHistoria.Abduccio);
        fonsPlaneta.SetActive(moment == MomentHistoria.Reencontre);
        drac.gameObject.SetActive(moment != MomentHistoria.Muelle);
        tentacle.gameObject.SetActive(moment == MomentHistoria.Muelle || moment == MomentHistoria.Drac);
        ovni.gameObject.SetActive(moment == MomentHistoria.Abduccio || moment == MomentHistoria.Reencontre);
        capsula.gameObject.SetActive(moment == MomentHistoria.Reencontre);
        amic.gameObject.SetActive(true); protagonista.gameObject.SetActive(true);
        cameraPla.backgroundColor = moment == MomentHistoria.Reencontre ? new Color(0.025f, 0.035f, 0.075f) : new Color(0.38f, 0.64f, 0.75f);
        Animar(0);
    }
    public void Animar(float t)
    {
        t = Progres = Mathf.Clamp01(t);
        for (int i = 0; i < parts.Length; ++i) { parts[i].localRotation = rotacions[i]; parts[i].localScale = escales[i]; }
        for (int i = 0; i < heliceSub.Length; ++i) heliceSub[i].localRotation *= Quaternion.Euler(0, 0, t * Dades.durada * 720);
        submarí.gameObject.SetActive(false); avio.gameObject.SetActive(false); nau.gameObject.SetActive(false);
        raig.enabled = false; canviVehicle.gameObject.SetActive(false);
        switch (Moment)
        {
            case MomentHistoria.Muelle: plaMoll.Avaluar(this, t); break;
            case MomentHistoria.Drac: plaDrac.Avaluar(this, t); break;
            case MomentHistoria.Abduccio: plaAbduccio.Avaluar(this, t); break;
            case MomentHistoria.Reencontre: plaReencontre.Avaluar(this, t); break;
        }
        ovniActor.Posar(t * Dades.durada, Moment == MomentHistoria.Reencontre ? 0.6f + Pas(t, 0, 0.25f) * 0.4f : 0);
        PosarCamera(t);
        while (properSo < Dades.sons.Length && t >= Dades.sons[properSo].progres)
        {
            GuioHistoria.So so = Dades.sons[properSo++]; Vector3 punt = transform.TransformPoint(Focus(so.origen));
            if (so.tipus == SoHistoria.Aigua) punt.y = aigua.position.y;
            efectes.Emetre(so.tipus, punt);
        }
    }
    public void AssentarProtagonista(Transform vehicle)
    {
        VisualVehicle visual = vehicle == submarí ? subVisual : vehicle == avio ? avioVisual : nauVisual;
        protagonistaActor.Posar(GestPersona.Assegut, Progres * Dades.durada);
        protagonista.rotation = vehicle.rotation;
        protagonistaActor.ColocarCintura(visual.cabina.position + vehicle.up * 0.1f);
    }
    public void Transformar(bool capEspai, float fase)
    {
        fase = Mathf.Clamp01(fase);
        Transform primer = capEspai ? avio : submarí, segon = capEspai ? nau : avio;
        primer.gameObject.SetActive(fase < 0.5f); segon.gameObject.SetActive(fase >= 0.5f);
        float plegar = Pas(fase, 0, 0.5f), desplegar = Pas(fase, 0.5f, 1);
        if (!capEspai)
            for (int i = 0; i < heliceSub.Length; ++i) heliceSub[i].localRotation = rotacions[i] * Quaternion.Euler(plegar * 90, 0, Progres * Dades.durada * 720);
        for (int i = 0; i < alesAvio.Length; ++i)
        {
            float plegat = capEspai ? plegar : 1 - desplegar;
            int k = heliceSub.Length + i;
            alesAvio[i].localRotation = rotacions[k] * Quaternion.Euler(0, 0, (i == 0 ? -1 : 1) * 86 * plegat);
        }
        for (int i = 0; i < aletesNau.Length; ++i)
        {
            int k = heliceSub.Length + alesAvio.Length + i;
            aletesNau[i].localRotation = rotacions[k] * Quaternion.Euler(0, 0, (i == 0 ? -1 : 1) * 80 * (1 - desplegar));
        }
        canviVehicle.gameObject.SetActive(fase > 0.02f && fase < 0.98f);
        canviVehicle.position = primer.position; canviVehicle.localScale = Vector3.one * (1.3f + Mathf.Sin(fase * Mathf.PI) * 0.5f);
        canviVehicle.localRotation = Quaternion.Euler(0, fase * 150, fase * 210);
        AssentarProtagonista(fase < 0.5f ? primer : segon);
    }
    public Vector3 Focus(FocusHistoria focus)
    {
        Vector3 p = focus == FocusHistoria.Amic ? captius.amic.cintura.position : focus == FocusHistoria.Protagonista ? protagonistaActor.cap.position
            : focus == FocusHistoria.Drac ? captius.drac.cap.position : focus == FocusHistoria.Ovni ? ovni.position
            : focus == FocusHistoria.Reunio ? (captius.amic.cap.position + protagonistaActor.cap.position) * 0.5f : transform.position;
        return transform.InverseTransformPoint(p);
    }
    private void PosarCamera(float t)
    {
        int i = 0; while (i + 1 < Dades.preses.Length && t >= Dades.preses[i + 1].inici) ++i;
        GuioHistoria.Presa presa = Dades.preses[i];
        float fi = i + 1 < Dades.preses.Length ? Dades.preses[i + 1].inici : 1;
        float f = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(presa.inici, fi, t));
        cameraPla.transform.localPosition = Vector3.Lerp(presa.cameraInici, presa.cameraFi, f);
        cameraPla.transform.LookAt(transform.TransformPoint(Focus(presa.focus) + presa.mira)); cameraPla.fieldOfView = presa.campVisual;
    }
    public static float Pas(float t, float a, float b) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, t));
}
