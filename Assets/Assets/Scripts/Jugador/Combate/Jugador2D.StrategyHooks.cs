using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Ganchos públicos mínimos para que las strategies usen la lógica de combate
/// sin duplicar hitboxes. Añade este partial junto a los demás Jugador2D.*.cs
/// o integra los miembros en Jugador2D.Combate.cs.
/// </summary>
public partial class Jugador2D
{
    /// <summary>Expuesto para Strategy (hechizo).</summary>
    public int CosteResonanciaHechizoPublico => costeResonanciaHechizo;

    /// <summary>Expuesto para Strategy (hechizo).</summary>
    public GameObject PrefabProyectilMagicoPublico => prefabProyectilMagico;

    /// <summary>True si el cooldown de ataque cuerpo a cuerpo lo permite.</summary>
    public bool PuedeAtacarPorTiempo => Time.time >= ataqueDisponibleDesde;

    /// <summary>
    /// Lógica de espada extraída para <see cref="EstrategiaAtaqueEspada2D"/>.
    /// Mantiene el comportamiento de AtacarHacia (animación, hitbox, pogo, resonancia).
    /// </summary>
    public bool EjecutarAtaqueEspadaInterno(DireccionAtaque2D direccion)
    {
        if (EstaDefendiendose || EstaEnDash || EstaEnDescargaPresion || Time.time < ataqueDisponibleDesde)
            return false;

        UltimaDireccionAtaque = direccion;
        float alcance = Mathf.Max(0.1f, alcanceAtaque);
        float altura = Mathf.Max(0.1f, alturaAtaque);
        float duracion = Mathf.Max(0.01f, duracionAtaque);
        ataqueTerminaEn = Time.time + duracion;
        ataqueDisponibleDesde = Time.time + Mathf.Max(duracion, tiempoRecuperacionAtaque);

        if (animator != null)
        {
            if (direccion == DireccionAtaque2D.Arriba && TieneParametro("AttackUp", AnimatorControllerParameterType.Trigger))
                animator.SetTrigger("AttackUp");
            else if (direccion == DireccionAtaque2D.Abajo && TieneParametro("AttackDown", AnimatorControllerParameterType.Trigger))
                animator.SetTrigger("AttackDown");
            else if (TieneParametro("Attack", AnimatorControllerParameterType.Trigger))
                animator.SetTrigger("Attack");
            else if (TieneParametro("attack", AnimatorControllerParameterType.Trigger))
                animator.SetTrigger("attack");
        }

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

        Collider2D[] impactos = Physics2D.OverlapBoxAll(centro, tamano, 0f);
        var objetivosGolpeados = new HashSet<Component>();
        bool aplicoDano = false;
        bool ejecutoRebotePogo = false;

        for (int i = 0; i < impactos.Length; i++)
        {
            Collider2D impacto = impactos[i];
            if (impacto == null)
                continue;

            if (direccion == DireccionAtaque2D.Abajo)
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
            for (int c = 0; c < componentes.Length; c++)
            {
                MonoBehaviour componente = componentes[c];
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
                    FeedbackJuego2D.AlInfligirGolpe(componente);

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

        return true;
    }
}
