using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Dibuja el diseno de salas de Nacaral dentro de un RectTransform. Solo muestra
/// salas visitadas y salas de frontera; usa el grafo de zonas como alternativa
/// si el asset de diseno no esta disponible.
///
/// No guarda estado: se reconstruye al abrir y lee siempre de
/// ServicioMapaMundo2D y ProgresoPartida2D.
/// </summary>
public sealed class PanelMapaMundo2D : MonoBehaviour
{
    private static Font mapaFont;

    // Unity's JSON serializer populates these fields reflectively.
#pragma warning disable 0649
    [Serializable]
    private sealed class LayoutMapa
    {
        public ViewBoxMapa viewBox;
        public ZonaVisual[] zones;
        public SalaVisual[] rooms;
        public PasilloVisual[] corridors;
        public AtajoVisual[] shortcuts;
        public BloqueoVisual[] gates;
        public MarcadorVisual[] markers;
        public string criticalRoute;
        public ConductoVisual[] conduits;
    }

    [Serializable]
    private sealed class ViewBoxMapa
    {
        public float width;
        public float height;
    }

    [Serializable]
    private sealed class ZonaVisual
    {
        public string id;
        public int number;
        public string name;
        public string fill;
        public string stroke;
        public float labelX;
        public float labelY;
    }

    [Serializable]
    private sealed class SalaVisual
    {
        public string id;
        public string zoneId;
        public float x;
        public float y;
        public float width;
        public float height;
        public string name;
        public string role;
        public string detail;
    }

    [Serializable]
    private sealed class PasilloVisual
    {
        public string from;
        public string to;
        public bool oneWay;
        public SegmentoVisual[] segments;
    }

    [Serializable]
    private sealed class SegmentoVisual
    {
        public float x;
        public float y;
        public float width;
        public float height;
    }

    [Serializable]
    private sealed class AtajoVisual
    {
        public string id;
        public string from;
        public string to;
        public string path;
        public string label;
    }

    [Serializable]
    private sealed class BloqueoVisual
    {
        public float x;
        public float y;
        public string label;
        public string color;
        public string[] zoneIds;
    }

    [Serializable]
    private sealed class MarcadorVisual
    {
        public float x;
        public float y;
        public string kind;
        public string zoneId;
        public string tooltip;
    }

    [Serializable]
    private sealed class ConductoVisual
    {
        public string path;
        public string label;
        public string zoneId;
    }
#pragma warning restore 0649

    [Header("Datos")]
    [SerializeField] private MapaMundo2D mapa;
    [SerializeField] private RectTransform contenedor;
    [SerializeField] private GameObject panel;
    [SerializeField] private TextAsset datosDiseno;

    [Header("Estilo")]
    [SerializeField] private Color colorConexion = new Color(0.60f, 0.75f, 0.80f, 0.55f);
    [SerializeField] private Color colorAtajo = new Color(0.95f, 0.78f, 0.45f, 0.80f);
    [SerializeField] private Color colorZonaActual = new Color(1f, 0.95f, 0.75f);
    [SerializeField] private Color colorFrontera = new Color(0.50f, 0.56f, 0.62f, 0.55f);
    [SerializeField] private Color colorJefe = new Color(0.88f, 0.35f, 0.35f);
    [SerializeField] private float grosorConexion = 3f;
    [SerializeField] private float margen = 24f;
    [SerializeField] private float tamanoMinimoNodo = 18f;

    [Header("Comportamiento")]
    [SerializeField] private bool abrirAlIniciar;

    private const string RutaMapaRecursos = "MapaMundo";
    private const string RutaDisenoRecursos = "MapaNacaralLayout";

    private readonly List<GameObject> generados = new List<GameObject>();
    private readonly Dictionary<string, Image> nodos = new Dictionary<string, Image>();
    private string idSeleccionada;
    private string idSalaSeleccionada;
    private LayoutMapa layout;
    private bool mostrarRutaCritica;
    private bool mostrarAtajos = true;
    private bool mostrarBloqueos = true;
    private bool mostrarMarcadores = true;
    private bool mostrarEtiquetas = true;
    private bool mostrarConductos;

    public string IdZonaSeleccionada => idSeleccionada;
    public bool Visible => panel != null && panel.activeSelf;
    public bool HayMapa => mapa != null;

