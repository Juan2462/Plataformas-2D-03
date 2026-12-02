# Diseño gráfico de niveles — Las Ruinas del Eco
## Documento profesional de level design (metroidvania 2D)

**Versión:** 1.0  
**Alcance:** 20 áreas jugables interconectadas · 6 arenas de jefe · 12+ zonas ocultas  
**Tono visual:** sal, cerámica, agua residual, eco/resonancia, ruinas hidráulicas  
**Protagonista:** Sira · Instrumento: resonador / diapasón  

Este documento define **identidad visual, conexiones, gating de habilidades, jefes, secretos y brief de arte** para construir el escenario completo del juego. No es implementación de escenas Unity: es la biblia de diseño de niveles.

---

## 1. Principios de diseño

1. **Red, no pasillo.** Cada zona tiene al menos 2 salidas útiles; el hub permite retornos cortos.
2. **Leer antes de forzar.** El agua, las campanas y las válvulas se “escuchan” (resonancia) antes de abrirse.
3. **Color = orientación.** Cada distrito tiene una temperatura de color dominante para que el jugador sepa dónde está sin mapa.
4. **Silueta de plataforma legible.** Parapeto claro, fondo con paralaje suave, peligro en rojo-óxido o amarillo de sal.
5. **Gating suave.** Las habilidades reabren rutas ya vistas (backtracking satisfactorio), no solo muros opacos.
6. **Secretos recompensan la escucha.** Grietas que suenan, campanas desafinadas, charcos que vibran.

### Habilidades de exploración (orden sugerido)

| Orden | Habilidad | Abre principalmente |
|------:|-----------|---------------------|
| 1 | Movimiento + ataque básico | Tutorial / Borde |
| 2 | **Dash** | Huecos horizontales, compuertas de energía corta |
| 3 | **Ataque direccional + pogo** | Suelos frágiles, enemigos-rebotadores |
| 4 | **Doble salto** | Pozos verticales, cornisas altas |
| 5 | **Escalada / wall jump** | Chimeneas de sal, pozos estrechos |
| 6 | **Descarga de presión** (ground slam) | Sellos frágiles, suelos de sal |
| 7 | **Resonancia activa / hechizo** | Barreras de eco, mecanismos de campana |
| 8 | **Llave de sintonía final** | Cámara del diapasón / acceso al último jefe |

---

## 2. Estructura macro del mundo

El mundo se organiza en **un hub**, **cinco distritos**, **seis arenas de jefe** y **una cámara final**.  
Las 20 áreas son subdivisiones jugables (no “pantallas únicas”: cada una es un chunk de 2–6 pantallas de ancho/alto).

```
                    [SUPERFICIE]
                    Borde Blanco (01)
                         |
                 Escalinata de Sal (02)
                         |
              ★ Refugio de Mantenimiento (03)  ← HUB
               /    |    |    |    \
              /     |    |    |     \
        DISTRITO  DISTRITO DISTRITO DISTRITO  DISTRITO
         CAMPANAS  VÁLVULAS  NIEBLA  CISTERNAS  TERRAZAS
            |         |        |        |          |
          Jefe 1    Jefe 2   Jefe 3   Jefe 4     Jefe 5
                         \    |    /
                     Galerías profundas
                            |
                    Cámara del Diapasón
                            |
                         Jefe 6 (final)
```

---

## 3. Tabla maestra de las 20 áreas

