# Level 200 Erroneous Rim-Height Pulsar Eligibility Correction

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Verify exactly one valid standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current local `.github/copilot-instructions.md`.

If the precheck fails, STOP before project or repository action.

Read and follow the current local project instructions.

# Task class

**SMALL LEVEL-200-ONLY BUGFIX.**

Correct an established conceptual error in the Level 200 Pulsar destructive-lane eligibility rule.

Do not redesign rendering.

Do not change the current renderer architecture again.

Do not change production Level 17.

Do not change production Levels 1–99.

Do not restore white/green alternation yet.

Do not stage, commit, or push.

# Established defect

The current Level 200 implementation incorrectly requires a Pulsar to reach the outer rim before its lane may receive the destructive Pulsar presentation.

Current Level-200-only settled gate includes:

`pulsar.Height >= Level.Depth`

This is wrong.

Neal has manually confirmed the consequence in the real C# game:

- below-rim Level 200 Pulsars do not produce the unsafe lane presentation;
- once a Pulsar reaches the rim, its lane can turn white during a pulse;
- that behavior is reproducible;
- that behavior is not the intended arcade behavior.

This manually confirms that the Level-200-only rim-height requirement is the active defect.

# Correct conceptual interpretation

Neal's earlier phrase that a Pulsar must be "fully landed on the lane" was incorrectly translated into:

> Pulsar has reached the outer rim.

That is not what "fully landed on the lane" means.

The intended meaning is:

> The Pulsar has completed its lateral transition between lanes and is now unambiguously occupying one lane.

A Pulsar may therefore:

- be below the rim;
- be climbing through the tube;
- be associated with one definite lane;
- become destructive during the shared pulse.

Outer-rim arrival is not required.

# Known-good Level 17 reference

Current production Level 17 uses:

`Pulsar.IsLanePulsing(height, pulsing) => height > 16 && pulsing`

The renderer's Level 17 path applies no additional rim-settlement gate.

The recent live observation establishes:

- Level 17 tick 76;
- Pulsing = true;
- Pulsar height = 21;
- Pulsar state = Climbing;
- `height > 16` = true;
- `IsPulsingLane` = true.

This is the correct conceptual model for below-rim pulse eligibility.

Do not change Level 17.

# Target Level 200 rule

Level 200 should use the same basic Level 17 pulse/depth eligibility:

**global destructive pulse active AND Pulsar height > 16**

with only the necessary exclusion for an actual lateral lane transition.

The intended concept is:

## Eligible

A Pulsar is eligible to make its lane unsafe when:

- Level 200 shared destructive pulse is active;
- Pulsar height > 16;
- Pulsar occupies one definite lane;
- Pulsar is not currently transitioning laterally between lanes.

Examples expected to be eligible when otherwise consistent with existing Pulsar semantics:

- Climbing while occupying one lane;
- Descending while occupying one lane;
- another clearly single-lane settled state if current state-machine semantics require it.

## Ineligible

A Pulsar is not eligible when:

- height <= 16;
- global hazard is inactive;
- Pulsar is actively flipping/pivoting between lanes;
- Pulsar is in a state whose lane ownership is genuinely ambiguous.

Do not use outer-rim arrival as an eligibility test.

# First inspect the Pulsar state machine

Before editing the gate, inspect current Pulsar states and determine which states actually mean:

1. definitely occupying one lane;
2. actively transitioning between lanes;
3. paused as part of a lane transition;
4. rim-specific but definitely occupying a lane;
5. terminal/noninteractive.

Do not infer state meaning from names alone.

Trace actual state transitions and edge ownership.

The correction must exclude the real lateral-transition states, not merely one enum label selected by guess.

# Preferred minimal correction

Correct `PulsarPresentationPolicy.IsSettledLaneEligible` or the current Level-200-specific equivalent.

Remove:

`pulsar.Height >= Level.Depth`

Replace it with the same effective below-rim depth threshold used by the working Level 17 pulse presentation:

`pulsar.Height > 16`

plus the narrowly justified lateral-transition-state exclusion.

Do not create another layer of eligibility logic.

If `Pulsar.IsLanePulsing` can be safely reused as the Level 17 shared semantic foundation, prefer reusing it rather than duplicating the `> 16` rule.

The Level-200-specific rule should ideally become conceptually:

`Pulsar.IsLanePulsing(...) && !IsActivelyTransitioningBetweenLanes(...)`

using existing state semantics.

Choose clean code consistent with the current architecture.

# Preserve all current rendering work

Do not modify the renderer except where mechanically necessary to consume the corrected eligibility decision.

Preserve:

