# Fresh Level 20 Firing-Parameter Closure and Investigation-Convergence Check

Date: 2026-11-29

Status: **BLOCKER CLOSED — READY FOR FRESH LEVEL 20 IMPLEMENTATION**

## Result

The medium/default Level 20 firing configuration is closed from the local ROM
tables and their direct consumers. No new firing mechanism or Level 20-only
behavior is indicated. The existing generic C# enemy-bullet path can represent
the configuration; its fixed `+3` host-depth/tick movement remains the current
project translation, not an assertion that it exactly equals the ROM increment.

## Level 20 medium firing

Displayed Level 20 loads effective ROM parameter level `$14` (decimal 20).
Medium/default leaves the base shot-slot value unchanged.

```text
Level 20 medium firing

shot holdoff:  raw $17 -> 23 C# ticks (existing raw-holdoff translation)
shot capacity: raw $02 last-slot index -> 3 simultaneous shots
shot speed:    raw $66 -> ROM increment $0330 (Q8.8); existing C# path is +3
               host-depth units/tick

Flipper firing: enabled ($40 flag; ordinary originals are not selectable)
Tanker firing:  enabled ($40 firing-enable bit)
Spiker firing:  enabled ($40 flag)
Pulsar firing:  disabled ($00 at effective level $14, medium/default)
Fuseball firing: ineligible ($00; species not selectable)
```

| Parameter | ROM evidence and effective index | Raw value | Existing C# semantic / confidence |
|---|---|---:|---|
| shot holdoff | `9607_0b`: opcode `$08`, levels `$01-$14`, start `$50`, step `$FD` (-3); effective index `$14`: `$50 + 19 * -3` | `$17` (23) | Shared post-shot delay; 23 C# simulation ticks under the existing raw-holdoff translation (**MEDIUM**, ROM value **HIGH**). |
| shot capacity | `9607_0f` exact values for levels 1-9, then `$9413` opcode `$02` constant `$02` for levels `$0A-$40`; effective index `$14`. `enm_shotmax` is the last slot index. | `$02` last-slot index | Inclusive slots 0-2 = **3 simultaneous shots**; `MaximumActiveEnemyShots = 3` (**HIGH**). |
| shot speed | `9607_63` adds `$C0` to `spd_flipper_lsb`; `9607_67` gives `$A6` at effective level `$14` (levels `$11-$19`, start `$AF`, step `$FD`). `$C0 + $A6` wraps to `$66`; `crack_speed` at `$93e0` shifts the byte left three places. | `$66`; cracked word `$0330` | ROM increment is **3.1875 ROM along-units/tick** in the 16-bit fractional coordinate. Current C# `EnemyBullet.Advance` is fixed at **+3 host-depth units/tick**; retain that accepted generic translation unless a separate authorized fidelity task changes it (**ROM arithmetic HIGH; host mapping MEDIUM**). |

| Eligibility | Effective index / ROM evidence | Raw flag/value | Existing C# semantic / confidence |
|---|---|---:|---|
| Flipper firing | Level `$14`; `$9b02` and common enemy-shot test `$40` (`$a2b6-$a2c2`). | `$40` | Enabled. Ordinary originals are not directly selectable; legitimate visible cargo Flippers use the existing Flipper firing path and shared holdoff/capacity (**HIGH**). |
| Tanker firing | Level `$14`; Tanker initialization sets the `$40` firing-enable bit (`$9abb-$9af1`); common shot path tests it. | `$40` mask | Enabled for eligible Level 20 Tankers (**HIGH**). |
| Spiker firing | Level `$14`; `$9b05` and common shot test. | `$40` | Enabled (**HIGH**). |
| Pulsar firing | Effective level `$14` is outside `9607_03`'s `$3c-$63` range; `$9b03` is ORed with `pulsar_fire`. | `$00` | Disabled for medium/default; hard-mode override is not part of this result (**HIGH**). |
| Fuseball firing | Level `$14`; established species eligibility is zero/ineligible; `$9b06`. | `$00` | Ineligible (**HIGH**). |

