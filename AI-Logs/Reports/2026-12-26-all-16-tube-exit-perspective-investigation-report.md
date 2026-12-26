# All 16 Tube Exit Perspective Investigation

Date: 2026-12-26

## Executive summary

**READ-ONLY INVESTIGATION COMPLETE.** Production code, tests, configuration,
durable behavior documentation, recordings, and Git state were not changed.
No commit or push occurred.

- **Three of 16 unique shapes have supported exit-perspective discrepancies:
  displayed Levels 12, 13, and 14.**
- The problems are not three independent geometry defects. They are three
  shape-specific manifestations of the same shared C# exit approximation.
- Levels 1-6 use the established C# presentation branches and retain compact,
  registered exits. Levels 5, 8, and 9 additionally have explicit manual
  acceptance of the focal compensation introduced on 2026-11-18.
- Levels 12-14 were previously reported by Neal as visually imperfect and
  explicitly deferred. Deterministic current-source analysis reproduces a
  registration/visibility risk: the Level 12 Blaster leaves the viewport
  early, while Levels 13 and 14 follow similar large off-screen depth
  excursions.
- Levels 7, 10, 11, 15, and 16 use the same ROM-metadata adapter family as the
  discrepant levels and show comparable excursion risk, but no targeted
  arcade-vs-C# exit comparison establishes a defect. They are therefore
  **POSSIBLE DISCREPANCY**, not supported failures.
- Existing visual acceptance of open Levels 8 and 9 proves that "leaves the
  viewport" by itself is not a sufficient defect criterion. Manual direction,
  focal, composition, and visibility observations remain necessary.

The smallest evidence-based recommendation is a single shared, deterministic
ExitZoom camera model rather than further per-level focal constants. The
candidate should couple Blaster travel and camera progress through one
normalized depth value and preserve the currently accepted playing
calibrations. A prior Level-12-only geometry-derived camera was manually
rejected, so another isolated shape correction is not recommended.

## Starting state and scope

- Branch: `master`
- Starting HEAD:
  `af2168be5873dd71c050110f2239265119afe3df`
- Upstream: `origin/master`
- Index and tracked worktree: clean
- Large pre-existing untracked material was preserved under `.cursor/`,
  `AI-Logs/`, `TEMP/`, test results, and other paths. None of it was modified.
- Scope: read-only Levels 1-16 exit presentation.
- Excluded: screenshots, videos, contact sheets, images, unrelated enemy
  behavior, gameplay tuning, scoring, audio, and interactive acceptance.

## Arcade/ROM and bounded MAME behavior

### ROM-backed exit lifecycle

The Rev. 2 disassembly establishes one shared exit state, not 16 shape-specific
exit engines:

- `$a5cb` starts the level-over sequence by entering state `$20`, initializing
  16-bit `zoomspd` to `$0200`, and zeroing associated low-order state.
- State `$20` retains player movement and firing, invokes the exit updater
  `$97f8`, updates shots, and checks completion.
- `$97f8`:
  - adds `zoomspd_lsb:zoomspd_msb` to `player_along`;
  - adds the same `zoomspd` to global depth state `$5c/$5f/$5b`;
  - raises `zoomspd` according to the current level;
  - completes into state `$0e` after `player_along` reaches `$f0`.
- State `$0e` advances the level and enters state `$18`.
- State `$18` increments the global depth by `$0018` per logical update while
  repositioning the incoming presentation until normal play resumes.

The projection routine `$c098` subtracts the global `$5f/$5b` depth state from
each point's along-coordinate before mathbox/DVG projection. Its Y branch uses
the tube's `y3d` camera-height field, and setup applies per-row `y2d`, scale,
and open/closed data. The player renderer uses the same lane geometry and the
same depth projection family.

**ROM-backed conclusion:** Atari does not hold a separate screen-space focal
point selected by open versus closed geometry. Blaster travel and global
depth are advanced by the same `zoomspd`; the displayed perspective emerges
from that shared depth state and the per-row projection data.

### Bounded MAME measurement

A clean `tempest2` MAME 0.289 session was started. Exit RAM state was boundedly
seeded to exercise state `$20`, then a write watchpoint recorded eight
successive writes to `player_along` at `$981E`:

