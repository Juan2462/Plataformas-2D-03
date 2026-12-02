using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DisallowMultipleComponent]
public sealed class ControladorMenuJugador2D : MonoBehaviour
{
    [System.Serializable]
    public struct VistaRanuraUI
    {
        public Button boton;
        public Image icono;
        public Image marcoSeleccion;
        public TMP_Text textoCantidad;
    }

    [System.Serializable]
    public struct VistaHechizoUI
    {
        public Button boton;
        public Image icono;
        public Image marcoEquipado;
    }

    [Header("Referencias del jugador")]
    [SerializeField] private Jugador2D jugador;
    [SerializeField] private InventarioJugador2D inventario;

    [Header("Catálogo visual de objetos / armas / llaves (opcional)")]
    [SerializeField] private List<RanuraInventario2D> catalogoVisualObjetos = new List<RanuraInventario2D>();

    [Header("Ranuras de inventario en el menú")]
    [SerializeField] private List<VistaRanuraUI> ranurasUI = new List<VistaRanuraUI>();

    [Header("Hechizos en el menú")]
    [SerializeField] private List<DatosHechizoUI2D> hechizosDisponibles = new List<DatosHechizoUI2D>();
    [SerializeField] private List<string> idsHechizosDesbloqueados = new List<string>();
    [SerializeField] private int indiceHechizoEquipado;
    [SerializeField] private List<VistaHechizoUI> hechizosUI = new List<VistaHechizoUI>();

    [Header("Panel de detalle y monedas (opcional)")]
    [SerializeField] private TMP_Text textoTituloSeleccion;
    [SerializeField] private TMP_Text textoDescripcionSeleccion;
    [SerializeField] private TMP_Text textoMonedas;

    private int ranuraSeleccionada = -1;
    private int ultimoConteoObjetos = -1;
    private int ultimasMonedas = -1;

    public int IndiceHechizoEquipado => indiceHechizoEquipado;
    public DatosHechizoUI2D HechizoEquipado =>
        (hechizosDisponibles != null && indiceHechizoEquipado >= 0 && indiceHechizoEquipado < hechizosDisponibles.Count)
            ? hechizosDisponibles[indiceHechizoEquipado]
            : default;

    private void Awake()
    {
        if (jugador == null)
            jugador = FindFirstObjectByType<Jugador2D>();

        if (inventario == null && jugador != null)
            inventario = jugador.GetComponent<InventarioJugador2D>();

        RegistrarBotones();
    }

    private void OnEnable()
    {
        RefrescarTodo();
    }

    private void Update()
    {
        if (inventario == null)
            return;

        int conteoActual = inventario.Objetos != null ? inventario.Objetos.Count : 0;
        if (conteoActual != ultimoConteoObjetos || inventario.Monedas != ultimasMonedas)
        {
            RefrescarTodo();
        }
    }

    private void RegistrarBotones()
    {
        for (int i = 0; i < ranurasUI.Count; i++)
        {
            int idx = i;
            if (ranurasUI[i].boton != null)
                ranurasUI[i].boton.onClick.AddListener(() => SeleccionarRanura(idx));
        }

        for (int i = 0; i < hechizosUI.Count; i++)
        {
            int idx = i;
            if (hechizosUI[i].boton != null)
                hechizosUI[i].boton.onClick.AddListener(() => EquiparHechizoDesdeMenu(idx));
        }
    }

    public void RefrescarTodo()
    {
        RefrescarMonedas();
        RefrescarRanuras();
        RefrescarHechizos();

        if (inventario != null)
        {
            ultimoConteoObjetos = inventario.Objetos != null ? inventario.Objetos.Count : 0;
            ultimasMonedas = inventario.Monedas;
        }
    }

    private void RefrescarMonedas()
    {
        if (textoMonedas != null && inventario != null)
            textoMonedas.text = inventario.Monedas.ToString();
    }

    private bool TryBuscarVisualPorId(string id, out RanuraInventario2D visual)
    {
        visual = default;
        if (string.IsNullOrWhiteSpace(id) || catalogoVisualObjetos == null)
            return false;

        for (int i = 0; i < catalogoVisualObjetos.Count; i++)
        {
            if (catalogoVisualObjetos[i].idObjeto == id)
            {
                visual = catalogoVisualObjetos[i];
                return true;
            }
        }
        return false;
    }

