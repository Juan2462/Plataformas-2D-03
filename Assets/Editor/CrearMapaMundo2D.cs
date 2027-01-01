#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Genera el grafo del mundo (12 zonas) alineado con MAPA_MUNDO.md.
/// Idempotente: reconfigura assets existentes.
/// - Rutas de escena bajo Assets/Scenes/
/// - Pasa requiereHabilidad / habilidadRequerida a DefinicionZona2D.Configurar
/// - Colector de Mareas ya no apunta al Acueducto de la Niebla
/// - Galeria de Valvulas tiene ruta de escena
/// </summary>
public static class CrearMapaMundo2D
{
    private const string CarpetaMapa = "Assets/MapaMundo";
    private const string CarpetaZonas = CarpetaMapa + "/Zonas";
    private const string CarpetaRecursos = CarpetaMapa + "/Resources";
    private const string RutaMapa = CarpetaRecursos + "/MapaMundo.asset";
    private const string IdZonaInicial = "borde-blanco";

    private const string EscenaCanalCampanas = "Assets/Scenes/CanalCampanas.unity";
    private const string EscenaGaleriaValvulas = "Assets/Scenes/GaleriaValvulas.unity";
    private const string EscenaAcueductoNiebla = "Assets/Scenes/AcueductoNiebla.unity";

    private sealed class DatosZona
    {
        public string Id;
        public string Nombre;
        public TipoZona2D Tipo;
        public string RutaEscena;
        public Rect Rect;
        public Color Color;
        public string Descripcion;
        public JefeZona2D Jefe;
        public string IdJefe;
        public bool RequiereHabilidad;
        public HabilidadExploracion2D HabilidadRequerida;
    }

    private sealed class DatosConexion
    {
        public string Origen;
        public string Destino;
        public bool EsAtajo;
        public bool SoloIda;
    }

    [MenuItem("Metroidvania/Generar mapa del mundo (12 zonas)", priority = 20)]
    public static void Generar()
    {
        Directory.CreateDirectory(CarpetaZonas);
        Directory.CreateDirectory(CarpetaRecursos);
        AssetDatabase.Refresh();

        List<DatosZona> datos = ObtenerZonas();
        Dictionary<string, DefinicionZona2D> assets = new Dictionary<string, DefinicionZona2D>();

        foreach (DatosZona zona in datos)
        {
            DefinicionZona2D asset = CrearOActualizarZona(zona);
            assets.Add(zona.Id, asset);
        }

        Dictionary<string, List<ConexionMapa2D>> conexiones =
            new Dictionary<string, List<ConexionMapa2D>>();

        foreach (DatosZona zona in datos)
            conexiones.Add(zona.Id, new List<ConexionMapa2D>());

        foreach (DatosConexion conexion in ObtenerConexiones())
        {
            if (!conexiones.ContainsKey(conexion.Origen) || !conexiones.ContainsKey(conexion.Destino))
            {
                throw new InvalidOperationException(
                    "La conexion " + conexion.Origen + " -> " + conexion.Destino +
                    " referencia una zona que no existe en la tabla.");
            }

            conexiones[conexion.Origen].Add(
                new ConexionMapa2D(conexion.Destino, "entrada-principal", !conexion.SoloIda, conexion.EsAtajo));
            if (!conexion.SoloIda)
            {
                conexiones[conexion.Destino].Add(
                    new ConexionMapa2D(conexion.Origen, "entrada-principal", true, conexion.EsAtajo));
            }
        }

        foreach (KeyValuePair<string, List<ConexionMapa2D>> par in conexiones)
        {
            DefinicionZona2D asset = assets[par.Key];
            asset.EstablecerConexiones(par.Value);
            EditorUtility.SetDirty(asset);
        }

        MapaMundo2D mapa = CrearOActualizarMapa(new List<DefinicionZona2D>(assets.Values));

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        InformarValidacion(mapa);
        Selection.activeObject = mapa;

        Debug.Log("Mapa del mundo generado en " + RutaMapa + " con " + assets.Count +
                  " zonas y " + ObtenerConexiones().Count + " conexiones.");
    }

    [MenuItem("Metroidvania/Seleccionar mapa del mundo", priority = 21)]
    public static void SeleccionarMapa()
    {
        MapaMundo2D mapa = AssetDatabase.LoadAssetAtPath<MapaMundo2D>(RutaMapa);
        if (mapa == null)
        {
            Debug.LogError("Todavia no existe " + RutaMapa +
                           ". Ejecuta antes 'Metroidvania/Generar mapa del mundo (12 zonas)'.");
            return;
        }

        Selection.activeObject = mapa;
        EditorGUIUtility.PingObject(mapa);
    }

