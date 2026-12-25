# Execute Validated Ordinary Survival Actions

Status: **CANDIDATE IMPLEMENTATION / MANUAL ACCEPTANCE PENDING**

## Summary

- Connected the predictive last-resort evaluator's concrete ordinary survival
  result to the controller's executed next input.
- The ordinary controller still proposes its normal action. Only an unsafe
  proposal is replaced, and existing Zapper, immediate defensive, and
  specialized rim-Flipper maneuver decisions retain priority.
- Production gameplay, Super Zapper mechanics, enemy behavior, collision,
  firing cadence, RNG, and recorded-input formats were not changed.
- Only the validated next movement/fire action is authoritative; the next
  update reevaluates from a new snapshot.

## Starting state and scope

- Source baseline: active `master` worktree at
  `74381e745c9011a3d39567b91a55125b62b3fa32`, including the existing
  uncommitted predictive last-resort candidate.
- Frozen accepted production range: Levels 1-99; Level 99 terminal;
  Level 100+ unsupported.
- Existing tracked and untracked contents were preserved. No reset, clean,
  stash, alternate worktree, stage, commit, or push occurred.
- No production gameplay files, protected assets, recordings, ROMs, MAME
  integration, image analysis, or unrelated modified files were changed.

## Integration boundary and design

The correction is in
`src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`.

`AdaptiveOffensivePlayerPolicy.GetInput` now:

1. Builds a per-decision validated ordinary action only for a credible
   near-term lethal threat.
2. Lets the existing predictive last-resort Zapper evaluator use its
   existing timing and post-zap route checks when no ordinary action is
   executable.
3. Lets the existing defensive/offensive controller propose its normal
   action.
4. Revalidates that proposed input over the existing 60-update rim-defense
   route horizon, including a first-update shot when relevant.
5. Replaces only an unsafe non-Zapper proposal with the evaluator's first
   legal action.

The validated action records the evaluation tick, displayed level, starting
lane, next lane, immediate Fire requirement, and threat keys. It is consumed
within the same `GetInput` call. It is rejected when tick, level, or starting
lane no longer matches. It is not retained as a route or persistent mode.

Movement uses the existing `MoveOneLaneTo` input conversion and actual player
movement projection. Open/closed boundary reachability is checked by
`Level.TryGetAdjacentLane`. Shot evaluation now retains the firing lane,
respects actual shot capacity, and distinguishes a required immediate shot
from an existing or later opportunity. Production firing still occurs through
the normal `PlayerInput.Fire` path before movement.

Existing specialized rim-Flipper maneuvers remain authoritative because they
already validate their final-step movement/shot timing. Existing offensive and
emergency Zapper inputs are never replaced.

## Files changed

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- `AI-Logs/Prompts/2026-12-24-execute-validated-ordinary-survival-actions-prompt.md`
- `AI-Logs/Reports/2026-12-24-execute-validated-ordinary-survival-actions-report.md`

## Focused automated validation

Final focused matrix: **PASS 209/209**.

Coverage included:

- safe ordinary action preservation;
- unsafe movement replacement;
- required Fire replacement;
- legal combined movement/Fire behavior;
- next-action-only behavior and subsequent reevaluation;
- open-tube boundary behavior;
- safe offensive pursuit preservation;
- rim-Flipper final-step safety;
- Fuseball rim safety;
- Pulsar avoidance and retreat;
- projectile defense;
- complete-route movement;
- Tanker targeting;
- offensive, emergency, pending-timer, and predictive Zapper safeguards;
- bounded headless terminal-level behavior;
- exact seed 85 and seed 93 decision ticks.

The full adaptive-controller class also completed with **187 relevant passes**
and only its two documented pre-existing 20-life expectation failures:
the active controller intentionally uses the accepted three-life default.

Fresh non-incremental Release build: **PASS**, zero warnings and zero errors.

`git diff --check`: **PASS**.

## Seed 85 deterministic comparison

Baseline from the preceding active-source investigation:

- Level 66, global tick 91701;
- original Fuseball 17 in Lane 12;
- one death;
- Level 99 completed in 151849 updates.

Candidate exact decision contract:

- At tick 91700, snapshot lane 11 and target threat state are reproduced.
- The validated first action moves Lane 11 -> Lane 10.
- No Super Zapper is requested.

Bounded candidate campaign:

- `CompletedThroughTerminalLevel`;
- highest/final Level 99;
- 151854 updates;
- zero deaths;
- 20.790-second execution;
- offensive Zapper decisions: 98;
- emergency Zapper decisions: 0.

Observed outcome: the original Fuseball death at L66/91701 did not occur, and
no replacement death was introduced in this bounded campaign.

## Seed 93 deterministic comparison

Baseline from the preceding active-source investigation:

- Level 73, global tick 102886;
- original Pulsar 27 in Lane 8;
- one death;
- Level 99 completed in 151770 updates.

Candidate exact decision contract:

- At tick 102881, the first validated action moves Lane 8 -> Lane 7.
- At tick 102882, current observable state is reevaluated and the action moves
  Lane 7 -> Lane 6.
- No Super Zapper is requested for either validated ordinary action.

Bounded candidate campaign:

- `CompletedThroughTerminalLevel`;
- highest/final Level 99;
- 151845 updates;
- zero deaths;
- 21.231-second execution;
- offensive Zapper decisions: 96;
- emergency Zapper decisions: 1.

Observed outcome: the controller did not remain in Lane 8 at the reproduced
fatal boundary, the original Pulsar death at L73/102886 did not occur, and no
replacement death was introduced in this bounded campaign.

## Super Zapper disposition

- Predictive last-resort Zapper activation remains last resort.
- Seed 85/93 policy totals are unchanged from the pre-correction candidate:
  offensive `98/96`, emergency `0/1`.
- No unnecessary charge use is added by the ordinary-action correction.
- Existing pending-timer, projectile, target-eligibility, destruction-delay,
  and post-zap route safeguards remain in force.

## Deterministic evidence boundary

These are actual bounded deterministic observations for seeds 85 and 93.
The changed early actions altered later trajectories, as expected, and no
claim is made that later candidate gameplay is identical to baseline.
The prior campaign-wide Zapper totals are policy counters, not simultaneous
available-charge counts; normal level transitions replenish charges.

## Manual acceptance

**MANUAL ACCEPTANCE: PENDING for ordinary survival-action integration.**

Verified PowerShell handoff commands (interactive game not launched):

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 85
dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 93
dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 93 --speed 0.5
```

## Remaining limitations

- Manual gameplay acceptance remains pending.
- Validation is intentionally bounded to the focused controller matrix and
  seeds 85/93 requested by this milestone; no broad seed sweep was run.
- No unrelated baseline assertion was rewritten.
- The accepted adaptive controller remains the baseline outside this narrow
  ordinary-action integration correction.

## Git disposition

- No stage, commit, or push.
- No Git closeout performed.
- Unrelated worktree contents preserved.
