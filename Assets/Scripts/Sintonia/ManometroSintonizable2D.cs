using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Manómetro a cero: el pulso lo "reactiva" y puede abrir una compuerta vía UnityEvent.
/// </summary>
public class ManometroSintonizable2D : SintonizableBase2D
{
    [Header("Manómetro")]
    [SerializeField] private Transform aguja;
    [SerializeField] private float anguloApagado = -90f;
    [SerializeField] private float anguloActivo = 45f;
    [SerializeField] private float velocidadAguja = 180f;
    public UnityEvent OnCompuerta;

    private float anguloObjetivo;
    private bool activado;

    private void Start()
    {
        anguloObjetivo = anguloApagado;
        AplicarAngulo(anguloApagado);
    }

    private void Update()
    {
        if (aguja == null) return;
        float z = Mathf.MoveTowardsAngle(aguja.localEulerAngles.z, anguloObjetivo, velocidadAguja * Time.deltaTime);
        aguja.localEulerAngles = new Vector3(0f, 0f, z);
    }

    protected override void AlSintonizarInterno(ResonanciaJugador2D fuente, int potencia)
    {
        if (activado) return;
        activado = true;
        anguloObjetivo = anguloActivo;
        OnCompuerta?.Invoke();
    }

    private void AplicarAngulo(float z)
    {
        if (aguja != null)
            aguja.localEulerAngles = new Vector3(0f, 0f, z);
    }
}
