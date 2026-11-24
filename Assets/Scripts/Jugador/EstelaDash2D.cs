using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Estela visual del dash ("fantasmas" del sprite) sin prefabs ni assets.
/// - Genera copias del sprite actual del jugador mientras <see cref="Activa"/> está a true.
/// - Las copias se reciclan en un pool, así que no hay basura de memoria en cada dash.
/// - Pensada para que el dash se lea de inmediato; funciona con el sprite placeholder actual
///   y con el arte definitivo sin tocar nada.
/// </summary>
[DisallowMultipleComponent]
public sealed class EstelaDash2D : MonoBehaviour
{
    [Header("Activación")]
    [Tooltip("Si está vacío se toma el SpriteRenderer del mismo objeto.")]
    [SerializeField] private SpriteRenderer origen;
    [Tooltip("Separación mínima (segundos) entre fantasmas.")]
    [Min(0.01f)] public float intervaloSpawn = 0.035f;

    [Header("Aspecto")]
    [Range(0f, 1f)] public float alfaInicial = 0.55f;
    [Min(0.05f)] public float duracionFantasma = 0.18f;
    [Min(0f)] public float reduccionEscala = 0.08f;
    [Tooltip("Color del rastro. Por defecto, un tinte de resonancia (cian frío).")]
    public Color colorEstela = new Color(0.45f, 0.95f, 1f, 1f);
    [Tooltip("Capa de orden relativa al jugador para que la estela quede detrás.")]
    public int ordenRelativo = -1;

    [Header("Pool")]
    [Min(1)] public int capacidad = 8;

    /// <summary>El jugador la activa mientras dura el dash.</summary>
    public bool Activa { get; set; }

    private readonly List<SpriteRenderer> pool = new List<SpriteRenderer>();
    private readonly List<float> tiempos = new List<float>();
    private float proximoSpawn;

    private void Awake()
    {
        if (origen == null)
            origen = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (origen == null)
            return;

        if (Activa && origen.sprite != null && Time.time >= proximoSpawn)
        {
            proximoSpawn = Time.time + intervaloSpawn;
            Emitir();
        }

        ActualizarFantasmas();
    }

    private void Emitir()
    {
        SpriteRenderer fantasma = ObtenerLibre();
        if (fantasma == null)
            return;

        fantasma.sprite = origen.sprite;
        fantasma.flipX = origen.flipX;
        fantasma.flipY = origen.flipY;
        fantasma.transform.SetPositionAndRotation(origen.transform.position, origen.transform.rotation);
        fantasma.transform.localScale = origen.transform.lossyScale * (1f - reduccionEscala);
        fantasma.color = new Color(colorEstela.r, colorEstela.g, colorEstela.b, alfaInicial);
        fantasma.gameObject.SetActive(true);
    }

    private SpriteRenderer ObtenerLibre()
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].gameObject.activeSelf)
            {
                tiempos[i] = Time.time + duracionFantasma;
                return pool[i];
            }
        }

        if (pool.Count >= capacidad)
            return null;

        GameObject objeto = new GameObject("Fantasma de dash");
        objeto.transform.SetParent(null, true);
        SpriteRenderer sr = objeto.AddComponent<SpriteRenderer>();
        sr.sortingLayerID = origen != null ? origen.sortingLayerID : 0;
        sr.sortingOrder = (origen != null ? origen.sortingOrder : 0) + ordenRelativo;
        pool.Add(sr);
        tiempos.Add(Time.time + duracionFantasma);
        return sr;
    }

    private void ActualizarFantasmas()
    {
        for (int i = 0; i < pool.Count; i++)
        {
            SpriteRenderer fantasma = pool[i];
            if (!fantasma.gameObject.activeSelf)
                continue;

            float restante = tiempos[i] - Time.time;
            if (restante <= 0f)
            {
                fantasma.gameObject.SetActive(false);
                continue;
            }

            float t = Mathf.Clamp01(restante / Mathf.Max(0.05f, duracionFantasma));
            Color c = fantasma.color;
            c.a = alfaInicial * t;
            fantasma.color = c;
        }
    }
}
