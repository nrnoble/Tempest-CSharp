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

Read-only / investigation-only Tempest firing-cadence and deterministic-playback investigation.

Do NOT implement a correction in this task.

CURRENT SITUATION

A new shared EnemyFiringGovernor candidate has been implemented for production Tankers and Spikers.

The latest implementation report is:

AI-Logs/Reports/2026-12-14-shared-enemy-firing-governor-implementation-report.md

Read the corresponding recent firing investigation material, implementation prompt/report, current repository instructions, current production source, durable Tempest development/behavior documentation as relevant, and the project-local Atari Tempest disassembly.

Use the current worktree as evidence. Preserve all existing modifications and untracked files.

Do not assume that the new shared-governor architecture is either correct or incorrect merely because the current result is behaviorally wrong.

NEW MANUAL EVIDENCE FROM NEAL

Neal has manually tested the current candidate.

Observed results:

1. Spikers now fire. This is a meaningful improvement over the previous behavior where production Spikers were not firing as expected.

2. Tanker firing frequency is now substantially worse.

Previously Neal was observing Tankers firing two shots far more frequently than in MAME.

With the new shared governor, Neal now frequently observes individual Tankers firing THREE shots during their lifetime in the tube.

3. Neal's overall visual impression is that there are now even more enemy projectiles present in the tube than before the shared-governor implementation.

4. This observation does NOT by itself establish that the shared EnemyFiringGovernor architecture is wrong.

Something about firing cadence, eligibility, recharge/holdoff translation, firing-opportunity evaluation frequency, pressure handling, lifecycle mapping, or another related mechanism may still be substantially wrong.

Do not select one of these explanations in advance. Determine what the evidence supports.

ARCADE/MAME OBSERVATIONAL REFERENCE

Neal's repeated MAME observations remain authoritative manual evidence:

- Tankers generally appear to fire only once.
- Neal has mainly observed an individual Tanker fire a second shot near the end of a wave when relatively few enemies remain.
- In C# before this candidate, Tankers already fired two shots far more frequently than in MAME.
- One prior C# example had a Tanker fire shortly after entering the tube and again around halfway up.
- Neal has not observed an individual arcade enemy firing more than two shots.
- Neal has observed a Tanker and Spiker firing in the same lane producing four shots total, so high projectile count by itself does not prove an individual-enemy repeat-fire defect.

The new frequent THREE-shot Tanker behavior therefore appears farther from Neal's observed MAME behavior than the previous candidate.

Treat that conclusion as ARCADE-OBSERVED evidence, not proof of its underlying cause.

DETERMINISTIC PLAYBACK EVIDENCE

The full test suite for the shared-governor candidate reported:

- 2727 passed
- 10 failed
- accepted lvl1-16 campaign profile first reported failure at Level 3 / ExitZoom
- expected recording frame 2643 was missing
- last passing checkpoint was Level 3 / Playing

The accepted lvl1-16 playback/profile was correctly NOT regenerated or altered.

Neal has now also manually played back the recording with the candidate.

His observation:

- Playback becomes visibly very broken by Level 4.
- Level 4 is where Spikers first appear.

Changed enemy firing can change deterministic gameplay outcomes even when the recorded player inputs themselves are unchanged.

For example, a different enemy firing decision can alter projectile state, player survival/death, enemy destruction, scoring, Super Zapper consequences, unresolved identities, wave completion, and eventually whether later recorded inputs still correspond meaningfully to the resulting game state.

This is a hypothesis to test causally, not an explanation to assume.

PRIMARY INVESTIGATION QUESTIONS

Investigate two potentially related symptoms:

A. What is the FIRST meaningful deterministic divergence between the accepted lvl1-16 playback/profile and the current shared-governor candidate?

B. Why does the current candidate permit substantially more enemy firing, including frequent THREE-shot Tankers?

The objective is to determine whether these symptoms have a common cause and to produce an evidence-backed explanation suitable for a later implementation task.

DO NOT FIX EITHER SYMPTOM IN THIS TASK.

PART A — LOCATE THE FIRST PLAYBACK DIVERGENCE

Do not merely restate that the automated contract notices the missing Level 3 / ExitZoom frame 2643.

Determine, as narrowly and efficiently as practical, what gameplay state FIRST becomes different before that downstream failure.

Use existing deterministic/headless/playback instrumentation where possible.

If narrowly scoped temporary diagnostic instrumentation is required, it is permitted only for investigation and must not become production behavior.

Look for the earliest relevant difference involving such things as:

- enemy firing decision
- enemy identity and type
- actor firing eligibility
- random-gate decision
- firing governor invocation
- successful projectile creation
- rejected firing request
- projectile capacity/pressure
- actor recharge/holdoff state
- projectile position/state
- enemy destruction
- Blaster hit/death
- Super Zapper result
- identity resolution/re-entry/reconstruction
- enemy population
- wave-completion obligation
- transition timing

