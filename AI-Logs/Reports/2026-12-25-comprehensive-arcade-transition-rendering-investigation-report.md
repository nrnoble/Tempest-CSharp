# Tempest C# Comprehensive Arcade Transition Rendering Investigation

Status: **INVESTIGATION COMPLETE - IMPLEMENTATION NOT AUTHORIZED**

## A. Executive findings

The Rev. 2 ROM does not implement the current C# transition as a static
screen-space starfield plus an independently eased tube offset.

It uses:

1. Eight deterministic star-cloud depth slots.
2. Four reusable ROM vector-cloud programs containing 23, 20, 21, and 20
   point commands. Each pattern is used twice, so all eight slots submit
   168 point commands when every slot is active.
3. A deterministic depth byte for each slot. The byte decreases by seven on
   each update and is recycled while the transition is still active.
4. The ordinary perspective/mathbox path to scale each cloud. The cloud
   coordinates are ROM vector data, not host-screen random points.
5. The incoming tube's ordinary geometry and ordinary perspective path, driven
   by a global 16-bit depth/camera value.
6. One shared transition state for the approach, with player movement and
   Blaster rendering continuing through the ordinary player routines.
7. A 16-level tube-shape remap and separate 16-level palette blocks. Later
   level blocks therefore repeat geometry while changing palette selection.

The largest fidelity differences in C# are therefore confirmed:

- 288 static, jittered, hashed host-space points replace eight depth-driven
  ROM cloud instances and their reusable point programs.
- Per-point alpha/progressive removal replaces ROM slot recycling and later
  whole-cloud removal.
- A 181-update smoothstep depth/vertical-bias approach replaces the ROM's
  54 update approach driven by a fixed +`$18` global-depth increment.
- The tube and Blaster use a C# transition-only depth offset, while the ROM
  changes the global depth variable already consumed by the ordinary
  projection path.

These are **ROM-BACKED differences**, not new acceptance decisions. The
currently accepted C# presentation remains frozen and may be changed only in a
separately authorized implementation milestone.

## B. Current C# architecture

### State and simulation

- Successful exit commits the incoming level in
  `TempestGame.CompleteSuccessfulExit`.
- `InitializeFreshWave(..., beginApproach: true)` installs the incoming
  simulation immediately, freezes its gameplay, and creates `LevelApproach`.
- `UpdateLevelApproach` permits only player movement. Arrival clears the
  approach model and enters ordinary play.
- `LevelApproach` is an independent presentation lifecycle:
  181 updates, initial depth offset 960, and smoothstep interpolation.

Relevant source:

- [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs)
- [LevelApproach.cs](../../src/Tempest.Game/Levels/LevelApproach.cs)
- [TransitionStarfield.cs](../../src/Tempest.Game/Rendering/TransitionStarfield.cs)
- [VectorRenderer.cs](../../src/Tempest.Game/Rendering/VectorRenderer.cs)

### Starfield

`TransitionStarfield` is a deterministic placeholder, explicitly documented as
project tuning:

- Maximum 288 points.
- Fixed 16 by 18 cell distribution.
- Integer-hash jitter and scrambled cell order.
- No point motion.
- Exit visibility grows by smoothstep between 50% and 20% player depth.
- Approach visibility declines by smoothstep until progress 0.85.
- Alpha and point count implement disappearance.
- Exited Level 1-4 uses blue; exited Level 5 and later cycles through white,
  red, green, and blue.
- A 1.6x RGB gain brightens non-white channels.

Rendering submits pixels before the tube. It consumes no gameplay randomness.

### Tube and Blaster

`VectorRenderer` adds:

- `ApproachDepthOffset` to projected tube and entity depth.
- A coupled 96-unit vertical offset.
- The same geometry for near and far rims, so the normal tube wireframe
  follows the transition projector.
- The same player projector and player-rim attachments during approach.

This preserves accepted composition and input behavior, but the offset and
vertical bias are project constants rather than ROM variables.

