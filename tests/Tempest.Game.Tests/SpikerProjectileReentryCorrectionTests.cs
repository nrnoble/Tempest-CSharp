using System.Reflection;
using Tempest.Game;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class SpikerProjectileReentryCorrectionTests
{
    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(8)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(16)]
    [InlineData(17)]
    public void ProductionSpikerProjectileUsesFiringOriginAndOutpacesItsSpiker(
        int displayedLevel)
    {
        TempestGame game = new(
            startingProductionLevel: displayedLevel,
            random: new MaximumSpikerSpeedRandom(),
            enemyFiringOpportunityHz: 60);
        game.EnableEnemyActorTelemetryCapture();
        Spiker spiker = CreateSelectedSpiker(game);
        SetSpikerState(spiker, SpikerState.Building, height: 40);
        AddEnemy(game, spiker);

        InvokePrivate(game, "UpdateProductionSpikerFiring");

        EnemyBullet projectile = Assert.Single(game.EnemyBullets);
        Assert.Equal(spiker.EdgeIndex, projectile.EdgeIndex);
        Assert.Equal(spiker.Height, projectile.Height);
        Assert.True(projectile.MovementSpeed > spiker.Speed,
            $"Level {displayedLevel}: projectile {projectile.MovementSpeed} " +
            $"must exceed Spiker {spiker.Speed}.");

        EnemyActorTelemetryEvent firing = Assert.Single(
            game.EnemyActorTelemetryEvents,
            candidate => candidate.Kind == EnemyActorTelemetryEventKind.Fired);
        Assert.Same(spiker, firing.Actor);
        Assert.Same(projectile, firing.Projectile);
        Assert.Equal(spiker.EdgeIndex, firing.ActorLane);
        Assert.Equal(spiker.Height, firing.ActorHeight);
        Assert.Equal(projectile.EdgeIndex, firing.ProjectileLane);
        Assert.Equal(projectile.Height, firing.ProjectileHeight);

        float ownerHeight = spiker.Height;
        float initialProjectileHeight = projectile.Height;
        projectile.Advance();
        Assert.Equal(ownerHeight, spiker.Height);
        Assert.True(projectile.Height - initialProjectileHeight > 0);

        RemoveEnemy(game, spiker);
        projectile.Advance();
        Assert.Contains(projectile, game.EnemyBullets);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(20)]
    [InlineData(21)]
    public void AlreadyFasterProductionSpikerProjectileRatesRemainUnchanged(
        int displayedLevel)
    {
        TempestGame game = new(
            startingProductionLevel: displayedLevel,
            random: new MaximumSpikerSpeedRandom(),
            enemyFiringOpportunityHz: 60);
        Spiker spiker = CreateSelectedSpiker(game);
        SetSpikerState(spiker, SpikerState.Building, height: 40);
        AddEnemy(game, spiker);

        InvokePrivate(game, "UpdateProductionSpikerFiring");

        EnemyBullet projectile = Assert.Single(game.EnemyBullets);
        Assert.Equal(game.CurrentLevel.Configuration.EnemyBulletMovementSpeed,
            projectile.MovementSpeed);
        Assert.True(projectile.MovementSpeed > spiker.Speed);
    }

    [Fact]
    public void GrowthRetreatShotUsesTheSameOriginAndFasterMovementRule()
    {
        LevelConfiguration configuration =
            Assert.IsType<LevelConfiguration>(
                LevelProgression.GetProductionLevel(4));
        Level level = new(configuration);
        Spiker spiker = new(edgeIndex: 2, speed: 4.5f);
        EnemyBullet? projectile = null;

        for (int tick = 0; tick < 500 && projectile is null; tick++)
        {
            projectile = spiker.Update(
                level,
                static () => true,
                static (_, _) => 100,
                enemyBulletMovementSpeed:
                    configuration.EnemyBulletMovementSpeed);
        }

        EnemyBullet fired = Assert.IsType<EnemyBullet>(projectile);
        Assert.Equal(spiker.EdgeIndex, fired.EdgeIndex);
        Assert.Equal(spiker.Height, fired.Height);
        Assert.True(fired.MovementSpeed > spiker.Speed);
        Assert.Equal(SpikerState.Retreating, spiker.State);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(16)]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    [InlineData(23)]
    [InlineData(24)]
    [InlineData(25)]
    [InlineData(26)]
    [InlineData(27)]
    public void AffectedProductionReentryDrawsFreshLaneAndPermitsSameLane(int displayedLevel)
    {
        LevelConfiguration configuration =
            Assert.IsType<LevelConfiguration>(
                LevelProgression.GetProductionLevel(displayedLevel));
        ReentryLaneRandom random = new(
            selectedLane: 3,
            playableLaneCount: configuration.PlayableLaneCount);
        TempestGame game = CreateReturnedSpiker(
            displayedLevel,
            selectedLane: 3,
            random).Game;
        Spiker spiker = Assert.Single(game.Spikers);
        random.ResetLaneDraws();

        InvokePrivate(game, "UpdateSpikers");

        Assert.Equal(1, random.LaneDraws);
        Assert.Equal(3, spiker.EdgeIndex);
        Assert.Equal(SpikerState.Building, spiker.State);
        Assert.Contains(spiker, game.Spikers);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(16)]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    [InlineData(23)]
    [InlineData(24)]
    [InlineData(25)]
    [InlineData(26)]
    [InlineData(27)]
    public void AffectedProductionReentryUsesDifferentSelectedLane(int displayedLevel)
    {
        LevelConfiguration configuration =
            Assert.IsType<LevelConfiguration>(
                LevelProgression.GetProductionLevel(displayedLevel));
        int selectedLane = 4 % configuration.PlayableLaneCount;
        ReentryLaneRandom random = new(
            selectedLane,
            configuration.PlayableLaneCount);
        TempestGame game = CreateReturnedSpiker(
            displayedLevel,
            selectedLane: 3,
            random).Game;
        Spiker spiker = Assert.Single(game.Spikers);
        random.ResetLaneDraws();

        InvokePrivate(game, "UpdateSpikers");

        Assert.Equal(1, random.LaneDraws);
        Assert.Equal(selectedLane, spiker.EdgeIndex);
        Assert.Equal(SpikerState.Building, spiker.State);
        Assert.Contains(spiker, game.Spikers);
    }

    [Fact]
    public void FreshLaneSelectionIsDeterministicAcrossRepeatedReentries()
    {
        (TempestGame firstGame, Spiker firstSpiker) =
            CreateReturnedSpiker(16, 15, new Random(20261230));
        (TempestGame secondGame, Spiker secondSpiker) =
            CreateReturnedSpiker(16, 15, new Random(20261230));

        for (int cycle = 0; cycle < 10; cycle++)
        {
            InvokePrivate(firstGame, "UpdateSpikers");
            InvokePrivate(secondGame, "UpdateSpikers");

            Assert.Equal(firstSpiker.EdgeIndex, secondSpiker.EdgeIndex);

            SetSpikerState(
                firstSpiker, SpikerState.ReturnedToReserve, height: 0);
            SetSpikerState(
                secondSpiker, SpikerState.ReturnedToReserve, height: 0);
        }
    }

    private static (TempestGame Game, Spiker Spiker) CreateReturnedSpiker(
        int displayedLevel, int selectedLane, Random? random)
    {
        TempestGame game = new(
            startingProductionLevel: displayedLevel,
            random: random ?? new MaximumSpikerSpeedRandom());
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger
            ?? throw new InvalidOperationException("Production Spiker tests require a ledger.");
        int originalId = ledger.OriginalIdsInReserve().First();
        ledger.MarkOriginalEgg(originalId);
        ledger.CommitOriginalAsSpiker(originalId);
        Spiker spiker = new(selectedLane, speed: 1.5f, originalId);
        SetSpikerState(spiker, SpikerState.ReturnedToReserve, height: 0);
        AddEnemy(game, spiker);
        return (game, spiker);
    }

    private static Spiker CreateSelectedSpiker(TempestGame game)
    {
        Egg egg = game.Eggs[0];
        if (game.CurrentLevel.Configuration.DisplayedLevel == 6)
        {
            return new Spiker(
                egg.EdgeIndex,
                (6 - 1) / 48f + 2.5f + 1.999998f,
                egg.OriginalSlotId);
        }

        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger
            ?? throw new InvalidOperationException("The selected level has no production ledger.");
        ledger.CommitOriginalAsSpiker(egg.OriginalSlotId);
        MethodInfo factory = typeof(TempestGame).GetMethod(
            "CreateLevel3MixedEnemy",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The mixed-wave enemy factory was not found.");
        return Assert.IsType<Spiker>(factory.Invoke(game, [egg]));
    }

    private static void AddEnemy(TempestGame game, Spiker spiker)
    {
        GetPrivateList<Spiker>(game, "spikers").Add(spiker);
        GetPrivateList<object>(game, "developmentCollisionOrder").Add(spiker);
    }

    private static void RemoveEnemy(TempestGame game, Spiker spiker)
    {
        Assert.True(GetPrivateList<Spiker>(game, "spikers").Remove(spiker));
        Assert.True(GetPrivateList<object>(game, "developmentCollisionOrder").Remove(spiker));
    }

    private static void SetSpikerState(
        Spiker spiker, SpikerState state, float height)
    {
        typeof(Spiker).GetProperty(nameof(Spiker.State))!
            .SetValue(spiker, state);
        typeof(Enemy).GetProperty(nameof(Enemy.Height))!
            .SetValue(spiker, height);
    }

    private static void InvokePrivate(TempestGame game, string methodName) =>
        (typeof(TempestGame).GetMethod(
            methodName, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException(
                $"TempestGame.{methodName} is missing."))
        .Invoke(game, null);

    private static List<T> GetPrivateList<T>(TempestGame game, string fieldName)
    {
        FieldInfo field = typeof(TempestGame).GetField(
            fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException(
                $"Game collection '{fieldName}' was not found.");
        return (List<T>)(field.GetValue(game)
            ?? throw new InvalidOperationException(
                $"Game collection '{fieldName}' is null."));
    }

    private sealed class MaximumSpikerSpeedRandom : Random
    {
        public override double NextDouble() => 0.999999f;

        public override int Next(int minValue, int maxValue) =>
            minValue == 0 && maxValue == 256
                ? 255
                : minValue;
    }

    private sealed class ReentryLaneRandom(
        int selectedLane, int playableLaneCount) : Random
    {
        public int LaneDraws { get; private set; }

        public void ResetLaneDraws() => LaneDraws = 0;

        public override double NextDouble() => 0;

        public override int Next(int minValue, int maxValue)
        {
            if (minValue == 0 && maxValue == playableLaneCount)
            {
                LaneDraws++;
                return selectedLane;
            }

            return minValue;
        }
    }
}
