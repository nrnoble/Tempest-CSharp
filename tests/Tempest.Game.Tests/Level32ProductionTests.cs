using System.Reflection;
using Tempest.Game;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class Level32ProductionTests
{
    [Fact]
    public void ProductionIdentityReusesLevelSixteenPresentationAndSecondCyclePalette()
    {
        LevelConfiguration level32 = LevelConfiguration.Level32Production;

        Assert.Same(level32, LevelProgression.GetProductionLevel(32));
        Assert.Same(level32, LevelProgression.GetDirectStartLevel(32));
        Assert.Same(level32,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level31Production));
        Assert.Same(LevelConfiguration.Level33Production,
            LevelProgression.GetNextProductionLevel(level32));
        Assert.Same(LevelConfiguration.Level33Production, LevelProgression.GetProductionLevel(33));
        Assert.Same(LevelConfiguration.Level35Production, LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level16Production.Definition, level32.Definition);
        Assert.Equal((31, 32, 32, 15, 1, 11, 1),
            (level32.ProgressionIndex, level32.DisplayedLevel,
             level32.EffectiveGameplayParameterLevel, level32.BoardIndex,
             level32.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(32),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(32)));
        Assert.Equal(
            RomPresentationMetadataCatalog.ForDisplayedLevel(16).TubeTableIndex,
            RomPresentationMetadataCatalog.ForDisplayedLevel(32).TubeTableIndex);
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(16),
            AtariPresentationCalibration.ForDisplayedLevel(32));
    }

    [Fact]
    public void DirectStartupAndNaturalLevelThirtyOneToThirtyTwoTransitionUseProductionConfiguration()
    {
        TempestGame direct = new(startingProductionLevel: 32, startingLives: 9);
        Assert.Same(LevelConfiguration.Level32Production, direct.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, direct.State);
        Assert.Equal(Level32WaveSelection.OrdinaryEnemySupply, direct.CurrentLevel.EnemySupply);
        Assert.Equal(16, direct.CurrentLevel.Spikes.Count);
        Assert.All(direct.CurrentLevel.Spikes,
            spike => Assert.Equal(LevelConfiguration.Level32Production.StartingSpikeHeight,
                spike.Height));

        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "32"], out int? startLevel, out _));
        Assert.Equal(32, startLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--level", "32"], out int? level, out _));
        Assert.Equal(32, level);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "33"], out int? level33, out _));
        Assert.Equal(33, level33);
        Assert.Throws<ArgumentOutOfRangeException>(
            () =>             new TempestGame(startingProductionLevel: 36));

        TempestGame game = new(startingProductionLevel: 31, startingLives: 5);
        game.Spikes.Single(spike => spike.EdgeIndex == game.Player.EdgeIndex).Height = 0;
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level32Production, game.CurrentLevel.Configuration);
        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(LevelConfiguration.Level32Production, game.CurrentLevel.Configuration);
        Assert.Equal(32, game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(27, game.CurrentLevel.EnemySupply);
    }

    [Fact]
    public void ConfigurationUsesLevelThirtyTwoRowsAndLevelSixteenFlipperCargoReuse()
    {
        LevelConfiguration level32 = LevelConfiguration.Level32Production;

        Assert.Equal((27, 7, 0, 5, 1, 1, 1, 2, 2, 2, 1, 1),
            (Level32WaveSelection.OrdinaryEnemySupply,
             Level32WaveSelection.MaximumPhysicalEnemySlots,
             Level32WaveSelection.MinimumFlippers,
             Level32WaveSelection.MaximumFlippers,
             Level32WaveSelection.MinimumTankers,
             Level32WaveSelection.MaximumTankers,
             Level32WaveSelection.MinimumSpikers,
             Level32WaveSelection.MaximumSpikers,
             Level32WaveSelection.MinimumPulsars,
             Level32WaveSelection.MaximumPulsars,
             Level32WaveSelection.MinimumFuseballs,
             Level32WaveSelection.MaximumFuseballs));
        Assert.False(level32.AllowsOrdinaryFlipperSelection);
        Assert.True(level32.UsesLevel11ParameterDevelopmentBaseline);
        Assert.True(level32.UsesLevel32RomWavePolicy);
        Assert.True(level32.UsesLevel16FlipperCargoReuse);
        Assert.True(level32.UsesGenericRomDeathReconstruction);

        Assert.Equal(0x8B, Level32WaveSelection.FlipperSpeedRaw);
        Assert.Equal(3.09375f, Level32WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(0xD0, Level32WaveSelection.SpikerSpeedRaw);
        Assert.Equal(1.5f, Level32WaveSelection.MediumSpikerSpeed);
        Assert.Equal((0x01, 0x01),
            (Level32WaveSelection.TankerCargoTypeFirst,
             Level32WaveSelection.TankerCargoTypeSecond));
        Assert.Equal(2, Tanker.CarriedFlipperCount);

        Assert.Equal(0xA8, Level32WaveSelection.StartingSpikeHeightRaw);
        Assert.Equal(
            (0xF0 - Level32WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f,
            level32.StartingSpikeHeight);
        Assert.Equal(0xA0, Level32WaveSelection.PulsarThresholdRaw);
        Assert.Equal(0x04, Level32WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x28, Level32WaveSelection.PulsarFlipRateRaw);
        Assert.False(Level32WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(1.375f, level32.PulsarMovement.FixedSpeed);
        Assert.Equal(5f, level32.PulsarMovement.DeepSideTowardRimSpeed);

        Assert.Equal(0x40, Level32WaveSelection.FuseballMovementFlagRaw);
        Assert.Equal(0xC0, Level32WaveSelection.FuseballMovementProbabilityRaw);
        Assert.Equal(20, level32.FlipperShotHoldoffTicks);
        Assert.Equal(3, level32.MaximumActiveEnemyShots);
        Assert.Equal(0xC0, Level32WaveSelection.EnemyShotSpeedRaw);
        Assert.Equal(5f, level32.EnemyBulletMovementSpeed);
    }

    [Fact]
    public void SelectorEnforcesLevelThirtyTwoMinimumsMaximumsAndPhysicalAdmission()
    {
        Assert.Equal(Level3OriginalType.Pulsar,
            Level32WaveSelection.SelectOriginalType((minimum, _) => minimum,
                0, 0, 0, 0, 0, 0));
        Assert.Equal(Level3OriginalType.Tanker,
            Level32WaveSelection.SelectOriginalType((_, maximum) => maximum,
                activeTankers: 0, activeSpikers: 1, activePulsars: 2,
                activeFuseballs: 1, activeEnemyUnits: 3,
                activeFlipperUnitsIncludingLatentCargo: 0));
        Assert.True(Level32WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 5));
        Assert.False(Level32WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 6));
        Assert.False(Level32WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Flipper, activeEnemyUnits: 0));
        Assert.True(Level32WaveSelection.CanAdmitCargoFlipper(activeEnemyUnits: 6));
        Assert.False(Level32WaveSelection.CanAdmitCargoFlipper(activeEnemyUnits: 7));

        Assert.Null(Level32WaveSelection.SelectOriginalType((minimum, _) => minimum,
            activeTankers: 2, activeSpikers: 2, activePulsars: 2, activeFuseballs: 1,
            activeEnemyUnits: 7, activeFlipperUnitsIncludingLatentCargo: 0));
    }

    [Fact]
    public void ProductionDispatchUsesLevelThirtyTwoSelectorBeforeSharedBaseline()
    {
        TempestGame game = new(startingProductionLevel: 32, random: new MinimumRandom());
        Egg egg = game.Eggs.First();

        Assert.True(game.CurrentLevel.Configuration.UsesLevel11ParameterDevelopmentBaseline);
        Assert.False(game.CurrentLevel.Configuration.UsesLevel11RomWavePolicy);
        Assert.True(game.CurrentLevel.Configuration.UsesLevel32RomWavePolicy);
        Assert.False(game.CurrentLevel.Configuration.UsesLevel16RomWavePolicy);
        Assert.IsType<Pulsar>(CreateProductionEnemy(game, egg));
        Assert.Equal(Level3OriginalType.Pulsar,
            game.CurrentLevel.Level3Ledger!.GetOriginalType(egg.OriginalSlotId));
    }

    [Fact]
    public void ProductionMixedAdmissionSatisfiesRequiredSpeciesWithoutExceedingBounds()
    {
        TempestGame game = new(startingProductionLevel: 32, random: new Random(0));
        bool HasMinimumComposition() =>
            game.Pulsars.Count >= Level32WaveSelection.MinimumPulsars &&
            game.Tankers.Count >= Level32WaveSelection.MinimumTankers &&
            game.Spikers.Count >= Level32WaveSelection.MinimumSpikers &&
            game.Fuseballs.Count >= Level32WaveSelection.MinimumFuseballs;

        for (int tick = 0; tick < 800 && !HasMinimumComposition(); tick++)
        {
            game.RunOneStep();
            Assert.True(game.Tankers.Count <= Level32WaveSelection.MaximumTankers);
            Assert.True(game.Spikers.Count <= Level32WaveSelection.MaximumSpikers);
            Assert.True(game.Pulsars.Count <= Level32WaveSelection.MaximumPulsars);
            Assert.True(game.Fuseballs.Count <= Level32WaveSelection.MaximumFuseballs);
            Assert.True(CountProductionActiveEnemyUnitsIncludingPulsars(game) <=
                Level32WaveSelection.MaximumPhysicalEnemySlots);
        }

        Assert.True(HasMinimumComposition());
    }

    [Fact]
    public void FlippersAndTankerCargoReuseAcceptedLevelSixteenSemantics()
    {
        LevelConfiguration level16 = LevelConfiguration.Level16Production;
        LevelConfiguration level32 = LevelConfiguration.Level32Production;

        Assert.Equal(level16.Definition.Points, level32.Definition.Points);
        Assert.Equal(level16.BelowRimFlipperProgram, level32.BelowRimFlipperProgram);
        Assert.Equal(level16.FlipperPivotMode, level32.FlipperPivotMode);
        Assert.Equal(level16.Flipper with
        {
            ClimbSpeed = Level32WaveSelection.MediumFlipperTankerSpeed
        }, level32.Flipper);
        Assert.Equal(BelowRimFlipperProgram.Level16Repeating24,
            level32.BelowRimFlipperProgram);

        Tanker tanker = new(7, 0, climbSpeed: Level32WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(TankerCargoMovementProgram.Repeating24,
            tanker.GetCargoMovementProgram(level32, TankerReleaseKind.Natural));
        TankerReleaseResult release = tanker.ReleaseFlipperCargo(
            new Level(level32), firstSideDirection: 1, TankerReleaseKind.Natural);
        Assert.Equal(Tanker.CarriedFlipperCount, release.Cargo.Count);
        Assert.Equal(new[] { 1, -1 }, release.Cargo.Select(child => child.Direction));
    }

    [Fact]
    public void ProductionTankerReleaseMaterializesBothLevelThirtyTwoCargoIdentities()
    {
        TempestGame game = new(startingProductionLevel: 32);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        const int originalId = 0;
        if (ledger.GetOriginalState(originalId) == Level3OriginalState.Reserve)
            ledger.MarkOriginalEgg(originalId);
        ledger.CommitOriginalAsTanker(originalId);
        RemoveEggs(game.CurrentLevel);

        Tanker tanker = new(edgeIndex: 0, originalSlotId: originalId,
            climbSpeed: Level32WaveSelection.MediumFlipperTankerSpeed);
        GetGameList<Tanker>(game, "tankers").Add(tanker);
        GetGameList<object>(game, "developmentCollisionOrder").Add(tanker);
        GetGameList<Tanker>(game, "tankers").Remove(tanker);
        GetGameList<object>(game, "developmentCollisionOrder").Remove(tanker);
        MethodInfo release = typeof(TempestGame).GetMethod(
            "ReleaseTankerCargo", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The Tanker cargo release method was not found.");
        release.Invoke(game, [tanker, TankerReleaseKind.Natural]);

        Flipper[] children = game.Flippers.ToArray();
        int[] cargoIds = ledger.GetCargoIdsForOriginal(originalId).ToArray();
        Assert.Equal(2, children.Length);
        Assert.Equal(cargoIds, children.Select(child => child.CargoUnitId).Order());
        Assert.All(children, child =>
        {
            Assert.True(child.IsTankerCargo);
            Assert.Equal(TankerCargoMovementProgram.Repeating24, child.CargoMovementProgram);
            Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(child.CargoUnitId));
        });
        Assert.Equal(new[] { 1, -1 }, children.Select(child => child.Direction));
        Assert.Equal(Level3OriginalState.Escaped, ledger.GetOriginalState(originalId));
        ledger.ValidateState();
    }

    [Fact]
    public void GlobalInvincibilitySupportsLevelThirtyTwoWithoutChangingItsConfiguration()
    {
        TempestGame game = new(startingProductionLevel: 32, invincible: true);

        Assert.True(game.Invincible);
        Assert.Same(LevelConfiguration.Level32Production, game.CurrentLevel.Configuration);
    }

    private static Enemy CreateProductionEnemy(TempestGame game, Egg egg)
    {
        MethodInfo factory = typeof(TempestGame).GetMethod(
            "CreateLevel3MixedEnemy", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The production mixed-enemy factory was not found.");
        return Assert.IsAssignableFrom<Enemy>(factory.Invoke(game, [egg]));
    }

    private static void RemoveEggs(Level level)
    {
        FieldInfo field = typeof(Level).GetField(
            "eggs", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The Level Egg collection was not found.");
        ((List<Egg>)(field.GetValue(level)
            ?? throw new InvalidOperationException("The Level Egg collection is null."))).Clear();
    }

    private static List<T> GetGameList<T>(TempestGame game, string fieldName)
    {
        FieldInfo field = typeof(TempestGame).GetField(
            fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"The game collection '{fieldName}' was not found.");
        return (List<T>)(field.GetValue(game)
            ?? throw new InvalidOperationException($"The game collection '{fieldName}' is null."));
    }

    private static int CountProductionActiveEnemyUnitsIncludingPulsars(TempestGame game)
    {
        MethodInfo method = typeof(TempestGame).GetMethod(
            "CountProductionActiveEnemyUnitsIncludingPulsars",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The production enemy count was not found.");
        return (int)(method.Invoke(game, null)
            ?? throw new InvalidOperationException("The production enemy count returned null."));
    }

    private sealed class MinimumRandom : Random
    {
        public override int Next(int minValue, int maxValue) => minValue;
    }
}