| # | Nombre | Distrito | Color dominante | Mood | Habilidad gate in/out | Conexiones principales |
|--:|--------|----------|-----------------|------|------------------------|------------------------|
| 01 | **Borde Blanco** | Superficie | Blanco-crema, cielo pálido | Seco, comunitario, tensión por agua | — | 02 |
| 02 | **Escalinata de Sal** | Transición | Blanco salino + sombra | Descenso, eco, primer peligro | — | 01, 03 |
| 03 | **Refugio de Mantenimiento** | Hub | Ámbar de lámpara, metal viejo | Seguro, mapas, NPCs | — | 02, 04, 07, 10, 13, 16 |
| 04 | **Canal de las Campanas** | Campanas | Verde-salobre, cerámica óxido | Exploración, combate intro | → Dash (jefe o guardián) | 03, 05, 06 |
| 05 | **Galería de Válvulas** | Válvulas | Azul-gris tubería | Cruces, compuertas | Dash | 04, 06, 08, 09 |
| 06 | **Talleres de Aire** | Válvulas | Cobre, vapor tenue | Vertical, ventiladores | Dash / doble salto | 05, 07, 09 |
| 07 | **Claustro de Manómetros** | Válvulas | Verde de esfera de presión | Lectura de rutas, puzzles suaves | Dash | 03, 06, 08 |
| 08 | **Acueducto de la Niebla** | Niebla | Gris-azul, blanco húmedo | Visibilidad baja, plataformas | Doble salto | 05, 09, 11, 12 |
| 09 | **Sala de Compensación** | Cruce | Neutro + señales pintadas | Nudo de atajos | Dash | 05, 06, 08, 10 |
| 10 | **Cisternas Bajas** | Cisternas | Negro-azulado, reflejos | Oscuro, agua quieta, respeto | Wall jump | 03, 09, 11, 14 |
| 11 | **Arcos de Narel** | Cisternas | Piedra húmeda, musgo salino | NPC Narel, lore | Wall jump | 08, 10, 12 |
| 12 | **Pasadizo de las Resonancias** | Niebla/Cisternas | Violeta-eco | Barreras de sonido | Resonancia / hechizo | 08, 11, 15 |
| 13 | **Terrazas Secas** | Terrazas | Ocre, sol filtrado | Prioridad histórica del agua | Doble salto | 03, 14, 16 |
| 14 | **Jardines de Salmuera** | Terrazas | Verde enfermo, cristal de sal | Belleza tóxica | Pogo / slam | 10, 13, 15 |
| 15 | **Mirador del Protocolo** | Terrazas | Blanco ritual + rojo aviso | Antiguo control social | Resonancia | 12, 14, 17 |
| 16 | **Chimenea de Sal Viva** | Vertical | Blanco cegador, grietas | Wall jump showcase | Wall jump | 03, 13, 18 |
| 17 | **Archivo de Turnos** | Profundo | Sepia, papel, óxido | Lore denso, silencios | Resonancia | 15, 18, 19 |
| 18 | **Galerías de Presión Muerta** | Profundo | Negro, luces de emergencia | Tensión, prep. final | Slam + dash | 16, 17, 19 |
| 19 | **Antesala del Diapasón** | Final | Plateado, geometría limpia | Ritual, quietud | Llave de sintonía | 17, 18, 20 |
| 20 | **Cámara del Diapasón** | Final | Cristal, agua suspendida | Clímax | — | 19 |

---

## 4. Identidad visual por distrito (brief de arte)

### 4.1 Superficie — Borde Blanco (01)
- **Paleta:** #F2E8D5, #C4B7A0, #8A9BA8 cielo, acentos de tela índigo.
- **Props:** cisternas de adobe, lonas, cuerdas, cántaros, marcas de nivel de agua.
- **Paralaje:** salar lejano, polvo, siluetas de casas bajas.
- **UI del mapa:** icono de casa / cisterna.

### 4.2 Transición — Escalinata de Sal (02)
- **Paleta:** blancos rotos, sombras azul-frío en grietas.
- **Plataformas:** peldaños de mantenimiento + sal natural irregular.
- **Peligro:** placas de sal que se agrietan (aviso visual de fisura antes de caer).
- **Audio visual:** partículas de cristal al aterrizar.

### 4.3 Hub — Refugio de Mantenimiento (03)
- **Paleta:** ámbar #E8B86D, metal #5C6B73, vidrio recuperado.
- **Función:** banco / altar de descanso, mapa mural, NPCs (Teren), forja de lore.
- **Legibilidad:** iluminación local cálida; fuera del hub el mundo es más frío.
- **Atajos:** puertas selladas que se reabren con cada guardián derrotado.

### 4.4 Distrito Campanas (04)
- **Paleta:** verde salobre #6B8F71, cerámica #A67C52, óxido.
- **Motivo:** campanas cerámicas colgadas; vibran al atacar o al pasar.
- **Plataformas:** puentes estrechos sobre canales secos.
- **VFX:** ondas circulares al tocar campanas (telegraph de ataques enemigos).

### 4.5 Distrito Válvulas (05–07)
- **Paleta:** azul industrial #4A6D7C, cobre #B87333, vapor blanco semi-transparente.
- **Motivo:** tuberías paralelas, manómetros con aguja, volantes.
- **Mecánica visual:** compuertas con luz de estado (rojo/verde) legible a distancia.
- **Verticalidad:** Talleres de Aire con corrientes que empujan (flechas de polvo).

### 4.6 Distrito Niebla (08, 12)
- **Paleta:** gris-azul #7A8B99, blancos húmedos, destellos violeta de eco.
- **Motivo:** niebla en capas de paralaje; siluetas antes que detalle.
- **Legibilidad:** bordes de plataforma con línea más clara; niebla nunca tapa el collider visual crítico.
- **Peligro:** plataformas que solo se “ven” al emitir resonancia breve.

