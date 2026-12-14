namespace Tempest.Game.Gameplay;

internal static class EnemyFiringGovernor
{
    private static readonly int[] pressureThresholds = [0x00, 0xE0, 0xF0, 0xFA, 0xFF];

    // PROJECT TRANSLATION: ROM along >= $30 maps to host Height <= 343.
    internal const int MaximumFiringHeight = 343;

    internal static int PressureThresholdFor(int activeShotCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(activeShotCount);
        return pressureThresholds[Math.Min(activeShotCount, pressureThresholds.Length - 1)];
    }

    internal static bool TryFire(
        bool lifecycleEligible,
        float height,
        int edgeIndex,
        Func<bool> advanceShotDelay,
        Action<int> reloadShotDelay,
        int activeShotCount,
        int shotCapacity,
        int shotHoldoffTicks,
        float projectileSpeed,
        Func<int, int, int> nextRandom,
        out EnemyBullet? bullet)
    {
        ArgumentNullException.ThrowIfNull(advanceShotDelay);
        ArgumentNullException.ThrowIfNull(reloadShotDelay);
        ArgumentNullException.ThrowIfNull(nextRandom);
        ArgumentOutOfRangeException.ThrowIfNegative(activeShotCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(shotCapacity);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(shotHoldoffTicks);

        bullet = null;
        if (!lifecycleEligible || height <= 0 || height > MaximumFiringHeight ||
            !advanceShotDelay())
            return false;

        if (nextRandom(0, 256) < PressureThresholdFor(activeShotCount))
            return false;

        if (activeShotCount >= shotCapacity)
            return false;

        bullet = new EnemyBullet(edgeIndex, height, projectileSpeed);
        reloadShotDelay(shotHoldoffTicks);
        return true;
    }
}

internal sealed class EnemyFiringOpportunityScheduler
{
    internal const double DefaultOpportunityHz = 27.34375;
    private const long FixedPointScale = 1L << 20;

    private readonly long incrementPerSimulationUpdate;
    private long accumulator;

    internal EnemyFiringOpportunityScheduler(double opportunityHz)
    {
        if (!double.IsFinite(opportunityHz) || opportunityHz <= 0)
            throw new ArgumentOutOfRangeException(nameof(opportunityHz),
                "Enemy-firing opportunity cadence must be finite and positive.");

        double increment = opportunityHz * FixedPointScale / 60.0;
        if (increment > long.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(opportunityHz),
                "Enemy-firing opportunity cadence is too large.");

        incrementPerSimulationUpdate = checked((long)Math.Round(increment, MidpointRounding.ToEven));
        if (incrementPerSimulationUpdate <= 0)
            throw new ArgumentOutOfRangeException(nameof(opportunityHz),
                "Enemy-firing opportunity cadence is too small for fixed-step scheduling.");
    }

    internal double OpportunityHz =>
        (double)incrementPerSimulationUpdate * 60.0 / FixedPointScale;

    internal bool AdvanceOneSimulationUpdate()
    {
        accumulator += incrementPerSimulationUpdate;
        if (accumulator < FixedPointScale)
            return false;

        accumulator -= FixedPointScale;
        return true;
    }

    internal void Reset()
    {
        accumulator = 0;
    }
}
