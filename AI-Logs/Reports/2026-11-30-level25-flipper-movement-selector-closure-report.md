# Level 25 Flipper Movement-Selector Closure

Date: 2026-11-30

## Disposition

**ROM-BACKED movement translation resolved.** Level 25 selector `$53` maps to the existing `Level9SpikeSensitive` C# semantic strategy as an accepted PROJECT TRANSLATION. The ordinary Flipper route needs no new fundamental behavior. Tanker-split cargo is a separate `$07` route, which the current C# architecture can also represent with its existing straight-cargo strategy.

The current worktree's pre-existing presentation-owner changes also remove the Level 25 presentation gate cited by the combined assessment: Level 25 resolves to canonical owner 9, whose model-frame mapping and metadata are available in the current source. No actual Level 25 investigation blocker remains.

## Scope and baseline

- Read the combined assessment completely and used its Level 25 ROM/configuration: effective row `$19`, Flipper selector `$53`, Level 9 canonical presentation owner, and `$01` Tanker cargo.
- Traced only the `$53` program, relevant P-code handlers/initialization, its existing C# mappings, and the current Level 25 presentation-owner gate.
- Did not investigate Levels 26–27, Flipper fundamentals, accepted Levels 1–24 behavior beyond the historical mappings in question, `--invincible`, or protected ROM-copy contents.
- No production, tests, recordings, profiles, or durable documentation were modified. No files were staged, committed, or pushed.
- No tests/builds were run for this read-only investigation; the game was not launched. Manual gameplay acceptance remains required after any future implementation.

Starting repository state: branch `master`, HEAD `2e2a7d8d383fe6ef9e8c8cc961a7273590178e60`, tracking `origin/master`. The worktree was already dirty: tracked edits in `README.md`, `src/Tempest.Game/Debug/DebugController.cs`, `src/Tempest.Game/Debug/GameplayPlaybackSession.cs`, `src/Tempest.Game/Levels/RomPresentationMetadata.cs`, `src/Tempest.Game/Program.cs`, `src/Tempest.Game/Rendering/AtariPresentationAdapter.cs`, `src/Tempest.Game/Rendering/AtariPresentationCalibration.cs`, `src/Tempest.Game/Rendering/VectorRenderer.cs`, `src/Tempest.Game/TempestGame.cs`, `tests/Tempest.Game.Tests/DebugControllerTests.cs`, and `tests/Tempest.Game.Tests/RomPresentationMetadataTests.cs`; plus pre-existing untracked records, plan/test files, and `Reference/arcade/MBUCOD.V05.txt`. All were left untouched. This report and its paired prompt are the only files created for this task.

## `$53` ROM program

The `flipper_move` table selects `$53`; the P-code starts at offset `$53` in the local [ROM disassembly](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L2856). Its exact bytes through the loop operand are:

```text
Offset: 53 54 55 56 57 58 59 5A 5B 5C 5D 5E 5F 60
Bytes:  00 0C 1C 1A 52 12 00 0C 14 1A 52 00 06 5A
```

The matching program is documented at [the `$A14A` P-code block](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L4334); `$52` and `$5A` are branch operands, not additional opcodes. The interpreter increments its program counter after each action ([interpreter loop](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L3565)).

Only the operations used by this program:

- `$00`: stop the P-code interpreter for this enemy update.
- `$0C`: move along the tube by the Flipper speed; the common top-of-tube handler transfers to the shared rim program.
- `$1C`: set the conditional flag from the current lane's Spike tip and the Flipper's updated along-position.
- `$1A`: if the flag is zero, branch back to the move/test loop.
- `$12`: start a lane flip; it first applies the open-tube edge direction check.
- `$14`: continue/end the flip and report whether it remains active.
- `$06`: unconditional branch, used to repeat flip continuation while active.

The Spike predicate is performed **after** `$0C`: handler `$1C` loads `spike_ht[enemy_seg]` (treating zero as `$FF`), compares it to `enemy_along`, and sets the flag when the Flipper is above the lane's Spike tip ([predicate handler](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L3676)). A false predicate returns to the move loop. A true predicate starts a flip. After the flip starts, the program advances once, then `$14` continues the turn; `$14` updates the flag to the flip-active state, so `$1A` repeats `$14` until the turn ends, then the route returns to movement. There is no fixed eight-lane-advance cadence, no `$16` reverse opcode, and no `$24` player-attraction opcode in `$53`.