### 4.7 Distrito Cisternas (10–11)
- **Paleta:** azul profundo #1C2B3A, reflejos, musgo #3F6F5A.
- **Motivo:** agua quieta, columnas, marcas de nivel antiguas.
- **Reflejos:** sprites invertidos baratos o quad de agua; no requiere 3D.
- **NPC:** Narel — zona más humana y trágica.

### 4.8 Distrito Terrazas (13–15)
- **Paleta:** ocre #C4A574, sol #E7D5A7, cristal de sal #D8EDE8.
- **Motivo:** jardines muertos, canales elevados, señales de “prioridad de terrazas”.
- **Contraste narrativo:** belleza + injusticia del protocolo antiguo.
- **Peligro:** salmuera que ralentiza o daña si el diseño lo permite.

### 4.9 Profundo / Final (16–20)
- **Paleta:** de blanco cegador (chimenea) a negro de emergencia y finalmente cristal plateado.
- **Motivo:** geometría más limpia cuanto más cerca del diapasón (el sistema “puro”).
- **Cámara final:** agua en suspensión, anillos concéntricos, silencio visual (menos props basura).

---

## 5. Seis arenas de jefe (diseño espacial + visual)

Cada arena: **1 pantalla principal + 1–2 alcovas de respiro**, telegraphed hazards, sin embudos injustos.

### Jefe 1 — Guardián de las Campanas  
**Área anexa a:** 04 Canal de las Campanas  
**Nombre de arena:** *Rotonda de Bronce Seco*  
**Habilidad que otorga / enseña:** Dash (o refuerza dash)  
**Planta:** círculo con 4 campanas cardinales; plataformas en anillo.  
**Fases visuales:**
1. Campanas dormidas (óxidos).  
2. Campanas activas (ondas visibles).  
3. Centro agrietado, sal cayendo.  
**Paleta:** cerámica + verde salobre + destellos de onda cyan.  
**Secreto de arena:** tras la pelea, campana inferior rota → hueco a atajo hacia 03.

### Jefe 2 — Autómata de Inspección Mayor  
**Área:** 06–07 Talleres / Claustro  
**Arena:** *Sala de Calibración*  
**Enseña:** uso de dash en ventanas cortas + lectura de manómetros.  
**Planta:** rectángulo alargado con válvulas laterales que abren/cierran suelo.  
**Hazards:** vapor vertical (columnas), agujas de presión como telegraph.  
**Paleta:** cobre, vapor, luces de panel.  
**Recompensa visual:** compuerta mural se ilumina hacia Cisternas.

### Jefe 3 — Eco de la Niebla (bestia de resonancia)  
**Área:** 08 Acueducto de la Niebla  
**Arena:** *Puente Velado*  
**Enseña:** doble salto / paciencia en baja visibilidad.  
**Planta:** puente central + dos torres; niebla sube por fases.  
**Mecánica visual:** silueta del jefe siempre más oscura que la niebla.  
**Secreto:** en torre oeste, muro fino solo visible con ataque de resonancia.

### Jefe 4 — Custodio de las Reservas (aliado conflictivo / guardián de Narel)  
**Área:** 10–11 Cisternas  
**Arena:** *Vaso Abisal*  
**Enseña:** wall jump en combate.  
**Planta:** pozo vertical con anillos de plataforma; agua que sube una fracción por fase.  
**Paleta:** azul negro, fosforescencia suave.  
**Narrativa visual:** marcas de raciones en las paredes (lore jugable).

### Jefe 5 — Protocolo Encarnado (Medidor / constructo de prioridad)  
**Área:** 15 Mirador del Protocolo  
**Arena:** *Tribunal de las Terrazas*  
**Enseña:** resonancia activa bajo presión + slam en sellos.  
**Planta:** simétrica, dos niveles; emblemas de “terrazas primero”.  
**Fases:** la arena reconfigura puentes según “prioridad” (luces que se reasignan).  
**Paleta:** blanco ritual, rojo de aviso, oro apagado.

### Jefe 6 — El Diapasón / Corazón de la Red (final)  
**Área:** 20 Cámara del Diapasón  
**Arena:** *Cámara de Sintonía*  
**Planta:** círculo amplio, anillos de agua suspendida, sin pinchos baratos.  
**Fases visuales:**
1. Calibración (ondas regulares).  
2. Discordancia (geometría se descentra, color a violeta).  
3. Sintonía compartida (luz cálida breve al cerrar el combate).  
**Paleta:** cristal, plata, toques de ámbar del hub al resolver.  
**Post-créditos visual:** ruta de mantenimiento marcada entre hub y superficie.

