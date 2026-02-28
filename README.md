# ACT06 - RESTful API + DB MultiTenancy (ASP.NET Core)

Este proyecto implementa:
- Autenticación JWT con claims personalizados (`tenantId`, `role`, `username`).
- Endpoints requeridos: `/Login`, `/CambioDeClave`, `/OlvideMiClave`.
- MultiTenancy con `TenantId` + filtro global en EF Core.
- Logging con Serilog.
- Soporte doble de base de datos:
  - **SQLite local** (ideal para Mac sin SQL Server local).
  - **SQL Server en Railway** por variables de entorno.

## Estructura

```text
/Solution
 ├── Api
 │    ├── Controllers
 │    ├── Models
 │    └── Startup.cs
 ├── Application
 │    ├── Interfaces
 │    ├── Services
 ├── Domain
 │    ├── Entities
 │    ├── ValueObjects
 ├── Infrastructure
 │    ├── Data
 │    ├── Repositories
 │    ├── Logging
 │    ├── Security
 └── Tests
```

## Requisitos

- .NET SDK 10 (o ajustar `TargetFramework` a tu versión).

## Ejecución local (SQLite)

1. Ir al proyecto:

```bash
cd /Users/moiszr/Desktop/ACT06/Solution
```

2. Compilar:

```bash
dotnet build ACT06.slnx
```

3. Ejecutar API:

```bash
dotnet run --project Api/Api.csproj --urls http://localhost:5098
```

La app aplica migraciones automáticamente y si la BD está vacía inserta datos seed.

## Usuarios seed

- `adminA` / `AdminA123!` (TenantId 1, Admin)
- `userA` / `UserA123!` (TenantId 1, User)
- `adminB` / `AdminB123!` (TenantId 2, Admin)

## Endpoints

- `POST /Login`
- `POST /CambioDeClave` (requiere JWT)
- `POST /OlvideMiClave`
- `GET /api/Sales` (requiere JWT, demuestra filtro multi-tenant)

## Variables de entorno para Railway (SQL Server)

Configura estas variables:

- `DB_PROVIDER=SqlServer`
- `ConnectionStrings_DefaultConnection=<connection-string-sqlserver>`
- `JWT_Key=<llave-larga-y-segura>`
- `JWT_Issuer=ACT06.Api`
- `JWT_Audience=ACT06.Client`
- `JWT_Minutes=120`
- `JWT_SaveToken=true`
- `JWT_TimeExpiration=true`
- `ENABLE_SWAGGER=true` (opcional para demo)
- `USE_HTTPS_REDIRECTION=false` (recomendado detrás del proxy de Railway)

Notas:
- En local puedes seguir con SQLite usando `DatabaseProvider=Sqlite` en `Api/appsettings.json`.
- Para Railway, cambia a SQL Server por variable de entorno sin tocar código.

## Deploy en Railway (Producción)

1. Sube este proyecto a GitHub.
2. En Railway, crea proyecto nuevo y selecciona `Deploy from GitHub repo`.
3. Railway detectará `Dockerfile` y construirá la API.
4. En Railway agrega un servicio SQL Server (plugin o servicio externo) y copia la cadena de conexión.
5. En Variables del servicio API, define:

```text
DB_PROVIDER=SqlServer
ConnectionStrings_DefaultConnection=<connection-string-sqlserver>
JWT_Key=<llave-larga-segura>
JWT_Issuer=ACT06.Api
JWT_Audience=ACT06.Client
JWT_Minutes=120
JWT_SaveToken=true
JWT_TimeExpiration=true
ENABLE_SWAGGER=true
USE_HTTPS_REDIRECTION=false
```

6. Redeploy del servicio.
7. Abre la URL pública de Railway y prueba:
   - `POST /Login`
   - `POST /OlvideMiClave`
   - `GET /api/Sales` con token JWT

## Pruebas

```bash
cd /Users/moiszr/Desktop/ACT06/Solution
dotnet test ACT06.slnx
```
