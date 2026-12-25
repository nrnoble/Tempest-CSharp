using System.Reflection;
using Tempest.Game;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level36PulsarCargoLifecycleTests
{
    [Fact]
    public void LedgerKeepsHomogeneousPulsarCargoAndCountsLatentIdentities()
    {
        Level3WaveLedger ledger = new(originalCount: 2);
        ledger.MarkOriginalEgg(0);

        ledger.CommitOriginalAsTanker(0, TankerCargoSpecies.Pulsar);

        int[] cargoIds = ledger.GetCargoIdsForOriginal(0).ToArray();
        Assert.Equal(new[] { 0, 1 }, cargoIds);
        Assert.Equal(new[] { 0, 1 }, cargoIds.Select(ledger.GetCargoOrdinal));
        Assert.All(cargoIds, id =>
        {
            Assert.Equal(0, ledger.GetCargoOwner(id));
            Assert.Equal(TankerCargoSpecies.Pulsar, ledger.GetCargoSpecies(id));
            Assert.Equal(Level3CargoState.Latent, ledger.GetCargoState(id));
        });
        Assert.Equal(2, ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Pulsar));
        Assert.Equal(TankerCargoSpecies.Pulsar, ledger.GetTankerCargoSpecies(0));
        ledger.ValidateState();
    }

    [Fact]
    public void PulsarCargoSelectionCountsUnresolvedCargoAgainstTheSpeciesMaximum()
    {
        Assert.Equal(
            new byte[] { 0x01, 0x01, 0x02, 0x03 },
            Level36Through38WaveSelection.TankerCargoTypeVector);

        TankerCargoSpecies? allowed = Level36Through38WaveSelection.SelectTankerCargoSpecies(
            (_, _) => 2, activeFlipperUnits: 0, activePulsarUnits: 1,
            activeFuseballUnits: 1);
        Assert.Equal(TankerCargoSpecies.Pulsar, allowed);

        TankerCargoSpecies? blocked = Level36Through38WaveSelection.SelectTankerCargoSpecies(
            (_, _) => 2, activeFlipperUnits: 3, activePulsarUnits: 2,
            activeFuseballUnits: 5);
        Assert.Null(blocked);
    }

    [Fact]
    public void ProductionReleaseMaterializesExistingPulsarCargoAtTankerPlacement()
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) = CreateProductionTanker();
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        const float tankerHeight = 120;
        SetTankerPosition(tanker, lane: 0, height: tankerHeight);
        RemoveActiveTanker(game, tanker);

        ReleaseTankerCargo(game, tanker, TankerReleaseKind.Natural);

        Assert.Equal(Level3OriginalState.Escaped, ledger.GetOriginalState(tanker.OriginalSlotId));
        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(id)));
        Pulsar[] cargo = game.Pulsars.Where(pulsar => pulsar.IsTankerCargo)
            .OrderBy(pulsar => pulsar.CargoUnitId).ToArray();
        Assert.Equal(cargoIds, cargo.Select(pulsar => pulsar.CargoUnitId));
        Assert.All(cargo, pulsar =>
        {
            Assert.Equal(-1, pulsar.OriginalSlotId);
            Assert.Equal(tankerHeight, pulsar.Height);
        });
        Assert.Equal(
            new[] { game.CurrentLevel.PreviousEdge(tanker.EdgeIndex), game.CurrentLevel.NextEdge(tanker.EdgeIndex) },
            cargo.Select(pulsar => pulsar.EdgeIndex));
        ValidateWaveRepresentation(game);
    }

    [Fact]
    public void ShotReleasedPulsarCargoWaitsForActivationAndKeepsItsCargoIdentity()
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) = CreateProductionTanker();
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        RemoveActiveTanker(game, tanker);

        ReleaseTankerCargo(game, tanker, TankerReleaseKind.PlayerShotDestruction);

        List<Pulsar> pending = GetPrivateList<Pulsar>(
            game, "shotReleasedPulsarCargoPendingActivation");
        Assert.Equal(cargoIds, pending.Select(pulsar => pulsar.CargoUnitId).Order());
        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.PendingShotActivation, ledger.GetCargoState(id)));

        InvokePrivate(game, "ActivateShotReleasedCargo");

        Assert.Empty(GetPrivateList<Pulsar>(
            game, "shotReleasedPulsarCargoPendingActivation"));
        Assert.Equal(cargoIds, game.Pulsars.Where(pulsar => pulsar.IsTankerCargo)
            .Select(pulsar => pulsar.CargoUnitId).Order());
        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(id)));
        ValidateWaveRepresentation(game);
    }

    [Fact]
    public void SameUpdateCapacityExpansionMaterializesBothPulsarCargoUnits()
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) =
            CreateProductionTanker();
        List<Fuseball> fuseballs =
            GetPrivateList<Fuseball>(game, "fuseballs");
        List<object> collisionOrder =
            GetPrivateList<object>(game, "developmentCollisionOrder");
        for (int index = 0; index < 5; index++)
        {
            Fuseball filler = new(6 + index);
            fuseballs.Add(filler);
            collisionOrder.Add(filler);
        }
        Fuseball earlierDestruction = fuseballs[0];

        Assert.Equal(
            1,
            game.PredictTankerCargoReleaseCount(
                tanker, tankerWillBeRemoved: true));

        fuseballs.Remove(earlierDestruction);
        collisionOrder.Remove(earlierDestruction);
        RemoveActiveTanker(game, tanker);
        ReleaseTankerCargo(
            game, tanker, TankerReleaseKind.PlayerShotDestruction);

        List<Pulsar> pending =
            GetPrivateList<Pulsar>(
                game, "shotReleasedPulsarCargoPendingActivation");
        Assert.Equal(cargoIds, pending.Select(cargo =>
            cargo.CargoUnitId).Order());
        Assert.Equal(2, pending.Count);
        Assert.Equal(
            [
                game.CurrentLevel.PreviousEdge(tanker.EdgeIndex),
                game.CurrentLevel.NextEdge(tanker.EdgeIndex)
            ],
            pending.Select(cargo => cargo.EdgeIndex));
    }

    [Fact]
    public void PlayerDeathReentersTheSamePulsarCargoAndOriginalPulsarIdentities()
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) = CreateProductionTanker();
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        int originalPulsarId = Assert.Single(
            game.Pulsars, pulsar => !pulsar.IsTankerCargo).OriginalSlotId;
        RemoveActiveTanker(game, tanker);
        ReleaseTankerCargo(game, tanker, TankerReleaseKind.Natural);

        InvokePrivate(game, "ResetAfterDeath");

        Assert.Equal(cargoIds, game.Eggs.Where(egg => egg.CargoUnitId >= 0)
            .Select(egg => egg.CargoUnitId).Order());
        Assert.All(cargoIds, id =>
        {
            Assert.Equal(TankerCargoSpecies.Pulsar, ledger.GetCargoSpecies(id));
            Assert.Equal(Level3CargoState.Egg, ledger.GetCargoState(id));
            Assert.Equal(tanker.OriginalSlotId, ledger.GetCargoOwner(id));
        });

        Egg originalEgg = Assert.Single(
            game.Eggs, egg => egg.OriginalSlotId == originalPulsarId);
        RemoveEgg(game.CurrentLevel, originalEgg);
        Pulsar original = Assert.IsType<Pulsar>(CreateProductionEnemy(game, originalEgg));
        Assert.Equal(originalPulsarId, original.OriginalSlotId);
        GetPrivateList<Pulsar>(game, "pulsars").Add(original);
        GetPrivateList<object>(game, "developmentCollisionOrder").Add(original);

        foreach (Egg cargoEgg in game.Eggs.Where(egg => egg.CargoUnitId >= 0).ToArray())
        {
            RemoveEgg(game.CurrentLevel, cargoEgg);
            Pulsar cargo = Assert.IsType<Pulsar>(CreateProductionEnemy(game, cargoEgg));
            Assert.True(cargo.IsTankerCargo);
            Assert.Equal(-1, cargo.OriginalSlotId);
            GetPrivateList<Pulsar>(game, "pulsars").Add(cargo);
            GetPrivateList<object>(game, "developmentCollisionOrder").Add(cargo);
        }

        ValidateWaveRepresentation(game);
    }

    [Fact]
    public void PulsarCargoShotAndZapResolveCargoNotOriginalIdentity()
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) = CreateProductionTanker();
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        int originalPulsarId = Assert.Single(
            game.Pulsars, pulsar => !pulsar.IsTankerCargo).OriginalSlotId;
        SetTankerPosition(tanker, lane: 0, height: 120);
        RemoveActiveTanker(game, tanker);
        ReleaseTankerCargo(game, tanker, TankerReleaseKind.Natural);

        Pulsar firstCargo = game.Pulsars.Single(pulsar =>
            pulsar.IsTankerCargo && pulsar.CargoUnitId == cargoIds[0]);
        bool hit = (bool)(InvokePrivate(game, "CheckShotAgainstDevelopmentTargets",
            new Shot { EdgeIndex = firstCargo.EdgeIndex, Height = firstCargo.Height - 1 })
            ?? throw new InvalidOperationException("The shot result was null."));

        Assert.True(hit);
        Assert.Equal(Level3CargoState.Destroyed, ledger.GetCargoState(cargoIds[0]));
        Assert.Equal(Level3OriginalState.ActivePulsar, ledger.GetOriginalState(originalPulsarId));

        Pulsar secondCargo = game.Pulsars.Single(pulsar =>
            pulsar.IsTankerCargo && pulsar.CargoUnitId == cargoIds[1]);
        secondCargo.TryZap(8);
        for (int tick = 0; tick < 20 && game.Pulsars.Contains(secondCargo); tick++)
            InvokePrivate(game, "UpdatePulsars");

        Assert.DoesNotContain(secondCargo, game.Pulsars);
        Assert.Equal(Level3CargoState.Destroyed, ledger.GetCargoState(cargoIds[1]));
        Assert.Equal(Level3OriginalState.ActivePulsar, ledger.GetOriginalState(originalPulsarId));
        Assert.Equal(0, ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Pulsar));
    }

    [Fact]
    public void AllRimCompletionResolvesPulsarCargoAndOriginalSeparately()
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) = CreateProductionTanker();
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;

        foreach (Egg egg in game.Eggs.ToArray())
        {
            RemoveEgg(game.CurrentLevel, egg);
            ledger.CommitOriginalAsPulsar(egg.OriginalSlotId);
            ledger.MarkOriginalDestroyed(egg.OriginalSlotId);
        }
        for (int originalId = 4; originalId < 31; originalId++)
        {
            ledger.MarkOriginalEgg(originalId);
            ledger.CommitOriginalAsPulsar(originalId);
            ledger.MarkOriginalDestroyed(originalId);
        }

        Pulsar original = game.Pulsars.Single(pulsar => !pulsar.IsTankerCargo);
        SetEnemyHeight(original, Level.Depth);
        SetTankerPosition(tanker, lane: 0, height: 120);
        RemoveActiveTanker(game, tanker);
        ReleaseTankerCargo(game, tanker, TankerReleaseKind.Natural);
        foreach (Pulsar cargo in game.Pulsars.Where(pulsar => pulsar.IsTankerCargo))
            SetEnemyHeight(cargo, Level.Depth);

        bool completed = (bool)(InvokePrivate(game, "TryCompleteLevel3AllRim")
            ?? throw new InvalidOperationException("The all-rim result was null."));

        Assert.True(completed);
        Assert.Equal(LevelState.ExitDelay, game.State);
        Assert.Equal(Level3OriginalState.RimCleared,
            ledger.GetOriginalState(original.OriginalSlotId));
        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.RimCleared, ledger.GetCargoState(id)));
        Assert.Empty(game.Pulsars);
        ledger.ValidateState();
    }

    private static (TempestGame Game, Tanker Tanker, int[] CargoIds) CreateProductionTanker()
    {
        TempestGame game = new(startingProductionLevel: 36,
            random: new PulsarCargoSelectionRandom());
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        Egg pulsarEgg = game.Eggs.Single(egg => egg.OriginalSlotId == 0);
        RemoveEgg(game.CurrentLevel, pulsarEgg);
        ledger.CommitOriginalAsPulsar(pulsarEgg.OriginalSlotId);
        Pulsar pulsar = new(pulsarEgg.EdgeIndex, 0,
            originalSlotId: pulsarEgg.OriginalSlotId,
            movementConfiguration: game.CurrentLevel.Configuration.PulsarMovement);
        GetPrivateList<Pulsar>(game, "pulsars").Add(pulsar);
        GetPrivateList<object>(game, "developmentCollisionOrder").Add(pulsar);

        Egg tankerEgg = game.Eggs.Single(egg => egg.OriginalSlotId == 2);
        Tanker tanker = Assert.IsType<Tanker>(CreateProductionEnemy(game, tankerEgg));
        RemoveEgg(game.CurrentLevel, tankerEgg);
        GetPrivateList<Tanker>(game, "tankers").Add(tanker);
        GetPrivateList<object>(game, "developmentCollisionOrder").Add(tanker);
        Assert.Equal(TankerCargoSpecies.Pulsar, tanker.CargoSpecies);

        int[] cargoIds = ledger.GetCargoIdsForOriginal(tanker.OriginalSlotId).ToArray();
        Assert.Equal(2, cargoIds.Length);
        Assert.All(cargoIds, id =>
            Assert.Equal(TankerCargoSpecies.Pulsar, ledger.GetCargoSpecies(id)));
        return (game, tanker, cargoIds);
    }

    private static Enemy? CreateProductionEnemy(TempestGame game, Egg egg) =>
        InvokePrivate(game, "CreateLevel3MixedEnemy", egg) as Enemy;

    private static void ReleaseTankerCargo(
        TempestGame game, Tanker tanker, TankerReleaseKind releaseKind) =>
        InvokePrivate(game, "ReleaseTankerCargo", tanker, releaseKind);

    private static object? InvokePrivate(object instance, string name, params object[] arguments)
    {
        MethodInfo method = instance.GetType().GetMethod(
            name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"The '{name}' method was not found.");
        return method.Invoke(instance, arguments);
    }

    private static void RemoveActiveTanker(TempestGame game, Tanker tanker)
    {
        GetPrivateList<Tanker>(game, "tankers").Remove(tanker);
        GetPrivateList<object>(game, "developmentCollisionOrder").Remove(tanker);
    }

    private static void SetTankerPosition(Tanker tanker, int lane, float height)
    {
        typeof(Enemy).GetProperty(nameof(Enemy.EdgeIndex))!.SetValue(tanker, lane);
        typeof(Enemy).GetProperty(nameof(Enemy.Height))!.SetValue(tanker, height);
    }

    private static void SetEnemyHeight(Enemy enemy, float height) =>
        typeof(Enemy).GetProperty(nameof(Enemy.Height))!.SetValue(enemy, height);

    private static void RemoveEgg(Level level, Egg egg)
    {
        FieldInfo field = typeof(Level).GetField(
            "eggs", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The Level Egg collection was not found.");
        List<Egg> eggs = (List<Egg>)(field.GetValue(level)
            ?? throw new InvalidOperationException("The Level Egg collection is null."));
        Assert.True(eggs.Remove(egg));
    }

    private static List<T> GetPrivateList<T>(object instance, string name)
    {
        FieldInfo field = instance.GetType().GetField(
            name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"The '{name}' collection was not found.");
        return (List<T>)(field.GetValue(instance)
            ?? throw new InvalidOperationException($"The '{name}' collection is null."));
    }

    private static void ValidateWaveRepresentation(TempestGame game) =>
        InvokePrivate(game, "ValidateLevel3WaveRepresentation");

    private sealed class PulsarCargoSelectionRandom : Random
    {
        public override int Next(int minValue, int maxValue) =>
            minValue == 0 && maxValue == 2 ? 1 :
            minValue == 0 && maxValue == 4 ? 2 :
            minValue;
    }
}
