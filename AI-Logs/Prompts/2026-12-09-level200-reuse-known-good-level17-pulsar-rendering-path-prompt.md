# Level 200 Reuse of Known-Good Level 17 Pulsar Rendering Path

## FAIL-CLOSED PRECHECK

Read this entire task before taking any project or repository action.

Verify exactly one valid standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current `.github/copilot-instructions.md`.

If the token check fails, STOP before any project or repository action.

Read and follow all current local project instructions.

# Task class

**BOUNDED LEVEL-200-ONLY REGRESSION CORRECTION USING THE CURRENT WORKING LEVEL 17 IMPLEMENTATION AS THE ENGINEERING REFERENCE.**

Stop extending speculative Level 200 rendering abstractions.

The current production Level 17 Pulsar rendering visibly works:

- unsafe Pulsar lanes render pulse-colored longitudinal boundaries;
- the affected lane's near/top outer-rim connector disappears during the destructive pulse;
- ordinary presentation returns afterward.

Level 200 must reuse the proven current Level 17 rendering mechanism rather than maintain another independently invented implementation.

Do not change production Level 17.

Do not change production Levels 1–99.

Do not stage, commit, or push.

Do not launch interactive Tempest or MAME.

# Manual evidence and current conclusion

Neal manually tested all recent Level 200 candidates.

Despite successive reports claiming that Level 200:

- submitted white overlay lines;
- submitted those lines after other rail passes;
- resolved authoritative white tube primitives;
- suppressed the outer rim connector;

the actual game still showed:

- no white Pulsar lane boundaries;
- no visible white/green flicker;
- no missing near/top rim connector;
- no visible unsafe-lane presentation change.

Therefore the recent Level 200-specific headless abstractions and submission assertions have not identified the real runtime rendering difference.

Do not add another Level 200 rendering model.

Do not add another overlay-order guess.

Do not add another primitive-resolution abstraction before tracing the known-good Level 17 path.

# Known-good reference

Use the **current local production Level 17 implementation and runtime path** as the primary engineering reference.

Do not rely only on historical reports.

Inspect the current source and determine exactly how a real production Level 17 Pulsar causes:

1. both full-depth longitudinal boundaries of the affected lane to use the pulse presentation color;
2. the near/top outer-rim connector spanning that lane to be omitted;
3. ordinary rails and the rim connector to return when the pulse ends.

The historical Pulsar implementation record may be consulted for intended behavior, but current source and the actual Level 17 code path are authoritative for this correction.

# First requirement: prove the current Level 17 path

Before modifying source, trace the complete current Level 17 rendering path from runtime state to draw calls.

Record:

- how the renderer identifies that the current level is production Level 17;
- how the renderer receives Pulsar state;
- how shared pulse state reaches the renderer;
- how a Pulsar lane is judged visually pulsing;
- any height threshold;
- any movement-state/flip-state eligibility;
- how the two lane boundaries are selected;
- where their pulse color is resolved;
- where the near/top rim connector is skipped;
- which draw method actually emits those visible vectors;
- whether Level 17 uses `DrawTube`, `DrawPulsingLaneBoundaries`, `Edge.Draw`, another callback, or a combination;
- the exact ordering of the working calls;
- whether any production-only flag, configuration identity, reference comparison, palette index, effective gameplay level, or mode gate excludes Level 200.

Do not describe what the code theoretically should do.

Identify the actual working Level 17 branch and all conditions that must be true for it to execute.

# Second requirement: compare Level 17 and Level 200 runtime inputs

At the same semantic destructive-pulse point, compare the actual renderer-visible inputs for:

## Production Level 17

- displayed level;
- development-only state;
- level configuration identity;
- effective gameplay level;
- palette index;
- board/tube identity;
- global pulse state;
- visual pulse state;
- Pulsar count;
- Pulsar state;
- Pulsar edge/lane;
- Pulsar height;
- Pulsar flip/pause/settled state;
- player/Blaster edge;
- any `hasPulsar`, `pulsing`, eligible-lane, or equivalent collections;
- path selected by `VectorRenderer`.

## Level 200

Capture the same values.

Produce a concise comparison table in the report.

The goal is to find the **first real divergence** that prevents Level 200 from using the working Level 17 behavior.

# Treat the current manual evidence as a failed regression gate

Do not accept another result merely because:

- a policy returns white;
- a resolved primitive reports white;
- a white line callback was invoked;
- a render test counted two white submissions;
- a rim primitive reports suppressed.

