using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Jugador2D
{
    // =========================================================
    // Update / FixedUpdate
    // =========================================================

    private void Update()
    {
        if (rb == null || movimiento == null)
            return;

        if (dialogoActivo)
        {
            entradaMovimiento = Vector2.zero;
            defensaLocalActiva = false;
            combateActivo?.EstablecerDefensa(false);
            dashSolicitado = false;
            if (EstaEnDescargaPresion)
                CancelarDescargaPresion();
            InterfazJuego2D.MostrarIndicacionInteraccion(null);
            return;
        }

        // Focus / concentracion: no mover, defender ni iniciar descarga mientras canaliza
        ResonanciaJugador2D compResonancia = GetComponent<ResonanciaJugador2D>();
        if (compResonancia != null && compResonancia.EstaConcentrandose)
        {
            entradaMovimiento = Vector2.zero;
            defensaLocalActiva = false;
            combateActivo?.EstablecerDefensa(false);
            dashSolicitado = false;
            if (EstaEnDescargaPresion)
                CancelarDescargaPresion();
            ActualizarAnimacion();
            return;
        }

        entradaMovimiento = movimiento.ReadValue<Vector2>();
        bool quiereDefender = defensa != null && defensa.IsPressed();
        if (UsaCombateAvanzado)
        {
            defensaLocalActiva = false;
            combateActivo.EstablecerDefensa(quiereDefender);
        }
        else
        {
            defensaLocalActiva = quiereDefender;
        }
        ActualizarIndicacionInteraccion();
        ComprobarParedes();

        if (Mathf.Abs(entradaMovimiento.x) > 0.01f)
        {
            mirandoDerecha = entradaMovimiento.x > 0f;
            if (sprite != null)
                sprite.flipX = !mirandoDerecha;
            ActualizarLadoDeLaEspada();
        }

        // Suelo â†’ coyote + recarga doble salto
        if (EstaEnElSuelo() && rb.linearVelocity.y <= 0f)
        {
            ultimoContactoSuelo = Time.time;
            puedeSaltarCoyote = true;
            puedeDobleSalto = true;
        }

        // Ãšnico punto de entrada del salto: buffer
        if (salto.WasPressedThisFrame())
            saltoDisponibleHasta = Time.time + bufferSalto;

        // Altura variable
        if (salto.WasReleasedThisFrame() && rb.linearVelocity.y > 0f && !EstaEnDash && !EstaEnDescargaPresion)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * corteSalto);

        // Descarga de presiÃ³n: en el aire + abajo + Dash
        // (alternativa: abajo + ataque mientras mantienes defensa)
        bool quiereAbajo = entradaMovimiento.y < -umbralInputAbajoDescarga;
        bool pedirDescarga =
            DescargaPresionDesbloqueada &&
            !EstaEnElSuelo() &&
            !EstaEnDash &&
            !EstaEnDescargaPresion &&
            (
                (dash.WasPressedThisFrame() && quiereAbajo) ||
                (ataque.WasPressedThisFrame() && defensa != null && defensa.IsPressed() && quiereAbajo)
            );

        if (pedirDescarga)
        {
            IniciarDescargaPresion();
        }
        else if (DashDesbloqueado && dash.WasPressedThisFrame() && !EstaEnDescargaPresion)
        {
            dashSolicitado = true;
        }

        // Ataque normal (no el mismo frame de descarga con ataque+defensa)
        if (ataque.WasPressedThisFrame() && !pedirDescarga)
            Atacar();

        if (interaccion.WasPressedThisFrame())
            InteractuarConElMasCercano();

        if (zonaDefensa != null)
            zonaDefensa.enabled = EstaDefendiendose;

        if (espadaVisual != null)
            espadaVisual.SetActive(Time.time < ataqueTerminaEn);

        ActualizarAnimacion();
    }

    private void FixedUpdate()
    {
        if (rb == null)
            return;

        if (dialogoActivo)
        {
            rb.gravityScale = gravedadOriginal;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Escaleras
        if (escaleras.Count > 0 && Mathf.Abs(entradaMovimiento.y) > 0.01f)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(0f, entradaMovimiento.y * velocidad);
            return;
        }

        // Descarga de presiÃ³n
        if (EstaEnDescargaPresion)
        {
            if (EstaEnElSuelo())
            {
                FinalizarDescargaPresion();
                return;
            }

            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.down * velocidadDescargaPresion;
            return;
        }

        // Dash
        if (Time.time < dashTerminaEn)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = direccionDash * velocidadDash;
            return;
        }

        // Gravedad y caÃ­da
        if (!estaDeslizandoseEnPared)
        {
            rb.gravityScale = rb.linearVelocity.y < 0f
                ? gravedadOriginal * multiplicadorCaida
                : gravedadOriginal;
        }

        // Movimiento horizontal (respeta bloqueo post wall-jump)
        if (Time.time >= controlMovimientoDisponibleEn && !estaDeslizandoseEnPared)
        {
            float velocidadObjetivo = entradaMovimiento.x * velocidad;
            float velocidadX = Mathf.MoveTowards(
                rb.linearVelocity.x,
                velocidadObjetivo,
                aceleracion * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(velocidadX, rb.linearVelocity.y);
        }

        if (dashSolicitado)
        {
            dashSolicitado = false;
            if (Time.time >= dashDisponibleEn)
                IniciarDash();
        }

        // Ãšnico sistema de salto
        IntentarSaltar();
    }
}

