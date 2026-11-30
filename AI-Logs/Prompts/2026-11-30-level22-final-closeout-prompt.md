# Tempest Level 22 Final Closeout Prompt

Date: 2026-11-30

## Scope and authority

Perform the final closeout of manually accepted Level 22. Neal's manual
acceptance is authoritative: gameplay, presentation, enemy behavior, Tanker
cargo, Spikers, Pulsars, Fuseballs, and wave completion/playability all pass;
no Level 22 blocker is reported. Do not reopen Level 22 investigation or
implementation, and do not modify accepted gameplay.

Read these reports completely before project action:

- `AI-Logs/Reports/2026-11-29-fresh-level22-rom-configuration-investigation-report.md`
- `AI-Logs/Reports/2026-11-29-level22-tanker-cargo-encoding-investigation-1-report.md`
- `AI-Logs/Reports/2026-11-29-level22-tanker-cargo-encoding-investigation-2-report.md`
- `AI-Logs/Reports/2026-11-29-bounded-level22-implementation-report.md`

Cargo Investigation 2 controls. Record the ROM-backed Level 22 result
`tanker_load = [$01,$01,$01,$01]`, so Level 22 Tankers carry two Flippers.
Reject `[$01,$01,$03,$03]` as a wrong table-range interpretation. Preserve the
general homogeneous cargo-group semantics `$01` = two Flippers, `$02` = two
Pulsars, `$03` = two Fuseballs. Do not claim later-level cargo selection or
implement future cargo types. Level 22 ordinary Fuseballs are separate from
Tanker cargo.

## Accepted Level 22 record

- Presentation: displayed 22; effective parameter level `$16` / 22; canonical
  Shape 6 / Level 6; ROM shape row 5; Board 5; cycle-1 palette. Shape 6
  presentation is shared; no Level-22-specific calibration exists.
- Wave: ordinary supply 25; physical enemy envelope 7; Flippers 0-4, Tankers
  1-2, Spikers 1-2, Pulsars 1-3, Fuseballs 1-1; mixed fixed/variable selector.
- Starting Spikes: raw `$D4`, accepted host translation about 28.571428.
- Flippers/Tankers: `$0B` / EightAdvanceTurn; raw speed `$94`, accepted host
  translation 3.375.
- Spikers: 1-2, raw speed `$D8`, accepted shared Spiker lifecycle.
- Pulsars: 1-3, threshold `$A0`, beat `$04`, flip rate `$14`, medium/default
  firing disabled.
- Fuseballs: 1-1, movement flag `$40`, probability `$C0`, shared lifecycle.
- Medium/default firing: raw holdoff `$14` translated to 20 ticks; raw last
  shot slot `$02` resolves to three simultaneous shots; raw shot speed `$C0`
  uses the accepted +3 depth-units/tick host translation. Do not present host
  translations as literal ROM numeric equivalence.
- Natural boundary: Level 21 -> ExitZoom -> Level 22 Approach -> Level 22
  Playing. Level 22 is terminal accepted production; Level 23+ is unsupported.

Update the durable checkpoint to accepted production Levels 1-22, terminal
Level 22, no current candidate, and Level 23+ unsupported. Update the
development notes and behavior specification concisely. Record the manual
acceptance and lasting cargo conclusion, not the chronology of cargo
investigations.

## Validation and Git

Require focused Level 22 configuration/progression/terminal/composition/cargo/
actor/Fuseball tests; Level 6 <-> 22 and all supported repeated-shape
production-output pairs; frozen Levels 1-21 accepted-contract coverage; exact
Levels 1-16 campaign profile; exact Level 17-origin recording; full solution
suite; fresh non-incremental Release build; and `git diff --check`.

If any gameplay or presentation test fails, stop; do not patch production.
Stage only Level 22 implementation/tests, required progression/presentation
metadata, durable documentation, legitimate current AI prompt/report records,
and `Copilot.txt` as applicable. Exclude TEMP recordings, screenshots/videos,
ROM/reference files, private scratchpads, and unrelated local files. Review the
staged list and diff, commit once, push without force, and independently verify
the commit and accepted state on GitHub. Do not commit or push unless all
required validation passes.

Completion token:

TEMPEST-END-LEVEL22-FINAL-CLOSEOUT-COMPLETE
