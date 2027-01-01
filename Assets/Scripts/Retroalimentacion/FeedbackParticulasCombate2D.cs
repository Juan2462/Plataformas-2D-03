using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawner de partículas de combate con pool CFXR.
/// Colócalo en un objeto de la escena (o se crea solo).
///
/// Prefabs recomendados:
/// - Daño recibido:  CFXR Hit A (Red) / DEMO/Impacto-rojo
/// - Golpe espada:   CFXR4 Sword Hit PLAIN (Cross)
/// - Descarga:    
/// Asigna y spawnea partículas CFXR de combate.
/// Colócalo en un objeto de la escena (o se crea solo la primera vez).
///
/// Prefabs recomendados del proyecto:
/// - Daño recibido:  Assets/JMO Assets/.../Impacts/CFXR Hit A (Red).prefab
///                   o Assets/DEMO/Prefabs/Efectos/Impacto-rojo.prefab
/// - Golpe espada:   .../Sword Trails/Plain/CFXR4 Sword Hit PLAIN (Cross).prefab
/// - Descarga:       .../Impacts/CFXR2 Ground Hit.prefab
///                   o Assets/DEMO/Prefabs/Efectos/Golpe-al-suelo.prefab
/// </summary>
[DisallowMultipleComponent]
public sealed class FeedbackParticulasCombate2D : MonoBehaviour
{
    public static FeedbackParticulasCombate2D Instancia { get; private set; }

    [Header("Prefabs CFXR / Demo")]
    [SerializeField] private GameObject prefabDanioRecibido;
    [SerializeField] private GameObject prefabGolpeInfligido;
    [SerializeField] private GameObject prefabGolpeFuerte;
    [SerializeField] private GameObject prefabDescargaPresion;

    [Header("Pool")]
    [SerializeField, Min(0)] private int prewarmPorPrefab = 4;
    [SerializeField, Min(1)] private int maxActivosPorPrefab = 16;
    [SerializeField, Min(0.25f)] private float tiempoMaxVida = 3f;

    [Header("Escalas")]
    [SerializeField] private float escalaDanioRecibido = 0.85f;
    [SerializeField] private float escalaGolpe = 0.9f;
    [SerializeField] private float escalaDescarga = 1.15f;
    [SerializeField] private bool silenciarSiFaltaPrefab = true;

    private Transform contenedor;
    private readonly Dictionary<int, PoolParticulasCFXR2D> pools =
        new Dictionary<int, PoolParticulasCFXR2D>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AsegurarInstancia()
    {
        if (Instancia != null)
            return;

        FeedbackParticulasCombate2D existente = FindFirstObjectByType<FeedbackParticulasCombate2D>();
        if (existente != null)
            return;

        GameObject go = new GameObject("Feedback Partículas Combate");
        go.AddComponent<FeedbackParticulasCombate2D>();
    }

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        contenedor = new GameObject("Pool CFXR").transform;
        contenedor.SetParent(transform, false);

        Precalentar(prefabDanioRecibido);
        Precalentar(prefabGolpeInfligido);
        Precalentar(prefabGolpeFuerte);
        Precalentar(prefabDescargaPresion);
    }

    private void OnDestroy()
    {
        foreach (var kv in pools)
            kv.Value.Clear();
        pools.Clear();

        if (Instancia == this)
            Instancia = null;
    }

    public void ConfigurarPrefabs(
        GameObject danioRecibido,
        GameObject golpe = null,
        GameObject golpeFuerte = null,
        GameObject descarga = null)
    {
        if (danioRecibido != null) prefabDanioRecibido = danioRecibido;
        if (golpe != null) prefabGolpeInfligido = golpe;
        if (golpeFuerte != null) prefabGolpeFuerte = golpeFuerte;
        if (descarga != null) prefabDescargaPresion = descarga;

        Precalentar(prefabDanioRecibido);
        Precalentar(prefabGolpeInfligido);
        Precalentar(prefabGolpeFuerte);
        Precalentar(prefabDescargaPresion);
    }

    public void ReproducirDanioRecibido(Vector3 posicion)
    {
        Spawn(prefabDanioRecibido, posicion, escalaDanioRecibido);
    }

    public void ReproducirGolpeInfligido(Vector3 posicion, bool fuerte = false)
    {
        GameObject prefab = fuerte && prefabGolpeFuerte != null
            ? prefabGolpeFuerte
            : prefabGolpeInfligido;
        Spawn(prefab, posicion, escalaGolpe);
    }

    public void ReproducirDescargaPresion(Vector3 posicion)
    {
        Spawn(prefabDescargaPresion, posicion, escalaDescarga);
    }

    private void Spawn(GameObject prefab, Vector3 posicion, float escala)
    {
        if (prefab == null)
        {
            if (!silenciarSiFaltaPrefab)
                Debug.LogWarning("FeedbackParticulasCombate2D: falta un prefab CFXR.", this);
            return;
        }

        if (InterfazJuego2D.ReducirDestellos)
            escala *= 0.65f;

        PoolParticulasCFXR2D pool = ObtenerPool(prefab);
        pool.Spawn(posicion, escala);
    }

    private void Precalentar(GameObject prefab)
    {
        if (prefab == null)
            return;
        ObtenerPool(prefab);
    }

    private PoolParticulasCFXR2D ObtenerPool(GameObject prefab)
    {
        int id = prefab.GetInstanceID();
        if (pools.TryGetValue(id, out PoolParticulasCFXR2D pool))
            return pool;

        pool = new PoolParticulasCFXR2D(
            prefab,
            contenedor,
            prewarm: prewarmPorPrefab,
            maxActivos: maxActivosPorPrefab,
            tiempoMaxVida: tiempoMaxVida);

        pools[id] = pool;
        return pool;
    }
}