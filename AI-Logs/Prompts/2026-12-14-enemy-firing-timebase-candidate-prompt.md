READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

FAIL-CLOSED COMPLETION-TOKEN CHECK

Before using tools, opening/searching project files, running commands, or taking any repository action:

1. Locate the unique completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with "TEMPEST-END-" appears on a line by itself in the user-provided task.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after the TEMPEST-END- prefix.
4. VS Code/agent-generated reminders, tagged-file information, attachment metadata, workspace context, or other system-generated context may appear after the user's token and do not invalidate it.
5. This check exists to detect an incomplete or truncated user task, not appended agent context.
6. If exactly one complete standalone TEMPEST-END- token cannot be established, STOP before any project/repository action and explain why.

TASK TYPE

Bounded candidate implementation: correct the Tanker/Spiker firing-opportunity timebase identified by the completed firing-cadence investigation, while preserving the global 60-Hz simulation and enabling controlled manual arcade/MAME calibration.

This is NOT a closeout.

Do not commit or push.

Manual acceptance remains pending.

AUTHORITY AND REQUIRED STARTING EVIDENCE

Read and honor the current repository instructions first.

Then read the current firing candidate source and the directly relevant recent firing investigation/implementation records, especially:

AI-Logs/Reports/2026-12-14-firing-cadence-playback-divergence-investigation-report.md
AI-Logs/Reports/2026-12-14-shared-enemy-firing-governor-implementation-report.md

Read their paired prompts where necessary to understand scope and provenance.

Use the current production source, durable Tempest behavior/development documentation where relevant, and the project-local Atari disassembly as the primary engineering evidence.

Treat current worktree state carefully. Preserve all pre-existing unrelated modifications and untracked material.

Do not assume historical AI-Log findings remain authoritative where current source, durable documentation, or later corrective evidence supersedes them.

ESTABLISHED CURRENT-CANDIDATE FINDINGS

The completed investigation established the following facts about the current shared EnemyFiringGovernor candidate:

1. The first captured accepted lvl1-16 playback divergence occurs at recording boundary 1989 during Level 3 / Playing.

2. At that boundary, the candidate creates a Tanker projectile while the committed baseline has no enemy projectile.

3. In the deterministic Level 3 candidate replay, Tanker original slot 0 fires at boundaries:

1989
2069
2144

This deterministically reproduces a three-shot Tanker.

4. Production Tankers using the shared governor are evaluated once per eligible active 60-Hz simulation update.

5. Production Spikers using the shared governor are likewise offered a firing opportunity once per eligible active simulation update.

6. Successful firing reloads ShotDelayTicks.

7. ShotDelayTicks currently advances/counts in eligible host simulation updates.

8. Once an actor becomes ready, pressure rejection does not reload the delay. The actor can therefore retry on subsequent eligible firing evaluations.

9. Shared projectile capacity limits simultaneous enemy projectiles, not total lifetime shots by an individual Tanker.

10. The global C# simulation step remains 1/60 second.

11. The Atari ROM firing path is processed through enm_shoot once per applicable state_04 pass.

12. The ROM main-loop evidence gives a NOMINAL gate calculation of approximately 27.34375 state passes per second.

13. That 27.34375 figure is NOT a runtime measurement of MAME or the original arcade machine. The exact effective state_04 runtime cadence remains unresolved.

14. Raw Atari-derived holdoff values are currently being interpreted as host 60-Hz update counts.

15. This produces a materially shorter nominal wall-time holdoff than applying equivalent counts at the nominal Atari state_04 cadence.

16. The ROM performs the firing random-threshold evaluation before searching for a free projectile slot.

17. The current C# shared governor checks capacity before consuming the random value.

18. The accepted lvl1-16 recording/profile divergence is an expected deterministic consequence of changed firing behavior/RNG consumption and must NOT be repaired by regenerating or modifying the accepted recording.

NEW MANUAL EVIDENCE

Neal manually tested the shared-governor candidate before this task.

Observed behavior:

