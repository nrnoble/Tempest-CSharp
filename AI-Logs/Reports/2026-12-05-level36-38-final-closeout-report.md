# Levels 36-38 Final Closeout Report

Date: 2026-12-05

## Executive summary

Task classification: final closeout of manually accepted Levels 36, 37, and
38. Neal reports all three manual gameplay acceptance passes. This closeout
preserves the candidate, updates durable authorities, validates the accepted
production milestone, and stages one coherent Levels 36-38 production commit.
The completion disposition is Levels 1-38 accepted, with Level 38 terminal and
Level 39+ unsupported.

## Starting Git state

- Workspace: `C:\Users\nrnob\source\repos\Tempest`
- Branch: `master`
- Starting HEAD: `e41a36a808fc155f35218d4eb4d186cea3f231a5`
- Tracking: `origin/master`
- Starting ahead/behind: `0/0`
- Index: empty
- The preflight fetch returned `master` and `origin/master` equal.
- Starting tracked worktree included the candidate Levels 36-38 source/test
  changes and the pre-existing `.gitignore` modification.
- Unrelated untracked/leftover material included `.cursor/`,
  workspace-normalization AI records, and unrelated local AI/editor files.

The candidate was based on the accepted Level 35 baseline at the starting
HEAD. It did not diverge from local or remote production history.

## Authorities read

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- `AI-Logs/Reports/2026-12-05-level35-final-closeout-report.md`
- `AI-Logs/Reports/2026-12-05-level36-38-bounded-production-implementation-report.md`
- `AI-Logs/Reports/2026-12-05-level36-38-pulsar-cargo-resume-implementation-report.md`
- the paired blocked and resume implementation prompts
- current candidate source, selectors, configuration, progression, validator,
  cargo ledger, actors, tests, and presentation mapping

No private scratchpad, protected recording/profile contents, ROM copy,
screenshot, video, MAME asset, TEMP, or UserData material was used as closeout
authority.

## Manual acceptance

- **LEVEL 36 MANUAL GAMEPLAY ACCEPTANCE — PASS**
- **LEVEL 37 MANUAL GAMEPLAY ACCEPTANCE — PASS**
- **LEVEL 38 MANUAL GAMEPLAY ACCEPTANCE — PASS**

No additional manual gameplay run is required solely for closeout.

## Final per-level configurations

| Property | Level 36 | Level 37 | Level 38 |
|---|---|---|---|
| Displayed/progression/effective | 36/35/36 (`$24`) | 37/36/37 (`$25`) | 38/37/38 (`$26`) |
| Ordinary supply/physical envelope | 31/7 | 31/7 | 31/7 |
| Starting Spike | 20, 5% of 400 | 20, 5% of 400 | 20, 5% of 400 |
| Canonical presentation/shape/Board | Level 4/3/3 | Level 5/4/4 | Level 6/5/5 |
| Flipper/Tanker/Spiker bounds | 0-3/1-2/0-0 | 0-3/1-2/0-0 | 0-3/1-2/0-0 |
| Pulsar/Fuseball bounds | 1-3/1-5 | 1-3/1-5 | 1-3/1-5 |
| Palette cycle | 2 | 2 | 2 |
| Repeated Flipper owner | Level 4/20 | Level 5/21 | Level 6/22 |

All three preserve practical Flipper/Tanker host speed 3.09375, enemy
projectile host speed 5, and positive Tanker projectile lead.

## Starting Spikes and Spikers

Levels 36-38 begin with short Spikes in each applicable lane at host height
20, representing 5% of maximum depth/height 400. The levels admit no Spikers.
The existing Spike architecture therefore has no Spiker-driven growth path
enabled during normal play. No static-Spike actor or new growth mode was
created.

## Shared typed Pulsar Tanker cargo

The shared typed Tanker cargo model now supports homogeneous Flipper, Pulsar,
and Fuseball pairs. Each Tanker owns exactly two cargo identities. Existing
owner, child ordinal, species, lifecycle, release, pending activation, active
representation, destruction, reconstruction/re-entry, Super Zapper/stillborn,
all-rim, and terminal-resolution paths preserve identity.

