using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class Level29ProductionTests
{
    [Fact]
    public void ProductionIdentityReusesLevelThirteenPresentationAndSecondCyclePalette()
    {
        LevelConfiguration level29 = LevelConfiguration.Level29Production;

        Assert.Same(level29, LevelProgression.GetProductionLevel(29));
        Assert.Same(level29, LevelProgression.GetDirectStartLevel(29));
        Assert.Same(level29,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level28Production));
        Assert.Same(LevelConfiguration.Level30Production,
            LevelProgression.GetNextProductionLevel(level29));
        Assert.Same(LevelConfiguration.Level35Production, LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level13Production.Definition, level29.Definition);
        Assert.Equal((28, 29, 29, 12, 1, 14, 1),
            (level29.ProgressionIndex, level29.DisplayedLevel,
             level29.EffectiveGameplayParameterLevel, level29.BoardIndex,
             level29.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(29),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(29)));
        Assert.Equal(
            RomPresentationMetadataCatalog.ForDisplayedLevel(13).TubeTableIndex,
            RomPresentationMetadataCatalog.ForDisplayedLevel(29).TubeTableIndex);
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(13),
            AtariPresentationCalibration.ForDisplayedLevel(29));
    }

    [Fact]
    public void DirectStartupAndNaturalLevel28To29TransitionUseProductionConfiguration()
    {
        TempestGame direct = new(startingProductionLevel: 29, startingLives: 9);
        Assert.Same(LevelConfiguration.Level29Production, direct.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, direct.State);
        Assert.Equal(Level29WaveSelection.OrdinaryEnemySupply, direct.CurrentLevel.EnemySupply);
        Assert.Equal(16, direct.CurrentLevel.Spikes.Count);
        Assert.All(direct.CurrentLevel.Spikes,
            spike => Assert.Equal(LevelConfiguration.Level29Production.StartingSpikeHeight,
                spike.Height));

        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "29"], out int? startLevel, out _));
        Assert.Equal(29, startLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--level", "29"], out int? level, out _));
        Assert.Equal(29, level);

        Assert.Same(LevelConfiguration.Level30Production,
            LevelProgression.GetProductionLevel(30));
        Assert.Throws<ArgumentOutOfRangeException>(
            () =>             new TempestGame(startingProductionLevel: 36));

        TempestGame game = new(startingProductionLevel: 28, startingLives: 5);
        game.Spikes.Single(spike => spike.EdgeIndex == game.Player.EdgeIndex).Height = 0;
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level29Production, game.CurrentLevel.Configuration);
        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(LevelConfiguration.Level29Production, game.CurrentLevel.Configuration);
        Assert.Equal(27, game.CurrentLevel.EnemySupply);
    }

    [Fact]
    public void MediumConfigurationUsesLevel29RomRowsAndSharedHighLevelProjectileTranslation()
    {
        LevelConfiguration level29 = LevelConfiguration.Level29Production;

        Assert.Equal((27, 7, 0, 5, 1, 1, 1, 2, 2, 2, 1, 1),
            (Level29WaveSelection.OrdinaryEnemySupply,
             Level29WaveSelection.MaximumPhysicalEnemySlots,
             Level29WaveSelection.MinimumFlippers,
             Level29WaveSelection.MaximumFlippers,
             Level29WaveSelection.MinimumTankers,
             Level29WaveSelection.MaximumTankers,
             Level29WaveSelection.MinimumSpikers,
             Level29WaveSelection.MaximumSpikers,
             Level29WaveSelection.MinimumPulsars,
             Level29WaveSelection.MaximumPulsars,
             Level29WaveSelection.MinimumFuseballs,
             Level29WaveSelection.MaximumFuseballs));
        Assert.False(level29.AllowsOrdinaryFlipperSelection);
        Assert.True(level29.UsesGenericRomDeathReconstruction);

        Assert.Equal(0x94, Level29WaveSelection.FlipperSpeedRaw);
        Assert.Equal(3.375f, Level29WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(Level29WaveSelection.MediumFlipperTankerSpeed,
            level29.Flipper.ClimbSpeed);
        Assert.Equal(0xD0, Level29WaveSelection.SpikerSpeedRaw);
        Assert.Equal(1.5f, Level29WaveSelection.MediumSpikerSpeed);
        Assert.Equal((0x01, 0x01),
            (Level29WaveSelection.TankerCargoTypeFirst,
             Level29WaveSelection.TankerCargoTypeSecond));
        Assert.Equal(Tanker.CarriedFlipperCount, 2);

        Assert.Equal(0xA0, Level29WaveSelection.StartingSpikeHeightRaw);
        Assert.Equal(
            (0xF0 - Level29WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f,
            level29.StartingSpikeHeight);
        Assert.Equal(0xA0, Level29WaveSelection.PulsarThresholdRaw);
        Assert.Equal(0x04, Level29WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x14, Level29WaveSelection.PulsarFlipRateRaw);
        Assert.False(Level29WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(
            Level29WaveSelection.MapPulsarThresholdToHostHeight(0xA0, Level.Depth),
            level29.PulsarMovement.ThresholdHeight);
        Assert.Equal(1.375f, level29.PulsarMovement.FixedSpeed);
        Assert.Equal(Level29WaveSelection.MediumFlipperTankerSpeed,
            level29.PulsarMovement.DeepSideTowardRimSpeed);

        Assert.Equal(0x00, Level29WaveSelection.FuseballMovementFlagRaw);
        Assert.Equal(0xC0, Level29WaveSelection.FuseballMovementProbabilityRaw);
        Assert.Equal(20, level29.FlipperShotHoldoffTicks);
        Assert.Equal(3, level29.MaximumActiveEnemyShots);
        Assert.Equal(0xC0, Level29WaveSelection.EnemyShotSpeedRaw);
        Assert.Equal(5f, level29.EnemyBulletMovementSpeed);
    }

    [Fact]
    public void SelectorSatisfiesRequiredSpeciesAndEnforcesConfiguredLimits()
    {
        Assert.Equal(Level3OriginalType.Pulsar,
            Level29WaveSelection.SelectOriginalType((minimum, _) => minimum,
                0, 0, 0, 0, 0, 0));
        Assert.Equal(Level3OriginalType.Tanker,
            Level29WaveSelection.SelectOriginalType((minimum, _) => minimum,
                0, 1, 2, 1, 4, 2));
        Assert.Equal(Level3OriginalType.Spiker,
            Level29WaveSelection.SelectOriginalType((minimum, _) => minimum,
                1, 0, 2, 1, 5, 2));
        Assert.Equal(Level3OriginalType.Fuseball,
            Level29WaveSelection.SelectOriginalType((minimum, _) => minimum,
                1, 1, 2, 0, 5, 2));

        Assert.False(Level29WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Flipper, activeEnemyUnits: 0));
        Assert.True(Level29WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 5));
        Assert.False(Level29WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 6));
        Assert.True(Level29WaveSelection.CanAdmitCargoFlipper(activeEnemyUnits: 6));
        Assert.False(Level29WaveSelection.CanAdmitCargoFlipper(activeEnemyUnits: 7));
        Assert.Null(Level29WaveSelection.SelectOriginalType((minimum, _) => minimum,
            activeTankers: 1, activeSpikers: 2,
            activePulsars: 2, activeFuseballs: 1,
            activeEnemyUnits: 6, activeFlipperUnitsIncludingLatentCargo: 2));
    }

    [Fact]
    public void VariableRequiredSelectionRepeatsForTheSameSeed()
    {
        static Level3OriginalType SelectForSeed(int seed)
        {
            Random random = new(seed);
            Level3OriginalType? selected = Level29WaveSelection.SelectOriginalType(
                (minimum, maximum) => random.Next(minimum, maximum + 1),
                activeTankers: 0,
                activeSpikers: 0,
                activePulsars: 0,
                activeFuseballs: 0,
                activeEnemyUnits: 0,
                activeFlipperUnitsIncludingLatentCargo: 0);
            Assert.NotNull(selected);
            return selected.Value;
        }

        HashSet<Level3OriginalType> selectedTypes = [];
        for (int seed = 0; seed < 32; seed++)
            selectedTypes.Add(SelectForSeed(seed));

        Assert.True(selectedTypes.Count > 1);
        Assert.Equal(SelectForSeed(1729), SelectForSeed(1729));
    }

    [Fact]
    public void FlippersReuseAcceptedLevelThirteenSemantics()
    {
        LevelConfiguration level13 = LevelConfiguration.Level13Production;
        LevelConfiguration level29 = LevelConfiguration.Level29Production;

        Assert.Equal(level13.BelowRimFlipperProgram, level29.BelowRimFlipperProgram);
        Assert.Equal(BelowRimFlipperProgram.Level9SpikeSensitive,
            level29.BelowRimFlipperProgram);
        Assert.Equal(level13.FlipperPivotMode, level29.FlipperPivotMode);
    }

    [Fact]
    public void TankerCargoReusesLevelThirteenRouteAndExistingCargoLifecycle()
    {
        LevelConfiguration level13 = LevelConfiguration.Level13Production;
        LevelConfiguration level29 = LevelConfiguration.Level29Production;
        Tanker level13Tanker = new(0, originalSlotId: 5);
        Tanker level29Tanker = new(0, originalSlotId: 5,
            climbSpeed: level29.Flipper.ClimbSpeed);

        Assert.Equal(
            level13Tanker.GetCargoMovementProgram(level13, TankerReleaseKind.Natural),
            level29Tanker.GetCargoMovementProgram(level29, TankerReleaseKind.Natural));
        Assert.Equal(TankerCargoMovementProgram.Level9Straight07,
            level29Tanker.GetCargoMovementProgram(level29, TankerReleaseKind.Natural));

        Level level = new(level29);
        TankerReleaseResult release = level29Tanker.ReleaseFlipperCargo(
            level, firstSideDirection: 1, TankerReleaseKind.Natural);
        Assert.Equal(Tanker.CarriedFlipperCount, release.Cargo.Count);
        Assert.All(release.Cargo, cargo =>
        {
            Assert.True(level.IsPlayableLane(cargo.SourceLane));
            Assert.True(level.IsPlayableLane(cargo.DestinationLane));
        });
    }

    [Fact]
    public void GlobalInvincibilitySupportsLevel29WithoutChangingItsConfiguration()
    {
        TempestGame game = new(startingProductionLevel: 29, invincible: true);

        Assert.True(game.Invincible);
        Assert.Same(LevelConfiguration.Level29Production, game.CurrentLevel.Configuration);
    }
}
