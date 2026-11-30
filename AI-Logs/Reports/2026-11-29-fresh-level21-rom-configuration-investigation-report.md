# Fresh Level 21 ROM/Configuration Investigation

Date: 2026-11-29

## 1. Executive Summary

**READY FOR BOUNDED LEVEL 21 IMPLEMENTATION**

The Rev. 2 ROM independently resolves displayed Level 21 to effective
parameter level 21, canonical first-cycle Shape 5 / Level 5 (ROM shape row 4),
Board 4, and cycle-1 palette 1. Medium/default Level 21 has 24 ordinary
original identities, a seven-record physical envelope, 4 active / 2 approaching
Egg admission, 1-2 Spikers, 1 Tanker, 2-3 Pulsars, and 0-4 Flippers.

No genuinely new enemy lifecycle or mechanic is established. Level 21 uses
existing Flipper, Tanker, Spiker, Pulsar, Egg, Spike, firing, cargo, and
completion systems. The only implementation-facing ROM uncertainty is the
exact host-space calibration for newly configured $94 Flipper/Tanker speed and
Pulsar deep-side ratio; neither is a BLOCKING unknown because the ROM raw value
and an existing fixed-point crack result are available, and C# remains
candidate-tunable without inventing behavior.

## 2. Starting State and Scope

- Branch: `master`
- HEAD: `da8c2bfa306d733300b74fbfb84790b70aaca2382a`
- Worktree: existing untracked AI-Logs and protected
  `Reference/arcade/MBUCOD.V05.txt`; no tracked modifications observed.
- Current authority: Levels 1-20 accepted; Level 20 terminal; Level 21+
  unsupported.
- Scope: read-only Level 21 configuration and composition investigation.
- No production, test, recording, profile, private TEMP, protected user asset,
  raw ROM, or durable-document change was made.

## 3. Evidence Authorities

Primary:

- `Reference/arcade/Tempest Rom Source code.md`
- Existing Level 17-20 ROM-policy classes and shared C# actor architecture
- `.github/copilot-instructions.md`
- Level 20 and earlier reports as accepted architecture context only

No Internet ROM search was performed, and no neighboring-level parameter was
used as the source for a Level 21 value.

## 4. Displayed/Internal/Effective Mapping

ROM-BACKED:

```text
Displayed Level: 21
Progression index: 20
curlevel: $14 (20 zero-based)
effective lev: curlevel + 1 = $15 (21 decimal)
cycle number: floor((lev - 1) / 16) = 1 (second cycle)
cycle-local position: ((21 - 1) & 15) + 1 = 5
cycle-zero index: ((21 - 1) & 15) = 4
shape row: first-cycle array index 4 = 4
Board: 4
canonical owner: displayed Level 5 / Shape 5
palette index: (21 - 1) / 16 = 1
```

The ROM `lev_remap` / `get_tube_no` consumer subtracts 16 repeatedly and then
indexes the first-cycle remap table. The project catalog independently uses
the same cycle-index arithmetic. Level 21 therefore reuses canonical Level 5
geometry and presentation, not Level 20 geometry.

## 5. Canonical Tube, Presentation Reuse, and Palette

- Canonical shape: **Shape 5 / Level 5 cross**
- ROM shape row: **4**
- Board index: **4**
- Topology: closed, based on accepted canonical Shape 5 / Level 5
- Lane count: 16
- Presentation: reuse canonical Level 5 model frame, projection, calibration,
  lane/rail geometry, and effective shape-row dispatch.
- Second-cycle palette: `0x00 0x07 0x0B 0x08 0x44 0x03 0x0C 0x0C`
- Palette index: **1**

This is presentation reuse of the same 16-shape ROM cycle, not a copy of
Level 20's Shape 4.

## 6. Enemy Composition Verification

### ROM indices and active consumer

- Effective level: `$15`
- Ordinary supply consumer: `9607_4f` / `wave_enemies`
- Physical-envelope consumer: `9607_4b` / `max_enm`
- Species minima/maxima: `9607_13`, `_17`, `_1b`, `_1f`, `_23`, `_27`,
  `_2b`, `_2f`, `_33`, `_37`
- Selection consumer: ROM creation logic in the active enemy-creation path
  (`9607` table dispatch and per-type minimum/maximum counts)
- Tanker cargo: `9607_43` / `9607_47`
- Spikes: `9607_53` / `wave_spikeht`
- Movement/firing/speed: `9607_5b`, `_5f`, `_63`, `_67`, `_0b`, `_0f`

### Ordinary supply

ROM-BACKED medium/default:

- `wave_enemies` range `$11-$1A` is 20 plus increment1, with later ranges
  continuing upward.
- At effective `$15`, `Level 21` resolves to 24 original identities.
- This is an ordinary original-supply total, not a guaranteed simultaneous
  species set.
- Confidence: **HIGH**

### Physical envelope

