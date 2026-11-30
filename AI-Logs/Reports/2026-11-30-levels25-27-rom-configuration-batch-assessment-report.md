# Levels 25–27 ROM/Configuration Batch Assessment

Date: 2026-11-30

## 1. Disposition

**BOUNDED FOLLOW-UP INVESTIGATION REQUIRED**

The three active ROM configurations were independently derived. Their
composition and most numeric parameters are known, the required Tanker cargo
remains the already represented `$01` pair of Flippers, and no new actor
fundamental was found. However, the selected Flipper movement values do not
map unambiguously to the accepted C# movement strategies: Level 26 selects
`$87`, for which no existing C# strategy is identified. The repeated-shape
presentation path currently rejects all three levels at its model-frame
availability gate, and cannot resolve canonical metadata for Levels 26 and 27.
Do not begin implementation until the bounded movement-translation and
presentation-lookup issues below are resolved.

This is an investigation and batch assessment only. No level is implemented
or accepted for production. The production boundary remains accepted Levels
1–24, terminal Level 24, Levels 25+ unsupported.

## 2. Scope, baseline, and method

- Scope was limited to displayed Levels 25, 26, and 27. Levels 28 and later
  were not investigated.
- Starting branch: `master`; HEAD:
  `2e2a7d8d383fe6ef9e8c8cc961a7273590178e60`; upstream `origin/master`.
- No staged or tracked worktree changes were present. The pre-existing
  untracked `Reference/arcade/MBUCOD.V05.txt` was left untouched and not
  opened.
- The only files created are this report and its paired prompt.
- No production, tests, durable behavior documentation, recordings, profiles,
  ROM copies, or other protected material were changed.
- No tests/builds were run: this is a read-only investigation. The interactive
  game was not launched. Manual gameplay acceptance remains required after any
  future implementation.

Evidence comes from the project-local
[Rev. 2 ROM disassembly](../../Reference/arcade/Tempest%20Rom%20Source%20code.md),
its parameter loader and consumers, current accepted level configuration and
selection seams, and the permanent
[new-level investigation workflow](../../.github/copilot-instructions.md).
The active ROM rows were evaluated independently at effective levels `$19`,
`$1A`, and `$1B`; neighboring values were used only to check range boundaries.
No accepted actor, collision, ledger, Egg, firing, completion, transition,
determinism, or presentation fundamentals were re-investigated.

## Enemy Composition Verification

The following three sheets independently establish identity, active table
rows, composition, cargo, movement, firing, presentation, campaign scope,
confidence, and readiness. Species minima/maxima describe live selector
constraints, not automatically the final whole-wave tuple.

### Level 25

**Identity — ROM-backed**

| Field | Level 25 |
|---|---:|
| Displayed level | 25 |
| Progression index | 24 |
| `curlevel` before parameter setup | `$18` |
| Effective ROM parameter level | `$19` |
| Cycle-local tube position | 8 zero-based / 9 one-based |

**Presentation — ROM-backed data / accepted project presentation**

| Field | Level 25 |
|---|---|
| Canonical shape / ROM row | Shape 14 / row 13 |
| First-cycle owner | Level 9 |
| Board index | 13 |
| ROM row metadata | scale `$0C`, camera `$B0`, signed Y offset `$0140` (+320), open `$FF` |
| Palette cycle | 1 (second 16-level cycle) |
| Calibration | Reuse Level 9: `(1.5, 1.05, -150)` |
| Geometry/presentation decision | Reuse Level 9's accepted geometry and transform; no Level-25 calibration |

The canonical row follows the existing 16-row cycle map and the ROM's
`lev_remap` use. The repeated-presentation safeguard should enroll Level 9/25
when production progression includes 25. Current metadata lookup can find row
13 from the first-cycle catalog after its level bound is extended.
The repeated-level model-frame availability gate nevertheless rejects Level
25 because its canonical owner is Level 9; reuse of the owner's existing
mapping must be validated rather than assumed.

**Wave and Enemy Composition Verification**