```text
0x12, 0x14, 0x16, 0x19, 0x1B, 0x1E, 0x21, 0x24
```

The seeded starting value was `$10`; these eight captured writes followed it
with no dropped events.

This confirms the accelerating, update-driven `player_along` progression in
the local Rev. 2 set. MAME was stopped cleanly. No screenshot or image was
captured.

**Evidence boundary:** this measurement confirms state/depth sequencing, not
exact visual appearance. The task supplied no visual assets, and no static
ROM reading or nonvisual RAM trace proves what the final exit looks like.

## Current C# exit architecture

### Simulation

`TempestGame.UpdateExitZoom` is frame-based:

- while `Projection.ZOffset >= -40`, subtract 2 from Z offset and move the
  Blaster down-tube by 3 C# depth units;
- afterward, increase `Projection.K` by 2 or 4 and move the Blaster by 3.2
  units;
- finish at `Player.Depth < 10`;
- initialize the next tube's `LevelApproach`.

`Player.AdvanceExit` maps Blaster depth to rendered depth as:

```text
PlayerProjectedDepth =
    Level.Position + Level.Depth - Player.Depth
```

Thus the C# model moves the Blaster linearly through 400 units while the
camera's Z offset and K values use separate piecewise-linear schedules. That
is a **PROJECT TRANSLATION**, not a direct representation of Atari's common
16-bit `zoomspd`.

### Projection

`Projection.Project` implements the shared reciprocal C# camera. The active
Atari presentation adapter has several accepted branches:

- Levels 1-3 preserve their established C# reciprocal-depth progression.
- Level 4 uses its accepted affine presentation fit.
- Levels 5 and 6 use dedicated anisotropic accepted placements.
- Level 7 and Levels 8-16 use recovered ROM metadata through the common
  reciprocal-depth adapter.

Accepted per-level calibration can apply Y gain, tube scale, post-translation
vertical offset, and depth-Y gain. These values are project presentation
decisions, not values that rewrite the ROM math.

### Focal compensation

During ExitZoom, `ExitZoomFocalCompensation` latches a mapped pivot at onset:

- **closed tube:** arithmetic mean of mapped far-rim vertices;
- **open tube:** least-squares intersection of all mapped near-to-far rails.

For each changed K/ZOffset pair, it applies:

```text
latchedPivot - currentMappedPivot
```

to tube, Blaster, Spikes, and other tube-space points before the common
portrait camera.

This is an accepted **PROJECT TRANSLATION**. It is not a ROM-defined focal
rule. It fixes registration of an entire projected composition, but it does
not couple the Blaster's relative depth to the same ROM-like state used for
camera progression and does not, by itself, keep the complete Blaster glyph
inside the portrait viewport.

### Exit-to-approach handoff

On successful exit, C# initializes the next production level with
`LevelApproach`. It maps the ROM `$0500` global-depth span and `$18` update
increment to 54 logical updates distributed over 157 presentation ticks, with
an accepted 960-unit host depth offset. No shape-specific handoff discrepancy
was established.

## Mathematical audit

An external, temporary analysis console referenced the active game assembly
and captured the actual production `DrawPlayer` glyph at:

```text
onset:  K=70,  ZOffset=5,   Player.Depth=400
end-Z:  K=70,  ZOffset=-41, Player.Depth=331
mid-K:  K=240, ZOffset=-41, Player.Depth=171
late-K: K=440, ZOffset=-41, Player.Depth=11
```

All playable lane centers were evaluated. The complete portrait viewport is
approximately logical X `114.286..685.714` and Y `31.524..793.429`.

Key results:

- Levels 1-6: lane-7 and all lane-center glyphs remained inside the viewport
  through the late sample.
- Level 7 and Levels 8-16: all or nearly all glyphs leave the viewport in the
  tested K/Z samples.
- Level 12: at end-Z, the current lane-7 glyph is wholly left of the viewport
  (approximately host X `-347..-263`).
- Level 13: lane 7 has moved beyond the left/lower bounds by the mid-K
  sample.
- Level 14: lane 7 moves below the viewport during the Z phase.

