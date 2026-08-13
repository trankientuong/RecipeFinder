---
name: Recipe Finder Testing Rules
description: Concise testing conventions for Recipe Finder automated and evidence-based validation.
applyTo: "tests/**/*.cs,**/*Tests.cs,**/*.feature.md,docs/traceability-matrix.md,docs/token-log.md"
---

# Testing rules

- Use xUnit for automated .NET tests unless an existing test project already standardizes differently.
- Keep tests deterministic, isolated, and readable with Arrange, Act, Assert structure.
- Mock or fake AI-facing abstractions; do not call live AI providers in automated tests.
- Cover success, failure, and fallback behavior for AI-assisted flows.
- Trace tests back to confirmed requirements or acceptance criteria in the active `spec.md` or `docs/traceability-matrix.md`.
- Log execution evidence, gaps, and defects in `docs/token-log.md` when the task requires a delivery audit trail.
- Prefer the narrowest useful validation: unit or integration tests before browser-level automation.