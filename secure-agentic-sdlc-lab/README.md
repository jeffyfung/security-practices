# secure-agentic-sdlc-lab

A hands-on lab for learning **secure agentic software development** — how to build, attack, fix, and harden the security boundaries around AI coding agents across the SDLC. This is a learning project, not a production system.

See [`../docs/roadmap.md`](../docs/roadmap.md) for the full learning plan and [`../docs/progress.md`](../docs/progress.md) for tracking.

## What's here (Phase 0)

A deliberately simple but realistic baseline app with authentication and authorization, so later security exercises have real targets to attack.

| Component | Stack | Purpose |
|---|---|---|
| `secure-api/` | ASP.NET Core 8 (minimal API), JWT bearer auth | The backend. Users / Projects / Tasks / Comments with role- and ownership-based authorization. |
| `SecureApi.Tests/` | xUnit + `WebApplicationFactory` | Integration tests proving the auth/authz boundaries hold. |
| `web/` | React 18 + TypeScript + Vite | Minimal SPA: login → list projects. |
| `docker-compose.yml` | Docker | Runs API + web together (nginx proxies `/api` to the API). |
| `.github/workflows/ci.yml` | GitHub Actions | Build + test API, build web, build images. |

### Demo users

| Username | Password | Role |
|---|---|---|
| `alice` | `password123` | `user` |
| `bob` | `password123` | `user` |
| `admin` | `admin123` | `admin` |

> These are demo-only credentials in an in-memory store — there is no real data and no real secret in this repo. The JWT signing key is a clearly-labelled development placeholder, overridable via the `Jwt__Key` env var.

## Run locally

**API** (http://localhost:5000):

```bash
cd secure-api
dotnet run
```

**Web** (http://localhost:5173, proxies `/api` to the API):

```bash
cd web
npm install
npm run dev
```

**Everything with Docker** (web at http://localhost:3000):

```bash
docker compose up --build
```

## Test

```bash
cd secure-api
dotnet test ../SecureApi.Tests/SecureApi.Tests.csproj
```

## API surface

| Method | Path | Authz |
|---|---|---|
| `POST` | `/api/auth/login` | public — issues a JWT |
| `GET` | `/api/health` | public |
| `GET` | `/api/users` | `admin` only |
| `GET` | `/api/users/{id}` | self or `admin` |
| `GET` / `POST` | `/api/projects` | authenticated |
| `GET` | `/api/projects/{id}/tasks` | authenticated |
| `POST` | `/api/projects/{id}/tasks` | project owner or `admin` |
| `GET` / `POST` | `/api/tasks/{id}/comments` | authenticated |

## Deliberately absent (arriving in later phases)

- A real database (Phase 1 — SQL injection needs one)
- Vulnerable endpoints (Phase 1)
- Coding/security agents, MCP server, sandbox (Phases 2–7)
- SBOM / attestation / supply-chain controls (Phase 8)
