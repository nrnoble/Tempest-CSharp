TEMPEST C# — FUSEBALL RIM-STICKING REGRESSION
Focused Investigation, Correction, and Automated Validation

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

1. PROJECT AND AUTHORITY

Writable C# repository:

C:\Users\nrnob\source\repos\Tempest

Verify the actual repository location, branch, HEAD,
and worktree state.

Read and follow:

.github/copilot-instructions.md

The C# implementation is the subject of this correction.

Do not modify the separate Tempest-CPP repository.

Preserve all unrelated tracked and untracked changes.

The recently corrected C# Flipper interior-rotation
behavior is accepted and must remain unchanged.

2. CONFIRMED USER OBSERVATIONS

Neal has observed Fuseballs becoming stuck on the rim.

Reproduction circumstances:

- The Blaster remains stationary and inactive.
- Gameplay continues for an extended period,
  sometimes longer than one minute.
- Eventually, a Fuseball reaches the rim.
- The Fuseball remains on the rim instead of
  retreating down the tube.
- Neal has not observed it resume normal retreat.

The defect is easier to reproduce using:

--invincibility

However, Neal has NOT established that invincibility
causes the defect.

Without invincibility, a Fuseball that remains on
the rim can trap the player.

This can force the player to use the Super Zapper
or lose a life.

Neal suspects that Fuseball behavior on higher
levels may not exhibit this problem.

That observation is not yet a confirmed explanation.

Do not assume the cause.

3. OBJECTIVE

Identify and correct the demonstrated Fuseball
rim-sticking defect.

Establish why a Fuseball can reach the rim and
fail to perform its expected retreat.

Determine whether invincibility:

A. Changes Fuseball behavior or state transitions.

B. Merely allows gameplay to continue long enough
   for an existing defect to become observable.

C. Interacts with another relevant lifecycle condition.

Use evidence to distinguish these possibilities.

Do not assume any explanation before investigation.

4. BOUNDED INVESTIGATION

Inspect the actual production Fuseball lifecycle.

Trace:

- Fuseball creation and admission.
- Movement up the tube.
- Rim arrival.
- Rim movement and lane selection.
- Retreat initiation.
- Movement back down the tube.
- Re-entry or subsequent lifecycle behavior.
- Collision with the Blaster.
- Blaster death and reconstruction.
- Invincibility-related collision handling.
- Any relevant level-specific configuration.

Determine the actual conditions governing retreat.

Identify any state, timer, movement constraint,
or transition that can prevent retreat indefinitely.

Do not assume a timer is responsible.

Do not assume invincibility modifies enemy behavior.

Use the existing implementation and accepted
behavior specifications as the primary evidence.

Avoid unrelated Atari ROM investigations.

5. CONTROLLED REPRODUCTION

Prefer bounded deterministic or headless simulation
over repeated interactive gameplay.

Use the actual production simulation paths.

Establish a reproducible scenario involving:

- A stationary Blaster.
- No player movement.
- No player firing.
- A Fuseball reaching the rim.
- Sufficient simulated time to observe whether
  the Fuseball retreats.

Compare equivalent conditions:

A. Invincibility enabled.

B. Invincibility disabled.

Use the same level configuration and deterministic
seed or initial conditions where supported.

Record any differences in:

- Fuseball position.
- Fuseball state.
- Rim arrival.
- Retreat initiation.
- Retreat completion.
- Collision handling.
- Blaster death and reconstruction.

Do not treat a run terminated by Blaster death as
evidence that Fuseball retreat works correctly.

If normal gameplay cannot survive long enough
to observe the relevant state, use a narrowly scoped
deterministic test fixture to isolate the Fuseball
lifecycle without altering production behavior.

Keep all reproduction runs explicitly bounded.

A long wait must not become an indefinite test.

6. LEVEL-SPECIFIC COMPARISON

Identify a representative affected level from
the available evidence or controlled reproduction.

Compare its Fuseball behavior with representative
higher-level configurations where Fuseballs occur.

Determine whether the difference is caused by:

- Shared Fuseball behavior.
- Level-specific parameters.
- Tube geometry or lane constraints.
- Lifecycle conditions.
- Another demonstrated production-code difference.

These are investigation possibilities, not
assumed causes.

Do not perform an exhaustive level-by-level
investigation unless a concrete finding requires it.

Do not modify level configuration merely to hide
a shared lifecycle defect.

7. ROOT-CAUSE REQUIREMENT

Before modifying production code:

- Establish a reproducible failing condition.
- Identify the responsible production path.
- Explain the expected retreat behavior.
- Identify the precise divergence.
- Establish an independent regression expectation.

Prefer direct state-transition evidence over
visual inference.

If the defect cannot be reproduced, perform one
bounded source-based investigation of the relevant
retreat conditions.

Do not invent a correction merely to produce
a code change.

If the cause remains unproven, report PARTIAL
with findings and a focused manual handoff.

8. IMPLEMENTATION