### Current acceptance

The combined C# transition is **PROJECT DECISION / manually accepted**:

- Stars, distant/growing tube, visible Blaster, spinner movement, and recharge
  text were accepted.
- The approximately four-second first-star-to-arrival target is qualitative.
- Exact 288 count, 960 offset, 96 bias, smoothstep, 181 updates, star
  coordinates, alpha envelope, RGB values, and placement are not arcade
  measurements.

The durable record is
[TEMPEST-DEVELOPMENT-NOTES.md](../../TEMPEST-DEVELOPMENT-NOTES.md) and
[TEMPEST-BEHAVIOR-SPEC.md](../../TEMPEST-BEHAVIOR-SPEC.md).

## C. ROM-backed starfield behavior

### Generation and count

The ROM initializes eight bytes at `$03FE-$0405`; only the last byte starts at
`$F0`, and the other bytes are initially zero (`$A7BD`).

The draw routine `$C54D` iterates all eight slots. Each slot selects one of
four ROM graphic-table cloud entries:

| Cloud | ROM graphic address | Point commands |
| --- | --- | ---: |
| 1 | `$1628` / CPU-side `$3628` | 23 |
| 2 | `$16DE` / CPU-side `$36DE` | 20 |
| 3 | `$1780` / CPU-side `$3780` | 21 |
| 4 | `$182A` / CPU-side `$382A` | 20 |

The sequence is `1, 2, 3, 4, 1, 2, 3, 4`; thus 168 submitted point commands
is the maximum with all eight slots active. Actual screen-visible points can
be fewer because of clipping or inactive slots.

Each star is represented as a ROM vector move with beam off followed by a
zero move/stat vector instruction that emits the point. This is a deterministic
ROM display list, not random generation.

Evidence: the local disassembly at
[Tempest Rom Source code.md](../../Reference/arcade/Tempest%20Rom%20Source%20code.md).

### Movement and scaling

`$A7D2` runs once per main update. For every active depth slot:

1. Subtract seven.
2. If the result falls below `$10`, either recycle the slot to `$F0` while the
   starfield phase is active, or remove it during the termination phase.
3. If a slot is zero while recycling is active, seed it from the following
   slot after that slot has reached the activation threshold `$D5`.

`$C54D` temporarily sets projection inputs to a common starfield configuration
and invokes the ordinary ROM point-at-mid/scale machinery (`$BD09`, `$BD3E`,
`$C098`). The ROM pattern is therefore scaled as a group; individual stars are
not moved in a host-screen x/y array.

Classification: **ROM-BACKED** for slot update, recycling, vector data, and use
of the ordinary projection machinery. Exact perceived radial direction,
apparent speed curve, and whether every pattern is fully visible at a given
phase require direct frame observation and are **UNRESOLVED**.

### Visibility lifecycle

Stars are initialized from ordinary exit travel when `player_along >= $50`
(`$983A-$9840`). The init routine sets the starfield phase flag `$0115` to
negative.

The transition to the next level changes the flag to a positive value only
when the approach global depth high byte reaches `$FC` (`state_18`,
`$908D-$9094`). Positive mode disables recycling; active slots drain and
disappear when they next cross below `$10`. Once every slot is zero, `$0115`
is cleared.

There is no ROM alpha-fade routine in this path. Apparent disappearance is
through cloud-slot expiration/removal, while vector intensity is part of the
normal vector programs.

### Colors

The star routine selects `curcolor` as follows:

- Internal level below 5: palette role 6 for every cloud.
- Internal level 5 and above: cloud index 0-6, with index 7 mapped to role 4.

Because the ROM increments to the destination internal level before approach,
the transition after displayed Level 5 is the first one using the multicolor
branch. That agrees with Neal's observation that exits 1-4 are blue and exit
5 onward is mixed.

The ROM result is palette-role selection. It does not establish the C# RGB
values or the exact `white/red/green/blue` translations; those RGB meanings
remain **ARCADE-OBSERVED / PROJECT TRANSLATION**.

