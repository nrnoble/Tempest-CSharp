# Tempest C#: Comprehensive Arcade Transition Rendering Investigation

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided token beginning with `TEMPEST-END-` appears on a line by itself and contains only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action and explain why.

## 1. Objective

Conduct one comprehensive, read-only investigation of the original Atari Tempest between-level transition rendering.

Investigate the complete visual composition:

1. Starfield generation and rendering.
2. Starfield movement and animation.
3. Approaching tube geometry.
4. Approaching tube projection and scaling.
5. Timing relationships between stars and tube approach.
6. Blaster presentation during the approach.
7. Reuse of transition behavior across the 16-tube cycle.
8. Color-scheme changes in later 16-level blocks.

The current C# starfield was implemented early as a placeholder approximation.

Neal now wants a more arcade-faithful transition presentation based on the original rendering approach.

**Do not implement rendering changes during this task.**

The deliverable is an evidence-grounded technical investigation and recommended implementation architecture.

## 2. Fundamental 16-tube reuse requirement

Levels 1–16 define the complete tube-shape cycle.

The same 16 shapes repeat throughout the remaining game.

Examples:

- Level 1 shape repeats at Levels 17, 33, 49, 65, 81, and 97.
- Level 2 shape repeats at Levels 18, 34, 50, 66, 82, and 98.
- Level 3 shape repeats at Levels 19, 35, 51, 67, 83, and 99.
- Level 16 shape repeats at Levels 32, 48, 64, 80, and 96.

Neal's established observation is:

**Once the transition-rendering behavior is determined for the 16 original tube shapes, that behavior repeats in later blocks of 16. The later blocks change color schemes, not fundamental transition geometry or animation behavior.**

Treat this as a project requirement.

Do not independently calibrate transition geometry for all 99 levels.

Do not duplicate the same tube-shape rendering definitions across later level blocks.

Determine whether the original arcade uses:

- One common transition algorithm for all tube shapes.
- One shared algorithm with shape-specific geometry or parameters.
- Distinct rendering behavior for particular tube shapes.

Do not assume the answer in advance.

Prefer a shared implementation with reusable shape data wherever supported.

## 3. Accepted transition behavior to preserve

The existing C# transition already implements accepted behavior.

Preserve the following unless compelling ROM evidence identifies a starfield- or approach-specific fidelity correction for a later implementation milestone:

- The Blaster exits the completed tube.
- The next tube appears distant.
- The approaching tube grows toward its normal gameplay presentation.
- The Blaster remains visible around the approaching tube.
- Spinner movement remains responsive during the approach.
- The transition includes the starfield.
- The starfield fades before the next level begins.
- `SUPERZAPPER RECHARGE` remains visible as appropriate.
- Score, lives, and other HUD behavior remain intact.
- Normal level progression remains unchanged.
- Existing gameplay mechanics and timing remain unchanged.

Earlier transitions use blue stars.

Starting with the transition after Level 5, the starfield uses white, red, green, and blue.

Investigate the original color-selection mechanism without assuming the existing C# implementation is exact.

Do not change accepted presentation during this investigation.

## 4. Evidence hierarchy

Use evidence in this order:

### A. Atari ROM and disassembly

Primary technical authority.

The public ROM-derived disassembly is already available locally in the Tempest project.

Use the project-local disassembly.

Do not search the internet for a duplicate.

Identify relevant:

- Transition state handling.
- Starfield generation.
- Starfield coordinate updates.
- Vector drawing routines.
- Tube projection and scaling.
- Perspective transformations.
- Timing counters.
- Color-selection logic.
- Shape-dependent parameters.

### B. Direct arcade observations

Neal's established MAME observations are authoritative visual evidence.

Distinguish what has been directly observed from what remains uncertain.

### C. Existing C# implementation

Identify which behavior is already accepted and which rendering details are placeholder approximations.

### D. Mark Incitti's implementation

Use as a secondary engineering reference.

It may help explain rendering algorithms or coordinate transformations.

Do not allow Incitti's implementation to override ROM-backed behavior or Neal's direct arcade observations.

## 5. Investigate the current C# transition architecture

Identify the relevant source components for:

