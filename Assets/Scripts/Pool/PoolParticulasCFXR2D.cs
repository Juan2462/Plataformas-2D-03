using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pool de efectos CFXR / ParticleSystem one-shot.
/// Reutiliza instancias en lugar de Instantiate/Destroy por golpe.
///
/// Compatible con prefabs que llevan <c>CartoonFX.CFXR_Effect</c>:
/// al soltar se desactivan (no se destruyen). Si el prefab tenía
/// ClearBehavior.Destroy, en runtime se fuerza Disable al spawnear
/// la primera vez para no romper el pool.
/// </summary>
public sealed class PoolParticulasCFXR2D
{
    private readonly GameObject prefab;
    private readonly Transform padre;
    private readonly Queue<GameObject> libres = new Queue<GameObject>();
    private readonly HashSet<GameObject> vivos = new HashSet<GameObject>();
    private readonly int maxActivos;
    private readonly float tiempoMaxVida;

    public int LibreCount => libres.Count;
    public int ActivosCount => vivos.Count;

    public PoolParticulasCFXR2D(
        GameObject prefab,
        Transform padre,
        int prewarm = 4,
        int maxActivos = 24,
        float tiempoMaxVida = 3f)
    {
        this.prefab = prefab;
        this.padre = padre;
        this.maxActivos = Mathf.Max(1, maxActivos);
        this.tiempoMaxVida = Mathf.Max(0.25f, tiempoMaxVida);

        if (prefab == null)
            return;

        for (int i = 0; i < prewarm; i++)
        {
            GameObject go = CrearInstancia();
            go.SetActive(false);
            libres.Enqueue(go);
        }
    }

    /// <summary>Obtiene una instancia en <paramref name="posicion"/>, la reproduce y programa su devolución.</summary>
    public GameObject Spawn(Vector3 posicion, float escala = 1f)
    {
        if (prefab == null)
            return null;

        GameObject go;
        if (libres.Count > 0)
        {
            go = libres.Dequeue();
        }
        else if (vivos.Count < maxActivos)
        {
            go = CrearInstancia();
        }
        else
        {
            // Pool saturado: reutiliza el más antiguo de forma agresiva
            // (busca uno activo y lo reinicia).
            go = null;
            foreach (GameObject activo in vivos)
            {
                go = activo;
                break;
            }
            if (go == null)
                go = CrearInstancia();
        }

        Transform t = go.transform;
        t.SetParent(padre, false);
        t.SetPositionAndRotation(posicion, Quaternion.identity);
        t.localScale = Vector3.one * escala;

        go.SetActive(true);
        vivos.Add(go);

        PrepararParaPool(go);
        ReproducirSistemas(go);

        // Devolución automática al pool
        var retorno = go.GetComponent<RetornoPoolCFXR2D>();
        if (retorno == null)
            retorno = go.AddComponent<RetornoPoolCFXR2D>();
        retorno.Programar(this, tiempoMaxVida);

        return go;
    }

    public void Release(GameObject go)
    {
        if (go == null)
            return;

        if (!vivos.Remove(go) && !libres.Contains(go))
        {
            // Instancia ajena
            Object.Destroy(go);
            return;
        }

        DetenerSistemas(go);
        go.SetActive(false);
        go.transform.SetParent(padre, false);

        if (libres.Count < maxActivos)
            libres.Enqueue(go);
        else
            Object.Destroy(go);
    }

    public void Clear()
    {
        foreach (GameObject go in vivos)
        {
            if (go != null)
                Object.Destroy(go);
        }
        vivos.Clear();

        while (libres.Count > 0)
        {
            GameObject go = libres.Dequeue();
            if (go != null)
                Object.Destroy(go);
        }
    }

    private GameObject CrearInstancia()
    {
        GameObject go = Object.Instantiate(prefab, padre);
        go.name = prefab.name + " (pool)";
        PrepararParaPool(go);
        return go;
    }

    /// <summary>
    /// Evita que CFXR destruya el objeto al terminar; debe volver al pool.
    /// </summary>
    private static void PrepararParaPool(GameObject go)
    {
        // Reflection-light: busca componentes CFXR_Effect por nombre de tipo
        // para no forzar referencia de ensamblado si el pack no está.
        MonoBehaviour[] behaviours = go.GetComponentsInChildren<MonoBehaviour>(true);
        for (int i = 0; i < behaviours.Length; i++)
        {
            MonoBehaviour mb = behaviours[i];
            if (mb == null)
                continue;

            System.Type tipo = mb.GetType();
            if (tipo.Name != "CFXR_Effect" && tipo.Name != "CFXR_Effect+CameraShake")
            {
                // Solo nos interesa CFXR_Effect (clearBehavior)
                if (!tipo.Name.Contains("CFXR_Effect") || tipo.IsNested)
                    continue;
            }

            if (tipo.Name == "CFXR_Effect")
            {
                var campo = tipo.GetField("clearBehavior");
                if (campo != null && campo.FieldType.IsEnum)
                {
                    // ClearBehavior.Disable = 1 (None=0, Disable=1, Destroy=2)
                    object disable = System.Enum.ToObject(campo.FieldType, 1);
                    campo.SetValue(mb, disable);
                }
            }
        }
    }

    private static void ReproducirSistemas(GameObject go)
    {
        ParticleSystem[] sistemas = go.GetComponentsInChildren<ParticleSystem>(true);
        for (int i = 0; i < sistemas.Length; i++)
        {
            ParticleSystem ps = sistemas[i];
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.Play(true);
        }
    }

    private static void DetenerSistemas(GameObject go)
    {
        ParticleSystem[] sistemas = go.GetComponentsInChildren<ParticleSystem>(true);
        for (int i = 0; i < sistemas.Length; i++)
            sistemas[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}

/// <summary>
/// Componente interno: devuelve el efecto al pool tras un tiempo o cuando
/// todos los ParticleSystem dejan de estar vivos.
/// </summary>
[DisallowMultipleComponent]
public sealed class RetornoPoolCFXR2D : MonoBehaviour
{
    private PoolParticulasCFXR2D pool;
    private float morirEn;
    private bool programado;

    public void Programar(PoolParticulasCFXR2D poolDestino, float tiempoMax)
    {
        pool = poolDestino;
        morirEn = Time.unscaledTime + Mathf.Max(0.1f, tiempoMax);
        programado = true;
        enabled = true;
    }

    private void Update()
    {
        if (!programado || pool == null)
            return;

        if (Time.unscaledTime >= morirEn || !HayParticulasVivas())
        {
            programado = false;
            pool.Release(gameObject);
        }
    }

    private bool HayParticulasVivas()
    {
        ParticleSystem[] sistemas = GetComponentsInChildren<ParticleSystem>(true);
        if (sistemas.Length == 0)
            return false;

        for (int i = 0; i < sistemas.Length; i++)
        {
            if (sistemas[i].IsAlive(true))
                return true;
        }
        return false;
    }

    private void OnDisable()
    {
        programado = false;
    }
}
  

  /* Abre Assets/Scenes/EfectosDemo.unity (menú Demo si regeneras la escena).
Play → botones REPRODUCIR por efecto.
Anota los que encajen con sal / cerámica / resonancia 
(menos “sangre cartoon”, más impacto seco, polvo, chispas).
En un objeto de bootstrap: FeedbackParticulasCombate2D + arrastra:
daño recibido → Impacto-rojo o CFXR Hit A (Red)
golpe → CFXR4 Sword Hit PLAIN (Cross)
descarga → Golpe-al-suelo / CFXR2 Ground Hit*/