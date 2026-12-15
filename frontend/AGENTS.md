# AGENTS.md — Frontend Angular (AutoUpdater)

Este archivo aplica únicamente al frontend ubicado en `frontend/`.

## 1. Alcance

AutoUpdater es una herramienta de **despliegue automático de aplicaciones**.
Este documento cubre solo su **interfaz web**, en `frontend/`.

## 2. Stack fijado

| Qué | Fijación |
|---|---|
| Angular | 22, standalone (`bootstrapApplication`, providers en `app.config.ts`) |
| UI | Angular Material, en versión compatible con Angular 22 |
| Layout | Bootstrap Grid 5.3.9, local en `src/grid.css` |
| API | `ng-openapi-gen` 1.1.0 (npm), desde el OpenAPI del API |

## 3. Regla principal: simplicidad extrema (KISS)

Mantenerlo simple: *"Keep It Simple, Stupid"*.

- Siempre elegir la solución más simple que funcione.
- Está prohibida la sobreingeniería: no crear capas, abstracciones,
  servicios ni patrones que no sean necesarios para lo que se pide.
- No agregar componentes, clases, funciones, archivos, paquetes ni
  comportamientos no pedidos o "por si acaso".
- No refactorizar ni tocar código que no tenga relación con la tarea.
- Reutilizar lo que ya existe antes de crear algo nuevo.
- Tras cada cambio, verificar que compila: ejecutar `npm run build`.

## 4. Regla de oro: ante la duda, no avanzar

- Está prohibido suponer o dar por sentado algo.
- Ante cualquier duda, aunque sea mínima, **preguntar antes de hacer
  nada**. Esta regla tiene prioridad sobre terminar rápido.
- Si hay duda entre agregar o no algo, **no agregarlo** hasta confirmar.
- No inventar nombres, valores ni estilos si no están definidos.
- Si la duda no puede resolverse, detenerse, informarla y esperar.

## 5. Áreas separadas, sin NgModule

- Dentro de `src/app/` hay cuatro áreas, sin acentos en los nombres de
  carpeta: `usuario/`, `servidor/`, `aplicacion/` y `configuracion/`.
  Cada área contiene solo lo suyo, sin mezclar responsabilidades.
- No usar archivos NgModule: usar componentes standalone que importan
  lo que usan. Cargar de forma perezosa por rutas: `loadComponent`
  para una página y `loadChildren` hacia las rutas de un área.
  Registrar los providers globales en `app.config.ts`.
- Crear subcarpetas como `paginas/`, `componentes/` o servicios propios
  solo cuando haya código de ese tipo. Nada de carpetas vacías
  creadas "por estructura".

Árbol de ejemplo (no crear carpetas vacías solo para imitarlo):

```text
src/
  main.ts
  styles.css
  grid.css
  app/
    app.config.ts
    usuario/
    servidor/
    aplicacion/
    configuracion/
    shared/
    api/            # generado, no editar a mano
```

## 6. Carpeta `shared/`

- `shared/` va en inglés y sin guión: es una excepción expresa al idioma.
- Contiene solo lógica reutilizable entre áreas: mensajes (servicio
  propio) y componentes reutilizables, como los de tipo modal, para no
  repetirlos en cada área.
- Importar directamente desde `shared/` donde se use.
- No existe `SharedModule` ni `shared.module.ts`: no crearlos.
- No crear subcarpetas dentro de `shared/` que no se usen.

## 7. Servicios generados (`api/`)

- Toda comunicación con el API .NET usa lo generado por `ng-openapi-gen`
  desde el OpenAPI que emite Core en `/openapi/v1.json` (emitido como
  OpenAPI 3.1; el generador no soporta 3.2). Salida: `src/app/api`
  (la de defecto), con `"services": true` y `"promises": true`.
- El generador produce un servicio por tag que devuelve `Promise`,
  funciones `fn/` por operación, los modelos y `api-configuration`.
- Consumir inyectando el servicio por tag y usando sus métodos, que
  devuelven `Promise`. Importar los modelos desde lo generado.
- No escribir a mano servicios ni modelos que dupliquen lo generado.
- No editar a mano el código generado: al cambiar la API, regenerarlo.
- Configurar la `rootUrl` con `provideApiConfiguration` en
  `app.config.ts`, nunca editando el `api-configuration.ts` generado.
- El API siempre responde JSON.
- La configuración exacta (`ng-openapi-gen.json`, script de npm) se
  define al implementar el generador; ante la duda, preguntar.

## 8. Estilos

- Usar componentes de Angular Material, con controles de apariencia
  `outline` y esquinas redondeadas.
- Hacer el layout con las clases de `src/grid.css` (`container`, `row`,
  `col-*`, `offset`, gutters y utilidades), incluido como estilo global.
  No crear otro sistema de grillas ni editar `grid.css`: es de terceros.
- Centralizar los colores temáticos en variables CSS en un solo lugar:
  los principales de Material (`primary`, `accent`, `warn` y los que
  defina el tema). Guardar también el radio de borde redondeado en una
  variable. Nada de valores de color "quemados" en los componentes.
  Este documento no fija valores de color concretos.
- Mantener un diseño moderno y cuidado.

## 9. Idioma

- Todo identificador propio nuevo va en español: componentes, servicios
  propios, variables, carpetas y textos.
- Nombres de archivos y carpetas sin acentos ni `ñ`.
- Excepciones expresas, que quedan como están: lo que imponen Angular
  y Material (por ejemplo los tokens `primary`, `accent`, `warn` y la
  apariencia `outline`), las clases de Bootstrap Grid, la carpeta
  `shared/` y los nombres del código generado en `src/app/api/`.
