using UnityEngine;

/// <summary>
/// Barrera de eco: solo se abre con potencia suficiente (pulso mayor o hechizo).
/// </summary>
public class BarreraEco2D : SintonizableBase2D
{
    [Header("Barrera")]
    [SerializeField] private Collider2D colliderBloqueo;
    [SerializeField] private SpriteRenderer spriteBarrera;
    [SerializeField] private Behaviour[] desactivarAlAbrir;
    [SerializeField] private float fadeSegundos = 0.35f;

    private bool abierta;

    private void Awake()
    {
        // SintonizableBase también usa Awake; asegurar refs
        if (colliderBloqueo == null)
            colliderBloqueo = GetComponent<Collider2D>();
        if (spriteBarrera == null)
            spriteBarrera = GetComponent<SpriteRenderer>();
    }

    public override bool PuedeSintonizar(ResonanciaJugador2D fuente, int potencia)
    {
        if (abierta) return false;
        return base.PuedeSintonizar(fuente, potencia);
    }

    protected override void AlSintonizarInterno(ResonanciaJugador2D fuente, int potencia)
    {
        if (abierta) return;
        abierta = true;

        if (colliderBloqueo != null)
            colliderBloqueo.enabled = false;

        if (desactivarAlAbrir != null)
        {
            foreach (var b in desactivarAlAbrir)
            {
                if (b != null) b.enabled = false;
            }
        }

        if (spriteBarrera != null && fadeSegundos > 0f)
            StartCoroutine(FadeYApagar());
        else if (spriteBarrera != null)
            spriteBarrera.enabled = false;
    }

    private System.Collections.IEnumerator FadeYApagar()
    {
        Color c = spriteBarrera.color;
        float t = 0f;
        while (t < fadeSegundos)
        {
            t += Time.deltaTime;
            float a = 1f - Mathf.Clamp01(t / fadeSegundos);
            spriteBarrera.color = new Color(c.r, c.g, c.b, a);
            yield return null;
        }
        spriteBarrera.enabled = false;
    }
}
