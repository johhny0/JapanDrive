# ADR-0004: Real Nissan names in the prototype

- Status: Accepted
- Date: 2026-12-02

## Context

The three cars are the Nissan Silvia (drift), Nissan Skyline (race) and Nissan GT-R R35 (high power). Real names, badges and body shapes are protected by trademark and design rights, and manufacturers license them per title. This project is an internal prototype with no distribution.

Using fictional names from day one would make it harder to research and discuss handling targets, and would add visual noise while the cars are still blockout meshes.

## Decision

Use **real manufacturer and model names** throughout the prototype, including in UI, asset names and design documents.

All display strings must go through a **display-name table** (a single data asset), so the entire game can be fictionalised by editing one file. Before any public build or distribution, the table is replaced with fictional names and the badges are swapped.

## Consequences

- Research and tuning conversations stay precise.
- A single switch point exists for the legal cleanup.
- Body meshes and badges sourced from manufacturers cannot be redistributed: the prototype must not be published as-is.
- Any public demo, stream, or store page requires the fictionalised build first.
