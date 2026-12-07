using System.Reflection;
using Tempest.Game;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level39Through43TankerCargoIdentityTests
{
    [Theory]
    [InlineData(38, TankerCargoSpecies.Flipper)]
    [InlineData(38, TankerCargoSpecies.Pulsar)]
    [InlineData(38, TankerCargoSpecies.Fuseball)]
    [InlineData(39, TankerCargoSpecies.Flipper)]
    [InlineData(39, TankerCargoSpecies.Fuseball)]
    [InlineData(40, TankerCargoSpecies.Flipper)]
    [InlineData(40, TankerCargoSpecies.Pulsar)]
    [InlineData(40, TankerCargoSpecies.Fuseball)]
    [InlineData(41, TankerCargoSpecies.Flipper)]
    [InlineData(41, TankerCargoSpecies.Pulsar)]
    [InlineData(41, TankerCargoSpecies.Fuseball)]
    [InlineData(42, TankerCargoSpecies.Flipper)]
    [InlineData(42, TankerCargoSpecies.Pulsar)]
    [InlineData(42, TankerCargoSpecies.Fuseball)]
    [InlineData(43, TankerCargoSpecies.Flipper)]
    [InlineData(43, TankerCargoSpecies.Pulsar)]
    [InlineData(43, TankerCargoSpecies.Fuseball)]
    public void ProductionSelectorAllocatesTwoHomogeneousOwnedCargoIdentities(
        int displayedLevel, TankerCargoSpecies cargoSpecies)
    {
        var (_, tanker, cargoIds) =
            CreateProductionTanker(displayedLevel, cargoSpecies);

        Assert.Equal(Tanker.CarriedCargoUnitCount, cargoIds.Length);
        Assert.Equal(cargoSpecies, tanker.CargoSpecies);
    }

    [Theory]
    [InlineData(38)]
    [InlineData(39)]
    [InlineData(40)]
    [InlineData(41)]
    [InlineData(42)]
    [InlineData(43)]
    public void BlasterShotReleaseUsesTheOwnedCargoIdentitiesWhenCapacityShrinks(
        int displayedLevel)
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) =
            CreateProductionTanker(displayedLevel, TankerCargoSpecies.Fuseball);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        AddCapacityFillingOriginals(game, displayedLevel, TankerCargoSpecies.Fuseball);

        SetTankerPosition(tanker, lane: 0, height: 50);
        GetPrivateList<Shot>(game, "shots").Add(new Shot
        {
            EdgeIndex = tanker.EdgeIndex,
            Height = tanker.Height - 1
        });

        game.RunOneStep();

        Assert.Equal(2, ledger.CargoCount);
        Assert.Equal(Tanker.CarriedCargoUnitCount, ledger.GetCargoIdsForOriginal(
            tanker.OriginalSlotId).Count);
        Assert.Equal(TankerCargoSpecies.Fuseball,
            ledger.GetTankerCargoSpecies(tanker.OriginalSlotId));
        int releasedCargoId;
        if (displayedLevel == 43)
        {
            Level3CargoState[] states = cargoIds
                .Select(ledger.GetCargoState).ToArray();
            if (states.All(state => state == Level3CargoState.NotAllocatedForPhysicalCapacity))
            {
                Assert.DoesNotContain(game.Fuseballs,
                    fuseball => fuseball.IsTankerCargo);
                ledger.ValidateState();
                return;
            }

            Assert.Contains(Level3CargoState.Active, states);
            Assert.Contains(Level3CargoState.NotAllocatedForPhysicalCapacity, states);
            releasedCargoId = cargoIds.Single(id =>
                ledger.GetCargoState(id) == Level3CargoState.Active);
        }
        else
        {
            Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(cargoIds[0]));
            Assert.Equal(Level3CargoState.NotAllocatedForPhysicalCapacity,
                ledger.GetCargoState(cargoIds[1]));
            releasedCargoId = cargoIds[0];
        }
        Fuseball released = Assert.Single(game.Fuseballs,
            fuseball => fuseball.IsTankerCargo);
        Assert.Equal(releasedCargoId, released.CargoUnitId);
        Assert.Equal(-1, released.OriginalSlotId);
        Assert.Equal(tanker.OriginalSlotId, ledger.GetCargoOwner(released.CargoUnitId));
        Assert.Equal(ledger.GetCargoOrdinal(releasedCargoId),
            ledger.GetCargoOrdinal(released.CargoUnitId));
        Assert.Equal(TankerCargoSpecies.Fuseball,
            ledger.GetCargoSpecies(released.CargoUnitId));
        ledger.ValidateState();
    }

    [Theory]
    [InlineData(38, TankerCargoSpecies.Flipper)]
    [InlineData(38, TankerCargoSpecies.Pulsar)]
    [InlineData(38, TankerCargoSpecies.Fuseball)]
    [InlineData(39, TankerCargoSpecies.Flipper)]
    [InlineData(39, TankerCargoSpecies.Fuseball)]
    [InlineData(40, TankerCargoSpecies.Flipper)]
    [InlineData(40, TankerCargoSpecies.Pulsar)]
    [InlineData(40, TankerCargoSpecies.Fuseball)]
    [InlineData(41, TankerCargoSpecies.Flipper)]
    [InlineData(41, TankerCargoSpecies.Pulsar)]
    [InlineData(41, TankerCargoSpecies.Fuseball)]
    [InlineData(42, TankerCargoSpecies.Flipper)]
    [InlineData(42, TankerCargoSpecies.Pulsar)]
    [InlineData(42, TankerCargoSpecies.Fuseball)]
    [InlineData(43, TankerCargoSpecies.Flipper)]
    [InlineData(43, TankerCargoSpecies.Pulsar)]
    [InlineData(43, TankerCargoSpecies.Fuseball)]
    public void BlasterShotTankerDestructionReleasesItsSelectedHomogeneousPair(
        int displayedLevel, TankerCargoSpecies cargoSpecies)
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) =
            CreateProductionTanker(displayedLevel, cargoSpecies);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        int originalCount = ledger.OriginalCount;
        SetTankerPosition(tanker, lane: 0, height: 50);
        GetPrivateList<Shot>(game, "shots").Add(new Shot
        {
            EdgeIndex = tanker.EdgeIndex,
            Height = tanker.Height - 1
        });

        game.RunOneStep();

        Assert.Equal(originalCount, ledger.OriginalCount);
        Assert.Equal(Tanker.CarriedCargoUnitCount, ledger.CargoCount);
        Assert.Equal(Level3OriginalState.Destroyed,
            ledger.GetOriginalState(tanker.OriginalSlotId));
        AssertReleasedCargo(game, tanker, cargoIds, cargoSpecies);
        ledger.ValidateState();
    }

    [Theory]
    [InlineData(39, TankerCargoSpecies.Flipper)]
    [InlineData(39, TankerCargoSpecies.Fuseball)]
    [InlineData(40, TankerCargoSpecies.Flipper)]
    [InlineData(40, TankerCargoSpecies.Pulsar)]
    [InlineData(40, TankerCargoSpecies.Fuseball)]
    [InlineData(41, TankerCargoSpecies.Flipper)]
    [InlineData(41, TankerCargoSpecies.Pulsar)]
    [InlineData(41, TankerCargoSpecies.Fuseball)]
    [InlineData(42, TankerCargoSpecies.Flipper)]
    [InlineData(42, TankerCargoSpecies.Pulsar)]
    [InlineData(42, TankerCargoSpecies.Fuseball)]
    [InlineData(43, TankerCargoSpecies.Flipper)]
    [InlineData(43, TankerCargoSpecies.Pulsar)]
    [InlineData(43, TankerCargoSpecies.Fuseball)]
    public void NaturalTankerReleasePreservesTheSelectedCargoPair(
        int displayedLevel, TankerCargoSpecies cargoSpecies)
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) =
            CreateProductionTanker(displayedLevel, cargoSpecies);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        SetTankerPosition(tanker, lane: 0, height: Tanker.CargoReleaseThreshold);

        game.RunOneStep();

        Assert.Equal(Level3OriginalState.Escaped,
            ledger.GetOriginalState(tanker.OriginalSlotId));
        AssertReleasedCargo(game, tanker, cargoIds, cargoSpecies);
        ledger.ValidateState();
    }

    [Theory]
    [InlineData(39, TankerCargoSpecies.Flipper)]
    [InlineData(39, TankerCargoSpecies.Fuseball)]
    [InlineData(40, TankerCargoSpecies.Flipper)]
    [InlineData(40, TankerCargoSpecies.Pulsar)]
    [InlineData(40, TankerCargoSpecies.Fuseball)]
    [InlineData(41, TankerCargoSpecies.Flipper)]
    [InlineData(41, TankerCargoSpecies.Pulsar)]
    [InlineData(41, TankerCargoSpecies.Fuseball)]
    [InlineData(42, TankerCargoSpecies.Flipper)]
    [InlineData(42, TankerCargoSpecies.Pulsar)]
    [InlineData(42, TankerCargoSpecies.Fuseball)]
    [InlineData(43, TankerCargoSpecies.Flipper)]
    [InlineData(43, TankerCargoSpecies.Pulsar)]
    [InlineData(43, TankerCargoSpecies.Fuseball)]
    public void ShotCargoWaitsForActivationWithoutLosingItsTypedIdentity(
        int displayedLevel, TankerCargoSpecies cargoSpecies)
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) =
            CreateProductionTanker(displayedLevel, cargoSpecies);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        RemoveActiveTanker(game, tanker);

        InvokePrivate(game, "ReleaseTankerCargo",
            tanker, TankerReleaseKind.PlayerShotDestruction);

        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.PendingShotActivation,
                ledger.GetCargoState(id)));
        AssertPendingCargo(game, cargoIds, cargoSpecies);

        InvokePrivate(game, "ActivateShotReleasedCargo");

        AssertReleasedCargo(game, tanker, cargoIds, cargoSpecies);
        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(id)));
        InvokePrivate(game, "ValidateLevel3WaveRepresentation");
    }

    [Theory]
    [InlineData(39, TankerCargoSpecies.Flipper)]
    [InlineData(39, TankerCargoSpecies.Fuseball)]
    [InlineData(40, TankerCargoSpecies.Pulsar)]
    public void SuperZapperStillbornReleaseKeepsAndResolvesTheCargoPair(
        int displayedLevel, TankerCargoSpecies cargoSpecies)
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) =
            CreateProductionTanker(displayedLevel, cargoSpecies);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        RemoveActiveTanker(game, tanker);

        InvokePrivate(game, "ReleaseTankerCargo",
            tanker, TankerReleaseKind.SuperZapperDestruction);

        AssertReleasedCargo(game, tanker, cargoIds, cargoSpecies);
        for (int tick = 0; tick < 20 &&
             cargoIds.Any(id => ledger.GetCargoState(id) == Level3CargoState.Active); tick++)
        {
            InvokePrivate(game, cargoSpecies switch
            {
                TankerCargoSpecies.Flipper => "UpdateFlippers",
                TankerCargoSpecies.Fuseball => "UpdateFuseballs",
                TankerCargoSpecies.Pulsar => "UpdatePulsars",
                _ => throw new ArgumentOutOfRangeException(nameof(cargoSpecies))
            });
        }

        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.Destroyed, ledger.GetCargoState(id)));
        Assert.Empty(cargoSpecies switch
        {
            TankerCargoSpecies.Flipper => game.Flippers.Where(flipper => flipper.IsTankerCargo),
            TankerCargoSpecies.Fuseball => game.Fuseballs.Where(fuseball => fuseball.IsTankerCargo),
            TankerCargoSpecies.Pulsar => game.Pulsars.Where(pulsar => pulsar.IsTankerCargo),
            _ => throw new ArgumentOutOfRangeException(nameof(cargoSpecies))
        });
        ledger.ValidateState();
    }

    [Theory]
    [InlineData(39, TankerCargoSpecies.Flipper)]
    [InlineData(39, TankerCargoSpecies.Fuseball)]
    [InlineData(40, TankerCargoSpecies.Pulsar)]
    public void PlayerDeathReentersTheSameTypedCargoIdentities(
        int displayedLevel, TankerCargoSpecies cargoSpecies)
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) =
            CreateProductionTanker(displayedLevel, cargoSpecies);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        RemoveActiveTanker(game, tanker);
        InvokePrivate(game, "ReleaseTankerCargo",
            tanker, TankerReleaseKind.Natural);

        InvokePrivate(game, "ResetAfterDeath");

        Assert.Equal(cargoIds,
            game.Eggs.Where(egg => egg.CargoUnitId >= 0)
                .Select(egg => egg.CargoUnitId).Order());
        Assert.All(cargoIds, id =>
        {
            Assert.Equal(cargoSpecies, ledger.GetCargoSpecies(id));
            Assert.Equal(tanker.OriginalSlotId, ledger.GetCargoOwner(id));
            Assert.Equal(Level3CargoState.Egg, ledger.GetCargoState(id));
        });

        foreach (Egg cargoEgg in game.Eggs.Where(egg => egg.CargoUnitId >= 0).ToArray())
        {
            Enemy cargo = Assert.IsAssignableFrom<Enemy>(
                InvokePrivate(game, "CreateLevel3MixedEnemy", cargoEgg));
            RemoveOriginalEgg(game.CurrentLevel, cargoEgg);
            InvokePrivate(game, "AddHatchedEnemy", cargo);
        }

        AssertReleasedCargo(game, tanker, cargoIds, cargoSpecies);
        InvokePrivate(game, "ValidateLevel3WaveRepresentation");
    }

    private static (TempestGame Game, Tanker Tanker, int[] CargoIds)
        CreateProductionTanker(int displayedLevel, TankerCargoSpecies cargoSpecies)
    {
        int vectorIndex = cargoSpecies switch
        {
            TankerCargoSpecies.Flipper => 0,
            TankerCargoSpecies.Pulsar => 2,
            TankerCargoSpecies.Fuseball => 3,
            _ => throw new ArgumentOutOfRangeException(nameof(cargoSpecies))
        };
        TempestGame game = new(startingProductionLevel: displayedLevel,
            random: new ProductionTankerRandom(vectorIndex));
        if (displayedLevel == 43)
        {
            Egg spikerEgg = game.Eggs.Single(egg => egg.OriginalSlotId == 0);
            RemoveOriginalEgg(game.CurrentLevel, spikerEgg);

            Level3WaveLedger minimumLedger = game.CurrentLevel.Level3Ledger!;
            if (minimumLedger.GetOriginalState(0) == Level3OriginalState.Reserve)
                minimumLedger.MarkOriginalEgg(0);
            minimumLedger.CommitOriginalAsSpiker(0);
            InvokePrivate(game, "AddHatchedEnemy", new Spiker(
                edgeIndex: spikerEgg.EdgeIndex,
                speed: 1.5f,
                originalSlotId: 0));

            for (int originalId = 1; originalId <= 2; originalId++)
            {
                Egg minimumEgg = game.Eggs.Single(egg => egg.OriginalSlotId == originalId);
                RemoveOriginalEgg(game.CurrentLevel, minimumEgg);
                if (minimumLedger.GetOriginalState(originalId) == Level3OriginalState.Reserve)
                    minimumLedger.MarkOriginalEgg(originalId);
                if (originalId == 1)
                {
                    minimumLedger.CommitOriginalAsPulsar(originalId);
                    InvokePrivate(game, "AddHatchedEnemy", new Pulsar(
                        edgeIndex: originalId, height: 10,
                        originalSlotId: originalId,
                        movementConfiguration: game.CurrentLevel.Configuration.PulsarMovement));
                }
                else
                {
                    minimumLedger.CommitOriginalAsFuseball(originalId);
                    InvokePrivate(game, "AddHatchedEnemy", new Fuseball(
                        edgeIndex: originalId, originalSlotId: originalId));
                }
            }
        }

        Egg tankerEgg = game.Eggs.Single(egg =>
            egg.OriginalSlotId == (displayedLevel == 43 ? 3 : 0));

        Tanker tanker = Assert.IsType<Tanker>(
            InvokePrivate(game, "CreateLevel3MixedEnemy", tankerEgg));
        RemoveOriginalEgg(game.CurrentLevel, tankerEgg);
        InvokePrivate(game, "AddHatchedEnemy", tanker);

        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        int[] cargoIds = ledger.GetCargoIdsForOriginal(tanker.OriginalSlotId).ToArray();
        Assert.Equal(cargoSpecies, tanker.CargoSpecies);
        Assert.Equal(new[] { 0, 1 }, cargoIds.Select(ledger.GetCargoOrdinal));
        Assert.All(cargoIds, id =>
        {
            Assert.Equal(tanker.OriginalSlotId, ledger.GetCargoOwner(id));
            Assert.Equal(cargoSpecies, ledger.GetCargoSpecies(id));
            Assert.Equal(Level3CargoState.Latent, ledger.GetCargoState(id));
        });
        return (game, tanker, cargoIds);
    }

    private static void AddCapacityFillingOriginals(
        TempestGame game, int displayedLevel, TankerCargoSpecies tankerCargoSpecies)
    {
        int pulsarCount = displayedLevel <= 39
            ? tankerCargoSpecies == TankerCargoSpecies.Pulsar ? 1 : 3
            : tankerCargoSpecies == TankerCargoSpecies.Pulsar ? 3 : 5;
        int fuseballCount = 6 - pulsarCount;
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        int originalId = displayedLevel == 43 ? 4 : 1;

        for (int index = 0; index < pulsarCount; index++, originalId++)
        {
            Egg? existingEgg = game.Eggs.SingleOrDefault(
                egg => egg.OriginalSlotId == originalId);
            if (existingEgg is not null)
                RemoveOriginalEgg(game.CurrentLevel, existingEgg);
            if (ledger.GetOriginalState(originalId) == Level3OriginalState.Reserve)
                ledger.MarkOriginalEgg(originalId);
            ledger.CommitOriginalAsPulsar(originalId);

            InvokePrivate(game, "AddHatchedEnemy", new Pulsar(
                edgeIndex: originalId,
                height: 10,
                originalSlotId: originalId,
                movementConfiguration: game.CurrentLevel.Configuration.PulsarMovement));
        }

        for (int index = 0; index < fuseballCount; index++, originalId++)
        {
            Egg? existingEgg = game.Eggs.SingleOrDefault(
                egg => egg.OriginalSlotId == originalId);
            if (existingEgg is not null)
                RemoveOriginalEgg(game.CurrentLevel, existingEgg);
            if (ledger.GetOriginalState(originalId) == Level3OriginalState.Reserve)
                ledger.MarkOriginalEgg(originalId);
            ledger.CommitOriginalAsFuseball(originalId);

            InvokePrivate(game, "AddHatchedEnemy",
                new Fuseball(edgeIndex: originalId, originalSlotId: originalId));
        }
    }

    private static void AssertReleasedCargo(
        TempestGame game,
        Tanker tanker,
        int[] cargoIds,
        TankerCargoSpecies cargoSpecies)
    {
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        Assert.Equal(cargoSpecies, tanker.CargoSpecies);
        Assert.Equal(cargoSpecies, ledger.GetTankerCargoSpecies(tanker.OriginalSlotId));
        Assert.All(cargoIds, id =>
        {
            Assert.Equal(tanker.OriginalSlotId, ledger.GetCargoOwner(id));
            Assert.Equal(cargoSpecies, ledger.GetCargoSpecies(id));
        });

        int[] releasedIds = cargoSpecies switch
        {
            TankerCargoSpecies.Flipper => game.Flippers
                .Where(flipper => flipper.IsTankerCargo)
                .Select(flipper => flipper.CargoUnitId).Order().ToArray(),
            TankerCargoSpecies.Fuseball => game.Fuseballs
                .Where(fuseball => fuseball.IsTankerCargo)
                .Select(fuseball => fuseball.CargoUnitId).Order().ToArray(),
            TankerCargoSpecies.Pulsar => game.Pulsars
                .Where(pulsar => pulsar.IsTankerCargo)
                .Select(pulsar => pulsar.CargoUnitId).Order().ToArray(),
            _ => throw new ArgumentOutOfRangeException(nameof(cargoSpecies))
        };
        Assert.Equal(cargoIds.Order(), releasedIds);
        Assert.Equal(2, releasedIds.Length);
        Assert.All(releasedIds, id =>
            Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(id)));
        Assert.DoesNotContain(game.Flippers, flipper =>
            flipper.IsTankerCargo && cargoSpecies != TankerCargoSpecies.Flipper);
        Assert.DoesNotContain(game.Fuseballs, fuseball =>
            fuseball.IsTankerCargo && cargoSpecies != TankerCargoSpecies.Fuseball);
        Assert.DoesNotContain(game.Pulsars, pulsar =>
            pulsar.IsTankerCargo && cargoSpecies != TankerCargoSpecies.Pulsar);
    }

    private static void AssertPendingCargo(
        TempestGame game, int[] cargoIds, TankerCargoSpecies cargoSpecies)
    {
        int[] pendingIds = cargoSpecies switch
        {
            TankerCargoSpecies.Flipper => GetPrivateList<Flipper>(
                    game, "shotReleasedCargoPendingActivation")
                .Select(flipper => flipper.CargoUnitId).Order().ToArray(),
            TankerCargoSpecies.Fuseball => GetPrivateList<Fuseball>(
                    game, "shotReleasedFuseballCargoPendingActivation")
                .Select(fuseball => fuseball.CargoUnitId).Order().ToArray(),
            TankerCargoSpecies.Pulsar => GetPrivateList<Pulsar>(
                    game, "shotReleasedPulsarCargoPendingActivation")
                .Select(pulsar => pulsar.CargoUnitId).Order().ToArray(),
            _ => throw new ArgumentOutOfRangeException(nameof(cargoSpecies))
        };
        Assert.Equal(cargoIds.Order(), pendingIds);
    }

    private static void RemoveActiveTanker(TempestGame game, Tanker tanker)
    {
        Assert.True(GetPrivateList<Tanker>(game, "tankers").Remove(tanker));
        Assert.True(GetPrivateList<object>(game, "developmentCollisionOrder").Remove(tanker));
    }

    private static object? InvokePrivate(
        object instance, string name, params object[] arguments)
    {
        MethodInfo method = instance.GetType().GetMethod(
            name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"The '{name}' method was not found.");
        return method.Invoke(instance, arguments);
    }

    private static List<T> GetPrivateList<T>(object instance, string name)
    {
        FieldInfo field = instance.GetType().GetField(
            name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"The '{name}' collection was not found.");
        return (List<T>)(field.GetValue(instance)
            ?? throw new InvalidOperationException($"The '{name}' collection is null."));
    }

    private static void RemoveOriginalEgg(Level level, Egg egg)
    {
        FieldInfo field = typeof(Level).GetField(
            "eggs", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The Level Egg collection was not found.");
        List<Egg> eggs = (List<Egg>)(field.GetValue(level)
            ?? throw new InvalidOperationException("The Level Egg collection is null."));
        Assert.True(eggs.Remove(egg));
    }

    private static void SetTankerPosition(Tanker tanker, int lane, float height)
    {
        typeof(Enemy).GetProperty(nameof(Enemy.EdgeIndex))!.SetValue(tanker, lane);
        typeof(Enemy).GetProperty(nameof(Enemy.Height))!.SetValue(tanker, height);
    }

    private sealed class ProductionTankerRandom(int cargoVectorIndex) : Random
    {
        private int tankerChoiceCalls;

        public override int Next(int minValue, int maxValue)
        {
            if (minValue == 0 && maxValue == 3)
                return tankerChoiceCalls++ == 0 ? 2 : 0;
            if (minValue == 0 && maxValue == 4)
                return cargoVectorIndex;
            return minValue;
        }
    }

}