The common ROM consumer confirms the configuration is live: `$a2d6` indexes
the last available shot slot; after a shot is recorded, `$a2f0-$a2f3` reloads
the shared `shot_holdoff`; `$a1c0-$a1cd` advances enemy shots using the cracked
speed word. The firing eligibility check is the actor `$40` flag. No additional
Level-20-only firing parameter is required beyond holdoff, last-slot index,
shot speed, and the existing species flag gates.

## Blocker closure and remaining-Level-20 inventory

The immediate report listed **4** readiness blockers. After applying the
accepted architecture and the scope/eligibility premises of this task, **0
blocking items remain for configuring and implementing the accepted Level 20
architecture**. One movement detail remains explicitly non-blocking and
outside this firing task.

1. **Exact ordinary-Flipper P-code/remaining-selection semantics —
   NO LONGER RELEVANT** to this configuration: the task establishes ordinary
   original Flippers are not directly selectable. Legitimate visible cargo
   Flippers use the existing shared firing architecture; their movement and
   identity are accepted/out of scope.
2. **Exact Level 20 firing/shot and Flipper movement parameters —
   PARTIAL — NON-BLOCKING**: holdoff, slot limit, speed, and firing eligibility
   are closed above. The adjacent Flipper movement parameter is not needed to
   configure firing and is not reopened here. The excluded `$9b07` cargo
   branch remains untraced; it does not change the generic firing parameters.
3. **Bounded 23-identity live completion/re-entry trace —
   NO LONGER RELEVANT**: identity, ledger, reconstruction, and completion are
   accepted architecture for this task and do not determine the firing
   configuration.
4. **Spiker post-hop persistence/re-entry projection —
   NO LONGER RELEVANT**: Spiker lifecycle behavior is accepted architecture
   and is not a prerequisite for the firing configuration.

The firing portion of blocker 2 is closed. No genuinely new implementation
blocker was created. The remaining excluded movement detail is not an
implementation dependency for the accepted firing system.

## Diminishing-returns assessment

1. Implementation blockers before this investigation: **4**, as listed by the
   immediate report.
2. Blocking items afterward: **0** for the accepted Level 20 implementation
   scope; one listed item is partial but non-blocking.
3. Did this task close at least one blocker? **Yes** — the firing-parameter
   portion of blocker 2 is now table- and consumer-verified.
4. Did it create a genuinely new implementation blocker? **No**.
5. Are remaining blockers independent, or does each investigation expose
   more? **No blocking dependencies remain.** The one residual movement
   detail is explicitly outside this firing scope and is not a reason to start
   another investigation.
6. Is further ROM tracing converging toward implementation readiness?
   **Yes.** This bounded table/consumer trace produced all required firing
   values without reconstructing the full firing routine or opening the
   excluded cargo branch.

**Recommendation:** `READY FOR FRESH LEVEL 20 IMPLEMENTATION`.

**Convergence result:** `BLOCKER CLOSED`.

**INVESTIGATION PATH CONVERGING**

## Validation and disposition

- Method: bounded static trace of `Reference/arcade/Tempest Rom Source code.md`
  table ranges, Level 20 index, shared parameter loader, and direct shot
  consumers; raw-value arithmetic checked above.
- Automated tests: **NOT RUN / NOT REQUIRED**; no production code changed.
- Manual gameplay acceptance: **NOT CLAIMED**; no gameplay behavior was changed
  or manually accepted.
- Game launch: **NOT PERFORMED**.
- Changed files: this paired prompt and report only. Existing worktree changes
  were preserved; no production, tests, recordings, profile, or durable
  behavior documentation was modified.
- Staging, commit, and push: **NONE**.

TEMPEST-END-FRESH-LEVEL20-FIRING-CLOSURE-CONVERGENCE-COMPLETE
