using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class Level27ProductionTests
{
    [Fact]
    public void ProductionIdentityReusesLevelElevenPresentationAndSecondCyclePalette()
    {
        LevelConfiguration level27 = LevelConfiguration.Level27Production;

        Assert.Same(level27, LevelProgression.GetProductionLevel(27));
        Assert.Same(level27, LevelProgression.GetDirectStartLevel(27));
        Assert.Same(level27,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level26Production));
        Assert.Same(LevelConfiguration.Level28Production,
            LevelProgression.GetNextProductionLevel(level27));
        Assert.Same(LevelConfiguration.Level33Production, LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level11Production.Definition, level27.Definition);
        Assert.Equal((26, 27, 27, 10, 1, 8, 1),
            (level27.ProgressionIndex, level27.DisplayedLevel,
             level27.EffectiveGameplayParameterLevel, level27.BoardIndex,
             level27.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(27),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(27)));
        Assert.Equal(
            RomPresentationMetadataCatalog.ForDisplayedLevel(11).TubeTableIndex,
            RomPresentationMetadataCatalog.ForDisplayedLevel(27).TubeTableIndex);
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(11),
            AtariPresentationCalibration.ForDisplayedLevel(27));
    }

    [Fact]
    public void DirectStartupAndNaturalLevel26To27TransitionUseProductionConfiguration()
    {
        TempestGame direct = new(startingProductionLevel: 27, startingLives: 9);
        Assert.Same(LevelConfiguration.Level27Production, direct.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, direct.State);
        Assert.Equal(Level27WaveSelection.OrdinaryEnemySupply, direct.CurrentLevel.EnemySupply);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "27"], out int? startLevel, out _));
        Assert.Equal(27, startLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--level", "27"], out int? level, out _));
        Assert.Equal(27, level);
        Assert.Same(LevelConfiguration.Level28Production,
            LevelProgression.GetProductionLevel(28));

        TempestGame game = new(startingProductionLevel: 26, startingLives: 5);
        game.Spikes.Single(spike => spike.EdgeIndex == game.Player.EdgeIndex).Height = 0;
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level27Production, game.CurrentLevel.Configuration);
        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(LevelConfiguration.Level27Production, game.CurrentLevel.Configuration);
        Assert.Equal(27, game.CurrentLevel.EnemySupply);
    }

    [Fact]
    public void MediumConfigurationUsesLevel27RomRowsAndSharedHighLevelProjectileTranslation()
    {
        LevelConfiguration level27 = LevelConfiguration.Level27Production;

        Assert.Equal(27, Level27WaveSelection.OrdinaryEnemySupply);
        Assert.Equal(7, Level27WaveSelection.MaximumPhysicalEnemySlots);
        Assert.Equal((0, 5, 1, 1, 1, 2, 2, 2, 1, 1),
            (Level27WaveSelection.MinimumFlippers,
             Level27WaveSelection.MaximumFlippers,
             Level27WaveSelection.MinimumTankers,
             Level27WaveSelection.MaximumTankers,
             Level27WaveSelection.MinimumSpikers,
             Level27WaveSelection.MaximumSpikers,
             Level27WaveSelection.MinimumPulsars,
             Level27WaveSelection.MaximumPulsars,
             Level27WaveSelection.MinimumFuseballs,
             Level27WaveSelection.MaximumFuseballs));
        Assert.False(level27.AllowsOrdinaryFlipperSelection);
        Assert.True(level27.UsesGenericRomDeathReconstruction);
        Assert.Equal(0x9D, Level27WaveSelection.FlipperSpeedRaw);
        Assert.Equal(3.09375f, level27.Flipper.ClimbSpeed);
        Assert.Equal(0xD0, Level27WaveSelection.SpikerSpeedRaw);
        Assert.Equal(1.5f, Level27WaveSelection.MediumSpikerSpeed);
        Assert.Equal(0x01, Level27WaveSelection.TankerCargoType);
        Assert.Equal(Tanker.CarriedFlipperCount, 2);

        Assert.Equal(0xB0, Level27WaveSelection.StartingSpikeHeightRaw);
        Assert.Equal(
            (0xF0 - Level27WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f,
            level27.StartingSpikeHeight);
        Assert.Equal(0xA0, Level27WaveSelection.PulsarThresholdRaw);
        Assert.Equal(0x04, Level27WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x28, Level27WaveSelection.PulsarFlipRateRaw);
        Assert.False(Level27WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(
            Level27WaveSelection.MapPulsarThresholdToHostHeight(0xA0, Level.Depth),
            level27.PulsarMovement.ThresholdHeight);
        Assert.Equal(1.375f, level27.PulsarMovement.FixedSpeed);
        Assert.Equal(Level27WaveSelection.MediumFlipperTankerSpeed,
            level27.PulsarMovement.DeepSideTowardRimSpeed);

        Assert.Equal(0x00, Level27WaveSelection.FuseballMovementFlagRaw);
        Assert.Equal(0xC0, Level27WaveSelection.FuseballMovementProbabilityRaw);
        Assert.Equal(20, level27.FlipperShotHoldoffTicks);
        Assert.Equal(3, level27.MaximumActiveEnemyShots);
        Assert.Equal(0xC0, Level27WaveSelection.EnemyShotSpeedRaw);
        Assert.Equal(3f, Level27WaveSelection.MediumEnemyShotSpeed);
        Assert.Equal(5f, level27.EnemyBulletMovementSpeed);
    }

    [Fact]
    public void SelectorSatisfiesRequiredSpeciesAndEnforcesConfiguredLimits()
    {
        Assert.Equal(Level3OriginalType.Pulsar,
            Level27WaveSelection.SelectOriginalType((minimum, _) => minimum,
                0, 0, 0, 0, 0, 0));
        Assert.Equal(Level3OriginalType.Tanker,
            Level27WaveSelection.SelectOriginalType((minimum, _) => minimum,
                0, 1, 2, 1, 4, 2));
        Assert.Equal(Level3OriginalType.Spiker,
            Level27WaveSelection.SelectOriginalType((minimum, _) => minimum,
                1, 0, 2, 1, 5, 2));
        Assert.Equal(Level3OriginalType.Fuseball,
            Level27WaveSelection.SelectOriginalType((minimum, _) => minimum,
                1, 1, 2, 0, 5, 2));

        Assert.False(Level27WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Flipper, activeEnemyUnits: 0));
        Assert.True(Level27WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 5));
        Assert.False(Level27WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 6));
        Assert.True(Level27WaveSelection.CanAdmitCargoFlipper(activeEnemyUnits: 6));
        Assert.False(Level27WaveSelection.CanAdmitCargoFlipper(activeEnemyUnits: 7));
        Assert.Null(Level27WaveSelection.SelectOriginalType((minimum, _) => minimum,
            activeTankers: 1, activeSpikers: 2, activePulsars: 2,
            activeFuseballs: 1, activeEnemyUnits: 6,
            activeFlipperUnitsIncludingLatentCargo: 2));
    }

    [Fact]
    public void RequiredSpeciesSelectionVariesAcrossSeedsAndRepeatsForTheSameSeed()
    {
        static Level3OriginalType SelectForSeed(int seed)
        {
            Random random = new(seed);
            Level3OriginalType? selected = Level27WaveSelection.SelectOriginalType(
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
    public void FlippersAndTankerCargoReuseAcceptedLevelElevenSemantics()
    {
        LevelConfiguration level11 = LevelConfiguration.Level11Production;
        LevelConfiguration level27 = LevelConfiguration.Level27Production;
        Assert.Equal(level11.BelowRimFlipperProgram, level27.BelowRimFlipperProgram);
        Assert.Equal(BelowRimFlipperProgram.Level11Repeating24,
            level27.BelowRimFlipperProgram);

        Tanker level11Tanker = new(0, 5, climbSpeed: level11.Flipper.ClimbSpeed);
        Tanker level27Tanker = new(0, 5, climbSpeed: level27.Flipper.ClimbSpeed);
        Assert.Equal(
            level11Tanker.GetCargoMovementProgram(level11, TankerReleaseKind.Natural),
            level27Tanker.GetCargoMovementProgram(level27, TankerReleaseKind.Natural));
        Assert.Equal(TankerCargoMovementProgram.Repeating24,
            level27Tanker.GetCargoMovementProgram(level27, TankerReleaseKind.Natural));
    }

    [Fact]
    public void GlobalInvincibilitySupportsLevel27WithoutChangingItsConfiguration()
    {
        TempestGame game = new(startingProductionLevel: 27, invincible: true);

        Assert.True(game.Invincible);
        Assert.Same(LevelConfiguration.Level27Production, game.CurrentLevel.Configuration);
    }
}
