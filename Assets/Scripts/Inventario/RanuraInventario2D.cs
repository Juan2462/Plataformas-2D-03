using System;
using UnityEngine;

[Serializable]
public struct RanuraInventario2D
{
    public string idObjeto;
    public string nombreMostrar;
    public Sprite icono;
    public int cantidad;
    public bool apilable;

    public bool EstaVacia => string.IsNullOrWhiteSpace(idObjeto) || cantidad <= 0;
}