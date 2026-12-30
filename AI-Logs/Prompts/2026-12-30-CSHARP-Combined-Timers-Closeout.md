TEMPEST C# — COMBINED GAME TIME AND LEVEL TIME
FINAL CLOSEOUT

Phase: Documentation, selective commit, push,
and final synchronization verification.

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

1. PROJECT AND AUTHORIZATION

Writable C# repository:

C:\Users\nrnob\source\repos\Tempest

Verify the repository location, branch, HEAD,
upstream, index, and tracked/untracked worktree state.

Read and follow:

.github/copilot-instructions.md

Neal has manually accepted both timer milestones.

He explicitly authorizes one combined closeout,
selective Git commit, and GitHub push.

Do not modify the separate Tempest-CPP repository.

Preserve all unrelated tracked and untracked work.

2. ACCEPTED MILESTONES

A. Total Game Time

Implementation report:

AI-Logs/Reports/2026-12-30-CSHARP-Total-Game-Time-Implementation.md

Implementation prompt:

AI-Logs/Prompts/2026-12-30-CSHARP-Total-Game-Time-Implementation.md

Neal manually tested and accepted Game Time.

B. Total Level Time

Implementation report:

AI-Logs/Reports/2026-12-30-CSHARP-Total-Level-Time-Implementation.md

Implementation prompt:

AI-Logs/Prompts/2026-12-30-CSHARP-Total-Level-Time-Implementation.md

Neal manually tested Level Time and reported:

"I have tested it and it is perfect.
No further changes are needed.
We can proceed to close out."

Record both milestones as manually accepted.

Do not request additional gameplay testing.

3. ACCEPTED GAME TIME BEHAVIOR

Exact display:

GAME TIME: HH:MM:SS

Requirements:

- Entire diagnostic entry is GREEN.
- Uses deterministic 60 Hz simulation time.
- Begins at zero when a new game starts.
- Continues across levels and Blaster deaths.
- Continues through level transitions.
- Stops at Game Over.
- Resets when a new game begins.
- Pause does not advance time.
- --speed preserves simulated-time interpretation.
- Hours do not wrap at 24.
- Displays completed whole seconds.

The accepted implementation must remain unchanged.

4. ACCEPTED LEVEL TIME BEHAVIOR

Exact display:

LEVEL TIME: HH:MM:SS

Requirements:

- Entire diagnostic entry is BLUE.
- Uses deterministic 60 Hz simulation time.
- Starts at zero when each level begins.
- Continues through ordinary gameplay.
- Continues through Blaster death/reconstruction.
- Includes exit delay and Blaster exit movement.
- Stops when the Blaster completes its exit.
- Remains frozen during the next-level approach.
- Resets when the next level actually begins.
- Stops at Game Over.
- Pause does not advance time.
- --speed preserves simulated-time interpretation.

The implementation report identifies:

- Stop boundary: CompleteSuccessfulExit.
- Reset boundary: UpdateLevelApproach transition
  to Playing.

Preserve these accepted boundaries.

5. ACCEPTED PRESENTATION

Both timers appear in the far-left diagnostic area.

Required order:

GAME TIME: HH:MM:SS
LEVEL TIME: HH:MM:SS

Presentation requirements:

- Game Time entirely green.
- Level Time entirely blue.
- Both labels share the same left X coordinate.
- Both HH:MM:SS values share the same X coordinate.
- Time values remain aligned as they change.
- Existing vector font and diagnostic styling.
- Level Time immediately below Game Time.
- Existing Speed diagnostic shifted appropriately.
- No overlap with Lives or other diagnostics.
- Main Atari gameplay HUD unchanged.

The implementation uses VectorFont.GetCursorAdvance
to establish the shared time-column position.

Do not change accepted presentation.

6. CLOSEOUT SCOPE

Authorized:

