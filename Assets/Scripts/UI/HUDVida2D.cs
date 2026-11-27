using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD de integridad de Sira.
/// Fuente de verdad: <see cref="VidaJugador2D"/> (eventos VidaCambiada / JugadorDerrotado).
///
/// Uso en escena:
/// 1. Canvas (Screen Space Overlay) + CanvasScaler (p. ej. 1600x900, Match 0.5).
/// 2. Añade este script a un objeto del HUD.
/// 3. Asigna Jugador o Vida; si no, busca en escena al cargar.
/// 4. Conecta texto y/o barra (Slider o Image Filled) y/o segmentos.
///
/// Compatible con InterfazJuego2D: puedes usarlo en un Canvas propio
/// o dejar la vida solo a InterfazJuego2D si ya te basta el HUD generado por código.
/// </summary>
[DisallowMultipleComponent]
public sealed class HUDVida2D : MonoBehaviour
{
    [Header("Fuente")]
    [SerializeField] private Jugador2D jugador;
    [SerializeField] private VidaJugador2D vida;

    [Header("Texto")]
    [SerializeField] private Text textoIntegridad;
    [SerializeField] private string formatoTexto = "INTEGRIDAD  {0} / {1}";
    [SerializeField] private bool ocultarTextoSiCeroYMuerto = false;

    [Header("Barra (Slider)")]
    [SerializeField] private Slider barraSlider;

    [Header("Barra (Image Filled)")]
    [SerializeField] private Image rellenoVida;
    [SerializeField] private Image barraRetraso;
    [SerializeField] private float velocidadRetraso = 2.5f;

    [Header("Segmentos (máscaras / corazones)")]
    [SerializeField] private Image[] segmentosVida;
    [SerializeField] private bool usarFillAmountEnSegmentos = false;

    [Header("Feedback visual")]
    [SerializeField] private RectTransform contenedorVida;
    [SerializeField] private float intensidadTemblor = 6f;
    [SerializeField] private float duracionPulsoDano = 0.25f;
    [SerializeField] private Color colorPulsoDano = new Color(1f, 0.35f, 0.25f, 1f);

    private int ultimaVida = -1;
    private int ultimaMaxima = -1;
    private float rellenoObjetivo = 1f;
    private float retrasoActual = 1f;
    private Color colorOriginalRelleno = Color.white;
    private Vector2 posicionOriginalContenedor;
    private Coroutine rutinaPulso;
    private bool vinculado;

    private void Awake()
    {
        ResolverReferencias();

        if (rellenoVida != null)
            colorOriginalRelleno = rellenoVida.color;

        if (contenedorVida != null)
            posicionOriginalContenedor = contenedorVida.anchoredPosition;
    }

    private void OnEnable()
    {
        ResolverReferencias();
        Vincular();
        RefrescarInmediato();
    }

    private void OnDisable()
    {
        Desvincular();
        if (rutinaPulso != null)
        {
            StopCoroutine(rutinaPulso);
            rutinaPulso = null;
        }
    }

    private void LateUpdate()
    {
        // Por si el jugador se instancia al cargar zona después que el HUD
        if (!vinculado)
        {
            ResolverReferencias();
            Vincular();
            if (vinculado)
                RefrescarInmediato();
        }

        ActualizarBarraRetraso();
    }

    /// <summary>
    /// Permite enlazar manualmente (p. ej. desde un gestor al cambiar de escena).
    /// </summary>
    public void Configurar(VidaJugador2D nuevaVida, Jugador2D nuevoJugador = null)
    {
        Desvincular();
        vida = nuevaVida;
        if (nuevoJugador != null)
            jugador = nuevoJugador;
        Vincular();
        RefrescarInmediato();
    }

    private void ResolverReferencias()
    {
        if (jugador == null)
            jugador = FindFirstObjectByType<Jugador2D>();

        if (vida == null && jugador != null)
            vida = jugador.GetComponent<VidaJugador2D>();

        if (vida == null)
            vida = FindFirstObjectByType<VidaJugador2D>();
    }

    private void Vincular()
    {
        if (vida == null || vinculado)
            return;

        vida.VidaCambiada += AlCambiarVida;
        vida.JugadorDerrotado += AlDerrotarJugador;
        vinculado = true;
    }

    private void Desvincular()
    {
        if (vida == null || !vinculado)
            return;

        vida.VidaCambiada -= AlCambiarVida;
        vida.JugadorDerrotado -= AlDerrotarJugador;
        vinculado = false;
    }

