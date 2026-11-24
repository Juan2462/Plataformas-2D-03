using UnityEngine;

/// <summary>
/// Emite el Pulso de Sintonía de Sira: gasta resonancia y notifica a ISintonizable2D en radio.
/// Colocar en el mismo GameObject que ResonanciaJugador2D / Jugador2D.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(ResonanciaJugador2D))]
public class PulsoSintonia2D : MonoBehaviour
{
    [Header("Costes")]
    [SerializeField, Min(1)] private int costePulsoMenor = 11;
    [SerializeField, Min(1)] private int costePulsoMayor = 22;
    [SerializeField] private KeyCode teclaPulso = KeyCode.R;
    [SerializeField] private bool pulsoMayorConShift = true;

    [Header("Área")]
    [SerializeField, Min(0.5f)] private float radioPulsoMenor = 2.4f;
    [SerializeField, Min(0.5f)] private float radioPulsoMayor = 3.6f;
    [SerializeField] private LayerMask capasSintonizables = ~0;

    [Header("Enfriamiento")]
    [SerializeField, Min(0f)] private float enfriamiento = 0.25f;

    [Header("Feedback")]
    [SerializeField] private GameObject prefabOnda;
    [SerializeField] private bool dibujarGizmo = true;

    private ResonanciaJugador2D resonancia;
    private Jugador2D jugador;
    private float listoEn;
    private static readonly Collider2D[] Buffer = new Collider2D[32];

    public int CostePulsoMenor => costePulsoMenor;
    public int CostePulsoMayor => costePulsoMayor;

    private void Awake()
    {
        resonancia = GetComponent<ResonanciaJugador2D>();
        jugador = GetComponent<Jugador2D>();
    }

    private void Update()
    {
        if (resonancia == null)
            return;
        if (jugador != null && jugador.TieneDialogoActivo)
            return;
        if (resonancia.EstaConcentrandose)
            return;
        if (Time.time < listoEn)
            return;

        if (!Input.GetKeyDown(teclaPulso))
            return;

        bool mayor = pulsoMayorConShift && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        IntentarPulso(mayor);
    }

    /// <summary>API para Input System / UI.</summary>
    public bool IntentarPulso(bool mayor = false)
    {
        if (resonancia == null || Time.time < listoEn)
            return false;
        if (jugador != null && (jugador.TieneDialogoActivo || jugador.EstaEnDash))
            return false;
        if (resonancia.EstaConcentrandose)
            return false;

        int coste = mayor ? costePulsoMayor : costePulsoMenor;
        float radio = mayor ? radioPulsoMayor : radioPulsoMenor;

        if (resonancia.ResonanciaActual < coste)
            return false;

        resonancia.EstablecerResonancia(resonancia.ResonanciaActual - coste);
        listoEn = Time.time + enfriamiento;

        EmitirOnda(radio, coste);
        return true;
    }

    private void EmitirOnda(float radio, int potencia)
    {
        if (prefabOnda != null)
        {
            var fx = Instantiate(prefabOnda, transform.position, Quaternion.identity);
            Destroy(fx, 2.5f);
        }

        ContactFilter2D filtro = new ContactFilter2D
        {
            useTriggers = true,
            useLayerMask = true,
            layerMask = capasSintonizables
        };

        int n = Physics2D.OverlapCircle((Vector2)transform.position, radio, filtro, Buffer);
        // Evitar sintonizar el mismo ISintonizable dos veces si tiene varios colliders
        ISintonizable2D s0 = null, s1 = null, s2 = null, s3 = null, s4 = null, s5 = null, s6 = null, s7 = null;
        int num = 0;

        for (int i = 0; i < n; i++)
        {
            Collider2D col = Buffer[i];
            if (col == null)
                continue;

            // Buscar interfaz en el propio objeto o padres
            ISintonizable2D sint = col.GetComponentInParent<ISintonizable2D>();
            if (sint == null)
                continue;

            if (EsDuplicado(sint, num, s0, s1, s2, s3, s4, s5, s6, s7))
                continue;

            switch (num++)
            {
                case 0: s0 = sint; break;
                case 1: s1 = sint; break;
                case 2: s2 = sint; break;
                case 3: s3 = sint; break;
                case 4: s4 = sint; break;
                case 5: s5 = sint; break;
                case 6: s6 = sint; break;
                case 7: s7 = sint; break;
                default: return;
            }

            if (sint.PuedeSintonizar(resonancia, potencia))
                sint.AlSintonizar(resonancia, potencia);
        }
    }

    private static bool EsDuplicado(
        ISintonizable2D s, int num,
        ISintonizable2D a, ISintonizable2D b, ISintonizable2D c, ISintonizable2D d,
        ISintonizable2D e, ISintonizable2D f, ISintonizable2D g, ISintonizable2D h)
    {
        if (num >= 1 && ReferenceEquals(s, a)) return true;
        if (num >= 2 && ReferenceEquals(s, b)) return true;
        if (num >= 3 && ReferenceEquals(s, c)) return true;
        if (num >= 4 && ReferenceEquals(s, d)) return true;
        if (num >= 5 && ReferenceEquals(s, e)) return true;
        if (num >= 6 && ReferenceEquals(s, f)) return true;
        if (num >= 7 && ReferenceEquals(s, g)) return true;
        if (num >= 8 && ReferenceEquals(s, h)) return true;
        return false;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (!dibujarGizmo) return;
        Gizmos.color = new Color(0.2f, 0.85f, 1f, 0.25f);
        Gizmos.DrawWireSphere(transform.position, radioPulsoMenor);
        Gizmos.color = new Color(0.6f, 0.4f, 1f, 0.2f);
        Gizmos.DrawWireSphere(transform.position, radioPulsoMayor);
    }
#endif
}


///En el mapa Player intenta las acciones:
///Pulse o ResonancePulse → pulso menor
///PulseMajor → pulso mayor
///Sprint (opcional) como modificador: Sprint + Pulse = mayor
///Si no existen, crea acciones runtime:
///R / RB → menor (11)

/// AcciónTipoBindings sugeridosPulseButtonKeyboard R,
///  Gamepad Right ShoulderPulseMajorButtonShift+R (One Modifier),
///  Gamepad Right Trigger
/// Busca el InputActionAsset en el inspector o en Jugador2D.accionesEntrada.

///Shift+R o T / RT → mayor (22)///Sustituye Assets/Scripts/PulsoSintonia2D.cs.
///En el jugador: Add Component → PulsoSintonia2D.
///Requiere ResonanciaJugador2D.
/// Ahí se gasta resonancia y se emite la onda.Qué significa el 
/// ejemploDesde cualquier otro script (UI, tutorial, Jugador2D, un botón, etc.) 
/// puedes hacer:C#PulsoSintonia2D pulso = GetComponent<PulsoSintonia2D>();

///pulso.IntentarPulso(false); // pulso menor (coste 11)
///pulso.IntentarPulso(true);  // pulso mayor (coste 22)
/// O, si la referencia ya está guardada:C#[SerializeField] private PulsoSintonia2D pulso;

///void OnBotonPulsoUI()
//{
 ///   pulso.IntentarPulso(false);
///}