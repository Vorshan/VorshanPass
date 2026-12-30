# Environment Setup

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 20+](https://nodejs.org/)
- [PostgreSQL 15+](https://www.postgresql.org/) (production database)
- [Docker](https://www.docker.com/) (optional but recommended)
- [VS Code](https://code.visualstudio.com/) or Visual Studio 2022
- [Git](https://git-scm.com/)

## Clone the Project

```bash
git clone https://github.com/Merctxt/VorshanPass.git
cd VorshanPass
```

## Environment Configuration

### 1. .env File

In the project root, copy the template:

```bash
cp .env.example .env
```

Edit `.env` with your credentials, setting values for:

- **PostgreSQL:** `DATABASE_CONNECTION` with the full connection string
- **JWT:** `JWT_SECRET_KEY` (a secure random secret), `JWT_ISSUER`, `JWT_AUDIENCE`
- **Registration:** `REGISTRATION_ENABLED` (true/false)
- **Email (SMTP):** `Email__Host`, `Email__Port`, `Email__Secure`, `Email__Username`, `Email__Password`, `Email__From`
- **OpenTelemetry:** `OTEL_EXPORTER_OTLP_ENDPOINT` and `OTEL_EXPORTER_OTLP_HEADERS` for trace/metric export
- **Frontend URLs:** `VITE_API_URL`, `VITE_SOURCE_URL`
- **Auto-migration:** `DATABASE__AUTOMIGRATE` (true/false — runs pending EF Core migrations on API startup; off by default)

### 2. Backend Configuration

The backend reads configuration with this priority:

1. **Environment variables** (highest) — from `.env` when running `dotnet run` locally, or from the process environment in Docker/CI
2. `appsettings.Development.json` — **not tracked by git** (gitignored): create it locally if you want real credentials without env vars
3. `appsettings.json` (base) — **versioned template with placeholder values only**; never commit real secrets here

The keys live in `appsettings.json` under structured sections:

```text
ConnectionStrings:DefaultConnection   # or DATABASE_CONNECTION / database_connection (env var)
Jwt:SecretKey / Jwt:Issuer / Jwt:Audience
FrontendUrl
RegistrationEnabled
Email:Host / Email:Port / Email:Secure / Email:Username / Email:Password / Email:From
ReportSettings:IntervalMinutes / ReportSettings:ExpiryWarningDays / ReportSettings:Enabled
Database:AutoMigrate                  # see below
```

> **`Database:AutoMigrate`** — when `true`, the API runs pending EF Core migrations on startup (`dotnet ef database update` equivalent). Safe for single-instance deployments with in-sync migrations; if you scale out to multiple instances, enable a distributed migration lock (EF supports it via `IMigrationsLock`).

### 3. Frontend Configuration

In `Frontend/.env.development`, set:

```text
VITE_API_URL=http://localhost:5000
VITE_SOURCE_URL=https://github.com/Vorshan/VorshanPass
VITE_REGISTRATION_ENABLED=true
```

## Database Setup

### Option A: Local PostgreSQL

Install PostgreSQL 15 or later using your platform's package manager (`apt install postgresql-15` on Ubuntu, `brew install postgresql` on macOS, or `choco install postgresql` on Windows). Then create the database using the `psql` command-line tool.

### Option B: PostgreSQL via Docker

Run PostgreSQL in a Docker container using `docker compose up` from the project root, which starts a PostgreSQL 15 instance on port 5432 with the configured password.

### Option C: Managed PostgreSQL (Production)

Use a cloud provider such as Azure Database for PostgreSQL, AWS RDS PostgreSQL, DigitalOcean Managed PostgreSQL, or Heroku Postgres.

### Test Database (SQLite)

Tests use SQLite file-based databases created automatically per test run. No setup required — each test creates its own `test_{guid}.db` file in the test output directory, which is cleaned up when the test suite finishes.


## Environment Variables in Docker

The `.env` file in the root is read by `docker-compose.yml` and exposes variables to the container including `ASPNETCORE_ENVIRONMENT`, `DATABASE_CONNECTION`, `JWT_SECRET_KEY`, `JWT_ISSUER`, `JWT_AUDIENCE`, `REGISTRATION_ENABLED`, all the `Email__*` settings, `Database__AutoMigrate`, `FRONTEND_PORT`, `API_PORT`, the `VITE_*` frontend variables, and the `OTEL_EXPORTER_*` OpenTelemetry settings.
