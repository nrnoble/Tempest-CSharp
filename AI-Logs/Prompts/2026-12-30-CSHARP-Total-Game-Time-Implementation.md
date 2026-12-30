TEMPEST C# — TOTAL GAME TIME TIMER
Focused Implementation and Automated Validation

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

1. PROJECT

Writable C# repository:

C:\Users\nrnob\source\repos\Tempest

Verify the repository location, branch, HEAD,
worktree state, and upstream tracking branch.

Read and follow:

.github/copilot-instructions.md

Preserve all unrelated tracked and untracked changes.

The separate Tempest-CPP repository is not authorized
for modification.

2. OBJECTIVE

Implement a Total Game Time timer.

The exact displayed format is:

GAME TIME: HH:MM:SS

Example:

GAME TIME: 00:12:45

The timer measures total elapsed simulated gameplay
time from the beginning of a game until Game Over.

It must continue across:

- Ordinary gameplay.
- Level completion.
- Between-level transitions.
- Blaster deaths.
- Death and reconstruction sequences.

It must stop when the game reaches Game Over.

The final value must remain frozen after Game Over.

Starting a new game resets the timer to zero.

3. TIMING SEMANTICS

Use the established C# simulation timebase.

Do not use wall-clock elapsed time.

Do not use rendering frame count.

Do not make the timer depend on GPU frame rate,
window refresh rate, or presentation timing.

The timer must measure elapsed simulation time.

Respect the existing simulation-speed controls.

If --speed changes the number of simulation
updates executed per real-world second, the timer
must reflect those executed updates.

Pause must not advance the timer.

Do not change existing simulation scheduling,
fixed-step timing, or --speed behavior.

4. START AND STOP CONDITIONS

Before implementation, inspect the actual
production game lifecycle.

Identify:

- New-game initialization.
- Initial level initialization.
- Simulation update entry points.
- Pause handling.
- Level completion.
- Between-level transitions.
- Blaster death and reconstruction.
- Game Over transition.
- Restart/new-game behavior.
- Direct-level startup behavior.

Establish the exact production states where
the timer starts, advances, stops, and resets.

Do not infer lifecycle behavior from method
names alone.

Use existing state transitions as the authority.

The timer must not accidentally reset when
a new level begins.

5. TIME REPRESENTATION

Prefer an integer simulation-tick or equivalent
deterministic representation.

Avoid accumulating floating-point elapsed time
when an exact simulation-step counter is available.

Convert the accumulated duration to:

HH:MM:SS

Hours must not wrap at 24.

Seconds and minutes must display two digits.

Hours must display at least two digits.

Examples:

00:00:00
00:00:59
00:01:00
01:00:00
25:12:34

Do not round upward to the next second.

Display completed whole seconds.

Use an implementation that remains stable during
long-running sessions.

6. PRESENTATION

Display Total Game Time in the existing far-left
diagnostic information area.

The exact display format is:

GAME TIME: HH:MM:SS

Example:

GAME TIME: 00:12:45

Requirements:

- Use the existing diagnostic text rendering system.
- Match existing diagnostic text color and style.
- Align with the other far-left diagnostic entries.
- Maintain consistent vertical spacing.
- Keep the timer visible during gameplay.
- Freeze the displayed value at Game Over.
- Do not place the timer in the main gameplay HUD.
- Do not alter tube geometry, camera, or projection.
- Do not redesign existing diagnostic information.

Inspect the actual diagnostic rendering path
before implementation.

Reuse existing text formatting and placement
conventions rather than introducing a new
rendering mechanism.

7. FUTURE LEVEL TIMER COMPATIBILITY

A separate future milestone will implement
Total Level Time.

That timer will:

- Start when each level begins.
- Stop when the Blaster completes its exit.
- Remain frozen during the transition.
- Reset only when the next level begins.

Its planned display format is:

LEVEL TIME: HH:MM:SS

It will appear in the same far-left diagnostic area.

Do not implement Total Level Time now.

However, keep the game-time implementation
maintainable so the later timer can reuse
appropriate formatting or timing utilities.

Avoid premature timer-framework abstractions.

8. IMPLEMENTATION RESTRICTIONS

Do not modify:

- Enemy movement.
- Enemy firing.
- Spiker behavior.
- Fuseball behavior.
- Flipper behavior.
- Tanker cargo.
- Super Zapper.
- Scoring.
- Lives.
- Level configuration.
- Tube geometry.
- Audio.
- Recording/playback behavior.
- Test Player strategy.

Do not change gameplay timing to make
the timer work.

The timer must observe existing simulation
progress rather than control it.

No networking functionality is required.

Do not introduce networking dependencies.

