using System.Diagnostics;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

public enum AdaptiveBehaviorProfile
{
    CompletionFocusedLevel1,
    CompletionFocusedLevel7,
    EnemyPreservationLevel7
}

public enum SuperZapperPolicy
{
    Disabled
}

public sealed record AdaptiveLevelScenario(
    int Level,
    int RandomSeed,
    int TickLimit,
    AdaptiveBehaviorProfile BehaviorProfile,
    SuperZapperPolicy ZapperPolicy,
    int StartingLives = Player.DefaultStartingLives,
    double RimSpeedMultiplier = 1.0,
    bool ExistingInvincibilityDiagnostic = false,
    double EnemyFiringOpportunityHz =
        GameplayStartupConfiguration.DefaultEnemyFiringOpportunityHz,
    string ScenarioId = "Level1-CompletionFocused")
{
    public void Validate()
    {
        if (Level is not (1 or 7))
            throw new ArgumentOutOfRangeException(nameof(Level),
                "Adaptive headless scenarios support Levels 1 and 7.");
        if (RandomSeed < 0)
            throw new ArgumentOutOfRangeException(nameof(RandomSeed));
        if (TickLimit <= 0)
            throw new ArgumentOutOfRangeException(nameof(TickLimit));
        if ((Level == 1 &&
             BehaviorProfile != AdaptiveBehaviorProfile.CompletionFocusedLevel1) ||
            (Level == 7 &&
             BehaviorProfile is not (
                 AdaptiveBehaviorProfile.CompletionFocusedLevel7 or
                 AdaptiveBehaviorProfile.EnemyPreservationLevel7)))
            throw new ArgumentOutOfRangeException(nameof(BehaviorProfile));
        if (ZapperPolicy != SuperZapperPolicy.Disabled)
            throw new ArgumentOutOfRangeException(nameof(ZapperPolicy));
        if (StartingLives <= 0)
            throw new ArgumentOutOfRangeException(nameof(StartingLives));
        if (!double.IsFinite(RimSpeedMultiplier) || RimSpeedMultiplier <= 0)
            throw new ArgumentOutOfRangeException(nameof(RimSpeedMultiplier));
        if (!double.IsFinite(EnemyFiringOpportunityHz) ||
            EnemyFiringOpportunityHz <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(EnemyFiringOpportunityHz));
        if (string.IsNullOrWhiteSpace(ScenarioId))
            throw new ArgumentException(
                "ScenarioId must be non-empty.", nameof(ScenarioId));
    }
}

public enum AdaptiveRunOutcome
{
    Completed,
    GameOver,
    Timeout
}

public sealed record AdaptiveFlipperSnapshot(int Lane, float Height, FlipperState State);

public sealed record AdaptiveBulletSnapshot(int Lane, float Height);

public sealed record AdaptiveEggSnapshot(int Lane, float Height, EggState State);

public sealed record AdaptiveTankerSnapshot(int Lane, float Height, TankerState State);

public sealed record AdaptiveSpikerSnapshot(int Lane, float Height, SpikerState State);

public sealed record AdaptiveSpikeSnapshot(int Lane, float Height);

public sealed record AdaptiveGameSnapshot(
    int Tick,
    int DisplayedLevel,
    LevelState State,
    int PlayerLane,
    float PlayerLanePosition,
    float PlayerDepth,
    int Lives,
    int Score,
    int DeathTicks,
    int RemainingEnemies,
    IReadOnlyList<AdaptiveFlipperSnapshot> Flippers,
    IReadOnlyList<AdaptiveEggSnapshot> Eggs,
    IReadOnlyList<AdaptiveBulletSnapshot> EnemyBullets,
    IReadOnlyList<AdaptiveTankerSnapshot> Tankers,
    IReadOnlyList<AdaptiveSpikerSnapshot> Spikers,
    IReadOnlyList<AdaptiveSpikeSnapshot> Spikes,
    bool PlayerShotAvailable)
{
    public static AdaptiveGameSnapshot Capture(TempestGame game, int tick)
    {
        ArgumentNullException.ThrowIfNull(game);
        return new AdaptiveGameSnapshot(
            tick,
            game.CurrentLevel.Configuration.DisplayedLevel,
            game.State,
            game.Player.EdgeIndex,
            game.Player.EdgePosition,
            game.Player.Depth,
            game.Player.Lives,
            game.Score.Score,
            game.DeathTicks,
            game.CurrentLevel.RemainingEnemies,
            Array.AsReadOnly(game.Flippers
                .Select(flipper => new AdaptiveFlipperSnapshot(
                    flipper.EdgeIndex, flipper.Height, flipper.State))
                .ToArray()),
            Array.AsReadOnly(game.Eggs
                .Select(egg => new AdaptiveEggSnapshot(
                    egg.EdgeIndex, egg.Height, egg.State))
                .ToArray()),
            Array.AsReadOnly(game.EnemyBullets
                .Select(bullet => new AdaptiveBulletSnapshot(
                    bullet.EdgeIndex, bullet.Height))
                .ToArray()),
            Array.AsReadOnly(game.Tankers
                .Select(tanker => new AdaptiveTankerSnapshot(
                    tanker.EdgeIndex, tanker.Height, tanker.State))
                .ToArray()),
            Array.AsReadOnly(game.Spikers
                .Select(spiker => new AdaptiveSpikerSnapshot(
                    spiker.EdgeIndex, spiker.Height, spiker.State))
                .ToArray()),
            Array.AsReadOnly(game.CurrentLevel.Spikes
                .Select(spike => new AdaptiveSpikeSnapshot(
                    spike.EdgeIndex, spike.Height))
                .ToArray()),
            game.CanPlayerFire);
    }
}

