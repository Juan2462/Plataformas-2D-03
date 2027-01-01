using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class RegistroPuntoControl2D
{
    [SerializeField] private string rutaEscena;
    [SerializeField] private string idZona;
    [SerializeField] private string idPunto;
    [SerializeField] private float posicionX;
    [SerializeField] private float posicionY;

    public string RutaEscena => rutaEscena;
    public string IdZona => idZona;
    public string IdPunto => idPunto;
    public Vector2 Posicion => new Vector2(posicionX, posicionY);

    public RegistroPuntoControl2D(
        string rutaEscena,
        string idZona,
        string idPunto,
        Vector2 posicion)
    {
        this.rutaEscena = rutaEscena;
        this.idZona = idZona;
        this.idPunto = idPunto;
        posicionX = posicion.x;
        posicionY = posicion.y;
    }
}

/// <summary>
/// Progreso de partida con serialización JSON robusta (sobre versionado + checksum).
/// Clave: LasRuinasDelEco_ProgresoPartida_v2
/// Migra automáticamente desde la clave v1 si existe.
/// </summary>
public static class ProgresoPartida2D
{
    private const string ClaveGuardadoV2 = "LasRuinasDelEco_ProgresoPartida_v2";
    private const string ClaveGuardadoV1 = "LasRuinasDelEco_ProgresoPartida_v1";
    private const string TipoSobre = "ProgresoPartida2D";
    private const int VersionDatosActual = 2;
    private const int VersionDatosMin = 1;
    private const int VersionDatosMax = 2;

    [Serializable]
    private sealed class DatosPartida
    {
        public int version = VersionDatosActual;
        public RegistroPuntoControl2D puntoControl;
        public List<string> habilidades = new List<string>();
        public List<string> estaciones = new List<string>();
        public List<string> zonasDescubiertas = new List<string>();
        public List<CeldaExplorada> celdasExploradas = new List<CeldaExplorada>();
        public DatosInventarioPersistente2D inventario;
    }

    [Serializable]
    private sealed class CeldaExplorada
    {
        public string idZona;
        public int x;
        public int y;
    }

    private static DatosPartida datos;

    public static bool TienePuntoControl => ObtenerDatos().puntoControl != null;
    public static RegistroPuntoControl2D UltimoPuntoControl => ObtenerDatos().puntoControl;
    public static bool TieneInventarioGuardado => ObtenerDatos().inventario != null;

    public static void GuardarPuntoControl(
        string rutaEscena,
        string idZona,
        string idPunto,
        Vector2 posicion)
    {
        if (string.IsNullOrWhiteSpace(rutaEscena) ||
            string.IsNullOrWhiteSpace(idZona) ||
            string.IsNullOrWhiteSpace(idPunto) ||
            float.IsNaN(posicion.x) || float.IsNaN(posicion.y) ||
            float.IsInfinity(posicion.x) || float.IsInfinity(posicion.y))
        {
            Debug.LogError("El punto de control necesita escena, zona, identificador y posicion validos.");
            return;
        }

        ObtenerDatos().puntoControl =
            new RegistroPuntoControl2D(rutaEscena, idZona, idPunto, posicion);

        InventarioJugador2D inv = UnityEngine.Object.FindFirstObjectByType<InventarioJugador2D>();
        if (inv != null)
            GuardarInventarioDesde(inv, guardarAhora: false);

        Guardar();
    }

    public static void GuardarInventarioDesde(InventarioJugador2D inventario, bool guardarAhora = true)
    {
        if (inventario == null)
            return;

        ObtenerDatos().inventario = DatosInventarioPersistente2D.DesdeInventario(inventario);
        ObtenerDatos().version = VersionDatosActual;
        if (guardarAhora)
            Guardar();
    }

    public static DatosInventarioPersistente2D ObtenerInventarioGuardado()
    {
        return ObtenerDatos().inventario;
    }

    public static bool IntentarCargarInventarioEn(InventarioJugador2D inventario)
    {
        if (inventario == null)
            return false;

        DatosInventarioPersistente2D snap = ObtenerDatos().inventario;
        if (snap == null)
            return false;

        snap.AplicarA(inventario, dispararEventos: true);
        return true;
    }

    public static void LimpiarInventarioGuardado()
    {
        ObtenerDatos().inventario = null;
        Guardar();
    }

    public static bool TieneHabilidad(HabilidadExploracion2D habilidad)
    {
        return ObtenerDatos().habilidades.Contains(habilidad.ToString());
    }

    public static void RegistrarHabilidad(HabilidadExploracion2D habilidad)
    {
        if (!Enum.IsDefined(typeof(HabilidadExploracion2D), habilidad))
        {
            Debug.LogError("No se puede guardar una habilidad que no pertenece al catalogo.");
            return;
        }

        DatosPartida partida = ObtenerDatos();
        if (partida.habilidades.Contains(habilidad.ToString()))
            return;

        partida.habilidades.Add(habilidad.ToString());
        Guardar();
    }

    public static void RegistrarEstacion(string idZona, string idEstacion)
    {
        if (string.IsNullOrWhiteSpace(idZona) || string.IsNullOrWhiteSpace(idEstacion))
        {
            Debug.LogError("La estacion necesita identificadores de zona y estacion.");
            return;
        }

        string id = idZona + ":" + idEstacion;
        DatosPartida partida = ObtenerDatos();
        if (partida.estaciones.Contains(id))
            return;

        partida.estaciones.Add(id);
        Guardar();
    }

