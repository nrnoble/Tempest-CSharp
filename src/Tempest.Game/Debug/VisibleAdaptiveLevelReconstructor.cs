using System.Diagnostics;
using Tempest.Game.Levels;

namespace Tempest.Game.Debug;

public enum VisibleAdaptiveReconstructionOutcome
{
    ReachedLevelEntry,
    ControllerStopped,
    WallClockTimeout,
    Interrupted
}

public sealed record VisibleAdaptiveReconstructionProgress(
    int RandomSeed,
    int CurrentDisplayedLevel,
    int RequestedDisplayedLevel,
    int GlobalTick,
    TimeSpan Elapsed);

public sealed record VisibleAdaptiveReconstructionResult(
    VisibleAdaptivePlayerController Controller,
    int RequestedDisplayedLevel,
    VisibleAdaptiveReconstructionOutcome Outcome,
    TimeSpan WallClockElapsed)
{
    public bool ReachedLevelEntry =>
        Outcome == VisibleAdaptiveReconstructionOutcome.ReachedLevelEntry;
}

public sealed class VisibleAdaptiveLevelReconstructor
{
    public static readonly TimeSpan DefaultWallClockTimeout =
        HeadlessAdaptiveCampaignRunner.DefaultWallClockTimeout;
    private static readonly TimeSpan ProgressInterval =
        TimeSpan.FromSeconds(2);

    public VisibleAdaptiveReconstructionResult Run(
        VisibleAdaptivePlayerController controller,
        int requestedDisplayedLevel,
        TimeSpan? wallClockTimeout = null,
        CancellationToken cancellationToken = default,
        Action<VisibleAdaptiveReconstructionProgress>? progress = null)
    {
        ArgumentNullException.ThrowIfNull(controller);
        TimeSpan effectiveTimeout =
            wallClockTimeout ?? DefaultWallClockTimeout;
        if (effectiveTimeout <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(wallClockTimeout));
        if (requestedDisplayedLevel <= controller.StartingLevel)
            throw new ArgumentOutOfRangeException(
                nameof(requestedDisplayedLevel),
                "The reproduced level must follow the original starting level.");
        if (requestedDisplayedLevel >
            VisibleAdaptivePlayerController.TerminalLevel)
            throw new ArgumentOutOfRangeException(
                nameof(requestedDisplayedLevel));

        int currentLevel =
            controller.Game.CurrentLevel.Configuration.DisplayedLevel;
        if (currentLevel >= requestedDisplayedLevel)
            throw new InvalidOperationException(
                "The controller has already reached or passed the requested level.");

        Stopwatch stopwatch = Stopwatch.StartNew();
        TimeSpan nextProgress = TimeSpan.Zero;
        int lastProgressLevel = currentLevel;
        while (controller.IsActive)
        {
            if (cancellationToken.IsCancellationRequested)
                return CreateResult(
                    controller, requestedDisplayedLevel,
                    VisibleAdaptiveReconstructionOutcome.Interrupted,
                    stopwatch);
            if (stopwatch.Elapsed >= effectiveTimeout)
                return CreateResult(
                    controller, requestedDisplayedLevel,
                    VisibleAdaptiveReconstructionOutcome.WallClockTimeout,
                    stopwatch);

            controller.Step();
            currentLevel =
                controller.Game.CurrentLevel.Configuration.DisplayedLevel;
            TimeSpan elapsed = stopwatch.Elapsed;
            if (currentLevel != lastProgressLevel || elapsed >= nextProgress)
            {
                progress?.Invoke(new(
                    controller.RandomSeed,
                    currentLevel,
                    requestedDisplayedLevel,
                    controller.Ticks,
                    elapsed));
                lastProgressLevel = currentLevel;
                nextProgress = elapsed + ProgressInterval;
            }

            // The controller observes the production transition in the same Step that creates the
            // fresh approach. Returning here preserves that exact same-instance boundary.
            if (currentLevel == requestedDisplayedLevel)
            {
                if (controller.Game.State != LevelState.Approach)
                    throw new InvalidOperationException(
                        $"Level {requestedDisplayedLevel} was not reached at an approach boundary.");
                return CreateResult(
                    controller, requestedDisplayedLevel,
                    VisibleAdaptiveReconstructionOutcome.ReachedLevelEntry,
                    stopwatch);
            }
            if (currentLevel > requestedDisplayedLevel)
                throw new InvalidOperationException(
                    "The adaptive campaign skipped the requested reproduction level.");
        }

        return CreateResult(
            controller, requestedDisplayedLevel,
            VisibleAdaptiveReconstructionOutcome.ControllerStopped,
            stopwatch);
    }

    private static VisibleAdaptiveReconstructionResult CreateResult(
        VisibleAdaptivePlayerController controller,
        int requestedDisplayedLevel,
        VisibleAdaptiveReconstructionOutcome outcome,
        Stopwatch stopwatch)
    {
        stopwatch.Stop();
        return new(
            controller,
            requestedDisplayedLevel,
            outcome,
            stopwatch.Elapsed);
    }
}
