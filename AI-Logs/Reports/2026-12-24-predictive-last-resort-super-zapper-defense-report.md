# Predictive Last-Resort Super Zapper Defense

Status: **CANDIDATE IMPLEMENTATION / MANUAL ACCEPTANCE PENDING**

## Summary

- Added a predictive last-resort Super Zapper decision before the accepted
  controller's ordinary defensive and offensive selection.
- Production Super Zapper mechanics, enemy behavior, collision, RNG, and
  recorded-input formats remain unchanged.
- The decision is deliberately conservative: a provable ordinary movement or
  firing sequence wins; uncertain cargo, ineligible targets, existing
  projectiles, absent charges, late destruction, and already-pending zap
  timers prevent a new activation.
- No sampled diagnostic death was demonstrated to be prevented. The
  preliminary report classifications remain hypothetical, not
  counterfactual evidence.

## Starting state

- Milestone class: candidate controller implementation.
- Frozen zone: accepted production Levels 1-99; Level 99 terminal; Level 100+
  unsupported.
- Active worktree, including pre-existing modifications, was used.
- Start: `master` at
  `74381e745c9011a3d39567b91a55125b62b3fa32`.
- Unrelated tracked and untracked contents were preserved.
- No stage, commit, push, interactive game launch, image analysis, ROM access,
  recording regeneration, or MAME work occurred.

## Existing Super Zapper mechanics

Verified from production code and tests:

- A fresh level has two charges.
- Activation occurs during active play after player movement/firing input but
  before projectile and enemy updates.
- Two-charge use accepts all eligible existing enemies in production source
  order with destruction delays 4, 6, 8, ... updates. The activation update
  consumes one timer visit, so the first target cannot be destroyed before
  the fourth timer visit.
- One-charge use selects one existing eligible target with production
  lane-distance, height, type, and source-order rules and assigns delay 4.
- Bullets and projectiles reject zap targeting.
- Existing projectiles are not removed.
- Tanker destruction can release cargo; zapping a Tanker is not treated as
  proof that future cargo is neutralized.
- Super Zapper does not provide invulnerability.

## Controller design

### Prediction interval

The near-term gate uses the existing 14-update defensive lead. Once a
production-timed zappable threat is found, complete movement-route and
post-zap survival checks use the existing 60-update rim-defense bound. Actual
zapper delays (4, then increments of 2), one-tick legal lane movement, shot
reload, existing player-shot capacity, and projected actor trajectories bound
the evaluation. It does not inspect RNG or simulate a future level.

### Ordinary alternatives

The controller first searches every legal one-lane movement route through the
prediction interval. At an unavoidable collision boundary, it evaluates
ordinary shot opportunities using:

- current player shots;
- shot capacity and cooldown;
- projectile, Flipper, Fuseball, and Pulsar interception timing;
- distinct simultaneous threats;
- one-to-one matching between shots and threatened actors.

If any route or shot assignment can survive, Super Zapper is not requested.
Combined movement and firing remains represented by choosing among reachable
collision lanes while matching a shot from that lane.

### Last-resort criteria

A new activation requires all of the following:

1. A charge remains in active play.
2. A credible zappable threat is inside the near-term lead.
3. No legal movement route or verified ordinary firing assignment survives.
4. The exact two-charge source-order delay or one-charge selected-target delay
   destroys a critical actor no later than collision.
5. Removing only those eligible actors, while retaining projectiles and
   conservative Tanker-cargo behavior, yields a legal route for the remaining
   interval.
6. No effective pending zap timer is already resolving the threat.

## Threat and timing limitations

- Possible future Tanker cargo is conservatively unknown. A real cargo actor
  is evaluated after materialization; an unmaterialized cargo outcome does
  not justify activation.
- A predicted cargo release remains represented conservatively when a Tanker
  is zapped because its destruction releases cargo under production rules.
