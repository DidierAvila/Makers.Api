# Makers.Backend

Backend en .NET para autenticacion, autorizacion, notificaciones y gestion de prestamos bancarios.

## Resumen

La solucion esta organizada en capas y separada por modulos de negocio:

- `Authentication`: login, usuarios, roles y permisos.
- `Loans`: solicitudes de prestamos, aprobacion/rechazo y consulta de estado.
- `Notification`: notificaciones in-app.
- `Common`: utilidades compartidas, middleware, JWT, permisos y base de controllers.
- `Domain`: entidades y contratos.
- `Infrastructure`: acceso a datos con EF Core y PostgreSQL.

## Stack

- `.NET 10`
- `ASP.NET Core`
- `Entity Framework Core`
- `PostgreSQL`
- `Npgsql`
- `JWT Bearer`
- `Scalar / OpenAPI`
- `xUnit`

## Estructura

```text
Makers.Backend/
|-- src/
|   |-- Makers.Api.Authentication/
|   |-- Makers.Api.Authentication.Application/
|   |-- Makers.Api.Common/
|   |-- Makers.Api.Domain/
|   |-- Makers.Api.Infrastructure/
|   |-- Makers.Api.Loans/
|   |-- Makers.Api.Loans.Application/
|   |-- Makers.Api.Notification/
|   `-- Makers.Api.Notification.Application/
|-- test/
|   `-- Makers.Api.Loans.Tests/
|-- database/
|   |-- migrations/
|   |-- seeds/
|   `-- README.md
`-- Makers.Api.slnx
```

## Proyectos

### APIs

- `src/Makers.Api.Authentication`
- `src/Makers.Api.Loans`
- `src/Makers.Api.Notification`

### Application

- `src/Makers.Api.Authentication.Application`
- `src/Makers.Api.Loans.Application`
- `src/Makers.Api.Notification.Application`

### Core Compartido

- `src/Makers.Api.Common`
- `src/Makers.Api.Domain`
- `src/Makers.Api.Infrastructure`

### Tests

- `test/Makers.Api.Loans.Tests`

## Requisitos

- SDK de `.NET 10`
- PostgreSQL accesible localmente
- Base de datos configurada segun `appsettings.json`

## Configuracion

Actualmente las APIs usan una cadena de conexion local similar a esta:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost; Port=5432; Database=restaurant_manager; Username=postgres; Password=admin"
}
```

Revisa y ajusta los archivos:

- `src/Makers.Api.Authentication/appsettings.json`
- `src/Makers.Api.Loans/appsettings.json`
- `src/Makers.Api.Notification/appsettings.json`

## Ejecutar las APIs

### Authentication

```bash
dotnet run --project .\src\Makers.Api.Authentication\Makers.Api.Authentication.csproj
```

- Swagger/Scalar dev: `https://localhost:7154/scalar/v1`
- Base path API: `https://localhost:7154/Api`

### Loans

```bash
dotnet run --project .\src\Makers.Api.Loans\Makers.Api.Loans.csproj
```

- Swagger/Scalar dev: `https://localhost:7141/scalar/v1`
- Base path API: `https://localhost:7141/Api`

### Notification

```bash
dotnet run --project .\src\Makers.Api.Notification\Makers.Api.Notification.csproj
```

- Swagger/Scalar dev: `https://localhost:7281/scalar/v1`
- Base path API: `https://localhost:7281/Api`

## Endpoints Relevantes

### Authentication

- `POST /Api/Auth/Login`
- `GET /Api/Account/me`
- `GET /Api/Users`
- `GET /Api/Roles`
- `GET /Api/Permissions`

### Loans

- `POST /Api/Loans`
- `GET /Api/Loans/me`
- `GET /Api/Loans/admin`
- `GET /Api/Loans/{id}`
- `PUT /Api/Loans/{id}/approve`
- `PUT /Api/Loans/{id}/reject`

### Notification

- `POST /Api/Notifications/in-app`
- `GET /Api/Notifications/users/{userId}`
- `GET /Api/Notifications/users/{userId}/unread-count`

## Base de Datos

Este repositorio no tiene historial previo de migraciones EF Core versionadas para toda la solucion.
Para el modulo `Loans` se estan usando scripts SQL idempotentes.

Orden recomendado:

1. Ejecutar `database/migrations/001_create_loan_schema.sql`
2. Ejecutar `database/seeds/001_seed_loans_initial_data.sql`

Documentacion adicional:

- `database/README.md`

## Permisos De Loans

El seed inicial deja configurados estos permisos:

- `loans.create`
- `loans.read`
- `loans.update`
- `loans.delete`
- `loans.review`

Asignaciones iniciales:

- `Administrador`: acceso completo a `Loans`
- `Usuario`: `loans.create` y `loans.read`

## Tests

Ejecutar todos los tests:

```bash
dotnet test .\Makers.Api.slnx
```

Ejecutar solo tests de Loans:

```bash
dotnet test .\test\Makers.Api.Loans.Tests\Makers.Api.Loans.Tests.csproj
```

## Notas

- Las fechas persistidas hacia PostgreSQL usan `timestamp without time zone`, por lo que en la capa de aplicacion se normalizan como `DateTimeKind.Unspecified`.
- El menu inicial de `Loans` se inserta con la ruta frontend `/loans`.
- La solucion usa `Makers.Api.slnx` como punto de entrada principal.
