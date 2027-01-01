using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class GestorEscenasBosque2D : MonoBehaviour
{
    public static GestorEscenasBosque2D Instancia { get; private set; }

    [Header("Referencias persistentes (opcional si van en DontDestroyOnLoad)")]
    [SerializeField] private Jugador2D jugador;

    private string entradaPendiente;
    private bool cargandoEscena;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        if (jugador == null)
            jugador = FindFirstObjectByType<Jugador2D>();

        if (jugador != null)
            DontDestroyOnLoad(jugador.transform.root.gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnEscenaCargada;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnEscenaCargada;
    }

    public void CambiarSala(string nombreEscena, string idEntradaDestino)
    {
        if (cargandoEscena || string.IsNullOrWhiteSpace(nombreEscena))
            return;

        entradaPendiente = idEntradaDestino;
        StartCoroutine(CargarEscenaAsync(nombreEscena));
    }

    private IEnumerator CargarEscenaAsync(string nombreEscena)
    {
        cargandoEscena = true;
        Time.timeScale = 1f;

        AsyncOperation op = SceneManager.LoadSceneAsync(nombreEscena);
        while (op != null && !op.isDone)
            yield return null;

        cargandoEscena = false;
    }

    private void OnEscenaCargada(Scene escena, LoadSceneMode modo)
    {
        if (jugador == null)
            jugador = FindFirstObjectByType<Jugador2D>();

        if (jugador == null)
            return;

        jugador.RestablecerEstadoParaReaparicion();

        PuntoEntradaSala2D[] puntos = FindObjectsByType<PuntoEntradaSala2D>(FindObjectsSortMode.None);
        PuntoEntradaSala2D elegido = null;

        foreach (PuntoEntradaSala2D p in puntos)
        {
            if (p.IdEntrada == entradaPendiente)
            {
                elegido = p;
                break;
            }
        }

        if (elegido == null && puntos.Length > 0)
            elegido = puntos[0];

        if (elegido != null)
            jugador.transform.position = elegido.transform.position;
    }
}
