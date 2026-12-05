using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class Level28ProductionTests
{
    [Fact]
    public void ProductionIdentityReusesLevelTwelvePresentationAndSecondCyclePalette()
    {
        LevelConfiguration level28 = LevelConfiguration.Level28Production;

        Assert.Same(level28, LevelProgression.GetProductionLevel(28));
        Assert.Same(level28, LevelProgression.GetDirectStartLevel(28));
        Assert.Same(level28,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level27Production));
        Assert.Same(LevelConfiguration.Level29Production,
            LevelProgression.GetNextProductionLevel(level28));
        Assert.Same(LevelConfiguration.Level35Production, LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level12Production.Definition, level28.Definition);
        Assert.Equal((27, 28, 28, 11, 1, 12, 1),
            (level28.ProgressionIndex, level28.DisplayedLevel,
             level28.EffectiveGameplayParameterLevel, level28.BoardIndex,
             level28.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(28),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(28)));
        Assert.Equal(
            RomPresentationMetadataCatalog.ForDisplayedLevel(12).TubeTableIndex,
            RomPresentationMetadataCatalog.ForDisplayedLevel(28).TubeTableIndex);
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(12),
            AtariPresentationCalibration.ForDisplayedLevel(28));
    }

    [Fact]
    public void DirectStartupAndNaturalLevel27To28TransitionUseProductionConfiguration()
    {
        TempestGame direct = new(startingProductionLevel: 28, startingLives: 9);
        Assert.Same(LevelConfiguration.Level28Production, direct.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, direct.State);
        Assert.Equal(Level28WaveSelection.OrdinaryEnemySupply, direct.CurrentLevel.EnemySupply);
        Assert.Same(LevelConfiguration.Level29Production,
            LevelProgression.GetProductionLevel(29));
        Assert.Throws<ArgumentOutOfRangeException>(
            () =>             new TempestGame(startingProductionLevel: 36));

        TempestGame game = new(startingProductionLevel: 27, startingLives: 5);
        game.Spikes.Single(spike => spike.EdgeIndex == game.Player.EdgeIndex).Height = 0;
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level28Production, game.CurrentLevel.Configuration);
        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(LevelConfiguration.Level28Production, game.CurrentLevel.Configuration);
        Assert.Equal(29, game.CurrentLevel.EnemySupply);
    }

    [Fact]
    public void MediumConfigurationUsesLevel28RomRowsAndSharedHighLevelProjectileTranslation()
    {
        LevelConfiguration level28 = LevelConfiguration.Level28Production;

        Assert.Equal((29, 7, 0, 5, 1, 2, 1, 1, 1, 3, 1, 1),
            (Level28WaveSelection.OrdinaryEnemySupply,
             Level28WaveSelection.MaximumPhysicalEnemySlots,
             Level28WaveSelection.MinimumFlippers,
             Level28WaveSelection.MaximumFlippers,
             Level28WaveSelection.MinimumTankers,
             Level28WaveSelection.MaximumTankers,
             Level28WaveSelection.MinimumSpikers,
             Level28WaveSelection.MaximumSpikers,
             Level28WaveSelection.MinimumPulsars,
             Level28WaveSelection.MaximumPulsars,
             Level28WaveSelection.MinimumFuseballs,
             Level28WaveSelection.MaximumFuseballs));
        Assert.False(level28.AllowsOrdinaryFlipperSelection);
        Assert.True(level28.UsesGenericRomDeathReconstruction);
        Assert.Equal(0x92, Level28WaveSelection.FlipperSpeedRaw);
        Assert.Equal(3.5f, Level28WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(Level28WaveSelection.MediumFlipperTankerSpeed,
            level28.Flipper.ClimbSpeed);
        Assert.Equal(0xD8, Level28WaveSelection.SpikerSpeedRaw);
        Assert.Equal(1.5625f, Level28WaveSelection.MediumSpikerSpeed);
        Assert.Equal(0x03, Level28WaveSelection.TankerCargoTypeFirst);
        Assert.Equal(0x01, Level28WaveSelection.TankerCargoTypeSecond);
        Assert.Equal(Tanker.CarriedFlipperCount, 2);

        Assert.Equal(0xA8, Level28WaveSelection.StartingSpikeHeightRaw);
        Assert.Equal(
            (0xF0 - Level28WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f,
            level28.StartingSpikeHeight);
        Assert.Equal(0xA0, Level28WaveSelection.PulsarThresholdRaw);
        Assert.Equal(0x04, Level28WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x14, Level28WaveSelection.PulsarFlipRateRaw);
        Assert.False(Level28WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(
            Level28WaveSelection.MapPulsarThresholdToHostHeight(0xA0, Level.Depth),
            level28.PulsarMovement.ThresholdHeight);
        Assert.Equal(1.375f, level28.PulsarMovement.FixedSpeed);
        Assert.Equal(Level28WaveSelection.MediumFlipperTankerSpeed,
            level28.PulsarMovement.DeepSideTowardRimSpeed);

        Assert.Equal(0x40, Level28WaveSelection.FuseballMovementFlagRaw);
        Assert.Equal(0xC0, Level28WaveSelection.FuseballMovementProbabilityRaw);
        Assert.Equal(20, level28.FlipperShotHoldoffTicks);
        Assert.Equal(3, level28.MaximumActiveEnemyShots);
        Assert.Equal(0xC0, Level28WaveSelection.EnemyShotSpeedRaw);
        Assert.Equal(5f, level28.EnemyBulletMovementSpeed);
    }

    [Fact]
    public void SelectorSatisfiesRequiredSpeciesAndEnforcesConfiguredLimits()
    {
        Assert.Equal(Level3OriginalType.Pulsar,
            Level28WaveSelection.SelectOriginalType((minimum, _) => minimum,
                0, 0, 0, 0, 0, 0));
        Assert.Equal(Level3OriginalType.Tanker,
            Level28WaveSelection.SelectOriginalType((minimum, _) => minimum,
                0, 1, 1, 1, 4, 2));
        Assert.Equal(Level3OriginalType.Spiker,
            Level28WaveSelection.SelectOriginalType((minimum, _) => minimum,
                1, 0, 1, 1, 5, 2));
        Assert.Equal(Level3OriginalType.Fuseball,
            Level28WaveSelection.SelectOriginalType((minimum, _) => minimum,
                1, 1, 1, 0, 5, 2));

        Assert.False(Level28WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Flipper, activeEnemyUnits: 0));
        Assert.True(Level28WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 5));
        Assert.False(Level28WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 6));
        Assert.True(Level28WaveSelection.CanAdmitCargoFlipper(activeEnemyUnits: 6));
        Assert.False(Level28WaveSelection.CanAdmitCargoFlipper(activeEnemyUnits: 7));
        Assert.Null(Level28WaveSelection.SelectOriginalType((minimum, _) => minimum,
            activeTankers: 2, activeSpikers: 1,
            activePulsars: 3, activeFuseballs: 1,
            activeEnemyUnits: 6, activeFlipperUnitsIncludingLatentCargo: 2));
    }

    [Fact]
    public void FlippersReuseAcceptedLevelTwelveSemantics()
    {
        LevelConfiguration level12 = LevelConfiguration.Level12Production;
        LevelConfiguration level28 = LevelConfiguration.Level28Production;
        Assert.Equal(level12.BelowRimFlipperProgram, level28.BelowRimFlipperProgram);
        Assert.Equal(BelowRimFlipperProgram.Level12ConstantFlip,
            level28.BelowRimFlipperProgram);

        Tanker level12Tanker = new(0, 5, climbSpeed: level12.Flipper.ClimbSpeed);
        Tanker level28Tanker = new(0, 5, climbSpeed: level28.Flipper.ClimbSpeed);
        Assert.Equal(
            level12Tanker.GetCargoMovementProgram(level12, TankerReleaseKind.Natural),
            level28Tanker.GetCargoMovementProgram(level28, TankerReleaseKind.Natural));
        Assert.Equal(TankerCargoMovementProgram.Repeating24,
            level28Tanker.GetCargoMovementProgram(level28, TankerReleaseKind.Natural));
    }

    [Fact]
    public void GlobalInvincibilitySupportsLevel28WithoutChangingItsConfiguration()
    {
        TempestGame game = new(startingProductionLevel: 28, invincible: true);

        Assert.True(game.Invincible);
        Assert.Same(LevelConfiguration.Level28Production, game.CurrentLevel.Configuration);
    }
}
