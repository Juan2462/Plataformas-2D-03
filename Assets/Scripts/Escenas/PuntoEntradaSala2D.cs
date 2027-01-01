using UnityEngine;

public sealed class PuntoEntradaSala2D : MonoBehaviour
{
    [SerializeField] private string idEntrada = "Default";
    [SerializeField] private bool mirarDerechaAlAparecer = true;

    public string IdEntrada => idEntrada;
    public bool MirarDerechaAlAparecer => mirarDerechaAlAparecer;

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.35f);
        Vector3 dir = mirarDerechaAlAparecer ? Vector3.right : Vector3.left;
        Gizmos.DrawLine(transform.position, transform.position + dir * 0.6f);
    }
#endif
}
