using UnityEngine;

public enum GestPersona { Repos, Saludar, Caminar, Espantat, Agafat, Assegut, Abraçar, Aterrar, Captiu }

public sealed class PersonaHistoria : MonoBehaviour
{
    public Transform cintura, tronc, cap, maEsquerra, maDreta;
    public Transform bracEsquerre, bracDret, colzeEsquerre, colzeDret;
    public Transform camaEsquerra, camaDreta, genollEsquerre, genollDret;
    public Transform[] ulls, celles, bufanda;
    public GameObject somriure, bocaOberta;
    private Vector3 posTronc;
    private bool preparat;
    private void Preparar()
    {
        if (preparat) return;
        posTronc = tronc.localPosition; preparat = true;
    }
    public void Posar(GestPersona gest, float temps, float pes = 1)
    {
        Preparar(); pes = Mathf.Clamp01(pes);
        float cicle = Mathf.Sin(temps * 8);
        Vector3 be = new Vector3(0, 0, -8), bd = new Vector3(0, 0, 8);
        Vector3 ce = new Vector3(-8, 0, 0), cd = ce, pe = Vector3.zero, pd = Vector3.zero;
        float ge = 0, gd = 0, inclinacio = 0, emocio = 0;
        switch (gest)
        {
            case GestPersona.Saludar: bd = new Vector3(-125, 0, 30); cd.x = -20 + cicle * 12; break;
            case GestPersona.Caminar:
                pe.x = cicle * 30; pd.x = -pe.x; ge = Mathf.Max(0, -cicle) * 35; gd = Mathf.Max(0, cicle) * 35;
                be.x = -cicle * 23; bd.x = cicle * 23; inclinacio = 6; break;
            case GestPersona.Espantat: be = new Vector3(-65, 0, -55); bd = new Vector3(-75, 0, 55); ce.x = cd.x = -55; emocio = 1; break;
            case GestPersona.Agafat: be = new Vector3(-95, 0, -25); bd = new Vector3(-95, 0, 25); ce.x = cd.x = -40; pe.x = 18; pd.x = -12; ge = 32; gd = 42; emocio = 1; break;
            case GestPersona.Assegut:
            case GestPersona.Captiu: pe.x = pd.x = -80; ge = gd = 85; be.x = bd.x = -40; ce.x = cd.x = -55; inclinacio = 22; emocio = gest == GestPersona.Captiu ? 1 : 0; break;
            case GestPersona.Abraçar: be = new Vector3(-75, 0, -20); bd = new Vector3(-75, 0, 20); ce.x = cd.x = -40; break;
            case GestPersona.Aterrar: pe.x = pd.x = -28; ge = gd = 55; be.z = -35; bd.z = 35; inclinacio = 15; break;
        }
        tronc.localPosition = posTronc + Vector3.up * (Mathf.Sin(temps * 2.8f) * 0.008f - (gest == GestPersona.Aterrar ? pes * 0.12f : 0));
        tronc.localRotation = Quaternion.Euler(inclinacio * pes, 0, 0);
        cap.localRotation = Quaternion.Euler(-inclinacio * 0.4f * pes, Mathf.Sin(temps * 1.7f) * 2, emocio * -8 * pes);
        bracEsquerre.localRotation = Quaternion.Euler(Vector3.Lerp(new Vector3(0, 0, -8), be, pes));
        bracDret.localRotation = Quaternion.Euler(Vector3.Lerp(new Vector3(0, 0, 8), bd, pes));
        colzeEsquerre.localRotation = Quaternion.Euler(ce * pes); colzeDret.localRotation = Quaternion.Euler(cd * pes);
        camaEsquerra.localRotation = Quaternion.Euler(pe * pes); camaDreta.localRotation = Quaternion.Euler(pd * pes);
        genollEsquerre.localRotation = Quaternion.Euler(ge * pes, 0, 0); genollDret.localRotation = Quaternion.Euler(gd * pes, 0, 0);
        float parpella = Mathf.Repeat(temps + 0.35f, 3.7f) < 0.11f ? 0.15f : 1;
        foreach (Transform ull in ulls) ull.localScale = new Vector3(1, parpella, 1);
        for (int i = 0; i < celles.Length; ++i) celles[i].localRotation = Quaternion.Euler(0, 0, (i == 0 ? -1 : 1) * emocio * 18 * pes);
        for (int i = 0; i < bufanda.Length; ++i) bufanda[i].localRotation = Quaternion.Euler(Mathf.Sin(temps * 5 - i * 0.8f) * (8 + i * 3), 0, Mathf.Sin(temps * 3 - i) * 5);
        bocaOberta.SetActive(emocio * pes > 0.4f); somriure.SetActive(!bocaOberta.activeSelf);
    }
    public void ColocarCintura(Vector3 punt) => transform.position += punt - cintura.position;
    public void MaAlPunt(bool esquerra, Vector3 desti)
    {
        Transform brac = esquerra ? bracEsquerre : bracDret, colze = esquerra ? colzeEsquerre : colzeDret;
        float escala = transform.lossyScale.x, a = 0.28f * escala, b = 0.26f * escala;
        Vector3 dir = desti - brac.position; float distancia = Mathf.Clamp(dir.magnitude, 0.02f, a + b - 0.005f); dir.Normalize();
        float along = (a * a - b * b + distancia * distancia) / (2 * distancia);
        Vector3 costat = Vector3.ProjectOnPlane(transform.forward, dir).normalized;
        if (costat.sqrMagnitude < 0.1f) costat = transform.right;
        Vector3 doblar = brac.position + dir * along + costat * Mathf.Sqrt(Mathf.Max(0, a * a - along * along));
        brac.rotation = Quaternion.FromToRotation(Vector3.down, doblar - brac.position);
        colze.rotation = Quaternion.FromToRotation(Vector3.down, desti - colze.position);
    }
}
