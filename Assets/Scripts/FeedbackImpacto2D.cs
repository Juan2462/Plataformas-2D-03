using System.Collections;
using UnityEngine;

/// <summary>
/// Feedback visual en los sprites del jugador (o enemigo):
/// flash de impacto e invulnerabilidad parpadeante.
/// Respeta <see cref="InterfazJuego2D.ReducirDestellos"/>.
/// </summary>
[DisallowMultipleComponent]
public class FeedbackImpacto2D : MonoBehaviour
{
    [Header("Opcional")]
    [SerializeField] private SpriteRenderer[] spritesManuales;

    private SpriteRenderer[] sprites;
    private Color[] coloresOriginales;
    private Coroutine feedbackActivo;

    private void Awake()
    {
        CachearSprites();
    }

    private void OnDisable()
    {
        if (feedbackActivo != null)
        {
            StopCoroutine(feedbackActivo);
            feedbackActivo = null;
        }
        RestaurarColores();
    }

    private void CachearSprites()
    {
        if (spritesManuales != null && spritesManuales.Length > 0)
        {
            sprites = spritesManuales;
            return;
        }

        sprites = GetComponentsInChildren<SpriteRenderer>(true);
    }

    /// <summary>Flash corto al conectar un golpe (atacante o defensor).</summary>
    public void MostrarImpacto(float duracion = 0.1f)
    {
        if (InterfazJuego2D.ReducirDestellos)
        {
            IniciarFeedback(new Color(1f, 0.92f, 0.72f, 0.14f),
                Mathf.Max(0.01f, duracion), 0f);
            return;
        }

        IniciarFeedback(Color.white, Mathf.Max(0.01f, duracion), 0f);
    }

    /// <summary>Parpadeo durante i-frames tras recibir daño.</summary>
    public void MostrarInvulnerabilidad(float duracion, float intervalo)
    {
        if (InterfazJuego2D.ReducirDestellos)
        {
            IniciarFeedback(new Color(1f, 0.45f, 0.32f, 0.16f),
                Mathf.Max(0.01f, duracion), 0f);
            return;
        }

        IniciarFeedback(new Color(1f, 0.32f, 0.28f, 0.38f),
            Mathf.Max(0.01f, duracion), Mathf.Max(0.01f, intervalo));
    }

    private void IniciarFeedback(Color tinte, float duracion, float intervalo)
    {
        if (sprites == null || sprites.Length == 0)
            CachearSprites();
        if (sprites == null || sprites.Length == 0)
            return;

        if (feedbackActivo != null)
        {
            StopCoroutine(feedbackActivo);
            RestaurarColores();
        }

        coloresOriginales = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
            coloresOriginales[i] = sprites[i] != null ? sprites[i].color : Color.white;

        feedbackActivo = StartCoroutine(AnimarFeedback(tinte, duracion, intervalo));
    }

    private IEnumerator AnimarFeedback(Color tinte, float duracion, float intervalo)
    {
        float tiempoTranscurrido = 0f;
        while (tiempoTranscurrido < duracion)
        {
            bool mostrarTinte = intervalo <= 0f ||
                Mathf.FloorToInt(tiempoTranscurrido / intervalo) % 2 == 0;

            for (int i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] == null)
                    continue;

                sprites[i].color = mostrarTinte
                    ? Color.Lerp(coloresOriginales[i], tinte, Mathf.Clamp01(tinte.a + 0.35f))
                    : coloresOriginales[i];
            }

