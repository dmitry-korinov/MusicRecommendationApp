# Contract: Commented Code Cleanup

## Purpose
Define what comment cleanup is allowed and required during this refactor.

## In-Scope Files
- Refactor-touched server files only.

## Removal Rules
- Remove commented-out executable code blocks (for example dead statements, old code paths, disabled object creation blocks, disabled method calls).

## Preservation Rules
- Keep comments that explain behavior, constraints, security notes, or runtime intent.
- Keep pragma directives and compiler-required directives.

## Non-Goals
- No broad documentation rewrite.
- No reformatting-only sweeps outside touched files.

## Verification
- In each touched file, no commented-out executable code remains.
- Existing behavior and API responses stay unchanged except centralized settings failure consistency.
