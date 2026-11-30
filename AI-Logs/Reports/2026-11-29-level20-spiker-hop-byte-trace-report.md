# Level 20 Spiker-Hop Persistent-State Byte-Level ROM Trace

Date: 2026-11-29

Status: **READY FOR BOUNDED LEVEL 20 INSTANT-SPIKER CORRECTION**

## 1. Executive summary

The local Rev. 2 disassembly proves the five transition semantics:

- `$F2` itself does not directly write a source-lane Spike tip. The source tip
  is finalized by the preceding normal `eact_0e` tip comparison: if the actor
  coordinate is below the persistent tip, the tip becomes the actor coordinate;
  otherwise the tip is preserved.
- `spiker_hop` does not modify a destination tip and does not seed a zero tip.
  It chooses a lane from the persistent values, stores that lane in
  `enemy_seg,x`, and stores `selected lane + 1` modulo $10 in `$02cc,x`.
- A zero destination is seeded with `$F1` in `eact_0e` on the first subsequent
  update. In the concrete `$F0` trace, `$F1` is then immediately replaced by
  actor `$F0` because `$F0 < $F1`, so the $F1 seed is transient rather than
  persistent for that state.
- `$F0` is assigned only to `enemy_along,x`; no instruction copies it to
  `spike_ht`.
- The ROM permits near-immediate re-hop: after `$F0`, the actor only needs
  subsequent normal coordinate advancement to reach `$F2`; persistent tips do
  not gate the return to the hop branch.

## 2. Prompt preflight

- The complete substantive prompt was read before repository action.
- Exactly one valid standalone token was present:
  `TEMPEST-END-LEVEL20-SPIKER-HOP-BYTE-TRACE-COMPLETE`.
- The prompt was saved to
  `AI-Logs/Prompts/2026-11-29-level20-spiker-hop-byte-trace-prompt.md`.
- Scope remained limited to source/destination persistence, `$F1`, `$F0`, and
  re-hop semantics.
- No production, test, recording, commit, or push action is authorized or made.

## 3. Frozen known facts

The following facts from the authority reports were not reproved:

- The bug recording is deterministic.
- The first bad transition is tick 356.
- Actor speed remains $1.5$ C# units.
- Actor normal displacement is not the defect.
- State, not rendering, causes the reproduced defect.
- Repeated hops leave successive lane tips around 396 C# units.
- `$F2` is near-rim, `$F0` is actor return, and `$F1` is the zero-lane seed.
- Levels 1-19 are frozen and Level 20 is the only `RomNearRim` user.

## 4. Bounded ROM routines inspected

Only these disassembly regions were relevant:

- `eact_0e`, including normal source-lane/tip update:
  `$9fc9-$9fff`
- `$F2` near-rim branch and hop call:
  `$9ffd-$a009`
- `spiker_hop` lane selection and lane assignment:
  `$a028-$a06e`
- The first post-hop return at `$a004-$a006`.

The routine declarations for actor/lane/tip state near the top of the
disassembly were inspected only to identify memory ownership.

## 5. State-memory map

| State | Memory | Ownership | Representation |
|---|---|---|---|
| Actor lane | `enemy_seg,x` = `$02b9 + x` | Actor state | 16-way lane index |
| Actor along coordinate | `enemy_along,x` = `$02df + x` | Actor state | Unsigned ROM byte $00-$ff |
| Current lane lookup index | `Y` after `ldy enemy_seg,x` | Temporary/index | Lane index |
| Persistent Spike tip | `spike_ht,y` = `$03ac + y` | Lane state | Unsigned ROM byte |
| Hop candidate lane | `Y` in `spiker_hop` | Temporary/index | Lane index |
| Hop candidate tip | Accumulator, `spike_ht,y` | Temporary | $00 or unsigned tip |
| Maximum/selected value | `$2d` | Temporary state | Unsigned byte |
| Selected lane | `$29` | Temporary state | Lane index |
| Post-hop lane | `enemy_seg,x` | Actor state | Selected lane |
| Post-hop phase lane | `$02cc,x` | Actor state | `(selected lane + 1) & $0f` |

`$2d` and `$29` are temporary hop-selection storage, not persistent lane-tip
state. `$02cc,x` is actor-associated state.

## 6. Instruction trace

