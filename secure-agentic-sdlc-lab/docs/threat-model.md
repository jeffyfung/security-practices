# Threat model (Phase 0 baseline)

Living document. This is a first cut covering the Phase 0 baseline only; each later phase adds its own assets, actors, and threats (agents in Phase 2+, the sandbox in Phase 4, cloud identity in Phase 5, supply chain in Phase 8).

## Assets

| Asset | Sensitivity | Notes |
|---|---|---|
| User data (`/api/users/{id}`) | Confidential | The target of the Phase 1 IDOR exercise |
| Project/task/comment data | Confidential | Multi-user, ownership-scoped |
| JWT signing key | Critical | Whoever holds it can mint valid tokens |
| User credentials | Critical | Demo-only in this phase |

## Actors

| Actor | Trust level |
|---|---|
| Anonymous caller | Untrusted |
| Authenticated user (`alice`, `bob`) | Low — trusted only for their own data |
| Admin | High — but still subject to all input validation |
| (Future) Coding/security agents | TBD — introduced Phase 2+ |

## Trust boundaries

1. Public vs authenticated (JWT validation).
2. User vs admin (role policy).
3. Cross-user data (ownership checks).

## Threats (Phase 0)

| # | Threat | Status |
|---|---|---|
| T1 | Unauthenticated access to protected endpoints | Mitigated (JWT) — covered by tests |
| T2 | Vertical privilege escalation (user → admin) | Mitigated (`Admin` policy) — covered by tests |
| T3 | Horizontal access / IDOR (`/api/users/{id}`) | Mitigated (ownership check) — covered by tests |
| T4 | Brute-force / credential stuffing on login | Not addressed (Phase 1) |
| T5 | Token theft / replay | Partially (short TTL) — no revocation yet |
| T6 | Missing input validation | Not addressed (Phase 1) |
| T7 | Secret exposure (committed JWT key) | Placeholder key only; secret scanning to be enabled |

## Open questions for later phases

- When agents are introduced: *what can the agent access, and which boundary stops it?*
- When a real DB arrives: SQL injection surface.
- When cloud identity arrives: credential lifetime and blast radius.
