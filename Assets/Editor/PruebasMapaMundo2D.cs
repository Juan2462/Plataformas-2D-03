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
        ProbarRepartoDeJefes(mapa);
        ProbarEscenasEnBuildSettings(mapa);
        ProbarDisposicionSinSolapes(mapa);
        ProbarDescubrimiento(mapa);

        Debug.Log("Pruebas del mapa del mundo correctas: " + mapa.TotalZonas +
                  " zonas, grafo conexo, conexiones reciprocas y descubrimiento.");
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

        foreach (DefinicionZona2D zona in mapa.Zonas)
        {
            if (zona == null || !zona.TieneJefe)
                continue;

            Exigir(!string.IsNullOrWhiteSpace(zona.IdJefe),
                "La zona con jefe '" + zona.IdZona + "' debe declarar idJefe.");
        }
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