9. AUTOMATED VALIDATION

Create focused independent tests for:

A. Timer initialization

- New game begins at zero.
- Direct-level startup begins at zero.
- New game resets the previous value.

B. Timer advancement

- One simulation update advances the counter.
- Sixty updates produce one second if the
  verified simulation timebase is 60 Hz.
- Multiple seconds accumulate correctly.
- Hours accumulate without wrapping.

C. Lifecycle behavior

- Timer continues across Blaster deaths.
- Timer continues through reconstruction.
- Timer continues during level transitions.
- Timer does not reset on level changes.
- Timer freezes at Game Over.
- Timer remains frozen after Game Over.

D. Pause and speed

- Paused simulation does not advance time.
- Different --speed settings preserve the
  correct simulated-time interpretation.
- Rendering frequency does not affect the timer.

E. Formatting

- Leading zeros.
- Minute rollover.
- Hour rollover.
- Durations greater than 24 hours.
- No premature rounding.

F. Presentation

- Exact label GAME TIME:
- Correct HH:MM:SS formatting.
- Far-left diagnostic placement.
- Consistent diagnostic text styling.
- No overlap with existing diagnostic entries.
- No changes to the main gameplay HUD.

G. Regression protection

- Existing gameplay progression.
- Death/reconstruction.
- Game Over.
- Recently accepted Flipper, Fuseball,
  and Spiker corrections.

Derive expected results independently from
the established simulation timebase.

Do not make tests pass by changing gameplay
scheduling or simulation frequency.

10. VALIDATION WORKFLOW

Run focused timer tests first.

Run relevant lifecycle and presentation regressions.

Perform one bounded broader test run only when
justified by the existing project workflow.

Do not repeat known unrelated failing tests
without a concrete reason.

Verify the normal Debug build.

Run git diff --check.

All potentially long commands must have explicit
time, iteration, or hang-timeout bounds.

Follow the repository's Windows security and
stall self-stop instructions.

Never report canceled, blocked, or timed-out
commands as passed.

11. MANUAL ACCEPTANCE HANDOFF

Do not launch interactive gameplay.

Provide Neal with exact PowerShell commands
using the verified executable and supported options.

Provide a concise manual checklist:

- GAME TIME appears in the far-left diagnostic area.
- Exact label and HH:MM:SS format are correct.
- Timer advances during gameplay.
- Timer continues through Blaster deaths.
- Timer continues across levels.
- Timer stops at Game Over.
- Timer resets for a new game.
- Pause stops advancement.
- --speed behaves consistently with simulated time.
- Diagnostic layout remains correct.
- Main gameplay HUD remains unchanged.
- No gameplay regressions appear.

Manual acceptance remains PENDING until Neal
reports the results.

12. PROMPT AND REPORT PRESERVATION

Save the substantive prompt under:

AI-Logs/Prompts/2026-12-30-CSHARP-Total-Game-Time-Implementation.md

Save the implementation report under:

AI-Logs/Reports/2026-12-30-CSHARP-Total-Game-Time-Implementation.md

Preserve the standalone completion token in
the saved prompt.

Exclude automatically appended agent context.

The report must include:

- Initial branch, HEAD, and worktree state.
- Actual simulation timebase.
- Start/stop/reset lifecycle decisions.
- Timing representation.
- Far-left diagnostic placement.
- Files changed.
- Independent test expectations.
- Focused and regression validation.
- Any failures or blocked commands.
- Manual testing commands.
- Manual acceptance status: PENDING.
- Final Git status.

Keep the report concise.

Do not rewrite historical reports.

13. GIT RESTRICTIONS

This is an implementation milestone, not closeout.

Do not stage, commit, or push.

Preserve unrelated tracked and untracked material.

Do not reset, clean, stash, overwrite, or delete
existing work.

Formal closeout will occur separately after
Neal's manual acceptance.

14. COMPLETION CONDITIONS

Report PASS for automated implementation only when:

- Total Game Time is implemented.
- The timer uses deterministic simulation time.
- Start, stop, and reset behavior is correct.
- Level transitions and deaths are handled.
- Pause and --speed behavior are correct.
- HH:MM:SS formatting is correct.
- The exact GAME TIME: label is used.
- The display appears in the far-left diagnostic area.
- Existing diagnostic styling is preserved.
- Focused and required regression validation passes.
- No unrelated gameplay changes are introduced.
- Prompt and report are saved.
- Manual acceptance remains pending.

Otherwise report PARTIAL or BLOCKED with
the exact unresolved issue.

Do not implement Total Level Time.

Do not begin C++ translation.

Do not begin another milestone.

TEMPEST-END-CSHARP-TOTAL-GAME-TIME