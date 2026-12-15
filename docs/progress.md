# Progress — Secure Agentic SDLC

Tracks progress against [`roadmap.md`](./roadmap.md). Update at the end of each exercise.

## Checklist

```text
[x] Phase 0 — Foundation
[ ] Phase 1 — Secure software
[ ] Phase 2 — Prompt injection
[ ] Phase 3 — MCP/tool security
[ ] Phase 4 — Sandboxing
[ ] Phase 5 — Identity/IAM
[ ] Phase 6 — Secure CI/CD
[ ] Phase 7 — Security agent
[ ] Phase 8 — Supply chain
[ ] Phase 9 — Red team
[ ] Final assessment
```

## Current state

- **Date:** 2026-09-23
- **Status:** Phase 0 scaffolding complete and locally verified (API + web build, 6/6 tests pass, live HTTP smoke test). Three items need the real environment: `docker compose build` (daemon was down), CI run (requires push), GitHub secret scanning (repo setting).

## Per-phase log

For each completed phase, fill in:

```markdown
### Phase N — <Name>

- **What I learned:**
- **What I implemented:**
- **What I attacked:**
- **What failed / didn't hold:**
- **What I fixed:**
- **What remains unclear:**
- **Security boundaries established:**
```

---

### Phase 0 — Foundation

- **What I implemented:** ASP.NET Core 8 minimal API (JWT auth, `Admin` role policy + ownership checks, in-memory store for Users/Projects/Tasks/Comments), React 18 + TypeScript + Vite SPA, Dockerfiles + `docker-compose.yml`, 6 xUnit integration tests, GitHub Actions CI.
- **Security boundaries established:** JWT authentication; `Admin` role policy; ownership checks on `GET /api/users/{id}` and `POST /api/projects/{id}/tasks`.
- **Verified:** 6/6 tests pass; live smoke test — health 200, no-token 401, authorized 200, cross-user read 403.
- **Remaining to close Phase 0:** run `docker compose build` (daemon was down locally), push to GitHub to run CI, enable GitHub secret scanning.
- **What remains unclear:** nothing blocking — Phase 1 is next.

<!-- Phase logs appended below -->
