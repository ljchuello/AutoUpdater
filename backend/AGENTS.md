# AGENTS.md — Backend .NET (AutoUpdater)

Este archivo aplica únicamente al proyecto .NET ubicado en `backend/`.

## 1. Contexto

AutoUpdater es una herramienta de **despliegue automático de aplicaciones**.
Este documento cubre solo su parte .NET.

## 2. Stack fijado

| Proyecto | Tipo | Versión |
|---|---|---|
| `Core` | ASP.NET Core Web API | .NET 11 (`net11.0`) |
| `Contracts` | Biblioteca de clases | .NET 11 (`net11.0`) |
| `Agent` | Windows Forms | .NET 11 para Windows (`net11.0-windows`) |

- Base de datos: **SQLite**, mediante EF Core
  (`Microsoft.EntityFrameworkCore.Sqlite` 11.0.1).
- La solución es `backend/AutoUpdater.slnx`.

## 3. Regla principal: simplicidad extrema (KISS)

Mantenerlo simple: *"Keep It Simple, Stupid"*.

- Siempre elegir la solución más simple que funcione.
- Está prohibida la sobreingeniería: no crear capas, abstracciones,
  interfaces, repositorios, servicios ni patrones que no sean necesarios
  para lo que se pide.
- No agregar campos, clases, funciones, archivos, paquetes ni
  configuraciones "por si acaso" o pensando en el futuro.
- No refactorizar ni tocar código que no tenga relación con la tarea.
- Reutilizar lo que ya existe antes de crear algo nuevo.
- Ante dos soluciones válidas, gana la más simple, aunque sea menos elegante.

## 4. Regla de oro: ante la duda, no avanzar

- Está prohibido suponer o dar por sentado algo.
- Ante cualquier duda, aunque sea mínima, **preguntar al usuario antes
  de hacer nada**. Esta regla tiene prioridad sobre terminar rápido.
- Si hay duda entre agregar o no un campo, una información o una función,
  **no agregarlo** hasta que el usuario lo confirme.
- No inventar nombres, tipos, valores por defecto, validaciones ni reglas
  de negocio si no están definidos.
- Si la duda no puede resolverse, detenerse, informarla y esperar respuesta.

## 5. Proyectos

### Core — API y lógica

- Es la API del sistema.
- Aquí corre **toda la lógica** de la aplicación.
- Accede a la base de datos mediante EF Core.
- Los controladores responden siempre en JSON.
- El documento OpenAPI se emite como 3.1 (configurado con
  `OpenApiVersion = OpenApiSpecVersion.OpenApi3_1`) porque
  ng-openapi-gen solo soporta OpenAPI 3.0/3.1; no convertir el JSON
  manualmente ni en pipeline para "bajar" la versión.

### Contracts — DTO

- Aquí se declaran los **objetos públicos (DTO)** que se comparten.
- Sin lógica de negocio ni acceso a datos.
- Los nombres de los DTO y sus propiedades van en español.

### Agent — Cliente instalable

- Es una **aplicación cliente**.
- Se instala en los equipos donde se despliegan las aplicaciones.

## 6. Base de datos SQLite: sincronización obligatoria

Cada vez que se agregue, quite o modifique algo en el modelo de datos
(una clase mapeada a tabla: campos, tipos, obligatoriedad, longitudes,
relaciones o tablas), **se debe sincronizar la base de datos antes de
dar la tarea por terminada**. No alcanza con cambiar la clase.

### Procedimiento obligatorio (comando completo)

Ejecutar desde la carpeta `backend/`:

1. Hacer el cambio en la clase correspondiente.
2. Generar la migración:

   ```powershell
   dotnet ef migrations add <Descripcion> --project Core --startup-project Core
   ```

   - `<Descripcion>` debe ser, en lo posible, **descriptiva**: en español,
     PascalCase, sin espacios, sin acentos ni `ñ`.
     Ejemplo: `AgregaCampoEstadoAdmUsuario`.
   - EF antepone automáticamente la fecha y hora con formato
     `yyyyMMddHHmmss_` al nombre de la migración (ejemplo:
     `20261215144929_Inicial`), para saber cuándo se hizo cada cambio.
   - No escribir la fecha manualmente: EF la agrega sola.
3. Revisar que la migración generada coincida con el cambio hecho en la clase.
4. Compilar para verificar que no haya errores:

   ```powershell
   dotnet build AutoUpdater.slnx
   ```

5. Aplicar la migración a la base de datos SQLite (registrar los cambios):

   ```powershell
   dotnet ef database update --project Core --startup-project Core
   ```

   Este paso es obligatorio: **no basta con generar la migración**, la
   tabla o el campo debe quedar registrado en la base.

### Reglas de la sincronización

- Nunca editar a mano los archivos de migraciones ni el snapshot:
  son generados automáticamente.
- Nunca terminar una tarea con el modelo cambiado sin haber ejecutado
  el procedimiento completo (migración generada **y** aplicada).
- No crear migraciones si no hubo cambios en el modelo.
- Los cambios en DTO de `Contracts` no disparan migración por sí solos:
  la migración corresponde solo a cambios en el modelo de datos.
- Esto aplica a cambios de **estructura** de la base de datos, no a los
  datos que se cargan en el uso normal de la aplicación.
- Si algún comando falla, detenerse y avisar: no inventar soluciones.

## 7. Idioma

- Todo identificador propio nuevo va en español: clases, propiedades,
  métodos, DTO, carpetas, mensajes y migraciones.
- Se exceptúan los nombres que impone el framework (.NET, EF Core,
  ASP.NET), que quedan en inglés.
