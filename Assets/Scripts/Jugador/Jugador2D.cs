using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum DireccionAtaque2D
{
    Horizontal,
    Arriba,
    Abajo
}

/// <summary>
/// Controlador principal del jugador (Sira).
/// Salto unificado (buffer + coyote), habilidades centralizadas,
/// wall jump, dash, combate direccional y descarga de presiÃ³n.
/// Compatible con Unity 6 (Rigidbody2D.linearVelocity).
///
/// Cambios integrados:
/// - Input de descarga: abajo + dash (no roba el dash aÃ©reo).
/// - ParÃ¡metros de Animator alineados con Player AC (xVelocity, yVelocity, inAir...).
/// - Cache de parÃ¡metros y de SetFloat/SetBool.
/// - Capas de impacto de descarga y gizmo de radio.
/// </summary>
public partial class Jugador2D : MonoBehaviour
{
    [Header("Entrada")]
    public InputActionAsset accionesEntrada;

    [Header("Movimiento")]
    [Min(0.1f)] public float velocidad = 7f;
    [Min(0f)] public float aceleracion = 55f;

    [Header("Salto")]
    [Min(0.1f)] public float fuerzaSalto = 13f;
    [Min(0.1f)] public float fuerzaDobleSalto = 10f;
    [Min(0f)] public float coyoteTime = 0.12f;
    [Min(0f)] public float bufferSalto = 0.14f;
    [Range(0.1f, 1f)] public float corteSalto = 0.5f;
    [Min(1f)] public float multiplicadorCaida = 2.2f;

    [Header("Suelo")]
    public Transform comprobadorSuelo;
    [Min(0.01f)] public float radioSuelo = 0.15f;
    public LayerMask capaSuelo;

    [Header("Dash")]
    [Min(0.1f)] public float velocidadDash = 16f;
    [Min(0.05f)] public float duracionDash = 0.16f;
    [Min(0f)] public float enfriamientoDash = 0.5f;

    [Header("Pared / Wall Jump")]
    [SerializeField] private LayerMask capaParedes;
    [SerializeField] private Transform comprobadorPared;
    [Min(0.1f)] public float distanciaPared = 0.55f;
    [Min(0f)] public float velocidadDeslizamientoPared = 2.2f;
    [Min(0.1f)] public float fuerzaSaltoParedX = 9f;
    [Min(0.1f)] public float fuerzaSaltoParedY = 12.5f;
    [Min(0f)] public float tiempoControlTrasWallJump = 0.12f;

    [Header("Combate")]
    public Collider2D zonaDefensa;
    public GameObject espadaVisual;
    public LayerMask capaEnemigos;
    [Min(0.1f)] public float alcanceAtaque = 1.15f;
    [Min(0.1f)] public float alturaAtaque = 0.8f;
    [Min(0.01f)] public float duracionAtaque = 0.18f;
    [Min(0f)] public float tiempoRecuperacionAtaque = 0.35f;
    [Min(0f)] public float fuerzaRetroceso = 5f;
    [Min(0f)] public float impulsoRetrocesoJugador = 1.5f;
    public LayerMask capaObstaculosRebotables;

    [Header("Pogo")]
    [Min(1f)] public float fuerzaRebotePogo = 12.5f;
    public bool recargarDashConPogo = true;

    [Header("Descarga de PresiÃ³n")]
    [Min(10f)] public float velocidadDescargaPresion = 25f;
    [Min(0.5f)] public float radioImpactoDescarga = 2.4f;
    [Min(1)] public int danioDescarga = 2;
    [Min(0f)] public float fuerzaRetrocesoDescarga = 8f;
    [SerializeField] private LayerMask capasImpactoDescarga;
    [SerializeField] private float umbralInputAbajoDescarga = 0.5f;

    [Header("Salud")]
    [SerializeField] private int saludMaxima = 5;
    private int saludActual;
    public int SaludActual => vida != null ? vida.VidaActual : saludActual;
    public int SaludMaxima => vida != null ? vida.VidaMaxima : saludMaxima;

    [Header("Hechizos")]
    [SerializeField] private GameObject prefabProyectilMagico;
    [SerializeField] private int costeResonanciaHechizo = 33;

    // --- Estado pÃºblico ---
    public bool EstaDefendiendose => UsaCombateAvanzado ? (combateActivo != null && combateActivo.EstaDefendiendose) : defensaLocalActiva;
    public bool UsaCombateAvanzado => combateActivo != null && combateActivo.isActiveAndEnabled;
    public bool EstaEnDash => Time.time < dashTerminaEn;
    public bool TieneDialogoActivo => dialogoActivo;
    public Vector2 DireccionDash => direccionDash;
    public bool MirandoDerecha => mirandoDerecha;
    public DireccionAtaque2D UltimaDireccionAtaque { get; private set; } = DireccionAtaque2D.Horizontal;
    public bool EstaEnDescargaPresion { get; private set; }

    public bool DashDesbloqueado => TieneHabilidad(HabilidadExploracion2D.Dash);
    public bool DobleSaltoDesbloqueado => TieneHabilidad(HabilidadExploracion2D.DobleSalto);
    public bool EscaladaDesbloqueada => TieneHabilidad(HabilidadExploracion2D.EscaladaParedes);
    public bool DescargaPresionDesbloqueada => TieneHabilidad(HabilidadExploracion2D.DescargaPresion);

    // --- Componentes ---
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator animator;
    private InventarioJugador2D inventario;
    private HabilidadesExploracion2D habilidades;
    private CombateJugador2D combateActivo;
    private VidaJugador2D vida;
    private bool defensaLocalActiva;

