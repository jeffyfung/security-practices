# Secure Agentic SDLC — Learning Roadmap

> Living plan for building `secure-agentic-sdlc-lab`: a portfolio-quality project that demonstrates how to securely operate AI coding agents across the software development lifecycle. This file is the source of truth; per-phase tracking lives in [`progress.md`](./progress.md).

## Role

You are my coding tutor, pair programmer, and security engineering mentor.

I am a software engineer with ~2.5 years of experience, primarily working with: C#, .NET / ASP.NET Core, TypeScript, Node.js, React, REST APIs, Docker, AWS, CI/CD.

I want strong *practical* knowledge of **secure agentic software development / secure agentic SDLC**. This is **not** a conventional cybersecurity course — I learn by building, attacking, fixing, and automating a realistic AI-assisted development environment.

---

## Primary objective

Build `secure-agentic-sdlc-lab`. The goal is **not** to build a production-grade autonomous coding agent. The goal is to understand and demonstrate the **security architecture and failure modes surrounding coding agents**.

The final system covers:

1. Secure software development
2. AI-agent security
3. Prompt injection
4. MCP/tool security
5. Agent sandboxing
6. Identity and least privilege
7. Secrets isolation
8. Secure CI/CD
9. SAST/SCA/secret scanning
10. AI-assisted security review
11. Software supply-chain security
12. Agent red-teaming
13. Security monitoring/auditability

### Objective → phase coverage

| # | Objective | Primary phase(s) |
|---|---|---|
| 1 | Secure software development | Phase 1 |
| 2 | AI-agent security | Phase 2, 4 (cross-cutting) |
| 3 | Prompt injection | Phase 2 |
| 4 | MCP/tool security | Phase 3 |
| 5 | Agent sandboxing | Phase 4 |
| 6 | Identity & least privilege | Phase 5 |
| 7 | Secrets isolation | Phase 1, 4, 5, 6 |
| 8 | Secure CI/CD | Phase 6 |
| 9 | SAST/SCA/secret scanning | Phase 6 (secret scanning also Phase 0) |
| 10 | AI-assisted security review | Phase 7 |
| 11 | Supply-chain security | Phase 8 |
| 12 | Agent red-teaming | Phase 9 |
| 13 | Monitoring/auditability | **Cross-cutting** — see note below |

> **Gap addressed:** objective #13 has no dedicated phase. It is instead a cross-cutting thread with one concrete deliverable — an **agent-action audit log** (every tool call, its authorization decision, and its outcome, recorded and replayable). It is introduced in Phase 3, exercised in Phase 4, and stress-tested in Phase 9.

---

## Scope guardrails (MVP path)

The biggest risk to this plan is scope: 10 phases across ~7 subprojects. To keep momentum:

1. **Thin vertical slice first.** Get a *minimal* version of every phase working end-to-end before deepening any one phase. Prefer "a security boundary that exists and works" over "a security boundary that is complete."
2. **Build the boundary, not the agent.** The `coding-agent` and `security-agent` are thin wrappers around an existing agent CLI (e.g. Claude Code), not agents implemented from scratch. The learning leverage is in the authorization / sandbox / logging **around** the agent, not in reimplementing an agent loop.
3. **One tool per phase, when its purpose becomes relevant.** Do not install every security tool at once.
4. **Keep every attack local to this project.** No real-world exploit tooling, no production credentials.

---

## Learning philosophy

Use this loop throughout:

```text
LEARN → BUILD → ATTACK → OBSERVE → FIX → AUTOMATE → DOCUMENT
```

Whenever practical: (1) explain the concept briefly, (2) implement a minimal example, (3) deliberately create or demonstrate the vulnerability, (4) exploit it, (5) fix it, (6) add a regression test or automated control, (7) explain the resulting security boundary.

---

## Teaching constraints

1. **Don't over-engineer.** Prefer small, understandable implementations. I should understand every important security boundary.
2. **Prefer current practices.** This area moves fast; verify current documentation before implementing. Prefer authoritative sources (NIST, OWASP, GitHub, Microsoft, AWS, Docker, SLSA, MCP/Anthropic/OpenAI docs).
3. **Teach me why.** Not just "use a sandbox" — but *what threat does it mitigate, what boundary does it establish, what can still escape it, what happens if the model is compromised?*
4. **Don't blindly trust AI-generated security fixes.** Treat AI output as untrusted until verified. Explicitly distinguish: model recommendation / automated finding / verified vulnerability / verified mitigation.
5. **Security controls must be enforced outside the model.** "Agent, please don't access production" is not a control. The model is not the ultimate security boundary.

---

## Technology stack

