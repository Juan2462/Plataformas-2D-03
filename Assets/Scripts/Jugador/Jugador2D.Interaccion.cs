using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Jugador2D
{
    // =========================================================
    // Interacción / triggers
    // =========================================================

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Ladder"))
            escaleras.Add(otro);

        ObjetoRecolectable2D objeto = otro.GetComponentInParent<ObjetoRecolectable2D>();
        if (objeto != null && inventario != null)
            objeto.IntentarRecoger(inventario);

        Interactuable2D interactuable = otro.GetComponentInParent<Interactuable2D>();
        if (interactuable != null)
            interactuables.Add(interactuable);

        // En modo avanzado, CombateJugador2D maneja parry/bloqueo por trigger.
        if (!UsaCombateAvanzado && EstaDefendiendose && otro.CompareTag("EnemyAttack"))
            Destroy(otro.gameObject);
    }

    private void OnTriggerExit2D(Collider2D otro)
    {
        if (otro.CompareTag("Ladder"))
            escaleras.Remove(otro);

        Interactuable2D interactuable = otro.GetComponentInParent<Interactuable2D>();
        if (interactuable != null)
            interactuables.Remove(interactuable);
    }

    private void InteractuarConElMasCercano()
    {
        if (inventario == null)
            return;
        ObtenerInteractuableCercano()?.Interactuar(inventario);
    }

    private void ActualizarIndicacionInteraccion()
    {
        Interactuable2D cercano = ObtenerInteractuableCercano();
        InterfazJuego2D.MostrarIndicacionInteraccion(
            cercano != null ? cercano.TextoIndicacion : null);
    }

    private Interactuable2D ObtenerInteractuableCercano()
    {
        Interactuable2D masCercano = null;
        float distanciaMasCercana = float.PositiveInfinity;

        foreach (Interactuable2D interactuable in interactuables)
        {
            if (interactuable == null || !interactuable.EstaInteractuableDisponible)
                continue;

            float distancia = (interactuable.transform.position - transform.position).sqrMagnitude;
            if (distancia < distanciaMasCercana)
            {
                distanciaMasCercana = distancia;
                masCercano = interactuable;
            }
        }
        return masCercano;
    }
}
