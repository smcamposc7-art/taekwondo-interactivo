# Taekwondo Interactivo

Aplicación multimedia educativa para consultar y repasar las técnicas básicas y el reglamento
de puntuación del taekwondo. Proyecto de Ingeniería I – TIC (202456921), Ingeniería Multimedia,
UNAD – ECBTI, 2026.

**Autora:** Sara Maily Campos Calderón
**Tutora:** Lina Beatriz Forero Rojas
**Grupo:** 202456921_35

## Sitio web del proyecto

https://taekwondo-interactivo.vercel.app

## Prototipo en línea

https://taekwondo-interactivo-unad.surge.sh

## Estructura del repositorio

```
Assets/            Proyecto de Unity (escenas, scripts, arte y audio)
Packages/          Dependencias del proyecto
ProjectSettings/   Configuración de Unity
web/               Sitio web del proyecto (HTML, CSS y JS, sin frameworks)
```

El sitio está en `web/` y se publica como sitio estático. No requiere compilación.

## Ejecutar el sitio en local

Desde la carpeta `web/`:

```
python -m http.server 8100
```

Luego abrir `http://127.0.0.1:8100/`.

## Publicación

- **Código:** https://github.com/smcamposc7-art/taekwondo-interactivo
- **Sitio web:** https://taekwondo-interactivo.vercel.app (Vercel, *Root Directory* = `web`, sin compilación)
- **Prototipo WebGL:** https://taekwondo-interactivo-unad.surge.sh

## Créditos de recursos

- Sonido de clic: “Click sound 1”, Paulius Jurgelevičius (álbum *Public Domain*).
- Música de fondo: pista de uso libre incluida en el prototipo; el archivo no identifica autor.
- Tipografías del sitio: Anton y Manrope (SIL Open Font License).
- Marca institucional: UNAD, usada con fines académicos.
- Motor y herramientas: Unity, TextMeshPro y Krita pertenecen a sus respectivos autores.
