# Data Model: Constructor and Settings Refactor

## Entity: FoundryAgentOptions
- Purpose: Strongly typed representation of required configuration for AI-related services.
- Fields:
  - `ProjectEndpoint` (string, required, non-empty)
  - `AgentName` (string, required, non-empty)
  - `AgentVersion` (string, required, non-empty)
  - `EmbeddingModelName` (string, required, non-empty)
  - `AzureOpenAiEndpoint` (string, required, valid absolute URI string)
  - `AzureOpenAiKey` (string, required, non-empty)
- Validation rules:
  - All fields must be present and non-whitespace.
  - Endpoint fields must be parseable as absolute URIs where consumed as URI values.

## Entity: SettingsValidationResult
- Purpose: Standardized outcome of validating required settings at startup.
- Fields:
  - `IsValid` (bool)
  - `Errors` (collection of string)
- Validation rules:
  - `IsValid = true` when no missing/invalid required settings.
  - `IsValid = false` with one or more error messages when validation fails.

## Entity: ConstructorSettingsConsumer
- Purpose: Service classes that consume centralized validated options instead of raw configuration keys.
- Relationships:
  - Many consumers reference one validated `FoundryAgentOptions` instance via DI.
- State transitions:
  - `Uninitialized` -> `Initialized` when options are resolved from DI.
  - `StartupFailed` when options validation fails before app starts.

## Entity: CommentCleanupScope
- Purpose: Defines files and comment categories included in dead-code cleanup.
- Fields:
  - `FilePath` (string)
  - `CommentType` (enum: ExecutableDeadCode, Explanatory)
  - `Action` (enum: Remove, Keep)
- Rules:
  - ExecutableDeadCode -> Remove.
  - Explanatory -> Keep.
