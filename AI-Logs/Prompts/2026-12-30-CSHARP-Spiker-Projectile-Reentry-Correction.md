TEMPEST C# — SPIKER PROJECTILE AND LANE REENTRY CORRECTION
Focused Investigation, Implementation, and Validation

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
be found, STOP before any project or repository action.

1. PROJECT

Writable C# repository:

C:\Users\nrnob\source\repos\Tempest

Verify the repository location, branch, HEAD,
upstream, and worktree state.

Read and follow:

.github/copilot-instructions.md

Preserve all unrelated tracked and untracked changes.

The separate Tempest-CPP repository is not authorized
for modification.

2. OBJECTIVE

Investigate and correct two observed C# Spiker defects:

A. Inconsistent projectile movement and spawning.

B. Incorrect lane reuse after Spiker descent and
   subsequent reentry.

Preserve existing accepted Spike growth and
destruction behavior.

Do not introduce new gameplay mechanics.

3. DEFECT A — SPIKER PROJECTILES

Neal has observed:

- Spiker projectiles sometimes move slower than
  the Spiker that fired them.
- Sometimes they move faster.
- Sometimes they appear to move at the same speed.
- Occasionally, shots emerge from the bottom of
  a lane without a visible Spiker.

These observations were made in C# gameplay.

Expected behavior:

A Spiker projectile must travel up the tube faster
than its firing Spiker.

This is an established arcade-fidelity requirement.

Investigate:

- Projectile creation.
- Projectile ownership and origin.
- Spiker position at firing.
- Projectile initial position.
- Projectile movement speed.
- Spiker movement speed.
- Simulation timing and update order.
- Projectile behavior after Spiker destruction.
- Death/reconstruction interactions.
- Level-specific speed configuration.

Do not assume all four observations share one cause.

A projectile remaining after its firing Spiker
has disappeared is not automatically a defect.

Determine whether apparently ownerless projectiles
were legitimately fired earlier or were incorrectly
created or positioned.

Use actual production state and lifecycle evidence.

Do not introduce a requirement that every projectile
must retain a visible firing Spiker.

4. DEFECT B — SPIKER LANE REENTRY

Neal has observed incorrect behavior on some levels
below Level 30.

Spikers repeatedly climb and descend within the
same lane.

In some cases, only two Spikers remain active,
each repeatedly cycling through its original lane.

The pattern can continue until the Spiker is
destroyed or its lifecycle otherwise ends.

Neal reports that representative Levels 30 and
above do not exhibit this problem.

Expected behavior:

When a surviving Spiker returns to the bottom
and becomes eligible to climb again, a fresh
random lane selection must occur.

The newly selected lane may be:

- Different from the previous lane.
- The same as the previous lane.

Both outcomes are valid.

Do not force a different lane.

The defect is failure to perform a new random
selection, not selection of the same lane itself.

5. LANE REENTRY INVESTIGATION

Trace the production Spiker lifecycle:

- Initial admission.
- Initial lane selection.
- Climbing.
- Spike growth.
- Descent.
- Return to the bottom.
- Reentry eligibility.
- New lane selection.
- Destruction.
- Identity and wave accounting.

Compare representative affected levels below 30
with representative levels at or above 30.

Determine whether the difference arises from:

- Shared lifecycle logic.
- Level configuration.
- Random lane-selection calls.
- Reentry state.
- A demonstrated interaction with another system.

These are possible investigation areas,
not assumed causes.

Do not add level-specific exceptions unless
the source evidence establishes they are necessary.

6. SPIKE BEHAVIOR PROTECTION

Spikes are part of the Spiker lifecycle.

Inspect relevant Spike interactions only as needed
to validate the two demonstrated defects.

Preserve:

- Spike growth.
- Spike height.
- Spike destruction.
- Spiker interaction with existing Spikes.
- Existing lane and reentry restrictions.
- Existing scoring.
- Existing wave completion behavior.

Do not modify Spike mechanics without a
demonstrated defect directly relevant to this task.

If another independent Spike defect is discovered,
document it separately rather than expanding scope.

7. ROOT-CAUSE GATE

Before modifying production code:

- Identify the relevant production paths.
- Establish reproducible failing conditions.
- Determine the precise divergence.
- Define independent expected behavior.
- Identify the smallest justified correction.

Use bounded deterministic tests where practical.

Do not rely solely on visual observations
to infer internal projectile ownership or state.

If a defect cannot be reproduced or established
from production-code evidence, report that
limitation rather than making speculative changes.

The two defects may have independent causes.

Do not force them into one implementation change.

8. IMPLEMENTATION

Correct demonstrated defects with minimal,
maintainable changes.

For projectiles:

- Preserve legitimate firing behavior.
- Ensure projectile movement satisfies the
  established faster-than-firing-Spiker requirement.
- Correct demonstrated spawning or positioning
  errors without suppressing valid projectiles.