    private void Awake()
    {
        if (contenedor == null)
            contenedor = transform as RectTransform;

        if (panel == null)
            panel = gameObject;

        if (mapa == null)
            mapa = Resources.Load<MapaMundo2D>(RutaMapaRecursos);
        if (datosDiseno == null)
            datosDiseno = Resources.Load<TextAsset>(RutaDisenoRecursos);

        if (datosDiseno != null)
        {
            layout = JsonUtility.FromJson<LayoutMapa>(datosDiseno.text);
            if (layout == null || layout.rooms == null || layout.rooms.Length == 0 ||
                layout.viewBox == null || layout.viewBox.width <= 0f || layout.viewBox.height <= 0f)
            {
                Debug.LogError("El diseno del mapa de Nacaral esta vacio o no es valido.", datosDiseno);
                layout = null;
            }
        }

        if (mapa != null)
            ServicioMapaMundo2D.Registrar(mapa);

        if (abrirAlIniciar)
            Abrir();
        else
            Cerrar();
    }

    public void Configurar(MapaMundo2D nuevoMapa)
    {
        mapa = nuevoMapa;
        if (mapa != null)
            ServicioMapaMundo2D.Registrar(mapa);
    }

    public void Alternar()
    {
        if (Visible)
            Cerrar();
        else
            Abrir();
    }

    public void Abrir()
    {
        if (panel != null)
            panel.SetActive(true);

        Reconstruir();
    }

    public void Cerrar()
    {
        Limpiar();
        if (panel != null)
            panel.SetActive(false);
    }

    [ContextMenu("Reconstruir mapa")]
    public void Reconstruir()
    {
        Limpiar();

        if (mapa == null || contenedor == null)
            return;

        if (layout != null)
        {
            ReconstruirLayoutDetallado();
            return;
        }

        Rect limites = CalcularLimites();
        if (limites.width <= 0f || limites.height <= 0f)
            return;

        Vector2 area = ObtenerAreaContenedor();
        Dictionary<string, Vector2> centros = new Dictionary<string, Vector2>();
        Dictionary<string, Vector2> tamanos = new Dictionary<string, Vector2>();

        foreach (DefinicionZona2D zona in mapa.Zonas)
        {
            if (zona == null)
                continue;

            centros[zona.IdZona] = PosicionEnContenedor(zona.RectMapa, limites, area);
            tamanos[zona.IdZona] = TamanoEnContenedor(zona.RectMapa, limites, area);
        }

        DibujarConexiones(centros);
        DibujarNodos(centros, tamanos);
        ActualizarColores();
    }

    private void ReconstruirLayoutDetallado()
    {
        Vector2 area = ObtenerAreaContenedor();
        float escala = Mathf.Min(area.x / layout.viewBox.width, area.y / layout.viewBox.height);
        if (escala <= 0f)
            return;

        Dictionary<string, SalaVisual> salasPorId = new Dictionary<string, SalaVisual>();
        Dictionary<string, ZonaVisual> zonasVisuales = new Dictionary<string, ZonaVisual>();
        foreach (SalaVisual sala in layout.rooms)
        {
            if (sala != null && !string.IsNullOrWhiteSpace(sala.id))
                salasPorId[sala.id] = sala;
        }
        if (layout.zones != null)
        {
            foreach (ZonaVisual zona in layout.zones)
            {
                if (zona != null && !string.IsNullOrWhiteSpace(zona.id))
                    zonasVisuales[zona.id] = zona;
            }
        }

        DibujarPasillos(salasPorId, zonasVisuales, escala);
        if (mostrarAtajos && layout.shortcuts != null)
            DibujarAtajos(layout.shortcuts, escala);
        if (mostrarConductos && layout.conduits != null)
            DibujarConductos(layout.conduits, escala);
        if (mostrarRutaCritica)
            DibujarRuta(layout.criticalRoute, escala, new Color(1f, 0.89f, 0.52f));
        if (mostrarBloqueos && layout.gates != null)
            DibujarBloqueos(layout.gates, escala);
        DibujarSalas(layout.rooms, zonasVisuales, escala);
        if (mostrarEtiquetas && layout.zones != null)
            DibujarEtiquetasDeZona(layout.zones, escala);
        if (mostrarMarcadores && layout.markers != null)
            DibujarMarcadores(layout.markers, escala);
        DibujarControles(area);
    }

