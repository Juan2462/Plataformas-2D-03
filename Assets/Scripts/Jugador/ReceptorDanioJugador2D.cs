using UnityEngine;

/// <summary>
/// Solución de compatibilidad para los enemigos del proyecto.
/// <para>
/// Los enemigos actuales (<c>EnemigoBasico2D</c>, <c>EnemigoIA2D</c>, <c>EnemigoPrototipo2D</c>…)
/// aplican su daño llamando a <c>Jugador2D.RecibirDanio</c>, un método que ya no existe en
/// <see cref="Jugador2D"/>: el daño real vive en <see cref="VidaJugador2D"/>.
/// Mientras eso se corrige en cada enemigo, este puente:
/// </para>
/// <list type="bullet">
/// <item>recibe el daño y lo redirige a <see cref="VidaJugador2D"/>, respetando defensa, dash e invulnerabilidad;</item>
/// <item>para los golpes cuerpo a cuerpo, exige que el atacante esté en su ventana activa, así no se
/// puede perder vida solo por tocar a un enemigo que está en reposo o aturdido.</item>
/// </list>
/// Cuando todos los enemigos llamen directamente a <see cref="VidaJugador2D"/> puedes quitar este componente.
/// </summary>
[RequireComponent(typeof(VidaJugador2D))]
[DisallowMultipleComponent]
public sealed class ReceptorDanioJugador2D : MonoBehaviour
{
    private VidaJugador2D vida;
    private Jugador2D jugador;

    private void Awake()
    {
        vida = GetComponent<VidaJugador2D>();
        jugador = GetComponent<Jugador2D>();
    }

    /// <summary>
    /// Compatibilidad con las llamadas antiguas <c>jugador.RecibirDanio(cantidad, posicion)</c>.
    /// Devuelve true solo si el golpe llegó a quitar vida.
    /// </summary>
    public bool RecibirDanio(int cantidad, Vector2 posicionAtacante, Object atacante = null)
    {
        if (cantidad <= 0 || vida == null || !vida.EstaVivo)
            return false;

        if (atacante is Component componente && !GolpeEstaActivo(componente))
            return false;

        if (jugador != null && (jugador.EstaDefendiendose || jugador.EstaEnDash))
            return false;

        bool aplicado = vida.RecibirDanio(cantidad, posicionAtacante);
        if (aplicado)
            FeedbackJuego2D.DanioRecibido();
        return aplicado;
    }

    private static bool GolpeEstaActivo(Component atacante)
    {
        IGolpeCuerpoACuerpo2D golpe = atacante as IGolpeCuerpoACuerpo2D;
        if (golpe == null)
            golpe = atacante.GetComponentInParent<IGolpeCuerpoACuerpo2D>();
        if (golpe == null)
            golpe = atacante.GetComponentInChildren<IGolpeCuerpoACuerpo2D>();

        // Si el atacante no expone su estado de golpe, se acepta (proyectiles, peligros ambientales).
        return golpe == null || golpe.GolpeActivo;
    }
}
