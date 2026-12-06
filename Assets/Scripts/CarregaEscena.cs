using System.IO;
using UnityEngine;

public class CarregaEscena : MonoBehaviour
{

    public void CarregarEscena(string escena)
    {
        string nom = Path.GetFileNameWithoutExtension(escena ?? string.Empty);
        if (nom == SessioPartida.EscenaInici || nom == "PracticaCombat") SessioPartida.Instancia.IniciarPartida(nom);
        else if (nom == SessioPartida.EscenaMenu) SessioPartida.Instancia.TornarAlMenu();
        else Debug.LogError($"El menú no té configurada una destinació vàlida: '{escena}'.", this);
    }


}
