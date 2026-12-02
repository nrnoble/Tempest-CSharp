using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class Level23ProductionTests
{
    [Fact]
    public void ProductionIdentityReusesLevelSevenShapeAndCycleOnePalette()
    {
        LevelConfiguration level23 = LevelConfiguration.Level23Production;

        Assert.Same(level23, LevelProgression.GetProductionLevel(23));
        Assert.Same(level23, LevelProgression.GetDirectStartLevel(23));
        Assert.Same(level23,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level22Production));
        Assert.Same(LevelConfiguration.Level24Production,
            LevelProgression.GetNextProductionLevel(level23));
        Assert.Same(LevelConfiguration.Level27Production,
            LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level7Production.Definition, level23.Definition);
        Assert.Equal((22, 23, 23, 6, 1, 6, 1),
            (level23.ProgressionIndex, level23.DisplayedLevel,
             level23.EffectiveGameplayParameterLevel, level23.BoardIndex,
             level23.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(23),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(23)));
        Assert.Equal(
            RomPresentationMetadataCatalog.ForDisplayedLevel(7).TubeTableIndex,
            RomPresentationMetadataCatalog.ForDisplayedLevel(23).TubeTableIndex);
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(7),
            AtariPresentationCalibration.ForDisplayedLevel(23));
    }

    [Fact]
    public void DirectStartupAndCommandLineAcceptLevelTwentyThreeAndLevelTwentyFourBoundary()
    {
        TempestGame game = new(startingProductionLevel: 23, startingLives: 9);

        Assert.Same(LevelConfiguration.Level23Production, game.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Equal(26, game.CurrentLevel.EnemySupply);
        Assert.Equal(16, game.Spikes.Count);
        Assert.Equal((4, 50, 4, 2, 50),
            (game.CurrentLevel.Configuration.InitialActiveEggCount,
             game.CurrentLevel.Configuration.ReserveReleaseIntervalTicks,
             game.CurrentLevel.Configuration.MaximumActiveEggs,
             game.CurrentLevel.Configuration.MaximumApproachingEggs,
             game.CurrentLevel.Configuration.HatchSelectionIntervalTicks));
        Assert.Equal(Enumerable.Range(0, 16),
            game.CurrentLevel.Configuration.SpawnLaneSequence);
        Assert.Equal(new[] { 1, -1 }, game.CurrentLevel.Configuration.EggDirectionSequence);
        Assert.Equal(0xD0, Level23WaveSelection.StartingSpikeHeightRaw);
        float startingSpikeHeight =
            (0xF0 - Level23WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f;
        Assert.All(game.Spikes, spike => Assert.Equal(startingSpikeHeight, spike.Height));
        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "23"], out int? startLevel, out _));
        Assert.Equal(23, startLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--level", "23"], out int? level, out _));
        Assert.Equal(23, level);
        Assert.Same(LevelConfiguration.Level24Production,
            LevelProgression.GetProductionLevel(24));
        Assert.Same(LevelConfiguration.Level25Production,
            LevelProgression.GetDirectStartLevel(25));
    }

    [Fact]
    public void NaturalLevelTwentyTwoExitInstallsLevelTwentyThreeAndFinishesApproach()
    {
        TempestGame game = new(startingProductionLevel: 22, startingLives: 5);

        Assert.True(game.NaturalProgressionEnabled);
        game.Spikes.Single(spike => spike.EdgeIndex == game.Player.EdgeIndex).Height = 0;
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();

        Assert.False(game.LevelComplete);
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level23Production, game.CurrentLevel.Configuration);
        Assert.Equal(22, game.CurrentApproach!.ExitedLevel);

        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();

        Assert.Same(LevelConfiguration.Level23Production, game.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Equal(26, game.CurrentLevel.EnemySupply);
    }

    [Fact]
    public void CompositionUsesVerifiedBoundsAndNeverSelectsOrdinaryFlippers()
    {
        Assert.Equal(26, Level23WaveSelection.OrdinaryEnemySupply);
        Assert.Equal(7, Level23WaveSelection.MaximumPhysicalEnemySlots);
        Assert.Equal((0, 4, 1, 1, 1, 2, 2, 2, 1, 1),
            (Level23WaveSelection.MinimumFlippers,
             Level23WaveSelection.MaximumFlippers,
             Level23WaveSelection.MinimumTankers,
             Level23WaveSelection.MaximumTankers,
             Level23WaveSelection.MinimumSpikers,
             Level23WaveSelection.MaximumSpikers,
             Level23WaveSelection.MinimumPulsars,
             Level23WaveSelection.MaximumPulsars,
             Level23WaveSelection.MinimumFuseballs,
             Level23WaveSelection.MaximumFuseballs));
        Assert.False(LevelConfiguration.Level23Production.AllowsOrdinaryFlipperSelection);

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
                 admission < Level23WaveSelection.MaximumPhysicalEnemySlots;
                 admission++)
            {
                Level3OriginalType? selected = Level23WaveSelection.SelectOriginalType(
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
                        Assert.Fail("Level 23 ordinary Flippers are ineligible.");
                        break;
                    default:
                        Assert.Fail($"Unexpected Level 23 species: {selected}.");
                        break;
                }
            }

            Assert.Equal(1, tankers);
            Assert.InRange(spikers, 1, 2);
            Assert.Equal(2, pulsars);
            Assert.Equal(1, fuseballs);
            Assert.InRange(occupiedUnits, 6, Level23WaveSelection.MaximumPhysicalEnemySlots);
        }
    }

    [Fact]
    public void ProductionWaveHatchesTheRequiredSpeciesThroughTheSharedLedger()
    {
        TempestGame game = new(startingProductionLevel: 23, startingLives: 1000,
            random: new Random(23));
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger
            ?? throw new InvalidOperationException("Level 23 must use the production identity ledger.");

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

        Assert.True(RequiredSpeciesSelected(), "The Level 23 production selector did not satisfy its minimum species.");
        Assert.Equal(1, CountOriginalType(Level3OriginalType.Tanker));
        Assert.InRange(CountOriginalType(Level3OriginalType.Spiker), 1, 2);
        Assert.Equal(2, CountOriginalType(Level3OriginalType.Pulsar));
        Assert.Equal(1, CountOriginalType(Level3OriginalType.Fuseball));
        Assert.Equal(0, CountOriginalType(Level3OriginalType.Flipper));
        int physicalSlots = Enumerable.Range(0, ledger.OriginalCount)
            .Count(id => ledger.GetOriginalType(id) != Level3OriginalType.Unselected) +
            CountOriginalType(Level3OriginalType.Tanker);
        Assert.InRange(physicalSlots, 6, Level23WaveSelection.MaximumPhysicalEnemySlots);
        Assert.Equal(Tanker.CarriedFlipperCount, ledger.CargoCount);
        Assert.DoesNotContain(game.Flippers, flipper => !flipper.IsTankerCargo);
    }

    [Fact]
    public void MovementCargoAndFiringUseExistingProjectTranslations()
    {
        LevelConfiguration level23 = LevelConfiguration.Level23Production;
        Tanker tanker = new(0, 5, climbSpeed: Level23WaveSelection.MediumFlipperTankerSpeed);

        Assert.Equal(0x24, Level23WaveSelection.FlipperMovementProgram);
        Assert.Equal(BelowRimFlipperProgram.Existing, level23.BelowRimFlipperProgram);
        Assert.Equal(TankerCargoMovementProgram.Existing,
            tanker.GetCargoMovementProgram(level23, TankerReleaseKind.Natural));
        Assert.Equal(0x9D, Level23WaveSelection.FlipperSpeedRaw);
        Assert.Equal(3.09375f, level23.Flipper.ClimbSpeed);
        Assert.Equal(3.09375f, Level23WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(0x01, Level23WaveSelection.TankerCargoType);
        Assert.Equal(Tanker.CarriedFlipperCount, 2);
        Assert.Equal(20, level23.FlipperShotHoldoffTicks);
        Assert.Equal(3, level23.MaximumActiveEnemyShots);
        Assert.Equal(0x14, Level23WaveSelection.ShotHoldoffRaw);
        Assert.Equal(0x02, Level23WaveSelection.DefaultEnemyShotLastSlotIndex);
        Assert.Equal(3f, Level23WaveSelection.MediumEnemyShotSpeed);
        Assert.Equal(0xC0, Level23WaveSelection.EnemyShotSpeedRaw);
    }

    [Fact]
    public void SpikerPulsarAndFuseballUseVerifiedLevelTwentyThreeInputs()
    {
        LevelConfiguration level23 = LevelConfiguration.Level23Production;
        Level level = new(level23);
        Spiker spiker = new(0, Level23WaveSelection.MediumSpikerSpeed, originalSlotId: 0);
        float spikerSpeed = ActiveSpikerSpeedResolver.Resolve(
            eligible: true,
            Level23WaveSelection.SpikerSpeedRaw,
            Level23WaveSelection.MediumSpikerSpeed);

        Assert.Equal(1.5f, spikerSpeed);
        Assert.Equal(0xD0, Level23WaveSelection.SpikerSpeedRaw);
        Assert.Equal(0xD0, Level23WaveSelection.StartingSpikeHeightRaw);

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

        Assert.Equal(
            Level23WaveSelection.MapPulsarThresholdToHostHeight(
                Level23WaveSelection.PulsarThresholdRaw, level23.Depth),
            level23.PulsarMovement.ThresholdHeight);
        Assert.Equal(1f, level23.PulsarMovement.FixedSpeed);
        Assert.Equal(3.09375f, level23.PulsarMovement.DeepSideTowardRimSpeed);
        Assert.False(Level23WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(0x04, Level23WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x14, Level23WaveSelection.PulsarFlipRateRaw);
        Assert.Equal(0x00, Level23WaveSelection.FuseballMovementFlagRaw);
        Assert.Equal(0xC0, Level23WaveSelection.FuseballMovementProbabilityRaw);
    }
}
