using System;

public enum FasePartida { Menu, Reapareixent, Jugant, Pausa, Morint, Derrota, FiTram, Rescat, Victoria }
public enum PuntControl { Inici, Cel, Espai }

// L'estat sobreviu al jugador; no depèn de l'escena ni de les físiques.
public sealed class EstatPartida
{
    public int Vides { get; private set; }
    public PuntControl Checkpoint { get; private set; }
    public FasePartida Fase { get; private set; } = FasePartida.Menu;
    public int Bombes { get; private set; }
    public int BombesInicials { get; private set; } = 2;
    public int MaximBombes { get; private set; } = 5;
    public bool LaserDoble { get; private set; }

    public void NovaPartida(int videsInicials = 3, int bombesInicials = 2, int maximBombes = 5)
    {
        Vides = Math.Max(1, videsInicials);
        Checkpoint = PuntControl.Inici;
        Fase = FasePartida.Reapareixent;
        MaximBombes = Math.Max(1, maximBombes);
        BombesInicials = Math.Max(0, Math.Min(bombesInicials, MaximBombes));
        RestaurarCombat();
    }
    public bool ComencarTram()
    {
        if (Fase != FasePartida.Reapareixent || Vides <= 0) return false;
        Fase = FasePartida.Jugant;
        return true;
    }
    public bool IniciarMort()
    {
        if (Fase != FasePartida.Jugant || Vides <= 0) return false;
        --Vides;
        RestaurarCombat();
        Fase = FasePartida.Morint;
        return true;
    }
    public bool CompletarMort()
    {
        if (Fase != FasePartida.Morint) return false;
        Fase = Vides > 0 ? FasePartida.Reapareixent : FasePartida.Derrota;
        return true;
    }
    public bool Pausar()
    {
        if (Fase != FasePartida.Jugant) return false;
        Fase = FasePartida.Pausa;
        return true;
    }
    public bool Continuar()
    {
        if (Fase != FasePartida.Pausa) return false;
        Fase = FasePartida.Jugant;
        return true;
    }
    public bool MarcarCheckpoint(PuntControl punt)
    {
        if (Fase != FasePartida.Jugant || !Enum.IsDefined(typeof(PuntControl), punt)
            || punt <= Checkpoint) return false;
        Checkpoint = punt;
        return true;
    }
    public bool AcabarTram()
    {
        if (Fase != FasePartida.Jugant) return false;
        Fase = FasePartida.FiTram;
        return true;
    }
    public bool PrepararSeguentTram()
    {
        if (Fase != FasePartida.FiTram || Vides <= 0) return false;
        Fase = FasePartida.Reapareixent;
        return true;
    }
    public bool IniciarRescat()
    {
        if (Fase != FasePartida.Jugant || Vides <= 0) return false;
        Fase = FasePartida.Rescat;
        return true;
    }
    public bool Guanyar()
    {
        if (Fase != FasePartida.Rescat) return false;
        Fase = FasePartida.Victoria;
        return true;
    }
    public void PrepararAcces(PuntControl punt)
    {
        NovaPartida();
        Checkpoint = Enum.IsDefined(typeof(PuntControl), punt) ? punt : PuntControl.Inici;
    }
    public void TornarAlMenu()
    {
        Vides = 0;
        Checkpoint = PuntControl.Inici;
        Fase = FasePartida.Menu;
        Bombes = 0;
        LaserDoble = false;
    }
    public bool GastarBomba()
    {
        if (Fase != FasePartida.Jugant || Bombes <= 0) return false;
        --Bombes;
        return true;
    }
    public bool ReposarBombes(int quantitat)
    {
        if (Fase != FasePartida.Jugant || quantitat <= 0 || Bombes >= MaximBombes) return false;
        Bombes += Math.Min(quantitat, MaximBombes - Bombes);
        return true;
    }
    public bool MillorarLaser()
    {
        if (Fase != FasePartida.Jugant || LaserDoble) return false;
        LaserDoble = true;
        return true;
    }
    private void RestaurarCombat() { Bombes = BombesInicials; LaserDoble = false; }
}
