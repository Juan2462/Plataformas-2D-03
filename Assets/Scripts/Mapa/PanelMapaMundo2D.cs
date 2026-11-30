using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Dibuja el mapa del mundo dentro de un RectTransform usando solo zonas
/// conocidas: las visitadas con su color y nombre, las que tocan una zona
/// conocida como silueta apagada, y nada mas. El resto del mundo no existe
/// hasta que el jugador lo pisa.
///
/// No guarda estado: se reconstruye al abrir y lee siempre de
/// ServicioMapaMundo2D y ProgresoPartida2D.
/// </summary>
public sealed class PanelMapaMundo2D : MonoBehaviour
{
    [Header("Datos")]
    [SerializeField] private MapaMundo2D mapa;
    [SerializeField] private RectTransform contenedor;
    [SerializeField] private GameObject panel;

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

    private readonly List<GameObject> generados = new List<GameObject>();
    private readonly Dictionary<string, Image> nodos = new Dictionary<string, Image>();
    private string idSeleccionada;

    public string IdZonaSeleccionada => idSeleccionada;
    public bool Visible => panel != null && panel.activeSelf;
    public bool HayMapa => mapa != null;

    private void Awake()
    {
        if (contenedor == null)
            contenedor = transform as RectTransform;

        if (panel == null)
            panel = gameObject;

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

    public void Seleccionar(string idZona)
    {
        idSeleccionada = idZona;

        DefinicionZona2D zona = mapa != null ? mapa.ObtenerZona(idZona) : null;
        if (zona == null)
            return;

        string estado;
        if (ServicioMapaMundo2D.EstaDescubierta(idZona))
            estado = "Zona visitada.";
        else if (ServicioMapaMundo2D.EsFrontera(idZona))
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

                bool origenConocida = ServicioMapaMundo2D.EstaDescubierta(zona.IdZona);
                bool destinoConocida = ServicioMapaMundo2D.EstaDescubierta(destino);
                if (!origenConocida && !destinoConocida)
                    continue;

                bool tocaFrontera = ServicioMapaMundo2D.EsFrontera(zona.IdZona) ||
                                    ServicioMapaMundo2D.EsFrontera(destino);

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

            bool conocida = ServicioMapaMundo2D.EstaDescubierta(zona.IdZona);
            bool frontera = ServicioMapaMundo2D.EsFrontera(zona.IdZona);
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
            generados.Add(objeto);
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

            if (!ServicioMapaMundo2D.EstaDescubierta(par.Key))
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
