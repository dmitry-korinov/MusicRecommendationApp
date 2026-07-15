# Tasks: Constructor and Settings Refactor

**Input**: Design documents from `/specs/001-refactor-settings-init/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Automated test tasks are not included because the specification does not explicitly request TDD or new automated tests. Validation is performed through build/startup scenarios in quickstart.

**Organization**: Tasks are grouped by user story to enable independent implementation and verification.

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Prepare configuration and file structure for a minimal-scope refactor.

- [X] T001 [P] Verify and align required `FoundryAgent` keys in MusicRecommendationApp.Server/appsettings.json
- [X] T002 [P] Verify and align required `FoundryAgent` keys in MusicRecommendationApp.Server/appsettings.Development.json
- [X] T003 Create configuration model folder structure for options classes in MusicRecommendationApp.Server/Models/Configuration/

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish centralized settings binding and validation used by all stories.

**⚠️ CRITICAL**: No user story work should begin until this phase is complete.

- [X] T004 Create strongly typed settings model `FoundryAgentOptions` in MusicRecommendationApp.Server/Models/Configuration/FoundryAgentOptions.cs
- [X] T005 Create centralized settings validator `FoundryAgentOptionsValidator` in MusicRecommendationApp.Server/Models/Configuration/FoundryAgentOptionsValidator.cs
- [X] T006 Register options binding, validator, and startup validation in MusicRecommendationApp.Server/Program.cs
- [X] T007 [P] Ensure DI registrations still resolve services after options registration changes in MusicRecommendationApp.Server/Program.cs

**Checkpoint**: Centralized settings validation is active and blocks startup on invalid configuration.

---

## Phase 3: User Story 1 - Remove Dead Commented Code (Priority: P1) 🎯 MVP

**Goal**: Remove commented-out executable code from in-scope files while preserving explanatory comments.

**Independent Test**: Inspect updated service files and confirm no dead commented code remains; explanatory comments and pragmas remain where meaningful.

### Implementation for User Story 1

- [X] T008 [US1] Remove commented-out executable blocks from MusicRecommendationApp.Server/Services/AISearchService.cs
- [X] T009 [US1] Remove commented-out executable statements from MusicRecommendationApp.Server/Services/MusicAgent.cs
- [X] T010 [US1] Document manual cleanup verification steps in specs/001-refactor-settings-init/quickstart.md

**Checkpoint**: In-scope service files contain no dead commented code and remain behaviorally equivalent.

---

## Phase 4: User Story 2 - Consolidate Settings Initialization (Priority: P1)

**Goal**: Replace repeated constructor settings initialization with shared options-based initialization.

**Independent Test**: Confirm constructors no longer read repeated `IConfiguration["FoundryAgent:..."]` keys and instead consume shared validated options.

### Implementation for User Story 2

- [X] T011 [US2] Refactor constructor settings consumption in MusicRecommendationApp.Server/Services/AISearchService.cs to use `IOptions<FoundryAgentOptions>`
- [X] T012 [US2] Refactor constructor settings consumption in MusicRecommendationApp.Server/Services/MusicAgent.cs to use `IOptions<FoundryAgentOptions>`
- [X] T013 [P] [US2] Remove unused configuration-related usings and dependencies introduced by constructor refactor in MusicRecommendationApp.Server/Services/AISearchService.cs
- [X] T014 [P] [US2] Remove unused configuration-related usings and dependencies introduced by constructor refactor in MusicRecommendationApp.Server/Services/MusicAgent.cs

**Checkpoint**: Duplicated constructor initialization logic is removed from both services.

---

## Phase 5: User Story 3 - Single Source of Missing-Setting Failure (Priority: P2)

**Goal**: Ensure missing required settings fail from one centralized validation location only.

**Independent Test**: Start application with one required setting missing and confirm startup fails through centralized options validation rather than per-constructor exceptions.

### Implementation for User Story 3

- [X] T015 [US3] Remove per-key `InvalidOperationException` constructor throws from MusicRecommendationApp.Server/Services/AISearchService.cs
- [X] T016 [US3] Remove per-key `InvalidOperationException` constructor throws from MusicRecommendationApp.Server/Services/MusicAgent.cs
- [X] T017 [US3] Add/confirm missing-or-whitespace and URI-format checks in MusicRecommendationApp.Server/Models/Configuration/FoundryAgentOptionsValidator.cs
- [X] T018 [US3] Enforce single centralized startup failure path with `ValidateOnStart` in MusicRecommendationApp.Server/Program.cs

**Checkpoint**: Missing-setting failures occur from one centralized validation path only.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Final verification and documentation of delivered behavior.

- [X] T019 [P] Run solution build validation using MusicRecommendationApp.sln and capture result notes in specs/001-refactor-settings-init/quickstart.md
- [X] T020 Run startup success/failure validation scenarios against MusicRecommendationApp.Server/appsettings.json and MusicRecommendationApp.Server/appsettings.Development.json, then record outcomes in specs/001-refactor-settings-init/quickstart.md
- [X] T021 [P] Perform final scope audit against specs/001-refactor-settings-init/spec.md and update execution notes in specs/001-refactor-settings-init/plan.md

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Setup)**: Starts immediately.
- **Phase 2 (Foundational)**: Depends on Phase 1 and blocks all user stories.
- **Phase 3 (US1)**: Depends on Phase 2.
- **Phase 4 (US2)**: Depends on Phase 2.
- **Phase 5 (US3)**: Depends on Phase 2 and is most effective after US2 constructor refactor.
- **Phase 6 (Polish)**: Depends on completion of all targeted user stories.

### User Story Dependencies

- **US1 (P1)**: Independent after foundational setup.
- **US2 (P1)**: Independent after foundational setup.
- **US3 (P2)**: Depends on centralized options infrastructure and should follow constructor migration from US2.

### Within Each User Story

- Update core implementation first.
- Verify independent acceptance criteria for that story.
- Complete documentation/verification notes tied to changed files.

### Parallel Opportunities

- Phase 1 tasks T001 and T002 can run in parallel.
- In US2, tasks T013 and T014 can run in parallel after T011/T012.
- In Polish, tasks T019 and T021 can run in parallel while final validation is prepared.

---

## Parallel Example: User Story 1

```bash
Task: "Remove commented-out executable blocks from MusicRecommendationApp.Server/Services/AISearchService.cs"
Task: "Remove commented-out executable statements from MusicRecommendationApp.Server/Services/MusicAgent.cs"
```

## Parallel Example: User Story 2

```bash
Task: "Remove unused configuration-related usings and dependencies in MusicRecommendationApp.Server/Services/AISearchService.cs"
Task: "Remove unused configuration-related usings and dependencies in MusicRecommendationApp.Server/Services/MusicAgent.cs"
```

## Parallel Example: User Story 3

```bash
Task: "Add/confirm validator checks in MusicRecommendationApp.Server/Models/Configuration/FoundryAgentOptionsValidator.cs"
Task: "Enforce ValidateOnStart centralized failure path in MusicRecommendationApp.Server/Program.cs"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1 and Phase 2.
2. Complete Phase 3 (US1).
3. Validate dead-comment cleanup independently before proceeding.

### Incremental Delivery

1. Deliver US1 cleanup after foundation is complete.
2. Deliver US2 constructor deduplication.
3. Deliver US3 single-source failure behavior.
4. Finish with phase 6 validation and scope audit.

### Parallel Team Strategy

1. One engineer implements foundational options model and validator.
2. A second engineer handles US1 comment cleanup in parallel once foundation lands.
3. Constructor migrations (US2) and centralized failure checks (US3) are split by file ownership to reduce conflicts.

---

## Notes

- All tasks follow the required checklist format: `- [ ] T### [P?] [US?] Description with file path`.
- `[US#]` labels are used only in user story phases.
- Out-of-scope work (UI/API redesign, broad upgrades) is intentionally excluded.
