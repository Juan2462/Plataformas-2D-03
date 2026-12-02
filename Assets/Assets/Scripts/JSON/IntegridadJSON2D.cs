using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

/// <summary>
/// Validación de integridad para archivos JSON de guardado.
/// - Hash SHA256 del contenido útil
/// - Comprobación de versión
/// - Detección de JSON corrupto / truncado
/// - Copia .bak de respaldo
/// </summary>
public static class IntegridadJSON2D
{
    public const string ExtensionBak = ".bak";
    public const string ExtensionChecksum = ".sha256";

    /// <summary>Resultado de validar un archivo de partida.</summary>
    public class ResultadoValidacion
    {
        public bool ok;
        public bool archivoExiste;
        public bool jsonParseable;
        public bool versionSoportada;
        public bool checksumValido;
        public bool camposMinimosOk;
        public string mensaje;
        public GuardadoJSON2D.DatosPartidaJSON datos;
    }

    public static string CalcularSha256(string contenido)
    {
        if (contenido == null)
            contenido = string.Empty;
        using (var sha = SHA256.Create())
        {
            byte[] bytes = Encoding.UTF8.GetBytes(contenido);
            byte[] hash = sha.ComputeHash(bytes);
            var sb = new StringBuilder(hash.Length * 2);
            for (int i = 0; i < hash.Length; i++)
                sb.Append(hash[i].ToString("x2"));
            return sb.ToString();
        }
    }

    public static void EscribirConIntegridad(string rutaJson, string jsonPretty)
    {
        if (string.IsNullOrEmpty(rutaJson))
            throw new ArgumentException("rutaJson");

        string dir = Path.GetDirectoryName(rutaJson);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        // Backup del anterior si existe
        if (File.Exists(rutaJson))
        {
            string bak = rutaJson + ExtensionBak;
            try
            {
                File.Copy(rutaJson, bak, overwrite: true);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"No se pudo crear backup: {e.Message}");
            }
        }

        string temp = rutaJson + ".tmp";
        File.WriteAllText(temp, jsonPretty ?? string.Empty, Encoding.UTF8);

        string hash = CalcularSha256(jsonPretty ?? string.Empty);
        string rutaHash = rutaJson + ExtensionChecksum;
        File.WriteAllText(rutaHash + ".tmp", hash, Encoding.UTF8);

        // Replace atómico del json
        if (File.Exists(rutaJson))
            File.Delete(rutaJson);
        File.Move(temp, rutaJson);

