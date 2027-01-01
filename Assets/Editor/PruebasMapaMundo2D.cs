using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Comprueba que el grafo del mundo generado es coherente: identificadores
/// unicos, conexiones reciprocas, alcance desde la zona inicial, escenas en
/// Build Settings y estado de descubrimiento.
///
/// No abre escenas de juego: valida datos. Para una prueba jugada, usa
/// ServicioMapaMundo2D desde el modo Play.
/// </summary>
public static class PruebasMapaMundo2D
{
    private const string RutaMapa = "Assets/MapaMundo/Resources/MapaMundo.asset";
    private const string RutaDiseno = "Assets/MapaMundo/Resources/MapaNacaralLayout.json";

    // Unity's JSON serializer populates these fields reflectively.
#pragma warning disable 0649
    [Serializable]
    private sealed class DisenoMapa
    {
        public ViewBox viewBox;
        public Zona[] zones;
        public Sala[] rooms;
        public Pasillo[] corridors;
        public Conducto[] conduits;
    }

    [Serializable]
    private sealed class ViewBox
    {
        public float width;
        public float height;
    }

    [Serializable]
    private sealed class Zona
    {
        public string id;
    }

    [Serializable]
    private sealed class Sala
    {
        public string id;
        public string zoneId;
        public float width;
        public float height;
    }

    [Serializable]
    private sealed class Pasillo
    {
        public string from;
        public string to;
        public Segmento[] segments;
    }

    [Serializable]
    private sealed class Segmento
    {
        public float width;
        public float height;
    }

    [Serializable]
    private sealed class Conducto
    {
        public string zoneId;
    }
#pragma warning restore 0649

    [MenuItem("Demo/Validar mapa del mundo", priority = 60)]
    public static void Ejecutar()
    {
        MapaMundo2D mapa = AssetDatabase.LoadAssetAtPath<MapaMundo2D>(RutaMapa);
        if (mapa == null)
        {
            throw new InvalidOperationException(
                "No existe " + RutaMapa +
                ". Ejecuta antes 'Metroidvania/Generar mapa del mundo (12 zonas)'.");
        }

        ProbarIntegridadDelGrafo(mapa);
        ProbarDisenoNacaral(mapa);
        ProbarRepartoDeJefes(mapa);
        ProbarAtajoPosteriorAlFinal(mapa);
        ProbarEscenasEnBuildSettings(mapa);
        ProbarDisposicionSinSolapes(mapa);
        ProbarDescubrimiento(mapa);

        Debug.Log("Pruebas del mapa del mundo correctas: " + mapa.TotalZonas +
                  " zonas, grafo conexo, conexiones reciprocas y descubrimiento.");
    }

    private static void ProbarDisenoNacaral(MapaMundo2D mapa)
    {
        TextAsset archivo = AssetDatabase.LoadAssetAtPath<TextAsset>(RutaDiseno);
        Exigir(archivo != null, "Debe existir el diseno de salas: " + RutaDiseno);

        DisenoMapa diseno = JsonUtility.FromJson<DisenoMapa>(archivo.text);
        Exigir(diseno != null && diseno.viewBox != null &&
               diseno.viewBox.width > 0f && diseno.viewBox.height > 0f,
            "El diseno debe tener un viewBox con dimensiones positivas.");
        Exigir(diseno.zones != null && diseno.zones.Length == mapa.TotalZonas,
            "El diseno debe declarar las mismas zonas que el mapa del mundo.");
        Exigir(diseno.rooms != null && diseno.rooms.Length == 54,
            "El diseno de Nacaral debe contener 54 salas.");
        Exigir(diseno.corridors != null && diseno.corridors.Length == 59,
            "El diseno de Nacaral debe contener 59 corredores.");
        Exigir(diseno.conduits != null && diseno.conduits.Length == 4,
            "El diseno de Nacaral debe contener cuatro conductos de estacion.");

        HashSet<string> idsZona = new HashSet<string>();
        foreach (Zona zona in diseno.zones)
        {
            Exigir(zona != null && !string.IsNullOrWhiteSpace(zona.id) && idsZona.Add(zona.id),
                "Cada zona del diseno debe tener un identificador unico.");
            Exigir(mapa.ObtenerZona(zona.id) != null,
                "El diseno referencia una zona inexistente: " + zona.id + ".");
        }

        HashSet<string> idsSala = new HashSet<string>();
        foreach (Sala sala in diseno.rooms)
        {
            Exigir(sala != null && !string.IsNullOrWhiteSpace(sala.id),
                "Cada sala debe tener un identificador.");
            Exigir(idsSala.Add(sala.id), "Identificador de sala duplicado: " + sala.id + ".");
            Exigir(mapa.ObtenerZona(sala.zoneId) != null,
                "La sala '" + sala.id + "' referencia una zona inexistente: " + sala.zoneId + ".");
            Exigir(sala.width > 0f && sala.height > 0f,
                "La sala '" + sala.id + "' debe tener dimensiones positivas.");
        }

        foreach (Pasillo pasillo in diseno.corridors)
        {
            Exigir(pasillo != null && idsSala.Contains(pasillo.from) && idsSala.Contains(pasillo.to),
                "Cada corredor debe conectar dos salas existentes.");
            Exigir(pasillo.segments != null && pasillo.segments.Length > 0,
                "El corredor '" + pasillo.from + " -> " + pasillo.to + "' debe tener geometria.");
            foreach (Segmento segmento in pasillo.segments)
            {
                Exigir(segmento != null && segmento.width > 0f && segmento.height > 0f,
                    "Cada segmento de corredor debe tener dimensiones positivas.");
            }
        }

        foreach (Conducto conducto in diseno.conduits)
        {
            Exigir(conducto != null && mapa.ObtenerZona(conducto.zoneId) != null,
                "Cada conducto debe estar asociado a una zona existente.");
        }
    }

