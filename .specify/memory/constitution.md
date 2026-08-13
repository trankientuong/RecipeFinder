<!--
Sync Impact Report
- Version change: N/A -> 1.0.0
- List of modified principles: N/A -> newly defined workshop governance principles
- Added sections: Core Principles, Workshop Constraints, Delivery Governance
- Removed sections: none
- Follow-up TODOs: none
-->

# Recipe Finder Constitution

## Core Principles

### I. Approved specifications are the source of truth
The approved specification, design, and requirement artifacts are the authoritative baseline for scope, behavior, and acceptance. Any implementation or test work must align with those artifacts before any follow-on change is considered. When a conflict appears, the approved specification wins unless the governing team explicitly amends it through the repository artifact trail.

### II. Build the smallest complete vertical slice first
The workshop must prioritize the minimum usable, end-to-end slice that delivers real value. This keeps the project lean, testable, and reviewable, and prevents large, low-confidence horizontal work from delaying delivery. The first slice must satisfy the core recipe-discovery flow and be demonstrable without unnecessary features.

### III. AI recommendations are limited to the curated catalog
AI-generated suggestions must only recommend recipes from the approved curated catalog. The system may support recipe recommendations, but it must never invent, infer, or fabricate recipe content outside that catalog. This also applies to any summary, detail, or suggestion text that would imply non-catalog recipe knowledge.

### IV. The application must remain usable when AI is unavailable
The product must provide a usable non-AI experience even when AI services are unavailable, degraded, or erroring. Fail-safe behavior is mandatory: users must still be able to browse, search, view recipe details, and use favorites without relying on a live AI recommendation path. Any degraded mode must remain understandable and functional.

### V. UI requirements are a delivery contract
The interface must follow the requirements in [docs/knowledge/ui-ux.md](../knowledge/ui-ux.md) and preserve the cookbook-themed interaction model: book cover, book-opening transition, search flow, torn-paper cards, favorite behavior, and responsive layout states. The implementation must use semantic HTML, functional Blazor components, and CSS-driven styling rather than treating the mockup as a background image.

## Workshop Constraints

The following constraints apply to all implementation and validation work in this repository:

- Use simple architecture suitable for a small .NET application. Favor straightforward component boundaries, clear responsibilities, and minimal indirection over speculative patterns.
- Requirements must be traceable to implementation and tests. Each functional requirement must be mapped to the relevant code, test evidence, and repository artifact trail.
- BA, Developer, and Test agents must respect role ownership. Business requirements, solution design, implementation, and validation must remain distinct and accountable to their owning role.
- Build and automated tests must pass before any DEV-to-QC handoff. No work may be promoted to quality control with open build or automated test failures.
- All SDLC artifacts and reusable knowledge must remain in the repository. This includes requirements, decisions, design notes, traceability, tests, and workshop documentation.
- Read only task-relevant context and avoid regenerating unchanged files. Keep changes minimal, deliberate, and aligned with the requested task.
- Never invent test results or token-usage numbers. Claims must reflect actual verification evidence from the repository and terminal output.

## Delivery Governance

This constitution governs the Recipe Finder workshop and supersedes ad hoc local practices whenever there is a conflict. Changes to governance require repository documentation and explicit review before they become authoritative. The project must maintain a complete audit trail of decisions, artifacts, and verification evidence in the repository.

Implementation work is considered complete only when the relevant build, automated tests, and repository artifacts are in agreement with the approved specification. Compliance is checked at each handoff boundary and before acceptance of work.

**Version**: 1.0.0 | **Ratified**: 2026-08-13 | **Last Amended**: 2026-08-13