| Field | Level 25 |
|---|---:|
| Ordinary original supply | 28 (`$1C`) |
| Physical ROM enemy records | `max_enm=$06`, indices 0–6 = 7 slots |
| Egg/admission | Reuse accepted shared configuration: 4 initial/max active, 2 approaching, 50-tick release/hatch intervals, lanes 0–15, directions `+1,-1` |
| Starting Spike | raw `$C0` on all 16 lanes; existing project translation `(0xF0-$C0)*400/224` = about 85.714 host units |
| Composition | MIXED FIXED/VARIABLE: required minima plus a possible second Spiker |

| Species | Eligible as ordinary original? | Minimum / maximum | Meaning and identity source | Confidence |
|---|---|---:|---|---|
| Flipper | No; minimum zero excludes ordinary selection. Yes as Tanker cargo. | 0 / 4 | Positive maximum is not eligibility. `$01` cargo creates a pair of Flippers. | HIGH |
| Tanker | Yes | 1 / 1 | One required; cargo-owned identities are separate from ordinary supply. | HIGH |
| Spiker | Yes | 1 / 2 | One required, a second may be admitted if capacity and live selection allow. | HIGH |
| Pulsar | Yes | 2 / 2 | Two required; no excess ordinary admission. | HIGH |
| Fuseball (ROM `fuzzball`) | Yes | 1 / 1 | One required. Existing actor is reusable; raw movement-flag equivalence remains unresolved. | HIGH eligibility/count; MEDIUM C# field equivalence |

The ROM selector caps availability by remaining physical capacity, prioritizes
available unmet minima, and skips zero-minimum species in its remaining scan.
When both Spiker and Tanker are available after minima, shortest Spike height
can select between them; the later scan begins at a POKEY2-derived offset.
POKEY1 also selects the initial lane and a Tanker cargo entry; all cargo
entries resolve to `$01`, so the cargo group is fixed despite the random
index. Fresh-run admission/order and lane can vary; deterministic C#
recording/playback remains the accepted project behavior. Exact weighting and
final wave totals are not claimed.

**Tanker cargo:** vector `[$01,$01,$01,$01]`, a homogeneous pair of Flippers.
Ordinary originals, Tanker cargo, released cargo, Eggs/reserve, and accepted
conversion/reconstruction identities remain separate.

**Movement/configuration**

| Actor/configuration | Level 25 selection |
|---|---|
| Flipper program | `$53`; C# movement strategy not safely selectable from existing mappings (see blockers) |
| Flipper/Tanker speed | raw `$97`; ROM `crack_speed` gives signed `$FC.B8`, magnitude 3.28125; use the existing Flipper/Tanker speed seam only after movement mapping is resolved |
| Spiker speed | raw `$D0`; signed `$FE.80`, magnitude 1.5; existing shared Spiker speed seam |
| Pulsar | common ROM speed `$FE.A0` (magnitude 1.375); threshold `$A0`; pulse beat `$04`; flip rate `$14`; use existing `PulsarMovementConfiguration` seam |
| Fuseball | movement flag `$00`, probability `$C0`; common ROM speed is twice Flipper speed. Existing actor is represented; exact flag-to-host equivalence is not asserted. |
| Tanker | Uses the same ROM Flipper/Tanker speed input; `$01` cargo as above |

**Firing, medium/default:** raw holdoff `$14` (existing C# translation: 20
ticks); enemy-shot last-slot field `$02` (3 active slots under the accepted
convention); enemy-shot speed `$C0` (existing host translation: +3 depth
units/tick). `pulsar_fire` defaults to `$00` below effective `$3C`, so Pulsar
firing is disabled at the medium/default Level-25 row; the accepted hard-mode
initializer may set `$40`. Other species use accepted shared firing policy.

**Campaign requirement if implemented individually:** direct Level 25 and
natural Level 24 → Level 25; Level 25 terminal, Level 26+ unsupported; Levels
1–24 frozen.