    // --- Input (Sprint = Dash, Crouch = Defensa) ---
    private InputActionMap mapaJugador;
    private InputAction movimiento;
    private InputAction salto;
    private InputAction ataque;
    private InputAction dash;
    private InputAction defensa;
    private InputAction interaccion;

    private readonly HashSet<Collider2D> escaleras = new HashSet<Collider2D>();
    private readonly HashSet<Interactuable2D> interactuables = new HashSet<Interactuable2D>();

    private Vector2 entradaMovimiento;
    private Vector2 direccionDash;
    private float gravedadOriginal;
    private float ultimoContactoSuelo = float.NegativeInfinity;
    private float saltoDisponibleHasta;
    private float dashTerminaEn;
    private float dashDisponibleEn;
    private float ataqueTerminaEn;
    private float ataqueDisponibleDesde;
    private float controlMovimientoDisponibleEn;

    private bool mirandoDerecha = true;
    private bool dashSolicitado;
    private bool puedeSaltarCoyote;
    private bool puedeDobleSalto;
    private bool estaEnPared;
    private bool estaDeslizandoseEnPared;
    private bool dialogoActivo;
    private Vector3 posicionOriginalZonaDefensa;

    // --- Cache animaciÃ³n ---
    private HashSet<string> parametrosAnimator;
    private float ultimoXVelocity = float.MinValue;
    private float ultimoYVelocity = float.MinValue;
    private bool ultimoInAir;
    private bool ultimoMove;
    private bool ultimoIdle;
    private bool ultimoWallSlide;
    private bool ultimoWallGrab;
    private bool ultimoLand;
    private bool ultimoGroundPounding;
    private bool ultimoDefending;
    private bool ultimoFocusing;
    private bool ultimoClimbing;
    private bool ultimoDead;
    private bool estabaEnSueloElFrameAnterior = true;
    private ResonanciaJugador2D resonanciaCache;

    // =========================================================
    // Ciclo de vida
    // =========================================================

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        inventario = GetComponent<InventarioJugador2D>();
        resonanciaCache = GetComponent<ResonanciaJugador2D>();
        InicializarHabilidades();

        if (capaObstaculosRebotables.value == 0)
        {
            int mascara = 0;
            int groundLayer = LayerMask.NameToLayer("Ground");
            int defaultLayer = LayerMask.NameToLayer("Default");
            int enemyLayer = LayerMask.NameToLayer("Enemy");
            if (groundLayer >= 0) mascara |= 1 << groundLayer;
            if (defaultLayer >= 0) mascara |= 1 << defaultLayer;
            if (enemyLayer >= 0) mascara |= 1 << enemyLayer;
            capaObstaculosRebotables = mascara;
        }

        if (capasImpactoDescarga.value == 0)
        {
            int mascara = 0;
            int groundLayer = LayerMask.NameToLayer("Ground");
            int defaultLayer = LayerMask.NameToLayer("Default");
            int enemyLayer = LayerMask.NameToLayer("Enemy");
            if (groundLayer >= 0) mascara |= 1 << groundLayer;
            if (defaultLayer >= 0) mascara |= 1 << defaultLayer;
            if (enemyLayer >= 0) mascara |= 1 << enemyLayer;
            capasImpactoDescarga = mascara;
        }

        if (rb == null)
        {
            Debug.LogError("El jugador necesita Rigidbody2D.", this);
            enabled = false;
            return;
        }

        gravedadOriginal = rb.gravityScale;

        if (zonaDefensa != null)
        {
            posicionOriginalZonaDefensa = zonaDefensa.transform.localPosition;
            zonaDefensa.enabled = false;
        }

        if (espadaVisual != null)
            espadaVisual.SetActive(false);

        ConfigurarInput();
    }

    private void Start()
    {
        vida = GetComponent<VidaJugador2D>();
        combateActivo = GetComponent<CombateJugador2D>();
        saludActual = vida != null ? vida.VidaActual : saludMaxima;
    }

    private void OnEnable()
    {
        mapaJugador?.Enable();
    }

    private void OnDisable()
    {
        InterfazJuego2D.CerrarDialogoDe(this);
        mapaJugador?.Disable();
    }

    private void OnDestroy()
    {
        mapaJugador?.Dispose();
        mapaJugador = null;
    }

    private void ConfigurarInput()
    {
        if (accionesEntrada == null)
        {
            Debug.LogError("Asigna el InputActionAsset al jugador.", this);
            enabled = false;
            return;
        }

        InputActionMap mapaFuente = accionesEntrada.FindActionMap("Player", false);
        if (mapaFuente == null)
        {
            Debug.LogError("El InputActionAsset necesita un mapa 'Player'.", this);
            enabled = false;
            return;
        }

        mapaJugador = mapaFuente.Clone();
        movimiento = mapaJugador.FindAction("Move", false);
        salto = mapaJugador.FindAction("Jump", false);
        ataque = mapaJugador.FindAction("Attack", false);
        dash = mapaJugador.FindAction("Sprint", false);   // Dash
        defensa = mapaJugador.FindAction("Crouch", false); // Defensa
        interaccion = mapaJugador.FindAction("Interact", false);

        if (movimiento == null || salto == null || ataque == null || dash == null ||
            defensa == null || interaccion == null)
        {
            Debug.LogError("El mapa Player debe contener Move, Jump, Attack, Sprint, Crouch e Interact.", this);
            enabled = false;
        }
    }

    private void InicializarHabilidades()
    {
        if (habilidades == null)
        {
            habilidades = GetComponent<HabilidadesExploracion2D>();
            if (habilidades == null)
                habilidades = gameObject.AddComponent<HabilidadesExploracion2D>();
        }
    }
}



