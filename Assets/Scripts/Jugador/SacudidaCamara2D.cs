using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Sacudida de cámara por trauma (estilo "juice" de acción 2D).
/// - Se llama con AgregarTrauma(0.0-1.0) desde golpes, pogo, descarga de presión o daño recibido.
/// - El desplazamiento se aplica al transform de la cámara como offset temporal, así que
///   funciona con cualquier script de seguimiento (CamaraZona2D, Cinemachine, etc.).
/// - Respeta la opción "Reducir destellos" de <see cref="InterfazJuego2D"/> (accesibilidad),
///   que en este proyecto también reduce sacudidas de pantalla.
/// - No requiere configuración en el Inspector: se crea solo al primer uso.
/// </summary>
[DisallowMultipleComponent]
public sealed class SacudidaCamara2D : MonoBehaviour
{
    public static SacudidaCamara2D Instancia { get; private set; }

    [Header("Intensidad")]
    [Tooltip("Trauma máximo que se acumula (se recorta a 1).")]
    [Range(0.1f, 2f)] public float traumaMaximo = 1f;

    [Tooltip("Desplazamiento en unidades de mundo con trauma = 1.")]
    [Min(0f)] public float desplazamientoMaximo = 0.22f;

    [Tooltip("Giro máximo en grados con trauma = 1.")]
    [Min(0f)] public float giroMaximo = 2.5f;

    [Header("Tiempo")]
    [Tooltip("Cuánto tarda el trauma en bajar de 1 a 0 (segundos, tiempo real).")]
    [Min(0.05f)] public float tiempoDesvanecido = 0.35f;

    [Tooltip("Frecuencia del ruido. Valores altos = sacudida más nerviosa.")]
    [Min(1f)] public float frecuenciaRuido = 22f;

    [Header("Accesibilidad")]
    [Tooltip("Multiplicador aplicado cuando la opción 'Reducir destellos' está activa.")]
    [Range(0f, 1f)] public float factorConDestellosReducidos = 0.25f;

    private float trauma;
    private Transform camara;
    private Vector3 posicionBase;
    private float semilla;

    private void Awake()
    {
        Instancia = this;
        semilla = Random.value * 100f;
        RegistrarCamara();
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
        if (Instancia == this)
            Instancia = null;
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        trauma = 0f;
        RegistrarCamara();
    }

    private void RegistrarCamara()
    {
        camara = Camera.main != null ? Camera.main.transform : null;
        posicionBase = camara != null ? camara.localPosition : Vector3.zero;
    }

    /// <summary>Añade trauma (0-1). Llamar varias veces seguidas acumula la sacudida.</summary>
    public static void AgregarTrauma(float cantidad)
    {
        if (cantidad <= 0f)
            return;

        if (Instancia == null)
        {
            GameObject objeto = new GameObject("Sacudida de cámara");
            Instancia = objeto.AddComponent<SacudidaCamara2D>();
        }

        Instancia.trauma = Mathf.Clamp01(Instancia.trauma + cantidad);
    }

    private void LateUpdate()
    {
        if (camara == null)
            RegistrarCamara();
        if (camara == null)
            return;

        if (trauma <= 0f)
        {
            // Devuelve la cámara a su posición de reposo sin pelearse con el seguimiento.
            camara.localPosition = Vector3.Lerp(camara.localPosition, posicionBase, 0.35f);
            camara.localRotation = Quaternion.Slerp(camara.localRotation, Quaternion.identity, 0.35f);
            return;
        }

        float escala = InterfazJuego2D.ReducirDestellos ? factorConDestellosReducidos : 1f;
        float intensidad = Mathf.Clamp01(trauma / Mathf.Max(0.1f, traumaMaximo));
        float sacudida = intensidad * intensidad; // curva cuadrática: arranque suave, caída rápida

        float t = Time.unscaledTime * frecuenciaRuido;
        float x = (Mathf.PerlinNoise(semilla, t) - 0.5f) * 2f;
        float y = (Mathf.PerlinNoise(semilla + 13.7f, t) - 0.5f) * 2f;
        float giro = (Mathf.PerlinNoise(semilla + 31.3f, t) - 0.5f) * 2f;

        camara.localPosition = posicionBase + new Vector3(x, y, 0f) * (desplazamientoMaximo * sacudida * escala);
        camara.localRotation = Quaternion.Euler(0f, 0f, giro * giroMaximo * sacudida * escala);

        trauma = Mathf.Max(0f, trauma - Time.unscaledDeltaTime / Mathf.Max(0.05f, tiempoDesvanecido));
    }
}
