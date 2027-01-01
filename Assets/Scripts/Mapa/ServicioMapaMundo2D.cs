using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Une el grafo del mundo (MapaMundo2D) con el progreso de la partida
/// (ProgresoPartida2D) y con las transiciones entre escenas
/// (GestorReaparicion2D).
///
/// No guarda estado propio: todo lo que sobrevive a cerrar el juego vive en
/// ProgresoPartida2D. Aqui solo se resuelven consultas del tipo "que zonas
/// conozco", "que zonas estan al alcance" y "puedo entrar en esta zona".
///
/// El mapa se toma de Registrar(...) o, si nadie lo registra, de
/// Resources/MapaMundo (assets en una carpeta Resources llamada MapaMundo).
/// </summary>
public static class ServicioMapaMundo2D
{
    private const string RutaRecursosMapa = "MapaMundo";

    private static MapaMundo2D mapa;
    private static DefinicionZona2D zonaActual;
    private static bool suscrito;

    public static MapaMundo2D Mapa => mapa;
    public static DefinicionZona2D ZonaActual => zonaActual;
    public static bool HayMapa => mapa != null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        mapa = null;
        zonaActual = null;
        suscrito = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Iniciar()
    {
        if (mapa == null)
            mapa = Resources.Load<MapaMundo2D>(RutaRecursosMapa);

        Suscribir();
    }

    public static void Registrar(MapaMundo2D nuevoMapa)
    {
        if (nuevoMapa == null)
        {
            Debug.LogError("No se puede registrar un mapa del mundo vacio.");
            return;
        }

        mapa = nuevoMapa;
        Suscribir();
        SincronizarZonaActual(SceneManager.GetActiveScene());
    }

    public static void OlvidarMapa()
    {
        mapa = null;
        zonaActual = null;
    }

    public static bool EstaDescubierta(string idZona)
    {
        return !string.IsNullOrWhiteSpace(idZona) && ProgresoPartida2D.ZonaDescubierta(idZona);
    }

    /// <summary>
    /// Una zona es frontera cuando no la conoces pero toca una zona conocida:
    /// es lo que el mapa dibuja como "hay algo aqui" sin revelarlo.
    /// </summary>
    public static bool EsFrontera(string idZona)
    {
        if (mapa == null || string.IsNullOrWhiteSpace(idZona) || EstaDescubierta(idZona))
            return false;

        foreach (DefinicionZona2D vecina in mapa.ObtenerVecinas(idZona))
        {
            if (vecina != null && EstaDescubierta(vecina.IdZona))
                return true;
        }

        return false;
    }

    public static bool PuedeEntrar(string idZona, out string motivo)
    {
        motivo = null;

        if (mapa == null)
        {
            motivo = "El mapa del mundo no esta cargado.";
            return false;
        }

        DefinicionZona2D zona = mapa.ObtenerZona(idZona);
        if (zona == null)
        {
            motivo = "La zona '" + idZona + "' no existe en el mapa.";
            return false;
        }

        if (!zona.TieneEscena)
        {
            motivo = zona.NombreZona + " todavia no esta construida.";
            return false;
        }

        if (zona.RequiereHabilidad && !ProgresoPartida2D.TieneHabilidad(zona.HabilidadRequerida))
        {
            motivo = "Necesitas " + zona.HabilidadRequerida + " para entrar en " +
                     zona.NombreZona + ".";
            return false;
        }

        return true;
    }

    /// <summary>
    /// Entra en una zona conectada. Es la via que usan las conexiones del
    /// mundo; no es viaje rapido y por eso no exige estar ya descubierta.
    /// </summary>
    public static bool SolicitarEntrada(string idZona, string idEntrada = null)
    {
        if (!PuedeEntrar(idZona, out string motivo))
        {
            InterfazJuego2D.MostrarMensaje(motivo);
            return false;
        }

        DefinicionZona2D zona = mapa.ObtenerZona(idZona);
        string entrada = string.IsNullOrWhiteSpace(idEntrada) ? zona.IdEntradaPorDefecto : idEntrada;
        return GestorReaparicion2D.SolicitarTransicion(zona.RutaEscena, entrada);
    }

    public static List<string> ZonasDescubiertas()
    {
        List<string> descubiertas = new List<string>();
        if (mapa == null)
            return descubiertas;

        foreach (DefinicionZona2D zona in mapa.Zonas)
        {
            if (zona != null && EstaDescubierta(zona.IdZona))
                descubiertas.Add(zona.IdZona);
        }

        return descubiertas;
    }

    public static List<string> ZonasFrontera()
    {
        List<string> frontera = new List<string>();
        if (mapa == null)
            return frontera;

        foreach (DefinicionZona2D zona in mapa.Zonas)
        {
            if (zona != null && EsFrontera(zona.IdZona))
                frontera.Add(zona.IdZona);
        }

        return frontera;
    }

    /// <summary>
    /// Deduce la zona de la escena cargada y la marca como descubierta.
    /// Devuelve null si el mapa no conoce esa escena.
    /// </summary>
    public static DefinicionZona2D SincronizarZonaActual(Scene escena)
    {
        zonaActual = null;
        if (mapa == null)
            return null;

        if (!string.IsNullOrEmpty(escena.path))
            zonaActual = mapa.ObtenerZonaPorEscena(escena.path);

        if (zonaActual == null)
        {
            ZonaMetroidvania2D zonaEnEscena = BuscarZonaMetroidvania(escena);
            if (zonaEnEscena != null)
                zonaActual = mapa.ObtenerZona(zonaEnEscena.IdZona);
        }

        if (zonaActual != null)
            ProgresoPartida2D.RegistrarZonaDescubierta(zonaActual.IdZona);

        return zonaActual;
    }

    private static void Suscribir()
    {
        if (suscrito)
            return;

        SceneManager.sceneLoaded += AlCargarEscena;
        suscrito = true;
    }

    private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (modo != LoadSceneMode.Single)
            return;

        SincronizarZonaActual(escena);
    }

    private static ZonaMetroidvania2D BuscarZonaMetroidvania(Scene escena)
    {
        foreach (GameObject raiz in escena.GetRootGameObjects())
        {
            ZonaMetroidvania2D zona = raiz.GetComponentInChildren<ZonaMetroidvania2D>(true);
            if (zona != null)
                return zona;
        }

        return null;
    }
}