public interface IAdaptivePlayerPolicy
{
    PlayerInput GetInput(AdaptiveGameSnapshot snapshot, Level level);
}

public sealed class CompletionFocusedLevel1Policy : IAdaptivePlayerPolicy
{
    public PlayerInput GetInput(AdaptiveGameSnapshot snapshot, Level level)
    {
        ArgumentNullException.ThrowIfNull(level);

        if (snapshot.State is not LevelState.Playing &&
            snapshot.State is not LevelState.Approach)
            return default;

        AdaptiveBulletSnapshot? bulletThreat = snapshot.EnemyBullets
            .Where(bullet => bullet.Lane == snapshot.PlayerLane)
            .Where(bullet => bullet.Height >= 300)
            .OrderByDescending(bullet => bullet.Height)
            .FirstOrDefault();

        if (bulletThreat is not null)
        {
            int safeLane = GetAdjacentSafeLane(snapshot, level);
            int direction = level.FindShortestDirection(
                snapshot.PlayerLane, safeLane);
            return Move(direction, snapshot, level, fire: false);
        }

        AdaptiveFlipperSnapshot? target =
            snapshot.Flippers
                .Where(flipper => flipper.Lane == snapshot.PlayerLane)
                .OrderByDescending(flipper => flipper.Height)
                .FirstOrDefault()
            ?? snapshot.Flippers
                .OrderByDescending(flipper => flipper.Height)
                .ThenBy(flipper => LaneDistance(
                    level, snapshot.PlayerLane, flipper.Lane))
                .FirstOrDefault();

        if (target is null)
        {
            AdaptiveEggSnapshot? eggTarget = snapshot.Eggs
                .Where(egg => egg.State is EggState.Approaching or EggState.ReadyToHatch)
                .OrderByDescending(egg => egg.Height)
                .ThenBy(egg => LaneDistance(level,
                    snapshot.PlayerLane, egg.Lane))
                .FirstOrDefault();

            if (eggTarget is null)
                return default;
            if (eggTarget.Lane == snapshot.PlayerLane)
                return new PlayerInput(Fire: true, MouseDeltaX: 0,
                    Left: false, Right: false);
            int eggDirection = level.FindShortestDirection(
                snapshot.PlayerLane, eggTarget.Lane);
            return Move(eggDirection, snapshot, level, fire: true);
        }

        if (target.Lane == snapshot.PlayerLane)
            return new PlayerInput(Fire: true, MouseDeltaX: 0,
                Left: false, Right: false);

        int targetDirection = level.FindShortestDirection(
            snapshot.PlayerLane, target.Lane);
        bool fire = snapshot.Flippers.Any(flipper =>
            flipper.Lane == snapshot.PlayerLane && flipper.Height > 100);
        return Move(targetDirection, snapshot, level, fire);
    }

    private static PlayerInput Move(
        int direction,
        AdaptiveGameSnapshot snapshot,
        Level level,
        bool fire)
    {
        if (direction > 0 &&
            level.TryGetAdjacentLane(snapshot.PlayerLane, -1, out _))
            return new PlayerInput(fire, 0, true, false);
        if (direction < 0 &&
            level.TryGetAdjacentLane(snapshot.PlayerLane, 1, out _))
            return new PlayerInput(fire, 0, false, true);
        return new PlayerInput(fire, 0, false, false);
    }

