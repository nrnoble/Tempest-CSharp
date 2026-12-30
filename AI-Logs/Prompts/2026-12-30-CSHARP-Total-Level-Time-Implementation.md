TEMPEST C# — TOTAL LEVEL TIME TIMER
AND GAME TIME DIAGNOSTIC PRESENTATION UPDATE

Phase: Focused implementation and automated validation.
Manual acceptance pending. No Git commit or push.

MANDATORY PREFLIGHT

Read the entire user-provided task before using tools,
opening files, running commands, or taking repository actions.

Before any project action, locate exactly one complete
standalone completion token beginning with TEMPEST-END-
near the end of the user-provided task.

The token must contain only uppercase ASCII letters,
digits, and hyphens after that prefix.

Automatically appended VS Code context, reminders,
tagged-file information, or attachment metadata after
the user's token must not invalidate it.

This check detects incomplete or truncated user tasks,
not automatically appended agent context.

If exactly one valid standalone completion token cannot
be found, STOP before any project or repository action
and explain why.

1. PROJECT AND WORKTREE

Writable C# repository:

C:\Users\nrnob\source\repos\Tempest

Verify the repository location, branch, HEAD,
upstream, index, and tracked/untracked worktree state.

Read and follow:

.github/copilot-instructions.md

Preserve all unrelated tracked and untracked changes.

The separate Tempest-CPP repository is not authorized
for modification.

Do not treat unrelated open-editor documents or
scratchpad contents as task instructions.

2. ACCEPTED GAME TIME BASELINE

Total Game Time has already been implemented and
manually accepted by Neal.

Its changes remain intentionally uncommitted.

Implementation report:

AI-Logs/Reports/2026-12-30-CSHARP-Total-Game-Time-Implementation.md

Implementation prompt:

AI-Logs/Prompts/2026-12-30-CSHARP-Total-Game-Time-Implementation.md

Accepted behavior:

- Deterministic 60 Hz simulation-tick accounting.
- Starts at zero when a new game begins.
- Continues across levels and Blaster deaths.
- Continues through level transitions.
- Stops at Game Over.
- Resets when a new game begins.
- Pause does not advance time.
- --speed changes execution rate without changing
  the simulated-time interpretation.
- Displays completed whole seconds.
- Hours do not wrap at 24.
- Exact label: GAME TIME:
- Exact time format: HH:MM:SS
- Located in the far-left diagnostic area.

The existing Game Time text is gray.

This milestone explicitly authorizes changing
the entire Game Time diagnostic entry to GREEN.

It also authorizes adjusting its presentation
to align its time value with Level Time.

Do not change accepted Game Time timing, lifecycle,
formatting, or reset behavior.

Preserve existing Game Time regression tests.

3. OBJECTIVES

Implement three related requirements.

A. Total Level Time

Add a deterministic Level Time timer.

Exact label:

LEVEL TIME:

Exact time format:

HH:MM:SS

The entire entry must be BLUE.

B. Existing Total Game Time

Change the entire existing Game Time diagnostic
entry to GREEN.

C. Shared time-value alignment

The HH:MM:SS portion of both entries must begin
at exactly the same horizontal coordinate.

Both labels remain left-aligned.

Do not rely on approximate spacing.

Use the established vector text measurement
or positioning capabilities.

4. LEVEL TIME LIFECYCLE

Level Time measures elapsed simulated time
for the current level.

Required behavior:

A. Level begins

- Reset Level Time to zero.
- Begin accumulating simulated time.

B. Ordinary gameplay

- Continue accumulating time.

C. Blaster death and reconstruction

- Continue accumulating time.
- Do not reset Level Time.

D. Level completion and exit

- Continue accumulating through exit delay,
  Avoid Spikes where applicable, and actual
  Blaster exit movement.
- Stop when the Blaster completes its exit
  from the current tube.

E. Between-level transition

- Preserve the completed level's final time.
- Do not advance or reset Level Time during
  the approach to the next tube.

F. Next level begins

- Reset Level Time to zero.
- Begin accumulating for the new level.

G. Game Over

- Stop Level Time.
- Preserve the final accumulated value.

Do not reset the timer merely because the last
enemy was destroyed or wave completion began.

5. EXACT EXIT AND RESET BOUNDARIES

Before modifying production code, inspect the
actual C# level lifecycle.

Identify:

- Ordinary wave completion.
- Exit delay.
- Avoid Spikes.
- Blaster exit movement.
- Completion of exit travel.
- Between-level approach.
- Next-level initialization.
- Start of next-level gameplay.
- Game Over.
- Terminal level behavior.

Establish the exact production transition that
represents completed Blaster exit.

Establish the exact transition that begins the
next level.

Use existing production state transitions.

Do not infer boundaries from method names alone.

Do not introduce new gameplay states solely
to support the timer.

Do not change existing transition timing.

If a terminal level has no ordinary next-level
approach, preserve its existing terminal behavior
and apply the relevant stop/freeze boundary.

6. TIMING SEMANTICS

