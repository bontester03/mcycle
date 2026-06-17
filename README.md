# 🌸 CycleCare

A private, mobile-first **menstrual cycle tracking** web app.

- **`api/`** — ASP.NET Core 8 Web API (Clean Architecture, EF Core, PostgreSQL, JWT auth)
- **`web/`** — Angular 19 standalone app with a Bootstrap 5, mobile-first UI
- **Docker** — one `docker compose up` brings up Postgres + API + web end-to-end

> ⚠️ **Disclaimer:** CycleCare predictions are **estimates** based on your logged
> history and are **not medical advice**. Cycles vary naturally — do not rely on
> this app for contraception or diagnosis.

---

## Features

- Email/password auth with **JWT access + refresh tokens** (refresh rotation, hashed at rest)
- Log periods (cycles) and rich **daily entries** (flow, mood, symptom flags, notes)
- **Dashboard** — current cycle day ring, next-period countdown, fertile window, ovulation estimate
- **Calendar** — month view marking period, fertile and predicted days
- **History** — past cycles, per-cycle flow timeline, rolling-average stats
- **Predictions** — next period, cycle day, fertile window & days-until, from a rolling average of logged cycles
- **UK GDPR**: passwords hashed with BCrypt, secrets via env vars, and a **delete-my-account-and-all-data** endpoint (right to erasure)
- Serilog structured logging, Swagger UI with bearer auth, global ProblemDetails error handling, CORS, seed data

---

## Prediction methodology

Predictions (`GET /api/predictions`,
[`PredictionService`](api/src/CycleCare.Application/Services/PredictionService.cs))
are calendar-based estimates grounded in published research rather than the
textbook "fixed day-14" rule:

1. **Cycle length** — rolling mean of the gaps between your last 6 period start
   dates (falls back to your registration average until ≥ 2 cycles are logged).
2. **Next-period range** — the predicted date ± 1 standard deviation of *your own*
   logged cycle lengths, so a variable cycle gives a wider window instead of false
   precision.
3. **Ovulation** — estimated as `next period − luteal phase`, where the luteal
   phase is **cycle-length-adjusted around ≈ 12.4 days** (not 14). This follows
   **Bull et al. (2019)**, who analysed 612,613 ovulatory cycles and found the
   luteal phase averages ~12.4 days, is the *stable* part of the cycle, and is
   slightly longer for longer cycles.
4. **Fertile window** — the **6 days ending on ovulation day** (5 pre-ovulation
   days + ovulation day), per **Wilcox, Weinberg & Baird (1995)** and
   **Wilcox et al. (2000)**, who showed conception only occurs in this interval,
   with peak probability (~0.33) on ovulation day itself.

> These remain **estimates** — they assume reasonably regular cycles and do not use
> basal body temperature, LH tests, or cervical-mucus signs. Not contraception or
> medical advice.

**References**
- Wilcox AJ, Weinberg CR, Baird DD. *Timing of sexual intercourse in relation to ovulation.* N Engl J Med. 1995;333(23):1517-21.
- Wilcox AJ, Dunson D, Baird DD. *The timing of the "fertile window" in the menstrual cycle.* BMJ. 2000;321:1259.
- Bull JR, et al. *Real-world menstrual cycle characteristics of more than 600,000 menstrual cycles.* npj Digit Med. 2019;2:83.

## Architecture

```
api/
  src/
    CycleCare.Domain          # Entities (User, Cycle, DailyLog), enums — no dependencies
    CycleCare.Application      # DTOs, interfaces, services, FluentValidation, prediction logic
    CycleCare.Infrastructure   # EF Core DbContext, repositories, migrations, JWT, BCrypt, seed
    CycleCare.Api             # Controllers, middleware, DI, Serilog, Swagger
  tests/
    CycleCare.Tests           # xUnit unit tests (prediction engine)
web/
  src/app/
    core                      # auth/token services, JWT interceptor, guards, API services, models
    shared                    # reusable components & pipes
    features                  # auth, dashboard, calendar, logging, history, settings
    layout                    # app shell + mobile bottom nav
```

Dependencies point inward only: `Api → Infrastructure → Application → Domain`.

---

## Prerequisites

| Tool | Version | Needed for |
|------|---------|-----------|
| Docker + Docker Compose | latest | Running everything in containers (recommended) |
| .NET SDK | 8.0 | Running/building the API locally |
| Node.js | 20+ | Running/building the Angular app locally |
| PostgreSQL | 16 | Local DB if **not** using Docker |
| `dotnet-ef` | 8.x | Creating/applying migrations locally (`dotnet tool install --global dotnet-ef`) |

---

## Quick start with Docker (recommended)

```bash
cp .env.example .env          # then edit secrets (JWT_SECRET, POSTGRES_PASSWORD)
docker compose up --build
```

Then open:

| Service | URL |
|---------|-----|
| Web app | http://localhost:8081 |
| API (Swagger) | http://localhost:5080/swagger |
| API health | http://localhost:5080/health |

With `ASPNETCORE_ENVIRONMENT=Development` (the default in `.env.example`) the API
**auto-applies EF migrations** and **seeds a demo account** on startup:

> **Demo login:** `demo@cyclecare.app` / `Demo1234!` (several months of sample cycles)

Stop and wipe the database volume:

```bash
docker compose down -v
```

---

## Local development without Docker

### 1. Database

