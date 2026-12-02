using UnityEngine;

/// <summary>
/// Contrato del patrón Strategy para ataques del jugador.
/// Cada estrategia encapsula "cómo" se ataca; el jugador solo decide "cuándo".
/// </summary>
public interface IEstrategiaAtaque2D
{
    /// <summary>Nombre legible (debug / UI).</summary>
    string Nombre { get; }

    /// <summary>
    /// ¿Puede ejecutarse ahora? (enfriamiento, munición, estado del jugador…).
    /// </summary>
    bool PuedeEjecutar(Jugador2D jugador);

    /// <summary>
    /// Ejecuta el ataque. Devuelve true si se lanzó con éxito.
    /// </summary>
    bool Ejecutar(Jugador2D jugador, DireccionAtaque2D direccion);
}
