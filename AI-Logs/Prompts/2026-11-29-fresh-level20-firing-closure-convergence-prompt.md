# Fresh Level 20 Firing-Parameter Closure and Investigation-Convergence Check

Perform one bounded, read-only Level 20 investigation. Determine only the
medium/default firing configuration required by the already accepted enemy
firing architecture. Do not implement Level 20 or reopen accepted fundamentals
such as firing lifecycle, actor eligibility, shot creation/movement/capacity,
collision, destruction, Tanker or Flipper behavior, Spiker/Pulsar behavior,
identity, reconstruction, or completion.

Read `AI-Logs/Reports/2026-11-29-fresh-level20-rom-configuration-investigation-report.md`
as immediate authority and independently close the firing values using the
local arcade disassembly. Older Level 20 reports are leads only. Do not
investigate the unresolved Tanker-cargo `$9b07` branch.

Establish for displayed Level 20, medium/default:

1. enemy-shot holdoff/cadence;
2. maximum simultaneous enemy shots / slot limit;
3. enemy-shot speed;
4. Flipper, Tanker, Spiker, Pulsar, and Fuseball firing eligibility; and
5. any other level-specific parameter required by the accepted generic firing
   system.

For each value, state the ROM source/table/range, effective Level 20 index,
raw value, semantic value expected by the existing C# architecture, and
HIGH/MEDIUM/LOW confidence. Trace only enough of the ROM consumer to prove the
value reaches the existing firing path; do not reconstruct the full firing
state machine or unrelated modes.

Use the established Level 20 species eligibility: Tanker, Spiker, and Pulsar
eligible; Fuseball ineligible; ordinary original Flipper not directly
selectable. State only whether legitimate visible cargo Flippers use the
existing firing architecture and whether ROM enables that firing. Do not
reopen cargo movement or identity semantics. If evidence requires genuinely
new behavior, report the conflict and stop.

Provide a compact configuration sheet, a convergence classification
(`BLOCKER CLOSED`, `BLOCKER PARTIALLY CLOSED`, or `NO MATERIAL CLOSURE`), and
an updated classification of every blocker in the immediate report. Include
the blocker count before/after, whether a blocker was closed or created,
whether remaining blockers are independent, evidence of convergence, and
whether fresh Level 20 implementation is ready. Do not create blockers from
nearby but unnecessary ROM details. End with exactly one of:

- `INVESTIGATION PATH CONVERGING`
- `INVESTIGATION PATH SHOWING DIMINISHING RETURNS`
- `INVESTIGATION PATH NOT CONVERGING`

Do not modify production, tests, recordings, profile, or durable project
documentation. Write this prompt and its paired report under `AI-Logs/`; do
not stage, commit, or push. No game launch or manual gameplay acceptance is
requested. Verify the ROM/table arithmetic and read back the two artifacts;
automated tests are not required for this read-only investigation.

TEMPEST-END-FRESH-LEVEL20-FIRING-CLOSURE-CONVERGENCE-COMPLETE
