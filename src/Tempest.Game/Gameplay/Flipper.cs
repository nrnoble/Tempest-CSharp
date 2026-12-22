using Tempest.Game.Levels;

namespace Tempest.Game.Gameplay;

// Climbing: rises up the lane. Pausing: lane/rim pause before an adjacent pivot.
// Flipping: visible pivot to an adjacent lane.
public enum FlipperState
{
    Climbing,
    Pausing,
    Flipping
}

public enum ProgrammedFlipperRouteStep
{
    Disabled,
    LeadIn,
    Start,
    Turning,
    CompletionBoundary,
    RimHandoff,
    Level8Along,
    Level8Start,
    Level8Turning,
    Level8Straight,
    Level8StraightTurning,
    EightAdvanceAlong,
    EightAdvanceTurning,
    Level6Straight,
    Level9Along,
    Level9Turning,
    Level9Straight,
    Level9StraightTurning,
    PlayerRelative87Start,
    PlayerRelative87Turning,
    PlayerRelative87FourAdvance
}

public readonly record struct FlipperForecast(
    int Lane,
    int DestinationLane,
    float Height,
    FlipperState State);

/// <summary>
/// Flipper state machine (Climbing -> Pausing -> Flipping -> Pausing ...). Its arcade shot delay
/// is advanced by TempestGame's separate firing phase, independently of movement state.
/// Ordinary Level 2-test canflip retains its below-rim direction; rim pursuit latches the first
/// selected direction. Level 7's arcade-observed 2-3-2-2-2 route is a separate,
/// configuration-opt-in path and leaves that accepted rim policy intact.
/// The entity never touches game state: lethal contact is reported through
/// <see cref="CompletedIntoPlayer"/> and consumed by TempestGame after player-shot collision.
/// </summary>
public sealed class Flipper : Enemy
{
    private static readonly int[] Level7ObservedFlipCounts = [2, 3, 2, 2, 2];
    private static readonly int[] Repeating24FlipCounts = [2, 3];

    private int programmedPhaseIndex;
    private int programmedFlipsRemaining;
    private ProgrammedFlipperRouteStep programmedRouteStep;
    private bool useLevel5SpikeSensitiveProgram;
    private bool useLevel8ConstantFlipProgram;
    private bool useLevel8StraightCargoProgram;
    private bool useLevel9SpikeSensitiveProgram;
    private bool useLevel9StraightCargoProgram;
    private bool useStraight07Program;
    private int eightAdvanceCount;
    private bool useRepeating24Program;
    private bool usePlayerRelative87Program;
    private int playerRelative87FourAdvanceCount;

    public Flipper(int edge = 0, float height = 0)
    {
        EdgeIndex = edge;
        SourceEdge = edge;
        DestinationEdge = edge;
        Height = height;
        // The ROM initializes shot_delay to zero, so the first eligible fire phase is ready.
        ShotDelayTicks = 0;
        State = FlipperState.Climbing;
    }

    public int SourceEdge { get; private set; }
    public int DestinationEdge { get; private set; }
    public FlipperState State { get; private set; }
    public int PauseTicks { get; private set; }
    public int Direction { get; private set; }
    public int? RimPursuitDirection { get; private set; }
    public float TurnAngle { get; private set; }
    public float TotalTurnAngle { get; private set; }
    public DirectedLaneTransition? ActiveTransition { get; private set; }
    // Single pending-player-collision signal. Set on a direct rim arrival in the player's lane
    // (Incitti CheckPlayerColl: unconditional for a climbing Flipper) and on a pivot completing
    // into the player's lane at full depth. A player who leaves before either moment is safe.
    public bool CompletedIntoPlayer { get; private set; }
    public int ShotDelayTicks { get; private set; }
    // Tanker identity: slot of the original enemy this unit stands for (-1 if none) and cargo
    // unit id (-1 if not Tanker cargo). The two IDs belong to separate ledger namespaces.
    public int OriginalSlotId { get; private set; } = -1;
    public int CargoUnitId { get; private set; } = -1;
    public bool IsTankerCargo => CargoUnitId >= 0;
    public TankerCargoMovementProgram CargoMovementProgram { get; private set; }
    internal int ProgrammedFlipsRemaining => programmedFlipsRemaining;
    public ProgrammedFlipperRouteStep ProgrammedRouteStep => programmedRouteStep;
    internal bool UsesLevel8ConstantFlipProgram => useLevel8ConstantFlipProgram;
    public bool UsesPlayerRelative87Program => usePlayerRelative87Program;
    public int PlayerRelative87FourAdvanceCount => playerRelative87FourAdvanceCount;

    public IReadOnlyList<FlipperForecast> PredictTrajectory(
        Level level, int playerEdge, int updates,
        Func<int, int, int>? randomInclusive = null)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentOutOfRangeException.ThrowIfNegative(updates);