- Spikers now fire.
- Tankers fire substantially more frequently than before.
- Individual Tankers are now frequently observed firing three shots.
- Previously, the excessive C# behavior was mainly frequent two-shot Tankers.
- Neal's overall observation is that there are now even more enemy projectiles in the tube than before.
- lvl1-16 playback becomes visibly very broken by Level 4, where Spikers first appear, although the deterministic investigation established that the first divergence actually occurs during Level 3.

ARCADE/MAME MANUAL REFERENCE

Neal's repeated MAME observations remain the manual arcade-fidelity reference:

- Tankers generally appear to fire once.
- Neal mainly observes an individual Tanker firing a second time near the end of a wave when few enemies remain.
- Neal has not observed an individual enemy fire more than two shots.
- A Tanker and a Spiker may both fire in the same lane, so a lane containing four total enemy projectiles does not establish that one actor fired four times.

Do not convert these observations into an artificial per-Tanker ammunition or lifetime-shot limit.

The previous investigation found no ROM support for such a Tanker-specific lifetime limit.

PRIMARY OBJECTIVE

Implement the smallest maintainable correction at the FIRING-OPPORTUNITY / TIMEBASE layer so that Tanker and Spiker firing decisions no longer implicitly occur at every eligible 60-Hz simulation update.

The global game simulation MUST remain 60 Hz.

The firing governor's ROM-backed pressure and retry semantics should remain intact unless this task explicitly authorizes a related correction.

The implementation must provide a controlled way for Neal to manually evaluate firing cadence against MAME without requiring another source-code edit for each calibration attempt.

Do not claim that any numeric cadence is arcade-correct until Neal manually accepts it.

DESIGN REQUIREMENT — SEPARATE FIRING OPPORTUNITY CADENCE FROM SIMULATION RATE

Introduce a shared, explicit firing-opportunity scheduler/timebase for production enemy firing.

The scheduler must:

1. Operate within the existing 60-Hz simulation without changing the global simulation frequency.

2. Determine when a ROM-style enemy-firing opportunity/pass occurs.

3. Advance Tanker/Spiker shot-delay state only on those firing-opportunity passes rather than on every 60-Hz host simulation update.

4. Evaluate ready Tankers/Spikers through the shared EnemyFiringGovernor only on those firing-opportunity passes.

5. Preserve deterministic behavior for a fixed seed, fixed input sequence, and fixed firing-opportunity configuration.

6. Avoid drift-prone or frame-rate-dependent wall-clock logic.

7. Use a maintainable fixed-step/fractional scheduling representation appropriate to the existing architecture.

Do not implement this as Thread.Sleep, Stopwatch-driven gameplay, rendering-frame timing, or other nondeterministic wall-clock scheduling.

Do not change the global simulation step.

DIAGNOSTIC/CALIBRATION OPTION

Provide a development/diagnostic command-line option that allows Neal to adjust the firing-opportunity cadence for manual comparison without rebuilding.

Preferred name:

--enemy-firing-hz

Use that name unless the current CLI architecture establishes a materially better existing naming convention.

The option must:

- apply to the shared production Tanker/Spiker firing-opportunity scheduler;
- accept a sensible positive floating-point cadence;
- preserve deterministic scheduling for a given value;
- validate invalid/zero/negative values safely;
- remain a diagnostic override rather than an assertion of arcade truth;
- work on normal applicable production levels, not merely a synthetic diagnostic level.

Select a reasonable default candidate based on the investigation evidence, but classify it explicitly as a PROJECT TRANSLATION / candidate calibration value, NOT ROM-exact arcade timing.

The nominal ROM-derived 27.34375 state passes/sec MAY be used as the initial candidate/default if implementation evidence supports doing so.

However:

DO NOT describe 27.34375 Hz as a measured MAME/arcade runtime rate.

DO NOT invent additional precision or claim that this value is final.

If the implementation architecture makes another equivalent representation substantially cleaner, document it and preserve the same externally testable behavior.

SHOT-DELAY SEMANTICS

The firing scheduler should preserve the ROM-relevant semantic relationship:

