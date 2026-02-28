# ACT06 - RESTful API + DB MultiTenancy (ASP.NET Core)

Este proyecto implementa:
- Autenticación JWT con claims personalizados (`tenantId`, `role`, `username`).
- Endpoints requeridos: `/Login`, `/CambioDeClave`, `/OlvideMiClave`.
- MultiTenancy con `TenantId` + filtro global en EF Core.
- Logging con Serilog.
- Soporte doble de base de datos:
  - **SQLite local** (ideal para Mac sin SQL Server local).
  - **PostgreSQL en Railway** (nativo en Railway).
  - **SQL Server** (si te lo exigen, usando proveedor externo y cadena de conexión).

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

## Variables de entorno para Railway (PostgreSQL recomendado)

Configura estas variables:

- `DB_PROVIDER=Postgres`
- `DATABASE_URL=<lo genera Railway al agregar PostgreSQL>`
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
- Para Railway, usa PostgreSQL sin tocar código adicional.
- Si tu docente exige SQL Server estrictamente, usa `DB_PROVIDER=SqlServer` con una cadena externa en `ConnectionStrings_DefaultConnection`.

## Deploy en Railway (Producción)

1. Sube este proyecto a GitHub.
2. En Railway, crea proyecto nuevo y selecciona `Deploy from GitHub repo`.
3. Railway detectará `Dockerfile` y construirá la API.
4. En Railway agrega un servicio **PostgreSQL** y copia/conecta `DATABASE_URL` al servicio API.
5. En Variables del servicio API, define:

```text
DB_PROVIDER=Postgres
DATABASE_URL={{Postgres.DATABASE_URL}}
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

### Nota técnica para PostgreSQL en Railway

- El contenedor instala `libgssapi-krb5-2` para evitar errores de carga de librería en Npgsql.
- Con `DB_PROVIDER=Postgres`, la app usa `EnsureCreated()` al inicio para evitar conflicto entre migraciones generadas para SQLite y el runtime PostgreSQL.

## Pruebas

```bash
cd /Users/moiszr/Desktop/ACT06/Solution
dotnet test ACT06.slnx
```
