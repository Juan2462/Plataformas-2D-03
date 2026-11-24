# Firma digital RSA de guardados

## Objetivo

Detectar JSON de partida **alterados** o corruptos con una firma RSA-SHA256, además del checksum SHA256.

## Limitación importante

En un juego **single-player offline**, la clave privada no puede mantenerse secreta si está dentro del cliente. Un atacante avanzado puede extraerla y firmar saves modificados.

| Escenario | Qué aporta RSA |
|-----------|----------------|
| Corrupción de disco / edición accidental | Muy útil |
| Jugador casual editando JSON | Disuade / bloquea |
| Cheats determinados offline | No es suficiente |
| Guardado en servidor | Ideal: privada solo en backend |

## Archivos

| Archivo | Uso |
|---------|-----|
| `FirmaRSA2D.cs` | Generar claves, firmar, verificar |
| `ServicioFirmaRSA2D.cs` | MonoBehaviour con TextAssets de claves |
| `RSAFirmaUtilidadEditor.cs` | Menú Editor para generar/firmar |
| `GuardadoJSON2D.cs` | Firma al guardar / verifica al cargar |

## Pasos

### 1. Generar claves

Menú Unity: **Las Ruinas del Eco → RSA → Generar par de claves**

Se crean en `persistentDataPath/rsa_keys/`:
- `rsa_private.json` — secreta
- `rsa_public.json` — distribuible

### 2. Importar clave pública

1. Copia `rsa_public.json` a `Assets/Resources/rsa_public.json` (TextAsset).
2. Crea un GameObject `ServicioFirmaRSA` en la escena bootstrap.
3. Add Component `ServicioFirmaRSA2D`.
4. Asigna `clavePublicaXml`.
5. **No** asignes la privada en el build de release.

### 3. Firmar al guardar (desarrollo)

- Asigna temporalmente `clavePrivadaXml` en el inspector **solo en el editor**, o
- Usa el menú **Firmar slot_0.json**.

En builds de jugadores sin privada: el juego **verifica** pero no firma de nuevo (los saves firmados en una sesión con privada seguirán verificándose).

### 4. Política de carga

En `ServicioFirmaRSA2D`:
- `exigirFirmaEnCarga = true` → sin `.sig` válido no carga el slot.
- `false` → solo registra warning (útil en prototipo).

## Formato en disco

```
saves/slot_0.json
saves/slot_0.json.sha256   (integridad hash)
saves/slot_0.json.sig      (firma RSA en Base64)
saves/slot_0.json.bak
```

La firma se calcula sobre los **bytes UTF-8 exactos** del JSON firmado. Cualquier cambio en el JSON invalida el `.sig`.

## API

```csharp
FirmaRSA2D.GenerarParClaves(out string priv, out string pub);
string sig = FirmaRSA2D.FirmarTextoBase64(json, priv);
bool ok = FirmaRSA2D.VerificarTextoBase64(json, sig, pub);
```

## Checklist release

- [ ] Solo clave pública en el build
- [ ] Privada fuera de git (`.gitignore`: `rsa_private.json`)
- [ ] `exigirFirmaEnCarga` según política
- [ ] Probar: editar a mano un `slot_0.json` → debe rechazarse
