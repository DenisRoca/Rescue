using UnityEngine;

// Només dades compartides; les fonts continuen pertanyent a combat, jugador, UI i història.
[CreateAssetMenu(menuName="Rescue/Banc de so")]
public sealed class BancSoRescue : ScriptableObject
{
    public AudioClip[] combat,historia;
    public AudioClip copJugador,mortJugador,reentrada,escutBaix,seleccio,confirmar,victoria,derrota;
    public AudioClip motorRiu,motorCel,motorEspai;
    [Range(0,1)]public float musica=.85f,efectes=.7f,interficie=.65f,motors=.045f;
    static BancSoRescue banc;
    public static BancSoRescue Actual=>banc!=null?banc:banc=Resources.Load<BancSoRescue>("BancSoRescue");
    public AudioClip Efecte(ObjectesCombat.SoCombat so)=>combat!=null&&(int)so<combat.Length?combat[(int)so]:null;
}