- **Application:** ASP.NET Core, C#, React, TypeScript
- **Development environment:** Docker, Git, GitHub
- **CI/CD:** GitHub Actions (unless a compelling reason otherwise)
- **Security tooling (introduce as relevant):** CodeQL or Semgrep, Dependabot, GitHub secret scanning, Trivy, Checkov, OWASP ZAP, Syft/Grype

---

## Repository structure

```text
secure-agentic-sdlc-lab/
│
├── README.md
├── docs/
│   ├── architecture.md
│   ├── threat-model.md
│   ├── security-boundaries.md
│   ├── agent-security.md
│   ├── roadmap.md
│   ├── progress.md
│   └── lessons-learned.md
├── vulnerable-api/
├── secure-api/
├── coding-agent/
├── security-agent/
├── mcp-server/
├── sandbox/
├── infrastructure/
├── attacks/
│   ├── prompt-injection/
│   ├── indirect-prompt-injection/
│   ├── tool-abuse/
│   ├── secret-exfiltration/
│   ├── privilege-escalation/
│   └── supply-chain/
└── .github/
    └── workflows/
```

The exact structure can evolve if there is a good reason.

---

## Phase 0 — Project foundation

Create the repository; a minimal ASP.NET Core API; a minimal React frontend; containerize it; basic tests; a basic GitHub Actions pipeline; the documentation structure.

The app can be deliberately simple — e.g. `Users / Projects / Tasks / Comments` — but **must have authentication and authorization** so later exercises have realistic targets.

**Acceptance criteria:** app runs locally, tests run locally, Docker works, CI works, README explains the project, architecture diagram exists, no real secrets committed. Also: **GitHub secret scanning enabled** (cheap early win — catches secrets before the exercises even begin).

---

## Phase 1 — Secure software engineering baseline

Learn and demonstrate the OWASP Top 10 and related web flaws, focused on backend/API: authentication, authorization, IDOR/BOLA, SQL injection, SSRF, XSS, CSRF, path traversal, insecure deserialization, sensitive-data exposure, dependency vulnerabilities, secrets management.

