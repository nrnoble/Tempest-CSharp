using Tempest.Game;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class Level20ProductionTests
{
    [Fact]
    public void ProductionIdentityReusesShapeFourAndCycleOnePalette()
    {
        LevelConfiguration level20 = LevelConfiguration.Level20Production;

        Assert.Same(level20, LevelProgression.GetProductionLevel(20));
        Assert.Same(level20, LevelProgression.GetDirectStartLevel(20));
        Assert.Same(level20,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level19Production));
        Assert.Same(LevelConfiguration.Level21Production,
            LevelProgression.GetNextProductionLevel(level20));
        Assert.Same(LevelConfiguration.Level4Candidate.Definition, level20.Definition);
        Assert.Equal((19, 20, 20, 3, 1, 3, 1),
            (level20.ProgressionIndex, level20.DisplayedLevel,
             level20.EffectiveGameplayParameterLevel, level20.BoardIndex,
             level20.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(20),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(20)));
        Assert.True(level20.AllowsOrdinaryFlipperSelection == false);
    }

    [Fact]
    public void DirectStartupAndLevelTwentyOneRejectFollowTheProductionBoundary()
    {
        TempestGame level20 = new(startingProductionLevel: 20, startingLives: 9);

        Assert.Same(LevelConfiguration.Level20Production,
            level20.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, level20.State);
        Assert.Equal(23, level20.CurrentLevel.EnemySupply);
        Assert.Equal(16, level20.Spikes.Count);
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new TempestGame(startingProductionLevel: 23));
        Assert.Same(LevelConfiguration.Level22Production,
            LevelProgression.GetDirectStartLevel(22));
    }

    [Fact]
    public void MediumCompositionAndIdentityBoundsMatchTheVerifiedEnvelope()
    {
        Assert.Equal(23, Level20WaveSelection.OrdinaryEnemySupply);
        Assert.Equal(7, Level20WaveSelection.MaximumPhysicalEnemySlots);
        Assert.Equal((0, 4, 1, 1, 1, 2, 2, 2, 0, 0),
            (Level20WaveSelection.MinimumFlippers,
             Level20WaveSelection.MaximumFlippers,
             Level20WaveSelection.MinimumTankers,
             Level20WaveSelection.MaximumTankers,
             Level20WaveSelection.MinimumSpikers,
             Level20WaveSelection.MaximumSpikers,
             Level20WaveSelection.MinimumPulsars,
             Level20WaveSelection.MaximumPulsars,
             Level20WaveSelection.MinimumFuseballs,
             Level20WaveSelection.MaximumFuseballs));
        Assert.False(Level20WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(Tanker.CarriedFlipperCount, 2);
        Assert.Equal(0xE0, Level20WaveSelection.StartingSpikeHeightRaw);
        Assert.Equal((0xF0 - Level20WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f,
            LevelConfiguration.Level20Production.StartingSpikeHeight);
    }

    [Fact]
    public void SelectorRequiresPulsarTankerAndSpikerWithoutOrdinaryFlippers()
    {
        for (int seed = 0; seed < 24; seed++)
        {
            Random random = new(seed);
            int tankers = 0;
            int spikers = 0;
            int pulsars = 0;
            int occupiedUnits = 0;
            int flipperUnitsIncludingCargo = 0;

            for (int admission = 0;
                 admission < Level20WaveSelection.MaximumPhysicalEnemySlots;
                 admission++)
            {
                Level3OriginalType? selected = Level20WaveSelection.SelectOriginalType(
                    (minimum, maximum) => random.Next(minimum, maximum + 1),
                    tankers, spikers, pulsars, occupiedUnits,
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
                    case Level3OriginalType.Flipper:
                        Assert.Fail("Level 20 ordinary Flipper selection is not eligible.");
                        break;
                    default:
                        Assert.Fail($"Ineligible species selected: {selected}.");
                        break;
                }
            }

            Assert.Equal(1, tankers);
            Assert.InRange(spikers, 1, 2);
            Assert.Equal(2, pulsars);
        }
    }

    [Fact]
    public void TankerCargoAndFiringParametersUseExistingArchitecture()
    {
        LevelConfiguration level20 = LevelConfiguration.Level20Production;
        Tanker tanker = new(0, 5, climbSpeed: Level20WaveSelection.MediumFlipperTankerSpeed);

        Assert.Equal(TankerCargoMovementProgram.Straight07,
            tanker.GetCargoMovementProgram(level20, TankerReleaseKind.Natural));
        Assert.Equal(BelowRimFlipperProgram.Straight07,
            level20.BelowRimFlipperProgram);
        Assert.Equal(0xA6, Level20WaveSelection.FlipperSpeedRaw);
        Assert.Equal(2.59375f, Level20WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(23, level20.FlipperShotHoldoffTicks);
        Assert.Equal(3, level20.MaximumActiveEnemyShots);
        Assert.Equal(0x17, Level20WaveSelection.ShotHoldoffRaw);
        Assert.Equal(0x02, Level20WaveSelection.DefaultEnemyShotLastSlotIndex);
        Assert.Equal(3f, Level20WaveSelection.MediumEnemyShotSpeed);
    }

    [Fact]
    public void SpikerUsesAcceptedSpeedAndFunctionalPersistentSpikeLifecycle()
    {
        LevelConfiguration level20 = LevelConfiguration.Level20Production;
        Level level = new(level20);
        Spiker spiker = new(0, Level20WaveSelection.MediumSpikerSpeed, originalSlotId: 0);
        float speed = ActiveSpikerSpeedResolver.Resolve(
            eligible: true,
            Level20WaveSelection.SpikerSpeedRaw,
            Level20WaveSelection.MediumSpikerSpeed);

        Assert.Equal(1.5f, speed);
        Assert.Equal(0xD0, Level20WaveSelection.SpikerSpeedRaw);

        bool reachedRetreat = false;
        for (int tick = 0; tick < 1000 && spiker.State != SpikerState.ReturnedToReserve; tick++)
        {
            spiker.Update(level, () => false);
            if (spiker.State == SpikerState.Retreating)
                reachedRetreat = true;
            Assert.InRange(spiker.Height, 0, Level.Depth);
            Assert.All(level.Spikes, spike =>
                Assert.True(spike.Height < Level.Depth));
        }

        Assert.True(reachedRetreat);
        Assert.Equal(SpikerState.ReturnedToReserve, spiker.State);
        Assert.Contains(level.Spikes, spike =>
            spike.EdgeIndex == spiker.EdgeIndex &&
            spike.Height > level20.StartingSpikeHeight &&
            spike.Height < Level.Depth);
    }

    [Fact]
    public void PulsarUsesTheVerifiedThresholdAndDoesNotFireInMediumMode()
    {
        LevelConfiguration level20 = LevelConfiguration.Level20Production;
        float threshold = Level20WaveSelection.MapPulsarThresholdToHostHeight(
            Level20WaveSelection.PulsarFlipRateRaw, level20.Depth);

        Assert.Equal(392.92035f, threshold, 3);
        Assert.Equal(threshold, level20.PulsarMovement.ThresholdHeight);
        Assert.Equal(1f, level20.PulsarMovement.FixedSpeed);
        Assert.False(Level20WaveSelection.MediumPulsarFiringEnabled);
    }

    [Fact]
    public void PresentationResolvesThroughCanonicalLevelFourDefinition()
    {
        Assert.Same(LevelConfiguration.Level4Candidate.Definition,
            LevelConfiguration.Level20Production.Definition);
        Assert.Equal(3, RomTubeMappingCatalog.ResolveShapeRow(20));
        Assert.Equal(1, RomPaletteCatalog.PaletteIndexForDisplayedLevel(20));
        Assert.Equal(
            AtariPresentationCalibration.ForDisplayedLevel(4),
            AtariPresentationCalibration.ForDisplayedLevel(20));
    }
}
