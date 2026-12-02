using UnityEngine;

/// <summary>
/// Datos de un objeto del juego (llave, consumible, arma, reliquia…).
/// Create → Ruinas del Eco → Definición de objeto.
/// </summary>
[CreateAssetMenu(
    fileName = "Objeto_",
    menuName = "Ruinas del Eco/Definición de objeto",
    order = 11)]
public class DefinicionObjeto2D : ScriptableObject
{
    public enum CategoriaObjeto
    {
        Objeto,
        Llave,
        Arma,
        Consumible,
        Reliquia
    }

    [SerializeField] private string idObjeto;
    [SerializeField] private string nombreMostrar;
    [TextArea(2, 4)] [SerializeField] private string descripcion;
    [SerializeField] private Sprite icono;
    [SerializeField] private CategoriaObjeto categoria = CategoriaObjeto.Objeto;
    [SerializeField] private bool apilable = true;
    [SerializeField] private int maximoPorRanura = 99;
    [SerializeField, Min(0)] private int curacionAlUsar;
    [SerializeField] private bool seConsumeAlUsar = true;

    public string IdObjeto => idObjeto;
    public string NombreMostrar => string.IsNullOrWhiteSpace(nombreMostrar) ? idObjeto : nombreMostrar;
    public string Descripcion => descripcion;
    public Sprite Icono => icono;
    public CategoriaObjeto Categoria => categoria;
    public bool Apilable => apilable;
    public int MaximoPorRanura => Mathf.Max(1, maximoPorRanura);
    public int CuracionAlUsar => Mathf.Max(0, curacionAlUsar);
    public bool SeConsumeAlUsar => seConsumeAlUsar;
}
