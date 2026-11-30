# Mapa del mundo

El mundo es un **grafo de datos**, no una escena. Cada zona es un asset que existe aunque su escena todavía no esté construida, y el mapa navegable se dibuja solo con lo que el jugador conoce.

## Assets

- `Assets/MapaMundo/Zonas/Zona_<id>.asset` — doce `DefinicionZona2D`: identificador, escena, rectángulo en el mapa, color, requisito de habilidad, jefe y conexiones.
- `Assets/MapaMundo/Resources/MapaMundo.asset` — `MapaMundo2D`, agrupa las zonas y la zona inicial. Vive en `Resources` a propósito: `ServicioMapaMundo2D` lo carga solo con `Resources.Load` si nadie lo registra antes.

## Operar desde el editor

- **Metroidvania → Generar mapa del mundo (12 zonas):** reescribe los assets desde la tabla del generador. Es idempotente, no duplica.
- **Metroidvania → Seleccionar mapa del mundo:** atajo al asset raíz.
- **Demo → Validar mapa del mundo:** comprueba identificadores únicos, conexiones recíprocas, alcance desde la zona inicial, reparto de jefes, escenas en Build Settings y solapes de disposición.

## En tiempo de ejecución

`ServicioMapaMundo2D` (estático) responde a zona actual, zonas descubiertas, frontera, `PuedeEntrar` y `SolicitarEntrada`. El estado de descubrimiento **no** se guarda aquí: vive en `ProgresoPartida2D`, junto al resto de la partida (PlayerPrefs). Las transiciones siguen pasando por `GestorReaparicion2D`, que carga la escena de la zona con `LoadSceneMode.Single`.

`PanelMapaMundo2D` dibuja el mapa: zona visitada con su color, zona que toca una visitada como silueta apagada, el resto no existe en pantalla.

## Convenciones y límites

- El `idZona` de `DefinicionZona2D` **debe coincidir** con el `idZona` de la `ZonaMetroidvania2D` colocada en la escena. De esa coincidencia depende que el progreso guardado y el mapa señalen la misma zona.
- La ruta de escena de cada zona debe estar en Build Settings; el validador lo comprueba.
- Una escena por zona, cargada en modo `Single`.
- **No hay viaje rápido**, por diseño. El mapa informa, no teletransporta; `SolicitarEntrada` existe para las conexiones del mundo.
- El proyecto usa solo el Input System nuevo (`activeInputHandler: 1`). El panel del mapa reacciona a eventos de puntero del `EventSystem`, sin leer teclado.

## Punto abierto

`Assets/Editor/MarcadorMapa.cs` define un `MapaMundoUI2D` que es un `MonoBehaviour` dentro de un ensamblado de editor: **no existirá en una build** y además choca por nombre con cualquier clase de runtime que se llame igual. Nadie lo referencia todavía. Hay que decidir si se mueve a `Assets/Scripts` o se retira.

Relacionado: [Alcance de jefes](/design/alcance-jefes.md).