        // Forecast on a private state copy so the Test Player reuses production movement without
        // consuming gameplay RNG or changing the live actor.
        Flipper predicted = (Flipper)MemberwiseClone();
        Func<int, int, int> deterministicRandom =
            randomInclusive ?? ((_, maximum) => maximum);
        FlipperForecast[] trajectory = new FlipperForecast[updates + 1];
        trajectory[0] = predicted.ToForecast();
        for (int update = 1; update <= updates; update++)
        {
            predicted.Update(level, playerEdge, deterministicRandom);
            trajectory[update] = predicted.ToForecast();
        }
        return trajectory;
    }

    private FlipperForecast ToForecast() =>
        new(EdgeIndex, DestinationEdge, Height, State);

    public void Update(Level level, int playerEdge, Func<int, int, int>? randomInclusive = null)
    {
        FlipperConfiguration tuning = level.Configuration.Flipper;
        if ((useStraight07Program && Height < Level.Depth) ||
            (!IsTankerCargo &&
             Height < Level.Depth &&
             level.Configuration.BelowRimFlipperProgram == BelowRimFlipperProgram.Straight07))
        {
            useStraight07Program = true;
            if (Height < Level.Depth)
                Height = MathF.Min(Level.Depth, Height + tuning.ClimbSpeed);
            if (Height >= Level.Depth)
            {
                Height = Level.Depth;
                RimPursuitDirection ??= level.FindReferenceShortestDirection(
                    EdgeIndex, playerEdge, randomInclusive ?? ((_, _) => 0));
                Direction = RimPursuitDirection.Value;
                useStraight07Program = false;
                HandOffToRim(tuning);
            }
            return;
        }
        if (programmedRouteStep == ProgrammedFlipperRouteStep.Disabled &&
            !IsTankerCargo &&
            level.Configuration.BelowRimFlipperProgram ==
                BelowRimFlipperProgram.EightAdvanceTurn)
            InitializeEightAdvanceTurnRoute(
                level.Configuration.ProgrammedFlipperInitialDirection);

        if (programmedRouteStep == ProgrammedFlipperRouteStep.Disabled &&
            !IsTankerCargo &&
            level.Configuration.BelowRimFlipperProgram is
                BelowRimFlipperProgram.Level11Repeating24 or
                BelowRimFlipperProgram.Level16Repeating24)
            InitializeRepeating24Route(
                level.Configuration.ProgrammedFlipperInitialDirection);

        if (programmedRouteStep == ProgrammedFlipperRouteStep.Disabled &&
            !IsTankerCargo &&
            level.Configuration.BelowRimFlipperProgram ==
                BelowRimFlipperProgram.Level12ConstantFlip)
        {
            useLevel8ConstantFlipProgram = true;
            InitializeLevel12ConstantFlipRoute(
                level.Configuration.ProgrammedFlipperInitialDirection);
        }

        if (programmedRouteStep == ProgrammedFlipperRouteStep.Disabled &&
            !IsTankerCargo &&
            level.Configuration.BelowRimFlipperProgram ==
                BelowRimFlipperProgram.Level7ArcadeObserved)
            InitializeProgrammedRoute(level.Configuration.ProgrammedFlipperInitialDirection);

        if (programmedRouteStep == ProgrammedFlipperRouteStep.Disabled &&
            !IsTankerCargo &&
            level.Configuration.BelowRimFlipperProgram ==
                BelowRimFlipperProgram.Level9SpikeSensitive)
            InitializeLevel9SpikeSensitiveRoute(
                level.Configuration.ProgrammedFlipperInitialDirection);

        if (programmedRouteStep == ProgrammedFlipperRouteStep.Disabled &&
            ((!IsTankerCargo &&
              level.Configuration.BelowRimFlipperProgram ==
                BelowRimFlipperProgram.PlayerRelativeFlipAwayFourAdvance) ||
             (IsTankerCargo &&
              CargoMovementProgram ==
                TankerCargoMovementProgram.PlayerRelativeFlipAwayFourAdvance)))
            InitializePlayerRelative87Route(playerEdge);

        if (useLevel9SpikeSensitiveProgram &&
            programmedRouteStep != ProgrammedFlipperRouteStep.RimHandoff)
        {
            UpdateLevel9SpikeSensitiveRoute(level, playerEdge, tuning);
            return;
        }

        if (useLevel9StraightCargoProgram &&
            programmedRouteStep != ProgrammedFlipperRouteStep.RimHandoff)
        {
            UpdateLevel9StraightCargoRoute(level, playerEdge, tuning);
            return;
        }

        if (usePlayerRelative87Program &&
            programmedRouteStep != ProgrammedFlipperRouteStep.RimHandoff)
        {
            UpdatePlayerRelative87Route(level, playerEdge, tuning);
            return;
        }

        if (programmedRouteStep is not
            (ProgrammedFlipperRouteStep.Disabled or ProgrammedFlipperRouteStep.RimHandoff))
        {
            if (useLevel8ConstantFlipProgram || useLevel8StraightCargoProgram)
                UpdateLevel8ConstantFlipRoute(level, playerEdge, tuning);
            else
                UpdateProgrammedRoute(level, playerEdge, tuning);
            return;
        }

        bool canFlip = tuning.CanFlip && (!IsTankerCargo || useLevel5SpikeSensitiveProgram);
        bool spikeGatedProgram = UsesLevel5SpikeSensitiveProgram(level);
        switch (State)
        {
            case FlipperState.Climbing:
                AdvanceClimb(level, playerEdge, tuning, canFlip, spikeGatedProgram,
                    randomInclusive);
                break;

            case FlipperState.Pausing:
                if (spikeGatedProgram && Height < Level.Depth &&
                    !CanStartSpikeGatedLaneChange(level))
                {
                    // $53 keeps moving after a flip; a false current-lane predicate is not a pause.
                    State = FlipperState.Climbing;
                    PauseTicks = 0;
                    AdvanceClimb(level, playerEdge, tuning, canFlip, spikeGatedProgram,
                        randomInclusive);
                    break;
                }

                bool pausedBelowRim = Height < Level.Depth;
                if ((IsTankerCargo || canFlip) && Height < Level.Depth)
                    Height = MathF.Min(Level.Depth, Height + 1);
                PauseTicks--;
                if (PauseTicks <= 0)
                {
                    BeginPivot(level, playerEdge, randomInclusive);
                }
                else if (canFlip && pausedBelowRim && Height >= Level.Depth && EdgeIndex == playerEdge)
                    // A lane pause can arrive at the rim too; active pivots remain safe until complete.
                    CompletedIntoPlayer = true;
                break;

            case FlipperState.Flipping:
                AdvanceTurnAngle(level, tuning);
                if (Height < Level.Depth)
                {
                    Height += tuning.ClimbSpeed;
                    if (Height >= Level.Depth)
                        Height = Level.Depth;
                }
                if (TurnAngle >= TotalTurnAngle)
                    CompletePivot(playerEdge, canFlip && Height < Level.Depth
                        ? tuning.LanePauseTicks
                        : tuning.RimPauseTicks);
                break;
        }
    }

    // Some cargo programs start at the release lane rather than adding a second pivot; all cargo
    // resumes player pursuit at the rim.
    public static Flipper CreateTankerCargo(
        Level level, TankerCargoSpawn cargo, int cargoUnitId,
        bool useLevel7ProgrammedRoute = false,
        bool useLevel5SpikeSensitiveProgram = false,
        bool useLevel8ConstantFlipProgram = false,
        bool useLevel8StraightCargoProgram = false,
        TankerCargoMovementProgram tankerCargoMovementProgram =
            TankerCargoMovementProgram.Existing,
        bool useLevel9SpikeSensitiveProgram = false,
        bool useLevel9StraightCargoProgram = false)
    {
        Flipper flipper = new(cargo.SourceLane, cargo.Height)
        {
            SourceEdge = cargo.SourceLane,
            DestinationEdge = cargo.DestinationLane,
            Direction = cargo.Direction,
            State = FlipperState.Flipping,
            CargoUnitId = cargoUnitId,
            useLevel5SpikeSensitiveProgram = useLevel5SpikeSensitiveProgram,
            useLevel8ConstantFlipProgram = useLevel8ConstantFlipProgram,
            useLevel8StraightCargoProgram = useLevel8StraightCargoProgram,
            useLevel9SpikeSensitiveProgram = useLevel9SpikeSensitiveProgram,
            useLevel9StraightCargoProgram = useLevel9StraightCargoProgram,
            CargoMovementProgram = tankerCargoMovementProgram
        };
        DirectedLaneTransition transition = level.CalculateDirectedLaneTransition(
            cargo.SourceLane, cargo.DestinationLane, cargo.Direction);
        flipper.ActiveTransition = transition;
        flipper.TotalTurnAngle = transition.SweepMagnitudeDegrees;
        if (tankerCargoMovementProgram is TankerCargoMovementProgram.EightAdvanceTurn or
            TankerCargoMovementProgram.Level6Straight07)
            flipper.InitializeCargoMovementRoute(tankerCargoMovementProgram);
        else if (tankerCargoMovementProgram is
            TankerCargoMovementProgram.Level9SpikeSensitive53 or
            TankerCargoMovementProgram.Level9Straight07)
        {
            flipper.useLevel9SpikeSensitiveProgram =
                tankerCargoMovementProgram ==
                    TankerCargoMovementProgram.Level9SpikeSensitive53;
            flipper.useLevel9StraightCargoProgram =
                tankerCargoMovementProgram == TankerCargoMovementProgram.Level9Straight07;
            flipper.programmedRouteStep = flipper.useLevel9SpikeSensitiveProgram
                ? ProgrammedFlipperRouteStep.Level9Turning
                : ProgrammedFlipperRouteStep.Level9StraightTurning;
        }
        else if (tankerCargoMovementProgram == TankerCargoMovementProgram.Repeating24)
        {
            flipper.InitializeRepeating24Route(cargo.Direction);
            // The release pivot is the first turn in the repeating sequence.
            flipper.programmedRouteStep = ProgrammedFlipperRouteStep.Turning;
        }
        else if (tankerCargoMovementProgram == TankerCargoMovementProgram.Straight07)
        {
            flipper.useLevel8StraightCargoProgram = true;
            flipper.InitializeLevel8CargoRoute(cargo.Direction, constantFlipProgram: false);
        }
        else if (tankerCargoMovementProgram ==
            TankerCargoMovementProgram.PlayerRelativeFlipAwayFourAdvance)
            flipper.InitializePlayerRelative87CargoRoute();
        else if (tankerCargoMovementProgram == TankerCargoMovementProgram.Level17Straight07)
        {
            flipper.useStraight07Program = true;
            flipper.State = FlipperState.Climbing;
            flipper.Direction = cargo.Direction;
        }
        else if (tankerCargoMovementProgram != TankerCargoMovementProgram.Existing)
            throw new ArgumentOutOfRangeException(nameof(tankerCargoMovementProgram));
        else if (useLevel8ConstantFlipProgram || useLevel8StraightCargoProgram)
            flipper.InitializeLevel8CargoRoute(cargo.Direction, useLevel8ConstantFlipProgram);
        else if (useLevel7ProgrammedRoute)
            flipper.InitializeProgrammedCargoRoute(cargo.Direction);
        else if (useLevel9SpikeSensitiveProgram)
            flipper.programmedRouteStep = ProgrammedFlipperRouteStep.Level9Turning;
        else if (useLevel9StraightCargoProgram)
            flipper.programmedRouteStep = ProgrammedFlipperRouteStep.Level9StraightTurning;
        return flipper;
    }

    // Ordinary climbing Flipper used when cargo re-enters through a fresh Egg after a life loss.
    public static Flipper CreateFreshTankerCargo(
        int edge, int cargoUnitId, int? programmedDirection = null,
        bool useLevel5SpikeSensitiveProgram = false, int? initialDirection = null,
        bool useLevel9SpikeSensitiveProgram = false,
        TankerCargoMovementProgram tankerCargoMovementProgram =
            TankerCargoMovementProgram.Existing)
    {
        Flipper flipper = new(edge, 0)
        {
            CargoUnitId = cargoUnitId,
            useLevel5SpikeSensitiveProgram = useLevel5SpikeSensitiveProgram,
            useLevel9SpikeSensitiveProgram = useLevel9SpikeSensitiveProgram,
            CargoMovementProgram = tankerCargoMovementProgram
        };
        if (programmedDirection is int direction)
            flipper.InitializeProgrammedRoute(direction);
        else if (useLevel9SpikeSensitiveProgram)
        {
            flipper.Direction = initialDirection ?? 1;
            flipper.programmedRouteStep = ProgrammedFlipperRouteStep.Level9Along;
        }
        else if (tankerCargoMovementProgram == TankerCargoMovementProgram.EightAdvanceTurn)
            flipper.InitializeEightAdvanceTurnRoute(initialDirection ?? 1);
        else if (tankerCargoMovementProgram ==
            TankerCargoMovementProgram.PlayerRelativeFlipAwayFourAdvance)
            flipper.InitializePlayerRelative87CargoRoute();
        else if (tankerCargoMovementProgram is
            TankerCargoMovementProgram.Straight07 or
            TankerCargoMovementProgram.Level17Straight07)
        {
            // Fresh re-entry has no carrier-release transition for a Level 8 pivot to consume.
            flipper.useStraight07Program = true;
            flipper.State = FlipperState.Climbing;
            flipper.Direction = initialDirection ?? 1;
        }
        else if (tankerCargoMovementProgram == TankerCargoMovementProgram.Repeating24)
        {
            flipper.InitializeRepeating24Route(initialDirection ?? 1);
        }
        else if (initialDirection is int freshDirection)
        {
            if (freshDirection is not (-1 or 1))
                throw new ArgumentOutOfRangeException(nameof(initialDirection));

            flipper.Direction = freshDirection;
        }
        return flipper;
    }

    internal void SetOriginalSlotId(int originalSlotId) => OriginalSlotId = originalSlotId;

    internal bool AdvanceShotDelay()
    {
        if (ShotDelayTicks == 0)
            return true;

        ShotDelayTicks--;
        return false;
    }

    internal void ReloadShotDelay(int ticks)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ticks);
        ShotDelayTicks = ticks;
    }

    public bool IsHitBy(Shot shot)
    {
        // While pivoting the Flipper is shootable from both its source and destination lanes.
        // The 0..16 height window means the shot must be just below the Flipper.
        bool matchingEdge = shot.EdgeIndex == EdgeIndex;
        if (State == FlipperState.Flipping)
            matchingEdge = shot.EdgeIndex == SourceEdge || shot.EdgeIndex == DestinationEdge;

        if (!matchingEdge)
            return false;

        float separation = Height - shot.Height;
        return !(separation <= 0 || separation >= 16);
    }

    public override bool TryZap(int delay) => AcceptZap(delay);

    public void ClearCompletedCollision() => CompletedIntoPlayer = false;

    private void BeginPause(int pauseTicks)
    {
        SourceEdge = EdgeIndex;
        DestinationEdge = EdgeIndex;
        ActiveTransition = null;
        TotalTurnAngle = 0;
        State = FlipperState.Pausing;
        PauseTicks = pauseTicks;
        TurnAngle = 0;
    }

    private void AdvanceClimb(
        Level level, int playerEdge, FlipperConfiguration tuning, bool canFlip,
        bool spikeGatedProgram, Func<int, int, int>? randomInclusive)
    {
        bool startedBelowRim = Height < Level.Depth;
        Height += tuning.ClimbSpeed;
        if (Height >= Level.Depth)
        {
            Height = Level.Depth;
            if (EdgeIndex == playerEdge)
                CompletedIntoPlayer = true;
            else
                BeginPause(tuning.RimPauseTicks);
        }

        if (canFlip && startedBelowRim &&
            (!spikeGatedProgram || CanStartSpikeGatedLaneChange(level)))
        {
            // ROM $53 moves first, then tests the live Spike at the new along-position.
            // The existing C# route enters its pivot phase without assigning a lane pause.
            BeginPause(0);
            if (!IsTankerCargo)
                Direction = level.FindReferenceShortestDirection(
                    EdgeIndex, playerEdge, randomInclusive);
        }
    }

    private bool UsesLevel5SpikeSensitiveProgram(Level level) =>
        useLevel5SpikeSensitiveProgram ||
        (!IsTankerCargo &&
         level.Configuration.BelowRimFlipperProgram ==
            BelowRimFlipperProgram.Level5SpikeSensitive);

    private bool CanStartSpikeGatedLaneChange(Level level)
    {
        Spike? spike = level.Spikes.FirstOrDefault(candidate => candidate.EdgeIndex == EdgeIndex);
        // C# height rises toward the rim; absent/depleted spikes impose no lane-change gate.
        return spike is null || spike.IsDepleted || Height >= spike.Height;
    }

    private void InitializeProgrammedRoute(int initialDirection)
    {
        if (initialDirection is not (-1 or 1))
            throw new ArgumentOutOfRangeException(nameof(initialDirection));

        programmedPhaseIndex = 0;
        programmedFlipsRemaining = Level7ObservedFlipCounts[programmedPhaseIndex];
        Direction = initialDirection;
        programmedRouteStep = ProgrammedFlipperRouteStep.LeadIn;
    }

    private void InitializeRepeating24Route(int initialDirection)
    {
        if (initialDirection is not (-1 or 1))
            throw new ArgumentOutOfRangeException(nameof(initialDirection));

        useRepeating24Program = true;
        programmedPhaseIndex = 0;
        programmedFlipsRemaining = Repeating24FlipCounts[programmedPhaseIndex];
        Direction = initialDirection;
        programmedRouteStep = ProgrammedFlipperRouteStep.LeadIn;
    }

    private void InitializeLevel12ConstantFlipRoute(int initialDirection)
    {
        if (initialDirection is not (-1 or 1))
            throw new ArgumentOutOfRangeException(nameof(initialDirection));
        Direction = initialDirection;
        programmedRouteStep = ProgrammedFlipperRouteStep.Level8Along;
    }

    private void InitializeProgrammedCargoRoute(int initialDirection)
    {
        InitializeProgrammedRoute(initialDirection);
        // The release pivot is the cargo's first completed outward lane change.
        programmedRouteStep = ProgrammedFlipperRouteStep.Turning;
    }

    private void InitializeLevel8CargoRoute(int initialDirection, bool constantFlipProgram)
    {
        if (initialDirection is not (-1 or 1))
            throw new ArgumentOutOfRangeException(nameof(initialDirection));
        Direction = initialDirection;
        programmedRouteStep = constantFlipProgram
            ? ProgrammedFlipperRouteStep.Level8Turning
            : ProgrammedFlipperRouteStep.Level8StraightTurning;
    }

    private void InitializeLevel9SpikeSensitiveRoute(int initialDirection)
    {
        if (initialDirection is not (-1 or 1))
            throw new ArgumentOutOfRangeException(nameof(initialDirection));

        useLevel9SpikeSensitiveProgram = true;
        Direction = initialDirection;
        programmedRouteStep = ProgrammedFlipperRouteStep.Level9Along;
    }

    private void InitializePlayerRelative87Route(int playerEdge)
    {
        usePlayerRelative87Program = true;
        playerRelative87FourAdvanceCount = 0;
        Direction = SelectPlayerRelativeAwayDirection(playerEdge);
        programmedRouteStep = ProgrammedFlipperRouteStep.PlayerRelative87Start;
    }

    private void InitializePlayerRelative87CargoRoute()
    {
        usePlayerRelative87Program = true;
        playerRelative87FourAdvanceCount = 0;
        SourceEdge = EdgeIndex;
        DestinationEdge = EdgeIndex;
        ActiveTransition = null;
        TurnAngle = 0;
        TotalTurnAngle = 0;
        PauseTicks = 0;
        State = FlipperState.Climbing;
        programmedRouteStep = ProgrammedFlipperRouteStep.Disabled;
    }

    private int SelectPlayerRelativeAwayDirection(int playerEdge)
    {
        int towardPlayer = EdgeIndex switch
        {
            var lane when lane < playerEdge => -1,
            var lane when lane > playerEdge => 1,
            _ => 1
        };
        return -towardPlayer;
    }

    private void UpdatePlayerRelative87Route(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        switch (programmedRouteStep)
        {
            case ProgrammedFlipperRouteStep.PlayerRelative87Start:
                if (Height >= Level.Depth)
                {
                    HandOffToRim(tuning);
                    return;
                }
                BeginPlayerRelative87Pivot(level);
                programmedRouteStep = ProgrammedFlipperRouteStep.PlayerRelative87Turning;
                break;

            case ProgrammedFlipperRouteStep.PlayerRelative87Turning:
                ContinuePlayerRelative87Pivot(level, playerEdge, tuning);
                break;

            case ProgrammedFlipperRouteStep.PlayerRelative87FourAdvance:
                AdvancePlayerRelative87FourTick(level, playerEdge, tuning);
                break;

            default:
                throw new InvalidOperationException(
                    $"Unsupported $87 Flipper route step {programmedRouteStep}.");
        }
    }

    private void BeginPlayerRelative87Pivot(Level level)
    {
        SourceEdge = EdgeIndex;
        int direction = Direction;
        DestinationEdge = GetDirectedNeighborLane(
            level, EdgeIndex, ref direction, out _);
        Direction = direction;
        ActiveTransition = level.CalculateDirectedLaneTransition(
            SourceEdge, DestinationEdge, Direction);
        TotalTurnAngle = ActiveTransition.Value.SweepMagnitudeDegrees;
        TurnAngle = 0;
        State = FlipperState.Flipping;
    }

    private void ContinuePlayerRelative87Pivot(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        DirectedLaneTransition transition = ActiveTransition ??
            throw new InvalidOperationException("A $87 Flipper turn requires an active transition.");
        AdvanceTurnAngle(level, tuning);
        Height = MathF.Min(Level.Depth, Height + tuning.ClimbSpeed);
        if (TurnAngle < TotalTurnAngle)
            return;

        EdgeIndex = transition.DestinationLane;
        SourceEdge = EdgeIndex;
        DestinationEdge = EdgeIndex;
        ActiveTransition = null;
        TurnAngle = 0;
        TotalTurnAngle = 0;
        PauseTicks = 0;
        State = FlipperState.Climbing;
        if (Height >= Level.Depth)
        {
            if (EdgeIndex == playerEdge)
                CompletedIntoPlayer = true;
            HandOffToRim(tuning);
            return;
        }

        playerRelative87FourAdvanceCount = 0;
        programmedRouteStep = ProgrammedFlipperRouteStep.PlayerRelative87FourAdvance;
    }

    private void AdvancePlayerRelative87FourTick(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        Height = MathF.Min(Level.Depth, Height + tuning.ClimbSpeed);
        if (Height >= Level.Depth)
        {
            if (EdgeIndex == playerEdge)
                CompletedIntoPlayer = true;
            HandOffToRim(tuning);
            return;
        }

        playerRelative87FourAdvanceCount++;
        if (playerRelative87FourAdvanceCount >= 4)
        {
            playerRelative87FourAdvanceCount = 0;
            Direction = SelectPlayerRelativeAwayDirection(playerEdge);
            programmedRouteStep = ProgrammedFlipperRouteStep.PlayerRelative87Start;
        }
    }

    private void UpdateLevel9SpikeSensitiveRoute(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        if (programmedRouteStep == ProgrammedFlipperRouteStep.Level9Turning)
        {
            ContinueLevel9Pivot(level, playerEdge, tuning,
                ProgrammedFlipperRouteStep.Level9Along);
            return;
        }

        if (programmedRouteStep != ProgrammedFlipperRouteStep.Level9Along)
            throw new InvalidOperationException(
                $"Unsupported Level 9 Flipper route step {programmedRouteStep}.");

        bool startedBelowRim = Height < Level.Depth;
        Height = MathF.Min(Level.Depth, Height + tuning.ClimbSpeed);
        if (startedBelowRim && Height >= Level.Depth && EdgeIndex == playerEdge)
            CompletedIntoPlayer = true;
        if (Height >= Level.Depth)
        {
            HandOffToRim(tuning);
            return;
        }

        Spike? spike = level.Spikes.FirstOrDefault(candidate =>
            candidate.EdgeIndex == EdgeIndex);
        if (spike is null || spike.IsDepleted || Height >= spike.Height)
        {
            BeginProgrammedPivot(level);
            programmedRouteStep = ProgrammedFlipperRouteStep.Level9Turning;
        }
    }

    private void UpdateLevel9StraightCargoRoute(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        if (programmedRouteStep == ProgrammedFlipperRouteStep.Level9StraightTurning)
        {
            ContinueLevel9Pivot(level, playerEdge, tuning,
                ProgrammedFlipperRouteStep.Level9Straight);
            return;
        }

        if (programmedRouteStep != ProgrammedFlipperRouteStep.Level9Straight)
            throw new InvalidOperationException(
                $"Unsupported Level 9 straight Flipper route step {programmedRouteStep}.");

        bool startedBelowRim = Height < Level.Depth;
        Height = MathF.Min(Level.Depth, Height + tuning.ClimbSpeed);
        if (startedBelowRim && Height >= Level.Depth && EdgeIndex == playerEdge)
            CompletedIntoPlayer = true;
        if (Height >= Level.Depth)
            HandOffToRim(tuning);
    }

    private void ContinueLevel9Pivot(
        Level level, int playerEdge, FlipperConfiguration tuning,
        ProgrammedFlipperRouteStep nextStep)
    {
        DirectedLaneTransition transition = ActiveTransition ??
            throw new InvalidOperationException("A Level 9 $53 Flipper turn requires an active transition.");
        AdvanceTurnAngle(level, tuning);
        Height = MathF.Min(Level.Depth, Height + tuning.ClimbSpeed);
        if (TurnAngle < TotalTurnAngle)
            return;

        EdgeIndex = transition.DestinationLane;
        SourceEdge = EdgeIndex;
        DestinationEdge = EdgeIndex;
        ActiveTransition = null;
        TurnAngle = 0;
        TotalTurnAngle = 0;
        PauseTicks = 0;
        State = FlipperState.Climbing;
        if (Height >= Level.Depth && EdgeIndex == playerEdge)
            CompletedIntoPlayer = true;
        if (Height >= Level.Depth)
            HandOffToRim(tuning);
        else
            programmedRouteStep = nextStep;
    }

    private void UpdateLevel8ConstantFlipRoute(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        switch (programmedRouteStep)
        {
            case ProgrammedFlipperRouteStep.Level8Straight:
                AdvanceLevel8Straight(level, playerEdge, tuning);
                break;

            case ProgrammedFlipperRouteStep.Level8StraightTurning:
                ContinueLevel8CargoPivot(level, playerEdge, tuning,
                    ProgrammedFlipperRouteStep.Level8Straight);
                break;

            case ProgrammedFlipperRouteStep.Level8Along:
                AdvanceLevel8Straight(level, playerEdge, tuning);
                if (Height < Level.Depth)
                    programmedRouteStep = ProgrammedFlipperRouteStep.Level8Start;
                break;

            case ProgrammedFlipperRouteStep.Level8Start:
                if (Height >= Level.Depth)
                    HandOffToRim(tuning);
                else
                {
                    BeginProgrammedPivot(level);
                    programmedRouteStep = ProgrammedFlipperRouteStep.Level8Turning;
                }
                break;

            case ProgrammedFlipperRouteStep.Level8Turning:
                ContinueLevel8CargoPivot(level, playerEdge, tuning,
                    ProgrammedFlipperRouteStep.Level8Along);
                break;

            default:
                throw new InvalidOperationException(
                    $"Unsupported Level 8 Flipper route step {programmedRouteStep}.");
        }
    }

    private void AdvanceLevel8Straight(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        bool startedBelowRim = Height < Level.Depth;
        Height = MathF.Min(Level.Depth, Height + tuning.ClimbSpeed);
        if (startedBelowRim && Height >= Level.Depth && EdgeIndex == playerEdge)
            CompletedIntoPlayer = true;
        if (Height >= Level.Depth)
            HandOffToRim(tuning);
    }

    private void ContinueLevel8CargoPivot(
        Level level, int playerEdge, FlipperConfiguration tuning,
        ProgrammedFlipperRouteStep nextStep)
    {
        DirectedLaneTransition transition = ActiveTransition ??
            throw new InvalidOperationException("A Level 8 Flipper turn requires an active transition.");
        AdvanceTurnAngle(level, tuning);
        Height = MathF.Min(Level.Depth, Height + tuning.ClimbSpeed);
        if (TurnAngle < TotalTurnAngle)
            return;

        EdgeIndex = transition.DestinationLane;
        SourceEdge = EdgeIndex;
        DestinationEdge = EdgeIndex;
        ActiveTransition = null;
        TurnAngle = 0;
        TotalTurnAngle = 0;
        PauseTicks = 0;
        State = FlipperState.Climbing;
        if (Height >= Level.Depth && EdgeIndex == playerEdge)
            CompletedIntoPlayer = true;
        if (Height >= Level.Depth)
            HandOffToRim(tuning);
        else
            programmedRouteStep = nextStep;
    }

    private void UpdateProgrammedRoute(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        switch (programmedRouteStep)
        {
            case ProgrammedFlipperRouteStep.LeadIn:
                AdvanceProgrammedAlong(level, playerEdge, tuning);
                break;

            case ProgrammedFlipperRouteStep.Start:
                if (Height >= Level.Depth)
                    HandOffToRim(tuning);
                else
                    BeginProgrammedPivot(level);
                break;

            case ProgrammedFlipperRouteStep.Turning:
                ContinueProgrammedPivot(level, playerEdge, tuning);
                break;

            case ProgrammedFlipperRouteStep.CompletionBoundary:
                AdvanceProgrammedRouteBoundary(level, playerEdge, tuning);
                break;

            case ProgrammedFlipperRouteStep.EightAdvanceAlong:
                AdvanceEightAdvanceAlong(level, playerEdge, tuning);
                break;

            case ProgrammedFlipperRouteStep.EightAdvanceTurning:
                ContinueEightAdvancePivot(level, playerEdge, tuning);
                break;

            case ProgrammedFlipperRouteStep.Level6Straight:
                AdvanceLevel6Straight(level, playerEdge, tuning);
                break;

            default:
                throw new InvalidOperationException(
                    $"Unsupported programmed Flipper route step {programmedRouteStep}.");
        }
    }

    private void InitializeCargoMovementRoute(TankerCargoMovementProgram movementProgram)
    {
        // ROM cargo already has its release lane and direction; $0b/$07 begins there without
        // the shared C# cargo path's extra below-rim release pivot.
        SourceEdge = EdgeIndex;
        DestinationEdge = EdgeIndex;
        ActiveTransition = null;
        TurnAngle = 0;
        TotalTurnAngle = 0;
        PauseTicks = 0;
        State = FlipperState.Climbing;
        eightAdvanceCount = 0;
        programmedRouteStep = movementProgram switch
        {
            TankerCargoMovementProgram.EightAdvanceTurn =>
                ProgrammedFlipperRouteStep.EightAdvanceAlong,
            TankerCargoMovementProgram.Level6Straight07 =>
                ProgrammedFlipperRouteStep.Level6Straight,
            _ => throw new ArgumentOutOfRangeException(nameof(movementProgram))
        };
    }

    private void InitializeEightAdvanceTurnRoute(int initialDirection)
    {
        if (initialDirection is not (-1 or 1))
            throw new ArgumentOutOfRangeException(nameof(initialDirection));

        SourceEdge = EdgeIndex;
        DestinationEdge = EdgeIndex;
        ActiveTransition = null;
        TurnAngle = 0;
        TotalTurnAngle = 0;
        PauseTicks = 0;
        State = FlipperState.Climbing;
        Direction = initialDirection;
        eightAdvanceCount = 0;
        programmedRouteStep = ProgrammedFlipperRouteStep.EightAdvanceAlong;
    }

    private void AdvanceEightAdvanceAlong(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        bool startedBelowRim = Height < Level.Depth;
        Height = MathF.Min(Level.Depth, Height + tuning.ClimbSpeed);
        if (startedBelowRim && Height >= Level.Depth && EdgeIndex == playerEdge)
            CompletedIntoPlayer = true;
        if (Height >= Level.Depth)
        {
            HandOffToRim(tuning);
            return;
        }

        eightAdvanceCount++;
        if (eightAdvanceCount < 8)
            return;

        BeginProgrammedPivot(level);
        programmedRouteStep = ProgrammedFlipperRouteStep.EightAdvanceTurning;
    }

    private void ContinueEightAdvancePivot(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        DirectedLaneTransition transition = ActiveTransition ??
            throw new InvalidOperationException("An eight-advance Flipper turn requires an active transition.");
        // ROM $0b holds along-depth during the turn and returns directly to the eight-advance loop.
        AdvanceTurnAngle(level, tuning);
        if (TurnAngle < TotalTurnAngle)
            return;

        EdgeIndex = transition.DestinationLane;
        SourceEdge = EdgeIndex;
        DestinationEdge = EdgeIndex;
        ActiveTransition = null;
        TurnAngle = 0;
        TotalTurnAngle = 0;
        PauseTicks = 0;
        State = FlipperState.Climbing;
        if (Height >= Level.Depth && EdgeIndex == playerEdge)
            CompletedIntoPlayer = true;
        if (Height >= Level.Depth)
        {
            HandOffToRim(tuning);
            return;
        }

        eightAdvanceCount = 0;
        programmedRouteStep = ProgrammedFlipperRouteStep.EightAdvanceAlong;
    }

    private void AdvanceLevel6Straight(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        bool startedBelowRim = Height < Level.Depth;
        Height = MathF.Min(Level.Depth, Height + tuning.ClimbSpeed);
        if (startedBelowRim && Height >= Level.Depth && EdgeIndex == playerEdge)
            CompletedIntoPlayer = true;
        if (Height >= Level.Depth)
            HandOffToRim(tuning);
    }

    private void AdvanceProgrammedAlong(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        bool startedBelowRim = Height < Level.Depth;
        Height = MathF.Min(Level.Depth, Height + tuning.ClimbSpeed);
        if (startedBelowRim && Height >= Level.Depth && EdgeIndex == playerEdge)
            CompletedIntoPlayer = true;
        if (Height >= Level.Depth)
            HandOffToRim(tuning);
        else
            programmedRouteStep = ProgrammedFlipperRouteStep.Start;
    }

    private void BeginProgrammedPivot(Level level)
    {
        SourceEdge = EdgeIndex;
        int direction = Direction;
        DestinationEdge = GetDirectedNeighborLane(
            level, EdgeIndex, ref direction, out _);
        Direction = direction;
        ActiveTransition = level.CalculateDirectedLaneTransition(
            SourceEdge, DestinationEdge, Direction);
        TotalTurnAngle = ActiveTransition.Value.SweepMagnitudeDegrees;
        TurnAngle = 0;
        State = FlipperState.Flipping;
        programmedRouteStep = ProgrammedFlipperRouteStep.Turning;
    }

    private void ContinueProgrammedPivot(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        AdvanceTurnAngle(level, tuning);
        Height = MathF.Min(Level.Depth, Height + tuning.ClimbSpeed);
        if (TurnAngle < TotalTurnAngle)
            return;

        EdgeIndex = DestinationEdge;
        SourceEdge = EdgeIndex;
        DestinationEdge = EdgeIndex;
        ActiveTransition = null;
        TurnAngle = 0;
        TotalTurnAngle = 0;
        PauseTicks = 0;
        State = FlipperState.Climbing;
        if (Height >= Level.Depth && EdgeIndex == playerEdge)
            CompletedIntoPlayer = true;

        if (Height >= Level.Depth)
            HandOffToRim(tuning);
        else
            programmedRouteStep = ProgrammedFlipperRouteStep.CompletionBoundary;
    }

    private void AdvanceTurnAngle(Level level, FlipperConfiguration tuning)
    {
        if (Height < Level.Depth ||
            programmedRouteStep is not
                (ProgrammedFlipperRouteStep.Disabled or ProgrammedFlipperRouteStep.RimHandoff))
        {
            TurnAngle += tuning.TurnSpeedDegrees;
            return;
        }

        // Clamp the final step so even huge finite diagnostic rates cannot overflow pivot geometry.
        double rimTurnSpeed = level.RimTurnSpeedDegrees;
        double remainingTurn = TotalTurnAngle - TurnAngle;
        TurnAngle = rimTurnSpeed >= remainingTurn
            ? TotalTurnAngle
            : TurnAngle + (float)rimTurnSpeed;
    }

    private void AdvanceProgrammedRouteBoundary(
        Level level, int playerEdge, FlipperConfiguration tuning)
    {
        programmedFlipsRemaining--;
        if (programmedFlipsRemaining > 0)
        {
            BeginProgrammedPivot(level);
            return;
        }

        Direction = -Direction;
        int[] flipCounts = useRepeating24Program
            ? Repeating24FlipCounts
            : Level7ObservedFlipCounts;
        programmedPhaseIndex = (programmedPhaseIndex + 1) % flipCounts.Length;
        programmedFlipsRemaining = flipCounts[programmedPhaseIndex];
        if (programmedPhaseIndex != 0)
        {
            BeginProgrammedPivot(level);
            return;
        }

        // Level 7 uses its observed 2-3-2-2-2 route; ROM $24 repeats 2-3.
        // Keep route state per Flipper and retain the lead-in at the cycle boundary.
        programmedRouteStep = ProgrammedFlipperRouteStep.LeadIn;
        AdvanceProgrammedAlong(level, playerEdge, tuning);
    }

    private void HandOffToRim(FlipperConfiguration tuning)
    {
        programmedRouteStep = ProgrammedFlipperRouteStep.RimHandoff;
        BeginPause(tuning.RimPauseTicks);
    }

    // +1 pivots toward PreviousEdge. Below-rim canflip/cargo retain their route direction;
    // the first rim pivot chooses a separate pursuit direction that remains fixed for this life.
    private void BeginPivot(Level level, int playerEdge, Func<int, int, int>? randomInclusive)
    {
        bool canFlip = level.Configuration.FlipperCanFlip && !IsTankerCargo;
        if (Height >= Level.Depth)
        {
            RimPursuitDirection ??= canFlip
                ? level.FindReferenceShortestDirection(EdgeIndex, playerEdge, randomInclusive)
                : level.FindShortestDirection(EdgeIndex, playerEdge);
            Direction = RimPursuitDirection.Value;
        }
        else if (!IsTankerCargo && !canFlip)
            Direction = level.FindShortestDirection(EdgeIndex, playerEdge);

        if (Direction is not (-1 or 1))
            throw new InvalidOperationException(
                $"A Flipper must have direction -1 or 1 before beginning a pivot; got {Direction}.");

        SourceEdge = EdgeIndex;
        int direction = Direction;
        DestinationEdge = GetDirectedNeighborLane(
            level, EdgeIndex, ref direction, out bool openEndpointFallback);
        Direction = direction;
        if (Height >= Level.Depth &&
            RimPursuitDirection.HasValue &&
            openEndpointFallback)
        {
            // A forced open-end reversal must become the rim pursuit latch.
            RimPursuitDirection = Direction;
        }
        DirectedLaneTransition transition = level.CalculateDirectedLaneTransition(
            SourceEdge, DestinationEdge, Direction);
        ActiveTransition = transition;
        TotalTurnAngle = transition.SweepMagnitudeDegrees;
        TurnAngle = 0;
        State = FlipperState.Flipping;
    }

    private static int GetDirectedNeighborLane(
        Level level, int sourceLane, ref int direction, out bool openEndpointFallback)
    {
        int laneIndexDelta = direction > 0 ? -1 : 1;
        if (level.TryGetAdjacentLane(sourceLane, laneIndexDelta, out int destination))
        {
            openEndpointFallback = false;
            return destination;
        }

        direction = -direction;
        laneIndexDelta = -laneIndexDelta;
        openEndpointFallback = level.IsOpenEndpoint(sourceLane);
        if (!level.TryGetAdjacentLane(sourceLane, laneIndexDelta, out destination))
            throw new InvalidOperationException("A Flipper has no adjacent playable lane.");
        return destination;
    }

    private void CompletePivot(int playerEdge, int pauseTicks)
    {
        EdgeIndex = DestinationEdge;
        SourceEdge = EdgeIndex;
        TurnAngle = 0;
        TotalTurnAngle = 0;

        // Lethal only if the player is in the destination lane at completion.
        if (EdgeIndex == playerEdge && Height >= Level.Depth)
            CompletedIntoPlayer = true;

        BeginPause(pauseTicks);
    }

    public override void Update() { }
}