- `max_enm` is 7 for effective Level 21.
- Starting Spikes occupy lane state and do not consume enemy-record slots.
- Eggs/admission remain separate from live enemy records.
- Tanker cargo identities are latent/cargo-owned identities associated with a
  live Tanker.
- Confidence: **HIGH**

### Species eligibility, minima, and maxima

| Species | Minimum | Maximum | Level 21 semantic result |
|---|---:|---:|---|
| Flipper | 0 | 4 | Available/remaining selection; not required |
| Tanker | 1 | 1 | Required minimum and max one live Tanker |
| Spiker | 1 | 2 | Required minimum and max two live Spikers |
| Pulsar | 2 | 3 | Required two Pulsars; up to three can be available |
| Fuseball | 0 | 0 | Ineligible |

The ROM `min_*` values are satisfaction constraints, while `max_*` values bound
the corresponding live type under the active selector. They are not final
whole-wave totals.

Confidence by species:

- Flipper: **HIGH** eligibility/min/max
- Tanker: **HIGH**
- Spiker: **HIGH**
- Pulsar: **HIGH**
- Fuseball: **HIGH**

### Egg/admission behavior

The ROM setup initializes four active Eggs and the existing Egg-admission
pipeline initializes 24 pending originals. From the accepted Level 21
architecture handoff:

- Initial active Eggs: 4
- Maximum active Eggs: 4
- Maximum approaching Eggs: 2
- Reserve release interval: 50 ticks
- Generic lane/spawn and alternate Egg-direction sequences remain applicable
- Confidence: **HIGH** for the established generic pipeline

Finer Egg randomness and lane scheduling remain a normal shared-admission
variable rather than a Level 21-specific blocker.

### Tanker cargo

- Tanker cargo type 1 for effective level `$15`
- First cargo entry: Flipper
- Second cargo entry: Flipper
- Cargo count: two Flipper identities
- No distinct cargo-only Flipper P-code is established; cargo uses the
  Level 21 ordinary Flipper movement program.
- Cargo identity source remains separate from ordinary original supply.
- Confidence: **HIGH**

### Identity sources

Ordinary originals, Egg/re-entry, Tanker-owned cargo, cargo release/re-entry,
generic death reconstruction, live Spiker/Spike state, and terminal conversion
remain the same accepted sources. No new identity ledger source is indicated.

### Selection algorithm and variability

The active ROM selector satisfies unsatisfied minima, then chooses among
available species subject to live maxima and the seven-record envelope.
Ordinary composition is therefore:

**MIXED FIXED/VARIABLE COMPOSITION**

- Fixed required live minima: 2 Pulsars, 1 Tanker, 1 Spiker
- Variable remainder: Flippers and optionally additional Pulsars/Spikers,
  subject to the envelope and cargo
- 24 identities are seeded as ordinary supply, but live slots and Egg/cargo
  state determine presentation
- Randomness participates in remaining selection, lane/admission scheduling,
  and unspecified fixed-seed/fresh-production variation
- Confidence: **MEDIUM/HIGH**; core eligibility and accounting are high,
  finer weighting/order is medium

### C# semantic equivalence

The existing seven-slot, Egg/admission, cargo, generic reconstruction,
minimum-satisfaction, random-remaining-type architecture can represent the
Level 21 core. Fuseball remains absent. No species-only Level 21 actor is
required.

**Enemy Composition Verification: VERIFIED**

## 7. Starting Hazard State

The ROM `wave_spikeht` position 5 entry is `$D8`.

- Raw starting Spike payload: `$D8`
- All 16 lanes receive the payload through `set_enm_and_spikes`
- C# host translation:
  `(0xF0 - 0xD8) * 400 / 224 = 42.85714`
- Classification: ROM-BACKED payload + PROJECT TRANSLATION host height
- Starting Spikes do not consume the enemy-record envelope
- Dynamic Spike growth remains tied to eligible 1-2 Spikers
- Confidence: **HIGH**

## 8. Movement Programs and Speeds

### Flippers

- Flipper movement P-code: `$53`
- This is the existing Level 5 / shared Spike-sensitive program.
- It is applicable to ordinary and Tanker-cargo Flippers unless a separately
  independent cargo P-code is established; the ROM provides no cargo-only
  entry for this level.
- `BelowRimFlipperProgram` candidate: `Level5SpikeSensitive`
- Raw Flipper/Tanker speed: `$94`
- `crack_speed($94)` yields signed fixed-point `-3.375`, magnitude 3.375
- Confidence: **HIGH** raw P-code/speed row; **MEDIUM** exact host tuning

The exact host 3.375-to-existing-C# magnitude policy is a project translation.
It should not be guessed from neighboring Level 20/19 constants. A bounded
candidate may map the ROM-cracked magnitude mechanically and request manual
acceptance for feel.

### Tankers

- Eligible 1-1
- Copies the Flipper speed row `$94`
- Cargo type/count: 2 Flipper identities
- Accepted shared Tanker climb/cargo lifecycle applies
- Confidence: **HIGH**

