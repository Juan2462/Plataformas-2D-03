using UnityEngine;

/// <summary>
/// Comprobaciones opcionales al arrancar el jugador.
/// Unity no puede impedir por sí solo que una escena tenga a la vez <see cref="Jugador2D"/>
/// (combate antiguo, sin hitstop ni parry) y <see cref="CombateJugador2D"/> (combate con combos):
/// si los dos están activos, cada golpe sale duplicado y la defensa se activa dos veces.
/// Este componente lo detecta al arrancar, deja el sistema nuevo como único activo y lo avisa una vez.
/// Los avisos quedan en el <b>Inspector</b> de este componente para poder revisarlos después.
/// </summary>
[DefaultExecutionOrder(-500)]
[DisallowMultipleComponent]
public sealed class VerificadorJugador2D : MonoBehaviour
{
    [Tooltip("Desactiva el combate antiguo de Jugador2D si también hay CombateJugador2D.")]
    public bool resolverCombateDuplicado = true;

    [Header("Informe (solo lectura)")]
    [SerializeField] private string estado = "Sin comprobar";

    private void Awake()
    {
        Comprobar();
    }

   
    /// <summary>Ejecuta la comprobación sin necesidad de entrar en Play Mode.</summary>
    public void Comprobar()
    {
        if (GetComponent<Jugador2D>() == null)
        {
            estado = "No hay Jugador2D en este objeto.";
            return;
        }

        if (!TryGetComponent(out CombateJugador2D combate))
        {
            estado = "Correcto: solo Jugador2D gestiona el combate.";
            return;
        }

        bool conflicto = combate.controlAtaqueDesdeJugador || combate.controlDefensaDesdeJugador;
        if (!conflicto)
        {
            estado = "Correcto: CombateJugador2D gestiona ataque y defensa.";
            return;
        }

        if (resolverCombateDuplicado)
        {
            combate.controlAtaqueDesdeJugador = false;
            combate.controlDefensaDesdeJugador = false;
            estado = "Corregido: el ataque/defensa de Jugador2D se desactivó.";
            Debug.Log("[VerificadorJugador2D] Se desactivó el ataque/defensa de Jugador2D porque el " +
                      "objeto también tiene CombateJugador2D. Deja el combate solo en un script.", this);
        }
        else
        {
            estado = "AVISO: los dos sistemas atacan a la vez (cada golpe se aplica dos veces).";
            Debug.LogWarning("[VerificadorJugador2D] Jugador2D y CombateJugador2D están atacando a la vez: " +
                             "cada golpe se aplicará dos veces.", this);
        }
    }
}
