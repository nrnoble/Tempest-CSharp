# Fresh Level 23 ROM/Configuration Investigation

Date: 2026-11-30

## 1. Disposition

**READY FOR BOUNDED LEVEL 23 IMPLEMENTATION**

No actual implementation blocker was found. The ROM independently establishes
the Level 23 configuration, including a fixed Flipper Tanker cargo group. The
existing actor, identity, presentation, Egg, progression, and deterministic
simulation architecture can represent it primarily through configuration.
Partial items below are not blockers and must remain visible during
implementation and manual acceptance.

**LEVEL 23 WORKFLOW CONVERGING**

## 2. Scope and starting state

- Branch `master`, HEAD `723b027f0c87c52c78b5b7dfa1c812319c858264`,
  upstream `origin/master`.
- No tracked changes or staged changes were present.
- An unrelated untracked `Reference/arcade/MBUCOD.V05.txt` was present. It was
  not opened, altered, staged, or otherwise inspected.
- Production source, tests, recordings, profiles, durable documentation,
  ROMs, and other protected material were not changed.
- Only this report and its paired prompt were created. No tests were run
  because this was a read-only investigation. No game was launched.

Evidence authority follows the project policy: local
[Tempest ROM disassembly](../../Reference/arcade/Tempest%20Rom%20Source%20code.md),
active table consumers, and current accepted architecture. The obsolete
untracked disassembly and online sources were not used.

## 3. Displayed/internal/effective identity

**ROM-BACKED**

```text
Displayed Level:                 23 decimal
Progression index:               22 decimal
ROM curlevel before setup:       $16
Effective parameter level:       $17 (23 decimal)
Cycle-local tube position:       6 (zero-based), position 7 (one-based)
Palette cycle:                   1
```

The setup at `$92c5-$92d4` copies `curlevel` and increments it before parameter
table lookup. The table loader at `$92d6-$931d` applies each entry's range and
decoding opcode to that effective value. See the disassembly around
[$92c5](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L2550) and the
parameter tables at
[$9607](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L2688).

## 4. Canonical tube, presentation owner, and palette

**ROM-BACKED / PROJECT ARCHITECTURE**

- Level 23 maps to canonical **Shape 7**, ROM shape row **6**, and Board **6**.
- The canonical production presentation owner is displayed **Level 7**.
- The repeated pair is **Level 7 / Level 23**.
- Palette/cycle index is **1** (the second 16-level palette cycle); HUD and
  semantic colors may follow that cycle.
- Level 23 inherits Level 7's canonical definition and shape-keyed production
  presentation. It must not acquire independent geometry, X/Y placement,
  scale, perspective/projection, calibration, or local compensation.
- The project-wide production repeated-shape safeguard dynamically covers
  repeated canonical shapes and compares effective renderer output; adding
  Level 23 to production should therefore enroll Level 7/23 automatically.
  Palette/HUD differences remain separate from this geometry invariant.