### Spikers

- Speed raw: `$D0`
- Existing crack result: 1.5 host units
- Starting/dynamic Spike policy remains shared
- Eligible 1-2; the ROM minimum forces at least one
- Confidence: **HIGH**

### Pulsars

- Minimum 2, maximum 3
- Raw threshold `$A0`
- Pulse beat `$04`
- Pulsar flip rate `$14`
- Fixed toward-rim speed: 1 host unit under the accepted existing program
- Raw threshold mapped to C#:
  `400 * (0xF2 - 0xA0) / (0xF2 - 0x10) = 145.13274`
- Deep-side candidate ratio: ROM-cracked Flipper magnitude / fixed 1
  = `3.375`
- Medium Pulsar firing: disabled
- Confidence: **HIGH** parameter eligibility/threshold; **MEDIUM** deep-side
  host conversion

### Fuseballs

- Minimum 0, maximum 0
- No Fuseball movement, fire, or pending-supply configuration applies
- Confidence: **HIGH**

## 9. Firing Configuration

- Medium shot holdoff: `$14` raw, 20 ticks in C#
- Maximum enemy shots: ROM raw 2, existing C# n-1/slot interpretation yields
  3 active shot slots
- Enemy shot raw speed: `$C0`
- Enemy shot fixed-point magnitude: 2; existing C# project translation is
  accepted 3 host units
- Eligible firing species in the existing architecture: Flipper, Tanker,
  Spiker
- Pulsar firing: off at medium/default
- Fuseball firing: ineligible
- Confidence: **HIGH** selection and raw rows; **MEDIUM** tick/speed
  translation conventions

## 10. Level-Specific Thresholds

Level 21 uses existing level-wide thresholds only:

- Effective parameter level `$15`
- Spiker minimum/max and Spike height
- Avoid-Spikes threshold behavior: effective level 21 is above `$07`, so
  remaining Spike geometry follows normal completion/ExitZoom behavior and
  does not use a Level 20-only policy
- Canonical Shape 5 / Board 4 presentation
- Seven-record envelope
- Fixed 50-tick reserve/Egg interval

No independent Level 21 threshold establishes a new mechanic.

## 11. Natural Progression and Direct Startup

Future implementation requirements:

```text
Level 20
  -> accepted ExitZoom
  -> Level 21 Approach / Playing

Direct --level 21
  -> direct Level 21 candidate configuration

Direct --start-level 21
  -> direct Level 21 candidate configuration
```

The implementation would:

- advance production campaign from Level 20 to Level 21;
- define Level 21 as terminal for that bounded milestone;
- leave Level 22+ unsupported;
- keep direct-start validation tied to the implemented production chain.

No natural progression behavior or direct-start behavior is currently
implemented for Level 21.

## 12. Candidate Terminal Boundary

- Future candidate terminal: **displayed Level 21**
- Level 22+ remains unsupported
- Level 21 becomes the last production level in only the separately authorized
  bounded implementation milestone
- Level 20 is not relaxed or changed

## 13. Confidence and Unresolved Questions

### Known

- Mapping, cycle, canonical shape row, Board, and palette
- Ordinary supply 24
- Seven-slot physical envelope
- Tanker/Spiker/Pulsar/Fuseball/Flipper eligibility
- Starting Spike `$D8`
- Flipper P-code `$53`
- Flipper/Tanker raw `$94`
- Spiker raw `$D0`
- Tanker two-Flipper cargo
- Shot holdoff `$14`, shot-max raw2, shot-speed rawC0
- Pulsar threshold `$A0`, pulse `$04`, flip `$14`, medium firing off

### Partial — NON-BLOCKING

- Exact C# host translation of Flipper/Tanker raw `$94`
- Exact C# host translation of the Pulsar deep-side ratio
- Exact enemy-shot tick-speed C# convention
- Fine-grained remaining random selection/order

These can be carried into implementation with ROM-backed raw values and
existing architecture seams. They do not require Neal to identify new
behavior.

### Blocking

- None

## 14. Implementation Readiness

Accepted architecture can implement Level 21 primarily through configuration:

- canonical Shape 5 reuse
- cycle-1 palette
- existing Egg/admission and identity/ledger
- existing shared Flipper/Tanker/Spiker/Pulsar/Fuseball code
- existing Spike lane state
- existing firing and cargo systems
- Level 21 medium ROM wave-selection values

No PRIMARY ROM evidence establishes a genuinely distinct mechanism in need of
Neal-defined new architecture.

**READY FOR BOUNDED LEVEL 21 IMPLEMENTATION**

## 15. Convergence Check

- Actual implementation blockers found: **0**
- Accepted actor fundamentals reused: **Yes; no fundamental re-investigation**
- Enemy Composition Verification: **Completed cleanly**
- ROM trace focus: **Focused on Level 21 rows and active consumers**
- Another investigation genuinely required: **No**

**LEVEL 21 WORKFLOW CONVERGING**