**Readiness:** **BLOCKED** by the unresolved `$53` Flipper movement translation.
**Enemy Composition Verification: PARTIALLY VERIFIED - NON-BLOCKING**:
eligibility, counts, cargo, and core accounting are established; exact random
outcomes and Fuseball raw-flag equivalence are not claimed.

### Level 26

**Identity — ROM-backed**

| Field | Level 26 |
|---|---:|
| Displayed level | 26 |
| Progression index | 25 |
| `curlevel` before parameter setup | `$19` |
| Effective ROM parameter level | `$1A` |
| Cycle-local tube position | 9 zero-based / 10 one-based |

**Presentation — ROM-backed data / accepted project presentation**

| Field | Level 26 |
|---|---|
| Canonical shape / ROM row | Shape 10 / row 9 |
| First-cycle owner | Level 10 |
| Board index | 9 |
| ROM row metadata | scale `$18`, camera `$50`, signed Y offset `$FF20` (-224), open `$FF` |
| Palette cycle | 1 (second 16-level cycle) |
| Calibration | Reuse Level 10: `(1.2, 0.9, 15)` |
| Geometry/presentation decision | Reuse Level 10's accepted geometry and transform; no Level-26 calibration |

**Shared metadata lookup blocker:** `ForDisplayedLevel(26)` resolves row 9 but
searches only the `ProductionLevels` collection, which contains first-cycle
owners through Level 9. The Level-10 row already exists as a special metadata
record, but the repeated-cycle path does not consult it. The adapter also
rejects displayed levels above 24. A canonical-owner lookup/bound extension
using existing Level-10 metadata is needed; no new geometry or calibration is
indicated.

**Wave and Enemy Composition Verification**

| Field | Level 26 |
|---|---:|
| Ordinary original supply | 29 (`$1D`) |
| Physical ROM enemy records | `max_enm=$06`, indices 0–6 = 7 slots |
| Egg/admission | Reuse accepted shared configuration: 4 initial/max active, 2 approaching, 50-tick release/hatch intervals, lanes 0–15, directions `+1,-1` |
| Starting Spike | raw `$B8` on all 16 lanes; existing project translation `(0xF0-$B8)*400/224` = 100 host units |
| Composition | FIXED COMPOSITION: one Tanker, one Spiker, two Pulsars; no ordinary Flippers or Fuseballs |

| Species | Eligible as ordinary original? | Minimum / maximum | Meaning and identity source | Confidence |
|---|---|---:|---|---|
| Flipper | No; minimum zero excludes ordinary selection. Yes as Tanker cargo. | 0 / 5 | Cargo remains `$01`, a pair of Flippers. | HIGH |
| Tanker | Yes | 1 / 1 | Exactly one required. | HIGH |
| Spiker | Yes | 1 / 1 | Exactly one required; no optional second Spiker. | HIGH |
| Pulsar | Yes | 2 / 2 | Exactly two required. | HIGH |
| Fuseball (ROM `fuzzball`) | No | 0 / 0 | Effective `$1A` is the explicit gap between the `$16-$19` and `$1B-$20` minimum/maximum records; no ordinary Fuseball is eligible. | HIGH |

The total mandatory physical reservation fits within seven records, including
the Tanker's accepted two-cargo capacity accounting. Random scan order can
change admission order but not the final eligible ordinary species tuple.
POKEY2 changes scan order; POKEY1 selects the initial lane and a Tanker cargo
entry, but the four cargo entries are identical `$01` values. Original supply
remains separate from the physical actor envelope and cargo.

**Tanker cargo:** vector `[$01,$01,$01,$01]`, homogeneous pair of Flippers.

**Movement/configuration**

| Actor/configuration | Level 26 selection |
|---|---|
| Flipper program | `$87`; no corresponding existing C# movement strategy was found |
| Flipper/Tanker speed | raw `$9D`; signed `$FC.E8`, magnitude 3.09375; existing Flipper/Tanker speed seam |
| Spiker speed | raw `$D0`; signed `$FE.80`, magnitude 1.5; existing shared Spiker speed seam |
| Pulsar | common ROM speed `$FE.A0` (magnitude 1.375); threshold `$A0`; pulse beat `$04`; flip rate `$28`; existing `PulsarMovementConfiguration` seam |
| Fuseball | ineligible, minimum and maximum both zero |
| Tanker | Same Flipper/Tanker speed input; `$01` cargo as above |