    public static bool EstacionActivada(string idZona, string idEstacion)
    {
        if (string.IsNullOrWhiteSpace(idZona) || string.IsNullOrWhiteSpace(idEstacion))
            return false;

        return ObtenerDatos().estaciones.Contains(idZona + ":" + idEstacion);
    }

    public static bool RegistrarZonaDescubierta(string idZona)
    {
        if (string.IsNullOrWhiteSpace(idZona))
        {
            Debug.LogError("La zona descubierta necesita un identificador.");
            return false;
        }

        DatosPartida partida = ObtenerDatos();
        if (partida.zonasDescubiertas.Contains(idZona))
            return false;

        partida.zonasDescubiertas.Add(idZona);
        Guardar();
        return true;
    }

    public static bool ZonaDescubierta(string idZona)
    {
        return !string.IsNullOrWhiteSpace(idZona) &&
               ObtenerDatos().zonasDescubiertas.Contains(idZona);
    }

    public static bool RegistrarCeldaExplorada(string idZona, int x, int y)
    {
        if (string.IsNullOrWhiteSpace(idZona))
        {
            Debug.LogError("La celda explorada necesita un identificador de zona.");
            return false;
        }

        DatosPartida partida = ObtenerDatos();
        if (partida.celdasExploradas.Exists(celda =>
                celda != null && celda.idZona == idZona && celda.x == x && celda.y == y))
            return false;

        partida.celdasExploradas.Add(new CeldaExplorada { idZona = idZona, x = x, y = y });
        Guardar();
        return true;
    }

    public static List<Vector2Int> ObtenerCeldasExploradas(string idZona)
    {
        List<Vector2Int> celdas = new List<Vector2Int>();
        if (string.IsNullOrWhiteSpace(idZona))
            return celdas;

        foreach (CeldaExplorada celda in ObtenerDatos().celdasExploradas)
        {
            if (celda != null && celda.idZona == idZona)
                celdas.Add(new Vector2Int(celda.x, celda.y));
        }

        return celdas;
    }

    public static void EliminarPuntoControl()
    {
        ObtenerDatos().puntoControl = null;
        Guardar();
    }

#if UNITY_EDITOR
    public static void LimpiarProgresoDePrueba()
    {
        SerializacionJson2D.EliminarPlayerPrefs(ClaveGuardadoV2);
        SerializacionJson2D.EliminarPlayerPrefs(ClaveGuardadoV1);
        PlayerPrefs.DeleteKey("InventarioJugador2D_Jugador");
        PlayerPrefs.Save();
        datos = null;
    }

    public static void RecargarProgresoDePrueba()
    {
        datos = null;
    }

    public static void LimpiarDescubrimientosDePrueba(string idZona)
    {
        DatosPartida partida = ObtenerDatos();
        partida.zonasDescubiertas.Remove(idZona);
        partida.celdasExploradas.RemoveAll(celda => celda != null && celda.idZona == idZona);
        Guardar();
    }
#endif

    private static DatosPartida ObtenerDatos()
    {
        if (datos != null)
            return datos;

        if (SerializacionJson2D.IntentarLeerPlayerPrefs(ClaveGuardadoV2, out string jsonV2))
        {
            if (SerializacionJson2D.IntentarDesempaquetar(
                    jsonV2, TipoSobre, VersionDatosMin, VersionDatosMax,
                    out DatosPartida cargado, out int ver))
            {
                datos = Normalizar(cargado, ver);
                return datos;
            }

            Debug.LogWarning("ProgresoPartida2D: guardado v2 corrupto o invalido; se intenta migrar v1.");
        }

        if (SerializacionJson2D.IntentarLeerPlayerPrefs(ClaveGuardadoV1, out string jsonV1))
        {
            if (SerializacionJson2D.IntentarDesdeJson(jsonV1, out DatosPartida legado))
            {
                datos = Normalizar(legado, legado != null ? legado.version : 1);
                Guardar();
                return datos;
            }
        }

        datos = new DatosPartida();
        return datos;
    }

    private static DatosPartida Normalizar(DatosPartida origen, int versionLeida)
    {
        if (origen == null)
            origen = new DatosPartida();

        origen.habilidades = SerializacionJson2D.ListaSegura(origen.habilidades);
        origen.estaciones = SerializacionJson2D.ListaSegura(origen.estaciones);
        origen.zonasDescubiertas = SerializacionJson2D.ListaSegura(origen.zonasDescubiertas);
        origen.celdasExploradas = SerializacionJson2D.ListaSegura(origen.celdasExploradas);

        if (origen.inventario != null)
        {
            origen.inventario.llaves = SerializacionJson2D.ListaSegura(origen.inventario.llaves);
            origen.inventario.armas = SerializacionJson2D.ListaSegura(origen.inventario.armas);
            origen.inventario.objetos = SerializacionJson2D.ListaSegura(origen.inventario.objetos);
            origen.inventario.monedas = Mathf.Max(0, origen.inventario.monedas);
        }

        origen.version = VersionDatosActual;
        return origen;
    }

    private static void Guardar()
    {
        DatosPartida partida = ObtenerDatos();
        partida.version = VersionDatosActual;
        string json = SerializacionJson2D.Empaquetar(partida, TipoSobre, VersionDatosActual, incluirChecksum: true);
        SerializacionJson2D.GuardarPlayerPrefs(ClaveGuardadoV2, json);
    }
}



