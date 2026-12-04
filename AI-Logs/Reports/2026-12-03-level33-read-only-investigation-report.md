# Tempest Level 33 Read-Only Investigation Report

Date: 2026-12-03

## 1. Executive conclusion

**BLOCKED**

Level 33 is not ready for a separate implementation prompt. The shape, cycle
palette, ordinary supply, physical-envelope, main species eligibility,
Tanker-cargo byte set, and several tuning lookups are sufficiently established
by the ROM/disassembly and current project catalogs. However, the
implementation-critical Spiker maximum at decimal Level 33 falls in a
disassembly-table gap/defect, and the exact host translations for several
raw tuning bytes remain only partial evidence. The cargo identity is resolved
enough to establish that some Level 33 Tankers carry Fuseballs, but exact
selection/admission edge behavior is not complete enough for a numeric
implementation closeout.

No MAME, interactive-game, recording, screenshot, or protected-asset
investigation was performed.

## 2. Starting repository state

The original repository worktree was **not** on master. It was on
`experiment/architecture-redesign` at
`50c6e9b5772657b71b2268719dcae55500f11bb3`, with the upstream tracking branch
also visible. It had pre-existing tracked modifications in
`.github/copilot-instructions.md` and two closeout reports, plus extensive
untracked AI-Logs, Process Audits, Session Thoughts, MAME/reference material,
and protected local assets.

Normal `git fetch --prune --tags` completed.

Verified master and origin/master were synchronized at
`8df8ded499074418b9658d54eb56020ae3b784c6`. The original worktree was not
switched or modified except for the required prompt/report pair.

To avoid conflating dirty experiment work with the accepted production
authority, a detached clean linked worktree was created at master:

`C:\Users\nrnob\.copilot\session-state\3de9c0f1-c9bf-4b81-a4fa-ace6fdb73e49\files\level33-investigation-worktree`

That worktree was clean at detached HEAD
`8df8ded499074418b9658d54eb56020ae3b784c6`.

## 3. Authority and evidence reviewed

Read:

- master `.github/copilot-instructions.md`;
- master `TEMPEST-BEHAVIOR-SPEC.md`;
- master `TEMPEST-DEVELOPMENT-NOTES.md`;
- master `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`;
- master `TEMPEST-ARCHITECTURE-ASSESSMENT.md`;
- master `AI-Logs/Reports/2026-12-03-level32-final-closeout-report.md`;
- master architecture adoption report;
- `LevelConfiguration`;
- `LevelProgression`;
- `LevelPolicyValidator`;
- Level 17 and Level 32 wave-selection code;
- ROM tube/palette mapping catalogs;
- project-local Atari ROM/disassembly source.

No `2026-12-03-level33-preliminary-investigation-findings.md` exists in the
reviewed tree. The preliminary findings reproduced in the task were used only
as hypotheses and are superseded by this report.

Protected recordings, screenshots, videos, `TEMP/myNotes.md`, and user
scratchpads were not accessed.

## 4. Level 33 identity matrix

| Field | Finding | Evidence |
|---|---|---|
| Displayed level | 33 | ROM-BACKED progression current level; decimal $21 |
| Zero-based progression index | 32 | PROJECT DECISION from displayed numbering |
| Effective gameplay parameter level | 33 / $21 | ROM-BACKED active parameter lookup |
| Board/tube cycle position | position 1, cycle 3 | ROM-BACKED cycle remapping in `get_tube_no` |
| Canonical first-cycle tube owner | Level 1, shape row 0 | ROM-BACKED remapping / project translation |
| Topology | closed | ROM-BACKED Level 1 shape metadata and project catalog |
| Playable lane count | 16 | PROJECT DECISION backed by canonical Level 1 geometry |
| Palette cycle index | 2 (third 16-level cycle) | PROJECT TRANSLATION / ROM cycle semantics |
| Direct-start expectation | requires explicit Level 33 support | PROJECT DECISION / current validator |
| Natural 32 -> 33 progression | required for implementation | PROJECT DECISION |
| Terminal boundary | Level 33 should only become terminal in an explicitly authorized milestone | PROJECT DECISION |

The canonical presentation relation is independently established:
`((33 - 1) & 15) + 1` selects cycle position 1, which maps to Level 1's shape
row 0. This is geometry/presentation evidence only; it does not establish
reuse of Level 17 or Level 32 gameplay.

## 5. Exact ROM indexing and lookup paths

The disassembly defines active parameter selection through `9607` pointer
dispatch. It uses current level $2b with test ranges and provides:

- direct absolute lookup `968f_04`;
- current-level block lookup `968f_06` using
  `(((lev - 1) & 15) + 1)`;
- linear lookup `968f_08`;
- alternating lookup `968f_0c`.

Decimal Level 33 is $21. The 16-shape cycle is therefore cycle position 1.
Gameplay parameter tables use active consumers rather than raw table adjacency
alone.

The ROM has no dedicated Level 33 shape/presentation row; it remaps the
displayed level through the repeating 16-shape remap. The project catalog
correctly keys shape independently from gameplay parameter level.

## 6. Enemy Composition Verification

**Enemy Composition Verification: PARTIALLY VERIFIED**

| Field | ROM finding | Confidence |
|---|---|---|
| Ordinary enemy supply | $21 = 33 medium-level units | HIGH / ROM-BACKED |
| Initial Egg supply | tied to existing Egg/hatching lifecycle, not a Level 33-specific ROM constant established here | MEDIUM / accepted architecture |
| Reserve/pending supply | ordinary supply is released through existing Egg/pending mechanics | MEDIUM / project translation |
| Physical enemy-slot limit | `max_enm = 6`, yielding slots 0-6 = 7 | HIGH / ROM-BACKED with project envelope translation |
| Active envelope | physical 7-slot model distinct from 33-unit ordinary supply | HIGH |
| Flipper eligibility | ordinary minimum 0; maximum 5 | HIGH |
| Tanker eligibility | minimum 1; maximum 2 | HIGH |
| Spiker eligibility | minimum 1; maximum unresolved due table gap | MEDIUM/LOW |
| Pulsar eligibility | minimum 1; maximum 3 | HIGH |
| Fuseball eligibility | minimum 1; maximum 3 | HIGH |
| Required-before-optional behavior | active unsatisfied minima are selected first; remaining species use availability/random choice | HIGH |
| RNG | POKEY random sources choose tanker cargo and randomized remaining selection | HIGH |
| End-of-wave/completion | pending original, cargo, and all-rim obligations remain shared lifecycle duties | MEDIUM / accepted project behavior |
| Terminal conversion | no Level 33-specific terminal conversion established | UNRESOLVED |

The ROM selector computes species availability as `max - n`, then limits each
availability by remaining total envelope. Tanker counts are adjusted for latent
cargo. Unsatisfied minima are attempted before no-minimum/random choices.

## 7. Supply, physical envelope, and active envelope

The active consumer for `wave_enemies` resolves:

- Level 33 lies in the range 31-40 calculation
  `$1F + (level - 31) * 1`;
- Level 31 is $1F, Level 32 $20, and Level 33 $21.

Thus medium ordinary supply is 33 units.

The difficulty layer can alter `wave_enemies` for Easy/Hard as existing ROM
consumer code does; the task did not establish a new Level 33-specific
difficulty policy. The accepted C# currently has no Level 33 difficulty row.

The physical `max_enm` table remains $06 for Levels 1-99, so the seven-slot
physical record envelope is not a per-level composition supply. It is the
project's active/physical envelope translation.

## 8. Required minima, maxima, and consumer semantics

- Flippers: min 0 / max 5. The ROM's min 0 excludes ordinary minimum selection;
  cargo Flippers remain a separate identity source.
- Tankers: min 1 / max 2. Minimum means required before optional; maximum
  means selectable active Tanker count.
- Spikers: min 1 from the 20-32 decimal table range. Max table:
  `04 1a 20` supplies a range through 32, followed by malformed/offset ranges
  `35 27` and `2b 63`. Decimal Level 33 ($21) lies outside established coverage
  at the relevant max lookup.
- Pulsars: min 1 / max 3 for decimal 33 onward.
- Fuseballs: min 1 / max 3 for 28-99.

The Spiker max result is implementation-critical and unresolved. The
disassembly itself notes a suspected intended Level 35 correction and even
states that the table's $35/27 bytes may be an intended 23/$27 relationship.
No bounded consumer trace can resolve that table defect to a trustworthy
numeric Level 33 maximum.

## 9. Tanker cargo

ROM setup resolves a four-entry `tanker_load` vector:

- entries 0 and 1: $01;
- entry 2: $03 for levels 21-40;
- entry 3: $01 for levels 1-48.

Therefore Level 33's medium vector is:

`[$01, $01, $03, $01]`.

In the active Tanker picker:

- $01 maps to Flipper cargo;
- $02 maps to Pulsar cargo;
- $03 maps to Fuseball cargo;
- the chosen cargo value is ORed with $40;
- homogeneous pairs are released for the selected cargo type.

