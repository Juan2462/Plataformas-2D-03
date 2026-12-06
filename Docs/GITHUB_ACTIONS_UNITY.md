# GitHub Actions — Plataformas-2D-03

Repo: https://github.com/Juan2462/Plataformas-2D-03  
Rama por defecto: `Primera-1`  
Unity: 6000.3.26f1 (Unity 6)

## Workflows

| Archivo | Cuándo | Qué hace |
|---------|--------|----------|
| `.github/workflows/unity-ci.yml` | push/PR a main, master, Primera-1 + manual | Importa el proyecto y ejecuta tests / valida compilación |
| `.github/workflows/unity-build.yml` | tag `v*` o manual | Build Windows 64 y sube artefacto |

## Secrets obligatorios

En el repo: **Settings → Secrets and variables → Actions**

| Secret | Contenido |
|--------|-----------|
| `UNITY_LICENSE` | Texto completo del archivo `.ulf` de licencia Unity |
| `UNITY_EMAIL` | Email de la cuenta Unity (si el método de activación lo pide) |
| `UNITY_PASSWORD` | Contraseña (si el método lo pide) |

Guía de activación: https://game.ci/docs/github/activation

## Uso

1. Configura los secrets.
2. Ve a la pestaña **Actions**.
3. Ejecuta **Unity CI** con *Run workflow*, o haz push a `Primera-1`.
4. Para un build Windows: **Unity Build Windows** → *Run workflow*, o crea un tag `v0.1.0`.

## Notas

- `unityVersion: auto` lee `ProjectSettings/ProjectVersion.txt`.
- El proyecto Unity está en la **raíz** del repo (no hace falta `projectPath`).
- La primera ejecución puede tardar mucho (descarga del Editor + import).
- Cache de `Library/` acelera los siguientes jobs.
