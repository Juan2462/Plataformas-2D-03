using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Guardado de partida en JSON con validación de integridad (SHA256 + backup .bak).
/// </summary>
public static class GuardadoJSON2D
{
    public const int VersionActual = 2;
    public const int VersionMinSoportada = 1;
    public const int NumRanuras = 3;
    private const string Carpeta = "saves";
    private const string PrefsRanuraActiva = "LasRuinasDelEco_RanuraActiva";

    [Serializable]
    public class DatosPartidaJSON
    {
        public int version = VersionActual;
        public string fechaGuardadoIso;
        public float tiempoJuegoSegundos;

        public string rutaEscena;
        public string idZona;
        public string idPuntoControl;
        public float posX;
        public float posY;

        public int vidaActual = -1;
        public int vidaMaxima = -1;
        public int resonanciaActual = -1;
        public int resonanciaMaxima = -1;

        public List<string> habilidades = new List<string>();
        public List<string> estaciones = new List<string>();
        public List<string> zonasDescubiertas = new List<string>();
        public List<CeldaExploradaJSON> celdasExploradas = new List<CeldaExploradaJSON>();

        public string notas;
    }

    [Serializable]
    public class CeldaExploradaJSON
    {
        public string idZona;
        public int x;
        public int y;
    }

    [Serializable]
    public class MetaRanura
    {
        public int indice;
        public bool existe;
        public bool integro;
        public string fechaGuardadoIso;
        public string idZona;
        public float tiempoJuegoSegundos;
        public string mensajeValidacion;
    }

    private static DatosPartidaJSON cache;
    private static int ranuraActiva = -1;

    public static int RanuraActiva
    {
        get
        {
            if (ranuraActiva < 0)
                ranuraActiva = PlayerPrefs.GetInt(PrefsRanuraActiva, 0);
            return Mathf.Clamp(ranuraActiva, 0, NumRanuras - 1);
        }
        set
        {
            ranuraActiva = Mathf.Clamp(value, 0, NumRanuras - 1);
            PlayerPrefs.SetInt(PrefsRanuraActiva, ranuraActiva);
            PlayerPrefs.Save();
            cache = null;
        }
    }

    public static string CarpetaSaves =>
        Path.Combine(Application.persistentDataPath, Carpeta);

    public static string RutaRanura(int slot)
    {
        slot = Mathf.Clamp(slot, 0, NumRanuras - 1);
        return Path.Combine(CarpetaSaves, $"slot_{slot}.json");
    }

    public static bool Existe(int slot) => File.Exists(RutaRanura(slot));

    public static DatosPartidaJSON Cargar(int slot = -1)
    {
        if (slot < 0) slot = RanuraActiva;
        string path = RutaRanura(slot);

        if (!File.Exists(path))
        {
            cache = NuevaPartida();
            return cache;
        }

        DatosPartidaJSON datos = IntegridadJSON2D.CargarConRespaldo(
            path, VersionMinSoportada, VersionActual, out string log);

        if (datos == null)
        {
            Debug.LogWarning($"Guardado slot {slot}: {log}. Se inicia partida vacía.");
            cache = NuevaPartida();
            return cache;
        }

        Normalizar(datos);
        Debug.Log($"Guardado slot {slot}: {log}");
        cache = datos;
        return cache;
    }

    public static IntegridadJSON2D.ResultadoValidacion ValidarRanura(int slot)
    {
        return IntegridadJSON2D.ValidarArchivoPartida(
            RutaRanura(slot), VersionMinSoportada, VersionActual);
    }

    public static void Guardar(DatosPartidaJSON datos, int slot = -1)
    {
        if (datos == null)
            datos = cache ?? NuevaPartida();
        if (slot < 0) slot = RanuraActiva;

        Normalizar(datos);
        datos.version = VersionActual;
        datos.fechaGuardadoIso = DateTime.UtcNow.ToString("o");

        if (!IntegridadJSON2D.ValidarCamposMinimos(datos, out string error))
        {
            Debug.LogError($"No se guarda: datos inválidos — {error}");
            return;
        }

        try
        {
            Directory.CreateDirectory(CarpetaSaves);
            string path = RutaRanura(slot);
            string json = JsonUtility.ToJson(datos, prettyPrint: true);
            IntegridadJSON2D.EscribirConIntegridad(path, json);
            cache = datos;
            Debug.Log($"Partida guardada con integridad: {path}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Error al guardar slot {slot}: {e.Message}");
        }
    }

    public static void GuardarRapido()
    {
        if (cache == null)
            cache = Cargar();
        Guardar(cache);
    }

