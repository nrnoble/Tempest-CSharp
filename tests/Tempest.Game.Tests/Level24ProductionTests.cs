using Tempest.Game;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level24ProductionTests
{
    [Fact]
    public void ProductionIdentityReusesLevelEightShapeAndCycleOnePalette()
    {
        LevelConfiguration level24 = LevelConfiguration.Level24Production;

        Assert.Same(level24, LevelProgression.GetProductionLevel(24));
        Assert.Same(level24, LevelProgression.GetDirectStartLevel(24));
        Assert.Same(level24,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level23Production));
        Assert.Same(LevelConfiguration.Level25Production,
            LevelProgression.GetNextProductionLevel(level24));
        Assert.Same(LevelConfiguration.Level33Production, LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level8Production.Definition, level24.Definition);
        Assert.Equal((23, 24, 24, 7, 1, 7, 1),
            (level24.ProgressionIndex, level24.DisplayedLevel,
             level24.EffectiveGameplayParameterLevel, level24.BoardIndex,
             level24.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(24),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(24)));
        Assert.Equal(
            RomPresentationMetadataCatalog.ForDisplayedLevel(8).TubeTableIndex,
            RomPresentationMetadataCatalog.ForDisplayedLevel(24).TubeTableIndex);
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(8),
            AtariPresentationCalibration.ForDisplayedLevel(24));
    }

    [Fact]
    public void DirectStartupAndNaturalProgressionSupportTwentyFourTerminal()
    {
        TempestGame direct = new(startingProductionLevel: 24, startingLives: 9);
        Assert.Same(LevelConfiguration.Level24Production, direct.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, direct.State);
        Assert.Equal(27, direct.CurrentLevel.EnemySupply);
        float startingSpikeHeight =
            (0xF0 - Level24WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f;
        Assert.All(direct.Spikes, spike => Assert.Equal(startingSpikeHeight, spike.Height));

        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "24"], out int? startLevel, out _));
        Assert.Equal(24, startLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--level", "24"], out int? level, out _));
        Assert.Equal(24, level);
        Assert.Same(LevelConfiguration.Level25Production,
            LevelProgression.GetDirectStartLevel(25));
        Assert.Same(LevelConfiguration.Level25Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level24Production));

        TempestGame game = new(startingProductionLevel: 23, startingLives: 5);
        game.Spikes.Single(spike => spike.EdgeIndex == game.Player.EdgeIndex).Height = 0;
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level24Production, game.CurrentLevel.Configuration);
        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(LevelConfiguration.Level24Production, game.CurrentLevel.Configuration);
        Assert.Equal(27, game.CurrentLevel.EnemySupply);
    }

    [Fact]
    public void CompositionAndTankerCargoUseVerifiedLevelTwentyFourBounds()
    {
        Assert.Equal(27, Level24WaveSelection.OrdinaryEnemySupply);
        Assert.Equal(7, Level24WaveSelection.MaximumPhysicalEnemySlots);
        Assert.Equal((0, 5, 1, 1, 1, 2, 2, 2, 1, 1),
            (Level24WaveSelection.MinimumFlippers,
             Level24WaveSelection.MaximumFlippers,
             Level24WaveSelection.MinimumTankers,
             Level24WaveSelection.MaximumTankers,
             Level24WaveSelection.MinimumSpikers,
             Level24WaveSelection.MaximumSpikers,
             Level24WaveSelection.MinimumPulsars,
             Level24WaveSelection.MaximumPulsars,
             Level24WaveSelection.MinimumFuseballs,
             Level24WaveSelection.MaximumFuseballs));
        Assert.False(LevelConfiguration.Level24Production.AllowsOrdinaryFlipperSelection);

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
                 admission < Level24WaveSelection.MaximumPhysicalEnemySlots;
                 admission++)
            {
                Level3OriginalType? selected = Level24WaveSelection.SelectOriginalType(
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
                        Assert.Fail("Level 24 ordinary Flippers are ineligible.");
                        break;
                    default:
                        Assert.Fail($"Unexpected Level 24 species: {selected}.");
                        break;
                }
            }

            Assert.Equal(1, tankers);
            Assert.InRange(spikers, 1, 2);
            Assert.Equal(2, pulsars);
            Assert.Equal(1, fuseballs);
            Assert.InRange(occupiedUnits, 6, Level24WaveSelection.MaximumPhysicalEnemySlots);
        }
    }

    [Fact]
    public void ProductionWaveHatchesRequiredSpeciesThroughSharedLedger()
    {
        TempestGame game = new(startingProductionLevel: 24, startingLives: 1000,
            random: new Random(24));
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger
            ?? throw new InvalidOperationException("Level 24 must use the production identity ledger.");

        int CountOriginalType(Level3OriginalType type) =>
            Enumerable.Range(0, ledger.OriginalCount)
                .Count(id => ledger.GetOriginalType(id) == type);

        bool RequiredSpeciesSelected() =>
            CountOriginalType(Level3OriginalType.Tanker) >= 1 &&
            CountOriginalType(Level3OriginalType.Spiker) >= 1 &&
            CountOriginalType(Level3OriginalType.Pulsar) >= 2 &&
            CountOriginalType(Level3OriginalType.Fuseball) >= 1;

        for (int tick = 0; tick < 5000 && !RequiredSpeciesSelected(); tick++)
            game.RunOneStep();

        Assert.True(RequiredSpeciesSelected(),
            "The Level 24 production selector did not satisfy its minimum species.");
        Assert.Equal(1, CountOriginalType(Level3OriginalType.Tanker));
        Assert.InRange(CountOriginalType(Level3OriginalType.Spiker), 1, 2);
        Assert.Equal(2, CountOriginalType(Level3OriginalType.Pulsar));
        Assert.Equal(1, CountOriginalType(Level3OriginalType.Fuseball));
        Assert.Equal(0, CountOriginalType(Level3OriginalType.Flipper));
        Assert.Equal(Tanker.CarriedFlipperCount, ledger.CargoCount);
        Assert.DoesNotContain(game.Flippers, flipper => !flipper.IsTankerCargo);
    }

    [Fact]
    public void MovementSpikesAndFiringUseLevelTwentyFourValues()
    {
        LevelConfiguration level24 = LevelConfiguration.Level24Production;
        Tanker tanker = new(0, 5, climbSpeed: Level24WaveSelection.MediumFlipperTankerSpeed);

        Assert.Equal(0x19, Level24WaveSelection.FlipperMovementProgram);
        Assert.Equal(BelowRimFlipperProgram.Level8ConstantFlip,
            level24.BelowRimFlipperProgram);
        Assert.Equal(TankerCargoMovementProgram.Existing,
            tanker.GetCargoMovementProgram(level24, TankerReleaseKind.Natural));
        Assert.Equal(0x9A, Level24WaveSelection.FlipperSpeedRaw);
        Assert.Equal(3.1875f, level24.Flipper.ClimbSpeed);
        Assert.Equal(0x01, Level24WaveSelection.TankerCargoType);
        Assert.Equal(2, Tanker.CarriedFlipperCount);
        Assert.Equal(20, level24.FlipperShotHoldoffTicks);
        Assert.Equal(3, level24.MaximumActiveEnemyShots);
        Assert.Equal(0xC0, Level24WaveSelection.EnemyShotSpeedRaw);
        Assert.Equal(3f, Level24WaveSelection.MediumEnemyShotSpeed);

        Assert.Equal(0xC8, Level24WaveSelection.StartingSpikeHeightRaw);
        float startingSpikeHeight =
            (0xF0 - Level24WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f;
        Assert.Equal(startingSpikeHeight, level24.StartingSpikeHeight);

        Spiker spiker = new(0, Level24WaveSelection.MediumSpikerSpeed, originalSlotId: 0);
        Level level = new(level24);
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

        Assert.Equal(1.375f, Level24WaveSelection.FixedPulsarMovementSpeed);
        Assert.Equal(0xA0, Level24WaveSelection.PulsarThresholdRaw);
        Assert.Equal(0x04, Level24WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x28, Level24WaveSelection.PulsarFlipRateRaw);
        Assert.False(Level24WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(0x40, Level24WaveSelection.FuseballMovementFlagRaw);
        Assert.Equal(0xC0, Level24WaveSelection.FuseballMovementProbabilityRaw);
    }
}
