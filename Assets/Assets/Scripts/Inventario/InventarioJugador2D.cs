using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EntradaInventario2D
{
    [SerializeField] private string id;
    [SerializeField, Min(1)] private int cantidad = 1;

    public string Id => id;
    public int Cantidad => cantidad;

    public EntradaInventario2D(string id, int cantidad)
    {
        this.id = id;
        this.cantidad = Mathf.Max(1, cantidad);
    }

    public void Agregar(int cantidadExtra)
    {
        cantidad += Mathf.Max(0, cantidadExtra);
    }

    public void Quitar(int cantidadQuitar)
    {
        cantidad -= Mathf.Max(0, cantidadQuitar);
    }
}

public enum TipoEntradaInventario2D
{
    Llave,
    Arma,
    Objeto
}

/// <summary>
/// Inventario del jugador: monedas, llaves, armas y objetos.
/// Emite eventos para UI y guarda en PlayerPrefs.
/// </summary>
[DisallowMultipleComponent]
public class InventarioJugador2D : MonoBehaviour
{
    [Header("Guardado")]
    [SerializeField] private string idGuardado = "Jugador";
    [Tooltip("Si está activo, el inventario se guarda dentro de ProgresoPartida2D (recomendado).")]
    [SerializeField] private bool usarProgresoPartida = true;
    [Tooltip("También escribe la clave legacy InventarioJugador2D_* (compat demo).")]
    [SerializeField] private bool tambienGuardarLegacy = true;

    [Header("Catálogo (opcional)")]
    [SerializeField] private CatalogoObjetos2D catalogo;

    [Header("Monedas")]
    [SerializeField, Min(0)] private int monedas;

    [Header("Listas")]
    [SerializeField] private List<EntradaInventario2D> llaves = new List<EntradaInventario2D>();
    [SerializeField] private List<EntradaInventario2D> armas = new List<EntradaInventario2D>();
    [SerializeField] private List<EntradaInventario2D> objetos = new List<EntradaInventario2D>();

    private const int VersionDatos = 2;
    private const string PrefijoClaveGuardado = "InventarioJugador2D_";

    public event Action InventarioCambiado;
    public event Action<int> MonedasCambiadas;
    public event Action<TipoEntradaInventario2D, string, int> EntradaAgregada;
    public event Action<TipoEntradaInventario2D, string, int> EntradaQuitada;

    public int Monedas => monedas;
    public IReadOnlyList<EntradaInventario2D> Llaves => llaves;
    public IReadOnlyList<EntradaInventario2D> Armas => armas;
    public IReadOnlyList<EntradaInventario2D> Objetos => objetos;
    public CatalogoObjetos2D Catalogo => catalogo;

    public bool TieneDatosGuardados =>
        !string.IsNullOrWhiteSpace(idGuardado) && PlayerPrefs.HasKey(ClaveGuardado);

    private string ClaveGuardado => PrefijoClaveGuardado + idGuardado;

    [Serializable]
    private class DatosGuardado
    {
        public int version = VersionDatos;
        public int monedas;
        public List<EntradaInventario2D> llaves;
        public List<EntradaInventario2D> armas;
        public List<EntradaInventario2D> objetos;
    }

    private void Awake()
    {
        if (catalogo != null)
            catalogo.Inicializar();
        Cargar();
    }

    /// <summary>Aplica un snapshot (desde ProgresoPartida o migración).</summary>
    public void AplicarDatosPersistentes(DatosInventarioPersistente2D datos, bool dispararEventos = true)
    {
        if (datos == null)
            return;

        monedas = Mathf.Max(0, datos.monedas);
        llaves = AListaEntradas(datos.llaves);
        armas = AListaEntradas(datos.armas);
        objetos = AListaEntradas(datos.objetos);

        if (dispararEventos)
        {
            MonedasCambiadas?.Invoke(monedas);
            InventarioCambiado?.Invoke();
        }
    }