## D. ROM-backed approaching-tube behavior

### State and timing

Level completion enters state `$0E`, increments the level, and enters state
`$18`. New-level initialization loads the destination tube and sets:

- `$5D` to the negative of the selected tube's `lev_scale` byte.
- `$5F` to that same final low byte.
- `$5B` to `$FA`.

Every state-`$18` update:

1. Sets player along to `$10`.
2. Adds `$18` to the global 16-bit value `$5B:$5F`.
3. Completes when the global value reaches the final high/low boundary.
4. Enables ordinary play/death state at completion.

The start is 0x500 units below the 16-bit completion boundary and each update
adds 0x18. The first completion condition occurs on update 54 for all
selected `lev_scale` values. The exact 54 is therefore **ROM-BACKED**;
real-time duration still depends on the ROM's main-update cadence.

The star recycle-disable threshold occurs after 12 approach updates for all
first-cycle scale rows. Remaining cloud slots then drain independently over
their bounded depth countdown; this is not a 12-of-54 alpha interpolation.

### Geometry and projection

`$C235` loads:

- The 16-shape remapped row.
- `lev_scale`.
- `lev_y3d`.
- signed `lev_y2d`.
- `lev_open`.
- The 16 tube vertices and angles.

`$C5C2` and `$C30D` project/draw those ordinary tube coordinates using the
same `$5B:$5F` depth state. Approach is not a separate tube mesh. Its apparent
growth is the ordinary tube perspective reacting to the global depth value.

The first-cycle `lev_scale` values read from MAME were:

```text
18 1c 18 0f 18 18 18 18 0a 18 10 0f 18 0c 14 0a
```

These rows are shape-indexed, not displayed-level-indexed. The common
algorithm applies to all 16 shapes, with shape-specific geometry and final
perspective metadata.

## E. Shared transition composition

### Stars and tube

The starfield and tube share the mathbox perspective machinery but do **not**
share one stateful transform:

- Tube: advances global `$5B:$5F` through state `$18`.
- Stars: temporarily override projection inputs, then use each independent
  `$03FE-$0405` depth slot.
- Stars stop recycling from the same approach high-byte threshold, so the
  systems are coordinated but not mathematically identical.

This falsifies both extremes:

- They are not completely independent simulations.
- They are not one conventional screen-center transform with common scale.

### Blaster

`state_18` always calls `move_player`, so spinner lane movement remains active.
`draw_player` uses `draw_linegfx`, which uses the ordinary tube coordinates,
ordinary depth projection, and ordinary scale path. Player along is held at
`$10` during approach.

Therefore the ROM-visible Blaster should be considered attached to the
incoming tube's ordinary rim projection and player-scale rules. A separate
approach Blaster size table is not present in this path.

### HUD and completion

ROM state `$18` draws:

- Starting bonus when applicable.
- `SUPERZAPPER RECHARGE`.
- `LEVEL`.

The current C# keeps top HUD and renders the recharge message in its
presentation layer. Those behaviors are consistent at the qualitative level,
but exact placement is a project translation.

## F. Sixteen-shape reuse

`get_tube_no` masks the level to a 16-entry cycle and remaps through
`lev_remap`. The ROM remap is:

```text
0 1 2 3 4 5 6 7 13 9 8 12 14 15 10 11
```

This supports the project requirement:

- One common approach algorithm.
- One shared starfield algorithm.
- Sixteen shape-specific geometry/presentation rows.
- Later 16-level blocks selecting the same shape rows.

`setcolours` selects separate eight-byte palette blocks using the high level
bits. Thus Levels 16->17, 32->33, 48->49, 64->65, and 80->81 repeat shape
behavior while the palette block changes.

Level 99 has a ROM special-random-path exception for shape selection; this is
not a new transition algorithm. The C# project already treats its terminal
Level 99 presentation separately.

## G. Evidence classification

### ROM-BACKED