    private static void ProbarIntegridadDelGrafo(MapaMundo2D mapa)
    {
        List<string> errores = mapa.Validar(out List<string> avisos);

        foreach (string aviso in avisos)
            Debug.LogWarning("[Mapa del mundo] " + aviso);

        Exigir(errores.Count == 0,
            "El grafo no debe tener errores: " + string.Join(" | ", errores));

        Exigir(mapa.ObtenerZona(mapa.IdZonaInicial) != null,
            "La zona inicial '" + mapa.IdZonaInicial + "' debe existir.");

        List<string> alcanzables = mapa.ZonasAlcanzablesDesde(mapa.IdZonaInicial);
        Exigir(alcanzables.Count == mapa.TotalZonas,
            "Todas las zonas deben ser alcanzables desde '" + mapa.IdZonaInicial +
            "'. Alcanzables: " + alcanzables.Count + " de " + mapa.TotalZonas + ".");

        foreach (DefinicionZona2D zona in mapa.Zonas)
        {
            if (zona == null)
                continue;

            foreach (ConexionMapa2D conexion in zona.Conexiones)
            {
                if (conexion == null || !conexion.Bidireccional)
                    continue;

                DefinicionZona2D destino = mapa.ObtenerZona(conexion.IdZonaDestino);
                Exigir(destino != null,
                    "La conexion '" + zona.IdZona + " -> " + conexion.IdZonaDestino +
                    "' debe apuntar a una zona existente.");
                Exigir(destino.TieneConexionA(zona.IdZona),
                    "La conexion bidireccional '" + zona.IdZona + "' <-> '" +
                    conexion.IdZonaDestino + "' debe declararse en ambos sentidos.");
            }
        }
    }

    private static void ProbarRepartoDeJefes(MapaMundo2D mapa)
    {
        mapa.TieneJefes(out int obligatorios, out int opcionales, out int finales);

        Exigir(obligatorios == 4,
            "Deben existir 4 guardianes obligatorios, uno por estacion. Hay " + obligatorios + ".");
        Exigir(finales == 1, "Debe existir un unico jefe final. Hay " + finales + ".");
        Exigir(opcionales == 4,
            "Deben existir 4 jefes opcionales. Hay " + opcionales + ".");
        Exigir(obligatorios + opcionales + finales <= 9,
            "El total de combates de jefe no debe pasar de 9. Hay " +
            (obligatorios + opcionales + finales) + ".");

        Exigir(mapa.ObtenerZona("canal-campanas").IdJefe == "guardian-estacion-canal" &&
               mapa.ObtenerZona("cisternas-bajas").IdJefe == "guardian-cisternas" &&
               mapa.ObtenerZona("escalinata-sal").IdJefe == "jefe-escalinata",
            "Los guardianes y el jefe opcional deben conservar sus identificadores de MAPA_MUNDO.md.");

        foreach (DefinicionZona2D zona in mapa.Zonas)
        {
            if (zona == null || !zona.TieneJefe)
                continue;

            Exigir(!string.IsNullOrWhiteSpace(zona.IdJefe),
                "La zona con jefe '" + zona.IdZona + "' debe declarar idJefe.");
        }
    }

    private static void ProbarAtajoPosteriorAlFinal(MapaMundo2D mapa)
    {
        DefinicionZona2D final = mapa.ObtenerZona("camara-diapason");
        DefinicionZona2D refugio = mapa.ObtenerZona("refugio-mantenimiento");
        Exigir(final != null && refugio != null, "Deben existir el final y el refugio.");

        bool regresoSoloDeSalida = false;
        foreach (ConexionMapa2D conexion in final.Conexiones)
        {
            if (conexion != null && conexion.IdZonaDestino == refugio.IdZona &&
                conexion.EsAtajo && !conexion.Bidireccional)
            {
                regresoSoloDeSalida = true;
                break;
            }
        }

        Exigir(regresoSoloDeSalida,
            "La Camara del Diapason debe abrir un atajo de regreso unidireccional al Refugio.");
        Exigir(!refugio.TieneConexionA(final.IdZona),
            "El atajo posterior al final no debe permitir entrar al final desde el Refugio.");
    }