- known-good shared Level 17 lane rendering path;
- Level 200 reuse of that path;
- current solid-white Level 200 diagnostic lane color;
- near/top rim suppression through the shared path;
- safe restoration;
- Level 17 production pulse color behavior.

The rendering path has already received too many speculative changes.

This task fixes the input predicate.

# Preserve current Level 200 timing

Do not change:

- total cycle candidate = 72 C# updates;
- destructive interval candidate = 16 C# updates;
- safe interval = 56 updates;
- nominal cycle calibration = 1200 ms;
- nominal hazard calibration = approximately 266.667 ms;
- audio rate = 1.0.

Do not revisit whether MAME AVI frames equal C# simulation updates.

Frame-perfect equivalence is not required.

# Preserve deformation

Do not change:

- one deformation cycle per global cycle;
- one full peak;
- full peak reached at destructive pulse start;
- full peak held for complete hazard;
- spatial Pulsar movement continues during peak hold;
- one flat/minimum region;
- rebuild toward next peak.

# Preserve glyph colors

Keep:

- safe Pulsar glyph = yellow;
- destructive Pulsar glyph = white.

The brief yellow/white transition fade remains deferred.

# Preserve solid-white diagnostic rails

For this correction, retain:

- unsafe eligible lane boundaries = solid white;
- no white/green alternation yet.

This makes the manual result unmistakable.

Once the eligibility bug is confirmed fixed, white/green can be restored separately.

# Near/top rim behavior

When the corrected below-rim Level 200 Pulsar becomes eligible during a destructive pulse:

- both longitudinal boundaries of the occupied lane must use the current solid-white diagnostic presentation;
- the near/top outer-rim connector spanning that lane must be omitted.

This must occur even though the Pulsar itself is below the rim.

That is intentional.

The Pulsar's depth does not define whether the outer-rim lane connector is suppressed.

The lane warning represents that lane's destructive pulse state.

# Mid-flip behavior

Preserve Neal's arcade observation:

A Pulsar actively flipping between lanes is not destructive during that transition.

Therefore:

- no unsafe lane presentation while active lateral transition is underway;
- no near/top rim suppression for an ambiguous mid-flip lane;
- no destructive lane collision from that Pulsar during the actual transition.

After the Pulsar completes the lateral transition and firmly occupies the destination lane, normal pulse eligibility resumes according to hazard and height.

# Required pre-fix reproduction

Before production edit, add a focused regression demonstrating the actual defect.

Construct a Level 200 Pulsar that is:

- below outer rim;
- above height 16;
- clearly occupying one lane;
- in an eligible single-lane state such as Climbing;
- global hazard active.

Prove pre-fix:

- Level 17 semantic pulse eligibility is true;
- Level 200 `IsSettledLaneEligible` is false specifically because of `Height >= Level.Depth`.

Then apply the correction.

The report must identify the failed component explicitly.

# Required post-fix unit tests

## Below-rim climbing Pulsar

For Level 200:

- height 17+;
- Climbing;
- one definite EdgeIndex;
- destructive pulse active.

Expected:

- eligible = true.

Test several below-rim heights, including:

- just above threshold;
- mid-tube;
- near-rim but still below `Level.Depth`.

## Height threshold

Verify:

- height 16 = not eligible;
- height > 16 = eligible when state/hazard permit.

Match Level 17's strict threshold semantics.

## Lateral transition

For every state that represents actual lateral transition:

- eligibility = false;
- regardless of height > 16.

## Completed transition

Immediately after completing the lane transition into a definite lane:

- eligibility may become true if hazard remains active and height > 16.

## Rim

A rim Pulsar may still be eligible while pulse active, but only because it satisfies the ordinary lane/pulse criteria.

Do not special-case rim height as the trigger.

# Required live-UI validation

This is mandatory.

Use the newly established bounded UI observability tools.

Do not stop at unit/headless tests.

After the correction:

1. fresh non-incremental Release build;
2. run Level 200 through a bounded real UI session;
3. automatically find a destructive-pulse tick containing a Pulsar:
- height > 16;
- height < Level.Depth;
- definite single-lane state;
- corrected eligibility = true;
4. capture the real final Raylib framebuffer at that exact tick;
5. inspect the screenshot.

The captured Pulsar must be demonstrably below the outer rim.

# Live visual acceptance gate

VSC must itself confirm from the captured Level 200 screenshot:

- the below-rim Pulsar is white during the destructive pulse;
- its occupied lane's two long boundaries visibly become solid white;
- that lane's near/top rim connector is absent;
- unrelated lanes retain ordinary presentation.

Do not report the task ready for Neal if the actual captured framebuffer does not show these changes.

If runtime state says eligible but the pixels still do not change:

STOP.

Report a rendering discrepancy.

Do not make another speculative renderer correction in this task.

