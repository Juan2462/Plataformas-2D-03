using UnityEngine;

/// <summary>
/// LEGADO: puente de compatibilidad.
/// La fuente de verdad del dano es VidaJugador2D.
/// Mantener solo si alguna escena antigua todavia referencia este componente.
/// </summary>
[DisallowMultipleComponent]
public sealed class ReceptorDanioJugador2D : MonoBehaviour
{
    [Min(0.05f)] public float tiempoInvulnerabilidad = 0.6f;

    private VidaJugador2D vida;
    private Jugador2D jugador;

    private void Awake()
    {
        vida = GetComponent<VidaJugador2D>();
        jugador = GetComponent<Jugador2D>();
    }

    public bool RecibirDanio(int cantidad, Vector2 posicionAtacante, Object atacante = null)
    {
        if (vida != null)
            return vida.RecibirDanio(cantidad, posicionAtacante, atacante);

        // Fallback extremo para prefabs incompletos: no aplicar dano silenciosamente inconsistente.
        if (cantidad <= 0 || jugador == null)
            return false;

        Debug.LogWarning("ReceptorDanioJugador2D: falta VidaJugador2D; no se aplico dano.", this);
        return false;
    }
}

