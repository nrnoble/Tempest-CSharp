# Level 32 Shared-Center Runtime Regression Correction

Date: 2026-12-03

**Status: correction implemented; automated validation PASS; Neal's manual
retest/acceptance PENDING.**

Supersedes:
- `2026-12-03-bounded-level32-implementation-report.md`
  - The claim of complete Level 16 Flipper/cargo reuse and sufficient
    runtime-readiness coverage. The candidate omitted its shared-center
    lane-angle metadata and could crash while drawing cargo.
- `../Process Audits/2026-12-03-level32-implementation-process-audit.md`
  - The implication that the original validation covered dynamic shared-center
    projection on Level 32.

Does not supersede:
- The original completed test/build results: they really passed, but did not
  exercise the failing Level 32 render state.
- Level 32 selector, composition uncertainty, speed translation, progression,
  unsupported Level 33 boundary, or pending manual acceptance.
- The accepted Level 16 shared-center implementation or earlier-level behavior.

## Request, authority, and starting state

Neal reported an unhandled `InvalidOperationException: An inward pivot ray did
not intersect its closed tube polygon.` after starting Level 32 with ten lives
and invincibility, and requested a fix and an explanation of recurring fixes.
The standalone completion token was confirmed before repository action.

Branch `master`, HEAD/upstream `origin/master`:
`63fedfd3969499399559e84aabeba1f227c2e113`. Index empty. Existing Level 32
candidate edits, instruction-file changes, Level 30/31 closeout changes, and
untracked records/material were preserved. No staging, commit, push, stash,
reset, interactive-game launch, or protected-asset modification.

Authority checked directly: current configuration, Level pivot implementation,
renderer, accepted Level 16 tests, the November 24 runtime investigation and
ROM-aligned implementation reports. The November 16 Level 7 crash report was
read as historical comparison, not authority to revive its mapped renderer.
No new ROM/P-code investigation was needed: this task restores an already
accepted dependency rather than inventing movement behavior.

## First incorrect assumption and exact mechanism

**Classification: candidate integration regression / incomplete configuration
reuse.** The Level 16 fix was not removed or broken.

Level 32 reused Level 16's points, pivot mode, and below-rim/cargo program,
but failed to copy `RomFlipperLaneAngles`. That nullable property defaulted to
null. `Level.TryGetRomSharedCenterAnglePath` consequently returned no ROM angle
path. `CalculateFlipperPivotEndpoints` then selected the generic spatial sweep
and polygon-boundary clamp instead of the accepted shared-center transform.

The Level 16 tube touches itself at a repeated central vertex. During a
cross-lobe pivot, a generic ray can point into the gap between its lobes and
have no forward polygon intersection. The explicit exception was therefore
correct for that invalid assumption; changing tolerances, catching it, or
fabricating an endpoint would not fix the cause.

`--invincible`, lives, GPU, Raylib/audio initialization, and projected depth
are not causes. The exception occurs in model-space endpoint geometry before
screen projection. No invincibility or gameplay timing changes were made.

## Fail-first reproduction

Extended the original Level 16 production regression to direct-start Level 32
with invincibility. Production Tanker release at lane 1 produces cargo moving
lane 0 -> 15, direction +1. Eighteen Flipper updates reach turn 144/180,
progress 0.8. The renderer's public `ProjectFlipperEndpoints` then threw the
exact user exception through Level.cs:789, Level.cs:673, and
VectorRenderer.cs:1543. Level 16 passed the same test.

This establishes a production-reachable matching failure, not the exact
unrecorded lane/progress from Neal's session. The supplied stack contains no
live actor fields.

An initial test extension also failed its missing-ROM-path assertions for
Level 32. The projection call was moved before metadata assertions so the
retained regression proves the actual runtime failure rather than only a
configuration symptom.

## Why this keeps recurring

1. **Same failed assumption can reappear in a different integration.**
   The historical Level 7 mapped-path report also identified an invalid
   polygon-clipping assumption, but in a different mapped geometry/consumer.
   The November 24 Level 16 investigation reproduced this exact shared-center
   mechanism; its subsequent accepted implementation added the metadata-based
   phase path. This Level 32 bug bypassed that existing correction.
