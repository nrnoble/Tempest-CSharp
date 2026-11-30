# Displayed Level 20 ROM/Configuration Read-Only Investigation

Date: 2026-11-26

## 1. Executive summary

**READY FOR BOUNDED LEVEL 20 IMPLEMENTATION**

Medium/default Level 20 is bounded by the Rev. 2 ROM tables and the existing
shared Level 17-19 architecture. Displayed Level 20 is cycle 2, cycle-local
position 4, and remaps to canonical ROM Shape 4 / first-cycle Level 4. It uses
cycle-1 palette index 1. The repeating `wave_spikeht` entry is `$E0`, so
Level 20 has starting Spikes. Independently, the same ROM has eligible
Spikers with medium 1-2 range, so dynamic Spike growth is reachable.

The medium/default wave has 23 originals in a seven-slot physical envelope,
4 active/2 approaching Egg admission, Flippers 0-4, one Tanker, Pulsars 2-2,
Spikers 1-2, and no Fuseballs. Tankers carry two Flipper cargo identities.
Ordinary and cargo Flippers use the `$24` P-code route. Flipper/Tanker raw
speed is `$A6`; Spiker raw speed is `$00`; enemy shot speed is `$C0`.
Pulsars use raw threshold `$28`, pulse beat `$04`, fixed host 1, and
deep-side host ratio 45/16 relative to the Level 20 Flipper/Tanker speed.

The implementation should reuse canonical Level 4 geometry/model-frame/
calibration and replace three currently displayed-level-keyed Shape 4 branches
with canonical shape identity. This is a generic presentation correction, not
a Level 20 geometry copy.

## 2. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Upstream: `origin/master`
- Ahead/behind: `0/0`
- Staged: none
- Tracked modifications: none
- Untracked: protected `Reference/arcade/MBUCOD.V05.txt`
- Added by this investigation: required prompt and report under `AI-Logs/`
- Protected TEMP, UserData, Videos, recordings, screenshots, and ROM assets:
  untouched
- Accepted Level 19 production commit
  `78be0c5a1ab0daa6e0d10299e92bae9274b4c717`: present in HEAD ancestry

## 3. Evidence authorities

Primary:

- `Reference/arcade/Tempest Rom Source code.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `.github/copilot-instructions.md`
- `AI-Logs/Reports/2026-11-26-level19-final-closeout-report.md`
- `AI-Logs/Reports/2026-11-26-level19-rom-configuration-readonly-investigation-report.md`
- `AI-Logs/Reports/2026-11-26-level18-final-closeout-report.md`
- `AI-Logs/Reports/2026-11-25-level17-spike-eligibility-root-cause-correction-report.md`
- Current production source and tests

No Internet ROM search was performed. No Incitti behavior was promoted to
ROM authority. No screenshots, videos, gameplay recordings, private scratchpad
material, raw ROM contents, or protected TEMP assets were inspected.

## 4. Displayed/internal/cycle mapping

Exact mapping:

- Displayed level: 20
- Progression index: 19
- ROM `curlevel`: `$13` (19 zero-based)
- Effective one-based `lev`: `$14` (20 decimal)
- Cycle number: 2
- Cycle-local position: 4
- Zero-based cycle index/remap index: 3
- ROM shape row: `ShapeRowsByDisplayedLevel[3] = 3`
- Board index: 3
- Palette index: 1

Arithmetic:

```text
curlevel = 20 - 1 = 19 = $13
lev = $13 + 1 = $14
cycle = (lev - 1) / 16 = 19 / 16 floor = 1 (second cycle)
cycle-local one-based position = ((lev - 1) & 15) + 1 = 4
zero-based remap index = (lev - 1) & 15 = 3
shape row = first-cycle array at index 3 = 3
```

The ROM's "subtract 16 repeatedly" mapping and the C#
`RomTubeMappingCatalog.ResolveShapeRow(20)` both yield Shape 4. The
already-supported C# catalog intentionally stops at Level 19, so future
bounded support must extend the same catalog rather than add a Level 20
geometry switch.

## 5. Canonical Shape 4 reuse

ROM-BACKED canonical owner: first-cycle Level 4.

- ROM shape row: 3
- C# accepted owner: `LevelConfiguration.Level4Candidate`
- Canonical definition: `LevelLoader.LoadLevel4Binoculars()`
- Board index: 3
- Closed topology
- Lane count: 16
- Model frame: existing accepted Level 4 model frame
- Production projection/calibration: existing canonical Shape 4 values
- Shape composition: binoculars / Shape 4

The required future chain is:

```text
Displayed Level 20
  -> canonical ROM Shape 4 / row 3
  -> existing Level 4 geometry
  -> existing Level 4 model frame
  -> existing Shape 4 production projection/calibration
