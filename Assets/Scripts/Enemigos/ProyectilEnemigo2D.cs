using UnityEngine;

/// <summary>
/// Proyectil enemigo. Compatible con PoolProyectiles2D.
/// P0: no se destruye al tocar triggers ambientales (zonas, altares, etc.).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class ProyectilEnemigo2D : MonoBehaviour, IPoolableProyectil2D
{
    [SerializeField, Min(0.1f)] private float velocidad = 6f;
    [SerializeField, Min(0.1f)] private float tiempoDeVida = 4f;

    private Rigidbody2D rb;
    private Vector2 direccion;
    private Transform propietario;
    private int dano;
    private float morirEn;
    private bool enUso;

    private PoolProyectiles2D pool;
    private GameObject prefabOrigen;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("El proyectil necesita Rigidbody2D.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        if (!enUso)
            return;

        if (Time.time >= morirEn)
            Terminar();
    }

    private void FixedUpdate()
    {
        if (!enUso || rb == null || direccion.sqrMagnitude < 0.0001f)
            return;

        rb.linearVelocity = direccion * velocidad;
    }

    public void Inicializar(Vector2 dir, int danoProyectil, Transform dueño)
    {
        if (dir.sqrMagnitude < 0.001f || danoProyectil <= 0 || dueño == null)
        {
            Debug.LogError("Dirección, daño y propietario del proyectil deben ser válidos.", this);
            Terminar();
            return;
        }

        direccion = dir.normalized;
        dano = danoProyectil;
        propietario = dueño;
        morirEn = Time.time + tiempoDeVida;
        enUso = true;

        if (rb != null)
        {
            rb.angularVelocity = 0f;
            rb.linearVelocity = direccion * velocidad;
        }
    }

    public void AlSalirDelPool(PoolProyectiles2D poolRef, GameObject prefab)
    {
        pool = poolRef;
        prefabOrigen = prefab;
        enUso = false;
        propietario = null;
        direccion = Vector2.zero;
        dano = 0;
    }

    public void AlVolverAlPool()
    {
        enUso = false;
        propietario = null;
        direccion = Vector2.zero;
        dano = 0;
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

        if (propietario != null && otro.transform.root == propietario.root)
            return;

        Jugador2D jugador = otro.GetComponentInParent<Jugador2D>();
        if (jugador != null)
        {
            VidaJugador2D vida = jugador.GetComponent<VidaJugador2D>();
            if (vida != null)
                vida.RecibirDanio(dano, transform.position, this);

            Terminar();
            return;
        }

        // P0: ignorar triggers ambientales (transiciones, altares, campanas…)
        // Solo terminar contra colisionadores sólidos (suelo, paredes, escudos no-trigger, etc.)
        if (otro.isTrigger)
            return;

        Terminar();
    }

    private void Terminar()
    {
        if (!enUso && pool == null)
        {
            if (gameObject.activeSelf && prefabOrigen == null)
                Destroy(gameObject);
            return;
        }

        enUso = false;

        if (pool != null && prefabOrigen != null)
            pool.Release(gameObject, prefabOrigen);
        else
            Destroy(gameObject);
    }
}
