#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class RSAFirmaUtilidadEditor
{
    private const string Menu = "Las Ruinas del Eco/RSA/";

    [MenuItem(Menu + "Generar par de claves")]
    public static void GenerarClaves()
    {
        string carpeta = Path.Combine(Application.persistentDataPath, "rsa_keys");
        FirmaRSA2D.GenerarParClavesArchivos(carpeta);
        EditorUtility.RevealInFinder(carpeta);
        EditorUtility.DisplayDialog(
            "RSA",
            "Generado:\n• rsa_public.json → cópialo a Assets/Resources/\n• rsa_private.json → NO lo incluyas en builds de jugadores\n\n" + carpeta,
            "OK");
    }

    [MenuItem(Menu + "Firmar slot_0.json")]
    public static void FirmarSlot0()
    {
        string privPath = Path.Combine(Application.persistentDataPath, "rsa_keys", "rsa_private.json");
        string slot = Path.Combine(Application.persistentDataPath, "saves", "slot_0.json");
        if (!File.Exists(privPath))
        {
            EditorUtility.DisplayDialog("RSA", "Falta rsa_private.json. Genera claves antes.", "OK");
            return;
        }
        if (!File.Exists(slot))
        {
            EditorUtility.DisplayDialog("RSA", "Falta saves/slot_0.json.", "OK");
            return;
        }
        FirmaRSA2D.EscribirFirmaArchivo(slot, File.ReadAllText(slot), File.ReadAllText(privPath));
        EditorUtility.DisplayDialog("RSA", "Firmado: slot_0.json.sig", "OK");
    }
}
#endif