- Level completion.
- Tube exit.
- Starfield activation.
- Starfield rendering.
- Next-tube selection.
- Approaching tube geometry.
- Projection and scaling.
- Transition animation timing.
- Blaster placement.
- Color selection.
- Transition completion.

Determine:

1. Which algorithms are shared with ordinary gameplay rendering.
2. Which transformations are transition-specific.
3. Which parameters are shape-specific.
4. Which parameters are level-specific.
5. Which values are hardcoded approximations.
6. Which behaviors have already received manual acceptance.
7. Which calculations may be duplicated unnecessarily.

Do not modify the source.

Do not assume that a hardcoded value is incorrect merely because it is hardcoded.

Classify each relevant approximation according to available evidence.

## 6. Original starfield generation

Investigate how the arcade generates stars.

Determine where supported:

- Number of stars.
- Initial positions.
- Position distribution.
- Random or deterministic generation.
- Coordinate representation.
- Star lifetime.
- Regeneration or recycling.
- Brightness.
- Color selection.
- Vector drawing characteristics.

Determine whether the starfield is:

- A fixed set of points transformed over time.
- A generated or regenerated collection.
- A ROM-defined sequence.
- Another established mechanism.

Do not invent an algorithm when ROM evidence is inconclusive.

Identify exact routines, data tables, and relevant addresses where possible.

## 7. Starfield movement and animation

Investigate:

- Direction of apparent movement.
- Speed and acceleration.
- Perspective effects.
- Apparent depth.
- Relationship to tube approach.
- Whether stars move relative to the screen center or another origin.
- Whether star movement depends on tube shape.
- Whether stars change size or brightness.
- Whether stars disappear at boundaries.
- Whether stars are regenerated during the transition.

Determine whether star motion is tied to:

- A common transition counter.
- Tube approach scale.
- Independent starfield timing.
- Another ROM-backed state variable.

Do not assume a conventional outward-moving starfield.

## 8. Starfield visibility and colors

Investigate:

- When stars first become visible.
- Whether stars begin during tube exit or only during approach.
- Whether visibility changes gradually.
- When stars disappear.
- Whether fading is implemented through intensity, object removal, or another mechanism.
- Whether the starfield is suppressed near the end of the approach.

Investigate the accepted color progression:

- Blue-only early transitions.
- Multicolor transitions beginning after Level 5.

Determine whether color selection depends on:

- Current level.
- Destination level.
- Transition phase.
- A ROM color table.
- Another mechanism.

Do not invent additional color rules.

## 9. Approaching tube rendering

Investigate the original arcade's next-tube presentation.

Determine:

- How the next tube is selected.
- How its geometry is represented.
- How its initial apparent size is determined.
- How its position is calculated.
- How it grows during approach.
- Whether growth is linear, nonlinear, or table-driven.
- Whether perspective changes independently of scale.
- Whether tube depth affects the transformation.
- Whether open and enclosed tubes use different behavior.
- How the approaching tube reaches its normal gameplay geometry.

Identify whether the approach reuses ordinary tube geometry with a transformation or uses a separate representation.

Prefer ROM-backed coordinate mathematics over visual curve fitting.

Do not derive arbitrary constants from screenshots.

## 10. Relationship between starfield and tube approach

This is a central investigation requirement.

Determine whether the original arcade uses shared or independent mechanisms for:

- Starfield movement.
- Tube scaling.
- Tube perspective.
- Transition duration.
- Approach progression.

Identify any common counters, transforms, or coordinate origins.

Determine whether stars and tube geometry are rendered in the same coordinate system.

Investigate whether the apparent movement of the starfield and growth of the tube are mathematically related.

Do not assume they are independent.

Do not assume they share a transformation.

Establish the relationship from evidence.

## 11. Blaster presentation and transition composition

Investigate how the original arcade positions and renders the Blaster during the approach.

Determine:

- Whether the Blaster uses the approaching tube's rim geometry.
- Whether its apparent size changes with the tube.
- Whether its lane position follows the same geometry transformation.
- Whether spinner movement uses ordinary lane-selection rules.
- Whether the Blaster's rendering transformation differs from the tube's.

Also investigate:

- Draw ordering.
- Starfield overlap with tube geometry.
- HUD presentation.
- Recharge-message placement.
- Transition completion.
- Final alignment with ordinary gameplay rendering.

