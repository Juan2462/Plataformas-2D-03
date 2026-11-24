using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Implementación genérica de ISintonizable2D para props de nivel.
/// Configura potencia mínima, usos, eventos y feedback visual simple.
/// </summary>
[DisallowMultipleComponent]
public class SintonizableBase2D : MonoBehaviour, ISintonizable2D
{
    public enum ModoUso
    {
        Infinito,
        UnSoloUso,
        UsosLimitados
    }

    [Header("Sintonía")]
    [SerializeField, Min(1)] private int potenciaMinima = 11;
    [SerializeField] private ModoUso modoUso = ModoUso.Infinito;
    [SerializeField, Min(1)] private int usosMaximos = 1;
    [SerializeField] private bool requiereJugadorCercano = false;
    [SerializeField, Min(0.1f)] private float radioRequerido = 3f;

    [Header("Opcional")]
    [SerializeField] private Transform puntoSintonia;
    [SerializeField] private GameObject efectoAlSintonizar;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clipSintonia;
    [SerializeField] private Animator animator;
    [SerializeField] private string triggerAnimacion = "Sintonizar";

    [Header("Eventos")]
    public UnityEvent OnSintonizado;
    public UnityEvent OnAgotado;

    private int usosRestantes;
    private bool agotado;

    public Vector2 PuntoSintonía =>
        puntoSintonia != null ? (Vector2)puntoSintonia.position : (Vector2)transform.position;

    public bool EstaAgotado => agotado;

    private void Awake()
    {
        usosRestantes = usosMaximos;
        if (animator == null)
            animator = GetComponent<Animator>();
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public virtual bool PuedeSintonizar(ResonanciaJugador2D fuente, int potencia)
    {
        if (!isActiveAndEnabled || agotado)
            return false;
        if (potencia < potenciaMinima)
            return false;
        if (fuente == null)
            return false;

        if (requiereJugadorCercano)
        {
            float sq = radioRequerido * radioRequerido;
            if (((Vector2)fuente.transform.position - PuntoSintonía).sqrMagnitude > sq)
                return false;
        }

        return true;
    }

    public virtual void AlSintonizar(ResonanciaJugador2D fuente, int potencia)
    {
        if (!PuedeSintonizar(fuente, potencia))
            return;

        ReproducirFeedback();
        OnSintonizado?.Invoke();
        AlSintonizarInterno(fuente, potencia);

        if (modoUso == ModoUso.UnSoloUso)
        {
            agotado = true;
            OnAgotado?.Invoke();
        }
        else if (modoUso == ModoUso.UsosLimitados)
        {
            usosRestantes--;
            if (usosRestantes <= 0)
            {
                agotado = true;
                OnAgotado?.Invoke();
            }
        }
    }

    /// <summary>Override para lógica específica (abrir puerta, romper muro, etc.).</summary>
    protected virtual void AlSintonizarInterno(ResonanciaJugador2D fuente, int potencia) { }

    protected void ReproducirFeedback()
    {
        if (efectoAlSintonizar != null)
        {
            var fx = Instantiate(efectoAlSintonizar, PuntoSintonía, Quaternion.identity);
            Destroy(fx, 3f);
        }

        if (audioSource != null && clipSintonia != null)
            audioSource.PlayOneShot(clipSintonia);

        if (animator != null && !string.IsNullOrEmpty(triggerAnimacion))
        {
            foreach (var p in animator.parameters)
            {
                if (p.name == triggerAnimacion && p.type == AnimatorControllerParameterType.Trigger)
                {
                    animator.SetTrigger(triggerAnimacion);
                    break;
                }
            }
        }
    }

    public void ReiniciarUsos()
    {
        agotado = false;
        usosRestantes = usosMaximos;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.3f, 0.9f, 1f, 0.35f);
        Gizmos.DrawWireSphere(PuntoSintonía, 0.25f);
        if (requiereJugadorCercano)
            Gizmos.DrawWireSphere(PuntoSintonía, radioRequerido);
    }
#endif
}
