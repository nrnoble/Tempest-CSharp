# Tempest C#: Open-Rim Maneuver Ownership Correction

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided token beginning with `TEMPEST-END-` appears on a line by itself and contains only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action and explain why.

## 1. Objective

Implement one narrowly scoped controller lifecycle correction:

**When a rim-Flipper offensive maneuver takes ownership of movement, cancel any obsolete active open-rim defensive route.**

The existing controller can retain an active defensive route after another maneuver changes the Blaster's lane.

When the old route later resumes, it may request a non-adjacent lane transition and throw an exception.

Correct the maneuver-ownership inconsistency.

Do not change targeting priorities.

Do not weaken offensive gameplay.

Do not redesign movement planning.

Do not modify production gameplay.

Do not perform Git closeout, commit, or push.

## 2. Investigation authority

Read:

`AI-Logs/Reports/2026-12-24-seed-220-open-rim-defense-exception-investigation-report.md`

The investigation established the exact failure:

- Decimal seed: 220.
- Starting level: 1.
- Fatal exception level: 91.
- Global simulation tick: 133529.
- Level-relative tick: 721.
- Open tube with 15 playable lanes.
- Actual Blaster lane: 11.
- Requested destination: 8.
- Exception: non-adjacent lane transition.

### Confirmed decision sequence

At tick 133525:

- The Blaster moved from Lane 10 to Lane 9.
- An open-rim defensive route `[9,8,7]` was created.
- The route index advanced to 1.

At tick 133526:

- A rim-Flipper offensive maneuver took movement ownership.
- The Blaster moved from Lane 9 to Lane 10.
- The defensive route remained active.

At tick 133527:

- The offensive maneuver moved the Blaster from Lane 10 to Lane 11.

At tick 133528:

- The offensive maneuver fired from Lane 11.

At tick 133529:

- The offensive maneuver ended.
- The stale defensive route resumed.
- It attempted Lane 11 → Lane 8.
- `MoveOneLaneTo` correctly rejected the non-adjacent transition.

**The root cause is stale defensive-route ownership after offensive takeover.**

The recent validated ordinary-action and proactive escape-window corrections did not generate the conflicting offensive movement.

Do not roll them back.

## 3. Accepted baseline

The adaptive Test Player is manually accepted as highly effective.

Recent accepted improvements include:

- Predictive last-resort Super Zapper defense.
- Execution of validated ordinary survival actions.
- Proactive escape-window enforcement.

The controller's aggressive offensive strategy is central to its success.

The guiding principle remains:

**Defensive systems protect aggressive offense; they must not replace it.**

Preserve:

- Aggressive Tanker targeting.
- Aggressive Flipper and rim-Flipper targeting.
- Fuseball targeting.
- Spiker interception.
- Pulsar targeting and avoidance.
- Complete-route movement planning.
- Existing rim-Flipper defense.
- Enemy-projectile defense.
- Safe exits.
- Super Zapper policies.
- Deterministic seed behavior.
- Three starting lives by default.
- `--lives N`.
- Continuous visible gameplay.
- Recording and playback.
- Bounded headless execution.

Do not reopen accepted strategy development.

## 4. Use current active source

Use the current working source, including existing uncommitted changes.

Do not substitute:

- An archived commit.
- A clean Git export.
- A separate worktree.
- A historical executable.
- Stale compiled artifacts.

Do not investigate unrelated uncommitted changes.

Do not reset, clean, stash, or reconcile the worktree.

Inspect only the relevant controller lifecycle and focused tests.

Preserve all unrelated tracked and untracked files.

## 5. Primary correction: Cancel obsolete defensive route

Inspect:

- `TryGetRimFlipperOffensiveInput`
- `TryContinueOpenRimDefenseManeuver`
- `ActiveOpenRimDefenseManeuver`
- Relevant maneuver creation and continuation logic.

When a rim-Flipper offensive maneuver commits to an actual movement action:

1. Identify any active open-rim defensive route.
2. Cancel or invalidate that defensive route.
3. Preserve the offensive maneuver.
4. Execute the offensive movement normally.
5. Do not allow the obsolete defensive route to resume afterward.

