# Level 200 Pulsar Full-Cycle Rendering and Color-Fidelity Implementation

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Verify exactly one valid standalone completion token beginning with TEMPEST-END- appears on a line by itself and satisfies the current local .github/copilot-instructions.md.

If the token check fails, STOP before project or repository action.

Read and follow the current local project instructions, especially:

- DEVELOPMENT-ONLY scope;
- visual-evidence authorization;
- bounded investigation and implementation;
- accepted-level protection;
- recording/playback preservation;
- automated-validation requirements;
- manual-acceptance authority;
- AI-Log requirements;
- Git/worktree protection.

# Task class

**LEVEL-200-ONLY VISUAL/RHYTHM FIDELITY IMPLEMENTATION.**

Correct the Level 200 Pulsar:

1. safe-state glyph color;
2. destructive-pulse glyph color;
3. pulsing-lane color alternation;
4. full-cycle deformation/arch progression;
5. exact relationship between rendering cycle and shared semantic cycle.

Do not change production Levels 1–99.

Do not propagate the candidate timing or rendering model into production Level 17.

Do not redesign Pulsar lane selection.

Do not modify sfx/pulse.wav.

Do not stage, commit, or push.

Do not launch interactive Tempest or MAME.

# Current accepted diagnostic foundation

Preserve the current Level 200 diagnostic and its recent corrections:

- Level 17 gameplay/presentation environment;
- exactly 25 Pulsar identities;
- MaximumPulsars = 3;
- Pulsars only;
- no Tankers or Tanker cargo;
- no Flippers, Fuseballs, or Spikers;
- Pulsar-only death/reconstruction;
- direct-start-only Level 200 access;
- no Level 201;
- one shared global cycle;
- one rendering cycle per shared cycle;
- one destructive interval per shared cycle;
- first Pulsar receives one complete safe cycle before the first destructive pulse;
- settled Pulsars do not initiate a new lane flip during the destructive interval;
- a Pulsar already in a lane flip remains non-destructive until fully landed;
- subsequent Pulsars join the existing shared cycle without resetting it;
- current Blaster-influenced lane-selection strategy remains unchanged.

# Recording and playback are now required regression boundaries

The Level 200 recording/playback round trip has been corrected.

Current recording metadata preserves:

- exact effective cycle updates;
- exact effective hazard updates;
- Pulsar audio rate;
- Level 200 startup identity;
- lives;
- random/input state.

Visible and headless playback restore the recorded Level 200 configuration.

This implementation must preserve that complete round trip.

Do not make the visual correction live-only.

A recorded Level 200 session and its visible playback must render the same Pulsar cycle at the same simulation boundaries.

Headless playback must preserve the same deterministic cycle state even though it does not render physical frames or play physical audio.

# Authorized MAME visual evidence

For this task only, VSC is explicitly authorized to inspect the complete supplied Level 17 MAME frame sequence in:

TEMP\Screenshots\Level-17-MAME\Level-17 Full Pulse Cycle

Authorized files are the specifically identified sequence:

lvl17-frame_1406.png through lvl17-frame_1498.png

Do not search, enumerate, open, or analyze unrelated screenshots, videos, contact sheets, frame directories, or visual assets.

Do not inspect other repository images.

The named Level 17 sequence is the authentic visual reference for this task.

The attached sample frames in the Copilot conversation are only a subset. The repository sequence is the primary authorized frame source.

# Important frame-count evidence boundary

Neal manually measured the MAME Level 17 Pulsar timing as:

- **72 frames for one complete Pulsar cycle**
- **16 frames for the destructive pulse**

At the C# fixed 60-Hz simulation rate, the direct candidate translation is:

- total cycle: 72 updates = 1200 ms;
- destructive pulse: 16 updates = approximately 266.667 ms;
- safe interval: 56 updates = approximately 933.333 ms;
- audio rate candidate: 1.0.

These values are a strong manually measured candidate, but final manual acceptance remains pending.

The authorized directory contains more filenames than one 72-frame interval if interpreted as one inclusive range. Do not silently assume every file from 1406 through 1498 belongs to one cycle.

Before implementation:

1. inspect the sequence in filename order;
2. identify repeated visual/pulse boundaries;
3. determine which exact 72-frame interval represents one complete cycle;
4. identify the exact 16-frame destructive interval inside that cycle;
5. report the chosen start/end filenames and the visual evidence supporting them;
6. treat remaining frames as adjacent-cycle/context evidence rather than forcing them into the same cycle.

