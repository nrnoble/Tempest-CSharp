# Tempest C#: Adaptive Test Player Full-Campaign Headless Death Telemetry

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token beginning with `TEMPEST-END-` appears on a line by itself.

The token may contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## 1. Objective

Implement development-only headless death-event telemetry for the existing adaptive Test Player.

Use the accepted adaptive controller to play a deterministic campaign from Level 1 through Level 99 without opening the interactive game.

Record:

1. Exactly where Blaster deaths occur.
2. What production collision or damage event caused each death.
3. What the controller was doing immediately beforehand.
4. Which threats and defensive options were present.
5. Whether failed Tanker attacks contributed to the situation.

The objective is **diagnosis, not gameplay correction**.

Do not modify Test Player strategy.

Do not change production gameplay mechanics.

Do not automatically fix any discovered deaths.

Do not perform Git closeout, commit, or push.

## 2. Accepted baseline

Review the current implementation and:

`AI-Logs/Reports/2026-12-22-global-offensive-rim-flipper-targeting-report.md`

Consult other reports only when necessary.

### Manual acceptance

Neal has manually tested the Test Player through all 99 levels.

He reports:

- Overall gameplay is exceptionally effective.
- Complete campaigns generally produce only approximately two or three deaths.
- Difficult situations are frequently handled successfully.
- Predictive Spiker interception has improved.
- Safe exit routing works correctly.
- End-of-wave Super Zapper works correctly.
- Global offensive rim-Flipper targeting has improved.
- Rim Flippers are now actively pursued and destroyed.
- In one recent 99-level campaign, no more than approximately three Flippers reached the rim.

Neal considers the global offensive rim-Flipper strategy accepted.

**No further rim-Flipper strategy work is authorized.**

Preserve the accepted controller behavior.

## 3. Why full-campaign reproduction matters

Neal observes that deaths occurring during a Level 1–99 campaign often do not reproduce when starting directly at the level where the death occurred.

They may also fail to reproduce when starting several levels earlier.

The same seed does not necessarily recreate the same state when the starting level changes.

Potential differences include:

- RNG progression.
- Enemy admission history.
- Prior controller actions.
- Accumulated score and lives.
- Super Zapper state.
- Other persistent campaign state.

These are possible explanations, not established causes.

### Required reproduction method

**Run the actual campaign continuously from Level 1 using the selected seed.**

Do not substitute direct-level starts for the primary reproduction.

Preserve normal level transitions and persistent state.

Do not reset the RNG between levels.

Do not alter the controller to make deaths easier to reproduce.

## 4. Reuse existing headless controller infrastructure

Inspect the existing:

- VisibleAdaptivePlayerController.
- AdaptiveOffensivePlayerPolicy.
- Headless gameplay/test infrastructure.
- Existing deterministic seed handling.
- Existing bounded campaign execution.
- Existing diagnostic and telemetry facilities.

Reuse the accepted adaptive controller.

Do not create a second player strategy.

Do not substitute recorded-input playback for adaptive decisions.

The headless run must use the same production game-state update and ordinary player-input mechanisms as the visible adaptive controller.

### Determinism

For the same seed and initial conditions, the headless run should reproduce the same deterministic gameplay sequence.

If the headless and visible execution paths differ materially, identify the difference before interpreting death results.

Do not claim exact visible/headless equivalence without supporting evidence.

## 5. Record death-event information

For every Blaster death, capture a compact diagnostic event.

Include, when available:

- Starting seed.
- Starting level.
- Current level.
- Global simulation tick.
- Level-relative tick.
- Blaster lane.
- Blaster depth.
- Current score.
- Lives before and after death.
- Super Zapper charges.
- Available player-shot capacity.
- Player-shot reload state.
- Active controller target.
- Current planned maneuver.
- Intended movement direction.
- Intended firing action.
- Actual player input.
- Production death or collision cause.
- Responsible enemy or projectile identity.
- Responsible threat lane and depth.
- Relevant hazard state.

### Death-cause classification

Prefer the actual production collision or damage event.

Distinguish:

- Enemy projectile.
- Rim Flipper.
- Fuseball.
- Pulsar.
- Spike.
- Other production collision.
- Unknown or unclassified.

