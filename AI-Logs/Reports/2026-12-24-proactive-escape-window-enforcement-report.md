# Proactive Escape-Window Enforcement

Status: **CANDIDATE IMPLEMENTATION / PARTIAL VALIDATION / MANUAL ACCEPTANCE PENDING**

## Summary

- Added a narrow proactive ordinary-action override to the adaptive Test
  Player.
- The ordinary offensive action remains authoritative when it is survivable.
- A proposal is replaced only when the existing 60-update evaluator finds a
  route from the current state but no survivable continuation after the
  proposed next input.
- Only the route's first validated action is emitted. The next update
  reevaluates from fresh production state.
- Compatible ordinary Fire is retained when the combined movement/Fire action
  remains survivable.
- Production gameplay, Super Zapper mechanics, enemy behavior, collision, RNG,
  recording, and MAME integration were not changed.
- No stage, commit, push, or interactive game launch occurred.

## Starting state

- Active branch: `master`.
- HEAD: `74381e745c9011a3d39567b91a55125b62b3fa32`.
- Upstream: `origin/master`.
- The current tracked candidate and all unrelated tracked/untracked work were
  preserved.
- Frozen accepted production range remains Levels 1-99; Level 99 is terminal
  and Level 100+ is unsupported.
- The task's exact prompt is saved in
  [2026-12-24-proactive-escape-window-enforcement-prompt.md](../Prompts/2026-12-24-proactive-escape-window-enforcement-prompt.md).

## Decision design

The 14-update gate remains the fast near-term path for existing validated
ordinary actions. If that gate has not activated, the controller first checks
for a credible production-derived threat in updates 15-60 in the player's
current and adjacent lanes. Only that narrower long-horizon condition permits
the 60-update route search.

The proactive decision is:

1. A validated route exists from the current observable state.
2. The ordinary proposed input is not survivable under the existing
   60-update evaluator.
3. The current route's first movement is legal and executable.
4. The first validated movement is emitted; the remainder of the route is
   discarded.
5. Fresh state determines the next decision on the following update.

This proves that waiting loses the route without relying on an arbitrary danger
score or future RNG outcome. A merely visible or distant hazard does not
intervene when the ordinary input remains survivable.

The predictive Super Zapper path now also explicitly defers when a
non-Zapper 60-update movement route exists. Zapper therefore remains a
last-resort mechanism; this change does not alter its activation timing,
eligibility, charges, delays, or source ordering.

## Files changed by this milestone

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- `AI-Logs/Prompts/2026-12-24-proactive-escape-window-enforcement-prompt.md`
- `AI-Logs/Reports/2026-12-24-proactive-escape-window-enforcement-report.md`

## Focused automated validation

### PASS

- New focused matrix: **4/4**.
- Survival/offense regression selection: **323/323**.
  - ordinary validated actions;
  - proactive escape;
  - predictive Super Zapper;
  - open-tube endpoints;
  - short complete routes;
  - Tanker targets;
  - Pulsar behavior;
  - projectile defense.
- Fresh non-incremental Release build: **0 warnings, 0 errors**.
- `git diff --check`: **PASS** (only unrelated pre-existing line-ending
  warnings for modified durable documents).

The new tests establish:

- a route exists now while waiting closes it;
- only the first executable movement is selected;
- the next update reevaluates;
- ordinary offense is unchanged when waiting keeps a route;
- compatible Fire is preserved;
- no persistent route/camping state is retained;
- open-tube movement uses the production legal endpoint;
- Super Zapper is not requested for a viable ordinary route.

## Seed 1 deterministic validation

At global tick `102062`, the candidate selected Lane `0 -> 1`.

At global tick `102063`, fresh state was reevaluated and selected Lane
`1 -> 2`. The test observed no Super Zapper request on either reproduced
decision. The proactive counter advanced once because the second movement was
handled through the ordinary re-evaluation path.

Bounded campaign:

```text
HEADLESS-ADAPTIVE-CAMPAIGN seed=1 start=1
outcome=CompletedThroughTerminalLevel
ticks=151337
simulatedSeconds=2522.283
elapsed=74.22s
level=99
highestLevel=99
score=1292763
lives=67
deaths=0
```

Actual deterministic result: the original Level 72 fatal event was avoided,
the campaign completed the terminal Level 99 boundary, and no replacement
death occurred. Super Zapper was not consumed by the reproduced proactive
decision.

The headless CLI does not currently emit Fire decisions, target switches,
lane-transition totals, proactive-move totals, or offensive/emergency Zapper
campaign totals. Those comparisons were not fabricated.

## Historical and offense regression disposition

Validation status: **PARTIAL**.

- The 33 historically fatal seeds were **not rerun** within the 30-minute task
  wall-clock bound. Their prior result remains historical baseline evidence
  only: 33 campaigns and 35 historical deaths completed without candidate
  deaths under the preceding ordinary-survival candidate.
- The ten previously successful seeds, including broader seed 1 behavior
  metrics, were **not rerun as a group**.
- A full `VisibleAdaptivePlayerTests` class run was stopped after seven
  minutes without completed output; it is **CANCELED**, not a pass.
- The focused 323-test matrix provides coverage of the affected controller
  mechanics but does not replace the requested historical campaign sweep.

No claim is made that offense, score trajectories, target switches, or Zapper
usage are unchanged across the 43 historical campaigns. The new correction is
state-based and contains no seed, level, lane, Tanker identity, Fuseball
identity, or historical-tick condition.

## Remaining limitations

- Historical 33-seed protection remains unexecuted for this candidate.
- Previously successful ten-seed protection remains unexecuted for this
  candidate, except focused seed 1 completion.
- Campaign-level offensive and Zapper comparison counters were unavailable
  from the existing headless output.
- Manual gameplay acceptance remains pending.
- No interactive game was launched.

## Manual acceptance

**MANUAL ACCEPTANCE: PENDING for proactive escape-window enforcement.**

Verified PowerShell commands from the actual project root:

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 1
dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 1 --speed 0.5
```

## Git disposition

- Unrelated tracked and untracked worktree contents preserved.
- No staging, commit, push, reset, clean, stash, or alternate worktree.
- The task prompt and this report are the only new AI-Log records created for
  this milestone.
- The accepted adaptive controller remains the baseline outside this focused
  candidate correction.
