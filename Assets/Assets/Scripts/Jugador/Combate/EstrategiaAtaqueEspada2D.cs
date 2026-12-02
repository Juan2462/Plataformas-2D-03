using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Strategy concreta: ataque cuerpo a cuerpo (hitbox + pogo + resonancia).
/// Lógica equivalente al antiguo AtacarHacia del monolito.
/// </summary>
public sealed class EstrategiaAtaqueEspada2D : IEstrategiaAtaque2D
{
    public string Nombre => "Espada";

    public bool PuedeEjecutar(Jugador2D jugador)
    {
        if (jugador == null)
            return false;

        return !jugador.EstaDefendiendose
               && !jugador.EstaEnDash
               && !jugador.EstaEnDescargaPresion
               && jugador.PuedeAtacarPorTiempo;
    }

    public bool Ejecutar(Jugador2D jugador, DireccionAtaque2D direccion)
    {
        if (!PuedeEjecutar(jugador))
            return false;

        return jugador.EjecutarAtaqueEspadaInterno(direccion);
    }
}
