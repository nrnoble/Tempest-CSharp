Before doing anything else, open and read the entire repository file:

`.github/copilot-instructions.md`

Do not rely only on instructions supplied automatically in agent context. Actually open the file and follow it throughout this task.

Then read the existing Level 34 investigation report:

`AI-Logs/Reports/2026-12-05-level34-read-only-investigation-report.md`

Do not repeat the completed Level 34 investigation.

## Objective

Resolve one remaining Level 34 question:

**What ordinary original enemy supply should Level 34 use?**

This is a narrowly bounded read-only investigation. Do not implement Level 34.

## Already settled

The following Level 34 requirements are settled and must not be reinvestigated:

- No starting Spikes.
- No Spikers.
- Maximum Fuseballs = 5.
- Maximum Pulsars = 3.
- Maximum Tankers = 2.
- Practical Flipper/Tanker speed remains the same as accepted Level 33.
- Projectile-speed translation remains the same as accepted Level 33.

Also retain the existing Level 34 investigation's supported findings unless this supply investigation produces direct evidence relevant to them:

- Level 34 reuses the established Level 2/18 tube/presentation family.
- Level 34 uses palette cycle 2.
- Level 34 uses the established shared `$0B` / `EightAdvanceTurn` Flipper movement program identified by the investigation.
- Tanker cargo uses the existing typed cargo architecture with homogeneous Flipper or Fuseball pairs.
- Level 34 will become terminal and Level 35 will remain unsupported when implementation occurs.

Do not investigate timing equivalence, speed calibration, Tanker cargo, palette fidelity, enemy maxima, or presentation in this task.

Accepted Levels 1–33 are frozen. Do not propose changes to Level 33.

## Supply discrepancy to resolve

The completed Level 34 investigation found that the local ROM listing appears to yield `$1B` / decimal 27 for Level 34 ordinary supply.

It also found that applying the apparent interpretation of that table to Level 33 conflicts with the accepted Level 33 ordinary supply of 33.

Determine why.

Use only current production source, current tests, tracked project documentation/reports, and the approved project-local Atari ROM/disassembly material.

Specifically determine:

1. What the relevant ROM table represents.
2. Whether `$1B` / 27 is actually the Level 34 ordinary original enemy supply.
3. Why the same apparent interpretation conflicts with accepted Level 33 supply 33.
4. Whether the discrepancy is caused by an indexing issue, displayed-level versus internal/effective-level mapping, difficulty grouping, table interpretation, project translation, or another cause directly supported by evidence.

Do not guess.

Do not change accepted Level 33 merely to reconcile the table.

## Investigation limits

Keep this investigation small.

Do not:

- launch the game;
- launch MAME;
- inspect screenshots, images, videos, or frames;
- use external web research;
- investigate unrelated ROM behavior;
- inspect Neal's private scratchpad;
- enumerate or inspect gameplay recordings;
- modify source, tests, configuration, durable documentation, SDKs, packages, extensions, or environment;
- stage, commit, push, reset, clean, stash, create branches, or manipulate worktrees.

Once the Level 34 supply is established with reasonable confidence, stop.

If current local evidence cannot reliably resolve it, stop and say so. Do not begin another investigation chain. Neal can provide a manual project decision if necessary.

## Required documentation

Follow `.github/copilot-instructions.md` for substantial-task logging.

Preserve this substantive task under `AI-Logs/Prompts` with an appropriate descriptive date-prefixed filename.

Create a corresponding report under `AI-Logs/Reports`.

The report should be concise and contain:

1. Question investigated
2. Evidence inspected
3. Meaning of the relevant ROM table
4. Explanation of the apparent Level 33 contradiction
5. Level 34 supply conclusion and confidence
6. Any remaining uncertainty
7. Confirmation that accepted Levels 1–33 were not changed
8. Confirmation that no implementation, tests, game/MAME launch, Git mutation, or environment changes occurred

Do not rewrite the existing Level 34 investigation report. It remains historical evidence.

## Final response

State:

- the Level 34 ordinary original supply conclusion;
- why the apparent Level 33 contradiction occurred;
- the new prompt path;
- the new report path;
- whether Level 34 is now ready for a separate implementation prompt.

Then stop.

End with:

LEVEL 34 SUPPLY INVESTIGATION COMPLETE

TEMPEST-END-LEVEL34-SUPPLY-INVESTIGATION-20261204
