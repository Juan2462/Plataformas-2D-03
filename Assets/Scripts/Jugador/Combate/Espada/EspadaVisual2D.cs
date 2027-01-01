using UnityEngine;
/// <summary>
/// Añade un golpe visual de la espada al golpe básico (ataque horizontal o direccional),
/// <para>
/// El daño lo sigue resolviendo <see cref="Jugador2D.AtacarHacia"/>: este componente solo dibuja
/// la espada durante la ventana activa del golpe, con un barrido rápido que hace legible el alcance.
/// Requiere que <c>espadaVisual</c> de <see cref="Jugador2D"/> apunte al SpriteRenderer de la espada;
/// si no hay ninguno asignado, crea uno con un sprite simple para que el golpe nunca sea invisible.
/// </para>
/// </summary>



[DisallowMultipleComponent]
public sealed class EspadaVisual2D : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Jugador2D jugador;
    [SerializeField] private CombateJugador2D combate;
    [Tooltip("Sprite de la espada. Si se deja vacío se crea un sprite generado.")]
    [SerializeField] private SpriteRenderer espada;
    [SerializeField] private Sprite spriteEspada;

    [Header("Aspecto")]
    [Tooltip("Longitud visual de la espada en unidades de mundo.")]
    [Min(0.2f)] public float longitud = 1.05f;
    [Min(0.02f)] public float grosor = 0.13f;
    public Color colorHoja = new Color(0.85f, 0.95f, 1f, 1f);
    public Color colorMango = new Color(0.45f, 0.32f, 0.2f, 1f);
    [Tooltip("Capa de orden por delante del jugador.")]
    public int ordenRelativo = 2;

    [Header("Barrido")]
    [Tooltip("Ángulo inicial y final del barrido (grados) para el ataque horizontal.")]
    public float barridoDesde = -35f;
    public float barridoHasta = 40f;
    [Min(0.02f)] public float duracionBarrido = 0.14f;

    private float inicioGolpe = -1f;
    private bool golpeEnCurso;
    private DireccionAtaque2D direccionGolpe = DireccionAtaque2D.Horizontal;
    private int golpesDetectados;
    public int GolpesDetectados => golpesDetectados;

    /// <summary>
    /// Llamado por Jugador2D al iniciar un golpe. Evita que Combate posicione la espada a mano.
    /// </summary>
    public void NotificarGolpe(DireccionAtaque2D direccion)
    {
        golpeEnCurso = true;
        inicioGolpe = Time.time;
        direccionGolpe = direccion;
        golpesDetectados++;
        Mostrar();
    }

    private void Awake()
    {
        if (jugador == null)
            jugador = GetComponent<Jugador2D>();
        if (combate == null)
            combate = GetComponent<CombateJugador2D>();

        AsegurarEspada();
        Ocultar();
    }

    private void AsegurarEspada()
    {
        if (espada != null)
            return;

        if (jugador != null && jugador.espadaVisual != null &&
            jugador.espadaVisual.TryGetComponent(out SpriteRenderer existente))
        {
            espada = existente;
            return;
        }

        GameObject objeto = new GameObject("Espada visual");
        objeto.transform.SetParent(transform, false);
        espada = objeto.AddComponent<SpriteRenderer>();
        espada.sprite = spriteEspada != null ? spriteEspada : CrearSpriteEspada();

        SpriteRenderer srJugador = GetComponent<SpriteRenderer>();
        espada.sortingLayerID = srJugador != null ? srJugador.sortingLayerID : 0;
        espada.sortingOrder = (srJugador != null ? srJugador.sortingOrder : 0) + ordenRelativo;

        if (jugador != null && jugador.espadaVisual == null)
            jugador.espadaVisual = objeto;
    }

    private Sprite CrearSpriteEspada()
    {
        const int ancho = 32;
        const int alto = 8;
        Texture2D textura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            name = "Espada generada"
        };

        Color32[] pixeles = new Color32[ancho * alto];
        Color32 hoja = colorHoja;
        Color32 filo = new Color32(255, 255, 255, 255);
        Color32 mango = colorMango;

        for (int y = 0; y < alto; y++)
        {
            for (int x = 0; x < ancho; x++)
            {
                Color32 c = new Color32(0, 0, 0, 0);

                if (x < 8)
                    c = mango;
                else if (x < 10)
                    c = y >= 1 && y <= alto - 2 ? new Color32(120, 120, 130, 255) : new Color32(0, 0, 0, 0);
                else
                {
                    int mitad = alto / 2;
                    int medioGrosor = Mathf.Max(1, (ancho - x) / 6);
                    bool dentro = y >= mitad - medioGrosor && y <= mitad + medioGrosor;
                    if (dentro)
                        c = y == mitad + medioGrosor ? filo : hoja;
                }

                pixeles[y * ancho + x] = c;
            }
        }

        textura.SetPixels32(pixeles);
        textura.Apply(false, false);
        return Sprite.Create(textura, new Rect(0, 0, ancho, alto), new Vector2(0.05f, 0.5f), 16f);
    }

    private bool EstaGolpeando()
    {
        if (combate != null)
            return combate.FaseActual == CombateJugador2D.FaseAtaque.Active;

        if (jugador == null || jugador.espadaVisual == null)
            return false;

        return jugador.espadaVisual.activeSelf;
    }

    private DireccionAtaque2D ObtenerDireccionActual()
    {
        if (combate != null && combate.EstaAtacando)
            return combate.UltimaDireccionAtaque;
        return jugador != null ? jugador.UltimaDireccionAtaque : DireccionAtaque2D.Horizontal;
    }

    private void Update()
    {
        if (espada == null)
            return;

        bool atacando = EstaGolpeando();
        if (atacando && !golpeEnCurso)
        {
            golpeEnCurso = true;
            inicioGolpe = Time.time;
            direccionGolpe = ObtenerDireccionActual();
            golpesDetectados++;
            Mostrar();
        }
        else if (!atacando && golpeEnCurso)
        {
            golpeEnCurso = false;
            Ocultar();
        }

        if (!golpeEnCurso)
            return;

        Posicionar(Time.time - inicioGolpe);
    }

    private void Posicionar(float transcurrido)
    {
        float t = Mathf.Clamp01(transcurrido / Mathf.Max(0.02f, duracionBarrido));
        float dir = jugador != null && jugador.MirandoDerecha ? 1f : -1f;
        float baseX = jugador != null ? jugador.alcanceAtaque * 0.15f : 0.1f;

        switch (direccionGolpe)
        {
            case DireccionAtaque2D.Arriba:
                espada.transform.localPosition = new Vector3(0f, baseX, 0f);
                espada.transform.localRotation = Quaternion.Euler(0f, 0f, 90f + Mathf.Lerp(-20f, 20f, t));
                espada.transform.localScale = new Vector3(longitud, grosor * 4f, 1f);
                break;
            case DireccionAtaque2D.Abajo:
                espada.transform.localPosition = new Vector3(0f, -baseX, 0f);
                espada.transform.localRotation = Quaternion.Euler(0f, 0f, -90f + Mathf.Lerp(20f, -20f, t));
                espada.transform.localScale = new Vector3(longitud, grosor * 4f, 1f);
                break;
            default:
                espada.transform.localPosition = new Vector3(dir * baseX, 0.02f, 0f);
                float angulo = Mathf.Lerp(barridoDesde, barridoHasta, t);
                espada.transform.localRotation = Quaternion.Euler(0f, 0f, dir > 0f ? angulo : 180f - angulo);
                espada.transform.localScale = new Vector3(dir * longitud, grosor * 4f, 1f);
                break;
        }

        Color c = espada.color;
        c.a = 1f - Mathf.SmoothStep(0.65f, 1f, t);
        espada.color = c;
    }

    private void Mostrar()
    {
        if (espada == null)
            return;
        espada.gameObject.SetActive(true);
        Color c = espada.color;
        c.a = 1f;
        espada.color = c;
    }

    private void Ocultar()
    {
        if (espada != null)
            espada.gameObject.SetActive(false);
    }
}