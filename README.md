# TenantHub2

Multi-tenant workspace built with .NET 11, ASP.NET Core, Blazor, API controllers, and SQLite.

Tenant data shares one database and one schema. Every business row carries a tenant id. Entity Framework applies a global query filter, and save changes stamps that id from the signed-in tenant. Callers cannot pick another tenant.

## Roles

- **Platform admin** creates tenants, assigns the first tenant admin, and can suspend a tenant. A platform admin does not belong to a tenant and cannot read tenant notes.
- **Tenant admin** manages people inside one tenant and can edit any note in that tenant.
- **Member** works with notes in their own tenant. A member cannot manage people or see another tenant.

Emails are unique across the whole product. A person belongs to one tenant.

## Projects

- `src/TenantHub.Api` — controllers, Identity, JWT bearer auth, EF Core, SQLite
- `src/TenantHub.Web` — Blazor web app. The browser signs in with a cookie. The server calls the API with a bearer token.
- `src/TenantHub.Contracts` — roles and request/response records
- `tests/TenantHub.Api.Tests` — tenant isolation tests

## Run

Start the API, then the web app. In Visual Studio, set both as startup projects.

```bash
dotnet run --project src/TenantHub.Api --launch-profile https
dotnet run --project src/TenantHub.Web --launch-profile https
```

- API: `https://localhost:7080`
- Web: `https://localhost:7081`
- OpenAPI document (Development): `https://localhost:7080/openapi/v1.json`

Trust the local HTTPS certificate once if sign-in says the API is not running:

```bash
dotnet dev-certs https --trust
```

The SQLite file is `src/TenantHub.Api/tenanthub.db`. The API applies EF Core migrations on startup.

## Development accounts

These accounts are seeded only when `Seed:Enabled` is true. That is the Development default. Password: `ChangeMe!2026`.

| Role | Email |
| --- | --- |
| Platform admin | `admin@tenanthub.local` |
| Acme tenant admin | `ada@acme.local` |
| Acme member | `mia@acme.local` |
| Northwind tenant admin | `noah@northwind.local` |

Acme and Northwind each have a note. Sign in as each tenant and confirm the other note is absent.

## Before a shared deployment

Set `Jwt:Key` to a private value of at least 32 bytes. Keep `Seed:Enabled` false. The Development signing key in `appsettings.Development.json` is for local use.