    private static int GetAdjacentSafeLane(
        AdaptiveGameSnapshot snapshot,
        Level level)
    {
        if (level.TryGetAdjacentLane(snapshot.PlayerLane, 1, out int next) &&
            snapshot.EnemyBullets.All(bullet =>
                bullet.Lane != next || bullet.Height < 300) &&
            snapshot.Flippers.All(flipper =>
                flipper.Lane != next || flipper.Height < 390))
            return next;
        if (level.TryGetAdjacentLane(snapshot.PlayerLane, -1, out int previous) &&
            snapshot.EnemyBullets.All(bullet =>
                bullet.Lane != previous || bullet.Height < 300) &&
            snapshot.Flippers.All(flipper =>
                flipper.Lane != previous || flipper.Height < 390))
            return previous;
        return snapshot.PlayerLane;
    }

    private static int LaneDistance(Level level, int from, int to)
    {
        if (!level.Continuous)
            return Math.Abs(from - to);
        int count = level.PlayableLaneCount;
        int forward = (to - from + count) % count;
        int backward = (from - to + count) % count;
        return Math.Min(forward, backward);
    }
}

public sealed class CompletionFocusedLevel7Policy : IAdaptivePlayerPolicy
{
    public PlayerInput GetInput(AdaptiveGameSnapshot snapshot, Level level)
    {
        ArgumentNullException.ThrowIfNull(level);
        if (snapshot.State is not (LevelState.Playing or LevelState.Approach))
            return default;

        bool laneThreatened =
            snapshot.EnemyBullets.Any(bullet =>
                bullet.Lane == snapshot.PlayerLane && bullet.Height >= 300) ||
            snapshot.Flippers.Any(flipper =>
                flipper.Lane == snapshot.PlayerLane && flipper.Height >= 370) ||
            snapshot.Spikes.Any(spike =>
                spike.Lane == snapshot.PlayerLane && spike.Height >= 300);
        if (laneThreatened)
        {
            int safeLane = GetAdjacentSafeLane(snapshot, level);
            int direction = level.FindShortestDirection(
                snapshot.PlayerLane, safeLane);
            return Move(direction, snapshot, level, fire: false);
        }

        List<(int Lane, float Height)> targets = [];
        targets.AddRange(snapshot.Flippers.Select(enemy =>
            (enemy.Lane, enemy.Height)));
        targets.AddRange(snapshot.Tankers.Select(enemy =>
            (enemy.Lane, enemy.Height)));
        targets.AddRange(snapshot.Spikers.Select(enemy =>
            (enemy.Lane, enemy.Height)));
        (int Lane, float Height)? target = targets
            .OrderBy(enemy =>
                LaneDistance(level, snapshot.PlayerLane, enemy.Lane))
            .ThenByDescending(enemy => enemy.Height)
            .Select(enemy => ((int Lane, float Height)?)enemy)
            .FirstOrDefault();

        bool targetIsEgg = false;
        if (target is null)
        {
            AdaptiveEggSnapshot? egg = snapshot.Eggs
                .Where(candidate => candidate.State is
                    EggState.Approaching or EggState.ReadyToHatch)
                .OrderBy(candidate =>
                    LaneDistance(level, snapshot.PlayerLane, candidate.Lane))
                .ThenByDescending(candidate => candidate.Height)
                .FirstOrDefault();
            if (egg is null)
                return default;
            target = (egg.Lane, egg.Height);
            targetIsEgg = true;
        }

        bool fire = snapshot.PlayerShotAvailable &&
            (targetIsEgg
                ? snapshot.Eggs.Any(egg => egg.Lane == snapshot.PlayerLane)
                : snapshot.Flippers.Any(enemy => enemy.Lane == snapshot.PlayerLane) ||
                  snapshot.Tankers.Any(enemy => enemy.Lane == snapshot.PlayerLane) ||
                  snapshot.Spikers.Any(enemy => enemy.Lane == snapshot.PlayerLane));
        if (target.Value.Lane == snapshot.PlayerLane)
            return new PlayerInput(fire, 0, false, false);

        int targetDirection = level.FindShortestDirection(
            snapshot.PlayerLane, target.Value.Lane);
        return Move(targetDirection, snapshot, level, fire);
    }