- firing opportunity/pass occurs;
- applicable actor shot delay advances/decrements on that opportunity;
- an actor whose delay remains active cannot fire;
- once ready, applicable pressure/random/slot logic is evaluated on firing opportunities;
- successful shot allocation reloads the configured holdoff;
- pressure/random rejection does not reload the holdoff;
- lack of a projectile slot does not reload the holdoff.

Do not autonomously change the existing raw holdoff values unless code investigation proves that a separate value correction is required to make the new timebase semantic coherent.

The purpose of this task is primarily to correct WHAT COUNTS AS A FIRING OPPORTUNITY, not to manually tune every holdoff.

If a raw holdoff must be changed for a strictly mechanical translation reason, stop and report the evidence before broad tuning.

ROM ORDERING CORRECTION

The completed investigation established an additional ordering discrepancy:

ROM:
random/pressure threshold evaluation occurs before searching for a free projectile slot.

Current shared C# governor:
capacity is checked before consuming the random draw.

Correct the shared governor ordering to reproduce the established ROM semantic order, provided current-source verification confirms the investigation finding.

Required intended semantic:

1. actor passes applicable shot-delay/lifecycle/height eligibility;
2. pressure/random decision occurs;
3. if accepted, search/check shared projectile capacity;
4. successful allocation reloads holdoff;
5. random rejection does not reload holdoff;
6. no available slot does not reload holdoff.

Preserve modern maintainable C# structure. Do not transliterate the 6502 implementation unnecessarily.

Because this ordering changes deterministic RNG consumption under saturation, add explicit tests protecting the intended ordering.

Do not attempt to preserve old RNG consumption merely to keep lvl1-16 playback matching.

TANKER REQUIREMENTS

Tankers must continue using the shared production firing governor.

Do NOT:

- restore the legacy independent Tanker firing implementation;
- introduce a Tanker-specific lifetime ammunition limit;
- hard-code one-shot or two-shot Tankers;
- tune Tanker climb speed;
- alter Tanker cargo behavior;
- alter Tanker admission/hatching;
- alter Tanker death/release behavior.

The current three-shot behavior should be reduced only as a natural consequence of correcting the firing opportunity/timebase if that is what the evidence produces.

Do not add special rules whose purpose is merely to force manual observations numerically.

SPIKER REQUIREMENTS

Production Spikers must continue to fire through the shared production governor.

Do NOT restore the prior practical behavior where production Spikers failed to fire.

Preserve existing Spiker:

- movement;
- growth;
- retreat/re-entry;
- lane behavior;
- identity/lifecycle behavior.

The exact ROM $0283/$80 Spiker suppression mapping remains unresolved.

Do not invent a new mapping in this task unless current source/disassembly analysis establishes it unambiguously and it is required for this implementation.

Otherwise preserve the existing candidate lifecycle translation and record the unresolved mapping in the report.

FLIPPER SCOPE

Do not redesign Flipper firing in this task.

If the shared opportunity scheduler structurally must encompass Flippers to reproduce a genuinely shared ROM firing cadence, STOP before broadening behavior and report the architectural/evidence issue unless current repository design already clearly establishes that integration as necessary and safe within this authorized firing-timebase correction.

Do not silently change accepted Flipper firing cadence as collateral work.

GLOBAL TIMING EXCLUSION

Do NOT change:

- the global 60-Hz simulation;
- fixed-step gameplay architecture;
- player movement timing;
- enemy movement speeds;
- projectile movement speed;
- Pulsar timing;
- Flipper movement timing;
- animation timing;
- Tube/ExitZoom timing;
- rendering timing.

This task is about enemy FIRING OPPORTUNITY scheduling, not global game-speed calibration.

DETERMINISTIC PLAYBACK / ACCEPTED RECORDING POLICY

TEMP/GameplayRecordings/lvl1-16.json and its accepted campaign profile are protected evidence.

Do NOT:

- regenerate the recording;
- modify the recording;
- overwrite the recording;
- update the accepted profile to match this candidate;
- weaken the campaign-profile test;
- manipulate RNG or firing behavior merely to reproduce the historical recording.

