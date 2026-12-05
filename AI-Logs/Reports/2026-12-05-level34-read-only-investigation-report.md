# Level 34 Read-Only Investigation Report

Date: 2026-12-05

## Executive summary and disposition

**PARTIAL / BLOCKED FOR IMPLEMENTATION.** The investigation identified
reusable Level 2 presentation, shared Flipper movement, typed Tanker cargo,
and production progression seams. The local ROM listing appears to contradict
the accepted Level 33 ordinary-supply interpretation, so the Level 34 supply
and implementation readiness require resolution. Preserve accepted Levels
1-33; do not infer acceptance of Level 34 from this report.

This report was created at Neal's subsequent explicit request. The original
investigation prompt explicitly prohibited creating files and requested a
chat-only report; no paired prompt file was created under that prohibition.

## Starting state and scope

- Workspace: `C:\Users\nrnob\source\repos\Tempest`.
- Branch `master`; HEAD `4dd20a5aee0b6cf10cc983e6cfa05e0df6779a60`;
  upstream `origin/master`; ahead/behind 0/0.
- Index empty. Existing work consisted of the `.gitignore` modification,
  `.cursor/mcp.json`, and the workspace-normalization prompt and two reports.
  These were preserved.
- The Level 33 closeout and current source establish accepted Levels 1-33,
  terminal Level 33, and unsupported Level 34+.
- The normalization continuation report records a successful Release build;
  a later session records a successful interactive debugger launch. SDK
  10.0.404 is installed, but these records do not establish that its
  installation caused the resolution.
- The authorized scope was a bounded read-only Level 34 investigation:
  no implementation, tests, game or MAME launch, visual-asset analysis,
  external research, Git mutation, or environment changes.

## Settled Level 34 observations

**ARCADE-OBSERVED, supplied by Neal:** no starting Spikes, no Spikers,
maximum five Fuseballs, maximum three Pulsars, and maximum two Tankers.
These requirements were accepted without seeking independent validation.

## Existing architecture and presentation

`LevelConfiguration.Level18Production` reuses `Level2Square.Definition`.
`RomTubeMappingCatalog` maps displayed Levels 2, 18, and 34 to shape row 1
and canonical presentation owner Level 2. Level 34 should reference the same
definition and use the canonical-owner rendering, projection, calibration,
entity and lane paths, without Level 34-specific presentation constants.
The palette is separately cycle 2. `CyclePaletteResolver` currently rejects
levels above 33, so its boundary needs to advance for Level 34.

`LevelProgression` currently ends at Level 33. Adding Level 34 to that chain
would allow the existing successful-exit and approach flow to advance to it,
and would make the direct `--start-level 34` and `--level 34` forms
available. Level 34 should be terminal and Level 35 unsupported.
`LevelPolicyValidator` explicitly checks terminal 33, unsupported 34, and
the supported policy range; those checks and dependent boundary assertions
need advancement.

## Enemy Composition Verification

**Result: PARTIALLY VERIFIED - BLOCKING.** No implementation is authorized
until the supply conflict is resolved.

| Field | Finding and confidence |
|---|---|
| Identity | Displayed Level 34, production progression index 33, effective ROM level `$22`; HIGH. |
| Ordinary supply | The listing's `$1B-$27` row appears to assign `$1B` (27) to `$22`, and the setup consumer copies `wave_enemies` to pending enemies. The same row covers Level 33, whose accepted configuration and historical interpretation say 33. The discrepancy is unresolved; BLOCKING. |
| Physical envelope | ROM `max_enm` is `$06`, with records indexed 0-6. The seven-unit Level 33 host envelope is an accepted PROJECT TRANSLATION, not proof of an identical simultaneous arcade envelope. Reuse for Level 34 is a candidate translation; MEDIUM. |
| Flippers | ROM minimum 0 and maximum 5; a zero minimum does not exclude Tanker cargo. Row values HIGH; complete ordinary/cargo admission equivalence MEDIUM. |
| Tankers | Neal's maximum 2; listing indicates minimum 1. HIGH for the stated observation and row value; host selection equivalence MEDIUM. |
| Pulsars | Neal's maximum 3; listing indicates minimum 1. HIGH for the stated observation and row value; host selection equivalence MEDIUM. |
| Fuseballs | Neal's maximum 5; listing indicates minimum 1. HIGH for the stated observation and row value; host selection equivalence MEDIUM. |
| Spikers | Absent by Neal's observation; HIGH. No starting Spikes. |
| Min/max semantics | ROM availability is based on active counts and cargo, not fixed whole-wave totals. Unsatisfied active minima are attempted before later selection; MEDIUM for exact C# equivalence. |
| Cargo | Level 34's active ROM rows resolve vector `[01, 01, 03, 01]`, independently identifying Flipper or Fuseball cargo. The consumer selects an available type, yielding homogeneous pairs. HIGH for vector and species; MEDIUM for exact selection weighting and host equivalence. |
| Selection and randomness | VARIABLE COMPOSITION: the ROM uses POKEY random input for available type and cargo selection. Exact weighting, ordering, and host equivalence remain unresolved; MEDIUM. |
| Identity and admission | Ordinary originals, physical actors, Eggs/reserve, latent and released cargo, re-entry and terminal outcomes must remain distinct. The existing typed ledger is reusable, but Level 34's complete integrated admission/reconstruction equivalence is not yet demonstrated; MEDIUM. |

