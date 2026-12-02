using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Catálogo global de definiciones de objetos (ScriptableObjects).
/// Crea un asset: Create → Ruinas del Eco → Catálogo de objetos.
/// </summary>
[CreateAssetMenu(
    fileName = "CatalogoObjetos",
    menuName = "Ruinas del Eco/Catálogo de objetos",
    order = 10)]
public class CatalogoObjetos2D : ScriptableObject
{
    [SerializeField] private List<DefinicionObjeto2D> objetos = new List<DefinicionObjeto2D>();

    private Dictionary<string, DefinicionObjeto2D> porId;

    public IReadOnlyList<DefinicionObjeto2D> Objetos => objetos;

    public void Inicializar()
    {
        porId = new Dictionary<string, DefinicionObjeto2D>();
        if (objetos == null)
            return;

        for (int i = 0; i < objetos.Count; i++)
        {
            DefinicionObjeto2D def = objetos[i];
            if (def == null || string.IsNullOrWhiteSpace(def.IdObjeto))
                continue;

            if (porId.ContainsKey(def.IdObjeto))
            {
                Debug.LogWarning("ID duplicado en catálogo: " + def.IdObjeto, this);
                continue;
            }

            porId.Add(def.IdObjeto, def);
        }
    }

    public bool IntentarObtener(string id, out DefinicionObjeto2D definicion)
    {
        if (porId == null)
            Inicializar();

        if (string.IsNullOrWhiteSpace(id) || porId == null)
        {
            definicion = null;
            return false;
        }

        return porId.TryGetValue(id, out definicion);
    }

    public DefinicionObjeto2D Obtener(string id)
    {
        IntentarObtener(id, out DefinicionObjeto2D def);
        return def;
    }
}
