using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Jugador2D
{
    // =========================================================
    // Combate
    // =========================================================

    public DireccionAtaque2D DeterminarDireccionAtaque()
    {
        if (entradaMovimiento.y > 0.5f)
            return DireccionAtaque2D.Arriba;
        if (!EstaEnElSuelo() && entradaMovimiento.y < -0.5f)
            return DireccionAtaque2D.Abajo;
        return DireccionAtaque2D.Horizontal;
    }

    private void Atacar()
    {
        AtacarHacia(DeterminarDireccionAtaque());
    }

    public void AtacarHacia(DireccionAtaque2D direccion)
    {
        if (UsaCombateAvanzado)
        {
            if (EstaEnDescargaPresion) return;
            combateActivo.SolicitarAtaqueHacia(direccion);
            UltimaDireccionAtaque = combateActivo.UltimaDireccionAtaque;
            return;
        }

        if (EstaDefendiendose || EstaEnDash || EstaEnDescargaPresion || Time.time < ataqueDisponibleDesde)
            return;

        UltimaDireccionAtaque = direccion;
        float alcance = Mathf.Max(0.1f, alcanceAtaque);
        float altura = Mathf.Max(0.1f, alturaAtaque);
        float duracion = Mathf.Max(0.01f, duracionAtaque);
        ataqueTerminaEn = Time.time + duracion;
        ataqueDisponibleDesde = Time.time + Mathf.Max(duracion, tiempoRecuperacionAtaque);

        if (direccion == DireccionAtaque2D.Arriba && TieneParametro("AttackUp", AnimatorControllerParameterType.Trigger))
            animator.SetTrigger("AttackUp");
        else if (direccion == DireccionAtaque2D.Abajo && TieneParametro("AttackDown", AnimatorControllerParameterType.Trigger))
            animator.SetTrigger("AttackDown");
        else if (TieneParametro("Attack", AnimatorControllerParameterType.Trigger))
            animator.SetTrigger("Attack");
        else if (TieneParametro("attack", AnimatorControllerParameterType.Trigger))
            animator.SetTrigger("attack");

        PosicionarEspadaVisual(direccion);

        Vector2 centro;
        Vector2 tamano;
        switch (direccion)
        {
            case DireccionAtaque2D.Arriba:
                centro = (Vector2)transform.position + Vector2.up * (alcance * 0.5f);
                tamano = new Vector2(altura, alcance);
                break;
            case DireccionAtaque2D.Abajo:
                centro = (Vector2)transform.position + Vector2.down * (alcance * 0.5f);
                tamano = new Vector2(altura, alcance);
                break;
            default:
                centro = (Vector2)transform.position +
                         Vector2.right * (mirandoDerecha ? alcance * 0.5f : -alcance * 0.5f);
                tamano = new Vector2(alcance, altura);
                break;
        }

        LayerMask mascaraAtaque = capaEnemigos;
        if (capaObstaculosRebotables.value != 0)
            mascaraAtaque |= capaObstaculosRebotables;

        Collider2D[] impactos = Physics2D.OverlapBoxAll(centro, tamano, 0f, mascaraAtaque);
        HashSet<Component> objetivosGolpeados = new HashSet<Component>();
        bool aplicoDano = false;
        bool ejecutoRebotePogo = false;

        foreach (Collider2D impacto in impactos)
        {
            if (impacto == null)
                continue;

            if (direccion == DireccionAtaque2D.Abajo && !ejecutoRebotePogo)
            {
                IRebotablePogo2D rebotable = impacto.GetComponentInParent<IRebotablePogo2D>();
                if (rebotable != null && (!(rebotable is MonoBehaviour mb) || mb.isActiveAndEnabled))
                {
                    Vector2 puntoContacto = impacto.ClosestPoint(transform.position);
                    if (rebotable.AlRecibirPogo(this, puntoContacto))
                        ejecutoRebotePogo = true;
                }
            }

            MonoBehaviour[] componentes = impacto.GetComponentsInParent<MonoBehaviour>();
            foreach (MonoBehaviour componente in componentes)
            {
                if (!componente.isActiveAndEnabled ||
                    !(componente is IDamageable2D objetivo) ||
                    !objetivosGolpeados.Add(componente))
                    continue;

                Vector2 posicionAtaque = transform.position;
                if (direccion == DireccionAtaque2D.Abajo)
                    posicionAtaque = (Vector2)transform.position + Vector2.up * 0.5f;
                else if (direccion == DireccionAtaque2D.Arriba)
                    posicionAtaque = (Vector2)transform.position + Vector2.down * 0.5f;

                if (objetivo.RecibirDanio(1, posicionAtaque, fuerzaRetroceso))
                {
                    aplicoDano = true;
                    if (direccion == DireccionAtaque2D.Abajo)
                        ejecutoRebotePogo = true;

                    ResonanciaJugador2D res = GetComponent<ResonanciaJugador2D>();
                    if (res != null)
                        res.GanarResonancia(res.GananciaPorImpacto);
                }
                break;
            }
        }

        if (direccion == DireccionAtaque2D.Abajo && ejecutoRebotePogo)
            EjecutarRebotePogo();
        else if (direccion == DireccionAtaque2D.Horizontal && aplicoDano && rb != null)
        {
            Vector2 direccionRetroceso = mirandoDerecha ? Vector2.left : Vector2.right;
            rb.AddForce(direccionRetroceso * Mathf.Max(0f, impulsoRetrocesoJugador), ForceMode2D.Impulse);
        }
    }

    public void EjecutarRebotePogo(float fuerzaPersonalizada = -1f)
    {
        if (rb == null)
            return;

        float fuerza = fuerzaPersonalizada > 0f ? fuerzaPersonalizada : fuerzaRebotePogo;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerza);

        if (recargarDashConPogo)
            dashDisponibleEn = Time.time;

        saltoDisponibleHasta = 0f;
        puedeSaltarCoyote = false;
    }
}
