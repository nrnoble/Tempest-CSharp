using System.Numerics;
using Tempest.Game.Gameplay;

namespace Tempest.Game.Levels;

/// <summary>
/// Level state: tube geometry, Egg release and normal enemy accounting. Normal accounting conserves
/// configured supply: every enemy is reserve (supply - EnemiesSpawned), an Egg/active unit, destroyed
/// (EnemiesDestroyed), or rim-cleared (EnemiesRimCleared). After a death, EnemiesSpawned is rewound
/// to the resolved count so only unresolved enemies re-enter as fresh Eggs. Spawn lane order and
/// timing and deterministic sequences are project decisions, not literal Incitti behavior.
/// Tanker queues are development-only
/// (<c>--tanker-test</c>).
/// </summary>
public sealed class Level
{
    // Depth is the rim; heights run from 0 (far end) up to Depth (near the player).
    public const float Depth = 400f;
    public const float Position = 50;
    public const double RimTurnSpeedCalibrationMultiplier = 2.5;
    public static int EnemyTotal => LevelConfiguration.Level1.EnemySupply;
    private readonly List<Egg> eggs = [];
    private readonly List<Spike> spikes = [];
    private readonly Queue<int> tankerPendingOriginalSlots = new();
    private readonly Queue<int> tankerPendingCargoUnits = new();
    private readonly Func<int, int, int> nextRandomInclusive;
    private int spawnTimer;
    private int hatchSelectionTimer;
    private int nextSpawnLaneIndex;

    public LevelConfiguration Configuration { get; }
    public double RimTurnSpeedMultiplier { get; }
    // Positive screen-space winding follows increasing lane order clockwise. For an open tube,
    // the implicit closing chord determines orientation only; it is never a playable lane.
    // A zero-area self-touching outline uses lane 0's lobe for the scalar spinner mapping;
    // endpoint-hinge transitions instead use the lobe containing their source lane.
    public int ClockwiseLaneIndexDelta { get; }
    public double RimTurnSpeedDegrees =>
        Configuration.Flipper.TurnSpeedDegrees *
        RimTurnSpeedCalibrationMultiplier * RimTurnSpeedMultiplier;
    public LevelDefinition Definition => Configuration.Definition;
    public int EnemySupply => Configuration.EnemySupply;
    public int PlayableLaneCount => Configuration.PlayableLaneCount;
    public int EnemiesSpawned { get; private set; }
    public int EnemiesDestroyed { get; private set; }
    public int EnemiesRimCleared { get; private set; }
    public int Level3CargoReserveEggs =>
        UsesProductionLedger ? Level3Ledger!.CargoIdsInReentryReserve().Count : 0;
    public int PendingGenericEnemyUnits => UsesProductionLedger
        ? ReserveEggs + Level3CargoReserveEggs + eggs.Count
        : ReserveEggs + eggs.Count;
    // Development-only tanker accounting counts reserve as queued original slots; normal (and
    // Spiker) accounting derives reserve from the configured supply.
    public int ReserveEggs => UsesProductionLedger
        ? Level3Ledger!.OriginalIdsInReserve().Count
        : TankerDevelopmentWave
            ? tankerPendingOriginalSlots.Count
            : EnemySupply - EnemiesSpawned;
    public int PendingTankerCargoEggs => TankerDevelopmentWave ? tankerPendingCargoUnits.Count : 0;
    public int RemainingEnemies => EnemySupply - EnemiesDestroyed - EnemiesRimCleared;
    public IReadOnlyList<Egg> Eggs => eggs;
    public IReadOnlyList<Spike> Spikes => spikes;
    public event Action<Spike>? SpikeCreated;
    public bool SpikerDevelopmentWave { get; }
    public bool TankerDevelopmentWave { get; }
    public bool IsLevel3Mixed =>
        Configuration.NormalEnemyComposition == LevelEnemyComposition.FlippersAndTankers;
    public bool UsesProductionLedger =>
        Configuration.NormalEnemyComposition is LevelEnemyComposition.FlippersAndTankers or
            LevelEnemyComposition.FlippersTankersAndSpikers;
    public Level3WaveLedger? Level3Ledger { get; private set; }
    // Level stores the state value, but every transition is owned by TempestGame's step logic;
    // nothing in Level changes State.
    public LevelState State { get; set; } = LevelState.Begin;
    public bool Continuous => Configuration.Definition.Continuous;

    public Level(bool spikerDevelopmentWave = false, bool tankerDevelopmentWave = false)
        : this(LevelConfiguration.Level1, spikerDevelopmentWave, tankerDevelopmentWave)
    {
    }