This is evidence of a **presentation-trajectory and visibility risk**, not
automatically evidence of arcade mismatch. Levels 8 and 9 have explicit manual
acceptance despite producing off-screen trajectories, showing that leaving the
view can be part of the accepted current exit composition.

## Assessment of all 16 unique shapes

| Level / shape | Topology | Arcade/current C# summary | Disposition | Confidence / correction |
|---|---|---|---|---|
| 1 - circle | closed | ROM uses shared state/$20 path; C# uses closed far-rim pivot and Level-1 reciprocal branch. Complete glyph stays registered in deterministic samples. | **SUPPORTED MATCH** | MEDIUM for accepted project result, LOW for exact arcade equivalence. No correction evidenced. |
| 2 - square | closed | Same shared closed pivot; C# preserves accepted C# geometry/depth branch with Level-2 aspect/placement. | **SUPPORTED MATCH** | MEDIUM project acceptance; exact MAME visual remains unmeasured. No correction. |
| 3 - plus | closed | Same shared closed pivot and preserved C# depth branch; glyph remains registered. | **SUPPORTED MATCH** | MEDIUM. No correction. |
| 4 - binoculars | closed | Accepted Spike-exit behavior and C# affine presentation; no perspective defect reported. | **SUPPORTED MATCH** | MEDIUM-HIGH for visible project behavior, LOW for ROM visual equivalence. No correction. |
| 5 - cross | closed | Explicit 2026-11-18 manual focal acceptance; closed far-rim center remains the accepted pivot. | **SUPPORTED MATCH** | HIGH for accepted C# project result. Retain. |
| 6 - triangle | closed | Dedicated anisotropic branch remains registered and no exit-specific issue is documented. | **SUPPORTED MATCH** | MEDIUM. No correction. |
| 7 - clover | closed | Uses shared ROM-metadata reciprocal adapter and closed pivot. Exit was outside the specific Level-7 acceptance; all lanes leave the viewport in the audit. | **POSSIBLE DISCREPANCY** | MEDIUM risk, LOW arcade-confidence. Compare targeted trajectory before changing. |
| 8 - open V | open | Shared ROM-metadata adapter; open pivot uses rail convergence. Neal explicitly accepted that Level 8 "now exits properly." | **SUPPORTED MATCH** | HIGH for project acceptance, not ROM exactness. Do not reopen without demonstrated regression. |
| 9 - open stepped V | open | Same open rail-convergence rule; explicit manual acceptance that Level 9 exits properly. | **SUPPORTED MATCH** | HIGH project confidence. Retain. |
| 10 - open U/bell | open | Shared open path, but this shape was diagnostic-only at the focal acceptance milestone. It has large depth excursions and no targeted MAME exit comparison. | **POSSIBLE DISCREPANCY** | MEDIUM; verify direction/visibility rather than infer from clipping. |
| 11 - open horizontal line | open | Flat, strongly asymmetric exit perspective relative to fixed rail convergence; generic adapter shows early viewport loss. No specific defect is accepted. | **POSSIBLE DISCREPANCY** | MEDIUM; shared cause likely if a defect is confirmed. |
| 12 - closed irregular | closed | Current pivot is mapped far-rim centroid. Neal reports the generic exit as imperfect; a Level-12-only camera was manually worse and removed. Current lane-7 glyph is wholly off screen by end-Z. | **SUPPORTED DISCREPANCY** | HIGH project confidence. Do not re-add per-level camera. Use shared ROM-coherent progress model. |
| 13 - closed four-lobed | closed | Neal reports exit perspective similar to Level 12 and prefers the Blaster remain visible. Current row-14 camera-origin/depth response creates large off-screen motion. | **SUPPORTED DISCREPANCY** | HIGH for visibility/composition concern, MEDIUM for precise cause. Shared correction priority. |
| 14 - open curved row | open | Neal reports a similar non-blocking imperfection to Levels 12/13. Rail convergence is coherent, but Y/depth response pushes the active composition below the viewport. | **SUPPORTED DISCREPANCY** | HIGH that a project discrepancy exists; MEDIUM for exact arcade trajectory. Shared correction priority. |
| 15 - open asymmetric row | open | Same open shared rule, no documented exit-specific acceptance or defect. Large excursion and untested visibility make this an at-risk control case. | **POSSIBLE DISCREPANCY** | MEDIUM-LOW. No correction until manual comparison. |
| 16 - closed two-lobe | closed | Exact row-11 topology; current Level-16 presentation is accepted, but no specific exit comparison is recorded. Lane 7 remains visible longer, then leaves late; 12/16 lane glyphs are outside at end-Z in the audit. | **POSSIBLE DISCREPANCY** | MEDIUM-LOW; campaign acceptance prevents calling a supported failure. Compare after any shared change. |

