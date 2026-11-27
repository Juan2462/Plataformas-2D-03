using UnityEngine;

[CreateAssetMenu(fileName = "ObjetoBosque", menuName = "Bosque de Ceniza/Objeto de Inventario")]
public sealed class DefinicionObjeto2D : ScriptableObject
{
    [SerializeField] private string idObjeto;
    [SerializeField] private string nombreMostrar;
    [TextArea(2, 4)] [SerializeField] private string descripcion;
    [SerializeField] private Sprite icono;
    [SerializeField] private bool apilable = true;
    [SerializeField] private int maximoPorRanura = 99;

    public string IdObjeto => idObjeto;
    public string NombreMostrar => nombreMostrar;
    public string Descripcion => descripcion;
    public Sprite Icono => icono;
    public bool Apilable => apilable;
    public int MaximoPorRanura => Mathf.Max(1, maximoPorRanura);
}