# Level 22 Tanker Cargo Encoding Investigation 1

Date: 2026-11-29

## 1. Executive Summary

**CARGO BLOCKER NARROWED — INVESTIGATION 2 JUSTIFIED**

ROM cargo value `$03` is a **Fuzzball cargo-group code** (the C# family is
named Fuseball), not actor type ID 3. When selected, the Tanker splits into
two matching Fuzzballs. The ROM consumer maps `$01` to two Flippers and `$02`
to two Pulsars by the same group-to-actor conversion. The split path does not
select the two cargo identities independently.

There is a direct conflict in the Level 22 source evidence. The immediately
preceding investigation reports the Level 22 vector as
`[$01, $01, $03, $03]`. But the disassembly's active level-table loader and
the documented level ranges in the two cargo tables do not yield that vector
at effective Level 22 `$16`: both table outputs are `$01`, which together
with the two initialized entries produces `[$01, $01, $01, $01]`. The two
tables' `$03` ranges do not overlap at any effective level. This investigation
does not silently replace the preceding report's vector; a bounded source
revision/table-input check is needed before closing the exact Level 22 result.

If the active table ranges and effective-level input are confirmed, normal
Level 22 Tankers release two Flippers, consistent with Neal's repeated MAME
observation. If the reported vector is confirmed instead, an eligible
`$03` selection releases two Fuseballs, and `$01` releases two Flippers.

## 2. Scope and Starting State

- Investigation count: **1 of 3 maximum**
- Scope: decode Tanker cargo value semantics and the active Level 22 cargo
  table consumer only.
- No gameplay fundamentals were reopened.
- No production, tests, recordings, profile, or durable behavior documentation
  were modified. No staging, commit, or push was performed.
- Starting branch: `master`; HEAD: `fe55b22be5558b7c91785703c8f9e42ca147f955`.
- Pre-existing untracked paths observed and left untouched:
  - `AI-Logs/Prompts/2026-11-29-fresh-level22-rom-configuration-investigation-prompt.md`
  - `AI-Logs/Reports/2026-11-29-fresh-level22-rom-configuration-investigation-report.md`
  - `Reference/arcade/MBUCOD.V05.txt`

## 3. Evidence and Findings

### 3.1 Reported raw Level 22 cargo vector

The preceding report states:

```text
tanker_load = [$01, $01, $03, $03]
```

This value is retained here as the **reported prior result**, not as a value
independently confirmed by the active table application traced below.

### 3.2 Cargo table layout and selection

**ROM-BACKED — HIGH confidence**

- `tanker_load` is a four-byte vector (`tanker_load` at `$0149` through
  `$014c`).
- During level setup, `$92c5-$92d4` derives the effective level as
  `curlevel + 1`; the level-table interpreter then writes per-level values.
- The setup code at `$93d7-$93dc` initializes `tanker_load[0]` and
  `tanker_load[1]` to `$01`.
- The level table pointer pairs at `$9647-$964d` direct the `$9607_43` table
  to `tanker_load+2` and `$9607_47` to `tanker_load+3`.
- The selection at `$9abb-$9aec` chooses one starting slot from
  `pokey1_rand & $03`. It scans backward, wrapping from slot 0 to slot 3,
  for at most four attempts, and accepts the first cargo group whose
  corresponding availability is nonzero.
- The selected byte is used once for the Tanker. The selector does not read
  one independent cargo type per child or use a cargo ordinal. Availability
  can skip a table entry, so the four bytes are a randomized start/fallback
  list, not four guaranteed independent cargo releases.
- No difficulty-based cargo-code transform appears in this loader/selector
  path. Default difficulty can affect other level parameters, but does not
  change the selected cargo group's low bits here.

### 3.3 `$03` transformation to final actor identity

**ROM-BACKED — HIGH confidence**

The path from table code to released actor is:

```text
raw tanker_load value $03
→ selector preserves low bits and ORs in $40
→ Tanker contents byte $028a = $43
→ split handler at $a09d masks with $03, recovering 3
→ subtract 1, producing 2; value 2 is remapped to actor type 4
→ actor type 4 is the ROM Fuzzball
→ the same actor type is used for both split children
```

The data comment for enemy state `$028a` says its low two bits mean:
`$01` split into two Flippers, `$02` into two Pulsars, `$03` into two
Fuzzballs. The split handler at `$a09d-$a0f3` computes the child type once,
creates one child, advances the lane by two, then creates the second child
using that same type. The low two bits are not themselves a generic enemy
type ID.

Corresponding mappings:

| Raw cargo code | Cargo-group meaning | ROM actor type |
|---|---|---:|
| `$01` | two Flippers | 0 |
| `$02` | two Pulsars | 1 |
| `$03` | two Fuzzballs | 4 |

Thus `$03` does not mean Spiker merely because its numeric value resembles a
species index. The special translation to actor type 4 is explicit in the
split handler.

### 3.4 Level-table conflict

**ROM-BACKED — HIGH confidence for the table bytes and loader; UNRESOLVED
conflict with the prior report**

The local disassembly lists:

```text
$9607_43, tanker_load+2:
  02 01 20 01
  02 21 28 03
  02 29 63 02

$9607_47, tanker_load+3:
  02 01 30 01
  02 31 63 03
```

The level-table interpreter at `$92c5-$9326` compares the same effective
level against each row's inclusive lower and upper bounds. At the prior
report's stated effective Level 22 value `$16`, both outputs are `$01`:
`$16` falls within `$01-$20` for `tanker_load+2` and `$01-$30` for
`tanker_load+3`. Therefore the active source tables imply:

