using UnityEngine;

// Mateixa parella i mateix contacte en la persecució, presó i escenari narratiu.
public sealed class CaptiusHistoria : MonoBehaviour
{
    public DracHistoria drac;
    public PersonaHistoria amic;
    public void Posar(float temps, float plegarAles = 0)
    {
        drac.Posar(temps, 0.7f, plegarAles);
        ColocarAmic(temps);
    }
    public void ColocarAmic(float temps)
    {
        amic.Posar(GestPersona.Captiu, temps);
        amic.transform.rotation = drac.boca.rotation;
        amic.ColocarCintura(drac.boca.position);
    }
}