Do not infer the death cause solely from nearby enemies.

If production state does not expose the responsible cause, report UNKNOWN rather than guessing.

## 6. Preserve preceding controller decisions

Maintain a bounded rolling history of recent simulation ticks.

Use approximately 100–200 ticks as an initial practical window, adjusting only if existing infrastructure suggests a better bounded value.

Record compact information such as:

- Tick.
- Level.
- Blaster lane and depth.
- Selected target.
- Planned maneuver.
- Movement command.
- Fire command.
- Super Zapper command.
- Shot availability.
- Relevant nearby threats.
- Important plan changes.
- Relevant collision or hazard predictions.

When a death occurs:

1. Preserve the preceding history.
2. Record the death event.
3. Capture a small amount of post-death context if useful.
4. Continue the campaign normally.

Do not log full game state every tick.

Do not create enormous unbounded telemetry files.

Use a fixed-size rolling buffer.

## 7. Tanker attack observations

Neal has noticed that some Tankers, especially deep inside the tube, require multiple targeting attempts.

The first attack may fail, while subsequent attacks become more successful as the Tanker approaches the rim.

He also suspects that higher-level Tankers may fire more frequently or have different firing opportunities.

These are observations and hypotheses.

Do not assume the cause.

### Diagnostic questions

Determine whether failed Tanker attacks involve:

1. Existing enemy projectiles intercepting player shots.
2. Additional Tanker shots fired after the attack begins.
3. Insufficient planned player shots.
4. Player-shot capacity or reload constraints.
5. Target movement during shot travel.
6. Premature release of the attack commitment.
7. Other production collision or firing behavior.

### Scope restriction

Do not redesign Tanker targeting.

Do not change enemy firing cadence.

Do not reopen historical enemy-firing pilot work.

Collect enough relevant information to distinguish plausible causes when Tanker attacks appear in the death-event history.

Do not launch a separate broad Tanker timing investigation.

## 8. Development-only telemetry design

Prefer minimal instrumentation.

Use existing state exposure where possible.

If additional production information is required, expose it through narrowly scoped read-only diagnostic access.

Do not alter:

- Collision resolution.
- Damage.
- Enemy movement.
- Enemy firing.
- RNG state.
- Player movement.
- Player firing.
- Super Zapper behavior.
- Level progression.

Telemetry must not consume random numbers.

Telemetry must not change controller decisions.

Telemetry must not alter simulation timing or update ordering.

Avoid introducing a general-purpose tracing framework.

## 9. Full-campaign execution

Run at least one deterministic headless campaign:

- Starting level: 1.
- Terminal level: 99.
- Seed: 4225.
- Starting lives: 20.
- Normal damage.
- Invincibility disabled.
- Existing accepted adaptive controller.

Use the existing production terminal boundary.

### Execution bounds

Preserve the existing 12,000-tick per-level limit.

Use the corresponding bounded total campaign limit.

Apply an explicit process-duration timeout.

Do not permit indefinite execution.

Record actual wall-clock elapsed time for the full campaign.

Distinguish:

- Simulation ticks.
- Simulated gameplay duration.
- Actual wall-clock execution time.

### Additional seeds

If the first campaign completes quickly and the telemetry is functioning correctly, run a small number of additional deterministic seeds.

Do not launch a large statistical study.

Do not repeatedly run full campaigns merely to obtain more deaths.

The objective is a useful diagnostic example, not exhaustive failure statistics.

## 10. Death analysis

For each recorded death, report:

1. Level and tick.
2. Confirmed production death cause.
3. Relevant preceding controller decisions.
4. Immediate threat conditions.
5. Available player shots.
6. Super Zapper availability.
7. Whether an ordinary defensive maneuver appears to have been available.
8. Whether a failed Tanker attack contributed.
9. Whether the evidence establishes a specific controller limitation.

### Evidence classification

Clearly distinguish:

- Confirmed production facts.
- Recorded controller actions.
- Deterministic simulation observations.
- Plausible explanations.
- Unresolved questions.

Do not label a death avoidable merely because another action appears possible.

