using System;
using System.IO;

public static class PreparacioSegura
{
    public static void Comprovar(string preparador)
    {
        if (File.Exists(ArtRescueAssets.Arrel + "/Vehicles/Submari.prefab"))
            throw new InvalidOperationException(preparador + " és un reconstruïdor de la base inicial i sobreescriuria recursos editats. "
                + "El projecte ja té direcció artística integrada. Edita els prefabs/escenes actuals o utilitza Rescue/Preparar/Integrar direccio artistica (prepare-art), que conserva els assets existents.");
    }
}