    private static List<EntradaInventario2D> AListaEntradas(List<EntradaInventarioPersistente2D> origen)
    {
        var lista = new List<EntradaInventario2D>();
        if (origen == null)
            return lista;

        for (int i = 0; i < origen.Count; i++)
        {
            EntradaInventarioPersistente2D e = origen[i];
            if (e == null || string.IsNullOrWhiteSpace(e.id) || e.cantidad <= 0)
                continue;
            lista.Add(new EntradaInventario2D(e.id, e.cantidad));
        }
        return lista;
    }

    public void ConfigurarCatalogo(CatalogoObjetos2D nuevoCatalogo)
    {
        catalogo = nuevoCatalogo;
        catalogo?.Inicializar();
    }

    public void AgregarMonedas(int cantidad)
    {
        if (cantidad <= 0)
            return;

        monedas += cantidad;
        Guardar();
        MonedasCambiadas?.Invoke(monedas);
        InventarioCambiado?.Invoke();
    }

    public bool IntentarGastarMonedas(int cantidad)
    {
        if (cantidad < 0 || monedas < cantidad)
            return false;

        monedas -= cantidad;
        Guardar();
        MonedasCambiadas?.Invoke(monedas);
        InventarioCambiado?.Invoke();
        return true;
    }

    public void AgregarLlave(string id, int cantidad = 1)
    {
        if (AgregarALista(llaves, id, cantidad))
            NotificarAgregado(TipoEntradaInventario2D.Llave, id, cantidad);
    }

    public void AgregarArma(string id, int cantidad = 1)
    {
        if (AgregarALista(armas, id, cantidad))
            NotificarAgregado(TipoEntradaInventario2D.Arma, id, cantidad);
    }

    public void AgregarObjeto(string id, int cantidad = 1)
    {
        if (AgregarALista(objetos, id, cantidad))
            NotificarAgregado(TipoEntradaInventario2D.Objeto, id, cantidad);
    }

    /// <summary>Añade según la categoría de la definición del catálogo.</summary>
    public bool AgregarSegunDefinicion(string id, int cantidad = 1)
    {
        if (string.IsNullOrWhiteSpace(id) || cantidad <= 0)
            return false;

        if (catalogo != null && catalogo.IntentarObtener(id, out DefinicionObjeto2D def))
        {
            switch (def.Categoria)
            {
                case DefinicionObjeto2D.CategoriaObjeto.Llave:
                    AgregarLlave(id, cantidad);
                    return true;
                case DefinicionObjeto2D.CategoriaObjeto.Arma:
                    AgregarArma(id, cantidad);
                    return true;
                default:
                    AgregarObjeto(id, cantidad);
                    return true;
            }
        }

        AgregarObjeto(id, cantidad);
        return true;
    }

    public bool TieneLlave(string id) => ObtenerCantidad(llaves, id) > 0;
    public bool TieneArma(string id) => ObtenerCantidad(armas, id) > 0;
    public bool TieneObjeto(string id) => ObtenerCantidad(objetos, id) > 0;

    public int CantidadLlave(string id) => ObtenerCantidad(llaves, id);
    public int CantidadArma(string id) => ObtenerCantidad(armas, id);
    public int CantidadObjeto(string id) => ObtenerCantidad(objetos, id);

    public bool IntentarUsarLlave(string id)
    {
        if (!IntentarQuitarDeLista(llaves, id, 1))
            return false;

        Guardar();
        EntradaQuitada?.Invoke(TipoEntradaInventario2D.Llave, id, 1);
        InventarioCambiado?.Invoke();
        return true;
    }

    public bool IntentarQuitarArma(string id, int cantidad = 1) =>
        IntentarQuitarYGuardar(armas, TipoEntradaInventario2D.Arma, id, cantidad);

    public bool IntentarQuitarObjeto(string id, int cantidad = 1) =>
        IntentarQuitarYGuardar(objetos, TipoEntradaInventario2D.Objeto, id, cantidad);

