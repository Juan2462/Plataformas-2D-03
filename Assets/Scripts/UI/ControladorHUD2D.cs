using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class ControladorHUD2D : MonoBehaviour
{
    [Header("Referencias del jugador")]
    [SerializeField] private Jugador2D jugador;

    [Header("Barra de vida y animación de daño")]
    [SerializeField] private Image rellenoVida;
    [SerializeField] private Image barraRetrasoVida;
    [SerializeField] private Image[] segmentosVida;
    [SerializeField] private RectTransform contenedorVida;
    [SerializeField] private int vidaMaximaReferencia = 5;
    [SerializeField] private float velocidadRetrasoVida = 2.5f;
    [SerializeField] private float duracionPulsoDano = 0.25f;
    [SerializeField] private Color colorPulsoDano = new Color(1f, 0.35f, 0.25f, 1f);
    [SerializeField] private float intensidadTemblorVida = 6f;

    [Header("Medidor de resonancia y animación de gasto")]
    [SerializeField] private Image rellenoResonancia;
    [SerializeField] private Image rastroGastoResonancia;
    [SerializeField] private float resonanciaMaxima = 100f;
    [SerializeField] private float velocidadRastroResonancia = 3.5f;
    [SerializeField] private float duracionPulsoGasto = 0.22f;
    [SerializeField] private Color colorPulsoGasto = new Color(1f, 0.85f, 0.45f, 1f);

    [Header("Iconos de hechizos")]
    [SerializeField] private Image iconoHechizoActivo;
    [SerializeField] private Sprite[] spritesHechizos;

    [Header("Menú de pausa / inventario")]
    [SerializeField] private GameObject panelPausaInventario;
    [SerializeField] private GameObject cursorUI;
    [SerializeField] private bool pausarTiempoAlAbrir = true;
    [SerializeField] private InputActionReference accionAlternarMenu;

    private Component componenteResonancia;
    private int ultimaVidaRegistrada = -1;
    private float ultimaResonanciaRegistrada = -1f;
    private float objetivoRastroResonancia = 1f;
    private bool menuAbierto;
    private float escalaTiempoPreviaMenu = 1f;

    private Color colorOriginalVida = Color.white;
    private Color colorOriginalResonancia = Color.white;
    private Vector2 posicionOriginalContenedorVida;
    private Coroutine rutinaPulsoVida;
    private Coroutine rutinaPulsoResonancia;

    private void Awake()
    {
        if (jugador == null)
            jugador = FindFirstObjectByType<Jugador2D>();

        if (jugador != null)
            componenteResonancia = jugador.GetComponent("ResonanciaJugador2D") as Component;

        if (rellenoVida != null)
            colorOriginalVida = rellenoVida.color;

        if (rellenoResonancia != null)
            colorOriginalResonancia = rellenoResonancia.color;

        if (contenedorVida != null)
            posicionOriginalContenedorVida = contenedorVida.anchoredPosition;

        EstablecerEstadoMenu(false, forzar: true);
    }

    private void OnEnable()
    {
        if (accionAlternarMenu != null)
        {
            accionAlternarMenu.action.Enable();
            accionAlternarMenu.action.performed += OnAlternarMenuPerformed;
        }
    }

    private void OnDisable()
    {
        if (accionAlternarMenu != null)
        {
            accionAlternarMenu.action.performed -= OnAlternarMenuPerformed;
            accionAlternarMenu.action.Disable();
        }

        if (menuAbierto)
            EstablecerEstadoMenu(false, forzar: true);
    }

    private void Update()
    {
        RevisarEntradaMenuRespaldo();
        ActualizarVida();
        ActualizarResonancia();
    }

    // =========================================================
    // Vida + animación al perder vida
    // =========================================================

    private void ActualizarVida()
    {
        if (jugador == null)
            return;

        int actual = Mathf.Max(0, jugador.SaludActual);
        int maximo = Mathf.Max(1, vidaMaximaReferencia);
        float proporcion = Mathf.Clamp01((float)actual / maximo);

        if (ultimaVidaRegistrada < 0)
        {
            ultimaVidaRegistrada = actual;
            if (barraRetrasoVida != null)
                barraRetrasoVida.fillAmount = proporcion;
        }
        else if (actual < ultimaVidaRegistrada)
        {
            ultimaVidaRegistrada = actual;
            DispararAnimacionPerdidaVida();
        }
        else if (actual > ultimaVidaRegistrada)
        {
            ultimaVidaRegistrada = actual;
            if (barraRetrasoVida != null)
                barraRetrasoVida.fillAmount = proporcion;
        }

        if (rellenoVida != null)
            rellenoVida.fillAmount = proporcion;

        if (barraRetrasoVida != null && barraRetrasoVida.fillAmount > proporcion)
        {
            barraRetrasoVida.fillAmount = Mathf.MoveTowards(
                barraRetrasoVida.fillAmount,
                proporcion,
                velocidadRetrasoVida * Time.unscaledDeltaTime
            );
        }

        if (segmentosVida != null && segmentosVida.Length > 0)
        {
            for (int i = 0; i < segmentosVida.Length; i++)
            {
                if (segmentosVida[i] != null)
                    segmentosVida[i].enabled = i < actual;
            }
        }
    }

    private void DispararAnimacionPerdidaVida()
    {
        if (rutinaPulsoVida != null)
            StopCoroutine(rutinaPulsoVida);
        rutinaPulsoVida = StartCoroutine(AnimacionPerdidaVidaCoroutine());
    }

    private IEnumerator AnimacionPerdidaVidaCoroutine()
    {
        float transcurrido = 0f;

        while (transcurrido < duracionPulsoDano)
        {
            transcurrido += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(transcurrido / Mathf.Max(0.01f, duracionPulsoDano));
            float pulso = 1f - t;

            if (rellenoVida != null)
                rellenoVida.color = Color.Lerp(colorOriginalVida, colorPulsoDano, pulso);

            if (contenedorVida != null)
            {
                float offsetX = Random.Range(-1f, 1f) * intensidadTemblorVida * pulso;
                float offsetY = Random.Range(-1f, 1f) * intensidadTemblorVida * pulso;
                contenedorVida.anchoredPosition = posicionOriginalContenedorVida + new Vector2(offsetX, offsetY);
            }

            yield return null;
        }

        if (rellenoVida != null)
            rellenoVida.color = colorOriginalVida;

        if (contenedorVida != null)
            contenedorVida.anchoredPosition = posicionOriginalContenedorVida;

        rutinaPulsoVida = null;
    }

    // =========================================================
    // Resonancia + animación al gastar resonancia
    // =========================================================

    private void ActualizarResonancia()
    {
        if (componenteResonancia == null || resonanciaMaxima <= 0f)
            return;

        if (!TryLeerResonanciaActual(out float resActual))
            return;

        float proporcion = Mathf.Clamp01(resActual / resonanciaMaxima);

        if (ultimaResonanciaRegistrada < 0f)
        {
            ultimaResonanciaRegistrada = resActual;
            objetivoRastroResonancia = proporcion;
            if (rastroGastoResonancia != null)
                rastroGastoResonancia.fillAmount = proporcion;
        }
        else if (resActual < ultimaResonanciaRegistrada - 0.001f)
        {
            ultimaResonanciaRegistrada = resActual;
            objetivoRastroResonancia = proporcion;
            DispararAnimacionGastoResonancia();
        }
        else
        {
            ultimaResonanciaRegistrada = resActual;
            objetivoRastroResonancia = proporcion;
            if (rastroGastoResonancia != null && rastroGastoResonancia.fillAmount < proporcion)
                rastroGastoResonancia.fillAmount = proporcion;
        }

        if (rellenoResonancia != null)
            rellenoResonancia.fillAmount = proporcion;

        if (rastroGastoResonancia != null && rastroGastoResonancia.fillAmount > objetivoRastroResonancia)
        {
            rastroGastoResonancia.fillAmount = Mathf.MoveTowards(
                rastroGastoResonancia.fillAmount,
                objetivoRastroResonancia,
                velocidadRastroResonancia * Time.unscaledDeltaTime
            );
        }
    }

    private bool TryLeerResonanciaActual(out float valor)
    {
        valor = 0f;
        var prop = componenteResonancia.GetType().GetProperty("ResonanciaActual");
        if (prop == null)
            return false;

        object raw = prop.GetValue(componenteResonancia);
        if (raw is int iVal)
        {
            valor = iVal;
            return true;
        }
        if (raw is float fVal)
        {
            valor = fVal;
            return true;
        }
        return false;
    }

    private void DispararAnimacionGastoResonancia()
    {
        if (rutinaPulsoResonancia != null)
            StopCoroutine(rutinaPulsoResonancia);
        rutinaPulsoResonancia = StartCoroutine(AnimacionGastoResonanciaCoroutine());
    }

    private IEnumerator AnimacionGastoResonanciaCoroutine()
    {
        float transcurrido = 0f;

        while (transcurrido < duracionPulsoGasto)
        {
            transcurrido += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(transcurrido / Mathf.Max(0.01f, duracionPulsoGasto));
            float pulso = 1f - t;

            if (rellenoResonancia != null)
                rellenoResonancia.color = Color.Lerp(colorOriginalResonancia, colorPulsoGasto, pulso);

            if (rellenoResonancia != null)
            {
                float escala = 1f + 0.08f * pulso;
                rellenoResonancia.rectTransform.localScale = new Vector3(escala, escala, 1f);
            }

            yield return null;
        }

        if (rellenoResonancia != null)
        {
            rellenoResonancia.color = colorOriginalResonancia;
            rellenoResonancia.rectTransform.localScale = Vector3.one;
        }

        rutinaPulsoResonancia = null;
    }

    // =========================================================
    // Alternar menú de pausa / inventario
    // =========================================================

    private void OnAlternarMenuPerformed(InputAction.CallbackContext _)
    {
        AlternarMenuPausaInventario();
    }

    private void RevisarEntradaMenuRespaldo()
    {
        if (accionAlternarMenu != null)
            return;

        Keyboard teclado = Keyboard.current;
        if (teclado != null && (teclado.escapeKey.wasPressedThisFrame || teclado.tabKey.wasPressedThisFrame))
            AlternarMenuPausaInventario();
    }

    public void AlternarMenuPausaInventario()
    {
        EstablecerEstadoMenu(!menuAbierto);
    }

    public void AbrirMenuPausaInventario()
    {
        EstablecerEstadoMenu(true);
    }

    public void CerrarMenuPausaInventario()
    {
        EstablecerEstadoMenu(false);
    }

    public void EstablecerEstadoMenu(bool abrir, bool forzar = false)
    {
        if (!forzar && menuAbierto == abrir)
            return;

        menuAbierto = abrir;

        if (panelPausaInventario != null)
            panelPausaInventario.SetActive(abrir);

        if (cursorUI != null)
            cursorUI.SetActive(abrir);

        if (pausarTiempoAlAbrir)
        {
            if (abrir)
            {
                if (Time.timeScale > 0.001f)
                    escalaTiempoPreviaMenu = Time.timeScale;
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = escalaTiempoPreviaMenu > 0.001f ? escalaTiempoPreviaMenu : 1f;
            }
        }
    }

    public void SeleccionarIconoHechizo(int indice)
    {
        if (iconoHechizoActivo == null || spritesHechizos == null)
            return;
        if (indice < 0 || indice >= spritesHechizos.Length)
            return;

        iconoHechizoActivo.sprite = spritesHechizos[indice];
        iconoHechizoActivo.enabled = spritesHechizos[indice] != null;
    }
}