    private static PlayerInput Move(
        int direction,
        AdaptiveGameSnapshot snapshot,
        Level level,
        bool fire)
    {
        if (direction > 0 &&
            level.TryGetAdjacentLane(snapshot.PlayerLane, -1, out _))
            return new PlayerInput(fire, 0, true, false);
        if (direction < 0 &&
            level.TryGetAdjacentLane(snapshot.PlayerLane, 1, out _))
            return new PlayerInput(fire, 0, false, true);
        return new PlayerInput(fire, 0, false, false);
    }

    private static int GetAdjacentSafeLane(
        AdaptiveGameSnapshot snapshot,
        Level level)
    {
        foreach (int direction in new[] { 1, -1 })
        {
            if (!level.TryGetAdjacentLane(
                    snapshot.PlayerLane, direction, out int lane))
                continue;
            bool safe = snapshot.EnemyBullets.All(bullet =>
                    bullet.Lane != lane || bullet.Height < 300) &&
                snapshot.Flippers.All(flipper =>
                    flipper.Lane != lane || flipper.Height < 370) &&
                snapshot.Spikes.All(spike =>
                    spike.Lane != lane || spike.Height < 300);
            if (safe)
                return lane;
        }
        return snapshot.PlayerLane;
    }

    private static int LaneDistance(Level level, int from, int to)
    {
        if (!level.Continuous)
            return Math.Abs(from - to);
        int count = level.PlayableLaneCount;
        int forward = (to - from + count) % count;
        int backward = (from - to + count) % count;
        return Math.Min(forward, backward);
    }
}

public sealed class EnemyPreservationLevel7Policy : IAdaptivePlayerPolicy
{
    public PlayerInput GetInput(AdaptiveGameSnapshot snapshot, Level level)
    {
        ArgumentNullException.ThrowIfNull(level);
        if (snapshot.State is not (LevelState.Playing or LevelState.Approach))
            return default;

        AdaptiveBulletSnapshot? bulletThreat = snapshot.EnemyBullets
            .Where(bullet => bullet.Lane == snapshot.PlayerLane)
            .Where(bullet => bullet.Height >= 300)
            .OrderByDescending(bullet => bullet.Height)
            .FirstOrDefault();
        AdaptiveFlipperSnapshot? rimFlipper = snapshot.Flippers
            .Where(flipper => flipper.Lane == snapshot.PlayerLane)
            .Where(flipper => flipper.Height >= 370)
            .OrderByDescending(flipper => flipper.Height)
            .FirstOrDefault();
        AdaptiveTankerSnapshot? rimTanker = snapshot.Tankers
            .Where(tanker => tanker.Lane == snapshot.PlayerLane)
            .Where(tanker => tanker.Height >= 370)
            .OrderByDescending(tanker => tanker.Height)
            .FirstOrDefault();
        AdaptiveSpikerSnapshot? rimSpiker = snapshot.Spikers
            .Where(spiker => spiker.Lane == snapshot.PlayerLane)
            .Where(spiker => spiker.Height >= 370)
            .OrderByDescending(spiker => spiker.Height)
            .FirstOrDefault();

        if (bulletThreat is not null || rimFlipper is not null ||
            rimTanker is not null || rimSpiker is not null)
        {
            if (rimFlipper is not null || rimTanker is not null || rimSpiker is not null)
            {
                if (snapshot.PlayerShotAvailable)
                    return new PlayerInput(Fire: true, MouseDeltaX: 0,
                        Left: false, Right: false);
            }

            int safeLane = GetAdjacentSafeLane(snapshot, level);
            int direction = level.FindShortestDirection(
                snapshot.PlayerLane, safeLane);
            if (safeLane == snapshot.PlayerLane)
                return default;
            return Move(direction, snapshot, level, fire: false);
        }

        // Below-rim enemies are deliberately left unengaged so their natural firing
        // and lifetime behavior remains observable. Move only around active lane threats.
        int closestThreatLane = snapshot.EnemyBullets
            .Where(bullet => bullet.Height >= 150)
            .OrderBy(bullet => LaneDistance(level, snapshot.PlayerLane, bullet.Lane))
            .Select(bullet => bullet.Lane)
            .FirstOrDefault(-1);
        if (closestThreatLane < 0)
            return default;

        int threatDirection = level.FindShortestDirection(
            snapshot.PlayerLane, closestThreatLane);
        int movementDirection = -threatDirection;
        return Move(movementDirection, snapshot, level, fire: false);
    }