**Firing, medium/default:** raw holdoff `$14` (20 C# ticks under the existing
translation); enemy-shot last-slot `$02` (3 active slots); enemy-shot speed
`$C0` (+3 depth units/tick under the existing translation). Pulsar firing is
disabled by default (`$00`) below effective `$3C`; hard-mode initialization
may set `$40`. Other species use accepted shared firing policy.

**Campaign requirement if implemented individually:** direct Level 26 and
natural Level 25 → Level 26; Level 26 terminal, Level 27+ unsupported; Levels
1–25 frozen.

**Readiness:** **BLOCKED** by the unrepresented `$87` Flipper movement program
and the repeated Level-10 metadata lookup gap.
**Enemy Composition Verification: VERIFIED** for composition and identity
accounting; selector order varies, but the eligible final species tuple is
fixed.

### Level 27

**Identity — ROM-backed**

| Field | Level 27 |
|---|---:|
| Displayed level | 27 |
| Progression index | 26 |
| `curlevel` before parameter setup | `$1A` |
| Effective ROM parameter level | `$1B` |
| Cycle-local tube position | 10 zero-based / 11 one-based |

**Presentation — ROM-backed data / accepted project presentation**

| Field | Level 27 |
|---|---|
| Canonical shape / ROM row | Shape 9 / row 8 |
| First-cycle owner | Level 11 |
| Board index | 8 |
| ROM row metadata | scale `$0A`, camera `$A0`, signed Y offset `$0100` (+256), open `$FF` |
| Palette cycle | 1 (second 16-level cycle) |
| Calibration | Reuse Level 11: `(1.5, 1.1, 0)` |
| Geometry/presentation decision | Reuse Level 11's accepted geometry and transform; no Level-27 calibration |

**Shared metadata lookup blocker:** `ForDisplayedLevel(27)` resolves row 8
but, as for Level 26, the repeated-cycle lookup does not consult the existing
special Level-11 metadata record. The current adapter also rejects displayed
levels above 24. Reuse the canonical owner record; do not create Level-27
presentation calibration.

**Wave and Enemy Composition Verification**

| Field | Level 27 |
|---|---:|
| Ordinary original supply | 27 (`$1B`) |
| Physical ROM enemy records | `max_enm=$06`, indices 0–6 = 7 slots |
| Egg/admission | Reuse accepted shared configuration: 4 initial/max active, 2 approaching, 50-tick release/hatch intervals, lanes 0–15, directions `+1,-1` |
| Starting Spike | raw `$B0` on all 16 lanes; existing project translation `(0xF0-$B0)*400/224` = about 114.286 host units |
| Composition | MIXED FIXED/VARIABLE: required minima plus a possible second Spiker |

| Species | Eligible as ordinary original? | Minimum / maximum | Meaning and identity source | Confidence |
|---|---|---:|---|---|
| Flipper | No; minimum zero excludes ordinary selection. Yes as Tanker cargo. | 0 / 5 | Cargo remains `$01`, a pair of Flippers. | HIGH |
| Tanker | Yes | 1 / 1 | One required. | HIGH |
| Spiker | Yes | 1 / 2 | One required; a second may be admitted if capacity and live selection allow. | HIGH |
| Pulsar | Yes | 2 / 2 | Two required. | HIGH |
| Fuseball (ROM `fuzzball`) | Yes | 1 / 1 | One required; existing actor is reusable, raw movement-flag equivalence remains unresolved. | HIGH eligibility/count; MEDIUM C# field equivalence |

As at Level 25, unmet minima are prioritized, remaining selection uses the
active availability and a POKEY2-derived scan start, and the Spiker/Tanker
choice can depend on shortest Spike height. Cargo uses POKEY1 but all four
entries are `$01`. The required core composition fits the seven-slot
accounting. Fresh-run selection can vary between one and two Spikers; exact
weighting/final wave outcomes are not asserted.

