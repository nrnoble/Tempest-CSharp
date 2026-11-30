# Level 22 Tanker Cargo Encoding Investigation 2

Date: 2026-11-29

## 1. Executive Summary

**CARGO BLOCKER CLOSED — LEVEL 22 TANKERS CARRY TWO FLIPPERS**

The actual Rev.2 ROM bytes and the active Level 22 table-loader input confirm
this vector:

```text
tanker_load[0] = $01
tanker_load[1] = $01
tanker_load[2] = $01
tanker_load[3] = $01
```

The earlier `[$01,$01,$03,$03]` result is rejected as **WRONG TABLE RANGE**.
The earlier result did not apply `$9607_43` and `$9607_47` at effective level
`$16`; it instead conflated later `$03` ranges with Level 22.

## 2. Starting State and Scope

- Investigation count: **2 of 3**
- Starting branch: `master`
- HEAD: `fe55b22be5558b7c91785703c8f9e42ca147f955`
- Read-only starting worktree had existing untracked AI-Log and ROM-disassembly
  support files; no tracked changes were made.
- Investigation 1 was used as immediate authority.
- No Tanker behavior, cargo lifecycle, Flipper/Pulsar/Fuzzball implementation,
  reconstruction, collision, or gameplay-fundamentals trace was performed.
- No production, tests, recordings, profile, ROM/reference files, or durable
  documentation were modified. No staging, commit, or push occurred.

## 3. Effective-Level Verification

For the ROM's zero-based level index:

```text
Displayed Level 22 -> curlevel $15
curlevel $15 -> loader effective level $16
```

The disassembly shows the level setup writing `p1_level`/`curlevel`, then
level setup calls `$92c5`. At `$92c5-$92d4`, the loader copies `curlevel` to
`$2b` and increments `$2b`:

```text
lda curlevel
sta $2b
inc $2b
```

Therefore the cargo-table consumer's active input is exactly `$16`, not an
unrelated override or another value.

## 4. Actual Rev.2 ROM Cargo-Table Bytes

The relevant bytes are in Rev.2 ROM file
`Reference/arcade/roms.rev2/136002-113.d1`. The file offset to CPU-address
mapping used by the disassembly is:

```text
file offset $0475 -> CPU $9475
file offset $0481 -> CPU $9481
```

### `9607_43`, `tanker_load+2`

CPU/byte range:

```text
$9475-$9478 = 02 01 20 01
$9479-$947C = 02 21 28 03
$947D-$9480 = 02 29 63 02
```

Record interpretation:

| Level range | Cargo result |
|---|---|
| `$01-$20` | `$01` |
| `$21-$28` | `$03` |
| `$29-$63` | `$02` |

At effective level `$16`, the first range matches and the record result is
`$01`.

### `9607_47`, `tanker_load+3`

CPU/byte range:

```text
$9481-$9484 = 02 01 30 01
$9485-$9488 = 02 31 63 03
```

Record interpretation:

| Level range | Cargo result |
|---|---|
| `$01-$30` | `$01` |
| `$31-$63` | `$03` |

At effective level `$16`, the first range matches and the record result is
`$01`.

## 5. Level 22 Cargo Result

Initialization supplies `$01` for entries 0 and 1:

```text
tanker_load[0] = $01
tanker_load[1] = $01
```

The two verified table records supply `$01` for entries 2 and 3:

```text
tanker_load[2] = $01
tanker_load[3] = $01
```

Final ROM-backed result:

```text
tanker_load = [$01,$01,$01,$01]
```

Each `$01` is the two-Flipper cargo code established by Investigation 1.

## 6. Prior-Result Discrepancy

| Item | Result |
|---|---|
| Prior result | `[$01,$01,$03,$03]` |
| Investigation-1 source result | `[$01,$01,$01,$01]` |
| Effective Level 22 input | `$16` |
| Actual table result | All `$01` |
| Classification | **WRONG TABLE RANGE** |

The earlier result came from reading later `$03` ranges as though they applied
to effective level `$16`. Specifically, `$9607_43` assigns `$03` only to
`$21-$28`, and `$9607_47` assigns `$03` only to `$31-$63`; neither range
contains `$16`. The actual effective-level input was `$16`, so the earlier
effective-level mapping was not wrong and the ROM revision is not
contradictory.

## 7. MAME Corroboration

Neal's repeated Level 22 MAME observation that Tankers appeared to release only
Flippers is corroborating evidence. It was not used to choose the ROM result;
the ROM bytes and effective-level lookup independently establish all-`$01`
cargo.

## 8. Enemy Composition Verification

`Enemy Composition Verification:` **VERIFIED**

For Level 22, the resolved Tanker cargo vector contains only two-Flipper cargo
codes. No other cargo family is active by this table result.

## 9. Progress Assessment

Investigation count used: **2 of 3**

- **Blocker before:** exact Level 22 cargo vector unresolved.
- **Evidence obtained:** effective level `$16`; exact Rev.2 bytes for
  `$9607_43` and `$9607_47`; disassembly ranges; prior-result classification.
- **Blocker after:** closed.
- **Another investigation necessary:** no.

**TANKER CARGO INVESTIGATION COMPLETE**