The current firing candidate already intentionally changes production firing semantics relative to the committed baseline.

Therefore the old accepted recording may remain divergent during this candidate.

Run the applicable recording/profile gate and report:

- first failing checkpoint;
- last passing checkpoint;
- final/available telemetry;
- whether the earliest known divergence has moved under the corrected firing scheduler.

A recording mismatch is NOT automatically a reason to undo an otherwise evidence-backed firing correction in this authorized task.

However, unexpected divergences outside the authorized firing/RNG consequences must still be investigated as possible regressions.

Do not declare the recording obsolete or replace it. Its eventual disposition requires separate authorization after Neal manually accepts the corrected gameplay.

TEST REQUIREMENTS

Add focused deterministic tests for the mechanism itself.

At minimum cover:

1. Scheduler determinism.

2. Firing-opportunity cadence is independent of the 60-Hz simulation rate.

3. ShotDelayTicks advances only on firing-opportunity passes.

4. A successful shot reloads holdoff.

5. A ready actor rejected by pressure/random remains ready for the next firing opportunity.

6. A ready actor accepted by random but blocked by full capacity remains ready.

7. ROM-established random-before-capacity ordering, including RNG consumption when projectile capacity is full.

8. Tanker production integration uses the scheduler rather than evaluating the governor every host simulation update.

9. Spiker production integration uses the scheduler and still fires under appropriate deterministic conditions.

10. Deterministic behavior at a fixed --enemy-firing-hz value.

11. Invalid diagnostic cadence values are handled according to established CLI conventions.

12. Existing pressure-threshold semantics remain protected.

Add or update candidate-level test expectations only where the test explicitly represents the newly authorized firing-timebase behavior.

Do NOT rewrite unrelated accepted-contract tests merely to make them green.

THREE-SHOT TANKER DIAGNOSTIC

Preserve or create a narrowly scoped deterministic regression seam capable of reporting/establishing Tanker shot opportunity timing under the candidate scheduler.

For the current deterministic Level 3 reproduction, determine whether the Tanker that previously fired at boundaries 1989, 2069, and 2144 still fires three times with the new default cadence.

Do not require the result to be a preselected number.

Report the actual result.

The test/diagnostic should establish mechanics, not encode "Tankers may never fire three times" unless future evidence explicitly establishes such a rule.

MANUAL CALIBRATION HANDOFF

Do not launch the interactive game.

At completion, provide Neal exact production launch commands using the new diagnostic override so he can compare Tanker/Spiker firing against MAME.

Provide a small, bounded calibration set centered around the candidate default.

Do not provide dozens of arbitrary values.

If the default is 27.34375 Hz, provide the default plus a small lower/higher comparison range chosen for useful human discrimination.

Clearly identify:

- which command represents the default candidate;
- which commands are diagnostic alternatives;
- that Neal's manual MAME comparison determines acceptance;
- that no tested value is automatically arcade-correct merely because automated tests pass.

Keep manual test instructions focused primarily on:

- Tanker number of shots over its tube lifetime;
- spacing between repeat Tanker shots;
- overall enemy projectile pressure;
- whether Spikers continue firing naturally;
- whether firing subjectively approaches MAME without obviously becoming too sparse.

Do not ask Neal to evaluate unrelated presentation/gameplay behavior.

OTHER NINE PREVIOUS TEST FAILURES

The investigation established that the nine-test subset passes at committed HEAD and fails against the aggregate current candidate worktree.

Several appear sensitive to shared RNG/firing changes; Level 200 and Level 26 immediate causal events remain unresolved.

After implementing the scheduler/order correction:

- rerun the relevant subset;
- classify changed results;
- do not rewrite identity, reconstruction, Fuseball, Level 200, or Level 26 production behavior merely to satisfy them;
- investigate only enough to determine whether failures remain plausible consequences of the authorized firing/RNG changes or indicate a genuine unrelated regression.

Do not broaden this milestone into lifecycle/identity repair.

VALIDATION

Use bounded validation with explicit VSTest hang timeouts where appropriate.

Required sequence:

