# Diseño de Personaje y Animaciones: Sira

**Proyecto:** *Las Ruinas del Eco (Nacaral)* — `Plataformas-2D`  
**Rol:** Reparadora de instrumentos hidráulicos del Borde Blanco  
**Identidad:** 100% humana y original (sal, agua, cerámica, cobre oxidado y sonido) — sin máscara, cuernos ni silueta de criatura.

---

## 1. Arte Conceptual y Hoja de Movimientos

````carousel
![Concepto maestro de Sira — perfil derecho, frente, espalda 3/4, resonador cerámico y vial de presión](/C:/Users/Usuario/.gemini/antigravity/brain/bbc8ed5c-a676-43b4-9779-cfefbffcb3f7/sira_master_concept_1798483941842.jpg)
<!-- slide -->
![Hoja de 16 poses de movimiento y combate de Sira](/C:/Users/Usuario/.gemini/antigravity/brain/bbc8ed5c-a676-43b4-9779-cfefbffcb3f7/sira_movesheet_1798483931670.jpg)
````

> [!NOTE]
> **Dos detalles a decidir antes de producir los sprites finales:**
> 1. **Prenda móvil:** en el concepto maestro Sira lleva **cinta en la frente + capucha corta**, mientras que en la hoja de poses lleva **pañuelo al cuello + chaleco**. Ambas funcionan genial para dar lectura de movimiento (cola secundaria en salto, dash y caída); conviene fijar una sola para el *master still* definitivo.
> 2. **Expresión de *Hurt* (fila 4, col. 3):** en la hoja de referencia salió ligeramente sonriente; al animar el frame real conviene cambiar la boca/ceño a impacto seco y añadir un *flash* blanco de 1–2 frames.

### Paleta de color compartida

| Uso | Color aprox. | Función de lectura |
|---|---|---|
| Túnica / poncho principal | Azul pizarra apagado (`#4A6073`) | Separa a Sira de los fondos cálidos/salinos |
| Lino inferior / mangas | Hueso salino (`#CFD6D2`) | Contraste claro en torso y brazos |
| Hebillas / mango / detalles | Cobre oxidado (`#B87346`) | Guiño visual a los talleres y válvulas |
| Botas / guantes / pantalón | Tierra oscura (`#4F3B2F`) | Ancla el peso sobre el suelo |
| Pañuelo + vial + VFX | Aguamarina pálido (`#A2F2EB`) | Energía resonante, Dash, Pogo y Pulso |

---

## 2. Catálogo Técnico de Movimientos (mapeado a `Jugador2D.*.cs`)