**Tanker cargo:** vector `[$01,$01,$01,$01]`, homogeneous pair of Flippers.

**Movement/configuration**

| Actor/configuration | Level 27 selection |
|---|---|
| Flipper program | `$24`; C# mapping is not uniquely determined by the byte (see blockers) |
| Flipper/Tanker speed | raw `$9A`; signed `$FC.D0`, magnitude 3.1875; existing Flipper/Tanker speed seam |
| Spiker speed | raw `$D0`; signed `$FE.80`, magnitude 1.5; existing shared Spiker speed seam |
| Pulsar | common ROM speed `$FE.A0` (magnitude 1.375); threshold `$A0`; pulse beat `$04`; flip rate `$14`; existing `PulsarMovementConfiguration` seam |
| Fuseball | movement flag `$00`, probability `$C0`; common ROM speed is twice Flipper speed. Existing actor is represented; exact flag-to-host equivalence is not asserted. |
| Tanker | Same Flipper/Tanker speed input; `$01` cargo as above |

**Firing, medium/default:** raw holdoff `$14` (20 C# ticks under the existing
translation); enemy-shot last-slot `$02` (3 active slots); enemy-shot speed
`$C0` (+3 depth units/tick under the existing translation). Pulsar firing is
disabled by default (`$00`) below effective `$3C`; hard-mode initialization
may set `$40`. Other species use accepted shared firing policy.

**Campaign requirement if implemented individually:** direct Level 27 and
natural Level 26 → Level 27; Level 27 terminal, Level 28+ unsupported; Levels
1–26 frozen.

**Readiness:** **BLOCKED** by the unresolved `$24` movement translation and
repeated Level-11 metadata lookup gap.
**Enemy Composition Verification: PARTIALLY VERIFIED - NON-BLOCKING**, with
the same bounded Fuseball field uncertainty as Level 25.

## Adjacent ROM table/range cross-check

All rows below use each level's own effective parameter level. These are
medium/default table selections; the ROM's existing easy/hard difficulty
adjustments remain separate and are not recalculated here. Inclusive range
endpoints were checked; no value was carried forward merely from the previous
displayed level.

| ROM field/table | Effective row behavior at `$19` / `$1A` / `$1B` | L25 | L26 | L27 |
|---|---|---:|---:|---:|
| `wave_enemies` | `$11-$1A` starts `$14`, step `+1`; `$1B-$27` is `$1B` | `$1C` / 28 | `$1D` / 29 | `$1B` / 27 |
| `max_enm` | `$01-$63` constant `$06` | 7 slots | 7 slots | 7 slots |
| `wave_spikeht` | cycle positions 9, 10, 11 | `$C0` | `$B8` | `$B0` |
| `min_flippers` | `$05-$63` = 0 | 0 | 0 | 0 |
| `max_flippers` | `$14-$19` = 4; `$1A-$63` = 5 | **4** | 5 | 5 |
| `min_tankers` / `max_tankers` | applicable rows both resolve to 1 | 1 / 1 | 1 / 1 | 1 / 1 |
| `min_spikers` | `$14-$20` and `$23-$27` = 1 | 1 | 1 | 1 |
| `max_spikers` | `$14-$19` = 2; stepped `$1A-$20` values | 2 | 1 | 2 |
| `min_pulsars` / `max_pulsars` | `$11-$20`; all selected values here = 2 | 2 / 2 | 2 / 2 | 2 / 2 |
| `min_fuzzballs` / `max_fuzzballs` | `$16-$19` = 1; `$1A` gap/default 0; `$1B-$20` = 1 | 1 / 1 | 0 / 0 | 1 / 1 |
| `spd_flipper_lsb` | `$11-$19` starts `$AF`, step `-$03`; `$1A-$20` starts `$9D`, step `-$03` | `$97` | `$9D` | `$9A` |
| `spd_spiker_lsb` | `$15-$20` = `$D0` | `$D0` | `$D0` | `$D0` |
| `tanker_load+2` / `+3` | `$19-$1B` lies in `$01` ranges | `$01/$01` | `$01/$01` | `$01/$01` |
| Pulsar threshold / pulse beat | `$01-$20` = `$A0`; `$01-$30` = `$04` | `$A0/$04` | `$A0/$04` | `$A0/$04` |
| Pulsar flip rate | `$13-$20` alternates `$14,$28` | `$14` | `$28` | `$14` |
| Fuseball movement flag | `$11-$20` alternates `$00,$40` | `$00` | `$40` (dormant: no Fuseballs) | `$00` |
| Fuseball movement probability | `$11-$27` = `$C0` | `$C0` | `$C0` (dormant) | `$C0` |
| Flipper movement selector | cycle-local entries 9, 10, 11 | `$53` | `$87` | `$24` |
| Shot holdoff / active-shot last slot | `$15-$40` = `$14`; `$0A-$40` = `$02` | `$14/$02` | `$14/$02` | `$14/$02` |
| Enemy-shot speed | `$01-$63` = `$C0` | `$C0` | `$C0` | `$C0` |
| Medium/default Pulsar fire | initial/default 0; enable row begins `$3C` | off | off | off |