```

No copied Level 20 coordinates are required.

## 6. Shape 4 effective-presentation risk audit

Four relevant Shape 4 risks are established:

1. `AtariPresentationAdapter.ProjectAtariPresentation` uses
   `displayedLevel == 4` to select the independent-axis model-frame mapping.
   Level 20 currently fails to take the Shape 4 owner behavior.
2. `AtariPresentationAdapter.ProjectAtariPresentation` also uses
   `displayedLevel == 4` for the Level 4 camera/vertical composition.
   Level 20 is not equivalent while this exact check remains.
3. `AtariPresentationAdapter.GetAffineModelFrameMapping(displayedLevel)` has
   an exact `displayedLevel == 4` guard. It cannot serve Level 20 directly.
4. `RomTubeMappingCatalog` rejects `displayedLevel > 19`. Level 20 cannot
   reach repeated-shape resolution until its bounded support is extended.

Other relevant shape dispatch is mostly canonical:

- calibration remaps displayed levels greater than 16 to their first-cycle
  owner;
- ROM presentation metadata remaps repeated shapes to canonical metadata;
- the model-frame method remaps displayed levels greater than 16 to the first
  owner, but then has no case for owner Level 4;
- the accepted VectorRenderer/adapter side has a Level 4 exact branch that
  must become canonical Shape 4 dispatch.

Test-side exact checks such as
`if (displayedLevel == 4)` and `if (level == 4)` are fixtures/acceptance
coverage risks, not production behavior. They must be generalized when future
Shape 4 equivalence coverage is added.

Classification:

- Model/projection/displayed-level checks:
  **ROM-BACKED identity; current code defect/implementation requirement**
- Future fix: canonical `ResolveShapeRow(displayedLevel) == 3`
- No Level 20-specific coordinates or offsets

## 7. Palette cycle

Level 20 is in cycle 1 and uses palette index 1.

Established raw block:

```text
00 07 0B 08 44 03 0C 0C
```

Eligible semantic roles have existing cycle-1 hosts:

- Tube: base tube role
- HUD/player: established semantic role
- Flipper: existing enemy role
- Tanker: existing enemy role
- Pulsar: cyan host with transient pulse restoration
- Egg: existing Egg role
- Spiker: existing Spiker semantic role
- Spike: existing Spike geometry role

No Spiker/Spike-specific palette host is unresolved in the existing shared
palette architecture. If future manual review identifies a different transient
Spiker/Spike role, that is a bounded palette question, not a reason to infer
colors from screenshots.

## 8. Starting-Spike eligibility

The repeating ROM table is:

```text
00 00 00 E0 D8 D4 D0 C8 C0 B8 B0 A8 A0 A0 A0 A8
```

Level 20 cycle-local position 4 uses the fourth entry: `$E0`.

Eligibility: **eligible**.

The ROM calls `set_enm_and_spikes`, loads `wave_spikeht`, and writes that
value into `spike_ht[15..0]`, so all 16 playable lanes receive the stored
initial Spike domain value. There is no lane-random subset or separate
lane-selection table in that initialization path.

Raw initial height/domain:

- Raw `wave_spikeht`: `$E0`
- Domain: ROM along coordinate
- C# host projection:
  `(0xF0 - raw) * Level.Depth / 224 = (240 - 224) * 400 / 224`
  = `28.571428f`
- Classification: ROM-BACKED payload plus PROJECT TRANSLATION host mapping

Difficulty does not change the basic `$E0` starting payload. Easy/hard supply
and actor modifiers are independent.

## 9. Spiker eligibility independently

Level 20 effective `lev=$14`:

- Minimum Spikers:
  table range `$14-$20` => 1
- Maximum Spikers:
  table range `$14-$19` => 2

Therefore:

```text
Can Level 20 have starting Spikes but no Spikers?
No. On the independent ROM ranges, 1-2 Spikers are eligible.
Are Spikers also eligible?
Yes.
```

Eligibility comes from the separate min/max Spiker tables. It is not inferred
from `$E0`. The ROM selector must satisfy Spiker minimum before random
availability, subject to physical slots.

## 10. Dynamic Spike-growth policy

Because Level 20 is eligible for 1-2 Spikers, dynamic growth is reachable.

ROM-backed behavior:

- A Spiker P-code grows/enters the lane spike with action `eact_0e`.
- If the lane's Spike height is zero, it seeds it at `$F1`.
- The Spiker compares its `enemy_along` against `spike_ht[lane]`.
- If at or below the recorded height, the Spike height is moved down toward
  the Spiker position.
- It marks the lane Spike as growing.
- At `$20` depth the Spiker reverses; it enters the retreat/terminal path.
- Above `$F2`, it calls `spiker_hop` and can move to the shortest Spike lane.
- When no enemies remain pending, the ROM converts the Spiker to a
  Flipper-holding Tanker.

Starting and dynamic Spikes share `spike_ht`; dynamic growth modifies the
same lane state. Pre-existing `$E0` starting Spikes are not represented by a
separate class. The shortest-lane selector avoids already-low/zero lanes
through the existing Spike-height comparison.

Difficulty modifiers affect the surrounding wave/supply and not this
independent eligibility conclusion. Medium is the first production scope.

## 11. Spike shared-mechanics compatibility

Existing shared C# `Spike`/`Spiker` architecture can represent Level 20:

- Lane identity: existing lane-indexed Spike array
- Starting height: `StartingSpikeHeightForDisplayedLevel(20)`
- Growth direction: shared lower-to-rim/along-height state
- Player shot interaction: player shots can reduce/destroy Spike lanes
- Blaster exit interaction: existing Spike death/exit lifecycle
- Completion: Spike geometry is independent of ordinary pending supply
- Reconstruction/death: existing generic unresolved-original reconstruction
- Rendering: existing vector/semantic palette role

No Level 20-specific Spike actor or lifecycle is indicated. Existing
P-code/Spiker behavior should be exposed semantically, not copied into a
`Level20Spiker`.

The exact initial host height should be 28.571428; this is a
PROJECT TRANSLATION. It differs from arbitrary visual tuning and should use
the established `0xF0 - raw` inversion formula.

## 12. Original wave supply

For medium/default:

- ROM table: `wave_enemies`
- Effective `lev=$14`
- Range: `$11-$1A`, base `$14`, increment `$01`
- Formula:
  `base 20 + (20 - 17) = 23`
- Medium supply: 23 original identities

Easy/hard remain dormant from existing difficulty adjustments:

- Easy adjusts the medium base downward;
- Hard adds 1/8 of the wave supply and the hard fire/Flipper speed modifiers.

Medium/default is the only implementation scope established for this
investigation.

## 13. Physical envelope

- Maximum active enemy records: 7 (`max_enm`)
- Starting Spikes do not consume the seven enemy-record slots; they occupy
  lane state only.
- A Tanker can carry two latent Flipper identities outside ordinary supply.
- Egg/admission accounting still limits active enemy units and cargo units
  separately.
- The Spiker can coexist with starting Spikes, Tanker cargo, Eggs, Pulsars,
  and ordinary Flippers only within the seven-place physical envelope.
- A live Tanker plus two cargo identities consumes the equivalent slot count
  established by the existing shared selector.

No evidence establishes that Spike objects consume enemy-record slots.

## 14. Species min/max

| Species | Minimum | Maximum | Evidence |
|---|---:|---:|---|
| Flipper | 0 | 4 | ROM range `$14-$19` max4; medium min0 |
| Tanker | 1 | 1 | ROM range `$11-$20` |
| Spiker | 1 | 2 | ROM range `$14-$20` min, `$14-$19` max |
| Pulsar | 2 | 2 | ROM range `$11-$20` min/max for effective lev |
| Fuseball | 0 | 0 | Level 20 lies outside eligible min/max ranges |

Selection order remains:

1. unsatisfied minimums;
2. Spiker/Tanker shortest-Spike policy;
3. remaining random availability;
4. envelope and cargo/latent-unit limits.

Level 20's separate Spiker minimum can force a Spiker. Its starting/shortest
Spike state participates in the existing Spiker-versus-Tanker choice.

## 15. Tanker cargo

- Tanker eligible: 1-1
- Cargo type: `$01` (Flipper)
- Cargo count: 2 Flipper identities
- ROM `tanker_load+2`: `$01` for effective level `$01-$20`
- ROM `tanker_load+3`: `$01` for effective level `$01-$30`
- At Level 20, both entries are cargo type 1
- Cargo route: ordinary/cargo Flipper route `$24`
- Release: natural reach, shot destruction, and Super Zapper use existing
  shared Tanker ownership and cargo-release systems
- Reconstruction: unresolved cargo identities remain cargo-owned through the
  generic Egg/ledger pipeline

No cargo-specific route is established by the ROM. Do not add a
Level20CargoFlipper lifecycle.

## 16. Ordinary Flipper movement byte

ROM `flipper_move` for Level 20 cycle-local position 4: `$24`.

P-code entry at `$24`:

- Move per speed
- Store 2 in the flip counter
- Start flip
- Continue/end flip
- Move per speed when above the spike predicate
- Reverse direction
- Store 3 in the counter
- Start/continue another flip
- Repeat the branch back to `$24`

ROM comment identifies it as:

```text
flips twice one way, three times the other, twice,
three times, twice, three times, etc.
```

It moves on every tick except those that start a flip. The `$010c`
Spike predicate can short-circuit the flip path. Below-rim execution
terminates at rim arrival and enters the shared rim lifecycle.

C# seam:

- This is a new reusable `FlipTwoThreePattern`/semantic P-code strategy only
  if the existing enum/code model does not already expose it;
- ordinary and cargo Flippers use the same semantic route;
- no `Level20Flipper` or target-level actor is appropriate.

## 17. Cargo Flipper movement

The ROM gives cargo type `$01` but no distinct cargo-only Flipper movement
byte. Tanker cargo therefore uses the Level 20 ordinary `$24` route.

Initial cargo handoff/direction remains governed by the existing generic
Tanker cargo release and re-entry behavior. No different Spike interaction
is established.

## 18. Flipper/Tanker movement speed

ROM medium flipper/tanker raw:

- Table range `$11-$19`
- Formula: `$AF - 3*(lev-$11)`
- Effective Level 20 `lev=$14`, difference 3: `$A6`
- Cracked signed fixed-point result: 2.8125 host units under the established
  project translation
- Tanker copies the Flipper speed

Classification:

- Raw `$A6`: ROM-BACKED
- `2.8125f` host magnitude: PROJECT TRANSLATION

Easy/hard changes and exact later variants remain outside production scope.

## 19. Spiker speed/projectile

Spiker eligibility:

- Raw `spd_spiker_lsb` Level 20: `$00`
- The table has range `$01-$14` -> `$00`
- `crack_speed($00)` yields zero fixed-point movement
- Host movement is 0 by the existing fixed-point translation

Projectile:

- Enemy shot raw speed: `$C0`
- Existing cracked host projectile speed: 3
- Enemy shots travel 3 host units toward the rim
- Firing Spiker projectiles therefore move faster than the firing Spiker
  (3 vs 0), preserving the accepted invariant

No slower projectile interpretation is present.

The raw $00 may represent a Spiker that grows rather than advances at
appreciable speed. It should not be artificially tuned upward without
Neal's arcade acceptance.

## 20. Pulsar policy

Effective Level 20 is in ROM range `$13-$20`:

- Minimum Pulsars: 2
- Maximum Pulsars: 2
- Raw threshold: `$28`
- Raw pulse beat: `$04`
- Fixed Pulsar movement: existing host 1
- Deep-side toward-rim host movement:
  2.8125 / 1 = `45/16`
- Medium firing: off; hard `$40` is a dormant difficulty variant
- Fixed rim coordinate: `$10`
- Deep coordinate: `$F2`

Mapped threshold:

```text
400 * (242 - 40) / (242 - 16)
= 357.52212f
```

This is the existing project mapping convention. The threshold/pulse/collision
boundary is PROJECT TRANSLATION.

Level 20 remains representable through the existing shared parameterized
Pulsar. No actor-level Level 20 branch is indicated.

## 21. Fuseball policy

Level 20 medium/default has no eligible Fuseballs:

- Minimum: 0
- Maximum: 0
- The ROM minimum/maximum ranges are not met at effective lev `$14`
- No movement probability, firing, pending-supply, or terminal policy applies

Fuseball state remains dormant.

## 22. Firing policy

ROM medium Level 20:

- Shot holdoff: `$17` (23 ticks)
  - table `$50` decrement 3 per effective level
  - `$50 - 3*(20-1) = $17`
- Maximum active enemy shots:
  - table value 2
  - `enm_shotmax` plus the ROM's `n-1` slot interpretation yields 3 actual
    active-shot slots in existing C#
- Final slot/index: 2
- Enemy shot raw speed: `$C0`
- Enemy shot host speed: 3
- Eligible firing species:
  - Flipper
  - Tanker
  - Spiker
- Pulsars:
  - no medium firing
  - hard `$40` flag dormant
- Fuseballs:
  - absent

Existing generic enemy-shot pressure thresholds and shot holdoff seams can
represent medium Level 20. The exact easy/hard holdoff/capacity remains
dormant.

## 23. Egg/admission policy

Level 20 should use the established generic pipeline:

- Initial active Eggs: 4
- Maximum active Eggs: 4
- Maximum approaching Eggs: 2
- Hatch interval: 50 ticks
- Generic lane sequence
- Generic alternate direction sequence
- Generic species selector

No Level 20 Egg actor or target-level admission policy is indicated.
The Spiker minimum, Tanker minimum, Pulsar minimum, and Flipper maximum are
selected under the shared seven-slot envelope.

## 24. Identity/ledger compatibility

Eligible object classes fit existing identity state:

- Original identities
- Tanker-owned cargo identities
- Egg and reserve identities
- Active/rim/terminal states
- Destroyed/escaped states
- Pulsar identity and pulse state
- Spiker identity
- Lane-indexed starting/dynamic Spike state

Starting Spikes are gameplay objects but are not ordinary enemy identities.
They should not participate in original-supply accounting or enemy slots.
Dynamic Spikes grow in existing lane state and are tied to the Spiker lifecycle.

The Tanker still converts the terminal Spiker or releases/owns cargo through
existing generic systems.

## 25. Death/reconstruction

Existing shared reconstruction policy should apply:

- unresolved originals return through reserve/Egg re-entry;
- destroyed original identities remain destroyed;
- released Tanker cargo remains cargo-owned;
- Spikers re-enter according to generic Egg/ledger reconstruction;
- starting Spikes are reset or reconstructed according to the
  already-established wave initialization policy;
- dynamically grown Spike heights are reconstructed as part of lane Spike
  state, not ordinary enemy identity;
- movement policy/configuration is reapplied, without recreating a
  Level20-specific Spiker or Flipper;
- runtime timers/Pulsar beat state use shared reset rules.

No Level 20 reconstruction-specific architecture is established.

## 26. Completion

The ROM counts nonzero `spike_ht` values during ExitZoom setup. If the
effective level is at least `$08`, it skips "AVOID SPIKES"; otherwise,
starting Spike geometry may trigger the warning. Level 20 is above `$07`, so
remaining Spike geometry does not activate the early-avoid warning.

Completion obligations:

- Remaining Spike geometry does not replace ordinary enemy-supply completion.
- A surviving Spiker remains an active original until resolved/destroyed or
  converted.
- Spike geometry persists through ordinary completion unless the shared
  completion/ExitZoom lifecycle clears or reconciles it.
- No evidence establishes that a surviving Spike blocks completion once
  supply and enemies are resolved.
- ExitZoom should carry or clear Spike state through existing shared
  player-death/completion policy, not a Level20-specific branch.

Manual acceptance is required for the resulting visual and timing behavior.

## 27. Natural Level 19 to 20 progression

Future implementation requirements:

```text
Level 19
  -> ExitZoom
  -> Level 20 Approach
  -> Level 20 Playing