Those abstractions have repeatedly failed to predict the visible game.

The implementation must make Level 200 enter or reuse the same proven rendering path as current Level 17.

# Required correction strategy

After identifying the first divergence, make the smallest correction that lets Level 200 use the existing working production Level 17 Pulsar rendering behavior.

Preferred strategy:

- Level 200 supplies the same renderer-facing Pulsar presentation inputs as Level 17;
- Level 200 reuses the same lane-boundary coloring and near/top rim suppression code;
- only timing, diagnostic color choice, and Level-200-specific behavior remain externally configurable where already required.

Do not duplicate the working Level 17 logic into a second implementation.

Do not create `Level200DrawTube`, another primitive resolver, or another independent overlay policy.

Refactor a narrow shared helper only if necessary to let Level 17 and Level 200 call the same code.

Production Level 17 output must remain byte-for-byte or behaviorally unchanged at that shared seam.

# Existing Level 200 experimental paths

Audit the recent Level 200-only rendering experiments, including:

- `PulsarPresentationPolicy`;
- `ResolveLanePulseColor`;
- Level 200-specific `ResolveTubePrimitives`;
- `ResolvedTubePrimitive`;
- `TubePrimitiveKind`;
- the Level 200 bypass in `DrawPulsingLaneBoundaries`;
- unsafe-lane boundary and rim suppression sets;
- any special Level 200 draw ordering.

Determine which of these now diverts Level 200 away from the proven Level 17 path.

Remove or bypass obsolete Level 200-specific rendering logic when it is superseded by direct reuse of the working path.

Do not retain competing Level 200 mechanisms that can mask or override the shared path.

Preserve unrelated headless/testing infrastructure only if it still represents real rendering behavior.

The report must list which experimental mechanisms were:

- removed;
- simplified;
- retained;
- no longer authoritative.

# Diagnostic presentation for this correction

Keep the manual A/B target simple.

For Level 200 during the destructive pulse:

- use the existing Level 17 working unsafe-lane rendering path;
- force the affected lane boundaries to solid white;
- suppress the near/top rim connector;
- do not restore white/green alternation yet.

This isolates whether Level 200 is finally using the real working path.

At pulse end:

- ordinary lane colors return;
- near/top rim connector returns.

# Preserve current Level 200 behavior

Do not change:

- 72-update candidate cycle;
- 16-update candidate hazard;
- 56-update safe interval;
- audio rate 1.0;
- one complete audio pulse;
- yellow safe Pulsar glyph;
- white destructive Pulsar glyph;
- full deformation peak on hazard update 0;
- peak held for complete hazard;
- continued Pulsar movement;
- first complete safe cycle before first pulse;
- settled Pulsar no-new-flip rule during hazard;
- mid-flip non-destructibility;
- 25 Pulsar identities;
- MaximumPulsars = 3;
- Pulsar-only death/reconstruction;
- record/playback metadata and restoration.

# Preserve Level 17 exactly

Before editing, capture focused Level 17 tests or renderer results that characterize the currently working behavior.

After editing, verify those results remain unchanged.

Do not alter:

- Level 17 pulse timing;
- Level 17 Pulsar color;
- Level 17 rail color phase;
- Level 17 rim suppression;
- Level 17 movement;
- Level 17 collision;
- Level 17 audio;
- Level 17 rendering order.

Level 17 is the reference, not the target of correction.

# Required tests: actual shared path

Tests must prove that Level 17 and Level 200 invoke the same authoritative Pulsar lane-presentation function/path for:

- lane-boundary pulse rendering;
- near/top rim connector suppression.

Do not test two separate implementations that happen to return the same colors.

Add an observable shared seam only if necessary.

The test should establish shared code ownership, not merely equal output constants.

# Required tests: Level 17 unchanged

For production Level 17:

- existing pulse-colored boundaries remain;
- near/top rim connector disappears under existing eligibility;
- connector returns afterward;
- current production pulse color sequence remains unchanged;
- no Level 200 solid-white override leaks into Level 17.

# Required tests: Level 200 reuse

For Level 200:

- same shared working lane-presentation path is selected;
- eligible settled Pulsar lane gets both white longitudinal boundaries;
- near/top rim connector is omitted;
- first safe update restores ordinary rails and connector;
- mid-flip Pulsar remains ordinary-rendered and non-destructive;
- unrelated lanes remain unchanged.

