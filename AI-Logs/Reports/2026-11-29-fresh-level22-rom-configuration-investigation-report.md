# Fresh Level 22 ROM/Configuration Investigation

Date: 2026-11-29

## 1. Executive Summary

**NOT READY**

Level 22 resolves independently to effective parameter level 22, canonical
Shape 6 / Level 6, Board 5, cycle-1 palette, 25 ordinary identities, and a
seven-record physical envelope. The ROM table selects the existing $0B
Flipper program, $94 Flipper/Tanker speed, $D8 Spiker speed, $A0 Pulsar
threshold, $04 pulse beat, $14 flip rate, and introduces eligible Fuseballs.

The only actual implementation blocker is Tanker cargo identity/type at Level
22. The ROM cargo vector resolves to `[01,01,03,03]`, but the local
disassembly does not establish a safe C# mapping for cargo value $03. The
existing architecture and accepted Levels 17-21 model Flipper cargo
(`TankerCargoType = 1`) and cannot safely represent an unmapped Level 22 cargo
type from that evidence alone.

No genuinely distinct enemy lifecycle or mechanic is inferred.

## 2. Starting State and Authority

- Branch: `master`
- HEAD: `fe55b22be5558b7c91785703c8f9e42ca147f955`
- Starting worktree: only an existing untracked
  `Reference/arcade/MBUCOD.V05.txt`; no tracked modifications.
- Current production authority: Levels 1-21 accepted; Level 21 terminal.
- Scope: read-only investigation and paired AI records only.
- Primary evidence: local `Reference/arcade/Tempest Rom Source code.md`, current
  Level 17-21 C# wave/actor architecture, tube-mapping metadata, and level
  configuration patterns.
- Protected/private/user assets, raw ROM material, recordings, tests,
  production source, and durable documentation were not changed.

## 3. Displayed/Internal/Effective Mapping

ROM-BACKED:

```text
Displayed Level: 22
Progression index: 21
ROM curlevel/effective pre-increment: $15 -> $16 after progression
Effective gameplay parameter level: 22 decimal / $16
Cycle: 1
Cycle-local index: ((22 - 1) & 15) = 5
ROM tube-remap row: lev_remap[5] = 5
Canonical owner: displayed Level 6
Board: 5
Palette: cycle-1 / palette index 1
```

The project `RomTubeMappingCatalog` uses the same 16-level `& 15` cycle
mapping. The exact tube shape is independent of current Level 21.

## 4. Canonical Tube and Presentation Reuse

- Canonical tube: **Shape 6 / displayed Level 6**
- ROM shape row: **5**
- Board index: **5**
- Reuse requirement: canonical Level 6 model geometry, model-frame transform,
  projection, camera/placement, lane dispatch, and effective tube/entity/lane
  output.
- No Level-22-specific X/Y, scale, perspective, or calibration is justified.
- Repeated-shape ownership is resolved by canonical shape row 5; palette
  remains a separate cycle/HUD concern.
- Cycle-1 palette index 1 supplies the second-cycle tube/HUD/actor semantic
  colors.

Confidence: **HIGH**.

## 5. Enemy Composition Verification

### ROM indices and active consumers

- Effective level: `$16`
- Ordinary supply: `9607_4f` / `wave_enemies`
- Physical envelope: `9607_4b` / `max_enm`
- Min/max rows: `9607_13`, `_17`, `_1b`, `_1f`, `_23`, `_27`, `_2b`,
  `_2f`, `_33`, `_37`
- Tanker cargo: `9607_43`, `9607_47`
- Starting hazards: `9607_53` / `wave_spikeht`
- Movement/speed/firing: `9607_5b`, `_5f`, `_63`, `_67`, `_0b`, `_0f`,
  `_03`
- Selection consumer: ROM `99a5-9b07` availability/minimum/random creation
  and Tanker cargo selection.

### Ordinary supply

At effective `$16`, the `wave_enemies` row is **25**. This is an ordinary
original-supply identity count, not a claim of a static 25-member live tuple.
Confidence: **HIGH**.

### Physical envelope

The ROM raw `max_enm` is 6 for levels 1-99, and the consumer uses
`max_enm + 1 = 7` for the enemy-record availability calculation. The
seven-record envelope is distinct from ordinary supply and Egg reserve state.
Starting lane Spikes do not consume an enemy-record slot.
Confidence: **HIGH**.

### Per-species eligibility and ROM min/max

| Species | Minimum | Maximum | Meaning |
|---|---:|---:|---|
| Flipper | 0 | 4 | Available remainder; not required |
| Tanker | 1 | 2 | Required live minimum; at most two active |
| Spiker | 1 | 2 | Required live minimum; at most two active |
| Pulsar | 1 | 3 | Required live minimum; up to three available |
| Fuseball | 1 | 1 | Eligible and available in the live selector |

