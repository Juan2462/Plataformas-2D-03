# Plan: primer jefe del Canal de las Campanas

## Problema y enfoque

El guardián actual de la estación es un `EnemigoIA2D` corriente con cinco puntos de vida y un ataque cuerpo a cuerpo. La zona ya condiciona a su derrota el cristal que desbloquea Dash y el atajo de regreso, así que el primer jefe debe sustituir a ese guardián sin alterar ese recorrido aprobado. No hay un sistema de jefes o una barra de jefe dedicada; sí existen el contrato `IDamageable2D`, estados de anticipación/ataque/recuperación, feedback de daño y pruebas de Editor.

Implementar un jefe original, el Guardián de la Estación, en el encuentro actual del Canal. Reutilizar la lógica de combate y señales visuales comunes de `EnemigoPrototipo2D`, con dos fases legibles y ataques que se puedan esquivar con el movimiento y el salto normales. No introducir una transición de escena: la Galería de Válvulas no existe aún y el Dash sigue siendo la recompensa posterior al combate.

## Tareas

1. Añadir `JefeGuardianEstacion2D` con una fase inicial de golpe pesado anunciado y una fase de sobrecarga al llegar a la mitad de la vida, anunciada visualmente y mediante la interfaz existente. En la segunda fase alternará el golpe con una onda horizontal de resonancia, con anticipación específica, daño limitado, intervalo y recuperación aprovechable. Mantener el contrato de daño, la invulnerabilidad, el retroceso y la derrota/collider desactivado.
2. Integrar el jefe como sustituto del enemigo actual en `Assets/Editor/CrearCanalCampanas2D.cs`, preservar la estación de retorno, la recompensa de Dash, el atajo y el orden del recorrido; ajustar las referencias de recompensa/atajo al tipo común de enemigo prototipo y validar que todas apunten al mismo jefe. Usar los recursos visuales provisionales existentes.
3. Añadir pruebas de Editor para las fases y su señal, anticipación sin daño prematuro, ejecución/esquiva de los ataques, recuperación que permita dañar al jefe, muerte y bloqueo/desbloqueo de recompensa y atajo.
4. Actualizar `Assets/DEMO.md` con el encuentro, controles, señales de ataques y recompensa. Ejecutar las validaciones disponibles de la zona y las pruebas de jefe; comprobar compilación de scripts.

## Consideraciones

- Mantener el alcance en el primer jefe y su integración con el Canal; no construir la Galería ni adelantar contenido de prompts posteriores.
- No crear barra de vida de jefe ni arte final nuevos: indicar el cambio de fase con el color/escala del enemigo y un mensaje existente en el HUD, coherente con los prototipos actuales.
- La escena se genera desde una herramienta de Editor; comprobar si se puede regenerar en Unity para persistir la nueva configuración en `CanalCampanas.unity`. No sobrescribir cambios manuales de escena sin inspeccionarlos.
- Mantener original el diseño y los textos; usar temporalmente sprites y efectos ya incluidos en el proyecto.
