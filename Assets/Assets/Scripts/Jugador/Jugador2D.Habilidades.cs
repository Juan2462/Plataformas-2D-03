using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Jugador2D
{
    // =========================================================
    // Habilidades (solo HabilidadesExploracion2D)
    // =========================================================

    public bool TieneHabilidad(HabilidadExploracion2D habilidad)
    {
        if (habilidades == null)
            InicializarHabilidades();
        return habilidades != null && habilidades.Tiene(habilidad);
    }

    public bool DesbloquearHabilidad(HabilidadExploracion2D habilidad)
    {
        if (habilidades == null)
            InicializarHabilidades();

        bool desbloqueada = habilidades != null && habilidades.Desbloquear(habilidad);
        if (desbloqueada)
        {
            if (habilidad == HabilidadExploracion2D.Dash)
                Debug.Log("Habilidad desbloqueada: Dash.", this);
            else if (habilidad == HabilidadExploracion2D.DescargaPresion)
                Debug.Log("Habilidad desbloqueada: Descarga de Presión.", this);
        }
        return desbloqueada;
    }

    public bool DesbloquearDash()
    {
        return DesbloquearHabilidad(HabilidadExploracion2D.Dash);
    }

    public bool DesbloquearDescargaPresion()
    {
        return DesbloquearHabilidad(HabilidadExploracion2D.DescargaPresion);
    }
}
