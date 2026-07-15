# Implementation Plan: Constructor and Settings Refactor

**Branch**: `[001-refactor-settings-init]` | **Date**: 2026-07-15 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-refactor-settings-init/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

Refactor server-side code to remove commented-out executable code and eliminate
duplicated constructor settings initialization. Adopt a built-in .NET settings
solution (Options pattern with centralized validation on startup) so missing
required settings fail in one place with consistent behavior.

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: C# on .NET 9.0 (ASP.NET Core)

**Primary Dependencies**: ASP.NET Core DI/Configuration, Microsoft.Extensions.Options, Azure SDK libraries already used by server project

**Storage**: N/A for this refactor (no data persistence model changes)

**Testing**: Existing project validation via build + targeted runtime configuration checks (manual and/or existing tests)

**Target Platform**: ASP.NET Core server on Windows/Linux host environments

**Project Type**: Web application with server + client projects

**Performance Goals**: No measurable perf change required; maintain current runtime behavior

**Constraints**: Spec-scoped edits only; no feature additions; no unrelated dependency upgrades

**Scale/Scope**: Limited to in-scope server files with constructor settings initialization and commented-out executable code

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- Scope Gate: Every planned change maps to an explicit requirement in spec.md.
- Boundary Gate: Plan lists explicit out-of-scope items and avoids unrelated work.
- Test-Project Gate: Production hardening is included only when spec-required.
- Minimal Change Gate: File impact is the smallest practical footprint.
- Traceability Gate: Non-trivial decisions include rationale and affected paths.

Gate assessment (pre-Phase 0):
- PASS: Scope mapped to FR-001..FR-007 and SB-001..SB-005.
- PASS: Out-of-scope excludes API/UI redesign and broad upgrades.
- PASS: Uses built-in Options pattern; no additional hardening beyond spec.
- PASS: Change footprint confined to service constructors, options model/registration, and dead-comment cleanup.
- PASS: Decisions and affected paths documented in research and design artifacts.

## Project Structure

### Documentation (this feature)

```text
specs/001-refactor-settings-init/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
MusicRecommendationApp.Client/
└── src/

MusicRecommendationApp.Server/
├── Controllers/
├── Models/
├── Services/
├── Program.cs
└── appsettings*.json

specs/001-refactor-settings-init/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
└── contracts/
```

**Structure Decision**: Use the existing dual-project web application structure.
Implementation changes are scoped to `MusicRecommendationApp.Server/` plus
feature docs in `specs/001-refactor-settings-init/`.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| None | N/A | N/A |

## Phase 0: Research Output

Research findings are documented in [research.md](./research.md) and resolve
the implementation choice for centralized settings initialization:
- Choose built-in Options pattern with startup validation as primary approach.
- Keep custom `SettingsManager` only as fallback if built-in constraints emerge.

## Phase 1: Design Output

- Data model: [data-model.md](./data-model.md)
- Contracts: [contracts/settings-validation-contract.md](./contracts/settings-validation-contract.md), [contracts/code-cleanup-contract.md](./contracts/code-cleanup-contract.md)
- Validation guide: [quickstart.md](./quickstart.md)

Post-design Constitution Check:
- PASS: Design preserves spec-scoped boundaries and minimal footprint.
- PASS: Centralized failure path is explicitly defined in contracts and data model.
- PASS: No out-of-scope architectural expansion introduced.

## Implementation Execution Notes (2026-07-15)

- Completed setup and foundational refactor tasks using built-in options binding and centralized validation.
- Removed dead commented-out executable code from in-scope services while preserving meaningful comments.
- Refactored constructor configuration reads to consume shared validated options.
- Verified successful solution build and successful startup with configured settings.

Scope audit outcome:
- In scope and completed: constructor settings deduplication, centralized missing-setting validation path, and dead commented-code cleanup in touched files.
- Out of scope and unchanged: UI/client behavior, API contracts, and broad dependency upgrades.
