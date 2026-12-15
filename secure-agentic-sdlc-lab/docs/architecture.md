# Architecture (Phase 0)

This document is a living reference. It starts minimal and grows as later phases add agents, a sandbox, and CI/CD controls.

## Current components

```mermaid
flowchart LR
    subgraph Browser
        Web["React SPA<br/>(web/)"]
    end

    subgraph Docker Compose
        Nginx["nginx<br/>(proxies /api)"]
        API["ASP.NET Core API<br/>(secure-api/)"]
    end

    Web -->|"/api/*"| Nginx --> API

    API --> Auth["JWT bearer auth<br/>(ValidateIssuer/Audience/SigningKey/Lifetime)"]
    API --> AuthZ["Authorization<br/>role policy 'Admin' + ownership checks"]
    API --> Store[("In-memory store<br/>Users / Projects / Tasks / Comments")]
```

## Request flow

```mermaid
sequenceDiagram
    participant U as User
    participant W as Web (React)
    participant A as API

    U->>W: enter credentials
    W->>A: POST /api/auth/login
    A->>W: JWT (1h, sub + role claims)
    W->>A: GET /api/projects (Authorization: Bearer <jwt>)
    A-->>A: validate signature/issuer/audience/lifetime
    A->>W: 200 [projects]
```

## Authorization model

Two layers, both enforced in the API (outside any caller's control):

1. **Role-based** — the `Admin` policy (`RequireRole("admin")`) gates `/api/users`.
2. **Ownership-based** — resource-level checks, e.g. a user may read only their own user record, and only a project owner may add tasks to it.

## Trust boundaries (Phase 0)

| Boundary | Enforced by | What it separates |
|---|---|---|
| Unauthenticated → authenticated | JWT validation | Public endpoints from everything else |
| User → admin surface | `Admin` role policy | Regular users from admin-only operations |
| User A → User B's data | Ownership check in handler | One tenant's data from another's |

## Deliberately NOT here yet

- **No database** — in-memory store. SQL injection and real persistence arrive in Phase 1.
- **No agents, MCP, or sandbox** — those are the subjects of Phases 2–4.
- **No external identity provider** — Phase 5 replaces the dev JWT with workload identity/OIDC.
- **No CI/CD security controls** — Phase 6.