    private void AlCambiarVida(int actual, int maxima)
    {
        bool perdioVida = ultimaVida >= 0 && actual < ultimaVida;

        AplicarValores(actual, maxima);

        if (perdioVida)
            DispararPulsoDano();
    }

    private void AlDerrotarJugador()
    {
        if (vida == null)
            return;

        AplicarValores(0, vida.VidaMaxima);
        DispararPulsoDano();
    }

    private void RefrescarInmediato()
    {
        if (vida == null)
        {
            AplicarValores(0, 1);
            return;
        }

        AplicarValores(vida.VidaActual, vida.VidaMaxima);
        retrasoActual = rellenoObjetivo;
        if (barraRetraso != null)
            barraRetraso.fillAmount = retrasoActual;
    }

    private void AplicarValores(int actual, int maxima)
    {
        actual = Mathf.Max(0, actual);
        maxima = Mathf.Max(1, maxima);

        ultimaVida = actual;
        ultimaMaxima = maxima;
        rellenoObjetivo = (float)actual / maxima;

        if (textoIntegridad != null)
        {
            bool ocultar = ocultarTextoSiCeroYMuerto && actual <= 0;
            textoIntegridad.enabled = !ocultar;
            if (!ocultar)
                textoIntegridad.text = string.Format(formatoTexto, actual, maxima);
        }

        if (barraSlider != null)
        {
            barraSlider.minValue = 0f;
            barraSlider.maxValue = maxima;
            barraSlider.wholeNumbers = true;
            barraSlider.value = actual;
        }

        if (rellenoVida != null)
            rellenoVida.fillAmount = rellenoObjetivo;

        ActualizarSegmentos(actual, maxima);
    }

    private void ActualizarSegmentos(int actual, int maxima)
    {
        if (segmentosVida == null || segmentosVida.Length == 0)
            return;

        for (int i = 0; i < segmentosVida.Length; i++)
        {
            Image segmento = segmentosVida[i];
            if (segmento == null)
                continue;

            if (usarFillAmountEnSegmentos)
            {
                // Cada segmento representa 1 punto; fill 1 o 0
                segmento.fillAmount = i < actual ? 1f : 0f;
                segmento.enabled = i < maxima;
            }
            else
            {
                // Activar/desactivar como “máscaras” o corazones
                segmento.enabled = i < maxima;
                Color c = segmento.color;
                c.a = i < actual ? 1f : 0.25f;
                segmento.color = c;
            }
        }
    }

    private void ActualizarBarraRetraso()
    {
        if (barraRetraso == null)
            return;

        if (retrasoActual > rellenoObjetivo)
        {
            retrasoActual = Mathf.MoveTowards(
                retrasoActual,
                rellenoObjetivo,
                velocidadRetraso * Time.unscaledDeltaTime);
        }
        else
        {
            retrasoActual = rellenoObjetivo;
        }

        barraRetraso.fillAmount = retrasoActual;
    }

    private void DispararPulsoDano()
    {
        if (!isActiveAndEnabled)
            return;

        if (rutinaPulso != null)
            StopCoroutine(rutinaPulso);

        rutinaPulso = StartCoroutine(RutinaPulsoDano());
    }

    private IEnumerator RutinaPulsoDano()
    {
        float duracion = Mathf.Max(0.05f, duracionPulsoDano);
        float t = 0f;

        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            float n = 1f - Mathf.Clamp01(t / duracion);
            float onda = Mathf.Sin(n * Mathf.PI);

            if (rellenoVida != null)
                rellenoVida.color = Color.Lerp(colorOriginalRelleno, colorPulsoDano, onda);

            if (contenedorVida != null)
            {
                float ox = (Mathf.PerlinNoise(Time.unscaledTime * 40f, 0f) - 0.5f) * 2f;
                float oy = (Mathf.PerlinNoise(0f, Time.unscaledTime * 40f) - 0.5f) * 2f;
                contenedorVida.anchoredPosition =
                    posicionOriginalContenedor + new Vector2(ox, oy) * intensidadTemblor * onda;
            }

            yield return null;
        }

        if (rellenoVida != null)
            rellenoVida.color = colorOriginalRelleno;

        if (contenedorVida != null)
            contenedorVida.anchoredPosition = posicionOriginalContenedor;

        rutinaPulso = null;
    }
}
