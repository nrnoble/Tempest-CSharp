namespace Tempest.Game.Debug;

public sealed record HeadlessCampaignSessionOptions(
    int StartingSeed,
    int? SeedCount,
    int StartingLevel,
    int StartingLives,
    TimeSpan SessionDuration,
    TimeSpan CampaignTimeout,
    string OutputDirectory,
    bool RecordFailureReplays = false,
    int EndingLevel = HeadlessCampaignSessionOptions.DefaultEndingLevel)
{
    public const int DefaultEndingLevel = 96;

    public void Validate()
    {
        if (StartingSeed < 0)
            throw new ArgumentOutOfRangeException(nameof(StartingSeed));
        if (SeedCount is <= 0)
            throw new ArgumentOutOfRangeException(nameof(SeedCount));
        if (SeedCount is not null &&
            (long)StartingSeed + SeedCount.Value - 1 > int.MaxValue)
            throw new ArgumentOutOfRangeException(
                nameof(SeedCount), "The selected seed range exceeds int.MaxValue.");
        if (StartingLevel is <
                VisibleAdaptivePlayerController.DefaultStartingLevel or >
                VisibleAdaptivePlayerController.TerminalLevel)
            throw new ArgumentOutOfRangeException(nameof(StartingLevel));
        if (EndingLevel is <
                VisibleAdaptivePlayerController.DefaultStartingLevel or >
                VisibleAdaptivePlayerController.TerminalLevel)
            throw new ArgumentOutOfRangeException(nameof(EndingLevel));
        if (StartingLevel > EndingLevel)
            throw new ArgumentException(
                "The ending level cannot precede the starting level.",
                nameof(EndingLevel));
        if (StartingLives <= 0)
            throw new ArgumentOutOfRangeException(nameof(StartingLives));
        if (SessionDuration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(SessionDuration));
        if (CampaignTimeout <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(CampaignTimeout));
        ArgumentException.ThrowIfNullOrWhiteSpace(OutputDirectory);
    }
}

public enum HeadlessCampaignSessionStopReason
{
    SessionDurationReached,
    SeedCountReached,
    Interrupted,
    SeedSpaceExhausted,
    GracefulStopRequested
}

public sealed record HeadlessCampaignSessionSummary(
    int SchemaVersion,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset EndedAtUtc,
    TimeSpan Elapsed,
    HeadlessCampaignSessionStopReason CompletionStatus,
    int StartingSeed,
    int? SeedCount,
    int StartingLevel,
    int EndingLevel,
    int StartingLives,
    TimeSpan RequestedSessionDuration,
    TimeSpan CampaignTimeout,
    int CampaignsAttempted,
    int CampaignsCompleted,
    int CampaignsEndingInGameOver,
    int CampaignsContainingDeaths,
    int TotalDeaths,
    int Timeouts,
    int Exceptions,
    int InterruptedCampaigns,
    long TotalSimulationTicks,
    TimeSpan AverageCampaignExecution,
    IReadOnlyList<int> SeedsRequiringInvestigation,
    string SourceRevision,
    string GameplayConfiguration);

public sealed record HeadlessCampaignSessionRunResult(
    HeadlessCampaignSessionSummary Summary,
    string ResultsDirectory);

public interface IHeadlessCampaignSessionClock
{
    DateTimeOffset UtcNow { get; }
    TimeSpan Elapsed { get; }
}

public sealed class HeadlessCampaignSessionClock :
    IHeadlessCampaignSessionClock
{
    private readonly System.Diagnostics.Stopwatch stopwatch =
        System.Diagnostics.Stopwatch.StartNew();

    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
    public TimeSpan Elapsed => stopwatch.Elapsed;
}

public delegate HeadlessAdaptiveCampaignRunResult
    HeadlessCampaignSessionExecutor(
        int randomSeed,
        int startingLevel,
        TimeSpan campaignTimeout,
        int startingLives,
        CancellationToken cancellationToken,
        bool recordFailureInputs,
        int endingLevel,
        Action pollSessionStopRequest);

public sealed class HeadlessCampaignSessionRunner
{
    private readonly HeadlessCampaignSessionExecutor executeCampaign;
    private readonly IHeadlessCampaignSessionClock clock;
    private readonly IHeadlessCampaignSessionStopRequest stopRequest;

