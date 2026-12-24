using System.Diagnostics;
using Tempest.Game.Systems;

namespace Tempest.Game.Debug;

public enum HeadlessAdaptiveCampaignStopReason
{
    CompletedThroughTerminalLevel,
    GameOver,
    SimulationTickTimeout,
    WallClockTimeout
}

public sealed record HeadlessAdaptiveCampaignRunResult(
    int RandomSeed,
    int StartingLevel,
    HeadlessAdaptiveCampaignStopReason StopReason,
    int TotalSimulationTicks,
    double SimulatedGameplaySeconds,
    TimeSpan WallClockElapsed,
    int FinalDisplayedLevel,
    int HighestDisplayedLevelReached,
    int FinalScore,
    int FinalLives,
    IReadOnlyList<AdaptivePlayerDeathEvent> DeathEvents,
    AdaptiveOffensivePlayerPolicy Policy)
{
    public int DeathCount => DeathEvents.Count;
}

public sealed class HeadlessAdaptiveCampaignRunner
{
    public static readonly TimeSpan DefaultWallClockTimeout =
        TimeSpan.FromMinutes(5);

    public HeadlessAdaptiveCampaignRunResult Run(
        int randomSeed,
        int startingLevel = VisibleAdaptivePlayerController.DefaultStartingLevel,
        TimeSpan? wallClockTimeout = null,
        int startingLives = VisibleAdaptivePlayerController.StartingLives)
    {
        TimeSpan effectiveTimeout =
            wallClockTimeout ?? DefaultWallClockTimeout;
        if (effectiveTimeout <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(wallClockTimeout));

        VisibleAdaptivePlayerController controller = new(
            randomSeed,
            SilentAudioEvents.Instance,
            startingLevel,
            captureDeathTelemetry: true,
            boundedCampaign: true,
            startingLives: startingLives);
        Stopwatch stopwatch = Stopwatch.StartNew();
        HeadlessAdaptiveCampaignStopReason? stopReason = null;
        while (controller.IsActive)
        {
            if (stopwatch.Elapsed >= effectiveTimeout)
            {
                stopReason =
                    HeadlessAdaptiveCampaignStopReason.WallClockTimeout;
                break;
            }
            controller.Step();
        }
        stopwatch.Stop();

        stopReason ??= controller.Outcome switch
        {
            VisibleAdaptiveRunOutcome.CompletedThroughTerminalLevel =>
                HeadlessAdaptiveCampaignStopReason.CompletedThroughTerminalLevel,
            VisibleAdaptiveRunOutcome.GameOver =>
                HeadlessAdaptiveCampaignStopReason.GameOver,
            VisibleAdaptiveRunOutcome.Timeout =>
                HeadlessAdaptiveCampaignStopReason.SimulationTickTimeout,
            _ => throw new InvalidOperationException(
                "The headless campaign ended without a recognized outcome.")
        };
        return new HeadlessAdaptiveCampaignRunResult(
            controller.RandomSeed,
            controller.StartingLevel,
            stopReason.Value,
            controller.Ticks,
            controller.Ticks * TempestGame.SimulationStepSeconds,
            stopwatch.Elapsed,
            controller.Game.CurrentLevel.Configuration.DisplayedLevel,
            controller.HighestDisplayedLevelReached,
            controller.Game.Score.Score,
            controller.Game.Player.Lives,
            controller.DeathEvents,
            controller.Policy);
    }
}
