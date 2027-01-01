using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Jugador2D
{
    // =========================================================
    // Hechizos
    // =========================================================

    public void IntentarLanzarHechizo()
    {
        ResonanciaJugador2D resonancia = GetComponent<ResonanciaJugador2D>();
        if (resonancia == null || resonancia.ResonanciaActual < costeResonanciaHechizo)
        {
            Debug.Log("Resonancia insuficiente para lanzar el hechizo.");
            return;
        }

        if (prefabProyectilMagico == null)
            return;

        resonancia.EstablecerResonancia(resonancia.ResonanciaActual - costeResonanciaHechizo);

        Vector3 posicionSpawn = transform.position + new Vector3(mirandoDerecha ? 0.6f : -0.6f, 0.1f, 0f);

        HechizoProyectil2D scriptHechizo = null;
        if (PoolProyectiles2D.Instancia != null)
        {
            scriptHechizo = PoolProyectiles2D.Instancia.Spawn<HechizoProyectil2D>(
                prefabProyectilMagico, posicionSpawn, Quaternion.identity);
        }
        else
        {
            GameObject proyectil = Instantiate(prefabProyectilMagico, posicionSpawn, Quaternion.identity);
            proyectil.TryGetComponent(out scriptHechizo);
        }

        if (scriptHechizo != null)
            scriptHechizo.Inicializar(mirandoDerecha);

        DispararTrigger("CastPulse");
    }

}