    public HeadlessCampaignSessionRunner(
        HeadlessCampaignSessionExecutor? executeCampaign = null,
        IHeadlessCampaignSessionClock? clock = null,
        IHeadlessCampaignSessionStopRequest? stopRequest = null)
    {
        this.executeCampaign = executeCampaign ?? RunCampaign;
        this.clock = clock ?? new HeadlessCampaignSessionClock();
        this.stopRequest =
            stopRequest ?? new NoOpHeadlessCampaignSessionStopRequest();
    }

    public HeadlessCampaignSessionRunResult Run(
        HeadlessCampaignSessionOptions options,
        CancellationToken cancellationToken = default,
        Action<string>? progress = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.Validate();
        DateTimeOffset startedAtUtc = clock.UtcNow;
        using HeadlessCampaignSessionResultWriter writer =
            HeadlessCampaignSessionResultWriter.Create(
                options.OutputDirectory, startedAtUtc, options);
        progress?.Invoke($"Results directory: {writer.SessionDirectory}");

        int campaignsAttempted = 0;
        int campaignsCompleted = 0;
        int campaignsEndingInGameOver = 0;
        int campaignsContainingDeaths = 0;
        int totalDeaths = 0;
        int timeouts = 0;
        int exceptions = 0;
        int interruptedCampaigns = 0;
        long simulationTicks = 0;
        double executionSeconds = 0;
        HashSet<int> investigationSeeds = [];
        HeadlessCampaignSessionStopReason? stopReason = null;

        while (stopReason is null)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                stopReason = HeadlessCampaignSessionStopReason.Interrupted;
                break;
            }
            stopRequest.Poll();
            if (stopRequest.IsStopRequested)
            {
                stopReason =
                    HeadlessCampaignSessionStopReason.GracefulStopRequested;
                break;
            }
            if (clock.Elapsed >= options.SessionDuration)
            {
                stopReason =
                    HeadlessCampaignSessionStopReason.SessionDurationReached;
                break;
            }
            if (options.SeedCount is not null &&
                campaignsAttempted >= options.SeedCount.Value)
            {
                stopReason = HeadlessCampaignSessionStopReason.SeedCountReached;
                break;
            }

            int seed = unchecked(options.StartingSeed + campaignsAttempted);
            campaignsAttempted++;
            HeadlessAdaptiveCampaignRunResult result;
            try
            {
                progress?.Invoke(
                    $"Starting campaign {campaignsAttempted} with seed {seed}.");
                result = executeCampaign(
                    seed,
                    options.StartingLevel,
                    options.CampaignTimeout,
                    options.StartingLives,
                    cancellationToken,
                    options.RecordFailureReplays,
                    options.EndingLevel,
                    stopRequest.Poll);
            }
            catch (HeadlessAdaptiveCampaignExecutionException exception)
            {
                exceptions++;
                simulationTicks += exception.TotalSimulationTicks;
                executionSeconds += exception.WallClockElapsed.TotalSeconds;
                totalDeaths += exception.DeathEvents.Count;
                if (exception.DeathEvents.Count > 0)
                    campaignsContainingDeaths++;
                investigationSeeds.Add(seed);
                writer.WriteFailure(exception);
                progress?.Invoke(
                    $"Campaign seed {seed} failed: {exception.InnerException?.Message ?? exception.Message}");
                continue;
            }

            string completionStatus = GetCompletionStatus(result.StopReason);
            writer.WriteCampaign(result, completionStatus);
            simulationTicks += result.TotalSimulationTicks;
            executionSeconds += result.WallClockElapsed.TotalSeconds;
            totalDeaths += result.DeathCount;
            if (result.DeathCount > 0)
            {
                campaignsContainingDeaths++;
                investigationSeeds.Add(seed);
            }
            switch (result.StopReason)
            {
                case HeadlessAdaptiveCampaignStopReason.CompletedThroughTerminalLevel:
                    campaignsCompleted++;
                    break;
                case HeadlessAdaptiveCampaignStopReason.GameOver:
                    campaignsEndingInGameOver++;
                    break;
                case HeadlessAdaptiveCampaignStopReason.SimulationTickTimeout:
                case HeadlessAdaptiveCampaignStopReason.WallClockTimeout:
                    timeouts++;
                    investigationSeeds.Add(seed);
                    break;
                case HeadlessAdaptiveCampaignStopReason.Interrupted:
                    interruptedCampaigns++;
                    investigationSeeds.Add(seed);
                    stopReason = HeadlessCampaignSessionStopReason.Interrupted;
                    break;
                default:
                    throw new InvalidOperationException(
                        $"Unrecognized campaign outcome {result.StopReason}.");
            }
            progress?.Invoke(
                $"Campaign seed={seed} outcome={result.StopReason} " +
                $"ticks={result.TotalSimulationTicks} deaths={result.DeathCount} " +
                $"elapsed={result.WallClockElapsed.TotalSeconds:0.###}s");

