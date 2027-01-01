using UnityEngine;

/// <summary>
/// Objetos del mundo que reaccionan al Pulso de Sintonía / hechizo de resonancia de Sira.
/// Campanas, manómetros, barreras de eco, muros de sal finos, etc.
/// </summary>
public interface ISintonizable2D
{
    /// <summary>Si este objeto puede responder ahora (activo, no agotado, fase correcta).</summary>
    bool PuedeSintonizar(ResonanciaJugador2D fuente, int potencia);

    /// <summary>
    /// Aplica el efecto de sintonía.
    /// potencia: coste gastado o "fuerza" del pulso (p. ej. 11 menor, 22 mayor, 33 hechizo).
    /// </summary>
    void AlSintonizar(ResonanciaJugador2D fuente, int potencia);

    /// <summary>Punto de referencia para el solapamiento / feedback (centro del prop).</summary>
    Vector2 PuntoSintonía { get; }
}
