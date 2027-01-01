using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class TransicionSala2D : MonoBehaviour
{
    [Header("Destino")]
    [SerializeField] private string nombreEscenaDestino;
    [SerializeField] private string idEntradaDestino = "Default";

    private bool transicionando;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (transicionando)
            return;

        if (otro.GetComponentInParent<Jugador2D>() == null)
            return;

        if (GestorEscenasBosque2D.Instancia != null)
        {
            transicionando = true;
            GestorEscenasBosque2D.Instancia.CambiarSala(nombreEscenaDestino, idEntradaDestino);
        }
    }
}
