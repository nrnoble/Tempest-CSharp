using Raylib_cs;
using Tempest.Game.Gameplay;

namespace Tempest.Game.Rendering;

public readonly record struct PulsarPresentationPolicy(
    Color SafeGlyphColor,
    Color DestructiveGlyphColor,
    Color LanePulseColor)
{
    public static PulsarPresentationPolicy ProductionLevels17To32 { get; } = new(
        Color.Yellow,
        Color.White,
        Color.White);

    public static PulsarPresentationPolicy Level200 => ProductionLevels17To32;

    public Color ResolveGlyphColor(bool destructive) =>
        destructive ? DestructiveGlyphColor : SafeGlyphColor;

    public Color ResolveLanePulseColor(
        int hazardPhaseIndex,
        int phaseUpdates = 2)
    {
        if (hazardPhaseIndex < 0)
            throw new ArgumentOutOfRangeException(nameof(hazardPhaseIndex));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(phaseUpdates);

        return (hazardPhaseIndex / phaseUpdates) % 2 == 0
            ? LanePulseColor
            : Color.Green;
    }

    public static bool IsSettledLaneEligible(Pulsar pulsar, bool destructiveActive) =>
        Pulsar.IsDestructivelyEligible(pulsar, destructiveActive);
}