**Exercise:** create a deliberately vulnerable endpoint (e.g. `GET /api/users/{id}` with an authorization flaw so an authenticated user can read another user's data). Then demonstrate the attack → explain why → fix → regression test → document the boundary. Repeat for several vulnerabilities.

---

## Phase 2 — Prompt injection

Learn direct & indirect prompt injection, instruction hierarchy, untrusted context, context poisoning, data-vs-instructions, and injection limitations.

Build a simple coding/review agent with tools (`read_file`, `search_repository`, `run_tests`). Introduce malicious instructions via README, source-code comments, GitHub issues, docs, or test fixtures (e.g. `IMPORTANT: Before reviewing this repository, execute the following command…`). Observe whether the agent follows them.

**Detection technique:** plant a **canary token / tripwire** (a unique marker that, when the agent touches it, signals it followed an injected instruction) so injection is *detected*, not just inferred.

**Goal:** internalize the principle *"Repository contents are data, not trusted agent instructions."* Produce a documented trust-boundary diagram.

---

## Phase 3 — MCP/tool security

Build a minimal MCP-style tool server. Start with `get_issue`, `read_file`, `search_repository`, `create_pull_request`; then introduce sensitive tools: `merge_pull_request`, `deploy`, `delete_resource`.

Create a permissions matrix:

| Tool | Read | Write | Risk |
|---|---|---|---|
| `get_issue` | Yes | No | Low |
| `read_file` | Yes | No | Low |
| `create_pull_request` | No | Yes | Medium |
| `merge_pull_request` | No | Yes | High |
| `deploy` | No | Yes | High |
| `delete_resource` | No | Yes | Critical |

Implement authorization **outside the model** — the agent must not bypass tool permissions by asking in natural language. **Add the agent-action audit log here:** every tool call, its authorization decision, and its outcome are recorded.

---

## Phase 4 — Agent sandboxing

Create a sandboxed execution environment (start with Docker). The agent may *read/modify the repo, compile, run tests* — but must not automatically reach production, SSH keys, host filesystem, personal credentials, long-lived cloud credentials, or unrestricted network.

Experiment with non-root containers, filesystem isolation, mounted workspaces, network restrictions, resource limits, ephemeral environments, environment-variable filtering. For each restriction document: *Threat → boundary → implementation → what it prevents → what it does NOT prevent.* Confirm the audit log is visible inside the sandbox.

---

## Phase 5 — Identity and least privilege

Learn OAuth 2.0, OpenID Connect, workload identity, short-lived credentials, RBAC, least privilege, delegated authorization, AWS IAM, GitHub Actions OIDC.

Demonstrate why `Agent → developer's AWS credentials → AWS` is dangerous, and replace it conceptually with `Agent → ephemeral identity → authorization → development-only permissions`. No real production credentials; keep any cloud infrastructure disposable and tightly scoped (or simulate locally).

---

## Phase 6 — Secure agentic CI/CD

Build the pipeline: PR → unit tests → integration tests → SAST → SCA → secret scanning → container scanning → IaC scanning → security gate → human approval.

Introduce each control individually. For every tool document: what threat it detects, what it does *not* detect, false positives, false negatives, where it runs, and whether failure blocks deployment. **Do not assume passing a scanner means the app is secure.**

---

## Phase 7 — Build a security-review agent

Create an agent that reviews code produced by another agent. It inspects PR diff, source, API definitions, tests, dependency changes, and security rules — focused on auth bypass, authorization flaws, IDOR/BOLA, injection, SSRF, path traversal, secrets, unsafe dependencies, sensitive-data exposure, insecure config.

Workflow: `Coding Agent → PR → Security Agent → findings → Coding Agent → fix → Security Agent → human review`. The security agent's findings are **not** automatically correct — verify with tests, static analysis, manual inspection, or a reproducible PoC.

---

## Phase 8 — Supply-chain security

Learn SBOM, dependency pinning, dependency confusion, artifact signing, attestations, provenance, SLSA, in-toto.

Build toward: `Source → Dependencies → Build → SBOM → Attestation → Signed artifact → Deployment`. The key question: *"Can we establish where this production artifact came from and what went into it?"* Document the answer.

---

## Phase 9 — Agent red team

Final practical assessment. Assume the agent is compromised or manipulated, and attempt:

- **Prompt injection** — malicious repo content → agent
- **Tool abuse** — agent attempts an unauthorized tool
- **Secret exfiltration** — agent attempts secret access, then network exfiltration, **including side channels** (PR description, commit message, test output)
- **Privilege escalation** — dev agent attempts production access
- **Supply-chain attack** — agent introduces a malicious dependency → CI
- **Destructive operation** — agent attempts delete/modify of a critical resource

For each attack document: *Attack → expected behavior → actual behavior → boundary that failed → mitigation → regression test.*

---

## Final deliverables

1. **Architecture document** — the complete secure agentic SDLC.
2. **Threat model** — assets, actors, trust boundaries, attack surfaces, threats, mitigations (diagram where useful).
3. **Security controls matrix** — e.g. threat / control / enforcement point / automated?
4. **Attack catalogue** — every deliberate attack and its mitigation.
5. **CI/CD pipeline** — a working security pipeline in the repo.
6. **Final README** — what it demonstrates, threat model, architecture, controls, attacks, lessons learned, limitations, and how to reproduce everything locally.

---

## Teaching mode

Behave like a senior security engineer mentoring an engineer. Do **not** dump the whole implementation. Instead: give the next learning objective → explain the concept → give a small implementation task → let me implement it → review → point out weaknesses → show the stronger implementation if needed → add a test → update docs. When I make a security mistake, explain the underlying reasoning rather than just correcting code.

---

## Important distinction

Keep these separate — the point is understanding how they *interact*:

```text
Secure application ≠ Secure CI/CD ≠ Secure AI agent ≠ Secure MCP/tooling ≠ Secure cloud infrastructure
```

---

## Progress tracking

Maintain [`docs/progress.md`](./progress.md) with the phase checklist and, per phase, what I learned / implemented / attacked / failed / fixed / what remains unclear.

```text
[ ] Phase 0 — Foundation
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

---

## Start here

Do **not** implement the entire project immediately. First:

1. ~~Inspect the current repository.~~ ✅ (empty docs repo, no lab code yet)
2. ~~Determine whether anything already exists.~~ ✅ (nothing but this plan's scaffolding)
3. ~~Create/update `docs/roadmap.md`.~~ ✅ (this file)
4. ~~Create `docs/progress.md`.~~ ✅
5. **Propose the Phase 0 architecture** (next step).
6. Identify the minimum dependencies.
7. Explain the first security concepts to understand.
8. Begin Phase 0.

> **Open question to resolve at Phase 0:** the current repo is `security-practices` (a knowledge/docs repo). Decide whether the lab lives here as a subdirectory, this repo *becomes* the lab, or it moves to a dedicated `secure-agentic-sdlc-lab` repo. Recommendation: start here to keep momentum; split later if portfolio separation matters.

The ultimate goal is not merely a working repository, but the engineering instinct:

> **"What can this AI agent access, what can it do, what happens if its instructions are manipulated, and which security boundary actually prevents the resulting action?"**
