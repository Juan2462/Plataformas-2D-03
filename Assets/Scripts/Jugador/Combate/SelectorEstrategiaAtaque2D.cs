using UnityEngine;

/// <summary>
/// Contexto del Strategy: elige y ejecuta la estrategia activa.
/// Puede vivir como componente en Sira o usarse desde el partial de combate.
/// </summary>
[DisallowMultipleComponent]
public sealed class SelectorEstrategiaAtaque2D : MonoBehaviour
{
    public enum TipoAtaque
    {
        Espada,
        Hechizo
    }

    [SerializeField] private TipoAtaque ataqueActivo = TipoAtaque.Espada;

    private Jugador2D jugador;
    private IEstrategiaAtaque2D estrategiaEspada;
    private IEstrategiaAtaque2D estrategiaHechizo;
    private IEstrategiaAtaque2D estrategiaActual;

    public IEstrategiaAtaque2D EstrategiaActual => estrategiaActual;
    public TipoAtaque AtaqueActivo => ataqueActivo;

    private void Awake()
    {
        jugador = GetComponent<Jugador2D>();
        estrategiaEspada = new EstrategiaAtaqueEspada2D();
        estrategiaHechizo = new EstrategiaAtaqueHechizo2D();
        AplicarSeleccion();
    }

    private void AplicarSeleccion()
    {
        estrategiaActual = ataqueActivo == TipoAtaque.Hechizo
            ? estrategiaHechizo
            : estrategiaEspada;
    }

    /// <summary>Cambia de estrategia en runtime (menú, input, pickup…).</summary>
    public void EstablecerAtaque(TipoAtaque tipo)
    {
        ataqueActivo = tipo;
        AplicarSeleccion();
    }

    public void AlternarAtaque()
    {
        EstablecerAtaque(ataqueActivo == TipoAtaque.Espada
            ? TipoAtaque.Hechizo
            : TipoAtaque.Espada);
    }

    /// <summary>
    /// Punto único de entrada desde input: el jugador no elige el "cómo".
    /// </summary>
    public bool IntentarAtacar()
    {
        if (jugador == null || estrategiaActual == null)
            return false;

        DireccionAtaque2D direccion = jugador.DeterminarDireccionAtaque();
        if (!estrategiaActual.PuedeEjecutar(jugador))
            return false;

        return estrategiaActual.Ejecutar(jugador, direccion);
    }

    public bool IntentarAtacarCon(TipoAtaque tipo)
    {
        IEstrategiaAtaque2D estrategia = tipo == TipoAtaque.Hechizo
            ? estrategiaHechizo
            : estrategiaEspada;

        if (jugador == null || estrategia == null || !estrategia.PuedeEjecutar(jugador))
            return false;

        return estrategia.Ejecutar(jugador, jugador.DeterminarDireccionAtaque());
    }
}
