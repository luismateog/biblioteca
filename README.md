# Sistema de gestión de biblioteca

## Sobre el proyecto

Esta aplicación de consola en C# permite gestionar libros, usuarios y préstamos. Los registros se almacenan en SQLite y se conservan entre ejecuciones. El menú incluye búsquedas, reportes y estadísticas.

El acceso a datos se implementa con `Microsoft.Data.Sqlite` y el patrón repositorio. Los servicios aplican validaciones y consultas de negocio sobre los datos persistidos.

## Funcionalidades

- Menú principal con acceso a todos los módulos.
- Operaciones CRUD para libros, usuarios y préstamos, con validaciones de disponibilidad y relaciones.
- Persistencia SQLite con claves foráneas y transacciones al crear préstamos y registrar devoluciones.
- Búsquedas, reportes y estadísticas sobre los registros almacenados.
- Opciones para volver al menú anterior.
- Validación de opciones numéricas y respuestas S/N.
- Confirmación antes de salir; los cambios se guardan automáticamente en la base de datos.

## Requisitos

- .NET SDK 10 o compatible con el proyecto.
- Terminal y editor de C#.

## Cómo ejecutar

Desde la carpeta del proyecto:

```bash
dotnet run --project Biblioteca/Biblioteca.csproj
```

También se puede entrar a `Biblioteca` y ejecutar `dotnet run`.

## Estructura

- `Biblioteca/Program.cs`: menú, navegación y operaciones de consola.
- `Biblioteca/Data/Database.cs`: conexión e inicialización del esquema SQLite.
- `Biblioteca/Models/`: entidades y estado de los préstamos.
- `Biblioteca/Repositories/`: interfaces y persistencia SQLite.
- `Biblioteca/Services/`: reglas de negocio, búsquedas, ordenaciones y KPIs.
- `Biblioteca/Biblioteca.csproj`: configuración de la aplicación y dependencia SQLite.

## Git Flow

El flujo propuesto para la actividad parte de `main`, crea `develop` y trabaja cada módulo en una rama `feature/` que luego se integra en `develop`. Al completar el incremento, se integra `develop` en `main`.

Ramas de módulo solicitadas:

- `feature/main-menu-navigation`
- `feature/books-menu`
- `feature/users-menu`
- `feature/loans-menu`
- `feature/search-reports-menu`
- `feature/persistence-menu`
- `feature/exit-flow`

`feature/project-bootstrap` se omite en esta entrega. La estructura inicial ya estaba incluida en `main` antes de iniciar el flujo Git Flow.

Los submenús de libros incluyen registrar, listar por estado, consultar detalle, actualizar por campo y eliminar con su regla sugerida.

El módulo de usuarios incluye registro, listado, consulta, edición de datos y estado, y eliminación con validación sugerida de préstamos activos.

El módulo de préstamos incluye creación con validaciones descriptivas, listados por estado, consulta de detalle, devolución y reglas sugeridas para eliminación.

El módulo de búsquedas y reportes consulta libros y usuarios, y muestra préstamos por usuario o libro, vencidos y el resumen general.

Los cambios se escriben directamente en `biblioteca.db`; la opción de guardar informa que el guardado es automático y la de cargar muestra el total de registros persistidos. El reinicio de datos no está implementado; para vaciar la base se deben eliminar primero los préstamos y luego los libros y usuarios que ya no tengan referencias.

El flujo de salida pregunta si se desea guardar y solicita confirmación antes de cerrar la aplicación.

Para crear e integrar una rama durante el trabajo:

```bash
git switch develop
git switch -c feature/nombre-del-modulo
git add .
git commit -m "feat: describe el módulo"
git switch develop
git merge --no-ff feature/nombre-del-modulo
```

Al terminar, se puede cerrar el incremento con `git switch main` y `git merge --no-ff develop`. Para compartir la evidencia en GitHub, GitLab o Bitbucket, configura el remoto y publica `main`, `develop` y las ramas `feature/*`.

## Alcance académico

Este ejercicio practica la arquitectura por capas, el patrón repositorio, ADO.NET con SQLite, consultas parametrizadas y transacciones, además de lectura de entradas y navegación por menús.

## Modelos de dominio (EV07)

La carpeta `Biblioteca/Models/` contiene `Libro`, `Usuario`, `Prestamo` y `EstadoPrestamo`. Desde la opción **7. Demostración de modelos** del menú principal se crean dos libros, dos usuarios y un préstamo, y se muestran sus resúmenes, detalles y validaciones.

Ramas feature de la actividad:

- `feature/models-libro`
- `feature/models-usuario`
- `feature/models-prestamo`
- `feature/models-enum-estado-prestamo`
- `feature/models-testing-objetos`