    private static DefinicionZona2D CrearOActualizarZona(DatosZona datos)
    {
        string ruta = CarpetaZonas + "/Zona_" + datos.Id + ".asset";
        DefinicionZona2D zona = AssetDatabase.LoadAssetAtPath<DefinicionZona2D>(ruta);

        if (zona == null)
        {
            zona = ScriptableObject.CreateInstance<DefinicionZona2D>();
            AssetDatabase.CreateAsset(zona, ruta);
        }

        zona.Configurar(
            datos.Id,
            datos.Nombre,
            datos.Tipo,
            datos.RutaEscena,
            datos.Rect,
            datos.Color,
            datos.Descripcion,
            datos.Jefe,
            datos.IdJefe,
            datos.RequiereHabilidad,
            datos.HabilidadRequerida);

        EditorUtility.SetDirty(zona);
        return zona;
    }

    private static MapaMundo2D CrearOActualizarMapa(List<DefinicionZona2D> zonas)
    {
        MapaMundo2D mapa = AssetDatabase.LoadAssetAtPath<MapaMundo2D>(RutaMapa);

        if (mapa == null)
        {
            mapa = ScriptableObject.CreateInstance<MapaMundo2D>();
            AssetDatabase.CreateAsset(mapa, RutaMapa);
        }

        mapa.EstablecerZonaInicial(IdZonaInicial);
        mapa.EstablecerZonas(zonas);
        EditorUtility.SetDirty(mapa);
        return mapa;
    }

    private static void InformarValidacion(MapaMundo2D mapa)
    {
        List<string> errores = mapa.Validar(out List<string> avisos);

        foreach (string aviso in avisos)
            Debug.LogWarning("[Mapa del mundo] " + aviso);

        if (errores.Count == 0)
            return;

        foreach (string error in errores)
            Debug.LogError("[Mapa del mundo] " + error);

        throw new InvalidOperationException(
            "El mapa del mundo generado no es valido: " + errores.Count + " errores.");
    }