# Safe-state capture

Also capture a nearby safe state for the same or equivalent below-rim Pulsar if practical.

Verify:

- Pulsar glyph yellow;
- lane boundaries ordinary;
- near/top rim connector present.

This provides the direct safe/unsafe A/B evidence we've been missing.

# Level 17 protection

Do not alter Level 17.

Run its focused regression tests.

If practical, retain an existing known-good Level 17 live screenshot as reference, but this correction does not require further Level 17 rendering experimentation unless shared code unexpectedly changes.

# Recording and playback

Preserve Level 200 recording/playback.

Run the existing round-trip regression.

Visible playback must use the corrected eligibility rule.

A recorded below-rim destructive Pulsar state must render consistently during visible playback.

Headless playback must restore identical simulation eligibility.

Do not change recording schema.

# Runtime smoke

Run Level 200 through a bounded smoke covering:

- first Pulsar safe initialization;
- below-rim Pulsar >16;
- destructive pulse while below rim;
- visible unsafe lane eligibility;
- pulse end;
- continued climbing;
- lane flip;
- transition exclusion;
- completed lane transition;
- later pulse eligibility;
- death/re-entry;
- Pulsar-only identity.

Any exception or Tanker/non-Pulsar actor is failure.

# Frozen production behavior

Levels 1–99 remain frozen.

Do not change:

- Level 17 pulse predicate;
- production Pulsar collision;
- production rendering;
- production colors;
- production timing;
- production audio;
- later timing families.

The fix is limited to correcting the erroneous Level-200-only interpretation.

# Manual handoff

Do not require Neal to discover whether the fix works before VSC has inspected the captured framebuffer.

After successful live-UI validation, provide:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

and the current record/playback commands.

Ask Neal to confirm:

1. below-rim settled Pulsars now visibly mark their lanes white during destructive pulse;
2. near/top rim connector disappears for those lanes;
3. safe state restores ordinary rails;
4. mid-flip Pulsars remain non-destructive;
5. timing/deformation/audio still look correct.

# Required records

Save:

`AI-Logs/Prompts/2026-12-09-level200-remove-erroneous-rim-height-pulsar-eligibility-prompt.md`

Create:

`AI-Logs/Reports/2026-12-09-level200-remove-erroneous-rim-height-pulsar-eligibility-report.md`

The report must include:

- Neal's explicit correction of the conceptual misunderstanding;
- Neal's manual confirmation that current C# activates lane presentation when a Pulsar reaches the rim;
- exact pre-fix predicate;
- state-machine interpretation;
- exact first false predicate component;
- minimal source correction;
- pre/post focused tests;
- exact below-rim live-validation tick;
- Pulsar height/state/edge at capture;
- safe screenshot path/hash;
- destructive screenshot path/hash;
- objective pixel/visual findings;
- confirmation VSC actually saw the white rails and missing top connector;
- Level 17 protection;
- recording/playback regression;
- runtime smoke;
- files changed;
- manual command;
- manual acceptance PENDING;
- white/green restoration still deferred;
- no staging, commit, or push.

# Validation

Run bounded:

1. pre-fix eligibility reproduction;
2. state-semantic tests;
3. strict >16 threshold tests;
4. below-rim eligible tests;
5. mid-flip exclusion tests;
6. completed-flip eligibility tests;
7. Level 17 focused regressions;
8. Level 200 focused suite;
9. fresh Release build;
10. bounded Level 200 live-UI capture at a below-rim destructive eligible tick;
11. screenshot inspection;
12. recording/playback regression;
13. Level 200 runtime smoke;
14. full solution suite;
15. `git diff --check`.

# Stop conditions

Stop when:

1. the erroneous `Height >= Level.Depth` requirement is proven as the pre-fix blocker;
2. the requirement is removed from Level 200 eligibility;
3. Level 200 preserves the strict `height > 16` foundation;
4. actual lateral transition remains excluded;
5. below-rim single-lane Pulsars become eligible during hazard;
6. the real final framebuffer is captured at such a state;
7. VSC visibly confirms white lane boundaries and missing near/top rim connector;
8. safe state visibly restores ordinary presentation;
9. timing/deformation/audio remain unchanged;
10. record/playback remains intact;
11. Level 17 remains unchanged;
12. production Levels 1–99 remain unchanged;
13. validation passes;
14. paired reports are complete;
15. Neal receives the manual retest command.

Do not restore white/green alternation yet.

Do not implement transitional color fading.

Do not perform another renderer redesign.

Do not commit or push.

TEMPEST-END-LEVEL200-REMOVE-ERRONEOUS-RIM-HEIGHT-PULSAR-ELIGIBILITY-COMPLETE