Apply the ownership rule when:

- A new rim-Flipper offensive maneuver begins moving.
- An existing rim-Flipper offensive maneuver continues moving.

Do not cancel a defensive route merely because an offensive target was considered.

Cancel only when the offensive maneuver actually takes movement ownership.

Use the smallest maintainable lifecycle change.

Do not introduce a new maneuver-management framework.

## 6. Preserve valid defensive maneuvers

An open-rim defensive route should remain active when it continues to own movement.

Do not cancel valid routes unnecessarily.

Preserve:

- Existing defensive route construction.
- Legal adjacent movement.
- Route-index advancement.
- Route completion.
- Open-tube endpoint handling.
- Rim-Flipper defensive firing.
- Existing short-route and pivot behavior.

Do not modify route geometry or movement timing.

## 7. Movement-override consistency

The investigation also identified a general lifecycle safeguard:

**Any movement action that replaces the next step of an active route must not leave that route available for stale continuation.**

Apply this principle narrowly to the relevant existing override paths:

- Rim-Flipper offensive movement.
- Validated ordinary survival movement.
- Proactive escape-window movement.

Inspect whether the latter two paths already cancel displaced route ownership.

If they do, preserve the existing behavior.

If a directly equivalent stale-route lifecycle defect exists, make the smallest necessary consistency correction.

Do not broaden this task into a general movement redesign.

Do not change how survival actions are selected.

## 8. Preserve the movement invariant

Keep the existing `MoveOneLaneTo` adjacency validation.

Do not:

- Remove the exception.
- Suppress invalid movement.
- Silently skip illegal transitions.
- Substitute an arbitrary adjacent lane.
- Recalculate unrelated routes merely to avoid the exception.

The objective is to prevent invalid route state from reaching the movement guard.

The guard should remain available to detect future defects.

## 9. Preserve aggressive offense

The correction must not:

- Reduce rim-Flipper targeting priority.
- Cancel a valid offensive maneuver.
- Delay offensive pursuit unnecessarily.
- Introduce persistent defensive retreat.
- Increase stationary behavior.
- Cause repeated route replanning.
- Increase Super Zapper usage.
- Change Tanker or other enemy targeting.

When offense legitimately takes movement ownership, offense should proceed.

After the maneuver ends, normal controller decision-making should resume.

Do not revive the canceled defensive route.

## 10. Focused automated tests

### Confirmed failure mechanism

Verify:

1. An open-rim defensive route begins from Lane 10.
2. Its first step moves to Lane 9.
3. A rim-Flipper offensive maneuver takes over.
4. The defensive route is canceled.
5. Offensive movement continues through legal adjacent lanes.
6. The offensive maneuver completes.
7. The canceled route cannot resume.
8. No non-adjacent movement is requested.

### Route lifecycle

Verify:

1. Valid defensive routes continue normally without takeover.
2. Route indices advance only for executed route steps.
3. New offensive movement invalidates conflicting defense ownership.
4. Continued offensive movement does not retain conflicting defense ownership.
5. Validated ordinary-action overrides invalidate displaced routes when necessary.
6. Proactive escape-window overrides obey the same ownership invariant.
7. Maneuver completion returns to ordinary controller selection.
8. No persistent defensive camping or oscillation is introduced.

### Regression protection

Run focused tests covering:

- Open-rim Flipper offense.
- Open-rim Flipper defense.
- Open-tube endpoint movement.
- Complete-route planning.
- Validated ordinary survival actions.
- Proactive escape-window enforcement.
- Super Zapper.
- Bounded headless execution.

Avoid unrelated full solution suites.

## 11. Seed 220 deterministic validation

Run the accepted headless Test Player using:

- Starting level: 1.
- Decimal seed: 220.
- Starting lives: 3.
- Normal damage.
- Normal bonus-life behavior.
- Invincibility disabled.

Preserve natural level progression and RNG continuity.

Do not start directly at Level 91.