The ROM listing is `Reference/arcade/Tempest Rom Source code.md`, especially
the parameter rows around lines 2690-2860, lookup consumer around 2550-2649
and 2915-2995, and enemy selection around 3300-3516. The prior
`2026-12-03-level33-read-only-investigation-report.md` interprets Level 33
supply as 33; that report is historical and its interpretation conflicts
with the above reading. Current accepted Level 33 behavior remains frozen.

## Flipper movement

Level 18 uses the shared `EightAdvanceTurn` program for `$0B`; the ROM's
16-level lookup also selects `$0B` for Level 34. Reuse the shared program and
rim handoff, including applicable cargo movement. Level 2's accepted C#
configuration uses `Existing`, so Level 2 and Level 18 are not literally
configured with the same program. Do not change Level 2 or invent a Level 34
movement branch.

## Tanker cargo and lifecycle

The Level 34 ROM vector independently supports Flipper and Fuseball cargo,
not an assumption based on Level 33. Reuse the typed ledger, two-child
identity, actor materialization, release, reconstruction, re-entry, Super
Zapper and terminal-resolution architecture. `TempestGame` contains
Level-33-specific Fuseball re-entry and admission dispatch that must be
extended carefully. A narrow optional observation could confirm that Level
34 Tankers release two matching Flippers or two matching Fuseballs.

## Speed and firing

The local listing indicates medium/default Level 34 Flipper/Tanker raw speed
`$91`, enemy-shot raw speed `$C0`, holdoff `$14`, three shot slots, Pulsar
threshold `$A0`, pulse beat `$04`, flip rate `$13`, and Fuseball inputs
`$C0/$C0`; Pulsar firing is disabled at medium difficulty. Raw values do not
by themselves establish equivalent host timing.

Recommend retaining the accepted practical 3.09375 Flipper/Tanker speed and
5-unit projectile speed as a PROJECT TRANSLATION pending gameplay evidence,
preserving positive projectile lead. Reuse shared Fuseball and Pulsar
behavior. The listing's apparent Level 33 pulse beat `$04` also differs from
the accepted Level 33 recorded `$06`; preserve Level 33 and leave this
discrepancy unresolved.

## Future implementation components and validation

Expected seams are `LevelConfiguration`, a Level 34 wave selector,
`LevelProgression`, `LevelPolicyValidator`, `TempestGame`, and the palette
boundary. Reuse established actors, geometry, projection and typed ledger.
Advance only necessary existing terminal/unsupported-next-level assertions.

Future focused tests should cover the settled caps and absence of Spikes and
Spikers; independently established supply and admission; identity
conservation and cargo lifecycle; effective tube, entity and lane
presentation equivalence for Levels 2/18/34; natural 33-to-34 progression;
both direct-start forms; terminal 34 and unsupported 35; and validator output.
Protect accepted Levels 2, 18 and 33 and the applicable campaign recording
and broader validation gates.

No tests, builds, recordings, or interactive game runs were performed during
this investigation. Existing validation results cited above are historical.
Manual Level 34 acceptance remains pending.

## Unresolved issues and next step

The apparent Level 33 supply contradiction must be resolved before selecting
Level 34 supply. Neal could provide an observed Level 34 starting ordinary
enemy count or authorize a separately bounded resolution. Exact random
weighting, practical timing equivalence, and optional cargo observation remain
unresolved; none authorizes changing accepted Levels 1-33.

After resolution, a separate implementation milestone can add only Level 34,
make it terminal, validate it, and hand off to Neal for manual acceptance.

## Conduct, files, and Git actions

The initial assistant response failed to open the attached substantive task,
incorrectly claimed no completion token was present, and gave unsupported
explanations about the clarification interaction. Before the task was read,
an unscoped search exposed matches from Neal's protected private scratchpad
and enumerated protected recording filenames. Those contents were not used
as evidence in this investigation. An oversized diagnostic-tool response
automatically created a temporary output file outside the repository; it
was not removed because the original prompt prohibited cleanup.

The investigation made no repository edits, ran no game, and performed no
staging, commit, push, branch, SDK, package, or environment changes. This
report is the sole repository file created in the subsequent reporting
request. The existing worktree changes remain preserved.