If the images cannot establish an exact boundary consistent with Neal's 72/16 manual count, do not invent one. Preserve 72/16 as Neal's ARCADE-OBSERVED timing and state which visual boundary detail remains uncertain.

# Required frame-analysis record

Before changing production source, create a concise frame-observation table in the implementation report covering every frame in the selected 72-frame cycle, or every distinct consecutive visual state when several frames are pixel-identical.

For each frame/state, record:

- filename or inclusive filename range;
- shared cycle index, 0–71;
- safe or destructive interval;
- Pulsar glyph color;
- affected lane-line color;
- approximate Pulsar deformation state;
- whether the Pulsar is flat, building, at peak, or declining;
- whether the state is duplicated across consecutive frames;
- any lane flip visible;
- whether a visible Pulsar has fully landed or is mid-flip.

Do not infer hidden mechanics solely from unrelated enemies, player movement, scoring effects, explosions, or Blaster position visible in the same frame.

# Neal's newly established Level 17/200 visual rules

Treat the following as direct Neal-supplied ARCADE-OBSERVED requirements.

## Pulsar glyph color

For the Level 17/200 color scheme:

- a Pulsar is **yellow while not destructively pulsing**;
- a Pulsar is **white during the destructive pulse**;
- a Pulsar must not remain white throughout the complete cycle.

The color transition must derive from the same shared semantic hazard state that controls visible danger and destructive eligibility.

Do not introduce a separate color oscillator.

## Pulsar lane colors during destructive pulse

For Level 17/200:

- each fully landed Pulsar's affected lane lines alternate between **white and green** during the destructive pulse;
- the observed cadence appears to hold each color for approximately two MAME frames before switching;
- later palette/timing blocks may use different color pairs.

Implement white/green only as a Level-200 diagnostic translation of the Level 17 family.

Do not hard-code white/green globally for all Pulsar levels.

Determine the exact first color and exact two-frame phase from the authorized sequence.

Anchor the lane-color phase to destructive-pulse start so it is deterministic and cannot drift between cycles.

Do not use a free-running global frame counter unrelated to the Level 200 cycle.

## One deformation peak per complete cycle

The complete Pulsar deformation cycle reaches its full peak only once.

That peak belongs to the destructive-pulse portion.

The Pulsar must not produce:

- two full peaks in one 72-frame cycle;
- repeated mini-cycles inside one global cycle;
- an independent sinusoidal oscillator that drifts from hazard timing.

## Flat minimum and rebuild

Across one complete cycle:

1. the Pulsar leaves the prior peak/pulse state;
2. deformation decreases;
3. the Pulsar reaches a completely flat or minimum rendering state once;
4. deformation begins building again;
5. the Pulsar reaches full peak once;
6. the full peak corresponds to the destructive pulse;
7. the cycle repeats.

Use the supplied sequence to determine:

- where decline begins;
- where the minimum/flat interval occurs;
- how long the minimum is held, if held;
- where rebuilding begins;
- whether growth is linear, stepped, held in repeated frame groups, or otherwise visibly shaped;
- how the 16 destructive frames relate to the maximum deformation.

# Do not assume a generic sine wave

The current Level 200 implementation reportedly uses one sine half-cycle for its deformation.

Do not preserve that formula merely because it produces one nominal cycle.

Evaluate it against the authorized 72-frame source sequence.

If the sine half-cycle:

- reaches peak at the wrong phase;
- fails to become fully flat;
- creates the wrong rise/fall symmetry;
- produces the wrong repeated-frame cadence;
- changes visibly during a region MAME holds constant;

replace it for Level 200 with the smallest deterministic rendering profile that matches the observed sequence more closely.

Permitted implementation forms include:

- a normalized piecewise curve;
- a short explicit phase profile;
- an integer-update lookup profile;
- another concise deterministic representation.

Choose based on the actual source sequence.

Do not create a large unexplained table if a clear piecewise rule reproduces the evidence.

Do not force a mathematically elegant curve when the MAME sequence visibly uses stepped or repeated states.

# Geometry boundary

Preserve the existing Pulsar vector glyph topology and drawing primitives unless the frame comparison proves that the underlying geometry itself is wrong.

