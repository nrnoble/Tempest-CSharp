using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

using Raylib_cs;
using System.Numerics;
using System.Reflection;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level19ProductionTests
{
    public static IEnumerable<object[]> RepeatedProductionShapePairs
    {
        get
        {
            int lastDisplayedLevel =
                LevelProgression.GetLastProductionLevel()?.DisplayedLevel
                ?? throw new InvalidOperationException(
                    "The production level catalog has no terminal level.");
            for (int repeatedLevel = 17;
                 repeatedLevel <= 98;
                 repeatedLevel++)
            {
                int ownerLevel = RomTubeMappingCatalog.FirstDisplayedLevelForShapeRow(
                    RomTubeMappingCatalog.ResolveShapeRow(repeatedLevel));
                if (ownerLevel < repeatedLevel)
                    yield return new object[] { ownerLevel, repeatedLevel };
            }
        }
    }

    [Fact]
    public void ProductionIdentityReusesShapeThreeAndCycleOnePalette()
    {
        LevelConfiguration level19 = LevelConfiguration.Level19Production;

        Assert.Same(level19, LevelProgression.GetProductionLevel(19));
        Assert.Same(level19, LevelProgression.GetDirectStartLevel(19));
        Assert.Same(LevelConfiguration.Level19Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level18Production));
        Assert.Same(LevelConfiguration.Level20Production,
            LevelProgression.GetNextProductionLevel(level19));
        Assert.Same(LevelConfiguration.Level3Mixed.Definition, level19.Definition);
        Assert.Equal((18, 19, 19, 2, 1, 2, 1),
            (level19.ProgressionIndex, level19.DisplayedLevel,
             level19.EffectiveGameplayParameterLevel, level19.BoardIndex,
             level19.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(19),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(19)));
        Assert.Equal(16, level19.PlayableLaneCount);
        Assert.True(level19.Definition.Continuous);
        Assert.Null(level19.StartingSpikeHeight);
    }

    [Fact]
    public void MediumWaveAndEligibilityMatchTheRomEnvelope()
    {
        LevelConfiguration level19 = LevelConfiguration.Level19Production;

        Assert.Equal(22, level19.EnemySupply);
        Assert.Equal(7, Level19WaveSelection.MaximumPhysicalEnemySlots);
        Assert.Equal((0, 3, 1, 1, 0, 0, 2, 3, 0, 0),
            (Level19WaveSelection.MinimumFlippers, Level19WaveSelection.MaximumFlippers,
             Level19WaveSelection.MinimumTankers, Level19WaveSelection.MaximumTankers,
             Level19WaveSelection.MinimumSpikers, Level19WaveSelection.MaximumSpikers,
             Level19WaveSelection.MinimumPulsars, Level19WaveSelection.MaximumPulsars,
             Level19WaveSelection.MinimumFuseballs, Level19WaveSelection.MaximumFuseballs));
        Assert.True(level19.AllowsOrdinaryFlipperSelection);
        Assert.False(Level19WaveSelection.MediumPulsarFiringEnabled);
        Assert.Null(level19.StartingSpikeHeight);
        Assert.Empty(new Level(level19).Spikes);
        Assert.Equal((29, 3),
            (level19.FlipperShotHoldoffTicks, level19.MaximumActiveEnemyShots));
        Assert.Equal(2.71875f, level19.Flipper.ClimbSpeed);
    }

    [Fact]
    public void SelectorSatisfiesMinimaAndKeepsCargoOutsideOriginalSupply()
    {
        Assert.Equal(Level3OriginalType.Pulsar,
            Level19WaveSelection.SelectOriginalType((_, _) => 0, 0, 0, 0, 0, 0));
        Assert.Equal(Level3OriginalType.Tanker,
            Level19WaveSelection.SelectOriginalType((_, _) => 0, 0, 0, 2, 2, 2));
        Assert.Null(Level19WaveSelection.SelectOriginalType(
            (_, _) => 0, 1, 0, 3, 7, 3));

        for (int seed = 0; seed < 24; seed++)
        {
            Random random = new(seed);
            int tankers = 0;
            int pulsars = 0;
            int flipperUnits = 0;
            int occupiedUnits = 0;

            for (int admission = 0;
                 admission < Level19WaveSelection.MaximumPhysicalEnemySlots;
                 admission++)
            {
                Level3OriginalType? selected = Level19WaveSelection.SelectOriginalType(
                    (minimum, maximum) => random.Next(minimum, maximum + 1),
                    tankers, activeSpikers: 0, pulsars, occupiedUnits, flipperUnits);
                if (selected is null)
                    break;

                switch (selected)
                {
                    case Level3OriginalType.Tanker:
                        tankers++;
                        flipperUnits += Tanker.CarriedFlipperCount;
                        occupiedUnits += 2;
                        break;
                    case Level3OriginalType.Pulsar:
                        pulsars++;
                        occupiedUnits++;
                        break;
                    case Level3OriginalType.Flipper:
                        flipperUnits++;
                        occupiedUnits++;
                        break;
                    default:
                        Assert.Fail($"Ineligible species selected: {selected}.");
                        break;
                }
            }

            Assert.Equal(1, tankers);
            Assert.InRange(pulsars, 2, 3);
            Assert.InRange(flipperUnits - Tanker.CarriedFlipperCount, 0, 3);
        }
    }

    [Fact]
    public void CargoAndSharedRouteReuseTankerAndFlipperArchitecture()
    {
        LevelConfiguration level19 = LevelConfiguration.Level19Production;
        Tanker tanker = new(0, originalSlotId: 5,
            climbSpeed: level19.Flipper.ClimbSpeed);

        Assert.Equal(TankerCargoMovementProgram.EightAdvanceTurn,
            tanker.GetCargoMovementProgram(level19, TankerReleaseKind.Natural));
        Assert.Equal(BelowRimFlipperProgram.EightAdvanceTurn,
            level19.BelowRimFlipperProgram);
        Assert.Equal(0x19, Level19WaveSelection.FlipperMovementProgram);
        Assert.Equal(0xA9, Level19WaveSelection.FlipperSpeedRaw);
        Assert.Equal(2.71875f,
            Level19WaveSelection.MediumFlipperTankerSpeed);
    }

    [Fact]
    public void PulsarThresholdSpeedAndRatioUseTheSharedPolicy()
    {
        LevelConfiguration level19 = LevelConfiguration.Level19Production;
        float threshold = Level19WaveSelection.MapPulsarThresholdToHostHeight(
            Level19WaveSelection.PulsarFlipRateRaw, level19.Depth);

        Assert.Equal(392.92035f, threshold, 3);
        Assert.Equal(threshold,
            level19.PulsarMovement.ThresholdHeight);
        Assert.Equal(1f, level19.PulsarMovement.FixedSpeed);
        Assert.Equal(87f / 55f,
            level19.PulsarMovement.DeepSideTowardRimSpeed);
        Assert.False(Level19WaveSelection.MediumPulsarFiringEnabled);
    }

    [Fact]
    public void PresentationAndPaletteResolveThroughCanonicalShapeThree()
    {
        Assert.Same(LevelConfiguration.Level3Mixed.Definition,
            LevelConfiguration.Level19Production.Definition);
        Assert.Equal(2, RomTubeMappingCatalog.ResolveShapeRow(19));
        Assert.Equal(1, RomPaletteCatalog.PaletteIndexForDisplayedLevel(19));
        Assert.Equal(
            AtariPresentationCalibration.ForDisplayedLevel(3),
            AtariPresentationCalibration.ForDisplayedLevel(19));
        Assert.True(AtariPresentationAdapter.HasModelFrameMapping(19));
        Assert.False(Level19WaveSelection.MediumPulsarFiringEnabled);
    }

    [Theory]
    [MemberData(nameof(RepeatedProductionShapePairs))]
    public void RepeatedCanonicalShapesProduceEquivalentProductionPresentation(
        int ownerLevel, int repeatedLevel)
    {
        AssertRepeatedShapesProduceEquivalentProductionPresentation(ownerLevel, repeatedLevel);
    }

    [Fact]
    public void LevelFiveAndTwentyOneProduceEquivalentProductionPresentation()
    {
        AssertRepeatedShapesProduceEquivalentProductionPresentation(5, 21);
    }

    [Fact]
    public void LevelElevenAndTwentySevenProduceEquivalentProductionPresentation()
    {
        AssertRepeatedShapesProduceEquivalentProductionPresentation(11, 27);
    }

    [Fact]
    public void LevelThirteenAndTwentyNineProduceEquivalentProductionPresentation()
    {
        AssertRepeatedShapesProduceEquivalentProductionPresentation(13, 29);
    }

    private static void AssertRepeatedShapesProduceEquivalentProductionPresentation(
        int ownerLevel, int repeatedLevel)
    {
        LevelConfiguration owner = LevelProgression.GetProductionLevel(ownerLevel)!;
        LevelConfiguration repeated = LevelProgression.GetProductionLevel(repeatedLevel)!;
        RomPresentationMetadata ownerMetadata =
            RomPresentationMetadataCatalog.ForDisplayedLevel(ownerLevel);
        RomPresentationMetadata repeatedMetadata =
            RomPresentationMetadataCatalog.ForDisplayedLevel(repeatedLevel);

        Assert.Equal(
            RomTubeMappingCatalog.ResolveShapeRow(ownerLevel),
            RomTubeMappingCatalog.ResolveShapeRow(repeatedLevel));
        Assert.Equal(ownerMetadata.TubeTableIndex, repeatedMetadata.TubeTableIndex);
        Assert.Equal(
            AtariPresentationCalibration.ForDisplayedLevel(ownerLevel),
            AtariPresentationCalibration.ForDisplayedLevel(repeatedLevel));
        Assert.Equal(owner.Definition.Points, repeated.Definition.Points);

        if (repeatedLevel >= 65 && repeatedLevel <= 80)
        {
            Assert.True(repeated.SuppressOrdinaryTubeWireframe);
        }
        else
        {
            Assert.Equal(
                CaptureProductionTube(ownerLevel),
                CaptureProductionTube(repeatedLevel));
        }

        var ownerActorAndLaneOutput = CaptureProductionActorAndLaneOutput(ownerLevel);
        var repeatedActorAndLaneOutput = CaptureProductionActorAndLaneOutput(repeatedLevel);
        Assert.Equal(ownerActorAndLaneOutput.PlayerLines, repeatedActorAndLaneOutput.PlayerLines);
        Assert.Equal(ownerActorAndLaneOutput.FlipperLines, repeatedActorAndLaneOutput.FlipperLines);
        Assert.Equal(ownerActorAndLaneOutput.SpikeLines, repeatedActorAndLaneOutput.SpikeLines);
        Assert.Equal(ownerActorAndLaneOutput.SpikeTips, repeatedActorAndLaneOutput.SpikeTips);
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

    private static (
        (Vector2 Start, Vector2 End)[] PlayerLines,
        (Vector2 Start, Vector2 End)[] FlipperLines,
        (Vector2 Start, Vector2 End)[] SpikeLines,
        Vector2[] SpikeTips) CaptureProductionActorAndLaneOutput(int displayedLevel)
    {
        TempestGame game = new(
            startingProductionLevel: displayedLevel,
            random: new Random(1981));
        VectorRenderer renderer = new(game, atariPresentationEnabled: true);
        Camera2D camera = DisplayConfiguration.ExperimentalPortraitPlayfieldCamera;
        Vector2 ToHost(Vector2 point) =>
            camera.Offset + (point - camera.Target) * camera.Zoom;
        List<(Vector2 Start, Vector2 End)> playerLines = [];
        List<(Vector2 Start, Vector2 End)> flipperLines = [];
        List<(Vector2 Start, Vector2 End)> spikeLines = [];
        List<Vector2> spikeTips = [];

        int entityLane = Math.Min(3, game.CurrentLevel.Definition.Points.Count - 1);
        game.Player.ResetPosition(entityLane, edgePosition: 0.5f);
        renderer.DrawPlayer(game.CurrentLevel.Definition.Points,
            (start, end, _) => playerLines.Add((ToHost(start), ToHost(end))));
        GetGameList<Flipper>(game, "flippers")
            .Add(new Flipper(edge: entityLane, height: 64));
        renderer.DrawFlippers((start, end) =>
            flipperLines.Add((ToHost(start), ToHost(end))));
        foreach (Spike spike in game.CurrentLevel.Spikes)
            spike.Height = 64;
        renderer.DrawSpikes(
            (start, end) => spikeLines.Add((ToHost(start), ToHost(end))),
            point => spikeTips.Add(ToHost(point)));

        return (playerLines.ToArray(), flipperLines.ToArray(),
            spikeLines.ToArray(), spikeTips.ToArray());
    }

    private static List<T> GetGameList<T>(TempestGame game, string fieldName)
    {
        FieldInfo field = typeof(TempestGame).GetField(
            fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException(
                $"The TempestGame field '{fieldName}' was not found.");
        return Assert.IsType<List<T>>(field.GetValue(game));
    }
}
