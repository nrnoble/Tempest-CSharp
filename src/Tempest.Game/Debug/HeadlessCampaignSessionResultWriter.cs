using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tempest.Game.Debug;

public sealed class HeadlessCampaignSessionResultWriter : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
        Converters = { new JsonStringEnumConverter() }
    };
    private static readonly JsonSerializerOptions PrettyJsonOptions = new(JsonOptions)
    {
        WriteIndented = true
    };

    private readonly StreamWriter campaignWriter;
    private readonly StreamWriter deathWriter;
    private readonly StreamWriter failureWriter;
    private readonly bool recordFailureReplays;
    private readonly int startingLives;
    private readonly int endingLevel;

    private HeadlessCampaignSessionResultWriter(
        string sessionDirectory,
        DateTimeOffset startedAtUtc,
        HeadlessCampaignSessionOptions options)
    {
        SessionDirectory = Path.GetFullPath(sessionDirectory);
        CampaignPath = Path.Combine(SessionDirectory, "campaigns.jsonl");
        DeathPath = Path.Combine(SessionDirectory, "deaths.jsonl");
        FailurePath = Path.Combine(SessionDirectory, "failures.jsonl");
        recordFailureReplays = options.RecordFailureReplays;
        startingLives = options.StartingLives;
        endingLevel = options.EndingLevel;
        campaignWriter = CreateNewWriter(CampaignPath);
        deathWriter = CreateNewWriter(DeathPath);
        failureWriter = CreateNewWriter(FailurePath);
        WriteJson(
            Path.Combine(SessionDirectory, "session-start.json"),
            new
            {
                SchemaVersion = 1,
                StartedAtUtc = startedAtUtc,
                CompletionStatus = "Running",
                SourceRevision = GetSourceRevision(),
                options.StartingSeed,
                options.SeedCount,
                options.StartingLevel,
                options.EndingLevel,
                options.StartingLives,
                options.SessionDuration,
                options.CampaignTimeout,
                options.RecordFailureReplays,
                GameplayConfiguration =
                    "Adaptive Test Player; bounded production campaign; normal damage; " +
                    $"Levels {options.StartingLevel}-{options.EndingLevel}"
            });
    }

    public string SessionDirectory { get; }
    public string CampaignPath { get; }
    public string DeathPath { get; }
    public string FailurePath { get; }

    public static HeadlessCampaignSessionResultWriter Create(
        string outputRoot,
        DateTimeOffset startedAtUtc,
        HeadlessCampaignSessionOptions options)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputRoot);
        string root = Path.GetFullPath(outputRoot);
        Directory.CreateDirectory(root);
        string timestamp = startedAtUtc.ToString("yyyyMMdd-HHmmssfff");
        for (int attempt = 0; attempt < 1_000; attempt++)
        {
            string suffix = attempt == 0 ? string.Empty : $"-{attempt}";
            string directory = Path.Combine(
                root, $"session-{timestamp}-seed-{options.StartingSeed}{suffix}");
            if (Directory.Exists(directory))
                continue;

            try
            {
                Directory.CreateDirectory(directory);
                return new(directory, startedAtUtc, options);
            }
            catch (IOException) when (Directory.Exists(directory))
            {
                // Another process may have claimed the same timestamp concurrently.
            }
        }
        throw new IOException(
            $"Could not allocate a unique campaign session directory under {root}.");
    }

    public void WriteCampaign(
        HeadlessAdaptiveCampaignRunResult result,
        string completionStatus)
    {
        string? recordingFile = SaveReplay(
            result.RandomSeed,
            result.StartingLevel,
            result.InputRecording,
            CreateCampaignFailureEvents(result));
        WriteJsonLine(campaignWriter, new
        {
            SchemaVersion = 1,
            result.RandomSeed,
            result.StartingLevel,
            EndingLevel = endingLevel,
            StartingLives = startingLives,
            result.HighestDisplayedLevelReached,
            result.FinalDisplayedLevel,
            Outcome = result.StopReason,
            CompletionStatus = completionStatus,
            result.TotalSimulationTicks,
            result.SimulatedGameplaySeconds,
            result.WallClockElapsed,
            ExecutionDurationSeconds = result.WallClockElapsed.TotalSeconds,
            result.FinalScore,
            result.FinalLives,
            TotalDeaths = result.DeathCount,
            RecordingFile = recordingFile,
            SourceRevision = GetSourceRevision()
        });
        foreach (AdaptivePlayerDeathEvent death in result.DeathEvents)
            WriteDeath(
                result.RandomSeed, result.StartingLevel, death, recordingFile);
        if (result.StopReason is
            HeadlessAdaptiveCampaignStopReason.SimulationTickTimeout or
            HeadlessAdaptiveCampaignStopReason.WallClockTimeout or
            HeadlessAdaptiveCampaignStopReason.Interrupted)
        {
            WriteFailure(
                result.RandomSeed,
                result.FinalDisplayedLevel,
                result.TotalSimulationTicks,
                result.StopReason.ToString(),
                completionStatus,
                recordingFile);
        }
        else if (result.StopReason ==
            HeadlessAdaptiveCampaignStopReason.GameOver &&
            result.DeathCount == 0)
        {
            WriteFailure(
                result.RandomSeed,
                result.FinalDisplayedLevel,
                result.TotalSimulationTicks,
                "GameOver",
                completionStatus,
                recordingFile);
        }
    }

    public void WriteFailure(
        HeadlessAdaptiveCampaignExecutionException exception)
    {
        GameplayFailureReplayEvent replayEvent = new(
            "Exception",
            exception.FinalDisplayedLevel,
            exception.TotalSimulationTicks,
            GetExceptionReplayBoundary(exception.InputRecording),
            exception.InnerException?.Message ?? exception.Message);
        string? recordingFile = SaveReplay(
            exception.RandomSeed,
            exception.StartingLevel,
            exception.InputRecording,
            [replayEvent, .. CreateDeathEvents(exception.DeathEvents)]);
        WriteJsonLine(campaignWriter, new
        {
            SchemaVersion = 1,
            RandomSeed = exception.RandomSeed,
            exception.StartingLevel,
            EndingLevel = endingLevel,
            StartingLives = startingLives,
            exception.HighestDisplayedLevelReached,
            FinalDisplayedLevel = exception.FinalDisplayedLevel,
            Outcome = "Exception",
            CompletionStatus = "Failed",
            TotalSimulationTicks = exception.TotalSimulationTicks,
            SimulatedGameplaySeconds =
                exception.TotalSimulationTicks * TempestGame.SimulationStepSeconds,
            WallClockElapsed = exception.WallClockElapsed,
            ExecutionDurationSeconds = exception.WallClockElapsed.TotalSeconds,
            FinalScore = exception.FinalScore,
            FinalLives = exception.FinalLives,
            TotalDeaths = exception.DeathEvents.Count,
            RecordingFile = recordingFile,
            SourceRevision = GetSourceRevision()
        });
        foreach (AdaptivePlayerDeathEvent death in exception.DeathEvents)
            WriteDeath(
                exception.RandomSeed,
                exception.StartingLevel,
                death,
                recordingFile);

        WriteFailure(
            exception.RandomSeed,
            exception.FinalDisplayedLevel,
            exception.TotalSimulationTicks,
            exception.InnerException ?? exception,
            recordingFile);
    }

    public void WriteFailure(
        int seed,
        int displayedLevel,
        int globalTick,
        Exception exception,
        string? recordingFile = null)
    {
        WriteFailure(
            seed,
            displayedLevel,
            globalTick,
            "Exception",
            exception.Message,
            recordingFile,
            exception.GetType().FullName,
            exception.StackTrace);
    }

    public void WriteSummary(HeadlessCampaignSessionSummary summary)
    {
        string summaryPath = Path.Combine(SessionDirectory, "summary.json");
        WriteJson(summaryPath, summary);

        string[] investigationSeeds = summary.SeedsRequiringInvestigation
            .Order()
            .Select(seed => seed.ToString(
                System.Globalization.CultureInfo.InvariantCulture))
            .ToArray();
        string text =
            $"Headless campaign session: {summary.CompletionStatus}\n" +
            $"Started (UTC): {summary.StartedAtUtc:O}\n" +
            $"Ended (UTC): {summary.EndedAtUtc:O}\n" +
            $"Elapsed: {summary.Elapsed.TotalSeconds:0.###}s\n" +
            $"Campaigns attempted: {summary.CampaignsAttempted}\n" +
            $"Configured level range: {summary.StartingLevel}-{summary.EndingLevel}\n" +
            $"Starting lives: {summary.StartingLives}\n" +
            $"Completed through Level {summary.EndingLevel}: {summary.CampaignsCompleted}\n" +
            $"Life exhaustion: {summary.CampaignsEndingInGameOver}\n" +
            $"Campaigns containing deaths: {summary.CampaignsContainingDeaths}\n" +
            $"Total deaths: {summary.TotalDeaths}\n" +
            $"Timeouts: {summary.Timeouts}\n" +
            $"Exceptions: {summary.Exceptions}\n" +
            $"Interrupted campaigns: {summary.InterruptedCampaigns}\n" +
            $"Average execution time: {summary.AverageCampaignExecution.TotalSeconds:0.###}s\n" +
            $"Total simulation ticks: {summary.TotalSimulationTicks}\n" +
            $"Seeds requiring investigation: " +
            $"{(investigationSeeds.Length == 0 ? "none" : string.Join(", ", investigationSeeds))}\n" +
            $"Results: {SessionDirectory}\n";
        File.WriteAllText(
            Path.Combine(SessionDirectory, "summary.txt"),
            text);
    }

    public void Dispose()
    {
        campaignWriter.Dispose();
        deathWriter.Dispose();
        failureWriter.Dispose();
    }

    private void WriteDeath(
        int seed,
        int startingLevel,
        AdaptivePlayerDeathEvent death,
        string? recordingFile)
    {
        WriteJsonLine(deathWriter, new
        {
            SchemaVersion = 1,
            CampaignSeed = seed,
            StartingLevel = startingLevel,
            FailureLevel = death.DisplayedLevel,
            death.GlobalTick,
            LevelRelativeTick = death.LevelRelativeTick,
            death.Score,
            death.LivesBefore,
            death.LivesAfter,
            Cause = death.ProductionCause.Cause,
            death.ProductionCause.ResponsibleActorKind,
            death.ProductionCause.ResponsibleActorIdentity,
            death.ProductionCause.ResponsibleLane,
            death.ProductionCause.ResponsibleDepth,
            death.ProductionCause.Detail,
            death.ProductionCause.ProjectileIdentity,
            death.ProductionCause.ProjectileSourceKind,
            death.ProductionCause.ProjectileSourceIdentity,
            death.BlasterLane,
            death.BlasterLanePosition,
            death.BlasterDepth,
            death.SuperZapperCharges,
            death.ActivePlayerShotCount,
            death.PlayerShotLimit,
            death.PlayerShotReloadTicksRemaining,
            death.SelectedTargetKind,
            RecordingFile = recordingFile,
            SourceRevision = GetSourceRevision(),
            GameplayConfiguration =
                "Adaptive Test Player; normal production damage; bounded headless campaign"
        });
    }

    private string? SaveReplay(
        int seed,
        int startingLevel,
        Tempest.Game.Systems.PlayerInputRecorder? recording,
        IReadOnlyList<GameplayFailureReplayEvent> events)
    {
        if (!recordFailureReplays || recording is null || events.Count == 0)
            return null;

        string replayDirectory = Path.Combine(SessionDirectory, "replays");
        Directory.CreateDirectory(replayDirectory);
        string path = Path.Combine(
            replayDirectory,
            $"campaign-seed-{seed.ToString(System.Globalization.CultureInfo.InvariantCulture)}.json");
        GameplayFailureReplayMetadata metadata = new(
            SchemaVersion: 1,
            CampaignSeed: seed,
            StartingDisplayedLevel: startingLevel,
            StartingLives: recording.StartupConfiguration.StartingLives,
            TerminalDisplayedLevel: endingLevel,
            CampaignResultsReference: "campaigns.jsonl",
            RecordedDurationTicks: recording.DurationTicks,
            SourceRevision: GetSourceRevision(),
            Events: events);
        GameplayRecordingFile.SaveNew(path, recording, metadata);
        return Path.GetRelativePath(SessionDirectory, path);
    }

    private static IReadOnlyList<GameplayFailureReplayEvent>
        CreateCampaignFailureEvents(HeadlessAdaptiveCampaignRunResult result)
    {
        List<GameplayFailureReplayEvent> events = CreateDeathEvents(result.DeathEvents);
        switch (result.StopReason)
        {
            case HeadlessAdaptiveCampaignStopReason.SimulationTickTimeout:
            case HeadlessAdaptiveCampaignStopReason.WallClockTimeout:
            case HeadlessAdaptiveCampaignStopReason.Interrupted:
                events.Add(new(
                    result.StopReason.ToString(),
                    result.FinalDisplayedLevel,
                    result.TotalSimulationTicks,
                    result.InputRecording?.DurationTicks ??
                        result.TotalSimulationTicks,
                    result.StopReason switch
                    {
                        HeadlessAdaptiveCampaignStopReason.SimulationTickTimeout =>
                            "The bounded simulation tick limit was reached.",
                        HeadlessAdaptiveCampaignStopReason.WallClockTimeout =>
                            "The campaign wall-clock timeout was reached.",
                        _ => "The session or campaign was interrupted."
                    }));
                break;
            case HeadlessAdaptiveCampaignStopReason.GameOver
                when result.DeathCount == 0:
                events.Add(new(
                    "GameOver",
                    result.FinalDisplayedLevel,
                    result.TotalSimulationTicks,
                    result.InputRecording?.DurationTicks ??
                        result.TotalSimulationTicks,
                    "The campaign ended in Game Over."));
                break;
        }
        return events;
    }

    private static List<GameplayFailureReplayEvent> CreateDeathEvents(
        IReadOnlyList<AdaptivePlayerDeathEvent> deaths) =>
        deaths.Select(death => new GameplayFailureReplayEvent(
            "BlasterDeath",
            death.DisplayedLevel,
            death.GlobalTick,
            death.GlobalTick + 1,
            death.ProductionCause.Cause.ToString())).ToList();

    private static int GetExceptionReplayBoundary(
        Tempest.Game.Systems.PlayerInputRecorder? recording) =>
        recording?.DurationTicks ?? 0;

    private void WriteFailure(
        int seed,
        int displayedLevel,
        int globalTick,
        string classification,
        string message,
        string? recordingFile,
        string? exceptionType = null,
        string? stackTrace = null)
    {
        WriteJsonLine(failureWriter, new
        {
            SchemaVersion = 1,
            CampaignSeed = seed,
            DisplayedLevel = displayedLevel,
            GlobalTick = globalTick,
            Classification = classification,
            ExceptionType = exceptionType,
            Message = message,
            StackTrace = stackTrace,
            RecordingFile = recordingFile,
            SourceRevision = GetSourceRevision()
        });
    }

    internal static string GetSourceRevision()
    {
        Assembly assembly = typeof(HeadlessCampaignSessionResultWriter).Assembly;
        string? informational =
            assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion;
        return informational ?? assembly.GetName().Version?.ToString() ?? "unknown";
    }

    private static StreamWriter CreateNewWriter(string path) =>
        new(
            new FileStream(
                path,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.ReadWrite),
            new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
        {
            AutoFlush = true
        };

    private static void WriteJsonLine<T>(StreamWriter writer, T value)
    {
        writer.WriteLine(JsonSerializer.Serialize(value, JsonOptions));
    }

    private static void WriteJson<T>(string path, T value)
    {
        string json = JsonSerializer.Serialize(value, PrettyJsonOptions);
        using FileStream stream = new(
            path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        using StreamWriter writer = new(
            stream, new System.Text.UTF8Encoding(false));
        writer.Write(json);
    }
}