Preserve accepted Blaster input behavior.

Do not change gameplay control or collision geometry.

## 12. Compare all 16 tube shapes

Determine whether the original transition algorithm behaves consistently across the complete 16-shape cycle.

For each shape, identify:

- Open or enclosed geometry.
- Relevant shape-specific parameters.
- Whether the same approach transformation applies.
- Any ROM-backed special cases.
- Any unresolved rendering differences.

Avoid 16 independent investigations if one shared routine and reusable shape data establish the answer.

Group equivalent cases.

Investigate shape-specific exceptions only when evidence indicates they exist.

### Required cycle-boundary checks

Consider:

- Level 16 to Level 17.
- Level 32 to Level 33.
- Level 48 to Level 49.
- Level 64 to Level 65.
- Level 80 to Level 81.

Determine whether the rendering behavior repeats while the color scheme changes.

Do not implement per-level duplicates.

## 13. Bounded MAME observation

Use direct MAME observation only where necessary to resolve important questions that remain unanswered by ROM and source analysis.

The known playable arcade set is:

`tempest2`

The known MAME installation is:

`C:\Users\nrnob\Downloads\MAME089\`

MAME must run with the correct working-directory configuration so its ROMs resolve.

Do not spend time rediscovering this setup.

If existing MAME MCP functionality is available and operational, reuse it.

Do not modify MAME MCP.

Do not launch a broad MAME tooling investigation.

Do not perform repeated manual gameplay.

Do not require Neal to interact with the game during this investigation.

If the necessary observation cannot be obtained through existing bounded tools, document the gap.

Do not block the entire investigation on perfect MAME instrumentation.

## 14. Image and frame analysis restriction

No images or video frames are provided or specifically identified for analysis in this task.

Therefore:

**Do not search for, enumerate, open, inspect, capture, batch-process, or analyze repository screenshots, images, video frames, contact sheets, or unknown visual assets.**

Do not generate screenshot comparison datasets.

Do not launch automated image-analysis pipelines.

If direct visual evidence would materially improve the investigation, identify the specific observation needed and request Neal's authorization for a later bounded task.

Source-code, ROM, mathematical, and non-image telemetry analysis remain authorized.

## 15. Preserve accepted presentation

Do not modify:

- Production gameplay.
- Tube collision geometry.
- Enemy behavior.
- Blaster movement rules.
- Level progression.
- Existing recorded-input behavior.
- Score and lives.
- Super Zapper.
- Accepted ordinary gameplay rendering.
- The adaptive Test Player.
- Enemy-firing timing.

Do not reopen previous portrait-projection investigations.

Do not recalibrate ordinary gameplay tube perspective.

This milestone concerns the transition presentation.

If the transition uses shared rendering code, identify how a future correction can remain isolated from ordinary gameplay.

Do not implement the correction yet.

## 16. Recommended implementation architecture

After completing the evidence analysis, propose a maintainable architecture.

Address:

### Shared rendering

Which algorithms should be shared across all tube shapes?

### Shape-specific data

Which parameters should be defined once for each of the 16 shapes?

### Level color schemes

How should later level blocks reuse geometry while applying their established colors?

### Transition state

Which timing and animation state should be shared?

### Rendering isolation

How should transition-specific transforms avoid affecting ordinary gameplay?

### Compatibility

How should the implementation preserve:

- Existing input behavior.
- Recording and playback.
- Headless simulation.
- Current presentation options.
- Existing transition timing.
- Level progression.

Prefer a small number of reusable components.

Do not introduce a separate transition renderer for every level.

Do not redesign the entire graphics architecture.

## 17. Identify placeholder approximations

Produce a concise inventory of the current C# transition approximations.

For each significant approximation, report:

1. Current implementation.
2. Relevant source location.
3. Intended visual effect.
4. Available ROM evidence.
5. Available arcade evidence.
6. Whether a correction is justified.
7. Proposed replacement approach.
8. Confidence level.

Distinguish:

- Confirmed mismatch.
- Likely mismatch.
- Acceptable existing behavior.
- Unresolved question.

Do not label something defective merely because it differs from Incitti's implementation.

## 18. Recommended implementation sequence

Propose a bounded implementation plan.

Prefer a small number of coherent stages.

Possible stages include:

1. Establish shared ROM-backed transition timing and transforms.
2. Correct starfield generation and movement.
3. Correct approaching-tube projection and scaling.
4. Integrate Blaster and transition composition.
5. Validate the 16-shape cycle and later color reuse.

These are candidate stages, not mandatory implementation divisions.

If the ROM establishes one unified algorithm, recommend implementing it coherently rather than artificially splitting tightly coupled behavior.

Identify:

- Expected source files.
- Required regression tests.
- Manual visual acceptance criteria.
- Important implementation risks.
- Any evidence gaps requiring Neal's decision.

Do not implement any stage during this investigation.

## 19. Validation recommendations

Recommend focused automated tests covering:

- Transition state progression.
- Starfield determinism where applicable.
- Starfield activation and disappearance.
- Star movement and coordinate bounds.
- Approaching-tube scale progression.
- Shared shape geometry.
- Correct 16-shape reuse.
- Later-block color selection.
- Blaster lane positioning during approach.
- Final transition-to-gameplay alignment.
- Recording/playback compatibility.

Automated tests should validate mathematical and state invariants.

Manual visual acceptance remains necessary for arcade fidelity.

Do not claim that automated tests establish visual equivalence to MAME.

Do not run broad solution suites.

## 20. Repository protection

Use the current active source.

The latest verified committed baseline is:

`cd6add904f85806f5670e85c6a3895d024327581`

The previous cleanup reported:

- Clean tracked worktree.
- Empty Git index.
- Local `master` synchronized with `origin/master`.
- Intentionally preserved untracked historical files.

Verify the current state without altering it.

Do not:

- Reset.
- Clean.
- Stash.
- Delete files.
- Create another worktree.
- Stage.
- Commit.
- Push.

Do not investigate unrelated historical artifacts.

Do not treat unrelated files merely open in VS Code as task input.

Follow existing Windows-security and stall self-stop instructions.

All potentially long operations must have explicit bounds.

## 21. Investigation report

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired investigation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

### Required report structure

**A. Executive findings**

Summarize the original arcade transition-rendering approach and the principal differences from C#.

**B. Current C# architecture**

Identify the existing rendering components and placeholder approximations.

**C. ROM-backed starfield behavior**

Describe generation, movement, colors, visibility, and timing.

**D. ROM-backed approaching-tube behavior**

Describe geometry, projection, scaling, and timing.

**E. Shared transition composition**

Explain relationships between starfield, tube, Blaster, and transition state.

**F. Sixteen-shape reuse**

Identify shared algorithms, shape-specific parameters, and later-level color reuse.

**G. Evidence classification**

Separate confirmed ROM facts, arcade observations, reference-derived information, project decisions, and unresolved questions.

**H. Recommended architecture**

Provide the preferred maintainable C# approach.

**I. Implementation plan**

Identify bounded stages, expected files, regression safeguards, and manual acceptance criteria.

**J. Open questions**

List only uncertainties that materially affect implementation.

**K. Repository disposition**

Confirm:

- Investigation only.
- No rendering implementation changes.
- No production gameplay changes.
- No staging, commit, or push.
- Unrelated worktree contents preserved.

Keep the report useful and proportional.

Do not produce an exhaustive disassembly transcript.

## 22. Completion criteria

The investigation is complete when:

1. Current C# transition rendering is understood.
2. Placeholder approximations are identified.
3. Original starfield behavior is investigated using local ROM evidence.
4. Original approaching-tube rendering is investigated.
5. Their timing and coordinate relationships are established where possible.
6. Blaster and transition composition are examined.
7. Shared versus shape-specific behavior is classified.
8. The 16-shape reuse requirement is addressed.
9. Later-level color-scheme reuse is addressed.
10. A maintainable implementation architecture is recommended.
11. A bounded implementation and validation plan is provided.
12. Important uncertainties are identified without speculation.
13. No gameplay or rendering implementation changes occur.
14. No image or frame analysis occurs.
15. No Git commit or push occurs.
16. The investigation report is complete.

Stop after the investigation and recommendation.

Neal will review the findings before authorizing implementation.

TEMPEST-END-COMPREHENSIVE-ARCADE-TRANSITION-RENDERING-INVESTIGATION