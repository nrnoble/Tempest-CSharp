# Tempest Level 22 Final Closeout Resume Prompt

Date: 2026-11-30

## Task and authority

Resume final Level 22 closeout. Do not restart implementation or investigation.
Neal's manual Level 22 acceptance remains valid. Read completely:

- `AI-Logs/Reports/2026-11-30-level22-final-closeout-report.md`
- `AI-Logs/Reports/2026-11-30-level16-presentation-test-reconciliation-report.md`

Also use the four Level 22 ROM/implementation authorities referenced by the
blocked closeout report. Cargo Investigation 2 controls: the ROM-backed
`tanker_load` is `[$01,$01,$01,$01]`; Level 22 Tankers carry two Flippers.
The earlier `[$01,$01,$03,$03]` result is rejected. Permanent ROM cargo-group
semantics are `$01` two Flippers, `$02` two Pulsars, `$03` two Fuseballs;
do not infer future-level selections. Ordinary Level 22 Fuseballs are
independent of Tanker cargo.

The former Level 16 test failure was reconciled as shared-state test
interference. Actual-production presentation test classes using mutable
global projection state are serialized in the existing non-parallel xUnit
collection. No production code, Level 16 calibration, accepted Level 16
behavior, or test oracle changed. Do not describe the transient failure as a
production regression.

## Manual acceptance and accepted configuration

Preserve `LEVEL 22 MANUAL ACCEPTANCE — PASS`: Neal accepts Level 22 gameplay,
presentation, enemy composition, Tanker two-Flipper cargo, Spikers, Pulsars,
Fuseballs, and wave completion/playability. Do not request another manual
Level 22 test because closeout was interrupted.

Record Level 22 as displayed/effective 22, canonical Shape 6 / Level 6, ROM
shape row 5, Board 5, cycle-1 palette, without Level-22-specific presentation
calibration. Wave: ordinary supply 25; physical envelope 7; Flippers 0-4,
Tankers 1-2, Spikers 1-2, Pulsars 1-3, Fuseballs 1-1; mixed fixed/variable
composition. Starting Spike `$D4` maps to about 28.571428 host units.
Flipper program `$0B` / EightAdvanceTurn; raw speed `$94` maps to 3.375.
Spikers are 1-2 at raw `$D8` on the shared lifecycle. Pulsars are 1-3 with
threshold `$A0`, beat `$04`, flip rate `$14`, medium/default firing disabled.
Fuseballs are 1-1 with movement `$40` / `$C0`, distinct from cargo. Medium
firing uses raw holdoff `$14` as 20 ticks, three active shots from raw last
slot `$02`, and raw shot speed `$C0` translated to +3 depth units/tick. These
are project translations, not literal ROM numeric equivalence.

Natural progression is Level 21 -> ExitZoom -> Level 22 Approach -> Level 22
Playing. Level 22 is terminal accepted production; Level 23+ is unsupported.

## Documentation and validation

Update the current development checkpoint and the durable development/behavior
documents. Add the test-serialization rule only where appropriate; do not
change accepted Level 16 behavior documentation or add interrupted-closeout
chronology.

Run fresh final gates: focused Level 22, Level 16 presentation, actual
repeated-shape production output, frozen Levels 1-21 contracts, exact Levels
1-16 campaign profile, exact Level 17-origin recording, full Debug suite with
a bounded hang timeout, fresh non-incremental Release build, full Release
suite, and `git diff --check`. Require zero failures. Do not regenerate
recordings/profile. If the former Level 16 presentation failure reappears,
stop before Git closeout.

Stage only Level 22 production/tests, required progression/presentation
metadata, test-isolation correction, durable docs, and legitimate related
AI-Log records. Exclude protected recordings, screenshots/videos, ROM/reference
assets, private scratchpads, and unrelated local files. Review staged paths and
diff, then make the production closeout commit using
`Complete accepted Level 22 production` (or equivalent). The new report must
record that actual commit SHA, so create a separate report-artifact commit after
the production commit if required. Push normally without force and independently
verify the production commit and remote accepted state. Include actual SHA,
push, GitHub verification, and final repository state in the new report.

Create a new report named with slug `level22-final-closeout-resume`.
Cross-reference but do not rewrite the blocked closeout or reconciliation
reports.

TEMPEST-END-LEVEL22-FINAL-CLOSEOUT-RESUME-COMPLETE