A proposed alternative must be evaluated against actual timing and collision constraints.

Do not claim that a different action would have prevented death without supporting evidence.

## 11. Reproducibility validation

Verify that telemetry does not change deterministic gameplay.

Where practical:

1. Run the same seed twice.
2. Compare outcome.
3. Compare level progression.
4. Compare death levels and ticks.
5. Compare final score and lives.
6. Compare relevant controller actions.

If the results differ, investigate whether telemetry or execution-path differences caused the mismatch.

Keep this investigation bounded.

Do not modify accepted gameplay to force matching results.

### Direct-level comparison

If useful, compare one death-producing full-campaign state with a direct start at the death level using the same seed.

This comparison is optional.

Do not require it if the full-campaign telemetry already explains the event.

Do not attempt to reconstruct arbitrary campaign state through unsupported shortcuts.

## 12. Focused automated validation

Verify:

1. Death events are recorded.
2. Death cause comes from production state when available.
3. Unknown causes remain explicitly unknown.
4. Global and level-relative ticks are correct.
5. Rolling history remains bounded.
6. Relevant controller decisions are preserved.
7. Telemetry does not consume RNG.
8. Telemetry does not modify gameplay.
9. Same-seed runs remain deterministic.
10. Full-campaign bounds are enforced.
11. Timeouts are reported accurately.
12. Existing controller behavior remains unchanged.

Run relevant focused regressions for:

- Adaptive Test Player.
- Player death and reconstruction.
- Enemy projectiles.
- Rim-Flipper collisions.
- Fuseball collisions.
- Pulsar damage.
- Spike collisions.
- Super Zapper.
- Level progression.
- Seed handling.
- Level 99 terminal behavior.

Avoid unrelated full solution suites.

## 13. Repository and scope protection

Inspect starting Git status.

Preserve unrelated tracked and untracked work.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not modify accepted targeting or defensive strategies.

Do not modify production gameplay mechanics.

Do not reopen completed enemy-firing pilot work.

Do not modify MAME MCP.

Do not inspect ROM/reference assets unnecessarily.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

All potentially long operations must have explicit time, tick, iteration, or process bounds.

Stop stalled operations rather than waiting indefinitely.

Do not report canceled, blocked, or timed-out commands as passed.

## 14. Build and verification

Run a fresh Release build.

Run:

`git diff --check`

Verify that task changes are limited to:

- Development-only death telemetry.
- Bounded rolling controller history.
- Necessary read-only diagnostic state exposure.
- Focused tests.
- Relevant development documentation.

Do not change gameplay to make the Test Player survive longer.

## 15. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation/investigation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

The report should include:

1. Files changed.
2. Telemetry design.
3. Death-cause capture method.
4. Rolling-history implementation.
5. Full-campaign seed and configuration.
6. Total simulation ticks.
7. Actual wall-clock execution time.
8. Final level, score, and lives.
9. Death count.
10. Death levels and ticks.
11. Confirmed death causes.
12. Relevant controller decisions.
13. Tanker attack observations, if supported.
14. Determinism validation.
15. Focused test results.
16. Release build result.
17. Remaining uncertainties.

Keep the report concise.

Store detailed diagnostic events separately when useful.

Do not generate excessive narrative reports or large raw logs.

## 16. Completion criteria

This milestone is complete when:

1. The accepted adaptive controller remains unchanged.
2. Headless Level 1–99 execution works.
3. Death events are recorded accurately.
4. Relevant preceding decisions are preserved.
5. Telemetry remains bounded.
6. Production death causes are distinguished from hypotheses.
7. Same-seed determinism is preserved.
8. Actual execution time is measured.
9. At least one full campaign completes or reports an explicit bounded failure.
10. Focused validation passes.
11. Release build succeeds.
12. Unrelated worktree contents remain preserved.
13. The investigation report is complete.

Do not implement corrections to discovered deaths.

Do not perform Git closeout.

Stop after telemetry implementation, bounded validation, and reporting.

Neal will review the findings before deciding whether any remaining deaths justify another gameplay-strategy refinement.

TEMPEST-END-HEADLESS-FULL-CAMPAIGN-DEATH-TELEMETRY