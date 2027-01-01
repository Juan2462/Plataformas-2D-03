# Mecánica de Resonancia — Diseño en profundidad
## Las Ruinas del Eco

**Estado actual en código:** recurso 0–100, +11 por golpe, curación tipo Focus (F, 0.85 s, coste 33, solo en suelo, se cancela con daño).  
**Este documento:** profundiza el sistema para que sea el **verbo central** del metroidvania (combate, exploración, narrativa y jefes), no solo “alma para curar”.

---

## 1. Fantasía de diseño

Sira no “gasta maná”. **Escucha y reutiliza la frecuencia** de la red hidráulica de Nacaral a través del resonador (instrumento de su madre).

- Golpear = arrancar un eco del mundo o del enemigo y guardarlo en el instrumento.
- Concentrarse = devolver ese eco al cuerpo (curación).
- Emitir = devolver el eco al entorno (hechizos, compuertas, secretos, jefes).

**Regla de oro:** toda gasto de resonancia debe sentirse como *sintonizar*, no como *consumir magia genérica*.

---

## 2. Pilares del sistema

| Pilar | Qué hace el jugador | Feedback |
|-------|---------------------|----------|
| **Acumular** | Golpes, pogo, finishers, campanas, manómetros | Barra / diapasón se llena; tono grave → agudo |
| **Conservar** | Decidir si curar, lanzar o abrir el mundo | Tensión de recurso (como HK, pero con más salidas) |
| **Emitir** | Hechizo, pulso de sintonía, finisher resonante | Onda visible, color cyan–violeta |
| **Escuchar** | Detectar secretos y debilidades | Contorno, vibración de props, UI mínima |

---

## 3. Recurso: modelo numérico recomendado

Mantener la base actual y fijar una economía clara.

| Parámetro | Valor propuesto | Notas |
|-----------|-----------------|--------|
| Máximo base | 100 | 3 curaciones exactas (33×3 = 99) |
| Coste curación | 33 | 1 máscara / 1 integridad |
| Ganancia golpe normal | 11 | ~3 golpes ≈ 1/3 de barra |
| Ganancia finisher | 11 + bonus (3–8) | Ya esbozado en CombateJugador2D |
| Ganancia pogo | 8–11 | Un poco menos si se spamea |
| Coste hechizo proyectil | 33 | Misma moneda que curar → decisión |
| Coste **Pulso de sintonía** (exploración) | 11 o 22 | Uso frecuente en puzzles |
| Coste finisher especial | 0–22 | Opcional; degradar si no hay recurso |
| Canalización curación | 0.75–0.90 s | Vulnerable |
| Condiciones curación | En suelo, sin dash, sin diálogo | Como ahora |

**Mejoras de techo (coleccionables):** +25 o +33 máximo (estilo vasos de alma), atados a secretos de cisternas / archivo.

---

## 4. Tres modos de emisión (kit del jugador)

### 4.1 Concentración (Focus) — *ya implementado*
- **Input:** mantener F (o acción “Concentrar”).
- **Efecto:** −33 resonancia, +1 vida.
- **Riesgo:** cancelación al recibir daño; inmóvil / frenado.
- **Profundización sugerida:**
  - Nivel 1: cura 1.
  - Nivel 2 (reliquia): cura 1 y da un **pulso corto** que empuja enemigos cercanos.
  - Nivel 3: al completar curación, **1 s de invulnerabilidad** (muy caro en tiempo, no en recurso extra).

### 4.2 Hechizo proyectil — *parcial en Jugador2D*
- **Coste:** 33.
- **Función combate:** daño a distancia, despierta `ReceptorMagiaEnemigo2D`.
- **Función exploración:** activar campanas lejanas, interruptores de eco.
- **Profundización:**
  - El proyectil deja un **eco residual** 1–2 s (hitbox débil o marcador para combos aéreos).
  - En niebla: el proyectil **ilumina** siluetas 0.5 s (legibilidad + fantasía).

### 4.3 Pulso de sintonía (nuevo verbo de exploración)
- **Input:** acción dedicada o “Concentrar + dirección” / toque rápido de F en el aire o cerca de objeto sintonizable.
- **Coste:** 11 (pulso menor) o 22 (pulso mayor).
- **Efecto:** onda corta en radio 2–3 unidades.
- **Interactúa con:**
  - `SelloSalFragil2D` / muros huecos (alternativa parcial al slam).
  - Campanas (abrir secretos rítmicos).
  - Manómetros a 0 (reset visual).
  - Barreras de eco en el Pasadizo de las Resonancias (área 12).
  - Revelar plataformas fantasma en niebla durante 3–5 s.

