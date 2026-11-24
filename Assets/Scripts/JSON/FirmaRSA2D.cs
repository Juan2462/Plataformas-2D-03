using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

/// <summary>
/// Firma digital RSA-SHA256 (PKCS#1) para JSON de guardado.
/// Claves exportadas como JSON de parámetros RSA (compatible Unity / .NET Standard).
/// </summary>
public static class FirmaRSA2D
{
    public const string ExtensionFirma = ".sig";
    private const int TamanoClaveBits = 2048;

    [Serializable]
    public class ClaveRSAJson
    {
        public string modulus;
        public string exponent;
        public string d;
        public string p;
        public string q;
        public string dp;
        public string dq;
        public string inverseQ;
        public bool incluyePrivada;
    }

    public class ResultadoFirma
    {
        public bool ok;
        public bool firmaPresente;
        public bool firmaValida;
        public string mensaje;
    }

    // ------------------------------------------------------------------
    // Claves
    // ------------------------------------------------------------------

    public static void GenerarParClaves(out string privadaJson, out string publicaJson)
    {
        using (RSA rsa = RSA.Create(TamanoClaveBits))
        {
            RSAParameters full = rsa.ExportParameters(includePrivateParameters: true);
            RSAParameters pub = rsa.ExportParameters(includePrivateParameters: false);
            privadaJson = JsonUtility.ToJson(ToClave(full, true), true);
            publicaJson = JsonUtility.ToJson(ToClave(pub, false), true);
        }
    }

    public static void GenerarParClavesArchivos(string carpeta)
    {
        if (string.IsNullOrEmpty(carpeta))
            carpeta = Application.persistentDataPath;

        Directory.CreateDirectory(carpeta);
        GenerarParClaves(out string priv, out string pub);
        File.WriteAllText(Path.Combine(carpeta, "rsa_private.json"), priv, Encoding.UTF8);
        File.WriteAllText(Path.Combine(carpeta, "rsa_public.json"), pub, Encoding.UTF8);
        Debug.Log($"Claves RSA en {carpeta}. NO distribuyas rsa_private.json en el build de jugadores.");
    }

    private static ClaveRSAJson ToClave(RSAParameters p, bool privada)
    {
        var c = new ClaveRSAJson
        {
            modulus = B64(p.Modulus),
            exponent = B64(p.Exponent),
            incluyePrivada = privada
        };
        if (privada)
        {
            c.d = B64(p.D);
            c.p = B64(p.P);
            c.q = B64(p.Q);
            c.dp = B64(p.DP);
            c.dq = B64(p.DQ);
            c.inverseQ = B64(p.InverseQ);
        }
        return c;
    }

    private static RSAParameters FromClave(ClaveRSAJson c)
    {
        if (c == null || string.IsNullOrEmpty(c.modulus) || string.IsNullOrEmpty(c.exponent))
            throw new ArgumentException("Clave RSA incompleta");

        var p = new RSAParameters
        {
            Modulus = FromB64(c.modulus),
            Exponent = FromB64(c.exponent)
        };
        if (c.incluyePrivada)
        {
            p.D = FromB64(c.d);
            p.P = FromB64(c.p);
            p.Q = FromB64(c.q);
            p.DP = FromB64(c.dp);
            p.DQ = FromB64(c.dq);
            p.InverseQ = FromB64(c.inverseQ);
        }
        return p;
    }

    private static string B64(byte[] data) =>
        data == null ? null : Convert.ToBase64String(data);

    private static byte[] FromB64(string s) =>
        string.IsNullOrEmpty(s) ? null : Convert.FromBase64String(s);

    private static RSA CargarRSA(string claveJson, bool necesitaPrivada)
    {
        var c = JsonUtility.FromJson<ClaveRSAJson>(claveJson);
        if (c == null)
            throw new InvalidOperationException("No se pudo parsear la clave RSA.");
        if (necesitaPrivada && !c.incluyePrivada)
            throw new InvalidOperationException("La clave no incluye parámetros privados.");

        RSA rsa = RSA.Create();
        rsa.ImportParameters(FromClave(c));
        return rsa;
    }

    // ------------------------------------------------------------------
    // Firmar / verificar
    // ------------------------------------------------------------------

    public static byte[] FirmarDatos(byte[] datos, string privadaJson)
    {
        if (datos == null) throw new ArgumentNullException(nameof(datos));
        using (RSA rsa = CargarRSA(privadaJson, necesitaPrivada: true))
        {
            return rsa.SignData(datos, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        }
    }

    public static string FirmarTextoBase64(string contenido, string privadaJson)
    {
        byte[] datos = Encoding.UTF8.GetBytes(contenido ?? string.Empty);
        return Convert.ToBase64String(FirmarDatos(datos, privadaJson));
    }

    public static bool VerificarDatos(byte[] datos, byte[] firma, string publicaJson)
    {
        if (datos == null || firma == null || string.IsNullOrEmpty(publicaJson))
            return false;
        try
        {
            using (RSA rsa = CargarRSA(publicaJson, necesitaPrivada: false))
            {
                return rsa.VerifyData(datos, firma, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Verificación RSA: " + e.Message);
            return false;
        }
    }

    public static bool VerificarTextoBase64(string contenido, string firmaBase64, string publicaJson)
    {
        if (string.IsNullOrEmpty(firmaBase64)) return false;
        try
        {
            byte[] datos = Encoding.UTF8.GetBytes(contenido ?? string.Empty);
            byte[] firma = Convert.FromBase64String(firmaBase64.Trim());
            return VerificarDatos(datos, firma, publicaJson);
        }
        catch
        {
            return false;
        }
    }

    public static void EscribirFirmaArchivo(string rutaJson, string contenidoJson, string privadaJson)
    {
        string firmaB64 = FirmarTextoBase64(contenidoJson, privadaJson);
        string rutaSig = rutaJson + ExtensionFirma;
        string temp = rutaSig + ".tmp";
        File.WriteAllText(temp, firmaB64, Encoding.UTF8);
        if (File.Exists(rutaSig))
            File.Delete(rutaSig);
        File.Move(temp, rutaSig);
    }

    public static ResultadoFirma VerificarArchivo(string rutaJson, string publicaJson)
    {
        var r = new ResultadoFirma();
        if (!File.Exists(rutaJson))
        {
            r.mensaje = "JSON no existe.";
            return r;
        }

        string rutaSig = rutaJson + ExtensionFirma;
        if (!File.Exists(rutaSig))
        {
            r.firmaPresente = false;
            r.mensaje = "Sin archivo .sig";
            return r;
        }

        r.firmaPresente = true;
        try
        {
            string json = File.ReadAllText(rutaJson, Encoding.UTF8);
            string firmaB64 = File.ReadAllText(rutaSig, Encoding.UTF8);
            r.firmaValida = VerificarTextoBase64(json, firmaB64, publicaJson);
            r.ok = r.firmaValida;
            r.mensaje = r.firmaValida ? "Firma RSA válida" : "Firma RSA INVÁLIDA";
        }
        catch (Exception e)
        {
            r.mensaje = "Error al verificar: " + e.Message;
        }
        return r;
    }
}