These are live selector minima/maxima/availability constraints, not final
whole-wave totals.

Species confidence:

- Flipper eligibility/min/max: **HIGH**
- Tanker eligibility/min/max: **HIGH**
- Spiker eligibility/min/max: **HIGH**
- Pulsar eligibility/min/max: **HIGH**
- Fuseball eligibility/min/max: **HIGH**

### Ordinary/cargo/identity semantics

- Ordinary original identities: 25 identities seeded in `enemies_pending`.
- Selection satisfies unsatisfied minima, then chooses among available species
  subject to live maxima and the seven-record envelope.
- Tanker cargo is an additional identity source; it is not counted as ordinary
  original supply.
- Remaining randomness is available in remaining identity selection and
  Tanker cargo/lane selection.
- Live Eggs, reserve/hatch identities, cargo re-entry, generic reconstruction,
  Spike state, and ordinary originals remain separate identity sources.
- Fixed-versus-variable conclusion: **MIXED FIXED/VARIABLE COMPOSITION**.
  Required minima and eligibility are fixed; the live remainder and which
  species beyond minima are admitted are variable.

Confidence: core composition **HIGH**; fine random weighting/order **MEDIUM**.

### Tanker cargo

ROM cargo vector for effective `$16`:

```text
tanker_load[0] = $01
tanker_load[1] = $01
tanker_load[2] = $03
tanker_load[3] = $03
```

The local consumer is a random four-entry Tanker-load selector, and the C#
architecture presently models cargo as Flipper identities represented through
type `$01`. The disassembly establishes the raw vector but does not establish
a safe mapping of `$03` to an existing C# enemy identity for Level 22.

Cargo confidence: **LOW** for identity/type; **HIGH** that cargo is external
to ordinary supply.

### C# representability

Ordinary composition and the five-species live selector can be represented
through a shared Level 22 policy and existing actors. Fuseballs can use the
existing shared Fuseball lifecycle; no distinct Level 22 lifecycle is indicated.
Tanker cargo is not safely representable until the `$03` identity semantics
are established. Egg, reconstruction, and ledger architecture are otherwise
representable.

**Enemy Composition Verification: PARTIALLY VERIFIED**

## 6. Egg and Admission Configuration

There is no independently established Level-22-specific Egg table. The
accepted shared ROM/setup and C# admission configuration applicable to the
campaign levels is:

- Initial active Eggs: 4
- Maximum active Eggs: 4
- Maximum approaching Eggs: 2
- Reserve release interval: 50 ticks
- Hatch selection interval: 50 ticks
- Spawn lanes: 0-15
- Egg direction sequence: +1, -1

Egg/counting and reserve state are not part of the 25 ordinary identities or
the seven live enemy-record slots.

Confidence: **HIGH** for core admission; normal lane/random scheduling remains
shared-variable behavior.

## 7. Starting Spike and Hazard State

The ROM cycle-position table resolves Level 22 to cycle position 5:

```text
wave_spikeht raw = $D4
effective C# height = (0xF0 - 0xD4) * Level.Depth / 224
                    = 28.571428 C# units
```

All 16 lanes receive the starting payload through `set_enm_and_spikes`.
Starting Spikes are lane/hazard state, not enemy-record slots. Dynamic
persistent Spike growth remains tied to eligible Spikers.

Confidence: **HIGH** raw payload and **HIGH** as project-translated host height.

## 8. Existing Actor Configuration

### Flippers

- Eligible 0-4 live Flippers; ordinary selection remains variable.
- Movement P-code: `$0B`
- Existing matching C# strategy: `EightAdvanceTurn`, which is already used by
  accepted Level 18/19 behavior.
- Raw Flipper/Tanker speed: `$94`
- Accepted C# project translation: `3.375` host units, matching the established
  Level 21 raw-$94 mapping.
- Tanker cargo movement should reuse the applicable shared Tanker/cargo route
  after cargo identity is resolved.

Confidence: **HIGH** P-code/speed row; **MEDIUM** exact host tuning remains
mechanical/translation evidence rather than arcade observation.

### Tankers

- Eligibility: minimum 1, maximum 2
- Raw movement speed: `$94`, using the shared Flipper/Tanker speed
- Cargo: raw vector `[01,01,03,03]`; exact identity/count semantics unresolved
- No distinct lifecycle is established.

Confidence: **MEDIUM** core eligibility/speed; **LOW** cargo.

### Spikers

