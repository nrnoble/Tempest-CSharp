using System.Diagnostics;
using Tempest.Game.Systems;

namespace Tempest.Game.Debug;

public enum HeadlessAdaptiveCampaignStopReason
{
    CompletedThroughTerminalLevel,
    GameOver,
    SimulationTickTimeout,
    WallClockTimeout,
    Interrupted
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
    AdaptiveOffensivePlayerPolicy Policy,
    int StartingLives = VisibleAdaptivePlayerController.StartingLives,
    int EndingLevel = VisibleAdaptivePlayerController.TerminalLevel)
{
    public int DeathCount => DeathEvents.Count;
    public PlayerInputRecorder? InputRecording { get; init; }
}

public sealed class HeadlessAdaptiveCampaignExecutionException : Exception
{
    public HeadlessAdaptiveCampaignExecutionException(
        int randomSeed,
        int startingLevel,
        int totalSimulationTicks,
        int finalDisplayedLevel,
        int highestDisplayedLevelReached,
        int finalScore,
        int finalLives,
        TimeSpan wallClockElapsed,
        IReadOnlyList<AdaptivePlayerDeathEvent> deathEvents,
        Exception innerException,
        int startingLives = VisibleAdaptivePlayerController.StartingLives,
        int endingLevel = VisibleAdaptivePlayerController.TerminalLevel)
        : base(
            $"Headless campaign seed {randomSeed} failed after " +
            $"{totalSimulationTicks} simulation ticks.",
            innerException)
    {
        RandomSeed = randomSeed;
        StartingLevel = startingLevel;
        TotalSimulationTicks = totalSimulationTicks;
        FinalDisplayedLevel = finalDisplayedLevel;
        HighestDisplayedLevelReached = highestDisplayedLevelReached;
        FinalScore = finalScore;
        FinalLives = finalLives;
        WallClockElapsed = wallClockElapsed;
        DeathEvents = deathEvents;
        StartingLives = startingLives;
        EndingLevel = endingLevel;
    }

    public int RandomSeed { get; }
    public int StartingLevel { get; }
    public int TotalSimulationTicks { get; }
    public int FinalDisplayedLevel { get; }
    public int HighestDisplayedLevelReached { get; }
    public int FinalScore { get; }
    public int FinalLives { get; }
    public TimeSpan WallClockElapsed { get; }
    public IReadOnlyList<AdaptivePlayerDeathEvent> DeathEvents { get; }
    public int StartingLives { get; }
    public int EndingLevel { get; }
    public PlayerInputRecorder? InputRecording { get; init; }
}

public sealed class HeadlessAdaptiveCampaignRunner
{
    public static readonly TimeSpan DefaultWallClockTimeout =
        TimeSpan.FromMinutes(5);

    public HeadlessAdaptiveCampaignRunResult Run(
        int randomSeed,
        int startingLevel = VisibleAdaptivePlayerController.DefaultStartingLevel,
        TimeSpan? wallClockTimeout = null,
        int startingLives = VisibleAdaptivePlayerController.StartingLives,
        CancellationToken cancellationToken = default,
        bool recordFailureInputs = false,
        int endingLevel = VisibleAdaptivePlayerController.TerminalLevel,
        Action? pollSessionStopRequest = null)
    {
        TimeSpan effectiveTimeout =
            wallClockTimeout ?? DefaultWallClockTimeout;
        if (effectiveTimeout <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(wallClockTimeout));

        VisibleAdaptivePlayerController? controller = null;
        PlayerInputRecorder? recording = null;
        Stopwatch stopwatch = Stopwatch.StartNew();
        try
        {
            controller = new(
                randomSeed,
                SilentAudioEvents.Instance,
                startingLevel,
                captureDeathTelemetry: true,
                boundedCampaign: true,
                startingLives: startingLives,
                endingLevel: endingLevel);
            // Failure replay must restore the campaign's inherited state, so retain inputs from
            // the original launch rather than reconstructing from the event's displayed level.
            if (recordFailureInputs)
                recording = new(controller.StartupConfiguration);
            HeadlessAdaptiveCampaignStopReason? stopReason = null;
            while (controller.IsActive)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    stopReason = HeadlessAdaptiveCampaignStopReason.Interrupted;
                    break;
                }
                pollSessionStopRequest?.Invoke();
                if (stopwatch.Elapsed >= effectiveTimeout)
                {
                    stopReason =
                        HeadlessAdaptiveCampaignStopReason.WallClockTimeout;
                    break;
                }
                controller.Step(recording);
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
                controller.Policy,
                startingLives,
                endingLevel)
            {
                InputRecording = recording
            };
        }
        catch (Exception exception) when (!IsProcessFatal(exception))
        {
            stopwatch.Stop();
            throw new HeadlessAdaptiveCampaignExecutionException(
                randomSeed,
                startingLevel,
                controller?.Ticks ?? 0,
                controller?.Game.CurrentLevel.Configuration.DisplayedLevel
                    ?? startingLevel,
                controller?.HighestDisplayedLevelReached ?? startingLevel,
                controller?.Game.Score.Score ?? 0,
                controller?.Game.Player.Lives ?? startingLives,
                stopwatch.Elapsed,
                controller?.DeathEvents ?? [],
                exception,
                startingLives,
                endingLevel)
            {
                InputRecording = recording
            };
        }
    }

    private static bool IsProcessFatal(Exception exception) =>
        exception is OutOfMemoryException or
            StackOverflowException or
            AccessViolationException;
}
