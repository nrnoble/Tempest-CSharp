READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, reading project files, running commands, changing files, or performing repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete completion token beginning with `TEMPEST-END-` appears on a line by itself.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, and other automatically appended context may appear after the token and do not invalidate it.
4. This check is intended to detect an incomplete or truncated user task, not appended agent context.
5. If exactly one complete `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

# Tempest Level 33 bounded read-only investigation

## Objective

Perform a strictly read-only investigation of Atari Tempest Level 33 sufficient to determine whether Level 33 is ready for a separate implementation milestone.

Do not implement Level 33 during this task.

The investigation must independently establish Level 33’s:

- identity and indexing;
- canonical tube and presentation relationships;
- cycle palette;
- gameplay parameter selection;
- ordinary enemy supply;
- physical and active enemy envelopes;
- enemy eligibility;
- species minima and maxima;
- Tanker cargo;
- ordinary and cargo movement programs;
- enemy speed and firing parameters;
- Spike, Pulsar, and Fuseball parameters;
- reconstruction/lifecycle implications;
- progression and completion requirements;
- likely C# implementation seams.

Accepted production remains Levels 1–32.

Level 32 remains terminal.

Level 33 remains unsupported and unimplemented unless and until a later implementation milestone is explicitly authorized.

## Task classification

This is:

`READ-ONLY LEVEL INVESTIGATION`

This is not:

- Level 33 implementation;
- test implementation;
- architecture redesign;
- production-source modification;
- documentation maintenance outside the paired investigation prompt/report;
- MAME gameplay investigation;
- manual gameplay testing;
- commit or push authorization.

## Starting repository safety

The adopted production architecture is on `master`.

Before investigation:

- verify current branch and HEAD;
- inspect the complete worktree and staging state;
- perform a non-destructive `git fetch --prune --tags`;
- verify `master` and `origin/master`;
- preserve all unrelated tracked and untracked work;
- do not assume the current VS Code worktree is already on `master`.

Do NOT blindly invoke **Sync Changes**.

Do NOT:

- pull;
- merge;
- rebase;
- reset;
- clean;
- stash;
- discard files;
- overwrite files;
- stage;
- commit;
- push;
- switch branches if doing so would overwrite or interfere with unrelated local work.

If the current dirty worktree prevents safe investigation against current `master`, use a read-only Git inspection method or a clean linked worktree only if current project instructions permit it and no user assets are moved or modified.

Do not alter the original worktree merely to make the investigation convenient.

Record the exact repository state used for the investigation.

## Required project authority

Read the current complete versions of:

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- `TEMPEST-ARCHITECTURE-ASSESSMENT.md`
- `AI-Logs/Reports/2026-12-03-level32-final-closeout-report.md`
- `AI-Logs/Reports/2026-12-03-architecture-production-adoption-report.md`
- current `LevelConfiguration`
- current `LevelProgression`
- current `LevelPolicyValidator`
- current Levels 17 and 32 configuration and wave-selection code
- relevant presentation/tube-mapping catalogs
- project-local Atari ROM source/disassembly under `Reference/arcade`

If present in the project, also read:

`2026-12-03-level33-preliminary-investigation-findings.md`

If that preliminary file is absent, do not stop. Use the preliminary findings reproduced below.

Do not read `TEMP/myNotes.md`.

Do not inspect protected recordings, screenshots, videos, contact sheets, or unknown visual assets.

## Authority and evidence rules

For each material finding, classify it as exactly one of:

- `ROM-BACKED`
- `ARCADE-OBSERVED`
- `REFERENCE-DERIVED`
- `PROJECT DECISION`
- `PROJECT TRANSLATION`
- `UNRESOLVED`

Authority order remains:

1. Neal’s verified direct arcade observations where applicable;
2. Atari ROM behavior/data and active consumers;
3. current accepted durable project evidence;
4. Mark Incitti as an engineering/reference comparison;
5. neighboring accepted C# levels as comparison only.

Do not allow Incitti or neighboring C# levels to override ROM-backed or arcade-verified evidence.

Raw table bytes alone are not sufficient when their meaning depends on an active consumer.

Trace the consumer that gives each relevant value its gameplay meaning.

Do not promote an unresolved interpretation into a project decision.

## Preliminary M365 Copilot findings to verify

The preliminary read-only investigation established these candidate findings:

### Candidate finding 1: repeated tube shape

Level 33 begins the third 16-level tube cycle and should return to canonical Level 1 geometry/presentation ownership.

This is a geometry/presentation relationship only.

It does not establish:

- wave policy;
- enemy composition;
- cargo;
- movement;
- tuning;
- palette;
- lifecycle behavior.

Verify this independently from current project and ROM evidence.

### Candidate finding 2: Tanker-carried Fuseballs

Checked-in reference reports consistently identify displayed Level 33 as the first tier where Tanker-carried Fuseballs become eligible, based on a zero-based `lv > 31` gate.

This is currently `REFERENCE-DERIVED`, not yet complete Level 33 ROM proof.

Trace the Atari ROM data and active consumer before deciding whether:

- Level 33 Tankers may carry Fuseballs;
- cargo is always a homogeneous pair;
- Level 33 chooses among Flipper, Pulsar, and Fuseball cargo;
- one cargo type is fixed for the level;
- cargo selection is random or table-driven;
- cargo admission and species limits interact.

### Candidate finding 3: Level 17 is not Level 33 gameplay authority

Level 17 is a prior recurrence of Level 1’s shape but is not proof of Level 33 gameplay, parameter, or cargo reuse.

Verify every Level 33 gameplay responsibility independently.

## Investigation scope

### A. Level identity and indexing

Determine:

- displayed level;
- zero-based progression index;
- effective gameplay parameter index;
- Board/tube identity;
- palette/cycle identity;
- direct-start expectation;
- natural Level 32-to-33 progression requirement;
- intended first implementation terminal boundary.

Trace any ROM:

- subtraction;
- clamping;
- masking;
- wrapping;
- cycle indexing;
- table saturation;
- high-level special case.

The investigation must determine whether Level 33 uses:

- a distinct Level 33 gameplay row;
- an explicitly repeated earlier gameplay row;
- a clamped higher-level row;
- or a combination of repeated and non-repeated policies.

Do not assume the answer from tube geometry.

### B. Enemy Composition Verification

This section is mandatory.

Establish from the Atari ROM and active consumers:

- ordinary enemy supply;
- initial Egg supply;
- reserve/pending supply;
- physical enemy-slot limit;
- active enemy envelope if distinct;
- eligible ordinary species;
- ineligible ordinary species;
- minimum and maximum Flippers;
- minimum and maximum Tankers;
- minimum and maximum Spikers;
- minimum and maximum Pulsars;
- minimum and maximum Fuseballs;
- required-before-optional selection behavior;
- RNG or deterministic choice used by the selector;
- end-of-wave and completion obligations;
- any terminal enemy conversion.

For every minimum and maximum:

1. identify the raw table source;
2. identify the active consumer;
3. explain what the value limits;
4. explain whether latent cargo counts;
5. explain whether the value is a simultaneous maximum, total supply, eligibility threshold, required minimum, or another semantic.

Do not report table values as composition facts until their consumers are traced.

### C. Tanker cargo

Determine:

- Level 33 Tanker cargo type or eligible cargo set;
- raw cargo bytes, if present;
- cargo-byte interpretation;
- whether Tankers carry homogeneous pairs;
- whether different Tankers on the same level may carry different homogeneous pairs;
- cargo capacity;
- cargo admission rules;
- cargo counting against species limits;
- latent cargo accounting;
- cargo release and initial state;
- cargo movement family;
- cargo speed;
- cargo re-entry and death reconstruction;
- Super Zapper/stillborn-cargo implications.

The project already has accepted homogeneous-pair interpretations for known raw cargo codes. Verify whether Level 33 uses an existing code and active consumer rather than re-deriving accepted mappings unnecessarily.

If the Atari ROM cannot resolve Level 33 cargo selection after three materially different bounded traces, mark the exact issue `UNRESOLVED` and stop that sub-investigation.

Do not substitute Incitti as Atari proof.

### D. Ordinary Flipper movement

Level 33 returns to Level 1’s tube shape.

Determine whether the Atari ROM explicitly assigns Level 33:

- Level 1’s straight/no-below-rim-flipping pattern;
- another existing movement program;
- a distinct later-level program;
- or behavior derived from tube geometry rather than displayed level.

Neal has already verified that Flipper patterns are tube-shape-dependent across accepted repeated shapes, but Level 33 still requires confirmation of the applicable mapping.

Do not manually re-investigate accepted Levels 1–32 in MAME.

Use existing accepted behavior and project evidence as controls.

Determine:

- ordinary Flipper below-rim program;
- initial direction/handedness if the ROM establishes it;
- pivot geometry;
- lane-angle metadata requirement;
- rim behavior implications;
- whether cargo Flippers use the same or independent program.

### E. Tanker and cargo movement

Determine:

- Tanker climb behavior;
- released Flipper movement;
- released Pulsar movement if eligible;
- released Fuseball movement if eligible;
- existing accepted movement family that owns each route;
- whether Level 33 requires a genuinely new movement program.

Do not infer a new behavior class from descriptive differences alone.

If existing fundamental actor behavior plus configuration explains Level 33, report that rather than proposing a new architecture.

### F. Speed and firing parameters

Trace Level 33 values and active consumers for:

- Flipper speed;
- Tanker speed;
- Spiker speed;
- shot holdoff;
- enemy-shot capacity;
- enemy projectile speed;
- player-shot capacity if level-dependent;
- enemy ammunition/firing eligibility;
- projectile lead relative to firing enemies.

Distinguish:

- raw ROM byte;
- ROM consumer arithmetic;
- accepted host translation;
- any existing project translation;
- unresolved host conversion.

Do not copy Level 32’s values or a neighboring host translation without evidence.

### G. Spiker and Spike behavior

Determine:

- Spiker eligibility;
- minimum and maximum Spikers;
- Spiker speed;
- Spiker firing;
- starting Spike height;
- initial Spike count and lane distribution;
- terminal Spiker conversion;
- completion interaction.

Treat fundamental Spiker behavior as unchanged unless Level 33 evidence establishes otherwise.

Preserve the accepted cross-level invariant that Spiker projectiles travel faster than the firing Spiker.

### H. Pulsar behavior

Determine:

- direct Pulsar eligibility;
- Tanker-carried Pulsar eligibility;
- minimum and maximum Pulsars;
- threshold;
- pulse beat;
- flip rate;
- fixed movement speed;
- deep-side movement speed;
- firing enablement;
- cargo-release behavior;
- lifecycle/reconstruction implications.

Do not assume Level 32’s Pulsar configuration continues into Level 33.

### I. Fuseball behavior

Determine:

- direct Fuseball eligibility;
- Tanker-carried Fuseball eligibility;
- minimum and maximum direct Fuseballs;
- movement flag;
- movement probability;
- lateral/rim behavior ownership;
- cargo-release initial state;
- species accounting;
- scoring/lifecycle implications;
- death/re-entry handling;
- Super Zapper handling.

The principal question is whether Level 33 introduces only a new cargo eligibility/configuration combination or requires missing shared lifecycle/factory behavior.

Do not implement anything while answering this question.

### J. Presentation and palette

Determine:

- canonical tube owner;
- ROM tube row;
- open/closed topology;
- playable lane count;
- required geometry/lane metadata;
- projection/calibration owner;
- cycle palette;
- HUD displayed level;
- Level 32 exit to Level 33 approach behavior;
- whether effective host-space output should be identical to accepted Level 1 geometry.

Repeated shape reuse should preserve the accepted canonical presentation rather than duplicate Level 1 definitions.

Palette identity remains independent.

### K. Reconstruction and completion

Determine:

- death/re-entry reconstruction policy;
- identity conservation;
- cargo reconstruction;
- stillborn cargo handling;
- pending activation behavior;
- all-rim completion obligations;
- terminal conversion;
- ordinary progression after completion;
- whether initial Level 33 implementation should end terminally after Level 33.

Do not assume Level 32’s terminal behavior carries into Level 33.

### L. C# implementation impact, read-only

Identify all likely implementation seams without editing them:

- `LevelConfiguration`;
- prospective `Level33WaveSelection`;
- `LevelProgression`;
- direct-start validation;
- runtime selector dispatch;
- Tanker cargo identity/factory dispatch;
- Tanker cargo movement dispatch;
- ordinary Flipper movement dispatch;
- Spiker resolver;
- Pulsar and Fuseball parameter resolution;
- presentation/palette mapping;
- `LevelPolicyValidator`;
- production tests;
- deterministic campaign/recording coverage.

Search for all explicit Level 32 terminal boundaries and exhaustive policy switches that would:

- reject Level 33;
- silently fall back;
- use Level 32 behavior;
- omit Level 33;
- or require an explicit new case.

Do not recommend broad architecture changes.

Use the adopted architecture unless a concrete Level 33 blocker is proven.

## Arcade/MAME pause policy

Do not launch MAME.

Do not perform new arcade-video investigation.

Do not inspect screenshots or recorded frames.

If the Atari ROM and current accepted project evidence cannot resolve a material implementation blocker and MAME/arcade observation appears necessary:

STOP that investigation path.

Add a report section:

`ARCADE INVESTIGATION PROPOSED — NEAL DECISION REQUIRED`

State:

1. the exact unresolved question;
2. evidence already checked;
3. why source evidence is insufficient;
4. the narrow observation needed;
5. whether a bounded project decision could avoid it.

Continue other independent read-only investigation areas where possible.

Do not autonomously investigate the arcade.

## Investigation bounds

Use at most three materially different traces per unresolved ROM question.

A materially different trace means, for example:

1. table definition and indexing;
2. active consumer and control flow;
3. corroborating accepted project/reference evidence.

Repeating the same search terms or reading the same table in another format is not a new trace.

After three unsuccessful materially different traces:

- mark the result `UNRESOLVED`;
- record the exact gap;
- move on.

Do not enter an open-ended disassembly search.

All scripts and command loops must have explicit time, iteration, or process bounds.

Canceled, stalled, timed-out, blocked, or incomplete work is not a successful trace.

## Repository mutation limits

Production source and tests must remain unchanged.

Do not modify:

- `src/`;
- `tests/`;
- `TEMPEST-BEHAVIOR-SPEC.md`;
- `TEMPEST-DEVELOPMENT-NOTES.md`;
- project instructions;
- architecture documents;
- deterministic recordings;
- expected profiles;
- presentation assets.

This task may create only the paired AI prompt and investigation report.

Do not stage, commit, or push either file.

## Prompt and report preservation

Save this substantive prompt as:

`AI-Logs/Prompts/2026-12-03-level33-read-only-investigation-prompt.md`

Create:

`AI-Logs/Reports/2026-12-03-level33-read-only-investigation-report.md`

If the preliminary M365 investigation file is available in the project, treat it as preliminary context and supersede its readiness disposition with the new report’s evidence.

Do not rewrite the preliminary report to make it appear complete.

## Required report structure

The report must include:

1. Executive conclusion:
- `VERIFIED`
- `PARTIALLY VERIFIED`
- `BLOCKED`
- or `DEFECT FOUND`
2. Starting repository state.
3. Authority and evidence reviewed.
4. Level 33 identity matrix.
5. Exact ROM indexing and lookup paths.
6. Enemy Composition Verification.
7. Supply, physical envelope, and active envelope.
8. Required minima, maxima, and consumer semantics.
9. Tanker cargo.
10. Ordinary Flipper movement.
11. Cargo movement.
12. Speed and firing parameters.
13. Spiker and Spike findings.
14. Pulsar findings.
15. Fuseball findings.
16. Presentation and palette.
17. Reconstruction, completion, and progression.
18. C# implementation seams and explicit Level 32 boundaries.
19. Existing mechanisms that can be reused safely.
20. Any genuinely new Level 33 behavior.
21. Required focused tests for a later implementation.
22. Evidence classification and confidence for every material conclusion.
23. Unresolved questions.
24. Any arcade investigation proposed for Neal’s decision.
25. Commands/searches performed and their bounds.
26. Final repository/worktree/staging state.
27. Implementation-readiness recommendation.

## Implementation-readiness standard

Recommend `READY FOR IMPLEMENTATION PROMPT` only if all implementation-critical fields are either:

- ROM-BACKED;
- ARCADE-OBSERVED;
- accepted current project behavior explicitly reused;
- or a clearly identified bounded PROJECT TRANSLATION requiring Neal’s approval.

Do not recommend implementation if enemy composition, primary cargo policy, ordinary Flipper program, critical speed conversion, or progression ownership remains materially unresolved.

If only non-blocking perceptual details remain, identify them separately rather than withholding readiness automatically.

## Final response

Report:

- investigation disposition;
- whether Level 33 is ready for a separate implementation prompt;
- the most important verified facts;
- every implementation-blocking unresolved item;
- any arcade observation proposed for Neal’s decision;
- whether the architecture safeguards materially helped;
- confirmation that production code/tests were unchanged;
- confirmation that nothing was staged, committed, or pushed.

Do not provide an implementation prompt.

Do not implement Level 33.

TEMPEST-END-LEVEL33-READ-ONLY-INVESTIGATION-20261203