- Eight star-cloud slots.
- Four ROM vector point patterns, reused twice.
- Maximum 168 submitted point commands.
- Seven-per-update depth decrement and deterministic recycling.
- Exit activation at player-along threshold `$50`.
- Recycling disabled by the `$FC` approach-depth threshold.
- 54 approach updates for all 16 first-cycle shape rows.
- Incoming tube uses ordinary vertices and perspective.
- Shape-specific `lev_scale`, camera height, 2-D offset, and open/closed data.
- Blaster uses ordinary player projection and remains interactive.
- Shared 16-shape algorithm with 16-level palette blocks.

### ARCADE-OBSERVED / NEAL ACCEPTED

- Tiny point stars rather than visible streaks.
- Blue transitions for exits 1-4.
- Mixed white/red/green/blue after exit 5.
- Distant, growing next tube.
- Tiny Blaster remains visible and spinner-responsive.
- Stars diminish before arrival.
- Exact `SUPERZAPPER RECHARGE` wording.

### PROJECT DECISIONS

- 288 C# stars and fixed positions.
- Integer-hash jitter and 16x18 distribution.
- 1.6x RGB gain and direct RGB mappings.
- 50%-/20% exit visibility thresholds.
- 181-update smoothstep approach.
- 960 depth offset and 96 vertical bias.
- Alpha-based progressive disappearance.
- Current four-second target and message placement.

### REFERENCE-DERIVED

Incitti's transition retains a camera-Z approach and ordinary player/tube
projection, but it did not provide a substantive starfield algorithm for this
investigation. It is not used to override the ROM or the accepted project
translation.

### UNRESOLVED

- Exact perceived direction/speed curve of the scaled ROM clouds without
  authorized direct frame observation.
- Exact host interpretation of the mathbox scale for numerical C# porting.
- Exact visible-star count after clipping at each phase.
- A frame-accurate wall-clock duration, despite the ROM update counts.
- Exact host color translations for each ROM palette role.
- Whether all 54 approach updates correspond one-for-one to displayed frames
  under every MAME speed/throttling condition.

## H. Placeholder inventory and recommended architecture

| C# approximation | ROM finding | Disposition |
| --- | --- | --- |
| 288 fixed points | Eight slots; four reusable point programs; 168 maximum point commands | Confirmed mismatch |
| Static points | Slot depth decrements and pattern projection changes scale | Confirmed mismatch |
| Hash jitter | ROM has fixed relative point coordinates | Confirmed mismatch |
| Alpha fade/removal | Slot recycling followed by whole-cloud expiration | Confirmed mismatch |
| 181 smoothstep updates | Fixed +`$18` global-depth progression, 54 state updates | Confirmed mismatch |
| 960 depth / 96 vertical bias | Global ROM depth and shape metadata drive ordinary projection | Likely mismatch in representation; exact host calibration remains open |
| Exited-level direct RGB colors | Destination-level ROM palette roles | Partially established, host RGB translation remains open |
| Star draw before tube | Matches broad visual separation, exact ROM display-list ordering not yet ported | Acceptable existing behavior pending visual comparison |

### Recommended components

1. **`ArcadeTransitionClock`**
   - Owns exit-star activation, approach update count, global depth progress,
     recycle/terminate flag, and completion.
   - Fixed-step and independent of rendering.

2. **`TransitionStarCloudSet`**
   - Four immutable ROM-derived point programs.
   - Eight reusable slot instances with deterministic depth bytes and pattern
     indices.
   - No random dependency.

3. **`TransitionProjection`**
   - A transition-specific wrapper around the ordinary projection machinery.
   - Applies ROM/global depth for the tube and fixed star-view parameters for
     clouds without contaminating ordinary gameplay projection.

4. **Canonical 16-shape metadata**
   - Continue using shape-row identity for geometry, scale, camera height,
     2-D offset, and open/closed behavior.
   - Do not define duplicate transition data on Levels 17-99.