    private static List<DatosZona> ObtenerZonas()
    {
        return new List<DatosZona>
        {
            new DatosZona
            {
                Id = "borde-blanco",
                Nombre = "Borde Blanco",
                Tipo = TipoZona2D.Distrito,
                RutaEscena = string.Empty,
                Rect = new Rect(0f, 7f, 2f, 1.5f),
                Color = new Color(0.85f, 0.88f, 0.90f),
                Descripcion = "Entrada al sistema de canales. Tutorial de movimiento basico."
            },
            new DatosZona
            {
                Id = "escalinata-sal",
                Nombre = "Escalinata de Sal",
                Tipo = TipoZona2D.Distrito,
                RutaEscena = string.Empty,
                Rect = new Rect(2.5f, 7f, 2f, 1.5f),
                Color = new Color(0.78f, 0.80f, 0.70f),
                Descripcion = "Gradas erosionadas y charcas poco profundas.",
                Jefe = JefeZona2D.JefeOpcional,
                IdJefe = "jefe-escalinata"
            },
            new DatosZona
            {
                Id = "refugio-mantenimiento",
                Nombre = "Refugio de Mantenimiento",
                Tipo = TipoZona2D.Distrito,
                RutaEscena = string.Empty,
                Rect = new Rect(5f, 7f, 2f, 1.5f),
                Color = new Color(0.55f, 0.58f, 0.62f),
                Descripcion = "Habitacion segura, banco y acceso al mapa del mundo."
            },
            new DatosZona
            {
                Id = "canal-campanas",
                Nombre = "Canal de las Campanas",
                Tipo = TipoZona2D.Distrito,
                RutaEscena = EscenaCanalCampanas,
                Rect = new Rect(3f, 9f, 2.5f, 1.5f),
                Color = new Color(0.40f, 0.55f, 0.70f),
                Descripcion = "Canal largo con campanas de sintonía.",
                Jefe = JefeZona2D.GuardianObligatorio,
                IdJefe = "guardian-estacion-canal"
            },
            new DatosZona
            {
                Id = "galeria-valvulas",
                Nombre = "Galeria de Valvulas",
                Tipo = TipoZona2D.Distrito,
                RutaEscena = EscenaGaleriaValvulas,
                Rect = new Rect(6f, 9f, 2f, 1.5f),
                Color = new Color(0.45f, 0.60f, 0.72f),
                Descripcion = "Tuberias paralelas y compuertas que cambian el recorrido."
            },
            new DatosZona
            {
                Id = "talleres-aire",
                Nombre = "Talleres de Aire",
                Tipo = TipoZona2D.Distrito,
                RutaEscena = string.Empty,
                Rect = new Rect(9f, 9f, 2f, 1.5f),
                Color = new Color(0.80f, 0.52f, 0.32f),
                Descripcion = "Calderas y contrapesos. Aqui se obtiene la Descarga de Presion.",
                Jefe = JefeZona2D.GuardianObligatorio,
                IdJefe = "guardian-talleres-aire"
            },
            new DatosZona
            {
                Id = "torre-contrapesos",
                Nombre = "Torre de Contrapesos",
                Tipo = TipoZona2D.Distrito,
                RutaEscena = string.Empty,
                Rect = new Rect(9f, 7f, 2f, 1.5f),
                Color = new Color(0.62f, 0.55f, 0.72f),
                Descripcion = "Pozos verticales y pesas ceramicas. Requiere Descarga de Presion.",
                Jefe = JefeZona2D.JefeOpcional,
                IdJefe = "jefe-torre-contrapesos",
                RequiereHabilidad = true,
                HabilidadRequerida = HabilidadExploracion2D.DescargaPresion
            },
            new DatosZona
            {
                Id = "jardines-sal",
                Nombre = "Jardines de Sal",
                Tipo = TipoZona2D.Distrito,
                RutaEscena = string.Empty,
                Rect = new Rect(9f, 5f, 2f, 1.5f),
                Color = new Color(0.55f, 0.82f, 0.62f),
                Descripcion = "Terrazas filtrantes y el registro completo del cierre.",
                Jefe = JefeZona2D.GuardianObligatorio,
                IdJefe = "guardian-jardines-sal"
            },
            new DatosZona
            {
                Id = "archivo-turnos",
                Nombre = "Archivo de Turnos",
                Tipo = TipoZona2D.Opcional,
                RutaEscena = string.Empty,
                Rect = new Rect(5.5f, 3f, 2f, 1.5f),
                Color = new Color(0.72f, 0.66f, 0.50f),
                Descripcion = "Ramal opcional de tablillas acusticas y fichas de barro.",
                Jefe = JefeZona2D.JefeOpcional,
                IdJefe = "jefe-archivo-turnos"
            },
            new DatosZona
            {
                Id = "cisternas-bajas",
                Nombre = "Cisternas Bajas",
                Tipo = TipoZona2D.Distrito,
                // Escena jugable actual del acueducto / niebla
                RutaEscena = EscenaAcueductoNiebla,
                Rect = new Rect(12f, 5f, 2f, 1.5f),
                Color = new Color(0.35f, 0.48f, 0.58f),
                Descripcion = "Depositos y Acueducto de la Niebla (escena AcueductoNiebla).",
                Jefe = JefeZona2D.GuardianObligatorio,
                IdJefe = "guardian-cisternas"
            },
            new DatosZona
            {
                Id = "colector-mareas",
                Nombre = "Colector de Mareas",
                Tipo = TipoZona2D.Opcional,
                // No reutilizar AcueductoNiebla; escena propia cuando exista
                RutaEscena = string.Empty,
                Rect = new Rect(12f, 2.5f, 2f, 1.5f),
                Color = new Color(0.30f, 0.65f, 0.75f),
                Descripcion = "Conducto opcional con ruedas de ceramica y compuertas de inspeccion.",
                Jefe = JefeZona2D.JefeOpcional,
                IdJefe = "jefe-colector-mareas",
                RequiereHabilidad = true,
                HabilidadRequerida = HabilidadExploracion2D.Dash
            },
            new DatosZona
            {
                Id = "camara-diapason",
                Nombre = "Camara del Diapason",
                Tipo = TipoZona2D.Final,
                RutaEscena = string.Empty,
                Rect = new Rect(15f, 5f, 2f, 1.5f),
                Color = new Color(0.85f, 0.72f, 0.40f),
                Descripcion = "Sala central de ceramica estriada y cuatro canales orientados a las estaciones.",
                Jefe = JefeZona2D.JefeFinal,
                IdJefe = "el-medidor"
            }
        };
    }

    private static List<DatosConexion> ObtenerConexiones()
    {
        return new List<DatosConexion>
        {
            new DatosConexion { Origen = "borde-blanco", Destino = "escalinata-sal" },
            new DatosConexion { Origen = "escalinata-sal", Destino = "refugio-mantenimiento" },
            new DatosConexion { Origen = "refugio-mantenimiento", Destino = "canal-campanas", EsAtajo = true },
            new DatosConexion { Origen = "canal-campanas", Destino = "galeria-valvulas" },
            new DatosConexion { Origen = "galeria-valvulas", Destino = "talleres-aire" },
            new DatosConexion { Origen = "talleres-aire", Destino = "torre-contrapesos", EsAtajo = true },
            new DatosConexion { Origen = "torre-contrapesos", Destino = "jardines-sal" },
            new DatosConexion { Origen = "jardines-sal", Destino = "cisternas-bajas" },
            new DatosConexion { Origen = "jardines-sal", Destino = "archivo-turnos" },
            new DatosConexion { Origen = "archivo-turnos", Destino = "galeria-valvulas" },
            new DatosConexion { Origen = "cisternas-bajas", Destino = "colector-mareas" },
            new DatosConexion { Origen = "colector-mareas", Destino = "refugio-mantenimiento", EsAtajo = true },
            new DatosConexion { Origen = "cisternas-bajas", Destino = "camara-diapason" },
            new DatosConexion
            {
                Origen = "camara-diapason",
                Destino = "refugio-mantenimiento",
                EsAtajo = true,
                SoloIda = true
            }
        };
    }
}
#endif
