# Tempest C#: Level 92 Death and Repeated Tanker Attack Investigation

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token beginning with `TEMPEST-END-` appears on a line by itself.

The token may contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## 1. Objective

Conduct a bounded, read-only diagnostic investigation of two separate adaptive Test Player observations:

1. A Blaster death observed on Level 92 during a campaign started at Level 65 with seed 4225.
2. Repeated unsuccessful attacks against individual Tankers, sometimes requiring three or four targeting attempts before destruction.

Reuse existing headless adaptive gameplay and death telemetry.

Do not modify Test Player strategy.

Do not modify production gameplay.

Do not implement corrections.

Do not perform Git staging, commit, or push.

The deliverable is a concise evidence-based investigation report.

## 2. Accepted baseline

Review the current relevant implementation and:

`AI-Logs/Reports/2026-12-23-headless-full-campaign-death-telemetry-report.md`

`AI-Logs/Reports/2026-12-23-predictive-fuseball-rim-arrival-safety-report.md`

Consult other reports only when necessary.

### Manual acceptance

Neal has manually tested the adaptive Test Player through all 99 levels.

The recent predictive Fuseball rim-arrival safety correction produced a death-free Level 1–99 campaign using seed 4225.

The same seed and Level 1 start also completed without deaths in automated headless validation.

The accepted controller remains highly effective.

Do not reopen accepted targeting, movement, or defensive strategies without concrete evidence.

### New observation

