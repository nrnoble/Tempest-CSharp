using System.Globalization;

namespace Tempest.Game.Systems;

internal static class SimulationTimeFormatter
{
    public static string FormatHhMmSs(
        long simulationTicks,
        int simulationTicksPerSecond)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(simulationTicks);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(simulationTicksPerSecond);

        long totalSeconds = simulationTicks / simulationTicksPerSecond;
        long hours = totalSeconds / 3600;
        long minutes = totalSeconds % 3600 / 60;
        long seconds = totalSeconds % 60;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{hours:D2}:{minutes:D2}:{seconds:D2}");
    }
}