---

## 6. Zonas ocultas (mínimo 12)

Cada secreto debe tener **aviso justo** (audio-visual) y **recompensa** (geo, fragmento de lore, atajo, cosmética de mapa).

| ID | Ubicación | Cómo se intuye | Cómo se abre | Recompensa sugerida |
|----|-----------|----------------|--------------|---------------------|
| S01 | 02 Escalinata | Eco doble al saltar | Golpe abajo a placa hueca | Fragmento de mapa mural |
| S02 | 04 Canal | Campana desafinada | Ataque resonante / 3 golpes rítmicos | Corazón de integridad (máx. vida) o similar |
| S03 | 05 Válvulas | Manómetro en 0 | Dash a través de vapor “sólido” falso | Atajo a 09 |
| S04 | 06 Aire | Conducto sin reja | Doble salto + dash | Diagrama de ventiladores (lore) |
| S05 | 08 Niebla | Silueta de arco solo con hechizo | Resonancia activa | Zona de banco menor |
| S06 | 10 Cisternas | Reflejo que no coincide | Pogo a boya hundida | Fragmento de historia de Narel |
| S07 | 11 Arcos | Muro con marcas de turno | Slam | Ranura de resonancia extra |
| S08 | 12 Resonancias | Puerta que canta en 5.ª | Tocar en ritmo (QTE suave) | Hechizo / mejora de foco |
| S09 | 13 Terrazas | Jardín simétrico roto | Entrar por detrás del pedestal | Amuleto de rol menor |
| S10 | 14 Salmuera | Cristales en patrón de flecha | Pogo en cadena | Atajo vertical a 15 |
| S11 | 16 Chimenea | Viento que empuja “demasiado” | Wall jump en lado contrario al viento | Vista panorámica + marca de mapa |
| S12 | 17 Archivo | Estantería sin polvo | Golpear librillo / interactuar | Registro sonoro completo |
| S13 | 18 Presión Muerta | Luz de emergencia parpadea 2-1-2 | Esperar el patrón y dash | Sello de acceso a 19 |
| S14 | 19 Antesala | Suelo con armónicos | Caminar en silencio (no atacar 5 s) | Diálogo opcional / final enriquecido |
| S15 | 01 Borde (post-game) | Cisterna llena tras el final | Volver con habilidad final | Cosmético / NPCs nuevos |

---

## 7. Diagrama de conexiones (texto)

```
01 Borde Blanco
 └─ 02 Escalinata de Sal
     └─ 03 Refugio (HUB) ──────────────────────────────┐
         ├─ 04 Canal Campanas ─ Jefe1 ─ (Dash)         │
         │    └─ 05 Galería Válvulas ─┬─ 06 Talleres ─ Jefe2
         │         │                  └─ 07 Claustro ──┘
         │         └─ 09 Compensación (nudo)
         ├─ 08 Acueducto Niebla ─ Jefe3 ─ (Doble salto)
         │    └─ 12 Pasadizo Resonancias
         ├─ 10 Cisternas ─ 11 Arcos Narel ─ Jefe4 ─ (Wall jump)
         │    └─ 14 Jardines Salmuera
         ├─ 13 Terrazas ─ 15 Mirador ─ Jefe5 ─ (Resonancia/slam)
         ├─ 16 Chimenea de Sal
         └─ 17 Archivo ─ 18 Galerías ─ 19 Antesala ─ 20 Cámara ─ Jefe6
```

**Atajos de retorno al hub (03)** tras cada jefe: puertas de campana, válvula, niebla, cisterna, protocolo (5 atajos + 1 final).

---

## 8. Ritmo de progresión (flow de 8–12 h)

| Acto | Áreas | Foco del jugador | Jefe |
|------|-------|------------------|------|
| I Tutorial | 01–04 | Leer el mundo, primer combate | Jefe 1 |
| II Industrial | 05–07, 09 | Dash mastery, compuertas | Jefe 2 |
| III Incertidumbre | 08, 12 | Vertical + niebla | Jefe 3 |
| IV Profundidad ética | 10–11, 14 | Wall jump, lore de reservas | Jefe 4 |
| V Verdad del protocolo | 13–15, 16 | Resonancia, slam, backtracking total | Jefe 5 |
| VI Resolución | 17–20 | Síntesis de habilidades | Jefe 6 |

