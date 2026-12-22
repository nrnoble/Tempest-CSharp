namespace Tempest.Game.Gameplay;

internal sealed class PulsarTimingOscillator
{
    // PROJECT TRANSLATION: 27.34375 nominal ROM state passes/second converts to
    // 175/384 ROM passes per 60 Hz C# update. The fixed-point remainder prevents drift.
    internal const int SimulationCadenceNumerator = 175;
    internal const int SimulationCadenceDenominator = 384;
    internal const int InitialPulseValue = -1;
    internal const int UpperDirectionBoundary = 0x0F;
    internal const int LowerDirectionBoundary = -0x3F;

    internal PulsarTimingOscillator(int pulseBeat)
    {
        if (pulseBeat is not (4 or 6 or 8))
            throw new ArgumentOutOfRangeException(nameof(pulseBeat));

        PulseBeat = pulseBeat;
        PulseDirection = pulseBeat;
        PulseValue = InitialPulseValue;
    }

    internal int PulseBeat { get; }
    internal int PulseDirection { get; private set; }
    internal int PulseValue { get; private set; }
    internal int RomPasses { get; private set; }
    internal int CadenceRemainder { get; private set; }
    internal bool IsDestructive => PulseValue >= 0;
    internal int CycleRomPasses => PulseBeat switch
    {
        4 => 40,
        6 => 28,
        8 => 20,
        _ => throw new InvalidOperationException()
    };
    internal int HazardRomPasses => PulseBeat switch
    {
        4 => 7,
        6 => 5,
        8 => 3,
        _ => throw new InvalidOperationException()
    };
    internal int SafeRomPasses => CycleRomPasses - HazardRomPasses;
    internal int RepresentativeCycleUpdates =>
        ConvertRomPassesToUpdates(CycleRomPasses);
    internal int RepresentativeHazardUpdates =>
        ConvertRomPassesToUpdates(HazardRomPasses);
    internal int RepresentativeSafeUpdates =>
        ConvertRomPassesToUpdates(SafeRomPasses);
    internal double NominalCycleMilliseconds =>
        CycleRomPasses * 1000.0 * 32 / 875;
    internal double NominalHazardMilliseconds =>
        HazardRomPasses * 1000.0 * 32 / 875;

    internal bool AdvanceSimulationUpdate()
    {
        bool wasDestructive = IsDestructive;
        CadenceRemainder += SimulationCadenceNumerator;
        if (CadenceRemainder >= SimulationCadenceDenominator)
        {
            CadenceRemainder -= SimulationCadenceDenominator;
            AdvanceRomPass();
        }

        return !wasDestructive && IsDestructive;
    }

    internal void AdvanceRomPass()
    {
        PulseValue += PulseDirection;
        if (PulseValue >= UpperDirectionBoundary)
            PulseDirection = -PulseBeat;
        else if (PulseValue <= LowerDirectionBoundary)
            PulseDirection = PulseBeat;
        RomPasses++;
    }

    internal IReadOnlyList<bool> PredictDestructiveTrajectory(int updates)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(updates);
        PulsarTimingOscillator predicted =
            (PulsarTimingOscillator)MemberwiseClone();
        bool[] trajectory = new bool[updates + 1];
        trajectory[0] = predicted.IsDestructive;
        for (int update = 1; update <= updates; update++)
        {
            predicted.AdvanceSimulationUpdate();
            trajectory[update] = predicted.IsDestructive;
        }
        return trajectory;
    }

    private static int ConvertRomPassesToUpdates(int romPasses) =>
        (int)Math.Round(
            romPasses * (double)SimulationCadenceDenominator /
            SimulationCadenceNumerator,
            MidpointRounding.AwayFromZero);
}