The primary target is the **deformation/arch amount across the cycle**.

Do not redesign the complete glyph from screenshots.

Do not alter:

- projection;
- tube geometry;
- Pulsar lane attachment;
- Pulsar gameplay height;
- shot collision geometry;
- player geometry;
- unrelated entity rendering.

# Candidate Level 200 default timing

For Level 200 only, make the diagnostic's omitted-option candidate defaults:

- cycle updates: 72;
- hazard updates: 16;
- audio rate: 1.0.

Corresponding nominal CLI values:

- --pulsar-cycle-ms 1200
- --pulsar-hazard-ms 266.667
- --pulsar-audio-rate 1

These are DEVELOPMENT-ONLY candidate defaults based on Neal's manual MAME frame count.

They are not production Level 17 timing acceptance.

The explicit CLI options must remain available for further calibration.

Recording files continue to own their stored effective update counts and audio rate during playback.

Do not override a recording's stored timing with the new omitted-option defaults.

# Audio alignment

The previously measured complete sfx/pulse.wav duration is approximately 266.667 ms.

For this Level 17/200 candidate:

- retain audio rate 1.0;
- trigger the sound once at destructive-pulse start;
- retain complete WAV playback;
- do not clip or stop it early;
- keep collision independent of audio-device completion.

The 16-update candidate hazard and normal-speed complete WAV should be semantically aligned.

Do not implement time stretching in this task.

Do not modify the WAV.

# Semantic cycle orientation

Use a documented Level 200 cycle orientation consistent with the authorized frame sequence.

The implementation and report must make explicit:

- cycle index 0;
- first safe frame/update;
- flat/minimum frame/update or interval;
- rebuild interval;
- destructive-pulse start;
- destructive-pulse end;
- cycle wrap;
- lane-color alternation phase.

There must be exactly:

- one complete deformation cycle per 72-update candidate cycle;
- one minimum/flat point or interval;
- one maximum/peak region;
- one 16-update destructive interval;
- one sound event.

# Destructive eligibility remains state-aware

Preserve the established rule:

- shared hazard active is necessary but not sufficient;
- the Pulsar must be fully landed and in an eligible settled state;
- a mid-flip Pulsar remains non-destructive;
- a settled Pulsar does not initiate a new flip once the destructive interval begins.

Only fully landed Pulsar lanes receive the destructive white/green lane-line presentation.

If the current renderer shows destructive lane lines for a mid-flip Pulsar, correct that for Level 200.

Do not change production collision behavior.

# Color ownership and future extensibility

Implement Level 200 colors through a narrow typed policy or configuration seam that can later support other palette blocks without requiring a renderer rewrite.

The Level 17/200 policy is:

- safe Pulsar glyph: yellow;
- destructive Pulsar glyph: white;
- destructive lane pair: white/green;
- lane-color hold: two updates per color, subject to confirmation from the selected MAME interval.

Do not populate speculative color pairs for later families.

Do not alter Levels 1–99.

# Required visual comparison assets

Create a DEVELOPMENT-ONLY comparison output outside tracked source paths if practical and permitted by local instructions.

Preferred output:

- a concise frame/state mapping report;
- optionally a contact sheet containing only selected representative MAME frames and corresponding Level 200 rendered states if an existing safe project mechanism can generate it without launching interactive Tempest.

Do not add generated screenshots or contact sheets to the repository.

Do not use image-generation tools.

Do not modify the MAME reference frames.

Do not claim pixel-perfect equivalence.

# Rendering seam and automated tests

Add the smallest headless/testable rendering-state seam necessary to inspect Level 200 Pulsar presentation deterministically.

Tests should be able to query, without Raylib device output:

- cycle index;
- normalized cycle position;
- deformation/arch amount;
- safe/destructive state;
- Pulsar glyph color policy;
- lane pulse color;
- lane-color hold index;
- whether a given Pulsar is eligible for lane pulse presentation.

Do not broadly redesign VectorRenderer.

# Required deterministic tests

## Candidate timing

Verify omitted Level 200 options produce:

- 72 cycle updates;
- 16 hazard updates;
- 56 safe updates;
- audio rate 1.0.

Verify explicit overrides continue working.

Verify recorded playback restores its stored values rather than using omitted-option defaults.

## One-cycle cardinality

