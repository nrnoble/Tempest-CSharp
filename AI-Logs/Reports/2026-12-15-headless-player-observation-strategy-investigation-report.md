# 2026-12-15 Headless Test Player Observation Strategy Investigation

## A. Executive conclusion

**RECOMMENDATION: additional-life normal-mortality gameplay should be the first observation pilot.**

It is already configurable in the test-owned headless scenario and CLI paths, it preserves ordinary
enemy death/reconstruction behavior, and it avoids changing the measurement mechanism. A bounded
starting-life value should be selected at the scenario layer rather than hardcoding a 20-life
default.

Use the existing completion-focused or enemy-preservation policy only as an explicit, fixed
experimental policy. Do not mix the policies or use invincibility in the primary timing sample.
Normal mortality is the preferred source of firing observations because it is the only one of the
evaluated methods that does not suppress the normal Blaster-death lifecycle.

## B. Additional-lives feasibility

Additional lives are already supported.

- `Player.DefaultStartingLives` is 3, but `--lives` accepts any positive invariant-culture integer
  and `GetStartingLives` passes it to the game:
  [DebugController.cs](../../src/Tempest.Game/Debug/DebugController.cs:1952),
  [Player.cs](../../src/Tempest.Game/Gameplay/Player.cs:13).
- `GameplayStartupConfiguration` also requires only `startingLives > 0`; it imposes no 20-life or
  100-life ceiling:
  [GameplayStartupConfiguration.cs](../../src/Tempest.Game/Debug/GameplayStartupConfiguration.cs:34).
- The test-owned `AdaptiveLevelScenario.StartingLives` property accepts positive values and the
  headless harness passes it through to `TempestGame`:
  [HeadlessLevel1PlayerTests.cs](../../tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs:22),
  [HeadlessLevel1PlayerTests.cs](../../tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs:560).

The 20-life value used in existing tests is not a parser or gameplay limit. 50 or 100 is currently
feasible; practical capacity is bounded by the `int` value used by `Player.Lives` and run time,
not by an implemented life-count maximum. The HUD can display only 25 reserve-life symbols, but
display capping does not alter `Player.Lives`; values above the display cap can remain the real
simulation life count. Therefore no production gameplay or life system change is required.

A development-only configurable starting-life field already exists. There is no need to add one
or choose 20 as a hardcoded value.

Additional lives change only the number of normal reconstruction opportunities before GameOver.
They do not change per-level configuration, score, ordinary enemy supply, or campaign progression.
Very large values must remain bounded by the experiment tick limit and must be reported as
scenario metadata.

## C. Death and reconstruction

The ordinary reconstruction path:

1. The lethal collision enters the normal death lifecycle.
2. The life decrement occurs after the death/reverse-zoom sequence.
3. If a life remains, `ResetAfterDeath` runs; if none remain, the game enters GameOver.
4. Active shots and enemy projectiles are cleared.
5. Active enemy objects are cleared and lifetime episodes are marked
   `PlayerDeathReconstructionInterrupted`.
6. The current Level/configuration remains intact.
7. Unresolved identities are rebuilt as fresh Eggs; destroyed or rim-cleared identities remain
   resolved and are not recreated.
8. Score is retained.
9. Spikes persist.

The implementation is visible in
[TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:1049) and
[TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:1121). The ledger-aware and ordinary
branches distinguish unresolved supply from resolved destruction/rim-clear outcomes.
[Level.cs](../../src/Tempest.Game/Levels/Level.cs:142) reconstructs unresolved identities and
preserves resolved ledger state.

Reconstruction has direct measurement consequences:

- Active enemy identities become different physical/lifetime episodes after death; the enemy
  objects are not resumed.
- Existing firing delays or timers do not survive because new Egg/enemy objects are created.
- Existing enemy projectiles are removed.
- The shared firing opportunity scheduler is also reset by fresh-wave initialization, but
  `ResetAfterDeath` rebuilds eggs in the same Level rather than creating a fresh wave. This means
  a long-lived timing state should not be assumed to continue across reconstruction; the current
  episode and fresh actors are the valid accounting unit.
- Each reconstructed identity can produce new firing observations, but repeated episodes of one
  physical identity are still clustered within the same gameplay seed and are not independent
  seed-level samples.
- Rim-cleared identities do not reappear after reconstruction.

