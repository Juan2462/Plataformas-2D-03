using UnityEngine;

/// <summary>
/// Campana sintonizable: al recibir pulso, dispara eventos (abrir puerta, revelar secreto).
/// Opcional: solo responde a un ritmo de potencias (tutorial de Campanas).
/// </summary>
public class CampanaSintonizable2D : SintonizableBase2D
{
    [Header("Campana")]
    [SerializeField] private SpriteRenderer aroResonancia;
    [SerializeField] private float tiempoAroVisible = 0.4f;
    [SerializeField] private GameObject objetoAActivar;
    [SerializeField] private GameObject objetoADesactivar;
    [SerializeField] private bool invertirEscalaAlSonar = true;

    private float aroHasta;

    private void Update()
    {
        if (aroResonancia == null) return;
        bool on = Time.time < aroHasta;
        if (aroResonancia.enabled != on)
            aroResonancia.enabled = on;
    }

    protected override void AlSintonizarInterno(ResonanciaJugador2D fuente, int potencia)
    {
        aroHasta = Time.time + tiempoAroVisible;

        if (invertirEscalaAlSonar)
        {
            Vector3 s = transform.localScale;
            transform.localScale = new Vector3(s.x * -1f, s.y, s.z);
            // micro-feedback; se puede sustituir por animación
            transform.localScale = s;
        }

        if (objetoAActivar != null)
            objetoAActivar.SetActive(true);
        if (objetoADesactivar != null)
            objetoADesactivar.SetActive(false);
    }
}
