using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Paleta optimizada de "Las Ruinas del Eco" (12 slots de producción + alias de compatibilidad).
/// Identidad: sal, agua, sonido y oficios.
/// Uso: 3–5 colores por sprite; cian / naranja / rojo solo con rol de gameplay.
/// Menú editor (si existe): Herramientas &gt; Ruinas del Eco &gt; Paleta de arte.
/// </summary>
public static class PaletaArteRuinasEco2D
{
    // -------------------------------------------------------------------------
    // SLOTS OPTIMIZADOS (usar estos en arte nuevo)
    // -------------------------------------------------------------------------

    // Base — escenario (S0–S3, W0–W1)
    public static readonly Color S0_Luz = new Color(0.93f, 0.91f, 0.86f);       // #EDE8DB
    public static readonly Color S1_Sal = new Color(0.66f, 0.64f, 0.60f);       // #A8A29A
    public static readonly Color S2_Piedra = new Color(0.32f, 0.34f, 0.37f);    // #52575E
    public static readonly Color S3_Sombra = new Color(0.16f, 0.18f, 0.21f);    // #292E36
    public static readonly Color W0_Agua = new Color(0.22f, 0.45f, 0.52f);      // #387385
    public static readonly Color W1_AguaProfunda = new Color(0.10f, 0.22f, 0.30f); // #1A384D

    // Oficios (O0–O2)
    public static readonly Color O0_Calido = new Color(0.71f, 0.44f, 0.30f);    // #B5704D cerámica/cobre
    public static readonly Color O1_Oxidado = new Color(0.36f, 0.52f, 0.46f);   // #5C8575
    public static readonly Color O2_Madera = new Color(0.40f, 0.30f, 0.22f);    // #664D38

    // Gameplay (G0–G2) — no mezclar roles
    public static readonly Color G0_Resonancia = new Color(0.37f, 0.84f, 0.91f); // #5ED7E8 (menos agresivo)
    public static readonly Color G1_AvisoAtaque = new Color(1f, 0.62f, 0.18f);   // #FF9E2E
    public static readonly Color G2_Peligro = new Color(0.86f, 0.26f, 0.22f);    // #DB4238

    // -------------------------------------------------------------------------
    // ALIAS DE COMPATIBILIDAD (nombres antiguos → slots nuevos)
    // -------------------------------------------------------------------------

    // Sal y piedra
    public static readonly Color SalClara = S0_Luz;
    public static readonly Color SalMedia = S1_Sal;
    public static readonly Color SalSombra = S1_Sal;
    public static readonly Color PiedraFria = S2_Piedra;
    public static readonly Color PiedraProfunda = S3_Sombra;

    // Agua
    public static readonly Color AguaTranquila = W0_Agua;
    public static readonly Color AguaProfunda = W1_AguaProfunda;
    public static readonly Color AguaEspuma = new Color(0.72f, 0.88f, 0.90f); // #B8E0E6 puntual VFX

    // Oficios
    public static readonly Color Ceramica = O0_Calido;
    public static readonly Color CeramicaQuemada = new Color(0.46f, 0.27f, 0.20f); // detalle opcional
    public static readonly Color Cobre = O0_Calido;
    public static readonly Color CobreOxidado = O1_Oxidado;
    public static readonly Color Madera = O2_Madera;

    // Resonancia
    public static readonly Color Resonancia = G0_Resonancia;
    public static readonly Color ResonanciaSuave = new Color(0.37f, 0.84f, 0.91f, 0.35f);
    public static readonly Color ResonanciaProfunda = W1_AguaProfunda;

    // Combate / HUD
    public static readonly Color AvisoAtaque = G1_AvisoAtaque;
    public static readonly Color GolpeActivo = S0_Luz; // flash de 1 frame; evita color extra
    public static readonly Color Peligro = G2_Peligro;
    public static readonly Color VidaJugador = S0_Luz;

    // -------------------------------------------------------------------------
    // COLORES POR ZONA (mapa)
    // -------------------------------------------------------------------------

    public static readonly Dictionary<string, Color> ColorPorZona = new Dictionary<string, Color>
    {
        { "Borde Blanco",          S0_Luz },
        { "Escalinata de Sal",     S1_Sal },
        { "Refugio",               O0_Calido },
        { "Refugio de Mantenimiento", O0_Calido },
        { "Canal de las Campanas", O0_Calido },
        { "Galeria de Valvulas",   O1_Oxidado },
        { "Galería de Válvulas",   O1_Oxidado },
        { "Talleres de Aire",      new Color(0.62f, 0.55f, 0.46f) },
        { "Torre de Contrapesos",  S1_Sal },
        { "Jardines de Sal",       new Color(0.78f, 0.84f, 0.72f) },
        { "Archivo de Turnos",     O2_Madera },
        { "Cisternas Bajas",       W1_AguaProfunda },
        { "Colector de Mareas",    W0_Agua },
        { "Camara del Diapason",   W1_AguaProfunda },
        { "Cámara del Diapasón",   W1_AguaProfunda },
    };

    /// <summary>Color de zona por nombre; si no existe, S1_Sal.</summary>
    public static Color ColorDeZona(string nombreZona)
    {
        if (!string.IsNullOrEmpty(nombreZona) && ColorPorZona.TryGetValue(nombreZona, out Color color))
            return color;
        return S1_Sal;
    }

    /// <summary>Hex de los 12 slots de producción (útil para herramientas de arte / debug).</summary>
    public static IReadOnlyList<(string id, string hex, Color color)> SlotsProduccion()
    {
        return new List<(string, string, Color)>
        {
            ("S0_Luz", "#EDE8DB", S0_Luz),
            ("S1_Sal", "#A8A29A", S1_Sal),
            ("S2_Piedra", "#52575E", S2_Piedra),
            ("S3_Sombra", "#292E36", S3_Sombra),
            ("W0_Agua", "#387385", W0_Agua),
            ("W1_AguaProfunda", "#1A384D", W1_AguaProfunda),
            ("O0_Calido", "#B5704D", O0_Calido),
            ("O1_Oxidado", "#5C8575", O1_Oxidado),
            ("O2_Madera", "#664D38", O2_Madera),
            ("G0_Resonancia", "#5ED7E8", G0_Resonancia),
            ("G1_AvisoAtaque", "#FF9E2E", G1_AvisoAtaque),
            ("G2_Peligro", "#DB4238", G2_Peligro),
        };
    }

    /// <summary>
    /// Contorno de familia: versión más oscura del color base (no negro puro).
    /// </summary>
    public static Color ContornoDe(Color baseColor)
    {
        Color.RGBToHSV(baseColor, out float h, out float s, out float v);
        v = Mathf.Clamp01(v * 0.45f);
        s = Mathf.Clamp01(s * 1.05f);
        Color c = Color.HSVToRGB(h, s, v);
        c.a = baseColor.a;
        return c;
    }
}