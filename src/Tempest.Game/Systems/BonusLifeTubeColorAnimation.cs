using Raylib_cs;

namespace Tempest.Game.Systems;

public sealed class BonusLifeTubeColorAnimation
{
    public const int DurationTicks = 68;
    public const int TicksPerColorState = 2;

    // ARCADE-OBSERVED from the authorized MAME frames 9506-9574. The lane sequence
    // rotates; these RGB values preserve the observed dim vector-phosphor palette.
    private static readonly Color[] Colors =
    [
        new(192, 182, 182, 255),
        new(192, 182, 0, 255),
        new(192, 0, 182, 255),
        new(192, 182, 0, 255),
        new(192, 182, 0, 255),
        new(0, 182, 0, 255),
        new(0, 0, 182, 255),
        new(192, 0, 0, 255),
        new(192, 182, 182, 255),
        new(192, 182, 0, 255),
        new(192, 0, 182, 255),
        new(192, 0, 0, 255),
        new(0, 182, 182, 255),
        new(0, 182, 0, 255),
        new(0, 0, 182, 255),
        new(192, 0, 0, 255)
    ];

    public int TicksRemaining { get; private set; }
    public bool IsActive => TicksRemaining > 0;

    public void Restart() => TicksRemaining = DurationTicks;

    public void Reset() => TicksRemaining = 0;

    public void AdvanceDisplayStep()
    {
        if (TicksRemaining > 0)
            TicksRemaining--;
    }

    public Color ResolveBoundaryColor(int boundaryIndex)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(boundaryIndex);
        if (!IsActive)
            throw new InvalidOperationException(
                "The bonus-life tube animation is not active.");

        int elapsedTicks = DurationTicks - TicksRemaining;
        int shift = elapsedTicks / TicksPerColorState;
        int index = (boundaryIndex - shift) % Colors.Length;
        if (index < 0)
            index += Colors.Length;
        return Colors[index];
    }
}