Los parámetros numéricos salen directamente de [Jugador2D.cs](file:///C:/Users/Usuario/Documents/GitHub/Proyecto-2D/Plataformas-2D/Assets/Scripts/Jugador/Jugador2D.cs), [Jugador2D.Movimiento.cs](file:///C:/Users/Usuario/Documents/GitHub/Proyecto-2D/Plataformas-2D/Assets/Scripts/Jugador/Jugador2D.Movimiento.cs), [Jugador2D.Combate.cs](file:///C:/Users/Usuario/Documents/GitHub/Proyecto-2D/Plataformas-2D/Assets/Scripts/Jugador/Jugador2D.Combate.cs), [Jugador2D.Descarga.cs](file:///C:/Users/Usuario/Documents/GitHub/Proyecto-2D/Plataformas-2D/Assets/Scripts/Jugador/Jugador2D.Descarga.cs) y [Jugador2D.Animacion.cs](file:///C:/Users/Usuario/Documents/GitHub/Proyecto-2D/Plataformas-2D/Assets/Scripts/Jugador/Jugador2D.Animacion.cs).

### A. Locomoción básica (desde el minuto 1)

| # | Estado / Animación | Frames | FPS | Loop | Física real en Unity | Parámetro en `Player AC` |
|---:|---|---:|---:|:---:|---|---|
| 1 | **Idle** (reposo + respiración) | 4–6 | 6 | Sí | `enSuelo && \|vX\| ≤ 0.15` | `idle` (`bool`) ✅ |
| 2 | **Run** (carrera) | 6–8 | 12 | Sí | `velocidad = 7`, `aceleracion = 55` | `move` (`bool`), `xVelocity` ✅ |
| 3 | **Jump Rise** (ascenso) | 2–3 | 10 | No | `fuerzaSalto = 13`, `corteSalto = 0.5`, `coyote = 0.12s`, `buffer = 0.14s` | `inAir` + `yVelocity > 0` ✅ |
| 4 | **Fall** (caída) | 2–3 | 10 | Sí | `multiplicadorCaida = 2.2` | `inAir` + `yVelocity < 0` ✅ |
| 5 | **Land** (aterrizaje) | 2–3 | 14 | No | Primer frame en suelo tras `inAir` | `land` (`bool`) ✅ |
| 6 | **Ladder Climb** (escalera) | 4 | 8 | Sí | `escaleras.Count > 0 && \|inputY\| > 0.01`, `gravity = 0` | ⚠️ **Falta** (`isClimbing`) |

### B. Movilidad avanzada y habilidades desbloqueables

| # | Estado / Animación | Frames | FPS | Loop | Física / Desbloqueo real | Parámetro en `Player AC` |
|---:|---|---:|---:|:---:|---|---|
| 7 | **Wall Grab** (agarre) | 1–2 | 6 | Sí | `EscaladaParedes`, en pared sin deslizar | `wallGrab` (`bool`) ✅ |
| 8 | **Wall Slide** (deslizar) | 2–3 | 8 | Sí | `velocidadDeslizamientoPared = 2.2` | `wallSlide` (`bool`) ✅ |
| 9 | **Wall Jump** (salto de pared) | 2 | 12 | No | `(9, 12.5)`, bloqueo control `0.12s` | ⚠️ Usar `inAir` o trigger propio |
| 10 | **Dash** *(Z4 Canal)* | 3–4 | 18 | No | `velocidadDash = 16`, `duracion = 0.16s`, `cooldown = 0.5s` | ⚠️ **Falta** (`IsDashing` se envía en código pero no existe en AC) |
| 11 | **Double Jump** *(opcional)* | 3–4 | 14 | No | `fuerzaDobleSalto = 10` (`DobleSaltoDesbloqueado`) | ⚠️ **Falta** (`DoubleJump`) |
| 12 | **Descarga de Presión** *(Z6 Talleres)* | 2 caída + 3 impacto | 14 | No | `Abajo + Dash` en aire; `vDown = 25`, `radio = 2.4`, `daño = 2` | ⚠️ **Falta** (`IsGroundPounding`, `GroundPoundLand`) |

### C. Combate, resonancia y estados

| # | Estado / Animación | Frames | FPS | Loop | Física / Mecánica real | Parámetro en `Player AC` |
|---:|---|---:|---:|:---:|---|---|
| 13 | **Attack Horizontal** | 3–4 (1 ant. / 1 act. / 2 rec.) | 18 | No | `alcance = 1.15`, `alto = 0.8`, `dur = 0.18s`, `rec = 0.35s` | `attack` ✅ *(unificar mayúsculas)* |
| 14 | **Attack Up** | 3–4 | 18 | No | `inputY > 0.5` | ⚠️ **Falta** (`AttackUp`) |
| 15 | **Attack Down / Pogo** | 3–4 | 18 | No | En aire + `inputY < -0.5`; rebote `12.5` + recarga Dash | ⚠️ **Falta** (`AttackDown`) |
| 16 | **Guard / Defend** | 2 | 10 | Sí | `zonaDefensa.enabled`, destruye `EnemyAttack` | ⚠️ **Falta** (`IsDefending`) |
| 17 | **Pulso a Distancia / Hechizo** *(Z8 Jardines)* | 4 | 14 | No | `costeResonancia = 33`, dispara `HechizoProyectil2D` | ⚠️ **Falta** (`CastPulse`) |
| 18 | **Concentrar / Curar** | 3–4 | 8 | Sí | `ResonanciaJugador2D.EstaConcentrandose` (inmoviliza) | ⚠️ **Falta** (`IsFocusing`) |
| 19 | **Hurt / Knockback** | 2–3 | 12 | No | Al recibir daño (`ReceptorDanioJugador2D`) | `stun` ✅ *(o alias `Hurt`)* |
| 20 | **Rest / Altar** *(+ Interactuar)* | 2–3 | 4 | Sí | Puntos de descanso en Z3, Z5, Z8, Z10 | ⚠️ **Falta** (`IsResting`) |

> [!TIP]
> **Extra recomendado para *game feel*:** añadir una animación breve de **Death / Derrota** (4 frames, sin loop) y reutilizar `LedgeClimb` (ya presente en `Assets/Sprites/Jugador/Movement/Character 1 Ledge Climb.png`) solo si decides activar trepado de bordes en el mapa.

---

## 3. Especificaciones Técnicas de Sprites para Unity

- **Pivote único:** `Bottom Center` (`(0.5, 0.0)`) en **todos** los frames (incluso en aire y ataques) para que los pies no floten ni salten al cambiar de estado.
- **Tamaño de celda uniforme:** p. ej. **`128 × 128 px`** (HD hand-drawn) o **`64 × 64 px`** (pixel/compacto) con margen libre para el arco del resonador y el pañuelo.
- **Escala de colisión (`BoxCollider2D`):** mantener el cuerpo de Sira ~**`0.6 × 1.6`** unidades Unity y el `alcanceAtaque` de `1.15` coherente con la longitud visual del arco resonante.
- **Alineación con `Player AC.controller`:** crear los 10 parámetros faltantes (`IsDashing`, `IsGroundPounding`, `GroundPoundLand`, `AttackUp`, `AttackDown`, `CastPulse`, `IsDefending`, `IsFocusing`, `isClimbing`, `IsResting`) para que [Jugador2D.Animacion.cs](file:///C:/Users/Usuario/Documents/GitHub/Proyecto-2D/Plataformas-2D/Assets/Scripts/Jugador/Jugador2D.Animacion.cs) deje de disparar parámetros que hoy no existen.
- **VFX separados del cuerpo cuando sea posible:** el arco de golpe, el anillo del doble salto, la estela de Dash (`EstelaDash2D.cs`) y la onda de la Descarga de Presión funcionan aún mejor como *sprites/partículas hijas* para escalarlos con `alcanceAtaque` y `radioImpactoDescarga`.

---

## 4. Próximos pasos recomendados

1. **Aprobar la variante visual** (cinta + capucha vs. pañuelo al cuello + chaleco).
2. **Alinear `Player AC.controller` + `Jugador2D.Animacion.cs`** para conectar *Dash*, *Descarga de Presión*, *Attack Up/Down*, *Defensa*, *Pulso a distancia*, *Escalera*, *Concentrar* y *Descanso* (puedo generar un script de editor que los añada automáticamente sin tocar lo existente).
3. **Producir el set de animaciones finales** para el primer hito jugable en orden de prioridad:
   - **Tanda 1 (prototipo):** `Idle`, `Run`, `Jump Rise`, `Fall`, `Land`, `Attack Horizontal`, `Hurt`.
   - **Tanda 2 (combate + Z4):** `Dash`, `Attack Up`, `Attack Down / Pogo`, `Guard`, `Rest`.
   - **Tanda 3 (resto del juego):** `Wall Slide`, `Wall Jump`, `Descarga de Presión`, `Pulso a distancia`, `Ladder`, `Focus`, `Death`.
   - Puedes procesarlos y registrarlos con `agent-sprite-forge` (ya instalado en `C:\Users\Usuario\.agents\skills`).
