using System.Reflection;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level26ProductionTests
{
    private const double FixtureFiringOpportunityHz = 0.001;

    [Fact]
    public void ProductionIdentityUsesLevelTenPresentationAndCycleOnePalette()
    {
        LevelConfiguration level26 = LevelConfiguration.Level26Production;

        Assert.Same(level26, LevelProgression.GetProductionLevel(26));
        Assert.Same(level26, LevelProgression.GetDirectStartLevel(26));
        Assert.Same(level26,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level25Production));
        Assert.Same(LevelConfiguration.Level27Production,
            LevelProgression.GetNextProductionLevel(level26));
        Assert.Same(LevelConfiguration.Level99Production,
            LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level10Production.Definition, level26.Definition);
        Assert.Equal((25, 26, 26, 9, 1, 9, 1),
            (level26.ProgressionIndex, level26.DisplayedLevel,
             level26.EffectiveGameplayParameterLevel, level26.BoardIndex,
             level26.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(26),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(26)));
        Assert.Equal(
            RomPresentationMetadataCatalog.ForDisplayedLevel(10).TubeTableIndex,
            RomPresentationMetadataCatalog.ForDisplayedLevel(26).TubeTableIndex);
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(10),
            AtariPresentationCalibration.ForDisplayedLevel(26));
    }

    [Fact]
    public void DirectStartupProgressionAndTerminalBoundaryAreConfigured()
    {
        TempestGame direct = new(startingProductionLevel: 26, startingLives: 9);
        Assert.Same(LevelConfiguration.Level26Production, direct.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, direct.State);
        Assert.Equal(29, direct.CurrentLevel.EnemySupply);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "26"], out int? startLevel, out _));
        Assert.Equal(26, startLevel);
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new TempestGame(startingProductionLevel: 100));

        TempestGame game = new(startingProductionLevel: 25, startingLives: 5);
        game.Spikes.Single(spike => spike.EdgeIndex == game.Player.EdgeIndex).Height = 0;
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level26Production, game.CurrentLevel.Configuration);
        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(LevelConfiguration.Level26Production, game.CurrentLevel.Configuration);
        Assert.Equal(29, game.CurrentLevel.EnemySupply);
    }

    [Fact]
    public void CompositionMovementCargoAndFiringUseLevel26Values()
    {
        LevelConfiguration level26 = LevelConfiguration.Level26Production;

        Assert.Equal(29, Level26WaveSelection.OrdinaryEnemySupply);
        Assert.Equal((0, 5, 1, 1, 1, 1, 2, 2, 0, 0),
            (Level26WaveSelection.MinimumFlippers,
             Level26WaveSelection.MaximumFlippers,
             Level26WaveSelection.MinimumTankers,
             Level26WaveSelection.MaximumTankers,
             Level26WaveSelection.MinimumSpikers,
             Level26WaveSelection.MaximumSpikers,
             Level26WaveSelection.MinimumPulsars,
             Level26WaveSelection.MaximumPulsars,
             Level26WaveSelection.MinimumFuseballs,
             Level26WaveSelection.MaximumFuseballs));
        Assert.False(level26.AllowsOrdinaryFlipperSelection);
        Assert.Equal(BelowRimFlipperProgram.PlayerRelativeFlipAwayFourAdvance,
            level26.BelowRimFlipperProgram);
        Assert.True(level26.UsesGenericRomDeathReconstruction);
        Assert.Equal(0x87, Level26WaveSelection.FlipperMovementProgram);

        Tanker tanker = new(0, 5,
            climbSpeed: Level26WaveSelection.MediumFlipperTankerSpeed);
        foreach (TankerReleaseKind releaseKind in Enum.GetValues<TankerReleaseKind>())
            Assert.Equal(
                TankerCargoMovementProgram.PlayerRelativeFlipAwayFourAdvance,
                tanker.GetCargoMovementProgram(level26, releaseKind));
        Assert.Equal(3.09375f, level26.Flipper.ClimbSpeed);
        Assert.Equal(0x01, Level26WaveSelection.TankerCargoType);
        Assert.Equal(Tanker.CarriedFlipperCount, 2);

        Assert.Equal(20, level26.FlipperShotHoldoffTicks);
        Assert.Equal(3, level26.MaximumActiveEnemyShots);
        Assert.Equal(3f, Level26WaveSelection.MediumEnemyShotSpeed);
        Assert.Equal(1.375f, Level26WaveSelection.FixedPulsarMovementSpeed);
        Assert.Equal(0xA0, Level26WaveSelection.PulsarThresholdRaw);
        Assert.Equal(0x04, Level26WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x28, Level26WaveSelection.PulsarFlipRateRaw);
        Assert.False(Level26WaveSelection.MediumPulsarFiringEnabled);

        float startingSpikeHeight =
            (0xF0 - Level26WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f;
        Assert.Equal(startingSpikeHeight, level26.StartingSpikeHeight);
    }

    [Fact]
    public void PlayerRelative87IsDeterministicAtInteriorAndOpenEndpoints()
    {
        Level level = new(LevelConfiguration.Level26Production);
        int randomCalls = 0;
        Func<int, int, int> forbiddenRandom = (_, _) =>
        {
            randomCalls++;
            return 1;
        };

        Flipper interior = new(7, 20);
        interior.Update(level, 2, forbiddenRandom);
        Assert.Equal(-1, interior.Direction);
        Assert.True(interior.UsesPlayerRelative87Program);

        Flipper sameLane = new(7, 20);
        sameLane.Update(level, 7, forbiddenRandom);
        Assert.Equal(-1, sameLane.Direction);

        Flipper left = new(0, 20);
        left.Update(level, 7, forbiddenRandom);
        Assert.Equal(-1, left.Direction);
        Assert.InRange(left.DestinationEdge, 0, 14);

        Flipper right = new(14, 20);
        right.Update(level, 7, forbiddenRandom);
        Assert.Equal(1, right.Direction);
        Assert.InRange(right.DestinationEdge, 0, 14);
        Assert.Equal(0, randomCalls);
    }

    [Fact]
    public void PlayerRelative87PerformsExactlyFourPostFlipAdvances()
    {
        Level level = new(LevelConfiguration.Level26Production);
        Flipper flipper = new(7, 20);

        flipper.Update(level, 2);
        Assert.True(flipper.UsesPlayerRelative87Program);

        bool reachedFourAdvance = false;
        for (int tick = 0; tick < 100; tick++)
        {
            flipper.Update(level, 2);
            if (flipper.ProgrammedRouteStep ==
                ProgrammedFlipperRouteStep.PlayerRelative87FourAdvance)
            {
                reachedFourAdvance = true;
                break;
            }
        }
        Assert.True(reachedFourAdvance,
            $"$87 route did not reach four-advance: {flipper.ProgrammedRouteStep}; " +
            $"turn={flipper.TurnAngle}; total={flipper.TotalTurnAngle}; edge={flipper.EdgeIndex}");

        for (int tick = 1; tick <= 4; tick++)
        {
            flipper.Update(level, 2);
            if (tick < 4)
                Assert.Equal(tick, flipper.PlayerRelative87FourAdvanceCount);
        }
        Assert.Equal(0, flipper.PlayerRelative87FourAdvanceCount);
        Assert.Equal(ProgrammedFlipperRouteStep.PlayerRelative87Start,
            flipper.ProgrammedRouteStep);
    }

    [Fact]
    public void Level26OrdinaryFlipperAdmissionIsDisabled()
    {
        LevelConfiguration level26 = LevelConfiguration.Level26Production;
        Assert.False(level26.AllowsOrdinaryFlipperSelection);
        Assert.False(Level26WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Flipper, activeEnemyUnits: 0));
        Assert.Null(
            Level26WaveSelection.SelectOriginalType(
                (_, _) => throw new InvalidOperationException(
                    "No Level 26 original type should be admitted after all eligible maxima."),
                activeTankers: 1,
                activeSpikers: 1,
                activePulsars: 2,
                activeEnemyUnits: 4,
                activeFlipperUnitsIncludingLatentCargo: 0));
    }

    [Fact]
    public void ProductionTankerCargoRepeats87CyclesAndReentersWithCargoIdentity()
    {
        TempestGame game = new(
            startingProductionLevel: 26,
            random: new MiddleRandom(),
            startingLives: 99);
        Level level = game.CurrentLevel;
        Level3WaveLedger ledger = level.Level3Ledger!;
        int originalSupply = ledger.OriginalCount;
        List<Egg> eggs = GetPrivateList<Egg>(level, "eggs");
        Egg tankerEgg = eggs
            .OrderBy(egg => Math.Abs(egg.EdgeIndex - 7))
            .First();

        Tanker tanker = Assert.IsType<Tanker>(
            InvokePrivate(game, "CreateLevel3MixedEnemy", tankerEgg));
        eggs.Remove(tankerEgg);
        InvokePrivate(game, "AddHatchedEnemy", tanker);
        Assert.Equal(Level3OriginalType.Tanker,
            ledger.GetOriginalType(tanker.OriginalSlotId));
        Assert.Equal(Tanker.CarriedFlipperCount,
            ledger.GetCargoIdsForOriginal(tanker.OriginalSlotId).Count);
        Assert.Equal(new[] { 0, 1 }, ledger.GetCargoIdsForOriginal(tanker.OriginalSlotId)
            .Select(ledger.GetCargoOrdinal));

        while (tanker.Height < 200)
            tanker.UpdateForDevelopment();

        GetPrivateList<Tanker>(game, "tankers").Remove(tanker);
        GetPrivateList<object>(game, "developmentCollisionOrder").Remove(tanker);
        InvokePrivate(game, "ReleaseTankerCargo", tanker, TankerReleaseKind.Natural);

        int[] cargoIds = ledger.GetCargoIdsForOriginal(tanker.OriginalSlotId).ToArray();
        Flipper[] cargoFlippers = game.Flippers
            .OrderBy(flipper => flipper.CargoUnitId)
            .ToArray();
        Assert.Equal(Tanker.CarriedFlipperCount, cargoFlippers.Length);
        Assert.Equal(cargoIds, cargoFlippers.Select(flipper => flipper.CargoUnitId));
        Assert.All(cargoFlippers, cargo =>
        {
            Assert.True(cargo.IsTankerCargo);
            Assert.Equal(-1, cargo.OriginalSlotId);
            Assert.Equal(TankerCargoMovementProgram.PlayerRelativeFlipAwayFourAdvance,
                cargo.CargoMovementProgram);
            Assert.True(cargo.UsesPlayerRelative87Program);
            ledger.ValidateCargoOwner(cargo.CargoUnitId, tanker.OriginalSlotId);
            Assert.Equal(Level3CargoState.Active,
                ledger.GetCargoState(cargo.CargoUnitId));
        });
        Assert.All(Enumerable.Range(0, ledger.OriginalCount), originalId =>
            Assert.NotEqual(Level3OriginalType.Flipper, ledger.GetOriginalType(originalId)));
        Assert.Empty(game.Tankers);
        Assert.Empty(game.Fuseballs);
        InvokePrivate(game, "ValidateLevel3WaveRepresentation");

        Flipper flipper = cargoFlippers[0];
        Assert.InRange(flipper.EdgeIndex, 2, 11);
        int firstPlayerLane = flipper.EdgeIndex < 7 ? 14 : 0;
        game.Player.ResetPosition(firstPlayerLane, 0.5f);
        int firstAwayDirection = flipper.EdgeIndex < firstPlayerLane ? 1 : -1;
        bool firstFlipStarted = false;
        bool reachedFirstFourAdvance = false;
        int firstFlipSource = flipper.EdgeIndex;
        int firstFlipDestination = -1;
        for (int tick = 0; tick < 100 && !reachedFirstFourAdvance; tick++)
        {
            game.RunOneStep();
            Assert.All(game.Flippers, activeCargo => Assert.True(activeCargo.IsTankerCargo));
            Assert.Empty(game.Fuseballs);
            if (flipper.ProgrammedRouteStep ==
                ProgrammedFlipperRouteStep.PlayerRelative87Turning)
            {
                firstFlipStarted = true;
                firstFlipDestination = flipper.DestinationEdge;
                Assert.Equal(firstAwayDirection, flipper.Direction);
            }
            reachedFirstFourAdvance =
                flipper.ProgrammedRouteStep ==
                ProgrammedFlipperRouteStep.PlayerRelative87FourAdvance;
        }
        Assert.True(firstFlipStarted);
        Assert.True(reachedFirstFourAdvance);
        Assert.NotEqual(firstFlipSource, firstFlipDestination);
        Assert.Equal(firstFlipDestination, flipper.EdgeIndex);

        bool reachedSecondFourAdvance = false;
        float heightBeforeAdvances = flipper.Height;
        int secondPlayerLane = firstAwayDirection < 0 ? 14 : 0;
        int secondAwayDirection = flipper.EdgeIndex < secondPlayerLane ? 1 : -1;
        Assert.NotEqual(firstAwayDirection, secondAwayDirection);
        for (int advance = 1; advance <= 4; advance++)
        {
            if (advance == 4)
                game.Player.ResetPosition(secondPlayerLane, 0.5f);
            game.RunOneStep();
            Assert.All(game.Flippers, activeCargo => Assert.True(activeCargo.IsTankerCargo));
            Assert.Empty(game.Fuseballs);
            Assert.Equal(heightBeforeAdvances +
                Level26WaveSelection.MediumFlipperTankerSpeed * advance,
                flipper.Height, precision: 3);
            if (advance < 4)
                Assert.Equal(advance, flipper.PlayerRelative87FourAdvanceCount);
        }
        Assert.Equal(0, flipper.PlayerRelative87FourAdvanceCount);
        Assert.Equal(ProgrammedFlipperRouteStep.PlayerRelative87Start,
            flipper.ProgrammedRouteStep);
        Assert.Equal(secondAwayDirection, flipper.Direction);

        int secondFlipSource = flipper.EdgeIndex;
        game.RunOneStep();
        Assert.Equal(ProgrammedFlipperRouteStep.PlayerRelative87Turning,
            flipper.ProgrammedRouteStep);
        Assert.Equal(secondAwayDirection, flipper.Direction);
        Assert.NotEqual(secondFlipSource, flipper.DestinationEdge);
        for (int tick = 0; tick < 100 && !reachedSecondFourAdvance; tick++)
        {
            game.RunOneStep();
            reachedSecondFourAdvance =
                flipper.ProgrammedRouteStep ==
                ProgrammedFlipperRouteStep.PlayerRelative87FourAdvance;
        }
        Assert.True(reachedSecondFourAdvance);
        Assert.NotEqual(secondFlipSource, flipper.EdgeIndex);

        for (int advance = 1; advance <= 4; advance++)
            game.RunOneStep();
        Assert.Equal(ProgrammedFlipperRouteStep.PlayerRelative87Start,
            flipper.ProgrammedRouteStep);
        game.RunOneStep();
        Assert.Equal(ProgrammedFlipperRouteStep.PlayerRelative87Turning,
            flipper.ProgrammedRouteStep);
        Assert.True(flipper.UsesPlayerRelative87Program);

        for (int tick = 0; tick < 100 &&
             flipper.ProgrammedRouteStep != ProgrammedFlipperRouteStep.RimHandoff; tick++)
        {
            game.RunOneStep();
            Assert.All(game.Flippers, activeCargo => Assert.True(activeCargo.IsTankerCargo));
        }
        Assert.Equal(Level.Depth, flipper.Height);
        Assert.Equal(ProgrammedFlipperRouteStep.RimHandoff,
            flipper.ProgrammedRouteStep);
        Assert.True(flipper.IsTankerCargo);

        InvokePrivate(game, "KillPlayer");
        for (int tick = 0; tick < TempestGame.PlayerDeathTicks; tick++)
            game.RunOneStep();
        Assert.Empty(game.Flippers);
        Assert.Equal(originalSupply + cargoIds.Length, ledger.OriginalCount);
        Assert.All(cargoIds, cargoId =>
            Assert.Equal(Level3CargoState.Reconstructed, ledger.GetCargoState(cargoId)));
        Assert.Empty(ledger.UnresolvedCargoIds);
        Assert.Empty(ledger.CargoIdsInReentryReserve());
        Assert.DoesNotContain(game.Eggs, egg => egg.CargoUnitId >= 0);
        Assert.All(Enumerable.Range(originalSupply, cargoIds.Length), id =>
        {
            Assert.Equal(Level3OriginalType.Unselected, ledger.GetOriginalType(id));
            Assert.Equal(Level3OriginalState.Reserve, ledger.GetOriginalState(id));
        });
        Assert.DoesNotContain(ledger.UnresolvedOriginalIds,
            id => ledger.GetOriginalType(id) == Level3OriginalType.Flipper);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReleasedCargoReconstructsAsGenericObligationsAfterProductionPlayerDeath(
        bool resolveOneCargoBeforeDeath)
    {
        ReentryRandom random = new();
        TempestGame game = new(startingProductionLevel: 26,
            random: random, startingLives: 99,
            enemyFiringOpportunityHz: FixtureFiringOpportunityHz);
        Level level = game.CurrentLevel;
        Level3WaveLedger ledger = level.Level3Ledger!;
        List<Egg> eggs = GetPrivateList<Egg>(level, "eggs");
        Egg tankerEgg = eggs.First();
        Tanker tanker = Assert.IsType<Tanker>(
            InvokePrivate(game, "CreateLevel3MixedEnemy", tankerEgg));
        eggs.Remove(tankerEgg);
        InvokePrivate(game, "AddHatchedEnemy", tanker);
        int ownerId = tanker.OriginalSlotId;
        int[] cargoIds = ledger.GetCargoIdsForOriginal(ownerId).ToArray();
        for (int tick = 0; tick < 1000 && game.Tankers.Contains(tanker); tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Equal(Level3OriginalState.Escaped, ledger.GetOriginalState(ownerId));
        Assert.Equal(2, game.Flippers.Count);
        Assert.All(cargoIds, id => Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(id)));

        if (resolveOneCargoBeforeDeath)
        {
            Flipper resolved = game.Flippers.Single(flipper => flipper.CargoUnitId == cargoIds[0]);
            ledger.MarkCargoDestroyed(resolved.CargoUnitId);
            GetPrivateList<Flipper>(game, "flippers").Remove(resolved);
            GetPrivateList<object>(game, "developmentCollisionOrder").Remove(resolved);
        }

        int[] unresolvedCargoIds = cargoIds
            .Where(id => ledger.UnresolvedCargoIds.Contains(id))
            .ToArray();
        int originalCountBeforeDeath = ledger.OriginalCount;
        int totalIdentityCountBeforeDeath = ledger.TotalIdentityCount;
        int unresolvedCountBeforeDeath =
            ledger.UnresolvedOriginalIds.Count + ledger.UnresolvedCargoIds.Count;

        Flipper lethal = game.Flippers[0];
        for (int tick = 0; tick < 2000 && !lethal.CompletedIntoPlayer; tick++)
        {
            if (lethal.State == FlipperState.Flipping)
                game.Player.Move(lethal.DestinationEdge - game.Player.EdgeIndex,
                    level.PlayableLaneCount);
            lethal.Update(level, game.Player.EdgeIndex, (_, _) => 0);
        }
        Assert.True(lethal.CompletedIntoPlayer);
        game.RunOneStep();
        Assert.Equal(LevelState.PlayerDying, game.State);
        random.AccelerateHatching = true;
        for (int tick = 0; tick < TempestGame.PlayerDeathTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Equal(originalCountBeforeDeath + unresolvedCargoIds.Length, ledger.OriginalCount);
        Assert.Equal(totalIdentityCountBeforeDeath + unresolvedCargoIds.Length,
            ledger.TotalIdentityCount);
        Assert.Equal(unresolvedCountBeforeDeath,
            ledger.UnresolvedOriginalIds.Count + ledger.UnresolvedCargoIds.Count);
        Assert.Equal(Level3OriginalState.Escaped, ledger.GetOriginalState(ownerId));
        Assert.All(cargoIds, id =>
        {
            Assert.Equal(
                unresolvedCargoIds.Contains(id)
                    ? Level3CargoState.Reconstructed
                    : Level3CargoState.Destroyed,
                ledger.GetCargoState(id));
        });
        Assert.Empty(ledger.UnresolvedCargoIds);
        Assert.Empty(ledger.CargoIdsInReentryReserve());

        int[] replacementIds = Enumerable.Range(
            originalCountBeforeDeath, unresolvedCargoIds.Length).ToArray();
        Assert.Equal(unresolvedCargoIds.Length, replacementIds.Length);
        Assert.All(replacementIds, id =>
        {
            Assert.Equal(Level3OriginalType.Unselected, ledger.GetOriginalType(id));
            Assert.Equal(Level3OriginalState.Reserve, ledger.GetOriginalState(id));
        });
        Assert.False(level.IsComplete(activeFlippers: game.Flippers.Count));

        bool sawCargoEgg = false;
        bool sawBottomFlipper = false;
        for (int tick = 0; tick < 500 && !sawBottomFlipper; tick++)
        {
            sawCargoEgg |= game.Eggs.Any(egg => egg.CargoUnitId >= 0);
            Assert.DoesNotContain(game.Eggs, egg => cargoIds.Contains(egg.CargoUnitId));
            sawBottomFlipper |= game.Flippers.Any(flipper =>
                !flipper.IsTankerCargo &&
                flipper.Height <= Level26WaveSelection.MediumFlipperTankerSpeed);
            Assert.DoesNotContain(game.Flippers,
                flipper => cargoIds.Contains(flipper.CargoUnitId));
            Assert.DoesNotContain(game.Flippers, flipper => !flipper.IsTankerCargo);
            Assert.DoesNotContain(ledger.UnresolvedOriginalIds,
                id => ledger.GetOriginalType(id) == Level3OriginalType.Flipper);
            game.RunOneStep();
        }
        Assert.False(sawBottomFlipper,
            $"An ordinary Flipper entered from the bottom; cargo Egg observed: {sawCargoEgg}.");
        Assert.False(sawCargoEgg);
    }

    [Fact]
    public void GenericReconstructionReplacementObligationsKeepLevel26Completable()
    {
        LevelConfiguration configuration = LevelConfiguration.Level26Production with
        {
            EnemySupply = 1,
            InitialActiveEggCount = 0,
            MaximumActiveEggs = 0
        };
        Level level = new(configuration);
        Level3WaveLedger ledger = level.Level3Ledger!;

        ledger.MarkOriginalEgg(0);
        ledger.CommitOriginalAsTanker(0);
        int[] cargoIds = ledger.MaterializeLiveCargo(0).ToArray();
        ledger.MarkOriginalEscaped(0);

        level.ResetAfterDeath(configuration.UsesGenericRomDeathReconstruction);

        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.Reconstructed, ledger.GetCargoState(id)));
        Assert.Empty(ledger.UnresolvedCargoIds);
        Assert.Equal(3, ledger.OriginalCount);
        Assert.Equal(new[] { 1, 2 }, ledger.OriginalIdsInReserve());
        Assert.False(level.IsComplete(activeFlippers: 0));

        foreach (int id in ledger.OriginalIdsInReserve())
        {
            ledger.MarkOriginalEgg(id);
            ledger.CommitOriginalAsSpiker(id);
            ledger.MarkOriginalDestroyed(id);
        }

        Assert.True(level.IsComplete(activeFlippers: 0));
    }

    [Fact]
    public void InvincibleLevel26UsesTheSharedSupportedLevelPath()
    {
        TempestGame game = new(startingProductionLevel: 26, invincible: true);
        Assert.True(game.Invincible);
        Assert.Same(LevelConfiguration.Level26Production, game.CurrentLevel.Configuration);
    }

    private static List<T> GetPrivateList<T>(object instance, string fieldName)
    {
        FieldInfo field = instance.GetType().GetField(
            fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"Private list '{fieldName}' was not found.");
        return (List<T>)(field.GetValue(instance)
            ?? throw new InvalidOperationException($"Private list '{fieldName}' was not initialized."));
    }

    private static object? InvokePrivate(
        object instance,
        string methodName,
        params object?[] arguments)
    {
        MethodInfo method = instance.GetType().GetMethod(
            methodName, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"Private method '{methodName}' was not found.");
        return method.Invoke(instance, arguments);
    }

    private sealed class MiddleRandom : Random
    {
        public override int Next(int minValue, int maxValue) =>
            maxValue <= minValue
                ? minValue
                : minValue + (maxValue - minValue - 1) / 2;
    }

    private sealed class ReentryRandom : Random
    {
        public bool AccelerateHatching { get; set; }

        public override int Next(int minValue, int maxValue) =>
            AccelerateHatching && minValue == 0 && maxValue == 101
                ? 100
                : minValue + (maxValue - minValue - 1) / 2;
    }
}
