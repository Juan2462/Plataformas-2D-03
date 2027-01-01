using UnityEngine;

/// <summary>
/// Proyectil de hechizo de Sira. Compatible con <see cref="PoolProyectiles2D"/>.
/// Si no hay pool, hace fallback a Destroy (comportamiento legado).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class HechizoProyectil2D : MonoBehaviour, IPoolableProyectil2D
{
    [SerializeField] private float velocidadProyectil = 14f;
    [SerializeField, Min(1)] private int danioHechizo = 2;
    [SerializeField, Min(0.1f)] private float tiempoDeVida = 3f;
    [SerializeField] private float fuerzaRetroceso = 4f;
    [SerializeField] private LayerMask capasIgnoradas;

    private Rigidbody2D rb;
    private bool direccionDerecha = true;
    private float escalaXAbs;
    private float morirEn;
    private bool enUso;

    private PoolProyectiles2D pool;
    private GameObject prefabOrigen;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        escalaXAbs = Mathf.Abs(transform.localScale.x);
        if (escalaXAbs < 0.001f)
            escalaXAbs = 1f;
    }

    private void Update()
    {
        if (!enUso)
            return;

        if (Time.time >= morirEn)
            Terminar();
    }

    /// <summary>Llamado por el jugador tras el spawn (pool o Instantiate).</summary>
    public void Inicializar(bool mirandoDerecha)
    {
        direccionDerecha = mirandoDerecha;

        Vector3 escala = transform.localScale;
        escala.x = direccionDerecha ? escalaXAbs : -escalaXAbs;
        transform.localScale = escala;

        float dirX = direccionDerecha ? 1f : -1f;
        if (rb != null)
        {
            rb.angularVelocity = 0f;
            rb.linearVelocity = new Vector2(dirX * velocidadProyectil, 0f);
        }

        morirEn = Time.time + tiempoDeVida;
        enUso = true;
    }

    public void AlSalirDelPool(PoolProyectiles2D poolRef, GameObject prefab)
    {
        pool = poolRef;
        prefabOrigen = prefab;
        enUso = false; // Inicializar() pondrá enUso = true
    }

    public void AlVolverAlPool()
    {
        enUso = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (!enUso || otro == null)
            return;

        if (capasIgnoradas.value != 0 && ((1 << otro.gameObject.layer) & capasIgnoradas) != 0)
            return;

        // No golpear al propio jugador
        if (otro.GetComponentInParent<Jugador2D>() != null)
            return;

        if (otro.TryGetComponent<IDamageable2D>(out var objetivo) ||
            (objetivo = otro.GetComponentInParent<IDamageable2D>()) != null)
        {
            objetivo.RecibirDanio(danioHechizo, transform.position, fuerzaRetroceso);
            FeedbackJuego2D.AlInfligirGolpe(otro);
            Terminar();
            return;
        }

        if (otro.gameObject.layer == LayerMask.NameToLayer("Ground") ||
            otro.gameObject.layer == LayerMask.NameToLayer("Suelo"))
        {
            Terminar();
        }
    }

    private void Terminar()
    {
        if (!enUso)
            return;

        enUso = false;

        if (pool != null && prefabOrigen != null)
            pool.Release(gameObject, prefabOrigen);
        else
            Destroy(gameObject);
    }
}
 

 /* Jugador / Enemigo
    → PoolProyectiles2D.Spawn(prefab, pos, rot)
    → HechizoProyectil2D.Inicializar(...) / ProyectilEnemigo2D.Inicializar(...)
    → impacto o timeout
    → pool.Release(...)  (SetActive false, velocity 0)
Si no hay pool, los proyectiles hacen fallback a Destroy (no rompe escenas viejas).*/