# Patrón Strategy — combate de Sira

## Idea

```
Input ataque
    → SelectorEstrategiaAtaque2D.IntentarAtacar()
        → IEstrategiaAtaque2D.PuedeEjecutar / Ejecutar
            → EstrategiaAtaqueEspada2D  → Jugador2D.EjecutarAtaqueEspadaInterno
            → EstrategiaAtaqueHechizo2D → Jugador2D.IntentarLanzarHechizo
```

El jugador (contexto) no contiene un `switch` gigante de tipos de ataque:
solo delega en la estrategia activa.

## Instalación

1. Copia a `Assets/Scripts/Jugador/Combate/` (o `Assets/Scripts/Combate/`):
   - `IEstrategiaAtaque2D.cs`
   - `EstrategiaAtaqueEspada2D.cs`
   - `EstrategiaAtaqueHechizo2D.cs`
   - `SelectorEstrategiaAtaque2D.cs`
   - `Jugador2D.StrategyHooks.cs`  (partial; misma carpeta que los otros Jugador2D.*)

2. En el GameObject de Sira: **Add Component → Selector Estrategia Ataque 2D**.

3. En el partial `Update` / input de ataque, opcionalmente:

```csharp
// En lugar de solo Atacar():
var selector = GetComponent<SelectorEstrategiaAtaque2D>();
if (selector != null)
    selector.IntentarAtacar();
else
    Atacar(); // fallback
```

O deja el ataque de espada como está y usa el selector solo para alternar hechizo/espada con otra tecla:

```csharp
selector.IntentarAtacarCon(SelectorEstrategiaAtaque2D.TipoAtaque.Hechizo);
```

## Ampliar

Nueva arma o skill:

1. Clase `EstrategiaAtaqueX2D : IEstrategiaAtaque2D`
2. Registrar en `SelectorEstrategiaAtaque2D`
3. Sin tocar el resto del movimiento del jugador
EOF