/* Antes de montar el Canvas, asegúrate de que cada pieza recortada
  (barra de vida, medidor de resonancia, iconos de hechizos, marco de menú,
  ranuras y cursor) esté en su .png con fondo transparente y configurada 
  así en el Inspector:
  Texture Type: Sprite (2D and UI)
  Pixels Per Unit (PPU): 16 (coherente con la retícula de 16x16)
  Filter Mode: Point (no filter) para conservar los bordes duros del pixel art 
  sin emborronado.Compression: None
  9-Slice (para marcos y barras extensibles): abre el Sprite Editor y
  ajusta los bordes en el marco de menú, ranuras o contenedores de barra
  si vas a redimensionarlos en el Canvas
  Para mantener el HUD limpio durante el gameplay y separar los menús:
  Canvas_HUD (Screen Space - Overlay o Camera, con Canvas Scaler en Scale
  With Screen Size, resolución de referencia p. ej. 1920x1080 o 1280x720, 
  y Match cerca de 0.5)Panel_EsquinaSuperiorIzquierdaImg_MarcoVida
   (contenedor / marco de corteza y brasa)Contenedor_SegmentosVida 
   (o Image tipo Filled / segmentos individuales para saludActual y saludMaxima)
   Img_MedidorResonancia (medidor de energía/alma con Image.Type = Filled, 
   Fill Method = Vertical o Horizontal)Panel_Habilidades 
   (iconos de hechizos como Ember Shot, Root Lash, Ash Shield y Resonance Blast)
   Panel_Interaccion (indicador contextual de interacción cuando hay un 
   Interactuable2D cerca)Canvas_Menus (desactivado al iniciar o controlado por
    estado de pausa/inventario)Img_MarcoMenu (con 9-Slice)Grid_Inventario 
    (ranuras e iconos de objetos)Img_CursorUI3. Script base para conectar HUD 
    con Jugador2D y ResonanciaJugador2DEn Jugador2D dispones de SaludActual
     (y saludMaxima en el Inspector), y en el proyecto se usa ResonanciaJugador2D
  (con ResonanciaActual y EstablecerResonancia). 
  Aquí tienes un controlador de HUD ligero y seguro (sin depender de nombres rígidos
  si algún componente no está en la escena):   
  Detalles clave para que no haya problemas en escena
  Evita escalados no enteros en pixel art: si ves que alguna
  línea de un marco o icono se deforma al cambiar el tamaño 
  de ventana, ajusta el Canvas Scaler o mantén el tamaño del 
  rectángulo proporcional a múltiplos del PPU (16).
  Raycast Target: desactiva Raycast Target en las imágenes decorativas
  del HUD (marcos, barras o iconos que no reciben clics) para ahorrar cálculos de UI.
  Transparencia limpia: si al recortar alguna pieza quedó algún borde blanco de 1px, 
  revisa que el recorte se haya hecho sobre los píxeles exactos antes de exportar a .png.*/