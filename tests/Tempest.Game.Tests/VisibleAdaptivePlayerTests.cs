using System.Reflection;
using Tempest.Game;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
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
        Assert.Equal(20, controller.Game.Player.Lives);
        Assert.False(controller.Game.Invincible);
        Assert.Equal(64, controller.Game.TerminalDisplayedLevel);
        Assert.Equal(VisibleAdaptiveRunOutcome.Running, controller.Outcome);
    }

    [Fact]
    public void DirectLevelSixStartUsesNormalProductionBoundaries()
    {
        VisibleAdaptivePlayerController controller =
            new(4225, SilentAudioEvents.Instance, startingLevel: 6);

        Assert.Equal(6, controller.StartingLevel);
        Assert.Equal(6, controller.Game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(20, controller.Game.Player.Lives);
        Assert.False(controller.Game.Invincible);
        Assert.Equal(64, controller.Game.TerminalDisplayedLevel);
        Assert.True(controller.Game.NaturalProgressionEnabled);
        Assert.Equal(
            VisibleAdaptivePlayerController.MaximumTicksPerLevel * 59,
            controller.MaximumTicksForRun);
    }

    [Fact]
    public void DirectLevelSixtyFourCompletionStopsWithoutInitializingLevelSixtyFive()
    {
        VisibleAdaptivePlayerController controller =
            new(4225, SilentAudioEvents.Instance, startingLevel: 64);
        CompleteCurrentLevel(controller);

        Assert.Equal(
            VisibleAdaptiveRunOutcome.CompletedThroughTerminalLevel,
            controller.Outcome);
        Assert.Equal(64, controller.Game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(LevelState.Complete, controller.Game.State);
        Assert.Equal(64, controller.HighestDisplayedLevelReached);
        Assert.Equal(
            VisibleAdaptivePlayerController.MaximumTicksPerLevel,
            controller.MaximumTicksForRun);
    }

    [Fact]
    public void VisibleModeUsesProductionTransitionFromLevelFortyEightToFortyNine()
    {
        VisibleAdaptivePlayerController controller =
            new(4225, SilentAudioEvents.Instance, startingLevel: 48);

        CompleteCurrentLevel(controller);

        Assert.Equal(VisibleAdaptiveRunOutcome.Running, controller.Outcome);
        Assert.Equal(49, controller.Game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(49, controller.HighestDisplayedLevelReached);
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
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--lives", "20"],
            out _, out error));
        Assert.Contains("20 lives", error);
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--playback-file", "recording.json"],
            out _, out error));
        Assert.Contains("--playback-file", error);
        Assert.True(DebugController.UseVisibleAdaptiveTestPlayer(
            ["--visible-test-player"]));
        Assert.False(DebugController.HasConflictingScenarios(
            ["--visible-test-player", "--level", "2"]));
        Assert.True(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--level", "64"],
            out _, out error));
        Assert.Null(error);
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--level", "65"],
            out _, out error));
        Assert.Contains("through 64", error);
        Assert.False(DebugController.TryParseVisibleAdaptiveTestPlayer(
            ["--visible-test-player", "--start-level", "6"],
            out _, out error));
        Assert.Contains("--start-level", error);
        Assert.True(DebugController.HasConflictingScenarios(
            ["--visible-test-player", "--level2-test"]));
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
    [InlineData("65")]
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
        Assert.Equal(3, target.PlannedShots);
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
    public void SpikeExitChoosesALowHazardLaneThenFiresDuringZoom()
    {
        (AdaptiveOffensiveSnapshot snapshot, Level level) = CreateSnapshot();
        snapshot = snapshot with
        {
            State = LevelState.AvoidSpikes,
            PlayerLane = 7,
            Spikes = Array.AsReadOnly(
            [
                new AdaptiveOffensiveSpike(7, 200),
                new AdaptiveOffensiveSpike(8, 20)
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

    [Theory]
    [InlineData(4225, 1)]
    [InlineData(12345, 17)]
    [InlineData(24680, 33)]
    [InlineData(31415, 40)]
    [InlineData(8675309, 48)]
    [InlineData(1234, 49)]
    [InlineData(2468, 56)]
    [InlineData(98765, 64)]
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
            $"zappers={first.Policy.EmergencyZapperCount}; " +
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
            $"pulsarRetreats={first.Policy.PulsarAttackRetreatCount}");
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
            $"pulsarRetreats={controller.Policy.PulsarAttackRetreatCount}");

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
        Assert.NotNull(captured.PulsarCargoMovement);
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
                new AdaptiveOffensivePlayerShot(10, 257)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveOffensiveTanker(
                    1, 10, 250, TankerState.Climbing, 1.75f,
                    true, null, FiringEligible: false,
                    CargoSpecies: TankerCargoSpecies.Pulsar,
                    CargoReleaseLanes: new[] { 9, 11 },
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
        Assert.Equal(10, policy.ActiveManeuver?.DestinationLane);
        Assert.Empty(policy.ActiveManeuver?.Route ?? []);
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
        Assert.Equal(2, policy.ActiveManeuver?.CommittedShots);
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
        Assert.Equal(2, policy.ActiveManeuver?.CommittedShots);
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

    private static VisibleAdaptivePlayerController RunVisibleController(
        int seed, int startingLevel = 1, int maximumTicks = int.MaxValue)
    {
        VisibleAdaptivePlayerController controller =
            new(seed, SilentAudioEvents.Instance, startingLevel: startingLevel);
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

    private static void ApplyPlayerMovement(
        TempestGame game, PlayerInput input)
    {
        float movement =
            input.MouseDeltaX *
            TempestGame.TestPlayerSpinnerSensitivity *
            game.CurrentLevel.ClockwiseLaneIndexDelta;
        game.Player.MoveAlongTube(movement, game.CurrentLevel);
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
