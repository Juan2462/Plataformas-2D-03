using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Overrides de input en JSON con checksum SHA256.
/// </summary>
public static class GuardadoInputJSON2D
{
    private const string NombreArchivo = "input_overrides.json";
    private const string PrefsBackup = "RuinasEco_InputOverrides";

    public static string RutaArchivo =>
        Path.Combine(Application.persistentDataPath, NombreArchivo);

    public static void Guardar(InputActionAsset asset)
    {
        if (asset == null) return;
        string json = asset.SaveBindingOverridesAsJson();
        try
        {
            IntegridadJSON2D.EscribirConIntegridad(RutaArchivo, json);
            PlayerPrefs.SetString(PrefsBackup, json);
            PlayerPrefs.Save();
        }
        catch (Exception e)
        {
            Debug.LogError($"No se pudo guardar input JSON: {e.Message}");
        }
    }

    public static void Cargar(InputActionAsset asset)
    {
        if (asset == null) return;

        string json = null;
        string path = RutaArchivo;

        if (File.Exists(path))
        {
            // Validar checksum si existe
            string hashPath = path + IntegridadJSON2D.ExtensionChecksum;
            try
            {
                json = File.ReadAllText(path);
                if (File.Exists(hashPath))
                {
                    string esperado = File.ReadAllText(hashPath).Trim();
                    string actual = IntegridadJSON2D.CalcularSha256(json);
                    if (!string.Equals(esperado, actual, StringComparison.OrdinalIgnoreCase))
                    {
                        Debug.LogWarning("input_overrides.json: checksum inválido, se prueba .bak");
                        string bak = path + IntegridadJSON2D.ExtensionBak;
                        if (File.Exists(bak))
                            json = File.ReadAllText(bak);
                        else
                            json = null;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning(e.Message);
                json = null;
            }
        }

        if (string.IsNullOrEmpty(json) && PlayerPrefs.HasKey(PrefsBackup))
            json = PlayerPrefs.GetString(PrefsBackup);

        if (string.IsNullOrEmpty(json))
            return;

        try
        {
            asset.LoadBindingOverridesFromJson(json);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Overrides de input inválidos: {e.Message}");
        }
    }

    public static void Borrar(InputActionAsset asset)
    {
        if (asset != null)
            asset.RemoveAllBindingOverrides();
        try
        {
            if (File.Exists(RutaArchivo)) File.Delete(RutaArchivo);
            string bak = RutaArchivo + IntegridadJSON2D.ExtensionBak;
            string sha = RutaArchivo + IntegridadJSON2D.ExtensionChecksum;
            if (File.Exists(bak)) File.Delete(bak);
            if (File.Exists(sha)) File.Delete(sha);
        }
        catch { }
        PlayerPrefs.DeleteKey(PrefsBackup);
        PlayerPrefs.Save();
    }
}
