using Tempest.Game.Levels;

namespace Tempest.Game.Gameplay;

public enum SpikerState
{
    Initializing,
    Building,
    Retreating,
    ReturnedToReserve
}

/// <summary>
/// Spiker: builds a persistent spike up its lane, then retreats. Production identity is owned by
/// the level wave ledger; the Spike remains a separate persistent hazard.
/// </summary>
public sealed class Spiker : Enemy
{
    // PROJECT TRANSLATION: keep a meaningful positive lead without changing already-faster
    // level projectile rates or the other enemy species that share the normal projectile path.
    internal const float MinimumProjectileLead = 1f;

    private readonly HashSet<int> selectedEdgeIndices = [];

    public Spiker(int edgeIndex = 0, float speed = 3, int originalSlotId = -1)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(speed);
        ArgumentOutOfRangeException.ThrowIfLessThan(originalSlotId, -1);
        EdgeIndex = edgeIndex;
        selectedEdgeIndices.Add(edgeIndex);
        Speed = speed;
        OriginalSlotId = originalSlotId;
    }

    public int OriginalSlotId { get; }
    public float Speed { get; }
    public float Growth { get; private set; }
    public float Rotation { get; private set; }
    public SpikerState State { get; private set; }
    public int ShotDelayTicks { get; private set; }

    public EnemyBullet? Update(Level level, Func<bool> shouldRetreat,
        Func<int, int, int>? randomInclusive = null,
        bool allowGrowthRetreatShot = true,
        bool allowInterimGrowthRetreat = true,
        float enemyBulletMovementSpeed = EnemyBullet.DefaultMovementSpeed)
    {
        Rotation = (Rotation + 45) % 360;
        switch (State)
        {
            case SpikerState.Initializing:
                State = SpikerState.Building;
                break;
            case SpikerState.Building:
                if (Height < Level.Depth - 4)
                {
                    Height += Speed;
                    Spike? spike = level.Spikes.FirstOrDefault(candidate => candidate.EdgeIndex == EdgeIndex);
                    if (spike is null)
                    {
                        level.CreateSpike(EdgeIndex, Height);
                    }
                    else if (Height > spike.Height)
                    {
                        spike.Height = Height - 4;
                        Growth += Speed;
                        if (allowInterimGrowthRetreat &&
                            Growth > 100 && shouldRetreat())
                        {
                            State = SpikerState.Retreating;
                            if (allowGrowthRetreatShot &&
                                randomInclusive is not null && randomInclusive(0, 100) > 70)
                                return new EnemyBullet(
                                    EdgeIndex, Height,
                                    ResolveProjectileMovementSpeed(
                                        enemyBulletMovementSpeed));
                        }
                    }
                }
                else
                {
                    State = SpikerState.Retreating;
                }
                break;
            case SpikerState.Retreating:
                Growth = 0;
                if (Height > 0)
                    Height = MathF.Max(0, Height - Speed * .90f);
                else
                {
                    Height = 0;
                    State = SpikerState.ReturnedToReserve;
                }
                break;
        }

        return null;
    }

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

    internal float ResolveProjectileMovementSpeed(float configuredMovementSpeed)
    {
        if (!float.IsFinite(configuredMovementSpeed) ||
            configuredMovementSpeed <= 0)
            throw new ArgumentOutOfRangeException(nameof(configuredMovementSpeed),
                "Enemy projectile movement speed must be finite and positive.");

        return configuredMovementSpeed > Speed
            ? configuredMovementSpeed
            : Speed + MinimumProjectileLead;
    }

    public bool IsHitBy(Shot shot) => shot.EdgeIndex == EdgeIndex && shot.Height < Height;

    public void RestartForPendingSupply()
    {
        if (State != SpikerState.ReturnedToReserve)
            throw new InvalidOperationException(
                "Only a Spiker at its retreat endpoint can restart its pending-supply lifecycle.");

        Growth = 0;
        State = SpikerState.Building;
    }

    public void RestartForPendingSupplyAtRandomLane(
        int playableLaneCount,
        Func<int, int, int> randomInclusive)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(playableLaneCount);
        ArgumentNullException.ThrowIfNull(randomInclusive);

        if (State != SpikerState.ReturnedToReserve)
            throw new InvalidOperationException(
                "Only a Spiker at its retreat endpoint can restart its pending-supply lifecycle.");

        int selectedLane = randomInclusive(0, playableLaneCount - 1);
        if (selectedLane < 0 || selectedLane >= playableLaneCount)
            throw new InvalidOperationException(
                $"The lane selector returned out-of-range lane {selectedLane} for " +
                $"{playableLaneCount} playable lanes.");

        EdgeIndex = selectedLane;
        Growth = 0;
        State = SpikerState.Building;
    }

    public void RestartForPendingSupplyAtNextUnselectedLane(
        int playableLaneCount,
        Func<int, int, int> randomInclusive)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(playableLaneCount);
        ArgumentNullException.ThrowIfNull(randomInclusive);

        if (State != SpikerState.ReturnedToReserve)
            throw new InvalidOperationException(
                "Only a Spiker at its retreat endpoint can restart its pending-supply lifecycle.");

        int[] candidates = Enumerable.Range(0, playableLaneCount)
            .Where(lane => !selectedEdgeIndices.Contains(lane))
            .ToArray();
        if (candidates.Length == 0)
        {
            selectedEdgeIndices.Clear();
            candidates = Enumerable.Range(0, playableLaneCount).ToArray();
        }

        EdgeIndex = candidates[randomInclusive(0, candidates.Length - 1)];
        selectedEdgeIndices.Add(EdgeIndex);
        Growth = 0;
        State = SpikerState.Building;
    }

    public override bool TryZap(int delay) => AcceptZap(delay);

    public override void Update() { }
}
