TEMPEST C# — FUSEBALL RIM-RETREAT CORRECTION
FINAL CLOSEOUT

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

Verify the actual repository location, branch, HEAD,
worktree state, and upstream remote.

Read and follow:

.github/copilot-instructions.md

This is a C# closeout task.

Do not modify the separate Tempest-CPP repository.

Preserve all unrelated tracked and untracked material.

2. ACCEPTED CORRECTION

Implementation report:

AI-Logs/Reports/2026-12-30-CSHARP-Fuseball-Rim-Retreat-Correction.md

Implementation prompt:

AI-Logs/Prompts/2026-12-30-CSHARP-Fuseball-Rim-Retreat-Correction.md

Neal has manually verified the correction.

His acceptance statement:

"I have manually verified that this has been fixed.
It now retreats with invincibility on and there is
a collision with the blaster."

Record this as manual acceptance.

The demonstrated defect involved Fuseballs entering
KillingPlayer before invincibility rejected the
Blaster death.

The accepted correction changes the ordering so
BeginPlayerKill occurs only after KillPlayerFrom
accepts the fatal collision.

With --invincible enabled, the Fuseball remains
eligible for ordinary rim movement and retreat.

Do not change the accepted implementation.

3. CLOSEOUT OBJECTIVE

Formally close the C# Fuseball rim-retreat correction.

Authorized:

- Review Git state.
- Reconcile the implementation report and source diff.
- Update durable development documentation.
- Record Neal's manual acceptance.
- Preserve the implementation prompt and report.
- Create the closeout prompt and report.
- Perform necessary low-cost Git validation.
- Selectively stage authorized changes.
- Commit and push to the established C# remote.
- Verify local/remote synchronization.

Not authorized:

- Additional gameplay changes.
- New tests or features.
- Refactoring.
- New Fuseball investigations.
- Spiker projectile corrections.
- Timer implementation.
- C++ changes.

4. IMPLEMENTATION RECONCILIATION

The implementation report identifies these files:

src/Tempest.Game/TempestGame.cs

tests/Tempest.Game.Tests/FuseballTerminalMovementTests.cs

Verify the actual changes.

Confirm that the correction:

- Prevents an invincible Fuseball collision from
  leaving the actor in KillingPlayer.
- Preserves normal fatal-collision behavior.
- Preserves existing Fuseball movement timing.
- Preserves ordinary rim movement and retreat.
- Preserves death/reconstruction behavior.
- Does not modify Flipper rotation.
- Does not modify unrelated gameplay.

Do not infer additional changes from the report.

Do not modify production code during closeout.

If implementation changes cannot be reliably
distinguished from unrelated modifications,
STOP and report the specific ambiguity.

5. WORKTREE PROTECTION

Inspect:

- Branch and HEAD.
- Staged changes.
- Unstaged changes.
- Untracked files.
- Upstream synchronization.

The implementation report identified an existing
unrelated modification:

tests/Tempest.Game.Tests/AttractModeTests.cs

Preserve that modification exactly.

Also preserve unrelated untracked material,
including existing AI logs, .cursor/, TestResults/,
and the Tempest MAME MCP planning document.

Do not stage unrelated work.

Do not use:

git add -A
git add .
git reset --hard
git clean
git stash

Do not overwrite or delete existing files.

Use explicit paths and selective hunks where needed.

6. DURABLE DOCUMENTATION

Update the established C# development documentation
and behavior specification as appropriate.

Record:

- The confirmed Fuseball rim-sticking defect.
- The invincibility/collision lifecycle root cause.
- The accepted collision-order correction.
- Normal fatal collisions remain unchanged.
- Invincible collisions no longer trap Fuseballs
  in KillingPlayer.
- Fuseballs remain eligible for ordinary retreat.
- Neal's manual acceptance.
- Historical automated validation.
- Formal closeout status.

Distinguish automated findings from Neal's
manual observations.

