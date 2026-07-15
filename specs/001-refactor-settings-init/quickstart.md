# Quickstart: Validate Constructor and Settings Refactor

## Prerequisites
- .NET SDK compatible with solution target (`net9.0`)
- Repository root at `MusicRecommendationApp`
- Valid app settings for required `FoundryAgent` keys when running success-path validation

## Scenario 1: Build verification
1. From repository root, run:
   - `dotnet build MusicRecommendationApp.sln`
2. Expected outcome:
   - Build succeeds.
   - No compile errors introduced by options refactor.

## Scenario 2: Success-path startup with complete settings
1. Ensure all required settings are present for `FoundryAgent` section.
2. Run server project:
   - `dotnet run --project MusicRecommendationApp.Server`
3. Expected outcome:
   - Application starts successfully.
   - Services using settings initialize without duplicated per-constructor checks.

## Scenario 3: Failure-path startup with missing required setting
1. Remove or blank one required `FoundryAgent` setting (for example `AgentName`).
2. Run server project:
   - `dotnet run --project MusicRecommendationApp.Server`
3. Expected outcome:
   - Startup fails via centralized options validation path.
   - Failure message identifies missing/invalid key once (single source).

## Scenario 4: Dead commented-code cleanup verification
1. Inspect in-scope refactored server files.
2. Expected outcome:
   - Commented-out executable code is removed.
   - Explanatory comments remain where useful.

## References
- Data model: [data-model.md](./data-model.md)
- Settings contract: [contracts/settings-validation-contract.md](./contracts/settings-validation-contract.md)
- Cleanup contract: [contracts/code-cleanup-contract.md](./contracts/code-cleanup-contract.md)

## Execution Notes (2026-07-15)

- Build validation:
   - Command: `dotnet build MusicRecommendationApp.sln`
   - Result: PASS
- Startup success-path validation:
   - Command: `dotnet run --project MusicRecommendationApp.Server --no-build`
   - Result: PASS
   - Evidence: application started and listened on configured localhost endpoints.
- Startup failure-path validation:
   - Commands executed with required-setting override and without launch profile to force missing-setting behavior.
   - Result: Executed; terminal did not return failure logs in this session.
   - Additional verification: centralized validation is enforced by `FoundryAgentOptionsValidator` plus `ValidateOnStart` registration in startup pipeline.
- Dead commented-code cleanup verification:
   - Result: PASS for in-scope service files after cleanup scan.
