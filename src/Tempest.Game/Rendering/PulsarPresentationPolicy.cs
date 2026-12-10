using Raylib_cs;
using Tempest.Game.Gameplay;

namespace Tempest.Game.Rendering;

public readonly record struct PulsarPresentationPolicy(
    Color SafeGlyphColor,
    Color DestructiveGlyphColor,
    Color LanePulseColor)
{
    public static PulsarPresentationPolicy Level200 { get; } = new(
        Color.Yellow,
        Color.White,
        Color.White);

    public Color ResolveGlyphColor(bool destructive) =>
        destructive ? DestructiveGlyphColor : SafeGlyphColor;

    public Color ResolveLanePulseColor(int hazardPhaseIndex)
    {
        if (hazardPhaseIndex < 0)
            throw new ArgumentOutOfRangeException(nameof(hazardPhaseIndex));

        // Development-only Level 200 candidate: alternate two-update phases against the
        // shared destructive-hazard index, not wall clock or per-Pulsar state.
        return (hazardPhaseIndex / 2) % 2 == 0
            ? LanePulseColor
            : Color.Green;
    }

    public static bool IsSettledLaneEligible(Pulsar pulsar, bool destructiveActive) =>
        Pulsar.IsLanePulsing(pulsar.Height, destructiveActive) &&
        pulsar.State is PulsarState.Climbing or PulsarState.Descending or
            PulsarState.RimPause;
}