    public static void Borrar(int slot)
    {
        string path = RutaRanura(slot);
        try
        {
            if (File.Exists(path)) File.Delete(path);
            string bak = path + IntegridadJSON2D.ExtensionBak;
            if (File.Exists(bak)) File.Delete(bak);
            string sha = path + IntegridadJSON2D.ExtensionChecksum;
            if (File.Exists(sha)) File.Delete(sha);
            if (slot == RanuraActiva)
                cache = NuevaPartida();
        }
        catch (Exception e)
        {
            Debug.LogError($"No se pudo borrar slot {slot}: {e.Message}");
        }
    }

    public static MetaRanura[] ListarRanuras()
    {
        var metas = new MetaRanura[NumRanuras];
        for (int i = 0; i < NumRanuras; i++)
        {
            metas[i] = new MetaRanura { indice = i };
            if (!Existe(i))
            {
                metas[i].mensajeValidacion = "Vacío";
                continue;
            }

            var v = ValidarRanura(i);
            metas[i].existe = v.archivoExiste;
            metas[i].integro = v.ok;
            metas[i].mensajeValidacion = v.mensaje;
            if (v.datos != null)
            {
                metas[i].fechaGuardadoIso = v.datos.fechaGuardadoIso;
                metas[i].idZona = v.datos.idZona;
                metas[i].tiempoJuegoSegundos = v.datos.tiempoJuegoSegundos;
            }
        }
        return metas;
    }

    public static DatosPartidaJSON NuevaPartida()
    {
        return new DatosPartidaJSON
        {
            version = VersionActual,
            habilidades = new List<string>(),
            estaciones = new List<string>(),
            zonasDescubiertas = new List<string>(),
            celdasExploradas = new List<CeldaExploradaJSON>()
        };
    }

    public static DatosPartidaJSON DatosEnMemoria => cache ?? Cargar();

    public static void GuardarPuntoControl(string rutaEscena, string idZona, string idPunto, Vector2 pos)
    {
        var d = DatosEnMemoria;
        d.rutaEscena = rutaEscena;
        d.idZona = idZona;
        d.idPuntoControl = idPunto;
        d.posX = pos.x;
        d.posY = pos.y;
        Guardar(d);
    }

    public static void RegistrarHabilidad(string habilidad)
    {
        var d = DatosEnMemoria;
        if (string.IsNullOrEmpty(habilidad) || d.habilidades.Contains(habilidad))
            return;
        d.habilidades.Add(habilidad);
        Guardar(d);
    }

    public static bool TieneHabilidad(string habilidad)
    {
        return DatosEnMemoria.habilidades != null &&
               DatosEnMemoria.habilidades.Contains(habilidad);
    }

    public static void GuardarEstadoJugador(int vida, int vidaMax, int resonancia, int resonanciaMax)
    {
        var d = DatosEnMemoria;
        d.vidaActual = vida;
        d.vidaMaxima = vidaMax;
        d.resonanciaActual = resonancia;
        d.resonanciaMaxima = resonanciaMax;
        Guardar(d);
    }

    public static void SumarTiempoJuego(float delta)
    {
        if (delta <= 0f) return;
        DatosEnMemoria.tiempoJuegoSegundos += delta;
    }

    public static void GuardarDesdeJugador(GameObject jugador, string rutaEscena, string idZona, string idPunto)
    {
        if (jugador == null) return;
        var d = DatosEnMemoria;
        d.rutaEscena = rutaEscena;
        d.idZona = idZona;
        d.idPuntoControl = idPunto;
        d.posX = jugador.transform.position.x;
        d.posY = jugador.transform.position.y;

        var vida = jugador.GetComponent<VidaJugador2D>();
        if (vida != null)
        {
            d.vidaActual = vida.VidaActual;
            d.vidaMaxima = vida.VidaMaxima;
        }

        var res = jugador.GetComponent<ResonanciaJugador2D>();
        if (res != null)
        {
            d.resonanciaActual = res.ResonanciaActual;
            d.resonanciaMaxima = res.ResonanciaMaxima;
        }

        var hab = jugador.GetComponent<HabilidadesExploracion2D>();
        if (hab != null)
        {
            d.habilidades.Clear();
            foreach (HabilidadExploracion2D h in Enum.GetValues(typeof(HabilidadExploracion2D)))
            {
                if (hab.Tiene(h))
                    d.habilidades.Add(h.ToString());
            }
        }

        Guardar(d);
    }

    private static void Normalizar(DatosPartidaJSON d)
    {
        if (d.habilidades == null) d.habilidades = new List<string>();
        if (d.estaciones == null) d.estaciones = new List<string>();
        if (d.zonasDescubiertas == null) d.zonasDescubiertas = new List<string>();
        if (d.celdasExploradas == null) d.celdasExploradas = new List<CeldaExploradaJSON>();
    }
}