1. Focused new firing-scheduler/governor tests.

2. Focused Tanker/Spiker production firing tests.

3. Relevant existing Tanker/Spiker regressions.

4. The deterministic Level 3 reproduction / three-shot diagnostic.

5. The accepted lvl1-16 campaign-profile gate, with mismatch reported rather than "fixed" by changing the oracle.

6. The previously failing nine-test subset.

7. Appropriate broader firing/production regression set.

8. Full solution suite if earlier validation does not expose an unrelated blocking regression.

9. Fresh non-incremental Release build if validation reaches that stage.

10. git diff --check.

If a required earlier gate exposes an unrelated serious regression or unsafe condition, STOP rather than piling additional changes on top.

Do not report canceled, blocked, timed-out, or incomplete validation as passed.

APPLICATION CONTROL / STALL SAFETY

Follow current repository Windows Application Control / Smart App Control and bounded-execution policy.

Do not weaken security.

Do not retry the same blocked executable/artifact repeatedly.

Do not substitute stale binaries.

If required validation cannot complete, stop safely and report PARTIAL or BLOCKED with the exact command, artifact, and error.

All potentially long tests and diagnostic runs must have explicit reasonable bounds.

AI-LOG REQUIREMENTS

Preserve this substantive prompt under:

AI-Logs/Prompts/2026-12-14-enemy-firing-timebase-candidate-prompt.md

Create the paired report:

AI-Logs/Reports/2026-12-14-enemy-firing-timebase-candidate-report.md

Do not rewrite previous historical firing reports.

REPORT REQUIREMENTS

The implementation report must include:

1. Executive status:
   COMPLETE FOR MANUAL TESTING, PARTIAL, or BLOCKED.

Do not use COMPLETE FOR MANUAL TESTING unless the required automated candidate validation actually reaches a safe manual handoff.

2. Starting branch/HEAD/upstream/worktree/index state.

3. Evidence/authority used.

4. Exact scheduler design:
   - representation;
   - default cadence;
   - why that default was selected;
   - explicit classification of the default;
   - deterministic behavior.

5. Exact CLI behavior for --enemy-firing-hz.

6. Tanker integration.

7. Spiker integration.

8. Shot-delay semantics before and after the correction.

9. ROM random-before-capacity ordering correction and RNG implications.

10. Deterministic Level 3 reproduction results:
    - previous three-shot boundaries were 1989, 2069, 2144;
    - new firing events under the candidate;
    - whether three-shot behavior persists;
    - do not force the answer.

11. lvl1-16 campaign-profile result:
    - last passing checkpoint;
    - first failing checkpoint;
    - earliest investigated divergence if rechecked;
    - recording/profile unchanged.

12. Results of the previously failing nine-test subset.

13. Focused and broader test results with exact pass/fail counts.

14. Release build and git diff --check status if reached.

15. Changed files and confirmation that unrelated worktree material was preserved.

16. Manual acceptance status: PENDING.

17. Exact manual launch/calibration commands.

18. Explicit unresolved facts, especially:
    - actual runtime arcade/MAME state_04 cadence;
    - whether the selected default is only a calibration candidate;
    - $0283/$80 Spiker suppression mapping if still unresolved;
    - accepted recording disposition.

19. Explicit statement:
    - no interactive game was launched by the agent;
    - lvl1-16.json was not regenerated or modified;
    - no commit or push occurred.

STOP / HANDOFF CONDITION

Stop after:

- implementing the bounded firing-opportunity scheduler;
- correcting the established ROM random-before-capacity ordering;
- adding the required focused tests;
- completing as much required automated validation as safely possible;
- preserving the paired AI-Log records;
- and providing Neal with the bounded manual calibration commands.

Do not autonomously tune the cadence based on automated results until it "looks right."

Do not attempt to make the historical lvl1-16 recording pass by changing accepted evidence.

Do not commit.

Do not push.

Do not launch Tempest interactively.

Manual arcade-fidelity acceptance belongs to Neal.

TEMPEST-END-ENEMY-FIRING-TIMEBASE-CANDIDATE