Neal subsequently started the visible Test Player with:

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 65 --test-player-seed 4225`

He observed a Blaster death on Level 92.

The cause appeared to be a Fuseball, but this has not been confirmed by production telemetry.

This investigation must establish the actual cause.

## 3. Part A: Reproduce the Level 92 death

Use the existing headless adaptive campaign runner.

### Required configuration

- Starting level: 65.
- Terminal level: 99.
- Seed: 4225.
- Starting lives: 20.
- Normal damage.
- Invincibility disabled.
- Existing accepted adaptive controller.

Run the campaign continuously from Level 65.

Do not substitute a direct Level 92 start.

Preserve normal level transitions, RNG progression, and campaign state.

### Execution bounds

Use the existing 12,000-update-per-level bound.

Apply an explicit process-duration timeout.

The prior Level 1–99 headless campaign completed in approximately eight seconds, but do not assume this run will have identical execution time.

Record actual wall-clock duration.

Do not launch the interactive game.

## 4. Death-event evidence

Use the existing development-only death telemetry.

For every death, record:

- Starting seed.
- Starting level.
- Current level.
- Global simulation tick.
- Level-relative tick.
- Blaster lane and depth.
- Production collision cause.
- Responsible enemy or projectile identity.
- Threat lane and depth.
- Relevant movement state.
- Controller target.
- Active maneuver.
- Recent movement and firing decisions.
- Player-shot availability.
- Super Zapper charges.
- Relevant nearby hazards.

### Level 92 focus

If a Level 92 death occurs, determine:

1. Confirmed production cause.
2. Whether a Fuseball was responsible.
3. Whether the Blaster was stationary or moving.
4. Whether a Fuseball was approaching or occupying the rim.
5. Whether the controller's earliest-collision prediction was correct.
6. Whether production update ordering was respected.
7. Whether a safe alternative existed.

Do not infer avoidability merely because another movement direction was available.

A proposed alternative must be evaluated against actual production timing and collision rules.

### If the death does not reproduce

Report that explicitly.

Compare the headless and visible execution paths for material differences only when necessary.

Do not repeatedly rerun the same campaign without a reason.

Do not modify gameplay or RNG behavior to force reproduction.

## 5. Part B: Repeated Tanker attacks

Neal has observed individual Tankers being targeted three or four times before destruction.

The behavior is especially noticeable when Tankers are deep inside the tube.

Subsequent attacks often become more successful as the Tanker approaches the rim.

### Working hypothesis

A Tanker may be ineligible to fire when the controller calculates its attack.

However, during Blaster movement, firing, or player-shot travel, the Tanker may become eligible and fire another projectile.

That projectile may intercept a Blaster shot, allowing the Tanker to survive.

This is a hypothesis, not an established cause.

Do not assume it is correct.

## 6. Inspect existing Tanker shot planning

Examine the current controller and production code for:

1. Tanker targeting.
2. Tanker firing eligibility.
3. Tanker firing cooldown or holdoff.
4. Enemy-projectile creation.
5. Player-shot travel.
6. Player-shot/enemy-projectile collision.
7. Existing projectile obstruction prediction.
8. Planned player-shot count.
9. Actual firing sequence.
10. Tanker target commitment and release.

Use the current production code as the authority.

Do not reopen broad ROM or MAME timing investigations.

Do not change enemy firing cadence.

Do not modify Tanker health.

A Tanker requires one successful player-shot hit.

## 7. Analyze the complete attack interval

For each representative Tanker attack, consider the interval from:

- Initial targeting decision.
- Blaster movement toward the firing lane.
- First player-shot issuance.
- Final planned shot issuance.
- Player-shot travel.
- Expected Tanker interception.

Determine whether the controller considers the possibility of additional Tanker fire during this entire interval.

### Important distinction

**A Tanker being ineligible to fire at the targeting decision does not necessarily prove it cannot fire before the attack resolves.**

Determine whether production state can conclusively rule out another shot during the relevant interval.

Do not inspect future random-number outcomes.

Do not assume another shot will occur merely because it is possible.

## 8. Representative Tanker attack telemetry

Use existing telemetry where possible.

For representative attacks, capture:

- Tanker identity.
- Level.
- Seed.
- Tanker depth at initial selection.
- Tanker movement speed.
- Firing eligibility at selection.
- Relevant firing cooldown or holdoff.
- Existing enemy projectiles in the lane.
- Planned player-shot count.
- Actual player shots issued.
- Existing player shots in flight.
- New Tanker projectiles fired during the attack.
- Confirmed player-shot/projectile interceptions.
- Player-shot capacity and reload constraints.
- Whether the Tanker was destroyed.
- Whether another attack was required.
- Why the controller released or retained its target commitment.

### Repeated attacks

Where practical, track the same Tanker across consecutive targeting attempts.

Distinguish:

1. A failed attack because shots were intercepted.
2. A failed attack because the firing plan was insufficient.
3. A failed attack because the target moved.
4. A failed attack because the controller abandoned the plan.
5. A failed attack because of shot-capacity or reload constraints.
6. An attack whose outcome remains uncertain.

Do not classify a failed attack without supporting evidence.

## 9. Keep both investigations separate

The Level 92 death and repeated Tanker attacks may be unrelated.

Do not assume a failed Tanker attack caused the death.

If Tanker activity appears in the death-event history, report it as contextual evidence.

Only establish a causal relationship when the production collision and controller-decision evidence supports it.

## 10. Bounded investigation procedure

### Step 1

Run the Level 65–99 campaign using seed 4225.

Capture death telemetry and actual execution time.

### Step 2

Analyze any Level 92 death.

Use the existing rolling history and production collision classification.

### Step 3

Inspect Tanker attack planning and relevant production firing behavior.

### Step 4

Extract a small number of representative Tanker attacks from the same campaign when possible.

### Step 5

If the campaign contains no useful repeated Tanker attack, use one additional bounded deterministic scenario.

Do not launch a broad statistical study.

Do not repeatedly run full campaigns merely to collect more examples.

### Stop conditions

Stop when:

- The death cause is established or the reproduction limitation is clear.
- Representative Tanker attack behavior is sufficiently explained.
- Remaining uncertainty is explicitly identified.

Do not continue investigating merely to produce a more elaborate report.

## 11. Evidence classification

Clearly distinguish:

### Confirmed production facts

Actual collision, movement, firing, and update-order behavior.

### Recorded controller decisions

Target selection, planned shots, issued shots, movement, and plan termination.

### Deterministic observations

Events reproduced during bounded headless gameplay.

### Hypotheses

Possible explanations not established by the evidence.

### Recommendations

Potential future corrections, if justified.

Do not present a hypothesis as a confirmed root cause.

Do not claim that a different firing plan would have destroyed the Tanker unless production timing supports that conclusion.

## 12. Repository and scope protection

Inspect starting Git status.

Preserve unrelated tracked and untracked work.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not modify:

- Adaptive targeting.
- Fuseball avoidance.
- Tanker targeting.
- Enemy firing cadence.
- Production collision.
- Enemy movement.
- RNG.
- Super Zapper.
- Level progression.
- Recorded-input formats.
- MAME MCP.
- ROM/reference assets.

Do not reopen historical enemy-firing pilot work.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

All potentially long operations must have explicit time, tick, iteration, or process bounds.

Stop stalled operations rather than waiting indefinitely.

Do not report canceled, blocked, or timed-out commands as passed.

## 13. Validation

This is an investigation-only milestone.

Do not modify production or controller code.

Use existing headless telemetry and tests.

If no source changes are necessary, do not run a fresh full solution build merely for reassurance.

Perform only focused validation needed to establish trustworthy diagnostic results.

Run `git diff --check` if files are modified for the authorized report.

Do not launch the interactive game.

Neal has already performed visible gameplay testing.

## 14. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired investigation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

The report must include:

### A. Level 92 death

1. Exact campaign configuration.
2. Reproduction result.
3. Death level and tick.
4. Confirmed collision cause.
5. Relevant controller decisions.
6. Fuseball movement and safety state, if applicable.
7. Whether a safe alternative was established.
8. Remaining uncertainty.

### B. Tanker attacks

1. Relevant production firing rules.
2. Existing controller shot-planning behavior.
3. Representative repeated-attack evidence.
4. Existing projectile obstructions.
5. New projectiles fired during attacks.
6. Confirmed player-shot interceptions.
7. Planned versus actual shots.
8. Reasons attacks failed, where established.
9. Whether a future correction is justified.

### C. Validation and disposition

1. Headless execution time.
2. Determinism findings.
3. Focused validation performed.
4. Confirmation that gameplay and controller code remained unchanged.
5. Unrelated worktree preservation.
6. Concise recommended next step.

Do not create excessive raw logs.

Do not modify durable behavior specifications because this task accepts no new gameplay behavior.

## 15. Completion criteria

The investigation is complete when:

1. The exact Level 65/seed 4225 campaign is executed headlessly.
2. The Level 92 death is reproduced or its non-reproduction is documented.
3. Any recorded death has a production-derived cause.
4. Relevant controller decisions are examined.
5. Representative Tanker attacks are analyzed.
6. Tanker firing eligibility over the attack interval is understood.
7. Projectile interceptions are distinguished from speculation.
8. Repeated attack causes are identified where evidence permits.
9. The two investigations remain separate.
10. No gameplay or controller strategy changes are made.
11. Existing accepted behavior is preserved.
12. A concise evidence-based report is saved.
13. Unrelated worktree contents remain preserved.
14. No Git commit or push occurs.

Stop after the bounded investigation and reporting.

Neal will review the findings before deciding whether either issue justifies a separate correction.

TEMPEST-END-LEVEL-92-DEATH-AND-TANKER-ATTACK-INVESTIGATION