using UnityEngine;

/// <summary>
/// Strategy concreta: hechizo de proyectil (gasta resonancia, usa pool).
/// </summary>
public sealed class EstrategiaAtaqueHechizo2D : IEstrategiaAtaque2D
{
    public string Nombre => "Hechizo";

    public bool PuedeEjecutar(Jugador2D jugador)
    {
        if (jugador == null)
            return false;

        ResonanciaJugador2D resonancia = jugador.GetComponent<ResonanciaJugador2D>();
        if (resonancia == null)
            return false;

        return resonancia.ResonanciaActual >= jugador.CosteResonanciaHechizoPublico
               && jugador.PrefabProyectilMagicoPublico != null;
    }

    public bool Ejecutar(Jugador2D jugador, DireccionAtaque2D direccion)
    {
        if (!PuedeEjecutar(jugador))
            return false;

        jugador.IntentarLanzarHechizo();
        return true;
    }
}
