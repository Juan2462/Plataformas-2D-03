using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Panel simple de inventario (texto + monedas).
/// Asigna referencias en el Inspector o deja que busque al jugador.
/// Toggle: tecla I o acción opcional.
/// </summary>
[DisallowMultipleComponent]
public class UIInventarioSimple2D : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private InventarioJugador2D inventario;
    [SerializeField] private CatalogoObjetos2D catalogo;
    [SerializeField] private GameObject panelRaiz;
    [SerializeField] private Text textoMonedas;
    [SerializeField] private Text textoContenido;
    [SerializeField] private Key teclaToggle = Key.I;

    [Header("Comportamiento")]
    [SerializeField] private bool pausarAlAbrir = false;
    [SerializeField] private bool empezarCerrado = true;

    private bool abierto;
    private float escalaTiempoPrevia = 1f;

    private void Awake()
    {
        if (inventario == null)
        {
            Jugador2D jugador = FindFirstObjectByType<Jugador2D>();
            if (jugador != null)
                inventario = jugador.GetComponent<InventarioJugador2D>();
        }

        if (catalogo == null && inventario != null)
            catalogo = inventario.Catalogo;

        catalogo?.Inicializar();

        if (panelRaiz == null)
            panelRaiz = gameObject;

        abierto = !empezarCerrado && panelRaiz.activeSelf;
        AplicarVisibilidad();
    }

    private void OnEnable()
    {
        if (inventario != null)
            inventario.InventarioCambiado += Refrescar;
        Refrescar();
    }

    private void OnDisable()
    {
        if (inventario != null)
            inventario.InventarioCambiado -= Refrescar;

        if (pausarAlAbrir && abierto)
            Time.timeScale = escalaTiempoPrevia;
    }

    private void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado != null && teclado[teclaToggle].wasPressedThisFrame)
            Alternar();
    }

    public void Alternar()
    {
        abierto = !abierto;
        AplicarVisibilidad();
        if (abierto)
            Refrescar();
    }

    public void Abrir()
    {
        abierto = true;
        AplicarVisibilidad();
        Refrescar();
    }

    public void Cerrar()
    {
        abierto = false;
        AplicarVisibilidad();
    }

    private void AplicarVisibilidad()
    {
        if (panelRaiz != null)
            panelRaiz.SetActive(abierto);

        if (!pausarAlAbrir)
            return;

        if (abierto)
        {
            escalaTiempoPrevia = Time.timeScale > 0.01f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = escalaTiempoPrevia;
        }
    }

    public void Refrescar()
    {
        if (inventario == null)
            return;

        if (textoMonedas != null)
            textoMonedas.text = "Ecos: " + inventario.Monedas;

        if (textoContenido == null)
            return;

        var sb = new StringBuilder(256);
        sb.AppendLine("— Llaves —");
        AppendLista(sb, inventario.Llaves);
        sb.AppendLine("— Armas —");
        AppendLista(sb, inventario.Armas);
        sb.AppendLine("— Objetos —");
        AppendLista(sb, inventario.Objetos);
        textoContenido.text = sb.ToString();
    }

    private void AppendLista(StringBuilder sb, System.Collections.Generic.IReadOnlyList<EntradaInventario2D> lista)
    {
        if (lista == null || lista.Count == 0)
        {
            sb.AppendLine("  (vacío)");
            return;
        }

        for (int i = 0; i < lista.Count; i++)
        {
            EntradaInventario2D e = lista[i];
            if (e == null)
                continue;

            string nombre = e.Id;
            if (catalogo != null && catalogo.IntentarObtener(e.Id, out DefinicionObjeto2D def))
                nombre = def.NombreMostrar;

            sb.Append("  ").Append(nombre).Append(" x").Append(e.Cantidad).AppendLine();
        }
    }
}