### 6.1 Normal source-lane update

At `9fc9`:

1. `ldy enemy_seg,x` loads the source lane into Y.
2. `lda spike_ht,y` loads the current persistent tip.
3. `d0 05` branches at `9fcf` only if the tip is nonzero.
4. If zero:
   - accumulator is set to `$F1`;
   - `sta spike_ht,y` writes `$F1` to the source lane.
5. `lda enemy_along,x` loads the actor coordinate.
6. `cmp spike_ht,y` compares actor - tip using 6502 unsigned compare.
   - Carry set means actor >= tip.
   - Carry clear means actor < tip.
7. `b0 08` taken only on actor >= tip: persistent tip is preserved.
8. If actor < tip: `sta spike_ht,y` replaces the persistent tip with the actor
   coordinate, and `$039a,y` receives `$80`.

This is the source-lane rule. It is a comparison/grow logic, not a special
`$F2` write.

### 6.2 Near-rim test

At `9fe6-$9fff`:

1. Actor coordinate is loaded again.
2. `$20` deep/reversal is tested first.
3. The actor coordinate is compared with `$F2` using `cmp #$f2`.
4. `bcc $a027` is taken when actor < `$F2`.
5. Actor >= `$F2` calls `spiker_hop`.

The branch is unsigned carry semantics: actor `$F2` or greater reaches the hop
path.

### 6.3 Hop and destination assignment

At `a028-a04f`:

1. `$2d` starts at `$00`.
2. The code examines lanes starting with a random lane masked to $0f.
3. For each lane:
   - nonzero tip remains in accumulator;
   - zero tip is replaced with `$FF`;
   - `cmp $2d`;
   - `bcc $a04f` skips replacement only if candidate tip < current `$2d`;
   - otherwise `$2d` becomes the candidate and `$29` becomes its lane.

The disassembly therefore selects the lane with the greatest comparison value,
with zero tips represented as `$FF` during the scan. Open-level lane $0f is
excluded under the open-level branch.

At `a059-a06e`:

- `$29` is assigned to `enemy_seg,x`.
- `(selected lane + 1) & $0f` is assigned to `$02cc,x`.
- Bit $80 is cleared in `$028a,x`.

No instruction in `spiker_hop` reads or writes `spike_ht` beyond the
selection-time read. It does not overwrite an existing destination tip or seed
a zero destination.

### 6.4 `$F0` assignment

Immediately after the hop returns:

1. `a9 f0` loads `$F0`.
2. `sta enemy_along,x` writes actor position only.
3. No `spike_ht` operand or lane-indexed write occurs.

## 7. Concrete Trace A - nonzero source, nonzero destination

Symbolic byte example:

- source lane S, source tip `$E0`;
- destination lane D, destination tip `$EF`;
- actor reaches near-rim as `$F2`.

Normal source update:

- `lda spike_ht,S` yields `$E0` before.
- tip is nonzero, so `$F1` seed is skipped.
- `lda enemy_along,x` yields `$F2`.
- `cmp #$E0`: carry set, actor >= tip.
- `b0 $9fe6` is taken; source tip remains `$E0`.

Near-rim test:

- actor `$F2` compared with `$F2`; carry set, not branch.
- `jsr spiker_hop` selects D according to the persistent-tip scan.

Hop:

- destination `$EF` is read but neither written nor altered.
- `enemy_seg,x` becomes D.
- `$02cc,x` becomes D + 1 modulo $10.

`$F0` assignment:

- `enemy_along,x` becomes `$F0`;
- `spike_ht,D` remains `$EF`.

First destination update:

- tip `$EF` is nonzero, so no `$F1` seed.
- actor `$F0` (`$F0 < $EF`? `$240 decimal` vs `$239 decimal`: actor is greater)
  is loaded and compared:
- `$F0 >= $EF`, carry set; `b0` preserves tip `$EF`.
- subsequent movement increments actor; no state prevents reaching `$F2`.

## 8. Concrete Trace B - nonzero source, zero destination

Symbolic byte example:

- source lane tip `$E0`;
- destination lane tip `$00`;
- actor is `$F2` at the hop.

Hop:

- destination is found by lane scan (zero represented as `$FF` for
  selection); no `sta spike_ht,D` is executed.
- destination tip remains `$00`.
- actor is set to `$F0`.