        string hashTmp = rutaHash + ".tmp";
        if (File.Exists(rutaHash))
            File.Delete(rutaHash);
        File.Move(hashTmp, rutaHash);
    }

    public static ResultadoValidacion ValidarArchivoPartida(string rutaJson, int versionMin, int versionMax)
    {
        var r = new ResultadoValidacion();

        if (string.IsNullOrEmpty(rutaJson) || !File.Exists(rutaJson))
        {
            r.mensaje = "Archivo no existe.";
            return r;
        }

        r.archivoExiste = true;
        string json;
        try
        {
            json = File.ReadAllText(rutaJson, Encoding.UTF8);
        }
        catch (Exception e)
        {
            r.mensaje = "No se pudo leer: " + e.Message;
            return r;
        }

        if (string.IsNullOrWhiteSpace(json))
        {
            r.mensaje = "Archivo vacío.";
            return r;
        }

        // Checksum opcional pero recomendado
        string rutaHash = rutaJson + ExtensionChecksum;
        if (File.Exists(rutaHash))
        {
            try
            {
                string esperado = File.ReadAllText(rutaHash, Encoding.UTF8).Trim();
                string actual = CalcularSha256(json);
                r.checksumValido = string.Equals(esperado, actual, StringComparison.OrdinalIgnoreCase);
                if (!r.checksumValido)
                {
                    r.mensaje = "Checksum SHA256 no coincide (archivo alterado o corrupto).";
                    // Seguimos intentando parsear por si queremos recuperar datos
                }
            }
            catch
            {
                r.checksumValido = false;
                r.mensaje = "No se pudo leer el checksum.";
            }
        }
        else
        {
            // Sin archivo de hash: no falla, pero se marca como no verificado
            r.checksumValido = true; // no bloquear saves antiguos
            r.mensaje = "Sin archivo .sha256 (omitido).";
        }

        GuardadoJSON2D.DatosPartidaJSON datos = null;
        try
        {
            datos = JsonUtility.FromJson<GuardadoJSON2D.DatosPartidaJSON>(json);
            r.jsonParseable = datos != null;
        }
        catch (Exception e)
        {
            r.jsonParseable = false;
            r.mensaje = "JSON inválido: " + e.Message;
            return r;
        }

        if (datos == null)
        {
            r.mensaje = "JsonUtility devolvió null.";
            return r;
        }

        r.datos = datos;
        r.versionSoportada = datos.version >= versionMin && datos.version <= versionMax;
        if (!r.versionSoportada)
        {
            r.mensaje = $"Versión {datos.version} fuera de rango [{versionMin}..{versionMax}].";
            return r;
        }

        r.camposMinimosOk = ValidarCamposMinimos(datos, out string errorCampos);
        if (!r.camposMinimosOk)
        {
            r.mensaje = errorCampos;
            return r;
        }

        if (r.checksumValido || !File.Exists(rutaHash))
        {
            r.ok = r.jsonParseable && r.versionSoportada && r.camposMinimosOk;
            if (r.ok && string.IsNullOrEmpty(r.mensaje))
                r.mensaje = "OK";
            else if (r.ok)
                r.mensaje = "OK (" + r.mensaje + ")";
        }
        else
        {
            r.ok = false;
            // mensaje ya tiene checksum
        }

        return r;
    }

    public static bool ValidarCamposMinimos(GuardadoJSON2D.DatosPartidaJSON d, out string error)
    {
        error = null;
        if (d == null)
        {
            error = "Datos null.";
            return false;
        }

        if (d.habilidades == null || d.estaciones == null ||
            d.zonasDescubiertas == null || d.celdasExploradas == null)
        {
            // Listas null se pueden normalizar; no es corrupción grave
        }

        if (float.IsNaN(d.posX) || float.IsNaN(d.posY) ||
            float.IsInfinity(d.posX) || float.IsInfinity(d.posY))
        {
            error = "Posición inválida (NaN/Infinity).";
            return false;
        }

        if (d.tiempoJuegoSegundos < 0f || float.IsNaN(d.tiempoJuegoSegundos))
        {
            error = "tiempoJuegoSegundos inválido.";
            return false;
        }

        if (d.vidaMaxima != -1 && d.vidaMaxima < 0)
        {
            error = "vidaMaxima inválida.";
            return false;
        }

        if (d.vidaActual != -1 && d.vidaMaxima != -1 && d.vidaActual > d.vidaMaxima + 10)
        {
            // margen por si hay buffs; todavía sospechoso
            error = "vidaActual inconsistente con vidaMaxima.";
            return false;
        }

        if (d.resonanciaMaxima != -1 && d.resonanciaMaxima < 0)
        {
            error = "resonanciaMaxima inválida.";
            return false;
        }

        return true;
    }

    /// <summary>
    /// Intenta cargar: principal → si falla, .bak → si falla, nueva partida.
    /// </summary>
    public static GuardadoJSON2D.DatosPartidaJSON CargarConRespaldo(
        string rutaJson,
        int versionMin,
        int versionMax,
        out string log)
    {
        var principal = ValidarArchivoPartida(rutaJson, versionMin, versionMax);
        if (principal.ok && principal.datos != null)
        {
            log = "Cargado slot principal: " + principal.mensaje;
            return principal.datos;
        }

        string bak = rutaJson + ExtensionBak;
        if (File.Exists(bak))
        {
            var respaldo = ValidarArchivoPartida(bak, versionMin, versionMax);
            if (respaldo.ok && respaldo.datos != null)
            {
                log = "Principal inválido (" + principal.mensaje + "). Recuperado desde .bak.";
                // Restaurar bak sobre principal
                try
                {
                    File.Copy(bak, rutaJson, overwrite: true);
                    string bakHash = bak + ExtensionChecksum;
                    string mainHash = rutaJson + ExtensionChecksum;
                    if (File.Exists(bakHash))
                        File.Copy(bakHash, mainHash, overwrite: true);
                }
                catch (Exception e)
                {
                    log += " (no se pudo restaurar archivo: " + e.Message + ")";
                }
                return respaldo.datos;
            }
            log = "Principal: " + principal.mensaje + " | Backup: " + respaldo.mensaje;
        }
        else
        {
            log = "Principal inválido y no hay .bak: " + principal.mensaje;
        }

        return null;
    }
}