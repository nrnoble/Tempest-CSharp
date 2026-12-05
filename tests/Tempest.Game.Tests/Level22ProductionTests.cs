using Raylib_cs;
using System.Numerics;
using Tempest.Game;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level22ProductionTests
{
    [Fact]
    public void ProductionIdentityReusesShapeSixAndCycleOnePalette()
    {
        LevelConfiguration level22 = LevelConfiguration.Level22Production;

        Assert.Same(level22, LevelProgression.GetProductionLevel(22));
        Assert.Same(level22, LevelProgression.GetDirectStartLevel(22));
        Assert.Same(level22,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level21Production));
        Assert.Same(LevelConfiguration.Level23Production,
            LevelProgression.GetNextProductionLevel(level22));
        Assert.Same(LevelConfiguration.Level24Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level23Production));
        Assert.Same(LevelConfiguration.Level34Production, LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level6Production.Definition, level22.Definition);
        Assert.Equal((21, 22, 22, 5, 1, 5, 1),
            (level22.ProgressionIndex, level22.DisplayedLevel,
             level22.EffectiveGameplayParameterLevel, level22.BoardIndex,
             level22.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(22),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(22)));
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(6),
            AtariPresentationCalibration.ForDisplayedLevel(22));
    }

    [Fact]
    public void DirectStartupRemainsSupportedThroughLevelTwentyTwo()
    {
        TempestGame level22 = new(startingProductionLevel: 22, startingLives: 9);

        Assert.Same(LevelConfiguration.Level22Production,
            level22.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, level22.State);
        Assert.Equal(25, level22.CurrentLevel.EnemySupply);
        Assert.Equal(16, level22.Spikes.Count);
    }

    [Fact]
    public void NaturalLevelTwentyOneExitInstallsLevelTwentyTwoAndFinishesApproach()
    {
        TempestGame game = new(startingProductionLevel: 21, startingLives: 5);

        Assert.True(game.NaturalProgressionEnabled);
        game.Spikes.Single(spike => spike.EdgeIndex == game.Player.EdgeIndex).Height = 0;
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();

        Assert.False(game.LevelComplete);
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level22Production,
            game.CurrentLevel.Configuration);
        Assert.Equal(21, game.CurrentApproach!.ExitedLevel);

        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();

        Assert.Same(LevelConfiguration.Level22Production,
            game.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Equal(25, game.CurrentLevel.EnemySupply);
    }

    [Fact]
    public void MediumCompositionAndIdentityBoundsMatchTheVerifiedEnvelope()
    {
        Assert.Equal(25, Level22WaveSelection.OrdinaryEnemySupply);
        Assert.Equal(7, Level22WaveSelection.MaximumPhysicalEnemySlots);
        Assert.Equal((0, 4, 1, 2, 1, 2, 1, 3, 1, 1),
            (Level22WaveSelection.MinimumFlippers,
             Level22WaveSelection.MaximumFlippers,
             Level22WaveSelection.MinimumTankers,
             Level22WaveSelection.MaximumTankers,
             Level22WaveSelection.MinimumSpikers,
             Level22WaveSelection.MaximumSpikers,
             Level22WaveSelection.MinimumPulsars,
             Level22WaveSelection.MaximumPulsars,
             Level22WaveSelection.MinimumFuseballs,
             Level22WaveSelection.MaximumFuseballs));
        Assert.False(Level22WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(Tanker.CarriedFlipperCount, 2);
        Assert.Equal(0xD4, Level22WaveSelection.StartingSpikeHeightRaw);
        Assert.Equal((0xF0 - Level22WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f,
            LevelConfiguration.Level22Production.StartingSpikeHeight);
        Assert.Equal(0x40, Level22WaveSelection.FuseballMovementFlagRaw);
        Assert.Equal(0xC0, Level22WaveSelection.FuseballMovementProbabilityRaw);
    }

    [Fact]
    public void SelectorSatisfiesMixedFixedAndVariableComposition()
    {
        for (int seed = 0; seed < 24; seed++)
        {
            Random random = new(seed);
            int tankers = 0;
            int spikers = 0;
            int pulsars = 0;
            int fuseballs = 0;
            int occupiedUnits = 0;
            int flipperUnitsIncludingCargo = 0;

            for (int admission = 0;
                 admission < Level22WaveSelection.MaximumPhysicalEnemySlots;
                 admission++)
            {
                Level3OriginalType? selected = Level22WaveSelection.SelectOriginalType(
                    (minimum, maximum) => random.Next(minimum, maximum + 1),
                    tankers, spikers, pulsars, fuseballs, occupiedUnits,
                    flipperUnitsIncludingCargo);
                if (selected is null)
                    break;

                switch (selected)
                {
                    case Level3OriginalType.Tanker:
                        tankers++;
                        flipperUnitsIncludingCargo += Tanker.CarriedFlipperCount;
                        occupiedUnits += 2;
                        break;
                    case Level3OriginalType.Spiker:
                        spikers++;
                        occupiedUnits++;
                        break;
                    case Level3OriginalType.Pulsar:
                        pulsars++;
                        occupiedUnits++;
                        break;
                    case Level3OriginalType.Fuseball:
                        fuseballs++;
                        occupiedUnits++;
                        break;
                    case Level3OriginalType.Flipper:
                        flipperUnitsIncludingCargo++;
                        occupiedUnits++;
                        break;
                    default:
                        Assert.Fail($"Unexpected Level 22 species: {selected}.");
                        break;
                }
            }

            Assert.InRange(tankers, 1, 2);
            Assert.InRange(spikers, 1, 2);
            Assert.InRange(pulsars, 1, 3);
            Assert.Equal(1, fuseballs);
        }
    }

    [Fact]
    public void MovementCargoAndFiringParametersUseExistingArchitecture()
    {
        LevelConfiguration level22 = LevelConfiguration.Level22Production;
        Tanker tanker = new(0, 5, climbSpeed: Level22WaveSelection.MediumFlipperTankerSpeed);

        Assert.Equal(0x0B, Level22WaveSelection.FlipperMovementProgram);
        Assert.Equal(BelowRimFlipperProgram.EightAdvanceTurn,
            level22.BelowRimFlipperProgram);
        Assert.Equal(TankerCargoMovementProgram.EightAdvanceTurn,
            tanker.GetCargoMovementProgram(level22, TankerReleaseKind.Natural));
        Assert.Equal(0x94, Level22WaveSelection.FlipperSpeedRaw);
        Assert.Equal(3.375f, Level22WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(0x01, Level22WaveSelection.TankerCargoType);
        Assert.Equal(20, level22.FlipperShotHoldoffTicks);
        Assert.Equal(3, level22.MaximumActiveEnemyShots);
        Assert.Equal(0x14, Level22WaveSelection.ShotHoldoffRaw);
        Assert.Equal(0x02, Level22WaveSelection.DefaultEnemyShotLastSlotIndex);
        Assert.Equal(3f, Level22WaveSelection.MediumEnemyShotSpeed);
        Assert.Equal(0xC0, Level22WaveSelection.EnemyShotSpeedRaw);
    }

    [Fact]
    public void SpikerAndPulsarUseVerifiedContracts()
    {
        LevelConfiguration level22 = LevelConfiguration.Level22Production;
        Level level = new(level22);
        Spiker spiker = new(0, Level22WaveSelection.MediumSpikerSpeed, originalSlotId: 0);
        float spikerSpeed = ActiveSpikerSpeedResolver.Resolve(
            eligible: true,
            Level22WaveSelection.SpikerSpeedRaw,
            Level22WaveSelection.MediumSpikerSpeed);

        Assert.Equal(1.5f, spikerSpeed);
        Assert.Equal(0xD8, Level22WaveSelection.SpikerSpeedRaw);

        bool reachedRetreat = false;
        for (int tick = 0; tick < 1000 && spiker.State != SpikerState.ReturnedToReserve; tick++)
        {
            spiker.Update(level, () => false);
            if (spiker.State == SpikerState.Retreating)
                reachedRetreat = true;
            Assert.InRange(spiker.Height, 0, Level.Depth);
        }
        Assert.True(reachedRetreat);
        Assert.Equal(SpikerState.ReturnedToReserve, spiker.State);

        float threshold = Level22WaveSelection.MapPulsarThresholdToHostHeight(
            Level22WaveSelection.PulsarThresholdRaw, level22.Depth);
        Assert.Equal(threshold, level22.PulsarMovement.ThresholdHeight);
        Assert.Equal(1f, level22.PulsarMovement.FixedSpeed);
        Assert.Equal(3.375f, level22.PulsarMovement.DeepSideTowardRimSpeed);
        Assert.False(Level22WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(0x04, Level22WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x14, Level22WaveSelection.PulsarFlipRateRaw);
    }

    [Fact]
    public void LevelSixAndTwentyTwoProduceEquivalentProductionPresentation()
    {
        AssertRepeatedShapesProduceEquivalentProductionPresentation(6, 22);
    }

    private static void AssertRepeatedShapesProduceEquivalentProductionPresentation(
        int ownerLevel, int repeatedLevel)
    {
        LevelConfiguration owner = LevelProgression.GetProductionLevel(ownerLevel)!;
        LevelConfiguration repeated = LevelProgression.GetProductionLevel(repeatedLevel)!;

        Assert.Equal(
            RomTubeMappingCatalog.ResolveShapeRow(ownerLevel),
            RomTubeMappingCatalog.ResolveShapeRow(repeatedLevel));
        Assert.Equal(
            RomPresentationMetadataCatalog.ForDisplayedLevel(ownerLevel).TubeTableIndex,
            RomPresentationMetadataCatalog.ForDisplayedLevel(repeatedLevel).TubeTableIndex);
        Assert.Equal(
            AtariPresentationCalibration.ForDisplayedLevel(ownerLevel),
            AtariPresentationCalibration.ForDisplayedLevel(repeatedLevel));
        Assert.Equal(owner.Definition.Points, repeated.Definition.Points);
        Assert.Equal(
            CaptureProductionTube(ownerLevel),
            CaptureProductionTube(repeatedLevel));
    }

    private static List<(Vector2 Start, Vector2 End)> CaptureProductionTube(
        int displayedLevel)
    {
        TempestGame game = new(startingProductionLevel: displayedLevel);
        VectorRenderer renderer = new(game, atariPresentationEnabled: true);
        Camera2D camera = DisplayConfiguration.ExperimentalPortraitPlayfieldCamera;
        Vector2 ToHost(Vector2 point) =>
            camera.Offset + (point - camera.Target) * camera.Zoom;
        List<(Vector2 Start, Vector2 End)> lines = [];

        renderer.DrawTube((start, end, _) =>
            lines.Add((ToHost(start), ToHost(end))));
        return lines;
    }
}
