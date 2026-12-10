# Very Small Level 17 vs. Level 200 IsPulsingLane Live-UI Investigation

## FAIL-CLOSED PRECHECK

Read this entire substantive task before any project or repository action.

Verify exactly one valid standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current `.github/copilot-instructions.md`.

If the check fails, STOP.

Read and follow the current local project instructions.

# Task class

**VERY SMALL READ-ONLY / OBSERVABILITY INVESTIGATION.**

Do not modify Pulsar gameplay or rendering.

Do not change:

- pulse timing;
- height thresholds;
- lane eligibility;
- rendering;
- colors;
- rim suppression;
- deformation;
- movement;
- collision;
- audio;
- recording/playback metadata.

The existing DEVELOPMENT-ONLY live exact-tick capture seam may be used and minimally instrumented if required.

Do not stage, commit, or push.

# Purpose

The preceding live-UI investigation successfully established that VSC can:

- launch the real Raylib UI under bounds;
- verify the exact executable;
- capture the final Raylib framebuffer;
- inspect generated screenshots;
- correlate screenshots with bounded runtime state.

Use that capability now to answer one narrow question:

> What does the real visible renderer produce on the first actual tick where the current `IsPulsingLane` predicate is TRUE?

Do this first for known-good production Level 17.

Only after the observation method visibly proves the known-good Level 17 result should the identical process be used for Level 200.

# Important correction to the previous interpretation

Do not assume Pulsar lane-pulse rendering requires:

`Height >= Level.Depth`

or:

outer-rim settlement.

The current known-good Level 17 rendering path and historical accepted behavior use a lane-pulsing condition associated with the shared pulse state and Pulsar lane eligibility, including the historical `Height > 16` rule.

A Pulsar can be fully associated with a lane while still below the outer rim.

Do not conflate:

- lane association / settled-on-lane state;
- outer-rim arrival.

This investigation must observe the current predicate literally rather than substituting a height interpretation.

# Phase 1: trace the exact current predicate

Before launching:

1. inspect current local `IsPulsingLane`;
2. record its exact conditions;
3. identify every state/value consumed;
4. identify any difference when called for Level 17 versus Level 200;
5. do not change it.

Report the actual current predicate in plain language.

Do not rely on previous reports if current source differs.

# Phase 2: find a real Level 17 TRUE tick automatically

Do not guess a tick such as 280.

Run production Level 17 through the real simulation under a bounded DEVELOPMENT-ONLY observation.

Find the **first actual simulation tick** satisfying:

`IsPulsingLane(any lane) == true`

Record:

- tick;
- lane;
- displayed level;
- effective gameplay/presentation level;
- `Pulsing`;
- pulse phase;
- Pulsar identity;
- Pulsar edge;
- Pulsar height;
- Pulsar state;
- flip/pause/settled classification;
- exact result of every relevant predicate component.

Use the current real Level 17 simulation.

Do not manipulate a Pulsar into an artificial state merely to satisfy the predicate.

# Phase 3: capture that exact Level 17 tick

Using the existing exact-tick final-framebuffer capture seam:

1. relaunch Level 17 deterministically so the same relevant state can be reached;
2. capture the exact predicate-TRUE tick;
3. exit automatically;
4. inspect the PNG.

The observation method is validated only if the screenshot visibly shows the known-good Level 17 behavior:

- destructive/pulse-colored longitudinal Pulsar-lane boundaries;
- affected near/top rim connector suppressed.

If those are not visible:

STOP the Level 200 comparison.

Determine why the Level 17 capture does not match Neal's known-good visible gameplay.

Do not proceed to another renderer hypothesis.

# Determinism requirement

If repeated live Level 17 launches do not naturally reproduce the same tick because RNG differs, use the narrowest existing deterministic starting-seed or recording mechanism.

Do not modify gameplay behavior to force determinism.

If a short Level 17 recording is necessary:

- use the normal recording system;
- keep it under ignored diagnostic paths;
- do not overwrite Neal's existing recordings.

Record the seed and playback boundary used.

# Phase 4: find the first Level 200 TRUE tick

Only after Phase 3 visibly validates Level 17:

Run Level 200 using the current candidate:

`--start-level 200 --invincible --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

Find the first actual tick where:

`IsPulsingLane(any lane) == true`

Do not assume such a tick exists.

If no TRUE tick occurs during a sufficiently bounded run:

- report that directly;
- identify which exact predicate component prevents it;
- stop without changing code.

Bound the search sufficiently to cover:

- first Pulsar admission;
- first complete safe cycle;
- several subsequent 72-update cycles;
- Pulsar movement through a representative depth range.

Use a clear fixed maximum, for example enough simulation updates to cover multiple complete cycles and ordinary progression toward the rim, but do not run indefinitely.

# Phase 5: capture the Level 200 TRUE tick

If Level 200 reaches `IsPulsingLane == true`:

1. capture that exact real framebuffer;
2. inspect the PNG;
3. compare directly with the validated Level 17 TRUE screenshot.

Record:

- visible longitudinal boundary colors;
- presence/absence of near/top rim connector;
- Pulsar glyph color;
- Pulsar deformation;
- relevant lane index.

Do not substitute internal render state for visual evidence.

# Required decision tree

The report must classify the result into exactly one evidence-supported category.

## A. Level 17 TRUE visibly works; Level 200 never becomes TRUE

Then the defect is before rendering.

Identify the exact predicate component preventing Level 200 eligibility.

Do not implement a correction.

## B. Level 17 TRUE visibly works; Level 200 becomes TRUE but visible presentation does not change

Then the eligibility predicate is not the cause.

Identify the first renderer/runtime divergence after `IsPulsingLane`.

Do not implement a correction.

## C. Level 17 TRUE visibly works; Level 200 TRUE visibly produces white rails/rim suppression

Then the prior manual observations were sampling different states.

Report that and provide a reproducible Level 200 tick/playback boundary for Neal.

Do not change code.

## D. Level 17 TRUE does not visibly show the known-good presentation

The observation pipeline has not captured the actual known-good condition.

Stop.

Fix or explain the observation method before drawing any Level 200 conclusion.

Do not implement a rendering correction.

# Exact predicate-component comparison

For Level 17 TRUE and Level 200 candidate states, compare:

- global pulse active;
- height threshold;
- lane/edge match;
- Pulsar state;
- Level-200 settled-state gate;
- flip status;
- current edge ownership;
- any `IsLanePulsing` property;
- `IsPulsingLane` result.

If Level 200 fails, identify the **first** false component.

Do not summarize merely as "not settled."

State the exact condition.

# Keep rim height separate

Track outer-rim height separately for context, but do not use it as the required eligibility condition unless current source explicitly does so.

The investigation must not reintroduce the unsupported assumption that unsafe lane rendering begins only at the outer rim.

# Capture artifacts

Store diagnostic captures under the existing ignored observability location, for example:

`TEMP\Diagnostics\Level200LiveRendering\PredicateTrue\`

At minimum preserve:

- validated Level 17 TRUE screenshot;
- Level 200 TRUE screenshot, if one exists;
- bounded predicate trace;
- tick/boundary/seed metadata.

Do not stage these artifacts.

# Optional short sequence

If a single TRUE frame does not make onset/offset visually clear, capture at most a tiny bounded sequence:

- TRUE tick - 1;
- first TRUE tick;
- TRUE tick + 1;
- final TRUE tick;
- first FALSE tick afterward.

Do this only after the main TRUE frame is captured.

Do not generate another broad montage unless necessary.

# No implementation

This task is observational.

Do not fix whatever is found.

Do not alter:

- Level 17;
- Level 200;
- rendering policy;
- height gates;
- state gates;
- timings;
- lane colors;
- white/green alternation;
- solid-white diagnostic.

The next correction will be separately authorized after Neal reviews the evidence.

# Validation

Verify:

- fresh Release build succeeds;
- launched executable identity matches current source;
- each UI run is bounded;
- exact TRUE tick is recorded;
- final framebuffer PNG exists;
- PNG is non-empty;
- VSC actually inspects the image;
- no orphan process remains;
- no gameplay recording is overwritten;
- `git diff --check` passes for any instrumentation-only change.

Do not substitute unit tests for the live observation.

# Required report

Save:

`AI-Logs/Prompts/2026-12-09-level17-level200-ispulsinglane-live-observation-prompt.md`

Create:

`AI-Logs/Reports/2026-12-09-level17-level200-ispulsinglane-live-observation-report.md`

Report:

1. exact current `IsPulsingLane` predicate;
2. first natural/deterministic Level 17 TRUE tick;
3. all predicate inputs at that tick;
4. Level 17 screenshot path and hash;
5. objective screenshot result;
6. confirmation that known-good Level 17 presentation is visible;
7. first Level 200 TRUE tick, or proof no TRUE tick occurred during the bound;
8. all Level 200 predicate inputs;
9. Level 200 screenshot path/hash if applicable;
10. exact first false predicate component if Level 200 fails;
11. direct Level 17 vs Level 200 comparison;
12. classification A/B/C/D;
13. evidence-supported next correction recommendation only;
14. instrumentation changes, if any;
15. artifacts generated;
16. final worktree state;
17. no gameplay/rendering correction;
18. no staging, commit, or push.

# Stop conditions

Stop when:

1. current predicate is documented exactly;
2. a real Level 17 TRUE tick is found;
3. that exact final framebuffer is captured;
4. known-good Level 17 visual behavior is confirmed in the capture;
5. Level 200 is searched for a real TRUE tick under a finite bound;
6. Level 200 is captured if TRUE;
7. the result is classified A/B/C/D;
8. the exact first divergence is identified as far as direct evidence supports;
9. no rendering/gameplay correction is made;
10. paired AI records are complete.

Do not guess.

Do not fix.

Return the evidence to Neal.

TEMPEST-END-LEVEL17-LEVEL200-ISPULSINGLANE-LIVE-OBSERVATION-COMPLETE