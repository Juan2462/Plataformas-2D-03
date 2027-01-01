using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Resuelve qué <see cref="IUsoObjeto2D"/> aplica a cada objeto.
/// 1) Estrategia por id de objeto
/// 2) Si CuracionAlUsar > 0 → curación
/// 3) Fallback opcional (mensaje / ninguno)
/// </summary>
public sealed class RegistroUsosObjeto2D
{
    private readonly Dictionary<string, IUsoObjeto2D> porIdObjeto =
        new Dictionary<string, IUsoObjeto2D>();

    private readonly IUsoObjeto2D usoCuracion = new UsoCuracion2D();
    private readonly IUsoObjeto2D usoMensaje = new UsoMensaje2D();
    private IUsoObjeto2D fallback;

    public RegistroUsosObjeto2D(bool usarMensajeComoFallback = false)
    {
        fallback = usarMensajeComoFallback ? usoMensaje : null;
    }

    public void Registrar(string idObjeto, IUsoObjeto2D estrategia)
    {
        if (string.IsNullOrWhiteSpace(idObjeto) || estrategia == null)
            return;

        porIdObjeto[idObjeto] = estrategia;
    }

    public void RegistrarResonancia(string idObjeto, int cantidad = 25)
    {
        Registrar(idObjeto, new UsoResonancia2D(cantidad));
    }

    public IUsoObjeto2D Resolver(DefinicionObjeto2D definicion)
    {
        if (definicion == null)
            return null;

        if (porIdObjeto.TryGetValue(definicion.IdObjeto, out IUsoObjeto2D especifica))
            return especifica;

        if (definicion.CuracionAlUsar > 0)
            return usoCuracion;

        return fallback;
    }
}
