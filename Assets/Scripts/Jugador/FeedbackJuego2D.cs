using UnityEngine;

/// <summary>
/// Punto único de entrada para "juice" (feedback de impacto) del proyecto.
/// Evita que cada script llame a <see cref="SacudidaCamara2D"/> y a <see cref="EstelaDash2D"/>
/// por su cuenta y centraliza la intensidad para poder ajustarla en un solo sitio.
/// Nunca lanza excepciones ni exige referencias en el Inspector.
/// </summary>
public static class FeedbackJuego2D
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Preparar()
    {
        if (SacudidaCamara2D.Instancia == null)
            new GameObject("Sacudida de cámara").AddComponent<SacudidaCamara2D>();
    }

    /// <summary>Sacudida al golpear a un enemigo con el golpe básico.</summary>
    public static void GolpeNormal() => SacudidaCamara2D.AgregarTrauma(0.12f);

    /// <summary>Sacudida al conectar un finisher.</summary>
    public static void GolpeFinisher() => SacudidaCamara2D.AgregarTrauma(0.3f);

    /// <summary>Sacudida al hacer pogo (rebote sobre enemigo o campana).</summary>
    public static void Pogo() => SacudidaCamara2D.AgregarTrauma(0.18f);

    /// <summary>Sacudida de la descarga de presión al tocar suelo.</summary>
    public static void DescargaPresion() => SacudidaCamara2D.AgregarTrauma(0.35f);

    /// <summary>Sacudida al recibir daño (más suave: no debe marear).</summary>
    public static void DanioRecibido() => SacudidaCamara2D.AgregarTrauma(0.22f);

    /// <summary>Sacudida al morir un enemigo o jefe.</summary>
    public static void EnemigoDerrotado() => SacudidaCamara2D.AgregarTrauma(0.16f);

    /// <summary>
    /// Devuelve (creándolo si hace falta) el componente de estela del jugador.
    /// Acepta la firma de <c>GetComponent&lt;T&gt;()</c> para poder cachearlo una sola vez.
    /// </summary>
    public static EstelaDash2D ObtenerEstela(Component jugador)
    {
        if (jugador == null)
            return null;

        if (!jugador.TryGetComponent(out EstelaDash2D estela))
            estela = jugador.gameObject.AddComponent<EstelaDash2D>();
        return estela;
    }

    /// <summary>Azúcar sintáctico para intentar una sacudida con un valor personalizado.</summary>
    public static void Sacudir(float trauma) => SacudidaCamara2D.AgregarTrauma(trauma);
}
