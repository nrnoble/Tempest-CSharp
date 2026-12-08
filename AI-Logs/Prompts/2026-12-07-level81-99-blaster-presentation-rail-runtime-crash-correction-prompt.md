# Tempest Levels 81–99 Blaster Presentation-Rail Runtime Crash Correction

## FAIL-CLOSED PRECHECK

Read this entire substantive task before any project or repository action.

Verify exactly one valid standalone `TEMPEST-END-...` completion token appears on a line by itself and satisfies the current `.github/copilot-instructions.md`.

If the preflight fails, STOP before project or repository action.

Read and follow the current local `.github/copilot-instructions.md`, especially its correction/bugfix, fundamental-cause, frozen-compatibility, validation, reporting, protected-asset, and repository-safety requirements.

# Task class

**BOUNDED CORRECTION / BUGFIX.**

Correct the deterministic Levels 81–99 Blaster presentation-rail runtime crash.

Do not stage, commit, or push.

Do not launch interactive Tempest.

Manual runtime verification remains Neal's responsibility after automated validation.

# Current state

Levels 1–80 are the accepted frozen production zone.

Levels 81–99 remain an uncommitted candidate with manual acceptance pending.

The candidate received a prior bounded enemy-admission correction. That correction addressed ordinary enemy hatching, late-level selector dispatch, Tanker cargo-vector dispatch, and three-Tanker admission.

That correction did not establish visible renderer viability because it did not launch the interactive game.

Do not assume the current failure is related to the prior enemy-admission failure merely because both affect the same candidate range.

# Exact manual runtime failure

Neal directly launched:

`dotnet run --project src\Tempest.Game -- --start-level 81 --invincible`

and:

`dotnet run --project src\Tempest.Game -- --start-level 99 --invincible`

Both launches initialized the display, graphics, audio, and game resources, then failed during the player-rendering path with:

`System.InvalidOperationException: The Blaster rim edge has no determinable interior side from its presentation rails.`

Reported stack:

- `Tempest.Game.Rendering.VectorRenderer.GetOutwardBlasterClawOffset(...)`
- `VectorRenderer.cs`, line 1733 in Neal's current worktree
- `Tempest.Game.Rendering.VectorRenderer.DrawPlayer(...)`
- `VectorRenderer.cs`, line 1676
- `Tempest.Game.Rendering.VectorRenderer.DrawPlayer(...)`
- `VectorRenderer.cs`, line 1654
- `Tempest.Game.Rendering.VectorRenderer.Draw(...)`
- `VectorRenderer.cs`, line 739
- `Program.Main`
- `Program.cs`, line 643

The same rendering exception occurs on direct Level 81 and direct Level 99 startup.

Treat this as a deterministic, blocking regression in the uncommitted Levels 81–99 candidate.

# Objective

Identify the first incorrect assumption or integration decision that causes the Blaster rim edge to have no determinable interior side on Levels 81–99.

Fix the smallest safe architectural layer so:

- direct Level 81 renders without this exception;
- direct Level 99 renders without this exception;
- Blaster claw orientation remains correct;
- canonical repeated shapes use their established effective presentation geometry;
- Level 99 uses its selected canonical tube correctly;
- accepted Levels 1–80 remain unchanged.

Do not merely catch, suppress, or bypass the exception.

Do not select an arbitrary fallback direction unless authoritative existing geometry/presentation semantics prove that direction is always correct.

# Required authority and freshness

Inspect current source and the latest relevant reports before acting.

Current historical/corrective records include:

- `AI-Logs/Reports/2026-12-07-level81-99-final-combined-production-implementation-report.md`
- `AI-Logs/Reports/2026-12-07-level81-99-enemy-admission-runtime-correction-report.md`

Apply current freshness rules.

The enemy-admission report supersedes the earlier candidate report only for the specific runtime/admission findings it names. It does not establish that the current presentation-rail failure is fixed or that Levels 81–99 are playable.

Inspect later corrective records if any exist locally.

# Reproduce before fixing

Create the smallest safe automated reproduction of the actual production renderer failure before changing production behavior.

The reproduction must exercise the relevant production path sufficiently to establish the failure mechanism.

At minimum reproduce:

- displayed Level 81 with its effective canonical shape/presentation;
- displayed Level 99 with a deterministic selected canonical tube that reaches the failing condition.

If the problem affects a broader set of Levels 81–99 or repeated canonical shapes, characterize the exact affected set through bounded automated probes.

Do not launch the interactive game.

Do not claim reproduction from a helper-only test if the failure depends on production presentation dispatch.

# Fundamental-cause investigation

Trace the values consumed by:

`GetOutwardBlasterClawOffset(IReadOnlyList<Vector2> points, Vector2 nearStart, Vector2 nearEnd, Vector2 currentOffset)`

or the current equivalent method if line numbers have shifted.

Determine:

