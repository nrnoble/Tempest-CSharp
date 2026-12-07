# Level 43 Spiker Continuous-Growth Correction

## Scope

Correct the remaining Level 43 Spiker behavior discrepancy without changing
spinner/input behavior or the established Level 43 enemy configuration.

Neal's corrected manual MAME evidence establishes that:

- Level 43 allows a maximum of one Spiker in the tube at a time.
- Once a Spiker appears, it grows its Spike continuously to maximum height
  unless destroyed by a Blaster shot first.
- The behavior is one sustained growth attempt, not several shorter attempts.
- The earlier spinner-control concern was incorrect and is withdrawn.

The C# Spiker currently can make multiple shorter growth attempts. The task is
to determine why that happens and correct the smallest sufficient layer.

## Configuration preservation

Do not change:

- MaximumTankers = 2
- default Spikes
- MaximumSpikers = 1
- MaximumPulsars = 5
- MaximumFuseballs = 3
- spinner or input behavior
- unrelated enemy movement, firing, scoring, deaths, re-entry, Super Zapper,
  completion, or transitions

## Investigation and implementation

Inspect the current C# implementation, tests, project documentation, and
accepted earlier-level behavior. Determine whether the repeated short attempts
come from level-specific configuration, shared Spiker lifecycle/state logic,
admission/re-entry handling, or another mechanism.

Do not assume fundamentally new Spiker behavior is required. Do not modify
shared Spiker behavior unless Level 43 cannot reproduce the observed behavior
through existing level/configuration architecture.

For Level 43:

1. Permit no more than one active Spiker.
2. Once admitted and building, continue growth until the existing project
   maximum Spike height unless a Blaster shot destroys the Spiker first.
3. Do not voluntarily terminate shorter growth and start another attempt.
4. Preserve normal Spiker destruction and existing re-entry/accounting.

Use the project's existing maximum Spike-height interpretation unless source
provides clear evidence that the value itself is incorrect.

## Tests and validation

Add observable gameplay/state coverage for:

- Level 43's one-Spiker concurrency cap;
- continuous growth to maximum for a surviving Level 43 Spiker;
- no repeated shorter growth attempts;
- destruction before maximum terminating growth normally; and
- relevant earlier-level Spiker behavior remaining unchanged.

Run focused Level 43 and shared Spiker tests, relevant earlier-level
regression coverage if shared code changes, the complete suite, a fresh
Release build, and `git diff --check`.

Do not launch interactive Tempest. After validation, provide the
task-appropriate command for manual Level 43 testing.

## AI-Log and Git boundaries

Create a paired implementation report under
`AI-Logs/Reports/2026-12-06-level43-spiker-continuous-growth-correction-report.md`.

The report must distinguish corrected manual MAME evidence, the withdrawn
spinner concern, the C# defect/root cause, implementation, shared versus
Level-43-specific impact, validation, unresolved issues, manual status, branch,
HEAD, worktree/index state, and changed files.

Do not stage, commit, push, reset, restore, stash, clean, rebase, force-push,
rewrite history, or discard unrelated work.

This prompt authorizes implementation and automated validation only. Stop before
final closeout and Level 44 work.

TEMPEST-END-LEVEL43-SPIKER-CONTINUOUS-GROWTH-FIX
