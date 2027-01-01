using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Grafo completo del mundo: todas las zonas y sus conexiones.
///
/// Es un asset compartido, no un dato de partida. El estado de descubrimiento
/// vive en ProgresoPartida2D y el acceso en tiempo de ejecucion lo resuelve
/// ServicioMapaMundo2D. Este asset no guarda nada que cambie al jugar.
/// </summary>
[CreateAssetMenu(
    fileName = "MapaMundo",
    menuName = "Metroidvania/Mapa del mundo",
    order = 11)]
public sealed class MapaMundo2D : ScriptableObject
{
    [SerializeField] private string idZonaInicial = "borde-blanco";
    [SerializeField] private List<DefinicionZona2D> zonas = new List<DefinicionZona2D>();

    public string IdZonaInicial => idZonaInicial;
    public IReadOnlyList<DefinicionZona2D> Zonas => zonas;
    public int TotalZonas => zonas.Count;

    public DefinicionZona2D ObtenerZona(string idZona)
    {
        if (string.IsNullOrWhiteSpace(idZona))
            return null;

        foreach (DefinicionZona2D zona in zonas)
        {
            if (zona != null && zona.IdZona == idZona)
                return zona;
        }

        return null;
    }

    public DefinicionZona2D ObtenerZonaPorEscena(string rutaEscena)
    {
        if (string.IsNullOrWhiteSpace(rutaEscena))
            return null;

        foreach (DefinicionZona2D zona in zonas)
        {
            if (zona != null && zona.RutaEscena == rutaEscena)
                return zona;
        }

        return null;
    }

    /// <summary>Ids de las zonas conectadas, en cualquier direccion.</summary>
    public List<string> ObtenerIdsVecinas(string idZona)
    {
        HashSet<string> ids = new HashSet<string>();
        if (string.IsNullOrWhiteSpace(idZona))
            return new List<string>();

        DefinicionZona2D origen = ObtenerZona(idZona);
        if (origen != null)
        {
            foreach (ConexionMapa2D conexion in origen.Conexiones)
            {
                if (conexion != null && !string.IsNullOrWhiteSpace(conexion.IdZonaDestino) &&
                    conexion.IdZonaDestino != idZona)
                    ids.Add(conexion.IdZonaDestino);
            }
        }

        foreach (DefinicionZona2D zona in zonas)
        {
            if (zona == null || zona.IdZona == idZona)
                continue;

            foreach (ConexionMapa2D conexion in zona.Conexiones)
            {
                if (conexion != null && conexion.IdZonaDestino == idZona)
                    ids.Add(zona.IdZona);
            }
        }

        return new List<string>(ids);
    }

    public List<DefinicionZona2D> ObtenerVecinas(string idZona)
    {
        List<DefinicionZona2D> vecinas = new List<DefinicionZona2D>();
        foreach (string idVecina in ObtenerIdsVecinas(idZona))
        {
            DefinicionZona2D vecina = ObtenerZona(idVecina);
            if (vecina != null)
                vecinas.Add(vecina);
        }

        return vecinas;
    }

    /// <summary>Recorrido en anchura desde una zona. Incluye la zona de origen.</summary>
    public List<string> ZonasAlcanzablesDesde(string idZona)
    {
        List<string> alcanzables = new List<string>();
        if (ObtenerZona(idZona) == null)
            return alcanzables;

        HashSet<string> visitadas = new HashSet<string> { idZona };
        Queue<string> pendientes = new Queue<string>();
        pendientes.Enqueue(idZona);

        while (pendientes.Count > 0)
        {
            string actual = pendientes.Dequeue();
            alcanzables.Add(actual);

            foreach (string vecina in ObtenerIdsVecinas(actual))
            {
                if (visitadas.Add(vecina) && ObtenerZona(vecina) != null)
                    pendientes.Enqueue(vecina);
            }
        }

        return alcanzables;
    }

    public bool ExisteRuta(string idOrigen, string idDestino)
    {
        if (string.IsNullOrWhiteSpace(idOrigen) || string.IsNullOrWhiteSpace(idDestino))
            return false;

        return ZonasAlcanzablesDesde(idOrigen).Contains(idDestino);
    }

