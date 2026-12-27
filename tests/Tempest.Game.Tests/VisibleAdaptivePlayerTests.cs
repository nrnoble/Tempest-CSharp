using System.Reflection;
using Tempest.Game;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;
using Xunit;
using Xunit.Abstractions;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class VisibleAdaptivePlayerTests(ITestOutputHelper output)
{
    [Fact]
    public void VisibleModeUsesExpectedProductionBoundariesAndNormalDamage()
    {
        VisibleAdaptivePlayerController controller =
            new(4225, SilentAudioEvents.Instance);

        Assert.Equal(1, controller.Game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(3, controller.Game.Player.Lives);
        Assert.False(controller.Game.Invincible);
        Assert.Null(controller.Game.TerminalDisplayedLevel);
        Assert.Equal(VisibleAdaptiveRunOutcome.Running, controller.Outcome);
        Assert.Equal(int.MaxValue, controller.MaximumTicksForRun);
    }

    [Fact]
    public void PausedSingleStepsExecuteNormalAdaptiveDecisionsAndRemainPaused()
    {
        VisibleAdaptivePlayerController controller =
            new(4225, SilentAudioEvents.Instance);
        VisibleAdaptivePlayerController expected =
            new(4225, SilentAudioEvents.Instance);
        bool paused = true;

        if (InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: true))
            controller.Step();
        expected.Step();

        Assert.True(paused);
        Assert.Equal(1, controller.Ticks);
        Assert.Equal(expected.Ticks, controller.Ticks);
        Assert.Equal(expected.LastInput, controller.LastInput);
        Assert.Equal(expected.Game.Player.EdgeIndex, controller.Game.Player.EdgeIndex);
        Assert.Equal(expected.Game.Player.EdgePosition, controller.Game.Player.EdgePosition);

        if (InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: false))
            controller.Step();
        Assert.Equal(1, controller.Ticks);

        if (InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: true))
            controller.Step();
        expected.Step();
        Assert.True(paused);
        Assert.Equal(2, controller.Ticks);
        Assert.Equal(expected.LastInput, controller.LastInput);
        Assert.Equal(expected.Game.Player.EdgeIndex, controller.Game.Player.EdgeIndex);
        Assert.Equal(expected.Game.Player.EdgePosition, controller.Game.Player.EdgePosition);
    }

    [Fact]
    public void HeldStepRepeatsExecuteOneNormalAdaptiveDecisionPerAction()
    {
        VisibleAdaptivePlayerController controller =
            new(4225, SilentAudioEvents.Instance);
        VisibleAdaptivePlayerController expected =
            new(4225, SilentAudioEvents.Instance);
        HeldKeyRepeater repeater = new();
        bool paused = true;

        if (repeater.Observe(true, true, true, 0) &&
            InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: true))
            controller.Step();
        if (repeater.Observe(true, true, false, 0.4) &&
            InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: true))
            controller.Step();
        expected.Step();
        expected.Step();

        Assert.True(paused);
        Assert.Equal(2, controller.Ticks);
        Assert.Equal(expected.Ticks, controller.Ticks);
        Assert.Equal(expected.LastInput, controller.LastInput);
        Assert.Equal(expected.Game.Player.EdgePosition, controller.Game.Player.EdgePosition);
    }

    [Fact]
    public void DirectLevelSixStartUsesNormalProductionBoundaries()
    {
        VisibleAdaptivePlayerController controller =
            new(4225, SilentAudioEvents.Instance, startingLevel: 6);

        Assert.Equal(6, controller.StartingLevel);
        Assert.Equal(6, controller.Game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(3, controller.Game.Player.Lives);
        Assert.False(controller.Game.Invincible);
        Assert.Null(controller.Game.TerminalDisplayedLevel);
        Assert.True(controller.Game.NaturalProgressionEnabled);
        Assert.Equal(int.MaxValue, controller.MaximumTicksForRun);
    }

    [Fact]
    public void DirectLevelNinetyNineCompletionUsesNormalProductionRepeat()
    {
        VisibleAdaptivePlayerController controller =
            new(4225, SilentAudioEvents.Instance, startingLevel: 99);
        CompleteCurrentLevel(controller);

        Assert.Equal(VisibleAdaptiveRunOutcome.Running, controller.Outcome);
        Assert.Equal(99, controller.Game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(LevelState.Approach, controller.Game.State);
        Assert.Equal(99, controller.HighestDisplayedLevelReached);
        Assert.Equal(int.MaxValue, controller.MaximumTicksForRun);
        Assert.Null(controller.Game.TerminalDisplayedLevel);
    }

    [Fact]
    public void BoundedHeadlessModeRetainsLevelNinetyNineTerminalBoundary()
    {
        VisibleAdaptivePlayerController controller =
            new(4225, SilentAudioEvents.Instance, startingLevel: 99,
                boundedCampaign: true);

        CompleteCurrentLevel(controller);

        Assert.Equal(
            VisibleAdaptiveRunOutcome.CompletedThroughTerminalLevel,
            controller.Outcome);
        Assert.Equal(99, controller.Game.TerminalDisplayedLevel);
        Assert.Equal(LevelState.Complete, controller.Game.State);
        Assert.Equal(
            VisibleAdaptivePlayerController.MaximumTicksPerLevel,
            controller.MaximumTicksForRun);
    }

    [Fact]
    public void BoundedHeadlessModeCompletesAtConfiguredEndingLevel()
    {
        VisibleAdaptivePlayerController controller =
            new(4225, SilentAudioEvents.Instance, startingLevel: 17,
                boundedCampaign: true, endingLevel: 17);

        CompleteCurrentLevel(controller);

        Assert.Equal(17, controller.StartingLevel);
        Assert.Equal(17, controller.EndingLevel);
        Assert.Equal(
            VisibleAdaptiveRunOutcome.CompletedThroughTerminalLevel,
            controller.Outcome);
        Assert.Equal(17, controller.Game.TerminalDisplayedLevel);
        Assert.Equal(17, controller.Game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(
            VisibleAdaptivePlayerController.MaximumTicksPerLevel,
            controller.MaximumTicksForRun);
    }

    [Fact]
    public void VisibleModeUsesProductionTransitionFromLevelNinetyEightToNinetyNine()
    {
        VisibleAdaptivePlayerController controller =
            new(4225, SilentAudioEvents.Instance, startingLevel: 98);

        CompleteCurrentLevel(controller);

        Assert.Equal(VisibleAdaptiveRunOutcome.Running, controller.Outcome);
        Assert.Equal(99, controller.Game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(99, controller.HighestDisplayedLevelReached);
    }

    [Fact]
    public void OrdinaryGameplayContinuesFromLevelSixtyFourToSixtyFive()
    {
        TempestGame game = new(
            random: new Random(4225),
            startingProductionLevel: 64);

        Assert.Null(game.TerminalDisplayedLevel);
        CompleteCurrentLevel(game);

        Assert.Equal(65, game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(LevelState.Approach, game.State);
    }

    [Fact]
    public void OrdinaryLevelNinetyNineRetainsProductionRepeatBehavior()
    {
        TempestGame game = new(
            random: new Random(4225),
            startingProductionLevel: 99);

        Assert.Null(game.TerminalDisplayedLevel);
        CompleteCurrentLevel(game);

        Assert.Equal(99, game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(LevelState.Approach, game.State);
    }

    [Fact]
    public void VisibleModeCliIsBoundedAndRejectsPrivilegedOverrides()
    {
        Assert.True(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player"], out bool enabled, out string? error));
        Assert.True(enabled);
        Assert.Null(error);

        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--invincible"],
            out _, out error));
        Assert.Contains("normal damage", error);
        Assert.True(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--lives", "20"],
            out _, out error));
        Assert.Null(error);
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--playback-file", "recording.json"],
            out _, out error));
        Assert.Contains("--playback-file", error);
        Assert.True(DebugController.UseVisibleAdaptiveTestPlayer(
            ["--visible-test-player"]));
        Assert.False(DebugController.HasConflictingScenarios(
            ["--visible-test-player", "--level", "2"]));
        Assert.True(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--level", "99"],
            out _, out error));
        Assert.Null(error);
        Assert.True(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--record-gameplay", "adaptive.json",
             "--level", "65", "--test-player-seed", "4225"],
            out _, out error));
        Assert.Null(error);
        Assert.True(DebugController.TryParseGameplayFileCommand(
            ["--visible-test-player", "--record-gameplay", "adaptive.json",
             "--level", "65", "--test-player-seed", "4225"],
            out GameplayFileCommand? recordingCommand, out error));
        Assert.Equal(GameplayFileMode.Record, recordingCommand!.Mode);
        Assert.Equal("adaptive.json", recordingCommand.Path);
        Assert.Equal(65, recordingCommand.StartingDisplayedLevel);
        Assert.Null(error);
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--level", "100"],
            out _, out error));
        Assert.Contains("implemented production campaign level", error);
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--start-level", "6"],
            out _, out error));
        Assert.Contains("--start-level", error);
        Assert.True(DebugController.HasConflictingScenarios(
            ["--visible-test-player", "--level2-test"]));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(20)]
    public void VisibleModeUsesSelectedStartingLives(int startingLives)
    {
        string[] arguments =
        [
            "--visible-test-player",
            "--lives", startingLives.ToString(
                System.Globalization.CultureInfo.InvariantCulture)
        ];

        Assert.True(DebugController.TryParseVisibleAdaptiveTestPlayer(
            arguments, out bool enabled, out string? error));
        Assert.True(enabled);
        Assert.Null(error);
        Assert.Equal(startingLives,
            DebugController.GetStartingLives(arguments));

        VisibleAdaptivePlayerController controller = new(
            4225,
            SilentAudioEvents.Instance,
            startingLives: startingLives);
        Assert.Equal(startingLives,
            controller.StartupConfiguration.StartingLives);
        Assert.Equal(startingLives, controller.Game.Player.Lives);
    }

    [Fact]
    public void TestPlayerLivesDefaultIsThreeWithoutChangingHumanDefault()
    {
        Assert.Equal(3, VisibleAdaptivePlayerController.StartingLives);
        VisibleAdaptivePlayerController controller = new(
            4225, SilentAudioEvents.Instance);

        Assert.Equal(3, controller.Game.Player.Lives);
        Assert.Equal(Player.DefaultStartingLives,
            DebugController.GetStartingLives([]));
        Assert.Equal(Player.DefaultStartingLives,
            new TempestGame().Player.Lives);
    }

    [Theory]
    [InlineData("--visible-test-player", "--lives")]
    [InlineData("--visible-test-player", "--lives", "0")]
    [InlineData("--visible-test-player", "--lives", "-1")]
    [InlineData("--visible-test-player", "--lives", "abc")]
    [InlineData("--visible-test-player", "--lives", "3", "--lives", "5")]
    public void VisibleModeRejectsInvalidStartingLives(
        params string[] arguments)
    {
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayer(
            arguments, out _, out string? error));
        Assert.NotNull(error);
    }

    [Fact]
    public void VisibleRecordingCommandPreservesExplicitStartingLives()
    {
        Assert.True(DebugController.TryParseGameplayFileCommand(
            ["--visible-test-player", "--record-gameplay", "adaptive.json",
             "--lives", "5"],
            out GameplayFileCommand? command, out string? error));
        Assert.Null(error);
        Assert.Equal(5, command!.StartingLives);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(20)]
    public void VisibleRecordingAndPlaybackPreserveSelectedStartingLives(
        int startingLives)
    {
        VisibleAdaptivePlayerController controller = new(
            4225,
            SilentAudioEvents.Instance,
            startingLives: startingLives);
        PlayerInputRecorder recorder = new(controller.StartupConfiguration);
        controller.Step(recorder);

        string directory = Path.Combine(
            Path.GetTempPath(), $"tempest-starting-lives-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "adaptive.json");
        try
        {
            GameplayRecordingFile.SaveNew(path, recorder);
            GameplayRecording recording =
                GameplayRecordingFile.LoadRecording(path);
            GameplayPlaybackSession playback = new(
                recording.StartupConfiguration, recording.Replay);

            Assert.Equal(startingLives,
                recording.StartupConfiguration.StartingLives);
            Assert.Equal(startingLives, playback.Game.Player.Lives);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
            if (Directory.Exists(directory))
                Directory.Delete(directory);
        }
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(20)]
    public void HeadlessModeUsesSelectedStartingLives(int startingLives)
    {
        Assert.True(HeadlessAdaptivePlayerCli.TryParse(
            ["--headless-test-player", "--lives",
             startingLives.ToString(
                 System.Globalization.CultureInfo.InvariantCulture)],
            out HeadlessAdaptivePlayerCli.HeadlessOptions options,
            out string? error));
        Assert.Null(error);
        Assert.Equal(startingLives, options.StartingLives);
    }

    [Fact]
    public void HeadlessModeDefaultsToThreeStartingLives()
    {
        Assert.True(HeadlessAdaptivePlayerCli.TryParse(
            ["--headless-test-player"],
            out HeadlessAdaptivePlayerCli.HeadlessOptions options,
            out string? error));
        Assert.Null(error);
        Assert.Equal(3, options.StartingLives);
    }

    [Theory]
    [InlineData("--headless-test-player", "--lives")]
    [InlineData("--headless-test-player", "--lives", "0")]
    [InlineData("--headless-test-player", "--lives", "-1")]
    [InlineData("--headless-test-player", "--lives", "abc")]
    [InlineData("--headless-test-player", "--lives", "3", "--lives", "5")]
    public void HeadlessModeRejectsInvalidStartingLives(
        params string[] arguments)
    {
        Assert.False(HeadlessAdaptivePlayerCli.TryParse(
            arguments, out _, out string? error));
        Assert.NotNull(error);
    }

    [Fact]
    public void VisibleModeRecordingCapturesExecutedInputsWithoutChangingPlayback()
    {
        const int seed = 4225;
        const int ticks = 2_500;
        float originalK = Projection.K;
        float originalZOffset = Projection.ZOffset;
        Projection.K = 70;
        Projection.ZOffset = 5;
        VisibleAdaptivePlayerController recorded =
            new(seed, SilentAudioEvents.Instance);
        PlayerInputRecorder recorder = new(recorded.StartupConfiguration);

        for (int tick = 0; tick < ticks && recorded.IsActive; tick++)
        {
            recorded.Step(recorder);
            Assert.Equal(recorded.LastInput, recorder.Frames[tick].Input);
            Assert.Equal(recorded.LastRestartPressed,
                recorder.Frames[tick].RestartPressed);
        }

        Projection.K = 70;
        Projection.ZOffset = 5;
        VisibleAdaptivePlayerController control =
            new(seed, SilentAudioEvents.Instance);
        while (control.Ticks < ticks && control.IsActive)
            control.Step();

        Assert.Equal(control.Ticks, recorded.Ticks);
        Assert.Equal(ticks, recorder.DurationTicks);
        Assert.Contains(recorder.Frames, frame => frame.Input.Fire);
        Assert.Contains(recorder.Frames,
            frame => frame.Input.MouseDeltaX != 0 ||
                frame.Input.ControllerAxis != 0 ||
                frame.Input.Left ||
                frame.Input.Right);
        Assert.Equal(control.Game.CurrentLevel.Configuration.DisplayedLevel,
            recorded.Game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(control.Game.Score.Score, recorded.Game.Score.Score);
        Assert.Equal(control.Game.Player.Lives, recorded.Game.Player.Lives);

        string directory = Path.Combine(
            Path.GetTempPath(), $"tempest-visible-recording-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "adaptive.json");
        try
        {
            GameplayRecordingFile.SaveNew(path, recorder);
            GameplayRecording recording =
                GameplayRecordingFile.LoadRecording(path);
            Projection.K = 70;
            Projection.ZOffset = 5;
            GameplayPlaybackSession playback = new(
                recording.StartupConfiguration, recording.Replay);
            playback.RunToBoundary(ticks);

            Assert.Equal(recorded.StartupConfiguration,
                recording.StartupConfiguration);
            Assert.Equal(recorded.Game.CurrentLevel.Configuration.DisplayedLevel,
                playback.Game.CurrentLevel.Configuration.DisplayedLevel);
            Assert.Equal(recorded.Game.Score.Score, playback.Game.Score.Score);
            Assert.Equal(recorded.Game.Player.Lives, playback.Game.Player.Lives);
            Assert.Equal(recorded.Game.Player.EdgeIndex,
                playback.Game.Player.EdgeIndex);
            Assert.Equal(recorded.Game.Player.EdgePosition,
                playback.Game.Player.EdgePosition);
            Assert.Equal(recorded.Game.Player.Depth, playback.Game.Player.Depth);
            for (int tick = 0; tick < ticks; tick++)
                Assert.Equal(new PlayerInputFrame(
                    tick, recorder.Frames[tick].Input,
                    recorder.Frames[tick].RestartPressed),
                    recording.Replay.GetFrame(tick));
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
            if (Directory.Exists(directory))
                Directory.Delete(directory);
            Projection.K = originalK;
            Projection.ZOffset = originalZOffset;
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    [InlineData(12)]
    [InlineData(16)]
    [InlineData(17)]
    [InlineData(24)]
    [InlineData(32)]
    [InlineData(33)]
    [InlineData(40)]
    [InlineData(48)]
    [InlineData(49)]
    [InlineData(56)]
    [InlineData(64)]
    [InlineData(65)]
    [InlineData(80)]
    [InlineData(90)]
    [InlineData(99)]
    public void VisibleModeAcceptsSupportedStartingLevels(int startingLevel)
    {
        string[] arguments =
        [
            "--visible-test-player",
            "--level", startingLevel.ToString(
                System.Globalization.CultureInfo.InvariantCulture)
        ];

        Assert.True(DebugController.TryParseVisibleAdaptiveTestPlayer(
            arguments, out bool enabled, out string? error));
        Assert.True(enabled);
        Assert.Null(error);
        Assert.True(DebugController.TryParseStartingLevel(
            arguments, out int? parsed, out error));
        Assert.Equal(startingLevel, parsed);
        Assert.Null(error);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("100")]
    public void VisibleModeRejectsStartingLevelsOutsideItsTerminalRange(
        string startingLevel)
    {
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--level", startingLevel],
            out _, out string? error));
        Assert.NotNull(error);
    }

    [Theory]
    [InlineData("0.25", 15)]
    [InlineData("0.5", 30)]
    [InlineData("1", 60)]
    public void VisibleModeUsesOrdinaryInteractiveSpeedOptions(
        string speed, int expectedFramesPerSecond)
    {
        Assert.True(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--level", "12",
             "--speed", speed, "--test-player-seed", "8675309"],
            out bool enabled, out string? playerError));
        Assert.True(enabled);
        Assert.Null(playerError);
        Assert.True(DebugController.TryParseInteractiveSpeedOptions(
            ["--visible-test-player", "--level", "12",
             "--speed", speed, "--test-player-seed", "8675309"],
            out InteractiveSpeedOptions options, out string? speedError));
        Assert.Null(speedError);
        Assert.Equal(expectedFramesPerSecond,
            options.TargetFramesPerSecond);
    }

    [Fact]
    public void VisibleSeedOptionUsesRngIntegerContract()
    {
        Assert.True(DebugController.TryParseVisibleAdaptiveTestPlayerSeed(
            ["--visible-test-player"],
            out int defaultSeed, out string? error));
        Assert.Equal(VisibleAdaptivePlayerController.DefaultRandomSeed,
            defaultSeed);
        Assert.Null(error);

        Assert.True(DebugController.TryParseVisibleAdaptiveTestPlayerSeed(
            ["--visible-test-player", "--test-player-seed", "12345"],
            out int seed, out error));
        Assert.Equal(12345, seed);
        Assert.Null(error);
        Assert.True(DebugController.TryParseVisibleAdaptiveTestPlayerSeed(
            ["--visible-test-player", "--level", "12", "--speed", "0.5",
             "--test-player-seed", "8675309"],
            out int combinedSeed, out error));
        Assert.Equal(8675309, combinedSeed);
        Assert.Null(error);

        foreach (string invalid in
                 new[] { "-1", "1.5", "abc", "2147483648" })
        {
            Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayerSeed(
                ["--visible-test-player", "--test-player-seed", invalid],
                out _, out error));
            Assert.NotNull(error);
        }
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayerSeed(
            ["--test-player-seed", "1"], out _, out error));
        Assert.Contains("requires --visible-test-player", error);
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayerSeed(
            ["--visible-test-player", "--test-player-seed"],
            out _, out error));
        Assert.Contains("requires", error);
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayerSeed(
            ["--visible-test-player", "--test-player-seed", "1",
             "--test-player-seed", "2"],
            out _, out error));
        Assert.Contains("only once", error);
    }

    [Fact]
    public void SnapshotAndPolicyReadStateWithoutMutatingGameplay()
    {
        TempestGame game = new(
            startingLives: 20,
            startingProductionLevel: 1,
            random: new Random(4225));
        AdaptiveOffensiveSnapshot snapshot =
            AdaptiveOffensiveSnapshot.Capture(game, 0);
        int lives = game.Player.Lives;
        int playerLane = game.Player.EdgeIndex;
        int eggs = game.Eggs.Count;

        new AdaptiveOffensivePlayerPolicy().GetInput(
            snapshot, game.CurrentLevel);

        Assert.Equal(lives, game.Player.Lives);
        Assert.Equal(playerLane, game.Player.EdgeIndex);
        Assert.Equal(eggs, game.Eggs.Count);
        Assert.Empty(snapshot.PlayerShots);
    }

    [Fact]
    public void TankerPriorityBeatsAnEquallyCloseSpiker()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 240, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed,
                    IsVulnerable: true, ProtectingSpikeHeight: null)
            ]),
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    2, 7, 240, SpikerState.Building, 2)
            ])
        };

        IReadOnlyList<AdaptiveOffensiveTarget> ranked =
            new AdaptiveOffensivePlayerPolicy().RankTargets(snapshot, level);

        Assert.Equal(AdaptiveOffensiveTargetKind.Tanker, ranked[0].Kind);
        Assert.Equal(Tanker.PlayerHitsToDestroy, ranked[0].RequiredHits);
    }

    [Theory]
    [InlineData(5, 2)]
    [InlineData(7, 14)]
    public void SelectedManeuverMovesOneLanePerTickWithoutKeyInput(
        int expectedMovementTicks,
        int destinationLane)
    {
        TempestGame game = new(
            startingProductionLevel: 1,
            random: new Random(4225));
        game.Player.ResetPosition(7, 0.5f);
        AdaptiveOffensivePlayerPolicy policy = new();

        for (int tick = 0; tick < expectedMovementTicks; tick++)
        {
            AdaptiveOffensiveSnapshot snapshot =
                CreateSnapshot(game, tick, destinationLane);
            PlayerInput input = policy.GetInput(snapshot, game.CurrentLevel);

            Assert.True(input.MouseDeltaX != 0,
                $"Expected movement at tick {tick}; lane={game.Player.EdgeIndex}; input={input}; maneuver={policy.ActiveManeuver}");
            Assert.False(input.Left);
            Assert.False(input.Right);
            game.RunOneStep(input);
        }

        Assert.Equal(destinationLane, game.Player.EdgeIndex);
        Assert.True(game.Player.EdgePosition is <= 0.001f or >= 0.999f);
        Assert.Equal(expectedMovementTicks,
            policy.ActiveManeuver?.Route.Count);
        Assert.Equal(AdaptiveOffensiveManeuverStage.Firing,
            policy.ActiveManeuver?.Stage);
    }

    [Fact]
    public void ManeuverPersistsAcrossInsignificantRetargetingChanges()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    11, 10, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);
        int selectedIdentity =
            policy.ActiveManeuver!.TargetIdentity;
        snapshot = snapshot with
        {
            Tick = 1,
            PlayerLane = policy.ActiveManeuver.Route[0],
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    12, 9, 9, 250, FlipperState.Climbing,
                    false, 2)
            ])
        };
        policy.GetInput(snapshot, level);

        Assert.Equal(selectedIdentity, policy.ActiveManeuver.TargetIdentity);
        Assert.Equal(0, policy.TargetSwitchCount);
    }

    [Fact]
    public void RoutePlanningUsesACompleteFutureSafeRoute()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveOffensiveEnemyBullet(8, 390, 3)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    11, 10, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveManeuver);
        Assert.NotEqual(8, policy.ActiveManeuver.Route[0]);
        Assert.True(policy.ActiveManeuver.Route.Count > 3);
    }

    [Fact]
    public void ClosedTubeRouteUsesShortestWrapAcrossLaneZero()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            PlayerLane = 15,
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    11, 1, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);

        Assert.Equal([0, 1], policy.ActiveManeuver!.Route);
    }

    [Fact]
    public void ActiveManeuverReplansWhenANewThreatBlocksTheRemainingRoute()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    11, 10, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();
        policy.GetInput(snapshot, level);
        IReadOnlyList<int> originalRoute =
            policy.ActiveManeuver!.Route;

        snapshot = snapshot with
        {
            Tick = 1,
            PlayerLane = originalRoute[0],
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveOffensiveEnemyBullet(
                    originalRoute[1], 390, 3)
            ])
        };
        policy.GetInput(snapshot, level);

        Assert.True(policy.ManeuverReplanCount > 0);
        Assert.NotEqual(originalRoute[1],
            policy.ActiveManeuver?.Route.FirstOrDefault(
                lane => lane == originalRoute[1]));
    }

    [Fact]
    public void OpenTubeRouteDoesNotWrapPastAnEndpoint()
    {
        TempestGame game = new(
            startingProductionLevel: 8,
            random: new Random(4225));
        game.Player.ResetPosition(0, 0.5f);
        AdaptiveOffensiveSnapshot snapshot =
            CreateSnapshot(game, 0, game.CurrentLevel.PlayableLaneCount - 1);
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, game.CurrentLevel);

        Assert.Equal(1, policy.ActiveManeuver!.Route[0]);
        Assert.Equal(game.CurrentLevel.PlayableLaneCount - 1,
            policy.ActiveManeuver.Route[^1]);
        Assert.All(policy.ActiveManeuver.Route,
            lane => Assert.InRange(
                lane, 0, game.CurrentLevel.PlayableLaneCount - 1));
    }

    [Fact]
    public void ProjectedEnemyShotsIncreaseThePracticalShotSequence()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ]),
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveOffensiveEnemyBullet(7, 340, 3),
                new AdaptiveOffensiveEnemyBullet(7, 350, 3)
            ])
        };

        AdaptiveOffensiveTarget target =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level));

        Assert.Equal(Tanker.PlayerHitsToDestroy, target.RequiredHits);
        Assert.Equal(4, target.PlannedShots);
        Assert.Equal(2, target.ExistingTankerObstructionCount);
        Assert.Equal(1, target.AdditionalTankerFireAllowance);
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(1, 2)]
    [InlineData(2, 1)]
    public void TankerShotPlanUsesScheduledHoldoffOpportunities(
        int shotDelayTicks, int expectedShots)
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 250, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: false,
                    ShotDelayTicks: shotDelayTicks)
            ]),
            FutureEnemyFiringOpportunityTicks = new[] { 3, 6 },
            MaximumActiveEnemyShots = 4,
            TankerShotHoldoffTicks = 10
        };

        AdaptiveOffensiveTarget target =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level));

        Assert.Equal(expectedShots, target.PlannedShots);
        Assert.Equal(expectedShots - 1,
            target.AdditionalTankerFireAllowance);
    }

    [Fact]
    public void TankerShotPlanAllowsMultiplePossibleFiringEvents()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 200, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: true,
                    ShotDelayTicks: 0)
            ]),
            FutureEnemyFiringOpportunityTicks = new[] { 3, 6, 9 },
            MaximumActiveEnemyShots = 4,
            TankerShotHoldoffTicks = 1
        };

        AdaptiveOffensiveTarget target =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level));

        Assert.Equal(3, target.PlannedShots);
        Assert.Equal(2, target.AdditionalTankerFireAllowance);
    }

    [Fact]
    public void TankerShotPlanDoesNotAllowFireAfterLeavingEligibleRegion()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 340, TankerState.Climbing, 2,
                    true, null, FiringEligible: true,
                    ShotDelayTicks: 0)
            ]),
            FutureEnemyFiringOpportunityTicks = new[] { 3 }
        };

        AdaptiveOffensiveTarget target =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level));

        Assert.Equal(1, target.PlannedShots);
        Assert.Equal(0, target.AdditionalTankerFireAllowance);
    }

    [Fact]
    public void TankerShotPlanRespectsProjectileCapacityUntilCapacityOpens()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        AdaptiveOffensiveTanker tanker = new(
            1, 7, 250, TankerState.Climbing, 1.75f,
            true, null, FiringEligible: true,
            ShotDelayTicks: 0);
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly([tanker]),
            FutureEnemyFiringOpportunityTicks = new[] { 6 },
            MaximumActiveEnemyShots = 1,
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveOffensiveEnemyBullet(8, 100, 3)
            ])
        };

        AdaptiveOffensiveTarget blocked =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level));
        AdaptiveOffensiveTarget capacityOpens =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot with
                {
                    EnemyBullets = Array.AsReadOnly(
                    [
                        new AdaptiveOffensiveEnemyBullet(8, 397, 3)
                    ])
                }, level));

        Assert.Equal(1, blocked.PlannedShots);
        Assert.Equal(2, capacityOpens.PlannedShots);
    }

    [Fact]
    public void TankerCommitmentPreservesTheCalculatedSequence()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 250, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: true,
                    ShotDelayTicks: 0)
            ]),
            FutureEnemyFiringOpportunityTicks = new[] { 3 },
            TankerShotHoldoffTicks = 10
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        Assert.True(policy.GetInput(snapshot, level).Fire);
        Assert.Equal(2, policy.ActiveManeuver?.PlannedShots);
        Assert.Equal(1, policy.ActiveManeuver?.CommittedShots);

        Assert.True(policy.GetInput(snapshot with
        {
            Tick = 1,
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 251.75f, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: false,
                    ShotDelayTicks: 10)
            ]),
            FutureEnemyFiringOpportunityTicks = Array.Empty<int>()
        }, level).Fire);

        Assert.Null(policy.ActiveManeuver);
        Assert.Equal(0, policy.TargetSwitchCount);

        PlayerInput repeated = policy.GetInput(snapshot with
        {
            Tick = 2,
            PlayerShots = Array.AsReadOnly(
            [
                new AdaptiveOffensivePlayerShot(7, 360),
                new AdaptiveOffensivePlayerShot(7, 378)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 253.5f, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: true,
                    ShotDelayTicks: 0)
            ]),
            FutureEnemyFiringOpportunityTicks = new[] { 2, 5, 8 }
        }, level);

        Assert.False(repeated.Fire);
        Assert.Null(policy.ActiveManeuver);

        PlayerInput reconsidered = policy.GetInput(snapshot with
        {
            Tick = 3,
            PlayerShots = Array.Empty<AdaptiveOffensivePlayerShot>(),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 260, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: false,
                    ShotDelayTicks: 10)
            ]),
            FutureEnemyFiringOpportunityTicks = Array.Empty<int>()
        }, level);

        Assert.True(reconsidered.Fire);
    }

    [Fact]
    public void InFlightTankerShotContributesOnlyOnce()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            PlayerShots = Array.AsReadOnly(
            [
                new AdaptiveOffensivePlayerShot(7, 360)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 250, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: true,
                    ShotDelayTicks: 0)
            ]),
            FutureEnemyFiringOpportunityTicks = new[] { 3 }
        };
        AdaptiveOffensiveTarget target =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level));

        Assert.Equal(2, target.PlannedShots);
        Assert.Equal(1, target.CommittedHits);
        AdaptiveOffensivePlayerPolicy policy = new();
        Assert.True(policy.GetInput(snapshot, level).Fire);
        Assert.Null(policy.ActiveManeuver);
    }

    [Fact]
    public void TankerShotBelowTargetDoesNotCountAsCommitted()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            PlayerShots = Array.AsReadOnly(
            [
                new AdaptiveOffensivePlayerShot(7, 240)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 250, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: false,
                    ShotDelayTicks: 10)
            ]),
            FutureEnemyFiringOpportunityTicks = Array.Empty<int>()
        };

        AdaptiveOffensiveTarget target =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level));

        Assert.Equal(0, target.CommittedHits);
    }

    [Fact]
    public void ApproachingRimFlipperCanBeShotWhileMovingAway()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 6, 7, 394, FlipperState.Flipping, false, 2,
                    FlipperTrajectory(6, 7))
            ]),
            SuperZapperChargesRemaining = 2
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.True(input.Fire);
        Assert.NotEqual(0, input.MouseDeltaX);
        Assert.False(input.ZapPressed);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void EnclosedTubeOffensivelyApproachesNonThreateningRimFlipper(
        int superZapperCharges)
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 7);
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 9, 10, Level.Depth,
                    FlipperState.Flipping, false, 0,
                    FlipperTrajectory(
                        9, 10, completionTick: 6,
                        initialHeight: Level.Depth, climbSpeed: 0))
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    90_001, 0, 220, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ]),
            SuperZapperChargesRemaining = superZapperCharges,
            EnemyEntryComplete = true
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.NotEqual(0, input.MouseDeltaX);
        Assert.False(input.ZapPressed);
        Assert.Equal(
            AdaptiveOffensiveTargetKind.Flipper,
            policy.ActiveManeuver?.TargetKind);
        Assert.Equal(8, policy.ActiveManeuver?.Route[0]);
        Assert.Equal(10, policy.ActiveManeuver?.DestinationLane);
        Assert.Equal(0, policy.OffensiveZapperCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void OpenTubeOffensivelyApproachesNonThreateningRimFlipper(
        int superZapperCharges)
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 40, playerLane: 12);
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 13, 14, Level.Depth,
                    FlipperState.Flipping, false, 0,
                    FlipperTrajectory(
                        13, 14, completionTick: 6,
                        initialHeight: Level.Depth, climbSpeed: 0))
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    90_001, 0, 220, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ]),
            SuperZapperChargesRemaining = superZapperCharges,
            EnemyEntryComplete = true
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.NotEqual(0, input.MouseDeltaX);
        Assert.False(input.ZapPressed);
        Assert.Equal(
            AdaptiveOffensiveTargetKind.Flipper,
            policy.ActiveManeuver?.TargetKind);
        Assert.Equal([13, 14], policy.ActiveManeuver?.Route);
        Assert.Equal(14, policy.ActiveManeuver?.DestinationLane);
        Assert.Equal(0, policy.OffensiveZapperCount);
    }

    [Fact]
    public void EnclosedTubeRimOffenseUsesLegalWrapRoute()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 15);
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 0, 1, Level.Depth,
                    FlipperState.Flipping, false, 0,
                    FlipperTrajectory(
                        0, 1, completionTick: 6,
                        initialHeight: Level.Depth, climbSpeed: 0))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.NotEqual(0, input.MouseDeltaX);
        Assert.False(input.ZapPressed);
        Assert.Equal([0, 1], policy.ActiveManeuver?.Route);
    }

    [Fact]
    public void RimOffensePersistsAndReleasesAfterTargetCompletion()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 7);
        AdaptiveOffensiveFlipper flipper =
            new(
                1, 9, 10, Level.Depth,
                FlipperState.Flipping, false, 0,
                FlipperTrajectory(
                    9, 10, completionTick: 6,
                    initialHeight: Level.Depth, climbSpeed: 0));
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly([flipper])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);
        int targetIdentity =
            Assert.IsType<AdaptiveOffensiveManeuver>(
                policy.ActiveManeuver).TargetIdentity;

        policy.GetInput(snapshot with
        {
            Tick = 1,
            PlayerLane = 8,
            PlayerLanePosition = 0f,
            Flippers = Array.Empty<AdaptiveOffensiveFlipper>(),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    90_001, 6, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ])
        }, level);

        Assert.NotEqual(targetIdentity, policy.ActiveManeuver?.TargetIdentity);
        Assert.Equal(
            AdaptiveOffensiveTargetKind.Tanker,
            policy.ActiveManeuver?.TargetKind);
    }

    [Fact]
    public void RimOffenseCompletesThePlannedMultiLaneRouteThenFires()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 7);
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 9, 10, Level.Depth,
                    FlipperState.Flipping, false, 0,
                    FlipperTrajectory(
                        9, 10, completionTick: 6,
                        initialHeight: Level.Depth, climbSpeed: 0))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput first = policy.GetInput(snapshot, level);
        PlayerInput second = policy.GetInput(snapshot with
        {
            Tick = 1,
            PlayerLane = 8,
            PlayerLanePosition = 0f
        }, level);
        PlayerInput third = policy.GetInput(snapshot with
        {
            Tick = 2,
            PlayerLane = 9,
            PlayerLanePosition = 0f
        }, level);
        PlayerInput fire = policy.GetInput(snapshot with
        {
            Tick = 3,
            PlayerLane = 10,
            PlayerLanePosition = 0f
        }, level);

        Assert.NotEqual(0, first.MouseDeltaX);
        Assert.NotEqual(0, second.MouseDeltaX);
        Assert.NotEqual(0, third.MouseDeltaX);
        Assert.True(fire.Fire);
        Assert.Equal(0, fire.MouseDeltaX);
        Assert.Equal(0, policy.ManeuverReplanCount);
        Assert.Equal(1, policy.RimFlipperAttackCommitCount);
        Assert.Equal(1, policy.RimFlipperAttackShotCount);
        Assert.Equal(1, policy.RimFlipperAttackPlanCompletionCount);
    }

    [Fact]
    public void RimOffenseDoesNotEnterCompletingPivotLaneWithoutAnAvailableShot()
    {
        (AdaptiveOffensiveSnapshot initial, Level level) =
            CreateSnapshot(startingProductionLevel: 92, playerLane: 11);
        initial = initial with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 8, 9, Level.Depth,
                    FlipperState.Flipping, true, 0,
                    FlipperTrajectory(
                        8, 9, completionTick: 8,
                        initialHeight: Level.Depth, climbSpeed: 0))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput first = policy.GetInput(initial, level);

        Assert.Equal(10, ResultingPlayerLane(initial, level, first));
        Assert.Equal(9, policy.ActiveManeuver?.DestinationLane);
        AdaptiveOffensiveSnapshot completingPivot = initial with
        {
            Tick = 1,
            PlayerLane = 10,
            PlayerLanePosition = 0,
            PlayerShotAvailable = false,
            PlayerShotReloadTicksRemaining = 1,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 10, 9, Level.Depth,
                    FlipperState.Flipping, true, 0,
                    FlipperTrajectory(
                        10, 9, completionTick: 1,
                        initialHeight: Level.Depth, climbSpeed: 0))
            ])
        };

        PlayerInput finalStep = policy.GetInput(completingPivot, level);

        Assert.NotEqual(9, ResultingPlayerLane(completingPivot, level, finalStep));
        Assert.False(finalStep.Fire);
        Assert.NotEqual(9, policy.ActiveManeuver?.DestinationLane);
    }

    [Fact]
    public void RimOffenseCanEnterCompletingPivotLaneWhenANewShotIntercepts()
    {
        (AdaptiveOffensiveSnapshot initial, Level level) =
            CreateRimFinalStepManeuver();
        AdaptiveOffensivePlayerPolicy policy = new();
        policy.GetInput(initial, level);
        AdaptiveOffensiveSnapshot completingPivot =
            CreateCompletingRimPivotSnapshot(initial) with
            {
                PlayerShotAvailable = true,
                PlayerShotReloadTicksRemaining = 0
            };

        PlayerInput finalStep = policy.GetInput(completingPivot, level);

        Assert.True(finalStep.Fire);
        Assert.Equal(9, ResultingPlayerLane(completingPivot, level, finalStep));
    }

    [Fact]
    public void RimOffenseCanUseAProductionValidExistingShotForFinalStep()
    {
        (AdaptiveOffensiveSnapshot initial, Level level) =
            CreateRimFinalStepManeuver();
        AdaptiveOffensivePlayerPolicy policy = new();
        policy.GetInput(initial, level);
        AdaptiveOffensiveSnapshot completingPivot =
            CreateCompletingRimPivotSnapshot(initial) with
            {
                PlayerShotAvailable = false,
                PlayerShotReloadTicksRemaining = 1,
                PlayerShots = Array.AsReadOnly(
                [
                    new AdaptiveOffensivePlayerShot(10, Level.Depth)
                ])
            };

        PlayerInput finalStep = policy.GetInput(completingPivot, level);

        Assert.False(finalStep.Fire);
        Assert.Equal(9, ResultingPlayerLane(completingPivot, level, finalStep));
    }

    [Fact]
    public void RimOffenseRejectsLateExistingShotDuringFinalStep()
    {
        (AdaptiveOffensiveSnapshot initial, Level level) =
            CreateRimFinalStepManeuver();
        AdaptiveOffensivePlayerPolicy policy = new();
        policy.GetInput(initial, level);
        AdaptiveOffensiveSnapshot completingPivot =
            CreateCompletingRimPivotSnapshot(initial) with
            {
                PlayerShotAvailable = false,
                PlayerShotReloadTicksRemaining = 1,
                PlayerShots = Array.AsReadOnly(
                [
                    new AdaptiveOffensivePlayerShot(10, 380)
                ])
            };

        PlayerInput finalStep = policy.GetInput(completingPivot, level);

        Assert.False(finalStep.Fire);
        Assert.NotEqual(9, ResultingPlayerLane(completingPivot, level, finalStep));
    }

    [Fact]
    public void RimOffenseRejectsAnObstructedExistingShotDuringFinalStep()
    {
        (AdaptiveOffensiveSnapshot initial, Level level) =
            CreateRimFinalStepManeuver();
        AdaptiveOffensivePlayerPolicy policy = new();
        policy.GetInput(initial, level);
        AdaptiveOffensiveSnapshot completingPivot =
            CreateCompletingRimPivotSnapshot(initial) with
            {
                PlayerShotAvailable = false,
                PlayerShotReloadTicksRemaining = 1,
                PlayerShots = Array.AsReadOnly(
                [
                    new AdaptiveOffensivePlayerShot(10, Level.Depth)
                ]),
                EnemyBullets = Array.AsReadOnly(
                [
                    new AdaptiveOffensiveEnemyBullet(10, 398, 3)
                ])
            };

        PlayerInput finalStep = policy.GetInput(completingPivot, level);

        Assert.False(finalStep.Fire);
        Assert.NotEqual(9, ResultingPlayerLane(completingPivot, level, finalStep));
    }

    [Fact]
    public void OpenRimThreatPrefersHoldingAndFiringDuringPivot()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 40, playerLane: 14);
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 13, 14, Level.Depth,
                    FlipperState.Flipping, true, 0,
                    FlipperTrajectory(13, 14, completionTick: 4))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.True(input.Fire);
        Assert.Equal(0, input.MouseDeltaX);
        Assert.False(input.ZapPressed);
        Assert.Equal(1, policy.OpenRimHoldFireCount);
        Assert.Equal(0, policy.DefensiveMoveCount);
    }

    [Fact]
    public void OpenRimProductionInputCreatesShotBeforeHoldingInPlace()
    {
        TempestGame game = new(
            startingProductionLevel: 40,
            random: new Random(4225));
        game.CurrentLevel.State = LevelState.Playing;
        game.Player.ResetPosition(14, 0.5f);
        Flipper flipper = CreateOpenRimCargoPivot(
            game, sourceLane: 13, destinationLane: 14);
        AdaptiveOffensivePlayerPolicy policy = new();
        AdaptiveOffensiveSnapshot snapshot =
            AddActualFlipper(AdaptiveOffensiveSnapshot.Capture(game, 0),
                game, flipper, identity: 1);

        PlayerInput input = policy.GetInput(snapshot, game.CurrentLevel);
        Shot shot = new()
        {
            EdgeIndex = game.Player.EdgeIndex,
            Height = game.Player.Depth
        };

        Assert.True(input.Fire);
        Assert.Equal(0, input.MouseDeltaX);
        Assert.Equal(14, shot.EdgeIndex);
        shot.Update();
        Assert.True(flipper.IsHitBy(shot));
        Assert.Equal(1, policy.OpenRimHoldFireCount);
    }

    [Fact]
    public void OpenRimMoveAndFireUsesPreMovementLane()
    {
        TempestGame game = new(
            startingProductionLevel: 40,
            random: new Random(4225));
        game.CurrentLevel.State = LevelState.Playing;
        game.Player.ResetPosition(14, 0.5f);
        Flipper flipper = CreateOpenRimCargoPivot(
            game, sourceLane: 13, destinationLane: 14);
        AdaptiveOffensiveSnapshot snapshot =
            AddActualFlipper(AdaptiveOffensiveSnapshot.Capture(game, 0),
                game, flipper, identity: 1) with
            {
                Fuseballs = Array.AsReadOnly(
                [
                    new AdaptiveOffensiveFuseball(
                        99, 14, Level.Depth, 4, FuseballState.Lateral,
                        0, ConstantFuseballTrajectory(
                            14, Level.Depth, 4, FuseballState.Lateral))
                ])
            };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, game.CurrentLevel);
        int laneBefore = game.Player.EdgeIndex;
        ApplyPlayerMovement(game, input);

        Assert.True(input.Fire);
        Assert.NotEqual(0, input.MouseDeltaX);
        Assert.NotEqual(laneBefore, game.Player.EdgeIndex);
        Shot shot = new()
        {
            EdgeIndex = laneBefore,
            Height = game.Player.Depth
        };
        shot.Update();
        Assert.True(flipper.IsHitBy(shot));
        Assert.Equal(1, policy.OpenRimMoveFireCount);
    }

    [Fact]
    public void OpenRimReloadWaitIsBoundedAndFiresWhenReloadCompletes()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 40, playerLane: 14);
        snapshot = snapshot with
        {
            PlayerShotAvailable = false,
            PlayerShotReloadTicksRemaining = 1,
            PlayerShotCapacityAvailable = true,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 13, 14, Level.Depth,
                    FlipperState.Flipping, false, 0,
                    FlipperTrajectory(13, 14, completionTick: 4))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput wait = policy.GetInput(snapshot, level);
        PlayerInput fire = policy.GetInput(
            snapshot with
            {
                Tick = 1,
                PlayerShotAvailable = true,
                PlayerShotReloadTicksRemaining = 0
            }, level);

        Assert.False(wait.Fire);
        Assert.Equal(0, wait.MouseDeltaX);
        Assert.False(wait.ZapPressed);
        Assert.True(fire.Fire);
        Assert.Equal(0, fire.MouseDeltaX);
        Assert.Equal(1, policy.OpenRimReloadWaitCount);
        Assert.Equal(1, policy.OpenRimHoldFireCount);
    }

    [Fact]
    public void OpenRimReloadDoesNotWaitWhenCollisionPrecedesTheShot()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 40, playerLane: 14);
        snapshot = snapshot with
        {
            PlayerShotAvailable = false,
            PlayerShotReloadTicksRemaining = 3,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 13, 14, Level.Depth,
                    FlipperState.Flipping, false, 0,
                    FlipperTrajectory(13, 14, completionTick: 1))
            ])
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.NotEqual(0, input.MouseDeltaX);
        Assert.False(input.ZapPressed);
    }

    [Fact]
    public void OpenEndpointSelectsProductionLegalPassageThroughPivot()
    {
        TempestGame game = new(
            startingProductionLevel: 40,
            random: new Random(4225));
        int livesBefore = game.Player.Lives;
        game.CurrentLevel.State = LevelState.Playing;
        game.Player.ResetPosition(14, 0.5f);
        Flipper flipper = CreateOpenRimCargoPivot(
            game, sourceLane: 13, destinationLane: 14);
        AdaptiveOffensiveSnapshot snapshot =
            AddActualFlipper(AdaptiveOffensiveSnapshot.Capture(game, 0),
                game, flipper, identity: 1) with
            {
                PlayerShotAvailable = false,
                PlayerShotCapacityAvailable = false,
                PlayerShotReloadTicksRemaining = 0
            };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, game.CurrentLevel);
        ApplyPlayerMovement(game, input);
        for (int tick = 0;
             tick < 100 && flipper.State == FlipperState.Flipping;
             tick++)
            flipper.Update(game.CurrentLevel, game.Player.EdgeIndex);

        Assert.NotEqual(0, input.MouseDeltaX);
        Assert.Equal(13, game.Player.EdgeIndex);
        Assert.NotEqual(FlipperState.Flipping, flipper.State);
        Assert.False(flipper.CompletedIntoPlayer);
        Assert.Equal(0, game.DeathTicks);
        Assert.Equal(livesBefore, game.Player.Lives);
        Assert.Equal(1, policy.OpenRimTimedPassageCount);
    }

    [Fact]
    public void OpenRimShortPassagePersistsAcrossItsBoundedRoute()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 40, playerLane: 14);
        snapshot = snapshot with
        {
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 13, 14, Level.Depth,
                    FlipperState.Flipping, false, 0,
                    FlipperTrajectory(
                        13, 14, completionTick: 4,
                        initialHeight: Level.Depth, climbSpeed: 0)),
                new AdaptiveOffensiveFlipper(
                    2, 13, 13, 394,
                    FlipperState.Climbing, false, 2,
                    ClimbingRimArrivalTrajectory(13, arrivalTick: 2))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput first = policy.GetInput(snapshot, level);
        AdaptiveOpenRimDefenseManeuver maneuver =
            Assert.IsType<AdaptiveOpenRimDefenseManeuver>(
                policy.ActiveOpenRimDefenseManeuver);
        PlayerInput second = policy.GetInput(
            snapshot with
            {
                Tick = 1,
                PlayerLane = 13,
                PlayerLanePosition = 0f
            }, level);

        Assert.True(maneuver.TimedPassage);
        Assert.Equal([13, 12], maneuver.Route);
        Assert.NotEqual(0, first.MouseDeltaX);
        Assert.NotEqual(0, second.MouseDeltaX);
        Assert.Null(policy.ActiveOpenRimDefenseManeuver);
        Assert.Equal(2, policy.DefensiveMoveCount);
    }

    [Fact]
    public void RimOffenseMovementCancelsDisplacedOpenRimDefenseRoute()
    {
        (AdaptiveOffensiveSnapshot initial, Level level) =
            CreateSnapshot(startingProductionLevel: 40, playerLane: 14);
        initial = initial with
        {
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 13, 14, Level.Depth,
                    FlipperState.Flipping, false, 0,
                    FlipperTrajectory(
                        13, 14, completionTick: 4,
                        initialHeight: Level.Depth, climbSpeed: 0)),
                new AdaptiveOffensiveFlipper(
                    2, 13, 13, 394,
                    FlipperState.Climbing, false, 2,
                    ClimbingRimArrivalTrajectory(13, arrivalTick: 2))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput defense = policy.GetInput(initial, level);
        AdaptiveOpenRimDefenseManeuver defenseManeuver =
            Assert.IsType<AdaptiveOpenRimDefenseManeuver>(
                policy.ActiveOpenRimDefenseManeuver);
        Assert.Equal(13, ResultingPlayerLane(initial, level, defense));
        Assert.Equal([13, 12], defenseManeuver.Route);

        AdaptiveOffensiveSnapshot offensiveTakeover = initial with
        {
            Tick = 1,
            PlayerLane = 13,
            PlayerLanePosition = 0f,
            PlayerShotAvailable = true,
            PlayerShotCapacityAvailable = true,
            PlayerShotReloadTicksRemaining = 0,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    3, 10, 11, Level.Depth,
                    FlipperState.Flipping, false, 0,
                    FlipperTrajectory(
                        10, 11, completionTick: 8,
                        initialHeight: Level.Depth, climbSpeed: 0))
            ])
        };

        PlayerInput firstOffense =
            policy.GetInput(offensiveTakeover, level);
        Assert.Equal(
            12,
            ResultingPlayerLane(
                offensiveTakeover, level, firstOffense));
        Assert.NotNull(policy.ActiveManeuver);
        Assert.Null(policy.ActiveOpenRimDefenseManeuver);

        PlayerInput continuedOffense = policy.GetInput(
            offensiveTakeover with
            {
                Tick = 2,
                PlayerLane = 12
            },
            level);
        Assert.Equal(
            11,
            ResultingPlayerLane(
                offensiveTakeover with { PlayerLane = 12 },
                level, continuedOffense));
        Assert.Null(policy.ActiveOpenRimDefenseManeuver);

        PlayerInput fire = policy.GetInput(
            offensiveTakeover with
            {
                Tick = 3,
                PlayerLane = 11
            },
            level);
        Assert.True(fire.Fire);
        Assert.Null(policy.ActiveOpenRimDefenseManeuver);

        PlayerInput afterOffense = policy.GetInput(
            offensiveTakeover with
            {
                Tick = 4,
                PlayerLane = 11,
                Flippers = Array.Empty<AdaptiveOffensiveFlipper>()
            },
            level);
        Assert.Equal(
            11,
            ResultingPlayerLane(
                offensiveTakeover with { PlayerLane = 11 },
                level, afterOffense));
    }

    [Fact]
    public void Seed220RimOffenseTakeoverCancelsTheFormerStaleRoute()
    {
        VisibleAdaptivePlayerController controller =
            CreateHeadlessController(220);

        StepThroughTick(controller, 133_525);
        for (int tick = 0; tick < 5; tick++)
        {
            AdaptiveOffensiveSnapshot snapshot =
                controller.LastSnapshot!;
            AssertLegalAdjacentMovementOrHold(
                snapshot,
                controller.Game.CurrentLevel,
                controller.LastInput);
            if (controller.Policy.ActiveManeuver is
                {
                    TargetKind: AdaptiveOffensiveTargetKind.Flipper
                } maneuver &&
                snapshot.Flippers.Any(flipper =>
                    flipper.Identity == maneuver.TargetIdentity &&
                    flipper.Height >= Level.Depth) &&
                ResultingPlayerLane(
                    snapshot,
                    controller.Game.CurrentLevel,
                    controller.LastInput) != snapshot.PlayerLane)
                Assert.Null(controller.Policy.ActiveOpenRimDefenseManeuver);
            controller.Step();
        }
    }

    [Fact]
    public void OpenRimZapperRejectsPassageBlockedByAnotherRimThreat()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 40, playerLane: 14);
        snapshot = snapshot with
        {
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 13, 14, Level.Depth,
                    FlipperState.Flipping, false, 0,
                    FlipperTrajectory(13, 14, completionTick: 4)),
                new AdaptiveOffensiveFlipper(
                    2, 13, 13, Level.Depth,
                    FlipperState.Climbing, false, 2,
                    ClimbingRimArrivalTrajectory(
                        13, arrivalTick: 1))
            ]),
            SuperZapperChargesRemaining = 2
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.True(input.ZapPressed);
        Assert.Equal(0, input.MouseDeltaX);
        Assert.Equal(1, policy.EmergencyZapperCount);
        Assert.Equal(0, policy.OpenRimTimedPassageCount);
    }

    [Fact]
    public void SuperZapperRequiresNoViableShotOrEscape()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 7, 7, 394, FlipperState.Climbing, false, 2,
                    FlipperTrajectory(7, 7)),
                new AdaptiveOffensiveFlipper(
                    2, 8, 8, 400, FlipperState.Climbing, false, 2,
                    FlipperTrajectory(8, 8)),
                new AdaptiveOffensiveFlipper(
                    3, 6, 6, 400, FlipperState.Climbing, false, 2,
                    FlipperTrajectory(6, 6))
            ]),
            SuperZapperChargesRemaining = 2,
            PlayerShotAvailable = false
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.True(input.ZapPressed);
        Assert.Equal(1, policy.EmergencyZapperCount);
    }

    [Fact]
    public void PredictiveSuperZapperActivatesBeforeAnUnavoidableCollision()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 7);
        snapshot = CreateAllLaneRimFuseballThreat(
            snapshot, level, arrivalTick: 4,
            zapperDelay:
                SuperZapperSystem.FirstDestructionDelayUpdates) with
        {
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false,
            PlayerShots = Array.AsReadOnly(
                Enumerable.Range(0, TempestGame.MaximumShots)
                    .Select(index => new AdaptiveOffensivePlayerShot(
                        (7 + index) % level.PlayableLaneCount, 1))
                    .ToArray())
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.True(input.ZapPressed);
    }

    [Fact]
    public void PredictiveSuperZapperDefersToAProvenOrdinaryShot()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 7);
        AdaptiveOffensiveSnapshot threat = CreateAllLaneRimFuseballThreat(
            snapshot, level, arrivalTick: 1,
            zapperDelay:
                SuperZapperSystem.FirstDestructionDelayUpdates);
        snapshot = threat with
        {
            PlayerShotAvailable = true,
            PlayerShotCapacityAvailable = true,
            Fuseballs = Array.AsReadOnly(
            [
                threat.Fuseballs[0] with
                {
                    Height = 399,
                    Trajectory = ConstantFuseballTrajectory(
                        7, 399, 4, FuseballState.Lateral)
                }
            ])
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.False(input.ZapPressed);
        Assert.True(input.Fire);
    }

    [Fact]
    public void PredictiveSuperZapperDoesNotActivateWhenMovementSurvives()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 7);
        AdaptiveOffensiveFuseball fuseball =
            CreateAllLaneRimFuseballThreat(
                snapshot, level, arrivalTick: 4,
                zapperDelay:
                    SuperZapperSystem.FirstDestructionDelayUpdates)
                .Fuseballs[0];
        int[] arrivals = Enumerable.Repeat(
                AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1,
                level.PlayableLaneCount)
            .ToArray();
        for (int lane = 0; lane < arrivals.Length; lane++)
            arrivals[lane] = lane == 8 ? arrivals[lane] : 1;
        snapshot = snapshot with
        {
            Fuseballs = Array.AsReadOnly(
            [
                fuseball with
                {
                    EarliestRimCollisionTicks = arrivals
                }
            ]),
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.False(input.ZapPressed);
        Assert.Equal(8, ResultingPlayerLane(snapshot, level, input));
    }

    [Fact]
    public void ValidatedOrdinaryActionIsReevaluatedOnTheNextUpdate()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 7);
        AdaptiveOffensiveFuseball fuseball =
            CreateAllLaneRimFuseballThreat(
                snapshot, level, arrivalTick: 4,
                zapperDelay:
                    SuperZapperSystem.FirstDestructionDelayUpdates)
                .Fuseballs[0];
        int[] arrivals = Enumerable.Repeat(
                AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1,
                level.PlayableLaneCount)
            .ToArray();
        for (int lane = 0; lane < arrivals.Length; lane++)
            arrivals[lane] = lane == 8 ? arrivals[lane] : 1;
        snapshot = snapshot with
        {
            Fuseballs = Array.AsReadOnly(
            [
                fuseball with
                {
                    EarliestRimCollisionTicks = arrivals
                }
            ]),
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput first =
            policy.GetInput(snapshot, level);
        PlayerInput second = policy.GetInput(
            snapshot with
            {
                Tick = 1,
                PlayerLane = ResultingPlayerLane(
                    snapshot, level, first),
                PlayerLanePosition = 0,
                Fuseballs = Array.Empty<AdaptiveOffensiveFuseball>()
            },
            level);

        Assert.Equal(8, ResultingPlayerLane(snapshot, level, first));
        Assert.Equal(default, second);
    }

    [Fact]
    public void ValidatedOrdinaryActionPreservesOpenTubeBoundaryMovement()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 40, playerLane: 0);
        snapshot = snapshot with
        {
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    1, 0, Level.Depth, 0, FuseballState.Lateral, 0,
                    ConstantFuseballTrajectory(
                        0, Level.Depth, 1, FuseballState.Lateral),
                    EarliestRimCollisionTicks:
                        Enumerable.Range(0, level.PlayableLaneCount)
                            .Select(lane => lane == 1 ? 221 : 1)
                            .ToArray())
            ]),
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.Equal(1, ResultingPlayerLane(snapshot, level, input));
    }

    [Fact]
    public void PredictiveIntegrationPreservesSafeOffensivePursuit()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 7);
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 8, 8, 200, FlipperState.Climbing, false, 2)
            ])
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.False(input.ZapPressed);
        Assert.Equal(8, ResultingPlayerLane(snapshot, level, input));
    }

    [Fact]
    public void ProactiveEscapeUsesFirstStepWhenWaitingClosesTheRoute()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 40, playerLane: 0);
        int[] arrivals = Enumerable.Repeat(
                AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1,
                level.PlayableLaneCount)
            .ToArray();
        arrivals[0] = 30;
        arrivals[1] = 30;
        arrivals[2] = 3;
        snapshot = snapshot with
        {
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    1, 0, Level.Depth, 0, FuseballState.Lateral, 0,
                    ConstantFuseballTrajectory(
                        0, Level.Depth, 1, FuseballState.Lateral),
                    EarliestRimCollisionTicks: arrivals)
            ]),
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.Equal(1, ResultingPlayerLane(snapshot, level, input));
        Assert.False(input.ZapPressed);
        Assert.Equal(1, policy.ProactiveEscapeWindowMoveCount);
        Assert.Equal(1, policy.DefensiveMoveCount);
    }

    [Fact]
    public void ProactiveEscapePreservesFireWhenTheCombinedActionSurvives()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 40, playerLane: 0);
        int[] arrivals = Enumerable.Repeat(
                AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1,
                level.PlayableLaneCount)
            .ToArray();
        arrivals[0] = 30;
        arrivals[1] = 30;
        arrivals[2] = 3;
        snapshot = snapshot with
        {
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    1, 0, Level.Depth, 0, FuseballState.Lateral, 0,
                    ConstantFuseballTrajectory(
                        0, Level.Depth, 1, FuseballState.Lateral),
                    EarliestRimCollisionTicks: arrivals)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    2, 0, 100, TankerState.Climbing,
                    0.5f, IsVulnerable: true,
                    ProtectingSpikeHeight: null)
            ]),
            PlayerShotAvailable = true,
            PlayerShotCapacityAvailable = true,
            PlayerShotReloadTicksRemaining = 0
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.Equal(1, ResultingPlayerLane(snapshot, level, input));
        Assert.True(input.Fire);
        Assert.False(input.ZapPressed);
    }

    [Fact]
    public void ProactiveEscapePreservesOffenseWhenWaitingKeepsARoute()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 40, playerLane: 0);
        int[] arrivals = Enumerable.Repeat(
                AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1,
                level.PlayableLaneCount)
            .ToArray();
        arrivals[0] = 30;
        arrivals[1] = 30;
        snapshot = snapshot with
        {
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    1, 0, Level.Depth, 0, FuseballState.Lateral, 0,
                    ConstantFuseballTrajectory(
                        0, Level.Depth, 1, FuseballState.Lateral),
                    EarliestRimCollisionTicks: arrivals)
            ]),
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.Equal(0, ResultingPlayerLane(snapshot, level, input));
        Assert.Equal(0, policy.ProactiveEscapeWindowMoveCount);
        Assert.Equal(0, policy.DefensiveMoveCount);
    }

    [Fact]
    public void Seed1ExecutesAndReevaluatesEscapeBeforeRouteClosure()
    {
        VisibleAdaptivePlayerController controller = CreateHeadlessController(1);

        StepThroughTick(controller, 102_062);
        AdaptiveOffensiveSnapshot firstSnapshot =
            controller.LastSnapshot!;
        int firstLane = ResultingPlayerLane(
            firstSnapshot,
            controller.Game.CurrentLevel,
            controller.LastInput);
        int lives = controller.Game.Player.Lives;
        AssertLegalAdjacentMovementOrHold(
            firstSnapshot, controller.Game.CurrentLevel, controller.LastInput);
        Assert.False(controller.LastInput.ZapPressed);
        Assert.Equal(firstLane, controller.Game.Player.EdgeIndex);
        controller.Step();

        AdaptiveOffensiveSnapshot secondSnapshot =
            controller.LastSnapshot!;
        int secondLane = ResultingPlayerLane(
            secondSnapshot,
            controller.Game.CurrentLevel,
            controller.LastInput);
        AssertLegalAdjacentMovementOrHold(
            secondSnapshot, controller.Game.CurrentLevel, controller.LastInput);
        Assert.Equal(secondLane, controller.Game.Player.EdgeIndex);
        Assert.Equal(lives, controller.Game.Player.Lives);

        Assert.Equal(102_064, controller.Ticks);
        Assert.False(controller.LastInput.ZapPressed);
    }

    [Fact]
    public void Seed85ExecutesValidatedMovementBeforeOriginalFatalBoundary()
    {
        VisibleAdaptivePlayerController controller = CreateHeadlessController(85);

        StepThroughTick(controller, 91_700);
        AdaptiveOffensiveSnapshot decision = controller.LastSnapshot!;
        int resultingLane = ResultingPlayerLane(
            decision,
            controller.Game.CurrentLevel,
            controller.LastInput);

        Assert.False(controller.LastInput.ZapPressed);
        AssertLegalAdjacentMovementOrHold(
            decision, controller.Game.CurrentLevel, controller.LastInput);
        Assert.True(controller.Policy.DefensiveMoveCount > 0);
        Assert.Equal(resultingLane, controller.Game.Player.EdgeIndex);

        int lives = controller.Game.Player.Lives;
        controller.Step();
        Assert.Equal(lives, controller.Game.Player.Lives);
    }

    [Fact]
    public void Seed93ExecutesAndReevaluatesFirstValidatedMovement()
    {
        VisibleAdaptivePlayerController controller = CreateHeadlessController(93);

        StepThroughTick(controller, 102_881);
        AdaptiveOffensiveSnapshot firstSnapshot = controller.LastSnapshot!;
        int firstLane = ResultingPlayerLane(
            firstSnapshot,
            controller.Game.CurrentLevel,
            controller.LastInput);
        int lives = controller.Game.Player.Lives;
        Assert.NotEqual(firstSnapshot.PlayerLane, firstLane);
        AssertLegalAdjacentMovement(
            firstSnapshot, controller.Game.CurrentLevel, controller.LastInput);
        Assert.Equal(firstLane, controller.Game.Player.EdgeIndex);
        Assert.Equal(lives, controller.Game.Player.Lives);
        controller.Step();

        AdaptiveOffensiveSnapshot secondSnapshot = controller.LastSnapshot!;
        int reevaluatedLane = ResultingPlayerLane(
            secondSnapshot,
            controller.Game.CurrentLevel,
            controller.LastInput);
        Assert.NotEqual(secondSnapshot.PlayerLane, reevaluatedLane);
        AssertLegalAdjacentMovement(
            secondSnapshot,
            controller.Game.CurrentLevel,
            controller.LastInput);
        Assert.Equal(reevaluatedLane, controller.Game.Player.EdgeIndex);
        Assert.Equal(lives, controller.Game.Player.Lives);

        Assert.Equal(102_883, controller.Ticks);
        Assert.False(controller.LastInput.ZapPressed);
    }

    [Fact]
    public void PredictiveSuperZapperRejectsAnEffectThatOccursAfterCollision()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 7);
        snapshot = CreateAllLaneRimFuseballThreat(
            snapshot, level, arrivalTick: 3,
            zapperDelay:
                SuperZapperSystem.FirstDestructionDelayUpdates) with
        {
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.False(input.ZapPressed);
    }

    [Fact]
    public void PredictiveSuperZapperDoesNotReplaceAnEffectivePendingTimer()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 7);
        AdaptiveOffensiveSnapshot threat = CreateAllLaneRimFuseballThreat(
            snapshot, level, arrivalTick: 4,
            zapperDelay:
                SuperZapperSystem.FirstDestructionDelayUpdates);
        snapshot = threat with
        {
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false,
            SuperZapperChargesRemaining = 1,
            Fuseballs = Array.AsReadOnly(
            [
                threat.Fuseballs[0] with
                {
                    PendingSuperZapperDelay =
                        SuperZapperSystem.FirstDestructionDelayUpdates
                }
            ])
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.False(input.ZapPressed);
    }

    [Fact]
    public void PredictiveSuperZapperRequiresAnAvailableCharge()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 7);
        snapshot = CreateAllLaneRimFuseballThreat(
            snapshot, level, arrivalTick: 4,
            zapperDelay:
                SuperZapperSystem.FirstDestructionDelayUpdates) with
        {
            SuperZapperChargesRemaining = 0,
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.False(input.ZapPressed);
    }

    [Fact]
    public void PredictiveSuperZapperDoesNotAssumeExistingProjectilesDisappear()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 1, playerLane: 7);
        snapshot = CreateAllLaneRimFuseballThreat(
            snapshot, level, arrivalTick: 4,
            zapperDelay:
                SuperZapperSystem.FirstDestructionDelayUpdates) with
        {
            PlayerShotAvailable = false,
            PlayerShotCapacityAvailable = false,
            EnemyBullets = Array.AsReadOnly(
                Enumerable.Range(0, level.PlayableLaneCount)
                    .Select(lane =>
                        new AdaptiveOffensiveEnemyBullet(
                            lane, 390, EnemyBullet.DefaultMovementSpeed))
                    .ToArray())
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.False(input.ZapPressed);
    }

    [Fact]
    public void OffensiveSuperZapperWaitsForAllEnemyEntryObligations()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Flippers = MultipleZapperTargets(),
            EnemyEntryComplete = false,
            SuperZapperChargesRemaining = 2
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.False(input.ZapPressed);
        Assert.Equal(0, policy.OffensiveZapperCount);
    }

    [Fact]
    public void OffensiveSuperZapperDoesNotWasteAChargeOnOneEasyEnemy()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 7, 7, 200, FlipperState.Climbing,
                    false, 2)
            ]),
            EnemyEntryComplete = true,
            SuperZapperChargesRemaining = 2
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.False(input.ZapPressed);
        Assert.Equal(0, policy.OffensiveZapperCount);
    }

    [Fact]
    public void OffensiveSuperZapperClearsAUsefulEndOfWavePopulation()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Flippers = MultipleZapperTargets(),
            EnemyEntryComplete = true,
            SuperZapperChargesRemaining = 2
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.True(input.ZapPressed);
        Assert.Equal(1, policy.OffensiveZapperCount);
        Assert.Equal(0, policy.EmergencyZapperCount);
    }

    [Fact]
    public void OffensiveSuperZapperRespectsChargeStrength()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 7, 7, 200, FlipperState.Climbing,
                    false, 2),
                new AdaptiveOffensiveFlipper(
                    2, 8, 8, 220, FlipperState.Climbing,
                    false, 2)
            ]),
            EnemyEntryComplete = true,
            SuperZapperChargesRemaining = 1
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.False(input.ZapPressed);
        Assert.Equal(0, policy.OffensiveZapperCount);
    }

    [Fact]
    public void InitialProductionWaveStillHasEnemyEntryObligations()
    {
        TempestGame game = new(
            startingProductionLevel: 33,
            random: new Random(4225));

        AdaptiveOffensiveSnapshot snapshot =
            AdaptiveOffensiveSnapshot.Capture(game, 0);

        Assert.False(snapshot.EnemyEntryComplete);
    }

    [Fact]
    public void SpikeExitChoosesALowHazardLaneThenFiresDuringZoom()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            State = LevelState.AvoidSpikes,
            PlayerLane = 7,
            Spikes = Array.AsReadOnly(
            [
                .. Enumerable.Range(0, level.PlayableLaneCount)
                    .Select(lane =>
                        new AdaptiveOffensiveSpike(
                            lane, lane switch
                            {
                                7 => 200,
                                8 => 20,
                                _ => 300
                            }))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput preparation =
            policy.GetInput(snapshot, level);

        Assert.NotEqual(0, preparation.MouseDeltaX);

        snapshot = snapshot with
        {
            State = LevelState.ExitZoom,
            PlayerLane = 8,
            PlayerLanePosition = 0f,
            PlayerShotAvailable = true
        };
        PlayerInput zoom = policy.GetInput(snapshot, level);

        Assert.True(zoom.Fire);
        Assert.False(zoom.Left || zoom.Right);
    }

    [Fact]
    public void SpikeExitPreservesThePreferredLaneWhenItsRouteIsSafe()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = CreateExitSnapshot(
            snapshot,
            LevelState.AvoidSpikes,
            Enumerable.Range(0, level.PlayableLaneCount)
                .Select(lane =>
                    new AdaptiveOffensiveSpike(
                        lane, lane == 8 ? 20 : 180))
                .ToArray(),
            preparationTicks: 60);
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveExitRoutePlan);
        Assert.Equal(8, policy.ActiveExitRoutePlan.DestinationLane);
        Assert.NotEqual(0, input.MouseDeltaX);
    }

    [Fact]
    public void SpikeExitRejectsAnUnsafeIntermediateLane()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = CreateExitSnapshot(
            snapshot,
            LevelState.ExitZoom,
            Enumerable.Range(0, level.PlayableLaneCount)
                .Select(lane =>
                    new AdaptiveOffensiveSpike(
                        lane,
                        lane switch
                        {
                            6 => 1,
                            7 => 380,
                            9 => 0,
                            _ => 399
                        }))
                .ToArray());
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveExitRoutePlan);
        Assert.Equal(6, policy.ActiveExitRoutePlan.DestinationLane);
        Assert.Empty(policy.ActiveExitRoutePlan.RemainingRoute);
        Assert.NotEqual(0, input.MouseDeltaX);
    }

    [Fact]
    public void SpikeExitCountsExistingShotsBeforePlanningMoreClearance()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        IReadOnlyList<AdaptiveOffensiveSpike> spikes =
            Enumerable.Range(0, level.PlayableLaneCount)
                .Select(lane =>
                    new AdaptiveOffensiveSpike(
                        lane, lane == 7 ? 50 : 399))
                .ToArray();
        AdaptiveOffensiveSnapshot withoutExistingShot = CreateExitSnapshot(
            snapshot, LevelState.ExitZoom, spikes);
        AdaptiveOffensiveSnapshot withExistingShot =
            withoutExistingShot with
            {
                PlayerShots = Array.AsReadOnly(
                [
                    new AdaptiveOffensivePlayerShot(7, 55)
                ])
            };
        AdaptiveOffensivePlayerPolicy withoutPolicy = new();
        AdaptiveOffensivePlayerPolicy withPolicy = new();

        withoutPolicy.GetInput(withoutExistingShot, level);
        withPolicy.GetInput(withExistingShot, level);

        Assert.NotNull(withoutPolicy.ActiveExitRoutePlan);
        Assert.NotNull(withPolicy.ActiveExitRoutePlan);
        Assert.True(
            withPolicy.ActiveExitRoutePlan.AdditionalShotsRequired <
            withoutPolicy.ActiveExitRoutePlan.AdditionalShotsRequired);
    }

    [Fact]
    public void SpikeExitHoldsAndFiresUntilCalculatedClearanceIsIssued()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = CreateExitSnapshot(
            snapshot,
            LevelState.ExitZoom,
            Enumerable.Range(0, level.PlayableLaneCount)
                .Select(lane =>
                    new AdaptiveOffensiveSpike(
                        lane, lane == 7 ? 20 : 399))
                .ToArray());
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.True(input.Fire);
        Assert.Equal(0, input.MouseDeltaX);
        Assert.NotNull(policy.ActiveExitRoutePlan);
        Assert.True(
            policy.ActiveExitRoutePlan.AdditionalShotsRequired > 0);
        Assert.Equal(1, policy.ExitSpikeClearFireCount);
    }

    [Fact]
    public void SpikeExitDoesNotFireWhenTheSpikeCannotEndangerTheExit()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = CreateExitSnapshot(
            snapshot,
            LevelState.ExitZoom,
            Enumerable.Range(0, level.PlayableLaneCount)
                .Select(lane =>
                    new AdaptiveOffensiveSpike(
                        lane, lane == 7 ? 5 : 399))
                .ToArray());
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.False(input.Fire);
        Assert.Equal(0, policy.ExitSpikeClearFireCount);
        Assert.Equal(
            0,
            policy.ActiveExitRoutePlan!.AdditionalShotsRequired);
    }

    [Fact]
    public void SpikeExitWaitsForReloadWithoutCrossingAnUnclearedRoute()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = CreateExitSnapshot(
            snapshot,
            LevelState.ExitZoom,
            Enumerable.Range(0, level.PlayableLaneCount)
                .Select(lane =>
                    new AdaptiveOffensiveSpike(
                        lane, lane == 7 ? 20 : 399))
                .ToArray()) with
        {
            PlayerShotAvailable = false,
            PlayerShotReloadTicksRemaining = 2
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.False(input.Fire);
        Assert.Equal(0, input.MouseDeltaX);
        Assert.True(
            policy.ActiveExitRoutePlan!
                .AdditionalShotsRequired > 0);
    }

    [Fact]
    public void SpikeExitReplansWhenTheSelectedRouteBecomesUnsafe()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = CreateExitSnapshot(
            snapshot,
            LevelState.ExitZoom,
            Enumerable.Range(0, level.PlayableLaneCount)
                .Select(lane =>
                    new AdaptiveOffensiveSpike(
                        lane, lane switch
                        {
                            6 => 1,
                            7 => 380,
                            8 => 399,
                            9 => 0,
                            _ => 398
                        }))
                .ToArray());
        AdaptiveOffensivePlayerPolicy policy = new();
        policy.GetInput(snapshot, level);
        int firstDestination =
            policy.ActiveExitRoutePlan!.DestinationLane;

        PlayerInput replanned = policy.GetInput(snapshot with
        {
            Tick = 1,
            Spikes = Array.AsReadOnly(
            [
                .. Enumerable.Range(0, level.PlayableLaneCount)
                    .Where(lane => lane != firstDestination)
                    .Select(lane =>
                        new AdaptiveOffensiveSpike(
                            lane, lane switch
                            {
                                5 => 1,
                                7 => 380,
                                _ => 399
                            })),
                new AdaptiveOffensiveSpike(firstDestination, 399)
            ])
        }, level);

        Assert.Equal(1, policy.ExitRouteReplanCount);
        Assert.True(replanned.Fire);
        Assert.NotEqual(
            firstDestination,
            policy.ActiveExitRoutePlan!.DestinationLane);
    }

    [Fact]
    public void SpikeExitUsesClosedTubeWrappingWhenItIsTheSafeRoute()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = CreateExitSnapshot(
            snapshot with
            {
                PlayerLane = level.PlayableLaneCount - 1
            },
            LevelState.ExitZoom,
            Enumerable.Range(0, level.PlayableLaneCount)
                .Select(lane =>
                    new AdaptiveOffensiveSpike(
                        lane, lane switch
                        {
                            0 => 1,
                            _ when lane ==
                                level.PlayableLaneCount - 1 => 380,
                            _ => 399
                        }))
                .ToArray());
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveExitRoutePlan);
        Assert.Equal(0, policy.ActiveExitRoutePlan.DestinationLane);
        Assert.DoesNotContain(
            policy.ActiveExitRoutePlan.RemainingRoute,
            lane => lane < 0 || lane >= level.PlayableLaneCount);
    }

    [Fact]
    public void SpikeExitRespectsOpenTubeEndpoints()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 40, playerLane: 0);
        snapshot = CreateExitSnapshot(
            snapshot,
            LevelState.ExitZoom,
            Enumerable.Range(0, level.PlayableLaneCount)
                .Select(lane =>
                    new AdaptiveOffensiveSpike(
                        lane, lane switch
                        {
                            0 => 380,
                            1 => 1,
                            _ => 399
                        }))
                .ToArray());
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveExitRoutePlan);
        Assert.Equal(1, policy.ActiveExitRoutePlan.DestinationLane);
        Assert.DoesNotContain(
            policy.ActiveExitRoutePlan.RemainingRoute,
            lane => lane < 0 || lane >= level.PlayableLaneCount);
    }

    [Fact]
    public void IntegratedExitUsesAnAlternativeRouteAroundAnUnsafeSpike()
    {
        TempestGame game = new(
            startingProductionLevel: 7,
            random: new Random(4225),
            startingLives: 20);
        foreach (Spike spike in game.Spikes.ToArray())
            game.CurrentLevel.RemoveSpike(spike);
        for (int lane = 0;
             lane < game.CurrentLevel.PlayableLaneCount;
             lane++)
            game.CurrentLevel.CreateSpike(
                lane,
                lane switch
                {
                    6 => 1,
                    7 => 380,
                    9 => 0,
                    _ => 399
                });
        game.CurrentLevel.State = LevelState.ExitZoom;
        AdaptiveOffensivePlayerPolicy policy = new();

        RunExitSimulation(game, policy, maximumTicks: 260);

        Assert.Equal(20, game.Player.Lives);
        Assert.False(game.IsExiting);
        Assert.Equal(0, policy.ExitNoSafeRouteCount);
        Assert.NotNull(policy.ActiveExitRoutePlan);
        Assert.Equal(6, policy.ActiveExitRoutePlan.DestinationLane);
    }

    [Fact]
    public void IntegratedExitShortensSpikesBeforeLethalDepthCrossing()
    {
        TempestGame game = new(
            startingProductionLevel: 7,
            random: new Random(4225),
            startingLives: 20);
        foreach (Spike spike in game.Spikes.ToArray())
            game.CurrentLevel.RemoveSpike(spike);
        for (int lane = 0;
             lane < game.CurrentLevel.PlayableLaneCount;
             lane++)
            game.CurrentLevel.CreateSpike(
                lane, lane == 7 ? 390 : 399);
        game.CurrentLevel.State = LevelState.ExitZoom;
        AdaptiveOffensivePlayerPolicy policy = new();

        RunExitSimulation(game, policy, maximumTicks: 260);

        Assert.Equal(20, game.Player.Lives);
        Assert.False(game.IsExiting);
        Assert.True(policy.ExitSpikeClearFireCount > 0);
        Assert.Equal(0, policy.ExitNoSafeRouteCount);
    }

    [Theory]
    [InlineData(4225, 1)]
    [InlineData(12345, 17)]
    [InlineData(24680, 33)]
    [InlineData(31415, 40)]
    [InlineData(8675309, 48)]
    [InlineData(1234, 49)]
    [InlineData(2468, 56)]
    [InlineData(98765, 64)]
    [InlineData(13579, 65)]
    [InlineData(24680, 80)]
    [InlineData(31415, 90)]
    [InlineData(8675309, 99)]
    public void BoundedSeedSamplesReportStableOutcomes(
        int seed, int startingLevel)
    {
        VisibleAdaptivePlayerController first =
            RunVisibleController(seed, startingLevel, maximumTicks: 2_000);
        VisibleAdaptivePlayerController repeated =
            RunVisibleController(seed, startingLevel, maximumTicks: 2_000);

        output.WriteLine(
            $"seed={seed}; start={startingLevel}; outcome={first.Outcome}; " +
            $"ticks={first.Ticks}; " +
            $"highestLevel={first.HighestDisplayedLevelReached}; " +
            $"level={first.Game.CurrentLevel.Configuration.DisplayedLevel}; " +
            $"lives={first.Game.Player.Lives}; score={first.Game.Score.Score}; " +
            $"switches={first.Policy.TargetSwitchCount}; " +
            $"replans={first.Policy.ManeuverReplanCount}; " +
            $"emergencyZappers={first.Policy.EmergencyZapperCount}; " +
            $"offensiveZappers={first.Policy.OffensiveZapperCount}; " +
            $"exitReplans={first.Policy.ExitRouteReplanCount}; " +
            $"exitClearShots={first.Policy.ExitSpikeClearFireCount}; " +
            $"exitNoSafeRoute={first.Policy.ExitNoSafeRouteCount}; " +
            $"defensiveMoves={first.Policy.DefensiveMoveCount}; " +
            $"longestDefense={first.Policy.LongestDefensiveStreak}; " +
            $"fuseballRimBlocks={first.Policy.FuseballRimBlockCount}; " +
            $"fuseballCommits={first.Policy.FuseballAttackCommitCount}; " +
            $"fuseballShots={first.Policy.FuseballAttackShotCount}; " +
            $"fuseballPlansComplete={first.Policy.FuseballAttackPlanCompletionCount}; " +
            $"spikerCommits={first.Policy.SpikerAttackCommitCount}; " +
            $"spikerShots={first.Policy.SpikerAttackShotCount}; " +
            $"spikerPlansComplete={first.Policy.SpikerAttackPlanCompletionCount}; " +
            $"spikerAbandoned={first.Policy.SpikerAttackAbandonmentCount}; " +
            $"pulsarAvoidance={first.Policy.PulsarHazardAvoidanceCount}; " +
            $"pulsarRetreats={first.Policy.PulsarAttackRetreatCount}; " +
            $"rimFlipperCommits={first.Policy.RimFlipperAttackCommitCount}; " +
            $"rimFlipperShots={first.Policy.RimFlipperAttackShotCount}; " +
            $"rimFlipperPlansComplete={first.Policy.RimFlipperAttackPlanCompletionCount}");
        Assert.InRange(
            first.Game.CurrentLevel.Configuration.DisplayedLevel,
            startingLevel,
            VisibleAdaptivePlayerController.TerminalLevel);
        Assert.Equal(seed, first.RandomSeed);
        Assert.Equal(first.Outcome, repeated.Outcome);
        Assert.Equal(first.Ticks, repeated.Ticks);
        Assert.Equal(first.Game.Player.Lives,
            repeated.Game.Player.Lives);
        Assert.Equal(first.Game.Score.Score,
            repeated.Game.Score.Score);
    }

    [Fact]
    public void BoundedLevelThirtySixSampleReportsPulsarCargoReleaseSafety()
    {
        const int seed = 24680;
        const int maximumTicks = 4_000;
        VisibleAdaptivePlayerController controller =
            RunVisibleController(
                seed, startingLevel: 36, maximumTicks: 0);
        HashSet<int> observedCargoIds = controller.Game.Pulsars
            .Where(pulsar => pulsar.IsTankerCargo)
            .Select(pulsar => pulsar.CargoUnitId)
            .ToHashSet();
        int releases = 0;
        bool awaitingPostReleaseReplan = false;
        AdaptiveOffensiveManeuver? maneuverBeforeRelease = null;

        while (controller.IsActive && controller.Ticks < maximumTicks)
        {
            int livesBefore = controller.Game.Player.Lives;
            int playerLaneBefore = controller.Game.Player.EdgeIndex;
            IReadOnlyList<AdaptiveOffensiveTanker> pulsarTankers =
                AdaptiveOffensiveSnapshot.Capture(
                    controller.Game, controller.Ticks).Tankers
                    .Where(tanker => tanker.CargoSpecies ==
                        TankerCargoSpecies.Pulsar)
                    .ToArray();
            AdaptiveOffensiveManeuver? maneuverBeforeStep =
                controller.Policy.ActiveManeuver;
            controller.Step();
            Pulsar[] newCargo = controller.Game.Pulsars
                .Where(pulsar => pulsar.IsTankerCargo &&
                    observedCargoIds.Add(pulsar.CargoUnitId))
                .ToArray();
            if (newCargo.Length > 0)
            {
                releases++;
                awaitingPostReleaseReplan = true;
                maneuverBeforeRelease = maneuverBeforeStep;
                output.WriteLine(
                    $"seed={seed}; start=36; release={releases}; " +
                    $"species=Pulsar; releaseLanes={string.Join(",", newCargo.Select(pulsar => pulsar.EdgeIndex).Order())}; " +
                    $"pulsePhase={controller.Game.PulsePhase}; " +
                    $"pulsing={controller.Game.Pulsing}; " +
                    $"playerLaneBefore={playerLaneBefore}; " +
                    $"playerLaneAfter={controller.Game.Player.EdgeIndex}; " +
                    $"livesLost={livesBefore - controller.Game.Player.Lives}; " +
                    $"pendingPulsarTankers={pulsarTankers.Count}; " +
                    $"zappers={controller.Policy.EmergencyZapperCount}");
                continue;
            }
            if (awaitingPostReleaseReplan)
            {
                AdaptiveOffensiveManeuver? current =
                    controller.Policy.ActiveManeuver;
                bool routeChanged =
                    current?.TargetIdentity !=
                        maneuverBeforeRelease?.TargetIdentity ||
                    current is not null &&
                    maneuverBeforeRelease is not null &&
                    !current.Route.SequenceEqual(
                        maneuverBeforeRelease.Route);
                output.WriteLine(
                    $"postReleaseTick={controller.Ticks}; " +
                    $"routeChangedImmediately={routeChanged}; " +
                    $"activeManeuver={controller.Policy.ActiveManeuver}; " +
                    $"lives={controller.Game.Player.Lives}");
                awaitingPostReleaseReplan = false;
            }
        }

        output.WriteLine(
            $"seed={seed}; start=36; releaseCount={releases}; " +
            $"ticks={controller.Ticks}; outcome={controller.Outcome}; " +
            $"lives={controller.Game.Player.Lives}; " +
            $"zappers={controller.Policy.EmergencyZapperCount}; " +
            $"replans={controller.Policy.ManeuverReplanCount}");
        Assert.True(releases > 0);
        Assert.InRange(controller.Ticks, 1, maximumTicks);
    }

    [Theory]
    [InlineData(4225, 1)]
    [InlineData(12345, 17)]
    [InlineData(24680, 33)]
    [InlineData(31415, 40)]
    [InlineData(8675309, 48)]
    [InlineData(13579, 65)]
    [InlineData(24680, 80)]
    [InlineData(31415, 90)]
    [InlineData(8675309, 99)]
    public void BoundedCampaignSamplesReachExplicitTerminalOutcomes(
        int seed, int startingLevel)
    {
        VisibleAdaptivePlayerController controller =
            RunVisibleController(seed, startingLevel);

        output.WriteLine(
            $"seed={seed}; start={startingLevel}; outcome={controller.Outcome}; " +
            $"ticks={controller.Ticks}; maximumTicks={controller.MaximumTicksForRun}; " +
            $"highestLevel={controller.HighestDisplayedLevelReached}; " +
            $"level={controller.Game.CurrentLevel.Configuration.DisplayedLevel}; " +
            $"lives={controller.Game.Player.Lives}; " +
            $"score={controller.Game.Score.Score}; " +
            $"zappers={controller.Policy.EmergencyZapperCount}; " +
            $"fuseballRimBlocks={controller.Policy.FuseballRimBlockCount}; " +
            $"fuseballCommits={controller.Policy.FuseballAttackCommitCount}; " +
            $"fuseballShots={controller.Policy.FuseballAttackShotCount}; " +
            $"fuseballPlansComplete={controller.Policy.FuseballAttackPlanCompletionCount}; " +
            $"spikerCommits={controller.Policy.SpikerAttackCommitCount}; " +
            $"spikerShots={controller.Policy.SpikerAttackShotCount}; " +
            $"spikerPlansComplete={controller.Policy.SpikerAttackPlanCompletionCount}; " +
            $"spikerAbandoned={controller.Policy.SpikerAttackAbandonmentCount}; " +
            $"pulsarAvoidance={controller.Policy.PulsarHazardAvoidanceCount}; " +
            $"pulsarRetreats={controller.Policy.PulsarAttackRetreatCount}; " +
            $"rimFlipperCommits={controller.Policy.RimFlipperAttackCommitCount}; " +
            $"rimFlipperShots={controller.Policy.RimFlipperAttackShotCount}; " +
            $"rimFlipperPlansComplete={controller.Policy.RimFlipperAttackPlanCompletionCount}");

        Assert.NotEqual(VisibleAdaptiveRunOutcome.Running, controller.Outcome);
        Assert.InRange(controller.Ticks, 1, controller.MaximumTicksForRun);
        Assert.InRange(
            controller.Game.CurrentLevel.Configuration.DisplayedLevel,
            startingLevel, VisibleAdaptivePlayerController.TerminalLevel);
    }

    [Fact]
    public void ProtectedTankerQueuesUsefulSpikeShortening()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 300, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed,
                    IsVulnerable: false, ProtectingSpikeHeight: 340)
            ]),
            Spikes = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpike(7, 340)
            ])
        };

        IReadOnlyList<AdaptiveOffensiveTarget> ranked =
            new AdaptiveOffensivePlayerPolicy().RankTargets(snapshot, level);

        Assert.Contains(ranked, target =>
            target.Kind == AdaptiveOffensiveTargetKind.Tanker &&
            target.SpikeProtected &&
            !target.Vulnerable);
        Assert.Equal(AdaptiveOffensiveTargetKind.Spike, ranked[0].Kind);
        Assert.True(ranked[0].RequiredHits > 1);
    }

    [Fact]
    public void TankerBecomesAttackableAfterAdvancingBeyondSpikeProtection()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 350, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed,
                    IsVulnerable: true, ProtectingSpikeHeight: 340)
            ]),
            Spikes = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpike(7, 340)
            ])
        };

        AdaptiveOffensiveTarget tanker = Assert.Single(
            new AdaptiveOffensivePlayerPolicy().RankTargets(snapshot, level),
            target => target.Kind == AdaptiveOffensiveTargetKind.Tanker);

        Assert.True(tanker.Vulnerable);
        Assert.False(tanker.SpikeProtected);
    }

    [Fact]
    public void ExistingShotsReduceTheRemainingTankerShotPlan()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            PlayerShots = Array.AsReadOnly(
            [
                new AdaptiveOffensivePlayerShot(7, 360),
                new AdaptiveOffensivePlayerShot(7, 366)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 300, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed,
                    IsVulnerable: true, ProtectingSpikeHeight: null)
            ]),
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    2, 8, 280, SpikerState.Building, 2)
            ])
        };

        IReadOnlyList<AdaptiveOffensiveTarget> ranked =
            new AdaptiveOffensivePlayerPolicy().RankTargets(snapshot, level);

        Assert.DoesNotContain(ranked,
            target => target.Kind == AdaptiveOffensiveTargetKind.Tanker);
        Assert.Contains(ranked,
            target => target.Kind == AdaptiveOffensiveTargetKind.Spiker);
    }

    [Fact]
    public void SnapshotIdentifiesPulsarCargoAndProductionReleaseLanesBeforeDestruction()
    {
        TempestGame game = new(
            startingProductionLevel: 36,
            random: new Random(4225));
        Tanker tanker = new(
            5, 0, cargoSpecies: TankerCargoSpecies.Pulsar);
        GetPrivateList<Tanker>(game, "tankers").Add(tanker);

        AdaptiveOffensiveSnapshot snapshot =
            AdaptiveOffensiveSnapshot.Capture(game, 0);
        AdaptiveOffensiveTanker captured =
            Assert.Single(snapshot.Tankers);

        Assert.Equal(TankerCargoSpecies.Pulsar, captured.CargoSpecies);
        Assert.Equal(
            [game.CurrentLevel.PreviousEdge(tanker.EdgeIndex),
             game.CurrentLevel.NextEdge(tanker.EdgeIndex)],
            captured.CargoReleaseLanes);
        Assert.Equal(
            [game.CurrentLevel.PreviousEdge(tanker.EdgeIndex),
             game.CurrentLevel.NextEdge(tanker.EdgeIndex)],
            captured.PotentialCargoReleaseLanes);
        Assert.NotNull(captured.PulsarCargoMovement);
    }

    [Fact]
    public void SnapshotSeparatesExactCapacityFromPotentialPulsarCargoLanes()
    {
        TempestGame game = new(
            startingProductionLevel: 36,
            random: new Random(4225));
        Tanker tanker = new(
            3, 0, cargoSpecies: TankerCargoSpecies.Pulsar);
        GetPrivateList<Pulsar>(game, "pulsars").Add(
            new Pulsar(
                0, 200, originalSlotId: 1,
                movementConfiguration:
                    game.CurrentLevel.Configuration.PulsarMovement));
        for (int index = 0; index < 3; index++)
            GetPrivateList<Fuseball>(game, "fuseballs").Add(
                new Fuseball(index));
        for (int index = 0; index < 2; index++)
            GetPrivateList<Spiker>(game, "spikers").Add(
                new Spiker(index + 8));
        GetPrivateList<Tanker>(game, "tankers").Add(tanker);

        AdaptiveOffensiveTanker captured = Assert.Single(
            AdaptiveOffensiveSnapshot.Capture(game, 0).Tankers);
        int firstLane = game.CurrentLevel.PreviousEdge(tanker.EdgeIndex);
        int secondLane = game.CurrentLevel.NextEdge(tanker.EdgeIndex);

        Assert.Equal([firstLane], captured.CargoReleaseLanes);
        Assert.Equal(
            [firstLane, secondLane],
            captured.PotentialCargoReleaseLanes);
        Assert.Equal(2, Tanker.CarriedCargoUnitCount);
        Assert.Equal(
            Tanker.CarriedCargoUnitCount,
            captured.PotentialCargoReleaseLanes!.Count);
    }

    [Fact]
    public void SnapshotCapturesProductionTankerFiringWindow()
    {
        TempestGame game = new(
            startingProductionLevel: 65,
            random: new Random(4225));
        Tanker tanker = new(5, 0);
        tanker.ReloadShotDelay(7);
        GetPrivateList<Tanker>(game, "tankers").Add(tanker);

        AdaptiveOffensiveSnapshot snapshot =
            AdaptiveOffensiveSnapshot.Capture(game, 0);
        AdaptiveOffensiveTanker captured = Assert.Single(snapshot.Tankers);

        Assert.Equal(7, captured.ShotDelayTicks);
        Assert.Equal(
            game.CurrentLevel.Configuration.FlipperShotHoldoffTicks,
            snapshot.TankerShotHoldoffTicks);
        Assert.Equal(
            game.CurrentLevel.Configuration.MaximumActiveEnemyShots,
            snapshot.MaximumActiveEnemyShots);
        Assert.Equal(
            game.CurrentLevel.Configuration.EnemyBulletMovementSpeed,
            snapshot.EnemyBulletMovementSpeed);
        Assert.NotEmpty(snapshot.FutureEnemyFiringOpportunityTicks!);
    }

    [Fact]
    public void LevelThirtySixSnapshotUsesExactProductionPulseTrajectoryWithoutMutation()
    {
        TempestGame game = new(
            startingProductionLevel: 36,
            random: new Random(4225));
        AdaptiveOffensiveSnapshot snapshot =
            AdaptiveOffensiveSnapshot.Capture(game, 0);
        IReadOnlyList<bool> predicted =
            snapshot.PulsingTrajectory.ToArray();
        int phase = game.PulsePhase;
        bool pulsing = game.Pulsing;
        Assert.Equal(phase, snapshot.PulsePhase);
        Assert.Equal(pulsing, snapshot.Pulsing);

        for (int tick = 1; tick <= 20; tick++)
        {
            game.RunOneStep();
            Assert.Equal(predicted[tick], game.Pulsing);
        }
        Assert.Equal(phase, snapshot.PulsePhase);
        Assert.Equal(pulsing, snapshot.Pulsing);
    }

    [Fact]
    public void SnapshotDoesNotInventPulsarCargoBeyondAvailableProductionCapacity()
    {
        TempestGame game = new(
            startingProductionLevel: 36,
            random: new Random(4225));
        for (int index = 0;
             index < Level36Through38WaveSelection.MaximumPulsars;
             index++)
        {
            GetPrivateList<Pulsar>(game, "pulsars").Add(
                new Pulsar(index, 200, originalSlotId: index,
                    movementConfiguration:
                        game.CurrentLevel.Configuration.PulsarMovement));
        }
        GetPrivateList<Tanker>(game, "tankers").Add(
            new Tanker(
                5, 0, cargoSpecies: TankerCargoSpecies.Pulsar));

        AdaptiveOffensiveTanker captured = Assert.Single(
            AdaptiveOffensiveSnapshot.Capture(game, 0).Tankers);

        Assert.Empty(captured.CargoReleaseLanes!);
        Assert.Equal(
            [
                game.CurrentLevel.PreviousEdge(
                    Assert.Single(game.Tankers).EdgeIndex),
                game.CurrentLevel.NextEdge(
                    Assert.Single(game.Tankers).EdgeIndex)
            ],
            captured.PotentialCargoReleaseLanes);
    }

    [Fact]
    public void ExistingShotPredictedPulsarReleaseAvoidsNewlyDangerousRouteLanes()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            DisplayedLevel = 36,
            PlayerLane = 7,
            PlayerShots = Array.AsReadOnly(
            [
                new AdaptiveOffensivePlayerShot(10, 257),
                new AdaptiveOffensivePlayerShot(0, 257)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 10, 250, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: false,
                    CargoSpecies: TankerCargoSpecies.Pulsar,
                    CargoReleaseLanes: new[] { 9 },
                    PotentialCargoReleaseLanes: new[] { 9, 11 },
                    PulsarCargoMovement: new PulsarMovementConfiguration(
                        null, 2, 2)),
                new AdaptiveOffensiveTanker(
                    2, 12, 250, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: false)
            ]),
            PulsingTrajectory =
                Enumerable.Repeat(
                    true,
                    AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1)
                    .ToArray()
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveManeuver);
        Assert.DoesNotContain(9, policy.ActiveManeuver.Route);
        Assert.DoesNotContain(11, policy.ActiveManeuver.Route);
    }

    [Fact]
    public void PredictedPulsarReleaseKeepsTheRouteDuringASafePulseInterval()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            DisplayedLevel = 36,
            PlayerLane = 7,
            PlayerShots = Array.AsReadOnly(
            [
                new AdaptiveOffensivePlayerShot(10, 257)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 10, 250, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: false,
                    CargoSpecies: TankerCargoSpecies.Pulsar,
                    CargoReleaseLanes: new[] { 9, 11 },
                    PotentialCargoReleaseLanes: new[] { 9, 11 },
                    PulsarCargoMovement: new PulsarMovementConfiguration(
                        null, 2, 2)),
                new AdaptiveOffensiveTanker(
                    2, 12, 250, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: false)
            ]),
            PulsingTrajectory =
                Enumerable.Repeat(
                    false,
                    AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1)
                    .ToArray()
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveManeuver);
        Assert.Equal([8, 9, 10, 11, 12],
            policy.ActiveManeuver.Route);
    }

    [Fact]
    public void NewlyActiveCargoPulsarReplansTheActiveRouteBeforeTheNextMove()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    11, 12, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ]),
            PulsePhase = 103,
            PulsarCycleUpdates = 120,
            PulsarSafeUpdates = 104,
            Pulsing = false
        };
        AdaptiveOffensivePlayerPolicy policy = new();
        policy.GetInput(snapshot, level);
        IReadOnlyList<int> originalRoute =
            policy.ActiveManeuver!.Route;

        policy.GetInput(snapshot with
        {
            Tick = 1,
            PlayerLane = originalRoute[0],
            Pulsars = Array.AsReadOnly(
            [
                CreatePulsar(
                    90001, originalRoute[1], 250,
                    PulsarState.Climbing)
            ])
        }, level);

        Assert.True(policy.ManeuverReplanCount > 0);
        Assert.DoesNotContain(
            originalRoute[1], policy.ActiveManeuver?.Route ?? []);
    }

    [Fact]
    public void PulsarTankerOriginalLaneRemainsAnOptionDuringCargoRelease()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            DisplayedLevel = 36,
            PlayerLane = 10,
            PlayerLanePosition = 0.5f,
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 10, 300, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: false,
                    CargoSpecies: TankerCargoSpecies.Pulsar,
                    CargoReleaseLanes: new[] { 9, 11 },
                    PotentialCargoReleaseLanes: new[] { 9, 11 },
                    PulsarCargoMovement: new PulsarMovementConfiguration(
                        null, 2, 2))
            ]),
            PulsingTrajectory =
                Enumerable.Repeat(
                    true,
                    AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1)
                    .ToArray()
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.True(input.Fire);
        Assert.False(input.ZapPressed);
        Assert.Null(policy.ActiveManeuver);
    }

    [Fact]
    public void PotentialPulsarCargoCancelsUnsafeSpikerManeuverAndPreservesFire()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 88, playerLane: 4);
        snapshot = snapshot with
        {
            DisplayedLevel = 88,
            PulsingTrajectory =
                Enumerable.Repeat(
                    true,
                    AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1)
                    .ToArray(),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    18, 3, 137.75f, TankerState.Climbing, 1.75f,
                    IsVulnerable: false, ProtectingSpikeHeight: null,
                    FiringEligible: false,
                    CargoSpecies: TankerCargoSpecies.Pulsar,
                    CargoReleaseLanes: new[] { 2 },
                    PotentialCargoReleaseLanes: new[] { 2, 4 },
                    PulsarCargoMovement:
                        level.Configuration.PulsarMovement)
            ]),
            Pulsars = Array.AsReadOnly(
            [
                CreatePulsar(
                    100016, 5, 139.125f, PulsarState.Climbing)
            ]),
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    40022, 4, 280, SpikerState.Building, 2)
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput establishedOffense = policy.GetInput(
            snapshot with
            {
                Pulsars = Array.Empty<AdaptiveOffensivePulsar>(),
                PulsingTrajectory =
                    Enumerable.Repeat(
                        false,
                        AdaptiveOffensiveSnapshot.PredictionHorizonUpdates +
                        1).ToArray()
            },
            level);
        Assert.Equal(
            AdaptiveOffensiveTargetKind.Spiker,
            policy.ActiveManeuver?.TargetKind);
        Assert.True(establishedOffense.Fire);

        AdaptiveOffensiveSnapshot fatalDecision = snapshot with
        {
            PlayerShots = Array.AsReadOnly(
            [
                new AdaptiveOffensivePlayerShot(3, 140),
                new AdaptiveOffensivePlayerShot(8, 140)
            ])
        };
        PlayerInput input = policy.GetInput(fatalDecision, level);

        Assert.Equal(3, ResultingPlayerLane(fatalDecision, level, input));
        Assert.True(input.Fire);
        Assert.False(input.ZapPressed);
        Assert.Null(policy.ActiveManeuver);

        AdaptiveOffensiveSnapshot followUp = fatalDecision with
        {
            Tick = fatalDecision.Tick + 1,
            PlayerLane = 3,
            PlayerLanePosition = 0
        };
        PlayerInput heldInput = policy.GetInput(followUp, level);

        Assert.Equal(3, ResultingPlayerLane(followUp, level, heldInput));
        Assert.False(heldInput.ZapPressed);
    }

    [Fact]
    public void PotentialPulsarCargoDoesNotRetreatWithoutImminentDestructiveRelease()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 88, playerLane: 4);
        snapshot = snapshot with
        {
            PlayerLanePosition = 0,
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    18, 3, 100, TankerState.Climbing, 1.75f,
                    IsVulnerable: true, ProtectingSpikeHeight: null,
                    FiringEligible: false,
                    CargoSpecies: TankerCargoSpecies.Pulsar,
                    CargoReleaseLanes: new[] { 2 },
                    PotentialCargoReleaseLanes: new[] { 2, 4 },
                    PulsarCargoMovement:
                        level.Configuration.PulsarMovement)
            ]),
            PulsingTrajectory =
                Enumerable.Repeat(
                    true,
                    AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1)
                    .ToArray()
        };

        AdaptiveOffensivePlayerPolicy policy = new();
        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.Equal(3, ResultingPlayerLane(snapshot, level, input));
        Assert.False(input.ZapPressed);
        Assert.Equal(
            AdaptiveOffensiveTargetKind.Tanker,
            policy.ActiveManeuver?.TargetKind);
    }

    [Fact]
    public void FlipperForecastUsesExpectedLaneAtShotInterception()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        IReadOnlyList<FlipperForecast> trajectory =
            Enumerable.Range(0, AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1)
                .Select(tick => new FlipperForecast(
                    tick < 4 ? 7 : 8,
                    tick < 4 ? 8 : 8,
                    260 + tick * 2,
                    tick < 4 ? FlipperState.Flipping : FlipperState.Climbing))
                .ToArray();
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    7, 7, 8, 260, FlipperState.Flipping,
                    IsTankerCargo: false, ClimbSpeed: 2, trajectory)
            ])
        };

        AdaptiveOffensiveTarget target = Assert.Single(
            new AdaptiveOffensivePlayerPolicy().RankTargets(snapshot, level));

        Assert.Equal(8, target.AimLane);
        Assert.True(target.InterceptionTicks > target.MovementTicks);
    }

    [Fact]
    public void FlipperAndFuseballPredictionReuseMovementWithoutMutation()
    {
        Level level = new(LevelConfiguration.Level2Square);
        Flipper flipper = new(edge: 4, height: 250);
        int originalLane = flipper.EdgeIndex;
        float originalHeight = flipper.Height;
        IReadOnlyList<FlipperForecast> flipperTrajectory =
            flipper.PredictTrajectory(level, playerEdge: 7, updates: 40);

        Assert.Equal(originalLane, flipper.EdgeIndex);
        Assert.Equal(originalHeight, flipper.Height);
        Assert.Contains(flipperTrajectory,
            forecast => forecast.Lane != originalLane);

        Fuseball fuseball = new(4);
        int originalFuseballLane = fuseball.EdgeIndex;
        int originalW = fuseball.W;
        IReadOnlyList<FuseballForecast> fuseballTrajectory =
            fuseball.PredictTrajectory(level, playerEdge: 7, updates: 40);

        Assert.Equal(originalFuseballLane, fuseball.EdgeIndex);
        Assert.Equal(originalW, fuseball.W);
        Assert.NotEmpty(fuseballTrajectory);
    }

    [Fact]
    public void ReleasedCargoFlippersAndFuseballsRemainOrdinaryTargets()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    51, 6, 6, 180, FlipperState.Climbing,
                    IsTankerCargo: true, ClimbSpeed: 2)
            ]),
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    52, 8, 180, 4, FuseballState.Lateral, 3.3f)
            ])
        };

        IReadOnlyList<AdaptiveOffensiveTarget> targets =
            new AdaptiveOffensivePlayerPolicy().RankTargets(snapshot, level);

        Assert.Contains(targets, target =>
            target.Kind == AdaptiveOffensiveTargetKind.Flipper &&
            target.IsTankerCargo);
        Assert.Contains(targets,
            target => target.Kind == AdaptiveOffensiveTargetKind.Fuseball);
    }

    [Fact]
    public void ImmediateProjectileAndLaneObstructionOverrideDistantOffense()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            PlayerShotAvailable = true,
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveOffensiveEnemyBullet(
                    7, 390, EnemyBullet.DefaultMovementSpeed)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 3, 240, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed,
                    IsVulnerable: true, ProtectingSpikeHeight: null)
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput immediate = policy.GetInput(snapshot, level);

        Assert.True(immediate.Fire);
        Assert.False(immediate.Left || immediate.Right);
        Assert.Equal(1, policy.ProjectileDefenseFireCount);

        snapshot = snapshot with
        {
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveOffensiveEnemyBullet(3, 340, 3)
            ]),
            PlayerLane = 3,
            PlayerLanePosition = 0.5f
        };
        PlayerInput obstruction = policy.GetInput(snapshot, level);
        Assert.True(obstruction.Fire);
        Assert.Equal(1, policy.ObstructionClearFireCount);
    }

    [Fact]
    public void DistantProjectileDoesNotDominateOffensiveTarget()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            PlayerShotAvailable = true,
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveOffensiveEnemyBullet(7, 120, 3)
            ]),
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 8, 8, 200, FlipperState.Climbing,
                    IsTankerCargo: false, ClimbSpeed: 2)
            ])
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.False(input.Fire);
        Assert.NotEqual(0, input.MouseDeltaX);
        Assert.False(input.Left);
        Assert.False(input.Right);
    }

    [Fact]
    public void SpikerHasTheLowestBaselineOffensivePriority()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 7, 7, 250, FlipperState.Climbing,
                    IsTankerCargo: false, ClimbSpeed: 2)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    2, 7, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed,
                    IsVulnerable: true, ProtectingSpikeHeight: null)
            ]),
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    3, 7, 250, 4, FuseballState.Lateral, 3.3f)
            ]),
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    4, 7, 250, SpikerState.Building, 2)
            ])
        };

        AdaptiveOffensiveTarget[] ranked =
            new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level)
                .ToArray();

        Assert.Equal(AdaptiveOffensiveTargetKind.Spiker,
            ranked.Last().Kind);
    }

    [Fact]
    public void RimFuseballBlocksCompleteRouteAndAlternativeDirectionIsUsed()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 10, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ]),
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    2, 8, Level.Depth, 4, FuseballState.Lateral, 3.3f,
                    ConstantFuseballTrajectory(
                        8, Level.Depth, 4, FuseballState.Lateral))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveManeuver);
        Assert.DoesNotContain(8, policy.ActiveManeuver.Route);
        Assert.True(policy.FuseballRimBlockCount > 0);
    }

    [Theory]
    [InlineData(250, FuseballState.Lateral)]
    [InlineData(399, FuseballState.Climbing)]
    [InlineData(399, FuseballState.Descending)]
    public void BelowRimFuseballDoesNotBlockCompleteRoute(
        float height, FuseballState state)
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 10, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ]),
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    2, 8, height, 4, state, 3.3f,
                    ConstantFuseballTrajectory(8, height, 4, state))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveManeuver);
        Assert.Contains(8, policy.ActiveManeuver.Route);
        Assert.Equal(0, policy.FuseballRimBlockCount);
    }

    [Fact]
    public void PossibleOneUpdateFuseballArrivalRejectsUnsafeEntry()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            PlayerLane = 7,
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 10, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ]),
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    2, 8, Level.Depth, 1,
                    FuseballState.Lateral, 10,
                    EarliestRimCollisionTicks:
                        EarliestFuseballArrival(
                            level, 8, 1))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveManeuver);
        Assert.DoesNotContain(8, policy.ActiveManeuver.Route);
        Assert.True(policy.FuseballRimBlockCount > 0);
    }

    [Fact]
    public void StationaryBlasterEvadesPossibleNextUpdateFuseballArrival()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            PlayerLane = 4,
            Tankers = Array.Empty<AdaptiveOffensiveTanker>(),
            Flippers = Array.Empty<AdaptiveOffensiveFlipper>(),
            Spikers = Array.Empty<AdaptiveOffensiveSpiker>(),
            Pulsars = Array.Empty<AdaptiveOffensivePulsar>(),
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    2, 4, Level.Depth, 1,
                    FuseballState.Lateral, 10,
                    EarliestRimCollisionTicks:
                        EarliestFuseballArrival(level, 4, 1))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.NotEqual(0, input.MouseDeltaX);
        Assert.Equal(1, policy.DefensiveMoveCount);
    }

    [Fact]
    public void LaterFuseballArrivalRestoresSafeRouteAccess()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 10, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ]),
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    2, 8, 390, 0,
                    FuseballState.Climbing, 3.3f,
                    EarliestRimCollisionTicks:
                        EarliestFuseballArrival(level, 8, 22))
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveManeuver);
        Assert.Contains(8, policy.ActiveManeuver.Route);
        Assert.Equal(0, policy.FuseballRimBlockCount);
    }

    [Fact]
    public void OpenTubeDoesNotInventPassageAroundRimFuseball()
    {
        TempestGame game = new(
            startingProductionLevel: 8,
            random: new Random(4225));
        game.Player.ResetPosition(0, 0.5f);
        AdaptiveOffensiveSnapshot snapshot =
            CreateSnapshot(game, 0, 2) with
            {
                Fuseballs = Array.AsReadOnly(
                [
                    new AdaptiveOffensiveFuseball(
                        2, 1, Level.Depth, 4, FuseballState.Lateral, 3.3f,
                        ConstantFuseballTrajectory(
                            1, Level.Depth, 4, FuseballState.Lateral))
                ])
            };

        AdaptiveOffensivePlayerPolicy policy = new();
        policy.GetInput(
            snapshot, game.CurrentLevel);

        Assert.Null(policy.ActiveManeuver);
    }

    [Fact]
    public void RimFuseballLaneBecomesAvailableAfterSafeRetreat()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 8, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ]),
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    2, 8, 380, 4, FuseballState.Descending, 3.3f,
                    ConstantFuseballTrajectory(
                        8, 380, 4, FuseballState.Descending))
            ])
        };

        PlayerInput input =
            new AdaptiveOffensivePlayerPolicy().GetInput(snapshot, level);

        Assert.NotEqual(0, input.MouseDeltaX);
    }

    [Fact]
    public void RetreatingFuseballRemainsAnOpportunityWithoutHighestPriority()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 7, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ]),
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    2, 7, 250, 4, FuseballState.Descending, 3.3f,
                    ConstantFuseballTrajectory(
                        7, 250, 4, FuseballState.Descending))
            ])
        };

        IReadOnlyList<AdaptiveOffensiveTarget> ranked =
            new AdaptiveOffensivePlayerPolicy().RankTargets(snapshot, level);

        Assert.Equal(AdaptiveOffensiveTargetKind.Tanker, ranked[0].Kind);
        Assert.Contains(ranked,
            target => target.Kind ==
                AdaptiveOffensiveTargetKind.Fuseball &&
                target.Vulnerable);
    }

    [Fact]
    public void OnlyAscendingSpikersAreOffensiveTargets()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    1, 7, 250, SpikerState.Building, 2),
                new AdaptiveOffensiveSpiker(
                    2, 8, 300, SpikerState.Retreating, 2)
            ])
        };

        AdaptiveOffensiveTarget target =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level));

        Assert.Equal(AdaptiveOffensiveTargetKind.Spiker, target.Kind);
        Assert.Equal(1, target.Identity);
    }

    [Fact]
    public void ExistingSpikerPursuitEndsWhenItBeginsRetreating()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    1, 7, 250, SpikerState.Building, 2)
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);
        Assert.NotNull(policy.ActiveManeuver);

        policy.GetInput(snapshot with
        {
            Tick = 1,
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    1, 7, 248, SpikerState.Retreating, 2)
            ])
        }, level);

        Assert.Null(policy.ActiveManeuver);
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(1, 3)]
    [InlineData(2, 4)]
    public void SpikerShotPlanIncludesEachObstructionAndPossibleEnemyFire(
        int obstructionCount, int expectedShots)
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    1, 7, 250, SpikerState.Building, 2,
                    FiringEligible: true)
            ]),
            EnemyBullets = Array.AsReadOnly(
                Enumerable.Range(0, obstructionCount)
                    .Select(index =>
                        new AdaptiveOffensiveEnemyBullet(
                            7, 340 + index * 10, 3))
                    .ToArray())
        };

        AdaptiveOffensiveTarget target =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level));

        Assert.Equal(expectedShots, target.PlannedShots);
    }

    [Fact]
    public void SpikerShotPlanPredictsRegrowingSpikeInterceptions()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    1, 7, 250, SpikerState.Building, 2,
                    FiringEligible: true, CollisionOrder: 1)
            ]),
            Spikes = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpike(
                    7, 246, CollisionOrder: 0)
            ])
        };

        AdaptiveOffensiveTarget target =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level));

        Assert.Equal(4, target.PlannedShots);
        Assert.True(target.PredictedSpikeHits > 0);
        Assert.Equal(0, target.PredictedProjectileHits);
        Assert.Equal(1, target.AdditionalSpikerFireAllowance);
    }

    [Fact]
    public void AscendingSpikerCommitmentSurvivesOrdinaryTargetChanges()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    1, 7, 250, SpikerState.Building, 2,
                    FiringEligible: true)
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        Assert.True(policy.GetInput(snapshot, level).Fire);
        PlayerInput continued = policy.GetInput(snapshot with
        {
            Tick = 1,
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    1, 7, 252, SpikerState.Building, 2,
                    FiringEligible: false)
            ]),
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    2, 7, 7, 390, FlipperState.Climbing,
                    IsTankerCargo: false, ClimbSpeed: 2)
            ])
        }, level);

        Assert.True(continued.Fire);
        Assert.Equal(0, policy.TargetSwitchCount);
        Assert.Equal(1, policy.SpikerAttackCommitCount);
        Assert.Equal(2, policy.SpikerAttackShotCount);
        Assert.Equal(1, policy.SpikerAttackPlanCompletionCount);
        Assert.Null(policy.ActiveManeuver);
        Assert.Equal(0, policy.SpikerAttackAbandonmentCount);
    }

    [Fact]
    public void SpikerCommitmentWaitsForReloadAndAccountsForExistingShots()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            PlayerShots = Array.AsReadOnly(
            [
                new AdaptiveOffensivePlayerShot(7, 360)
            ]),
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    1, 7, 250, SpikerState.Building, 2,
                    FiringEligible: false)
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        Assert.False(policy.GetInput(
            snapshot with { PlayerShotAvailable = false }, level).Fire);
        Assert.Equal(1, policy.ActiveManeuver?.CommittedShots);
        Assert.True(policy.GetInput(
            snapshot with { PlayerShotAvailable = true }, level).Fire);
        Assert.Null(policy.ActiveManeuver);
        Assert.Equal(1, policy.SpikerAttackPlanCompletionCount);
        Assert.Equal(0, policy.SpikerAttackAbandonmentCount);
    }

    [Fact]
    public void CompletedSpikerPlanReleasesCommitmentBeforeImpact()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpiker(
                    1, 7, 250, SpikerState.Building, 2.5f,
                    FiringEligible: true)
            ])
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        Assert.True(policy.GetInput(snapshot, level).Fire);
        Assert.NotNull(policy.ActiveManeuver);
        Assert.True(policy.GetInput(
            snapshot with { Tick = 1 }, level).Fire);
        Assert.Null(policy.ActiveManeuver);

        policy.GetInput(snapshot with
        {
            Tick = 2,
            PlayerShots = Array.AsReadOnly(
            [
                new AdaptiveOffensivePlayerShot(7, 388),
                new AdaptiveOffensivePlayerShot(7, 394)
            ]),
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    2, 8, 8, 250, FlipperState.Climbing,
                    IsTankerCargo: false, ClimbSpeed: 2)
            ])
        }, level);

        Assert.Equal(AdaptiveOffensiveTargetKind.Flipper,
            policy.ActiveManeuver?.TargetKind);
        Assert.Equal(1, policy.SpikerAttackPlanCompletionCount);
    }

    [Fact]
    public void PulsarRouteUsesSafePulseInterval()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Pulsars = Array.AsReadOnly(
            [
                CreatePulsar(1, 8, 250, PulsarState.Climbing)
            ]),
            PulsePhase = 0,
            PulsarCycleUpdates = 120,
            PulsarSafeUpdates = 104,
            Pulsing = false
        };

        AdaptiveOffensivePlayerPolicy policy = new();
        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveManeuver);
        Assert.NotEqual(0, input.MouseDeltaX);
        Assert.Equal(8, policy.ActiveManeuver.Route[0]);
        Assert.False(input.ZapPressed);
    }

    [Fact]
    public void PulsarRouteRejectsMovementThatOverlapsDestructivePulse()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            PlayerShots = Array.AsReadOnly(
            [
                new AdaptiveOffensivePlayerShot(8, 390)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    2, 10, 250, TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed, true, null)
            ]),
            Pulsars = Array.AsReadOnly(
            [
                CreatePulsar(1, 8, 250, PulsarState.Climbing)
            ]),
            PulsePhase = 103,
            PulsarCycleUpdates = 120,
            PulsarSafeUpdates = 104,
            Pulsing = false
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        policy.GetInput(snapshot, level);

        Assert.NotNull(policy.ActiveManeuver);
        Assert.DoesNotContain(8, policy.ActiveManeuver.Route);
    }

    [Fact]
    public void PulsarAttackPlansSafeFireAndRetreatManeuver()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Pulsars = Array.AsReadOnly(
            [
                CreatePulsar(1, 7, 250, PulsarState.Climbing)
            ]),
            PulsePhase = 90,
            PulsarCycleUpdates = 120,
            PulsarSafeUpdates = 104,
            Pulsing = false
        };
        AdaptiveOffensivePlayerPolicy policy = new();

        PlayerInput input = policy.GetInput(snapshot, level);

        Assert.True(input.Fire);
        Assert.False(input.ZapPressed);
        Assert.NotNull(policy.ActiveManeuver);
        Assert.Equal(AdaptiveOffensiveTargetKind.Pulsar,
            policy.ActiveManeuver.TargetKind);
        Assert.NotEmpty(policy.ActiveManeuver.ExitRoute);
    }

    [Fact]
    public void PulsarAttackIsAbandonedBeforeUnsafeNextPulseTick()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        AdaptiveOffensivePulsar pulsar =
            CreatePulsar(1, 7, 250, PulsarState.Climbing);
        snapshot = snapshot with
        {
            Pulsars = Array.AsReadOnly([pulsar]),
            PulsePhase = 0,
            PulsarCycleUpdates = 120,
            PulsarSafeUpdates = 104,
            Pulsing = false
        };
        AdaptiveOffensivePlayerPolicy policy = new();
        policy.GetInput(snapshot, level);

        PlayerInput escape = policy.GetInput(snapshot with
        {
            Tick = 1,
            PulsePhase = 103,
            PlayerShotAvailable = false
        }, level);

        Assert.NotEqual(0, escape.MouseDeltaX);
        Assert.False(escape.ZapPressed);
        Assert.Null(policy.ActiveManeuver);
        Assert.Equal(1, policy.PulsarHazardAvoidanceCount);
    }

    [Fact]
    public void PulsarInterceptionUsesPredictedLaneChange()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        PulsarForecast[] trajectory =
            Enumerable.Range(
                0, AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1)
            .Select(tick => new PulsarForecast(
                tick < 3 ? 7 : 8,
                250 + tick,
                PulsarState.Climbing,
                0, 0))
            .ToArray();
        snapshot = snapshot with
        {
            Pulsars = Array.AsReadOnly(
            [
                new AdaptiveOffensivePulsar(
                    1, 7, 250, PulsarState.Climbing,
                    0, 0, 1, trajectory)
            ]),
            PulsePhase = 0,
            PulsarCycleUpdates = 120,
            PulsarSafeUpdates = 104
        };

        AdaptiveOffensiveTarget target =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level));

        Assert.Equal(8, target.AimLane);
        Assert.True(target.InterceptionTicks > target.MovementTicks);
    }

    [Fact]
    public void PulsarShotPlanClearsObstructionsWithoutPulsarFireAllowance()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            Pulsars = Array.AsReadOnly(
            [
                CreatePulsar(1, 7, 250, PulsarState.Climbing)
            ]),
            PulsePhase = 0,
            PulsarCycleUpdates = 120,
            PulsarSafeUpdates = 104
        };

        AdaptiveOffensiveTarget unobstructed =
            Assert.Single(new AdaptiveOffensivePlayerPolicy()
                .RankTargets(snapshot, level));
        AdaptiveOffensiveTarget obstructed = Assert.Single(
            new AdaptiveOffensivePlayerPolicy().RankTargets(
                snapshot with
                {
                    EnemyBullets = Array.AsReadOnly(
                    [
                        new AdaptiveOffensiveEnemyBullet(7, 340, 3)
                    ])
                }, level));

        Assert.Equal(1, unobstructed.PlannedShots);
        Assert.Equal(2, obstructed.PlannedShots);
    }

    [Fact]
    public void OrdinaryTerminalProgressionRemainsUnboundedByDefault()
    {
        TempestGame game = new(
            startingProductionLevel: 1,
            random: new Random(4225));

        Assert.Null(game.TerminalDisplayedLevel);
        Assert.True(game.NaturalProgressionEnabled);
    }

    private static AdaptiveOffensivePulsar CreatePulsar(
        int identity, int lane, float height, PulsarState state) =>
        new(
            identity, lane, height, state, 0, 0, 1,
            ConstantPulsarTrajectory(lane, height, state));

    private static IReadOnlyList<PulsarForecast> ConstantPulsarTrajectory(
        int lane, float height, PulsarState state) =>
        Enumerable.Range(
            0, AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1)
            .Select(_ => new PulsarForecast(
                lane, height, state, 0, 0))
            .ToArray();

    private static IReadOnlyList<FuseballForecast> ConstantFuseballTrajectory(
        int lane, float height, int w, FuseballState state) =>
        Enumerable.Range(
            0, AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1)
            .Select(_ => new FuseballForecast(
                lane, height, w, state))
            .ToArray();

    private static IReadOnlyList<int> EarliestFuseballArrival(
        Level level, int lane, int tick)
    {
        int[] arrivals = Enumerable.Repeat(
            AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1,
            level.PlayableLaneCount).ToArray();
        arrivals[lane] = tick;
        return arrivals;
    }

    private static VisibleAdaptivePlayerController RunVisibleController(
        int seed, int startingLevel = 1, int maximumTicks = int.MaxValue)
    {
        VisibleAdaptivePlayerController controller =
            new(seed, SilentAudioEvents.Instance, startingLevel: startingLevel,
                boundedCampaign: true);
        int effectiveLimit = Math.Min(
            maximumTicks, controller.MaximumTicksForRun);
        while (controller.IsActive &&
               controller.Ticks < effectiveLimit)
            controller.Step();
        return controller;
    }

    private static void CompleteCurrentLevel(
        VisibleAdaptivePlayerController controller)
    {
        PrepareCurrentLevelExit(controller.Game);
        for (int tick = 0; tick < 3 && controller.IsActive; tick++)
            controller.Step();
    }

    private static void CompleteCurrentLevel(TempestGame game)
    {
        PrepareCurrentLevelExit(game);
        for (int tick = 0; tick < 3 &&
             game.CurrentLevel.State != LevelState.Approach &&
             game.CurrentLevel.State != LevelState.Complete; tick++)
            game.RunOneStep(default, false);
    }

    private static void PrepareCurrentLevelExit(TempestGame game)
    {
        foreach (Spike spike in game.CurrentLevel.Spikes.ToArray())
            game.CurrentLevel.RemoveSpike(spike);
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
    }

    private static List<T> GetPrivateList<T>(TempestGame game, string fieldName) =>
        typeof(TempestGame).GetField(
            fieldName,
            BindingFlags.Instance | BindingFlags.NonPublic)!
            .GetValue(game) as List<T> ??
        throw new InvalidOperationException(
            $"The TempestGame {fieldName} list was not found.");

    private static AdaptiveOffensiveSnapshot CreateSnapshot(
        TempestGame game,
        int tick,
        int targetLane)
    {
        return AdaptiveOffensiveSnapshot.Capture(game, tick) with
        {
            State = LevelState.Playing,
            PlayerLane = game.Player.EdgeIndex,
            PlayerLanePosition = game.Player.EdgePosition,
            PlayerDepth = Level.Depth,
            Lives = game.Player.Lives,
            SuperZapperChargesRemaining = 2,
            PlayerShotAvailable = true,
            PlayerShots = Array.Empty<AdaptiveOffensivePlayerShot>(),
            Flippers = Array.Empty<AdaptiveOffensiveFlipper>(),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    90_000 + targetLane,
                    targetLane,
                    250,
                    TankerState.Climbing,
                    Tanker.DevelopmentClimbSpeed,
                    IsVulnerable: true,
                    ProtectingSpikeHeight: null)
            ]),
            Fuseballs = Array.Empty<AdaptiveOffensiveFuseball>(),
            Spikers = Array.Empty<AdaptiveOffensiveSpiker>(),
            Spikes = Array.Empty<AdaptiveOffensiveSpike>(),
            EnemyBullets = Array.Empty<AdaptiveOffensiveEnemyBullet>()
        };
    }

    private static string FormatFlippers(
        AdaptiveOffensiveSnapshot snapshot) =>
        string.Join(",", snapshot.Flippers.Select(flipper =>
            $"{flipper.Lane}>{flipper.DestinationLane}@{flipper.Height:0}:" +
            flipper.State));

    private static string FormatBullets(
        AdaptiveOffensiveSnapshot snapshot) =>
        string.Join(",", snapshot.EnemyBullets.Select(bullet =>
            $"{bullet.Lane}@{bullet.Height:0}"));

    private static string FormatSpikes(
        AdaptiveOffensiveSnapshot snapshot) =>
        string.Join(",", snapshot.Spikes.Select(spike =>
            $"{spike.Lane}@{spike.Height:0}"));

    private static IReadOnlyList<FlipperForecast> FlipperTrajectory(
        int lane,
        int destinationLane,
        int completionTick = 2,
        float initialHeight = 394,
        float climbSpeed = 2)
    {
        return Enumerable.Range(
                0, AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1)
            .Select(tick => new FlipperForecast(
                lane == destinationLane || tick >= completionTick
                    ? destinationLane
                    : lane,
                destinationLane,
                lane == destinationLane
                    ? Level.Depth
                    : MathF.Min(
                        Level.Depth,
                        initialHeight + tick * climbSpeed),
                tick < completionTick && lane != destinationLane
                    ? FlipperState.Flipping
                    : FlipperState.Climbing))
            .ToArray();
    }

    private static IReadOnlyList<FlipperForecast>
        ClimbingRimArrivalTrajectory(int lane, int arrivalTick) =>
        Enumerable.Range(
                0, AdaptiveOffensiveSnapshot.PredictionHorizonUpdates + 1)
            .Select(tick => new FlipperForecast(
                lane,
                lane,
                tick >= arrivalTick ? Level.Depth : Level.Depth - 6,
                FlipperState.Climbing))
            .ToArray();

    private static Flipper CreateOpenRimCargoPivot(
        TempestGame game, int sourceLane, int destinationLane)
        => Flipper.CreateTankerCargo(
            game.CurrentLevel,
            new TankerCargoSpawn(
                sourceLane, destinationLane,
                destinationLane > sourceLane ? -1 : 1,
                Level.Depth),
            cargoUnitId: 900_000);

    private static AdaptiveOffensiveSnapshot AddActualFlipper(
        AdaptiveOffensiveSnapshot snapshot,
        TempestGame game,
        Flipper flipper,
        int identity) =>
        snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    identity,
                    flipper.EdgeIndex,
                    flipper.DestinationEdge,
                    flipper.Height,
                    flipper.State,
                    flipper.IsTankerCargo,
                    game.CurrentLevel.Configuration.Flipper.ClimbSpeed,
                    flipper.PredictTrajectory(
                        game.CurrentLevel,
                        game.Player.EdgeIndex,
                        AdaptiveOffensiveSnapshot.PredictionHorizonUpdates))
            ])
        };

    private static IReadOnlyList<AdaptiveOffensiveFlipper>
        MultipleZapperTargets() =>
        Array.AsReadOnly(
        [
            new AdaptiveOffensiveFlipper(
                1, 7, 7, 200, FlipperState.Climbing,
                false, 2),
            new AdaptiveOffensiveFlipper(
                2, 8, 8, 220, FlipperState.Climbing,
                false, 2),
            new AdaptiveOffensiveFlipper(
                3, 9, 9, 240, FlipperState.Climbing,
                false, 2)
        ]);

    private static AdaptiveOffensiveSnapshot CreateExitSnapshot(
        AdaptiveOffensiveSnapshot snapshot,
        LevelState state,
        IReadOnlyList<AdaptiveOffensiveSpike> spikes,
        int preparationTicks = 0) =>
        snapshot with
        {
            State = state,
            PlayerDepth = Level.Depth,
            PlayerLanePosition = 0.5f,
            Spikes = Array.AsReadOnly(spikes.ToArray()),
            PlayerShots = Array.Empty<AdaptiveOffensivePlayerShot>(),
            PlayerShotAvailable = true,
            PlayerShotReloadTicksRemaining = 0,
            PlayerShotCapacityAvailable = true,
            PlayerShotLimit = TempestGame.MaximumShots,
            ExitPreparationTicksRemaining = preparationTicks,
            ExitZoomZOffset = 5
        };

    private static AdaptiveOffensiveSnapshot CreateAllLaneRimFuseballThreat(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        int arrivalTick,
        int zapperDelay)
    {
        int[] arrivals =
            Enumerable.Repeat(arrivalTick, level.PlayableLaneCount)
                .ToArray();
        return snapshot with
        {
            EnemyBullets = Array.Empty<AdaptiveOffensiveEnemyBullet>(),
            Flippers = Array.Empty<AdaptiveOffensiveFlipper>(),
            Tankers = Array.Empty<AdaptiveOffensiveTanker>(),
            Spikers = Array.Empty<AdaptiveOffensiveSpiker>(),
            Pulsars = Array.Empty<AdaptiveOffensivePulsar>(),
            Spikes = Array.Empty<AdaptiveOffensiveSpike>(),
            PlayerShots = Array.Empty<AdaptiveOffensivePlayerShot>(),
            Fuseballs = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFuseball(
                    1, snapshot.PlayerLane, 0, 4,
                    FuseballState.Lateral, 0,
                    ConstantFuseballTrajectory(
                        snapshot.PlayerLane, 0, 4,
                        FuseballState.Lateral),
                    arrivals,
                    zapperDelay)
            ])
        };
    }

    private static void RunExitSimulation(
        TempestGame game,
        AdaptiveOffensivePlayerPolicy policy,
        int maximumTicks)
    {
        for (int tick = 0;
             tick < maximumTicks && game.IsExiting;
             tick++)
        {
            AdaptiveOffensiveSnapshot snapshot =
                AdaptiveOffensiveSnapshot.Capture(game, tick);
            game.RunOneStep(
                policy.GetInput(snapshot, game.CurrentLevel),
                restartPressed: false);
        }
    }

    private static void ApplyPlayerMovement(
        TempestGame game, PlayerInput input)
    {
        float movement =
            input.MouseDeltaX *
            TempestGame.TestPlayerSpinnerSensitivity *
            game.CurrentLevel.ClockwiseLaneIndexDelta;
        game.Player.MoveAlongTube(movement, game.CurrentLevel);
    }

    private static int ResultingPlayerLane(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        PlayerInput input)
    {
        Player player = new();
        player.ResetPosition(
            snapshot.PlayerLane, snapshot.PlayerLanePosition);
        player.MoveAlongTube(
            input.MouseDeltaX *
            TempestGame.TestPlayerSpinnerSensitivity *
            level.ClockwiseLaneIndexDelta,
            level);
        return player.EdgeIndex;
    }

    private static void AssertLegalAdjacentMovement(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        PlayerInput input)
    {
        int resultingLane = ResultingPlayerLane(snapshot, level, input);
        Assert.True(
            IsAdjacentLane(level, snapshot.PlayerLane, resultingLane),
            $"Expected legal adjacent movement from lane " +
            $"{snapshot.PlayerLane}, but the input selected lane " +
            $"{resultingLane}.");
    }

    private static void AssertLegalAdjacentMovementOrHold(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        PlayerInput input)
    {
        int resultingLane = ResultingPlayerLane(snapshot, level, input);
        Assert.True(
            resultingLane == snapshot.PlayerLane ||
            IsAdjacentLane(level, snapshot.PlayerLane, resultingLane),
            $"Expected a hold or legal adjacent movement from lane " +
            $"{snapshot.PlayerLane}, but the input selected lane " +
            $"{resultingLane}.");
    }

    private static bool IsAdjacentLane(Level level, int from, int to) =>
        level.TryGetAdjacentLane(from, -1, out int previous) &&
            previous == to ||
        level.TryGetAdjacentLane(from, 1, out int next) &&
            next == to;

    private static (AdaptiveOffensiveSnapshot Snapshot, Level Level)
        CreateRimFinalStepManeuver()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) =
            CreateSnapshot(startingProductionLevel: 92, playerLane: 11);
        return (snapshot with
        {
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 8, 9, Level.Depth,
                    FlipperState.Flipping, true, 0,
                    FlipperTrajectory(
                        8, 9, completionTick: 8,
                        initialHeight: Level.Depth, climbSpeed: 0))
            ])
        }, level);
    }

    private static AdaptiveOffensiveSnapshot CreateCompletingRimPivotSnapshot(
        AdaptiveOffensiveSnapshot initial) =>
        initial with
        {
            Tick = 1,
            PlayerLane = 10,
            PlayerLanePosition = 0,
            PlayerShotAvailable = false,
            PlayerShotReloadTicksRemaining = 1,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveFlipper(
                    1, 10, 9, Level.Depth,
                    FlipperState.Flipping, true, 0,
                    FlipperTrajectory(
                        10, 9, completionTick: 1,
                        initialHeight: Level.Depth, climbSpeed: 0))
            ])
        };

    private static VisibleAdaptivePlayerController CreateHeadlessController(
        int seed) =>
        new(
            seed,
            SilentAudioEvents.Instance,
            boundedCampaign: true,
            startingLives: 3);

    private static void StepThroughTick(
        VisibleAdaptivePlayerController controller,
        int targetTick)
    {
        while (controller.Ticks <= targetTick && controller.IsActive)
            controller.Step();
        Assert.Equal(
            targetTick,
            controller.LastSnapshot?.Tick);
    }

    private static (AdaptiveOffensiveSnapshot Snapshot, Level Level)
        CreateSnapshot(int startingProductionLevel, int playerLane)
    {
        TempestGame game = new(
            startingProductionLevel: startingProductionLevel,
            random: new Random(4225));
        return (AdaptiveOffensiveSnapshot.Capture(game, 0) with
        {
            PlayerLane = playerLane,
            PlayerLanePosition = 0.5f,
            PlayerDepth = Level.Depth,
            State = LevelState.Playing,
            PlayerShotAvailable = true,
            PlayerShots = Array.Empty<AdaptiveOffensivePlayerShot>(),
            Flippers = Array.Empty<AdaptiveOffensiveFlipper>(),
            Tankers = Array.Empty<AdaptiveOffensiveTanker>(),
            Fuseballs = Array.Empty<AdaptiveOffensiveFuseball>(),
            Spikers = Array.Empty<AdaptiveOffensiveSpiker>(),
            Spikes = Array.Empty<AdaptiveOffensiveSpike>(),
            EnemyBullets = Array.Empty<AdaptiveOffensiveEnemyBullet>()
        }, game.CurrentLevel);
    }

    private static (AdaptiveOffensiveSnapshot Snapshot, Level Level)
        CreateSnapshot()
    {
        TempestGame game = new(
            startingProductionLevel: 1,
            random: new Random(4225));
        return (AdaptiveOffensiveSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerLanePosition = 0.5f,
            PlayerDepth = Level.Depth,
            State = LevelState.Playing,
            PlayerShotAvailable = true,
            PlayerShots = Array.Empty<AdaptiveOffensivePlayerShot>(),
            Flippers = Array.Empty<AdaptiveOffensiveFlipper>(),
            Tankers = Array.Empty<AdaptiveOffensiveTanker>(),
            Fuseballs = Array.Empty<AdaptiveOffensiveFuseball>(),
            Spikers = Array.Empty<AdaptiveOffensiveSpiker>(),
            Spikes = Array.Empty<AdaptiveOffensiveSpike>(),
            EnemyBullets = Array.Empty<AdaptiveOffensiveEnemyBullet>()
        }, game.CurrentLevel);
    }
}