Do not claim that Neal manually tested every level.

Do not describe the correction as a new arcade
behavior or timing calibration.

Keep documentation concise.

Do not rewrite historical reports.

7. HISTORICAL VALIDATION

The implementation report recorded:

- Pre-correction reproduction: confirmed failure.
- Focused Fuseball tests: 24/24 passed.
- Related regression tests: 85/85 passed.
- Debug solution build: passed.
- Release solution build: passed.
- git diff --check: passed.

The full Debug solution test run was canceled.

It reported seven unrelated failures involving:

- BonusLifeTests.
- Level4CandidateTests.
- SimulationTests.

The run subsequently made no progress and was
stopped under the stall self-stop rule.

This is NOT a full-suite pass.

Preserve that distinction in documentation.

Do not rerun the complete suite solely for closeout.

Do not investigate those unrelated failures.

8. CLOSEOUT VALIDATION

Perform only appropriate low-cost checks:

- git diff --check.
- Documentation consistency.
- Staged-file inventory.
- Complete staged-diff review.
- Confirmation unrelated modifications remain unstaged.
- Confirmation implementation code is unchanged.

Do not rebuild or launch the game.

Do not run another full test suite.

Do not inspect screenshots, images, or video frames.

Follow repository security and bounded-command
self-stop instructions.

Report any encountered failures accurately.

9. PROMPT AND REPORT PRESERVATION

Save this substantive closeout prompt under:

AI-Logs/Prompts/2026-12-30-CSHARP-Fuseball-Rim-Retreat-Closeout.md

Save the closeout report under:

AI-Logs/Reports/2026-12-30-CSHARP-Fuseball-Rim-Retreat-Closeout.md

Preserve the standalone completion token in the
saved prompt.

Exclude automatically appended agent context.

Include the relevant implementation prompt and
report in the authorized closeout commit.

Do not modify historical reports.

The closeout report must include:

- Starting branch, HEAD, and worktree status.
- Accepted implementation summary.
- Neal's manual acceptance.
- Historical validation results.
- Canceled full-suite status.
- Documentation updated.
- Exact staged and committed files.
- Commit hashes and messages.
- Push and synchronization results.
- Preserved unrelated changes.
- Any tool failures.
- Final Git status.
- Final milestone disposition.

Keep the report concise.

10. SELECTIVE COMMIT AND PUSH

Neal explicitly authorizes formal closeout.

Stage only:

- Accepted Fuseball correction.
- Relevant focused regression tests.
- Appropriate durable documentation.
- Implementation prompt and report.
- Closeout prompt and report.

Review the complete staged diff.

Suggested implementation commit message:

Correct Fuseball collision lifecycle under invincibility

Commit only after confirming the staged changes
belong to this accepted correction.

Push to the established C# GitHub remote using
the existing branch workflow.

Do not assume the branch is main.

Do not force-push or rewrite history.

Verify local and remote tracking branches match.

If a separate report/documentation commit is needed,
keep it minimal.

Do not place a future commit's own hash inside the
report committed by that same commit.

Report actual hashes from Git output.

11. DEFERRED WORK

Do not begin:

- Spiker projectile regression correction.
- Total Game Time timer.
- Total Level Time timer.
- C++ Fuseball translation.
- C++ Flipper correction.

These are separate future milestones.

12. COMPLETION CONDITIONS

Report PASS only when:

- Manual acceptance is documented.
- Accepted implementation remains unchanged.
- Durable documentation is updated.
- Relevant prompts and reports are preserved.
- Only authorized changes are committed.
- Push succeeds.
- Local and remote branches are synchronized.
- Unrelated work remains preserved.
- Tempest-CPP remains untouched.
- No deferred milestone was started.

Otherwise report PARTIAL or BLOCKED with the
specific remaining issue and required handoff.

Do not begin another milestone.

TEMPEST-END-CSHARP-FUSEBALL-RIM-RETREAT-CLOSEOUT
