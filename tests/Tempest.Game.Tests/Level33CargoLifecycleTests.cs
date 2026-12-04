using System.Reflection;
using Tempest.Game;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class Level33CargoLifecycleTests
{
    [Fact]
    public void ProductionBlasterShotReleasesTwoExistingFuseballCargoIdentities()
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) =
            CreateProductionTanker(TankerCargoSpecies.Fuseball);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        const float tankerDepth = 50;
        SetTankerPosition(tanker, lane: 0, height: tankerDepth);
        Assert.Equal(0, tanker.EdgeIndex);
        Assert.Equal(tankerDepth, tanker.Height);
        GetPrivateList<Shot>(game, "shots").Add(new Shot
        {
            EdgeIndex = tanker.EdgeIndex,
            Height = tanker.Height - 1
        });

        game.RunOneStep();

        Assert.Equal(cargoIds.Order(), game.Fuseballs.Select(fuseball => fuseball.CargoUnitId).Order());
        Assert.Equal(2, game.Fuseballs.Count);
        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(id)));
        Assert.Empty(GetPrivateList<Fuseball>(game, "shotReleasedFuseballCargoPendingActivation"));
        AssertFuseballCargoPlacement(game, tanker.EdgeIndex, tankerDepth, cargoIds);
        ValidateWaveRepresentation(game);
    }

    [Fact]
    public void ProductionRimArrivalReleasesTwoExistingFuseballCargoIdentities()
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) =
            CreateProductionTanker(TankerCargoSpecies.Fuseball);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        float tankerDepth = Tanker.CargoReleaseThreshold - 1;
        SetTankerPosition(tanker, lane: 0, height: tankerDepth);
        Assert.Equal(0, tanker.EdgeIndex);
        Assert.Equal(tankerDepth, tanker.Height);
        float releaseDepth = tankerDepth + tanker.ClimbSpeed;

        game.RunOneStep();

        Assert.Equal(cargoIds.Order(), game.Fuseballs.Select(fuseball => fuseball.CargoUnitId).Order());
        Assert.Equal(2, game.Fuseballs.Count);
        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(id)));
        AssertFuseballCargoPlacement(game, tanker.EdgeIndex, releaseDepth, cargoIds);
        ValidateWaveRepresentation(game);
    }

    [Theory]
    [InlineData(TankerReleaseKind.PlayerShotDestruction)]
    [InlineData(TankerReleaseKind.Natural)]
    public void ProductionFlipperCargoUsesTankerReleasePlacement(TankerReleaseKind releaseKind)
    {
        (TempestGame game, Tanker tanker, int[] cargoIds) =
            CreateProductionTanker(TankerCargoSpecies.Flipper);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        float tankerDepth = releaseKind == TankerReleaseKind.Natural
            ? Tanker.CargoReleaseThreshold - 1
            : 50;
        SetTankerPosition(tanker, lane: 0, height: tankerDepth);
        Assert.Equal(0, tanker.EdgeIndex);
        Assert.Equal(tankerDepth, tanker.Height);
        float releaseDepth = tankerDepth +
            (releaseKind == TankerReleaseKind.Natural ? tanker.ClimbSpeed : 0);

        if (releaseKind == TankerReleaseKind.PlayerShotDestruction)
        {
            GetPrivateList<Shot>(game, "shots").Add(new Shot
            {
                EdgeIndex = tanker.EdgeIndex,
                Height = tanker.Height - 1
            });
        }

        game.RunOneStep();

        Assert.Equal(cargoIds.Order(), game.Flippers.Select(flipper => flipper.CargoUnitId).Order());
        Assert.Equal(2, game.Flippers.Count);
        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(id)));
        int[] expectedLanes = GetAdjacentCargoLanes(game.CurrentLevel, tanker.EdgeIndex);
        Assert.Equal(expectedLanes,
            game.Flippers.OrderBy(flipper => flipper.CargoUnitId)
                .Select(flipper => flipper.SourceEdge));
        Assert.All(game.Flippers, flipper => Assert.Equal(releaseDepth, flipper.Height));
        ValidateWaveRepresentation(game);
    }

    [Fact]
    public void FuseballCargoReleaseDoesNotExceedMaximumFuseballs()
    {
        TempestGame game = new(startingProductionLevel: 33);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        RemoveOriginalEgg(game.CurrentLevel, 0);
        MarkOriginalEggIfNeeded(ledger, 0);
        ledger.CommitOriginalAsTanker(0, TankerCargoSpecies.Fuseball);

        List<Fuseball> activeFuseballs = GetPrivateList<Fuseball>(game, "fuseballs");
        for (int index = 0; index < 4; index++)
            activeFuseballs.Add(new Fuseball(index));

        ReleaseTankerCargo(game,
            new Tanker(0, 0, cargoSpecies: TankerCargoSpecies.Fuseball),
            TankerReleaseKind.Natural);

        Assert.True(game.Fuseballs.Count <= Level33WaveSelection.MaximumFuseballs);
    }

    [Theory]
    [InlineData(TankerCargoSpecies.Flipper)]
    [InlineData(TankerCargoSpecies.Fuseball)]
    public void TankerLedgerKeepsTwoOwnedHomogeneousTypedCargoIdentities(
        TankerCargoSpecies species)
    {
        Level3WaveLedger ledger = new(originalCount: 2);
        MarkOriginalEggIfNeeded(ledger, 0);
        ledger.CommitOriginalAsTanker(0, species);

        int[] cargo = ledger.GetCargoIdsForOriginal(0).ToArray();
        Assert.Equal(new[] { 0, 1 }, cargo);
        Assert.Equal(new[] { 0, 0 }, cargo.Select(ledger.GetCargoOwner));
        Assert.Equal(new[] { 0, 1 }, cargo.Select(ledger.GetCargoOrdinal));
        Assert.All(cargo, id => Assert.Equal(species, ledger.GetCargoSpecies(id)));
        Assert.Equal(species, ledger.GetTankerCargoSpecies(0));
        Assert.Equal(2, ledger.CountUnresolvedCargoSpecies(species));
        ledger.ValidateState();
    }

    [Theory]
    [InlineData(TankerCargoSpecies.Flipper)]
    [InlineData(TankerCargoSpecies.Fuseball)]
    public void ProductionTankerReleaseMaterializesTheSelectedExistingActor(
        TankerCargoSpecies species)
    {
        TempestGame game = new(startingProductionLevel: 33);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        RemoveOriginalEgg(game.CurrentLevel, 0);
        MarkOriginalEggIfNeeded(ledger, 0);
        ledger.CommitOriginalAsTanker(0, species);

        Tanker tanker = new(0, 0,
            climbSpeed: Level33WaveSelection.MediumFlipperTankerSpeed,
            cargoSpecies: species);
        ReleaseTankerCargo(game, tanker, TankerReleaseKind.Natural);

        int[] cargoIds = ledger.GetCargoIdsForOriginal(0).ToArray();
        Assert.Equal(Level3OriginalState.Escaped, ledger.GetOriginalState(0));
        Assert.All(cargoIds, id => Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(id)));

        if (species == TankerCargoSpecies.Flipper)
        {
            Assert.Equal(cargoIds, game.Flippers.Select(flipper => flipper.CargoUnitId).Order());
            Assert.Empty(game.Fuseballs);
            Assert.All(game.Flippers, flipper =>
            {
                Assert.True(flipper.IsTankerCargo);
                Assert.Equal(TankerCargoMovementProgram.Straight07, flipper.CargoMovementProgram);
            });
        }
        else
        {
            Assert.Equal(cargoIds, game.Fuseballs.Select(fuseball => fuseball.CargoUnitId).Order());
            Assert.Empty(game.Flippers);
            Assert.All(game.Fuseballs, fuseball =>
            {
                Assert.True(fuseball.IsTankerCargo);
                Assert.Equal(-1, fuseball.OriginalSlotId);
            });
        }

        ValidateWaveRepresentation(game);
    }

    [Fact]
    public void SuperZapperStillbornFuseballCargoResolvesItsCargoIdentity()
    {
        TempestGame game = new(startingProductionLevel: 33);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        RemoveOriginalEgg(game.CurrentLevel, 0);
        MarkOriginalEggIfNeeded(ledger, 0);
        ledger.CommitOriginalAsTanker(0, TankerCargoSpecies.Fuseball);

        ReleaseTankerCargo(game,
            new Tanker(0, 0, cargoSpecies: TankerCargoSpecies.Fuseball),
            TankerReleaseKind.SuperZapperDestruction);

        int[] cargoIds = ledger.GetCargoIdsForOriginal(0).ToArray();
        Assert.Equal(Level3OriginalState.Destroyed, ledger.GetOriginalState(0));
        Assert.Equal(cargoIds, game.Fuseballs.Select(fuseball => fuseball.CargoUnitId).Order());
        Assert.All(cargoIds, id => Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(id)));

        MethodInfo update = typeof(TempestGame).GetMethod(
            "UpdateFuseballs", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The Fuseball update method was not found.");
        for (int tick = 0; tick < 16 && game.Fuseballs.Count > 0; tick++)
            update.Invoke(game, null);

        Assert.Empty(game.Fuseballs);
        Assert.All(cargoIds, id => Assert.Equal(Level3CargoState.Destroyed, ledger.GetCargoState(id)));
        Assert.Equal(0, ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Fuseball));
    }

    [Fact]
    public void PlayerDeathReentersTheSameTypedFuseballCargoIdentities()
    {
        TempestGame game = new(startingProductionLevel: 33);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        RemoveOriginalEgg(game.CurrentLevel, 0);
        MarkOriginalEggIfNeeded(ledger, 0);
        ledger.CommitOriginalAsTanker(0, TankerCargoSpecies.Fuseball);
        IReadOnlyList<int> cargoIds = ledger.MaterializeLiveCargo(0);
        ledger.MarkOriginalEscaped(0);
        foreach (int id in cargoIds)
        {
            Fuseball fuseball = new(0, cargoUnitId: id);
            GetPrivateList<Fuseball>(game, "fuseballs").Add(fuseball);
            GetPrivateList<object>(game, "developmentCollisionOrder").Add(fuseball);
        }

        MethodInfo reset = typeof(TempestGame).GetMethod(
            "ResetAfterDeath", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The player-death reset method was not found.");
        reset.Invoke(game, null);

        Assert.Equal(33, ledger.OriginalCount);
        Assert.Equal(2, ledger.CargoCount);
        Assert.Equal(cargoIds.Order(), game.Eggs
            .Where(egg => egg.CargoUnitId >= 0)
            .Select(egg => egg.CargoUnitId).Order());
        Assert.All(cargoIds, id =>
        {
            Assert.Equal(TankerCargoSpecies.Fuseball, ledger.GetCargoSpecies(id));
            Assert.Equal(Level3CargoState.Egg, ledger.GetCargoState(id));
            Assert.Equal(0, ledger.GetCargoOwner(id));
        });
        Assert.Equal(0, ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Flipper));
        ValidateWaveRepresentation(game);
    }

    [Fact]
    public void PlayerDeathReentersFlipperCargoWithoutStartingLevelEightPivot()
    {
        TempestGame game = new(startingProductionLevel: 33);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        RemoveOriginalEgg(game.CurrentLevel, 0);
        MarkOriginalEggIfNeeded(ledger, 0);
        ledger.CommitOriginalAsTanker(0, TankerCargoSpecies.Flipper);
        ReleaseTankerCargo(game,
            new Tanker(0, 0, cargoSpecies: TankerCargoSpecies.Flipper),
            TankerReleaseKind.Natural);

        MethodInfo reset = typeof(TempestGame).GetMethod(
            "ResetAfterDeath", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The player-death reset method was not found.");
        reset.Invoke(game, null);

        Egg reentryEgg = game.Eggs.First(egg => egg.CargoUnitId >= 0);
        Flipper reentered = Assert.IsType<Flipper>(CreateProductionEnemy(game, reentryEgg));
        float initialHeight = reentered.Height;

        reentered.Update(game.CurrentLevel, game.Player.EdgeIndex, (_, _) => 0);

        Assert.Equal(initialHeight + game.CurrentLevel.Configuration.Flipper.ClimbSpeed,
            reentered.Height);
        Assert.Equal(ProgrammedFlipperRouteStep.Disabled, reentered.ProgrammedRouteStep);
        Assert.Null(reentered.ActiveTransition);
    }

    [Theory]
    [InlineData(14)]
    [InlineData(20)]
    [InlineData(25)]
    [InlineData(30)]
    [InlineData(33)]
    public void FreshStraight07CargoStartsClimbingWithoutAReleaseTransition(int displayedLevel)
    {
        LevelConfiguration configuration = LevelProgression.GetProductionLevel(displayedLevel)
            ?? throw new InvalidOperationException($"Level {displayedLevel} is not supported.");
        Tanker tanker = new(0, 0);
        TankerCargoMovementProgram movement = tanker.GetCargoMovementProgram(
            configuration, TankerReleaseKind.Natural);
        Assert.Equal(TankerCargoMovementProgram.Straight07, movement);

        Flipper reentered = Flipper.CreateFreshTankerCargo(
            edge: 0, cargoUnitId: 0, initialDirection: 1,
            tankerCargoMovementProgram: movement);
        reentered.Update(new Level(configuration), playerEdge: 3);

        Assert.Equal(configuration.Flipper.ClimbSpeed, reentered.Height);
        Assert.Equal(ProgrammedFlipperRouteStep.Disabled, reentered.ProgrammedRouteStep);
        Assert.Null(reentered.ActiveTransition);
    }

    [Fact]
    public void PlayerShotReleasedFuseballCargoActivatesAsFuseballActors()
    {
        TempestGame game = new(startingProductionLevel: 33);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        RemoveOriginalEgg(game.CurrentLevel, 0);
        MarkOriginalEggIfNeeded(ledger, 0);
        ledger.CommitOriginalAsTanker(0, TankerCargoSpecies.Fuseball);

        ReleaseTankerCargo(game,
            new Tanker(0, 0, cargoSpecies: TankerCargoSpecies.Fuseball),
            TankerReleaseKind.PlayerShotDestruction);

        int[] cargoIds = ledger.GetCargoIdsForOriginal(0).ToArray();
        Assert.Equal(cargoIds, ledger.UnresolvedCargoIds.Order());
        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.PendingShotActivation, ledger.GetCargoState(id)));
        Assert.Empty(game.Fuseballs);

        MethodInfo activate = typeof(TempestGame).GetMethod(
            "ActivateShotReleasedCargo", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The pending cargo activation method was not found.");
        activate.Invoke(game, null);

        Assert.Equal(cargoIds, game.Fuseballs.Select(fuseball => fuseball.CargoUnitId).Order());
        Assert.All(cargoIds, id =>
            Assert.Equal(Level3CargoState.Active, ledger.GetCargoState(id)));
        ValidateWaveRepresentation(game);
    }

    private static Enemy? CreateProductionEnemy(TempestGame game, Egg egg)
    {
        MethodInfo factory = typeof(TempestGame).GetMethod(
            "CreateLevel3MixedEnemy", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The production mixed-enemy factory was not found.");
        return factory.Invoke(game, [egg]) as Enemy;
    }

    private static void ReleaseTankerCargo(
        TempestGame game, Tanker tanker, TankerReleaseKind releaseKind)
    {
        MethodInfo release = typeof(TempestGame).GetMethod(
            "ReleaseTankerCargo", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The Tanker cargo release method was not found.");
        release.Invoke(game, [tanker, releaseKind]);
    }

    private static (TempestGame Game, Tanker Tanker, int[] CargoIds) CreateProductionTanker(
        TankerCargoSpecies cargoSpecies)
    {
        int cargoVectorIndex = cargoSpecies switch
        {
            TankerCargoSpecies.Flipper => 0,
            TankerCargoSpecies.Fuseball => 2,
            _ => throw new ArgumentOutOfRangeException(nameof(cargoSpecies))
        };
        TempestGame game = new(startingProductionLevel: 33,
            random: new TankerCargoSelectionRandom(cargoVectorIndex));
        Assert.True(game.CurrentLevel.Continuous);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        Egg pulsarEgg = game.Eggs.Single(egg => egg.OriginalSlotId == 0);
        Egg tankerEgg = game.Eggs.Single(egg => egg.OriginalSlotId == 2);
        RemoveOriginalEgg(game.CurrentLevel, pulsarEgg.OriginalSlotId);
        ledger.CommitOriginalAsPulsar(pulsarEgg.OriginalSlotId);

        Pulsar pulsar = new(pulsarEgg.EdgeIndex, 0,
            originalSlotId: pulsarEgg.OriginalSlotId,
            movementConfiguration: game.CurrentLevel.Configuration.PulsarMovement);
        GetPrivateList<Pulsar>(game, "pulsars").Add(pulsar);
        GetPrivateList<object>(game, "developmentCollisionOrder").Add(pulsar);

        Tanker tanker = Assert.IsType<Tanker>(CreateProductionEnemy(game, tankerEgg));
        RemoveOriginalEgg(game.CurrentLevel, tankerEgg.OriginalSlotId);
        Assert.Equal(cargoSpecies, tanker.CargoSpecies);
        GetPrivateList<Tanker>(game, "tankers").Add(tanker);
        GetPrivateList<object>(game, "developmentCollisionOrder").Add(tanker);
        int[] cargoIds = ledger.GetCargoIdsForOriginal(tanker.OriginalSlotId).ToArray();
        Assert.Equal(Tanker.CarriedCargoUnitCount, cargoIds.Length);
        Assert.All(cargoIds, id => Assert.Equal(cargoSpecies, ledger.GetCargoSpecies(id)));
        return (game, tanker, cargoIds);
    }

    private static void SetTankerPosition(Tanker tanker, int lane, float height)
    {
        typeof(Enemy).GetProperty(nameof(Enemy.EdgeIndex))!.SetValue(tanker, lane);
        typeof(Enemy).GetProperty(nameof(Enemy.Height))!.SetValue(tanker, height);
    }

    private static void AssertFuseballCargoPlacement(
        TempestGame game, int tankerLane, float releaseDepth, int[] cargoIds)
    {
        int[] expectedLanes = GetAdjacentCargoLanes(game.CurrentLevel, tankerLane);
        Fuseball[] children = game.Fuseballs.OrderBy(fuseball => fuseball.CargoUnitId).ToArray();
        Assert.Equal(cargoIds, children.Select(fuseball => fuseball.CargoUnitId));
        Assert.All(children, fuseball => Assert.Equal(releaseDepth, fuseball.Height));
        Assert.Equal(expectedLanes, children.Select(fuseball => fuseball.EdgeIndex));
    }

    private static int[] GetAdjacentCargoLanes(Level level, int tankerLane) =>
    [
        level.PreviousEdge(tankerLane),
        level.NextEdge(tankerLane)
    ];

    private static void RemoveOriginalEgg(Level level, int originalId)
    {
        FieldInfo field = typeof(Level).GetField(
            "eggs", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The Level Egg collection was not found.");
        List<Egg> eggs = (List<Egg>)(field.GetValue(level)
            ?? throw new InvalidOperationException("The Level Egg collection is null."));
        Egg? egg = eggs.SingleOrDefault(candidate => candidate.OriginalSlotId == originalId);
        if (egg is not null)
            eggs.Remove(egg);
    }

    private static void MarkOriginalEggIfNeeded(Level3WaveLedger ledger, int originalId)
    {
        if (ledger.GetOriginalState(originalId) == Level3OriginalState.Reserve)
            ledger.MarkOriginalEgg(originalId);
    }

    private static List<T> GetPrivateList<T>(object instance, string name)
    {
        FieldInfo field = instance.GetType().GetField(
            name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"The '{name}' collection was not found.");
        return (List<T>)(field.GetValue(instance)
            ?? throw new InvalidOperationException($"The '{name}' collection is null."));
    }

    private static void ValidateWaveRepresentation(TempestGame game)
    {
        MethodInfo validate = typeof(TempestGame).GetMethod(
            "ValidateLevel3WaveRepresentation", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The production wave validator was not found.");
        validate.Invoke(game, null);
    }

    private sealed class TankerCargoSelectionRandom(int cargoVectorIndex) : Random
    {
        public override int Next(int minValue, int maxValue) =>
            minValue == 0 && maxValue == 2 ? 1 :
            minValue == 0 && maxValue == 4 ? cargoVectorIndex :
            minValue;
    }
}
