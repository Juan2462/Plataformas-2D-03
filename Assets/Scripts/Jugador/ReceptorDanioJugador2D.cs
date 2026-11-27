using UnityEngine;

/// <summary>
/// Puente de compatibilidad para redirigir el daño enemigo hacia Jugador2D
/// respetando defensa, dash e invulnerabilidad temporal.
/// </summary>
[DisallowMultipleComponent]
public sealed class ReceptorDanioJugador2D : MonoBehaviour
{
    [Min(0.05f)] public float tiempoInvulnerabilidad = 0.6f;

    private Jugador2D jugador;
    private float invulnerableHasta = float.NegativeInfinity;

    private void Awake()
    {
        jugador = GetComponent<Jugador2D>();
    }

    public bool RecibirDanio(int cantidad, Vector2 posicionAtacante, Object atacante = null)
    {
        if (cantidad <= 0 || jugador == null || jugador.SaludActual <= 0)
            return false;

        if (Time.time < invulnerableHasta)
            return false;

        if (atacante is Component componente && !GolpeEstaActivo(componente))
            return false;

        if (jugador.EstaDefendiendose || jugador.EstaEnDash)
            return false;

        invulnerableHasta = Time.time + tiempoInvulnerabilidad;
        FeedbackJuego2D.DanioRecibido();
        return true;
    }

    private static bool GolpeEstaActivo(Component atacante)
    {
        IGolpeCuerpoACuerpo2D golpe = atacante as IGolpeCuerpoACuerpo2D
            ?? atacante.GetComponentInParent<IGolpeCuerpoACuerpo2D>()
            ?? atacante.GetComponentInChildren<IGolpeCuerpoACuerpo2D>();

        return golpe == null || golpe.GolpeActivo;
    }
}