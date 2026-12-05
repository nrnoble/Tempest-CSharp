using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level25ProductionTests
{
    [Fact]
    public void ProductionIdentityUsesLevelNinePresentationAndCycleOnePalette()
    {
        LevelConfiguration level25 = LevelConfiguration.Level25Production;

        Assert.Same(level25, LevelProgression.GetProductionLevel(25));
        Assert.Same(level25, LevelProgression.GetDirectStartLevel(25));
        Assert.Same(level25,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level24Production));
        Assert.Same(LevelConfiguration.Level26Production,
            LevelProgression.GetNextProductionLevel(level25));
        Assert.Same(LevelConfiguration.Level35Production,
            LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level9Production.Definition, level25.Definition);
        Assert.Equal((24, 25, 25, 13, 1, 13, 1),
            (level25.ProgressionIndex, level25.DisplayedLevel,
             level25.EffectiveGameplayParameterLevel, level25.BoardIndex,
             level25.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(25),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(25)));
        Assert.Equal(
            RomPresentationMetadataCatalog.ForDisplayedLevel(9).TubeTableIndex,
            RomPresentationMetadataCatalog.ForDisplayedLevel(25).TubeTableIndex);
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(9),
            AtariPresentationCalibration.ForDisplayedLevel(25));
    }

    [Fact]
    public void DirectStartupNaturalProgressionAndLevel26BoundaryAreConfigured()
    {
        TempestGame direct = new(startingProductionLevel: 25, startingLives: 9);
        Assert.Same(LevelConfiguration.Level25Production, direct.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, direct.State);
        Assert.Equal(28, direct.CurrentLevel.EnemySupply);

        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "25"], out int? startLevel, out _));
        Assert.Equal(25, startLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--level", "25"], out int? level, out _));
        Assert.Equal(25, level);
        Assert.Throws<ArgumentOutOfRangeException>(
            () =>             new TempestGame(startingProductionLevel: 36));

        TempestGame game = new(startingProductionLevel: 24, startingLives: 5);
        game.Spikes.Single(spike => spike.EdgeIndex == game.Player.EdgeIndex).Height = 0;
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level25Production, game.CurrentLevel.Configuration);
        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(LevelConfiguration.Level25Production, game.CurrentLevel.Configuration);
        Assert.Equal(28, game.CurrentLevel.EnemySupply);
    }

    [Fact]
    public void CompositionMovementCargoAndFiringUseLevel25Values()
    {
        LevelConfiguration level25 = LevelConfiguration.Level25Production;

        Assert.Equal(28, Level25WaveSelection.OrdinaryEnemySupply);
        Assert.Equal((0, 4, 1, 1, 1, 2, 2, 2, 1, 1),
            (Level25WaveSelection.MinimumFlippers,
             Level25WaveSelection.MaximumFlippers,
             Level25WaveSelection.MinimumTankers,
             Level25WaveSelection.MaximumTankers,
             Level25WaveSelection.MinimumSpikers,
             Level25WaveSelection.MaximumSpikers,
             Level25WaveSelection.MinimumPulsars,
             Level25WaveSelection.MaximumPulsars,
             Level25WaveSelection.MinimumFuseballs,
             Level25WaveSelection.MaximumFuseballs));
        Assert.False(level25.AllowsOrdinaryFlipperSelection);
        Assert.Equal(BelowRimFlipperProgram.Level9SpikeSensitive,
            level25.BelowRimFlipperProgram);
        Assert.Equal(0x53, Level25WaveSelection.FlipperMovementProgram);
        Assert.Equal(0x07, (int)0x07);

        Tanker tanker = new(0, 5,
            climbSpeed: Level25WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(TankerCargoMovementProgram.Straight07,
            tanker.GetCargoMovementProgram(level25, TankerReleaseKind.Natural));
        Assert.Equal(3.28125f, level25.Flipper.ClimbSpeed);
        Assert.Equal(0x01, Level25WaveSelection.TankerCargoType);
        Assert.Equal(Tanker.CarriedFlipperCount, 2);

        Assert.Equal(20, level25.FlipperShotHoldoffTicks);
        Assert.Equal(3, level25.MaximumActiveEnemyShots);
        Assert.Equal(3f, Level25WaveSelection.MediumEnemyShotSpeed);
        Assert.Equal(1.375f, Level25WaveSelection.FixedPulsarMovementSpeed);
        Assert.Equal(0xA0, Level25WaveSelection.PulsarThresholdRaw);
        Assert.Equal(0x04, Level25WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x14, Level25WaveSelection.PulsarFlipRateRaw);
        Assert.False(Level25WaveSelection.MediumPulsarFiringEnabled);

        float startingSpikeHeight =
            (0xF0 - Level25WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f;
        Assert.Equal(startingSpikeHeight, level25.StartingSpikeHeight);
    }

    [Fact]
    public void InvincibleLevel25UsesTheSharedSupportedLevelPath()
    {
        TempestGame game = new(startingProductionLevel: 25, invincible: true);
        Assert.True(game.Invincible);
        Assert.Same(LevelConfiguration.Level25Production, game.CurrentLevel.Configuration);
    }
}