- Preserve existing enemy firing cadence unless
  evidence directly establishes a defect.

For lane reentry:

- Perform fresh random lane selection at the
  appropriate lifecycle transition.
- Permit selection of the previous lane.
- Preserve existing random-number infrastructure.
- Preserve deterministic behavior for fixed seeds.
- Avoid introducing new concurrency or admission
  rules.

Do not change unrelated enemy behavior.

9. AUTOMATED VALIDATION

Create focused independent regression tests.

Projectile coverage:

- Projectile speed relative to firing Spiker.
- Projectile creation position.
- Correct ownership or origin accounting.
- Relevant level-specific speed configurations.
- Spiker destruction after firing.
- Death/reconstruction interactions.
- No unexplained projectile creation.

Lane-selection coverage:

- Initial lane selection.
- Descent to the bottom.
- Fresh selection on eligible reentry.
- Same-lane random outcome remains permitted.
- Different-lane random outcome occurs when selected.
- Multiple successive reentry cycles.
- Representative levels below 30.
- Representative Levels 30 and above.
- Fixed-seed determinism.

Spike regression coverage:

- Growth.
- Destruction.
- Existing lane restrictions.
- Completion obligations.

Also protect recently accepted:

- Flipper interior rotation.
- Fuseball invincibility collision correction.
- Tanker cargo lifecycle behavior.

Use actual production paths where practical.

Expected test results must be established
independently of the new implementation.

All potentially long operations require explicit
time, tick, iteration, or hang-timeout bounds.

Run focused tests first.

Run relevant shared regression tests.

Use one bounded full solution run only if justified
by the normal validation workflow.

The previous Fuseball milestone encountered seven
unrelated full-suite failures and a stalled run.

Do not reopen those unrelated failures unless a
concrete new regression implicates this correction.

Do not report canceled or stalled runs as passed.

Verify the normal Debug build.

Run git diff --check.

10. SCOPE EXCLUSIONS

Do not modify:

- Flipper movement or rotation.
- Fuseball behavior.
- Tanker cargo.
- Super Zapper.
- Audio.
- Camera or presentation.
- Tube geometry.
- Unrelated level configuration.
- Test Player strategy.
- Total Game Time.
- Total Level Time.

Do not begin C++ translation.

Do not conduct broad Atari ROM investigations.

No screenshots, images, or video-frame analysis
are authorized.

Follow repository security and stall self-stop rules.

11. MANUAL ACCEPTANCE HANDOFF

Do not launch interactive gameplay.

Provide Neal with exact PowerShell commands using
the verified executable and supported options.

Identify representative levels for:

- Spiker projectile speed.
- Projectile origin.
- Repeated Spiker descent and reentry.
- Higher-level regression comparison.

Provide a concise manual checklist.

For lane reentry, explain that repeated selection
of the same lane can be legitimate.

The acceptance criterion is fresh random selection,
not mandatory alternation.

Do not require Neal to manually establish random
selection statistically if deterministic automated
tests already establish the selection calls.

Manual acceptance remains PENDING.

12. PROMPT AND REPORT PRESERVATION

Save the substantive prompt under:

AI-Logs/Prompts/2026-12-30-CSHARP-Spiker-Projectile-Reentry-Correction.md

Save the implementation report under:

AI-Logs/Reports/2026-12-30-CSHARP-Spiker-Projectile-Reentry-Correction.md

Preserve the standalone completion token in the
saved prompt.

Exclude automatically appended agent context.

The report must include:

- Initial branch, HEAD, and worktree state.
- Reproduction evidence for each defect.
- Confirmed root causes.
- Actual implementation changes.
- Independent expected behavior.
- Focused and regression validation.
- Any failed or blocked commands.
- Unresolved observations.
- Manual testing commands.
- Manual acceptance status: PENDING.
- Final Git status.

Keep the report concise and factual.

Do not rewrite historical reports.

13. GIT RESTRICTIONS

This is an implementation task, not closeout.

Do not stage, commit, or push.

Preserve unrelated tracked and untracked material.

Do not reset, clean, stash, overwrite, or delete
existing work.

Formal closeout will occur separately after
Neal's manual acceptance.

14. COMPLETION CONDITIONS

Report PASS for automated implementation only when:

- Both demonstrated defects are independently
  investigated and root-caused.
- Required corrections are implemented.
- Projectile behavior satisfies the established
  speed and origin requirements.
- Eligible Spiker reentry performs fresh random
  lane selection.
- Existing Spike behavior remains protected.
- Focused and required regression validation passes.
- No unrelated gameplay changes are introduced.
- Prompt and report are saved.
- Manual acceptance remains pending.

If either defect remains unresolved, report PARTIAL
with the exact remaining issue.

Do not claim the entire milestone passed when
only one defect was corrected.

Do not begin another milestone.

TEMPEST-END-CSHARP-SPIKER-PROJECTILE-REENTRY