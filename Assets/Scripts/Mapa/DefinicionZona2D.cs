using System.Collections.Generic;
using UnityEngine;

public enum TipoZona2D
{
    Inicio,
    Refugio,
    Distrito,
    Opcional,
    Final
}

public enum JefeZona2D
{
    Ninguno,
    GuardianObligatorio,
    JefeOpcional,
    JefeFinal
}

/// <summary>
/// Ficha de una zona del mundo. Es la unica fuente de verdad sobre una zona
/// fuera de su escena: identificador, escena, posicion en el mapa, requisito de
/// habilidad, jefe y conexiones.
///
/// El idZona debe coincidir exactamente con el idZona de la ZonaMetroidvania2D
/// colocada dentro de la escena; de esa coincidencia depende que el progreso
/// guardado y el mapa senalen la misma zona.
/// </summary>
[CreateAssetMenu(
    fileName = "Zona_CanalCampanas",
    menuName = "Metroidvania/Zona del mundo",
    order = 10)]
public sealed class DefinicionZona2D : ScriptableObject
{
    [Header("Identidad")]
    [SerializeField] private string idZona = "canal-campanas";
    [SerializeField] private string nombreZona = "Canal de las Campanas";
    [SerializeField] private TipoZona2D tipoZona = TipoZona2D.Distrito;
    [SerializeField, TextArea(1, 3)] private string descripcionMapa = string.Empty;

    [Header("Escena")]
    [Tooltip("Ruta de la escena dentro de Assets. Vacia mientras la zona no este construida.")]
    [SerializeField] private string rutaEscena = string.Empty;
    [SerializeField] private string idEntradaPorDefecto = "entrada-principal";

    [Header("Mapa")]
    [Tooltip("Rectangulo que ocupa la zona en coordenadas del mapa. Solo afecta al dibujado.")]
    [SerializeField] private Rect rectMapa = new Rect(0f, 0f, 2f, 1.5f);
    [SerializeField] private Color colorMapa = new Color(0.36f, 0.78f, 0.82f, 1f);

    [Header("Acceso")]
    [SerializeField] private bool requiereHabilidad;
    [SerializeField] private HabilidadExploracion2D habilidadRequerida = HabilidadExploracion2D.Dash;

    [Header("Jefe")]
    [SerializeField] private JefeZona2D jefe = JefeZona2D.Ninguno;
    [SerializeField] private string idJefe = string.Empty;

    [Header("Conexiones")]
    [SerializeField] private List<ConexionMapa2D> conexiones = new List<ConexionMapa2D>();

    public string IdZona => idZona;
    public string NombreZona => string.IsNullOrWhiteSpace(nombreZona) ? idZona : nombreZona;
    public TipoZona2D TipoZona => tipoZona;
    public string DescripcionMapa => descripcionMapa;
    public string RutaEscena => rutaEscena;
    public string IdEntradaPorDefecto =>
        string.IsNullOrWhiteSpace(idEntradaPorDefecto) ? "entrada-principal" : idEntradaPorDefecto;
    public Rect RectMapa => rectMapa;
    public Color ColorMapa => colorMapa;
    public bool RequiereHabilidad => requiereHabilidad;
    public HabilidadExploracion2D HabilidadRequerida => habilidadRequerida;
    public JefeZona2D Jefe => jefe;
    public string IdJefe => idJefe;
    public IReadOnlyList<ConexionMapa2D> Conexiones => conexiones;
    public bool TieneEscena => !string.IsNullOrWhiteSpace(rutaEscena);
    public bool TieneJefe => jefe != JefeZona2D.Ninguno;

    public bool TieneConexionA(string otroIdZona)
    {
        if (string.IsNullOrWhiteSpace(otroIdZona))
            return false;

        foreach (ConexionMapa2D conexion in conexiones)
        {
            if (conexion != null && conexion.ConectaCon(otroIdZona))
                return true;
        }

        return false;
    }

    public ConexionMapa2D ObtenerConexionA(string otroIdZona)
    {
        foreach (ConexionMapa2D conexion in conexiones)
        {
            if (conexion != null && conexion.ConectaCon(otroIdZona))
                return conexion;
        }

        return null;
    }

    public void Configurar(
        string nuevoIdZona,
        string nuevoNombreZona,
        TipoZona2D nuevoTipoZona,
        string nuevaRutaEscena,
        Rect nuevoRectMapa,
        Color nuevoColorMapa,
        string nuevaDescripcion = "",
        JefeZona2D nuevoJefe = JefeZona2D.Ninguno,
        string nuevoIdJefe = "",
        bool nuevoRequiereHabilidad = false,
        HabilidadExploracion2D nuevaHabilidadRequerida = HabilidadExploracion2D.Dash)
    {
        idZona = nuevoIdZona;
        nombreZona = nuevoNombreZona;
        tipoZona = nuevoTipoZona;
        rutaEscena = nuevaRutaEscena;
        rectMapa = nuevoRectMapa;
        colorMapa = nuevoColorMapa;
        descripcionMapa = nuevaDescripcion;
        jefe = nuevoJefe;
        idJefe = nuevoIdJefe;
        requiereHabilidad = nuevoRequiereHabilidad;
        habilidadRequerida = nuevaHabilidadRequerida;
    }

    public void AgregarConexion(string idZonaDestino, string idEntradaDestino = "entrada-principal",
        bool bidireccional = true, bool esAtajo = false)
    {
        if (string.IsNullOrWhiteSpace(idZonaDestino) || TieneConexionA(idZonaDestino))
            return;

        conexiones.Add(new ConexionMapa2D(idZonaDestino, idEntradaDestino, bidireccional, esAtajo));
    }

    public void EstablecerConexiones(IEnumerable<ConexionMapa2D> nuevas)
    {
        conexiones.Clear();
        if (nuevas == null)
            return;

        foreach (ConexionMapa2D conexion in nuevas)
        {
            if (conexion != null && !string.IsNullOrWhiteSpace(conexion.IdZonaDestino))
                conexiones.Add(conexion);
        }
    }

    private void OnValidate()
    {
        idZona = string.IsNullOrWhiteSpace(idZona) ? string.Empty : idZona.Trim();
        if (rectMapa.width < 0.25f)
            rectMapa.width = 0.25f;
        if (rectMapa.height < 0.25f)
            rectMapa.height = 0.25f;
    }
}
