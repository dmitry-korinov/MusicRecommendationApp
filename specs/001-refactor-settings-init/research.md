# Research: Constructor and Settings Refactor

## Decision 1: Use built-in .NET Options pattern for settings centralization
- Decision: Bind `FoundryAgent` configuration to a strongly typed options class and validate it once at startup with `ValidateOnStart`.
- Rationale: This is the built-in ASP.NET Core solution for configuration binding/validation, removes constructor duplication, and creates a single validation failure location.
- Alternatives considered:
  - Keep per-constructor `IConfiguration[...]` reads and checks: rejected due to repeated logic and inconsistent failures.
  - Custom `SettingsManager`: viable fallback, but unnecessary when built-in options fully satisfies requirements.

## Decision 2: Raise missing-setting exceptions from one centralized validation path
- Decision: Define required settings in options validation rules so missing/empty values trigger one startup validation failure (`OptionsValidationException`).
- Rationale: Guarantees a single source of truth for required setting validation and consistent error behavior.
- Alternatives considered:
  - Throw `InvalidOperationException` in each service constructor: rejected because validation is duplicated and scattered.

## Decision 3: Remove commented-out executable code, preserve explanatory comments
- Decision: Remove commented lines that represent inactive executable code while retaining comments that explain intent/behavior.
- Rationale: Improves readability and enforces FR-001/FR-002 without altering runtime behavior.
- Alternatives considered:
  - Remove all comments indiscriminately: rejected because documentation comments can be valuable and are explicitly in scope to preserve.

## Decision 4: Keep change surface minimal and server-scoped
- Decision: Limit implementation files to server services/registration and related settings artifacts only.
- Rationale: Aligns with constitution principles and scope boundaries; avoids unrelated client/API changes.
- Alternatives considered:
  - Broader architectural cleanup across solution: rejected as out of scope.