# Required test: first divergence regression

Add one focused regression test for the exact condition that previously excluded or diverted Level 200.

The test name and assertion should describe the real bug, such as:

- Level 200 must populate the shared visually pulsing lane set;
- Level 200 must not bypass the production Pulsar rail/rim path;
- Level 200 development identity must not disable shared Pulsar rendering;
- or the actual condition discovered.

Do not name the test before identifying the real divergence.

# Runtime state instrumentation

If necessary, add a bounded DEVELOPMENT-ONLY diagnostic capture used only by tests that records:

- whether the shared Level 17 Pulsar presentation path was selected;
- eligible Pulsar lanes;
- selected longitudinal boundaries;
- suppressed near/top rim connectors.

Do not log every interactive frame.

Do not add another synthetic rendering model.

# Recording and playback

Preserve the fixed Level 200 round trip.

Visible playback must select the same shared Level 17 rendering path as live Level 200.

Headless playback must preserve the same semantic state.

Do not change the recording schema.

Do not overwrite Neal's recordings.

# MAME evidence scope

The previously authorized image `lvl17-frame_1409.png` remains valid visual evidence.

Do not inspect unrelated images.

The working production Level 17 C# implementation is the primary engineering reference for this correction.

MAME establishes the visible target; Level 17 establishes the already-working C# route to that target.

# Validation

Run bounded validation:

1. current Level 17 rendering-path trace;
2. Level 17 versus Level 200 renderer-input comparison;
3. first-divergence reproduction;
4. shared-path ownership tests;
5. Level 17 unchanged tests;
6. Level 200 shared-path tests;
7. rim suppression and safe restoration tests;
8. mid-flip exclusion tests;
9. Level 200 timing/deformation preservation;
10. recording/visible-playback/headless-playback regression;
11. affected renderer regression;
12. frozen production Levels 1–99 regression selection;
13. full solution test suite;
14. fresh non-incremental Release build;
15. `git diff --check`.

# Manual handoff

Do not launch Tempest.

Provide:

`dotnet run --project src/Tempest.Game -- --start-level 17 --lives 20`

and:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

Also provide Level 200 recording and playback commands.

Ask Neal to compare the same visible behavior:

## Level 17 known-good reference

- pulse-colored lane boundaries appear;
- affected near/top rim connector disappears.

## Level 200 correction candidate

- both unsafe lane boundaries become solid white;
- affected near/top rim connector disappears;
- safe state restores both;
- unrelated lanes stay ordinary.

Do not ask Neal to evaluate white/green alternation yet.

# Required records

Save:

`AI-Logs/Prompts/2026-12-09-level200-reuse-known-good-level17-pulsar-rendering-path-prompt.md`

Create:

`AI-Logs/Reports/2026-12-09-level200-reuse-known-good-level17-pulsar-rendering-path-report.md`

The report must include:

- exact latest manual failure;
- current Level 17 rendering-path trace;
- Level 17 versus Level 200 input comparison;
- first real divergence;
- why prior Level 200 test abstractions were misleading;
- exact shared-path correction;
- obsolete experimental code removed or bypassed;
- proof Level 17 output was unchanged;
- source and test files changed;
- validation results;
- manual commands;
- manual acceptance PENDING;
- white/green restoration deferred;
- no staging, commit, or push.

# Git scope

Small rendering-path correction, tests, and paired AI records only.

Do not stage, commit, or push.

Preserve unrelated worktree changes.

# Stop conditions

Stop when:

1. current production Level 17's actually working rendering path is identified;
2. Level 17 and Level 200 runtime renderer inputs are compared;
3. the first real divergence is established;
4. Level 200 reuses the same authoritative Level 17 lane-boundary and rim-suppression path;
5. competing Level 200 experimental rendering mechanisms are removed or bypassed;
6. Level 17 remains unchanged;
7. Level 200 solid-white rails and rim suppression are routed through the shared path;
8. timing, deformation, audio, movement, and recording/playback remain intact;
9. production Levels 1–99 remain unchanged;
10. required validation passes;
11. paired records are complete;
12. Neal receives comparison commands.

Do not add another speculative renderer abstraction.

Do not restore white/green alternation yet.

Do not change production Level 17.

Do not commit or push.

TEMPEST-END-LEVEL200-REUSE-KNOWN-GOOD-LEVEL17-PULSAR-RENDERING-PATH-COMPLETE