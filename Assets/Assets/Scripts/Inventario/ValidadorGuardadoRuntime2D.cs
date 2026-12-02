using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Valida el guardado actual (PlayerPrefs) y escribe el informe en consola.
/// Menú editor: Ruinas del Eco → Validar integridad del guardado
/// En runtime: añade el componente y llama ValidarAhora() o marca validarAlIniciar.
/// </summary>
public sealed class ValidadorGuardadoRuntime2D : MonoBehaviour
{
    [SerializeField] private bool validarAlIniciar = true;
    [SerializeField] private bool logSoloSiHayErrores = false;

    private void Start()
    {
        if (validarAlIniciar)
            ValidarAhora();
    }

    [ContextMenu("Validar integridad del guardado")]
    public void ValidarAhora()
    {
        InformeIntegridadGuardado2D informe = ValidacionGuardado2D.ValidarProgresoEnPlayerPrefs();
        if (logSoloSiHayErrores && informe.EsValido && informe.Advertencias.Count == 0)
            return;

        if (informe.EsValido)
            Debug.Log(informe.ToString(), this);
        else
            Debug.LogError(informe.ToString(), this);
    }

#if UNITY_EDITOR
    [MenuItem("Ruinas del Eco/Validar integridad del guardado")]
    private static void MenuValidar()
    {
        InformeIntegridadGuardado2D informe = ValidacionGuardado2D.ValidarProgresoEnPlayerPrefs();
        if (informe.EsValido)
            Debug.Log(informe.ToString());
        else
            Debug.LogError(informe.ToString());

        EditorUtility.DisplayDialog(
            "Integridad del guardado",
            informe.EsValido
                ? "OK\n" + string.Join("\n", informe.Advertencias)
                : "FALLIDA\n" + string.Join("\n", informe.Errores),
            "Cerrar");
    }
#endif
}
