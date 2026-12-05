# Level 35 Final Closeout Report

Date: 2026-12-05

## Executive summary

Task classification: final closeout of manually accepted Level 35.
Neal reports `LEVEL 35 MANUAL GAMEPLAY ACCEPTANCE — PASS`, with no new bugs or
regressions observed. The closeout preserves the candidate and records Levels
1-35 as accepted production.

## Starting repository and Git state

- Workspace: `C:\Users\nrnob\source\repos\Tempest`
- Branch: `master`
- Starting HEAD: `1a957c623a29afe4856418027e51862cf091f061`
- Tracking: `origin/master`
- Starting ahead/behind: 0/0
- Starting index: empty
- Remote fetch completed; `master` and `origin/master` remained equal.
- Pre-existing tracked `.gitignore` modification and untracked `.cursor/`,
  workspace-normalization records, and Level 35 candidate files were preserved
  outside the initial staging set.

## Authorities read

- `.github/copilot-instructions.md`
- Level 35 bounded implementation report and prompt
- Level 34 final closeout report
- Current `TEMPEST-BEHAVIOR-SPEC.md`
- Current `TEMPEST-DEVELOPMENT-NOTES.md`
- Current Level 33 extension-safety and architecture documentation
- Current Level 35 configuration, selector, progression, validator, typed
  cargo, actor, presentation, palette, and test source

Protected scratchpad, recordings visually, screenshots, videos, raw ROM copies,
MAME assets, TEMP, and UserData were not used as closeout authority.

## Manual acceptance

**LEVEL 35 MANUAL GAMEPLAY ACCEPTANCE — PASS.**

Neal reports no new bugs and no regressions. This acceptance applies to the
complete candidate in the bounded production implementation report.

## Final Level 35 configuration

| Property | Accepted value |
|---|---|
| Displayed / progression / effective | 35 / 34 / 35 (`$23`) |
| Ordinary original supply | 27 |
| Physical/project envelope | 7 |
| Presentation / shape / Board | Level 3 / 2 / 2 |
| Palette cycle | 2 |
| Spikes / Spikers | None / none |
| Flippers | 0-5 |
| Tankers | 1-2 |
| Pulsars | 1-3 |
| Fuseballs | 1-5 |
| Flipper movement | shared `EightAdvanceTurn` / `$0B` |
| Cargo | exactly two Flippers or exactly two Fuseballs |
| Practical Flipper/Tanker speed | 3.09375 |
| Enemy projectile speed / lead | 5 / positive |
| Shot holdoff / active slots | 20 ticks / 3 |
| Boundary | terminal 35; Level 36+ unsupported |

## Evidence classifications

- **ARCADE-OBSERVED / SUPPLIED BY NEAL:** no starting Spikes, no Spikers,
  Tanker/Pulsar/Fuseball maxima 2/3/5, practical speed equivalence, no new
  fundamental gameplay difference, and final manual acceptance.
- **ROM-BACKED DATA:** effective identity `$23`, supply 27, parameter and cargo
  rows established during bounded implementation.
- **ACCEPTED REPEATED BEHAVIOR:** canonical Level 3 presentation, the
  Level 3/19/35 repeated-shape family, and shared `EightAdvanceTurn` / `$0B`
  Flipper behavior.
- **PROJECT TRANSLATION:** seven-unit envelope, 3.09375 host speed,
  projectile speed 5, typed cargo lifecycle, canonical presentation reuse,
  and cycle-2 palette.
- **PROJECT DECISION:** variable admission rather than brittle fixed
  whole-wave sequencing; exact random weighting remains intentionally
  unspecified.

## Canonical presentation and palette

Level 35 uses the canonical Level 3 definition, shape row 2, Board 2, and
cycle-2 palette resolution. No Level-35-specific geometry, projection,
calibration, model frame, lane, entity, or ExitZoom constants were introduced.

## Typed Tanker cargo

Valid cargo is exactly two homogeneous Flipper identities or exactly two
homogeneous Fuseball identities. Pulsar and mixed cargo are excluded. The
existing owned identity, child ordinal, cargo lifecycle, release,
materialization, re-entry, reconstruction, destruction, stillborn handling,
Super Zapper, and terminal resolution paths remain intact.

## Progression and validator

Level 34 naturally progresses through ExitZoom to Level 35 Approach and Playing.
Direct startup supports `--start-level 35` and `--level 35`. Level 35 is
terminal and Level 36+ remains unsupported. `LevelPolicyValidator` recognizes
and validates the final configuration and boundary.

## Durable documentation changes

- `TEMPEST-DEVELOPMENT-NOTES.md`: accepted Levels 1-35, Level 35 manual
  acceptance, configuration, cargo, tuning, presentation, and terminal boundary.
- `TEMPEST-BEHAVIOR-SPEC.md`: accepted Level 35 behavior and evidence
  classifications.
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`: future boundary moved narrowly
  from Level 35+ to Level 36+.

## Fresh final validation

- **PASS** — 50 focused Level 35/34/validator/startup tests.
- **PASS** — 5 protected Levels 1-16 campaign profile tests.
- **PASS** — protected Level 17-origin playback:
  `2609/2609`, `RecordingCompleted`, 0 remaining frames.
  Final telemetry: Level 18 `PlayerDying`, score 8175, lives 8.
- **PASS** — complete solution suite: 2329 passed, 0 failed, 0 skipped.
- **PASS** — fresh clean non-incremental Release build:
  0 warnings, 0 errors.
- **PASS** — `git diff --check`.
- No interactive game, MAME, protected recording visual inspection, protected
  recording modification, or protected profile modification was performed.

## Protected assets and exclusions

No ROM, MAME, TEMP, UserData, screenshot, video, private scratchpad, backup,
protected recording, protected profile, `.cursor/mcp.json`, cache, build
output, or workspace-normalization report is intended for the production
milestone.

The pre-existing `.gitignore` modification remains excluded unless
independently justified.

## Staging and production disposition

The final closeout report is added in pre-commit factual state. Git staging
and commit details, immutable production commit SHA, push result, independent
remote verification, and remaining local exclusions are to be added only after
the staging and push steps complete.

## Production commit and push

- Production commit SHA:
  `bdc69e37ec6d43dc3d3532ca81803981f69da176`
- Production commit message:
  `Complete accepted Level 35 production`
- Push result: PASS;
  `master` was pushed successfully to `origin/master`.

## Independent remote verification

PASS through both fetched `origin/master` and read-only GitHub commit/file
verification. Remote `master` contains the production commit and Level 35
configuration/selector source. The remote selector preserves supply 27,
seven-unit envelope, no Spikers, Tanker/Pulsar/Fuseball maxima 2/3/5,
homogeneous Flipper/Fuseball cargo, canonical Level 3 presentation, cycle-2
palette, shared `EightAdvanceTurn` movement, 3.09375 speed, and no Pulsar or
mixed cargo.