Existing evidence does not establish that every reconstructed species receives identical enemy
firing state; physical episode reconstruction must be measured from the production lifecycle
for each species/origin. The same level, seed, policy, and exposure accounting should remain
explicit.

## D. Invincibility

The `--invincible` flag is a development-only boolean parsed without a value and is globally
composable with direct starts and life overrides:
[DebugController.cs](../../src/Tempest.Game/Debug/DebugController.cs:405).
It is also accepted by the test-owned headless scenario and passes to `TempestGame`:
[HeadlessLevel1PlayerTests.cs](../../tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs:560).

Existing validation establishes the following:

- Enemy bullets do not enter a normal `PlayerDying` state.
- Lives and death presentation remain unchanged.
- Spike contact preserves `Playing` and enemy-bullet simulation.
- Enemy movement, firing, firing eligibility, admission, and population limits remain enabled.
- Super Zapper and shot input continue normally.
- The flag does not change direct-level support boundaries.

This behavior is covered in
[InvincibleDiagnosticsTests.cs](../../tests/Tempest.Game.Tests/InvincibleDiagnosticsTests.cs:10).

Indirectly, invincibility:

- eliminates normal player-death/reconstruction episodes;
- eliminates life decrement and GameOver from collision;
- prevents existing enemy projectiles and enemies from being cleared by lethal collision;
- does not reset the enemy firing governor or RNG through a death path;
- leaves level completion, rim clearing, and enemy admission active;
- can allow a run to continue far beyond normal survival termination.

It does not alter enemy movement or the firing path directly. However, it is not behaviorally
neutral for firing measurements because it removes censoring from Blaster death and changes the
mixed population trajectory, player movement pressure, and life/termination outcome. It is suitable
only as a separately labeled sensitivity diagnostic, not a primary sample.

## E. Rim saturation and enemy admission

Enemy admission is bounded. The egg/hatch system has configured maximum active eggs and approaching
Egg counts. Production hatching is also bounded, for example by four active Flippers on the
production Flipper path:
[TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:1348).
Reserve release occurs on a configured interval and can release several ledger identities when
allowed.

At the rim, enemies are removed through rim-clear resolution rather than always player destruction.
If reserve/Egg supply is still unresolved, rim completion cannot occur; the remaining population
can temporarily stall behind active-actor and Egg limits. If all supply is resolved and every
remaining enemy is at the rim, the all-rim path clears the active enemies and begins level exit:
[TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:4481),
[TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:4808).

Therefore invincibility can cause:

- a temporary, true capacity stall while an active-actor/approaching-Egg envelope is saturated;
- continued firing observation while some actors remain climbers or rim threats;
- eventual level-completion rim clearing once all supply is represented and no reserve or Egg
  remains.

It does not normally create a permanent “dead population” state: if no policy destroys or moves
an enemy, admission may wait for physical capacity or reserve progress, but the all-rim completion
rule can resolve the wave. The existing completion-focused and enemy-preservation policies can
destroy rim enemies when needed, but those policies are player strategies and not a separate
population mechanism.

## F. Strategy comparison

| Strategy | Firing opportunities | Repeated episodes | Termination and censoring | Distortion risk |
|---|---|---|---|---|
| Normal three-life baseline | Limited by ordinary survival | Reconstruction may occur | Blaster death, GameOver, player-shot/rim outcomes | Lowest; changes under study remain production behavior |
| Additional-life normal mortality | More pre-GameOver opportunities | More reconstruction cycles | Normal death and reconstruction, repeated episodes | Low if starting lives affect only lifespan |
| Invincibility | Potentially longest uninterrupted population exposure | No death-triggered reconstruction | Death censored; rim completion and timeout remain | High for population trajectory, lifetime censoring, and run outcome |
| Controlled rim turnover | Targets rim and replacement episodes | Can isolate replacement enemies | Specialized player destruction and reserve-return paths | High; a future policy, not an established default |

Normal three-life gameplay is a valid baseline but may over-censor Spiker/Tanker lifetimes. Additional
lives extend normal behavior and preserve life-loss reconstruction. However, more lives are not
automatically better: additional lives add more episodes and population variation, not independent
seed-level samples, and can make a single bad policy dominate run duration.

Invincibility maximizes uninterrupted wall-clock exposure but removes a real production
termination mechanism and can shift the population from reconstructed waves into rim saturation
or level completion. It is useful for a short sensitivity sample only.