    private void DibujarPasillos(
        Dictionary<string, SalaVisual> salasPorId,
        Dictionary<string, ZonaVisual> zonasVisuales,
        float escala)
    {
        if (layout.corridors == null)
            return;

        foreach (PasilloVisual pasillo in layout.corridors)
        {
            if (pasillo == null ||
                !salasPorId.TryGetValue(pasillo.from, out SalaVisual origen) ||
                !salasPorId.TryGetValue(pasillo.to, out SalaVisual destino) ||
                (!ZonaVisible(origen.zoneId) || !ZonaVisible(destino.zoneId)))
                continue;

            bool frontera = ZonaEsFrontera(origen.zoneId) || ZonaEsFrontera(destino.zoneId);
            Color color = frontera
                ? new Color(0.20f, 0.23f, 0.27f, 0.75f)
                : ObtenerColorZona(origen.zoneId, zonasVisuales, new Color(0.55f, 0.65f, 0.68f, 0.75f));

            if (pasillo.segments == null)
                continue;
            foreach (SegmentoVisual tramo in pasillo.segments)
            {
                if (tramo == null)
                    continue;

                CrearRectanguloMapa(
                    "Pasillo_" + pasillo.from + "_" + pasillo.to,
                    new Rect(tramo.x, tramo.y, tramo.width, tramo.height),
                    escala,
                    color,
                    false);
            }
        }
    }

    private void DibujarAtajos(AtajoVisual[] atajos, float escala)
    {
        foreach (AtajoVisual atajo in atajos)
        {
            if (atajo == null || string.IsNullOrWhiteSpace(atajo.path) ||
                (!ZonaVisible(atajo.from) || !ZonaVisible(atajo.to)))
                continue;

            DibujarRuta(atajo.path, escala, colorAtajo, true);
        }
    }

    private void DibujarConductos(ConductoVisual[] conductos, float escala)
    {
        foreach (ConductoVisual conducto in conductos)
        {
            if (conducto != null && !string.IsNullOrWhiteSpace(conducto.path) &&
                ZonaVisible(conducto.zoneId))
                DibujarRuta(conducto.path, escala, new Color(0.84f, 0.71f, 0.39f, 0.78f), true);
        }
    }

    private void DibujarRuta(string ruta, float escala, Color color, bool discontinua = false)
    {
        if (string.IsNullOrWhiteSpace(ruta))
            return;

        List<Vector2> puntos = ObtenerPuntosRuta(ruta, escala);
        for (int i = 1; i < puntos.Count; i++)
        {
            if (discontinua)
                CrearLineaDiscontinua(puntos[i - 1], puntos[i], color);
            else
                CrearLinea(puntos[i - 1], puntos[i], color);
        }
    }

