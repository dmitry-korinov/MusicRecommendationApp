# Contract: Settings Validation and Initialization

## Purpose
Define the expected behavior for centralized settings binding and missing-setting failure handling.

## Inputs
- Configuration section: `FoundryAgent`
- Required keys:
  - `ProjectEndpoint`
  - `AgentName`
  - `AgentVersion`
  - `EmbeddingModelName`
  - `AzureOpenAiEndpoint`
  - `AzureOpenAiKey`

## Provider Contract
- Provider binds configuration to a strongly typed options object.
- Provider validates required keys and basic format constraints at startup.
- Validation executes in one centralized location.

## Consumer Contract
- Service constructors consume validated options through DI, not direct repetitive key lookups.
- Constructors do not implement duplicate per-key missing-setting exception logic.

## Failure Contract
- If any required key is missing/invalid, startup fails through centralized options validation.
- Error output identifies the invalid/missing key(s) in a consistent format.
- Failure source is singular (one validation mechanism), not distributed across constructors.

## Compatibility
- Existing runtime behavior for successful configurations remains unchanged.
- API contract behavior is unaffected by this internal refactor.
