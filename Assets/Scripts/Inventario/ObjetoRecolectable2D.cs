using UnityEngine;

/// <summary>
/// Pickup en el mundo. Al tocar al jugador se añade al inventario y se destruye.
/// </summary>
[DisallowMultipleComponent]
public class ObjetoRecolectable2D : MonoBehaviour
{
    public enum TipoObjeto
    {
        Moneda,
        Llave,
        Arma,
        Objeto
    }

    [Header("Contenido")]
    [SerializeField] private TipoObjeto tipo = TipoObjeto.Moneda;
    [SerializeField] private string id;
    [SerializeField, Min(1)] private int cantidad = 1;
    [SerializeField] private DefinicionObjeto2D definicion;

    [Header("Recogida")]
    [SerializeField] private bool recogerAlEntrarTrigger = true;
    [SerializeField] private string mensajeAlRecoger = "";

    private bool recogido;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (!recogerAlEntrarTrigger || recogido)
            return;

        InventarioJugador2D inventario = otro.GetComponentInParent<InventarioJugador2D>();
        if (inventario == null)
            return;

        IntentarRecoger(inventario);
    }

    public bool IntentarRecoger(InventarioJugador2D inventario)
    {
        if (recogido)
            return false;

        if (inventario == null)
        {
            Debug.LogError("No se puede recoger sin inventario.", this);
            return false;
        }

        if (cantidad <= 0)
            return false;

        // Si hay definición, usamos su id/categoría
        if (definicion != null)
        {
            string idDef = definicion.IdObjeto;
            if (string.IsNullOrWhiteSpace(idDef))
            {
                Debug.LogError("La definición no tiene idObjeto.", this);
                return false;
            }

            inventario.AgregarSegunDefinicion(idDef, cantidad);
        }
        else
        {
            switch (tipo)
            {
                case TipoObjeto.Moneda:
                    inventario.AgregarMonedas(cantidad);
                    break;
                case TipoObjeto.Llave:
                    if (string.IsNullOrWhiteSpace(id))
                    {
                        Debug.LogError("Asigna un ID a esta llave.", this);
                        return false;
                    }
                    inventario.AgregarLlave(id, cantidad);
                    break;
                case TipoObjeto.Arma:
                    if (string.IsNullOrWhiteSpace(id))
                    {
                        Debug.LogError("Asigna un ID a esta arma.", this);
                        return false;
                    }
                    inventario.AgregarArma(id, cantidad);
                    break;
                case TipoObjeto.Objeto:
                    if (string.IsNullOrWhiteSpace(id))
                    {
                        Debug.LogError("Asigna un ID a este objeto.", this);
                        return false;
                    }
                    inventario.AgregarObjeto(id, cantidad);
                    break;
                default:
                    return false;
            }
        }

        recogido = true;

        if (!string.IsNullOrWhiteSpace(mensajeAlRecoger))
            InterfazJuego2D.MostrarMensaje(mensajeAlRecoger);
        else if (definicion != null)
            InterfazJuego2D.MostrarMensaje("Obtenido: " + definicion.NombreMostrar);
        else if (tipo == TipoObjeto.Moneda)
            InterfazJuego2D.MostrarMensaje("+" + cantidad + " ecos");

        Destroy(gameObject);
        return true;
    }
}
