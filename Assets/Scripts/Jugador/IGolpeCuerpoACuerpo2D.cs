using UnityEngine;

/// <summary>
/// Ataque cuerpo a cuerpo que provoca daño, no un evento de animación.
/// Cualquier enemigo, trampa o proyectil que golpee a Sira debe llamar a
/// <see cref="VidaJugador2D.RecibirDanio(int, Vector2)"/>.
/// </summary>
public interface IGolpeCuerpoACuerpo2D
{
    /// <summary>Daño del golpe (normalmente 1).</summary>
    int Dano { get; }

    /// <summary>¿Está el golpe en su ventana activa?</summary>
    bool GolpeActivo { get; }

    /// <summary>Retroceso aplicado a Sira al recibir el golpe.</summary>
    float FuerzaRetroceso { get; }
}