- Review current Git state.
- Reconcile both implementation reports.
- Review the accepted source and test diffs.
- Update durable development documentation.
- Record Neal's manual acceptance.
- Preserve both implementation prompt/report pairs.
- Create the combined closeout prompt/report pair.
- Perform low-cost documentation and Git checks.
- Selectively stage authorized changes.
- Commit the two timer milestones together.
- Push to the established C# GitHub remote.
- Verify local/remote synchronization.

Not authorized:

- Production gameplay changes.
- Timer behavior changes.
- Presentation adjustments.
- New tests or features.
- Refactoring.
- New investigations.
- C++ changes.

7. INITIAL WORKTREE AUDIT

Before modifying anything:

- Confirm branch and HEAD.
- Confirm upstream and remote.
- Inspect staged changes.
- Inspect unstaged changes.
- Inspect untracked files.
- Identify all timer-related changes.
- Identify unrelated changes.
- Review both implementation reports.

The last reported committed HEAD was:

c2af2d78fe48000cad2caf3be6dc36e14debf98f

Verify actual HEAD rather than assuming it
has remained unchanged.

The accepted timer changes are intentionally
uncommitted.

Do not reset or overwrite them.

8. EXPECTED IMPLEMENTATION FILES

The two reports identify these timer-related files:

src/Tempest.Game/TempestGame.cs

src/Tempest.Game/Systems/SimulationTimeFormatter.cs

src/Tempest.Game/Rendering/VectorFont.cs

src/Tempest.Game/Rendering/VectorRenderer.cs

tests/Tempest.Game.Tests/TotalGameTimeTests.cs

tests/Tempest.Game.Tests/TotalLevelTimeTests.cs

tests/Tempest.Game.Tests/AtariHudVectorTests.cs

Verify the actual file inventory and diffs.

Do not assume every change in a shared file
belongs to the timer milestones.

If unrelated hunks are present, stage only
the attributable timer hunks.

Do not modify implementation code during closeout.

9. CRITICAL WORKTREE PROTECTION

A pre-existing unrelated modification exists in:

tests/Tempest.Game.Tests/AttractModeTests.cs

Preserve it exactly.

Do not stage or commit that modification.

Also preserve unrelated untracked material,
including:

- .cursor/
- Other historical AI logs.
- TEMP/local material.
- TestResults/
- Tempest MAME MCP planning documents.
- User-created files.
- Other unrelated repository material.

Do not use:

git add -A
git add .
git reset --hard
git clean
git stash

Do not overwrite, delete, or silently stage
unrelated work.

If safe selective staging is not possible,
STOP and report the exact conflicting changes.

10. DURABLE DOCUMENTATION

Update:

TEMPEST-DEVELOPMENT-NOTES.md

TEMPEST-BEHAVIOR-SPEC.md

Record both accepted timer milestones.

Document:

- Deterministic 60 Hz simulation-time accounting.
- Game Time lifecycle.
- Level Time lifecycle.
- Exact exit-completion stop boundary.
- Exact next-level reset boundary.
- Pause and --speed semantics.
- HH:MM:SS formatting.
- Green Game Time diagnostic.
- Blue Level Time diagnostic.
- Shared aligned time column.
- Far-left diagnostic placement.
- Neal's manual acceptance.
- Historical automated validation.
- Formal combined closeout.

Classify the timers as project functionality,
not original arcade gameplay behavior.

Do not claim arcade verification.

Keep documentation concise and maintainable.

Do not rewrite historical implementation reports.

11. HISTORICAL AUTOMATED VALIDATION

Game Time implementation report:

- Focused timer tests: 20/20 passed.
- Timer/diagnostic tests: 77/77 passed.
- Lifecycle/presentation regressions: 153/153 passed.
- Flipper/Fuseball/Spiker regressions: 550/550 passed.
- Debug build: passed.
- Release build: passed.
- git diff --check: passed.

The Game Time full solution suite timed out during
an unrelated adaptive telemetry test.