    private void RefrescarRanuras()
    {
        if (inventario == null)
            return;

        var objetos = inventario.Objetos;
        for (int i = 0; i < ranurasUI.Count; i++)
        {
            VistaRanuraUI vista = ranurasUI[i];
            bool tieneEntrada = objetos != null && i < objetos.Count && objetos[i] != null && objetos[i].Cantidad > 0;

            Sprite iconoSprite = null;
            bool esApilable = true;

            if (tieneEntrada && TryBuscarVisualPorId(objetos[i].Id, out RanuraInventario2D visual))
            {
                iconoSprite = visual.icono;
                esApilable = visual.apilable;
            }

            if (vista.icono != null)
            {
                vista.icono.sprite = iconoSprite;
                vista.icono.enabled = tieneEntrada && iconoSprite != null;
            }

            if (vista.textoCantidad != null)
            {
                bool mostrarCant = tieneEntrada && esApilable && objetos[i].Cantidad > 1;
                vista.textoCantidad.gameObject.SetActive(mostrarCant);
                if (mostrarCant)
                    vista.textoCantidad.text = objetos[i].Cantidad.ToString();
            }

            if (vista.marcoSeleccion != null)
                vista.marcoSeleccion.enabled = (i == ranuraSeleccionada);
        }
    }

    private bool EstaHechizoDesbloqueado(string idHechizo)
    {
        return !string.IsNullOrWhiteSpace(idHechizo) &&
               idsHechizosDesbloqueados != null &&
               idsHechizosDesbloqueados.Contains(idHechizo);
    }

    private void RefrescarHechizos()
    {
        for (int i = 0; i < hechizosUI.Count; i++)
        {
            VistaHechizoUI vista = hechizosUI[i];
            bool existe = hechizosDisponibles != null &&
                          i < hechizosDisponibles.Count &&
                          !string.IsNullOrWhiteSpace(hechizosDisponibles[i].idHechizo);
            bool desbloqueado = existe && EstaHechizoDesbloqueado(hechizosDisponibles[i].idHechizo);

            if (vista.icono != null)
            {
                vista.icono.sprite = existe ? hechizosDisponibles[i].icono : null;
                vista.icono.enabled = existe && vista.icono.sprite != null;
                vista.icono.color = desbloqueado ? Color.white : new Color(1f, 1f, 1f, 0.25f);
            }

            if (vista.boton != null)
                vista.boton.interactable = desbloqueado;

            if (vista.marcoEquipado != null)
                vista.marcoEquipado.enabled = desbloqueado && (i == indiceHechizoEquipado);
        }
    }

    public void SeleccionarRanura(int indice)
    {
        ranuraSeleccionada = indice;
        RefrescarRanuras();

        if (inventario == null || inventario.Objetos == null || indice < 0 || indice >= inventario.Objetos.Count)
        {
            EstablecerDetalle("", "");
            return;
        }

        var entrada = inventario.Objetos[indice];
        if (entrada == null || entrada.Cantidad <= 0)
        {
            EstablecerDetalle("", "");
            return;
        }

        if (TryBuscarVisualPorId(entrada.Id, out RanuraInventario2D visual))
        {
            string nombre = string.IsNullOrWhiteSpace(visual.nombreMostrar) ? entrada.Id : visual.nombreMostrar;
            EstablecerDetalle(nombre, "Cantidad: " + entrada.Cantidad);
        }
        else
        {
            EstablecerDetalle(entrada.Id, "Cantidad: " + entrada.Cantidad);
        }
    }

    public void EquiparHechizoDesdeMenu(int indice)
    {
        if (hechizosDisponibles == null || indice < 0 || indice >= hechizosDisponibles.Count)
            return;

        DatosHechizoUI2D h = hechizosDisponibles[indice];
        if (!EstaHechizoDesbloqueado(h.idHechizo))
            return;

        indiceHechizoEquipado = indice;
        RefrescarHechizos();
        EstablecerDetalle(h.nombreMostrar, h.descripcion);
    }

    private void EstablecerDetalle(string titulo, string descripcion)
    {
        if (textoTituloSeleccion != null)
            textoTituloSeleccion.text = titulo;
        if (textoDescripcionSeleccion != null)
            textoDescripcionSeleccion.text = descripcion;
    }
}