### Required checkpoint

Verify that:

1. The original defensive route begins normally.
2. Rim-Flipper offense takes movement ownership at the corresponding encounter.
3. The obsolete defensive route is canceled.
4. The controller passes the former exception at global tick 133529.
5. No invalid non-adjacent transition occurs.
6. Offensive behavior continues normally.

Do not require exact later gameplay trajectories to match after the correction changes decisions.

### Complete campaign

Continue through Level 96 using existing simulation bounds.

Record:

- Completion outcome.
- Highest level reached.
- Death count.
- Simulation updates.
- Execution duration.
- Any new exception.
- Relevant offensive and defensive activity.

A normal gameplay death is not equivalent to a controller exception.

Do not require zero deaths as a condition for proving the lifecycle correction.

## 12. Small regression sample

After seed 220 passes, run a small bounded sample of previously successful seeds.

Include representative open-tube gameplay.

Use existing focused tests and deterministic infrastructure.

Do not repeat the entire 50-death stress test.

Do not automatically run all historical death seeds unless a concrete regression requires it.

The purpose is to verify that the ownership correction does not disrupt ordinary offensive and defensive maneuvers.

## 13. Execution bounds

Use existing per-level and campaign simulation limits.

All long operations must have explicit process-duration or hang timeouts.

Keep validation proportional to the small lifecycle change.

Do not run broad solution test suites.

Do not launch the interactive game.

Neal will perform any desired manual verification.

If validation becomes blocked, stop safely and report the exact limitation.

Do not substitute stale binaries.

## 14. Repository protection

Inspect starting Git status only to protect existing work.

Do not investigate unrelated uncommitted changes.

Preserve all unrelated tracked and untracked files.

Do not:

- Reset.
- Clean.
- Stash.
- Delete unrelated files.
- Create another worktree.
- Stage.
- Commit.
- Push.

Do not modify:

- Production gameplay.
- Enemy movement or firing.
- Collision.
- Super Zapper mechanics.
- RNG algorithms.
- Recorded-input formats.
- MAME MCP.
- ROM/reference assets.

Do not reopen historical enemy-firing pilot work.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

## 15. Build and verification

Run a fresh Release build.

Run:

`git diff --check`

Verify that implementation changes are limited to:

- Maneuver ownership and route invalidation.
- Narrowly necessary focused tests.
- Relevant development documentation.

Do not modify production gameplay.

Do not change offensive targeting priorities.

## 16. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. Confirmed stale-route lifecycle defect.
3. Exact cancellation condition.
4. How valid defensive routes remain preserved.
5. How offensive takeover remains authoritative.
6. How movement overrides preserve route ownership.
7. Focused test results.
8. Seed 220 reproduction and corrected outcome.
9. Small regression sample results.
10. Release build result.
11. Remaining limitations.

Clearly distinguish implementation facts from manual acceptance.

Mark:

**MANUAL ACCEPTANCE: PENDING for the maneuver-ownership correction.**

The previously accepted controller strategy remains unchanged.

## 17. Manual launch command

Provide the verified PowerShell command:

`dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 220`

Do not launch the interactive game.

Neal will perform manual verification if desired.

## 18. Completion criteria

The candidate is ready for manual acceptance when:

1. Rim-Flipper offensive movement cancels conflicting open-rim defense ownership.
2. Canceled defensive routes cannot resume.
3. Valid defensive routes remain functional.
4. `MoveOneLaneTo` adjacency validation remains intact.
5. Seed 220 passes the original exception point.
6. Seed 220 completes a bounded Level 1–96 campaign without controller exceptions.
7. Aggressive offensive behavior remains unchanged.
8. Focused automated tests pass.
9. Release build succeeds.
10. Unrelated worktree contents remain preserved.
11. The implementation report is complete.

Do not perform Git closeout.

Do not resume the 50-death stress test.

Stop after focused implementation, bounded validation, and reporting.

Neal will determine final manual acceptance.

TEMPEST-END-OPEN-RIM-MANEUVER-OWNERSHIP-CORRECTION