Este verbo evita que la resonancia sea solo combate+cura y la ata al mapa de 20 áreas.

---

## 5. Resonancia en combate (profundidad)

### 5.1 Cadena de decisiones

```
Golpear → +resonancia
    ├─ ¿Vida baja? → Concentrar (−33, riesgo)
    ├─ ¿Jefe en ventana? → Hechizo (−33) o Finisher
    └─ ¿Ruta bloqueada? → Pulso (−11/22)
```

El jugador experto **no llena la barra por llenarla**: la mantiene en bandas (p. ej. 33–66) para tener siempre una cura o un hechizo.

### 5.2 Finishers resonantes
- Último golpe del combo puede gastar 0–22 y a cambio:
  - más hitstop, más daño, **+bonus de resonancia si conecta** (inversión a riesgo).
- Si no hay resonancia y el finisher costaba recurso → degradar a golpe fuerte normal (ya previsto en combate).

### 5.3 Pogo y resonancia
- Pogo en enemigo/objeto rebotable: gana resonancia y **recarga dash** (fantasía: el eco te empuja).
- Pogo en **campana**: nota musical + resonancia extra una vez por campana hasta reposo.

### 5.4 Defensa / parry
- Parry perfecto: **+5–11 resonancia** (recompensa a skill, no solo invulnerabilidad).
- Encaja con el tono “escuchar el golpe entrante”.

---

## 6. Resonancia en el espacio (level design)

### 6.1 Props sintonizables (capa de diseño)

| Prop | Señal justa | Al emitir pulso / hechizo |
|------|-------------|---------------------------|
| Campana cerámica | Cuelga más baja / color distinto | Abre puerta, revela hueco, aturde enemigos cercanos |
| Manómetro | Aguja en cero o temblando | Activa compuerta de servicio |
| Válvula marcada | Símbolo del diapasón | Cambia flujo → plataformas de agua/vapor |
| Muro de sal fino | Grietas en patrón de ondas | Rompe (como slam suave) |
| Barrera de eco | Rejilla violeta audible | Solo cede con pulso mayor o hechizo |
| Agua quieta | Reflejo desfasado | Revela plataforma sumergida |
| Archivo / placa | Texto ilegible | Muestra registro sonoro (lore) |

### 6.2 Por distrito (uso típico)

| Distrito | Uso de resonancia |
|----------|-------------------|
| Campanas | Ritmo y campanas; tutorial del pulso |
| Válvulas | Manómetros y compuertas; coste 11 frecuente |
| Niebla | Revelar geometría; hechizo como linterna |
| Cisternas | Eco bajo el agua; secretos de reflejo |
| Terrazas | Protocolo: barreras que “no reconocen frecuencia” hasta tener mejora |
| Profundo / final | Sintonizar el Diapasón: minijuegos de frecuencia en jefes 5–6 |

### 6.3 Gating elegante
No cerrar solo con “necesitas skill X”, sino:

1. **Ver** el atajo (campana al otro lado).  
2. **Intentar** sin resonancia suficiente (fallo claro, sin daño injusto).  
3. **Volver** tras combatir y emitir.

---

## 7. Jefes y resonancia

| Jefe | Relación con resonancia |
|------|-------------------------|
| 1 Campanas | Ondas de campana; el jugador puede **contestar** con pulso para cancelar un ataque cargado |
| 2 Autómata | Ventanas de daño marcadas en manómetro; hechizo interrumpe calibración |
| 3 Niebla | Jefe se oculta; pulso/hechizo lo siluetea |
| 4 Cisternas | Fases con agua: emitir cerca del agua crea **eco-stagger** |
| 5 Protocolo | “Frecuencia no reconocida” → hay que sintonizar (minijuego de pulsos en orden) |
| 6 Diapasón | La barra de resonancia es parte del **idioma del combate** (sintonía / discordancia) |

---

## 8. UI / feedback (legibilidad)

1. **Barra o diapasón segmentado en tercios (33)** — se lee cuántas curas/hechizos quedan.  
2. **Al ganar resonancia:** tick corto + flash del instrumento (no de toda la pantalla).  
3. **Al concentrar:** anillo de progreso en el personaje; cancelación = rotura del anillo.  
4. **Pulso:** onda 2D de un solo color (cyan); secretos cercanos hacen **ping**.  
5. **Modo accesible:** ya existe `ReducirDestellos` en feedback de impacto; el pulso debe respetarlo (onda más opaca, menos flashes).

---

## 9. Progresión de mejoras (meta)

