# Validación de integridad de JSON

## Archivos

| Archivo | Rol |
|---------|-----|
| `IntegridadJSON2D.cs` | SHA256, backup `.bak`, validación, recuperación |
| `GuardadoJSON2D.cs` | Usa integridad al guardar/cargar |
| `GuardadoInputJSON2D.cs` | Input overrides con checksum |

## Qué se comprueba

1. **Existencia** del archivo  
2. **Parseo** con `JsonUtility`  
3. **Versión** entre `VersionMinSoportada` y `VersionActual`  
4. **Campos mínimos**: posiciones finitas, tiempos ≥ 0, vidas coherentes  
5. **SHA256** en archivo hermano `slot_N.json.sha256`  

## Al guardar

```
slot_0.json.tmp  →  slot_0.json
slot_0.json.sha256.tmp  →  slot_0.json.sha256
copia de seguridad: slot_0.json.bak (+ .sha256 del anterior)
```

## Al cargar

```
Validar principal
  OK → usar
  FAIL → validar .bak
    OK → restaurar .bak sobre principal y usar
    FAIL → partida nueva + warning
```

## API de validación

```csharp
var r = GuardadoJSON2D.ValidarRanura(0);
Debug.Log(r.ok + " " + r.mensaje);

foreach (var m in GuardadoJSON2D.ListarRanuras())
{
    // m.integro, m.mensajeValidacion
}
```

## Menú de partidas

Muestra ranuras corruptas como “dañada” si `!m.integro`, y ofrece borrar o recuperar desde backup (automático al cargar).

## Nota de seguridad

SHA256 detecta **corrupción y edición manual accidental**. No es anti-cheat criptográfico (el hash va junto al archivo). Para anti-tamper serio haría falta firma con clave privada en el servidor.
