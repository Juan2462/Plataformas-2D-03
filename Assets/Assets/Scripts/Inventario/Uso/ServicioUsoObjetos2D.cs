using UnityEngine;

/// <summary>
/// Punto de entrada del Strategy de uso. Colócalo en Sira (o en un bootstrap).
/// El inventario delega aquí al usar un objeto.
/// </summary>
[DisallowMultipleComponent]
public sealed class ServicioUsoObjetos2D : MonoBehaviour
{
    public static ServicioUsoObjetos2D Instancia { get; private set; }

    [Header("Catálogo")]
    [SerializeField] private CatalogoObjetos2D catalogo;

    [Header("Reglas")]
    [Tooltip("Si no hay strategy ni curación, mostrar descripción del objeto.")]
    [SerializeField] private bool mensajeComoFallback = false;

    [Header("Registros rápidos (ids de objeto)")]
    [SerializeField] private string idFragmentoResonancia = "fragmento_eco";
    [SerializeField, Min(1)] private int resonanciaAlUsar = 25;

    private RegistroUsosObjeto2D registro;
    private Jugador2D jugador;

    public RegistroUsosObjeto2D Registro => registro;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(this);
            return;
        }

        Instancia = this;
        jugador = GetComponent<Jugador2D>();
        if (jugador == null)
            jugador = FindFirstObjectByType<Jugador2D>();

        InventarioJugador2D inv = GetComponent<InventarioJugador2D>();
        if (catalogo == null && inv != null)
            catalogo = inv.Catalogo;

        catalogo?.Inicializar();

        registro = new RegistroUsosObjeto2D(mensajeComoFallback);
        if (!string.IsNullOrWhiteSpace(idFragmentoResonancia))
            registro.RegistrarResonancia(idFragmentoResonancia, resonanciaAlUsar);
    }

    private void OnDestroy()
    {
        if (Instancia == this)
            Instancia = null;
    }

    /// <summary>
    /// Intenta usar el objeto: resuelve strategy, aplica efecto y opcionalmente consume.
    /// </summary>
    public bool IntentarUsar(string idObjeto, InventarioJugador2D inventario)
    {
        if (string.IsNullOrWhiteSpace(idObjeto) || inventario == null || !inventario.TieneObjeto(idObjeto))
            return false;

        DefinicionObjeto2D def = null;
        if (catalogo != null)
            catalogo.IntentarObtener(idObjeto, out def);

        if (def == null && inventario.Catalogo != null)
            inventario.Catalogo.IntentarObtener(idObjeto, out def);

        if (def == null)
        {
            Debug.LogWarning("No hay definición en catálogo para: " + idObjeto, this);
            return false;
        }

        if (jugador == null)
            jugador = inventario.GetComponent<Jugador2D>();

        IUsoObjeto2D uso = registro.Resolver(def);
        if (uso == null)
        {
            InterfazJuego2D.MostrarMensaje("No puedes usar eso ahora.");
            return false;
        }

        if (!uso.PuedeUsar(jugador, def))
        {
            if (uso is UsoCuracion2D)
                InterfazJuego2D.MostrarMensaje("Vida al máximo.");
            else
                InterfazJuego2D.MostrarMensaje("No puedes usar " + def.NombreMostrar + " ahora.");
            return false;
        }

        if (!uso.IntentarUsar(jugador, def))
            return false;

        if (def.SeConsumeAlUsar)
            inventario.IntentarQuitarObjeto(idObjeto, 1);

        InterfazJuego2D.MostrarMensaje("Usaste " + def.NombreMostrar);
        return true;
    }
}