            tiempoTranscurrido += Time.unscaledDeltaTime;
            yield return null;
        }

        RestaurarColores();
        feedbackActivo = null;
    }

    private void RestaurarColores()
    {
        if (sprites == null || coloresOriginales == null)
            return;

        int n = Mathf.Min(sprites.Length, coloresOriginales.Length);
        for (int i = 0; i < n; i++)
        {
            if (sprites[i] != null)
                sprites[i].color = coloresOriginales[i];
        }
    }
}
/*Qué ocurre al recibir daño
VidaJugador2D (golpe válido)
    → FeedbackJuego2D.AlRecibirDanio(this, ...)
         ├─ Sacudida de cámara (trauma 0.22)
         ├─ FeedbackImpacto2D.MostrarInvulnerabilidad (parpadeo rojo)
         └─ Hit-stop ~0.045 s (se omite si “Reducir destellos”)
         Qué ocurre al recibir daño
         No hace falta llamarlo a mano desde pinchos o enemigos: si el daño
         pasa por VidaJugador2D, el efecto ya sale.
         Setup en Sira

En el GameObject del jugador: FeedbackImpacto2D (si no está, AlRecibirDanio lo añade).
Sustituye los scripts de arriba.
Play → recibe un golpe: parpadeo, cámara y un frame casi congelado.


Al golpear enemigos (opcional)
En Jugador2D.AtacarHacia, cuando RecibirDanio del enemigo devuelve true:
*/

/*using System.Collections;
using UnityEngine;

public class FeedbackImpacto2D : MonoBehaviour
{
    private SpriteRenderer[] sprites;
    private Color[] coloresOriginales;
    private Coroutine feedbackActivo;

    private void Awake()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>(true);
    }

    private void OnDisable()
    {
        if (feedbackActivo != null)
            StopCoroutine(feedbackActivo);

        feedbackActivo = null;
        RestaurarColores();
    }

    public void MostrarImpacto(float duracion = 0.1f)
    {
        if (InterfazJuego2D.ReducirDestellos)
        {
            IniciarFeedback(new Color(1f, 0.92f, 0.72f, 0.14f),
                Mathf.Max(0.01f, duracion), 0f);
            return;
        }

        IniciarFeedback(Color.white, Mathf.Max(0.01f, duracion), 0f);
    }

    public void MostrarInvulnerabilidad(float duracion, float intervalo)
    {
        if (InterfazJuego2D.ReducirDestellos)
        {
            IniciarFeedback(new Color(1f, 0.45f, 0.32f, 0.16f),
                Mathf.Max(0.01f, duracion), 0f);
            return;
        }

        IniciarFeedback(new Color(1f, 0.32f, 0.28f, 0.38f),
            Mathf.Max(0.01f, duracion), Mathf.Max(0.01f, intervalo));
    }

    private void IniciarFeedback(Color tinte, float duracion, float intervalo)
    {
        if (sprites == null)
            sprites = GetComponentsInChildren<SpriteRenderer>(true);
        if (sprites.Length == 0)
            return;

        if (feedbackActivo != null)
        {
            StopCoroutine(feedbackActivo);
            RestaurarColores();
        }

        coloresOriginales = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
            coloresOriginales[i] = sprites[i] != null ? sprites[i].color : Color.white;

        feedbackActivo = StartCoroutine(AnimarFeedback(tinte, duracion, intervalo));
    }

    private IEnumerator AnimarFeedback(Color tinte, float duracion, float intervalo)
    {
        float tiempoTranscurrido = 0f;
        while (tiempoTranscurrido < duracion)
        {
            bool mostrarTinte = intervalo <= 0f ||
                Mathf.FloorToInt(tiempoTranscurrido / intervalo) % 2 == 0;

            for (int i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] != null)
                    sprites[i].color = mostrarTinte
                        ? Color.Lerp(coloresOriginales[i], tinte, tinte.a)
                        : coloresOriginales[i];
            }

            yield return null;
            tiempoTranscurrido += Time.deltaTime;
        }

        RestaurarColores();
        feedbackActivo = null;
    }

    private void RestaurarColores()
    {
        if (sprites == null || coloresOriginales == null)
            return;

        for (int i = 0; i < sprites.Length && i < coloresOriginales.Length; i++)
        {
            if (sprites[i] != null)
                sprites[i].color = coloresOriginales[i];
        }
    }
}
*/