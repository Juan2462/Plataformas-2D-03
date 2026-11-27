using System;
using System.Collections.Generic;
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

/*[DisallowMultipleComponent]
public sealed class InventarioJugador : MonoBehaviour
{
    [Header("Ranuras de inventario")]
    [SerializeField] private int capacidadRanuras = 12;
    [SerializeField] private List<RanuraInventario2D> ranuras = new List<RanuraInventario2D>();

    [Header("Hechizos")]
    [SerializeField] private List<DatosHechizoUI2D> hechizosDisponibles = new List<DatosHechizoUI2D>();
    [SerializeField] private List<string> idsHechizosDesbloqueados = new List<string>();
    [SerializeField] private int indiceHechizoEquipado;

    public event Action OnDatosCambiados;

    public IReadOnlyList<RanuraInventario2D> Ranuras => ranuras;
    public IReadOnlyList<DatosHechizoUI2D> HechizosDisponibles => hechizosDisponibles;
    public IReadOnlyList<string> IdsHechizosDesbloqueados => idsHechizosDesbloqueados;
    public int IndiceHechizoEquipado => indiceHechizoEquipado;

    private void Awake()
    {
        AsegurarCapacidad();
    }

    private void OnValidate()
    {
        AsegurarCapacidad();
    }

    private void AsegurarCapacidad()
    {
        int tamano = Mathf.Max(1, capacidadRanuras);
        while (ranuras.Count < tamano)
            ranuras.Add(new RanuraInventario2D());
        if (ranuras.Count > tamano)
            ranuras.RemoveRange(tamano, ranuras.Count - tamano);
    }

    public bool AgregarObjeto(string idObjeto, string nombreMostrar, Sprite icono, int cantidad = 1, bool apilable = true)
    {
        if (string.IsNullOrWhiteSpace(idObjeto) || cantidad <= 0)
            return false;

        AsegurarCapacidad();
        int restante = cantidad;

        if (apilable)
        {
            for (int i = 0; i < ranuras.Count && restante > 0; i++)
            {
                RanuraInventario2D slot = ranuras[i];
                if (!slot.EstaVacia && slot.idObjeto == idObjeto && slot.apilable)
                {
                    slot.cantidad += restante;
                    ranuras[i] = slot;
                    restante = 0;
                }
            }
        }

        for (int i = 0; i < ranuras.Count && restante > 0; i++)
        {
            RanuraInventario2D slot = ranuras[i];
            if (slot.EstaVacia)
            {
                slot.idObjeto = idObjeto;
                slot.nombreMostrar = string.IsNullOrWhiteSpace(nombreMostrar) ? idObjeto : nombreMostrar;
                slot.icono = icono;
                slot.cantidad = apilable ? restante : 1;
                slot.apilable = apilable;
                ranuras[i] = slot;
                restante -= slot.cantidad;
            }
        }

        if (restante < cantidad)
        {
            OnDatosCambiados?.Invoke();
            return true;
        }

        return false;
    }

    public bool EstaHechizoDesbloqueado(string idHechizo)
    {
        return !string.IsNullOrWhiteSpace(idHechizo) && idsHechizosDesbloqueados.Contains(idHechizo);
    }

    public void DesbloquearHechizo(string idHechizo, bool equiparSiPrimero = true)
    {
        if (string.IsNullOrWhiteSpace(idHechizo))
            return;

        if (!idsHechizosDesbloqueados.Contains(idHechizo))
        {
            idsHechizosDesbloqueados.Add(idHechizo);
            if (equiparSiPrimero && idsHechizosDesbloqueados.Count == 1)
            {
                int idx = hechizosDisponibles.FindIndex(h => h.idHechizo == idHechizo);
                if (idx >= 0)
                    indiceHechizoEquipado = idx;
            }
            OnDatosCambiados?.Invoke();
        }
    }

    public void EquiparHechizo(int indice)
    {
        if (hechizosDisponibles == null || indice < 0 || indice >= hechizosDisponibles.Count)
            return;

        string id = hechizosDisponibles[indice].idHechizo;
        if (!EstaHechizoDesbloqueado(id))
            return;

        indiceHechizoEquipado = indice;
        OnDatosCambiados?.Invoke();
    }
}*/