## Root-cause analysis

### Demonstrated causes

1. **Shared C#/ROM sequencing divergence is real.**
   Atari drives `player_along` and global depth with one accelerating
   `zoomspd`. C# drives Blaster depth linearly and animates K/ZOffset on a
   separate piecewise schedule. The semantic relation is therefore not exact.
2. **Static focal compensation is a project approximation.**
   Closed/open pivot selection is deterministic and keeps the selected mapped
   point fixed, but Atari ROM evidence does not establish either screen-space
   pivot or the compensation architecture.
3. **The reciprocal ROM-metadata adapters magnify off-axis geometry.**
   Levels 7-16 expose the common scheduling/compensation approximation much
   more strongly than the accepted Levels 1-6 presentation branches.
4. **Level 12's geometry-specific manifestation is proven.**
   Its initial lane-7 midpoint is far from the projection axis; holding the
   far-rim centroid cannot keep the complete Blaster in the viewport.
5. **Level 13 and 14 are established project discrepancies.**
   Neal's accepted closeouts explicitly classify them as deferred
   ExitZoom problems similar to Level 12.

### Hypotheses, not established defects

- The same shared scheduling mismatch may make Levels 7, 10, 11, 15, and 16
  visually wrong. The current mathematical audit makes this plausible, but
  only a direct MAME/C# visual comparison can establish it.
- Level 13's apparent camera/Blaster speed divergence may result from the
  separate C# schedules; the current source supports the hypothesis but does
  not prove it as perceived motion.
- A single ROM-`zoomspd`-derived normalized presentation progress may fix
  Levels 12-14 without reopening accepted Levels 1-11; this is a design
  candidate, not accepted behavior.

## Recommended implementation direction

Priority is ranked by evidence, affected shapes, expected improvement, risk,
and complexity.

1. **Do not implement another Level-12-specific camera.**
   The previous geometry-derived candidate was manually rejected as worse.
   Per-level constants would also obscure the demonstrated shared cause.
2. **Design a shared normalized exit-progress presentation model.**
   Drive Blaster depth and camera/projection progress from one monotonic
   normalized source. Preserve simulation timing and completion separately
   from rendering. The normalized end points should correspond semantically to
   ROM `$10 -> $f0` exit progression, but host-screen values should remain
   project translations.
3. **Make focal compensation a composition/registration layer, not the exit
   clock.** Its role should be to preserve accepted tube/Blaster registration
   and protect a deliberate focal target, after the shared progress model has
   established the actual trajectory.
4. **Add an explicit viewport/composition policy only if manual evidence
   requires it.** Do not universally clamp or pin the Blaster; Levels 8 and 9
   are accepted exits even though they leave the frame. A future policy should
   preserve the established visual direction and only prevent an identified
   unwanted cutoff/teleport.
5. **Protect shared behavior with all-shape contracts.** Current
   `MappedOpeningStaysFixedThroughoutExitZoom` covers Levels 1-15, not 16.
   Any future implementation should include Level 16 and should lock accepted
   Level 5/8/9 controls before evaluating 7/10-16.
6. **Preserve ordinary Playing.** The recommended change is ExitZoom-only and
   must not alter accepted model geometry, calibration, orientation, gameplay,
   collision, timing, recordings, or Approach behavior.

Regression risk is highest for Levels 5, 8, and 9 because they have explicit
manual focal acceptance. Highest expected benefit is Levels 12-14. Implementation
complexity is medium because a shared camera policy is preferable to several
shape branches, but the exact visual target remains unknown until Neal compares
candidate output with MAME.