Do not generate huge traces.

Use bounded diagnostics focused progressively around the first divergence.

If the earliest divergence is caused by a firing decision that intentionally differs under the new governor, identify:

- enemy type
- relevant actor if deterministically identifiable
- approximate simulation tick/frame
- old behavior
- new behavior
- immediate state consequence
- enough downstream causal evidence to explain why the accepted playback/profile eventually stops matching

Do not attempt to make the existing recording pass.

PART B — DETERMINE WHY FIRING FREQUENCY INCREASED

Trace the complete production firing opportunity path for Tankers and Spikers under the current candidate.

Specifically determine:

1. How frequently is EnemyFiringGovernor evaluated for a live eligible Tanker?

2. How frequently is it evaluated for a live eligible Spiker?

3. What simulation/state event creates a firing opportunity?

4. Does an eligible actor effectively receive a firing chance every 60-Hz host simulation tick, only on particular state updates, or at some other cadence?

5. How does this host evaluation cadence correspond to the Atari ROM firing routine/state cadence?

Do NOT assume one host tick equals one Atari firing opportunity merely because both systems ultimately update through frame/tick concepts.

6. After a successful Tanker shot:
   - exactly what state is reloaded/reset?
   - what prevents another shot?
   - for how long?
   - in what units is that interval represented?
   - how frequently is it decremented/tested?
   - when does the same Tanker become eligible again?

7. Perform the equivalent analysis for Spikers.

8. Determine how active-shot pressure and shared projectile capacity influence repeat firing.

9. Determine whether failed/rejected firing attempts being intentionally non-reloading can materially increase the effective number of subsequent firing opportunities.

10. Determine whether the current pressure-threshold/random-gate interpretation, when combined with the host evaluation cadence, produces a much higher effective probability of firing over an enemy's lifetime than the ROM behavior implies.

11. Determine whether Tanker tube lifetime/climb duration combined with current recharge and evaluation cadence naturally permits three or more successful shots.

If practical, derive an evidence-backed expected opportunity count or probability model for the CURRENT implementation.

Do not manufacture ROM probabilities that cannot be established.

A small mathematical calculation based on verified current-code values is acceptable and desirable if it helps explain why frequent repeat shots occur.

PART C — COMPARE HOST AND ATARI CADENCE

This is especially important.

Neal is interested in whether the C# core timing corresponds closely to the arcade game's actual behavioral cadence.

The previous report states that:

- the host simulation remains 60 Hz
- projectile speed was not changed
- existing configured holdoff/recharge values were not rescaled or tuned
- exact Atari state cadence and precise repeat-shot timing remain unresolved

Do not modify the global 60-Hz simulation in this investigation.

Instead determine, as far as the available ROM/disassembly and current C# architecture permit:

- which Atari routine/state cadence governs firing opportunities
- whether the firing decision is evaluated once per arcade frame or less frequently
- whether actor/state scheduling divides firing opportunities across frames or states
- whether the C# shared governor is currently being called more frequently than the corresponding Atari decision process
- whether recharge/holdoff counters have been translated between different time bases correctly
- whether another scheduling/state mechanism accounts for the discrepancy

Clearly distinguish:

ROM-BACKED
CURRENT C# FACT
ARCADE-OBSERVED
PROJECT TRANSLATION
HYPOTHESIS
UNRESOLVED

Do NOT claim a perfect arcade/C# timing correspondence unless the evidence actually establishes it.

Do NOT assume a timing mismatch merely because firing frequency is wrong.

PART D — ANALYZE THE OTHER NINE FULL-SUITE FAILURES

The previous full suite also reported nine failures outside the accepted campaign profile.

Investigate them only far enough to classify them.

Determine whether each appears to be:

A. an expected deterministic consequence of changed firing opportunities,
B. a test assumption that legitimately needs later disposition because production firing behavior intentionally changed,
C. evidence of an unrelated production regression,
D. related to pre-existing worktree changes,
or
E. unresolved with the available evidence.

Pay particular attention to failures involving Fuseball identity, death/reconstruction, cargo reconstruction, Level 200, and direct-level behavior because they are not automatically explained by a firing-governor change.

Do not edit tests simply to make them pass.

Do not broaden this into unrelated Level 15, Level 26, Level 200, or lifecycle implementation work.

SCOPE RESTRICTIONS

This task is INVESTIGATION ONLY.

Do NOT:

