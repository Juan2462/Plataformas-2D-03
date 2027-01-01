using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// Utilidades de serialización JSON más seguras que usar JsonUtility a pelo:
/// - Sobre con versión y tipo
/// - Validación post-carga
/// - Listas nunca null
/// - Try* sin excepciones no controladas
/// - Hash opcional simple para detectar corrupción básica
/// </summary>
public static class SerializacionJson2D
{
    public const int VersionSobreActual = 1;

    [Serializable]
    public class SobreJson2D
    {
        public int versionSobre = VersionSobreActual;
        public string tipo;
        public int versionDatos;
        public string payload;
        public string checksum;
        public long guardadoUtcTicks;
    }

    public static string AJson<T>(T datos, bool pretty = false)
    {
        if (datos == null)
            return "{}";
        return JsonUtility.ToJson(datos, pretty);
    }

    public static bool IntentarDesdeJson<T>(string json, out T resultado) where T : class, new()
    {
        resultado = null;
        if (string.IsNullOrWhiteSpace(json))
            return false;

        try
        {
            T datos = JsonUtility.FromJson<T>(json);
            if (datos == null)
                return false;
            resultado = datos;
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning("SerializacionJson2D: fallo al deserializar " + typeof(T).Name + ": " + e.Message);
            return false;
        }
    }

    /// <summary>
    /// Empaqueta datos en un sobre versionado (tipo + versionDatos + checksum).
    /// </summary>
    public static string Empaquetar<T>(T datos, string tipo, int versionDatos, bool incluirChecksum = true)
    {
        string payload = AJson(datos, pretty: false);
        var sobre = new SobreJson2D
        {
            versionSobre = VersionSobreActual,
            tipo = tipo ?? typeof(T).Name,
            versionDatos = versionDatos,
            payload = payload,
            guardadoUtcTicks = DateTime.UtcNow.Ticks,
            checksum = incluirChecksum ? CalcularChecksum(payload) : null
        };
        return JsonUtility.ToJson(sobre);
    }

    /// <summary>
    /// Desempaqueta y valida tipo, versión de sobre y checksum.
    /// </summary>
    public static bool IntentarDesempaquetar<T>(
        string jsonSobre,
        string tipoEsperado,
        int versionDatosMin,
        int versionDatosMax,
        out T datos,
        out int versionDatos) where T : class, new()
    {
        datos = null;
        versionDatos = 0;

        if (!IntentarDesdeJson(jsonSobre, out SobreJson2D sobre) || sobre == null)
            return false;

        if (sobre.versionSobre != VersionSobreActual)
        {
            Debug.LogWarning("SerializacionJson2D: versionSobre no soportada (" + sobre.versionSobre + ").");
            return false;
        }

        if (!string.IsNullOrEmpty(tipoEsperado) &&
            !string.Equals(sobre.tipo, tipoEsperado, StringComparison.Ordinal))
        {
            Debug.LogWarning("SerializacionJson2D: tipo inesperado '" + sobre.tipo + "' (se esperaba '" + tipoEsperado + "').");
            return false;
        }

        if (sobre.versionDatos < versionDatosMin || sobre.versionDatos > versionDatosMax)
        {
            Debug.LogWarning("SerializacionJson2D: versionDatos fuera de rango: " + sobre.versionDatos);
            return false;
        }

        if (!string.IsNullOrEmpty(sobre.checksum))
        {
            string calc = CalcularChecksum(sobre.payload ?? string.Empty);
            if (!string.Equals(calc, sobre.checksum, StringComparison.Ordinal))
            {
                Debug.LogWarning("SerializacionJson2D: checksum inválido (datos posiblemente corruptos).");
                return false;
            }
        }

        if (!IntentarDesdeJson(sobre.payload, out datos) || datos == null)
            return false;

        versionDatos = sobre.versionDatos;
        return true;
    }

    /// <summary>Checksum FNV-1a 32-bit en hex (ligero, no criptográfico).</summary>
    public static string CalcularChecksum(string texto)
    {
        unchecked
        {
            uint hash = 2166136261u;
            if (!string.IsNullOrEmpty(texto))
            {
                for (int i = 0; i < texto.Length; i++)
                {
                    hash ^= texto[i];
                    hash *= 16777619u;
                }
            }
            return hash.ToString("X8");
        }
    }

    public static List<T> ListaSegura<T>(List<T> lista)
    {
        return lista ?? new List<T>();
    }

    public static void GuardarPlayerPrefs(string clave, string json)
    {
        if (string.IsNullOrWhiteSpace(clave))
            return;
        PlayerPrefs.SetString(clave, json ?? string.Empty);
        PlayerPrefs.Save();
    }

    public static bool IntentarLeerPlayerPrefs(string clave, out string json)
    {
        json = null;
        if (string.IsNullOrWhiteSpace(clave) || !PlayerPrefs.HasKey(clave))
            return false;
        json = PlayerPrefs.GetString(clave, string.Empty);
        return !string.IsNullOrWhiteSpace(json);
    }

    public static void EliminarPlayerPrefs(string clave)
    {
        if (!string.IsNullOrWhiteSpace(clave) && PlayerPrefs.HasKey(clave))
            PlayerPrefs.DeleteKey(clave);
    }
}
