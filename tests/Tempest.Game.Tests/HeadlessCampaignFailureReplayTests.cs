using System.Text.Json;
using Tempest.Game.Debug;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class HeadlessCampaignFailureReplayTests
{
    [Fact]
    public void SerializedPrimaryEventLoadsThroughVisiblePlaybackInitialization()
    {
        string path = WriteSerializedRecording(includeFailureReplay: true);
        try
        {
            Assert.True(DebugController.TryParseGameplayFileCommand(
                ["--playback-file", path],
                out GameplayFileCommand? command,
                out _));
            Assert.Equal(GameplayFileMode.Playback, command!.Mode);

            GameplayRecording recording =
                GameplayRecordingFile.LoadRecording(command.Path);
            GameplayFailureReplayMetadata metadata =
                Assert.IsType<GameplayFailureReplayMetadata>(
                    recording.FailureReplayMetadata);
            GameplayFailureReplayEvent primary =
                Assert.IsType<GameplayFailureReplayEvent>(metadata.PrimaryEvent);

            Assert.Equal("WallClockTimeout", primary.Classification);
            Assert.Equal(4, primary.DisplayedLevel);
            Assert.Equal(1, primary.GlobalTick);
            Assert.Equal(1, primary.ReplayBoundary);
            Assert.Equal(99, metadata.TerminalDisplayedLevel);

            GameplayPlaybackSession visibleInitialization =
                GameplayPlaybackSession.FromRecording(
                    recording, SilentAudioEvents.Instance);
            Assert.Equal(0, visibleInitialization.CurrentBoundary);
            Assert.Equal(1, visibleInitialization.RunToBoundary(1).Boundary);

            GameplayPlaybackRunResult first =
                new HeadlessGameplayPlaybackRunner(path).RunToCompletion();
            GameplayPlaybackRunResult repeated =
                new HeadlessGameplayPlaybackRunner(path).RunToCompletion();
            Assert.True(first.IsRecordingComplete);
            Assert.True(repeated.IsRecordingComplete);
            AssertEquivalentState(first.StateSummary, repeated.StateSummary);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void SerializedOrdinaryRecordingRemainsCompatible()
    {
        string path = WriteSerializedRecording(includeFailureReplay: false);
        try
        {
            GameplayRecording recording =
                GameplayRecordingFile.LoadRecording(path);

            Assert.Null(recording.FailureReplayMetadata);
            GameplayPlaybackRunResult result =
                new HeadlessGameplayPlaybackRunner(recording).RunToCompletion();
            Assert.True(result.IsRecordingComplete);
            Assert.Equal(1, result.AchievedBoundary);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void SessionPersistsOneReplayForMultipleDeathsAndAssociatesResults()
    {
        string root = CreateTempDirectory();
        try
        {
            PlayerInputRecorder recording = CreateRecording(
                seed: 412, ticks: 12);
            HeadlessCampaignSessionRunner runner = new(
                (seed, _, _, _, _, recordInputs, _, _) =>
                {
                    Assert.True(recordInputs);
                    return CreateResult(seed, recording, [
                        CreateDeath(seed, 8, 3),
                        CreateDeath(seed, 11, 4)
                    ]);
                });

            HeadlessCampaignSessionRunResult session =
                runner.Run(Options(root, recordFailures: true));
            string replayReference = ReadSingleProperty(
                Path.Combine(session.ResultsDirectory, "campaigns.jsonl"),
                "recordingFile");
            string replayPath = Path.Combine(
                session.ResultsDirectory, replayReference);
            string[] deathLines = File.ReadAllLines(
                Path.Combine(session.ResultsDirectory, "deaths.jsonl"));

            Assert.Single(
                Directory.GetFiles(
                    Path.Combine(session.ResultsDirectory, "replays")));
            Assert.All(deathLines, line =>
            {
                using JsonDocument document = JsonDocument.Parse(line);
                Assert.Equal(
                    replayReference,
                    document.RootElement.GetProperty("recordingFile").GetString());
            });

            GameplayRecording replay =
                GameplayRecordingFile.LoadRecording(replayPath);
            GameplayFailureReplayMetadata metadata =
                Assert.IsType<GameplayFailureReplayMetadata>(
                    replay.FailureReplayMetadata);
            Assert.Equal(96, metadata.TerminalDisplayedLevel);
            Assert.Equal([3, 4], metadata.Events
                .Where(replayEvent =>
                    replayEvent.Classification == "BlasterDeath")
                .Select(replayEvent => replayEvent.DisplayedLevel));
            Assert.Equal([9, 12], metadata.Events
                .Where(replayEvent =>
                    replayEvent.Classification == "BlasterDeath")
                .Select(replayEvent => replayEvent.ReplayBoundary));

            GameplayStateSummary originalBoundary =
                ReplayToBoundary(replay, metadata.Events[1].ReplayBoundary);
            GameplayStateSummary repeatedBoundary =
                ReplayToBoundary(replay, metadata.Events[1].ReplayBoundary);
            AssertEquivalentState(originalBoundary, repeatedBoundary);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void TimeoutReplayIsAssociatedWithCampaignAndFailureRecord()
    {
        string root = CreateTempDirectory();
        try
        {
            PlayerInputRecorder recording =
                CreateRecording(seed: 412, ticks: 15);
            HeadlessCampaignSessionRunner runner = new(
                (seed, _, _, _, _, _, _, _) => CreateResult(
                    seed,
                    recording,
                    [],
                    HeadlessAdaptiveCampaignStopReason.WallClockTimeout));

            HeadlessCampaignSessionRunResult session =
                runner.Run(Options(root, recordFailures: true));
            string replayReference = ReadSingleProperty(
                Path.Combine(session.ResultsDirectory, "campaigns.jsonl"),
                "recordingFile");
            using JsonDocument failure = JsonDocument.Parse(
                Assert.Single(File.ReadAllLines(
                    Path.Combine(session.ResultsDirectory, "failures.jsonl"))));

            Assert.Equal(
                "WallClockTimeout",
                failure.RootElement.GetProperty("classification").GetString());
            Assert.Equal(
                replayReference,
                failure.RootElement.GetProperty("recordingFile").GetString());
            GameplayRecording replay = GameplayRecordingFile.LoadRecording(
                Path.Combine(session.ResultsDirectory, replayReference));
            GameplayFailureReplayMetadata metadata =
                Assert.IsType<GameplayFailureReplayMetadata>(
                    replay.FailureReplayMetadata);
            GameplayFailureReplayEvent primary =
                Assert.IsType<GameplayFailureReplayEvent>(metadata.PrimaryEvent);
            Assert.Equal(
                "WallClockTimeout",
                Assert.Single(metadata.Events).Classification);
            Assert.Equal("WallClockTimeout", primary.Classification);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void ExceptionalCampaignPersistsFailingInputForDeterministicConsumption()
    {
        string root = CreateTempDirectory();
        try
        {
            PlayerInputRecorder recording =
                CreateRecording(seed: 901, ticks: 6);
            HeadlessAdaptiveCampaignExecutionException exception =
                new(
                    901,
                    1,
                    5,
                    2,
                    2,
                    700,
                    2,
                    TimeSpan.FromMilliseconds(20),
                    [],
                    new InvalidOperationException("deterministic failure"))
                {
                    InputRecording = recording
                };
            HeadlessCampaignSessionRunner runner = new(
                (seed, _, _, _, _, _, _, _) =>
                    throw exception);

            HeadlessCampaignSessionRunResult session =
                runner.Run(Options(root, recordFailures: true));
            string replayReference = ReadSingleProperty(
                Path.Combine(session.ResultsDirectory, "campaigns.jsonl"),
                "recordingFile");
            GameplayRecording replay = GameplayRecordingFile.LoadRecording(
                Path.Combine(session.ResultsDirectory, replayReference));
            GameplayFailureReplayEvent replayEvent =
                Assert.Single(Assert.IsType<GameplayFailureReplayMetadata>(
                    replay.FailureReplayMetadata).Events);

            Assert.Equal("Exception", replayEvent.Classification);
            Assert.Equal(6, replayEvent.ReplayBoundary);
            GameplayPlaybackRunResult result =
                new HeadlessGameplayPlaybackRunner(replay).RunToCompletion();
            Assert.Equal(6, result.AchievedBoundary);
            Assert.True(result.IsRecordingComplete);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void SuccessfulCampaignsDoNotCreateFailureReplayOutput()
    {
        string root = CreateTempDirectory();
        try
        {
            PlayerInputRecorder recording =
                CreateRecording(seed: 902, ticks: 5);
            HeadlessCampaignSessionRunner runner = new(
                (seed, _, _, _, _, _, _, _) => CreateResult(seed, recording));

            HeadlessCampaignSessionRunResult session =
                runner.Run(Options(root, recordFailures: true));

            Assert.False(Directory.Exists(
                Path.Combine(session.ResultsDirectory, "replays")));
            Assert.Empty(File.ReadAllLines(
                Path.Combine(session.ResultsDirectory, "failures.jsonl")));
            Assert.Equal(
                string.Empty,
                ReadSingleOptionalProperty(
                    Path.Combine(session.ResultsDirectory, "campaigns.jsonl"),
                    "recordingFile"));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void RecordingCaptureDoesNotChangeAdaptiveControllerBehavior()
    {
        VisibleAdaptivePlayerController ordinary = new(
            914,
            SilentAudioEvents.Instance,
            captureDeathTelemetry: true,
            boundedCampaign: true,
            startingLives: 5);
        VisibleAdaptivePlayerController recorded = new(
            914,
            SilentAudioEvents.Instance,
            captureDeathTelemetry: true,
            boundedCampaign: true,
            startingLives: 5);
        PlayerInputRecorder recorder =
            new(recorded.StartupConfiguration);

        for (int tick = 0; tick < 120 && ordinary.IsActive; tick++)
        {
            ordinary.Step();
            recorded.Step(recorder);
        }

        Assert.Equal(ordinary.Ticks, recorded.Ticks);
        Assert.Equal(ordinary.Game.CurrentLevel.Configuration.DisplayedLevel,
            recorded.Game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(ordinary.Game.Score.Score, recorded.Game.Score.Score);
        Assert.Equal(ordinary.Game.Player.Lives, recorded.Game.Player.Lives);
        Assert.Equal(ordinary.LastInput, recorded.LastInput);
        Assert.Equal(ordinary.LastSnapshot?.PlayerLane,
            recorded.LastSnapshot?.PlayerLane);
        Assert.Equal(recorded.Ticks, recorder.DurationTicks);

        GameplayPlaybackSession replay = new(
            recorded.StartupConfiguration,
            recorder.CreateReplay(),
            terminalDisplayedLevel:
                VisibleAdaptivePlayerController.TerminalLevel);
        GameplayStateSummary replayed =
            replay.RunToBoundary(recorded.Ticks);
        Assert.Equal(
            recorded.Game.CurrentLevel.Configuration.DisplayedLevel,
            replayed.CurrentDisplayedLevel);
        Assert.Equal(recorded.Game.Score.Score, replayed.Score);
        Assert.Equal(recorded.Game.Player.Lives, replayed.RemainingLives);
        Assert.Equal(recorded.Game.Player.EdgeIndex, replayed.PlayerLane);
        Assert.Equal(
            recorded.Game.Player.EdgePosition,
            replayed.PlayerLanePosition);
    }

    private static HeadlessCampaignSessionOptions Options(
        string root,
        bool recordFailures) =>
        new(
            412,
            1,
            1,
            3,
            TimeSpan.FromMinutes(1),
            TimeSpan.FromSeconds(30),
            root,
            recordFailures);

    private static HeadlessAdaptiveCampaignRunResult CreateResult(
        int seed,
        PlayerInputRecorder recording,
        IReadOnlyList<AdaptivePlayerDeathEvent>? deaths = null,
        HeadlessAdaptiveCampaignStopReason outcome =
            HeadlessAdaptiveCampaignStopReason.CompletedThroughTerminalLevel) =>
        new(
            seed,
            1,
            outcome,
            recording.DurationTicks,
            recording.DurationTicks * TempestGame.SimulationStepSeconds,
            TimeSpan.FromMilliseconds(10),
            1,
            1,
            0,
            3,
            deaths ?? [],
            new AdaptiveOffensivePlayerPolicy(),
            3,
            96)
        {
            InputRecording = recording
        };

    private static PlayerInputRecorder CreateRecording(int seed, int ticks)
    {
        PlayerInputRecorder recorder = new(
            new GameplayStartupConfiguration(1, 3, 1.0, seed));
        for (int tick = 0; tick < ticks; tick++)
            recorder.CaptureTick(
                tick,
                new PlayerInput(
                    tick % 3 == 0,
                    tick % 2 == 0 ? 0.5f : -0.5f,
                    tick % 5 == 0,
                    tick % 7 == 0,
                    tick % 11 == 0,
                    tick % 13 == 0 ? 0.25f : -0.25f));
        return recorder;
    }

    private static AdaptivePlayerDeathEvent CreateDeath(
        int seed,
        int tick,
        int displayedLevel)
    {
        PlayerDeathCauseDiagnostic cause = new(
            seed,
            tick,
            displayedLevel,
            PlayerDeathCauseKind.EnemyProjectile,
            "Tanker",
            $"tanker:{tick}",
            2,
            100,
            "synthetic deterministic death");
        return new(
            tick,
            tick,
            displayedLevel,
            cause,
            2,
            0,
            400,
            100,
            3,
            2,
            1,
            1,
            false,
            0,
            2,
            null,
            null,
            new PlayerInput(true, 0, false, false),
            default,
            new AdaptiveTankerAttackObservation(
                false, false, null, null, 0, 0, 0, 0, 0, 0, 0, 0,
                null, null, null, null, 0),
            [],
            []);
    }

    private static GameplayStateSummary ReplayToBoundary(
        GameplayRecording recording,
        int boundary) =>
        new GameplayPlaybackSession(
            recording.StartupConfiguration, recording.Replay).RunToBoundary(boundary);

    private static void AssertEquivalentState(
        GameplayStateSummary expected,
        GameplayStateSummary actual)
    {
        Assert.Equal(expected.Boundary, actual.Boundary);
        Assert.Equal(expected.CurrentDisplayedLevel, actual.CurrentDisplayedLevel);
        Assert.Equal(expected.LevelState, actual.LevelState);
        Assert.Equal(expected.Score, actual.Score);
        Assert.Equal(expected.RemainingLives, actual.RemainingLives);
        Assert.Equal(expected.PlayerLane, actual.PlayerLane);
        Assert.Equal(expected.PlayerLanePosition, actual.PlayerLanePosition);
        Assert.Equal(expected.PlayerDepth, actual.PlayerDepth);
        Assert.Equal(expected.ActiveFlipperCount, actual.ActiveFlipperCount);
    }

    private static string ReadSingleProperty(string path, string property)
    {
        using JsonDocument document = JsonDocument.Parse(
            Assert.Single(File.ReadAllLines(path)));
        return document.RootElement.GetProperty(property).GetString()
            ?? throw new InvalidDataException(
                $"Expected non-null property '{property}'.");
    }

    private static string ReadSingleOptionalProperty(
        string path,
        string property)
    {
        using JsonDocument document = JsonDocument.Parse(
            Assert.Single(File.ReadAllLines(path)));
        JsonElement value = document.RootElement.GetProperty(property);
        return value.ValueKind == JsonValueKind.Null
            ? string.Empty
            : value.GetString() ?? string.Empty;
    }

    private static string CreateTempDirectory()
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            $"tempest-failure-replay-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }

    private static string WriteSerializedRecording(bool includeFailureReplay)
    {
        string failureReplay = includeFailureReplay
            ? """
              "FailureReplay": {
                "SchemaVersion": 1,
                "CampaignSeed": 1235,
                "StartingDisplayedLevel": 1,
                "StartingLives": 3,
                "TerminalDisplayedLevel": 99,
                "CampaignResultsReference": "campaigns.jsonl",
                "RecordedDurationTicks": 1,
                "SourceRevision": "test",
                "Events": [
                  {
                    "Classification": "WallClockTimeout",
                    "DisplayedLevel": 4,
                    "GlobalTick": 1,
                    "ReplayBoundary": 1,
                    "Detail": "The campaign wall-clock timeout was reached."
                  }
                ],
                "PrimaryEvent": {
                  "Classification": "WallClockTimeout",
                  "DisplayedLevel": 4,
                  "GlobalTick": 1,
                  "ReplayBoundary": 1,
                  "Detail": "The campaign wall-clock timeout was reached."
                }
              },
              """
            : string.Empty;
        string path = Path.Combine(
            Path.GetTempPath(),
            $"tempest-serialized-playback-{Guid.NewGuid():N}.json");
        File.WriteAllText(
            path,
            $$"""
            {
              "Format": "tempest-gameplay-input",
              "Version": 2,
              "RandomSeed": 1235,
              "StartingScenario": "production",
              "StartingDisplayedLevel": 1,
              "StartingLives": 3,
              "RimSpeedMultiplier": 1,
              {{failureReplay}}
              "DurationTicks": 1,
              "Frames": [
                {
                  "SimulationTick": 0,
                  "RestartPressed": false,
                  "Input": {
                    "Fire": false,
                    "MouseDeltaX": 0,
                    "Left": false,
                    "Right": false,
                    "ZapPressed": false,
                    "ControllerAxis": 0
                  }
                }
              ]
            }
            """);
        return path;
    }
}