    /// <summary>Usa un consumible del catálogo (p. ej. curación).</summary>
    /// <summary>
    /// Usa un objeto vía ServicioUsoObjetos2D (Strategy).
    /// Si no hay servicio, aplica curación básica desde la definición.
    /// </summary>
    public bool IntentarUsarObjeto(string id)
    {
        if (!TieneObjeto(id))
            return false;

        if (ServicioUsoObjetos2D.Instancia != null)
            return ServicioUsoObjetos2D.Instancia.IntentarUsar(id, this);

        DefinicionObjeto2D def = catalogo != null ? catalogo.Obtener(id) : null;
        if (def == null)
            return false;

        if (def.CuracionAlUsar > 0)
        {
            VidaJugador2D vida = GetComponent<VidaJugador2D>();
            if (vida == null || !vida.Curar(def.CuracionAlUsar))
                return false;
        }
        else
            return false;

        if (def.SeConsumeAlUsar)
            IntentarQuitarObjeto(id, 1);

        InventarioCambiado?.Invoke();
        return true;
    }

    public bool IntentarTransferir(
        InventarioJugador2D destino,
        TipoEntradaInventario2D tipo,
        string id,
        int cantidad = 1)
    {
        if (destino == null || destino == this || string.IsNullOrWhiteSpace(id) || cantidad <= 0)
            return false;

        List<EntradaInventario2D> origen = ObtenerLista(tipo);
        List<EntradaInventario2D> receptor = destino.ObtenerLista(tipo);
        if (!IntentarQuitarDeLista(origen, id, cantidad))
            return false;

        AgregarAListaSinGuardar(receptor, id, cantidad);
        Guardar();
        destino.Guardar();
        EntradaQuitada?.Invoke(tipo, id, cantidad);
        destino.EntradaAgregada?.Invoke(tipo, id, cantidad);
        InventarioCambiado?.Invoke();
        destino.InventarioCambiado?.Invoke();
        return true;
    }

    public bool IntentarComprar(TipoEntradaInventario2D tipo, string id, int precio, int cantidad = 1)
    {
        if (string.IsNullOrWhiteSpace(id) || precio < 0 || cantidad <= 0)
            return false;

        if (monedas < precio)
            return false;

        monedas -= precio;
        AgregarAListaSinGuardar(ObtenerLista(tipo), id, cantidad);
        Guardar();
        MonedasCambiadas?.Invoke(monedas);
        EntradaAgregada?.Invoke(tipo, id, cantidad);
        InventarioCambiado?.Invoke();
        return true;
    }

    /// <summary>
    /// Quita el ítem del inventario y suma monedas (tienda / DemoInterfazInventario2D).
    /// </summary>
    public bool IntentarVender(
        TipoEntradaInventario2D tipo,
        string id,
        int precio,
        int cantidad = 1)
    {
        if (string.IsNullOrWhiteSpace(id) || precio < 0 || cantidad <= 0)
            return false;

        if (monedas > int.MaxValue - precio)
            return false;

        List<EntradaInventario2D> lista = ObtenerLista(tipo);
        if (!IntentarQuitarDeLista(lista, id, cantidad))
            return false;

        monedas += precio;
        Guardar();
        MonedasCambiadas?.Invoke(monedas);
        EntradaQuitada?.Invoke(tipo, id, cantidad);
        InventarioCambiado?.Invoke();
        return true;
    }

    public void Guardar()
    {
        if (usarProgresoPartida)
            ProgresoPartida2D.GuardarInventarioDesde(this);

        if (!tambienGuardarLegacy || string.IsNullOrWhiteSpace(idGuardado))
            return;

        DatosGuardado datos = new DatosGuardado
        {
            monedas = monedas,
            llaves = llaves,
            armas = armas,
            objetos = objetos
        };
        PlayerPrefs.SetString(ClaveGuardado, JsonUtility.ToJson(datos));
        PlayerPrefs.Save();
    }