## Manual verification requirements

After a future shared candidate is implemented:

1. **Primary corrections:** compare Levels 12, 13, and 14 at exit start,
   end-Z, early K growth, and late K growth. Check:
   - active lane-to-deep-end direction;
   - whether the Blaster remains visible where expected;
   - tube/Blaster registration;
   - absence of apparent camera/Blaster speed divergence;
   - coherent handoff into the next tube's Approach.
2. **Accepted controls:** verify Level 5, Level 8, and Level 9 retain their
   accepted exit focal behavior.
3. **At-risk shared controls:** compare one closed ROM-metadata shape (Level
   7 or 16) and one open ROM-metadata shape (Level 11 or 15). Level 10 can be
   included if the production campaign comparison covers it.
4. **Do not require a manual pass over all 99 levels.** The 16 canonical
   shape owners plus the repeated-shape equivalence tests cover presentation
   reuse.

Task-appropriate C# launch forms:

```powershell
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj -- --start-level 12 --atari-presentation
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj -- --start-level 13 --atari-presentation
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj -- --start-level 14 --atari-presentation
```

Use MAME side-by-side for the same displayed shape and lane. Do not use these
commands as automated validation or launch them during this investigation.

## Unresolved questions

1. For Levels 7, 10, 11, 15, and 16, is off-screen Blaster/tube motion part of
   the expected arcade composition, or the same unwanted effect seen on
   Levels 12-14?
2. Which exact visual landmark should drive the ROM-like exit trajectory:
   rail convergence, far-rim geometry, the active Blaster lane, or a global
   camera axis?
3. Should a future correction change presentation progress without changing
   the accepted gameplay exit duration and `Player.Depth` collision state?
4. Can a shared normalized camera path keep Levels 12-14 coherent while
   reproducing the accepted Level 5/8/9 composition?

## Validation and evidence status

- **PASS:** bounded MAME exit-state watchpoint; 8/8 events captured, 0 dropped,
  verified cleanup, clean session stop.
- **PASS:** exact active-assembly 16-shape projection audit performed in a
  temporary analysis project outside the repository.
- **PASS:** focused exit/transition tests:
  `dotnet test .\tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj
  --no-restore --filter "FullyQualifiedName~ExitZoomFocalCompensationTests|
  FullyQualifiedName~TransitionPresentationTests|
  FullyQualifiedName~BlasterScaleRegressionTests" --blame-hang-timeout 4m
  --verbosity minimal`
  - 65 passed, 0 failed, 0 skipped.
- **NOT RUN:** no full suite, because no production/test change was made.
- **NOT PERFORMED:** visual MAME/C# comparison, per task image restrictions.

## Files and Git disposition

Changed paths created by this investigation:

- `AI-Logs/Prompts/2026-12-26-all-16-tube-exit-perspective-investigation-prompt.md`
- `AI-Logs/Reports/2026-12-26-all-16-tube-exit-perspective-investigation-report.md`

No production or test source was changed. Temporary projection-analysis files
outside the repository were removed after the audit. No staging, commit, or
push occurred.

## Evidence classifications

- **ROM-BACKED:** shared exit state, `zoomspd` progression, shared depth
  update, `$f0` threshold, level transition, and open/closed/scale/camera table
  consumers.
- **MAME-MEASURED:** bounded `player_along` write progression.
- **PROJECT DECISION / PROJECT TRANSLATION:** current C# K/Z schedules,
  closed/open focal pivot, translation, adapter calibrations, LevelApproach
  mapping, and viewport policy.
- **SUPPORTED BY MANUAL PROJECT HISTORY:** Levels 5, 8, 9 focal acceptance;
  Levels 12, 13, 14 deferred visual discrepancies.
- **POSSIBLE DISCREPANCY / INFERENCE:** Levels 7, 10, 11, 15, 16 based on
  shared mathematical risk, pending direct targeted comparison.
- **UNDETERMINED:** exact arcade visual match for every shape without direct
  image/frame comparison.

## Next step

Neal reviews the three supported discrepancies and decides whether to authorize
a shared ExitZoom camera candidate. Manual acceptance remains pending; no
implementation is proposed as accepted behavior in this report.