1. which `points` collection reaches the method;
2. whether those points are model geometry, projected geometry, presentation rails, or another representation;
3. how `nearStart` and `nearEnd` are selected;
4. what `currentOffset` represents;
5. how the method determines the interior side;
6. which expected non-collinearity/orientation condition is absent;
7. whether the inputs are degenerate, collinear, duplicated, reordered, mismatched, or from the wrong coordinate/frame domain;
8. whether the wrong canonical shape identity or displayed-level identity is used;
9. whether Levels 81–99 fail to reuse the complete accepted presentation metadata of their canonical Levels 1–16 shapes;
10. whether visible-wireframe restoration at Level 81 accidentally changes which rails are used for Blaster orientation;
11. whether palette or wireframe visibility is incorrectly coupled to geometry selection;
12. whether Level 99's independently selected tube identity is correctly propagated to player rendering.

Identify the earliest incorrect assumption rather than patching the final exception site.

# Canonical repeated-shape requirement

Levels 81–96 repeat the canonical Levels 1–16 shapes.

Levels 97 and 98 repeat the Level 81/82 canonical positions.

Level 99 independently selects one of the canonical tube shapes.

The correction must preserve the project rule that repeated shapes reuse effective production presentation, including:

- model geometry;
- projection/calibration;
- tube screen-space output;
- entity screen-space output;
- lane/player presentation dispatch;
- Blaster orientation metadata or derived geometry.

Shape-dependent rendering must key from the canonical shape identity/ROM shape row where required, not the first displayed-level owner and not an unrelated effective gameplay-parameter identity.

Do not create a Levels 81–99-only claw-orientation constant if canonical reuse can provide the established result.

# Level 99 identity separation

Preserve the accepted candidate separation:

1. displayed level = 99;
2. selected gameplay/configuration identity = 81–96 under Neal's current project decision;
3. selected canonical tube identity = one of the 16 canonical shapes.

The Blaster presentation must use the selected canonical tube/presentation identity, not the hidden gameplay/configuration identity unless existing verified architecture expressly requires otherwise.

Do not alter the Level 99 pool, repeated-wave lifecycle, deterministic randomness, progression, score/lives carry, or Super Zapper behavior in this correction.

# Visible-wireframe boundary

Levels 65–80 retain ordinary-wireframe suppression.

Levels 81–99 restore the ordinary visible tube.

Rendering visibility must remain independent from the geometric information needed to orient and draw the Blaster.

If the crash occurs because the correction/candidate derives orientation from only visibly emitted rails, separate visibility from orientation geometry at the smallest maintainable layer.

Do not make player orientation depend on whether ordinary tube vectors happen to be drawn.

Do not change the accepted Levels 65–80 invisible-tube presentation.

# Correctness requirements

The correction must establish a deterministic outward Blaster claw orientation from valid existing presentation/model information.

The fix must not:

- invert the Blaster;
- place the claws into the tube interior;
- mirror the Blaster incorrectly;
- change player lane position;
- change spinner control;
- change collision geometry;
- change tube geometry;
- change projection or calibration;
- change enemy paths;
- change shape topology;
- hide the exception while leaving invalid geometry;
- silently return zero offset;
- silently select one side based only on whichever candidate appears first.

If the current method's invariant is invalid for a legitimate canonical shape, redesign only the narrow orientation calculation or its inputs. Preserve the established visual result for accepted shapes.

# Scope exclusions

Do not fix or investigate the following separate findings unless one is directly proven to be the cause of this renderer crash:

- effective late-level Tanker speed falling back to 1.75;
- six-versus-seven physical-slot interpretation;
- shared Fuseball/cargo re-entry factory reachability;
- deferred Flipper flip timing;
- deferred Pulsar pulse timing;
- enemy composition tuning;
- palette fidelity;
- Level 99 parameter-pool policy;
- audio;
- unrelated presentation polish.

If source inspection shows a direct causal relationship to this exception, explain that evidence before expanding scope.

Otherwise preserve these matters as separate follow-up work.

# Tests: mechanism

Add focused tests for the first incorrect mechanism.

Test the actual invariant required to determine the Blaster's outward side, including:

- valid orientation for every canonical tube shape;
- the exact canonical shape that fails at direct Level 81;
- deterministic selected Level 99 shapes;
- nonzero, finite, geometrically valid claw offset;
- correct sign/side relative to the tube interior;
- no dependence on ordinary-wireframe visibility;
- stable behavior under the existing projection/presentation modes relevant to normal gameplay.

Avoid brittle assertions tied only to private helper implementation.

Assert the semantic result.

# Tests: production renderer path

Add production-path coverage that reaches player rendering for:

- direct Level 81;
- direct Level 82;
- direct Level 97;
- direct Level 98;
- direct Level 99;
- all canonical shapes available to Level 99, using deterministic selection seams.

The automated test must fail if the production renderer throws the reported exception.

Where feasible, exercise at least one complete normal frame/render-command generation path rather than calling only the final helper.

Do not require a physical graphics window when the project already has a render-command or injected draw-line seam suitable for headless testing.

If no such safe seam exists, add the smallest development-only seam needed to test the production geometry/orientation mechanism without launching the interactive game.

# Tests: frozen behavior

Protect accepted Levels 1–80.