Table definitions are in the local
[ROM parameter table block](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L2699);
the effective-index loader is at
[$92C5 and following](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L2547).
The selector and cargo consumer is at
[$99A5 and following](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L3335).

### Frozen earlier-level evidence

The independent `$19` Flipper-maximum row is `$04`. This exposes a possible
frozen Level-24 discrepancy: Level 24's current C# wave-selection constant is
5, but its effective `$18` value falls in the ROM `$14-$19` row whose value is
4; the Level-24 report instead cites the following `$1A-$63` row. Record this
only as **FROZEN LEVEL 24 EVIDENCE**. Do not change Level 24 or let it block
these candidates: Level 25 must use its own active `$19` row (4), and Levels
26/27 use their own `$1A/$1B` rows (5). Separate per-level selection data can
represent those values without relying on or modifying the Level-24 constant.

## Canonical-presentation safeguard and its current gap

Expected repeated production pairs:

```text
Level 9  / Level 25 — row 13
Level 10 / Level 26 — row 9
Level 11 / Level 27 — row 8
```

`RomTubeMappingCatalog` already defines the first-cycle row mapping and
`AtariPresentationCalibration` resolves later cycles through the first-cycle
owner. The production repeated-shape test enumerates owner/repeated pairs from
the terminal production level, so it will discover all three once support and
mapping bounds reach Level 27.

