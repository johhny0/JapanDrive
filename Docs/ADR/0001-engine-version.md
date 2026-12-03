# ADR-0001: Pin Unreal Engine 5.8

- Status: Accepted
- Date: 2026-12-02

## Context

The project targets Unreal Engine 5.9, but as of December 2026 only a 5.9 Preview exists (released 2026-11-09), with the full release planned for 2027. Preview builds are not suitable for a project that expects to run for months, and plugins lag preview support. The C# integration we depend on (see ADR-0002) lists support for UE 5.6 through 5.8.

## Decision

Pin **Unreal Engine 5.8** as the production engine version.

Re-evaluate 5.9 only after its full release and after the C# plugin announces support. Upgrade deliberately, in a dedicated branch, with a full re-validation of the map pipeline and vehicle physics.

## Consequences

- The project can start now with a stable engine and working C# support.
- Some 5.9 features (Unreal Canvas, newer AI tooling) are unavailable.
- Engine upgrades become planned migrations rather than continuous tracking, which is cheaper for a small team.
- Record the exact engine patch version in the project README when the project is created (Phase 1).