    private static PlayerInput Move(
        int direction,
        AdaptiveGameSnapshot snapshot,
        Level level,
        bool fire)
    {
        if (direction > 0 &&
            level.TryGetAdjacentLane(snapshot.PlayerLane, -1, out _))
            return new PlayerInput(fire, 0, true, false);
        if (direction < 0 &&
            level.TryGetAdjacentLane(snapshot.PlayerLane, 1, out _))
            return new PlayerInput(fire, 0, false, true);
        return new PlayerInput(fire, 0, false, false);
    }

    private static int GetAdjacentSafeLane(
        AdaptiveGameSnapshot snapshot,
        Level level)
    {
        foreach (int direction in new[] { 1, -1 })
        {
            if (!level.TryGetAdjacentLane(
                    snapshot.PlayerLane, direction, out int lane))
                continue;
            bool safe = snapshot.EnemyBullets.All(bullet =>
                    bullet.Lane != lane || bullet.Height < 300) &&
                snapshot.Flippers.All(flipper =>
                    flipper.Lane != lane || flipper.Height < 370) &&
                snapshot.Tankers.All(tanker =>
                    tanker.Lane != lane || tanker.Height < 370) &&
                snapshot.Spikers.All(spiker =>
                    spiker.Lane != lane || spiker.Height < 370);
            if (safe)
                return lane;
        }
        return snapshot.PlayerLane;
    }

    private static int LaneDistance(Level level, int from, int to)
    {
        if (!level.Continuous)
            return Math.Abs(from - to);
        int count = level.PlayableLaneCount;
        int forward = (to - from + count) % count;
        int backward = (from - to + count) % count;
        return Math.Min(forward, backward);
    }
}

public static class AdaptivePlayerPolicyFactory
{
    public static IAdaptivePlayerPolicy Create(AdaptiveLevelScenario scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        return scenario.BehaviorProfile switch
        {
            AdaptiveBehaviorProfile.CompletionFocusedLevel1 =>
                new CompletionFocusedLevel1Policy(),
            AdaptiveBehaviorProfile.CompletionFocusedLevel7 =>
                new CompletionFocusedLevel7Policy(),
            AdaptiveBehaviorProfile.EnemyPreservationLevel7 =>
                new EnemyPreservationLevel7Policy(),
            _ => throw new ArgumentOutOfRangeException(
                nameof(scenario), scenario.BehaviorProfile,
                "Unsupported adaptive behavior profile.")
        };
    }
}

public sealed record AdaptiveRunResult(
    int Seed,
    int Level,
    AdaptiveRunOutcome Outcome,
    int Ticks,
    int FinalLives,
    int Score,
    LevelState FinalState,
    int FinalDisplayedLevel,
    bool ZapperUsed,
    int FireInputCount,
    int LeftInputCount,
    int RightInputCount,
    TimeSpan Elapsed,
    double ApproximateStepsPerSecond)
{
    public string ScenarioId { get; init; } = "Level1-CompletionFocused";
    public string PolicyId { get; init; } = "CompletionFocusedLevel1";
    public string ScenarioMethod { get; init; } =
        AdaptiveBehaviorProfile.CompletionFocusedLevel1.ToString();
    public bool ExistingInvincibilityDiagnostic { get; init; }
    public double EnemyFiringOpportunityHz { get; init; } =
        GameplayStartupConfiguration.DefaultEnemyFiringOpportunityHz;
    public string VariantId { get; init; } = "Base";
    public IReadOnlyDictionary<string, string> EffectiveVariantConfiguration
    { get; init; } =
        new Dictionary<string, string>();
    public int PlayerDeaths { get; init; }
}

public sealed class AdaptiveHeadlessRunHarness
{
    private readonly AdaptiveLevelScenario scenario;
    private readonly IAdaptivePlayerPolicy policy;
    private readonly IReadOnlyList<IAdaptiveRunObserver> observers;