First destination update:

1. `ldy enemy_seg,x` loads D.
2. `lda spike_ht,D` yields `$00`.
3. `$F1` is loaded and written to `spike_ht,D`.
4. `lda enemy_along,x` yields `$F0`.
5. `cmp spike_ht,D` compares `$F0` with `$F1`.
6. `$F0 < $F1`, carry clear, so `sta spike_ht,D` replaces `$F1` with `$F0`.

Therefore `$F1` is seeded immediately on the next update, and in this concrete
timing it does not persist: it is overwritten by the actor coordinate in the
same update. Actor movement/position comparison occurs after the seed
instruction and in the same `eact_0e` update.

If an actor coordinate were >= `$F1`, the carry-set branch would preserve the
`$F1` seed instead. Thus persistence of `$F1` is coordinate-dependent.

## 9. Concrete Trace C - post-hop immediate updates

Starting with actor `$F0`:

- The next update may be zero-lane seeding or nonzero-tip comparison.
- For a nonzero destination tip `$EF`, `$F0 >= $EF` preserves the tip.
- For a zero destination, the first update writes `$F1`, then immediately
  compares actor `$F0`; because `$F0 < $F1`, writes `$F0` to the tip.
- Actor coordinate resumes the normal movement program from `$F0`.
- Subsequent updates compare actor against the persistent tip.
- If actor >= tip, tip is preserved.
- If actor < tip, tip may be overwritten with the actor coordinate.
- When actor reaches `$F2`, the normal update calls `spiker_hop` again.

No persistent tip is required to equal or exceed `$F2`, and no hop cooldown
counter is consulted by this routine. The only actors preventing another hop
are normal coordinate movement and actor/lane update state.

## 10. Source-lane conclusion

## OTHER - CONDITIONALLY UPDATED OR PRESERVED BY NORMAL COMPARISON

Supported by:

- `9fc9-$9fd3`: source tip is initialized to `$F1` if zero.
- `9fd6-$9fde`: if actor < source tip, source tip becomes the actor coordinate.
- `9fd9-$9fdc`: if actor >= source tip, the source tip is preserved.
- `$9ffd-$a001`: `$F2` is tested, but no source-lane write occurs in the hop
  branch.

The source lane has no unconditional `$F2` write or clamp. The actor comparison
is the proven source-tip rule.

## 11. Nonzero-destination conclusion

## EXISTING DESTINATION TIP MAY CONDITIONALLY CHANGE

Supported by:

- `a040-$a04d`: `spiker_hop` only reads candidate tips.
- `a059-$a06b`: hop writes actor lane and phase lane, not `spike_ht`.
- `9fcc-$9fdc`: on the next source-like normal update, the destination tip
  is preserved for actor >= tip or replaced by actor for actor < tip.

The hop itself preserves it; later normal updates may change it.

## 12. Zero-destination conclusion

## ZERO DESTINATION SEEDED $F1 ON NEXT UPDATE

The seed persists only in the coordinate-dependent case where actor >= `$F1`.
At actor `$F0`, `$F0 < $F1`, so the first update:

1. writes `$F1`;
2. then writes `$F0` over it.

The seed is transient at the `$F0` concrete state.

## 13. `$F0` conclusion

## `$F0` is an actor-only position

`a004-$a006` stores `$F0` only in `enemy_along,x`. It indirectly affects a
destination persistent tip only on the next normal update by the actor-versus-tip
comparison at `9fd6-$9fde`. No instruction directly assigns `$F0` to
`spike_ht`.

## 14. Re-hop conclusion

## IMMEDIATE/NEAR-IMMEDIATE RE-HOP IS ROM-VALID

After hop, actor `$F0` resumes normal coordinate movement. Persistent
destination-tip state is compared but, for actor >= tip, is preserved; it does
not set a cooldown or block the actor. Once actor reaches `$F2`, `9ffd-$a001`
calls `spiker_hop` again.

The ROM can produce successive hops separated only by movement ticks, and no
dedicated persistent state prevents rapid re-hop.

## 15. Current C# comparison

