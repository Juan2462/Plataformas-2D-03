# Alcance de jefes: 4 guardianes, 4 opcionales y el final

**Decisión:** el juego conserva los doce distritos de `MAPA_MUNDO.md` y añade un jefe opcional a zonas que ya existían, en lugar de duplicar el tamaño del mundo.

Reparto cerrado, nueve combates:

| Zona | Tipo |
|---|---|
| 4 Canal de las Campanas | Guardián obligatorio |
| 6 Talleres de Aire | Guardián obligatorio |
| 8 Jardines de Sal | Guardián obligatorio |
| 10 Cisternas Bajas | Guardián obligatorio |
| 2 Escalinata de Sal | Jefe opcional |
| 7 Torre de Contrapesos | Jefe opcional |
| 9 Archivo de Turnos | Jefe opcional |
| 11 Colector de Mareas | Jefe opcional |
| 12 Cámara del Diapasón | Jefe final (el Medidor) |

**Motivo:** llegar a un plantel de jefes amplio sin reescribir la historia ni construir seis zonas nuevas. Los opcionales se colocan en zonas que ya existen y no bloquean la ruta crítica: omitirlos no impide terminar la partida.

**Sustituye a:** el alcance original de `DISENO_JUEGO.md`, que fijaba cuatro enfrentamientos importantes contando el final y un equipo de 2-4 personas.

**Punto abierto:** la petición inicial hablaba de 6-8 jefes y este reparto da 9. Se confirmó mantener 9 como objetivo, no recortar. Si más adelante hay que ajustar, la tabla vive en un solo sitio: la lista de zonas de `Assets/Editor/CrearMapaMundo2D.cs`, y la prueba `PruebasMapaMundo2D` valida el reparto.

Relacionado: [Mapa del mundo](/systems/mapa-mundo.md).
