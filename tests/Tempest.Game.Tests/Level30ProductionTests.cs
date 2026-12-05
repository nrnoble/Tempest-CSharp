using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class Level30ProductionTests
{
    [Fact]
    public void ProductionIdentityReusesLevelFourteenPresentationAndSecondCyclePalette()
    {
        LevelConfiguration level30 = LevelConfiguration.Level30Production;

        Assert.Same(level30, LevelProgression.GetProductionLevel(30));
        Assert.Same(level30, LevelProgression.GetDirectStartLevel(30));
        Assert.Same(level30,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level29Production));
        Assert.Same(LevelConfiguration.Level31Production,
            LevelProgression.GetNextProductionLevel(level30));
        Assert.Same(LevelConfiguration.Level35Production, LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level14Production.Definition, level30.Definition);
        Assert.Equal((29, 30, 30, 13, 1, 15, 1),
            (level30.ProgressionIndex, level30.DisplayedLevel,
             level30.EffectiveGameplayParameterLevel, level30.BoardIndex,
             level30.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(30),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(30)));
        Assert.Equal(
            RomPresentationMetadataCatalog.ForDisplayedLevel(14).TubeTableIndex,
            RomPresentationMetadataCatalog.ForDisplayedLevel(30).TubeTableIndex);
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(14),
            AtariPresentationCalibration.ForDisplayedLevel(30));
    }

    [Fact]
    public void DirectStartupAndNaturalLevel29To30TransitionUseProductionConfiguration()
    {
        TempestGame direct = new(startingProductionLevel: 30, startingLives: 9);
        Assert.Same(LevelConfiguration.Level30Production, direct.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, direct.State);
        Assert.Equal(Level30WaveSelection.OrdinaryEnemySupply, direct.CurrentLevel.EnemySupply);
        Assert.Equal(15, direct.CurrentLevel.Spikes.Count);

        Assert.True(Debug.DebugController.TryParseStartingLevel(
            ["--start-level", "30"], out int? startLevel, out _));
        Assert.Equal(30, startLevel);
        Assert.True(Debug.DebugController.TryParseStartingLevel(
            ["--level", "30"], out int? level, out _));
        Assert.Equal(30, level);

        Assert.Throws<ArgumentOutOfRangeException>(
            () =>             new TempestGame(startingProductionLevel: 36));

        TempestGame game = new(startingProductionLevel: 29, startingLives: 5);
        game.Spikes.Single(spike => spike.EdgeIndex == game.Player.EdgeIndex).Height = 0;
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level30Production, game.CurrentLevel.Configuration);
        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(LevelConfiguration.Level30Production, game.CurrentLevel.Configuration);
        Assert.Equal(29, game.CurrentLevel.EnemySupply);
    }

    [Fact]
    public void MediumConfigurationUsesLevel30RomRowsAndSharedHighLevelProjectileTranslation()
    {
        LevelConfiguration level30 = LevelConfiguration.Level30Production;

        Assert.Equal((29, 7, 0, 5, 1, 2, 1, 1, 1, 3, 1, 1),
            (Level30WaveSelection.OrdinaryEnemySupply,
             Level30WaveSelection.MaximumPhysicalEnemySlots,
             Level30WaveSelection.MinimumFlippers,
             Level30WaveSelection.MaximumFlippers,
             Level30WaveSelection.MinimumTankers,
             Level30WaveSelection.MaximumTankers,
             Level30WaveSelection.MinimumSpikers,
             Level30WaveSelection.MaximumSpikers,
             Level30WaveSelection.MinimumPulsars,
             Level30WaveSelection.MaximumPulsars,
             Level30WaveSelection.MinimumFuseballs,
             Level30WaveSelection.MaximumFuseballs));
        Assert.False(level30.AllowsOrdinaryFlipperSelection);
        Assert.True(level30.UsesGenericRomDeathReconstruction);

        Assert.Equal(0x9D, Level30WaveSelection.FlipperSpeedRaw);
        Assert.Equal(3.09375f, Level30WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(0xD8, Level30WaveSelection.SpikerSpeedRaw);
        Assert.Equal(1.5625f, Level30WaveSelection.MediumSpikerSpeed);
        Assert.Equal((0x02, 0x03),
            (Level30WaveSelection.TankerCargoTypeFirst,
             Level30WaveSelection.TankerCargoTypeSecond));
        Assert.Equal(Tanker.CarriedFlipperCount, 2);

        Assert.Equal(0xA0, Level30WaveSelection.StartingSpikeHeightRaw);
        Assert.Equal(
            (0xF0 - Level30WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f,
            level30.StartingSpikeHeight);
        Assert.Equal(0xA0, Level30WaveSelection.PulsarThresholdRaw);
        Assert.Equal(0x04, Level30WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x14, Level30WaveSelection.PulsarFlipRateRaw);
        Assert.False(Level30WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(1.375f, level30.PulsarMovement.FixedSpeed);
        Assert.Equal(Level30WaveSelection.MediumFlipperTankerSpeed,
            level30.PulsarMovement.DeepSideTowardRimSpeed);

        Assert.Equal(0x40, Level30WaveSelection.FuseballMovementFlagRaw);
        Assert.Equal(0xC0, Level30WaveSelection.FuseballMovementProbabilityRaw);
        Assert.Equal(20, level30.FlipperShotHoldoffTicks);
        Assert.Equal(3, level30.MaximumActiveEnemyShots);
        Assert.Equal(0xC0, Level30WaveSelection.EnemyShotSpeedRaw);
        Assert.Equal(5f, level30.EnemyBulletMovementSpeed);
    }

    [Fact]
    public void SelectorEnforcesManualFuseballAndPulsarMaximums()
    {
        Assert.Equal(Level3OriginalType.Pulsar,
            Level30WaveSelection.SelectOriginalType((minimum, _) => minimum,
                0, 0, 0, 0, 0, 0));

        Assert.True(Level30WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Pulsar, activeEnemyUnits: 5));
        Assert.False(Level30WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Pulsar, activeEnemyUnits: 7));
        Assert.Null(Level30WaveSelection.SelectOriginalType((minimum, _) => minimum,
            activeTankers: 2, activeSpikers: 1,
            activePulsars: 3, activeFuseballs: 1,
            activeEnemyUnits: 7, activeFlipperUnitsIncludingLatentCargo: 4));

        for (int seed = 0; seed < 32; seed++)
        {
            Random random = new(seed);
            Level3OriginalType? selected = Level30WaveSelection.SelectOriginalType(
                (minimum, maximum) => random.Next(minimum, maximum + 1),
                activeTankers: 0, activeSpikers: 0,
                activePulsars: 3, activeFuseballs: 0,
                activeEnemyUnits: 3, activeFlipperUnitsIncludingLatentCargo: 0);
            Assert.NotEqual(Level3OriginalType.Pulsar, selected);
        }
    }

    [Fact]
    public void FlippersAndPresentationReuseAcceptedLevelFourteen()
    {
        LevelConfiguration level14 = LevelConfiguration.Level14Production;
        LevelConfiguration level30 = LevelConfiguration.Level30Production;

        Assert.Equal(level14.BelowRimFlipperProgram, level30.BelowRimFlipperProgram);
        Assert.Equal(BelowRimFlipperProgram.Existing, level30.BelowRimFlipperProgram);
        Assert.Equal(level14.FlipperPivotMode, level30.FlipperPivotMode);

        Tanker level14Tanker = new(7, 0);
        Tanker level30Tanker = new(7, 0,
            climbSpeed: level30.Flipper.ClimbSpeed);
        Assert.Equal(
            level14Tanker.GetCargoMovementProgram(level14, TankerReleaseKind.Natural),
            level30Tanker.GetCargoMovementProgram(level30, TankerReleaseKind.Natural));
        Assert.Equal(TankerCargoMovementProgram.Straight07,
            level30Tanker.GetCargoMovementProgram(level30, TankerReleaseKind.Natural));
    }

    [Fact]
    public void GlobalInvincibilitySupportsLevel30WithoutChangingItsConfiguration()
    {
        TempestGame game = new(startingProductionLevel: 30, invincible: true);

        Assert.True(game.Invincible);
        Assert.Same(LevelConfiguration.Level30Production, game.CurrentLevel.Configuration);
    }
}