- A collision set containing an unmodeled hazard blocks activation rather than
  spending a charge on speculation.
- The sampled preliminary death classifications did not establish
  unavoidable ordinary-defense failures. The implementation therefore did not
  force earlier zap use in those campaigns.

## Files changed

Production/controller read-only timing access:

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
- `src/Tempest.Game/Systems/SuperZapperSystem.cs`
- `src/Tempest.Game/TempestGame.cs`

Focused tests:

- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`

AI logs:

- `AI-Logs/Prompts/2026-12-24-predictive-last-resort-super-zapper-defense-prompt.md`
- `AI-Logs/Reports/2026-12-24-predictive-last-resort-super-zapper-defense-report.md`

## Focused automated validation

- New and nearby last-resort/emergency/projectile tests: **PASS 9/9**.
- Adaptive controller regressions, excluding two unrelated pre-existing
  assertion mismatches: **PASS 184/184**.
- Super Zapper production mechanics: **PASS 39/39**.
- The two excluded active-source tests were
  `VisibleModeUsesExpectedProductionBoundariesAndNormalDamage` and
  `DirectLevelSixStartUsesNormalProductionBoundaries`; both expect 20 lives
  while the current active source supplies the accepted 3-life default.
- Release build and `git diff --check`: see final gate below.

Coverage includes:

- early activation before the fatal update;
- ordinary shot priority;
- safe movement priority;
- late-effect rejection;
- no charge;
- pending-timer replacement prevention;
- existing projectile preservation;
- accepted emergency, offensive, route, Pulsar, Fuseball, rim-Flipper,
  projectile-defense, and targeting regressions.

## Deterministic sample comparison

Baseline and candidate both used active source and normal three-life,
non-invincible bounded campaign execution. Candidate trajectories remained
identical at the original fatal states.

| Seed | Baseline | Candidate | Result |
| ---: | --- | --- | --- |
| 85 | Level 99, 151849 ticks, one Fuseball death at L66/91701 | Level 99, 151849 ticks, one death at the same state | No demonstrated death prevention |
| 93 | Level 99, 151770 ticks, one Pulsar death at L73/102886 | Level 99, 151770 ticks, one death at the same state | No demonstrated death prevention |
| 117 | Level 99, 151624 ticks, one Pulsar death at L90/133678 | Level 99, 151624 ticks, one death at the same state | No demonstrated death prevention |
| 138 | Level 99, 152040 ticks, one cargo-Pulsar death at L41/52676 | Level 99, 152040 ticks, one death at the same state | No demonstrated death prevention |
| 216 | Pre-existing open-rim non-adjacent transition exception | Same exception at the same controller path | No candidate regression distinction |

Candidate policy totals for seeds 85/93/117/138:

- emergency Zapper decisions: `0 / 1 / 2 / 5`;
- offensive Zapper decisions: `98 / 96 / 95 / 96`.

Charges per level reset under production rules. No baseline-wide activation
counter was available from the prior CLI output, so no unsupported baseline
charge-total delta is claimed.

The sample proves preservation of campaign completion and absence of newly
introduced deaths in seeds 85, 93, 117, and 138. It does **not** prove that the
new feature prevented a death or that preliminary preventability labels were
correct.

## Final validation gate

- Fresh non-incremental Release build: **PASS**, zero warnings and zero errors.
- `git diff --check`: **PASS**.
- Manual launch: not performed.
- Automated acceptance: not manual gameplay acceptance.

## Manual acceptance

**MANUAL ACCEPTANCE: PENDING for predictive last-resort Super Zapper defense.**

PowerShell commands:

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player
dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 85
dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 93
dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 216
dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 85 --speed 0.5
```

## Disposition

- No Git closeout, stage, commit, or push.
- No unrelated source, test, reference, recording, or AI-Log history rewritten.
- Next step: Neal performs manual observation. If accepted, a separately
  authorized closeout should update durable behavior documentation.
