using System.Text.Json;
using Tempest.Game.Debug;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class HeadlessCampaignSessionTests
{
    [Fact]
    public void SessionCliParsesUnattendedOptions()
    {
        Assert.True(HeadlessCampaignSessionCli.TryParse(
            [
                "--headless-campaign-runner",
                "--session-duration", "4h",
                "--starting-seed", "1235",
                "--seed-count", "25",
                "--starting-level", "12",
                "--ending-level", "32",
                "--lives", "7",
                "--campaign-timeout-seconds", "420",
                "--output-directory", "C:\\TempestRuns",
                "--record-campaign-failures"
            ],
            out HeadlessCampaignSessionOptions options,
            out string? error));

        Assert.Null(error);
        Assert.Equal(1235, options.StartingSeed);
        Assert.Equal(25, options.SeedCount);
        Assert.Equal(12, options.StartingLevel);
        Assert.Equal(32, options.EndingLevel);
        Assert.Equal(7, options.StartingLives);
        Assert.Equal(TimeSpan.FromHours(4), options.SessionDuration);
        Assert.Equal(TimeSpan.FromMinutes(7), options.CampaignTimeout);
        Assert.Equal("C:\\TempestRuns", options.OutputDirectory);
        Assert.True(options.RecordFailureReplays);
    }

    [Fact]
    public void SessionCliDefaultsToBoundedLevelOneCampaigns()
    {
        Assert.True(HeadlessCampaignSessionCli.TryParse(
            ["--headless-campaign-runner"],
            out HeadlessCampaignSessionOptions options,
            out string? error));

        Assert.Null(error);
        Assert.Equal(1, options.StartingLevel);
        Assert.Equal(96, options.EndingLevel);
        Assert.Equal(3, options.StartingLives);
        Assert.Equal(
            VisibleAdaptivePlayerController.DefaultRandomSeed,
            options.StartingSeed);
        Assert.Null(options.SeedCount);
        Assert.Equal(TimeSpan.FromHours(1), options.SessionDuration);
        Assert.Equal(
            HeadlessAdaptiveCampaignRunner.DefaultWallClockTimeout,
            options.CampaignTimeout);
        Assert.False(options.RecordFailureReplays);
    }

    [Fact]
    public void SequentialRunnerCreatesFreshIndependentCampaigns()
    {
        HeadlessAdaptiveCampaignRunner runner = new();
        HeadlessAdaptiveCampaignRunResult first = runner.Run(
            1235,
            startingLevel: 1,
            wallClockTimeout: TimeSpan.FromTicks(1),
            startingLives: 7);
        HeadlessAdaptiveCampaignRunResult second = runner.Run(
            1235,
            startingLevel: 1,
            wallClockTimeout: TimeSpan.FromTicks(1),
            startingLives: 7);

        Assert.NotSame(first.Policy, second.Policy);
        Assert.Equal(first.RandomSeed, second.RandomSeed);
        Assert.Equal(first.TotalSimulationTicks, second.TotalSimulationTicks);
        Assert.Equal(first.FinalScore, second.FinalScore);
        Assert.Equal(first.FinalLives, second.FinalLives);
        Assert.Empty(first.DeathEvents);
        Assert.Empty(second.DeathEvents);
    }

    [Fact]
    public void SessionSchedulesSequentialSeedsAndHonorsSeedCount()
    {
        string root = CreateTempDirectory();
        try
        {
            List<int> seeds = [];
            HeadlessCampaignSessionRunner runner = new(
                (seed, _, _, _, _, _, _, _) =>
                {
                    seeds.Add(seed);
                    return CreateResult(seed);
                },
                new TestClock());
            HeadlessCampaignSessionRunResult result = runner.Run(
                Options(root, seedCount: 3));

            Assert.Equal([1235, 1236, 1237], seeds);
            Assert.Equal(
                HeadlessCampaignSessionStopReason.SeedCountReached,
                result.Summary.CompletionStatus);
            Assert.Equal(3, result.Summary.CampaignsAttempted);
            Assert.Equal(3, result.Summary.CampaignsCompleted);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void SessionDoesNotStartAnotherCampaignAfterDeadline()
    {
        string root = CreateTempDirectory();
        try
        {
            TestClock clock = new();
            int attempts = 0;
            HeadlessCampaignSessionRunner runner = new(
                (seed, _, _, _, _, _, _, _) =>
                {
                    attempts++;
                    clock.Advance(TimeSpan.FromMinutes(6));
                    return CreateResult(seed);
                },
                clock);

            HeadlessCampaignSessionRunResult result = runner.Run(
                Options(
                    root,
                    seedCount: null,
                    sessionDuration: TimeSpan.FromMinutes(5)));

            Assert.Equal(1, attempts);
            Assert.Equal(
                HeadlessCampaignSessionStopReason.SessionDurationReached,
                result.Summary.CompletionStatus);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void SessionPersistsCampaignsDeathsAndTimeoutsIncrementally()
    {
        string root = CreateTempDirectory();
        try
        {
            int calls = 0;
            HeadlessCampaignSessionRunner runner = new(
                (seed, _, _, _, _, _, _, _) =>
                {
                    calls++;
                    if (calls == 2)
                    {
                        string sessionDirectory =
                            Assert.Single(Directory.GetDirectories(root));
                        string campaignFile =
                            Path.Combine(sessionDirectory, "campaigns.jsonl");
                        Assert.Single(ReadLinesWhileWriterIsOpen(campaignFile));
                        string deathFile =
                            Path.Combine(sessionDirectory, "deaths.jsonl");
                        Assert.Equal(2, ReadLinesWhileWriterIsOpen(deathFile).Length);
                    }
                    if (calls == 1)
                    {
                        return CreateResult(
                            seed,
                            deaths:
                            [
                                CreateDeath(seed, displayedLevel: 8, tick: 800),
                                CreateDeath(seed, displayedLevel: 9, tick: 901)
                            ]);
                    }
                    return CreateResult(
                        seed,
                        HeadlessAdaptiveCampaignStopReason.WallClockTimeout);
                },
                new TestClock());
            HeadlessCampaignSessionRunResult result = runner.Run(
                Options(root, seedCount: 3));

            Assert.Equal(3, result.Summary.CampaignsAttempted);
            Assert.Equal(1, result.Summary.CampaignsContainingDeaths);
            Assert.Equal(2, result.Summary.TotalDeaths);
            Assert.Equal(2, result.Summary.Timeouts);
            string[] campaignLines = File.ReadAllLines(
                Path.Combine(result.ResultsDirectory, "campaigns.jsonl"));
            Assert.Equal(3, campaignLines.Length);
            using JsonDocument firstCampaign =
                JsonDocument.Parse(campaignLines[0]);
            using JsonDocument deathFreeCampaign =
                JsonDocument.Parse(campaignLines[1]);
            Assert.Equal(
                1235,
                firstCampaign.RootElement.GetProperty("randomSeed").GetInt32());
            Assert.Equal(
                2,
                firstCampaign.RootElement.GetProperty("totalDeaths").GetInt32());
            Assert.Equal(
                0,
                deathFreeCampaign.RootElement.GetProperty("totalDeaths").GetInt32());
            string[] deathLines = File.ReadAllLines(
                Path.Combine(result.ResultsDirectory, "deaths.jsonl"));
            Assert.Collection(
                deathLines.Select(line => JsonDocument.Parse(line)),
                document => AssertDeathAssociation(document, 8, 800),
                document => AssertDeathAssociation(document, 9, 901));
            Assert.True(
                File.Exists(Path.Combine(result.ResultsDirectory, "summary.json")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void SessionRecordsExceptionsAndContinuesSafely()
    {
        string root = CreateTempDirectory();
        try
        {
            List<int> seeds = [];
            HeadlessCampaignSessionRunner runner = new(
                (seed, _, _, _, _, _, _, _) =>
                {
                    seeds.Add(seed);
                    if (seed == 1235)
                    {
                        throw new HeadlessAdaptiveCampaignExecutionException(
                            seed,
                            1,
                            47,
                            3,
                            3,
                            900,
                            2,
                            TimeSpan.FromSeconds(2),
                            [],
                            new InvalidOperationException("synthetic failure"));
                    }
                    return CreateResult(seed);
                },
                new TestClock());

            HeadlessCampaignSessionRunResult result = runner.Run(
                Options(root, seedCount: 2));
            string[] failureLines =
                File.ReadAllLines(Path.Combine(result.ResultsDirectory, "failures.jsonl"));
            using JsonDocument failure = JsonDocument.Parse(
                Assert.Single(failureLines));

            Assert.Equal([1235, 1236], seeds);
            Assert.Equal(1, result.Summary.Exceptions);
            Assert.Contains(
                1235, result.Summary.SeedsRequiringInvestigation);
            Assert.Equal(
                1235,
                failure.RootElement.GetProperty("campaignSeed").GetInt32());
            Assert.Equal(
                47,
                failure.RootElement.GetProperty("globalTick").GetInt32());
            Assert.Equal(
                "synthetic failure",
                failure.RootElement.GetProperty("message").GetString());
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void SessionPreservesExistingFilesAndRecordsInterruption()
    {
        string root = CreateTempDirectory();
        try
        {
            string sentinel = Path.Combine(root, "existing.txt");
            File.WriteAllText(sentinel, "preserve");
            using CancellationTokenSource cancellation = new();
            HeadlessCampaignSessionRunner runner = new(
                (seed, _, _, _, token, _, _, _) =>
                {
                    cancellation.Cancel();
                    return CreateResult(
                        seed,
                        HeadlessAdaptiveCampaignStopReason.Interrupted);
                },
                new TestClock());

            HeadlessCampaignSessionRunResult result = runner.Run(
                Options(root, seedCount: 10),
                cancellation.Token);

            Assert.Equal("preserve", File.ReadAllText(sentinel));
            Assert.Equal(
                HeadlessCampaignSessionStopReason.Interrupted,
                result.Summary.CompletionStatus);
            Assert.Equal(1, result.Summary.InterruptedCampaigns);
            Assert.Contains(1235, result.Summary.SeedsRequiringInvestigation);
            Assert.Single(
                File.ReadAllLines(
                    Path.Combine(result.ResultsDirectory, "campaigns.jsonl")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void SessionCliRejectsMalformedOrConflictingOptions()
    {
        Assert.False(HeadlessCampaignSessionCli.TryParse(
            [
                "--headless-campaign-runner",
                "--session-duration", "not-a-duration"
            ],
            out _, out string? durationError));
        Assert.Contains("positive duration", durationError);

        Assert.False(HeadlessCampaignSessionCli.TryParse(
            [
                "--headless-campaign-runner",
                "--headless-test-player"
            ],
            out _, out string? conflictError));
        Assert.Contains("cannot be combined", conflictError);
    }

    [Fact]
    public void SessionCliParsesIndependentLevelRangeBoundaries()
    {
        Assert.True(HeadlessCampaignSessionCli.TryParse(
            [
                "--headless-campaign-runner",
                "--starting-level", "17",
                "--ending-level", "32"
            ],
            out HeadlessCampaignSessionOptions range, out string? rangeError));
        Assert.Null(rangeError);
        Assert.Equal(17, range.StartingLevel);
        Assert.Equal(32, range.EndingLevel);

        Assert.True(HeadlessCampaignSessionCli.TryParse(
            [
                "--headless-campaign-runner",
                "--starting-level", "17"
            ],
            out HeadlessCampaignSessionOptions startingOnly,
            out string? startingOnlyError));
        Assert.Null(startingOnlyError);
        Assert.Equal(17, startingOnly.StartingLevel);
        Assert.Equal(96, startingOnly.EndingLevel);

        Assert.True(HeadlessCampaignSessionCli.TryParse(
            [
                "--headless-campaign-runner",
                "--starting-level", "41",
                "--ending-level", "41"
            ],
            out HeadlessCampaignSessionOptions single, out string? singleError));
        Assert.Null(singleError);
        Assert.Equal(41, single.StartingLevel);
        Assert.Equal(41, single.EndingLevel);

        Assert.True(HeadlessCampaignSessionCli.TryParse(
            [
                "--headless-campaign-runner",
                "--ending-level", "99"
            ],
            out HeadlessCampaignSessionOptions terminal, out string? terminalError));
        Assert.Null(terminalError);
        Assert.Equal(1, terminal.StartingLevel);
        Assert.Equal(99, terminal.EndingLevel);
    }

    [Theory]
    [InlineData("--starting-level", "0")]
    [InlineData("--starting-level", "100")]
    [InlineData("--ending-level", "0")]
    [InlineData("--ending-level", "100")]
    public void SessionCliRejectsInvalidProductionLevelBoundaries(
        string option, string value)
    {
        Assert.False(HeadlessCampaignSessionCli.TryParse(
            ["--headless-campaign-runner", option, value],
            out _, out string? error));
        Assert.NotNull(error);
    }

    [Fact]
    public void SessionCliRejectsDescendingAndConflictingLevelRanges()
    {
        Assert.False(HeadlessCampaignSessionCli.TryParse(
            [
                "--headless-campaign-runner",
                "--starting-level", "33",
                "--ending-level", "32"
            ],
            out _, out string? descendingError));
        Assert.Contains("cannot exceed", descendingError);

        Assert.False(HeadlessCampaignSessionCli.TryParse(
            [
                "--headless-campaign-runner",
                "--level", "17",
                "--starting-level", "18"
            ],
            out _, out string? conflictError));
        Assert.Contains("mutually exclusive", conflictError);
    }

    [Fact]
    public void SessionPassesFreshRangeAndLivesToEverySequentialSeed()
    {
        string root = CreateTempDirectory();
        try
        {
            List<(int Seed, int Start, int End, int Lives)> starts = [];
            HeadlessCampaignSessionRunner runner = new(
                (seed, start, _, lives, _, _, end, _) =>
                {
                    starts.Add((seed, start, end, lives));
                    return CreateResult(
                        seed,
                        startingLevel: start,
                        endingLevel: end,
                        startingLives: lives,
                        finalDisplayedLevel: end);
                },
                new TestClock());
            HeadlessCampaignSessionOptions options = Options(
                root, seedCount: 3, startingLevel: 17, endingLevel: 32,
                startingLives: 7);

            HeadlessCampaignSessionRunResult result = runner.Run(options);

            Assert.Equal(
                [(1235, 17, 32, 7), (1236, 17, 32, 7), (1237, 17, 32, 7)],
                starts);
            Assert.Equal(3, result.Summary.CampaignsCompleted);
            Assert.All(File.ReadAllLines(
                Path.Combine(result.ResultsDirectory, "campaigns.jsonl")),
                line =>
                {
                    using JsonDocument document = JsonDocument.Parse(line);
                    Assert.Equal(
                        17,
                        document.RootElement.GetProperty("startingLevel").GetInt32());
                    Assert.Equal(
                        32,
                        document.RootElement.GetProperty("endingLevel").GetInt32());
                    Assert.Equal(
                        7,
                        document.RootElement.GetProperty("startingLives").GetInt32());
                });
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void GracefulStopCompletesCurrentCampaignAndPreventsNextCampaign()
    {
        string root = CreateTempDirectory();
        try
        {
            TestStopRequest stopRequest = new();
            int attempts = 0;
            List<string> progress = [];
            HeadlessCampaignSessionRunner runner = new(
                (seed, _, _, _, _, _, _, pollStopRequest) =>
                {
                    attempts++;
                    stopRequest.RequestStop();
                    pollStopRequest();
                    stopRequest.RequestStop();
                    pollStopRequest();
                    return CreateResult(seed);
                },
                new TestClock(),
                stopRequest);

            HeadlessCampaignSessionRunResult result = runner.Run(
                Options(root, seedCount: 10), progress: progress.Add);

            Assert.Equal(1, attempts);
            Assert.Equal(
                HeadlessCampaignSessionStopReason.GracefulStopRequested,
                result.Summary.CompletionStatus);
            Assert.Equal(1, result.Summary.CampaignsCompleted);
            Assert.Single(File.ReadAllLines(
                Path.Combine(result.ResultsDirectory, "campaigns.jsonl")));
            using JsonDocument summary = JsonDocument.Parse(File.ReadAllText(
                Path.Combine(result.ResultsDirectory, "summary.json")));
            Assert.Equal(
                "GracefulStopRequested",
                summary.RootElement.GetProperty("completionStatus").GetString());
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void ConsoleStopRequestIsIdempotentAndIgnoresOtherKeys()
    {
        Queue<ConsoleKeyInfo> keys = new(
        [
            new('x', ConsoleKey.X, false, false, false),
            new('q', ConsoleKey.Q, false, false, false),
            new('q', ConsoleKey.Q, false, false, false)
        ]);
        using StringWriter output = new();
        ConsoleHeadlessCampaignSessionStopRequest stopRequest = new(
            output,
            () => keys.Count > 0,
            () => keys.Dequeue());

        stopRequest.Poll();
        stopRequest.Poll();
        stopRequest.Poll();

        Assert.True(stopRequest.IsStopRequested);
        Assert.Single(output.ToString().Split(
            Environment.NewLine,
            StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public void ConsoleStopRequestHandlesUnavailableInputWithoutBlocking()
    {
        using StringWriter output = new();
        ConsoleHeadlessCampaignSessionStopRequest stopRequest = new(
            output,
            () => throw new InvalidOperationException("no console"),
            () => throw new InvalidOperationException("unreachable"));

        stopRequest.Poll();
        stopRequest.Poll();

        Assert.False(stopRequest.IsStopRequested);
        Assert.Equal(string.Empty, output.ToString());
    }

    private static HeadlessCampaignSessionOptions Options(
        string root,
        int? seedCount = 1,
        TimeSpan? sessionDuration = null,
        int startingLevel = 1,
        int endingLevel = 96,
        int startingLives = 3) =>
        new(
            1235,
            seedCount,
            startingLevel,
            startingLives,
            sessionDuration ?? TimeSpan.FromMinutes(10),
            TimeSpan.FromMinutes(5),
            root,
            EndingLevel: endingLevel);

    private static HeadlessAdaptiveCampaignRunResult CreateResult(
        int seed,
        HeadlessAdaptiveCampaignStopReason outcome =
            HeadlessAdaptiveCampaignStopReason.CompletedThroughTerminalLevel,
        IReadOnlyList<AdaptivePlayerDeathEvent>? deaths = null,
        int startingLevel = 1,
        int endingLevel = 96,
        int startingLives = 3,
        int? finalDisplayedLevel = null) =>
        new(
            seed,
            startingLevel,
            outcome,
            1_000,
            1_000 * TempestGame.SimulationStepSeconds,
            TimeSpan.FromSeconds(1),
            finalDisplayedLevel ?? endingLevel,
            finalDisplayedLevel ?? endingLevel,
            50_000,
            startingLives,
            deaths ?? [],
            new AdaptiveOffensivePlayerPolicy(),
            startingLives,
            endingLevel);

    private static AdaptivePlayerDeathEvent CreateDeath(
        int seed,
        int displayedLevel,
        int tick)
    {
        PlayerDeathCauseDiagnostic cause = new(
            seed,
            tick,
            displayedLevel,
            PlayerDeathCauseKind.EnemyProjectile,
            "Tanker",
            $"tanker:{seed}",
            4,
            100,
            "synthetic death");
        return new(
            tick,
            tick / 10,
            displayedLevel,
            cause,
            4,
            0,
            400,
            50_000,
            3,
            2,
            2,
            1,
            true,
            0,
            2,
            null,
            null,
            default,
            default,
            new AdaptiveTankerAttackObservation(
                false, false, null, null, 0, 0, 0, 0, 0, 0, 0, 0,
                null, null, null, null, 0),
            [],
            []);
    }

    private static string CreateTempDirectory()
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            $"tempest-headless-session-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }

    private static string[] ReadLinesWhileWriterIsOpen(string path)
    {
        using FileStream stream = new(
            path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using StreamReader reader = new(stream);
        List<string> lines = [];
        while (reader.ReadLine() is { } line)
            lines.Add(line);
        return lines.ToArray();
    }

    private static void AssertDeathAssociation(
        JsonDocument document,
        int expectedLevel,
        int expectedTick)
    {
        Assert.Equal(
            1235,
            document.RootElement.GetProperty("campaignSeed").GetInt32());
        Assert.Equal(
            expectedLevel,
            document.RootElement.GetProperty("failureLevel").GetInt32());
        Assert.Equal(
            expectedTick,
            document.RootElement.GetProperty("globalTick").GetInt32());
        document.Dispose();
    }

    private sealed class TestClock : IHeadlessCampaignSessionClock
    {
        public DateTimeOffset UtcNow { get; private set; } =
            new(2026, 12, 26, 12, 0, 0, TimeSpan.Zero);
        public TimeSpan Elapsed { get; private set; }

        public void Advance(TimeSpan duration)
        {
            Elapsed += duration;
            UtcNow += duration;
        }
    }

    private sealed class TestStopRequest :
        IHeadlessCampaignSessionStopRequest
    {
        public bool IsStopRequested { get; private set; }

        public void RequestStop() => IsStopRequested = true;

        public void Poll()
        {
        }
    }
}
