using System.IO;
using UnityEngine;

/// <summary>
/// Servicio de firma RSA. Clave pública en build; privada solo en desarrollo.
/// </summary>
public class ServicioFirmaRSA2D : MonoBehaviour
{
    public static ServicioFirmaRSA2D Instance { get; private set; }

    [Header("Claves (JSON de parámetros RSA)")]
    [SerializeField] private TextAsset clavePublicaJson;
    [SerializeField] private TextAsset clavePrivadaJson;

    [Header("Política")]
    [SerializeField] private bool exigirFirmaEnCarga = true;
    [SerializeField] private bool firmarAlGuardar = true;

    public bool ExigirFirmaEnCarga => exigirFirmaEnCarga;
    public bool PuedeFirmar => firmarAlGuardar && !string.IsNullOrEmpty(Privada);
    public string Publica => clavePublicaJson != null ? clavePublicaJson.text : null;
    public string Privada => clavePrivadaJson != null ? clavePrivadaJson.text : null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public FirmaRSA2D.ResultadoFirma VerificarRuta(string rutaJson)
    {
        if (string.IsNullOrEmpty(Publica))
            return new FirmaRSA2D.ResultadoFirma { mensaje = "Sin clave pública." };
        return FirmaRSA2D.VerificarArchivo(rutaJson, Publica);
    }

    public void FirmarRuta(string rutaJson, string contenidoJson)
    {
        if (!PuedeFirmar)
        {
            Debug.LogWarning("No se firma: falta privada o firmarAlGuardar=false.");
            return;
        }
        FirmaRSA2D.EscribirFirmaArchivo(rutaJson, contenidoJson, Privada);
    }

#if UNITY_EDITOR
    [ContextMenu("Generar par de claves")]
    private void GenerarClavesContext()
    {
        string carpeta = Path.Combine(Application.persistentDataPath, "rsa_keys");
        FirmaRSA2D.GenerarParClavesArchivos(carpeta);
        UnityEditor.EditorUtility.RevealInFinder(carpeta);
    }
#endif
}
