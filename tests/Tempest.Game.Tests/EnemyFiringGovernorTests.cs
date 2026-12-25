using System.Reflection;
using Tempest.Game;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class EnemyFiringGovernorTests
{
    [Fact]
    public void OpportunityPredictionMatchesAdvancementWithoutMutation()
    {
        EnemyFiringOpportunityScheduler predicted = new(20);
        IReadOnlyList<int> future =
            predicted.PredictFutureOpportunityUpdates(30);
        IReadOnlyList<int> repeated =
            predicted.PredictFutureOpportunityUpdates(30);
        EnemyFiringOpportunityScheduler advanced = new(20);
        List<int> actual = [];
        for (int update = 1; update <= 30; update++)
            if (advanced.AdvanceOneSimulationUpdate())
                actual.Add(update);

        Assert.Equal(future, repeated);
        Assert.Equal(actual, future);
    }

    [Theory]
    [InlineData(0, 0x00)]
    [InlineData(1, 0xE0)]
    [InlineData(2, 0xF0)]
    [InlineData(3, 0xFA)]
    [InlineData(4, 0xFF)]
    [InlineData(5, 0xFF)]
    public void PressureThresholdMatchesRomTable(int activeShots, int threshold) =>
        Assert.Equal(threshold, EnemyFiringGovernor.PressureThresholdFor(activeShots));

    [Fact]
    public void ReadyActorAtFiringDepthFiresWithZeroPressureAndReloads()
    {
        ShotDelay delay = new();
        bool fired = TryFire(delay, height: 343, activeShots: 0, capacity: 2,
            random: static (_, _) => 0, out EnemyBullet? bullet);

        Assert.True(fired);
        Assert.NotNull(bullet);
        Assert.Equal(7, bullet.EdgeIndex);
        Assert.Equal(343, bullet.Height);
        Assert.Equal(77, delay.Remaining);
    }

    [Fact]
    public void ActorPastFiringDepthCannotConsumeDelayOrRandomness()
    {
        ShotDelay delay = new();
        int randomCalls = 0;
        bool fired = TryFire(delay, height: 344, activeShots: 0, capacity: 2,
            random: (_, _) =>
            {
                randomCalls++;
                return 0;
            }, out EnemyBullet? bullet);

        Assert.False(fired);
        Assert.Null(bullet);
        Assert.Equal(0, delay.Remaining);
        Assert.Equal(0, randomCalls);
    }

    [Theory]
    [InlineData(1, 0xE0, 0xDF, 0xE0)]
    [InlineData(2, 0xF0, 0xEF, 0xF0)]
    [InlineData(3, 0xFA, 0xF9, 0xFA)]
    public void PressureRejectionKeepsActorReadyAndBoundaryRollCanFire(
        int activeShots, int threshold, int rejectedRoll, int acceptedRoll)
    {
        ShotDelay delay = new();
        Queue<int> rolls = new([rejectedRoll, acceptedRoll]);

        Assert.False(TryFire(delay, height: 100, activeShots, capacity: 5,
            (_, _) => rolls.Dequeue(), out EnemyBullet? rejectedBullet));
        Assert.Null(rejectedBullet);
        Assert.Equal(0, delay.Remaining);

        Assert.True(TryFire(delay, height: 100, activeShots, capacity: 5,
            (_, _) => rolls.Dequeue(), out EnemyBullet? acceptedBullet));
        Assert.NotNull(acceptedBullet);
        Assert.Equal(77, delay.Remaining);
        Assert.Equal(threshold, EnemyFiringGovernor.PressureThresholdFor(activeShots));
    }

    [Fact]
    public void FullCapacityDrawsRandomnessThenLeavesReadyActorReady()
    {
        ShotDelay delay = new();
        int randomCalls = 0;
        bool fired = TryFire(delay, height: 100, activeShots: 2, capacity: 2,
            (_, _) =>
            {
                randomCalls++;
                return 0xFF;
            },
            out EnemyBullet? bullet);

        Assert.False(fired);
        Assert.Null(bullet);
        Assert.Equal(0, delay.Remaining);
        Assert.Equal(1, randomCalls);
    }

    [Fact]
    public void ProductionTankerDoesNotEvaluateGovernorWithoutFiringOpportunity()
    {
        FiringRandom random = new();
        TempestGame game = new(startingProductionLevel: 14, random: random);
        Tanker tanker = new(edgeIndex: 7, originalSlotId: 0,
            bulletAmmunition: 2, bulletTimer: 0);
        GetPrivateList<Tanker>(game, "tankers").Add(tanker);

        SetEnemyFiringOpportunityReady(game, false);
        UpdateTankerAndSharedFiring(game);

        Assert.Empty(game.EnemyBullets);
        Assert.Equal(0, random.FiringRolls);
        Assert.Equal(0, tanker.ShotDelayTicks);
    }

    [Fact]
    public void SharedFiringPhaseDoesNotAdvanceAnySpeciesWithoutAnOpportunity()
    {
        FiringRandom random = new();
        TempestGame game = new(startingProductionLevel: 14, random: random);
        (Tanker tanker, Flipper flipper, Spiker spiker) =
            AddSharedFiringActors(game);
        tanker.ReloadShotDelay(3);
        flipper.ReloadShotDelay(3);
        spiker.ReloadShotDelay(3);
        SetEnemyFiringOpportunityReady(game, false);

        UpdateSharedEnemyFiringPhase(game);

        Assert.Empty(game.EnemyBullets);
        Assert.Equal(0, random.FiringRolls);
        Assert.Equal(3, tanker.ShotDelayTicks);
        Assert.Equal(3, flipper.ShotDelayTicks);
        Assert.Equal(3, spiker.ShotDelayTicks);
    }

    [Fact]
    public void SharedFiringPhaseEvaluatesEachSpeciesOnceInDeterministicHostOrder()
    {
        FiringRandom random = new();
        TempestGame game = new(startingProductionLevel: 18, random: random);
        (Tanker tanker, Flipper flipper, Spiker spiker) =
            AddSharedFiringActors(game);
        game.EnableEnemyActorTelemetryCapture();

        UpdateSharedEnemyFiringPhase(game);

        Assert.Equal(3, game.EnemyBullets.Count);
        Assert.Equal(3, random.FiringRolls);
        Assert.Equal(game.CurrentLevel.Configuration.FlipperShotHoldoffTicks,
            tanker.ShotDelayTicks);
        Assert.Equal(game.CurrentLevel.Configuration.FlipperShotHoldoffTicks,
            flipper.ShotDelayTicks);
        Assert.Equal(game.CurrentLevel.Configuration.FlipperShotHoldoffTicks,
            spiker.ShotDelayTicks);
        EnemyActorTelemetryEvent[] firedEvents =
            game.EnemyActorTelemetryEvents
                .Where(evt => evt.Kind == EnemyActorTelemetryEventKind.Fired)
                .ToArray();
        Assert.Equal(
            new Enemy[] { tanker, flipper, spiker },
            firedEvents.Select(evt => evt.Actor));
        Assert.All(firedEvents, evt =>
        {
            Assert.Equal(
                game.CurrentLevel.Configuration.DisplayedLevel,
                evt.DisplayedLevel);
            Assert.NotNull(evt.ActorState);
            Assert.Equal(evt.Actor.EdgeIndex, evt.ActorLane);
            Assert.Equal(evt.Actor.Height, evt.ActorHeight);
            Assert.NotNull(evt.Projectile);
            Assert.Equal(evt.Projectile.EdgeIndex, evt.ProjectileLane);
            Assert.Equal(evt.Projectile.Height, evt.ProjectileHeight);
        });
    }

    [Fact]
    public void MixedSpeciesFiringConsumesTheGameplayRandomStreamDeterministically()
    {
        var first = RunSeededMixedFiringOpportunity(4225);
        var replay = RunSeededMixedFiringOpportunity(4225);

        Assert.Equal(first.Bullets, replay.Bullets);
        Assert.Equal(first.FiredActors, replay.FiredActors);
        Assert.Equal(first.NextRandomValue, replay.NextRandomValue);
    }

    [Fact]
    public void MixedSpeciesShareCapacityAndKeepRandomChecksBeforeCapacity()
    {
        ScriptedFiringRandom random = new([255, 0, 255]);
        TempestGame game = new(startingProductionLevel: 14, random: random);
        (Tanker tanker, Flipper flipper, Spiker spiker) =
            AddSharedFiringActors(game);
        int capacity = game.CurrentLevel.Configuration.MaximumActiveEnemyShots;
        List<EnemyBullet> bullets = GetPrivateList<EnemyBullet>(game, "enemyBullets");
        for (int index = 0; index < capacity - 1; index++)
            bullets.Add(new EnemyBullet(index, 20));
        game.EnableEnemyActorTelemetryCapture();

        UpdateSharedEnemyFiringPhase(game);

        Assert.Equal(capacity, bullets.Count);
        Assert.Equal(3, random.FiringRolls);
        (Enemy Actor, EnemyActorTelemetryEventKind Kind)[] expectedOutcomes =
        [
            (tanker, EnemyActorTelemetryEventKind.Fired),
            (flipper, EnemyActorTelemetryEventKind.FiringRandomCheckRejected),
            (spiker, EnemyActorTelemetryEventKind.ProjectileAllocationRejected)
        ];
        Assert.Equal(
            expectedOutcomes,
            game.EnemyActorTelemetryEvents
                .Where(evt => evt.Kind is
                    EnemyActorTelemetryEventKind.Fired or
                    EnemyActorTelemetryEventKind.FiringRandomCheckRejected or
                    EnemyActorTelemetryEventKind.ProjectileAllocationRejected)
                .Select(evt => (evt.Actor, evt.Kind)));
        Assert.Equal(game.CurrentLevel.Configuration.FlipperShotHoldoffTicks,
            tanker.ShotDelayTicks);
        Assert.Equal(0, flipper.ShotDelayTicks);
        Assert.Equal(0, spiker.ShotDelayTicks);
    }

    [Fact]
    public void OpportunitySchedulerIsDeterministicAndIndependentOfHostFrameRate()
    {
        EnemyFiringOpportunityScheduler candidate =
            new(EnemyFiringOpportunityScheduler.DefaultOpportunityHz);
        EnemyFiringOpportunityScheduler replay =
            new(EnemyFiringOpportunityScheduler.DefaultOpportunityHz);
        int candidatePasses = 0;
        int replayPasses = 0;

        for (int tick = 0; tick < 6000; tick++)
        {
            bool candidatePass = candidate.AdvanceOneSimulationUpdate();
            bool replayPass = replay.AdvanceOneSimulationUpdate();
            Assert.Equal(candidatePass, replayPass);
            candidatePasses += candidatePass ? 1 : 0;
            replayPasses += replayPass ? 1 : 0;
        }

        Assert.Equal(1999, candidatePasses);
        Assert.Equal(candidatePasses, replayPasses);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void OpportunitySchedulerRejectsInvalidCadence(double cadence) =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new EnemyFiringOpportunityScheduler(cadence));

    [Fact]
    public void OpportunityPassAdvancesShotDelayButHostUpdatesDoNot()
    {
        EnemyFiringOpportunityScheduler scheduler = new(27.34375);
        ShotDelay delay = new();
        delay.Reload(2);
        int opportunityPasses = 0;

        for (int tick = 0; tick < 60; tick++)
        {
            if (scheduler.AdvanceOneSimulationUpdate())
            {
                opportunityPasses++;
                delay.Advance();
            }
        }

        Assert.InRange(opportunityPasses, 27, 28);
        Assert.Equal(0, delay.Remaining);
    }

    [Fact]
    public void FixedCadencePreservesRepeatOpportunityMechanicsWithoutLifetimeLimit()
    {
        EnemyFiringOpportunityScheduler scheduler =
            new(EnemyFiringOpportunityScheduler.DefaultOpportunityHz);
        ShotDelay delay = new();
        List<int> firingHostTicks = [];

        for (int hostTick = 1; hostTick <= 600; hostTick++)
        {
            if (!scheduler.AdvanceOneSimulationUpdate())
                continue;

            if (EnemyFiringGovernor.TryFire(
                    lifecycleEligible: true,
                    height: 100,
                    edgeIndex: 7,
                    delay.Advance,
                    delay.Reload,
                    activeShotCount: 0,
                    shotCapacity: 2,
                    shotHoldoffTicks: 74,
                    projectileSpeed: 3,
                    static (_, _) => 255,
                    out EnemyBullet? bullet))
            {
                Assert.NotNull(bullet);
                firingHostTicks.Add(hostTick);
            }
        }

        Assert.True(firingHostTicks.Count >= 3);
    }

    [Fact]
    public void EnemyFiringHzCommandLineUsesProductionDefaultAndParsesFixedOverride()
    {
        Assert.True(DebugController.TryParseEnemyFiringOpportunityHz(
            [], out double defaultHz, out string? defaultError));
        Assert.Equal(20.0, defaultHz);
        Assert.Null(defaultError);

        Assert.True(DebugController.TryParseEnemyFiringOpportunityHz(
            ["--enemy-firing-hz", "30.5"], out double overrideHz, out string? overrideError));
        Assert.Equal(30.5, overrideHz);
        Assert.Null(overrideError);
    }

    [Theory]
    [InlineData("24", 24.0)]
    [InlineData("27.34375", 27.34375)]
    public void EnemyFiringHzOverridesReachTheGame(string value, double expected)
    {
        Assert.True(DebugController.TryParseEnemyFiringOpportunityHz(
            ["--enemy-firing-hz", value], out double cadence, out string? error), error);
        TempestGame game = new(enemyFiringOpportunityHz: cadence);

        Assert.Equal(expected, cadence);
        Assert.InRange(game.EnemyFiringOpportunityHz, expected - 0.0001, expected + 0.0001);
    }

    [Fact]
    public void DefaultCadenceAppliesAtStartupAndSurvivesProductionProgression()
    {
        TempestGame normal = new();
        TempestGame direct = new(startingProductionLevel: 7);
        Assert.InRange(normal.EnemyFiringOpportunityHz, 19.9999, 20.0001);
        for (int level = 1; level <= 99; level++)
        {
            TempestGame levelGame = new(startingProductionLevel: level);
            Assert.InRange(levelGame.EnemyFiringOpportunityHz, 19.9999, 20.0001);
        }

        typeof(TempestGame).GetMethod("CompleteSuccessfulExit",
            BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(direct, null);

        Assert.Equal(8, direct.CurrentLevel.Configuration.DisplayedLevel);
        Assert.InRange(direct.EnemyFiringOpportunityHz, 19.9999, 20.0001);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("not-a-number")]
    [InlineData("NaN")]
    public void EnemyFiringHzCommandLineRejectsInvalidValues(string value)
    {
        Assert.False(DebugController.TryParseEnemyFiringOpportunityHz(
            ["--enemy-firing-hz", value], out _, out string? error));
        Assert.NotNull(error);
    }

    [Fact]
    public void ProductionTankerUsesSharedCapacityAndRechargeInsteadOfFiniteAmmunition()
    {
        FiringRandom random = new();
        TempestGame game = new(startingProductionLevel: 14, random: random);
        Tanker tanker = new(edgeIndex: 7, originalSlotId: 0,
            bulletAmmunition: 2, bulletTimer: 0);
        GetPrivateList<Tanker>(game, "tankers").Add(tanker);

        UpdateTankerAndSharedFiring(game);
        Assert.Single(game.EnemyBullets);
        Assert.Equal(41, tanker.ShotDelayTicks);
        Assert.Equal(2, tanker.BulletAmmunition);
        Assert.Equal(0, tanker.BulletTimer);

        for (int tick = 0; tick < 17; tick++)
            UpdateTankerAndSharedFiring(game);

        Assert.Single(game.EnemyBullets);
        Assert.Equal(24, tanker.ShotDelayTicks);
        Assert.Equal(2, tanker.BulletAmmunition);

        for (int tick = 0; tick < 25; tick++)
            UpdateTankerAndSharedFiring(game);

        Assert.Equal(2, game.EnemyBullets.Count);
        Assert.Equal(41, tanker.ShotDelayTicks);
        Assert.Equal(2, tanker.BulletAmmunition);
        Assert.Equal(2, random.FiringRolls);
    }

    [Fact]
    public void ProductionTankerCanFireWithNoLegacyAmmunition()
    {
        TempestGame game = new(startingProductionLevel: 14, random: new FiringRandom());
        Tanker tanker = new(edgeIndex: 7, originalSlotId: 0,
            bulletAmmunition: 0, bulletTimer: 0);
        GetPrivateList<Tanker>(game, "tankers").Add(tanker);

        UpdateTankerAndSharedFiring(game);

        Assert.Single(game.EnemyBullets);
        Assert.Equal(0, tanker.BulletAmmunition);
        Assert.Equal(41, tanker.ShotDelayTicks);
    }

    [Fact]
    public void ProductionTankerCannotBypassSharedShotCapacity()
    {
        FiringRandom random = new();
        TempestGame game = new(startingProductionLevel: 14, random: random);
        List<EnemyBullet> bullets = GetPrivateList<EnemyBullet>(game, "enemyBullets");
        bullets.Add(new EnemyBullet(1, 10));
        bullets.Add(new EnemyBullet(2, 10));
        Tanker tanker = new(edgeIndex: 7, originalSlotId: 0,
            bulletAmmunition: 2, bulletTimer: 0);
        GetPrivateList<Tanker>(game, "tankers").Add(tanker);

        UpdateTankerAndSharedFiring(game);

        Assert.Equal(2, bullets.Count);
        Assert.Equal(0, tanker.ShotDelayTicks);
        Assert.Equal(2, tanker.BulletAmmunition);
        Assert.Equal(1, random.FiringRolls);
    }

    [Fact]
    public void ProductionSpikerDoesNotEvaluateGovernorWithoutFiringOpportunity()
    {
        FiringRandom random = new();
        TempestGame game = new(startingProductionLevel: 14, random: random);
        Egg egg = game.Eggs[0];
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        ledger.CommitOriginalAsSpiker(egg.OriginalSlotId);
        MethodInfo factory = typeof(TempestGame).GetMethod(
            "CreateLevel3MixedEnemy", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The mixed-wave enemy factory was not found.");
        Spiker spiker = Assert.IsType<Spiker>(factory.Invoke(game, [egg]));
        List<Egg> eggs = (List<Egg>)(typeof(Level).GetField(
            "eggs", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(game.CurrentLevel)
            ?? throw new InvalidOperationException("The Level Egg collection was not found."));
        Assert.True(eggs.Remove(egg));
        typeof(Enemy).GetProperty(nameof(Enemy.Height))!.SetValue(spiker, 20f);
        GetPrivateList<Spiker>(game, "spikers").Add(spiker);

        SetEnemyFiringOpportunityReady(game, false);
        UpdateProductionSpiker(game);

        Assert.Empty(game.EnemyBullets);
        Assert.Equal(0, random.FiringRolls);
        Assert.Equal(0, spiker.ShotDelayTicks);
    }

    [Fact]
    public void ProductionSpikerCanFireAndRepeatWithoutGrowthRetreatTransition()
    {
        TempestGame game = new(startingProductionLevel: 14, random: new FiringRandom());
        Egg egg = game.Eggs[0];
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        ledger.CommitOriginalAsSpiker(egg.OriginalSlotId);
        MethodInfo factory = typeof(TempestGame).GetMethod(
            "CreateLevel3MixedEnemy", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The mixed-wave enemy factory was not found.");
        Spiker spiker = Assert.IsType<Spiker>(factory.Invoke(game, [egg]));
        List<Egg> eggs = (List<Egg>)(typeof(Level).GetField(
            "eggs", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(game.CurrentLevel)
            ?? throw new InvalidOperationException("The Level Egg collection was not found."));
        Assert.True(eggs.Remove(egg));
        typeof(Enemy).GetProperty(nameof(Enemy.Height))!.SetValue(spiker, 20f);
        GetPrivateList<Spiker>(game, "spikers").Add(spiker);
        GetPrivateList<object>(game, "developmentCollisionOrder").Add(spiker);

        UpdateProductionSpiker(game);

        Assert.Single(game.EnemyBullets);
        Assert.Equal(SpikerState.Building, spiker.State);
        Assert.Equal(0, spiker.Growth);
        Assert.Equal(41, spiker.ShotDelayTicks);

        for (int tick = 0; tick < 42; tick++)
            UpdateProductionSpiker(game);

        Assert.Equal(2, game.EnemyBullets.Count);
        Assert.Equal(41, spiker.ShotDelayTicks);
        Assert.NotEqual(SpikerState.ReturnedToReserve, spiker.State);
    }

    private static bool TryFire(
        ShotDelay delay,
        float height,
        int activeShots,
        int capacity,
        Func<int, int, int> random,
        out EnemyBullet? bullet) =>
        EnemyFiringGovernor.TryFire(
            lifecycleEligible: true,
            height,
            edgeIndex: 7,
            delay.Advance,
            delay.Reload,
            activeShots,
            capacity,
            shotHoldoffTicks: 77,
            projectileSpeed: 3,
            random,
            out bullet);

    private static void UpdateTankers(TempestGame game) =>
        (typeof(TempestGame).GetMethod("UpdateTankers",
            BindingFlags.Instance | BindingFlags.NonPublic)
         ?? throw new InvalidOperationException("TempestGame.UpdateTankers is missing."))
        .Invoke(game, null);

    private static void UpdateTankerAndSharedFiring(TempestGame game)
    {
        UpdateTankers(game);
        UpdateSharedEnemyFiringPhase(game);
    }

    private static void UpdateSharedEnemyFiringPhase(TempestGame game) =>
        (typeof(TempestGame).GetMethod("UpdateSharedEnemyFiringPhase",
            BindingFlags.Instance | BindingFlags.NonPublic)
         ?? throw new InvalidOperationException(
             "TempestGame.UpdateSharedEnemyFiringPhase is missing."))
        .Invoke(game, null);

    private static void UpdateProductionSpiker(TempestGame game)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        (typeof(TempestGame).GetMethod("UpdateSpikers", flags)
         ?? throw new InvalidOperationException("TempestGame.UpdateSpikers is missing."))
        .Invoke(game, null);
        UpdateSharedEnemyFiringPhase(game);
    }

    private static (Tanker Tanker, Flipper Flipper, Spiker Spiker)
        AddSharedFiringActors(TempestGame game)
    {
        Tanker tanker = new(edgeIndex: 2, originalSlotId: 20);
        typeof(Enemy).GetProperty(nameof(Enemy.Height))!.SetValue(tanker, 100f);
        Flipper flipper = new(edge: 4, height: 100);
        Spiker spiker = new(edgeIndex: 6, speed: 2, originalSlotId: 22);
        typeof(Enemy).GetProperty(nameof(Enemy.Height))!.SetValue(spiker, 20f);
        typeof(Spiker).GetProperty(nameof(Spiker.State))!.SetValue(
            spiker, SpikerState.Building);
        GetPrivateList<Tanker>(game, "tankers").Add(tanker);
        GetPrivateList<Flipper>(game, "flippers").Add(flipper);
        GetPrivateList<Spiker>(game, "spikers").Add(spiker);
        return (tanker, flipper, spiker);
    }

    private static (
        string[] Bullets,
        string[] FiredActors,
        int NextRandomValue) RunSeededMixedFiringOpportunity(int seed)
    {
        Random random = new(seed);
        TempestGame game = new(startingProductionLevel: 18, random: random);
        AddSharedFiringActors(game);
        game.EnableEnemyActorTelemetryCapture();
        UpdateSharedEnemyFiringPhase(game);

        return (
            game.EnemyBullets
                .Select(bullet => $"{bullet.EdgeIndex}|{bullet.Height:R}")
                .ToArray(),
            game.EnemyActorTelemetryEvents
                .Where(evt => evt.Kind == EnemyActorTelemetryEventKind.Fired)
                .Select(evt => evt.Actor.GetType().Name)
                .ToArray(),
            random.Next());
    }

    private static void SetEnemyFiringOpportunityReady(
        TempestGame game, bool ready)
    {
        FieldInfo field = typeof(TempestGame).GetField(
            "enemyFiringOpportunityReady",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException(
                "TempestGame.enemyFiringOpportunityReady is missing.");
        field.SetValue(game, ready);
    }

    private static List<T> GetPrivateList<T>(TempestGame game, string fieldName)
    {
        FieldInfo field = typeof(TempestGame).GetField(
            fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"Game collection '{fieldName}' was not found.");
        return (List<T>)(field.GetValue(game)
            ?? throw new InvalidOperationException($"Game collection '{fieldName}' is null."));
    }

    private sealed class ShotDelay
    {
        public int Remaining { get; private set; }

        public bool Advance()
        {
            if (Remaining == 0)
                return true;

            Remaining--;
            return false;
        }

        public void Reload(int ticks) => Remaining = ticks;
    }

    private sealed class FiringRandom : Random
    {
        public int FiringRolls { get; private set; }

        public override int Next(int minValue, int maxValue)
        {
            if (minValue == 0 && maxValue == 256)
                FiringRolls++;
            return maxValue - 1;
        }

        public override double NextDouble() => 0;
    }

    private sealed class ScriptedFiringRandom(IEnumerable<int> rolls) : Random
    {
        private readonly Queue<int> rolls = new(rolls);
        public int FiringRolls { get; private set; }

        public override int Next(int minValue, int maxValue)
        {
            if (minValue == 0 && maxValue == 256)
            {
                FiringRolls++;
                return rolls.Dequeue();
            }

            return minValue;
        }

        public override double NextDouble() => 0;
    }
}