    /// <summary>
    /// Revisa la integridad del grafo. Devuelve los errores que rompen el mapa;
    /// los avisos son cosas incompletas pero jugables, como una zona sin escena.
    /// </summary>
    public List<string> Validar(out List<string> avisos)
    {
        List<string> errores = new List<string>();
        avisos = new List<string>();

        if (zonas.Count == 0)
        {
            errores.Add("El mapa no contiene zonas.");
            return errores;
        }

        Dictionary<string, DefinicionZona2D> porId = new Dictionary<string, DefinicionZona2D>();
        Dictionary<string, string> escenaPorRuta = new Dictionary<string, string>();

        foreach (DefinicionZona2D zona in zonas)
        {
            if (zona == null)
            {
                errores.Add("La lista de zonas contiene una entrada vacia.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(zona.IdZona))
            {
                errores.Add("La zona '" + zona.name + "' no tiene identificador.");
                continue;
            }

            if (porId.ContainsKey(zona.IdZona))
            {
                errores.Add("Identificador de zona duplicado: '" + zona.IdZona + "'.");
                continue;
            }

            porId.Add(zona.IdZona, zona);

            if (zona.TieneJefe && string.IsNullOrWhiteSpace(zona.IdJefe))
                avisos.Add("La zona '" + zona.IdZona + "' tiene jefe pero no declara idJefe.");

            if (!zona.TieneEscena)
            {
                avisos.Add("La zona '" + zona.IdZona + "' todavia no tiene escena asignada.");
                continue;
            }

            if (escenaPorRuta.TryGetValue(zona.RutaEscena, out string otraZona))
                avisos.Add("Las zonas '" + otraZona + "' y '" + zona.IdZona +
                           "' comparten la escena '" + zona.RutaEscena + "'.");
            else
                escenaPorRuta.Add(zona.RutaEscena, zona.IdZona);
        }

        if (string.IsNullOrWhiteSpace(idZonaInicial))
            errores.Add("El mapa no declara zona inicial.");
        else if (!porId.ContainsKey(idZonaInicial))
            errores.Add("La zona inicial '" + idZonaInicial + "' no existe en el mapa.");

        foreach (DefinicionZona2D zona in porId.Values)
        {
            foreach (ConexionMapa2D conexion in zona.Conexiones)
            {
                if (conexion == null || string.IsNullOrWhiteSpace(conexion.IdZonaDestino))
                {
                    errores.Add("La zona '" + zona.IdZona + "' tiene una conexion sin destino.");
                    continue;
                }

                if (conexion.IdZonaDestino == zona.IdZona)
                {
                    errores.Add("La zona '" + zona.IdZona + "' se conecta consigo misma.");
                    continue;
                }

                if (!porId.TryGetValue(conexion.IdZonaDestino, out DefinicionZona2D destino))
                {
                    errores.Add("La zona '" + zona.IdZona + "' conecta con '" +
                                conexion.IdZonaDestino + "', que no existe en el mapa.");
                    continue;
                }

                if (conexion.Bidireccional && !destino.TieneConexionA(zona.IdZona))
                {
                    errores.Add("Conexion no reciproca: '" + zona.IdZona + "' -> '" +
                                conexion.IdZonaDestino +
                                "' esta marcada como bidireccional pero el destino no tiene la vuelta.");
                }
            }
        }

        if (!string.IsNullOrWhiteSpace(idZonaInicial) && porId.ContainsKey(idZonaInicial))
        {
            List<string> alcanzables = ZonasAlcanzablesDesde(idZonaInicial);
            foreach (DefinicionZona2D zona in porId.Values)
            {
                if (!alcanzables.Contains(zona.IdZona))
                    errores.Add("La zona '" + zona.IdZona + "' no es alcanzable desde '" +
                                idZonaInicial + "'.");
            }
        }

        return errores;
    }

    public bool TieneJefes(out int obligatorios, out int opcionales, out int finales)
    {
        obligatorios = 0;
        opcionales = 0;
        finales = 0;

        foreach (DefinicionZona2D zona in zonas)
        {
            if (zona == null)
                continue;

            switch (zona.Jefe)
            {
                case JefeZona2D.GuardianObligatorio:
                    obligatorios++;
                    break;
                case JefeZona2D.JefeOpcional:
                    opcionales++;
                    break;
                case JefeZona2D.JefeFinal:
                    finales++;
                    break;
            }
        }

        return obligatorios + opcionales + finales > 0;
    }

    public void AgregarZona(DefinicionZona2D zona)
    {
        if (zona == null || zonas.Contains(zona))
            return;

        zonas.Add(zona);
    }

    public void EstablecerZonas(IEnumerable<DefinicionZona2D> nuevasZonas)
    {
        zonas.Clear();
        if (nuevasZonas == null)
            return;

        foreach (DefinicionZona2D zona in nuevasZonas)
        {
            if (zona != null)
                zonas.Add(zona);
        }
    }

    public void EstablecerZonaInicial(string nuevoIdZona)
    {
        idZonaInicial = nuevoIdZona;
    }
}