At Level 33, Tankers can therefore carry Flippers or Fuseballs. The ROM does
not establish a fixed Level 33 cargo-only tuple; POKEY $60ca-level selection
chooses an available vector entry. Cargo counting reduces species availability
by two latent units, but actual original Tanker admission still consumes the
Tanker slot.

Confidence: **HIGH** for mixed vector eligibility; **MEDIUM** for exact
per-Tanker random scheduling and admission edge behavior.

Latent-cargo accounting, cargo release, re-entry, and stillborn-cargo behavior
can reuse the established C# ledger/lifecycle architecture. Species identity
support for Fuseball cargo is not known to be fully connected in existing
production path and remains a Level 33 implementation seam.

## 10. Ordinary Flipper movement

Level 33 resolves `flipper_move` using the 16-position lookup, at position 1,
to `$07`:

- ROM-BACKED program $07;
- straight/no-below-rim-flipping pattern in the project Level 17 and Level 25
  families;
- the canonical shared route, not a distinct Level 33 movement engine.

Cargo Flippers use independent cargo policy by release kind and existing
shared movement helpers. Level 33 has no proof that it requires a new cargo
movement strategy.

## 11. Cargo movement

Existing C# families can represent the known routes:

- Tanker climb uses the existing shared Tanker climb/timing path;
- released Flipper cargo uses the straight-$07 or Level 1-family cargo policy;
- released Pulsar cargo is not established for Level 33;
- released Fuseball cargo would require the existing Fuseball actor/lifecycle
  to receive a live cargo identity/factory route.

No evidence establishes a genuinely new Tanker-cargo movement program for
Level 33.

## 12. Speed and firing parameters

Established or candidate ROM values:

| Parameter | Level 33 ROM lookup | Confidence |
|---|---|---|
| Flipper/Tanker raw base | $86 in the 31-40 Flipper table | MEDIUM |
| Spiker raw | $D0 in the 31-99 range | HIGH |
| Enemy-shot raw speed | $C0 for 1-99 | HIGH |
| Enemy-shot capacity | $02 in 10-64 range, yielding last index 2 / capacity 3 | HIGH |
| Shot holdoff | range 41-99 is $0A, but Level 33 does not lie in that range; Level 33 exact range lookup is unresolved | MEDIUM |
| Player-shot capacity | no Level-33-dependent player shot table established | MEDIUM |
| Medium Pulsar firing | $00 / disabled below ROM threshold $3C | HIGH |

The exact raw Flipper/Tanker conversion for $86 is not proven to equal an
existing host translation. Project host patterns exist for higher levels, but
copying Level 32's host $8B speed is not supported here.

## 13. Spiker and Spike findings

- Spiker direct eligibility: minimum 1 / ROM-BACKED.
- Spiker raw speed: $D0 / ROM-BACKED.
- The accepted C# cross-level invariant is that Spiker projectiles travel faster
  than Spikers.
- Starting Spike raw payload: cycle position 1 is $00, so Level 33 starts with
  no ROM spikes.
- Initial Spike lane distribution: no lanes can start spiked when raw is $00.
- Terminal Spiker conversion/completion: existing generic lifecycle only; no
  Level 33-specific conversion established.

The only unresolved numeric composition item is exact maximum Spikers at
Level 33.

## 14. Pulsar findings

- Direct Pulsar eligibility: min 1 / max 3.
- Tanker-carried Pulsar eligibility: not in Level 33's $[01,01,03,01] cargo
  vector, so no Level 33 Tanker Pulsar cargo.
- Threshold: $A0 for 21-40.
- Pulse beat: $06 for 31-40.
- Flip rate: 28-99 table formula is candidate $40 at Level 33, not a Level 32
  $28 reuse.
- Fixed/deep-side movement: no complete Level 33-specific ROM/host conversion
  established by the bounded traces.
- Medium firing: disabled.
- Cargo release: no Pulsar cargo at Level 33.

Confidence: eligibility and threshold HIGH; beat/flip and host speed MEDIUM;
lifecycle reuse PROJECT DECISION.

## 15. Fuseball findings

