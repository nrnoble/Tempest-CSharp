# Promote Accepted Pulsar Behavior to Production Levels 17-32

## Executive summary

**Candidate implementation: PASS. Manual acceptance: PENDING. Live UI evidence:
BLOCKED.**

Promoted the accepted Level 200 Pulsar behavior family to production Levels
17-32 through a typed shared policy. The 120-cycle / 16-hazard / 104-safe
update calibration remains a project translation, not an arcade-exact timing
claim. Per-level enemy supply, selector limits, Tanker cargo, Spike state,
movement programs, and progression identity remain intact. Levels 33+ are
unchanged.

The bounded live-UI attempt did not produce a verified production-level
framebuffer. Integrated-terminal input became ambiguous while using Computer
Use, so I stopped rather than risk manipulating another running user session.
Neal's gameplay acceptance remains outstanding.

## Starting state and authority

- Branch: `master`, tracking `origin/master`.
- Starting HEAD: `153f362fc46d66b072dd5ee564416c482fd39eb9`.
- The working tree was already dirty, including `.gitignore`, `.cursor/`,
  screenshots, and unrelated AI-Logs. Those files were preserved and not
  staged.
- The accepted Level 200 behavior and 120/16/104 working calibration remain
  the source for this candidate promotion. The timing is retained as a project
  calibration, not reclassified as ROM-backed or arcade-exact.
- Scope was production Levels 17-32 plus the existing Level 200 diagnostic.
  Levels 1-16 and 33+ remain unchanged.

## Implementation

- Added a typed shared Pulsar behavior configuration for the 120/16/104
  fixed-step cycle, two-update warning-color phases, safe-cycle-start
  materialization, and lane-flip initiation blocking during the hazard.
- Applied the policy only to production Levels 17-32 and diagnostic Level 200.
  Existing level-specific movement, ordinary-wave selectors, species bounds,
  active-slot admission, and Tanker cargo policy remain authoritative.
- Kept a Pulsar selected during the unsafe interval as a pending type while
  its original ledger identity remains unresolved. Pending Pulsars count
  toward the relevant selection limit; the identity is committed only when
  materialized.
- Routed the shared audio preparation, glyph/warning presentation,
  destructive eligibility, collision handling, and safe-boundary admission
  through the behavior policy.
- Added a table-driven regression snapshot covering all Levels 17-32:
  ordinary supply, physical slot envelope, species minima/maxima, Tanker cargo
  type(s), starting Spike raw height, movement identifiers, Flipper selection
  eligibility, and per-level ROM-wave-policy ownership. Effective starting
  Spike heights are checked as well.
- Updated the Level 18 reconstruction test to advance one simulation update
  after reconstruction before invoking the factory, allowing the safe-start
  latch to be established through the normal update path.
- Updated durable behavior and development notes with candidate status,
  acceptance boundaries, and the unchanged/deferred Levels 33+ boundary.

## Files changed for this task

- `src/Tempest.Game/Gameplay/Pulsar.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Rendering/PulsarPresentationPolicy.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/PulsarBehaviorProductionTests.cs`
- `tests/Tempest.Game.Tests/Level18ProductionTests.cs`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`

Prompt: `AI-Logs/Prompts/2026-12-10-promote-accepted-pulsar-behavior-production-levels17-32-prompt.md`

## Validation

- **PASS** — focused Pulsar promotion and wave-preservation tests: 28/28.
- **PASS** — Levels 17-32 production regression suites: 224/224.
- **PASS** — complete solution test suite: 2695/2695.
- **PASS** — SoundTouch preparation plus accepted Levels 1-16 campaign
  profile regressions: 11/11. This includes the immutable recording checkpoint
  and final-telemetry comparison.
- **PASS** — non-incremental Release build: zero warnings, zero errors.
- **PASS** — `git diff --check`. The new untracked regression test also has no
  trailing-whitespace matches.
- No recording or profile was regenerated or modified.

## Live UI and manual acceptance

- **BLOCKED** — Computer Use did not produce a verified Level 17 or later
  project-game framebuffer. The integrated-terminal text action was
  incomplete/ambiguous, and the visible terminal did not establish that the
  requested production-level session was running. I stopped without further
  UI actions; no visual evidence or manual gameplay acceptance is claimed.
- **PENDING** — Neal should manually assess the destructive pulse, warning
  colors, glyph restoration, movement, collision, and presentation on a first
  level, a later Pulsar-capable level, and the Level 32 boundary. Level 200 is
  available as the accepted comparison reference.

Suggested launch commands:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 17 --lives 20
dotnet run --project src\Tempest.Game -- --start-level 24 --lives 20
dotnet run --project src\Tempest.Game -- --start-level 32 --lives 20
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20
```

## Remaining work and Git disposition

- **Final closeout status:** Neal subsequently manually play-tested the
  production Levels 17-32 promotion and reported `manual play is OK`.
  Manual acceptance is therefore PASS.
- Levels 33+ remain unchanged/deferred. This report's candidate findings are
  retained as historical implementation evidence; the final accepted state is
  recorded in this closeout.
- Git staging, commit, and push remain governed by the separate 2026-12-10
  final closeout task.
