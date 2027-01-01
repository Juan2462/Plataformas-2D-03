using UnityEngine;

/// <summary>
/// Strategy: define qué ocurre al usar un objeto del inventario.
/// </summary>
public interface IUsoObjeto2D
{
    /// <summary>Id de estrategia (debug / registro).</summary>
    string IdEstrategia { get; }

    /// <summary>
    /// ¿Se puede usar ahora? (vida llena, sin componente, etc.)
    /// No debe consumir el ítem.
    /// </summary>
    bool PuedeUsar(Jugador2D jugador, DefinicionObjeto2D definicion);

    /// <summary>
    /// Aplica el efecto. Devuelve true si tuvo éxito (entonces el inventario puede consumir).
    /// </summary>
    bool IntentarUsar(Jugador2D jugador, DefinicionObjeto2D definicion);
}
