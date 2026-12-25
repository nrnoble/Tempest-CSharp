# Tempest C#: Seed 220 Open-Rim Defense Exception Investigation

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided token beginning with `TEMPEST-END-` appears on a line by itself and contains only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action and explain why.

## 1. Objective

Conduct a narrowly scoped, read-only investigation of the adaptive Test Player exception encountered during the 50-death headless stress test.

The exception occurred on decimal seed 220.

Reported error:

`System.InvalidOperationException: Adaptive Test Player attempted a non-adjacent lane transition.`

The call path was:

- `VisibleAdaptivePlayerController.Step`
- `AdaptiveOffensivePlayerPolicy.GetInput`
- `TryGetDefensiveInput`
- `TryContinueOpenRimDefenseManeuver`
- `MoveOneLaneTo`

Determine the exact cause of the invalid movement request.

Identify whether a stored open-rim-defense route became inconsistent with the Blaster's actual lane.

Determine whether the recently implemented validated ordinary-action or proactive escape-window corrections contributed.

Recommend the smallest justified correction.

**Do not implement a fix.**

Do not modify production gameplay.

Do not modify the accepted controller strategy.

Do not perform Git closeout, commit, or push.

## 2. Investigation authority

Read:

`AI-Logs/Reports/2026-12-24-fifty-death-adaptive-survival-stress-test-report.md`

Consult the associated JSON results for the exception details.

The stress test established:

- Seeds 217–219 completed Levels 1–96 without deaths.
- Seed 220 triggered an unhandled controller exception.
- The exception was not a gameplay death.
- The experiment correctly stopped.
- The 50-death objective remains incomplete.

Do not reopen the earlier completed campaigns.

Do not investigate unrelated gameplay deaths.

## 3. Accepted baseline

The adaptive Test Player is manually accepted as highly effective.

Recent accepted improvements include:

- Predictive last-resort Super Zapper defense.
- Execution of validated ordinary survival actions.
- Proactive escape-window enforcement.

Neal has manually confirmed that the recent corrections eliminated the observed deaths without noticeably weakening offensive behavior.

The guiding principle remains:

**Defensive systems protect aggressive offense; they must not replace it.**

Preserve:

- Aggressive Tanker targeting.
- Aggressive Flipper and rim-Flipper targeting.
- Fuseball targeting.
- Spiker interception.
- Pulsar targeting and avoidance.
- Complete-route movement planning.
- Enemy-projectile defense.
- Safe exits.
- Existing Super Zapper policies.
- Three starting lives by default.
- Deterministic seed behavior.
- Recording and playback.
- Bounded headless execution.

Do not redesign these systems.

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

Inspect only the relevant adaptive controller, route lifecycle, movement conversion, and focused tests.

Preserve all unrelated tracked and untracked files.

## 5. Reproduce seed 220

Use the existing deterministic headless Test Player.

Configuration:

- Starting level: 1.
- Decimal seed: 220.
- Starting lives: 3.
- Normal damage.
- Normal bonus-life behavior.
- Invincibility disabled.
- Current active controller strategy.
- Natural level progression.

Do not start directly at the level where the exception occurred.

Preserve RNG continuity.

Stop immediately when the exception is reproduced.

Use existing per-level simulation bounds and an explicit process-duration timeout.

Do not launch the interactive game.

If the exception does not reproduce, report the exact configuration and limitation rather than changing source baselines.

## 6. Capture the exact failure state

At the exception, record:

- Displayed level.
- Global simulation tick.
- Level-relative tick.
- Tube type and open/closed state.
- Blaster's actual lane.
- Blaster's lane position.
- Requested destination lane.
- Whether the destination is legally adjacent.
- Active controller target.
- Active defensive maneuver.
- Stored route.
- Route index.
- Route starting lane.
- Route destination.
- Expected next movement.
- Actual preceding movement input.

Capture the exact exception and stack trace.

Do not infer missing values.

## 7. Reconstruct the preceding decision sequence

Capture a small bounded history preceding the exception.

Prefer approximately 30–60 simulation updates.

Expand only if a specific earlier decision is necessary to explain the route mismatch.

Determine:

1. When the open-rim-defense maneuver was created.
2. Which lane the Blaster occupied at creation.
3. Which route was stored.
4. How the route index advanced.
5. Which movements were actually executed.
6. Whether another defensive action interrupted the maneuver.
7. Whether a validated ordinary survival action overrode movement.
8. Whether proactive escape-window enforcement changed the Blaster's lane.
9. Whether the maneuver remained active after that change.
10. When the stored next route lane ceased to be adjacent.

Identify the first update where the stored route and actual Blaster position became inconsistent.

Do not assume that an override caused the problem merely because the exception followed recent controller changes.

## 8. Inspect route lifecycle and invariants

Inspect the relevant implementation of:

- `TryContinueOpenRimDefenseManeuver`
- `MoveOneLaneTo`
- Defensive maneuver creation.
- Route advancement.
- Route completion.
- Route cancellation.
- Defensive interruption.
- Validated ordinary-action integration.
- Proactive escape-window enforcement.

