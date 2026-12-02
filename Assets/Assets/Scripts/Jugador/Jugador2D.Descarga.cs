using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Jugador2D
{
    // =========================================================
    // Descarga de presión
    // =========================================================

    public bool IniciarDescargaPresion()
    {
        if (!DescargaPresionDesbloqueada || EstaEnElSuelo() || EstaEnDash ||
            EstaEnDescargaPresion || dialogoActivo)
            return false;

        EstaEnDescargaPresion = true;
        saltoDisponibleHasta = 0f;
        puedeSaltarCoyote = false;
        dashTerminaEn = 0f;

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.down * velocidadDescargaPresion;
        }

        if (TieneParametro("IsGroundPounding", AnimatorControllerParameterType.Bool))
            animator.SetBool("IsGroundPounding", true);

        return true;
    }

    public void FinalizarDescargaPresion()
    {
        if (!EstaEnDescargaPresion)
            return;

        EstaEnDescargaPresion = false;

        if (rb != null)
        {
            rb.gravityScale = gravedadOriginal;
            rb.linearVelocity = Vector2.zero;
        }

        if (TieneParametro("IsGroundPounding", AnimatorControllerParameterType.Bool))
            animator.SetBool("IsGroundPounding", false);

        if (TieneParametro("GroundPoundLand", AnimatorControllerParameterType.Trigger))
            animator.SetTrigger("GroundPoundLand");

        ImpactarDescargaPresion();
    }

    /// <summary>
    /// Corta la descarga sin onda de impacto (diálogo, concentración, teleport por peligro).
    /// </summary>
    public void CancelarDescargaPresion()
    {
        if (!EstaEnDescargaPresion)
            return;

        EstaEnDescargaPresion = false;

        if (rb != null)
            rb.gravityScale = gravedadOriginal;

        if (animator != null && TieneParametro("IsGroundPounding", AnimatorControllerParameterType.Bool))
            animator.SetBool("IsGroundPounding", false);
    }

    private void ImpactarDescargaPresion()
    {
        Vector2 centro = transform.position;
        Collider2D[] impactos = capasImpactoDescarga.value != 0
            ? Physics2D.OverlapCircleAll(centro, radioImpactoDescarga, capasImpactoDescarga)
            : Physics2D.OverlapCircleAll(centro, radioImpactoDescarga);

        HashSet<Component> afectados = new HashSet<Component>();

        foreach (Collider2D col in impactos)
        {
            if (col == null)
                continue;

            if (col.transform == transform || col.transform.IsChildOf(transform))
                continue;

            SelloSalFragil2D sello = col.GetComponentInParent<SelloSalFragil2D>();
            if (sello != null && afectados.Add(sello))
            {
                sello.AlRecibirDescargaPresion(this);
                continue;
            }

            MonoBehaviour[] componentes = col.GetComponentsInParent<MonoBehaviour>();
            foreach (MonoBehaviour comp in componentes)
            {
                if (comp is IDamageable2D objetivo && afectados.Add(comp))
                {
                    objetivo.RecibirDanio(danioDescarga, centro, fuerzaRetrocesoDescarga);
                    break;
                }
            }
        }
    }

    private void PosicionarEspadaVisual(DireccionAtaque2D direccion)
    {
        if (espadaVisual == null)
            return;

        float alcance = Mathf.Max(0.1f, alcanceAtaque);
        float dirX = mirandoDerecha ? 1f : -1f;

        switch (direccion)
        {
            case DireccionAtaque2D.Arriba:
                espadaVisual.transform.localPosition = new Vector3(0f, alcance * 0.65f, 0f);
                espadaVisual.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                break;
            case DireccionAtaque2D.Abajo:
                espadaVisual.transform.localPosition = new Vector3(0f, -alcance * 0.65f, 0f);
                espadaVisual.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
                break;
            default:
                espadaVisual.transform.localPosition = new Vector3(alcance * 0.65f * dirX, 0.05f, 0f);
                espadaVisual.transform.localRotation = Quaternion.Euler(0f, 0f, mirandoDerecha ? 0f : 180f);
                break;
        }
    }

    private void ActualizarLadoDeLaEspada()
    {
        if (espadaVisual == null || Time.time >= ataqueTerminaEn)
            return;
        PosicionarEspadaVisual(UltimaDireccionAtaque);
    }
}
