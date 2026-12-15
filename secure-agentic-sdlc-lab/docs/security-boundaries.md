# Security boundaries

A security boundary is the line an action cannot cross without explicit authorization. The core question this whole lab is training me to ask:

> **What can this agent (or caller) access, what can it do, what happens if its instructions are manipulated, and which boundary actually prevents the resulting action?**

## Format

Every boundary documented in this project follows the same shape:

```text
Threat
  ↓
Security boundary
  ↓
Implementation
  ↓
What it prevents
  ↓
What it does NOT prevent
```

## Phase 0 boundaries

| Threat | Boundary | Implementation | Prevents | Does NOT prevent |
|---|---|---|---|---|
| Anonymous access | Authenticated vs public | JWT bearer validation | Unauthenticated reads/writes | Valid-token replay within TTL |
| User reaching admin surface | `Admin` role policy | `RequireRole("admin")` | Vertical privilege escalation | Token theft |
| Cross-user data read (IDOR) | Ownership check | `currentId == id || admin` in handler | Horizontal access to `/api/users/{id}` | Same flaw in future endpoints if not repeated |

## Rule this project enforces

Authorization lives **in the API / tool layer**, never in the caller's goodwill. "The agent promised not to access production" is not a boundary — a deny rule in the tool server is.
