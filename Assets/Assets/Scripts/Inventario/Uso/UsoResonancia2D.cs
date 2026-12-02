using UnityEngine;

/// <summary>
/// Strategy: otorga resonancia.
/// Usa un valor fijo configurable en el constructor (o amplía la definición más adelante).
/// </summary>
public sealed class UsoResonancia2D : IUsoObjeto2D
{
    private readonly int cantidad;

    public string IdEstrategia => "resonancia";

    public UsoResonancia2D(int cantidad = 25)
    {
        this.cantidad = Mathf.Max(1, cantidad);
    }

    public bool PuedeUsar(Jugador2D jugador, DefinicionObjeto2D definicion)
    {
        if (jugador == null)
            return false;

        ResonanciaJugador2D res = jugador.GetComponent<ResonanciaJugador2D>();
        return res != null;
    }

    public bool IntentarUsar(Jugador2D jugador, DefinicionObjeto2D definicion)
    {
        if (!PuedeUsar(jugador, definicion))
            return false;

        ResonanciaJugador2D res = jugador.GetComponent<ResonanciaJugador2D>();
        if (res == null)
            return false;

        res.GanarResonancia(cantidad);
        return true;
    }
}
