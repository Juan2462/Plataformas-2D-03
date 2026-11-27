using UnityEngine;

[CreateAssetMenu(fileName = "HechizoBosque", menuName = "Bosque de Ceniza/Hechizo")]
public sealed class DefinicionHechizo2D : ScriptableObject
{
    [SerializeField] private string idHechizo;
    [SerializeField] private string nombreMostrar;
    [TextArea(2, 4)] [SerializeField] private string descripcion;
    [SerializeField] private Sprite icono;
    [SerializeField] private float costeResonancia = 25f;

    public string IdHechizo => idHechizo;
    public string NombreMostrar => nombreMostrar;
    public string Descripcion => descripcion;
    public Sprite Icono => icono;
    public float CosteResonancia => Mathf.Max(0f, costeResonancia);
}