    public Level(LevelConfiguration configuration, bool spikerDevelopmentWave = false,
        bool tankerDevelopmentWave = false,
        Func<int, int, int>? randomInclusive = null,
        double rimTurnSpeedMultiplier = 1.0)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        if (!double.IsFinite(rimTurnSpeedMultiplier) || rimTurnSpeedMultiplier <= 0)
            throw new ArgumentOutOfRangeException(nameof(rimTurnSpeedMultiplier),
                "The rim-speed multiplier must be a positive finite value.");
        Configuration = configuration;
        RimTurnSpeedMultiplier = rimTurnSpeedMultiplier;
        ClockwiseLaneIndexDelta = CalculatePolygonWindingSign(Definition.Points, laneIndex: 0);
        SpikerDevelopmentWave = spikerDevelopmentWave;
        TankerDevelopmentWave = tankerDevelopmentWave;
        nextRandomInclusive = randomInclusive ?? NextSharedRandomInclusive;
        Reset();
    }

    public void Reset()
    {
        EnemiesDestroyed = 0;
        EnemiesRimCleared = 0;
        tankerPendingOriginalSlots.Clear();
        tankerPendingCargoUnits.Clear();
        if (UsesProductionLedger)
        {
            Level3Ledger = new Level3WaveLedger(EnemySupply);
        }
        if (TankerDevelopmentWave)
        {
            for (int originalSlotId = 0; originalSlotId < EnemySupply; originalSlotId++)
                tankerPendingOriginalSlots.Enqueue(originalSlotId);
        }
        spikes.Clear();
        if (SpikerDevelopmentWave)
            for (int lane = 0; lane < PlayableLaneCount; lane++)
                CreateSpike(lane, 60);
        else if (Configuration.StartingSpikeHeight is float spikeHeight)
            for (int lane = 0; lane < PlayableLaneCount; lane++)
                CreateSpike(lane, spikeHeight);
        ReturnSurvivorsToReserve();
        for (int eggIndex = 0; eggIndex < Configuration.InitialActiveEggCount && ReserveEggs > 0; eggIndex++)
            ReleaseEgg();
    }

    public Spike CreateSpike(int lane, float height)
    {
        if (!IsPlayableLane(lane))
            throw new ArgumentOutOfRangeException(nameof(lane),
                "A Spike must be assigned to a playable lane.");
        Spike spike = new() { EdgeIndex = lane, Height = height };
        spikes.Add(spike);
        SpikeCreated?.Invoke(spike);
        return spike;
    }

    public void RemoveSpike(Spike spike) => spikes.Remove(spike);

    public void ReturnEnemyToReserve() => EnemiesSpawned--;

    // Death keeps this Level and rebuilds unresolved enemies from its ledger; fresh waves
    // instead use the configured initial Egg count in Reset.
    public void ResetAfterDeath(bool clearUnresolvedSpeciesSelections = false)
    {
        // Canonical Levels 5/6 also enable this directly; Level 7/8 callers pass it explicitly.
        clearUnresolvedSpeciesSelections |=
            ReferenceEquals(Configuration, LevelConfiguration.Level5Production) ||
            ReferenceEquals(Configuration, LevelConfiguration.Level6Production);

        if (UsesProductionLedger)
        {
            Level3Ledger!.RebuildAfterDeath(
                clearUnresolvedSpeciesSelections &&
                    !Configuration.PreservesCargoIdentityOnDeath,
                clearUnresolvedFlipperSelections: !Configuration.AllowsOrdinaryFlipperSelection);
            ReturnSurvivorsToReserve();

            for (int eggIndex = 0;
                 eggIndex < Configuration.InitialActiveEggCount &&
                 ReserveEggs + Level3CargoReserveEggs > 0;
                 eggIndex++)
                ReleaseEgg();
            return;
        }

        ReturnSurvivorsToReserve();
        for (int eggIndex = 0; eggIndex < Configuration.MaximumActiveEggs && ReserveEggs > 0; eggIndex++)
            ReleaseEgg();
    }

    // Rim clears are resolved but not kills, so reconstruction must retain their disposition and
    // must not recreate them as Eggs. Realigning the lane sequence to both resolved outcomes keeps
    // only unresolved units in the fresh-Egg supply after death or spike-exit retry.
    public void ReturnSurvivorsToReserve()
    {
        eggs.Clear();
        spawnTimer = 0;
        hatchSelectionTimer = 0;
        EnemiesSpawned = UsesProductionLedger
            ? (Configuration.UsesGenericRomDeathReconstruction
                ? Level3Ledger!.OriginalCount
                : EnemySupply) - Level3Ledger!.OriginalIdsInReserve().Count
            : EnemiesDestroyed + EnemiesRimCleared;
        nextSpawnLaneIndex = EnemiesSpawned % Configuration.SpawnLaneSequence.Count;
    }

    public void RecordEnemyDestroyed() => EnemiesDestroyed++;

    public void RecordEnemyRimCleared() => EnemiesRimCleared++;

    public void ReturnOriginalToReserve(int originalId)
    {
        if (!UsesProductionLedger)
        {
            ReturnEnemyToReserve();
            return;
        }

        Level3Ledger!.ReturnSpikerToReserve(originalId);
    }

    // Reserve release cadence is configuration data; its current values are project decisions.
    public void UpdateEggRelease()
    {
        spawnTimer++;
        if (spawnTimer < Configuration.ReserveReleaseIntervalTicks)
            return;

        spawnTimer = 0;

        if (UsesProductionLedger)
        {
            for (int released = 0; released < 6 &&
                 ReserveEggs + Level3CargoReserveEggs > 0;
                 released++)
                ReleaseEgg();
            return;
        }

        if (eggs.Count < Configuration.MaximumActiveEggs &&
            (ReserveEggs > 0 || PendingTankerCargoEggs > 0))
            ReleaseEgg();
    }

    private void ReleaseEgg()
    {
        if (UsesProductionLedger)
        {
            ReleaseLevel3MixedEgg();
            return;
        }

        int lane = Configuration.SpawnLaneSequence[nextSpawnLaneIndex % Configuration.SpawnLaneSequence.Count];
        int direction = Configuration.EggDirectionSequence[
            nextSpawnLaneIndex % Configuration.EggDirectionSequence.Count];
        nextSpawnLaneIndex++;
        if (TankerDevelopmentWave)
        {
            ReleaseTankerEgg(lane, direction);
            return;
        }

        eggs.Add(new Egg(lane, direction));
        EnemiesSpawned++;
    }

    private void ReleaseTankerEgg(bool preferCargo = false)
    {
        int lane = Configuration.SpawnLaneSequence[nextSpawnLaneIndex % Configuration.SpawnLaneSequence.Count];
        int direction = Configuration.EggDirectionSequence[
            nextSpawnLaneIndex % Configuration.EggDirectionSequence.Count];
        nextSpawnLaneIndex++;
        ReleaseTankerEgg(lane, direction, preferCargo);
    }

    // Tanker-mode Egg identity: restored cargo units take priority only when explicitly preferred
    // (life-loss restore), otherwise original slots drain first, then newly materialized cargo.
    // The dequeued id travels with the Egg so the same ledger entry survives death/rebirth cycles.
    private void ReleaseTankerEgg(int lane, int direction, bool preferCargo = false)
    {
        if (preferCargo && tankerPendingCargoUnits.TryDequeue(out int preferredCargoId))
            eggs.Add(new Egg(lane, direction, cargoUnitId: preferredCargoId));
        else if (tankerPendingOriginalSlots.TryDequeue(out int originalSlotId))
            eggs.Add(new Egg(lane, direction, originalSlotId));
        else if (tankerPendingCargoUnits.TryDequeue(out int cargoUnitId))
            eggs.Add(new Egg(lane, direction, cargoUnitId: cargoUnitId));
        EnemiesSpawned++;
    }

    // Tanker-mode life-loss reconstruction. Callers pass the surviving identities; everything is
    // rebuilt as fresh Eggs (resolved slots stay resolved because they are simply not passed in).
    // Distinct()/Order() make the rebuild deterministic regardless of destruction order, and
    // preferCargo: true returns surviving cargo to play before untouched original slots.
    public void RestoreTankerEntries(IEnumerable<int> originalSlotIds, IEnumerable<int> cargoUnitIds)
    {
        if (!TankerDevelopmentWave)
            return;

        eggs.Clear();
        tankerPendingOriginalSlots.Clear();
        tankerPendingCargoUnits.Clear();
        foreach (int slotId in originalSlotIds.Distinct().Order())
            tankerPendingOriginalSlots.Enqueue(slotId);
        foreach (int cargoId in cargoUnitIds.Distinct().Order())
            tankerPendingCargoUnits.Enqueue(cargoId);

        EnemiesSpawned = EnemySupply - tankerPendingOriginalSlots.Count;
        nextSpawnLaneIndex = (EnemiesSpawned + tankerPendingCargoUnits.Count) %
            Configuration.SpawnLaneSequence.Count;
        spawnTimer = 0;
        hatchSelectionTimer = 0;
        for (int eggIndex = 0; eggIndex < Configuration.MaximumActiveEggs; eggIndex++)
        {
            if (tankerPendingOriginalSlots.Count == 0 && tankerPendingCargoUnits.Count == 0)
                break;
            ReleaseTankerEgg(preferCargo: true);
        }
    }

    // Development determinism: original slot 0 is always the one Tanker in --tanker-test, so its
    // identity is stable across deaths, restarts and tests. Not arcade behavior.
    public int? TankerSlotId => TankerDevelopmentWave ? 0 : null;

    public IReadOnlyList<int> PendingTankerCargoUnitIds => tankerPendingCargoUnits.ToArray();

    private void ReleaseLevel3MixedEgg()
    {
        int lane = nextRandomInclusive(0, PlayableLaneCount - 1);
        int direction = nextRandomInclusive(0, 1) == 0 ? -1 : 1;
        int cargoId = Level3Ledger!.CargoIdsInReentryReserve().FirstOrDefault(-1);
        int originalId = -1;

        if (cargoId >= 0)
            Level3Ledger.MarkCargoEgg(cargoId);
        else
        {
            originalId = Level3Ledger.OriginalIdsInReserve().FirstOrDefault(-1);
            if (originalId < 0)
                throw new InvalidOperationException("No Level 3 identity is available for Egg release.");
            Level3Ledger.MarkOriginalEgg(originalId);
        }

        eggs.Add(new Egg(lane, direction,
            originalSlotId: originalId,
            cargoUnitId: cargoId));
        EnemiesSpawned++;
    }

    private static int NextSharedRandomInclusive(int minimum, int maximum) =>
        Random.Shared.Next(minimum, checked(maximum + 1));

    public void UpdateEggs()
    {
        if (UsesProductionLedger)
        {
            UpdateLevel3MixedEggs(0, nextRandomInclusive);
            return;
        }

        hatchSelectionTimer++;
        if (hatchSelectionTimer >= Configuration.HatchSelectionIntervalTicks)
        {
            hatchSelectionTimer = 0;
            // Every 50 active ticks, select the oldest roaming Egg, with at most
            // two in transit. This preserves the milestone's deterministic pacing.
            if (eggs.Count(egg => egg.State != EggState.Roaming) < Configuration.MaximumApproachingEggs)
                eggs.FirstOrDefault(egg => egg.State == EggState.Roaming)?.BeginApproach();
        }

        foreach (Egg egg in eggs)
            egg.Update(this);
    }

    public void UpdateLevel3MixedEggs(
        int activeEnemyUnits,
        Func<int, int, int> randomInclusive)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(activeEnemyUnits);
        ArgumentNullException.ThrowIfNull(randomInclusive);

        int approachingEggs = eggs.Count(egg => egg.State != EggState.Roaming);
        if (activeEnemyUnits < 9 && approachingEggs < 2)
        {
            bool nearEnd = activeEnemyUnits + eggs.Count < 4;
            if (nearEnd || randomInclusive(0, 100) > 95)
            {
                eggs.FirstOrDefault(egg => egg.State == EggState.Roaming)
                    ?.BeginApproach();
            }
        }

        foreach (Egg egg in eggs)
            egg.Update(this);
    }

    public void HatchReadyMixedEnemies(
        Func<Egg, Enemy?> createEnemy,
        Action<Enemy> addEnemy)
    {
        ArgumentNullException.ThrowIfNull(createEnemy);
        ArgumentNullException.ThrowIfNull(addEnemy);

        for (int index = 0; index < eggs.Count;)
        {
            Egg egg = eggs[index];
            if (egg.State != EggState.ReadyToHatch)
            {
                index++;
                continue;
            }

            Enemy? enemy = createEnemy(egg);
            if (enemy is null)
            {
                index++;
                continue;
            }

            eggs.RemoveAt(index);
            addEnemy(enemy);
        }
    }

    public Flipper? HatchReadyEgg() => (Flipper?)HatchReadyEnemy(lane => new Flipper(lane, 0));

    public Enemy? HatchReadyEnemy(Func<int, Enemy> createEnemy)
        => HatchReadyEnemyWithIdentity(egg => createEnemy(egg.EdgeIndex));

    // Hatch consumes the oldest ready Egg; the factory receives the Egg so Tanker-mode identity
    // (OriginalSlotId/CargoUnitId) can be transferred onto the hatched enemy.
    public Enemy? HatchReadyEnemyWithIdentity(Func<Egg, Enemy> createEnemy)
    {
        int eggIndex = eggs.FindIndex(egg => egg.State == EggState.ReadyToHatch);
        if (eggIndex < 0)
            return null;

        Egg egg = eggs[eggIndex];
        Enemy enemy = createEnemy(egg);
        eggs.RemoveAt(eggIndex);
        return enemy;
    }

    public bool IsComplete(int activeFlippers) =>
        UsesProductionLedger
            ? Level3Ledger!.UnresolvedOriginalIds.Count == 0 &&
              Level3Ledger.UnresolvedCargoIds.Count == 0 &&
              ReserveEggs == 0 && Level3CargoReserveEggs == 0 &&
              eggs.Count == 0 && activeFlippers == 0
            : EnemiesDestroyed + EnemiesRimCleared == EnemySupply &&
              ReserveEggs == 0 && eggs.Count == 0 && activeFlippers == 0;

    public bool IsPlayableLane(int lane) =>
        (uint)lane < (uint)PlayableLaneCount;

    public bool IsOpenEndpoint(int lane)
    {
        if (!IsPlayableLane(lane))
            throw new ArgumentOutOfRangeException(nameof(lane));
        return !Continuous && (lane == 0 || lane == PlayableLaneCount - 1);
    }

    // Delta is in lane-index order; closed tubes wrap while open endpoints have no neighbor.
    public bool TryGetAdjacentLane(int lane, int laneIndexDelta, out int adjacentLane)
    {
        if (!IsPlayableLane(lane))
            throw new ArgumentOutOfRangeException(nameof(lane));
        if (laneIndexDelta is not (-1 or 1))
            throw new ArgumentOutOfRangeException(nameof(laneIndexDelta));

        int candidate = lane + laneIndexDelta;
        if (Continuous)
            candidate = (candidate + PlayableLaneCount) % PlayableLaneCount;
        if (!IsPlayableLane(candidate))
        {
            adjacentLane = -1;
            return false;
        }

        adjacentLane = candidate;
        return true;
    }

    // These are vertex-neighbor lookups used by pivot geometry, not lane traversal.
    // An open endpoint has no vertex beyond it; closed definitions retain modulo behavior.
    public int NextEdge(int edge)
    {
        if ((uint)edge >= (uint)Definition.Points.Count)
            throw new ArgumentOutOfRangeException(nameof(edge));
        return Continuous
            ? (edge + 1) % Definition.Points.Count
            : edge + 1 < Definition.Points.Count ? edge + 1 : -1;
    }

    public int PreviousEdge(int edge)
    {
        if ((uint)edge >= (uint)Definition.Points.Count)
            throw new ArgumentOutOfRangeException(nameof(edge));
        return Continuous
            ? (edge - 1 + Definition.Points.Count) % Definition.Points.Count
            : edge > 0 ? edge - 1 : -1;
    }

    // Sign convention matches Flipper pivots: +1 means stepping toward PreviousEdge (decreasing
    // index), -1 toward NextEdge; wrap-around distances count correctly on the closed tube.
    // Equidistant ties resolve to +1; regression tests pin these rules for Flipper pathing.
    public int FindShortestDirection(int fromEdge, int toEdge)
    {
        if (!IsPlayableLane(fromEdge))
            throw new ArgumentOutOfRangeException(nameof(fromEdge));
        if (!IsPlayableLane(toEdge))
            throw new ArgumentOutOfRangeException(nameof(toEdge));
        if (!Continuous)
            return toEdge > fromEdge ? -1 : 1;

        int edgeCount = PlayableLaneCount;
        int clockwise = (toEdge - fromEdge + edgeCount) % edgeCount;
        int counterclockwise = (fromEdge - toEdge + edgeCount) % edgeCount;
        return clockwise < counterclockwise ? -1 : 1;
    }

    // Literal Incitti FindShortDir for the existing 16-lane reference scenarios. Keep the
    // established Level 1 tie policy above separate: same-lane ties here consume one RNG call.
    public int FindReferenceShortestDirection(int fromEdge, int toEdge,
        Func<int, int, int>? randomInclusive)
    {
        int direction = -(toEdge - fromEdge);
        direction = Continuous && Math.Abs(direction) > 8
            ? -Math.Sign(direction)
            : Math.Sign(direction);
        if (direction != 0)
            return direction;

        ArgumentNullException.ThrowIfNull(randomInclusive);
        return 1 - randomInclusive(0, 1) * 2;
    }

    // Legacy lane-heading helper retained for callers that inspect the original C# calculation.
    public float CalculateEdgeTurnAngle(int sourceEdge, int destinationEdge)
    {
        IReadOnlyList<Vector2> points = Definition.Points;
        Vector2 sourceVector = points[NextEdge(sourceEdge)] - points[sourceEdge];
        Vector2 destinationVector = points[NextEdge(destinationEdge)] - points[destinationEdge];
        float sourceAngle = MathF.Atan2(sourceVector.Y, sourceVector.X);
        float destinationAngle = MathF.Atan2(destinationVector.Y, destinationVector.X);
        float difference = MathF.Abs(NormalizeAngleDegrees(
            (destinationAngle - sourceAngle) * 180 / MathF.PI));
        return difference > 180 ? 360 - difference : difference;
    }

    public DirectedLaneTransition CalculateDirectedLaneTransition(
        int sourceLane, int destinationLane, int direction)
    {
        if (direction is not (-1 or 1))
            throw new ArgumentOutOfRangeException(nameof(direction));

        IReadOnlyList<Vector2> points = Definition.Points;
        if ((uint)sourceLane >= (uint)PlayableLaneCount)
            throw new ArgumentOutOfRangeException(nameof(sourceLane));

        int laneIndexDelta = direction > 0 ? -1 : 1;
        if (!TryGetAdjacentLane(sourceLane, laneIndexDelta, out int expectedDestination) ||
            destinationLane != expectedDestination)
            throw new ArgumentException(
                "A directed lane transition must connect the adjacent lane selected by its direction.",
                nameof(destinationLane));

        int hingeVertex;
        int sourceFreeVertex;
        int destinationFreeVertex;
        bool hingeIsStart;
        if (direction > 0)
        {
            hingeVertex = sourceLane;
            sourceFreeVertex = NextEdge(sourceLane);
            destinationFreeVertex = PreviousEdge(sourceLane);
            hingeIsStart = false;
        }
        else
        {
            hingeVertex = NextEdge(sourceLane);
            sourceFreeVertex = sourceLane;
            destinationFreeVertex = NextEdge(hingeVertex);
            hingeIsStart = true;
        }

        Vector2 previous = points[PreviousEdge(hingeVertex)];
        Vector2 hinge = points[hingeVertex];
        Vector2 next = points[NextEdge(hingeVertex)];
        int windingSign = Continuous
            ? CalculatePolygonWindingSign(points, sourceLane)
            : 0;
        float hingeAngle = Continuous
            ? CalculateInteriorVertexAngle(previous, hinge, next, windingSign)
            : CalculateReferenceVertexAngle(previous, hinge, next);
        float signedSweep = direction > 0 ? -hingeAngle : hingeAngle;
        // Open tubes have no enclosed web side; preserve their existing directed spatial convention.
        float spatialSweep = Continuous ? direction * windingSign * hingeAngle : signedSweep;
        RomFlipperAnglePath? romAnglePath = TryGetRomSharedCenterAnglePath(
            points, sourceLane, destinationLane, direction, hingeVertex);
        return new DirectedLaneTransition(
            sourceLane,
            destinationLane,
            direction,
            hingeVertex,
            sourceFreeVertex,
            destinationFreeVertex,
            hingeIsStart,
            signedSweep,
            spatialSweep,
            romAnglePath);
    }

    public float CalculateFlipperTurnAngle(int sourceEdge, int destinationEdge) =>
        Configuration.FlipperPivotMode switch
        {
            FlipperPivotGeometry.LegacyLaneTurn =>
                CalculateEdgeTurnAngle(sourceEdge, destinationEdge),
            FlipperPivotGeometry.EndpointHinge =>
                CalculateDirectedLaneTransition(
                    sourceEdge, destinationEdge, GetTransitionDirection(sourceEdge, destinationEdge))
                    .SweepMagnitudeDegrees,
            _ => throw new InvalidOperationException("The configured Flipper pivot geometry is unsupported.")
        };

    public float CalculateFlipperTurnAngle(int sourceEdge, int destinationEdge, int direction) =>
        Configuration.FlipperPivotMode switch
        {
            FlipperPivotGeometry.LegacyLaneTurn =>
                CalculateEdgeTurnAngle(sourceEdge, destinationEdge),
            FlipperPivotGeometry.EndpointHinge =>
                CalculateDirectedLaneTransition(sourceEdge, destinationEdge, direction)
                    .SweepMagnitudeDegrees,
            _ => throw new InvalidOperationException("The configured Flipper pivot geometry is unsupported.")
        };

    public float CalculateEndpointHingeRotationDegrees(int sourceEdge, int destinationEdge)
    {
        if (Configuration.FlipperPivotMode != FlipperPivotGeometry.EndpointHinge)
            throw new InvalidOperationException("Endpoint-hinge angles require the configured endpoint-hinge geometry.");

        return CalculateDirectedLaneTransition(
            sourceEdge, destinationEdge, GetTransitionDirection(sourceEdge, destinationEdge)).SignedSweepDegrees;
    }

    public (Vector2 Start, Vector2 End) CalculateFlipperPivotEndpoints(
        int sourceEdge, int destinationEdge, float progress)
        => CalculateFlipperPivotEndpoints(
            sourceEdge, destinationEdge, GetTransitionDirection(sourceEdge, destinationEdge), progress);

    public (Vector2 Start, Vector2 End) CalculateFlipperPivotEndpoints(
        int sourceEdge, int destinationEdge, int direction, float progress)
        => CalculateFlipperPivotEndpoints(
            CalculateDirectedLaneTransition(sourceEdge, destinationEdge, direction), progress);

    public (Vector2 Start, Vector2 End) CalculateFlipperPivotEndpoints(
        DirectedLaneTransition transition, float progress)
    {
        if (Configuration.FlipperPivotMode != FlipperPivotGeometry.EndpointHinge)
            throw new InvalidOperationException("Endpoint-hinge endpoints require the configured endpoint-hinge geometry.");
        if (!float.IsFinite(progress))
            throw new ArgumentOutOfRangeException(nameof(progress));

        IReadOnlyList<Vector2> points = Definition.Points;
        DirectedLaneTransition expected = CalculateDirectedLaneTransition(
            transition.SourceLane, transition.DestinationLane, transition.Direction);
        if (transition != expected)
            throw new ArgumentException("The transition does not match this Level's geometry.", nameof(transition));

        progress = Math.Clamp(progress, 0, 1);
        Vector2 pivot = points[transition.HingeVertex];
        Vector2 moving = points[transition.SourceFreeVertex];
        Vector2 destination = points[transition.DestinationFreeVertex];
        if (progress == 0)
            return (points[transition.SourceLane], points[NextEdge(transition.SourceLane)]);
        if (progress == 1)
            return transition.HingeIsStart
                ? (pivot, destination)
                : (destination, pivot);

        Vector2 initialVector = moving - pivot;
        Vector2 destinationVector = destination - pivot;
        float sweepDegrees = transition.RomAnglePath?.HostSweepDegrees ??
            transition.SpatialSweepDegrees;
        float angle = sweepDegrees * progress * MathF.PI / 180;
        float sin = MathF.Sin(angle);
        float cos = MathF.Cos(angle);
        Vector2 rotated = new(
            initialVector.X * cos - initialVector.Y * sin,
            initialVector.X * sin + initialVector.Y * cos);
        float radius = initialVector.Length() +
            (destinationVector.Length() - initialVector.Length()) * progress;
        if (Continuous && transition.RomAnglePath is null)
        {
            // Narrow concave sections can otherwise let an inward ray cross the far rim.
            radius = MathF.Min(radius, CalculateFirstPolygonBoundaryDistance(
                pivot, Vector2.Normalize(rotated)));
        }
        rotated = Vector2.Normalize(rotated) * radius;
        Vector2 movedEndpoint = pivot + rotated;

        return transition.HingeIsStart
            ? (pivot, movedEndpoint)
            : (movedEndpoint, pivot);
    }

    private RomFlipperAnglePath? TryGetRomSharedCenterAnglePath(
        IReadOnlyList<Vector2> points,
        int sourceLane,
        int destinationLane,
        int direction,
        int hingeVertex)
    {
        IReadOnlyList<byte>? laneAngles = Configuration.RomFlipperLaneAngles;
        if (!Continuous || laneAngles is null)
            return null;
        if (laneAngles.Count != PlayableLaneCount)
            throw new InvalidOperationException(
                "ROM Flipper angle metadata must match the playable lane count.");

        Vector2 sharedVertex = points[hingeVertex];
        bool repeatedVertex = false;
        for (int vertex = 0; vertex < points.Count; vertex++)
        {
            if (vertex != hingeVertex && points[vertex] == sharedVertex)
            {
                repeatedVertex = true;
                break;
            }
        }

        if (!repeatedVertex ||
            !LaneTouchesVertex(sourceLane, sharedVertex) ||
            !LaneTouchesVertex(destinationLane, sharedVertex))
            return null;

        return RomFlipperAnglePath.Create(
            sourceLane, destinationLane, direction, laneAngles);

        bool LaneTouchesVertex(int lane, Vector2 vertex) =>
            points[lane] == vertex || points[NextEdge(lane)] == vertex;
    }

    public float CalculateLaneTransitionAngle(int sourceLane, int destinationLane)
    {
        int direction = GetTransitionDirection(sourceLane, destinationLane);
        return CalculateDirectedLaneTransition(sourceLane, destinationLane, direction)
            .SweepMagnitudeDegrees;
    }

    private int GetTransitionDirection(int sourceLane, int destinationLane)
    {
        if (TryGetAdjacentLane(sourceLane, -1, out int previous) &&
            destinationLane == previous)
            return 1;
        if (TryGetAdjacentLane(sourceLane, 1, out int next) &&
            destinationLane == next)
            return -1;
        throw new ArgumentException("Flipper pivots must connect adjacent lanes.", nameof(destinationLane));
    }

    private static float CalculateInteriorVertexAngle(
        Vector2 previous, Vector2 hinge, Vector2 next, int windingSign)
    {
        Vector2 incoming = hinge - previous;
        Vector2 outgoing = next - hinge;
        if (incoming.LengthSquared() == 0 || outgoing.LengthSquared() == 0 ||
            !float.IsFinite(incoming.X) || !float.IsFinite(incoming.Y) ||
            !float.IsFinite(outgoing.X) || !float.IsFinite(outgoing.Y))
            throw new InvalidOperationException("Directed transitions require finite, nonzero endpoint rays.");

        float signedTurn = MathF.Atan2(Cross(incoming, outgoing), Vector2.Dot(incoming, outgoing)) *
            180 / MathF.PI;
        float interiorAngle = 180 - windingSign * signedTurn;
        if (!float.IsFinite(interiorAngle) || interiorAngle <= 0 || interiorAngle >= 360)
            throw new InvalidOperationException("Directed transitions require a finite, nondegenerate polygon vertex.");
        return interiorAngle;
    }

    private float CalculateFirstPolygonBoundaryDistance(Vector2 origin, Vector2 rayDirection)
    {
        IReadOnlyList<Vector2> points = Definition.Points;
        float nearestDistance = float.PositiveInfinity;
        for (int index = 0; index < points.Count; index++)
        {
            Vector2 start = points[index];
            Vector2 edge = points[(index + 1) % points.Count] - start;
            Vector2 offset = start - origin;
            float denominator = Cross(rayDirection, edge);
            if (MathF.Abs(denominator) < 0.000001f)
            {
                if (MathF.Abs(Cross(offset, rayDirection)) < 0.0001f)
                {
                    float startDistance = Vector2.Dot(offset, rayDirection);
                    float endDistance = Vector2.Dot(offset + edge, rayDirection);
                    if (startDistance > 0.0001f)
                        nearestDistance = MathF.Min(nearestDistance, startDistance);
                    if (endDistance > 0.0001f)
                        nearestDistance = MathF.Min(nearestDistance, endDistance);
                }

                continue;
            }

            float distance = Cross(offset, edge) / denominator;
            float edgeProgress = Cross(offset, rayDirection) / denominator;
            if (distance > 0.0001f && edgeProgress >= -0.0001f && edgeProgress <= 1.0001f)
                nearestDistance = MathF.Min(nearestDistance, distance);
        }

        if (!float.IsFinite(nearestDistance))
            throw new InvalidOperationException("An inward pivot ray did not intersect its closed tube polygon.");

        return nearestDistance;
    }

    private static float CalculateReferenceVertexAngle(Vector2 previous, Vector2 hinge, Vector2 next)
    {
        Vector2 previousRay = previous - hinge;
        Vector2 nextRay = next - hinge;
        if (previousRay.LengthSquared() == 0 || nextRay.LengthSquared() == 0 ||
            !float.IsFinite(previousRay.X) || !float.IsFinite(previousRay.Y) ||
            !float.IsFinite(nextRay.X) || !float.IsFinite(nextRay.Y))
            throw new InvalidOperationException("Directed transitions require finite, nonzero endpoint rays.");

        float angle = ReferenceAtan2Degrees(
            Cross(previousRay, nextRay), Vector2.Dot(previousRay, nextRay));
        if (angle == 0)
            angle = 180;
        if (angle != 180)
        {
            float rotation = angle < 90 ? -(179 - angle) : -1;
            float radians = rotation * MathF.PI / 180;
            float sin = MathF.Sin(radians);
            float cos = MathF.Cos(radians);
            Vector2 rotatedPreviousRay = new(
                previousRay.X * cos - previousRay.Y * sin,
                previousRay.X * sin + previousRay.Y * cos);
            float rotatedAngle = ReferenceAtan2Degrees(
                Cross(rotatedPreviousRay, nextRay),
                Vector2.Dot(rotatedPreviousRay, nextRay));
            if (rotatedAngle > 90)
                angle = 360 - angle;
        }

        return MathF.Abs(angle % 360);
    }

    private static float ReferenceAtan2Degrees(float opposite, float adjacent)
    {
        float angle = MathF.Abs(adjacent) < 0.0001f
            ? 90
            : MathF.Abs(MathF.Atan(opposite / adjacent)) * 180 / MathF.PI;
        if (adjacent < 0)
            angle = 180 - angle;
        if (opposite < 0)
            angle = -angle;
        return angle;
    }

    private static float Cross(Vector2 left, Vector2 right) => left.X * right.Y - left.Y * right.X;

    private static int CalculatePolygonWindingSign(
        IReadOnlyList<Vector2> points, int laneIndex)
    {
        double twiceArea = 0;
        for (int index = 0; index < points.Count; index++)
        {
            Vector2 current = points[index];
            Vector2 next = points[(index + 1) % points.Count];
            twiceArea += (double)current.X * next.Y - (double)current.Y * next.X;
        }

        if (!double.IsFinite(twiceArea) || Math.Abs(twiceArea) < 0.0001)
        {
            // Genuine row-8 Level 11 is a collinear open-tube outline. It has no
            // arcade winding area. PROJECT TRANSLATION: increasing lane order reads
            // left-to-right on this horizontal geometry, so select the sign that
            // maps clockwise physical spinner movement to logical lane-left movement.
            if (points.All(point => Math.Abs(point.Y - points[0].Y) < 0.0001f))
                return -1;

            int lobeWinding = CalculateLaneLobeWindingSign(points, laneIndex);
            if (lobeWinding != 0)
                return lobeWinding;

            throw new InvalidOperationException(
                "Winding-dependent movement requires a finite nondegenerate outline or a closed lobe for the lane.");
        }

        // The same winding sign classifies convex/reflex turns and selects the inward spatial arc.
        return Math.Sign(twiceArea);
    }

    internal static int CalculateLaneLobeWindingSign(
        IReadOnlyList<Vector2> points, int laneIndex)
    {
        // A repeated ROM vertex splits the ordered closed walk into component loops.
        // Level 16's lobes have opposite areas, so a transition follows its source lane's loop.
        int pointCount = points.Count;
        if ((uint)laneIndex >= (uint)pointCount)
            throw new ArgumentOutOfRangeException(nameof(laneIndex));

        for (int first = 0; first < pointCount; first++)
        {
            for (int repeated = first + 2; repeated < pointCount; repeated++)
            {
                if (points[first] != points[repeated])
                    continue;

                bool laneIsInFirstLobe =
                    laneIndex >= first && laneIndex < repeated;
                bool laneIsInSecondLobe =
                    laneIndex >= repeated || laneIndex < first;
                if (!laneIsInFirstLobe && !laneIsInSecondLobe)
                    continue;

                double lobeTwiceArea = 0;
                if (laneIsInFirstLobe)
                {
                    for (int index = first; index < repeated; index++)
                        lobeTwiceArea += CrossProductsDouble(points[index], points[index + 1]);
                }
                else
                {
                    for (int index = repeated; index < pointCount - 1; index++)
                        lobeTwiceArea += CrossProductsDouble(points[index], points[index + 1]);
                    lobeTwiceArea += CrossProductsDouble(points[pointCount - 1], points[0]);
                    for (int index = 0; index < first; index++)
                        lobeTwiceArea += CrossProductsDouble(points[index], points[index + 1]);
                }

                if (double.IsFinite(lobeTwiceArea) && Math.Abs(lobeTwiceArea) >= 0.0001)
                    return Math.Sign(lobeTwiceArea);
            }
        }

        return 0;
    }

    private static double CrossProductsDouble(Vector2 left, Vector2 right) =>
        (double)left.X * right.Y - (double)left.Y * right.X;

    private static float NormalizeAngleDegrees(float angle)
    {
        while (angle < 0) angle += 360;
        while (angle >= 360) angle -= 360;
        return angle;
    }
}