    private List<Vector2> ObtenerPuntosRuta(string ruta, float escala)
    {
        List<Vector2> puntos = new List<Vector2>();
        MatchCollection tokens = Regex.Matches(ruta, @"[MLC]|[-+]?(?:\d+\.?\d*|\.\d+)");
        Vector2 actual = Vector2.zero;
        int indice = 0;

        while (indice < tokens.Count)
        {
            string token = tokens[indice++].Value;
            if (token.Length != 1 || !char.IsLetter(token[0]))
                continue;

            char comando = token[0];
            if (comando == 'M' || comando == 'L')
            {
                if (indice + 1 >= tokens.Count ||
                    !float.TryParse(tokens[indice].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float x) ||
                    !float.TryParse(tokens[indice + 1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float y))
                    break;

                indice += 2;
                actual = new Vector2(x, y);
                puntos.Add(ConvertirPuntoMapa(actual, escala));
            }
            else if (comando == 'C')
            {
                if (indice + 5 >= tokens.Count)
                    break;

                float[] valores = new float[6];
                bool valido = true;
                for (int i = 0; i < valores.Length; i++)
                {
                    if (!float.TryParse(tokens[indice + i].Value, NumberStyles.Float,
                            CultureInfo.InvariantCulture, out valores[i]))
                    {
                        valido = false;
                        break;
                    }
                }
                if (!valido)
                    break;

                indice += 6;
                Vector2 inicio = actual;
                Vector2 controlUno = new Vector2(valores[0], valores[1]);
                Vector2 controlDos = new Vector2(valores[2], valores[3]);
                Vector2 final = new Vector2(valores[4], valores[5]);
                for (int paso = 1; paso <= 16; paso++)
                {
                    float t = paso / 16f;
                    float inversa = 1f - t;
                    Vector2 punto = inversa * inversa * inversa * inicio +
                                    3f * inversa * inversa * t * controlUno +
                                    3f * inversa * t * t * controlDos +
                                    t * t * t * final;
                    puntos.Add(ConvertirPuntoMapa(punto, escala));
                }
                actual = final;
            }
            else
            {
                break;
            }
        }

        return puntos;
    }

    private void CrearLineaDiscontinua(Vector2 origen, Vector2 destino, Color color)
    {
        Vector2 delta = destino - origen;
        float longitud = delta.magnitude;
        if (longitud <= 0.01f)
            return;

        Vector2 direccion = delta / longitud;
        const float largoSegmento = 7f;
        const float hueco = 5f;
        for (float inicio = 0f; inicio < longitud; inicio += largoSegmento + hueco)
        {
            float largo = Mathf.Min(largoSegmento, longitud - inicio);
            CrearLinea(origen + direccion * inicio, origen + direccion * (inicio + largo), color);
        }
    }

    private void DibujarSalas(SalaVisual[] salas, Dictionary<string, ZonaVisual> zonasVisuales, float escala)
    {
        foreach (SalaVisual sala in salas)
        {
            if (sala == null || !ZonaVisible(sala.zoneId))
                continue;

            bool conocida = ZonaVisitada(sala.zoneId);
            Color color = conocida
                ? ObtenerColorZona(sala.zoneId, zonasVisuales, colorFrontera)
                : new Color(0.13f, 0.15f, 0.18f, 0.95f);
            Color borde = conocida
                ? ObtenerColorBordeZona(sala.zoneId, zonasVisuales, Color.white)
                : new Color(0.35f, 0.39f, 0.44f, 0.8f);

            GameObject objeto = CrearRectanguloMapa(
                "Sala_" + sala.id,
                new Rect(sala.x, sala.y, sala.width, sala.height),
                escala,
                color,
                conocida);

            Outline outline = objeto.AddComponent<Outline>();
            outline.effectColor = sala.id == idSalaSeleccionada ? colorZonaActual : borde;
            outline.effectDistance = sala.id == idSalaSeleccionada
                ? new Vector2(3f, -3f)
                : new Vector2(1f, -1f);

            if (conocida)
            {
                NodoMapaUI2D nodo = objeto.AddComponent<NodoMapaUI2D>();
                nodo.ConfigurarSala(this, sala.zoneId, sala.id);
                nodos[sala.id] = objeto.GetComponent<Image>();
                if (sala.width >= 70f && sala.height >= 36f)
                    CrearEtiqueta(objeto.transform, sala.name, 9, Color.white);
            }
        }
    }

    private void DibujarEtiquetasDeZona(ZonaVisual[] zonasVisuales, float escala)
    {
        foreach (ZonaVisual zona in zonasVisuales)
        {
            if (zona == null || !ZonaVisible(zona.id))
                continue;

            bool conocida = ZonaVisitada(zona.id);
            string nombre = conocida ? zona.name : "Sin explorar";
            Color color = conocida ? Color.white : new Color(0.48f, 0.53f, 0.59f);
            GameObject objeto = CrearObjetoUI("EtiquetaZona_" + zona.id, contenedor, false);
            RectTransform rect = objeto.GetComponent<RectTransform>();
            rect.anchoredPosition = ConvertirPuntoMapa(new Vector2(zona.labelX, zona.labelY), escala);
            rect.sizeDelta = new Vector2(210f, 24f);
            CrearEtiqueta(objeto.transform, zona.number + ". " + nombre, 13, color);
            generados.Add(objeto);
        }
    }

    private void DibujarBloqueos(BloqueoVisual[] bloqueos, float escala)
    {
        foreach (BloqueoVisual bloqueo in bloqueos)
        {
            if (bloqueo == null || bloqueo.zoneIds == null || !TodasZonasVisibles(bloqueo.zoneIds))
                continue;

            Color color = Color.white;
            if (!ColorUtility.TryParseHtmlString(bloqueo.color, out color))
                color = colorAtajo;

            GameObject objeto = CrearObjetoUI("Bloqueo_" + bloqueo.label, contenedor, true);
            RectTransform rect = objeto.GetComponent<RectTransform>();
            rect.anchoredPosition = ConvertirPuntoMapa(new Vector2(bloqueo.x, bloqueo.y), escala);
            rect.sizeDelta = new Vector2(Mathf.Max(58f, bloqueo.label.Length * 7f + 16f), 22f);
            objeto.GetComponent<Image>().color = new Color(0.04f, 0.06f, 0.09f, 0.95f);
            objeto.GetComponent<Image>().raycastTarget = false;
            CrearEtiqueta(objeto.transform, bloqueo.label, 9, color);
            generados.Add(objeto);
        }
    }

    private void DibujarMarcadores(MarcadorVisual[] marcadores, float escala)
    {
        foreach (MarcadorVisual marcador in marcadores)
        {
            if (marcador == null || !ZonaVisitada(marcador.zoneId))
                continue;

            Color color = ColorMarcador(marcador.kind);
            float tamano = marcador.kind == "final" ? 20f : 13f;
            GameObject objeto = CrearObjetoUI("Marcador_" + marcador.kind, contenedor, true);
            RectTransform rect = objeto.GetComponent<RectTransform>();
            rect.anchoredPosition = ConvertirPuntoMapa(new Vector2(marcador.x, marcador.y), escala);
            rect.sizeDelta = Vector2.one * tamano;
            objeto.GetComponent<Image>().color = color;
            objeto.GetComponent<Image>().raycastTarget = false;
            Outline borde = objeto.AddComponent<Outline>();
            borde.effectColor = new Color(0.04f, 0.06f, 0.08f, 0.95f);
            borde.effectDistance = new Vector2(1f, -1f);
            generados.Add(objeto);
        }
    }

    private void DibujarControles(Vector2 area)
    {
        string[] nombres = { "Ruta", "Atajos", "Bloqueos", "Marcadores", "Etiquetas", "Conductos" };
        for (int indice = 0; indice < nombres.Length; indice++)
        {
            int captura = indice;
            GameObject objeto = CrearObjetoUI("ControlMapa_" + nombres[indice], contenedor, true);
            RectTransform rect = objeto.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(
                -area.x * 0.5f + margen + 45f + indice * 94f,
                area.y * 0.5f - margen * 0.5f);
            rect.sizeDelta = new Vector2(86f, 26f);
            Image fondo = objeto.GetComponent<Image>();
            fondo.color = ColorSeleccionControl(captura);
            Button boton = objeto.AddComponent<Button>();
            boton.targetGraphic = fondo;
            boton.onClick.AddListener(() => CambiarControl(captura));
            CrearEtiqueta(objeto.transform, nombres[indice], 10, Color.white);
            generados.Add(objeto);
        }
    }

    private void CambiarControl(int indice)
    {
        switch (indice)
        {
            case 0: mostrarRutaCritica = !mostrarRutaCritica; break;
            case 1: mostrarAtajos = !mostrarAtajos; break;
            case 2: mostrarBloqueos = !mostrarBloqueos; break;
            case 3: mostrarMarcadores = !mostrarMarcadores; break;
            case 4: mostrarEtiquetas = !mostrarEtiquetas; break;
            case 5: mostrarConductos = !mostrarConductos; break;
        }
        Reconstruir();
    }

    private Color ColorSeleccionControl(int indice)
    {
        bool activo = indice == 0 ? mostrarRutaCritica :
                      indice == 1 ? mostrarAtajos :
                      indice == 2 ? mostrarBloqueos :
                      indice == 3 ? mostrarMarcadores :
                      indice == 4 ? mostrarEtiquetas : mostrarConductos;
        return activo ? new Color(0.18f, 0.23f, 0.27f, 0.96f) :
                        new Color(0.07f, 0.09f, 0.12f, 0.92f);
    }

    private GameObject CrearRectanguloMapa(
        string nombre,
        Rect rectMapa,
        float escala,
        Color color,
        bool recibeEventos)
    {
        GameObject objeto = CrearObjetoUI(nombre, contenedor, true);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchoredPosition = ConvertirPuntoMapa(rectMapa.center, escala);
        rect.sizeDelta = new Vector2(rectMapa.width * escala, rectMapa.height * escala);
        Image imagen = objeto.GetComponent<Image>();
        imagen.color = color;
        imagen.raycastTarget = recibeEventos;
        generados.Add(objeto);
        return objeto;
    }

    private GameObject CrearObjetoUI(string nombre, Transform padre, bool conImagen)
    {
        GameObject objeto = conImagen
            ? new GameObject(nombre, typeof(RectTransform), typeof(Image))
            : new GameObject(nombre, typeof(RectTransform));
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        return objeto;
    }

    private void CrearEtiqueta(Transform padre, string texto, int tamano, Color color)
    {
        GameObject objeto = new GameObject("Etiqueta", typeof(RectTransform), typeof(Text));
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(3f, 1f);
        rect.offsetMax = new Vector2(-3f, -1f);
        Text etiqueta = objeto.GetComponent<Text>();
        if (mapaFont == null)
            mapaFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        etiqueta.font = mapaFont;
        etiqueta.text = texto;
        etiqueta.fontSize = tamano;
        etiqueta.color = color;
        etiqueta.alignment = TextAnchor.MiddleCenter;
        etiqueta.resizeTextForBestFit = true;
        etiqueta.resizeTextMinSize = 7;
        etiqueta.resizeTextMaxSize = tamano;
        etiqueta.raycastTarget = false;
    }

    private bool TodasZonasVisibles(string[] ids)
    {
        if (ids == null || ids.Length == 0)
            return false;

        foreach (string id in ids)
        {
            if (!ZonaVisible(id))
                return false;
        }
        return true;
    }

    private bool ZonaVisible(string idZona)
    {
        return ZonaVisitada(idZona) || ZonaEsFrontera(idZona);
    }

    private bool ZonaVisitada(string idZona)
    {
        return idZona == mapa.IdZonaInicial || ServicioMapaMundo2D.EstaDescubierta(idZona);
    }

    private bool ZonaEsFrontera(string idZona)
    {
        if (mapa == null || string.IsNullOrWhiteSpace(idZona) || ZonaVisitada(idZona))
            return false;
        if (ServicioMapaMundo2D.EsFrontera(idZona))
            return true;

        foreach (DefinicionZona2D vecina in mapa.ObtenerVecinas(idZona))
        {
            if (vecina != null && ZonaVisitada(vecina.IdZona))
                return true;
        }
        return false;
    }

    private Color ObtenerColorZona(
        string idZona,
        Dictionary<string, ZonaVisual> visuales,
        Color colorPorDefecto)
    {
        if (visuales.TryGetValue(idZona, out ZonaVisual zona) &&
            ColorUtility.TryParseHtmlString(zona.fill, out Color color))
            return color;

        DefinicionZona2D datos = mapa.ObtenerZona(idZona);
        return datos != null ? datos.ColorMapa : colorPorDefecto;
    }

    private static Color ObtenerColorBordeZona(
        string idZona,
        Dictionary<string, ZonaVisual> visuales,
        Color colorPorDefecto)
    {
        return visuales.TryGetValue(idZona, out ZonaVisual zona) &&
               ColorUtility.TryParseHtmlString(zona.stroke, out Color color)
            ? color
            : colorPorDefecto;
    }

    private static Color ColorMarcador(string tipo)
    {
        switch (tipo)
        {
            case "bench": return new Color(0.50f, 0.88f, 0.65f);
            case "ability": return new Color(0.49f, 0.85f, 1f);
            case "upgrade": return new Color(1f, 0.55f, 0.63f);
            case "guardian": return new Color(0.94f, 0.42f, 0.42f);
            case "final": return new Color(1f, 0.88f, 0.54f);
            case "optional": return new Color(0.85f, 0.65f, 0.35f);
            default: return Color.white;
        }
    }

    private Vector2 ConvertirPuntoMapa(Vector2 punto, float escala)
    {
        return new Vector2(
            (punto.x - layout.viewBox.width * 0.5f) * escala,
            (layout.viewBox.height * 0.5f - punto.y) * escala);
    }

    public void SeleccionarSala(string idZona, string idSala)
    {
        if (layout == null || mapa == null)
            return;

        idSeleccionada = idZona;
        idSalaSeleccionada = idSala;
        SalaVisual sala = null;
        foreach (SalaVisual candidata in layout.rooms)
        {
            if (candidata != null && candidata.id == idSala)
            {
                sala = candidata;
                break;
            }
        }

        DefinicionZona2D zona = mapa.ObtenerZona(idZona);
        if (sala == null || zona == null)
            return;

        string texto = zona.NombreZona + " · Sala " + idSala.ToUpperInvariant() +
                       ": " + sala.name + ". " + sala.role + ". " + sala.detail;
        InterfazJuego2D.MostrarMensaje(texto, 6f);
        Reconstruir();
    }

    public void ResaltarSala(string idSala, bool activo)
    {
        if (idSala == idSalaSeleccionada)
            return;

        if (nodos.TryGetValue(idSala, out Image imagen))
            imagen.transform.localScale = activo ? Vector3.one * 1.15f : Vector3.one;
    }

    public void Seleccionar(string idZona)
    {
        idSeleccionada = idZona;

        DefinicionZona2D zona = mapa != null ? mapa.ObtenerZona(idZona) : null;
        if (zona == null)
            return;

        string estado;
        if (ZonaVisitada(idZona))
            estado = "Zona visitada.";
        else if (ZonaEsFrontera(idZona))
            estado = "Ruta conocida, zona sin explorar.";
        else
            estado = "Sin explorar.";

        string texto = zona.NombreZona + ". " + estado;
        if (zona.TieneJefe)
            texto += " Tiene jefe.";
        if (!zona.TieneEscena)
            texto += " (Aun no construida.)";

        InterfazJuego2D.MostrarMensaje(texto, 4f);
    }

    public void Resaltar(string idZona, bool activo)
    {
        if (idZona == idSeleccionada)
            return;

        if (nodos.TryGetValue(idZona, out Image imagen))
            imagen.transform.localScale = activo ? Vector3.one * 1.15f : Vector3.one;
    }

    private void DibujarConexiones(Dictionary<string, Vector2> centros)
    {
        HashSet<string> dibujadas = new HashSet<string>();

        foreach (DefinicionZona2D zona in mapa.Zonas)
        {
            if (zona == null)
                continue;

            foreach (ConexionMapa2D conexion in zona.Conexiones)
            {
                if (conexion == null)
                    continue;

                string destino = conexion.IdZonaDestino;
                if (!centros.ContainsKey(destino) || !centros.ContainsKey(zona.IdZona))
                    continue;

                string clave = string.CompareOrdinal(zona.IdZona, destino) < 0
                    ? zona.IdZona + "|" + destino
                    : destino + "|" + zona.IdZona;

                if (!dibujadas.Add(clave))
                    continue;

                bool origenConocida = ZonaVisitada(zona.IdZona);
                bool destinoConocida = ZonaVisitada(destino);
                if (!origenConocida && !destinoConocida)
                    continue;

                bool tocaFrontera = ZonaEsFrontera(zona.IdZona) || ZonaEsFrontera(destino);

                Color color = tocaFrontera
                    ? colorFrontera
                    : conexion.EsAtajo ? colorAtajo : colorConexion;

                CrearLinea(centros[zona.IdZona], centros[destino], color);
            }
        }
    }

    private void DibujarNodos(Dictionary<string, Vector2> centros, Dictionary<string, Vector2> tamanos)
    {
        foreach (DefinicionZona2D zona in mapa.Zonas)
        {
            if (zona == null)
                continue;

            bool conocida = ZonaVisitada(zona.IdZona);
            bool frontera = ZonaEsFrontera(zona.IdZona);
            if (!conocida && !frontera)
                continue;

            GameObject objeto = new GameObject("Zona_" + zona.IdZona,
                typeof(RectTransform), typeof(Image));
            objeto.transform.SetParent(contenedor, false);

            RectTransform rect = (RectTransform)objeto.transform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = centros[zona.IdZona];
            rect.sizeDelta = tamanos[zona.IdZona];

            Image imagen = objeto.GetComponent<Image>();
            imagen.raycastTarget = conocida;

            if (zona.TieneJefe)
            {
                Outline borde = objeto.AddComponent<Outline>();
                borde.effectColor = colorJefe;
                borde.effectDistance = new Vector2(2f, -2f);
            }

            NodoMapaUI2D nodo = objeto.AddComponent<NodoMapaUI2D>();
            nodo.Configurar(this, zona.IdZona);

            nodos[zona.IdZona] = imagen;
        }
    }

    private void CrearLinea(Vector2 origen, Vector2 destino, Color color)
    {
        GameObject objeto = new GameObject("Conexion", typeof(RectTransform), typeof(Image));
        objeto.transform.SetParent(contenedor, false);

        RectTransform rect = (RectTransform)objeto.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        Vector2 delta = destino - origen;
        rect.anchoredPosition = (origen + destino) * 0.5f;
        rect.sizeDelta = new Vector2(delta.magnitude, grosorConexion);
        rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);

        Image imagen = objeto.GetComponent<Image>();
        imagen.color = color;
        imagen.raycastTarget = false;

        generados.Add(objeto);
    }