    public void Cargar()
    {
        // 1) Progreso unificado
        if (usarProgresoPartida && ProgresoPartida2D.IntentarCargarInventarioEn(this))
            return;

        // 2) Legacy InventarioJugador2D_*
        if (string.IsNullOrWhiteSpace(idGuardado) || !PlayerPrefs.HasKey(ClaveGuardado))
            return;

        try
        {
            DatosGuardado datos = JsonUtility.FromJson<DatosGuardado>(PlayerPrefs.GetString(ClaveGuardado));
            if (datos == null || (datos.version != 1 && datos.version != VersionDatos))
                return;

            monedas = Mathf.Max(0, datos.monedas);
            llaves = datos.llaves ?? new List<EntradaInventario2D>();
            armas = datos.armas ?? new List<EntradaInventario2D>();
            objetos = datos.objetos ?? new List<EntradaInventario2D>();
            InventarioCambiado?.Invoke();
            MonedasCambiadas?.Invoke(monedas);

            // Migra legacy → progreso unificado
            if (usarProgresoPartida)
                ProgresoPartida2D.GuardarInventarioDesde(this);
        }
        catch (ArgumentException e)
        {
            Debug.LogError("No se pudo leer el inventario: " + e.Message, this);
        }
    }

    private void NotificarAgregado(TipoEntradaInventario2D tipo, string id, int cantidad)
    {
        EntradaAgregada?.Invoke(tipo, id, cantidad);
        InventarioCambiado?.Invoke();
    }

    private bool IntentarQuitarYGuardar(
        List<EntradaInventario2D> lista,
        TipoEntradaInventario2D tipo,
        string id,
        int cantidad)
    {
        if (!IntentarQuitarDeLista(lista, id, cantidad))
            return false;

        Guardar();
        EntradaQuitada?.Invoke(tipo, id, cantidad);
        InventarioCambiado?.Invoke();
        return true;
    }

    private bool AgregarALista(List<EntradaInventario2D> lista, string id, int cantidad)
    {
        if (string.IsNullOrWhiteSpace(id) || cantidad <= 0)
            return false;

        AgregarAListaSinGuardar(lista, id, cantidad);
        Guardar();
        return true;
    }

    private static void AgregarAListaSinGuardar(List<EntradaInventario2D> lista, string id, int cantidad)
    {
        EntradaInventario2D entrada = lista.Find(e => e != null && e.Id == id);
        if (entrada != null)
            entrada.Agregar(cantidad);
        else
            lista.Add(new EntradaInventario2D(id, cantidad));
    }

    private List<EntradaInventario2D> ObtenerLista(TipoEntradaInventario2D tipo)
    {
        switch (tipo)
        {
            case TipoEntradaInventario2D.Llave: return llaves;
            case TipoEntradaInventario2D.Arma: return armas;
            case TipoEntradaInventario2D.Objeto: return objetos;
            default: throw new ArgumentOutOfRangeException(nameof(tipo));
        }
    }

    private static int ObtenerCantidad(List<EntradaInventario2D> lista, string id)
    {
        EntradaInventario2D entrada = lista.Find(e => e != null && e.Id == id);
        return entrada != null ? entrada.Cantidad : 0;
    }

    private static bool IntentarQuitarDeLista(List<EntradaInventario2D> lista, string id, int cantidad)
    {
        EntradaInventario2D entrada = lista.Find(e => e != null && e.Id == id);
        if (entrada == null || entrada.Cantidad < cantidad)
            return false;

        entrada.Quitar(cantidad);
        if (entrada.Cantidad <= 0)
            lista.Remove(entrada);
        return true;
    }

    private void OnApplicationPause(bool pausado)
    {
        if (pausado)
            Guardar();
    }

    private void OnApplicationQuit()
    {
        Guardar();
    }
}
