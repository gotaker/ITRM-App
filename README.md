# IT Risk Assessment — MVP (Next.js + .NET + Postgres + Keycloak)

This repo is an MVP rewrite of an Excel-based IT project/enterprise risk assessment workbook into a modern web app.

## Stack (open source)

- **Web:** Next.js (App Router) + TypeScript + Tailwind
- **Auth:** Keycloak (OIDC) + NextAuth
- **API:** ASP.NET Core 8 Web API + EF Core
- **DB:** PostgreSQL
- **Local:** Docker Compose
- **CI:** GitHub Actions (web + api lint/test/build)

## What’s implemented (MVP)

- ✅ End-to-end login (NextAuth ↔ Keycloak)
- ✅ Assessments: create + list
- ✅ Risk register UI (editable Impact/Probability + mitigation fields)
- ✅ Server-side scoring using the Excel 4x4 matrix
- ✅ EF Core schema auto-create (EnsureCreated) + seed data (matrix + minimal risk library)
- ✅ Docker Compose: `db`, `keycloak`, `api`, `web`
- ✅ CI pipeline

---

## Quick start (Docker)

```bash
docker compose up --build
```

### URLs

- Web: <http://localhost:3000>
- API (Swagger): <http://localhost:8080/swagger>
- Keycloak: <http://localhost:8090>

### Keycloak local creds

- Admin console: <http://localhost:8090>
  - user: `admin`
  - pass: `admin`
- App user:
  - user: `risk.user`
  - pass: `risk.user`

---

## Local dev (without Docker)

Optional, if you prefer running services separately.

### API

```bash
cd apps/api
dotnet restore
dotnet ef database update
dotnet run
```

### Web

```bash
cd apps/web
npm install --no-audit --no-fund
npm run dev
```

---

## Environment variables

### Web (`apps/web/.env.local`)

```env
NEXT_PUBLIC_API_BASE_URL=http://localhost:8080
NEXTAUTH_URL=http://localhost:3000
NEXTAUTH_SECRET=dev-secret-change-me

KEYCLOAK_ISSUER=http://localhost:8090/realms/itrm
KEYCLOAK_CLIENT_ID=itrm-web
KEYCLOAK_CLIENT_SECRET=itrm-web-secret
```

### API (`apps/api/appsettings.Development.json`)

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=itrm;Username=itrm;Password=itrm"
  },
  "Auth": {
    "Authority": "http://localhost:8090/realms/itrm"
  }
}
```

> In Docker Compose the API uses internal hostnames (db/keycloak) automatically.

---

## Tests

### API

```bash
cd apps/api
dotnet test
```

### Web

```bash
cd apps/web
npm install --no-audit --no-fund
npm run lint
npm run test
npm run build
```

---

## CI (GitHub Actions)

- `.github/workflows/ci.yml` runs API + Web checks on PRs and main.
- Add a publish workflow later if you want GHCR images (easy next step).

---

## MVP flows

1. Open http://localhost:3000
2. Click **Sign in**
3. Create an assessment
4. Open the assessment → **Risk Register**
5. Edit impact/probability (inherent + residual). Scores update (server-side).

---

## Notes

- API validates Keycloak tokens (issuer/signature). For MVP we **do not require audience** validation to keep Keycloak config simple.
- Seed data is minimal; extend `SeedData.cs` to load full risk library from the Excel export later.

## Dev note

If you add new migrations locally, regenerate EF Core snapshots with `dotnet ef migrations add ...`.


## MVP MODE 1 (error-proof)

This repo intentionally does **not** commit EF Core migrations. The API uses `EnsureCreated()` on startup to create the schema in Postgres, then seeds reference data.
When the model stabilizes, switch to migrations.


## .NET Version

This project targets **.NET 10**.

Required locally:
- .NET SDK 10 (or rely on Docker build)

Docker images:
- mcr.microsoft.com/dotnet/sdk:10.0
- mcr.microsoft.com/dotnet/aspnet:10.0

⚠️ For production, pin to a specific preview tag or downgrade to .NET 9 LTS.
