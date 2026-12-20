using System.Globalization;

namespace Tempest.Game.Systems;

public static class BonusLifeConfiguration
{
    public const int Disabled = 0;
    public const int DefaultInterval = 20_000;

    public static bool IsSupported(int interval) =>
        interval is Disabled or 5_000 or 10_000 or 15_000 or DefaultInterval;

    public static void Validate(int interval)
    {
        if (!IsSupported(interval))
            throw new ArgumentOutOfRangeException(
                nameof(interval),
                "The bonus-life interval must be 0, 5000, 10000, 15000, or 20000.");
    }

    public static string GetLeaderboardMessage(int interval)
    {
        Validate(interval);
        return interval == Disabled
            ? "NO BONUS LIVES"
            : $"BONUS EVERY {interval.ToString(CultureInfo.InvariantCulture)}";
    }
}
