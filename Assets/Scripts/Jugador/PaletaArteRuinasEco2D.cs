using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Paleta y materiales compartidos del proyecto "Las Ruinas del Eco".
/// <para>
/// La biblia de arte pide una identidad de <b>sal, agua, sonido y oficios</b>: cerámica agrietada,
/// cobre opaco, agua verdosa y luz de resonancia cian. Este script centraliza esos colores para que
/// escenarios, UI y prototipos usen los mismos valores en lugar de grises de Unity.
/// </para>
/// <para>
/// No necesita ninguna escena: se abre desde el menú <b>Herramientas &gt; Ruinas del Eco &gt; Paleta de arte</b>.
/// </para>
/// </summary>
public static class PaletaArteRuinasEco2D
{
    // --- Base: sal y piedra ---
    public static readonly Color SalClara = new Color(0.93f, 0.91f, 0.86f);
    public static readonly Color SalMedia = new Color(0.79f, 0.76f, 0.70f);
    public static readonly Color SalSombra = new Color(0.55f, 0.53f, 0.50f);
    public static readonly Color PiedraFria = new Color(0.32f, 0.34f, 0.37f);
    public static readonly Color PiedraProfunda = new Color(0.16f, 0.18f, 0.21f);

    // --- Agua y canales ---
    public static readonly Color AguaTranquila = new Color(0.22f, 0.45f, 0.52f);
    public static readonly Color AguaProfunda = new Color(0.10f, 0.22f, 0.30f);
    public static readonly Color AguaEspuma = new Color(0.72f, 0.88f, 0.90f);

    // --- Cerámica y oficios ---
    public static readonly Color Ceramica = new Color(0.71f, 0.44f, 0.30f);
    public static readonly Color CeramicaQuemada = new Color(0.46f, 0.27f, 0.20f);
    public static readonly Color Cobre = new Color(0.72f, 0.50f, 0.28f);
    public static readonly Color CobreOxidado = new Color(0.36f, 0.52f, 0.46f);
    public static readonly Color Madera = new Color(0.40f, 0.30f, 0.22f);

    // --- Resonancia (sonido, interfaz, habilidades) ---
    public static readonly Color Resonancia = new Color(0.45f, 0.95f, 1f);
    public static readonly Color ResonanciaSuave = new Color(0.45f, 0.95f, 1f, 0.35f);
    public static readonly Color ResonanciaProfunda = new Color(0.16f, 0.44f, 0.56f);

    // --- Avisos de combate (los mismos en todos los enemigos) ---
    public static readonly Color AvisoAtaque = new Color(1f, 0.62f, 0.18f);   // naranja: telegrafía
    public static readonly Color GolpeActivo = new Color(1f, 0.90f, 0.65f);   // hueso: golpe en curso
    public static readonly Color Peligro = new Color(0.86f, 0.26f, 0.22f);    // rojo: daño ambiental
    public static readonly Color VidaJugador = new Color(0.86f, 0.92f, 0.90f);

    // --- Color por zona (MAPA_MUNDO.md) ---
    public static readonly Dictionary<string, Color> ColorPorZona = new Dictionary<string, Color>
    {
        { "Borde Blanco",          SalClara },
        { "Escalinata de Sal",     SalMedia },
        { "Refugio",               Cobre },
        { "Canal de las Campanas", Ceramica },
        { "Galeria de Valvulas",   CobreOxidado },
        { "Talleres de Aire",      new Color(0.62f, 0.55f, 0.46f) },
        { "Torre de Contrapesos",  new Color(0.50f, 0.46f, 0.44f) },
        { "Jardines de Sal",       new Color(0.78f, 0.84f, 0.72f) },
        { "Archivo de Turnos",     new Color(0.58f, 0.50f, 0.42f) },
        { "Cisternas Bajas",       AguaProfunda },
        { "Colector de Mareas",    AguaTranquila },
        { "Camara del Diapason",   ResonanciaProfunda }
    };

    /// <summary>Devuelve el color de una zona por su nombre; si no existe, un gris neutro.</summary>
    public static Color ColorDeZona(string nombreZona)
    {
        if (!string.IsNullOrEmpty(nombreZona) && ColorPorZona.TryGetValue(nombreZona, out Color color))
            return color;
        return SalMedia;
    }
}
