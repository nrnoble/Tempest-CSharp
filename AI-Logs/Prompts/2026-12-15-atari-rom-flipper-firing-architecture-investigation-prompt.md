# Tempest: Atari ROM Flipper Firing Architecture Investigation

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-`.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, and tagged-file information after the token must not invalidate it.

This check detects incomplete or truncated user instructions.

If verification fails, stop before any repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly identified here. Deliberately inspect repository files required for this investigation.

Follow `.github/copilot-instructions.md`, including its repository protection, evidence classification, bounded execution, and failure-reporting requirements.

## 1. Objective

Conduct a bounded, read-only investigation into the original Atari Tempest ROM's Flipper firing architecture.

The central question is:

**Do Flippers participate in the same global enemy-firing mechanism as Tankers and Spikers, and does the current C# implementation reproduce the relevant relationships correctly?**

The existing C# implementation currently uses:

- A shared firing-opportunity scheduler for Tankers and Spikers.
- A separate `UpdateFlipperFiring` path evaluated during simulation updates.

This distinction is established for the current C# implementation.

It has not yet been established as faithful to the Atari ROM.

Neal suspects that Flipper firing participates in the arcade's global enemy-firing mechanism.

Treat that suspicion as an investigation hypothesis, not an established ROM fact.

Determine whether the hypothesis is supported, contradicted, or unresolved.

Do not implement a correction during this investigation.

## 2. Starting checkpoint

The accepted measurement baseline is:

Commit:

`3d3149abaf10a1dd99a96366c3b33e259a473146`

Subject:

`Checkpoint accepted headless player measurement infrastructure`

The checkpoint was committed and pushed to `origin/master`.

Begin by verifying the current branch, HEAD, and worktree state.

Do not assume the worktree is completely clean.

Preserve all pre-existing modifications and untracked files.

Do not reset, clean, restore, stage, commit, or push.

Do not create an alternate worktree.

The only authorized new files are the paired investigation prompt and report under `AI-Logs`.

## 3. Review existing project evidence

Read:

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- The latest Headless Test Player measurement checkpoint report.
- The firing-measurement methodology investigation.
- The shared enemy-firing governor investigation and implementation reports.
- The enemy-firing timebase investigation and implementation reports.
- Relevant Flipper firing investigations and validation reports.

Use current repository source to establish the implemented C# behavior.

Use the project-local Atari ROM disassembly as the primary evidence for arcade firing architecture.

The ROM-derived disassembly is already available in the project.

Do not search the internet for a replacement disassembly.

Do not treat Mark Incitti's implementation as authoritative over Atari ROM evidence or Neal's verified arcade observations.

Avoid repeating unrelated completed investigations.

## 4. Trace the Atari ROM firing architecture

Identify the relevant ROM routines, call paths, state transitions, and data structures governing enemy firing.

Investigate:

### A. Flipper firing

Determine:

- Where Flipper firing decisions originate.
- Which routine or routines execute them.
- What conditions make a Flipper eligible to fire.
- Whether firing uses a per-Flipper delay or holdoff.
- How firing probability is determined.
- How the firing routine interacts with the game's main execution cadence.

### B. Tanker firing

Identify the equivalent Tanker firing path.

Determine whether it shares:

- A caller or scheduling gate with Flippers.
- Firing decision logic.
- Delay or holdoff handling.
- Random-number generation.
- Projectile allocation.

### C. Spiker firing

Identify the equivalent Spiker firing path.

Determine whether it shares the same mechanisms.

Do not assume that a shared routine necessarily produces identical firing probabilities or timing for every species.

## 5. Distinguish the meanings of global firing

The investigation must explicitly separate the following mechanisms.

### A. Global scheduling

Determine whether Flippers, Tankers, and Spikers receive firing opportunities from a common arcade timing gate.

Identify the relevant routine and its callers.

If the ROM uses different gates, document them.

### B. Enemy selection

Determine whether the ROM selects one enemy, multiple enemies, or iterates through eligible actors during a firing opportunity.

Identify any shared selection restrictions.

Do not infer a global one-shot limit without evidence.

### C. Individual firing eligibility

Determine whether each enemy maintains its own delay, state, or eligibility conditions.

Distinguish shared timing from per-actor firing decisions.

### D. Projectile capacity

Determine whether Flipper, Tanker, and Spiker projectiles use:

- A common projectile pool.
- Separate projectile pools.
- Shared capacity restrictions.
- Any species-specific allocation conditions.

Do not assume separate firing routines imply separate projectile capacity.

### E. Random-number consumption

Determine:

- Whether firing decisions use the same gameplay RNG mechanism.
- Whether species are evaluated in a defined order.
- Whether random checks occur before or after projectile-capacity checks.
- Whether Flipper decisions can affect subsequent Tanker or Spiker random outcomes.

Separate directly established ROM behavior from inferred consequences.

## 6. Determine actual scheduling relationships

The previous investigation identified an approximately 27.34375 Hz nominal firing-opportunity calculation.

That value has not been established as the measured runtime frequency in MAME.

Determine whether the ROM evidence supports:

1. A common nominal firing cadence for all three enemy types.
2. Separate nominal cadences.
3. A shared execution routine with species-specific eligibility.
4. Another arrangement supported by the disassembly.

Identify relevant timing constants, counters, branches, and call relationships.

Do not claim that static ROM inspection establishes the actual runtime cadence unless the evidence genuinely supports that conclusion.

If runtime measurement would be required, state that explicitly.

Do not launch MAME or install MAME MCP.

Runtime timing measurement remains a separate deferred investigation.

## 7. Compare ROM behavior with current C

Inspect the current implementation, including relevant portions of:

- `TempestGame.cs`
- `EnemyFiringGovernor.cs`
- `UpdateFlipperFiring`
- Tanker firing updates.
- Spiker firing updates.
- Enemy projectile allocation.
- Gameplay RNG handling.
- Relevant enemy lifecycle and firing-delay state.

Compare the ROM and C# mechanisms directly.

Produce a structured comparison covering:

- Scheduling.
- Eligibility.
- Holdoff/delay.
- Random checks.
- Actor evaluation order.
- Projectile capacity.
- Projectile allocation.
- RNG consumption.

For each item, classify the C# implementation as:

- CONSISTENT WITH ROM
- CONFIRMED DISCREPANCY
- INCONCLUSIVE
- INTENTIONAL PROJECT TRANSLATION

Do not classify an implementation as incorrect merely because its C# structure differs from the arcade implementation.

The project does not need to reproduce the original arcade's hardware limitations or internal data structures.

It must reproduce the relevant gameplay behavior to Neal's accepted fidelity standard.

## 8. Evaluate consequences for existing firing investigations

If Flippers participate in shared arcade firing mechanisms that C# currently omits, determine the likely consequences.

Consider:

- Tanker firing frequency.
- Spiker firing frequency.
- Flipper firing frequency.
- Shared projectile capacity.
- RNG consumption.
- Enemy firing intervals.
- Overall projectile pressure.
- Statistical comparisons between 20 Hz and approximately 27.34375 Hz.

Distinguish:

1. Consequences directly established by code.
2. Plausible but unverified consequences.
3. Effects that require runtime measurement.

Do not claim that a shared scheduling discrepancy necessarily explains the previously observed Tanker repeat-fire imbalance.

Neal's manual observations remain external arcade-fidelity evidence.

## 9. Assess correction scope

If the investigation establishes a discrepancy, recommend the smallest maintainable C# correction.

Consider whether the existing shared firing-opportunity scheduler can be reused.

Avoid introducing:

- A second firing governor.
- Per-level firing hacks.
- Duplicate RNG mechanisms.
- New enemy behavior not supported by evidence.
- Unnecessary architecture changes.

Identify which existing tests and telemetry capabilities can validate the correction.

The accepted Headless Test Player measurement baseline should be reused.

Do not rebuild the Test Player.

Do not implement the proposed correction.

## 10. Protect existing validation

The checkpoint contains ten documented baseline test failures:

- One Level 3 / ExitZoom accepted-recording mismatch.
- Two Level 6 firing tests.
- Five Level 15 Fuseball/identity tests.
- Two Level 26 cargo reconstruction tests.

These were reconciled before this investigation.

Do not reopen them unless a specific finding directly requires it.

Do not regenerate the accepted Levels 1–16 recording.

Do not modify tests or production behavior.

Do not conduct statistical firing-frequency experiments.

Do not investigate broader Pulsar or Fuseball adaptive-player support.

## 11. Evidence standards

For each important finding, provide:

- ROM routine or symbol.
- Relevant address where available.
- Call-path evidence.
- Relevant branch, counter, or data dependency.
- Corresponding C# method or location.
- Confidence classification.
- Remaining uncertainty.

Use direct ROM evidence wherever possible.

Do not turn a plausible interpretation into a confirmed fact.

If the local disassembly is insufficient to resolve a question, state the limitation.

Do not pursue an unbounded reverse-engineering investigation.

Prefer a useful, evidence-supported partial conclusion over speculative certainty.

## 12. Deliverable

Create a dated investigation report under:

`AI-Logs/Reports/`

Use a descriptive filename consistent with repository conventions.

Preserve the substantive prompt under:

`AI-Logs/Prompts/`

The report must include:

### A. Executive conclusion

Answer:

**Does the Atari ROM use a shared firing mechanism for Flippers, Tankers, and Spikers?**

Use one of:

- YES
- NO
- PARTIALLY
- INCONCLUSIVE

Explain exactly what is shared and what is not.

### B. ROM firing architecture

Document the relevant call paths, timing gates, and decision mechanisms.

### C. C# comparison

Identify confirmed matches, discrepancies, and unresolved questions.

### D. Projectile capacity and RNG

Explain whether Flipper firing affects shared projectile allocation and random-number consumption.

### E. Impact assessment

Explain the consequences for existing Tanker/Spiker firing investigations and future statistical calibration.

### F. Correction recommendation

If justified, recommend one bounded implementation milestone.

If the current architecture is consistent with ROM behavior, explicitly recommend no correction.

### G. Validation implications

Identify the minimum focused tests and telemetry checks needed for any later correction.

### H. Unresolved evidence

List questions that require runtime measurement or further evidence.

### I. Repository status

Confirm that production code, tests, recordings, and durable specifications remain unchanged.

## 13. Execution constraints

This is a read-only investigation.

Do not modify gameplay.

Do not modify tests.

Do not change firing cadence.

Do not change RNG behavior.

Do not alter enemy projectiles.

Do not change the adaptive player.

Do not update durable project specifications during this investigation.

Do not launch the interactive game.

Do not launch MAME.

Do not install MAME MCP.

Do not perform statistical experiments.

Do not stage, commit, or push.

Only the paired AI prompt and investigation report may be created.

All commands and analyses must be bounded.

If evidence is insufficient, report the uncertainty and stop rather than expanding into unrelated reverse engineering.

## 14. Final response

Provide a concise summary containing:

1. Whether Flipper firing shares the arcade's global firing mechanism.
2. What the ROM establishes.
3. Whether current C# behavior differs.
4. Likely impact on Tanker/Spiker firing.
5. Whether a correction is recommended.
6. Remaining uncertainty.
7. Report location.
8. Confirmation that no gameplay changes were made.

Stop after reporting.

Await Neal's review before implementing anything.

TEMPEST-END-ATARI-ROM-FLIPPER-FIRING-ARCHITECTURE-INVESTIGATION