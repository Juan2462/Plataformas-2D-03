using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Jugador2D
{
    // =========================================================
    // Salud / reaparición / diálogo
    // =========================================================

    public void RestaurarSaludYResonanciaCompleta()
    {
        if (vida == null) vida = GetComponent<VidaJugador2D>();
        if (vida != null)
            vida.RestaurarVidaCompleta();
        else
            saludActual = saludMaxima;

        ResonanciaJugador2D resonancia = GetComponent<ResonanciaJugador2D>();
        if (resonancia != null)
            resonancia.GanarResonancia(999);
        Debug.Log("Salud y Resonancia restauradas al 100%.");
    }

    public void RestablecerEstadoParaReaparicion()
    {
        InterfazJuego2D.CerrarDialogoDe(this);
        entradaMovimiento = Vector2.zero;
        direccionDash = Vector2.zero;
        ultimoContactoSuelo = float.NegativeInfinity;
        saltoDisponibleHasta = 0f;
        dashTerminaEn = 0f;
        dashDisponibleEn = 0f;
        ataqueTerminaEn = 0f;
        ataqueDisponibleDesde = 0f;
        controlMovimientoDisponibleEn = 0f;
        dashSolicitado = false;
        puedeSaltarCoyote = false;
        puedeDobleSalto = false;
        dialogoActivo = false;
        defensaLocalActiva = false;
        EstaEnDescargaPresion = false;
        if (combateActivo != null)
        {
            combateActivo.CancelarAtaque();
            combateActivo.EstablecerDefensa(false);
            combateActivo.ReiniciarCombo();
        }
        InterfazJuego2D.MostrarIndicacionInteraccion(null);

        escaleras.Clear();
        interactuables.Clear();

        if (rb != null)
        {
            rb.gravityScale = gravedadOriginal;
            rb.linearVelocity = Vector2.zero;
        }

        if (zonaDefensa != null)
            zonaDefensa.enabled = false;
        if (espadaVisual != null)
            espadaVisual.SetActive(false);
    }

    public void EstablecerDialogoActivo(bool activo)
    {
        dialogoActivo = activo;
        entradaMovimiento = Vector2.zero;
        dashSolicitado = false;
        defensaLocalActiva = false;
        EstaEnDescargaPresion = false;
        if (combateActivo != null)
            combateActivo.EstablecerDefensa(false);

        if (activo)
        {
            saltoDisponibleHasta = 0f;
            dashTerminaEn = 0f;
            ataqueTerminaEn = 0f;
        }

        if (rb != null)
        {
            rb.gravityScale = gravedadOriginal;
            rb.linearVelocity = Vector2.zero;
        }
        if (zonaDefensa != null)
            zonaDefensa.enabled = false;
        if (espadaVisual != null)
            espadaVisual.SetActive(false);
    }
}
