using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Jugador2D
{
    // =========================================================
    // Salto unificado (buffer + coyote + pared + doble)
    // =========================================================

    private void IntentarSaltar()
    {
        if (Time.time > saltoDisponibleHasta)
            return;
        if (EstaEnDash || EstaEnDescargaPresion)
            return;

        bool enSuelo = EstaEnElSuelo() && rb.linearVelocity.y <= 0f;
        bool coyote = puedeSaltarCoyote && (Time.time - ultimoContactoSuelo <= coyoteTime);
        bool enPared = estaDeslizandoseEnPared && EscaladaDesbloqueada;

        if (enSuelo || coyote)
        {
            EjecutarSalto(fuerzaSalto);
            puedeDobleSalto = true;
            puedeSaltarCoyote = false;
            saltoDisponibleHasta = 0f;
        }
        else if (enPared)
        {
            EjecutarSaltoDePared();
            saltoDisponibleHasta = 0f;
            puedeDobleSalto = true;
        }
        else if (DobleSaltoDesbloqueado && puedeDobleSalto)
        {
            EjecutarSalto(fuerzaDobleSalto);
            DispararTrigger("DoubleJump");
            puedeDobleSalto = false;
            saltoDisponibleHasta = 0f;
        }
    }

    private void EjecutarSalto(float fuerza)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerza);
    }

    private void EjecutarSaltoDePared()
    {
        float dir = mirandoDerecha ? -1f : 1f;
        rb.linearVelocity = new Vector2(dir * fuerzaSaltoParedX, fuerzaSaltoParedY);

        mirandoDerecha = dir > 0f;
        if (sprite != null)
            sprite.flipX = !mirandoDerecha;

        controlMovimientoDisponibleEn = Time.time + tiempoControlTrasWallJump;
        puedeSaltarCoyote = false;
    }

    // NO uses OnJump para saltar. Si está cableado en el Inspector, solo alimenta el buffer:
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
            saltoDisponibleHasta = Time.time + bufferSalto;
    }

    // =========================================================
    // Pared
    // =========================================================

    private void ComprobarParedes()
    {
        if (!EscaladaDesbloqueada)
        {
            estaEnPared = false;
            estaDeslizandoseEnPared = false;
            return;
        }

        Vector2 origen = comprobadorPared != null
            ? (Vector2)comprobadorPared.position
            : (Vector2)transform.position;

        Vector2 dirFrente = mirandoDerecha ? Vector2.right : Vector2.left;
        estaEnPared = Physics2D.Raycast(origen, dirFrente, distanciaPared, capaParedes)
                   || Physics2D.Raycast(origen, -dirFrente, distanciaPared, capaParedes);

        estaDeslizandoseEnPared = estaEnPared && !EstaEnElSuelo() && rb.linearVelocity.y < 0.15f;

        if (estaDeslizandoseEnPared)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -velocidadDeslizamientoPared);
    }

    // =========================================================
    // Dash
    // =========================================================

    private void IniciarDash()
    {
        if (!DashDesbloqueado || EstaEnDash)
            return;

        if (Mathf.Abs(entradaMovimiento.x) > 0.1f)
            direccionDash = new Vector2(Mathf.Sign(entradaMovimiento.x), 0f);
        else
            direccionDash = mirandoDerecha ? Vector2.right : Vector2.left;

        direccionDash.Normalize();
        dashTerminaEn = Time.time + duracionDash;
        dashDisponibleEn = dashTerminaEn + enfriamientoDash;
        saltoDisponibleHasta = 0f;
        rb.linearVelocity = direccionDash * velocidadDash;
    }
}
