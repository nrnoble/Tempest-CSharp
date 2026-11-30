# Fresh Level 20 Flipper Selection and Movement ROM Trace

Date: 2026-11-29

## Scope

Perform a fresh, read-only trace against `Reference/arcade/Tempest Rom Source
code.md` to resolve the two Flipper blockers in
`AI-Logs/Reports/2026-11-29-fresh-level20-rom-configuration-investigation-report.md`:

1. Whether the medium/default Level 20 selector can directly assign an ordinary
   original Flipper.
2. Which ROM P-code program applies to each legitimate visible Level 20
   Flipper source, including Tanker cargo.

Use the fresh investigation report as current context and the local disassembly
as primary implementation authority. Historical Level 20 reports are leads
only. Accepted Levels 1-19 remain frozen.

## Required trace

For ordinary selection, establish Level 20 Flipper min/max, availability
calculation, minimum-satisfaction behavior, random remaining selection,
single-available-species behavior, alternate ordinary creation paths, Egg
hatching, and reconstruction/re-entry type preservation. Distinguish ordinary
original identities from Tanker cargo.

Inventory each normal visible-Flipper source: ordinary original selection,
latent and released Tanker cargo, cargo re-entry, ordinary reconstruction,
Spiker terminal conversion to Tanker cargo, and any other ROM-backed source.
For each, identify identity origin, whether it consumes the 23-original
ordinary supply, and when its movement P-code is assigned.

For movement, independently trace the effective level index, `flipper_move`
table value, P-code consumer, program semantics and cadence, lane-direction
reversal, Spike predicate, radial/lane behavior, shared rim handoff, ordinary
versus cargo applicability, and cargo-specific initialization. Reconfirm
Flipper/Tanker speed only if needed to interpret movement. Do not rely on an
old `$24` assertion without fresh table and consumer evidence.

Compare historical findings only after the ROM trace. Classify them as
CONFIRMED, CORRECTED, REJECTED, or STILL UNRESOLVED. State whether this closes
the previous ordinary-selection composition uncertainty, whether a
non-blocking composition uncertainty remains, and whether both Flipper
blockers are ready for a future implementation.

## Constraints and completion

- Read-only ROM investigation; do not implement Level 20.
- Do not modify production, tests, recordings, profiles, or durable project
  documentation.
- Do not stage, commit, or push.
- Do not inspect protected raw ROM copies, `TEMP/myNotes.md`, recordings, or
  unrelated Level 20 questions.
- Do not launch the interactive game or claim manual arcade acceptance.
- Record automated validation as not applicable if no code is changed.
- Create this prompt and the paired report at the standard date-prefixed paths.

Expected report:
`AI-Logs/Reports/2026-11-29-fresh-level20-flipper-selection-movement-trace-report.md`

The report must include the exact ordinary-selection conclusion, complete
visible-Flipper source inventory, ROM movement value, semantic pseudocode,
ordinary-versus-cargo applicability, historical reconciliation, composition
confidence, unresolved items, validation status, and final readiness result.

TEMPEST-END-FRESH-LEVEL20-FLIPPER-SELECTION-MOVEMENT-TRACE-COMPLETE
