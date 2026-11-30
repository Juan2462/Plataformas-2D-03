using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pool de proyectiles (hechizos del jugador, disparos enemigos, etc.).
/// Un pool por prefab; Acquire/Release sin Instantiate/Destroy en combate.
///
/// Uso:
///   PoolProyectiles2D.Instancia.Spawn&lt;HechizoProyectil2D&gt;(prefab, pos, rot);
///   // el propio proyectil llama a Release al impactar o al caducar
/// </summary>
[DisallowMultipleComponent]
public sealed class PoolProyectiles2D : MonoBehaviour
{
    public static PoolProyectiles2D Instancia { get; private set; }

    [Header("Defaults")]
    [SerializeField, Min(0)] private int prewarmPorDefecto = 6;
    [SerializeField, Min(1)] private int maxActivosPorDefecto = 32;

    private Transform contenedor;
    private readonly Dictionary<int, PoolEntrada> pools = new Dictionary<int, PoolEntrada>();

    private sealed class PoolEntrada
    {
        public GameObject Prefab;
        public readonly Queue<GameObject> Libres = new Queue<GameObject>();
        public int MaxActivos;
        public int Activos;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Asegurar()
    {
        if (Instancia != null)
            return;
        if (FindFirstObjectByType<PoolProyectiles2D>() != null)
            return;
        new GameObject("Pool Proyectiles").AddComponent<PoolProyectiles2D>();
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
        contenedor = new GameObject("Instancias").transform;
        contenedor.SetParent(transform, false);
    }

    private void OnDestroy()
    {
        if (Instancia == this)
            Instancia = null;
    }

    /// <summary>Precrea instancias de un prefab (llamar desde Start de spawner si quieres).</summary>
    public void Precalentar(GameObject prefab, int cantidad = -1, int maxActivos = -1)
    {
        if (prefab == null)
            return;

        PoolEntrada pool = ObtenerOCrear(prefab, maxActivos);
        int n = cantidad >= 0 ? cantidad : prewarmPorDefecto;
        for (int i = 0; i < n; i++)
        {
            if (pool.Libres.Count + pool.Activos >= pool.MaxActivos)
                break;
            pool.Libres.Enqueue(Crear(prefab));
        }
    }

    public T Spawn<T>(GameObject prefab, Vector3 posicion, Quaternion rotacion)
        where T : Component
    {
        GameObject go = Spawn(prefab, posicion, rotacion);
        if (go == null)
            return null;
        return go.GetComponent<T>();
    }

    public GameObject Spawn(GameObject prefab, Vector3 posicion, Quaternion rotacion)
    {
        if (prefab == null)
            return null;

        PoolEntrada pool = ObtenerOCrear(prefab, -1);
        GameObject go;

        if (pool.Libres.Count > 0)
        {
            go = pool.Libres.Dequeue();
        }
        else if (pool.Activos < pool.MaxActivos)
        {
            go = Crear(prefab);
        }
        else
        {
            // Saturado: no spawnea (evita spam de proyectiles)
            return null;
        }

        Transform t = go.transform;
        t.SetParent(null, false); // libres en el mundo; física más predecible
        t.SetPositionAndRotation(posicion, rotacion);
        go.SetActive(true);
        pool.Activos++;

        var poolable = go.GetComponent<IPoolableProyectil2D>();
        poolable?.AlSalirDelPool(this, prefab);

        return go;
    }

    public void Release(GameObject go, GameObject prefabOrigen)
    {
        if (go == null || prefabOrigen == null)
            return;

        int id = prefabOrigen.GetInstanceID();
        if (!pools.TryGetValue(id, out PoolEntrada pool))
        {
            Destroy(go);
            return;
        }

        var poolable = go.GetComponent<IPoolableProyectil2D>();
        poolable?.AlVolverAlPool();

        Rigidbody2D rb = go.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        go.SetActive(false);
        go.transform.SetParent(contenedor, false);
        pool.Activos = Mathf.Max(0, pool.Activos - 1);

        if (pool.Libres.Count < pool.MaxActivos)
            pool.Libres.Enqueue(go);
        else
            Destroy(go);
    }

    private PoolEntrada ObtenerOCrear(GameObject prefab, int maxActivos)
    {
        int id = prefab.GetInstanceID();
        if (pools.TryGetValue(id, out PoolEntrada pool))
            return pool;

        pool = new PoolEntrada
        {
            Prefab = prefab,
            MaxActivos = maxActivos > 0 ? maxActivos : maxActivosPorDefecto
        };
        pools[id] = pool;
        return pool;
    }

    private GameObject Crear(GameObject prefab)
    {
        GameObject go = Instantiate(prefab, contenedor);
        go.name = prefab.name + " (pool)";
        go.SetActive(false);
        return go;
    }
}

/// <summary>
/// Contrato opcional: el proyectil recibe callbacks de pool y debe
/// llamar a <see cref="PoolProyectiles2D.Release"/> al terminar.
/// </summary>
public interface IPoolableProyectil2D
{
    void AlSalirDelPool(PoolProyectiles2D pool, GameObject prefabOrigen);
    void AlVolverAlPool();
}