            // A Q request is observed only as a session boundary after this campaign was persisted.
            stopRequest.Poll();
            if (stopReason is null && stopRequest.IsStopRequested)
                stopReason =
                    HeadlessCampaignSessionStopReason.GracefulStopRequested;
            else if (stopReason is null &&
                options.SeedCount is null &&
                seed == int.MaxValue)
                stopReason = HeadlessCampaignSessionStopReason.SeedSpaceExhausted;
        }

        DateTimeOffset endedAtUtc = clock.UtcNow;
        TimeSpan averageExecution = campaignsAttempted == 0
            ? TimeSpan.Zero
            : TimeSpan.FromSeconds(executionSeconds / campaignsAttempted);
        HeadlessCampaignSessionSummary summary = new(
            SchemaVersion: 1,
            StartedAtUtc: startedAtUtc,
            EndedAtUtc: endedAtUtc,
            Elapsed: clock.Elapsed,
            CompletionStatus: stopReason
                ?? HeadlessCampaignSessionStopReason.SessionDurationReached,
            StartingSeed: options.StartingSeed,
            SeedCount: options.SeedCount,
            StartingLevel: options.StartingLevel,
            EndingLevel: options.EndingLevel,
            StartingLives: options.StartingLives,
            RequestedSessionDuration: options.SessionDuration,
            CampaignTimeout: options.CampaignTimeout,
            CampaignsAttempted: campaignsAttempted,
            CampaignsCompleted: campaignsCompleted,
            CampaignsEndingInGameOver: campaignsEndingInGameOver,
            CampaignsContainingDeaths: campaignsContainingDeaths,
            TotalDeaths: totalDeaths,
            Timeouts: timeouts,
            Exceptions: exceptions,
            InterruptedCampaigns: interruptedCampaigns,
            TotalSimulationTicks: simulationTicks,
            AverageCampaignExecution: averageExecution,
            SeedsRequiringInvestigation: investigationSeeds.Order().ToArray(),
            SourceRevision:
                HeadlessCampaignSessionResultWriter.GetSourceRevision(),
            GameplayConfiguration:
                "VisibleAdaptivePlayerController policy; normal damage; " +
                $"Levels {options.StartingLevel}-{options.EndingLevel}; " +
                "no rendering or audio initialization");
        writer.WriteSummary(summary);
        progress?.Invoke(
            $"Session {summary.CompletionStatus}: attempted={summary.CampaignsAttempted} " +
            $"completed={summary.CampaignsCompleted} deaths={summary.TotalDeaths} " +
            $"timeouts={summary.Timeouts} exceptions={summary.Exceptions}");
        return new(summary, writer.SessionDirectory);
    }

    private static HeadlessAdaptiveCampaignRunResult RunCampaign(
        int randomSeed,
        int startingLevel,
        TimeSpan campaignTimeout,
        int startingLives,
        CancellationToken cancellationToken,
        bool recordFailureInputs,
        int endingLevel,
        Action pollSessionStopRequest) =>
        new HeadlessAdaptiveCampaignRunner().Run(
            randomSeed,
            startingLevel,
            campaignTimeout,
            startingLives,
            cancellationToken,
            recordFailureInputs,
            endingLevel,
            pollSessionStopRequest);

    private static string GetCompletionStatus(
        HeadlessAdaptiveCampaignStopReason stopReason) =>
        stopReason switch
        {
            HeadlessAdaptiveCampaignStopReason.CompletedThroughTerminalLevel =>
                "Completed",
            HeadlessAdaptiveCampaignStopReason.GameOver => "LifeExhausted",
            HeadlessAdaptiveCampaignStopReason.SimulationTickTimeout =>
                "SimulationTickTimeout",
            HeadlessAdaptiveCampaignStopReason.WallClockTimeout =>
                "WallClockTimeout",
            HeadlessAdaptiveCampaignStopReason.Interrupted => "Interrupted",
            _ => throw new ArgumentOutOfRangeException(nameof(stopReason))
        };
}
