using System.Reflection;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Systems;
using Xunit;
using Xunit.Abstractions;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class VisibleAdaptiveLevelReconstructionTests(ITestOutputHelper output)
{
    [Fact]
    public void CliAcceptsNaturalCampaignReconstructionOptions()
    {
        string[] arguments =
        [
            "--visible-test-player",
            "--level", "12",
            "--reproduce-level", "83",
            "--test-player-seed", "1235",
            "--lives", "7"
        ];

        Assert.True(DebugController.TryParseVisibleAdaptiveTestPlayer(
            arguments, out bool enabled, out string? error));
        Assert.True(enabled);
        Assert.Null(error);
        Assert.True(DebugController.TryParseVisibleAdaptiveReconstructionLevel(
            arguments, out int? target, out error));
        Assert.Equal(83, target);
        Assert.Null(error);
        Assert.True(DebugController.TryParseStartingLives(
            arguments, VisibleAdaptivePlayerController.StartingLives,
            out int lives, out _, out error));
        Assert.Equal(7, lives);
        Assert.Null(error);
    }

    [Theory]
    [MemberData(nameof(InvalidReconstructionCommands))]
    public void CliRejectsInvalidReconstructionCommands(
        string[] arguments, string expectedMessage)
    {
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayer(
            arguments, out _, out string? error));
        Assert.Contains(expectedMessage, error);
    }

    [Theory]
    [InlineData(4225, 1, 2)]
    [InlineData(12345, 32, 33)]
    [InlineData(8675309, 98, 99)]
    public void ReconstructionMatchesUninterruptedCampaignEntryAndContinuation(
        int seed, int startingLevel, int targetLevel)
    {
        VisibleAdaptivePlayerController uninterrupted = CreateController(
            seed, startingLevel);
        RunToLevelEntry(uninterrupted, targetLevel);
        VisibleAdaptivePlayerController reconstructed = CreateController(
            seed, startingLevel);
        TempestGame originalGame = reconstructed.Game;
        AdaptiveOffensivePlayerPolicy originalPolicy = reconstructed.Policy;

        VisibleAdaptiveReconstructionResult result =
            new VisibleAdaptiveLevelReconstructor().Run(
                reconstructed,
                targetLevel,
                TimeSpan.FromMinutes(2));

        Assert.True(result.ReachedLevelEntry);
        Assert.Same(reconstructed, result.Controller);
        Assert.Same(originalGame, reconstructed.Game);
        Assert.Same(originalPolicy, reconstructed.Policy);
        AssertControllerEquivalent(uninterrupted, reconstructed);
        Assert.True(result.WallClockElapsed < TimeSpan.FromMinutes(2));
        output.WriteLine(
            $"seed={seed}; startLevel={startingLevel}; targetLevel={targetLevel}; " +
            $"tick={reconstructed.Ticks}; score={reconstructed.Game.Score.Score}; " +
            $"lives={reconstructed.Game.Player.Lives}; elapsed=" +
            $"{result.WallClockElapsed.TotalSeconds:0.###}s");

        int boundaryTick = uninterrupted.Ticks;
        const int continuationTicks = 600;
        for (int tick = 0;
             tick < continuationTicks &&
             uninterrupted.IsActive &&
             reconstructed.IsActive;
             tick++)
        {
            uninterrupted.Step();
            reconstructed.Step();
            Assert.Equal(uninterrupted.LastInput, reconstructed.LastInput);
            Assert.Equal(
                uninterrupted.LastRestartPressed,
                reconstructed.LastRestartPressed);
            AssertControllerEquivalent(uninterrupted, reconstructed);
        }
        Assert.InRange(
            uninterrupted.Ticks - boundaryTick,
            1,
            continuationTicks);
    }

    [Fact]
    public void ReconstructionRetainsDeterministicProductionDeathAfterEntry()
    {
        const int seed = 4225;
        const int targetLevel = 2;
        VisibleAdaptivePlayerController uninterrupted = CreateController(
            seed, 1, captureDeathTelemetry: true);
        VisibleAdaptivePlayerController reconstructed = CreateController(
            seed, 1, captureDeathTelemetry: true);

        RunToLevelEntry(uninterrupted, targetLevel);
        VisibleAdaptiveReconstructionResult result =
            new VisibleAdaptiveLevelReconstructor().Run(
                reconstructed,
                targetLevel,
                TimeSpan.FromMinutes(2));
        Assert.True(result.ReachedLevelEntry);
        while (uninterrupted.Game.State == LevelState.Approach ||
               reconstructed.Game.State == LevelState.Approach)
        {
            uninterrupted.Step();
            reconstructed.Step();
            AssertControllerEquivalent(uninterrupted, reconstructed);
        }
        Assert.Equal(LevelState.Playing, uninterrupted.Game.State);
        InjectLethalProjectileInEveryLane(uninterrupted.Game);
        InjectLethalProjectileInEveryLane(reconstructed.Game);

        uninterrupted.Game.RunOneStep();
        reconstructed.Game.RunOneStep();

        PlayerDeathCauseDiagnostic expected =
            Assert.IsType<PlayerDeathCauseDiagnostic>(
                uninterrupted.Game.LastPlayerDeathCause);
        PlayerDeathCauseDiagnostic actual =
            Assert.IsType<PlayerDeathCauseDiagnostic>(
                reconstructed.Game.LastPlayerDeathCause);
        Assert.Equal(PlayerDeathCauseKind.EnemyProjectile,
            expected.Cause);
        Assert.Equal(LevelState.PlayerDying, uninterrupted.Game.State);
        Assert.Equal(LevelState.PlayerDying, reconstructed.Game.State);
        Assert.Equal(expected, actual);
    }

    [Fact]
    [Trait("Category", "AdaptiveReconstructionFullCampaign")]
    public void FullCampaignReconstructionReachesHighLevelEntryExactly()
    {
        const int seed = 1;
        const int targetLevel = 83;
        VisibleAdaptivePlayerController uninterrupted =
            CreateController(seed, 1);
        VisibleAdaptivePlayerController reconstructed =
            CreateController(seed, 1);

        RunToLevelEntry(uninterrupted, targetLevel);
        VisibleAdaptiveReconstructionResult result =
            new VisibleAdaptiveLevelReconstructor().Run(
                reconstructed,
                targetLevel,
                TimeSpan.FromMinutes(5));
        Assert.True(result.ReachedLevelEntry);
        AssertControllerEquivalent(uninterrupted, reconstructed);
        int entryTick = reconstructed.Ticks;
        int entryScore = reconstructed.Game.Score.Score;
        int entryLives = reconstructed.Game.Player.Lives;
        for (int tick = 0; tick < 120 && uninterrupted.IsActive &&
             reconstructed.IsActive; tick++)
        {
            uninterrupted.Step();
            reconstructed.Step();
            Assert.Equal(uninterrupted.LastInput, reconstructed.LastInput);
            AssertControllerEquivalent(uninterrupted, reconstructed);
        }
        output.WriteLine(
            $"FULL seed={seed}; startLevel=1; targetLevel={targetLevel}; " +
            $"tick={entryTick}; score={entryScore}; lives={entryLives}; elapsed=" +
            $"{result.WallClockElapsed.TotalSeconds:0.###}s");
    }

    [Fact]
    public void ReconstructionHonorsCancellationAndWallClockBounds()
    {
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        VisibleAdaptivePlayerController cancelledController =
            CreateController(4225, 1);
        VisibleAdaptiveReconstructionResult cancelled =
            new VisibleAdaptiveLevelReconstructor().Run(
                cancelledController,
                2,
                cancellationToken: cancellation.Token);

        Assert.Equal(
            VisibleAdaptiveReconstructionOutcome.Interrupted,
            cancelled.Outcome);
        Assert.Equal(0, cancelledController.Ticks);

        VisibleAdaptivePlayerController timedController =
            CreateController(4225, 1);
        VisibleAdaptiveReconstructionResult timed =
            new VisibleAdaptiveLevelReconstructor().Run(
                timedController, 2, TimeSpan.FromTicks(1));

        Assert.Equal(
            VisibleAdaptiveReconstructionOutcome.WallClockTimeout,
            timed.Outcome);
        Assert.Equal(0, timedController.Ticks);
    }

    [Fact]
    public void AudioHandoffPreparesCurrentAudioWithoutHistoricalPlayback()
    {
        VisibleAdaptivePlayerController controller =
            CreateController(4225, 17);
        VisibleAdaptiveReconstructionResult result =
            new VisibleAdaptiveLevelReconstructor().Run(
                controller, 18, TimeSpan.FromMinutes(2));
        Assert.True(result.ReachedLevelEntry);
        RecordingAudioEvents audio = new();

        controller.SetAudioEvents(audio);

        Assert.Empty(audio.PlayedEvents);
        Assert.True(
            audio.ConfigurationCount > 0,
            "The visible sink must receive the current level's audio preparation.");
    }

    public static IEnumerable<object[]> InvalidReconstructionCommands()
    {
        yield return
        [
            new[] { "--reproduce-level", "10" },
            "requires --visible-test-player"
        ];
        yield return
        [
            new[]
            {
                "--visible-test-player",
                "--reproduce-level=2"
            },
            "requires a separate value argument"
        ];
        yield return
        [
            new[]
            {
                "--visible-test-player",
                "--level", "12",
                "--reproduce-level", "12"
            },
            "must follow"
        ];
        yield return
        [
            new[]
            {
                "--visible-test-player",
                "--reproduce-level", "100"
            },
            "implemented production campaign level"
        ];
        yield return
        [
            new[]
            {
                "--visible-test-player",
                "--reproduce-level", "2",
                "--record-gameplay", "adaptive.json"
            },
            "cannot be combined with --record-gameplay"
        ];
    }

    private static VisibleAdaptivePlayerController CreateController(
        int seed, int startingLevel, bool captureDeathTelemetry = false) =>
        new(
            seed,
            SilentAudioEvents.Instance,
            startingLevel,
            captureDeathTelemetry: captureDeathTelemetry,
            boundedCampaign: true,
            startingLives: VisibleAdaptivePlayerController.StartingLives);

    private static void RunToLevelEntry(
        VisibleAdaptivePlayerController controller, int targetLevel)
    {
        while (controller.IsActive &&
               controller.Game.CurrentLevel.Configuration.DisplayedLevel <
                   targetLevel)
            controller.Step();
        Assert.Equal(
            targetLevel,
            controller.Game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(LevelState.Approach, controller.Game.State);
    }

    private static void InjectLethalProjectileInEveryLane(TempestGame game)
    {
        for (int lane = 0;
             lane < game.CurrentLevel.PlayableLaneCount;
             lane++)
        {
            Flipper source = new(lane, Level.Depth - 20);
            EnemyBullet projectile = new(lane, Level.Depth - 5);
            typeof(TempestGame).GetMethod(
                    "RecordEnemyFired",
                    BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(game, [source, projectile]);
            List<EnemyBullet> bullets =
                typeof(TempestGame).GetField(
                    "enemyBullets",
                    BindingFlags.Instance | BindingFlags.NonPublic)!
                .GetValue(game) is List<EnemyBullet> foundBullets
                    ? foundBullets
                    : throw new InvalidOperationException(
                        "The TempestGame enemy bullet list was not found.");
            bullets.Add(projectile);
        }
    }

    private static void AssertControllerEquivalent(
        VisibleAdaptivePlayerController expected,
        VisibleAdaptivePlayerController actual)
    {
        Assert.Equal(expected.Ticks, actual.Ticks);
        Assert.Equal(expected.Game.SimulationUpdate, actual.Game.SimulationUpdate);
        Assert.Equal(expected.LevelTicks, actual.LevelTicks);
        Assert.Equal(expected.Outcome, actual.Outcome);
        Assert.Equal(
            expected.Game.CurrentLevel.Configuration,
            actual.Game.CurrentLevel.Configuration);
        Assert.Equal(expected.Game.State, actual.Game.State);
        Assert.Equal(expected.Game.Score.Score, actual.Game.Score.Score);
        Assert.Equal(expected.Game.Player.Lives, actual.Game.Player.Lives);
        Assert.Equal(expected.Game.Player.EdgeIndex, actual.Game.Player.EdgeIndex);
        Assert.Equal(
            expected.Game.Player.EdgePosition,
            actual.Game.Player.EdgePosition);
        Assert.Equal(expected.Game.Player.Depth, actual.Game.Player.Depth);
        Assert.Equal(
            expected.Game.SuperZapperChargesRemaining,
            actual.Game.SuperZapperChargesRemaining);
        Assert.Equal(
            expected.Game.CurrentApproach?.ElapsedTicks,
            actual.Game.CurrentApproach?.ElapsedTicks);
        Assert.Equal(
            expected.Game.CurrentApproach?.LogicalUpdatesElapsed,
            actual.Game.CurrentApproach?.LogicalUpdatesElapsed);
        Assert.Equal(expected.Game.Shots.Count, actual.Game.Shots.Count);
        Assert.Equal(
            expected.Game.EnemyBullets.Count,
            actual.Game.EnemyBullets.Count);
        Assert.Equal(expected.Game.Eggs.Count, actual.Game.Eggs.Count);
        Assert.Equal(expected.Game.Flippers.Count, actual.Game.Flippers.Count);
        Assert.Equal(expected.Game.Tankers.Count, actual.Game.Tankers.Count);
        Assert.Equal(expected.Game.Spikers.Count, actual.Game.Spikers.Count);
        Assert.Equal(expected.Game.Spikes.Count, actual.Game.Spikes.Count);
        Assert.Equal(expected.Game.Fuseballs.Count, actual.Game.Fuseballs.Count);
        Assert.Equal(expected.Game.Pulsars.Count, actual.Game.Pulsars.Count);
        Assert.Equal(
            expected.Game.CurrentLevel.RemainingEnemies,
            actual.Game.CurrentLevel.RemainingEnemies);
        Assert.Equal(
            expected.Game.CurrentLevel.ReserveEggs,
            actual.Game.CurrentLevel.ReserveEggs);
        Assert.Equal(expected.Policy.ProjectileDefenseFireCount,
            actual.Policy.ProjectileDefenseFireCount);
        Assert.Equal(expected.Policy.ObstructionClearFireCount,
            actual.Policy.ObstructionClearFireCount);
        Assert.Equal(expected.Policy.OffensiveFireCount,
            actual.Policy.OffensiveFireCount);
        Assert.Equal(expected.Policy.DefensiveMoveCount,
            actual.Policy.DefensiveMoveCount);
        Assert.Equal(expected.Policy.ProactiveEscapeWindowMoveCount,
            actual.Policy.ProactiveEscapeWindowMoveCount);
        Assert.Equal(expected.Policy.EmergencyZapperCount,
            actual.Policy.EmergencyZapperCount);
        Assert.Equal(expected.Policy.OffensiveZapperCount,
            actual.Policy.OffensiveZapperCount);
        Assert.Equal(expected.Policy.ManeuverReplanCount,
            actual.Policy.ManeuverReplanCount);
        Assert.Equal(expected.Policy.TargetSwitchCount,
            actual.Policy.TargetSwitchCount);
        Assert.Equal(expected.Policy.SelectedTargetKind,
            actual.Policy.SelectedTargetKind);
        AssertManeuverEquivalent(
            expected.Policy.ActiveManeuver,
            actual.Policy.ActiveManeuver);
        if (expected.Policy.ActiveOpenRimDefenseManeuver is null)
            Assert.Null(actual.Policy.ActiveOpenRimDefenseManeuver);
        else
        {
            AdaptiveOpenRimDefenseManeuver expectedOpen =
                expected.Policy.ActiveOpenRimDefenseManeuver;
            AdaptiveOpenRimDefenseManeuver actualOpen =
                Assert.IsType<AdaptiveOpenRimDefenseManeuver>(
                    actual.Policy.ActiveOpenRimDefenseManeuver);
            Assert.Equal(expectedOpen.NextRouteIndex, actualOpen.NextRouteIndex);
            Assert.Equal(expectedOpen.TimedPassage, actualOpen.TimedPassage);
            Assert.Equal(expectedOpen.Route, actualOpen.Route);
        }
        if (expected.Policy.ActiveExitRoutePlan is null)
            Assert.Null(actual.Policy.ActiveExitRoutePlan);
        else
        {
            AdaptiveExitRoutePlan expectedExit =
                expected.Policy.ActiveExitRoutePlan;
            AdaptiveExitRoutePlan actualExit =
                Assert.IsType<AdaptiveExitRoutePlan>(
                    actual.Policy.ActiveExitRoutePlan);
            Assert.Equal(expectedExit.DestinationLane, actualExit.DestinationLane);
            Assert.Equal(
                expectedExit.AdditionalShotsRequired,
                actualExit.AdditionalShotsRequired);
            Assert.Equal(expectedExit.RemainingRoute, actualExit.RemainingRoute);
        }
        Assert.Equal(
            GetPrivatePolicyInt(expected.Policy, "selectedTargetIdentity"),
            GetPrivatePolicyInt(actual.Policy, "selectedTargetIdentity"));
        Assert.Equal(
            GetPrivatePolicyInt(expected.Policy, "completedTankerIdentity"),
            GetPrivatePolicyInt(actual.Policy, "completedTankerIdentity"));
        Assert.Equal(
            GetPrivatePolicyInt(expected.Policy, "completedTankerLane"),
            GetPrivatePolicyInt(actual.Policy, "completedTankerLane"));
        Assert.Equal(
            GetPrivatePolicyInt(expected.Policy, "previousLives"),
            GetPrivatePolicyInt(actual.Policy, "previousLives"));
    }

    private static object? GetPrivatePolicyInt(
        AdaptiveOffensivePlayerPolicy policy, string field) =>
        typeof(AdaptiveOffensivePlayerPolicy).GetField(
            field, BindingFlags.Instance | BindingFlags.NonPublic)?
            .GetValue(policy);

    private static void AssertManeuverEquivalent(
        AdaptiveOffensiveManeuver? expected,
        AdaptiveOffensiveManeuver? actual)
    {
        if (expected is null)
        {
            Assert.Null(actual);
            return;
        }
        AdaptiveOffensiveManeuver actualManeuver =
            Assert.IsType<AdaptiveOffensiveManeuver>(actual);
        Assert.Equal(expected.TargetIdentity, actualManeuver.TargetIdentity);
        Assert.Equal(expected.TargetKind, actualManeuver.TargetKind);
        Assert.Equal(expected.DestinationLane, actualManeuver.DestinationLane);
        Assert.Equal(expected.Route, actualManeuver.Route);
        Assert.Equal(expected.NextRouteIndex, actualManeuver.NextRouteIndex);
        Assert.Equal(expected.PlannedShots, actualManeuver.PlannedShots);
        Assert.Equal(expected.CommittedShots, actualManeuver.CommittedShots);
        Assert.Equal(
            expected.PlannedShotObstructions,
            actualManeuver.PlannedShotObstructions);
        Assert.Equal(expected.StartedTick, actualManeuver.StartedTick);
        Assert.Equal(expected.Stage, actualManeuver.Stage);
        Assert.Equal(expected.ExitRoute, actualManeuver.ExitRoute);
        Assert.Equal(
            expected.NextExitRouteIndex,
            actualManeuver.NextExitRouteIndex);
    }

    private sealed class RecordingAudioEvents : IAudioEvents
    {
        public List<AudioEvent> PlayedEvents { get; } = [];
        public int ConfigurationCount { get; private set; }

        public void Play(AudioEvent audioEvent) =>
            PlayedEvents.Add(audioEvent);

        public void ConfigurePlaybackRate(AudioEvent audioEvent, float rate) =>
            ConfigurationCount++;

        public void ConfigurePulsarPulse(
            double effectiveHazardDurationMilliseconds, float playbackRate) =>
            ConfigurationCount++;

        public void ConfigurePulsarSafePhase(
            double effectiveSafeDurationMilliseconds, float playbackRate) =>
            ConfigurationCount++;
    }
}