Start a PostgreSQL 16 instance and create the database/user (or just run the
`postgres` compose service: `docker compose up postgres`). Defaults expected by
`api/src/CycleCare.Api/appsettings.json`:

```
Host=localhost; Port=5432; Database=cyclecare; Username=cyclecare; Password=cyclecare
```

### 2. API

```bash
cd api
# Dev secret + seed are preconfigured in appsettings.Development.json.
dotnet run --project src/CycleCare.Api
# → http://localhost:5080  (Swagger at /swagger)
```

In `Development`, the API applies migrations and seeds demo data automatically.

### 3. Web

```bash
cd web
npm install
npm start
# → http://localhost:4200  (proxies /api to http://localhost:5080 via proxy.conf.json)
```

---

## Migrations

A baseline `InitialCreate` migration ships in
`api/src/CycleCare.Infrastructure/Persistence/Migrations`.

```bash
cd api

# Add a migration (uses the design-time factory, no running DB needed)
dotnet ef migrations add <Name> \
  --project src/CycleCare.Infrastructure \
  --startup-project src/CycleCare.Infrastructure \
  --output-dir Persistence/Migrations

# Apply migrations to a database
ConnectionStrings__Default="Host=localhost;Port=5432;Database=cyclecare;Username=cyclecare;Password=cyclecare" \
dotnet ef database update \
  --project src/CycleCare.Infrastructure \
  --startup-project src/CycleCare.Infrastructure
```

On startup the API applies migrations when present and otherwise falls back to
`EnsureCreated()` so a fresh checkout always runs.

---

## Seeding

Seeding is controlled by `Database:Seed` (env var `Database__Seed`) and is on by
default in `Development`. It creates `demo@cyclecare.app` / `Demo1234!` with ~6
months of realistic cycles and daily logs. It is idempotent — it no-ops if the
demo user already exists.

---

## Running tests

```bash
cd api
dotnet test
```

Covers the prediction engine: rolling-average cycle length, fertile window,
current cycle day, and roll-forward of past predictions.

---

## Environment variables

| Variable | Description | Default |
|----------|-------------|---------|
| `POSTGRES_DB` | Database name | `cyclecare` |
| `POSTGRES_USER` | Database user | `cyclecare` |
| `POSTGRES_PASSWORD` | Database password | _change me_ |
| `ASPNETCORE_ENVIRONMENT` | `Development` enables migrations + seed + Swagger | `Development` |
| `API_PORT` | Host port mapped to the API | `5080` |
| `ConnectionStrings__Default` | EF Core connection string | built from Postgres vars |
| `JWT_SECRET` / `Jwt__Secret` | Signing key — **must be ≥ 32 chars** | _change me_ |
| `JWT_ISSUER` / `Jwt__Issuer` | Token issuer | `CycleCare` |
| `JWT_AUDIENCE` / `Jwt__Audience` | Token audience | `CycleCareClient` |
| `JWT_ACCESS_MINUTES` | Access token lifetime (minutes) | `15` |
| `JWT_REFRESH_DAYS` | Refresh token lifetime (days) | `7` |
| `DATABASE_SEED` / `Database__Seed` | Seed demo data | `true` |
| `WEB_PORT` | Host port mapped to the web app | `8081` |
| `WEB_ORIGIN` / `Cors__AllowedOrigins__0` | Allowed CORS origin for the API | `http://localhost:8081` |

Secrets (JWT key, DB password, connection string) are **never hardcoded** — provide
them via environment variables, `.env`, or .NET user-secrets.

---

## API reference

All cycle/log/prediction endpoints require `Authorization: Bearer <accessToken>`
and are **scoped to the authenticated user** (the user id is read from JWT claims,
never from request input).

| Method | Route | Description |
|--------|-------|-------------|
| `POST` | `/api/auth/register` | Register (optional cycle/period averages) |
| `POST` | `/api/auth/login` | Login → access + refresh tokens |
| `POST` | `/api/auth/refresh` | Exchange a refresh token for new tokens |
| `GET` | `/api/cycles` | List the current user's cycles |
| `POST` | `/api/cycles` | Start/log a new cycle |
| `GET` | `/api/cycles/{id}` | Get a cycle with its logs |
| `PUT` | `/api/cycles/{id}` | Update a cycle (e.g. set end date) |
| `DELETE` | `/api/cycles/{id}` | Delete a cycle |
| `POST` | `/api/cycles/{id}/logs` | Add a daily log |
| `PUT` | `/api/logs/{id}` | Update a daily log |
| `DELETE` | `/api/logs/{id}` | Delete a daily log |
| `GET` | `/api/predictions` | Next period, cycle day, fertile window, days-until |
| `DELETE` | `/api/account` | **Right to erasure** — delete account and all data |
| `GET` | `/health` | Liveness check |

---

## Security & compliance notes

This app stores **special-category health data** under UK GDPR. The starter includes:

- BCrypt password hashing (work factor 12)
- JWT secret, DB connection string and token lifetimes sourced from configuration/env
- Per-user data scoping enforced server-side from JWT claims
- Right-to-erasure endpoint with cascading delete
- In-app and README disclaimers that predictions are not medical advice

Before going to production you should also add: HTTPS/TLS everywhere, rate limiting,
audit logging, encrypted backups, a data-retention policy and a privacy notice.

---

## License

Provided as a starter template — adapt freely for your own project.
