using Tempest.Game.Levels;

namespace Tempest.Game.Gameplay;

public enum FuseballState
{
    Lateral,
    Climbing,
    Descending,
    TerminalRimward,
    KillingPlayer
}

public readonly record struct FuseballForecast(
    int Lane,
    float Height,
    int W,
    FuseballState State);

/// <summary>
/// Fuseball actor with either an original wave identity or typed Tanker cargo identity.
/// Moves across lane boundaries, alternating lateral travel with vertical excursions.
/// </summary>
public sealed class Fuseball : Enemy
{
    // Unscaled term of Incitti's 3.3 + lv/20; this development wave does not simulate progression.
    public const float DevelopmentClimbSpeed = 3.3f;

    public Fuseball(int edgeIndex = 0, float climbSpeed = DevelopmentClimbSpeed,
        int originalSlotId = -1, int cargoUnitId = -1)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(climbSpeed);
        if (cargoUnitId < -1)
            throw new ArgumentOutOfRangeException(nameof(cargoUnitId));
        EdgeIndex = edgeIndex;
        ClimbSpeed = climbSpeed;
        OriginalSlotId = originalSlotId;
        CargoUnitId = cargoUnitId;
    }

    public static Fuseball CreateTankerCargo(TankerCargoSpawn cargo, int cargoUnitId)
    {
        Fuseball fuseball = new(cargo.SourceLane, cargoUnitId: cargoUnitId)
        {
            Height = cargo.Height
        };
        return fuseball;
    }

    public int OriginalSlotId { get; }
    public int CargoUnitId { get; }
    public bool IsTankerCargo => CargoUnitId >= 0;
    public FuseballState State { get; private set; }
    // w/8 interpolates from the lane's first tube point to its next point, not its midpoint.
    // At 0/8 the cycling Fuseball hugs a radial boundary and cannot be shot or kill the player.
    public int W { get; private set; }
    public int Direction { get; private set; } = 1;
    public int StateTicks { get; private set; }
    public float ClimbSpeed { get; }
    public int KillScore => (int)((Level.Depth - Height) / 100 + 1) * 250;

    public IReadOnlyList<FuseballForecast> PredictTrajectory(
        Level level, int playerEdge, int updates,
        Func<int, int, int>? randomInclusive = null)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentOutOfRangeException.ThrowIfNegative(updates);

        // Keep all production lifecycle state on a copy; random direction changes remain a
        // deterministic approximation when the controller does not inspect future gameplay RNG.
        Fuseball predicted = (Fuseball)MemberwiseClone();
        Func<int, int, int> deterministicRandom =
            randomInclusive ?? ((minimum, maximum) => (minimum + maximum) / 2);
        FuseballForecast[] trajectory = new FuseballForecast[updates + 1];
        trajectory[0] = predicted.ToForecast();
        for (int update = 1; update <= updates; update++)
        {
            predicted.Update(level, playerEdge, deterministicRandom);
            trajectory[update] = predicted.ToForecast();
        }
        return trajectory;
    }

    /// <summary>
    /// Computes safety lower bounds without consulting or advancing gameplay RNG.
    /// Unresolved direction, vertical-duration, and lane-change choices use the
    /// earliest production-legal outcome for each relevant lane.
    /// </summary>
    public IReadOnlyList<int> PredictEarliestRimCollisionTicks(
        Level level, int updates, bool hurryUp = false,
        int? pendingGenericSupply = null)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentOutOfRangeException.ThrowIfNegative(updates);
        if (pendingGenericSupply is < 0)
            throw new ArgumentOutOfRangeException(nameof(pendingGenericSupply));

        int unavailable = updates + 1;
        int[] arrivalTicks = Enumerable.Repeat(
            unavailable, level.PlayableLaneCount).ToArray();
        if (State is FuseballState.TerminalRimward or
            FuseballState.KillingPlayer)
            return arrivalTicks;

        int rimInteriorTicks = RimInteriorTicks(W, StateTicks);
        if (State == FuseballState.Lateral)
        {
            if (Height == Level.Depth)
            {
                arrivalTicks[EdgeIndex] = rimInteriorTicks;
                AddAdjacentRimDriftBounds(
                    arrivalTicks, level, 0);
                return arrivalTicks;
            }

            int boundaryTicks = LateralBoundaryTicks(W, StateTicks);
            arrivalTicks[EdgeIndex] = unavailable;
            AddClimbingLaneBounds(
                arrivalTicks, level, EdgeIndex, boundaryTicks,
                Height, hurryUp, pendingGenericSupply,
                0);
            return arrivalTicks;
        }

        if (State == FuseballState.Descending)
        {
            int verticalStopTicks =
                Math.Max(1, 26 - StateTicks);
            int boundaryTicks =
                verticalStopTicks + 9;
            float stoppedHeight =
                MathF.Max(
                    0,
                    Height -
                    ClimbSpeed * verticalStopTicks);
            AddClimbingLaneBounds(
                arrivalTicks, level, EdgeIndex, boundaryTicks,
                stoppedHeight, hurryUp,
                pendingGenericSupply, 0);
            return arrivalTicks;
        }

        int climbTicks =
            VerticalRimTicks(Height, hurryUp);
        int remainingCommittedClimbTicks =
            Math.Max(0, 76 - StateTicks);
        if (pendingGenericSupply != 0 &&
            climbTicks <= remainingCommittedClimbTicks)
        {
            int transitionTicks =
                StateTicks + climbTicks > 25
                    ? climbTicks
                    : climbTicks + 1;
            arrivalTicks[EdgeIndex] =
                transitionTicks + RimInteriorTicks(W, 0);
            AddAdjacentRimDriftBounds(
                arrivalTicks, level, transitionTicks);
        }
        return arrivalTicks;
    }

    private void AddClimbingLaneBounds(
        int[] arrivalTicks,
        Level level,
        int startingLane,
        int delayTicks,
        float startingHeight,
        bool hurryUp,
        int? pendingGenericSupply,
        int climbStateTicks)
    {
        if (pendingGenericSupply == 0)
            return;
        int climbTicks = VerticalRimTicks(
            startingHeight, hurryUp);
        if (climbTicks > Math.Max(0, 76 - climbStateTicks))
            return;
        int transitionTicks = climbStateTicks + climbTicks > 25
            ? climbTicks
            : climbTicks + 1;
        int interiorDelay =
            delayTicks + transitionTicks;
        if (level.TryGetAdjacentLane(
                startingLane, 1, out int nextLane))
        {
            arrivalTicks[nextLane] = Math.Min(
                arrivalTicks[nextLane],
                interiorDelay + RimInteriorTicks(0, 0));
        }
        if (level.TryGetAdjacentLane(
                startingLane, -1, out int previousLane))
        {
            arrivalTicks[previousLane] = Math.Min(
                arrivalTicks[previousLane],
                interiorDelay + RimInteriorTicks(8, 0));
        }
    }

    private void AddAdjacentRimDriftBounds(
        int[] arrivalTicks, Level level, int baseTicks)
    {
        if (level.TryGetAdjacentLane(
                EdgeIndex, 1, out int nextLane))
        {
            int driftTicks =
                LateralCrossingTicks(W, StateTicks, 1);
            arrivalTicks[nextLane] = Math.Min(
                arrivalTicks[nextLane],
                baseTicks + driftTicks +
                RimInteriorTicks(0, 0) + 1);
        }
        if (level.TryGetAdjacentLane(
                EdgeIndex, -1, out int previousLane))
        {
            int driftTicks =
                LateralCrossingTicks(W, StateTicks, -1);
            arrivalTicks[previousLane] = Math.Min(
                arrivalTicks[previousLane],
                baseTicks + driftTicks +
                RimInteriorTicks(8, 0) + 1);
        }
    }

    private int VerticalRimTicks(float height, bool hurryUp)
    {
        float effectiveSpeed = ClimbSpeed * (hurryUp ? 2 : 1);
        return Math.Max(
            1,
            (int)Math.Ceiling(
                (Level.Depth - height) / effectiveSpeed));
    }

    private static int RimInteriorTicks(int w, int stateTicks)
    {
        if (w is > 1 and < 7)
            return 1;
        int firstMoveTicks = Math.Max(1, 9 - stateTicks);
        if (w is 0)
            return firstMoveTicks + 9;
        if (w is 8)
            return firstMoveTicks;
        return firstMoveTicks;
    }

    private static int LateralBoundaryTicks(int w, int stateTicks)
    {
        int firstMoveTicks = Math.Max(1, 9 - stateTicks);
        int movesToBoundary = Math.Min(
            w == 0 ? 1 : w,
            w == 8 ? 1 : 8 - w);
        return firstMoveTicks +
            Math.Max(0, movesToBoundary - 1) * 9;
    }

    private static int LateralCrossingTicks(
        int w, int stateTicks, int direction)
    {
        int firstMoveTicks = Math.Max(1, 9 - stateTicks);
        int moves = direction > 0
            ? 9 - w
            : w + 1;
        return firstMoveTicks + Math.Max(0, moves - 1) * 9;
    }

    private FuseballForecast ToForecast() =>
        new(EdgeIndex, Height, W, State);

    public void Update(Level level, int playerEdge, Func<int, int, int> randomInclusive,
        bool hurryUp = false, int? pendingGenericSupply = null)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(randomInclusive);
        if (pendingGenericSupply is < 0)
            throw new ArgumentOutOfRangeException(nameof(pendingGenericSupply));

        StateTicks++;
        switch (State)
        {
            case FuseballState.Lateral:
                // Source increments cnt before testing cnt > 8: the actual cadence is nine ticks.
                if (StateTicks <= 8)
                    break;
                if (randomInclusive(0, 100) > 90)
                {
                    int distance = playerEdge - EdgeIndex;
                    Direction = distance == 0 ? 2 * randomInclusive(0, 1) - 1 : Math.Sign(distance);
                    if (level.Continuous && Math.Abs(distance) > level.PlayableLaneCount / 2)
                        Direction = -Direction;
                }
                StateTicks = 0;
                W += Direction;
                if (Direction == 1 && W >= 8)
                {
                    if (level.TryGetAdjacentLane(EdgeIndex, 1, out int nextLane))
                    {
                        W = 0;
                        EdgeIndex = nextLane;
                    }
                    else
                    {
                        W = 8;
                        Direction = -Direction;
                    }
                }
                else if (Direction == -1 && W <= 0)
                {
                    if (level.TryGetAdjacentLane(EdgeIndex, -1, out int previousLane))
                    {
                        W = 8;
                        EdgeIndex = previousLane;
                    }
                    else
                    {
                        W = 0;
                        Direction = -Direction;
                    }
                }
                if (W is 0 or 8)
                {
                    State = randomInclusive(1, 2) == 1
                        ? FuseballState.Climbing
                        : FuseballState.Descending;
                    if (hurryUp || Height == 0)
                        State = FuseballState.Climbing;
                }
                break;

            case FuseballState.Climbing:
                if (Height < Level.Depth)
                {
                    if (pendingGenericSupply == 0 &&
                        Height + ClimbSpeed >= Level.Depth)
                    {
                        // PROJECT TRANSLATION: Climbing is the toward-player/rim leg. C# has no
                        // along-tube player_along coordinate, so its final rimward step is the
                        // closest state boundary; test before normal endpoint/reversal handling.
                        State = FuseballState.TerminalRimward;
                        StateTicks = 0;
                        break;
                    }

                    // Incitti applies its existing climb term twice under rimit, not descent speed.
                    Height += ClimbSpeed;
                    if (hurryUp)
                        Height += ClimbSpeed;
                    Height = MathF.Min(Level.Depth, Height);
                    CheckVerticalDuration(randomInclusive);
                }
                else if (pendingGenericSupply == 0)
                {
                    State = FuseballState.TerminalRimward;
                    StateTicks = 0;
                }
                else
                    ResumeLateral();
                break;

            case FuseballState.Descending:
                // Incitti keeps rolling at height zero; it does not immediately resume lateral.
                Height = MathF.Max(0, Height - ClimbSpeed);
                CheckVerticalDuration(randomInclusive);
                break;

            case FuseballState.TerminalRimward:
                // PROJECT TRANSLATION: the ROM retains its toward-player direction; C# represents
                // that as normal-speed height growth, with no later random return to cycling.
                Height = MathF.Min(Level.Depth, Height + ClimbSpeed);
                break;

            case FuseballState.KillingPlayer:
                W = 3;
                break;
        }
    }

    private void CheckVerticalDuration(Func<int, int, int> randomInclusive)
    {
        // Incitti redraws this threshold every update, rather than choosing a duration on entry.
        if (StateTicks > 25 * randomInclusive(1, 3))
            ResumeLateral();
    }

    private void ResumeLateral()
    {
        State = FuseballState.Lateral;
        StateTicks = 0;
    }

    public bool IsHitBy(Shot shot)
    {
        float separation = Height - shot.Height;
        // Terminal movement holds at a lane endpoint instead of cycling W through its interior.
        bool isShootable = State == FuseballState.TerminalRimward || W > 1 && W < 7;
        return shot.EdgeIndex == EdgeIndex && separation > 0 && separation < 16 && isShootable;
    }

    // Only lateral rim travel is lethal; neither vertical state nor player sub-lane position
    // participates in Incitti's rule. Keep this separate from Flipper's rim-arrival collision.
    public bool HitsPlayer(Player player) => player.EdgeIndex == EdgeIndex &&
        State == FuseballState.Lateral && Height == Level.Depth && W > 1 && W < 7;

    public void BeginPlayerKill()
    {
        State = FuseballState.KillingPlayer;
        W = 3;
    }

    public override bool TryZap(int delay) => AcceptZap(delay);

    public override void Update() { }
}