- tune Tanker firing frequency
- tune Spiker firing frequency
- change firing holdoffs
- change recharge constants
- change random thresholds
- change projectile capacity
- change projectile speed
- change enemy movement speed
- change Tanker climb speed
- change Spiker movement
- change the 60-Hz simulation
- modify EnemyFiringGovernor production behavior
- replace the shared-governor architecture
- restore the old independent Tanker firing implementation
- regenerate lvl1-16.json
- edit the accepted playback to fit the new behavior
- weaken deterministic regression requirements
- update failing test expectations merely to make them green
- commit
- push
- launch the interactive game for manual testing

Do not revert the current firing candidate.

A later prompt will decide what implementation correction, if any, is justified.

TEMPORARY INVESTIGATION ARTIFACTS

Temporary diagnostic code/artifacts are allowed if necessary to answer the investigation questions.

Keep them narrowly scoped.

Prefer existing diagnostics and deterministic execution paths.

Do not inspect unrelated screenshots, images, recorded video frames, or visual assets.

Image/frame analysis is NOT authorized by this task.

If temporary source instrumentation is necessary, clearly identify it in the report and leave the worktree in a clearly described, safe state.

Prefer removing purely temporary instrumentation before completing the investigation if doing so will not destroy necessary evidence.

BOUNDING / STALL POLICY

All tests, playback analysis, tracing, loops, and command runs must be explicitly bounded by time, tick, iteration, process, or VSTest hang timeout as appropriate.

Do not run an unbounded campaign repeatedly.

Start with the smallest reproduction that can expose the first divergence.

If a diagnostic produces excessive output, stop it and narrow the observation window.

If an operation stalls or makes no meaningful progress beyond its expected duration, stop it and isolate the problem with a smaller bounded run.

A canceled, timed-out, blocked, or hung operation is NOT a pass.

Follow the repository's existing Windows Application Control / Smart App Control safety policy.

Do not weaken security or retry blocked binaries through unsafe workarounds.

VALIDATION EXPECTATION

Because this is read-only/investigation-only, the objective is evidence, not a green full suite.

Run only the bounded tests/diagnostics needed to establish the causal findings.

Do not spend time attempting to restore the entire suite in this task.

If diagnostic-only source changes are made, run appropriate bounded validation sufficient to ensure the diagnostic itself is trustworthy.

REPORT

Create a new investigation report under:

AI-Logs/Reports/

Use a descriptive 2026-12-14-prefixed filename consistent with the repository's current AI-Log naming convention.

Preserve the substantive prompt under:

AI-Logs/Prompts/

Use the matching descriptive 2026-12-14-prefixed prompt filename required by the repository instructions.

The report must include:

1. Executive conclusion.

2. First deterministic lvl1-16 playback divergence:
   - earliest located divergence
   - relevant level
   - tick/frame if established
   - old vs current behavior
   - originating state difference
   - causal path toward the later campaign-profile failure
   - confidence/evidence classification

3. Current Tanker firing cadence:
   - firing-governor invocation cadence
   - eligibility cadence
   - successful-shot recharge path
   - repeat-fire opportunity
   - why three-shot Tankers are or are not structurally expected from current code

4. Current Spiker firing cadence:
   - equivalent analysis
   - relationship to the newly restored observable Spiker firing

5. Atari/ROM cadence:
   - firing routine/state scheduling
   - pressure/random-gate cadence
   - recharge/holdoff behavior as actually supported by evidence
   - explicit comparison with current C#

6. Effective firing-frequency analysis:
   - verified current-code values
   - any bounded probability/opportunity calculation
   - distinguish hard facts from inferred implications

7. Relationship between excessive projectile population and playback divergence.

8. Classification of all nine other reported full-suite failures.

9. What is established vs unresolved.

10. Recommended smallest production correction, if evidence supports one.

The recommendation may identify a correction, but DO NOT IMPLEMENT IT.

If evidence does not establish a correction, state exactly what remains unknown rather than guessing.

11. Explicit statement that lvl1-16.json was not regenerated or modified.

12. Explicit statement that no interactive manual testing was performed by the agent.

13. Git/worktree status and identification of any temporary investigation artifacts added/removed.

SUCCESS CONDITION

This investigation succeeds if it explains, with current C# and Atari/ROM evidence where available:

- the first meaningful deterministic playback divergence;
- why the current shared-governor candidate produces the observed firing opportunity rate;
- whether frequent three-shot Tankers are an understandable consequence of that mechanism;
- whether C# and Atari firing-decision cadence materially differ;
- whether excessive firing and playback breakage share a causal origin;
- and how the other nine failing tests should be classified.

It does NOT succeed merely by making tests green.

It does NOT require finding a correction if the evidence is genuinely inconclusive.

Stop after producing the required paired AI-Logs prompt/report records.

Do not implement, commit, push, or request manual testing.

TEMPEST-END-FIRING-CADENCE-PLAYBACK-DIVERGENCE-INVESTIGATION