| Conclusion | C# result | Assessment |
|---|---|---|
| Source tip | C# sets source lane to actor height minus 4 before lane hop | MISMATCH |
| Nonzero destination | C# leaves existing tip at hop, then normal building growth may set `Height - 4` | PARTIAL |
| Zero destination | C# seeds `$F1` mapped height immediately inside hop | MISMATCH |
| `$F0` ownership | C# sets actor Height to mapped `$F0`; existing tip is untouched in hop | MATCH |
| Rapid re-hop | C# repeatedly allows hop after actor reaches `$F2` | MATCH |

## 16. First semantic mismatch

The first C# mismatch is source-lane handling at the `$F2` transition:

- C# writes `Height - 4` to the source Spike;
- ROM `eact_0e` has no `$F2` source-tip write and applies actor-versus-tip
  comparison/preservation instead.

This is distinct from the later destination and seed mismatches.

## 17. Future correction specification

The smallest future semantic correction should:

1. Stop assigning an actor-minus-4 value to the source lane solely in the
   `$F2` hop transition.
2. Preserve or update the source tip according to the proven normal actor/tip
   compare, so only actor-coordinate-less-than-tip replaces the source tip.
3. At hop, preserve a nonzero destination tip and do not write actor `$F0`
   into it.
4. For a zero destination, do not immediately create the tip at hop. On the
   next normal update, seed it from `$F1`, then apply actor-versus-tip compare;
   if actor coordinate is below `$F1`, actor `$F0` replaces the transient seed.
5. Keep `$F0` as actor-only position.
6. Do not add an artificial rapid-hop cooldown; preserve ROM-valid repeated
   movement and persistent-tip comparison.

No broad lifecycle redesign is required.

## 18. Negative-fixture regression invariant

Future correction should leave
`TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json` unchanged and test
the semantic invariant:

- source tip is not clamped or written directly at `$F2`;
- hop itself preserves an existing destination tip;
- zero destination is seeded on next normal update and may be replaced by the
  actor coordinate;
- actor height is set to `$F0` only;
- re-hop remains possible according to normal coordinate progression and tip
  state.

The fixture may change state after correction. It is a negative oracle for
bounded replay behavior, not an old-state continuity requirement.

## 19. Evidence classifications

- ROM addresses, opcodes, branches, and memory ownership:
  **ROM-BACKED**
- The exact source/destination transitions inferred by instruction flow:
  **ROM-BACKED**
- C# mismatch findings:
  **PROJECT TRANSLATION** against ROM-backed semantics
- Existing Level 20 C# defect reproduction:
  **DEVELOPMENT-ONLY** fixture evidence plus prior report observations
- Arcade acceptance of the resulting behavior:
  **UNKNOWN** until manual/arcade comparison

## 20. Remaining uncertainties

No required transition semantics remain unresolved for implementation:

- source behavior is proven;
- nonzero destination behavior is proven;
- zero `$F1` timing is proven;
- `$F0` ownership is proven;
- rapid re-hop semantics are proven.

Only arcade/manual acceptance of the resulting future correction remains
outside this ROM trace.

## 21. READY/NOT READY

## READY FOR BOUNDED LEVEL 20 INSTANT-SPIKER CORRECTION

All five questions are resolved without guessing.

## 22. Files/resources inspected

- `AI-Logs/Reports/2026-11-29-level20-instant-spiker-lane-fill-investigation-report.md`
- `AI-Logs/Reports/2026-11-29-level20-instant-spiker-correction-report.md`
- `Reference/arcade/Tempest Rom Source code.md`
- `src/Tempest.Game/Gameplay/Spiker.cs`
- `src/Tempest.Game/Gameplay/Spike.cs`
- `src/Tempest.Game/Levels/Level20RomEnvelopeMapper.cs`

No screenshots, videos, protected ROM files, private scratchpad, or negative
fixture contents were inspected.

## 23. Commands/calculations

- Read disassembly ranges `$9fc9-$a06e`.
- Calculated unsigned 6502 comparisons for symbolic values `$E0`, `$EF`,
  `$F0`, `$F1`, `$F2`.
- Inspected only the local C# transition seam named in the current authority.
- No build, test, replay, or ROM hash command was required.

## 24. Production changed

No.

## 25. Tests changed

No.

## 26. Recordings changed

No.

## 27. Stage/commit/push

None.

## 28. Recommended next step

Authorize the bounded Level 20 lifecycle correction described above, including
a permanent regression invariant for source/destination/zero-lane transitions.
