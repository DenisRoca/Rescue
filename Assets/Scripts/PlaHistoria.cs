using UnityEngine;

// Animació de plans curts amb formes articulades i models originals, sense físiques.
public sealed class PlaHistoria : MonoBehaviour
{
    public Camera cameraPla;
    public Transform amic, protagonista, drac, mandibula, ovni, tentacle, capsula, submarí, avio, nau, moll, aigua, terra;
    public Transform[] articulacions, ales;
    public LineRenderer raig;
    public Transform canviVehicle;
    private MomentHistoria moment;
    private AudioSource audioPla;
    private AudioClip ascens, sorpresa;
    private int soFet;
    private MaterialPropertyBlock colorCanvi;
    public void Preparar(MomentHistoria valor)
    {
        moment = valor; soFet = 0;
        colorCanvi = new MaterialPropertyBlock();
        audioPla = gameObject.AddComponent<AudioSource>(); audioPla.volume = 0.25f;
        ascens = EfectesJugador.CrearSo("AscensHistoria", 0.6f, 160, 900, 0.12f);
        sorpresa = EfectesJugador.CrearSo("SorpresaHistoria", 0.35f, 600, 220, 0.1f);
        cameraPla.backgroundColor = moment == MomentHistoria.Muelle || moment == MomentHistoria.Drac
            ? new Color(0.18f, 0.47f, 0.64f) : new Color(0.025f, 0.01f, 0.08f);
        moll.gameObject.SetActive(moment == MomentHistoria.Muelle);
        aigua.gameObject.SetActive(moment == MomentHistoria.Muelle || moment == MomentHistoria.Drac);
        terra.gameObject.SetActive(moment == MomentHistoria.Reencontre);
        tentacle.gameObject.SetActive(moment == MomentHistoria.Muelle || moment == MomentHistoria.Drac);
        drac.gameObject.SetActive(moment != MomentHistoria.Muelle);
        ovni.gameObject.SetActive(moment == MomentHistoria.Abduccio || moment == MomentHistoria.Reencontre);
        protagonista.gameObject.SetActive(moment == MomentHistoria.Muelle || moment == MomentHistoria.Reencontre);
        capsula.gameObject.SetActive(moment == MomentHistoria.Reencontre);
        AnimaVehicles(0); Animar(0);
    }
    private static float Pas(float t, float a, float b) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, t));
    public void Animar(float t)
    {
        t = Mathf.Clamp01(t);
        bool moll = moment == MomentHistoria.Muelle;
        cameraPla.fieldOfView = moll ? 35 : 38;
        cameraPla.transform.localPosition = moll ? Vector3.Lerp(new Vector3(-1, 4, -17), new Vector3(-0.7f, 3.8f, -16), t)
            : Vector3.Lerp(new Vector3(0, 6, -21), new Vector3(0.6f, 5.6f, -20), t);
        cameraPla.transform.LookAt(transform.TransformPoint(moll ? new Vector3(-2, 1.2f, 0) : new Vector3(0.6f, 3.2f, 0)));
        foreach (Transform ala in ales) ala.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 36) * 18 * (ala.localPosition.x < 0 ? 1 : -1));
        for (int i = 0; i < articulacions.Length; ++i)
            articulacions[i].localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 8 + i * 0.4f) * 7);
        drac.localPosition = new Vector3(3.2f, 3.2f + Mathf.Sin(t * 12) * 0.18f, 1);
        drac.localRotation = Quaternion.Euler(0, 0, 0);
        ovni.localPosition = new Vector3(2.5f, 7.8f, 2);
        protagonista.localPosition = new Vector3(-4.8f, 0.8f, -0.5f);
        mandibula.localRotation = Quaternion.Euler(0, 0, 22);
        raig.enabled = false;
        if (moment == MomentHistoria.Muelle)
        {
            tentacle.localPosition = new Vector3(1, -5 + Pas(t, 0.12f, 0.4f) * 5 - Pas(t, 0.63f, 0.9f) * 5, 0);
            amic.localPosition = Vector3.Lerp(new Vector3(-1, 0.9f, -0.4f), new Vector3(1.1f, 1.9f, -0.5f), Pas(t, 0.35f, 0.55f));
            amic.localPosition += Vector3.down * Pas(t, 0.63f, 0.9f) * 6;
            protagonista.localPosition = Vector3.Lerp(new Vector3(-4.8f, 0.8f, -0.5f), submarí.localPosition + new Vector3(0, 0.45f, -0.4f), Pas(t, 0.65f, 0.92f));
            protagonista.gameObject.SetActive(t < 0.94f);
        }
        else if (moment == MomentHistoria.Drac)
        {
            tentacle.localPosition = new Vector3(-4.3f, -1.6f - Pas(t, 0.35f, 0.8f) * 5, 0);
            Vector3 boca = drac.localPosition + new Vector3(-2.2f, 0.1f, -0.45f);
            float vol = Pas(t, 0.15f, 0.65f);
            amic.localPosition = Vector3.Lerp(new Vector3(-4, 0.8f, -0.4f), boca, vol) + Vector3.up * Mathf.Sin(vol * Mathf.PI) * 3.8f;
            amic.localScale = Vector3.one * Mathf.Lerp(1, 0.3f, Pas(t, 0.6f, 0.73f));
            mandibula.localRotation = Quaternion.Euler(0, 0, 38 * (1 - Pas(t, 0.62f, 0.8f)));
            drac.localPosition += new Vector3(4, 2, 0) * Pas(t, 0.78f, 1);
        }
        else if (moment == MomentHistoria.Abduccio)
        {
            drac.localPosition += Vector3.up * Pas(t, 0.25f, 0.8f) * 4;
            drac.localScale = Vector3.one * Mathf.Lerp(1, 0.12f, Pas(t, 0.5f, 0.86f));
            amic.localPosition = drac.localPosition + new Vector3(-1.6f, 0, -0.7f) * drac.localScale.x;
            amic.localScale = Vector3.one * 0.3f * drac.localScale.x;
            raig.enabled = t > 0.18f && t < 0.88f;
            raig.SetPosition(0, ovni.position); raig.SetPosition(1, transform.TransformPoint(new Vector3(2.5f, -1, 1)));
            ovni.localPosition += new Vector3(6, 3, 0) * Pas(t, 0.85f, 1);
        }
        else
        {
            ovni.localPosition = new Vector3(2.5f + Pas(t, 0, 0.3f) * 6, 7.8f - Pas(t, 0, 0.3f) * 12, 4);
            ovni.localRotation = Quaternion.Euler(0, 0, t * 170);
            drac.localPosition = Vector3.Lerp(new Vector3(3, 5, 1), new Vector3(2.5f, 3.1f, 1), Pas(t, 0, 0.3f));
            mandibula.localRotation = Quaternion.Euler(0, 0, Pas(t, 0.2f, 0.4f) * 38);
            capsula.localPosition = new Vector3(-0.2f, -0.4f, -0.7f);
            Vector3 boca = drac.localPosition + new Vector3(-2.2f, 0, -0.5f);
            amic.localPosition = Vector3.Lerp(boca, new Vector3(-0.2f, 0.55f, -0.7f), Pas(t, 0.32f, 0.58f));
            amic.localScale = Vector3.one * Mathf.Lerp(0.3f, 1, Pas(t, 0.25f, 0.55f));
            protagonista.localPosition = Vector3.Lerp(new Vector3(-5, 0.55f, -0.7f), new Vector3(-1.25f, 0.55f, -0.7f), Pas(t, 0.58f, 0.9f));
        }
        AnimaVehicles(t);
        bool canvi = (moment == MomentHistoria.Drac || moment == MomentHistoria.Abduccio) && t > 0.73f && t < 0.9f;
        canviVehicle.gameObject.SetActive(canvi);
        if (canvi)
        {
            float fase = Mathf.InverseLerp(0.73f, 0.9f, t);
            canviVehicle.localPosition = moment == MomentHistoria.Drac ? avio.localPosition : nau.localPosition;
            canviVehicle.localScale = Vector3.one * Mathf.Lerp(0.5f, 5, fase);
            colorCanvi.SetColor("_BaseColor", new Color(0.25f, 0.9f, 1, (1 - fase) * 0.4f));
            canviVehicle.GetComponent<Renderer>().SetPropertyBlock(colorCanvi);
        }
        if (t > 0.2f && soFet == 0) { audioPla.PlayOneShot(sorpresa); soFet = 1; }
        if (t > 0.7f && soFet == 1) { audioPla.PlayOneShot(ascens); soFet = 2; }
    }
    private void AnimaVehicles(float t)
    {
        submarí.gameObject.SetActive(moment == MomentHistoria.Muelle || (moment == MomentHistoria.Drac && t < 0.77f));
        avio.gameObject.SetActive((moment == MomentHistoria.Drac && t >= 0.77f) || (moment == MomentHistoria.Abduccio && t < 0.77f));
        nau.gameObject.SetActive((moment == MomentHistoria.Abduccio && t >= 0.77f) || moment == MomentHistoria.Reencontre);
        submarí.localPosition = moment == MomentHistoria.Muelle ? new Vector3(-6 + Pas(t, 0.78f, 1) * 4, -0.8f, -1) : new Vector3(-5, -0.5f + Pas(t, 0.65f, 0.77f) * 3, -1);
        avio.localPosition = new Vector3(-5 + Pas(t, 0.77f, 1) * 2, 2 + Pas(t, 0.77f, 1) * 3, -1);
        nau.localPosition = moment == MomentHistoria.Reencontre ? new Vector3(-5, -0.5f, 0) : new Vector3(-5 + Pas(t, 0.77f, 1) * 2, 2 + Pas(t, 0.77f, 1) * 5, -1);
    }
    private void OnDestroy() { if (ascens != null) Destroy(ascens); if (sorpresa != null) Destroy(sorpresa); }
}