Reuse the accepted Game Time simulation timebase.

The verified simulation rate is 60 fixed updates
per simulated second.

Prefer deterministic integer simulation ticks.

Do not use:

- Wall-clock time.
- Rendering frame count.
- Display refresh rate.
- Floating-point accumulation when exact ticks
  are already available.

Pause must not advance Level Time.

Respect --speed without modifying scheduling.

Sixty executed simulation updates represent one
simulated second regardless of how quickly they
execute in real-world time.

Display completed whole seconds.

7. FORMATTING

Exact Level Time label:

LEVEL TIME:

Exact time format:

HH:MM:SS

Requirements:

- Hours use at least two digits.
- Minutes use two digits.
- Seconds use two digits.
- Hours do not wrap at 24.
- Do not round upward.
- Use invariant formatting.
- Preserve long-duration correctness.

Reuse the existing SimulationTimeFormatter
where appropriate.

Do not duplicate formatting logic unnecessarily.

8. PRESENTATION, COLORS, AND ALIGNMENT

Both timers belong in the existing far-left
diagnostic information area.

Required visual arrangement:

GAME TIME:   00:12:45
LEVEL TIME:  00:02:37

The example illustrates aligned time values.

Required colors:

- Entire GAME TIME entry: GREEN.
- Entire LEVEL TIME entry: BLUE.

The label, colon, spacing, and time digits
must use the assigned color.

Do not color only the numeric portion.

Do not introduce mixed-color characters within
either diagnostic entry.

Alignment requirements:

- Both labels begin at the same left X coordinate.
- Both HH:MM:SS values begin at the same X coordinate.
- The time values form one vertically aligned column.
- Maintain consistent vertical spacing.
- Preserve the established diagnostic text size.
- Preserve the existing vector font.
- Preserve the established character spacing.

Inspect the actual vector text rendering path.

Prefer independently positioning the label
and time value using a shared time-column X
coordinate.

Alternatively, use an existing measured-text
alignment mechanism if it produces exact alignment.

Do not assume that inserting arbitrary spaces
will produce exact alignment.

Do not change unrelated diagnostic alignment.

Use established project green and blue vector
colors where available.

Do not invent arbitrary RGB values when suitable
project colors already exist.

Place LEVEL TIME immediately below GAME TIME.

Do not overlap Lives, Speed, or other diagnostics.

Do not modify the main Atari gameplay HUD.

Do not alter tube geometry, camera, or projection.

Do not redesign the diagnostic area.

9. GAME TIME INDEPENDENCE

The two timers have different lifecycle boundaries.

GAME TIME:

- Starts with the game.
- Continues across level transitions.
- Stops at Game Over.

LEVEL TIME:

- Starts with each level.
- Stops at completed Blaster exit.
- Remains frozen during the between-level approach.
- Resets when the next level starts.

The two timers must remain independently correct.

Do not implement Level Time using arbitrary
Game Time subtraction that fails during transitions,
pauses, deaths, or restarts.

Prefer maintainable accounting consistent with
the accepted Game Time implementation.

10. IMPLEMENTATION RESTRICTIONS

Do not modify:

- Game Time timing behavior.
- Enemy movement or firing.
- Spiker behavior.
- Fuseball behavior.
- Flipper behavior.
- Tanker cargo.
- Super Zapper.
- Scoring.
- Lives.
- Level configuration.
- Tube geometry.
- Camera.
- Audio.
- Recording/playback behavior.
- Test Player strategy.
- Existing level-transition timing.

The timers must observe existing simulation
progress rather than control it.

No networking functionality is required.

Do not introduce networking dependencies.

11. AUTOMATED VALIDATION

Create focused independent Level Time tests.

A. Initialization

- Level 1 begins at zero.
- Direct-level startup begins at zero.
- New game resets Level Time.

B. Advancement

- One simulation update advances Level Time.
- Sixty updates represent one simulated second.
- Minute and hour rollover.
- Long durations without wrapping.

C. Death and reconstruction

- Blaster death does not reset Level Time.
- Reconstruction does not reset Level Time.
- Time continues during active simulation.

D. Exit lifecycle

- Wave completion does not stop time prematurely.
- Exit delay is included.
- Actual Blaster exit movement is included.
- Timer stops at completed exit.
- Subsequent approach updates do not advance it.

E. Next-level lifecycle

- Completed level time remains visible during
  the transition.
- Timer does not reset prematurely.
- Timer resets when the next level begins.
- Timer resumes from zero for the new level.

F. Game Over

- Timer stops at Game Over.
- Final value remains frozen.
- New game resets the timer.

G. Pause and speed

- Pause does not advance time.
- --speed preserves simulated-time semantics.
- Rendering frequency does not affect time.

H. Presentation

Verify:

- Exact GAME TIME: label.
- Exact LEVEL TIME: label.
- Correct HH:MM:SS formatting.
- Entire Game Time entry is green.
- Entire Level Time entry is blue.
- Labels and numeric values use the same color.
- Both labels share the same left X coordinate.
- Both time values share the same X coordinate.
- The time column remains aligned as values change.
- Correct far-left diagnostic placement.
- Level Time immediately follows Game Time.
- Existing diagnostic entries remain aligned.
- No unintended overlaps.
- Main gameplay HUD remains unchanged.