```

Preserve:

- score and lives;
- Super Zapper recharge;
- cycle-1 palette;
- canonical Shape 4 presentation;
- normal starfield/Approach;
- one production Level 20 configuration.

Level 20 should be selected from the existing one-chain campaign resolver.

## 28. Direct Level 20 startup

Future behavior should be identical for:

- `--start-level 20`
- `--level 20`

Both resolve through `LevelProgression.GetProductionLevel(20)` or
`GetDirectStartLevel(20)` to the same production configuration.
There should be no separate direct-start-only Level 20 wave or presentation.

## 29. Terminal boundary

Level 20 is the bounded terminal level for the next future milestone.
Level 21 and later remain unsupported and must return null/reject progression
as established by `GetNextProductionLevel`.

No Level 21 data should be inferred or implemented.

## 30. Recording implications

- `lvl1-16.json` remains the foundation oracle and should remain unmodified.
- `lvl-17-test.json` exhausts input in Level 18; it should remain unaffected
  by Level 20 support.
- No existing recording establishes Level 20 behavior.
- A Level 20 deterministic recording may be added only after future manual
  acceptance.
- No protected recordings should be modified during implementation discovery
  or this investigation.

## 31. Semantic-policy map

| Property | Current seam | Level 20 configuration | New code |
|---|---|---|---|
| Mapping | `RomTubeMappingCatalog` | lev20/curlevel13/row3/board3 | bounded catalog extension |
| Shape/presentation | adapter/calibration/metadata | canonical Level 4 Shape 4 | generic shape-row dispatch |
| Palette | RomPaletteCatalog | cycle1/index1 | none |
| Pending supply | Level3 ledger/selector | 23 originals | semantic wave selector |
| Physical envelope | generic | 7 | none |
| Tanker cargo | Tanker cargo seam | `$01`, 2 Flipper cargo | configuration |
| Ordinary Flipper | below-rim P-code strategy | `$24` | reusable FlipTwoThree strategy |
| Cargo Flipper | same cargo route | `$24` | reuse ordinary route |
| Rim lifecycle | shared rim pursuit | shared handoff | none |
| Starting Spike | `StartingSpikeHeightForDisplayedLevel` | `$E0` / 28.571428 host | configuration |
| Dynamic Spike | shared Spiker/Spike | eligible | existing generic mechanics |
| Spiker terminal | shared Spiker conversion | eligible 1-2 | existing generic mechanics |
| Pulsar movement | parameterized Pulsar | threshold28/fixed1/45-16 | configuration |
| Pulse beat | Pulsar timer seam | `$04` | configuration |
| Firing | shared enemy shot gate | 23 holdoff/3 slots/$C0 | configuration |
| Egg/admission | generic | 4/4/2/50 | none |
| Identity/ledger | generic | Tanker/Spiker/Spike/Egg | reuse |
| Reconstruction | generic | same policy | reuse |
| Completion | generic exit/ledger | Spike geometry no special block | verify, no target hack |
| Progression | LevelProgression | 19→20 and direct20 | bounded chain extension |
| Terminal | LastProductionLevel | 20 terminal | bounded boundary |

## 32. Implementation-readiness matrix

| Field | Value | Evidence | C# seam | New code | Manual acceptance |
|---|---|---|---|---|---|
| Mapping | lev20, curlevel13 | ROM-BACKED | mapping catalog | bounded | startup/progression |
| Shape | canonical Shape4/row3 | ROM-BACKED | Level4 definition/adapter | generic correction | required |
| Palette | cycle1/index1 | ROM-BACKED | palette catalog | none | required |
| Supply | 23 medium | ROM-BACKED | wave selector | config | gameplay |
| Envelope | 7 | ROM-BACKED | ledger | reuse | admission |
| Eggs | 4/4/2/50 | ROM-BACKED/existing | Egg pipeline | none | re-entry |
| Flipper | 0-4 | ROM-BACKED | selector | config | gameplay |
| Tanker | 1-1 | ROM-BACKED | selector | config | gameplay |
| Spiker | 1-2 | ROM-BACKED | selector/Spiker | config/shared | required |
| Pulsar | 2-2 | ROM-BACKED | selector/Pulsar | config | required |
| Fuseball | 0-0 | ROM-BACKED | dormant | none | no |
| Starting Spikes | all lanes, `$E0` | ROM-BACKED | Spike init | config | required |
| Dynamic Spikes | eligible | ROM-BACKED | Spiker/Spike | existing | required |
| Cargo | 2 Flipper `$01` | ROM-BACKED | Tanker cargo | config | required |
| Flipper route | `$24` | ROM-BACKED | below-rim P-code | reusable strategy | feel |
| Flipper/Tanker speed | `$A6`/2.8125 | ROM+translation | actor speed | config | feel |
| Spiker speed | `$00`/0 | ROM-BACKED+translation | Spiker | config | feel |
| Spiker projectile | `$C0`/host3 | ROM-BACKED+translation | enemy shots | config | invariant |
| Pulsar threshold | `$28`/357.52212 | ROM+translation | Pulsar movement | config | feel |
| Pulse beat | `$04` | ROM-BACKED | Pulsar | config | timing |
| Firing | 23/3/$C0 | ROM-BACKED | firing gate | config | pressure |
| Reconstruction | unresolved originals | existing accepted | ledger | reuse | required |
| Completion | Spike geometry independent | ROM-BACKED | ledger/exit | verify | required |
| Progression | 19→20 | existing architecture | LevelProgression | bounded | required |
| Direct startup | 20/20 same config | PROJECT DECISION | startup resolver | bounded | required |
| Terminal | Level20 only | PROJECT DECISION | progression | bounded | required |

## 33. Complexity classification

### Configuration only

- level mapping and remap index;
- cycle-1 palette;
- supply;
- species ranges;
- cargo;
- Flipper route code;
- speed raw values;
- starting Spike payload;
- Pulsar threshold/pulse;
- medium firing.

### Existing shared strategy

- Egg/admission;
- physical envelope;
- identity ledger;
- Tanker cargo;
- generic rim handoff;
- Spiker/Spike mechanics;
- Pulsar movement;
- enemy shots;
- reconstruction/completion.

### New reusable ROM strategy

- one reusable `$24` FlipTwoThree P-code strategy may be exposed if it is not
  already represented by an equivalent named strategy.

### Generic architecture extension

- repeated-shape catalog support past Level 19;
- Shape 4 canonical projection/model-frame dispatch;
- Level 20 production chain and terminal boundary.

### Project translation

- raw spike height to C# height;
- raw to host fixed-point Flipper/Tanker/Spiker speed;
- threshold to host height;
- projectile relative timing;
- P-code flip cadence timing.

### Manual acceptance only

- effective Shape 4 output equivalence;
- Spike height and Spiker growth;
- `$24` movement feel;
- Level 20 firing pressure;
- Pulsar threshold/pulse behavior;
- natural progression/direct startup.

## 34. Level 20 implementation blockers and risks

No evidence blocker is established for the bounded medium implementation.

The implementation must address these known requirements:

1. Extend `RomTubeMappingCatalog` to Level 20 and its canonical Shape 4 owner.
2. Replace Shape 4 exact displayed-level checks with canonical shape identity.
3. Preserve 16-lane starting Spike initialization.
4. Add independent medium Spiker 1-2 eligibility and dynamic growth.
5. Add a reusable `$24` flip program or prove its existing equivalent.
6. Keep `StartingSpikeHeight` separate from Spiker eligibility.

## 35. Regression plan

Future permanent coverage should include:

- Level 20 mapping arithmetic;
- canonical Shape 4 owner and effective-output equivalence with Level 4;
- cycle-1 palette;
- `$E0` starting Spike eligibility/height;
- independent Spiker 1-2 eligibility;
- dynamic Spike growth and terminal Tanker conversion;
- 23 original supply;
- seven-slot envelope;
- Flipper 0-4;
- Tanker 1-1;
- Pulsar 2-2;
- Fuseball/0;
- two Flipper Tanker cargo identities;
- `$24` ordinary/cargo route;
- `$A6` Flipper/Tanker speed;
- `$00` Spiker speed;
- Spiker projectile faster than Spiker;
- `$28` threshold, `$04` pulse beat;
- holdoff 23/three-shot/$C0 firing;
- identity, reconstruction, and completion;
- natural 19→20;
- direct 20 startup;
- terminal 20/unsupported 21;
- Levels 1-19 regressions;
- repeated Shape 1/17, 2/18, 3/19, and 4/20 output equivalence;
- unmodified foundation recordings.

## 36. Starting Git and protected assets

The repository is clean in tracked state, with only the protected
`MBUCOD.V05.txt` untracked and the required Level 20 prompt/report pair added.
No production source, tests, durable documentation, recordings, screenshots,
videos, ROM files, or Git state beyond the two required AI-Logs records was
modified.

## 37. Commands/calculations

- Git branch/HEAD/upstream/status and ancestry verification
- ROM table arithmetic for effective lev and cycle remap
- Shape-row array lookup
- `wave_spikeht` cycle lookup
- Medium supply formula
- Start-height formula
- Pulsar threshold formula
- Flipper/Spiker speed table lookup
- Static C# seam and exact-level-key search

## 38. Production/tests/durable documentation changed

- Production source: no
- Tests: no
- Durable documentation: no
- Required prompt: yes
- Required report: yes
- Stage/commit/push: none
- Level 21+: none

## 39. Ready result

## READY FOR BOUNDED LEVEL 20 IMPLEMENTATION