Across exactly 72 updates after initialization:

- one rendering cycle occurs;
- one destructive interval occurs;
- one audio event occurs;
- one maximum/peak region occurs;
- one minimum/flat state or interval occurs;
- no extra wrap occurs.

## First-Pulsar initialization

Verify:

- first Pulsar appearance begins one complete safe initialization cycle;
- no immediate audio;
- no immediate destructive state;
- no immediate white glyph;
- no destructive lane colors;
- first destructive pulse begins only after the complete initial safe cycle.

## Glyph colors

Verify for Level 200:

- safe eligible Pulsar glyph is yellow;
- destructive-pulse eligible Pulsar glyph is white;
- glyph reverts to yellow at the first safe update after the pulse;
- mid-flip Pulsar treatment remains consistent with observed non-destructive state.

## Lane colors

Verify for a fully landed eligible Pulsar:

- no destructive white/green lane pulse outside the hazard;
- white/green alternation occurs only during the hazard;
- each color is held for the confirmed two-update cadence;
- phase resets consistently at each hazard start;
- exactly the expected number of color changes occurs across 16 hazard updates;
- multiple active landed Pulsars use the same shared color phase.

## Deformation profile

Verify:

- all active Pulsars consume the same global deformation phase;
- deformation reaches full peak once per cycle;
- peak is associated with the destructive interval;
- deformation reaches the MAME-observed flat/minimum once;
- deformation rebuilds toward the next peak;
- no second peak occurs;
- changing cycle duration scales/progresses the one cycle without creating additional cycles;
- changing hazard duration does not create an independent deformation oscillator.

## Lane state

Verify:

- settled Pulsar holds its lane during hazard;
- mid-flip Pulsar is not destructive;
- mid-flip Pulsar does not receive settled-lane hazard rendering;
- fully landed Pulsar becomes eligible according to the shared hazard;
- safe-interval lane decisions retain existing behavior.

# Recording and playback regression

The following full workflow must remain valid:

## Record

dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1 --record-gameplay .\Temp\GameplayRecordings\lvl-17.json

## Visible playback

dotnet run --project src/Tempest.Game -- --playback-file .\Temp\GameplayRecordings\lvl-17.json

## Headless playback

dotnet run --project src/Tempest.Game -- --headless-playback .\Temp\GameplayRecordings\lvl-17.json --json

Add deterministic coverage proving:

- recording stores 72 cycle updates;
- recording stores 16 hazard updates;
- recording stores audio rate 1.0;
- visible playback restores those values;
- headless playback restores the same simulation values;
- rendering-state queries at selected playback boundaries match those from the original live-recording simulation;
- playback does not substitute the new omitted-option defaults for stored metadata;
- existing playback pause/step/reverse behavior remains unchanged.

Do not overwrite Neal's recording.

Use test-managed temporary files.

# Reference-frame validation points

Select a bounded set of representative frames from the confirmed 72-frame cycle, including:

- destructive-pulse start;
- early destructive pulse;
- lane-line white phase;
- lane-line green phase;
- destructive-pulse end;
- early decline;
- flat/minimum;
- early rebuild;
- late rebuild;
- next peak/pulse boundary.

For each representative frame, map it to one expected C# cycle index.

The report must list:

- MAME filename;
- C# cycle index;
- expected glyph color;
- expected lane color;
- expected deformation classification;
- whether the Pulsar is settled or flipping.

Do not require exact pixel equality for automated tests.

Use the frames to establish semantic and geometric-phase fidelity.

# Runtime smoke

Add or extend a bounded Level 200 production-path smoke covering enough updates to include:

- first Pulsar appearance;
- complete initial safe cycle;
- first 16-update destructive pulse;
- pulse end;
- full subsequent safe/deformation cycle;
- second destructive pulse;
- multiple active Pulsars where deterministic admission permits;
- at least one lane flip where deterministic state permits;
- record startup;
- playback reconstruction.

Verify:

- no other enemy species;
- no exception;
- no extra audio trigger;
- no extra rendering-cycle peak;
- valid finite rendering values;
- visual and destructive states remain synchronized.

# Frozen production behavior

Levels 1–99 remain frozen.

Do not change:

- production Level 17 Pulsar colors;
- production Level 17 timing;
- production rendering curve;
- production lane colors;
- production audio rate;
- production recordings;
- production collision behavior;
- later timing-family configuration.

