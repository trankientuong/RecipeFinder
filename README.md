# Recipe Finder Harness

This repository contains the Recipe Finder agent harness, project instructions, reusable skills, and Spec Kit bootstrap files for a .NET 10 Blazor workspace.

## Primary entry points

- Global harness map: [AGENTS.md](AGENTS.md)
- Preserved specialist agents: [.github/agents/](.github/agents/)
- Project-specific instructions: [.github/instructions/](.github/instructions/)
- Reusable skills library: [.github/skills/](.github/skills/)
- Spec Kit bootstrap: [.specify/](.specify/)
- Project knowledge base: [docs/](docs/)

## Existing agents

- [BA Agent](.github/agents/ba.agent.md)
- [Developer Agent](.github/agents/developer.agent.md)
- [Test Agent](.github/agents/test.agent.md)

## Project-specific instructions

- [.github/instructions/dotnet-blazor.instructions.md](.github/instructions/dotnet-blazor.instructions.md)
- [.github/instructions/testing.instructions.md](.github/instructions/testing.instructions.md)
- [.github/instructions/documentation.instructions.md](.github/instructions/documentation.instructions.md)

## Knowledge and traceability

- [docs/knowledge/domain.md](docs/knowledge/domain.md)
- [docs/knowledge/architecture.md](docs/knowledge/architecture.md)
- [docs/knowledge/decisions.md](docs/knowledge/decisions.md)
- [docs/traceability-matrix.md](docs/traceability-matrix.md)
- [docs/token-log.md](docs/token-log.md)
- [docs/demo-script.md](docs/demo-script.md)

## Notes

- The BA, Developer, and Test agents are intentionally preserved and retargeted to Recipe Finder.
- Reusable skill libraries remain available under `.github/skills`, but the project instruction layer is intentionally limited to Blazor, testing, and documentation.
- Business requirements are not defined in this harness; capture confirmed facts and approved decisions in the knowledge base and Spec Kit artifacts.