At minimum verify:

- corresponding canonical Levels 1–16 keep their established Blaster orientation;
- repeated accepted shapes before Level 81 remain unchanged;
- Levels 65–80 invisible tubes still orient/draw the Blaster correctly;
- no accepted presentation-equivalence test changes unexpectedly;
- no accepted deterministic recording/profile mismatch occurs.

Do not rewrite accepted tests to fit a changed earlier-level result.

# Runtime smoke coverage

The prior candidate validation missed both an enemy-hatching crash and this player-rendering crash.

Add a bounded late-level runtime smoke contract that covers both simulation and presentation integration for every displayed Level 81–99.

For each displayed level, the contract should:

- build/install the real production level;
- advance enough production simulation for ordinary enemies to hatch;
- exercise Tanker/cargo paths under the existing fixed-seed coverage where applicable;
- execute the relevant player/tube rendering path for multiple bounded frames or state points;
- fail on any unhandled exception;
- verify the player and ordinary gameplay can coexist in the live candidate.

Keep the test bounded and deterministic.

Do not claim this replaces Neal's manual play testing.

# Validation order

Use the smallest useful ladder and stop on regression:

1. exact pre-fix renderer crash reproduction;
2. mechanism/orientation tests;
3. production rendering tests for 81 and 99;
4. all-canonical-shape Level 99 rendering coverage;
5. bounded Levels 81–99 simulation-plus-presentation smoke coverage;
6. Levels 65–80 invisible-tube/Blaster regression;
7. repeated-shape effective-presentation regressions;
8. accepted Levels 1–16 campaign profile/recording gate;
9. other directly affected renderer/presentation tests;
10. full solution suite;
11. fresh non-incremental Release build;
12. `git diff --check`.

All commands must be bounded under current project policy.

Canceled, blocked, timed-out, stalled, or incomplete validation is not a pass.

Do not weaken security or retry blocked artifacts through equivalent routes.

# Manual handoff

Do not launch Tempest.

After successful automated validation, give Neal these direct manual checks:

`dotnet run --project src\Tempest.Game -- --start-level 81 --invincible`

`dotnet run --project src\Tempest.Game -- --start-level 99 --invincible`

Also provide Level 97 and 98 commands if they exercise meaningfully distinct alias/presentation paths.

Ask Neal to verify:

- no startup/rendering exception;
- Blaster appears on the proper side of the rim;
- Blaster claws point outward appropriately;
- spinner movement remains correct;
- tube/player alignment remains correct;
- Level 81 visible tube is correct;
- Level 99 selected tubes render correctly across repeated waves;
- ordinary enemies hatch and gameplay continues.

Manual acceptance remains PENDING until Neal reports the result.

# Required records

Save the prompt at:

`AI-Logs/Prompts/2026-12-07-level81-99-blaster-presentation-rail-runtime-crash-correction-prompt.md`

Create the report at:

`AI-Logs/Reports/2026-12-07-level81-99-blaster-presentation-rail-runtime-crash-correction-report.md`

The corrective report must include near the top:

**Supersedes:**

- the Levels 81–99 implementation report's claim that automated validation established a manually testable candidate, for the specific Blaster-rendering runtime path;
- any later report statement directly contradicted by Neal's deterministic Level 81/99 renderer crash.

**Does not supersede:**

- historical automated results;
- the corrected enemy-admission findings;
- Level 99's current 81–96 parameter-pool project decision;
- deferred timing issues;
- unrelated separate findings.

The report must record:

- exact manual exception and stack;
- pre-fix automated reproduction;
- first incorrect assumption;
- affected levels/shapes;
- architecture of the correction;
- why the correction is not an exception suppression/fallback;
- changed files;
- tests added;
- exact validation results;
- frozen-level evidence;
- recording/profile results;
- any failed/intermediate attempts;
- unresolved separate findings;
- manual commands;
- manual acceptance PENDING;
- final Git/worktree state;
- no staging, commit, or push.

# Git scope

Correction and automated validation only.

Do not stage, commit, or push.

Preserve unrelated worktree files and all protected assets.

# Stop conditions

Stop when:

1. the exact player-rendering exception is reproduced automatically;
2. the first incorrect presentation/geometry assumption is identified;
3. the smallest safe correction is implemented;
4. direct Levels 81 and 99 no longer throw under production-path automated coverage;
5. canonical-shape Blaster orientation is mechanically valid;
6. Level 99 uses its selected canonical tube for player presentation;
7. Levels 65–80 invisible-tube behavior remains unchanged;
8. Levels 1–80 remain frozen-compatible;
9. bounded Levels 81–99 simulation-plus-presentation smoke coverage passes;
10. required validation completes;
11. paired corrective records are complete;
12. the candidate is ready for Neal's manual retest.

Do not address the separate Tanker-speed, slot-capacity, cargo-re-entry, or deferred timing work.

Do not commit or push.

TEMPEST-END-LEVEL81-99-BLASTER-PRESENTATION-RAIL-RUNTIME-CRASH-CORRECTION-COMPLETE