The mapping follows `((23 - 1) & 15) = 6` through
[RomTubeMappingCatalog](../../src/Tempest.Game/Levels/RomPresentationMetadata.cs#L58)
and the cycle palette calculation in the same file. The durable new-level
policy requires canonical ownership and effective-output equivalence rather
than a per-level presentation exception.

## 5. Enemy Composition Verification

### ROM indices and active consumers

Effective level `$17` is the input to the table records for:

- ordinary supply `wave_enemies` (`9607_4f`);
- physical envelope `max_enm` (`9607_4b`);
- species bounds `min/max_flippers`, `tankers`, `spikers`, `pulsars`, and
  `fuzzballs` (`9607_13` through `9607_37`);
- Tanker cargo entries (`9607_43`, `9607_47`);
- starting Spike payload (`9607_53`);
- selector inputs and consumer `$99a5-$9b07`.

The data and pointer table are at
[the ROM parameter tables](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L2688).
The active selection and cargo consumer is at
[$99a5](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L3335).

### Supply and physical envelope

- **Ordinary original supply: 26** (`$1A`). The `$11-$1A` record in
  `9607_4f` starts at `$14` and increments by one per effective level; at
  `$17`, `$14 + 6 = $1A`. This is ordinary original supply, not a live actor
  tuple and not Tanker cargo.
- **Physical enemy-record envelope: 7.** `max_enm` is raw `$06`; the selector
  and record loops address indices zero through six (`max_enm + 1`).
  Ordinary supply, active actors, Eggs/reserve, and cargo identities remain
  distinct counts.

Confidence: **HIGH** for both values.

### Species eligibility and ROM minimum/maximum semantics

| Species | ROM minimum | ROM maximum | Effective Level 23 interpretation |
|---|---:|---:|---|
| Flipper | 0 | 4 | Not selected as an ordinary original while its minimum is zero; max remains relevant to availability/cargo accounting. |
| Tanker | 1 | 1 | One required active Tanker; no additional ordinary Tanker above the cap. |
| Spiker | 1 | 2 | One required; a second may be selected while available. |
| Pulsar | 2 | 2 | Two required; no additional ordinary Pulsar above the cap. |
| Fuseball (ROM Fuzzball) | 1 | 1 | One required; no additional ordinary Fuseball above the cap. |

These are live-selector minima and maxima/availability constraints, **not
final whole-wave species totals**. `$99a5-$9a3e` computes availability from
the per-type maxima and current counts, then attempts unsatisfied minima.
After minima, the selector's zero-minimum checks skip ordinary Flippers;
`$9a61-$9a82` only scans types with a nonzero minimum and availability. The
ordinary Flipper dispatcher exists but is not reached for Level 23's
zero-minimum Flippers. The current C# configuration has an equivalent
`AllowsOrdinaryFlipperSelection` seam, and the Level 20 selector demonstrates
the corresponding ordinary-Flipper exclusion. Level 23's selector must
likewise exclude ordinary Flippers without disabling Flipper cargo.

### Cargo, identity sources, and randomness

The Level 23 effective input `$17` lies in the `$01-$20` range of both
Tanker-load records:

```text
tanker_load[0] = $01  (common initialization)
tanker_load[1] = $01  (common initialization)
tanker_load[2] = $01  (9607_43 at effective $17)
tanker_load[3] = $01  (9607_47 at effective $17)
```

Therefore the Level 23 cargo vector is **`[$01,$01,$01,$01]`**. Established
group semantics resolve `$01` to **two Flippers**. A Tanker selects one of the
four entries; all four are identical, so selection is random but the resulting
group is fixed. Level 23 does **not** select `$02` (Pulsars), `$03`
(Fuseballs), or another cargo type. The existing two-Flipper Tanker cargo
representation is sufficient; no generic cargo-type extension is required.

Ordinary originals come from the 26-identity supply and the selector. Cargo
identities are Tanker-owned and do not consume ordinary supply. Released
cargo, Egg/reserve admission, and any accepted conversion/reconstruction
identities remain separate from original supply; no new Level 23 identity
source or lifecycle was established.

The selector first satisfies available unmet minima. When minima are met, its
Spiker/Tanker special choice depends on the shortest Spike height; otherwise
the remaining scan begins at a POKEY2 random offset and iterates eligible
types. The Tanker-load index uses POKEY1 randomness. This permits variable
admission/order while leaving Level 23 cargo-group identity fixed.

**Composition classification: MIXED FIXED/VARIABLE COMPOSITION.** Minimum
species requirements are fixed; selection within the Spiker range and
ordinary admission/order are variable. This does not claim an exact final
whole-wave species tuple. Flippers' nonzero maximum does not make them
ordinary-selectable when their minimum is zero.

### C# representability and confidence

- Ordinary species, bounds, and the zero-minimum Flipper exclusion can be
  represented by the existing species-selection/configuration architecture.
- `$01` cargo is already represented by two Flipper identities.
- Existing Egg, ledger, cargo ownership, conversions, and deterministic random
  infrastructure are reused; no actor lifecycle change is implied.
- Fresh random scan/order and exact full-wave outcomes are not enumerated and
  are not required for safe configuration.

| Species | Eligibility confidence | Minimum confidence | Maximum confidence | C# semantic confidence |
|---|---|---|---|---|
| Flipper | HIGH — ordinary selector excludes at min 0; Tanker cargo is eligible. | HIGH | HIGH | HIGH — existing cargo identity and selector-exclusion seams. |
| Tanker | HIGH | HIGH | HIGH | HIGH — existing Tanker actor and cargo accounting. |
| Spiker | HIGH | HIGH | HIGH | HIGH — existing shared Spiker actor. |
| Pulsar | HIGH | HIGH | HIGH | HIGH — existing shared Pulsar actor. |
| Fuseball | HIGH | HIGH | HIGH | MEDIUM — actor is represented, but raw movement flag/probability are not consumed; exact ROM equivalence for those fields is unestablished. |

| Other field | Confidence | Basis / unresolved detail |
|---|---|---|
| Ordinary supply | HIGH | Direct decoded `wave_enemies` row. |
| Physical envelope | HIGH | `max_enm=$06`, plus-one record indexing. |
| Minimum/maximum semantics | HIGH | Consumer uses active counts for minima and availability; not whole-wave totals. |
| Cargo group and identity | HIGH | Both active Level 23 cargo records resolve to `$01`; established semantics give two Flippers. |
| Other identity sources | HIGH for separation | Existing architecture separates originals, Egg/reserve, cargo, and conversions; no new source found. |
| Remaining selection/randomness | HIGH for constraints and sources; MEDIUM for exact weighting/order | POKEY2 scan start and POKEY1 cargo entry are visible; exhaustive wave enumeration is intentionally not performed. |
| Fixed/variable result | HIGH | Mandatory minima plus variation within live bounds; no static whole-wave tuple claimed. |

**Enemy Composition Verification: PARTIALLY VERIFIED - NON-BLOCKING**

## 6. Existing actor configuration

Only Level 23 table selections are recorded here. Accepted actor fundamentals
are reused, not reconstructed.

| Actor/configuration | Level 23 selection | Existing architecture / confidence |
|---|---|---|
| Ordinary Flipper | Table byte `$24`; ordinary Flipper admission is excluded by minimum zero. | The existing `Repeating24` route is represented (`Level11Repeating24` / `Level16Repeating24`). Do not enable an ordinary Flipper path merely because the table contains `$24`. Tanker cargo follows the accepted cargo route, not a new Flipper lifecycle. |
| Flipper/Tanker speed | Medium/default raw `$9D` from the `$11-$19` range in `9607_67`; `$AF - 6*3 = $9D`. ROM `crack_speed` yields signed `$FC.E8`, magnitude **3.09375**. | `$9D` is the independently derived medium input. `$A9` (easy) and `$91` (hard) follow the ROM difficulty adjustments; hard also affects other settings. Host movement remains a PROJECT TRANSLATION and needs later manual acceptance. |
| Tanker | Eligible 1-1; uses the shared Flipper/Tanker speed input; cargo group `$01` (two Flippers). | Existing Tanker actor and cargo accounting represent it. |
| Spiker | Eligible 1-2; raw speed `$D0` from the `$15-$20` range in `9607_5f`. | Matches the existing Level 21 raw selection and its accepted shared C# host-speed translation. No distinct Spiker lifecycle is indicated. |
| Pulsar | Eligible 2-2; threshold `$A0`, pulse beat `$04`, flip rate `$14`; medium/default firing disabled. | Existing Pulsar parameter seam applies; use its accepted movement configuration, with deep-side movement derived from the Level 23 Flipper/Tanker speed mapping. No new Pulsar behavior is established. |
| Fuseball | Eligible 1-1; movement flag `$00` (parity-selected from `9607_6b` at `$17`) and movement probability `$C0` (`9607_6f`). ROM common initialization derives Fuseball speed from twice the Flipper speed. | Existing Fuseball actor is reusable. The current actor does not consume these raw flag/probability fields directly; the flag's Level 23 observable meaning is not independently established here and is not promoted to a new behavior class. |

`$24` is an already represented semantic program selection, so no P-code
reconstruction was performed. Cargo-group `$02`/`$03` support is not relevant:
Level 23 selects only `$01`.

### Firing

- Medium/default shot holdoff: raw `$14` (`9607_0b`, effective range
  `$15-$40`); existing C# translation uses **20 ticks**.
- Enemy-shot maximum field: raw `$02` (`9607_0f`, effective range
  `$0A-$40`); the accepted C# last-slot convention yields **three** active
  slots.
- Enemy-shot speed: raw `$C0` (`9607_63`); existing host translation is **+3
  depth units/tick**.
- Medium/default Pulsar fire field is `$00`; the table only selects `$40`
  beginning at effective `$3C`. The ROM hard-difficulty initializer ORs
  `$40` into Pulsar firing; this investigation's selected configuration is
  medium/default.
- Tanker and other species use existing shared firing policy; no new firing
  lifecycle is established.

Confidence is **HIGH** for raw table selections and **MEDIUM** for existing
host translations and unenumerated random firing order.

## 7. Eggs and starting hazards

### Egg/admission configuration

No Level-23-specific Egg table or distinct admission rule was found. Reuse the
accepted shared configuration: four initial active Eggs, maximum four active,
maximum two approaching, 50-tick reserve release and hatch-selection
intervals, lanes 0-15, and direction sequence `+1,-1`. These are existing
project/architecture values, not newly claimed Level 23 ROM measurements.
Confidence: **HIGH** for representability; no new Egg behavior is inferred.

### Starting Spikes

- `wave_spikeht` cycle-local position 7 selects raw **`$D0`**.
- The shared setup applies the starting value to all 16 lanes; Spikes are
  hazard/lane state, not enemy records.
- Existing C# PROJECT TRANSLATION:
  `(0xF0 - 0xD0) * Level.Depth / 224 = 57.142857` host units.
- Confidence: **HIGH** for ROM raw payload; **HIGH** for the selected shared
  C# conversion formula, not for literal ROM/host spatial equivalence.

## 8. Progression, direct startup, and terminal boundary

Current production remains terminal at Level 22; Level 23 is unsupported and
unreachable. A future bounded Level 23 implementation requires:

- natural `Level 22 -> ExitZoom -> Level 23 Approach -> Level 23 Playing`;
- accepted direct startup through the existing CLI forms;
- Level 23 terminal for that implementation milestone;
- Level 24 and later unsupported;
- Levels 1-22 frozen;
- deterministic record/playback support using the existing seeded simulation
  and configuration identity.

No recording format or fundamental transition redesign is indicated.

## 9. Evidence conflicts, confidence, and unresolved items

The Level 23 values above come from the ROM's active `$17` table lookup, not
from Level 22 constants. This fresh lookup exposes a material discrepancy in
the accepted Level 22 closeout values: for effective `$16`, the same ROM
records resolve Flipper/Tanker speed to `$A0` before difficulty adjustment and
Spiker speed to `$D0`; the accepted Level 22 closeout records `$94` and `$D8`
as its raw values. `$94` is consistent with the ROM hard adjustment of base
`$A0`, not the medium/default row. This investigation does not reopen, alter,
or reinterpret frozen Level 22 behavior; the discrepancy is preserved for a
separately authorized reconciliation if required.

For Level 23, the medium raw speed `$9D` and ROM signed conversion are
independently established. The exact accepted host movement feel still
requires post-implementation manual acceptance. The Fuseball flag `$00` is a
ROM-backed parameter, but its semantic/observable effect is not established
by this configuration-focused investigation; no distinct lifecycle is
inferred from the value alone.

### Implementation-readiness classifications

- **BLOCKING:** None.
- **PARTIAL — NON-BLOCKING:** Fine random weighting/order; project host-speed
  acceptance; Fuseball raw-flag behavioral equivalence; the frozen Level 22
  raw-speed discrepancy noted above.
- **NO LONGER RELEVANT:** `$02`/`$03` Tanker cargo or a generic cargo-type
  extension; independent presentation calibration; re-investigating accepted
  actor, collision, death, ledger, Egg, completion, or transition
  fundamentals.

## 10. Workflow convergence assessment

- **Actual implementation blockers found:** None.
- **Accepted actor fundamentals reused:** Yes; no fundamental was
  re-investigated.
- **Enemy Composition Verification completed:** Yes —
  **PARTIALLY VERIFIED - NON-BLOCKING**; core supply, eligibility, bounds,
  selector semantics, cargo, and identity accounting are established. Exact
  Fuseball raw-flag equivalence is not claimed.
- **Tanker cargo resolved using established semantics:** Yes; `$01` selects a
  homogeneous pair of Flippers.
- **Repeated-shape presentation resolved automatically:** Yes; Level 7 owns
  Shape 7 and the generic actual-production renderer safeguard covers the
  Level 7/23 pair.
- **ROM tracing remained configuration-focused:** Yes; active Level 23
  parameter rows and the selector/cargo consumers only.
- **Another investigation genuinely required:** No. Do not spawn one
  automatically.
- **Manual acceptance:** Still required after any future implementation; not
  performed as part of this read-only investigation.

**READY FOR BOUNDED LEVEL 23 IMPLEMENTATION**

**LEVEL 23 WORKFLOW CONVERGING**
