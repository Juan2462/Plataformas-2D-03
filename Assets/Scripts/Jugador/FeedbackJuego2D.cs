using System.Collections;
using UnityEngine;

/// <summary>
/// Punto único de entrada para feedback de combate y daño:
/// sacudida de cámara, hit-stop breve y acceso a estela de dash.
/// El tintado del sprite lo hace <see cref="FeedbackImpacto2D"/> en el objetivo.
/// </summary>
public static class FeedbackJuego2D
{
    private static float hitStopHasta;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Preparar()
    {
        if (SacudidaCamaraSegura.Instancia == null)
        {
            GameObject objeto = new GameObject("Sacudida de cámara");
            objeto.AddComponent<SacudidaCamaraSegura>();
        }
    }

    // --- Atajos de sacudida ---
    public static void GolpeNormal() => Sacudir(0.12f);
    public static void GolpeFinisher() => Sacudir(0.3f);
    public static void Pogo() => Sacudir(0.18f);
    public static void DescargaPresion() => Sacudir(0.35f);
    public static void EnemigoDerrotado() => Sacudir(0.16f);

    /// <summary>Solo sacudida al recibir daño (compatibilidad).</summary>
    public static void DanioRecibido() => Sacudir(0.22f);

    /// <summary>
    /// Efecto completo al recibir daño: sacudida + parpadeo + hit-stop opcional.
    /// Llamar desde <see cref="VidaJugador2D"/> cuando el golpe se aplica de verdad.
    /// </summary>
    /// <param name="objetivo">Transform/jugador que recibe el golpe (lleva FeedbackImpacto2D).</param>
    /// <param name="duracionIFrames">Duración del parpadeo de invulnerabilidad.</param>
    /// <param name="intervaloParpadeo">Intervalo del parpadeo.</param>
    /// <param name="traumaCamara">Intensidad de sacudida (0-1).</param>
    /// <param name="hitStopSegundos">Congelación breve del tiempo de juego (0 = ninguna).</param>
    public static void AlRecibirDanio(
        Component objetivo,
        float duracionIFrames = 0.75f,
        float intervaloParpadeo = 0.08f,
        float traumaCamara = 0.22f,
        float hitStopSegundos = 0.045f)
    {
        Sacudir(traumaCamara);

        if (objetivo != null)
        {
            FeedbackImpacto2D feedback = objetivo.GetComponent<FeedbackImpacto2D>();
            if (feedback == null)
                feedback = objetivo.GetComponentInChildren<FeedbackImpacto2D>();
            if (feedback == null)
                feedback = objetivo.gameObject.AddComponent<FeedbackImpacto2D>();

            feedback.MostrarInvulnerabilidad(duracionIFrames, intervaloParpadeo);
        }

        if (hitStopSegundos > 0f && !InterfazJuego2D.ReducirDestellos)
            ActivarHitStop(hitStopSegundos);
    }

    /// <summary>Flash corto en un enemigo/objeto al ser golpeado.</summary>
    public static void AlInfligirGolpe(Component objetivoGolpeado, bool finisher = false)
    {
        Sacudir(finisher ? 0.28f : 0.12f);

        if (objetivoGolpeado == null)
            return;

        FeedbackImpacto2D feedback = objetivoGolpeado.GetComponent<FeedbackImpacto2D>();
        if (feedback == null)
            feedback = objetivoGolpeado.GetComponentInChildren<FeedbackImpacto2D>();
        if (feedback == null)
            feedback = objetivoGolpeado.gameObject.AddComponent<FeedbackImpacto2D>();

        feedback.MostrarImpacto(finisher ? 0.14f : 0.08f);

        if (finisher && !InterfazJuego2D.ReducirDestellos)
            ActivarHitStop(0.06f);
    }

    public static void Sacudir(float trauma)
    {
        if (trauma <= 0f)
            return;
        SacudidaCamaraSegura.AgregarTrauma(trauma);
    }

    public static EstelaDash2D ObtenerEstela(Component jugador)
    {
        if (jugador == null)
            return null;

        if (!jugador.TryGetComponent(out EstelaDash2D estela))
            estela = jugador.gameObject.AddComponent<EstelaDash2D>();
        return estela;
    }

    public static void ActivarHitStop(float segundos)
    {
        if (segundos <= 0f)
            return;

        Preparar();
        if (SacudidaCamaraSegura.Instancia != null)
            SacudidaCamaraSegura.Instancia.SolicitarHitStop(segundos);
    }

    private sealed class SacudidaCamaraSegura : MonoBehaviour
    {
        public static SacudidaCamaraSegura Instancia { get; private set; }

        private float traumaActual;
        private Vector3 offsetAplicado;
        private float hitStopRestante;
        private float escalaTiempoPrevia = 1f;
        private bool enHitStop;

        private void Awake()
        {
            if (Instancia != null && Instancia != this)
            {
                Destroy(gameObject);
                return;
            }

            Instancia = this;
            DontDestroyOnLoad(gameObject);
        }

        public static void AgregarTrauma(float cantidad)
        {
            if (Instancia == null)
                Preparar();
            if (Instancia != null)
                Instancia.traumaActual = Mathf.Clamp01(Instancia.traumaActual + Mathf.Max(0f, cantidad));
        }