- Eligibility: minimum 1, maximum 2
- Spiker raw speed: `$D8`
- Firing remains eligible under the existing shared Spiker policy.
- Starting/dynamic persistent Spikes use existing lifecycle and the raw $D4
  starting payload.
- No distinct Level 22 Spiker lifecycle is established.

Confidence: **HIGH** eligibility/raw parameter; host-speed translation should
use existing fixed-point mapping and remain mechanically bounded.

### Pulsars

- Eligibility: minimum 1, maximum 3
- Raw threshold: `$A0`
- Pulse beat: `$04`
- Flip rate: `$14`
- Fixed toward-rim movement: existing 1 C# unit
- Deep-side movement: existing raw-$94 C# translation `3.375`
- Medium/default Pulsar firing: disabled by the `$40` hard-difficulty-only flag

Confidence: **HIGH** for table selections; **MEDIUM** for exact host threshold
mapping, using the established project formula.

### Fuseballs

- Eligibility: minimum 1, maximum 1
- Movement flag: `$40`
- Movement probability: `$C0`
- Existing shared Fuseball lifecycle applies; no distinct mechanism is
  established.
- Cargo may add Fuseball identities, but raw cargo `$03` semantics remain
  unresolved and must not be assumed.

Confidence: **HIGH** eligibility/motion rows; **LOW** relationship of cargo
value `$03` to a cargo Fuseball.

### Firing

- Medium/raw shot holdoff: `$14`
- Enemy-shot capacity raw: `$02`, resolved through the accepted C# project
  capacity policy
- Enemy-shot speed raw: `$C0`
- Tanker, cargo Flipper, Spiker, and ordinary Flipper firing retain their
  existing eligible policies
- Medium Pulsar firing disabled

Confidence: **MEDIUM** for host tick/capacity/speed translations; raw rows
are unambiguous.

## 9. Natural Progression and Startup

- Natural Level 21 -> ExitZoom -> Level 22 is the future candidate path.
- Direct startup may accept Level 22 only when explicitly added by a bounded
  implementation.
- Level 22 should become terminal for that future milestone.
- Level 23 and later remain unsupported and unreachable.
- Recording/playback should preserve deterministic Level 22 wave and cargo
  selection once a defined policy exists.

## 10. Implementation-Readiness Classification

### BLOCKING

1. **Tanker cargo value `$03` identity/type.**
   The ROM establishes `[01,01,03,03]` at Level 22, but the disassembly
   consumer and accepted C# cargo architecture do not establish whether `$03`
   is a Flipper, Spiker, Fuseball, or another cargo identity. A candidate must
   not invent that mapping.

### PARTIAL — NON-BLOCKING

- Fine random weighting and Tanker/lane order.
- Exact host-space speed/threshold tuning after mechanically established raw
  values.
- Cargo-independent Fuseball timing and host motion remain bounded by existing
  shared actor behavior.

### NO LONGER RELEVANT

- Canonical presentation geometry tuning.
- A second independent Level 22 projectile, collision, Egg, ledger, or enemy
  lifecycle implementation.
- Re-investigation of accepted Levels 1-21 fundamentals.

## 11. Evidence Conflicts and Relevance

- A direct read of the ROM parameter tables shows Level 22 independent values
  rather than extrapolated Level 21 values.
- Existing Level 21 C# and historical closeout evidence include $94,
  $D8/D0, and cargo differences that must remain frozen; this investigation
  does not reopen Level 21.
- No arcade-observed or newly evidenced distinct Level 22 lifecycle was found.

## 12. Workflow Convergence

- **Implementation blockers found:** 1 actual blocker, Tanker cargo identity.
- **Accepted fundamentals reused without re-investigation:** yes.
- **Enemy Composition Verification:** completed; core enemy composition is
  established, but cargo identity prevents whole verification:
  **PARTIALLY VERIFIED**.
- **Repeated-shape presentation:** resolved entirely by canonical Shape 6 /
  shape-row 5 ownership; no level-specific tuning.
- **ROM tracing:** remained focused on Level 22 parameter rows and active
  consumers.
- **Another investigation required:** only if a bounded implementation needs
  the cargo `$03` semantic resolved; no separate fundamental investigation is
  required.

## 13. Final Disposition

**NOT READY**

Actual implementation blocker:

- Establish the ROM cargo identity/count semantics for Level 22 cargo value
  `$03` (and any distinct C# representability requirement) before implementing
  Level 22.

When that blocker is resolved, the remaining work should be configuration plus
bounded regression coverage for the existing actors.

**LEVEL 22 WORKFLOW SHOWING DIMINISHING RETURNS**
