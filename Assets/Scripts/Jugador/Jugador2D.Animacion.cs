using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Jugador2D
{
    // =========================================================
    // Utilidades
    // =========================================================

    public bool EstaEnElSuelo()
    {
        if (comprobadorSuelo == null)
            return false;
        return Physics2D.OverlapCircle(comprobadorSuelo.position, radioSuelo, capaSuelo) != null;
    }

    /// <summary>
    /// Limpia la caché de nombres de parámetros del Animator.
    /// Llamar si cambias <see cref="Animator.runtimeAnimatorController"/> en runtime.
    /// </summary>
    public void InvalidarCacheParametrosAnimator()
    {
        parametrosAnimator = null;
    }

    private bool TieneParametro(string nombre, AnimatorControllerParameterType tipo)
    {
        if (animator == null)
            return false;

        // Si el controlador cambió, reconstruir caché
        if (parametrosAnimator == null)
        {
            parametrosAnimator = new HashSet<string>();
            foreach (AnimatorControllerParameter p in animator.parameters)
                parametrosAnimator.Add(p.name + "|" + (int)p.type);
        }

        return parametrosAnimator.Contains(nombre + "|" + (int)tipo);
    }

    private void SetFloatSiCambio(string nombre, float valor, ref float cache)
    {
        if (!TieneParametro(nombre, AnimatorControllerParameterType.Float))
            return;

        if (Mathf.Abs(cache - valor) < 0.001f)
            return;

        cache = valor;
        animator.SetFloat(nombre, valor);
    }

    private void SetBoolSiCambio(string nombre, bool valor, ref bool cache)
    {
        if (!TieneParametro(nombre, AnimatorControllerParameterType.Bool))
            return;

        if (cache == valor)
            return;

        cache = valor;
        animator.SetBool(nombre, valor);
    }

    private void DispararTrigger(string nombre)
    {
        if (TieneParametro(nombre, AnimatorControllerParameterType.Trigger))
            animator.SetTrigger(nombre);
    }

    public void NotificarDanioRecibido()
    {
        DispararTrigger("Hurt");
    }

    public void EstablecerMuerto(bool muerto)
    {
        ultimoDead = muerto;
        if (TieneParametro("IsDead", AnimatorControllerParameterType.Bool))
            animator.SetBool("IsDead", muerto);
    }

    private void ActualizarAnimacion()
    {
        if (animator == null || rb == null)
            return;

        bool enSuelo = EstaEnElSuelo();
        float velXAbs = Mathf.Abs(rb.linearVelocity.x);
        float velY = rb.linearVelocity.y;

        // Parámetros del Player AC (Blend Tree Jump/Fall)
        float xVelParam = velXAbs > 0.15f ? 1f : 0f;
        float yVelParam = velY;

        bool inAir = !enSuelo;
        bool move = enSuelo && velXAbs > 0.15f;
        bool idle = enSuelo && velXAbs <= 0.15f;
        bool wallSlide = estaDeslizandoseEnPared;
        bool wallGrab = estaEnPared && !estaDeslizandoseEnPared && !enSuelo;
        bool land = enSuelo && !estabaEnSueloElFrameAnterior;
        bool focusing = resonanciaCache != null && resonanciaCache.EstaConcentrandose;
        bool climbing = escaleras.Count > 0 && Mathf.Abs(entradaMovimiento.y) > 0.01f;
        estabaEnSueloElFrameAnterior = enSuelo;

        SetFloatSiCambio("xVelocity", xVelParam, ref ultimoXVelocity);
        SetFloatSiCambio("yVelocity", yVelParam, ref ultimoYVelocity);

        SetBoolSiCambio("inAir", inAir, ref ultimoInAir);
        SetBoolSiCambio("move", move, ref ultimoMove);
        SetBoolSiCambio("idle", idle, ref ultimoIdle);
        SetBoolSiCambio("wallSlide", wallSlide, ref ultimoWallSlide);
        SetBoolSiCambio("wallGrab", wallGrab, ref ultimoWallGrab);
        SetBoolSiCambio("land", land, ref ultimoLand);
        SetBoolSiCambio("IsGroundPounding", EstaEnDescargaPresion, ref ultimoGroundPounding);
        SetBoolSiCambio("IsDefending", EstaDefendiendose, ref ultimoDefending);
        SetBoolSiCambio("IsFocusing", focusing, ref ultimoFocusing);
        SetBoolSiCambio("isClimbing", climbing, ref ultimoClimbing);
        SetBoolSiCambio("IsDead", false, ref ultimoDead);

        // Compatibilidad con controladores antiguos
        if (TieneParametro("Speed", AnimatorControllerParameterType.Float))
            animator.SetFloat("Speed", velXAbs);

        if (TieneParametro("IsGrounded", AnimatorControllerParameterType.Bool))
            animator.SetBool("IsGrounded", enSuelo);

        if (TieneParametro("VerticalVelocity", AnimatorControllerParameterType.Float))
            animator.SetFloat("VerticalVelocity", velY);

        if (TieneParametro("IsDashing", AnimatorControllerParameterType.Bool))
            animator.SetBool("IsDashing", EstaEnDash);

        if (TieneParametro("IsWallSliding", AnimatorControllerParameterType.Bool))
            animator.SetBool("IsWallSliding", wallSlide);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (comprobadorSuelo != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(comprobadorSuelo.position, radioSuelo);
        }

        Vector3 origenPared = comprobadorPared != null ? comprobadorPared.position : transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(origenPared, origenPared + Vector3.right * distanciaPared);
        Gizmos.DrawLine(origenPared, origenPared + Vector3.left * distanciaPared);

        float alcance = Mathf.Max(0.1f, alcanceAtaque);
        float altura = Mathf.Max(0.1f, alturaAtaque);

        Gizmos.color = Color.red;
        Vector3 centroH = transform.position + Vector3.right * (mirandoDerecha ? alcance * 0.5f : -alcance * 0.5f);
        Gizmos.DrawWireCube(centroH, new Vector3(alcance, altura, 0f));

        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.4f);
        Gizmos.DrawWireCube(transform.position + Vector3.up * (alcance * 0.5f), new Vector3(altura, alcance, 0f));

        Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.4f);
        Gizmos.DrawWireCube(transform.position + Vector3.down * (alcance * 0.5f), new Vector3(altura, alcance, 0f));

        // Radio de impacto de la descarga de presión
        Gizmos.color = new Color(1f, 0.4f, 0.1f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, radioImpactoDescarga);
    }
#endif
}
