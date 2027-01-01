using System.Collections;
using UnityEngine;

/// <summary>
/// Jefe de dos fases: ráfagas de proyectiles y, en fase 2, embestida + onda.
/// Implementa IDamageable2D para recibir golpes de Sira (espada, pogo, hechizo, descarga).
/// Los proyectiles usan PoolProyectiles2D si está disponible.
/// Prefab de proyectil: ProyectilEnemigo2D + Rigidbody2D + Collider2D (trigger).
/// </summary>
public class JefeAvanzadoFases2 : MonoBehaviour, IDamageable2D
{
    public enum FaseJefe
    {
        Fase1,
        Fase2Enfurecido
    }

    [Header("Estadísticas")]
    [SerializeField, Min(1)] private int vidaMaxima = 20;
    [SerializeField] private float velocidadMovimiento = 3f;
    [SerializeField, Min(1)] private int danioProyectil = 1;
    [SerializeField, Min(1)] private int danioOndaExpansiva = 1;
    [SerializeField, Min(0.1f)] private float radioOndaExpansiva = 2.5f;
    [SerializeField, Min(0f)] private float tiempoInvulnerabilidad = 0.35f;
    [SerializeField, Min(0f)] private float multiplicadorRetroceso = 0.35f;

    [Header("Referencias y Proyectiles")]
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private GameObject prefabProyectil;
    [SerializeField] private Transform jugador;
    [SerializeField, Min(1)] private int prewarmProyectiles = 6;

    [Header("Tiempos de Ataque")]
    [SerializeField] private float tiempoEntreAtaques = 2f;
    [SerializeField] private float intervaloEntreProyectiles = 0.4f;
    [SerializeField] private float anticipacionEmbestida = 0.5f;
    [SerializeField] private float duracionEmbestida = 0.3f;
    [SerializeField] private float recuperacionEmbestida = 0.8f;

    private int vidaActual;
    private FaseJefe faseActual = FaseJefe.Fase1;
    private float temporizadorAtaque;
    private bool estaAtacando;
    private float invulnerableHasta;
    private Rigidbody2D rb;

    public int VidaActual => vidaActual;
    public int VidaMaxima => vidaMaxima;
    public FaseJefe FaseActual => faseActual;
    public bool EstaDerrotado => vidaActual <= 0;

    private void Awake()
    {
        vidaActual = vidaMaxima;
        temporizadorAtaque = tiempoEntreAtaques;
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (jugador == null)
        {
            Jugador2D sira = FindFirstObjectByType<Jugador2D>();
            if (sira != null)
                jugador = sira.transform;
        }

        if (puntoDisparo == null)
            puntoDisparo = transform;

        if (prefabProyectil != null && PoolProyectiles2D.Instancia != null)
            PoolProyectiles2D.Instancia.Precalentar(prefabProyectil, prewarmProyectiles);
    }

    private void Update()
    {
        if (EstaDerrotado || jugador == null)
            return;

        if (estaAtacando)
            return;

        temporizadorAtaque -= Time.deltaTime;
        if (temporizadorAtaque > 0f)
            return;

        EjecutarPatronAtaque();
        temporizadorAtaque = faseActual == FaseJefe.Fase2Enfurecido
            ? tiempoEntreAtaques * 0.6f
            : tiempoEntreAtaques;
    }

    private void EjecutarPatronAtaque()
    {
        if (faseActual == FaseJefe.Fase2Enfurecido)
        {
            int patron = Random.Range(0, 2);
            if (patron == 0)
                StartCoroutine(PatronRafagaProyectiles(3));
            else
                StartCoroutine(PatronEmbestidaSismica());
        }
        else
        {
            StartCoroutine(PatronRafagaProyectiles(1));
        }
    }

    private IEnumerator PatronRafagaProyectiles(int cantidad)
    {
        estaAtacando = true;

        for (int i = 0; i < cantidad; i++)
        {
            DispararProyectilHaciaJugador();
            if (i < cantidad - 1)
                yield return new WaitForSeconds(intervaloEntreProyectiles);
        }

        estaAtacando = false;
    }