| Mejora | Efecto | Dónde esconderla |
|--------|--------|------------------|
| Cámara de eco I | Máx. +25 | Secreto S07 / cisternas |
| Cámara de eco II | Máx. +25 | Archivo (17) |
| Diapasón afinado | Canalización −0.15 s | Secreto de campanas |
| Cuerda de madre | Al curar, pulso menor gratis | Lore Mara / final opcional |
| Lente de niebla | Hechizo revela 1 s más | Acueducto |
| Protocolo pirateado | Barreras de terrazas cuestan −11 | Tras Jefe 5 |

---

## 10. Economía de combate (números orientativos)

Enemigo estándar: **2–3 hits** a 1 de daño → **+22–33** resonancia por enemigo si se conectan todos.  
Por tanto: limpiar un salón de 3 enemigos ≈ **1 cura o 1 hechizo**.

Jefe: fases deben soltar **orbes de eco** (igual que botín de alma) si el jugador está fallando golpes — nunca dejar el recurso a cero por diseño sin salida (salvo desafío opcional).

```text
Orbe de eco menor: +6
Orbe de eco mayor (fin de fase): +22
```

---

## 11. API de diseño para programación

Contratos claros para no mezclar todo en `Jugador2D`:

```csharp
// Ya existe
int ResonanciaActual, ResonanciaMaxima
void GanarResonancia(int)
void EstablecerResonancia(int)
bool EstaConcentrandose
bool PuedeConcentrarse()
void IniciarConcentracion() / CancelarConcentracion()

// Ampliar
bool IntentarGastar(int coste)           // false si no alcanza
bool IntentarHechizo()                   // gasta 33, dispara proyectil
bool IntentarPulsoSintonia(int coste)    // 11 o 22, capa exploración
bool EstaEnBandaDeCura => Actual >= CosteCuracion
```

**Objetos del mundo:**

```csharp
interface ISintonizable2D
{
    bool PuedeSintonizar(ResonanciaJugador2D fuente, int potencia);
    void AlSintonizar(ResonanciaJugador2D fuente, int potencia);
}
```

Campanas, manómetros, barreras y sellos implementan `ISintonizable2D`.  
El pulso hace `OverlapCircle` NonAlloc y llama `AlSintonizar`.

---

## 12. Riesgos de diseño y cómo evitarlos

| Riesgo | Mitigación |
|--------|------------|
| Solo se usa para curar | Pulso barato + gates de mapa + parry con premio |
| Spam de hechizo | Coste 33 = misma cura; recuperación solo con combate/exploración activa |
| Jugador perdido sin recurso | Bancos del hub rellenan resonancia (ya hay restauración en altares) |
| Confusión de inputs | Concentrar = mantener; Pulso = toque; Hechizo = botón de magia |
| Niebla ilegible | Revelación corta, nunca ocultar colliders críticos sin silueta |

---

## 13. Orden de implementación sugerido

### Fase A — Solidificar lo existente
1. UI segmentada en tercios de 33.  
2. `IntentarGastar(int)` centralizado (cura, hechizo, finisher).  
3. Orbes de eco en muerte de enemigo / fin de fase.

### Fase B — Exploración
4. `ISintonizable2D` + Pulso (coste 11).  
5. 3 props tutorial en Canal de las Campanas.  
6. 1 barrera de eco en área 12.

### Fase C — Combate expresivo
7. Parry → +resonancia.  
8. Finisher con bonus / coste opcional.  
9. Hechizo ilumina niebla 0.5 s.

### Fase D — Fantasía final
10. Mejoras de techo (+máx).  
11. Jefe 5 con secuencia de sintonía.  
12. Jefe 6 lee el estado de la barra como parte del telegraph.

---

## 14. Resumen en una frase

> **La resonancia es el eco de Nacaral guardado en el instrumento de Sira: se gana escuchando el combate, se arriesga al devolverlo al cuerpo, y se gasta para hacer que el mundo vuelva a responder.**

Cuando combate, mapa y jefes hablan el mismo idioma (ondas, campanas, manómetros, frecuencia), el sistema deja de ser “maná residual” y se convierte en la identidad del juego.

---

## 15. Checklist de diseño

- [ ] Tres sumideros claros: curar / hechizo / pulso  
- [ ] Un generador principal: golpes (+ pogo + parry + orbes)  
- [ ] UI en tercios de 33  
- [ ] Al menos un puzzle de pulso por distrito  
- [ ] Cada jefe usa resonancia de forma distinta  
- [ ] Bancos rellenan resonancia  
- [ ] Cero soft-lock por quedarse a 0 en zona nueva (siempre hay enemigos o retorno)  
- [ ] Accesibilidad: pulsos sin destellos agresivos  

---

*Documento de profundización de mecánica · compatible con ResonanciaJugador2D actual y CombateJugador2D*