Two shared guards currently stop at 24:
[RomTubeMappingCatalog.ResolveShapeRow](../../src/Tempest.Game/Levels/RomPresentationMetadata.cs#L68)
and
[AtariPresentationAdapter](../../src/Tempest.Game/Rendering/AtariPresentationAdapter.cs#L131).
In addition,
[HasModelFrameMapping](../../src/Tempest.Game/Rendering/AtariPresentationAdapter.cs#L127)
returns true for repeated levels only when their canonical owner is Level
1–8. The expected owners here are Levels 9–11, so it currently returns false
for Levels 25–27 even though
[GetModelFrameMapping](../../src/Tempest.Game/Rendering/AtariPresentationAdapter.cs#L534)
has first-cycle cases for Levels 9–11. The renderer uses that availability
gate before projecting points and throws for an unsupported Atari-presentation
level. This is a shared mapping-eligibility conflict, not evidence that new
per-level calibration is needed.
More importantly, repeated metadata lookup searches the first-nine owner
collection for later-cycle rows. It can find row 13 / Level 9 for Level 25,
but not row 9 / Level 10 or row 8 / Level 11 for Levels 26/27 even though
those first-cycle metadata records already exist separately. The needed
shared change is canonical-owner metadata dispatch, not level-specific
calibration. Until fixed, the existing production-output safeguard cannot
pass for 26/27.

## Implementation viability criteria

### Readiness and accepted architecture reuse

| Level | Status | Reason |
|---|---|---|
| 25 | **BLOCKED** | `$53` has multiple accepted C# translations; no safe Level-25 route selection was established, and the repeated model-frame gate rejects its Level-9 owner. |
| 26 | **BLOCKED** | `$87` is not represented by an existing C# movement strategy; the repeated model-frame gate and metadata lookup miss its Level-10 owner. |
| 27 | **BLOCKED** | `$24` has multiple accepted C# routes; the repeated model-frame gate and metadata lookup miss its Level-11 owner. |

All three composition sets, shared actors, identity sources, Egg configuration,
and `$01` cargo are representable by existing kinds of configuration and
selection logic. No new actor or Tanker cargo model is indicated. Fuseball
raw flags remain an existing non-blocking equivalence uncertainty for Levels
25/27; the Level-26 Fuseball fields are dormant because its min/max are zero.

### Movement strategy support

The three raw Flipper movement values are `$53`, `$87`, and `$24`. Existing
C# code does not provide a one-to-one mapping from these bytes to one accepted
strategy:

- `$53` appears with both `Level5SpikeSensitive` and `Level9SpikeSensitive`
  translations in existing production configurations.
- `$24` is associated with more than one C# route/policy, including repeating
  routes and `Existing`.
- `$87` has no corresponding existing `BelowRimFlipperProgram` strategy.

Do not infer a new route or decode unrelated P-code here. A bounded follow-up
must establish which accepted semantic strategy, if any, applies to Levels 25,
26, and 27; it may conclude that one or more requires a new behavior
translation. Until then, these levels are not implementation-ready.

### Tanker cargo representability

All three levels select only cargo type `$01`, yielding two Flippers. None
introduces `$02` Pulsar or `$03` Fuseball cargo. No generic cargo-type
extension is needed, and no cargo fundamentals were reopened.

### Known shared production changes beyond per-level data

The present code uses explicit per-level policy branches rather than one
data-driven generic ROM policy. A future implementation would need to account
for these shared seams in addition to the authorized per-level configuration,
wave selection, progression, presentation metadata, and tests:

1. Extend `LevelConfiguration`'s holdoff and active-shot-capacity switches,
   new-level policy flags, policy-family membership (including generic death
   reconstruction and high-level firing/Tanker policy), and production
   configuration.
2. Extend `LevelProgression` to link 24→25→26→27 and make each chosen milestone
   endpoint terminal.
3. Extend `TempestGame` dispatch for each new wave selector; cargo-flipper
   capacity; ordinary Spiker/Tanker/Pulsar/Fuseball limits and physical-slot
   checks; selected speed; Tanker ammunition policy; and Spiker pending-supply,
   terminal conversion, and converted-Tanker speed. Existing per-level
   `UsesLevel24RomWavePolicy` branches at
   [TempestGame wave-selection/actor creation](../../src/Tempest.Game/TempestGame.cs#L1268)
   and [Spiker/cargo handling](../../src/Tempest.Game/TempestGame.cs#L1045)
   show that these are shared code paths, not configuration-only additions.
4. Extend the shape/adapter level bounds and make repeated metadata lookup
   consult all canonical first-cycle owners, particularly Levels 10 and 11;
   verify/reuse first-cycle model-frame mappings for repeated owners 9–11
   without adding per-displayed-level calibration.
5. Add per-level focused tests and extend the existing automatically
   enumerated repeated-shape production-output checks. Update only the
   immediately preceding terminal/unsupported-level assertions authorized by
   the level being implemented; keep all Level 1–24 behavior frozen.

This is a substantial set of coupled shared dispatch points, although each
level's data and focused gates can be added in stages. Do not use this finding
to authorize refactoring or a generic-engine redesign.

### Validation and rollback separability

The campaign chain and per-level configuration model permit staged candidate
gates in principle: Level 25 first, then 25–26, then 25–27. The existing
repeated-shape safeguard can be run at each stage after presentation lookup is
made complete. A Level-27 configuration can also be removed without deleting
the earlier configurations.

Future manual acceptance must also remain per level: direct Level 25 and
24→25, direct Level 26 and 25→26, and direct Level 27 and 26→27. Neal may
accept all three, only a prefix, or reject one independently; a combined
implementation would not imply combined gameplay acceptance. No manual
acceptance occurred in this investigation.

However, `TempestGame` contains numerous explicit policy branches. If Levels
25–27 were implemented in one large patch, shared selector, cargo, actor
creation, speed, and conversion regressions would be harder to isolate. Any
future implementation should remain staged and stop after a failed per-level
gate. The current blockers make even that sequence premature.

### Per-level and combined risk

| Candidate | Risk | Reason |
|---|---|---|
| Level 25 | **HIGH** | Ambiguous `$53` translation, the repeated model-frame gate rejects owner 9, and the active max-Flipper row differs from the frozen Level-24 constant; independent Level-25 data avoids mutation but needs explicit regression protection. |
| Level 26 | **HIGH** | Unrepresented `$87` selector, a species-eligibility gap at `$1A`, and model-frame/metadata lookup gaps for owner 10. |
| Level 27 | **HIGH** | Ambiguous `$24` translation and model-frame/metadata lookup gaps for owner 11. |
| Combined 25–27 | **HIGH** | Multiple movement-translation questions plus shared policy dispatch and repeated-presentation lookup across staged additions. |

Risks are rated independently, not averaged.

## Process-experiment assessment

1. **Did combined investigation improve ROM table consistency?** Yes. Computing
   each effective row separately exposed stepped/inclusive transitions,
   notably supply `$1C/$1D/$1B`, Flipper speed `$97/$9D/$9A`, Spiker maximum
   `2/1/2`, and Fuseball eligibility `1/0/1`.
2. **Did it cause scope drift?** No. Only Levels 25–27 and their immediate
   canonical owners/table edges were inspected; later levels were not.
3. **Did VSC re-investigate accepted fundamentals?** No. The selector and
   parameter consumers were read only to establish configuration semantics;
   accepted actor lifecycles and gameplay fundamentals were reused.
4. **Are the three results independently understandable?** Yes. Each has its
   own displayed/effective identity, active rows, composition, cargo,
   movement/firing parameters, presentation owner, and campaign boundary.
5. **Did investigation expose useful cross-level patterns?** Yes: uniform
   `$01` cargo, common seven-slot envelope, the `$1A` Fuseball gap, adjacent
   supply/speed transitions, and the three repeated-shape owners and current
   repeated model-frame/metadata lookup limits.
6. **Did combined investigation create debugging coupling?** No. The
   investigation itself created no coupling. Existing shared production
   branches would make an all-at-once implementation harder to diagnose, but
   focused gates and additive rollback boundaries are feasible.
7. **Should this model be considered for Levels 28–30 if this implementation
   eventually succeeds?** It may be considered as a separate investigation
   experiment only. No implementation batching decision carries forward;
   fresh independent readiness, architecture, and risk assessment are
   required. This result does not authorize or recommend batching Levels
   31–32 or crossing Level 32.

## Required bounded follow-up and final recommendation

Resolve only these blockers before reconsidering implementation:

1. Establish the accepted C# movement translation for Flipper selectors
   `$53` (Level 25), `$87` (Level 26), and `$24` (Level 27), without reopening
   accepted fundamentals or guessing from byte similarity.
2. Make canonical repeated-shape metadata lookup reach the existing Level-10
   and Level-11 owner records, resolve repeated model-frame availability for
   owners 9–11, and extend displayed-level guards to 27, without introducing
   per-displayed-level calibration.
3. Preserve the frozen Level-24 max-Flipper discrepancy as a separate finding;
   implement candidates from their own active ROM rows and do not modify
   Levels 1–24.

## `BOUNDED FOLLOW-UP INVESTIGATION REQUIRED`

The movement mapping affects all three levels; the metadata resolver issue
affects Levels 26 and 27. No implementation is authorized by this report.