5. **Cycle palette resolver**
   - Keep geometry shape identity and displayed-level palette identity
     independent.
   - Use destination level for the ROM transition palette and preserve the
     established C# presentation-role translation until each role is accepted.

6. **One composition coordinator**
   - Draws star slots, incoming tube, Blaster, and recharge/HUD in a single
     transition composition.
   - Does not create one renderer per level.

## I. Implementation plan

### Stage 1 - ROM transition state and shared clock

Expected files:

- `Levels/LevelApproach.cs`
- `TempestGame.cs`
- focused transition tests

Protect:

- Existing exit commit and progression.
- Incoming-wave freeze.
- Spinner/keyboard/controller movement.
- No fire or Super Zapper.
- Recording/playback determinism.

### Stage 2 - Star cloud data and lifecycle

Expected files:

- `Rendering/TransitionStarfield.cs`
- a new immutable cloud-data component if needed
- `TransitionPresentationTests.cs`

Validate:

- Four exact ROM point programs.
- Eight slot sequence.
- 7-per-update decrement.
- Recycling, activation, disable, and final removal.
- No gameplay-random consumption.

### Stage 3 - Approach projection integration

Expected files:

- `Rendering/VectorRenderer.cs`
- transition projection helper
- existing projection/approach tests

Validate:

- Ordinary tube geometry with transition-only depth state.
- Shape-row scale/offset/open behavior.
- Blaster rim attachment and scale.
- Exact alignment on arrival.
- No change to ordinary gameplay projection.

### Stage 4 - Palette and all-shape/cycle coverage

Validate:

- First-cycle 16 shapes.
- 16->17, 32->33, 48->49, 64->65, and 80->81 repetition.
- Destination palette selection.
- Effective screen-space equivalence for repeated shape rows.

Manual acceptance must separately compare:

- Star point character and movement.
- Distant tube growth.
- Camera elevation impression.
- Blaster size/placement and spinner response.
- Recharge/HUD composition.
- Star disappearance and arrival continuity.
- Perceived timing.

Automated validation must not claim visual equivalence.

## J. MAME observation and open questions

### Bounded MAME activity

MAME 0.289 started `tempest2` successfully, used the existing
`C:\Users\nrnob\Downloads\MAME089\roms` path, entered a Level 1 game through
digital input, and shut down cleanly.

Only CPU RAM/ROM reads and a bounded attempt to instrument transition
breakpoints were used. No screenshot, video, image, frame, contact sheet, or
visual-asset access occurred. The breakpoint experiment produced zero events,
so it is not used as evidence for timing or state duration. Bounded ROM-table
reads from MAME confirmed the first-cycle remap/scale metadata above.

### Material questions

1. Does each ROM cloud visually expand away from or contract toward the
   vanishing region when interpreted through the mathbox/DVG scale?
2. Is the apparent star motion best matched by preserving raw ROM scale words
   or a numerically equivalent modern reciprocal projection?
3. Does the qualitative approximately-four-second accepted transition justify
   intentionally preserving C# 181 updates, even if the arcade state update is
   54?
4. Should the original two-layer/color behavior be translated with the active
   project RGB palette or with exact hardware-color calibration?

These questions affect visual implementation, not the ROM algorithm finding.
They require Neal's later bounded visual authorization if exact comparison is
desired.

## K. Repository disposition

- Investigation only.
- No gameplay, rendering, or test implementation changes.
- No screenshot, image, or video analysis.
- No staging, commit, or push.
- Starting HEAD matched the supplied baseline:
  `cd6add904f85806f5670e85c6a3895d024327581`.
- `master` was synchronized with `origin/master` and the tracked worktree and
  index were empty.
- Pre-existing untracked `.cursor`, AI-Logs, `Tempest MAME MCP
  Proof-of-Concept Plan.md`, and test-result material was preserved.
- Only the paired prompt/report records were added by this investigation.
- Manual acceptance remains pending; no implementation is authorized.
