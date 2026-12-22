using Tempest.Game.Levels;

namespace Tempest.Game.Gameplay;

public enum PulsarState
{
    Climbing = 0,
    Flipping = 1,
    FlippingWithoutClimb = 2,
    LanePause = 3,
    Descending = 4,
    RimPause = 5,
    Terminal = 7
}

public enum PulsarCollision
{
    None,
    Rim,
    PulsingLane
}

public enum PulsarMaterializationPolicy
{
    SafeCycleStart
}

public readonly record struct PulsarForecast(
    int Lane,
    float Height,
    PulsarState State,
    float TurnAngle,
    float TotalTurnAngle);

public readonly record struct PulsarBehaviorConfiguration(
    int CycleUpdates,
    int HazardUpdates,
    int LaneWarningPhaseUpdates,
    PulsarMaterializationPolicy MaterializationPolicy,
    bool BlockLaneFlipInitiationDuringHazard)
{
    public const int SimulationUpdatesPerSecond = 60;

    public static PulsarBehaviorConfiguration ProductionLevels17To32 { get; } =
        new(120, 16, 2, PulsarMaterializationPolicy.SafeCycleStart, true);

    public int SafeUpdates => CycleUpdates - HazardUpdates;

    public double AudioTargetDurationMilliseconds =>
        HazardUpdates * 1000.0 / SimulationUpdatesPerSecond;
}

/// <summary>
/// Shared production and diagnostic Pulsar actor. Its state machine keeps the source's numeric
/// states and literal thresholds; the shared pulse clock belongs to TempestGame.
/// </summary>
public sealed class Pulsar : Enemy
{
    public const int PulseFlipSpeed = 12;
    // At source lv=16, all operands are Int: 20-(16/6)=18 and 16-(16/6)=14.
    public const int LanePauseDuration = 18;
    public const int RimPauseDuration = 14;
    private PulsarState oldState;

    public Pulsar(
        int edgeIndex = 0,
        float height = 0,
        int originalSlotId = -1,
        PulsarMovementConfiguration? movementConfiguration = null,
        int cargoUnitId = -1)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(edgeIndex);
        ArgumentOutOfRangeException.ThrowIfNegative(height);
        if (height > Level.Depth)
            throw new ArgumentOutOfRangeException(nameof(height));
        if (cargoUnitId < -1)
            throw new ArgumentOutOfRangeException(nameof(cargoUnitId));
        if (originalSlotId >= 0 && cargoUnitId >= 0)
            throw new ArgumentException(
                "A Pulsar cannot represent both an original and a Tanker cargo identity.");

        PulsarMovementConfiguration movement = movementConfiguration ??
            PulsarMovementConfiguration.Level17Compatibility;
        if (!float.IsFinite(movement.FixedSpeed) || movement.FixedSpeed <= 0 ||
            !float.IsFinite(movement.DeepSideTowardRimSpeed) ||
            movement.DeepSideTowardRimSpeed <= 0 ||
            movement.ThresholdHeight is float threshold &&
            (!float.IsFinite(threshold) || threshold < 0 || threshold > Level.Depth))
            throw new ArgumentOutOfRangeException(nameof(movementConfiguration));

