# CRM API

API del CRM construida con .NET 10, [FastEndpoints](https://fast-endpoints.com/), Entity Framework Core y PostgreSQL.

## Estructura

```
src/CRM.Api/
├── Endpoints/       # Un endpoint FastEndpoints por acción (Create, Update, Delete, GetById, List)
├── Requests/        # DTOs de entrada + validadores (FluentValidation), por entidad
├── Responses/        # DTOs de salida + mapping desde las entidades, por entidad
├── Services/          # Lógica de negocio, por entidad
├── Repositories/     # Acceso a datos (interfaces + implementación EF Core), por entidad
├── Entities/         # Entidades de dominio + enums
├── Database/          # AppDbContext, configuraciones EF Core y migraciones
├── Common/            # PagedRequest/Response, JwtOptions
└── Program.cs
```

## Requisitos

- .NET 10 SDK
- Docker (para PostgreSQL, o para correr todo el stack)

## Correr en local (API en el host, Postgres en Docker)

```bash
docker compose up -d db
dotnet ef database update --project src/CRM.Api
dotnet run --project src/CRM.Api
```

La API queda en `http://localhost:5154` (ver `src/CRM.Api/Properties/launchSettings.json`) con Swagger en `/swagger`.

## Correr todo con Docker Compose

```bash
docker compose up --build
```

La API queda expuesta en `http://localhost:8080`. Las migraciones se aplican automáticamente al iniciar en modo Development.

## Flujo de autenticación

1. `POST /auth/register` — crea un usuario y devuelve un JWT
2. `POST /auth/login` — autentica y devuelve un JWT
3. Usa el JWT como `Authorization: Bearer <token>` en el resto de endpoints

## Endpoints

- **Auth**: `POST /auth/register`, `POST /auth/login`
- **Users** (gestión admin): `GET /users`, `GET /users/{id}`, `PUT /users/{id}/role`, `DELETE /users/{id}`
- **Customers**: `GET /customers`, `GET /customers/{id}`, `POST /customers`, `PUT /customers/{id}`, `DELETE /customers/{id}`
- **Contacts**: `GET /contacts`, `GET /contacts/{id}`, `POST /contacts`, `PUT /contacts/{id}`, `DELETE /contacts/{id}`
- **Leads**: `GET /leads`, `GET /leads/{id}`, `POST /leads`, `PUT /leads/{id}`, `DELETE /leads/{id}`
- **Deals**: `GET /deals`, `GET /deals/{id}`, `POST /deals`, `PUT /deals/{id}`, `DELETE /deals/{id}`
- **Activities** (llamadas, reuniones, tareas — vinculadas a customer/lead/deal): `GET /activities`, `GET /activities/{id}`, `POST /activities`, `PUT /activities/{id}`, `DELETE /activities/{id}`
- **Notes** (notas libres vinculadas a customer/lead/deal): `GET /notes`, `POST /notes`, `DELETE /notes/{id}`
- **Tags**: `GET /tags`, `POST /tags`, `DELETE /tags/{id}`, `GET /customers/{customerId}/tags`, `POST /customers/{customerId}/tags/{tagId}`, `DELETE /customers/{customerId}/tags/{tagId}`
- **Dashboard**: `GET /dashboard/summary` — totales de customers/contacts/leads/deals, leads por status, deals por stage, valor abierto/ganado, actividades pendientes/vencidas

## Variables de configuración clave (`appsettings.json`)

- `ConnectionStrings:Default` — cadena de conexión a PostgreSQL
- `Jwt:Secret` / `Jwt:Issuer` / `Jwt:Audience` / `Jwt:ExpireMinutes` — configuración del JWT (cambiar `Secret` en producción)
- `Cors:AllowedOrigins` — orígenes permitidos para el frontend (React)

## Migraciones EF Core

```bash
dotnet ef migrations add <Nombre> --project src/CRM.Api -o Database/Migrations
dotnet ef database update --project src/CRM.Api
```