Once the cause is established, implement the
smallest maintainable correction.

Requirements:

- Fuseballs must follow their intended rim
  lifecycle and retreat behavior.
- Invincibility must not unintentionally alter
  enemy movement or retreat behavior.
- Normal collision behavior must remain intact.
- Existing Fuseball movement timing must remain
  unchanged unless demonstrated to be defective.
- Existing higher-level Fuseball behavior must
  remain correct.
- Death and reconstruction must remain correct.
- Enemy identity and completion accounting must
  remain correct.

Do not introduce an arbitrary retreat timeout.

Do not add special-case behavior solely for
--invincibility unless the evidence establishes
that invincibility itself is responsible.

Avoid broad refactoring.

Add concise maintainability-focused comments
where the corrected lifecycle rule is not obvious.

9. SCOPE EXCLUSIONS

Do not modify:

- Flipper rotation or movement.
- Spiker movement.
- Spiker projectile behavior.
- Tanker cargo behavior.
- Enemy firing cadence.
- Super Zapper behavior.
- Tube geometry.
- Camera or presentation.
- Audio.
- Unrelated level configuration.
- Test Player strategy.

The Super Zapper may be relevant to understanding
the player's predicament, but changing it is
outside this milestone.

Do not begin the deferred Spiker-shot correction.

Do not modify Tempest-CPP.

No screenshot, image, or video-frame analysis
is authorized.

10. AUTOMATED VALIDATION

Create focused regression tests that exercise
the demonstrated production defect.

Verify as applicable:

A. Fuseball reaches the rim.

B. Expected retreat transition occurs.

C. Fuseball actually moves back down the tube.

D. The Fuseball does not remain indefinitely
   in an invalid rim state.

E. Invincibility-enabled behavior.

F. Equivalent normal collision-enabled behavior.

G. Blaster death/reconstruction interactions.

H. Representative higher-level Fuseball behavior.

I. Existing enemy lifecycle and wave completion.

J. Previously accepted Flipper rotation behavior.

Use independent expectations derived from the
established lifecycle rules.

Do not derive expected results from the newly
modified implementation.

Use explicit simulation tick, iteration, process,
or hang-timeout bounds.

Run focused tests first.

Run relevant shared regression tests.

Perform one bounded full solution test run if
required by the normal project workflow.

Do not repeatedly rerun full suites without
a concrete reason.

Verify the normal Debug build if implementation
changes were made.

Run git diff --check.

Follow the repository's Windows security and
stall self-stop instructions.

Never report a canceled, blocked, or timed-out
command as passed.

11. MANUAL ACCEPTANCE HANDOFF

Do not launch interactive gameplay.

Provide Neal with exact PowerShell launch commands
using the verified executable and supported options.

Include:

- A representative affected level.
- A stationary-Blaster reproduction procedure.
- A comparison using --invincibility.
- A normal gameplay comparison where practical.
- The expected Fuseball rim and retreat behavior.

Keep manual testing focused.

Do not require Neal to wait indefinitely.

Explain which cases automated tests established
and which require visual confirmation.

Manual acceptance remains PENDING until Neal
reports the results.

12. PROMPT AND REPORT PRESERVATION

Save the substantive prompt under:

AI-Logs/Prompts/2026-12-30-CSHARP-Fuseball-Rim-Retreat-Correction.md

Save the implementation report under:

AI-Logs/Reports/2026-12-30-CSHARP-Fuseball-Rim-Retreat-Correction.md

Preserve the standalone completion token in
the saved prompt.

Exclude automatically appended agent context.

The report must record:

- Starting branch, HEAD, and worktree state.
- Reproduction conditions.
- Affected level or levels.
- Invincibility comparison.
- Confirmed root cause, if established.
- Actual production changes.
- Focused regression expectations.
- Automated validation results.
- Any blocked or failed commands.
- Remaining uncertainty.
- Manual testing commands.
- Manual acceptance status: PENDING.
- Final Git status.

Keep the report concise and factual.

Do not rewrite historical reports.

13. GIT RESTRICTIONS

This is an implementation task, not closeout.

Do not stage, commit, or push.

Do not reset, clean, stash, overwrite, or delete
unrelated work.

Preserve the accepted Flipper correction and
all unrelated tracked and untracked material.

Formal closeout will occur separately after
Neal's manual acceptance.

14. COMPLETION CONDITIONS

Report PASS for automated implementation only when:

- The defect is reproduced or conclusively
  established through production-code evidence.
- The root cause is identified.
- A focused correction is implemented.
- Expected Fuseball retreat behavior is restored.
- Invincibility-related behavior is evaluated.
- Required automated validation passes.
- Existing accepted gameplay remains protected.
- No unrelated changes are introduced.
- Prompt and report are saved.
- Manual acceptance remains pending.

If these conditions cannot be established,
report PARTIAL or BLOCKED.

Do not make speculative changes.

Do not begin another milestone.

TEMPEST-END-CSHARP-FUSEBALL-RIM-RETREAT