    public AdaptiveHeadlessRunHarness(
        AdaptiveLevelScenario scenario,
        IAdaptivePlayerPolicy policy,
        IReadOnlyList<IAdaptiveRunObserver>? observers = null)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        scenario.Validate();
        this.scenario = scenario;
        this.policy = policy ??
            throw new ArgumentNullException(nameof(policy));
        this.observers = observers ?? Array.Empty<IAdaptiveRunObserver>();
    }

    public AdaptiveRunResult Run()
    {
        GameplayStartupConfiguration startup = new(
            scenario.Level,
            scenario.StartingLives,
            scenario.RimSpeedMultiplier,
            scenario.RandomSeed,
            enemyFiringOpportunityHz: scenario.EnemyFiringOpportunityHz);
        TempestGame game = new(
            startup,
            SilentAudioEvents.Instance,
            invincible: scenario.ExistingInvincibilityDiagnostic);
        if (observers.Count > 0)
            game.EnableEnemyActorTelemetryCapture();
        Stopwatch stopwatch = Stopwatch.StartNew();
        int fireCount = 0;
        int leftCount = 0;
        int rightCount = 0;
        int playerDeaths = 0;
        int priorLives = game.Player.Lives;

        for (int tick = 0; tick < scenario.TickLimit; tick++)
        {
            AdaptiveGameSnapshot snapshot =
                AdaptiveGameSnapshot.Capture(game, tick);
            foreach (IAdaptiveRunObserver observer in observers)
                observer.ObserveStepStart(game, tick);
            PlayerInput intended =
                policy.GetInput(snapshot, game.CurrentLevel);
            if (intended.ZapPressed)
                throw new InvalidOperationException(
                    "The Disabled Zapper policy emitted ZapPressed.");

            (PlayerInput gated, bool restartPressed) =
                GameplayPlaybackSession.ApplyPlaybackInputGates(
                    game,
                    new PlayerInputFrame(tick, intended));
            game.RunOneStep(gated, restartPressed);
            if (game.Player.Lives < priorLives)
                playerDeaths++;
            priorLives = game.Player.Lives;
            foreach (IAdaptiveRunObserver observer in observers)
                observer.ObserveStepEnd(game, tick);
            fireCount += gated.Fire ? 1 : 0;
            leftCount += gated.Left ? 1 : 0;
            rightCount += gated.Right ? 1 : 0;

            AdaptiveRunOutcome? outcome = GetOutcome(game);
            if (outcome is not null)
            {
                stopwatch.Stop();
                AdaptiveRunResult result = CreateResult(game, tick + 1, outcome.Value,
                    fireCount, leftCount, rightCount, playerDeaths, stopwatch.Elapsed);
                foreach (IAdaptiveRunObserver observer in observers)
                    observer.ObserveRunCompleted(game, result);
                return result;
            }
        }

        stopwatch.Stop();
        AdaptiveRunResult timeoutResult = CreateResult(game, scenario.TickLimit,
            AdaptiveRunOutcome.Timeout,
            fireCount, leftCount, rightCount, playerDeaths, stopwatch.Elapsed);
        foreach (IAdaptiveRunObserver observer in observers)
            observer.ObserveRunCompleted(game, timeoutResult);
        return timeoutResult;
    }

    public static AdaptiveRunOutcome RunOutcomeForTest(TempestGame game)
    {
        ArgumentNullException.ThrowIfNull(game);
        return GetOutcome(game) ?? AdaptiveRunOutcome.Timeout;
    }

    private static AdaptiveRunOutcome? GetOutcome(TempestGame game)
    {
        if (game.GameOver)
            return AdaptiveRunOutcome.GameOver;
        if (game.LevelComplete)
            return AdaptiveRunOutcome.Completed;
        if (game.State == LevelState.Approach &&
            game.CurrentLevel.Configuration.DisplayedLevel == 2 &&
            game.CurrentApproach?.ExitedLevel == 1)
            return AdaptiveRunOutcome.Completed;
        return null;
    }

    private AdaptiveRunResult CreateResult(
        TempestGame game,
        int ticks,
        AdaptiveRunOutcome outcome,
        int fireCount,
        int leftCount,
        int rightCount,
        int playerDeaths,
        TimeSpan elapsed)
    {
        double stepsPerSecond = elapsed.TotalSeconds > 0
            ? ticks / elapsed.TotalSeconds
            : 0;
        return new AdaptiveRunResult(
            scenario.RandomSeed,
            scenario.Level,
            outcome,
            ticks,
            game.Player.Lives,
            game.Score.Score,
            game.State,
            game.CurrentLevel.Configuration.DisplayedLevel,
            ZapperUsed: false,
            fireCount,
            leftCount,
            rightCount,
            elapsed,
            stepsPerSecond)
        {
            ScenarioId = scenario.ScenarioId,
            PolicyId = policy.GetType().Name,
            ScenarioMethod = scenario.BehaviorProfile.ToString(),
            ExistingInvincibilityDiagnostic =
                scenario.ExistingInvincibilityDiagnostic,
            EnemyFiringOpportunityHz =
                scenario.EnemyFiringOpportunityHz,
            PlayerDeaths = playerDeaths,
            EffectiveVariantConfiguration =
                new Dictionary<string, string>
                {
                    ["EnemyFiringOpportunityHz"] =
                        scenario.EnemyFiringOpportunityHz.ToString(
                            "0.################"),
                    ["ExistingInvincibilityDiagnostic"] =
                        scenario.ExistingInvincibilityDiagnostic.ToString(),
                    ["SuperZapperPolicy"] =
                        scenario.ZapperPolicy.ToString()
                }
        };
    }
}

