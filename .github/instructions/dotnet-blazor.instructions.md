---
name: Recipe Finder .NET and Blazor Rules
description: Concise engineering rules for Recipe Finder C# and Razor implementation.
applyTo: "**/*.cs,**/*.razor,**/*.cshtml,**/*.csproj"
---

# .NET and Blazor rules

- Target .NET 10.
- Use Blazor Web App with Interactive Server rendering unless the approved specification says otherwise.
- Keep components presentational when possible; move business logic into services or other testable abstractions.
- Use nullable reference types and explicit dependency injection.
- Use `async Task` or `async ValueTask`; do not use `async void` except framework event handlers.
- Keep AI integration behind an interface and require deterministic fallback behavior.
- Validate external or AI-produced data before using it in UI or domain flows.
- Do not introduce authentication, database persistence, MediatR, CQRS, or microservices unless approved in the relevant `spec.md`, `plan.md`, or decision log.
- Record implementation-impacting architectural decisions in `docs/knowledge/decisions.md`.