---

## 9. Brief por área (plantilla de producción)

Para cada una de las 20 áreas, el equipo de arte/nivel debe completar:

1. **Planta esquemática** (papel o tilemap vacío): entradas, salidas, banco, secreto.
2. **Sección de riesgo:** 1 trampa ambiental, 1 enemigo emblemático.
3. **Momento memorable:** una vista, un scripted menor, o un puzzle de una idea.
4. **Lista de tiles:** suelo, muro, borde, deco A/B, hazard, background far/mid.
5. **Paleta de 5 colores** + 1 acento de peligro + 1 acento de interactuable.
6. **Notas de sonido ambiente** (aunque sea placeholder).

### Enemigos emblemáticos por distrito (diseño visual)

| Distrito | Enemigo | Silueta / lectura |
|----------|---------|-------------------|
| Campanas | Recolector de barro | Cuerpo bajo, ataque lento telegrafiado |
| Campanas | Campana defensiva | Fija, onda circular |
| Válvulas | Escarabajo de junta | Corre por tuberías, cae al golpearse |
| Válvulas | Autómata de inspección | Patrulla, linterna = cono de alerta |
| Niebla | Flotador de vapor | Difícil de ver, ojos brillan |
| Cisternas | Nadador de costra | Solo en agua / borde |
| Terrazas | Guardián de protocolo menor | Simétrico, escudo de reglas |
| Profundo | Eco residual | Se divide, débil a resonancia |

---

## 10. Mapa mental de “lectura gráfica” para el jugador

- **Interactable:** siempre un matiz cálido o un destello rítmico (no solo “brilla todo”).
- **Peligro:** borde dentado, óxido, o partículas de sal que caen *antes* del daño.
- **Ruta bloqueada por habilidad:** silueta de la habilidad en el marco (marcas de dash, precipicio de doble salto, pozo de wall jump).
- **Secreto:** asimetría deliberada (un ladrillo distinto, una campana más baja, un manómetro muerto).

---

## 11. Entregables de arte recomendados

1. **Moodboards** por distrito (6 tableros).  
2. **Tileset base** compartido (sal / piedra / metal) + **kits de overlay** por distrito.  
3. **Prop kit** de válvulas, campanas, manómetros, señales de protocolo.  
4. **6 fondos de arena de jefe** (silueta clara, poco ruido en el suelo jugable).  
5. **Iconos de mapa** (20 áreas + secretos descubiertos).  
6. **Guía de color de UI** coherente con el hub (ámbar) y peligro (óxido).

---

## 12. Criterios de calidad (QA de level design)

- [ ] Desde el hub se puede intuir la dirección de al menos 3 distritos por color/iluminación del pasillo.
- [ ] Ningún soft-lock: toda habilidad nueva tiene ruta de vuelta.
- [ ] Cada jefe se “ensaya” en la zona previa con un mini-hazard del mismo verbo.
- [ ] Al menos 1 secreto por distrito accesible solo con backtracking.
- [ ] Tiempo de travesía hub → frente de exploración < 90 s cuando los atajos están abiertos.
- [ ] Plataformas letales nunca del mismo color exacto que el suelo seguro.

---

## 13. Notas de alineación con la narrativa existente

- **Mara** en Borde Blanco (01): presión cotidiana del agua.  
- **Teren** en Refugio (03): mapas y lectura de campanas.  
- **Narel** en Cisternas (10–11): ética de las reservas.  
- **Medidor / Protocolo** en Terrazas y Jefe 5: “prioridad de terrazas”.  
- **Final:** agua suficiente para la cisterna de superficie; la red se mantiene con mantenimiento compartido — el level design debe dejar **rutas de mantenimiento** visibles al terminar (atajos que permanecen).

---

## 14. Próximos pasos de producción (para el equipo)

1. Bloquear **plantas en gris** (blockout) de 03, 04, 05, 10, 20.  
2. Pintar **tileset sal/metal** base y probar legibilidad en movimiento real.  
3. Implementar **mapa del jugador** con las 20 celdas y conexiones de la tabla maestra.  
4. Colocar **5 atajos post-jefe** al hub.  
5. Diseñar en detalle **Jefe 1 y Jefe 6** primero (tutor y clímax).  
6. Sembrar los **15 secretos** tras tener las habilidades finales en prototipo.

---

*Documento de level design gráfico · Las Ruinas del Eco · 20 áreas · 6 jefes · 15 secretos*  
*Pensado para guiar arte, diseño y blockout en Unity 2D.*