Controlled rim turnover could provide replacement episodes but requires a future explicit policy
and would not be passive or neutral. It is not preferable for the next step.

## G. Statistical implications

The gameplay seed remains the primary independent sampling unit:

- One or more physical enemies may exist within a seed.
- One physical enemy may have multiple reconstructed lifetime episodes.
- Shots and inter-shot intervals belong to an episode, while repeat-fire across episodes should
  be grouped by physical identity and origin for the actor-level result.
- Censoring must distinguish player shot, Super Zapper, rim arrival, player death/reconstruction,
  reserve return, natural Tanker cargo release, run timeout, and GameOver.
- Repeated episodes in one seed are clustered observations, not independent bootstrap units.
- Seed pairs are the resampling unit for A/B results; individual firing actors are not.

Additional lives should increase the number of episodes observed, not be interpreted as more
independent seeds. Inter-shot intervals are valid only inside a complete or otherwise explicitly
censored episode. An actor destroyed or interrupted before a verified eligible opportunity must
remain an exposure/censoring record, not be silently treated as a zero-shot eligible actor.

The existing `EnemyActorTelemetry` system records successful shots, eligible decisions, lifetime
end, termination reason, and some censoring fields, but it does not yet provide every required
start/end and origin field. The firing report should therefore continue to separate what is
directly observed from what is reconstructed by existing histories.

## H. Recommended next milestone

**Bounded read-only definition/pilot of additional-life normal-mortality scenarios.**

Before implementation, use a fixed seed bank and run a small sample at one or more life counts
chosen as scenario configuration, for example 3 and 10 or 20 if needed, but do not infer that
20 is optimal. The pilot should:

1. hold level, policy, Super Zapper setting, seed, tick limit, and frequency constant;
2. change only starting lives;
3. retain all deaths, reconstruction episodes, and seed outcomes;
4. report physical actors, lifetime episodes, eligible opportunities, successful shots,
   inter-shot intervals, censoring, and rim/admission state;
5. compare only normal-mortality variants;
6. reserve invincibility and rim-turnover policies for later sensitivity work.

No implementation is recommended yet for a life-count option because the existing headless
scenario already has `StartingLives`. The smallest useful milestone is to prove that the existing
field is sufficient for a small additional-life pilot and to add or verify passive exposure fields
only if the current telemetry cannot answer the predeclared denominators.

The preservation policy remains a supplemental sensitivity diagnostic, not a replacement for
normal completion-focused measurement.

## I. Unresolved questions

Established facts:

- The CLI and headless scenarios support positive starting-life overrides.
- No numerical life-count implementation limit was found.
- Ordinary reconstruction recreates unresolved identities as fresh episodes and clears active
  enemies and enemy projectiles.
- Invincibility suppresses lethal collision consequences but does not directly disable enemy
  movement, firing, admission, or population limits.
- Invincibility does not currently trigger reconstruction.
- Rim population can create a temporary admission/capacity stall.
- All-rim completion can clear a saturated population once all supply is resolved.
- The seed is the primary statistical unit.

Hypotheses requiring a pilot or further passive evidence:

- Whether a particular life count materially improves repeat-fire interval exposure.
- Whether 10, 20, 50, or 100 lives is practically useful without excessive run-boundary censoring.
- Whether reconstruction increases or decreases the number of verified eligible opportunities for
  each species/origin.
- Whether fresh reconstructed firing delays materially differ across episodes.
- Whether invincible population trajectories differ enough to invalidate direct comparison.
- Whether a true population stall occurs for a useful duration in existing policies.

These items are unresolved and do not justify a tuning change.

## J. Repository status

Starting state at investigation:

- Branch: `master`
- HEAD: `d5862255263fde304945c4befa77b03ec864318a`
- Upstream: `origin/master`
- Existing `.gitignore` modification preserved.
- Existing untracked `.cursor/`, screenshots, test-result output, and AI-Logs preserved.

No gameplay, player policy, telemetry, test, recording, or durable specification was modified.
No runtime game or MAME process was launched. No statistical sampling was rerun. No commit or
push occurred.

The paired task record is preserved in
[2026-12-15-headless-player-observation-strategy-investigation-prompt.md](../Prompts/2026-12-15-headless-player-observation-strategy-investigation-prompt.md).