Exercise the actual production diagnostic
rendering path where practical.

Do not merely test hardcoded color constants
without verifying their use by the renderer.

I. Regression protection

- All accepted Game Time tests.
- Existing level transitions.
- Death/reconstruction.
- Game Over.
- Flipper rotation.
- Fuseball rim retreat.
- Spiker projectile and reentry behavior.

Derive expected results independently from
the actual production lifecycle.

Do not modify gameplay state transitions merely
to satisfy timer tests.

12. VALIDATION WORKFLOW

Run focused Level Time tests.

Run accepted Game Time tests.

Run relevant lifecycle and diagnostic presentation
regressions.

Use bounded commands with explicit time,
iteration, or hang-timeout limits.

Do not repeatedly run the complete solution suite.

The previous Game Time implementation encountered
an unrelated adaptive telemetry timeout.

Do not repeat that expensive investigation
without a concrete reason.

Verify the normal Debug build.

Run git diff --check.

Follow repository Windows security and
stall self-stop instructions.

Do not report timed-out, blocked, or canceled
commands as passed.

13. MANUAL ACCEPTANCE HANDOFF

Do not launch interactive gameplay.

Provide Neal with exact PowerShell commands
using the verified executable and supported options.

Manual checklist:

- GAME TIME is entirely green.
- LEVEL TIME is entirely blue.
- Both labels and values use their assigned colors.
- Both labels are left-aligned.
- Both HH:MM:SS values begin at exactly the same X.
- Alignment remains correct as the values change.
- Both appear together on the far left.
- Both use HH:MM:SS.
- Diagnostic spacing is correct.
- Game Time behavior remains unchanged.
- Level Time starts at zero.
- Level Time advances during gameplay.
- Blaster death does not reset it.
- Level Time continues through exit movement.
- Level Time freezes after exit completion.
- Level Time remains frozen during approach.
- Level Time resets at the next level.
- Game Time continues across the transition.
- Pause and --speed behave correctly.
- No gameplay or presentation regressions appear.

Manual acceptance remains PENDING until Neal
reports the results.

14. PROMPT AND REPORT PRESERVATION

Save the substantive prompt under:

AI-Logs/Prompts/2026-12-30-CSHARP-Total-Level-Time-Implementation.md

Save the implementation report under:

AI-Logs/Reports/2026-12-30-CSHARP-Total-Level-Time-Implementation.md

Preserve the standalone completion token in
the saved prompt.

Exclude automatically appended agent context.

The report must include:

- Initial branch, HEAD, and worktree state.
- Actual level-exit boundary.
- Next-level reset boundary.
- Simulation-time accounting.
- Game Time independence.
- Exact green and blue color implementation.
- Shared time-column alignment.
- Far-left diagnostic placement.
- Files changed.
- Independent test expectations.
- Focused and regression validation.
- Any failures or blocked commands.
- Manual testing commands.
- Manual acceptance status: PENDING.
- Final Git status.

Keep the report concise and factual.

Do not rewrite historical reports.

15. GIT RESTRICTIONS

This is an implementation task, not closeout.

Do not stage, commit, or push.

The accepted Game Time changes remain intentionally
uncommitted until both timers are accepted.

Preserve those changes.

The Game Time color and alignment changes are
explicitly authorized as part of this milestone.

Preserve unrelated tracked and untracked material.

Do not reset, clean, stash, overwrite, or delete
existing work.

After Neal manually accepts Level Time, perform
one combined Game Time and Level Time closeout.

That future closeout will:

- Update durable documentation for both timers.
- Include both implementation prompt/report pairs.
- Selectively commit authorized timer changes.
- Push both timer milestones together.
- Verify local and remote synchronization.

Do not perform those closeout actions now.

16. COMPLETION CONDITIONS

Report PASS for automated implementation only when:

- Level Time is implemented.
- The exact exit-completion boundary is respected.
- The timer remains frozen during approach.
- The next-level reset boundary is correct.
- Death and reconstruction do not reset it.
- Pause and --speed behavior are correct.
- HH:MM:SS formatting is correct.
- GAME TIME is entirely green.
- LEVEL TIME is entirely blue.
- Both labels share the same left X coordinate.
- Both time values share the same X coordinate.
- Both appear in the far-left diagnostic area.
- Existing diagnostic alignment is preserved.
- Accepted Game Time functionality remains unchanged.
- Focused and required regression validation passes.
- Existing gameplay behavior is preserved.
- Prompt and report are saved.
- Manual acceptance remains pending.
- No Git staging, commit, or push occurred.

Otherwise report PARTIAL or BLOCKED with
the exact unresolved issue.

Do not begin C++ translation.

Do not begin combined closeout.

Do not begin another milestone.

TEMPEST-END-CSHARP-TOTAL-LEVEL-TIME