        public void SolicitarHitStop(float segundos)
        {
            hitStopRestante = Mathf.Max(hitStopRestante, segundos);
            if (!enHitStop)
            {
                enHitStop = true;
                escalaTiempoPrevia = Time.timeScale <= 0.01f ? 1f : Time.timeScale;
                Time.timeScale = 0f;
            }
        }

        private void Update()
        {
            if (!enHitStop)
                return;

            // unscaled: avanza aunque timeScale sea 0
            hitStopRestante -= Time.unscaledDeltaTime;
            if (hitStopRestante <= 0f)
            {
                hitStopRestante = 0f;
                enHitStop = false;
                Time.timeScale = escalaTiempoPrevia > 0.01f ? escalaTiempoPrevia : 1f;
            }
        }

        private void LateUpdate()
        {
            Camera cam = Camera.main;
            if (cam == null)
                return;

            // Quitar offset del frame anterior
            if (offsetAplicado.sqrMagnitude > 0.000001f)
            {
                cam.transform.localPosition -= offsetAplicado;
                offsetAplicado = Vector3.zero;
            }

            if (traumaActual <= 0.001f)
            {
                traumaActual = 0f;
                return;
            }

            float escala = InterfazJuego2D.ReducirDestellos ? 0.35f : 1f;
            float sacudida = traumaActual * traumaActual * 0.28f * escala;
            float ox = (Mathf.PerlinNoise(Time.unscaledTime * 28f, 0.17f) * 2f - 1f) * sacudida;
            float oy = (Mathf.PerlinNoise(0.53f, Time.unscaledTime * 28f) * 2f - 1f) * sacudida;
            offsetAplicado = new Vector3(ox, oy, 0f);
            cam.transform.localPosition += offsetAplicado;

            traumaActual = Mathf.MoveTowards(traumaActual, 0f, Time.unscaledDeltaTime * 1.8f);
        }

        private void OnDestroy()
        {
            if (enHitStop)
                Time.timeScale = escalaTiempoPrevia > 0.01f ? escalaTiempoPrevia : 1f;
            if (Instancia == this)
                Instancia = null;
        }
    }
}


/*using UnityEngine;

/// <summary>
/// Punto único de entrada para feedback de impacto (sacudida de cámara y estela de dash).
/// </summary>
public static class FeedbackJuego2D
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Preparar()
    {
        if (SacudidaCamaraSegura.Instancia == null)
            new GameObject("Sacudida de cámara").AddComponent<SacudidaCamaraSegura>();
    }

    public static void GolpeNormal() => SacudidaCamaraSegura.AgregarTrauma(0.12f);
    public static void GolpeFinisher() => SacudidaCamaraSegura.AgregarTrauma(0.3f);
    public static void Pogo() => SacudidaCamaraSegura.AgregarTrauma(0.18f);
    public static void DescargaPresion() => SacudidaCamaraSegura.AgregarTrauma(0.35f);
    public static void DanioRecibido() => SacudidaCamaraSegura.AgregarTrauma(0.22f);
    public static void EnemigoDerrotado() => SacudidaCamaraSegura.AgregarTrauma(0.16f);

    public static EstelaDash2D ObtenerEstela(Component jugador)
    {
        if (jugador == null)
            return null;

        if (!jugador.TryGetComponent(out EstelaDash2D estela))
            estela = jugador.gameObject.AddComponent<EstelaDash2D>();
        return estela;
    }

    public static void Sacudir(float trauma) => SacudidaCamaraSegura.AgregarTrauma(trauma);

    private sealed class SacudidaCamaraSegura : MonoBehaviour
    {
        public static SacudidaCamaraSegura Instancia { get; private set; }

        private float traumaActual;
        private Vector3 offsetOriginal;

        private void Awake()
        {
            if (Instancia != null && Instancia != this)
            {
                Destroy(gameObject);
                return;
            }
            Instancia = this;
            DontDestroyOnLoad(gameObject);
        }

        public static void AgregarTrauma(float cantidad)
        {
            if (Instancia == null)
                Preparar();
            if (Instancia != null)
                Instancia.traumaActual = Mathf.Clamp01(Instancia.traumaActual + Mathf.Max(0f, cantidad));
        }

        private void LateUpdate()
        {
            Camera cam = Camera.main;
            if (cam == null)
                return;

            if (traumaActual <= 0.001f)
            {
                traumaActual = 0f;
                return;
            }

            float sacudida = traumaActual * traumaActual * 0.25f;
            float ox = (Mathf.PerlinNoise(Time.unscaledTime * 28f, 0f) * 2f - 1f) * sacudida;
            float oy = (Mathf.PerlinNoise(0f, Time.unscaledTime * 28f) * 2f - 1f) * sacudida;
            cam.transform.localPosition += new Vector3(ox - offsetOriginal.x, oy - offsetOriginal.y, 0f);
            offsetOriginal = new Vector3(ox, oy, 0f);

            traumaActual = Mathf.MoveTowards(traumaActual, 0f, Time.unscaledDeltaTime * 1.8f);
        }
    }
}*/