    private static void ProbarEscenasEnBuildSettings(MapaMundo2D mapa)
    {
        foreach (DefinicionZona2D zona in mapa.Zonas)
        {
            if (zona == null || !zona.TieneEscena)
                continue;

            Exigir(SceneUtility.GetBuildIndexByScenePath(zona.RutaEscena) >= 0,
                "La escena de '" + zona.IdZona + "' debe estar en Build Settings: " +
                zona.RutaEscena);
        }
    }

    private static void ProbarDisposicionSinSolapes(MapaMundo2D mapa)
    {
        for (int i = 0; i < mapa.Zonas.Count; i++)
        {
            DefinicionZona2D a = mapa.Zonas[i];
            if (a == null)
                continue;

            for (int j = i + 1; j < mapa.Zonas.Count; j++)
            {
                DefinicionZona2D b = mapa.Zonas[j];
                if (b == null)
                    continue;

                Rect ra = a.RectMapa;
                Rect rb = b.RectMapa;
                float ancho = Mathf.Min(ra.xMax, rb.xMax) - Mathf.Max(ra.xMin, rb.xMin);
                float alto = Mathf.Min(ra.yMax, rb.yMax) - Mathf.Max(ra.yMin, rb.yMin);

                Exigir(ancho <= 0.01f || alto <= 0.01f,
                    "Las zonas '" + a.IdZona + "' y '" + b.IdZona +
                    "' se solapan en el mapa. Ajusta sus rectMapa.");
            }
        }
    }

    private static void ProbarDescubrimiento(MapaMundo2D mapa)
    {
        GuardarProgreso(out bool habiaProgreso, out string progresoPrevio);

        try
        {
            ServicioMapaMundo2D.Registrar(mapa);

            // Se limpia despues de registrar: Registrar sincroniza la zona de la
            // escena abierta en el editor y no queremos que ensucie la prueba.
            ProgresoPartida2D.LimpiarProgresoDePrueba();
            ProgresoPartida2D.RegistrarZonaDescubierta("canal-campanas");

            Exigir(ServicioMapaMundo2D.EstaDescubierta("canal-campanas"),
                "Una zona registrada debe figurar como descubierta.");
            Exigir(ServicioMapaMundo2D.EsFrontera("galeria-valvulas"),
                "'galeria-valvulas' toca una zona descubierta y debe ser frontera.");
            Exigir(!ServicioMapaMundo2D.EsFrontera("canal-campanas"),
                "Una zona descubierta no puede ser frontera.");
            Exigir(!ServicioMapaMundo2D.EsFrontera("camara-diapason"),
                "'camara-diapason' no toca ninguna zona descubierta todavia.");

            bool puedeEntrarSinEscena = ServicioMapaMundo2D.PuedeEntrar(
                "jardines-sal", out string motivoSinEscena);
            Exigir(!puedeEntrarSinEscena && !string.IsNullOrWhiteSpace(motivoSinEscena),
                "Una zona sin escena no debe permitir la entrada y debe explicar por que.");

            bool puedeEntrarConEscena = ServicioMapaMundo2D.PuedeEntrar(
                "canal-campanas", out string motivoConEscena);
            Exigir(puedeEntrarConEscena && motivoConEscena == null,
                "Una zona construida y sin requisito debe permitir la entrada.");

            Exigir(mapa.ExisteRuta("borde-blanco", "camara-diapason"),
                "La zona inicial debe poder alcanzar la camara final.");
            Exigir(!mapa.ExisteRuta("camara-diapason", "zona-inexistente"),
                "Una zona inexistente no debe ser alcanzable.");
        }
        finally
        {
            ServicioMapaMundo2D.OlvidarMapa();

            if (habiaProgreso)
                PlayerPrefs.SetString(ClaveProgreso(), progresoPrevio);
            else
                PlayerPrefs.DeleteKey(ClaveProgreso());

            PlayerPrefs.Save();
            ProgresoPartida2D.RecargarProgresoDePrueba();
        }
    }

    private static void GuardarProgreso(out bool habiaProgreso, out string progresoPrevio)
    {
        string clave = ClaveProgreso();
        habiaProgreso = PlayerPrefs.HasKey(clave);
        progresoPrevio = habiaProgreso ? PlayerPrefs.GetString(clave) : null;
    }

    private static string ClaveProgreso()
    {
        FieldInfo campo = typeof(ProgresoPartida2D).GetField(
            "ClaveGuardado",
            BindingFlags.Static | BindingFlags.NonPublic);

        if (campo == null)
            throw new InvalidOperationException(
                "No se pudo localizar la clave de progreso para aislarla.");

        return (string)campo.GetRawConstantValue();
    }

    private static void Exigir(bool condicion, string mensaje)
    {
        if (!condicion)
            throw new InvalidOperationException(mensaje);
    }
}
