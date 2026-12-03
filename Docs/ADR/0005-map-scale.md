# ADR-0005: 1:1 real-world map scale

- Status: Accepted
- Date: 2026-12-02

## Context

The brief asks for a map that is 1:1 with Japan, built province by province, starting with Yokohama.

Yokohama covers about 437 km2. Forza Horizon 5, a full open-world racing game, is roughly 107 km2. A literal 1:1 Yokohama is therefore about four times the area of the largest comparable reference, and Japan as a whole is three orders of magnitude larger.

Compressing the map would break the core promise: real roads, real distances, real landmarks, and weather that matches the real location.

## Decision

Use **literal 1:1 scale**: one metre in the real world equals 100 Unreal units, computed from real geodata.

- Georeference: local tangent plane anchored in Yokohama, with Japan Plane Rectangular Coordinate System zone IX (EPSG:6677) for metric work.
- Datum: national datum is JGD2024 since 2025-04-01, but most tooling and PLATEAU releases still use JGD2011. The difference is centimetre-scale, far below our 1% tolerance, so EPSG:6677 stays as the working projection and the source datum is recorded per dataset.
- World size is unlimited through Large World Coordinates and World Partition.
- Detail is **tiered**: full detail on and near drivable roads and landmarks, low detail for the surrounding city, impostors beyond the streamed ring.
- Content is delivered per district, not per city. The v0.1 slice is Minato Mirai + Kannai + Yamashita Park + Yokohama Station.
- Each province is a separate region module (data asset + content plugin) that the game can enable, disable and stream independently.

## Consequences

- Distances, landmarks and live weather stay truthful, which is the product's differentiator.
- Content volume, not code, is the schedule driver. The procedural map pipeline must land before any art pass.
- Storage and streaming budgets are real constraints: expect tens of gigabytes per district at shipping quality.
- A seamless single-level map is impossible; World Partition and HLOD are mandatory.
