using System;
using UnityEngine;

/// <summary>
/// Una conexion dirigida entre dos zonas del mundo. Vive dentro de una
/// DefinicionZona2D y describe por que punto de entrada se llega al destino.
/// Si es bidireccional, la zona destino debe declarar la conexion de vuelta;
/// MapaMundo2D.Validar() lo comprueba.
/// </summary>
[Serializable]
public sealed class ConexionMapa2D
{
    [SerializeField] private string idZonaDestino = string.Empty;
    [SerializeField] private string idEntradaDestino = "entrada-principal";
    [SerializeField] private bool bidireccional = true;
    [SerializeField] private bool esAtajo;

    public string IdZonaDestino => idZonaDestino;

    public string IdEntradaDestino =>
        string.IsNullOrWhiteSpace(idEntradaDestino) ? "entrada-principal" : idEntradaDestino;

    public bool Bidireccional => bidireccional;
    public bool EsAtajo => esAtajo;

    public ConexionMapa2D(
        string idZonaDestino,
        string idEntradaDestino = "entrada-principal",
        bool bidireccional = true,
        bool esAtajo = false)
    {
        this.idZonaDestino = idZonaDestino;
        this.idEntradaDestino = idEntradaDestino;
        this.bidireccional = bidireccional;
        this.esAtajo = esAtajo;
    }

    public bool ConectaCon(string idZona)
    {
        return !string.IsNullOrWhiteSpace(idZona) && idZonaDestino == idZona;
    }

    internal void EstablecerDestino(string idZona)
    {
        idZonaDestino = idZona;
    }
}