- Direct Fuseball eligibility: min 1 / max 3.
- Tanker-carrying Fuseballs: eligible through cargo byte $03.
- Movement flag: $C0 for 31-48.
- Movement probability: the 28-40 formula is candidate $C0 +
  `(33 - 28)`, so $C5`; exact disassembly/host interpretation is MEDIUM.
- Tanker cargo release should initialize a homogeneous pair of Fuseballs.
- Death/re-entry and Super Zapper handling can reuse existing Fuseball/Pulsar
  lifecycle patterns only once a production cargo factory is proven.
- Species/identity accounting requires Tanker cargo and direct Fuseball counts
  to remain distinct.

No genuinely new Level 33 Fuseball movement strategy was established.

## 16. Presentation and palette

Level 33 reuses canonical first-cycle shape row 0 / Level 1 geometry. It
therefore should reuse the accepted production Level 1 effective tube,
projection, entity, lane, and lane metadata through the same shape-keyed
owner; not copy Level 1 gameplay configuration.

The cycle is palette index 2, while the current catalog and resolver are
bounded to palette cycles 0 and 1. The ROM palette cycle relationship is
independent of tube shape, but the exact third-cycle raw block is not cataloged
in the current bounded project authority.

This is a concrete Level 33 implementation seam:

- extend `RomPaletteCatalog`;
- extend `CyclePaletteResolver`;
- preserve role semantics and transient restoration.

## 17. Reconstruction, completion, and progression

Existing generic reconstruction can preserve identity conservation and pending
cargo for a later implementation, but Level 33 has no separately verified
production cargo-Fuseball reconstruction contract.

No special Level 33 end-of-wave, all-rim, terminal conversion, or exit policy
was established by the bounded ROM traces.

Natural progression should be Level 32 -> 33. Direct start should resolve
exactly Level 33 once it is implemented. Level 33 itself would be terminal
only if a later implementation milestone explicitly authorizes it.

## 18. C# implementation seams and explicit Level 32 boundaries

Likely future seams:

- `LevelConfiguration`: add a Level 33 immutable production definition;
- `Level33WaveSelection`: separate ordinary composition and cargo policy;
- `LevelProgression`: add Level 32 -> 33 and terminal-at-33 behavior;
- direct-start `GetProductionLevel` / `GetDirectStartLevel`;
- runtime selector dispatch in `TempestGame`;
- Tanker cargo identity/factory dispatch;
- cargo movement dispatch;
- Spiker resolver;
- Pulsar parameter resolution;
- Fuseball cargo/lifecycle support;
- `RomTubeMappingCatalog`, `RomPaletteCatalog`, and `CyclePaletteResolver`;
- `LevelPolicyValidator`;
- production tests and repeated-shape effective-output contracts.

Explicit existing Level 32 boundaries are:

- `LevelProgression` returns null after Level 32;
- `LevelPolicyValidator` requires Level 32 terminal and rejects 33;
- `DebugController` bounds direct startup and implemented campaign at Level 32;
- `CyclePaletteResolver` rejects displayed levels above 32;
- `RomPaletteCatalog` catalogues only palette indices 0 and 1;
- production/debug switches contain Level 32-specific wave-policy branches.

## 19. Existing mechanisms reusable safely

The following can be reused without inventing a Level 33-only engine:

- Egg/pending/enemy-slot accounting;
- generic reconstruction;
- ordinary Tanker climb;
- homogeneous two-unit cargo pair;
- straight-$07 Flipper/cargo movement;
- Fuseball/Pulsar core actors;
- rim and all-rim completion infrastructure;
- canonical shape remapping and effective repeated-shape presentation;
- difficulty and shot-capacity shared code once source rows are resolved.

## 20. Any genuinely new Level 33 behavior

No genuinely new fundamental movement or lifecycle class was established.

The candidate implementation would combine:

- new Level 33 row/configuration;
- third-cycle palette;
- mixed Flipper/Fuseball Tanker cargo;
- direct Fuseball/Pulsar/Spiker composition;
- and perhaps Level 33-specific numerical tuning.

Fuseball cargo is a new production identity combination, not necessarily a new
Fuseball engine.

## 21. Required focused tests for a later implementation

- 33 identity, direct startup, 32->33 natural progression, and terminal 33;
- ordinary supply 33 and medium/hard/difficulty coverage;
- 7-slot physical envelope;
- exact minima/maxima and cargo/latent accounting;
- no ordinary Flipper minimum at Level 33;
- Tanker Flipper/Fuseball homogeneous-pair construction;
- cargo selector and identity conservation;
- Spiker max resolution once ROM semantics are established;
- starting Spikes absent;
- straight-$07 ordinary and cargo Flipper route;
- effective presentation equivalence to canonical Level 1;
- third-cycle palette and HUD separation;
- Level 32 frozen regression and campaign/recording gates.

## 22. Evidence classification and confidence

All material findings use exactly the required classifications:

- Level 33 shape row 0: **ROM-BACKED** / HIGH.
- Third 16-level presentation cycle: **ROM-BACKED** / HIGH.
- Ordinary supply 33: **ROM-BACKED** / HIGH.
- Physical seven-slot envelope: **ROM-BACKED** / HIGH.
- Species eligibility/minima/maxima except Spiker max: **ROM-BACKED** / HIGH.
- Cargo vector: **ROM-BACKED** / HIGH.
- Homogeneous Flipper/Fuseball cargo mapping: **ROM-BACKED** / HIGH.
- Straight $07 Flipper program: **ROM-BACKED** / HIGH.
- Third-cycle palette role: **PROJECT TRANSLATION** / MEDIUM.
- Exact raw host speed conversions: **UNRESOLVED** / MEDIUM-LOW.
- Spiker max at Level 33: **UNRESOLVED** / LOW.
- Exact terminal conversion/completion: **UNRESOLVED** / MEDIUM.

## 23. Unresolved questions

1. Exact Level 33 Spiker maximum. The $35/$27 and $2B/$63 table coverage has a
   malformed or ambiguous gap around decimal 33-34.
2. Exact host conversion of raw Level 33 Flipper/Tanker $86 and Pulsar/Fuseball
   tuning.
3. Exact $6F Fuseball probability lookup and Level 33 $C5 interpretation.
4. Exact $57 Pulsar flip-rate lookup at Level 33.
5. Exact shot-holdoff lookup/range for Level 33.
6. Third-cycle raw palette block and whether host palette roles repeat or
   differ.
7. Exact cargo random scheduling across multiple Tankers and species limits.
8. A separate cargo-Fuseball factory/reconstruction contract.

## 24. ARCADE INVESTIGATION PROPOSED - NEAL DECISION REQUIRED

The first arcade question would be narrow:

1. exact unresolved question: whether Level 33 has ordinary Spikers and the
   simultaneous species maximum, and whether Tankers carry Fuseballs;
2. evidence already checked: ROM parameter ranges, active selectors, cargo
   vector, and Level 32 accepted C# controls;
3. why source evidence is insufficient: the disassembly's Spiker max table
   has a documented malformed/offset range near 33-35;
4. narrow observation needed: one controlled Level 33 gameplay sample showing
   whether Spikers occur and which Tanker cargo identities appear;
5. bounded project decision: a 33-specific implementation could not safely
   infer or copy a neighboring value; a supplied manual observation would
   authorize a bounded project translation only.

No MAME or arcade operation was performed by this task.

## 25. Commands/searches performed and their bounds

- `git fetch --prune --tags` -- single read-only fetch.
- `git status`, `git branch`, `git rev-parse`, `git remote -v`, and
  `git show-ref` -- complete branch/ref/worktree checks.
- `git worktree add --detach ... master` -- one clean linked worktree.
- Bounded ripgrep searches for Level 32/33 boundaries, Tanker cargo,
  composition, presentation, palette, and ROM consumers.
- Three materially distinct ROM traces:
  1. table definition and byte ranges;
  2. active `9607` and enemy-picking consumers;
  3. current accepted C# catalog/project evidence.
- No search loop or script loop was used.
- No ROM bytes or protected assets were modified.

## 26. Final repository/worktree/staging state

Original worktree:

- branch remains `experiment/architecture-redesign`;
- HEAD remains `50c6e9b5772657b71b2268719dcae55500f11bb3`;
- the pre-existing dirty tracked and untracked state remains;
- the required prompt and report files were created;
- no production/test/durable-document files were modified;
- no files were staged;
- no commit or push was made.

Clean master linked worktree:

- detached HEAD `8df8ded499074418b9658d54eb56020ae3b784c6`;
- master and origin/master synchronized;
- clean and unchanged.

## 27. Implementation-readiness recommendation

**NOT READY FOR IMPLEMENTATION PROMPT**

The minimum blocking fields are the exact Level 33 Spiker maximum and enough
numeric host/tuning evidence to define the implementation row safely. Primary
cargo type is partially established at the ROM level, but cargo-Fuseball
identity support, random admission, and third-cycle palette need a separate
implementation plan grounded in resolved evidence.

The architecture safeguards helped: explicit terminal boundaries,
`LevelPolicyValidator`, canonical shape/palette separation, and dedicated
selector ownership made it possible to identify the unsupported surface
without conflating repeated shape with gameplay.