```text
tanker_load at effective $16 = [$01, $01, $01, $01]
```

Further, `$03` is assigned to `tanker_load+2` only for `$21-$28`, and to
`tanker_load+3` only for `$31-$63`; those ranges do not overlap. On these
table rows, no single effective level can produce both third and fourth
entries as `$03`. This conflicts with the preceding report's asserted Level
22 vector and needs a narrow source/revision/input reconciliation.

The table still demonstrates stable cargo-code semantics across later
parameter rows: it supplies `$01`, `$02`, and `$03` at different level
ranges, while the same consumer maps each code through the same low-bit
split rule. This is not a full later-level configuration investigation.

### 3.5 Homogeneous versus mixed pairs

**ROM-BACKED — HIGH confidence**

The ROM selects a single cargo-group value per Tanker and passes the derived
actor type to both child-creation operations. A Tanker therefore releases a
homogeneous pair; mixed Flipper/Pulsar/Fuzzball children from one Tanker are
not produced by this path. Separate Tankers may select different groups if
their selected groups are available.

### 3.6 Level 22 cargo conclusion

**UNRESOLVED because the raw vector and active table application conflict**

- If the prior report's vector `[$01, $01, $03, $03]` is confirmed, each
  Tanker selects one group from Flipper/Fuzzball alternatives, subject to the
  availability scan. A selected `$01` Tanker releases two Flippers; a
  selected `$03` Tanker releases two Fuzzballs. This is not a mixed pair.
- If the source rows are applied to effective Level 22 `$16` as written, the
  vector is all `$01`, and a normal Level 22 Tanker releases two Flippers.
- The latter source-derived result aligns with the MAME observation below,
  but that alignment does not resolve the ROM source conflict.

### 3.7 ARCADE/MAME-OBSERVED LEVEL 22 CARGO EVIDENCE

Neal's repeated Level 22 MAME play strongly suggests Tankers release
Flippers only. Neal has not observed Tankers releasing Pulsars or Fuseballs.
This is kept as **ARCADE/MAME-OBSERVED**, not ROM-backed. Neal's broader
memory that later Tankers may carry homogeneous Flipper, Pulsar, or Fuseball
pairs, with mixed pairs doubtful, is also observation/memory rather than ROM
evidence.

The observed Level 22 Flipper-only behavior agrees with an all-`$01` vector
but conflicts with the potential Fuseball selections in the prior report's
`[$01, $01, $03, $03]` vector. It does not justify discarding either
evidence stream.

### 3.8 Existing C# representability

**HIGH confidence**

The existing C# Tanker cargo route represents two Flipper children:
`Tanker.CarriedFlipperCount` is fixed at two,
`ReleaseFlipperCargo` produces two spawn records, and `TempestGame` creates
each child through `Flipper.CreateTankerCargo`. It has no cargo-family value
for selecting Pulsars or Fuseballs and cannot represent mixed cargo.

If a later bounded implementation confirms `$03` is active for Level 22, the
smallest future requirement is a cargo-group/actor-family discriminator that
preserves the shared Tanker lifecycle and creates the corresponding pair of
existing actor families. No Tanker redesign is implied.

## 4. Confidence Summary

| Finding | Evidence class | Confidence |
|---|---|---|
| `$01` means Flipper cargo group | ROM-BACKED | HIGH |
| `$03` means Fuzzball/Fuseball cargo group | ROM-BACKED | HIGH |
| One selected group creates two matching actors | ROM-BACKED | HIGH |
| Mixed pair from one Tanker is impossible in this path | ROM-BACKED | HIGH |
| Prior Level 22 vector is `[$01,$01,$03,$03]` | Prior investigation result | UNRESOLVED against active loader |
| Active table application at effective `$16` yields all `$01` | ROM-BACKED disassembly | HIGH, pending source/revision reconciliation |
| Neal observed Level 22 Flippers only | ARCADE/MAME-OBSERVED | HIGH as reported observation; not ROM evidence |
| Existing C# supports only Flipper Tanker cargo | Current C# architecture | HIGH |

## 5. Material-Progress Assessment

This investigation materially decoded `$03` and established homogeneous-pair
selection. It also exposed a direct contradiction that prevents choosing
between the prior report's possible Fuseball cargo and the active
table-derived all-Flipper cargo without reconciling the exact table input or
ROM source revision.

### CARGO BLOCKER NARROWED — INVESTIGATION 2 JUSTIFIED

Investigation count used: **1 of 3**

Remaining bounded question: **Do the local rev. 2 ROM bytes and the active
`$92c5-$9326` table-loader inputs confirm the prior report's Level 22 vector,
or do they confirm `[$01,$01,$01,$01]` from `$9607_43` and `$9607_47`?**

Expected evidence source: **A bounded read-only verification of only the
relevant local ROM bytes at the cargo-table records and the effective-level
input, cross-checked against `Reference/arcade/Tempest Rom Source code.md`.
No broad level-configuration or Tanker-fundamentals trace is needed.**

This follow-up is justified because the conflict directly determines the
Level 22 actor family and therefore blocks exact implementation. It is not
recommended merely to resolve adjacent table details.

## 6. Validation and Remaining Acceptance

- Read-only source trace completed across table setup, cargo selection,
  Tanker contents storage, availability lookup, and split actor creation.
- Cross-checks included the ROM's `$028a` contents comment, per-level cargo
  table rows, and current C# Flipper-only construction path.
- No build or automated tests were run; this investigation changed no runtime
  code.
- No new MAME session or manual gameplay acceptance was performed.
- Investigation 2, if authorized, should perform only the bounded source/
  revision reconciliation stated above.
