# Audio Licensing Plan (P0-14)

Date: 2026-12-04
Status: model locked, catalogue not yet curated. Per-track proof lands here as tracks are added (P6-06, P6-07), and the credits text is generated from it (P6-11).

See [ADR-0003](ADR/0003-audio-source.md) for why the soundtrack is bundled and royalty-free.

## Licence model

| Licence | Use | Why |
| --- | --- | --- |
| **CC0 1.0** | Preferred | No attribution obligation, commercial use, modification and redistribution all allowed. Cheapest to comply with. |
| **CC BY 4.0** | Allowed when the track is worth the credit | Same rights as CC0, but requires attribution, a licence link and a note that changes were made. |
| CC BY-SA, CC BY-ND, CC BY-NC, "free for personal use", per-seat, revenue-share, "no games" | **Rejected** | SA infects adaptations, ND forbids looping/trimming, NC blocks a public build, the rest are unclear or incompatible. |

Every track must allow **all** of:

1. **Commercial use** - the prototype is free today, but a public build must not force a re-licence.
2. **Redistribution as part of the game** - the audio file is shipped inside the package, not streamed (ADR-0003).
3. **Modification** - trimming, looping, re-encoding, loudness normalisation and mixing are adaptations of the track.
4. **Worldwide, perpetual, irrevocable** grant. No expiring promo licences.

## Per-track checklist

A track enters a station manifest only when every line is true, with proof stored in `Docs/LICENSES/audio/<artist>-<title>/`:

- [ ] Source URL and artist/title page captured, plus the licence URL.
- [ ] Licence is CC0 or CC BY, at the exact version, and the page states the grantor owns the rights.
- [ ] Licence text snapshot saved (`LICENSE.txt`), snapshot date recorded.
- [ ] Downloaded file hash (SHA-256) recorded; the file in `Music/` matches it.
- [ ] No uncleared samples, vocals or third-party loops the licensor cannot grant.
- [ ] Changes listed: trim, loop, re-encode, normalise, mix.

## Manifest fields

Each station manifest (P6-03) carries enough data to regenerate attribution without opening the audio:

```json
{
  "file": "Music/citypop/night-drive.flac",
  "title": "Night Drive",
  "artist": "Example Artist",
  "licence": "CC-BY-4.0",
  "licenceUrl": "https://creativecommons.org/licenses/by/4.0/",
  "sourceUrl": "https://example.org/track/night-drive",
  "attribution": "\"Night Drive\" by Example Artist, CC BY 4.0",
  "changes": "Trimmed, looped and re-encoded for in-game playback"
}
```

## Attribution requirement

- **CC0:** credit optional. Still record title, artist and source for provenance and good faith.
- **CC BY:** credit is mandatory wherever the game is distributed. Each line must include title, artist, licence name + version, licence link, and a statement that changes were made.
- Credits are generated from the manifests (P6-11), not typed by hand, and appear on the third-party attributions screen (P1-13) reachable from the main menu (P9-05).
- The build fails the licence audit script (P6-07) if a `CC-BY-*` track is missing `artist`, `licenceUrl` or `sourceUrl`.

Example generated line:

> "Night Drive" by Example Artist - [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Trimmed, looped and re-encoded for in-game playback.

## Open items

- [ ] Pick the first CC0/CC-BY tracks and fill the per-track proofs (P6-06).
- [ ] Write the audit script that reads manifests and fails on missing licence fields (P6-07).
- [ ] Decide whether to ship the licence snapshots in-repo only or also in the packaged build (P6-11).
