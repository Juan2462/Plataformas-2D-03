using UnityEngine;

/// <summary>
/// Strategy: desbloquea una habilidad de exploración al usar el objeto
/// (p. ej. reliquia que otorga dash / descarga).
/// </summary>
public sealed class UsoDesbloquearHabilidad2D : IUsoObjeto2D
{
    private readonly HabilidadExploracion2D habilidad;

    public string IdEstrategia => "desbloquear_" + habilidad;

    public UsoDesbloquearHabilidad2D(HabilidadExploracion2D habilidad)
    {
        this.habilidad = habilidad;
    }

    public bool PuedeUsar(Jugador2D jugador, DefinicionObjeto2D definicion)
    {
        if (jugador == null)
            return false;

        return !jugador.TieneHabilidad(habilidad);
    }

    public bool IntentarUsar(Jugador2D jugador, DefinicionObjeto2D definicion)
    {
        if (!PuedeUsar(jugador, definicion))
            return false;

        return jugador.DesbloquearHabilidad(habilidad);
    }
}