        EdgeIndex = edgeIndex;
        Height = height;
        OriginalSlotId = originalSlotId;
        MovementConfiguration = movement;
        CargoUnitId = cargoUnitId;
    }

    public PulsarState State { get; private set; }
    public int OriginalSlotId { get; private set; }
    public int CargoUnitId { get; }
    public bool IsTankerCargo => CargoUnitId >= 0;
    public PulsarMovementConfiguration MovementConfiguration { get; }
    public PulsarState ResumeState => oldState;
    public int TimeToFlip { get; private set; }
    public int PauseTicks { get; private set; }
    public int Direction { get; private set; }
    public int? RimPursuitDirection { get; private set; }
    public float TurnAngle { get; private set; }
    public float TotalTurnAngle { get; private set; }
    public DirectedLaneTransition? ActiveTransition { get; private set; }

    public IReadOnlyList<PulsarForecast> PredictTrajectory(
        Level level, int playerEdge, int updates,
        Func<int, bool>? laneFlipInitiationBlockedAtUpdate = null,
        bool hurryUp = false,
        int? pendingGenericOriginalCount = null)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentOutOfRangeException.ThrowIfNegative(updates);

        Pulsar predicted = (Pulsar)MemberwiseClone();
        PulsarForecast[] trajectory = new PulsarForecast[updates + 1];
        trajectory[0] = predicted.ToForecast();
        for (int update = 1; update <= updates; update++)
        {
            bool blocked =
                laneFlipInitiationBlockedAtUpdate?.Invoke(update) ?? false;
            if (RequiresUncertainStateDecision(
                    predicted, level, pendingGenericOriginalCount,
                    blocked))
            {
                // Do not invent a future random branch: hold the last established state.
                Array.Fill(trajectory, trajectory[update - 1],
                    update, trajectory.Length - update);
                break;
            }

            predicted.Update(
                level, playerEdge, (_, maximum) => maximum, hurryUp,
                pendingGenericOriginalCount, blocked);
            trajectory[update] = predicted.ToForecast();
        }
        return trajectory;
    }

    public static Pulsar CreateTankerCargo(
        TankerCargoSpawn cargo,
        int cargoUnitId,
        PulsarMovementConfiguration movementConfiguration) =>
        new(cargo.SourceLane, cargo.Height,
            movementConfiguration: movementConfiguration,
            cargoUnitId: cargoUnitId);

    public static Pulsar CreateFreshTankerCargo(
        int edgeIndex,
        int cargoUnitId,
        PulsarMovementConfiguration movementConfiguration) =>
        new(edgeIndex, movementConfiguration: movementConfiguration,
            cargoUnitId: cargoUnitId);

    public void Update(Level level, int playerEdge, Func<int, int, int> randomInclusive,
        bool hurryUp = false, int? pendingGenericOriginalCount = null,
        bool laneFlipInitiationBlocked = false)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(randomInclusive);
        TimeToFlip++;

        switch (State)
        {
            case PulsarState.Climbing:
                if (Height < Level.Depth)
                {
                    Height = MoveTowardRim(Height, Level.Depth);
                    // The counter is incremented first, so the strict >50 decision is update 51.
                    if (!laneFlipInitiationBlocked &&
                        TimeToFlip > level.Configuration.PulsarLaneFlipIntervalTicks)
                    {
                        if (randomInclusive(0, 1) == 1)
                            BeginLanePause(PulsarState.Flipping);
                        else
                            BeginRimPause(PulsarState.Climbing);
                    }
                }
                else
                {
                    Height = Level.Depth;
                    // Source rimit redirects only the top decision; Pulsars keep one-unit motion.
                    if (!laneFlipInitiationBlocked &&
                        (randomInclusive(0, 1) == 1 || hurryUp))
                        BeginLanePause(PulsarState.Flipping);
                    else if (!laneFlipInitiationBlocked)
                        BeginRimPause(PulsarState.Descending);
                }
                if (Height >= Level.Depth && RimPursuitDirection.HasValue)
                    Direction = RimPursuitDirection.Value;
                else
                    Direction = level.FindReferenceShortestDirection(EdgeIndex, playerEdge, randomInclusive);

                // Arcade pursuit stays committed even though Incitti resamples while climbing.
                if (Height >= Level.Depth && State == PulsarState.LanePause &&
                    oldState == PulsarState.Flipping)
                    RimPursuitDirection ??= Direction;
                else if (Height >= Level.Depth && State == PulsarState.RimPause &&
                    oldState == PulsarState.Descending)
                    RimPursuitDirection = null;
                break;

            case PulsarState.Descending:
                if (Height > 0)
                    Height = MathF.Max(0, Height - MovementConfiguration.FixedSpeed);

                bool reverseTowardRim = false;
                if (MovementConfiguration.ThresholdHeight is float threshold)
                {
                    if (pendingGenericOriginalCount is null)
                        throw new InvalidOperationException(
                            "Threshold-aware Pulsar movement requires the shared pending-supply count.");
                    reverseTowardRim = pendingGenericOriginalCount == 0 || Height <= threshold;
                }

                if (reverseTowardRim)
                    State = PulsarState.Climbing;
                else if (Height > 0)
                {
                    if (!laneFlipInitiationBlocked &&
                        TimeToFlip > level.Configuration.PulsarLaneFlipIntervalTicks)
                    {
                        if (randomInclusive(0, 1) == 1)
                            BeginLanePause(PulsarState.Flipping);
                        else
                            BeginRimPause(PulsarState.Descending);
                    }
                }
                else
                {
                    Height = 0;
                    if (!laneFlipInitiationBlocked &&
                        randomInclusive(0, 1) == 1)
                        BeginLanePause(PulsarState.Flipping);
                    else if (!laneFlipInitiationBlocked)
                        BeginRimPause(PulsarState.Climbing);
                }
                Direction = level.FindReferenceShortestDirection(EdgeIndex, playerEdge, randomInclusive);
                RimPursuitDirection = null;
                break;

            case PulsarState.Flipping:
            case PulsarState.FlippingWithoutClimb:
                DirectedLaneTransition transition = ActiveTransition ??
                    throw new InvalidOperationException("A Pulsar flip requires an active directed transition.");
                TurnAngle += PulseFlipSpeed;
                if (State == PulsarState.Flipping && Height < Level.Depth)
                    Height = MoveTowardRim(Height, Level.Depth);

                TotalTurnAngle = transition.SweepMagnitudeDegrees;
                if (TurnAngle >= TotalTurnAngle)
                {
                    TurnAngle = 0;
                    ActiveTransition = null;
                    oldState = PulsarState.Climbing;
                    State = PulsarState.RimPause;
                    PauseTicks = RimPauseDuration;
                }
                break;

            case PulsarState.LanePause:
                if (laneFlipInitiationBlocked)
                    break;
                if (--PauseTicks <= 0)
                {
                    TimeToFlip = 0;
                    State = oldState;
                    int sourceEdge = EdgeIndex;
                    MoveToAdjacentEdge(level);
                    ActiveTransition = level.CalculateDirectedLaneTransition(
                        sourceEdge, EdgeIndex, Direction);
                    TotalTurnAngle = ActiveTransition.Value.SweepMagnitudeDegrees;
                }
                break;

            case PulsarState.RimPause:
                if (--PauseTicks <= 0)
                {
                    TimeToFlip = 0;
                    State = oldState;
                }
                break;

            case PulsarState.Terminal:
                break;
        }
    }

    public bool IsHitBy(Shot shot)
    {
        float separation = Height - shot.Height;
        return shot.EdgeIndex == EdgeIndex && separation > 0 && separation < 16;
    }

    public PulsarCollision CheckPlayerCollision(
        Player player,
        bool pulsing,
        bool useSharedPulseEligibility = false)
    {
        if (player.EdgeIndex != EdgeIndex)
            return PulsarCollision.None;

        if (Level.Depth - Height < 8)
        {
            if (State is not (PulsarState.Flipping or PulsarState.FlippingWithoutClimb) ||
                IsWithinFlipKillAngle(TotalTurnAngle, TurnAngle))
                return PulsarCollision.Rim;

            return PulsarCollision.None;
        }

        bool inPulseRegion = useSharedPulseEligibility
            ? IsLanePulsing(Height, pulsing)
            : MovementConfiguration.ThresholdHeight is not float threshold ||
                Height > threshold;
        return pulsing && inPulseRegion &&
            State is PulsarState.Climbing or PulsarState.Descending
            ? PulsarCollision.PulsingLane
            : PulsarCollision.None;
    }

    public void BeginRimPlayerKill() => State = PulsarState.Terminal;

    public override bool TryZap(int delay) => AcceptZap(delay);

    public static bool IsWithinFlipKillAngle(float totalAngle, float angle) =>
        MathF.Abs(totalAngle - angle) < 30;

    public static bool IsLanePulsing(float height, bool pulsing) => height > 16 && pulsing;

    public static bool IsDestructivelyEligible(Pulsar pulsar, bool pulsing) =>
        IsLanePulsing(pulsar.Height, pulsing) &&
        pulsar.State is PulsarState.Climbing or PulsarState.Descending or
            PulsarState.RimPause;

    public override void Update() { }

    private PulsarForecast ToForecast() =>
        new(EdgeIndex, Height, State, TurnAngle, TotalTurnAngle);

    private static bool RequiresUncertainStateDecision(
        Pulsar pulsar,
        Level level,
        int? pendingGenericOriginalCount,
        bool laneFlipInitiationBlocked)
    {
        if (laneFlipInitiationBlocked)
            return false;

        bool flipIntervalElapsed =
            pulsar.TimeToFlip + 1 >
            level.Configuration.PulsarLaneFlipIntervalTicks;
        switch (pulsar.State)
        {
            case PulsarState.Climbing:
                return pulsar.Height >= Level.Depth ?
                    true :
                    flipIntervalElapsed;
            case PulsarState.Descending:
                if (pulsar.MovementConfiguration.ThresholdHeight is float threshold)
                {
                    if (pendingGenericOriginalCount is null)
                        return true;
                    float nextHeight =
                        MathF.Max(0,
                            pulsar.Height - pulsar.MovementConfiguration.FixedSpeed);
                    if (pendingGenericOriginalCount == 0 || nextHeight <= threshold)
                        return false;
                }
                return pulsar.Height > 0 && flipIntervalElapsed ||
                    pulsar.Height <= pulsar.MovementConfiguration.FixedSpeed;
            default:
                return false;
        }
    }

    private float MoveTowardRim(float height, float depth)
    {
        float speed = MovementConfiguration.ThresholdHeight is float threshold &&
            height <= threshold
            ? MovementConfiguration.DeepSideTowardRimSpeed
            : MovementConfiguration.FixedSpeed;
        return MathF.Min(depth, height + speed);
    }

    private void BeginLanePause(PulsarState resume)
    {
        oldState = resume;
        State = PulsarState.LanePause;
        ActiveTransition = null;
        PauseTicks = LanePauseDuration;
        TimeToFlip = 0;
    }

    private void BeginRimPause(PulsarState resume)
    {
        oldState = resume;
        State = PulsarState.RimPause;
        PauseTicks = RimPauseDuration;
        TimeToFlip = 0;
    }

    private void MoveToAdjacentEdge(Level level)
    {
        int laneIndexDelta = Direction > 0 ? -1 : 1;
        if (!level.TryGetAdjacentLane(EdgeIndex, laneIndexDelta, out int nextLane))
        {
            Direction = -Direction;
            if (RimPursuitDirection.HasValue)
                RimPursuitDirection = Direction;
            laneIndexDelta = -laneIndexDelta;
            if (!level.TryGetAdjacentLane(EdgeIndex, laneIndexDelta, out nextLane))
                throw new InvalidOperationException("A Pulsar has no adjacent playable lane.");
        }

        EdgeIndex = nextLane;
    }

}