The turn consumes the Flipper's existing direction bit (`$40` in `$0283`) to select its direction around the tube. `$12` may reverse this at an open-tube edge via `rev_if_edge`; the selector itself does not choose a player-relative direction. When `$0C` reaches the rim, the common movement handler transfers to the shared rim program beginning at P-code offset `$42` ([rim entry and shared program](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L4317)). That handoff ends the below-rim `$53` route.

### Tanker cargo

Ordinary Flipper creation loads `flipper_move` as its movement-program counter ([Flipper initializer](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L3482)). Tanker-split cargo does not thereby inherit `$53`: the split handler releases at the below-`$20` threshold and calls the type initializer; its below-`$20` branch uses the default Flipper entry `$07`, “just move up” ([split condition](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L3724), [child initialization](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L4218), [default Flipper entry](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L4252)). Level 25's `$01` cargo is therefore two Flippers on the separate `$07` route. Existing C# straight-cargo movement programs can represent this; Level 25 implementation must wire cargo separately from ordinary `$53` Flippers.

## Existing C# mappings

| Existing strategy | Accepted levels using it for `$53` | C# semantics | Comparison with ROM |
|---|---|---|---|
| `Level5SpikeSensitive` | Levels 5 and 21 | Generic climb/state-machine path; uses live Spike/Flipper heights and begins a lane change when the post-advance Spike gate is met. It selects a shortest-to-player direction as it enters the lane change. | Shares movement-before-spike-gate, but the player-relative direction choice is not in `$53`; the generic pause/turn path is not the ROM's existing-direction P-code route. |
| `Level9SpikeSensitive` | Levels 9 and 13 | Dedicated route; advances first, checks the live Spike on the current lane, starts a pivot using its configured direction, resumes the route after the pivot, and hands off at the rim. | Matches the `$53` semantic selection: post-advance, lane-local Spike gate; existing direction state rather than a player-attraction opcode; flip then resume movement; shared rim handoff. C# turn/climb timing remains a project translation, not a byte-for-byte interpreter. |

The definitions are in [the strategy enum](../../src/Tempest.Game/Levels/LevelConfiguration.cs#L20), with Level 5 and Level 9 configurations at [LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs#L383) and [LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs#L516); Level 21 uses the Level 5 strategy at [LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs#L888). Level 13 explicitly documents its `$53` choice as reuse of the spike-sensitive route at [LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs#L636). The Level 9 route's update and direction-preserving pivot are in [Flipper.cs](../../src/Tempest.Game/Gameplay/Flipper.cs#L492) and [Flipper.cs](../../src/Tempest.Game/Gameplay/Flipper.cs#L819).

The source establishes the historical split but does not document why Level 5 retained the generic spike-gated mapping while Level 9 and Level 13 used the dedicated route. This investigation does not change either accepted mapping. For Level 25, the dedicated `Level9SpikeSensitive` route is the matching existing PROJECT TRANSLATION; its corresponding existing strategy name does not assert that Level 25 behaves as Level 9 in unrelated respects.

## Level 25 readiness update

The combined assessment's Level 25 presentation concern was that repeated owner 9 failed model-frame availability. Current pre-existing worktree edits now resolve repeated levels through the canonical owner: `HasModelFrameMapping` recognizes the owner mapping in [AtariPresentationAdapter.cs](../../src/Tempest.Game/Rendering/AtariPresentationAdapter.cs#L127), canonical owner 9 has a model-frame entry at [AtariPresentationAdapter.cs](../../src/Tempest.Game/Rendering/AtariPresentationAdapter.cs#L576), and [RomPresentationMetadata.cs](../../src/Tempest.Game/Levels/RomPresentationMetadata.cs#L176) dispatches repeated displayed levels to owner metadata. These changes were already present at task start and were not modified or validated here.

The `$53` ordinary route and separate `$07` Tanker cargo route both have existing C# semantic representations. No actual Level 25 movement blocker remains. The current source's presentation changes remain uncommitted user work; the report records their presence, not a claim that the full Level 25 presentation path has passed tests. Automated validation and Neal's manual gameplay acceptance remain future implementation requirements.

## `LEVEL 25 $53 MAPS TO EXISTING STRATEGY Level9SpikeSensitive`

## `LEVEL 25 READY FOR BOUNDED IMPLEMENTATION`
