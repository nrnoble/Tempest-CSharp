using Tempest.Game.Rendering;

namespace Tempest.Game.Levels;

public sealed class LevelApproach
{
    // PROJECT TRANSLATION: 54 ROM state-$18 updates are distributed across 157 presentation
    // ticks. Combined with ROM-threshold exit activation, this retains the accepted
    // approximately four-second transition. The Bresenham remainder preserves the arcade +$18 rule
    // without changing the game's global 60-Hz simulation frequency.
    public const int DurationTicks = 157;
    public const int LogicalUpdateCount = 54;
    public const int LogicalDepthSpan = 0x500;
    public const int LogicalDepthIncrement = 0x18;
    public const int StarRecyclingDisableLogicalUpdate = 12;
    // PROJECT TRANSLATION: preserve the accepted distant-tube scale while consuming the
    // ROM's 0x500 global-depth span. Ordinary projection mathematics are unchanged.
    public const float InitialDepthOffset = 960;
    public const float HostUnitsPerRomDepthUnit = InitialDepthOffset / LogicalDepthSpan;

    private int elapsedTicks;
    private int logicalUpdatesElapsed;
    private bool isComplete;

    public LevelApproach(int exitedLevel, TransitionStarfield? starfield = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(exitedLevel);
        ExitedLevel = exitedLevel;
        Starfield = starfield;
        Clock = starfield?.Clock ?? new ArcadeTransitionClock();
    }

    public int ExitedLevel { get; }
    public int ElapsedTicks => elapsedTicks;
    public int LogicalUpdatesElapsed => logicalUpdatesElapsed;
    public float Progress => elapsedTicks / (float)DurationTicks;
    public float LogicalDepthOffset =>
        Math.Max(0, LogicalDepthSpan - logicalUpdatesElapsed * LogicalDepthIncrement);
    public float DepthOffset => isComplete ? 0 : LogicalDepthOffset * HostUnitsPerRomDepthUnit;
    public bool IsComplete => isComplete;
    internal ArcadeTransitionClock Clock { get; }
    internal TransitionStarfield? Starfield { get; }

    public bool Advance()
    {
        if (isComplete)
            return false;

        if (Clock.AdvancePresentationTick())
        {
            // ROM main-loop ordering updates the cloud slots before state $18 disables
            // recycling. The twelfth approach update still recycles; the thirteenth drains.
            bool recycling = logicalUpdatesElapsed < StarRecyclingDisableLogicalUpdate;
            Starfield?.AdvanceLogicalUpdate(recycling);
            logicalUpdatesElapsed++;
        }

        elapsedTicks++;
        if (elapsedTicks < DurationTicks)
            return false;

        elapsedTicks = DurationTicks;
        if (logicalUpdatesElapsed != LogicalUpdateCount)
            throw new InvalidOperationException(
                "The transition clock did not produce exactly 54 ROM approach updates.");
        isComplete = true;
        return true;
    }
}

internal sealed class ArcadeTransitionClock
{
    private int remainder;

    public bool AdvancePresentationTick()
    {
        remainder += LevelApproach.LogicalUpdateCount;
        if (remainder < LevelApproach.DurationTicks)
            return false;

        remainder -= LevelApproach.DurationTicks;
        return true;
    }
}
