using Tempest.Game;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class Level21ProductionTests
{
    [Fact]
    public void ProductionIdentityReusesShapeFiveAndCycleOnePalette()
    {
        LevelConfiguration level21 = LevelConfiguration.Level21Production;

        Assert.Same(level21, LevelProgression.GetProductionLevel(21));
        Assert.Same(level21, LevelProgression.GetDirectStartLevel(21));
        Assert.Same(level21,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level20Production));
        Assert.Same(LevelConfiguration.Level22Production,
            LevelProgression.GetNextProductionLevel(level21));
        Assert.Same(LevelConfiguration.Level23Production,
            LevelProgression.GetProductionLevel(23));
        Assert.Same(LevelConfiguration.Level35Production,
            LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level5Production.Definition, level21.Definition);
        Assert.Equal((20, 21, 21, 4, 1, 4, 1),
            (level21.ProgressionIndex, level21.DisplayedLevel,
             level21.EffectiveGameplayParameterLevel, level21.BoardIndex,
             level21.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(21),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(21)));
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(5),
            AtariPresentationCalibration.ForDisplayedLevel(21));
    }

    [Fact]
    public void DirectStartupUsesTheSupportedProductionBoundary()
    {
        TempestGame level21 = new(startingProductionLevel: 21, startingLives: 9);

        Assert.Same(LevelConfiguration.Level21Production,
            level21.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, level21.State);
        Assert.Equal(24, level21.CurrentLevel.EnemySupply);
        Assert.Equal(16, level21.Spikes.Count);
        Assert.Throws<ArgumentOutOfRangeException>(
            () =>             new TempestGame(startingProductionLevel: 36));
        Assert.Same(LevelConfiguration.Level22Production,
            LevelProgression.GetDirectStartLevel(22));
    }

    [Fact]
    public void MediumCompositionAndIdentityBoundsMatchTheVerifiedEnvelope()
    {
        Assert.Equal(24, Level21WaveSelection.OrdinaryEnemySupply);
        Assert.Equal(7, Level21WaveSelection.MaximumPhysicalEnemySlots);
        Assert.Equal((0, 4, 1, 1, 1, 2, 2, 3, 0, 0),
            (Level21WaveSelection.MinimumFlippers,
             Level21WaveSelection.MaximumFlippers,
             Level21WaveSelection.MinimumTankers,
             Level21WaveSelection.MaximumTankers,
             Level21WaveSelection.MinimumSpikers,
             Level21WaveSelection.MaximumSpikers,
             Level21WaveSelection.MinimumPulsars,
             Level21WaveSelection.MaximumPulsars,
             Level21WaveSelection.MinimumFuseballs,
             Level21WaveSelection.MaximumFuseballs));
        Assert.False(Level21WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(Tanker.CarriedFlipperCount, 2);
        Assert.Equal(0xD8, Level21WaveSelection.StartingSpikeHeightRaw);
        Assert.Equal((0xF0 - Level21WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f,
            LevelConfiguration.Level21Production.StartingSpikeHeight);
    }

    [Fact]
    public void SelectorRequiresMixedFixedAndVariableSpeciesAndNoFuseballs()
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
                 admission < Level21WaveSelection.MaximumPhysicalEnemySlots;
                 admission++)
            {
                Level3OriginalType? selected = Level21WaveSelection.SelectOriginalType(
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
                        flipperUnitsIncludingCargo++;
                        occupiedUnits++;
                        break;
                    case Level3OriginalType.Fuseball:
                        Assert.Fail("Level 21 Fuseballs are ineligible.");
                        break;
                    default:
                        Assert.Fail($"Unexpected Level 21 species: {selected}.");
                        break;
                }
            }

            Assert.Equal(1, tankers);
            Assert.InRange(spikers, 1, 2);
            Assert.InRange(pulsars, 2, 3);
        }
    }

    [Fact]
    public void MovementCargoAndFiringParametersUseExistingArchitecture()
    {
        LevelConfiguration level21 = LevelConfiguration.Level21Production;
        Tanker tanker = new(0, 5, climbSpeed: Level21WaveSelection.MediumFlipperTankerSpeed);

        Assert.Equal(0x53, Level21WaveSelection.FlipperMovementProgram);
        Assert.Equal(BelowRimFlipperProgram.Level5SpikeSensitive,
            level21.BelowRimFlipperProgram);
        Assert.Equal(TankerCargoMovementProgram.Existing,
            tanker.GetCargoMovementProgram(level21, TankerReleaseKind.Natural));
        Assert.Equal(0x94, Level21WaveSelection.FlipperSpeedRaw);
        Assert.Equal(3.375f, Level21WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(20, level21.FlipperShotHoldoffTicks);
        Assert.Equal(3, level21.MaximumActiveEnemyShots);
        Assert.Equal(0x14, Level21WaveSelection.ShotHoldoffRaw);
        Assert.Equal(0x02, Level21WaveSelection.DefaultEnemyShotLastSlotIndex);
        Assert.Equal(3f, Level21WaveSelection.MediumEnemyShotSpeed);
    }

    [Fact]
    public void SpikerAndPulsarUseVerifiedContracts()
    {
        LevelConfiguration level21 = LevelConfiguration.Level21Production;
        Level level = new(level21);
        Spiker spiker = new(0, Level21WaveSelection.MediumSpikerSpeed, originalSlotId: 0);
        float spikerSpeed = ActiveSpikerSpeedResolver.Resolve(
            eligible: true,
            Level21WaveSelection.SpikerSpeedRaw,
            Level21WaveSelection.MediumSpikerSpeed);

        Assert.Equal(1.5f, spikerSpeed);
        Assert.Equal(0xD0, Level21WaveSelection.SpikerSpeedRaw);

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

        float threshold = Level21WaveSelection.MapPulsarThresholdToHostHeight(
            Level21WaveSelection.PulsarThresholdRaw, level21.Depth);
        Assert.Equal(threshold, level21.PulsarMovement.ThresholdHeight);
        Assert.Equal(1f, level21.PulsarMovement.FixedSpeed);
        Assert.Equal(3.375f, level21.PulsarMovement.DeepSideTowardRimSpeed);
        Assert.False(Level21WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(0x04, Level21WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x14, Level21WaveSelection.PulsarFlipRateRaw);
    }
}
