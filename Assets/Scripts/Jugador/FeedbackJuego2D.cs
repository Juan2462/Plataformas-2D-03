using UnityEngine;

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
}