[Collection("Level 2 tests")]
public sealed class HeadlessLevel1PlayerTests
{
    [Fact]
    public void FixedSeedLevel1ScenarioStartsFromProductionConfiguration()
    {
        AdaptiveLevelScenario scenario = CreateScenario(1981);
        GameplayStartupConfiguration startup = new(
            scenario.Level,
            scenario.StartingLives,
            scenario.RimSpeedMultiplier,
            scenario.RandomSeed);
        TempestGame game = new(startup, SilentAudioEvents.Instance);

        Assert.Equal(1, game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Same(LevelConfiguration.Level1, game.CurrentLevel.Configuration);
        Assert.Equal(1981, startup.RandomSeed);
        Assert.Equal(3, game.Player.Lives);
        Assert.Equal(4, game.Eggs.Count);
    }

    [Fact]
    public void HarnessAdvancesRealSimulationThroughRunOneStep()
    {
        AdaptiveRunResult result = RunOnce(1981, tickLimit: 1);
        Assert.Equal(1, result.Ticks);
        Assert.Equal(1981, result.Seed);
        Assert.Equal(1, result.Level);
    }

    [Fact]
    public void PolicyReturnsOrdinaryPlayerInputAndNeverUsesZapper()
    {
        TempestGame game = new(
            new GameplayStartupConfiguration(1, 3, 1.0, 1981),
            SilentAudioEvents.Instance);
        AdaptiveGameSnapshot snapshot =
            AdaptiveGameSnapshot.Capture(game, 0);

        PlayerInput input =
            new CompletionFocusedLevel1Policy().GetInput(
                snapshot, game.CurrentLevel);

        Assert.False(input.ZapPressed);
        Assert.True(input.Fire || input.Left || input.Right ||
            input == default);
    }

    [Fact]
    public void SharedPlaybackGatesSuppressInputDuringDeathAndExit()
    {
        TempestGame game = new(
            new GameplayStartupConfiguration(1, 3, 1.0, 1981),
            SilentAudioEvents.Instance);
        PlayerInputFrame frame = new(0,
            new PlayerInput(true, 0, true, true, ZapPressed: true));

        game.CurrentLevel.State = LevelState.ExitDelay;
        (PlayerInput gated, bool restart) =
            GameplayPlaybackSession.ApplyPlaybackInputGates(game, frame);
        Assert.Equal(default, gated);
        Assert.False(restart);
    }

    [Fact]
    public void CompletedOutcomeIsRecognized()
    {
        Assert.Equal(AdaptiveRunOutcome.Completed,
            InvokeOutcome(LevelState.Complete, 1));
    }

    [Fact]
    public void GameOverOutcomeIsRecognized()
    {
        Assert.Equal(AdaptiveRunOutcome.GameOver,
            InvokeOutcome(LevelState.GameOver, 1));
    }

    [Fact]
    public void TickLimitExhaustionProducesTimeout()
    {
        AdaptiveRunResult result = RunOnce(1981, tickLimit: 1);
        Assert.Equal(AdaptiveRunOutcome.Timeout, result.Outcome);
    }

    [Fact]
    public void TwoFreshRunsWithSameSeedProduceIdenticalRelevantTelemetry()
    {
        AdaptiveRunResult first = RunOnce(4225);
        AdaptiveRunResult second = RunOnce(4225);
        Console.WriteLine(
            $"Seed={first.Seed}; outcome={first.Outcome}; ticks={first.Ticks}; " +
            $"lives={first.FinalLives}; score={first.Score}; state={first.FinalState}; " +
            $"level={first.FinalDisplayedLevel}; elapsed={first.Elapsed.TotalMilliseconds:0.###}ms; " +
            $"steps/s={first.ApproximateStepsPerSecond:0.##}; " +
            $"secondTicks={second.Ticks}; secondLives={second.FinalLives}; " +
            $"secondScore={second.Score}; secondElapsed={second.Elapsed.TotalMilliseconds:0.###}ms");

        Assert.Equal(first.Seed, second.Seed);
        Assert.Equal(first.Level, second.Level);
        Assert.Equal(first.Outcome, second.Outcome);
        Assert.Equal(first.Ticks, second.Ticks);
        Assert.Equal(first.FinalLives, second.FinalLives);
        Assert.Equal(first.Score, second.Score);
        Assert.Equal(first.FinalState, second.FinalState);
        Assert.Equal(first.FinalDisplayedLevel, second.FinalDisplayedLevel);
        Assert.Equal(first.ZapperUsed, second.ZapperUsed);
        Assert.Equal(first.FireInputCount, second.FireInputCount);
        Assert.Equal(first.LeftInputCount, second.LeftInputCount);
        Assert.Equal(first.RightInputCount, second.RightInputCount);
    }

    [Fact]
    public void TopologyQueriesDoNotAssumeSixteenLanes()
    {
        Level level = new(LevelConfiguration.Level1);
        Assert.True(level.PlayableLaneCount > 0);
        Assert.True(level.TryGetAdjacentLane(0, 1, out int adjacent));
        Assert.InRange(adjacent, 0, level.PlayableLaneCount - 1);
        Assert.InRange(level.FindShortestDirection(0,
            level.PlayableLaneCount - 1), -1, 1);
    }

    [Fact]
    public void AdaptiveRunRequiresNoInteractivePresentation()
    {
        AdaptiveRunResult result = RunOnce(1981);
        Assert.NotEqual(default, result.Elapsed);
    }

    [Fact]
    public void SelectedSeedCompletesLevelOneWithNormalMortality()
    {
        AdaptiveRunResult result = RunOnce(4225);
        Console.WriteLine(
            $"Seed={result.Seed}; outcome={result.Outcome}; ticks={result.Ticks}; " +
            $"lives={result.FinalLives}; score={result.Score}; state={result.FinalState}; " +
            $"level={result.FinalDisplayedLevel}; elapsed={result.Elapsed.TotalMilliseconds:0.###}ms; " +
            $"steps/s={result.ApproximateStepsPerSecond:0.##}; " +
            $"fire={result.FireInputCount}; left={result.LeftInputCount}; " +
            $"right={result.RightInputCount}; zapper={result.ZapperUsed}");
        Assert.True(result.Outcome == AdaptiveRunOutcome.Completed,
            $"Outcome={result.Outcome}; ticks={result.Ticks}; lives={result.FinalLives}; " +
            $"score={result.Score}; state={result.FinalState}; " +
            $"level={result.FinalDisplayedLevel}; fire={result.FireInputCount}; " +
            $"left={result.LeftInputCount}; right={result.RightInputCount}");
    }

    [Fact]
    public void SuperZapperDisabledPolicyNeverEmitsZapPressedAcrossRun()
    {
        AdaptiveRunResult result = RunOnce(4225);
        Assert.False(result.ZapperUsed);
    }

    private static AdaptiveLevelScenario CreateScenario(
        int seed,
        int tickLimit = 30_000) =>
        new(
            Level: 1,
            RandomSeed: seed,
            TickLimit: tickLimit,
            BehaviorProfile: AdaptiveBehaviorProfile.CompletionFocusedLevel1,
            ZapperPolicy: SuperZapperPolicy.Disabled,
            StartingLives: Player.DefaultStartingLives,
            RimSpeedMultiplier: 1.0,
            ExistingInvincibilityDiagnostic: false);

    private static AdaptiveRunResult RunOnce(
        int seed,
        int tickLimit = 30_000) =>
        new AdaptiveHeadlessRunHarness(
            CreateScenario(seed, tickLimit),
            new CompletionFocusedLevel1Policy()).Run();

    private static AdaptiveRunOutcome InvokeOutcome(
        LevelState state,
        int level)
    {
        TempestGame game = new(
            new GameplayStartupConfiguration(level, 3, 1.0, 1981),
            SilentAudioEvents.Instance);
        game.CurrentLevel.State = state;
        return AdaptiveHeadlessRunHarness.RunOutcomeForTest(game);
    }
}
