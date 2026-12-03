# ADR-0003: Bundled royalty-free soundtrack

- Status: Accepted
- Date: 2026-12-02

## Context

The original plan integrated Spotify so the player could pick their own playlists. That path has three problems: Spotify's developer terms do not clearly permit routing its audio through a game, playback control requires a Premium account, and the feature adds an external account, network dependency and OAuth surface for a prototype that otherwise runs fully offline.

Forza Horizon and NFS Underground 2 both ship their own licensed soundtrack, curated to the driving experience. That is what actually creates the radio feel.

## Decision

Drop the Spotify integration. Ship a **bundled royalty-free soundtrack**, organised into 3-4 in-game stations, each with about 10 tracks.

License model: prefer **CC0**, use **CC-BY** where the track is worth the credit, and avoid per-seat, revenue-share or "no games" licences. Every track's licence and proof are recorded in `Docs/AUDIO_LICENSES.md`, and attribution is generated from the station manifests.

## Consequences

- No accounts, no network requirement, no third-party API risk.
- The soundtrack is fixed and must be curated (Phase 6, P6-06), not user-selectable.
- Attribution is a shipping requirement, not a nicety.
- The radio framework stays generic: a future external provider could be added behind the same station interface if the legal situation ever changes.