Pulsar cargo materializes existing Pulsar actors at established Tanker cargo
release geometry. Unresolved Pulsar cargo counts toward the Pulsar maximum;
release does not allocate new ordinary Pulsar identities.

Pulsar Tanker cargo is ROM-backed through
`[0x01, 0x01, 0x02, 0x03]`. Neal has not directly observed Pulsar Tanker cargo
before Level 41 and has observed ordinary Pulsar bottom entry. Pulsar-cargo
rarity remains UNKNOWN. Neal's Tanker-occupancy explanation is an unproven
hypothesis and is neither implemented nor documented as gameplay behavior.
Exact ROM final species totals and exact minimum/maximum consumption remain
non-blocking unresolved fidelity questions.

## Presentation, movement, and progression

Canonical presentation reuse is Level 36 -> Level 4, Level 37 -> Level 5, and
Level 38 -> Level 6. The repeated Flipper movement owners are Level 4/20,
Level 5/21, and Level 6/22. Presentation and cycle-2 palette remain independent
of tube shape.

Progression is Level 35 -> ExitZoom -> Level 36 Approach/Playing, then 36 -> 37
and 37 -> 38. Direct startup supports Levels 36-38. Level 38 is terminal;
Level 39+ remains unsupported.

## LevelPolicyValidator

The candidate integrates the displayed/effective identity, progression index,
wave policy, supply, seven-slot envelope, species bounds, starting Spikes,
no-Spiker state, cargo capability, canonical presentation, shape row,
palette cycle, repeated Flipper program, speed/projectile configuration,
reconstruction support, and terminal/progression status.

## Durable documentation

Updated:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`

The implementation chronology remains in historical AI reports. Evidence
classification distinguishes supplied arcade observation, ROM-backed data,
accepted repeated behavior, project translation, project decision, and unknown
Pulsar-cargo rarity.

## Final validation

- **PASS** — focused cargo, production, startup, validator, and invincible:
  73/73.
- **PASS** — repeated presentation, cargo, reconstruction, and Levels 33-35
  regressions: 234/234.
- **PASS** — protected Levels 1-16 campaign/profile gate: 1/1 test passed.
- **PASS** — protected Level 17-origin headless playback:
  2609/2609, `RecordingCompleted`, 0 remaining frames. Final telemetry:
  Level 18, `PlayerDying`, score 8175, lives 8.
- **PASS** — complete solution suite: 2358 passed, 0 failed, 0 skipped.
- **PASS** — fresh non-incremental Release build: 0 warnings, 0 errors.
- **PASS** — `git diff --check`.
- **PASS** — protected playback/profile worktree paths remained unchanged.
- No interactive game or MAME launch was performed.

## Staging and Git disposition

The pre-commit staged inventory is coherent production, relevant test,
documentation, and AI continuity material for Levels 36-38.

Excluded:

- `.gitignore`
- `.cursor/`
- workspace-normalization AI records
- private scratchpad
- ROM/MAME assets
- screenshots/videos
- TEMP/UserData
- protected recordings/profiles
- build outputs/caches
- unrelated editor files

## Production commit and push

- Production commit SHA: `adf0d83`
- Production commit message: `Complete accepted Levels 36-38 production`
- Production commit was created locally after final validation.
- A one-commit documentary follow-up removes the unintended pre-existing
  `.gitignore` line from the production commit content and adds this
  production SHA, while restoring the excluded local `.gitignore` modification
  in the worktree afterward.
- Push and independent remote verification are pending at the report's
  pre-follow-up state.

## Remaining state

Before commit, accepted production is candidate Levels 36-38 over the
accepted Level 35 baseline. Level 39+ remains unsupported.

LEVELS 36–38 CLOSED — ACCEPTED PRODUCTION LEVELS 1–38
