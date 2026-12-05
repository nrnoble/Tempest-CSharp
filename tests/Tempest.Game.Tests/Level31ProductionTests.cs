using System.Reflection;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class Level31ProductionTests
{
    [Fact]
    public void ProductionIdentityReusesLevelFifteenPresentationAndSecondCyclePalette()
    {
        LevelConfiguration level31 = LevelConfiguration.Level31Production;

        Assert.Same(level31, LevelProgression.GetProductionLevel(31));
        Assert.Same(level31, LevelProgression.GetDirectStartLevel(31));
        Assert.Same(level31,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level30Production));
        Assert.Same(LevelConfiguration.Level32Production,
            LevelProgression.GetNextProductionLevel(level31));
        Assert.Same(LevelConfiguration.Level32Production, LevelProgression.GetProductionLevel(32));
        Assert.Same(LevelConfiguration.Level32Production, LevelProgression.GetDirectStartLevel(32));
        Assert.Same(LevelConfiguration.Level33Production, LevelProgression.GetProductionLevel(33));
        Assert.Same(LevelConfiguration.Level35Production, LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level15Production.Definition, level31.Definition);
        Assert.Equal((30, 31, 31, 14, 1, 10, 1),
            (level31.ProgressionIndex, level31.DisplayedLevel,
             level31.EffectiveGameplayParameterLevel, level31.BoardIndex,
             level31.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(31),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(31)));
        Assert.Equal(
            RomPresentationMetadataCatalog.ForDisplayedLevel(15).TubeTableIndex,
            RomPresentationMetadataCatalog.ForDisplayedLevel(31).TubeTableIndex);
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(15),
            AtariPresentationCalibration.ForDisplayedLevel(31));
    }

    [Fact]
    public void DirectStartupAndNaturalLevelThirtyToThirtyOneTransitionUseProductionConfiguration()
    {
        TempestGame direct = new(startingProductionLevel: 31, startingLives: 9);
        Assert.Same(LevelConfiguration.Level31Production, direct.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, direct.State);
        Assert.Equal(Level31WaveSelection.OrdinaryEnemySupply, direct.CurrentLevel.EnemySupply);
        Assert.Equal(15, direct.CurrentLevel.Spikes.Count);
        Assert.All(direct.CurrentLevel.Spikes,
            spike => Assert.Equal(LevelConfiguration.Level31Production.StartingSpikeHeight,
                spike.Height));

        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "31"], out int? startLevel, out _));
        Assert.Equal(31, startLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--level", "31"], out int? level, out _));
        Assert.Equal(31, level);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "32"], out int? level32, out _));
        Assert.Equal(32, level32);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "33"], out int? level33, out _));
        Assert.Equal(33, level33);
        Assert.Throws<ArgumentOutOfRangeException>(
            () =>             new TempestGame(startingProductionLevel: 36));

        TempestGame game = new(startingProductionLevel: 30, startingLives: 5);
        game.Spikes.Single(spike => spike.EdgeIndex == game.Player.EdgeIndex).Height = 0;
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level31Production, game.CurrentLevel.Configuration);
        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(LevelConfiguration.Level31Production, game.CurrentLevel.Configuration);
        Assert.Equal(31, game.CurrentLevel.EnemySupply);
    }

    [Fact]
    public void ConfigurationUsesLevelThirtyOneRowsAndSettledManualCaps()
    {
        LevelConfiguration level31 = LevelConfiguration.Level31Production;

        Assert.Equal((31, 7, 0, 5, 1, 3, 1, 1, 1, 4, 1, 1),
            (Level31WaveSelection.OrdinaryEnemySupply,
             Level31WaveSelection.MaximumPhysicalEnemySlots,
             Level31WaveSelection.MinimumFlippers,
             Level31WaveSelection.MaximumFlippers,
             Level31WaveSelection.MinimumTankers,
             Level31WaveSelection.MaximumTankers,
             Level31WaveSelection.MinimumSpikers,
             Level31WaveSelection.MaximumSpikers,
             Level31WaveSelection.MinimumPulsars,
             Level31WaveSelection.MaximumPulsars,
             Level31WaveSelection.MinimumFuseballs,
             Level31WaveSelection.MaximumFuseballs));
        Assert.False(level31.AllowsOrdinaryFlipperSelection);
        Assert.True(level31.UsesGenericRomDeathReconstruction);

        Assert.Equal(0x60, Level31WaveSelection.FlipperSpeedRaw);
        Assert.Equal(3.09375f, Level31WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(5f, Level31WaveSelection.DeepSidePulsarMovementSpeed);
        Assert.Equal(3.375f, Level29WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(3.09375f, Level30WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(0xD8, Level31WaveSelection.SpikerSpeedRaw);
        Assert.Equal(1.5625f, Level31WaveSelection.MediumSpikerSpeed);
        Assert.Equal((0x02, 0x03),
            (Level31WaveSelection.TankerCargoTypeFirst,
             Level31WaveSelection.TankerCargoTypeSecond));
        Assert.Equal(Tanker.CarriedFlipperCount, 2);

        Assert.Equal(0xA0, Level31WaveSelection.StartingSpikeHeightRaw);
        Assert.Equal(
            (0xF0 - Level31WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f,
            level31.StartingSpikeHeight);
        Assert.Equal(0xA0, Level31WaveSelection.PulsarThresholdRaw);
        Assert.Equal(0x06, Level31WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x14, Level31WaveSelection.PulsarFlipRateRaw);
        Assert.False(Level31WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(1.375f, level31.PulsarMovement.FixedSpeed);
        Assert.Equal(5f, level31.PulsarMovement.DeepSideTowardRimSpeed);

        Assert.Equal(0xC0, Level31WaveSelection.FuseballMovementFlagRaw);
        Assert.Equal(0xC0, Level31WaveSelection.FuseballMovementProbabilityRaw);
        Assert.Equal(20, level31.FlipperShotHoldoffTicks);
        Assert.Equal(3, level31.MaximumActiveEnemyShots);
        Assert.Equal(0xC0, Level31WaveSelection.EnemyShotSpeedRaw);
        Assert.Equal(5f, level31.EnemyBulletMovementSpeed);
    }

    [Fact]
    public void SelectorEnforcesManualPulsarAndFuseballMaximums()
    {
        Assert.Equal(4, Level31WaveSelection.MaximumPulsars);
        Assert.Equal(1, Level31WaveSelection.MaximumFuseballs);
        Assert.Equal(Level3OriginalType.Pulsar,
            Level31WaveSelection.SelectOriginalType((minimum, _) => minimum,
                0, 0, 0, 0, 0, 0));

        Assert.True(Level31WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Pulsar, activeEnemyUnits: 5));
        Assert.False(Level31WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Pulsar, activeEnemyUnits: 7));
        Assert.Equal(Level3OriginalType.Pulsar,
            Level31WaveSelection.SelectOriginalType((_, maximum) => maximum,
                activeTankers: 1, activeSpikers: 1,
                activePulsars: 3, activeFuseballs: 1,
                activeEnemyUnits: 3, activeFlipperUnitsIncludingLatentCargo: 0));
        Assert.Null(Level31WaveSelection.SelectOriginalType((minimum, _) => minimum,
            activeTankers: 3, activeSpikers: 1,
            activePulsars: 4, activeFuseballs: 1,
            activeEnemyUnits: 7, activeFlipperUnitsIncludingLatentCargo: 0));

        Assert.Equal(Level3OriginalType.Fuseball,
            Level31WaveSelection.SelectOriginalType((minimum, _) => minimum,
                activeTankers: 3, activeSpikers: 1,
                activePulsars: 4, activeFuseballs: 0,
                activeEnemyUnits: 6, activeFlipperUnitsIncludingLatentCargo: 0));
        Assert.Null(Level31WaveSelection.SelectOriginalType((minimum, _) => minimum,
            activeTankers: 3, activeSpikers: 1,
            activePulsars: 4, activeFuseballs: 1,
            activeEnemyUnits: 7, activeFlipperUnitsIncludingLatentCargo: 0));
    }

    [Fact]
    public void FlippersAndTankerCargoReuseAcceptedLevelFifteenSemantics()
    {
        LevelConfiguration level15 = LevelConfiguration.Level15Production;
        LevelConfiguration level31 = LevelConfiguration.Level31Production;

        Assert.Equal(level15.BelowRimFlipperProgram, level31.BelowRimFlipperProgram);
        Assert.Equal(level15.FlipperPivotMode, level31.FlipperPivotMode);
        Assert.Equal(level15.Flipper with
        {
            ClimbSpeed = Level31WaveSelection.MediumFlipperTankerSpeed
        }, level31.Flipper);
        Assert.Equal(BelowRimFlipperProgram.Level11Repeating24,
            level31.BelowRimFlipperProgram);

        Tanker level15Tanker = new(7, 0, climbSpeed: level15.Flipper.ClimbSpeed);
        Tanker level31Tanker = new(7, 0,
            climbSpeed: Level31WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(
            level15Tanker.GetCargoMovementProgram(level15, TankerReleaseKind.Natural),
            level31Tanker.GetCargoMovementProgram(level31, TankerReleaseKind.Natural));
        Assert.Equal(TankerCargoMovementProgram.Repeating24,
            level31Tanker.GetCargoMovementProgram(level31, TankerReleaseKind.Natural));

        TankerReleaseResult release = level31Tanker.ReleaseFlipperCargo(
            new Level(level31), firstSideDirection: 1, TankerReleaseKind.Natural);
        Assert.Equal(Tanker.CarriedFlipperCount, release.Cargo.Count);
    }

    [Fact]
    public void GlobalInvincibilitySupportsLevelThirtyOneWithoutChangingItsConfiguration()
    {
        TempestGame game = new(startingProductionLevel: 31, invincible: true);

        Assert.True(game.Invincible);
        Assert.Same(LevelConfiguration.Level31Production, game.CurrentLevel.Configuration);
    }

    [Fact]
    public void ProductionDispatchUsesLevelThirtyOnePolicyToAdmitAnotherSpeciesBesideSpiker()
    {
        TempestGame game = new(startingProductionLevel: 31, random: new Random(0));
        bool HasConcurrentRequiredSpecies() =>
            game.Tankers.Count + game.Pulsars.Count + game.Fuseballs.Count > 0;

        for (int tick = 0; tick < 600 &&
             !(game.Spikers.Count == 1 && HasConcurrentRequiredSpecies()); tick++)
            game.RunOneStep();

        Assert.Single(game.Spikers);
        Assert.True(HasConcurrentRequiredSpecies());
        Assert.True(game.Spikers.Count + game.Tankers.Count +
            game.Pulsars.Count + game.Fuseballs.Count > 1);
    }

    [Fact]
    public void SelectorDispatchPreservesLevelElevenFifteenAndThirtyProductionPolicies()
    {
        TempestGame level11 = new(startingProductionLevel: 11, random: new MinimumRandom());
        Egg level11Egg = level11.Eggs.First();
        Assert.IsType<Spiker>(CreateProductionEnemy(level11, level11Egg));
        Assert.Equal(Level3OriginalType.Spiker,
            level11.CurrentLevel.Level3Ledger!.GetOriginalType(level11Egg.OriginalSlotId));

        TempestGame level15 = new(startingProductionLevel: 15, random: new MinimumRandom());
        Egg level15Egg = level15.Eggs.First();
        Assert.True(level15.CurrentLevel.Configuration.UsesLevel11ParameterDevelopmentBaseline);
        Assert.False(level15.CurrentLevel.Configuration.UsesLevel11RomWavePolicy);
        Assert.IsType<Spiker>(CreateProductionEnemy(level15, level15Egg));
        Assert.Equal(Level3OriginalType.Spiker,
            level15.CurrentLevel.Level3Ledger!.GetOriginalType(level15Egg.OriginalSlotId));

        TempestGame level30 = new(startingProductionLevel: 30, random: new MinimumRandom());
        Egg level30Egg = level30.Eggs.First();
        Assert.IsType<Pulsar>(CreateProductionEnemy(level30, level30Egg));
        Assert.Equal(Level3OriginalType.Pulsar,
            level30.CurrentLevel.Level3Ledger!.GetOriginalType(level30Egg.OriginalSlotId));
    }

    private static Enemy CreateProductionEnemy(TempestGame game, Egg egg)
    {
        MethodInfo factory = typeof(TempestGame).GetMethod(
            "CreateLevel3MixedEnemy", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The production mixed-enemy factory was not found.");
        return Assert.IsAssignableFrom<Enemy>(factory.Invoke(game, [egg]));
    }

    private sealed class MinimumRandom : Random
    {
        public override int Next(int minValue, int maxValue) => minValue;
    }
}