    private void ActualizarColores()
    {
        if (mapa == null)
            return;

        string idActual = ServicioMapaMundo2D.ZonaActual != null
            ? ServicioMapaMundo2D.ZonaActual.IdZona
            : null;

        foreach (KeyValuePair<string, Image> par in nodos)
        {
            DefinicionZona2D zona = mapa.ObtenerZona(par.Key);
            if (zona == null)
                continue;

            if (!ZonaVisitada(par.Key))
                par.Value.color = colorFrontera;
            else if (par.Key == idActual)
                par.Value.color = colorZonaActual;
            else
                par.Value.color = zona.ColorMapa;
        }
    }

    private Rect CalcularLimites()
    {
        Rect limites = new Rect(0f, 0f, 0f, 0f);
        bool inicializado = false;

        foreach (DefinicionZona2D zona in mapa.Zonas)
        {
            if (zona == null)
                continue;

            Rect rectZona = zona.RectMapa;
            if (!inicializado)
            {
                limites = rectZona;
                inicializado = true;
                continue;
            }

            limites = Rect.MinMaxRect(
                Mathf.Min(limites.xMin, rectZona.xMin),
                Mathf.Min(limites.yMin, rectZona.yMin),
                Mathf.Max(limites.xMax, rectZona.xMax),
                Mathf.Max(limites.yMax, rectZona.yMax));
        }

        return limites;
    }

