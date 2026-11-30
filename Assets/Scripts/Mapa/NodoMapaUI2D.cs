using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Nodo clicable de una zona dentro del mapa del mundo. No decide nada: avisa
/// al panel para que resalte la zona y muestre su ficha.
///
/// Usa eventos de puntero del EventSystem, asi que funciona con el modulo de
/// interfaz del Input System sin tocar el backend de entrada del proyecto.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public sealed class NodoMapaUI2D : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    private PanelMapaMundo2D panel;
    private string idZona = string.Empty;

    public string IdZona => idZona;

    public void Configurar(PanelMapaMundo2D panelPropietario, string idZonaNodo)
    {
        panel = panelPropietario;
        idZona = idZonaNodo ?? string.Empty;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (panel != null)
            panel.Seleccionar(idZona);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (panel != null)
            panel.Resaltar(idZona, true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (panel != null)
            panel.Resaltar(idZona, false);
    }
}