2. **Behavior reuse was copied as individual fields, not checked as a complete
   dependency set.** Geometry and movement flags alone were incorrectly
   treated as sufficient; the angle metadata was essential.
3. **The previous regression was level-scoped.** Its tests instantiated only
   Level 16, so full-suite PASS could not protect a newly configured Level 32.
4. **Original Level 32 validation used proxies.** Static tube endpoint
   equivalence and successful cargo materialization do not prove a moving
   cargo glyph renders at intermediate pivot progress. Headless recordings
   validate simulation, not every render branch.

This was an omission in my Level 32 implementation and validation, not a
failure by Neal or evidence that the accepted fix itself repeatedly regressed.
The initial handoff overstated readiness by not extending the existing exact
crash contract to the reused level.

## Surgical correction and recurrence protection

- `src/Tempest.Game/Levels/LevelConfiguration.cs`: Level 32 now references
  `Level16Production.RomFlipperLaneAngles`, with a concise dependency comment.
  This restores the accepted PROJECT TRANSLATION: directed ROM-angle rotation
  at qualifying repeated vertices without polygon-boundary clamping.
- `tests/Tempest.Game.Tests/Level16RomFlipperTransitionTests.cs`: preserved
  Level 16 expectations and added the same all-lane/direction/progress and
  real cargo-projection contracts for every supported configuration sharing
  Level 16's canonical definition. Discovery is dynamic, so future canonical
  repetitions automatically run these contracts. Tests join the existing
  nonparallel rendering collection.
- `tests/Tempest.Game.Tests/Level16AtariPresentationTests.cs`: existing
  production draw-callback scenario now also runs on Level 32, exercising the
  Flipper glyph plus tube/player/entities without a graphics window.

No generic geometry, renderer, actor lifecycle, selector, timing, ledger,
recording, palette, or earlier-level production configuration was changed.
The canonical-definition discovery relies on the project's existing rule that
repeated shapes share their owner's definition; it does not claim protection
for future implementations that violate that rule.

## Validation

VSTest/xUnit v2, existing net9.0 repository toolchain, no restore/install.

| Check | Result |
|---|---|
| Before-fix metadata contracts | FAIL as intended: 2 Level 32 failures; 6 passes |
| Before-fix exact cargo projection | FAIL as intended: exact runtime exception on Level 32; Level 16 passed |
| Focused Level 16/32/31, repeated shape, campaign, recording/playback contracts | PASS: 292 tests |
| Final full solution suite, including dynamic shared-center discovery | PASS: 2,266 tests, 0 failures/skips |
| Fresh non-incremental Release rebuild | PASS: 0 warnings, 0 errors |
| `git diff --check` | PASS |

Commands:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --no-restore --filter 'FullyQualifiedName~Level16|FullyQualifiedName~Level32|FullyQualifiedName~Level31|FullyQualifiedName~Level19ProductionTests|FullyQualifiedName~Campaign|FullyQualifiedName~Recording|FullyQualifiedName~Playback' --blame-hang-timeout 2min --verbosity minimal
dotnet test TempestCSharp.slnx --no-restore --blame-hang-timeout 2min --verbosity minimal
dotnet build TempestCSharp.slnx -c Release --no-restore -t:Rebuild --verbosity minimal
git diff --check
```

Accepted campaign/recording contracts passed unchanged. Protected recordings
were not opened or regenerated. The earlier separate Level 17-origin playback
result remains historical; it was not rerun or claimed as a fresh check here.
Automated callback rendering establishes exception-free projected geometry,
not interactive visual/arcade acceptance.

## Manual handoff and final disposition

Neal should retest the exact failing command:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 32 --lives 10 --invincible
```

Confirm cargo transitions across both shared-center junctions no longer crash
and retain accepted Level 16 motion/presentation. Manual acceptance remains
pending; Level 32 remains a candidate; Levels 1-31 remain frozen; Level 33+
remains unsupported. Historical reports and accepted durable behavior documents
were not rewritten. Paired prompt/report are new corrective continuity records.
All changes remain unstaged; no commit or push.

TEMPEST-END-LEVEL32-RUNTIME-REGRESSION-FIX
