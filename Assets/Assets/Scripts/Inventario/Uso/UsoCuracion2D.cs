using UnityEngine;

/// <summary>Strategy: restaura vida según DefinicionObjeto2D.CuracionAlUsar.</summary>
public sealed class UsoCuracion2D : IUsoObjeto2D
{
    public string IdEstrategia => "curacion";

    public bool PuedeUsar(Jugador2D jugador, DefinicionObjeto2D definicion)
    {
        if (jugador == null || definicion == null || definicion.CuracionAlUsar <= 0)
            return false;

        VidaJugador2D vida = jugador.GetComponent<VidaJugador2D>();
        if (vida == null)
            return false;

        return vida.VidaActual < vida.VidaMaxima;
    }

    public bool IntentarUsar(Jugador2D jugador, DefinicionObjeto2D definicion)
    {
        if (!PuedeUsar(jugador, definicion))
            return false;

        VidaJugador2D vida = jugador.GetComponent<VidaJugador2D>();
        return vida != null && vida.Curar(definicion.CuracionAlUsar);
    }
}