This task creates a Level 200 candidate and validation evidence for a later separately authorized production translation.

# Manual handoff

Do not launch Tempest.

After automated validation, give Neal:

## Live command

dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1

## Recording command

dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1 --record-gameplay .\Temp\GameplayRecordings\lvl-17-rendering.json

## Playback command

dotnet run --project src/Tempest.Game -- --playback-file .\Temp\GameplayRecordings\lvl-17-rendering.json

Manual checklist:

- safe Pulsars are yellow;
- destructive-pulse Pulsars are white;
- each settled Pulsar lane alternates white/green during the pulse;
- each lane color appears to hold for two frames;
- exactly one full deformation peak occurs per complete cycle;
- the peak occurs during the destructive pulse;
- the Pulsar reaches a completely flat/minimum state once;
- the rendering then builds toward the next peak;
- sound ends with the 16-frame visual/destructive pulse;
- movement becomes safe immediately afterward;
- settled Pulsars do not begin flips during the pulse;
- mid-flip Pulsars remain non-destructive;
- live recording and visible playback present the same cycle.

Manual acceptance remains pending.

# Required records

Save this task as:

AI-Logs/Prompts/2026-12-09-level200-pulsar-full-cycle-rendering-color-fidelity-implementation-prompt.md

Create:

AI-Logs/Reports/2026-12-09-level200-pulsar-full-cycle-rendering-color-fidelity-implementation-report.md

The report must include:

- DEVELOPMENT-ONLY classification;
- authorized visual evidence inspected;
- exact selected 72-frame MAME cycle interval;
- exact selected 16-frame destructive interval;
- frame-observation table;
- representative frame-to-C# mapping;
- prior C# rendering defect;
- implemented deformation profile;
- rationale for curve, piecewise rule, or lookup;
- safe/destructive glyph colors;
- white/green lane-color phase and cadence;
- candidate 72/16/56 fixed-update timing;
- audio rate 1.0 preservation;
- first-Pulsar safe-cycle behavior;
- mid-flip eligibility;
- record/playback preservation;
- source and test files changed;
- focused validation;
- full validation;
- manual commands;
- manual acceptance PENDING;
- no production Level 17 timing or rendering acceptance;
- final Git/worktree state;
- no staging, commit, or push.

# Validation

Run bounded validation including:

1. frame-sequence evidence inspection;
2. focused Level 200 rendering-state tests;
3. color-policy tests;
4. deformation-cycle tests;
5. lane-color cadence tests;
6. first-Pulsar initialization tests;
7. lane-state/destructive-eligibility tests;
8. record/visible-playback/headless-playback round-trip tests;
9. Level 200 runtime smoke;
10. production Levels 1–99 frozen regression selection;
11. recording/playback regression selection;
12. full solution test suite;
13. fresh non-incremental Release build;
14. git diff --check.

A build/test pass does not establish visual acceptance.

# Git scope

Level 200 implementation, tests, and paired AI records only.

Do not stage, commit, or push.

Preserve unrelated worktree changes.

# Stop conditions

Stop when:

1. the authentic MAME sequence has been inspected within the authorized directory;
2. one exact 72-frame reference cycle is identified or any boundary uncertainty is reported honestly;
3. one exact 16-frame destructive interval is mapped;
4. Level 200 safe Pulsars render yellow;
5. Level 200 destructive-pulse Pulsars render white;
6. settled Pulsar lanes alternate white/green at the confirmed cadence;
7. one complete rendering cycle occurs per global cycle;
8. only one full deformation peak occurs;
9. the flat/minimum state occurs once;
10. rendering rebuilds toward the next peak;
11. audio remains one normal-rate complete WAV per pulse;
12. first-Pulsar safe initialization remains correct;
13. mid-flip Pulsars remain non-destructive;
14. record and playback preserve identical cycle state;
15. production Levels 1–99 remain unchanged;
16. automated validation completes;
17. paired AI records are complete;
18. Neal receives the live, record, and playback commands.

Do not propagate the candidate to production Level 17.

Do not implement later palette-family color pairs.

Do not commit or push.

TEMPEST-END-LEVEL200-PULSAR-FULL-CYCLE-RENDERING-COLOR-FIDELITY-IMPLEMENTATION-COMPLETE5