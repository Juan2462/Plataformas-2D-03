using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// DTO serializable del inventario (compatible con JsonUtility / PlayerPrefs).
/// Usado por ProgresoPartida2D e InventarioJugador2D.
/// </summary>
[Serializable]
public class EntradaInventarioPersistente2D
{
    public string id;
    public int cantidad;

    public EntradaInventarioPersistente2D() { }

    public EntradaInventarioPersistente2D(string id, int cantidad)
    {
        this.id = id;
        this.cantidad = cantidad;
    }
}

[Serializable]
public class DatosInventarioPersistente2D
{
    public int monedas;
    public List<EntradaInventarioPersistente2D> llaves = new List<EntradaInventarioPersistente2D>();
    public List<EntradaInventarioPersistente2D> armas = new List<EntradaInventarioPersistente2D>();
    public List<EntradaInventarioPersistente2D> objetos = new List<EntradaInventarioPersistente2D>();

    public static DatosInventarioPersistente2D DesdeInventario(InventarioJugador2D inventario)
    {
        var datos = new DatosInventarioPersistente2D();
        if (inventario == null)
            return datos;

        datos.monedas = inventario.Monedas;
        CopiarLista(inventario.Llaves, datos.llaves);
        CopiarLista(inventario.Armas, datos.armas);
        CopiarLista(inventario.Objetos, datos.objetos);
        return datos;
    }

    public void AplicarA(InventarioJugador2D inventario, bool dispararEventos = true)
    {
        if (inventario == null)
            return;

        inventario.AplicarDatosPersistentes(this, dispararEventos);
    }

    private static void CopiarLista(
        IReadOnlyList<EntradaInventario2D> origen,
        List<EntradaInventarioPersistente2D> destino)
    {
        destino.Clear();
        if (origen == null)
            return;

        for (int i = 0; i < origen.Count; i++)
        {
            EntradaInventario2D e = origen[i];
            if (e == null || string.IsNullOrWhiteSpace(e.Id) || e.Cantidad <= 0)
                continue;
            destino.Add(new EntradaInventarioPersistente2D(e.Id, e.Cantidad));
        }
    }
}