    private Vector2 ObtenerAreaContenedor()
    {
        Rect rect = contenedor.rect;
        Vector2 area = new Vector2(rect.width - margen * 2f, rect.height - margen * 2f);

        if (area.x <= 0f || area.y <= 0f)
            area = new Vector2(360f, 240f);

        return area;
    }

    private static Vector2 PosicionEnContenedor(Rect rectZona, Rect limites, Vector2 area)
    {
        float nx = Mathf.InverseLerp(limites.xMin, limites.xMax, rectZona.center.x);
        float ny = Mathf.InverseLerp(limites.yMin, limites.yMax, rectZona.center.y);
        return new Vector2(-area.x * 0.5f + nx * area.x, -area.y * 0.5f + ny * area.y);
    }

    private Vector2 TamanoEnContenedor(Rect rectZona, Rect limites, Vector2 area)
    {
        float escalaX = limites.width > 0f ? area.x / limites.width : 1f;
        float escalaY = limites.height > 0f ? area.y / limites.height : 1f;
        float escala = Mathf.Min(escalaX, escalaY);

        return new Vector2(
            Mathf.Max(tamanoMinimoNodo, rectZona.width * escala),
            Mathf.Max(tamanoMinimoNodo, rectZona.height * escala));
    }

    private void Limpiar()
    {
        foreach (GameObject objeto in generados)
        {
            if (objeto == null)
                continue;

            if (Application.isPlaying)
                Destroy(objeto);
            else
                DestroyImmediate(objeto);
        }

        generados.Clear();
        nodos.Clear();
    }
}
