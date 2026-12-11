using System;
using UnityEngine;

public enum FocusHistoria { Escenari, Amic, Protagonista, Drac, Ovni, Reunio }
public enum SoHistoria { Aigua, Agafar, Llancar, Boca, Motor, Canvi, Raig, Avaria, Aterrar, Reunio }

[CreateAssetMenu(menuName = "Rescue/Guio de la historia")]
public sealed class GuioHistoria : ScriptableObject
{
    [Serializable] public struct Presa
    {
        [Range(0, 1)] public float inici;
        public Vector3 cameraInici, cameraFi, mira;
        public FocusHistoria focus;
        [Range(25, 70)] public float campVisual;
    }
    [Serializable] public struct So
    {
        [Range(0, 1)] public float progres;
        public SoHistoria tipus;
        public FocusHistoria origen;
    }
    [Serializable] public sealed class Pla
    {
        public MomentHistoria moment;
        [Min(1)] public float durada = 7.5f;
        public string titol;
        [TextArea] public string relat;
        public Presa[] preses;
        public So[] sons;
    }
    public Pla[] plans;
    public Pla Llegir(MomentHistoria moment)
    {
        foreach (Pla pla in plans) if (pla.moment == moment) return pla;
        throw new InvalidOperationException("El guió no conté " + moment);
    }
}