Determine which invariant was violated.

Possible explanations include:

### A. Stale route after movement override

Another controller action changed the Blaster's lane while the stored maneuver remained active.

### B. Incorrect route-index advancement

The route index advanced without the expected movement being executed.

### C. Route constructed from an incorrect starting lane

The route was valid for a different lane than the actual Blaster position.

### D. Open-tube boundary handling

A route assumed a lane transition that is not legal at the tube endpoint.

### E. Maneuver lifecycle inconsistency

A canceled or interrupted maneuver was later resumed incorrectly.

### F. Other demonstrated cause

Report any different mechanism established by the evidence.

Do not force the result into one of the proposed categories.

## 9. Distinguish detection from correction

The existing `MoveOneLaneTo` exception protects a movement invariant.

Do not recommend simply removing that exception.

Do not silently ignore invalid movement.

Do not substitute an arbitrary adjacent lane.

Do not suppress the exception without addressing the underlying route-state inconsistency.

The correct future implementation should preserve valid movement and restore consistent controller state.

## 10. Evaluate possible minimal corrections

After establishing the root cause, recommend the smallest justified correction.

Potential approaches include:

- Invalidate a stored route when an external movement override changes its expected starting lane.
- Revalidate adjacency before advancing a stored maneuver.
- Recalculate the remaining route from the actual Blaster lane.
- Correct route-index advancement to reflect actual executed movement.
- Cancel an interrupted maneuver and resume ordinary target selection.

These are candidate approaches, not authorized implementation instructions.

For each relevant option, explain:

1. Which invariant it restores.
2. Why it addresses the confirmed root cause.
3. Whether it preserves the intended defensive maneuver.
4. Whether it affects aggressive offensive targeting.
5. Whether it could introduce repeated replanning or oscillation.
6. What focused tests would be necessary.

Prefer the smallest maintainable correction.

Do not introduce a new movement architecture.

## 11. Regression considerations

Identify the minimum focused tests needed for a future implementation.

Include:

- Seed 220 deterministic reproduction.
- Open-tube endpoint movement.
- Stored route interruption.
- Route-index correctness.
- Validated ordinary-action override.
- Proactive escape-window override.
- Existing rim-Flipper defense.
- No invalid non-adjacent movement.
- Normal offensive targeting after maneuver cancellation.
- No persistent defensive camping.

Do not implement or run a broad regression suite during this read-only investigation.

## 12. Execution bounds

Keep the investigation tightly bounded.

- Reproduce only seed 220.
- Stop at the first exception.
- Use an explicit process-duration timeout.
- Use existing simulation bounds.
- Avoid repeated full campaigns.
- Prefer one deterministic reproduction plus targeted state inspection.
- Stop when the root cause is established.

Do not run another 50-death stress test.

Do not launch the interactive game.

Do not require Neal to provide interactive input.

If the investigation stalls or validation becomes blocked, stop safely and report the limitation.

## 13. Repository protection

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

Do not investigate unrelated uncommitted changes.

Do not reopen historical enemy-firing pilot work.

Do not modify:

- Production gameplay.
- Adaptive controller strategy.
- Super Zapper mechanics.
- Enemy movement or firing.
- Collision.
- RNG algorithms.
- Recorded-input formats.
- MAME MCP.
- ROM/reference assets.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

Do not substitute stale binaries.

## 14. Reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired investigation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

### Required report sections

**A. Investigation summary**

- Active-source baseline.
- Seed and configuration.
- Reproduction result.
- Exact exception.

**B. Failure state**

- Level and tick.
- Blaster lane.
- Requested lane.
- Stored route and index.
- Active maneuver.

**C. Decision timeline**

- Route creation.
- Executed movement.
- Interruptions or overrides.
- First route-state divergence.
- Exception.

**D. Root cause**

Identify the confirmed invariant violation and its cause.

Distinguish observed facts from hypotheses.

**E. Recommended correction**

Provide the smallest justified implementation approach.

Do not implement it.

**F. Regression safeguards**

List the focused tests required for the future correction.

**G. Repository disposition**

Confirm:

- No controller or production changes.
- Unrelated work preserved.
- No staging, commit, or push.

## 15. Completion criteria

The investigation is complete when:

1. Seed 220 is reproduced from Level 1.
2. The exception level and tick are established.
3. Actual and requested lanes are identified.
4. Stored route and route index are captured.
5. The first route-state inconsistency is identified.
6. The responsible controller decision is established where evidence permits.
7. A minimal correction is recommended.
8. No gameplay or controller changes are made.
9. Unrelated worktree contents remain preserved.
10. The investigation report is complete.

Do not implement a correction.

Do not resume the stress test.

Do not perform Git closeout.

Stop after the focused investigation and reporting.

Neal will review the findings before authorizing implementation.

TEMPEST-END-SEED-TWO-TWENTY-OPEN-RIM-DEFENSE-EXCEPTION-INVESTIGATION