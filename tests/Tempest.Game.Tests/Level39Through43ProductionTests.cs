using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using System.Reflection;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level39Through43ProductionTests
{
    [Fact]
    public void ProductionIdentityProgressionAndTerminalBoundaryAreDistinct()
    {
        LevelConfiguration[] levels =
        [
            LevelConfiguration.Level39Production,
            LevelConfiguration.Level40Production,
            LevelConfiguration.Level41Production,
            LevelConfiguration.Level42Production,
            LevelConfiguration.Level43Production
        ];

        int[] supplies = [31, 31, 35, 35, 35];
        int[] pulsars = [3, 5, 5, 5, 5];
        int[] fuseballs = [5, 3, 3, 3, 3];
        int[] spikers = [0, 0, 0, 0, 1];

        for (int index = 0; index < levels.Length; index++)
        {
            LevelConfiguration level = levels[index];
            int displayedLevel = 39 + index;
            Assert.Same(level, LevelProgression.GetProductionLevel(displayedLevel));
            Assert.Same(level, LevelProgression.GetDirectStartLevel(displayedLevel));
            Assert.Equal(displayedLevel, level.DisplayedLevel);
            Assert.Equal(38 + index, level.ProgressionIndex);
            Assert.Equal(displayedLevel, level.EffectiveGameplayParameterLevel);
            Assert.Equal(supplies[index], level.EnemySupply);
            Assert.Equal(20f, level.StartingSpikeHeight);
            Assert.Equal(2, level.PaletteIndex);
            Assert.False(level.AllowsOrdinaryFlipperSelection);
            Assert.True(level.PreservesCargoIdentityOnDeath);
            Assert.Equal(pulsars[index], Level39Through43WaveSelection.MaximumPulsars(displayedLevel));
            Assert.Equal(fuseballs[index], Level39Through43WaveSelection.MaximumFuseballs(displayedLevel));
            Assert.Equal(spikers[index], Level39Through43WaveSelection.MaximumSpikers(displayedLevel));
            Assert.Equal(20, level.FlipperShotHoldoffTicks);
            Assert.Equal(3, level.MaximumActiveEnemyShots);
            Assert.Equal(5f, level.EnemyBulletMovementSpeed);
            Assert.Equal(3.09375f, level.Flipper.ClimbSpeed);
        }

        Assert.Same(LevelConfiguration.Level39Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level38Production));
        Assert.Same(LevelConfiguration.Level40Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level39Production));
        Assert.Same(LevelConfiguration.Level41Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level40Production));
        Assert.Same(LevelConfiguration.Level42Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level41Production));
        Assert.Same(LevelConfiguration.Level43Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level42Production));
        Assert.Same(LevelConfiguration.Level44Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level43Production));
        Assert.Same(LevelConfiguration.Level64Production, LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level44Production,
            LevelProgression.GetProductionLevel(44));
    }

    [Fact]
    public void PresentationCargoAndMovementOwnersReuseTheExpectedFamilies()
    {
        LevelConfiguration[] levels =
        [
            LevelConfiguration.Level39Production,
            LevelConfiguration.Level40Production,
            LevelConfiguration.Level41Production,
            LevelConfiguration.Level42Production,
            LevelConfiguration.Level43Production
        ];

        Assert.Equal(new[] { 7, 8, 9, 10, 11 }, levels.Select(level =>
            RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(level.DisplayedLevel)));
        Assert.Equal(new[] { 6, 7, 13, 9, 8 }, levels.Select(level =>
            RomTubeMappingCatalog.ResolveShapeRow(level.DisplayedLevel)));

        Assert.Equal(
            new byte[] { 0x01, 0x01, 0x03, 0x03 },
            Level39Through43WaveSelection.TankerCargoTypeVector(39));
        Assert.Equal(
            new[] { TankerCargoSpecies.Flipper, TankerCargoSpecies.Fuseball },
            Level39Through43WaveSelection.SupportedTankerCargoSpecies(39));

        for (int displayedLevel = 40; displayedLevel <= 43; displayedLevel++)
        {
            Assert.Equal(
                new byte[] { 0x01, 0x01, 0x02, 0x03 },
                Level39Through43WaveSelection.TankerCargoTypeVector(displayedLevel));
            Assert.Equal(
                new[]
                {
                    TankerCargoSpecies.Flipper,
                    TankerCargoSpecies.Pulsar,
                    TankerCargoSpecies.Fuseball
                },
                Level39Through43WaveSelection.SupportedTankerCargoSpecies(displayedLevel));
        }

        Assert.Equal(BelowRimFlipperProgram.Straight07,
            LevelConfiguration.Level39Production.BelowRimFlipperProgram);
        Assert.Equal(BelowRimFlipperProgram.Level8ConstantFlip,
            LevelConfiguration.Level40Production.BelowRimFlipperProgram);
        Assert.Equal(BelowRimFlipperProgram.Level9SpikeSensitive,
            LevelConfiguration.Level41Production.BelowRimFlipperProgram);
        Assert.Equal(BelowRimFlipperProgram.PlayerRelativeFlipAwayFourAdvance,
            LevelConfiguration.Level42Production.BelowRimFlipperProgram);
        Assert.Equal(BelowRimFlipperProgram.Level11Repeating24,
            LevelConfiguration.Level43Production.BelowRimFlipperProgram);
    }

    [Fact]
    public void DirectStartAndSpikerEligibilityAreExplicit()
    {
        for (int level = 39; level <= 43; level++)
        {
            Assert.True(DebugController.TryParseStartingLevel(
                ["--start-level", level.ToString()], out int? startLevel, out _));
            Assert.Equal(level, startLevel);
            Assert.NotNull(LevelProgression.GetDirectStartLevel(level));
        }

        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "44"], out int? start44, out _));
        Assert.Equal(44, start44);
        Assert.Equal(0,
            Level39Through43WaveSelection.MaximumSpikers(39));
        Assert.Equal(0,
            Level39Through43WaveSelection.MaximumSpikers(40));
        Assert.Equal(0,
            Level39Through43WaveSelection.MaximumSpikers(41));
        Assert.Equal(0,
            Level39Through43WaveSelection.MaximumSpikers(42));
        Assert.Equal(1,
            Level39Through43WaveSelection.MaximumSpikers(43));
        Assert.Equal(0,
            Level39Through43WaveSelection.MinimumSpikers(39));
        Assert.Equal(0,
            Level39Through43WaveSelection.MinimumSpikers(40));
        Assert.Equal(0,
            Level39Through43WaveSelection.MinimumSpikers(41));
        Assert.Equal(0,
            Level39Through43WaveSelection.MinimumSpikers(42));
        Assert.Equal(1,
            Level39Through43WaveSelection.MinimumSpikers(43));
    }

    [Fact]
    public void Level43SpikerGrowsContinuouslyToExistingMaximumHeight()
    {
        Assert.True(LevelConfiguration.Level43Production
            .SuppressInterimSpikerGrowthRetreat);

        Spiker spiker = new(edgeIndex: 7, speed: 3, originalSlotId: 3);
        Level level = new(LevelConfiguration.Level43Production);
        bool survivedPastGrowthThreshold = false;

        for (int tick = 0; tick < 1000 &&
             spiker.State != SpikerState.Retreating; tick++)
        {
            spiker.Update(level,
                shouldRetreat: () => true,
                randomInclusive: (_, _) => 100,
                allowGrowthRetreatShot: false,
                allowInterimGrowthRetreat:
                    !level.Configuration.SuppressInterimSpikerGrowthRetreat);

            if (spiker.Growth > 100)
                survivedPastGrowthThreshold = true;

            if (spiker.Growth > 100 &&
                spiker.Height < Level.Depth - 4)
                Assert.Equal(SpikerState.Building, spiker.State);
        }

        Assert.True(survivedPastGrowthThreshold);
        Assert.Equal(SpikerState.Retreating, spiker.State);
        Assert.Equal(Level.Depth - 4, spiker.Height);
        Assert.Contains(level.Spikes, spike =>
            spike.EdgeIndex == spiker.EdgeIndex &&
            spike.Height >= LevelConfiguration.Level43Production.StartingSpikeHeight);

        Shot hit = new() { EdgeIndex = spiker.EdgeIndex, Height = 50 };
        typeof(Enemy).GetProperty(nameof(Enemy.Height))!
            .SetValue(spiker, 100f);
        typeof(Spiker).GetProperty(nameof(Spiker.State))!
            .SetValue(spiker, SpikerState.Building);
        Assert.True(spiker.IsHitBy(hit));
        Assert.True(spiker.TryZap(1));
        Assert.True(spiker.AdvanceZapTimer());
    }

    [Fact]
    public void Level43SpikerRecycleVisitsUnselectedLanesBeforeRepeating()
    {
        Assert.True(LevelConfiguration.Level43Production
            .CycleSpikerThroughUnselectedLanes);

        Spiker spiker = new(edgeIndex: 7, speed: 3, originalSlotId: 3);
        HashSet<int> visited = [spiker.EdgeIndex];

        for (int restart = 0; restart < 15; restart++)
        {
            typeof(Spiker).GetProperty(nameof(Spiker.State))!
                .SetValue(spiker, SpikerState.ReturnedToReserve);

            spiker.RestartForPendingSupplyAtNextUnselectedLane(
                playableLaneCount: 16,
                randomInclusive: (minimum, maximum) => minimum);

            Assert.Equal(SpikerState.Building, spiker.State);
            Assert.True(visited.Add(spiker.EdgeIndex),
                $"Lane {spiker.EdgeIndex} repeated before the 16-lane cycle completed.");
        }

        Assert.Equal(16, visited.Count);

        typeof(Spiker).GetProperty(nameof(Spiker.State))!
            .SetValue(spiker, SpikerState.ReturnedToReserve);
        spiker.RestartForPendingSupplyAtNextUnselectedLane(
            playableLaneCount: 16,
            randomInclusive: (minimum, maximum) => minimum);
        Assert.Equal(0, spiker.EdgeIndex);
    }

    [Fact]
    public void Level43RealProductionCanSelectAndAdmitOneSharedSpiker()
    {
        // Level 27 satisfies and accounts for one required Spiker before generic choice.
        // Level 43 must reuse that minimum-one semantic with its own maximum-one cap.
        Assert.Equal(1, Level27WaveSelection.MinimumSpikers);
        Assert.Equal(Level27WaveSelection.MinimumSpikers,
            Level39Through43WaveSelection.MinimumSpikers(43));

        Assert.Equal(Level3OriginalType.Spiker,
            Level39Through43WaveSelection.SelectOriginalType(
                (_, _) => 0, 43, activeTankers: 1, activeSpikers: 0,
                activePulsars: 1, activeFuseballUnits: 1, activeFlipperUnits: 0,
                activeEnemyUnits: 3));

        Assert.Equal(Level3OriginalType.Spiker,
            Level39Through43WaveSelection.SelectOriginalType(
                (_, _) => 0, 43, activeTankers: 1, activeSpikers: 0,
                activePulsars: 1, activeFuseballUnits: 1, activeFlipperUnits: 0,
                activeEnemyUnits: 3));

        TempestGame game = new(startingProductionLevel: 43, startingLives: 1000,
            random: new SpikerFavoringRandom());
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger
            ?? throw new InvalidOperationException("Level 43 must use the production identity ledger.");

        if (ledger.GetOriginalState(0) == Level3OriginalState.Reserve)
            ledger.MarkOriginalEgg(0);
        ledger.CommitOriginalAsTanker(0, TankerCargoSpecies.Flipper);
        if (ledger.GetOriginalState(1) == Level3OriginalState.Reserve)
            ledger.MarkOriginalEgg(1);
        ledger.CommitOriginalAsPulsar(1);
        if (ledger.GetOriginalState(2) == Level3OriginalState.Reserve)
            ledger.MarkOriginalEgg(2);
        ledger.CommitOriginalAsFuseball(2);

        if (ledger.GetOriginalState(3) == Level3OriginalState.Reserve)
            ledger.MarkOriginalEgg(3);
        Egg spikerEgg = new(edgeIndex: 7, movementDirection: 1, originalSlotId: 3);
        spikerEgg.BeginApproach();
        for (int tick = 0; tick < 100 &&
             spikerEgg.State != EggState.ReadyToHatch; tick++)
            spikerEgg.Update(game.CurrentLevel);

        Enemy? admitted = InvokePrivate<Enemy?>(
            game, "CreateLevel3MixedEnemy", spikerEgg);
        Assert.IsType<Spiker>(admitted);
        InvokePrivate<object?>(game, "AddHatchedEnemy", admitted);
        Assert.Single(game.Spikers);
        Assert.Equal(Level3OriginalType.Spiker,
            ledger.GetOriginalType(3));
        Assert.Contains(game.Spikes,
            spike => spike.EdgeIndex == admitted.EdgeIndex &&
                spike.Height == Level39Through43WaveSelection.StartingSpikeHeight);
        Assert.True(game.CurrentLevel.Configuration.EnemyBulletMovementSpeed >
            game.Spikers[0].Speed);

        ledger.MarkOriginalEgg(4);
        Egg secondEgg = new(edgeIndex: 8, movementDirection: 1, originalSlotId: 4);
        secondEgg.BeginApproach();
        for (int tick = 0; tick < 100 &&
             secondEgg.State != EggState.ReadyToHatch; tick++)
            secondEgg.Update(game.CurrentLevel);

        Enemy? secondAdmission = InvokePrivate<Enemy?>(
            game, "CreateLevel3MixedEnemy", secondEgg);
        Assert.NotNull(secondAdmission);
        Assert.IsNotType<Spiker>(secondAdmission);
        InvokePrivate<object?>(game, "AddHatchedEnemy", secondAdmission);
        Assert.Single(game.Spikers);

        Spiker admittedSpiker = game.Spikers[0];
        for (int tick = 0; tick < 1000 &&
             admittedSpiker.State != SpikerState.ReturnedToReserve; tick++)
            admittedSpiker.Update(game.CurrentLevel, () => true);
        Assert.Equal(SpikerState.ReturnedToReserve, admittedSpiker.State);
        InvokePrivate<object?>(game, "UpdateSpikers");
        Assert.Single(game.Spikers);
        Assert.NotEqual(SpikerState.ReturnedToReserve, game.Spikers[0].State);
        Assert.NotEqual(7, game.Spikers[0].EdgeIndex);

        ledger.MarkOriginalDestroyed(3);
        Assert.Equal(Level3OriginalType.Spiker,
            Level39Through43WaveSelection.SelectOriginalType(
                (_, _) => 0, 43, activeTankers: 1, activeSpikers: 0,
                activePulsars: 1, activeFuseballUnits: 1, activeFlipperUnits: 0,
                activeEnemyUnits: 3));
    }

    private sealed class SpikerFavoringRandom : Random
    {
        public override int Next(int minValue, int maxValue)
        {
            int thirdChoice = minValue + 2;
            return thirdChoice <= maxValue ? thirdChoice : minValue;
        }
    }

    private static T InvokePrivate<T>(object instance, string methodName, params object[] arguments)
    {
        MethodInfo method = instance.GetType().GetMethod(
            methodName, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException(
                $"Private method {methodName} was not found.");
        return (T)method.Invoke(instance, arguments)!;
    }

    [Theory]
    [InlineData(39)]
    [InlineData(40)]
    [InlineData(41)]
    [InlineData(42)]
    public void RealProductionLevels39Through42CannotAdmitSpikers(int displayedLevel)
    {
        TempestGame game = new(startingProductionLevel: displayedLevel, startingLives: 1000,
            random: new Random(displayedLevel));
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger
            ?? throw new InvalidOperationException("Candidate levels must use the production identity ledger.");

        for (int tick = 0; tick < 5000; tick++)
            game.RunOneStep();

        Assert.Equal(0,
            ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Spiker));
        Assert.Empty(game.Spikers);
    }
}
