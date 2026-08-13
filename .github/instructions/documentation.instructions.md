---
name: Recipe Finder Documentation Rules
description: Concise rules for maintaining Recipe Finder knowledge, decisions, and delivery artifacts.
applyTo: "AGENTS.md,README.md,docs/**/*.md,.github/agents/*.md"
---

# Documentation rules

- Treat `AGENTS.md` as the global harness map and keep it aligned with actual repository paths.
- Prefer linking to canonical files instead of restating the same guidance in multiple places.
- Do not invent product behavior, requirements, or architecture; record only confirmed facts, explicit assumptions, and open questions.
- Keep durable domain and architecture knowledge in `docs/knowledge/`.
- Record important decisions, trade-offs, and pending follow-ups in `docs/knowledge/decisions.md`.
- Keep requirement, implementation, and test traceability current in `docs/traceability-matrix.md`.
- Use `docs/token-log.md` for notable AI-assisted work entries when an audit trail is needed.