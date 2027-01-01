using UnityEngine;

/// <summary>Strategy de prueba / lore: solo muestra un mensaje.</summary>
public sealed class UsoMensaje2D : IUsoObjeto2D
{
    public string IdEstrategia => "mensaje";

    public bool PuedeUsar(Jugador2D jugador, DefinicionObjeto2D definicion)
    {
        return definicion != null;
    }

    public bool IntentarUsar(Jugador2D jugador, DefinicionObjeto2D definicion)
    {
        if (definicion == null)
            return false;

        string texto = string.IsNullOrWhiteSpace(definicion.Descripcion)
            ? definicion.NombreMostrar
            : definicion.Descripcion;

        InterfazJuego2D.MostrarMensaje(texto);
        return true;
    }
}