    private void DispararProyectilHaciaJugador()
    {
        if (prefabProyectil == null || puntoDisparo == null || jugador == null)
            return;

        Vector2 direccion = ((Vector2)jugador.position - (Vector2)puntoDisparo.position);
        if (direccion.sqrMagnitude < 0.0001f)
            direccion = Vector2.left;
        else
            direccion.Normalize();

        ProyectilEnemigo2D proy = null;

        if (PoolProyectiles2D.Instancia != null)
        {
            proy = PoolProyectiles2D.Instancia.Spawn<ProyectilEnemigo2D>(
                prefabProyectil,
                puntoDisparo.position,
                Quaternion.identity);
        }
        else
        {
            GameObject go = Instantiate(prefabProyectil, puntoDisparo.position, Quaternion.identity);
            proy = go.GetComponent<ProyectilEnemigo2D>();
        }

        if (proy == null)
        {
            Debug.LogWarning(
                "El prefab de proyectil del jefe necesita el componente ProyectilEnemigo2D.",
                this);
            return;
        }

        proy.Inicializar(direccion, danioProyectil, transform);
    }

    private IEnumerator PatronEmbestidaSismica()
    {
        estaAtacando = true;

        yield return new WaitForSeconds(anticipacionEmbestida);

        if (jugador == null)
        {
            estaAtacando = false;
            yield break;
        }

        Vector3 posicionDestino = new Vector3(jugador.position.x, transform.position.y, 0f);
        Vector3 posicionInicial = transform.position;
        float tiempo = 0f;

        while (tiempo < duracionEmbestida)
        {
            float t = duracionEmbestida > 0f ? tiempo / duracionEmbestida : 1f;
            transform.position = Vector3.Lerp(posicionInicial, posicionDestino, t);
            tiempo += Time.deltaTime;
            yield return null;
        }

        transform.position = posicionDestino;
        AplicarOndaExpansiva();

        yield return new WaitForSeconds(recuperacionEmbestida);
        estaAtacando = false;
    }

    private void AplicarOndaExpansiva()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radioOndaExpansiva);
        for (int i = 0; i < colliders.Length; i++)
        {
            Collider2D col = colliders[i];
            if (col == null)
                continue;

            VidaJugador2D vida = col.GetComponentInParent<VidaJugador2D>();
            if (vida != null)
                vida.RecibirDanio(danioOndaExpansiva, transform.position);
        }

        FeedbackJuego2D.Sacudir(0.25f);
        FeedbackJuego2D.DescargaPresionEn(transform.position);
    }

    /// <summary>
    /// Firma de IDamageable2D: la usan la espada, el pogo, la descarga y los hechizos.
    /// </summary>
    public bool RecibirDanio(int cantidad, Vector2 posicionAtacante, float retroceso)
    {
        if (EstaDerrotado || cantidad <= 0)
            return false;

        if (Time.time < invulnerableHasta)
            return false;

        invulnerableHasta = Time.time + tiempoInvulnerabilidad;
        vidaActual = Mathf.Max(0, vidaActual - cantidad);

        FeedbackJuego2D.AlInfligirGolpe(this);

        if (rb != null && retroceso > 0f && multiplicadorRetroceso > 0f)
        {
            Vector2 dir = ((Vector2)transform.position - posicionAtacante);
            if (dir.sqrMagnitude < 0.0001f)
                dir = Vector2.right;
            else
                dir.Normalize();

            rb.AddForce(dir * (retroceso * multiplicadorRetroceso), ForceMode2D.Impulse);
        }

        if (vidaActual <= vidaMaxima / 2 && faseActual == FaseJefe.Fase1)
            TransicionFase2();

        if (vidaActual <= 0)
            DerrotarJefe();

        return true;
    }

    /// <summary>Compatibilidad si algún script antiguo solo pasa el daño.</summary>
    public void RecibirDanio(int danio)
    {
        RecibirDanio(danio, transform.position, 0f);
    }

    private void TransicionFase2()
    {
        faseActual = FaseJefe.Fase2Enfurecido;
        velocidadMovimiento *= 1.5f;
    }

    private void DerrotarJefe()
    {
        StopAllCoroutines();
        estaAtacando = false;
        FeedbackJuego2D.EnemigoDerrotado();
        Destroy(gameObject);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.4f, 0.2f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, radioOndaExpansiva);

        if (puntoDisparo != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(puntoDisparo.position, 0.15f);
        }
    }
#endif
}