Before timeout, 911 tests had passed with no failures.

The full suite is NOT a completed PASS.

Level Time implementation report:

- Focused timer/diagnostic tests: 94/94 passed.
- Related lifecycle/gameplay regressions:
  239/239 passed.
- Vector-font measurement tests: 5/5 passed.
- Debug build: passed.
- git diff --check: passed.

The complete solution suite was not repeated
during Level Time implementation.

These are historical results.

Do not claim they were rerun during closeout.

Do not repeat the full solution suite merely
for documentation and Git closeout.

12. CLOSEOUT VALIDATION

Perform only necessary low-cost checks:

- git diff --check.
- Documentation consistency.
- Exact staged-file inventory.
- Complete staged-diff review.
- Confirmation unrelated changes remain unstaged.
- Confirmation timer implementation is unchanged.

Do not rebuild or launch the game.

Do not inspect screenshots, images, or video frames.

Follow repository security and bounded-command
self-stop instructions.

Report any encountered failures accurately.

13. PROMPT AND REPORT PRESERVATION

Save this substantive closeout prompt under:

AI-Logs/Prompts/2026-12-30-CSHARP-Combined-Timers-Closeout.md

Save the combined closeout report under:

AI-Logs/Reports/2026-12-30-CSHARP-Combined-Timers-Closeout.md

Preserve the standalone completion token in
the saved prompt.

Exclude automatically appended agent context.

Include both implementation prompt/report pairs
in the authorized combined commit.

Do not stage unrelated AI logs.

The closeout report must include:

- Starting branch, HEAD, and worktree state.
- Both accepted implementations.
- Neal's manual acceptance.
- Historical automated validation.
- Game Time full-suite timeout distinction.
- Documentation updated.
- Exact staged and committed files.
- Commit hashes and messages.
- Push and synchronization results.
- Preserved unrelated work.
- Any tool failures.
- Final Git status.
- Final milestone disposition.

Keep the report concise and factual.

Do not rewrite historical reports.

14. SELECTIVE COMMIT

Stage only:

- Accepted Game Time implementation.
- Accepted Level Time implementation.
- Relevant timer and presentation tests.
- Durable documentation.
- Both implementation prompts and reports.
- Combined closeout prompt and report.

Review the complete staged diff.

Suggested commit message:

Add deterministic game and level timers

Prefer one coherent combined implementation commit.

If the final report cannot accurately record the
commit and push result before being committed,
use one minimal report-only follow-up commit.

Do not embed a future commit's own hash inside
the report committed by that commit.

Avoid unnecessary intermediate commits.

15. PUSH AND SYNCHRONIZATION

After successful staged-diff review and commit:

- Push to the established C# GitHub remote.
- Use the existing branch workflow.
- Do not assume the branch is main.
- Do not force-push or rewrite history.
- Verify the pushed commit.
- Confirm local branch and upstream synchronization.
- Report actual commit hashes.

This is the one combined timer closeout and push.

Do not perform separate Game Time and Level Time
pushes.

16. DEFERRED WORK

Do not begin:

- C++ timer translation.
- C++ Flipper correction.
- Rare Spiker projectile-origin investigation.
- Other gameplay milestones.
- New timer features.

These remain separate future tasks.

17. COMPLETION CONDITIONS

Report PASS only when:

- Both accepted timer implementations remain unchanged.
- Manual acceptance is documented.
- Durable documentation is updated.
- Both implementation prompt/report pairs are preserved.
- Combined closeout prompt/report is preserved.
- Only authorized changes are committed.
- GitHub push succeeds.
- Local and remote branches are synchronized.
- Unrelated work remains preserved.
- Tempest-CPP remains untouched.
- No deferred milestone was started.

Otherwise report PARTIAL or BLOCKED with the
exact remaining issue and required handoff.

Do not begin another milestone.

TEMPEST-END-CSHARP-COMBINED-TIMERS-CLOSEOUT