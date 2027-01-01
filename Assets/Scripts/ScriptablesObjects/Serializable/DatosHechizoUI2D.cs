using System;
using UnityEngine;

[Serializable]
public struct DatosHechizoUI2D
{
    public string idHechizo;
    public string nombreMostrar;
    [TextArea(2, 3)] public string descripcion;
    public Sprite icono;
    public float costeResonancia;
}
