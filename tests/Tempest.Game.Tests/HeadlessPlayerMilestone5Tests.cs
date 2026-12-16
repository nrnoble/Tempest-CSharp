using System.Globalization;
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
public sealed class HeadlessPlayerMilestone5Tests(ITestOutputHelper output)
{
    [Fact]
    public void ExitLaneRankingPrefersSpikeFreeThenShorterBelowHalfSpikes()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        AdaptiveGameSnapshot snapshot = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            State = LevelState.AvoidSpikes,
            PlayerLane = 7,
            PlayerLanePosition = 0.5f,
            ExitMovementInputEnabled = true,
            ExitPreparationTicksRemaining = 200,
            Spikes = Array.AsReadOnly(
            [
                new AdaptiveSpikeSnapshot(6, 150),
                new AdaptiveSpikeSnapshot(8, 100)
            ])
        };

        IReadOnlyList<CompletionFocusedLevel7Policy.ExitLaneCandidate> ranked =
            CompletionFocusedLevel7Policy.RankExitLanes(
                snapshot,
                game.CurrentLevel);

        Assert.Equal(7, ranked[0].Lane);
        Assert.True(ranked[0].SpikeFree);
        Assert.Equal(8, ranked.First(candidate => candidate.Lane == 8).Lane);
        Assert.Equal(100, ranked.First(candidate => candidate.Lane == 8).SpikeHeight);

        AdaptiveGameSnapshot spikeFree = snapshot with
        {
            Spikes = Array.AsReadOnly(
            [
                new AdaptiveSpikeSnapshot(6, 150)
            ])
        };
        ranked = CompletionFocusedLevel7Policy.RankExitLanes(
            spikeFree,
            game.CurrentLevel);
        Assert.True(ranked[0].SpikeFree);
    }

    [Fact]
    public void ExitLaneRankingUsesDeterministicDistanceTiesAndHalfHeightFallback()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        AdaptiveGameSnapshot snapshot = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            State = LevelState.AvoidSpikes,
            PlayerLane = 7,
            PlayerLanePosition = 0.5f,
            ExitMovementInputEnabled = true,
            ExitPreparationTicksRemaining = 200,
            Spikes = Array.AsReadOnly(
                Enumerable.Range(0, game.CurrentLevel.PlayableLaneCount)
                    .Select(lane => lane switch
                    {
                        6 => new AdaptiveSpikeSnapshot(6, 250),
                        7 => new AdaptiveSpikeSnapshot(7, 350),
                        8 => new AdaptiveSpikeSnapshot(8, 300),
                        _ => new AdaptiveSpikeSnapshot(lane, 400)
                    })
                    .ToArray())
        };

        IReadOnlyList<CompletionFocusedLevel7Policy.ExitLaneCandidate> ranked =
            CompletionFocusedLevel7Policy.RankExitLanes(
                snapshot,
                game.CurrentLevel);

        Assert.Equal(6, ranked[0].Lane);
        Assert.Equal(250, ranked[0].SpikeHeight);

        snapshot = snapshot with
        {
            Spikes = Array.AsReadOnly(
            [
                new AdaptiveSpikeSnapshot(6, 100),
                new AdaptiveSpikeSnapshot(8, 100)
            ]),
            ExitPreparationTicksRemaining = 20
        };
        ranked = CompletionFocusedLevel7Policy.RankExitLanes(
            snapshot,
            game.CurrentLevel);
        Assert.True(ranked[0].SpikeFree);
    }

    [Fact]
    public void ExitCommitmentLocksLaneAndFiresWithoutLaneSwitch()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot preparation = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            State = LevelState.AvoidSpikes,
            PlayerLane = 7,
            PlayerLanePosition = 0.5f,
            ExitMovementInputEnabled = true,
            ExitPreparationTicksRemaining = 200,
            Spikes = Array.AsReadOnly(
            [
                new AdaptiveSpikeSnapshot(6, 100)
            ]),
            PlayerShotAvailable = false
        };
        policy.GetInput(preparation, game.CurrentLevel);

        AdaptiveGameSnapshot descent = preparation with
        {
            State = LevelState.ExitZoom,
            ExitMovementInputEnabled = false,
            ExitPreparationTicksRemaining = 0,
            PlayerShotAvailable = true
        };
        PlayerInput input = policy.GetInput(descent, game.CurrentLevel);

        Assert.True(input.Fire);
        Assert.False(input.Left);
        Assert.False(input.Right);
        Assert.Equal(1, policy.ExitFireRequestCount);
        Assert.Equal(1, policy.ExitDescentTicks);
    }

    [Fact]
    public void ExitRetryReevaluatesAndMoreThanThreeAttemptsIsDiagnostic()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();

        for (int attempt = 1; attempt <= 4; attempt++)
        {
            AdaptiveGameSnapshot exit = AdaptiveGameSnapshot.Capture(game, attempt) with
            {
                State = LevelState.AvoidSpikes,
                PlayerLane = 7,
                Lives = 20,
                ExitMovementInputEnabled = true,
                ExitPreparationTicksRemaining = 150,
                Spikes = Array.AsReadOnly(
                [
                    new AdaptiveSpikeSnapshot(6, attempt * 30),
                    new AdaptiveSpikeSnapshot(8, 100)
                ])
            };
            policy.GetInput(exit, game.CurrentLevel);

            AdaptiveGameSnapshot death = exit with
            {
                State = LevelState.PlayerDying,
                Lives = 19,
                DeathTicks = 30
            };
            policy.GetInput(death, game.CurrentLevel);

            AdaptiveGameSnapshot reconstruction = death with
            {
                State = LevelState.Playing,
                DeathTicks = 0
            };
            policy.GetInput(reconstruction, game.CurrentLevel);
        }

        Assert.Equal(4, policy.ExitAttemptCount);
        Assert.True(policy.MoreThanThreeExitAttempts);
    }

    [Fact]
    public void CredibleSameLaneProjectileRequestsFireAndStopsFiringWhenItClears()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot threat = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerShotAvailable = true,
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveBulletSnapshot(7, 380)
            ])
        };

        PlayerInput defensiveInput = policy.GetInput(threat, game.CurrentLevel);
        Assert.True(defensiveInput.Fire);
        Assert.False(defensiveInput.Left);
        Assert.False(defensiveInput.Right);
        Assert.Equal(1, policy.ProjectileDefenseFireRequestCount);

        AdaptiveGameSnapshot cleared = threat with
        {
            EnemyBullets = Array.Empty<AdaptiveBulletSnapshot>()
        };
        PlayerInput ordinaryInput = policy.GetInput(cleared, game.CurrentLevel);
        Assert.False(ordinaryInput.Fire);
        Assert.False(ordinaryInput.Left);
        Assert.False(ordinaryInput.Right);
        Assert.Equal(1, policy.ProjectileDefenseFireRequestCount);
    }

    [Fact]
    public void DistantAndAdjacentLaneProjectilesDoNotTriggerImmediateDefense()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot distant = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerShotAvailable = true,
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveBulletSnapshot(7, 160)
            ])
        };

        PlayerInput distantInput = policy.GetInput(distant, game.CurrentLevel);
        Assert.False(distantInput.Fire);
        Assert.False(distantInput.Left);
        Assert.False(distantInput.Right);

        AdaptiveGameSnapshot adjacent = distant with
        {
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveBulletSnapshot(6, 390)
            ])
        };
        PlayerInput adjacentInput = policy.GetInput(adjacent, game.CurrentLevel);
        Assert.False(adjacentInput.Fire);
        Assert.False(adjacentInput.Left);
        Assert.False(adjacentInput.Right);
        Assert.Equal(0, policy.ProjectileDefenseFireRequestCount);
    }

    [Fact]
    public void ProjectileEvasionUsesSafeAdjacentLaneAndDoesNotOscillate()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot threat = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerLanePosition = 0.5f,
            PlayerShotAvailable = false,
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveBulletSnapshot(7, 390),
                new AdaptiveBulletSnapshot(6, 385)
            ])
        };

        PlayerInput first = policy.GetInput(threat, game.CurrentLevel);
        Assert.False(first.Fire);
        Assert.True(first.Left || first.Right);
        Assert.Equal(1, policy.ProjectileEvasionMoveCount);

        int firstDirection = first.Right ? 1 : -1;
        AdaptiveGameSnapshot persistent = threat with
        {
            PlayerLane = firstDirection == 1 ? 8 : 6,
            PlayerLanePosition = 0.5f
        };
        PlayerInput second = policy.GetInput(persistent, game.CurrentLevel);
        Assert.False(second.Left);
        Assert.False(second.Right);
        Assert.Equal(1, policy.ProjectileEvasionMoveCount);
    }

    [Fact]
    public void ProjectileDefenseHasPriorityOverExitFiringAndDoesNotRetargetFiringEnemy()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot preparation = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            State = LevelState.ExitZoom,
            PlayerLane = 7,
            PlayerShotAvailable = true,
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveBulletSnapshot(7, 390)
            ])
        };

        PlayerInput exitInput = policy.GetInput(preparation, game.CurrentLevel);
        Assert.True(exitInput.Fire);
        Assert.False(exitInput.Left);
        Assert.False(exitInput.Right);

        policy = new CompletionFocusedLevel7Policy();
        AdaptiveGameSnapshot ordinary = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerShotAvailable = true,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveFlipperSnapshot(7, 380, FlipperState.Pausing)
            ]),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveTankerSnapshot(6, 120, TankerState.Climbing)
            ]),
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveBulletSnapshot(7, 390)
            ])
        };
        PlayerInput defensive = policy.GetInput(ordinary, game.CurrentLevel);
        Assert.True(defensive.Fire);
        Assert.False(defensive.Left);
        Assert.False(defensive.Right);
    }

    [Fact]
    public void FlipperPivotingOntoPlayerLaneGetsOneShotBeforeEvasion()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot threat = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerShotAvailable = true,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveFlipperSnapshot(8, 380, FlipperState.Flipping, 7)
            ])
        };

        PlayerInput attack = policy.GetInput(threat, game.CurrentLevel);
        Assert.True(attack.Fire);
        Assert.False(attack.Left);
        Assert.False(attack.Right);

        PlayerInput afterRequest = policy.GetInput(threat, game.CurrentLevel);
        Assert.False(afterRequest.Fire);
        Assert.True(afterRequest.Left || afterRequest.Right);
    }

    [Fact]
    public void RimFlipperWithoutAvailableShotUsesSafeAdjacentLane()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot threat = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerShotAvailable = false,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveFlipperSnapshot(8, 380, FlipperState.Flipping, 7)
            ])
        };

        PlayerInput input = policy.GetInput(threat, game.CurrentLevel);

        Assert.False(input.Fire);
        Assert.True(input.Left || input.Right);
    }

    [Fact]
    public void RimFlipperShotCanCoincideWithNecessarySpikeEvasion()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot threat = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerShotAvailable = true,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveFlipperSnapshot(8, 380, FlipperState.Flipping, 7)
            ]),
            Spikes = Array.AsReadOnly(
            [
                new AdaptiveSpikeSnapshot(7, 350)
            ])
        };

        PlayerInput input = policy.GetInput(threat, game.CurrentLevel);

        Assert.True(input.Fire);
        Assert.True(input.Left || input.Right);
    }

    [Fact]
    public void ClearingRimFlipperThreatResumesOrdinaryTargeting()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot threat = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerShotAvailable = true,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveFlipperSnapshot(8, 380, FlipperState.Flipping, 7)
            ])
        };
        _ = policy.GetInput(threat, game.CurrentLevel);

        AdaptiveGameSnapshot cleared = threat with
        {
            Flippers = Array.Empty<AdaptiveFlipperSnapshot>(),
            Tankers = Array.AsReadOnly(
            [
                new AdaptiveTankerSnapshot(7, 120, TankerState.Climbing)
            ])
        };

        PlayerInput input = policy.GetInput(cleared, game.CurrentLevel);

        Assert.True(input.Fire);
        Assert.False(input.Left);
        Assert.False(input.Right);
    }

    [Fact]
    public void RimFlipperInputCreatesOrdinaryShotThatDestroysFlipperDuringMovement()
    {
        TempestGame game = CreateGameWithActiveFlipper();
        Flipper flipper = Assert.Single(game.Flippers);
        int playerLane = flipper.EdgeIndex;
        game.Player.Move(playerLane - game.Player.EdgeIndex, 16);
        CompletionFocusedLevel7Policy policy = new();
        int flipperSourceLane = game.CurrentLevel.NextEdge(playerLane);
        AdaptiveGameSnapshot threat = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerShotAvailable = true,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveFlipperSnapshot(
                    flipperSourceLane, 380, FlipperState.Flipping, playerLane)
            ]),
            Spikes = Array.AsReadOnly(
            [
                new AdaptiveSpikeSnapshot(playerLane, 350)
            ])
        };

        PlayerInput input = policy.GetInput(threat, game.CurrentLevel);
        Assert.True(input.Fire);
        Assert.True(input.Left || input.Right);
        game.RunOneStep(input);

        Shot shot = Assert.Single(game.Shots);
        Assert.Equal(playerLane, shot.EdgeIndex);
        shot.Height = flipper.Height + 5;
        game.RunOneStep();

        Assert.Empty(game.Flippers);
        Assert.Equal(150, game.Score.Score);
        Assert.Equal(1, game.CurrentLevel.EnemiesDestroyed);
    }

    [Fact]
    public void OrdinaryTargetingRejectsHighRimFlipperDestinationLane()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot snapshot = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerShotAvailable = true,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveFlipperSnapshot(8, 380, FlipperState.Flipping, 6)
            ]),
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveSpikerSnapshot(6, 200, SpikerState.Building)
            ])
        };

        Assert.True(CompletionFocusedLevel7Policy.IsProspectiveLaneUnsafe(
            snapshot, game.CurrentLevel, 6));

        PlayerInput input = policy.GetInput(snapshot, game.CurrentLevel);
        if (input.Left)
        {
            Assert.True(game.CurrentLevel.TryGetAdjacentLane(
                snapshot.PlayerLane, -1, out int leftLane));
            Assert.NotEqual(6, leftLane);
        }
        if (input.Right)
        {
            Assert.True(game.CurrentLevel.TryGetAdjacentLane(
                snapshot.PlayerLane, 1, out int rightLane));
            Assert.NotEqual(6, rightLane);
        }
    }

    [Fact]
    public void AdjacentSafeLaneRejectsFlipperDestinationDifferentFromCurrentLane()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        AdaptiveGameSnapshot snapshot = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            Flippers = Array.AsReadOnly(
            [
                new AdaptiveFlipperSnapshot(8, 380, FlipperState.Flipping, 6)
            ])
        };

        Assert.Equal(
            snapshot.PlayerLane,
            CompletionFocusedLevel7Policy.GetAdjacentSafeLane(
                snapshot,
                game.CurrentLevel));
    }

    [Fact]
    public void OrdinaryTargetingRejectsHazardousProjectileLane()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot snapshot = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerShotAvailable = true,
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveBulletSnapshot(6, 390)
            ]),
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveSpikerSnapshot(6, 200, SpikerState.Building)
            ])
        };

        Assert.True(CompletionFocusedLevel7Policy.IsProspectiveLaneUnsafe(
            snapshot, game.CurrentLevel, 6));

        PlayerInput input = policy.GetInput(snapshot, game.CurrentLevel);
        if (input.Left)
        {
            Assert.True(game.CurrentLevel.TryGetAdjacentLane(
                snapshot.PlayerLane, -1, out int leftLane));
            Assert.NotEqual(6, leftLane);
        }
        if (input.Right)
        {
            Assert.True(game.CurrentLevel.TryGetAdjacentLane(
                snapshot.PlayerLane, 1, out int rightLane));
            Assert.NotEqual(6, rightLane);
        }
    }

    [Fact]
    public void OrdinaryTargetingDoesNotImmediatelyReenterKnownProjectileLane()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot snapshot = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerShotAvailable = true,
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveBulletSnapshot(6, 390)
            ]),
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveSpikerSnapshot(6, 200, SpikerState.Building)
            ])
        };

        PlayerInput afterDefensiveResponse = policy.GetInput(snapshot, game.CurrentLevel);
        if (afterDefensiveResponse.Left)
        {
            Assert.True(game.CurrentLevel.TryGetAdjacentLane(
                snapshot.PlayerLane, -1, out int leftLane));
            Assert.NotEqual(6, leftLane);
        }
        if (afterDefensiveResponse.Right)
        {
            Assert.True(game.CurrentLevel.TryGetAdjacentLane(
                snapshot.PlayerLane, 1, out int rightLane));
            Assert.NotEqual(6, rightLane);
        }
    }

    [Fact]
    public void NormalAndDistantProjectileLaneMovementRemainAvailable()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot normal = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerShotAvailable = true,
            Spikers = Array.AsReadOnly(
            [
                new AdaptiveSpikerSnapshot(6, 200, SpikerState.Building)
            ])
        };
        PlayerInput normalInput = policy.GetInput(normal, game.CurrentLevel);
        Assert.True(normalInput.Left || normalInput.Right);

        policy = new CompletionFocusedLevel7Policy();
        AdaptiveGameSnapshot distant = normal with
        {
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveBulletSnapshot(6, 100)
            ])
        };
        PlayerInput distantInput = policy.GetInput(distant, game.CurrentLevel);
        Assert.True(distantInput.Left || distantInput.Right);
        Assert.False(CompletionFocusedLevel7Policy.IsProspectiveLaneUnsafe(
            distant, game.CurrentLevel, 6));
    }

    [Fact]
    public void NoSafeLegalMovementLanePreservesPosition()
    {
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        CompletionFocusedLevel7Policy policy = new();
        AdaptiveGameSnapshot snapshot = AdaptiveGameSnapshot.Capture(game, 0) with
        {
            PlayerLane = 7,
            PlayerShotAvailable = true,
            EnemyBullets = Array.AsReadOnly(
            [
                new AdaptiveBulletSnapshot(6, 390),
                new AdaptiveBulletSnapshot(8, 390)
            ])
        };

        Assert.True(CompletionFocusedLevel7Policy.IsProspectiveLaneUnsafe(
            snapshot, game.CurrentLevel, 6));
        Assert.True(CompletionFocusedLevel7Policy.IsProspectiveLaneUnsafe(
            snapshot, game.CurrentLevel, 8));

        PlayerInput input = policy.GetInput(snapshot, game.CurrentLevel);
        Assert.False(input.Left);
        Assert.False(input.Right);
    }

    [Fact]
    public void FiveLevel7SeedsRunWithAnticipatoryExitPolicyWithinBounds()
    {
        int[] seeds =
        [
            1558015003,
            1950150346,
            1382399979,
            1491869523,
            961028781
        ];

        foreach (int seed in seeds)
        {
            AdaptiveLevelScenario scenario = new(
                Level: 7,
                RandomSeed: seed,
                TickLimit: 12_000,
                BehaviorProfile: AdaptiveBehaviorProfile.CompletionFocusedLevel7,
                ZapperPolicy: SuperZapperPolicy.Disabled,
                StartingLives: 20,
                RimSpeedMultiplier: 1.0,
                ExistingInvincibilityDiagnostic: false,
                EnemyFiringOpportunityHz: 27.34375,
                ScenarioId: $"Level7-AnticipatoryExit-{seed}");
            CompletionFocusedLevel7Policy policy = new();
            AdaptiveRunResult result =
                new AdaptiveHeadlessRunHarness(
                    scenario,
                    policy).Run();

            output.WriteLine(
                $"seed={seed}; outcome={result.Outcome}; ticks={result.Ticks}; " +
                $"lives={result.FinalLives}; deaths={result.PlayerDeaths}; " +
                $"level={result.FinalDisplayedLevel}; state={result.FinalState}; " +
                $"exitAttempts={policy.ExitAttemptCount}; " +
                $"abnormalExitAttempts={policy.MoreThanThreeExitAttempts}; " +
                $"exitFireRequests={policy.ExitFireRequestCount}; " +
                $"exitDescentTicks={policy.ExitDescentTicks}; " +
                $"projectileDefenseFireRequests={policy.ProjectileDefenseFireRequestCount}; " +
                $"projectileEvasionMoves={policy.ProjectileEvasionMoveCount}");
        }
    }

    [Fact]
    public void FivePostProspectiveLaneSafetyLevel7RecordingsReplayThroughPlaybackSession()
    {
        int[] seeds =
        [
            1558015003,
            1950150346,
            1382399979,
            1491869523,
            961028781
        ];
        DirectoryInfo? repositoryDirectory =
            new DirectoryInfo(AppContext.BaseDirectory);
        while (repositoryDirectory is not null &&
               !File.Exists(Path.Combine(
                   repositoryDirectory.FullName,
                   "TempestCSharp.slnx")))
            repositoryDirectory = repositoryDirectory.Parent;
        Assert.NotNull(repositoryDirectory);
        ApplicationPaths paths =
            new(repositoryDirectory.FullName);
        string directory = paths.GameplayRecordingsDirectory;
        Directory.CreateDirectory(directory);

        foreach (int seed in seeds)
        {
            string filename =
                $"level7-seed-{seed}-20-lives-completion-focused-27.34375hz-post-prospective-lane-safety.json";
            string path = Path.Combine(directory, filename);
            if (File.Exists(path))
                throw new IOException(
                    $"Refusing to overwrite existing prospective-lane-safety Level 7 recording: {path}");

            GameplayStartupConfiguration startup = new(
                7,
                20,
                1.0,
                seed,
                enemyFiringOpportunityHz: 27.34375);
            TempestGame liveGame = new(
                startup,
                SilentAudioEvents.Instance,
                invincible: false);
            CompletionFocusedLevel7Policy policy = new();
            PlayerInputRecorder recorder = new(startup);
            int playerDeaths = 0;
            int priorLives = liveGame.Player.Lives;

            for (int tick = 0; tick < 12_000; tick++)
            {
                AdaptiveGameSnapshot snapshot =
                    AdaptiveGameSnapshot.Capture(liveGame, tick);
                PlayerInput intended =
                    policy.GetInput(snapshot, liveGame.CurrentLevel);
                (PlayerInput gated, bool restartPressed) =
                    GameplayPlaybackSession.ApplyPlaybackInputGates(
                        liveGame,
                        new PlayerInputFrame(tick, intended));
                recorder.CaptureTick(tick, gated);
                liveGame.RunOneStep(gated, restartPressed);
                if (liveGame.Player.Lives < priorLives)
                    playerDeaths++;
                priorLives = liveGame.Player.Lives;

                if (liveGame.GameOver || liveGame.LevelComplete)
                    break;
            }

            GameplayRecordingFile.SaveNew(path, recorder);
            GameplayRecording recording =
                GameplayRecordingFile.LoadRecording(path);
            GameplayPlaybackSession playback = new(
                recording.StartupConfiguration,
                recording.Replay);
            playback.RunToBoundary(recording.Replay.DurationTicks);

            Assert.Equal(liveGame.State, playback.Game.State);
            Assert.Equal(liveGame.Player.Lives, playback.Game.Player.Lives);
            Assert.Equal(liveGame.Score.Score, playback.Game.Score.Score);
            Assert.Equal(
                liveGame.CurrentLevel.Configuration.DisplayedLevel,
                playback.Game.CurrentLevel.Configuration.DisplayedLevel);
            Assert.InRange(recording.Replay.DurationTicks, 1, 12_000);

            output.WriteLine(
                $"seed={seed}; recording={path}; bytes={new FileInfo(path).Length}; " +
                $"ticks={recording.Replay.DurationTicks}; outcome=" +
                $"{(liveGame.GameOver ? AdaptiveRunOutcome.GameOver : liveGame.LevelComplete ? AdaptiveRunOutcome.Completed : AdaptiveRunOutcome.Timeout)}; " +
                $"liveState={liveGame.State}; lives={liveGame.Player.Lives}; " +
                $"deaths={playerDeaths}; level=" +
                $"{liveGame.CurrentLevel.Configuration.DisplayedLevel}; " +
                $"projectileFireRequests={policy.ProjectileDefenseFireRequestCount}; " +
                $"projectileEvasionMoves={policy.ProjectileEvasionMoveCount}");
        }
    }

    [Fact]
    public void FivePostRimFlipperStrategyLevel7RecordingsReplayThroughPlaybackSession()
    {
        int[] seeds =
        [
            1558015003,
            1950150346,
            1382399979,
            1491869523,
            961028781
        ];
        DirectoryInfo? repositoryDirectory =
            new DirectoryInfo(AppContext.BaseDirectory);
        while (repositoryDirectory is not null &&
               !File.Exists(Path.Combine(
                   repositoryDirectory.FullName,
                   "TempestCSharp.slnx")))
            repositoryDirectory = repositoryDirectory.Parent;
        Assert.NotNull(repositoryDirectory);
        ApplicationPaths paths =
            new(repositoryDirectory.FullName);
        string directory = paths.GameplayRecordingsDirectory;
        Directory.CreateDirectory(directory);

        foreach (int seed in seeds)
        {
            string filename =
                $"level7-seed-{seed}-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json";
            string path = Path.Combine(directory, filename);
            if (File.Exists(path))
                throw new IOException(
                    $"Refusing to overwrite existing Level 7 recording: {path}");

            GameplayStartupConfiguration startup = new(
                7,
                20,
                1.0,
                seed,
                enemyFiringOpportunityHz: 27.34375);
            TempestGame liveGame = new(
                startup,
                SilentAudioEvents.Instance,
                invincible: false);
            CompletionFocusedLevel7Policy policy = new();
            PlayerInputRecorder recorder = new(startup);
            int playerDeaths = 0;
            int priorLives = liveGame.Player.Lives;

            for (int tick = 0; tick < 12_000; tick++)
            {
                AdaptiveGameSnapshot snapshot =
                    AdaptiveGameSnapshot.Capture(liveGame, tick);
                PlayerInput intended =
                    policy.GetInput(snapshot, liveGame.CurrentLevel);
                (PlayerInput gated, bool restartPressed) =
                    GameplayPlaybackSession.ApplyPlaybackInputGates(
                        liveGame,
                        new PlayerInputFrame(tick, intended));
                recorder.CaptureTick(tick, gated);
                liveGame.RunOneStep(gated, restartPressed);
                if (liveGame.Player.Lives < priorLives)
                    playerDeaths++;
                priorLives = liveGame.Player.Lives;

                if (liveGame.GameOver || liveGame.LevelComplete)
                    break;
            }

            GameplayRecordingFile.SaveNew(path, recorder);
            GameplayRecording recording =
                GameplayRecordingFile.LoadRecording(path);
            GameplayPlaybackSession playback = new(
                recording.StartupConfiguration,
                recording.Replay);
            playback.RunToBoundary(recording.Replay.DurationTicks);

            Assert.Equal(liveGame.State, playback.Game.State);
            Assert.Equal(liveGame.Player.Lives, playback.Game.Player.Lives);
            Assert.Equal(liveGame.Score.Score, playback.Game.Score.Score);
            Assert.Equal(
                liveGame.CurrentLevel.Configuration.DisplayedLevel,
                playback.Game.CurrentLevel.Configuration.DisplayedLevel);
            Assert.InRange(recording.Replay.DurationTicks, 1, 12_000);

            output.WriteLine(
                $"seed={seed}; recording={path}; bytes={new FileInfo(path).Length}; " +
                $"ticks={recording.Replay.DurationTicks}; outcome=" +
                $"{(liveGame.GameOver ? AdaptiveRunOutcome.GameOver : liveGame.LevelComplete ? AdaptiveRunOutcome.Completed : AdaptiveRunOutcome.Timeout)}; " +
                $"liveState={liveGame.State}; lives={liveGame.Player.Lives}; " +
                $"deaths={playerDeaths}; level=" +
                $"{liveGame.CurrentLevel.Configuration.DisplayedLevel}; " +
                $"projectileFireRequests={policy.ProjectileDefenseFireRequestCount}; " +
                $"projectileEvasionMoves={policy.ProjectileEvasionMoveCount}");
        }
    }

    [Fact]
    public void FivePostProjectileDefenseLevel7RecordingsAreCreatedAndReplay()
    {
        int[] seeds =
        [
            1558015003,
            1950150346,
            1382399979,
            1491869523,
            961028781
        ];
        DirectoryInfo? repositoryDirectory =
            new DirectoryInfo(AppContext.BaseDirectory);
        while (repositoryDirectory is not null &&
               !File.Exists(Path.Combine(
                   repositoryDirectory.FullName,
                   "TempestCSharp.slnx")))
            repositoryDirectory = repositoryDirectory.Parent;
        Assert.NotNull(repositoryDirectory);
        ApplicationPaths paths =
            new(repositoryDirectory.FullName);
        string directory = paths.GameplayRecordingsDirectory;
        Directory.CreateDirectory(directory);

        foreach (int seed in seeds)
        {
            string filename =
                $"level7-seed-{seed}-20-lives-completion-focused-27.34375hz-post-projectile-defense.json";
            string path = Path.Combine(directory, filename);
            if (File.Exists(path))
                throw new IOException(
                    $"Refusing to overwrite existing Level 7 recording: {path}");

            GameplayStartupConfiguration startup = new(
                7,
                20,
                1.0,
                seed,
                enemyFiringOpportunityHz: 27.34375);
            TempestGame liveGame = new(
                startup,
                SilentAudioEvents.Instance,
                invincible: false);
            CompletionFocusedLevel7Policy policy = new();
            PlayerInputRecorder recorder = new(startup);
            int playerDeaths = 0;
            int priorLives = liveGame.Player.Lives;

            for (int tick = 0; tick < 12_000; tick++)
            {
                AdaptiveGameSnapshot snapshot =
                    AdaptiveGameSnapshot.Capture(liveGame, tick);
                PlayerInput intended =
                    policy.GetInput(snapshot, liveGame.CurrentLevel);
                (PlayerInput gated, bool restartPressed) =
                    GameplayPlaybackSession.ApplyPlaybackInputGates(
                        liveGame,
                        new PlayerInputFrame(tick, intended));
                recorder.CaptureTick(tick, gated);
                liveGame.RunOneStep(gated, restartPressed);
                if (liveGame.Player.Lives < priorLives)
                    playerDeaths++;
                priorLives = liveGame.Player.Lives;

                if (liveGame.GameOver || liveGame.LevelComplete)
                    break;
            }

            GameplayRecordingFile.SaveNew(path, recorder);
            GameplayRecording recording =
                GameplayRecordingFile.LoadRecording(path);
            TempestGame playbackGame =
                new(recording.StartupConfiguration);

            for (int tick = 0; tick < recording.Replay.DurationTicks; tick++)
            {
                (PlayerInput gated, bool restartPressed) =
                    GameplayPlaybackSession.ApplyPlaybackInputGates(
                        playbackGame,
                        recording.Replay.GetFrame(tick));
                playbackGame.RunOneStep(gated, restartPressed);
            }

            Assert.Equal(liveGame.State, playbackGame.State);
            Assert.Equal(liveGame.Player.Lives, playbackGame.Player.Lives);
            Assert.Equal(liveGame.Score.Score, playbackGame.Score.Score);
            Assert.Equal(
                liveGame.CurrentLevel.Configuration.DisplayedLevel,
                playbackGame.CurrentLevel.Configuration.DisplayedLevel);
            Assert.True(recording.Replay.DurationTicks >= 1);
            Assert.True(recording.Replay.DurationTicks <= 12_000);

            output.WriteLine(
                $"recording={path}; bytes={new FileInfo(path).Length}; " +
                $"ticks={recording.Replay.DurationTicks}; " +
                $"liveState={liveGame.State}; lives={liveGame.Player.Lives}; " +
                $"deaths={playerDeaths}; " +
                $"projectileFireRequests={policy.ProjectileDefenseFireRequestCount}; " +
                $"projectileEvasionMoves={policy.ProjectileEvasionMoveCount}");
        }
    }

    [Fact]
    public void EnemyPreservationPolicyIsScenarioSelectedAndDoesNotShootClimbingEnemies()
    {
        AdaptiveLevelScenario scenario = new(
            Level: 7,
            RandomSeed: 4225,
            TickLimit: 12_000,
            BehaviorProfile: AdaptiveBehaviorProfile.EnemyPreservationLevel7,
            ZapperPolicy: SuperZapperPolicy.Disabled,
            ScenarioId: "Level7-EnemyPreservation");
        IAdaptivePlayerPolicy policy =
            AdaptivePlayerPolicyFactory.Create(scenario);

        Assert.IsType<EnemyPreservationLevel7Policy>(policy);
        Assert.IsType<CompletionFocusedLevel7Policy>(
            AdaptivePlayerPolicyFactory.Create(
                scenario with
                {
                    BehaviorProfile =
                        AdaptiveBehaviorProfile.CompletionFocusedLevel7
                }));
        Assert.IsType<CompletionFocusedLevel1Policy>(
            AdaptivePlayerPolicyFactory.Create(
                new AdaptiveLevelScenario(
                    1, 4225, 12_000,
                    AdaptiveBehaviorProfile.CompletionFocusedLevel1,
                    SuperZapperPolicy.Disabled)));

        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: new AlwaysSuccessfulRandom());
        AdaptiveGameSnapshot snapshot =
            AdaptiveGameSnapshot.Capture(game, 0) with
            {
                Flippers = Array.AsReadOnly(
                    new[] { new AdaptiveFlipperSnapshot(4, 100, FlipperState.Climbing) }),
                Tankers = Array.AsReadOnly(
                    new[] { new AdaptiveTankerSnapshot(4, 100, TankerState.Climbing) }),
                Spikers = Array.AsReadOnly(
                    new[] { new AdaptiveSpikerSnapshot(4, 100, SpikerState.Building) })
            };

        PlayerInput input = policy.GetInput(snapshot, game.CurrentLevel);
        Assert.False(input.Fire);
        Assert.False(input.ZapPressed);
    }

    [Fact]
    public void BoundedLevel7EnemyPreservationRunCapturesFlipperFireHistory()
    {
        AdaptiveLevelScenario scenario = new(
            Level: 7,
            RandomSeed: 4225,
            TickLimit: 12_000,
            BehaviorProfile: AdaptiveBehaviorProfile.EnemyPreservationLevel7,
            ZapperPolicy: SuperZapperPolicy.Disabled,
            ExistingInvincibilityDiagnostic: false,
            EnemyFiringOpportunityHz:
                GameplayStartupConfiguration.DefaultEnemyFiringOpportunityHz,
            ScenarioId: "Level7-EnemyPreservation");
        AdaptiveActorEventObserver firstObserver = new();
        AdaptiveRunResult first =
            new AdaptiveHeadlessRunHarness(
                scenario,
                AdaptivePlayerPolicyFactory.Create(scenario),
                [firstObserver]).Run();
        AdaptiveActorEventObserver secondObserver = new();
        AdaptiveRunResult second =
            new AdaptiveHeadlessRunHarness(
                scenario,
                AdaptivePlayerPolicyFactory.Create(scenario),
                [secondObserver]).Run();

        Assert.Equal(first.Outcome, second.Outcome);
        Assert.Equal(first.Ticks, second.Ticks);
        Assert.Equal(first.FinalLives, second.FinalLives);
        Assert.Equal(first.Score, second.Score);
        Assert.Equal(first.PlayerDeaths, second.PlayerDeaths);

        AdaptiveActorEvent[] firstFires = firstObserver.Events
            .Where(evt => evt.Kind == AdaptiveActorEventKind.EnemyFired)
            .ToArray();
        AdaptiveActorEvent[] secondFires = secondObserver.Events
            .Where(evt => evt.Kind == AdaptiveActorEventKind.EnemyFired)
            .ToArray();
        IReadOnlyList<AdaptiveActorFiringHistory> firstHistories =
            firstObserver.ActorFiringHistories;
        Assert.Equal(
            firstFires.Select(EventKey),
            secondFires.Select(EventKey));
        Assert.All(firstFires.Where(evt =>
                evt.Species is "Flipper" or "Tanker" or "Spiker"),
            evt => Assert.True(evt.ConfirmedSource));

        output.WriteLine(
            $"seed={scenario.RandomSeed}; level={scenario.Level}; " +
            $"policy={scenario.BehaviorProfile}; method=EnemyPreservation; " +
            $"mortality=Normal; zapper=Disabled; invincibility=false; " +
            $"cadenceHz={scenario.EnemyFiringOpportunityHz}; " +
            $"tickLimit={scenario.TickLimit}; outcome={first.Outcome}; " +
            $"ticks={first.Ticks}; lives={first.FinalLives}; deaths={first.PlayerDeaths}; " +
            $"score={first.Score}; flipperShots={firstFires.Count(evt => evt.Species == "Flipper")}; " +
            $"tankerShots={firstFires.Count(evt => evt.Species == "Tanker")}; " +
            $"spikerShots={firstFires.Count(evt => evt.Species == "Spiker")}; " +
            $"flippersObserved={firstHistories.Where(history => history.Species == "Flipper").Select(history => history.PhysicalActorId).Distinct().Count()}; " +
            $"tankersObserved={firstHistories.Where(history => history.Species == "Tanker").Select(history => history.PhysicalActorId).Distinct().Count()}; " +
            $"spikersObserved={firstHistories.Where(history => history.Species == "Spiker").Select(history => history.PhysicalActorId).Distinct().Count()}; " +
            $"repeatFlippers={firstHistories.Where(history => history.Species == "Flipper").Count(history => history.SuccessfulShotCount > 1)}; " +
            $"repeatTankers={firstHistories.Where(history => history.Species == "Tanker").Count(history => history.SuccessfulShotCount > 1)}; " +
            $"repeatSpikers={firstHistories.Where(history => history.Species == "Spiker").Count(history => history.SuccessfulShotCount > 1)}; " +
            $"repeatHistories={string.Join(",", firstHistories.Where(history => history.SuccessfulShotCount > 1).Take(6).Select(history => $"{history.Species}/{history.ActorId}:{history.SuccessfulShotCount}[{string.Join("-", history.InterShotIntervals)}]"))}; " +
            $"terminations={string.Join(",", firstHistories.GroupBy(history => history.TerminationReason ?? "Unknown").OrderBy(group => group.Key).Select(group => $"{group.Key}:{group.Count()}"))}; " +
            $"unknownShots={firstFires.Count(evt => !evt.ConfirmedSource)}");
    }

    [Fact]
    public void BoundedAdaptiveLevel7RunsCaptureTankerAndSpikerFireHistories()
    {
        int[] seeds = [4225, 1981];
        List<(AdaptiveRunResult Result, AdaptiveActorEventObserver Observer)> runs = [];

        foreach (int seed in seeds)
        {
            AdaptiveActorEventObserver observer = new();
            AdaptiveRunResult result = new AdaptiveHeadlessRunHarness(
                CreateLevel7Scenario(seed),
                new CompletionFocusedLevel7Policy(),
                [observer]).Run();
            runs.Add((result, observer));

            AdaptiveActorEvent[] fires = observer.Events
                .Where(evt => evt.Kind == AdaptiveActorEventKind.EnemyFired)
                .ToArray();
            AdaptiveActorFiringHistory[] histories =
                observer.ActorFiringHistories.ToArray();
            AdaptiveActorFiringHistory[] repeatHistories = histories
                .Where(history => history.SuccessfulShotCount > 1)
                .OrderBy(history => history.ActorId, StringComparer.Ordinal)
                .ToArray();
            static string ShotDistribution(
                AdaptiveActorFiringHistory[] histories,
                string species)
            {
                int[] counts = histories
                    .Where(history => history.Species == species)
                    .GroupBy(history => history.PhysicalActorId,
                        StringComparer.Ordinal)
                    .Select(group => group.Sum(history =>
                        history.SuccessfulShotCount))
                    .ToArray();
                return
                    $"0:{counts.Count(count => count == 0)}," +
                    $"1:{counts.Count(count => count == 1)}," +
                    $"2:{counts.Count(count => count == 2)}," +
                    $"3+: {counts.Count(count => count >= 3)}";
            }
            int repeatTankers = histories
                .Where(history => history.Species == "Tanker")
                .GroupBy(history => history.PhysicalActorId,
                    StringComparer.Ordinal)
                .Count(group => group.Sum(history =>
                    history.SuccessfulShotCount) > 1);
            int repeatSpikers = histories
                .Where(history => history.Species == "Spiker")
                .GroupBy(history => history.PhysicalActorId,
                    StringComparer.Ordinal)
                .Count(group => group.Sum(history =>
                    history.SuccessfulShotCount) > 1);
            output.WriteLine(
                $"seed={seed}; tickLimit=12000; outcome={result.Outcome}; ticks={result.Ticks}; " +
                $"finalState={result.FinalState}; lives={result.FinalLives}; " +
                $"deaths={result.PlayerDeaths}; score={result.Score}; " +
                $"cadenceHz={result.EnemyFiringOpportunityHz}; zapper=Disabled; " +
                $"tankersObserved={histories.Where(history => history.Species == "Tanker").Select(history => history.PhysicalActorId).Distinct().Count()}; " +
                $"spikersObserved={histories.Where(history => history.Species == "Spiker").Select(history => history.PhysicalActorId).Distinct().Count()}; " +
                $"tankerShotDistribution={ShotDistribution(histories, "Tanker")}; " +
                $"spikerShotDistribution={ShotDistribution(histories, "Spiker")}; " +
                $"tankerShots={fires.Count(evt => evt.Species == "Tanker")}; " +
                $"spikerShots={fires.Count(evt => evt.Species == "Spiker")}; " +
                $"unknownShots={fires.Count(evt => !evt.ConfirmedSource)}; " +
                $"repeatActors={repeatHistories.Length}; " +
                $"repeatPhysicalTankers={repeatTankers}; " +
                $"repeatPhysicalSpikers={repeatSpikers}; " +
                $"completeLifetimes={histories.Count(history => history.FullyObserved)}; " +
                $"interruptedLifetimes={histories.Count(history => !history.FullyObserved)}; " +
                $"repeatHistories={string.Join(",", repeatHistories.Take(6).Select(history =>
                    $"{history.Species}/{history.ActorId}/identity={history.GameplayIdentity}:" +
                    $"{history.SuccessfulShotCount}[{string.Join("-", history.InterShotIntervals)}]"))}; " +
                $"terminations={string.Join(",", histories.GroupBy(history =>
                    history.TerminationReason ?? "Unknown")
                    .OrderBy(group => group.Key)
                    .Select(group => $"{group.Key}:{group.Count()}"))}");

            Assert.InRange(result.Ticks, 1, 12_000);
            Assert.False(result.ZapperUsed);
            Assert.False(result.ExistingInvincibilityDiagnostic);
            Assert.Equal(27.34375, result.EnemyFiringOpportunityHz);
            Assert.All(fires, evt =>
                Assert.InRange(evt.Tick, 0, result.Ticks - 1));
            Assert.Contains(histories, history => history.Species == "Tanker");
            Assert.Contains(histories, history => history.Species == "Spiker");
            Assert.All(fires.Where(evt => evt.Species is "Tanker" or "Spiker"),
                evt => Assert.True(evt.ConfirmedSource));
            AdaptiveRunTelemetry telemetry =
                AdaptiveFixedSeedBankRunner.CreateTelemetry(
                    CreateLevel7Scenario(seed),
                    result,
                    observer.Events,
                    histories,
                    typeof(CompletionFocusedLevel7Policy).Name);
            Assert.Equal(histories, telemetry.ActorFiringHistories);
            Assert.Equal(0, telemetry.UnknownAttributionEventCount);
        }

        AdaptiveActorFiringHistory[] allHistories = runs
            .SelectMany(run => run.Observer.ActorFiringHistories)
            .ToArray();
        AdaptiveActorEvent[] allFires = runs
            .SelectMany(run => run.Observer.Events)
            .Where(evt => evt.Kind == AdaptiveActorEventKind.EnemyFired)
            .ToArray();
        Assert.Contains(allFires, evt => evt.Species == "Tanker");
        Assert.Contains(allFires, evt => evt.Species == "Spiker");
        Assert.Contains(allHistories, history =>
            history.Species == "Tanker" && history.SuccessfulShotCount > 1);
        Assert.Contains(allHistories, history =>
            history.Species == "Spiker" && history.SuccessfulShotCount > 1);
        Assert.True(allHistories
            .Where(history => history.Species == "Spiker")
            .Select(history => history.PhysicalActorId)
            .Distinct()
            .Count() > 1);
        Assert.Contains(allHistories, history =>
            history.TerminationReason ==
            nameof(EnemyLifetimeTerminationReason.DestroyedByPlayerShot));
        Assert.Contains(allHistories, history =>
            history.TerminationReason ==
            nameof(EnemyLifetimeTerminationReason.PlayerDeathReconstructionInterrupted));
        Assert.Contains(allHistories, history =>
            history.TerminationReason ==
            nameof(EnemyLifetimeTerminationReason.ReturnedToReserve));
        Assert.Contains(allHistories, history =>
            history.TerminationReason ==
            nameof(EnemyLifetimeTerminationReason.NaturalCargoRelease));
        Assert.All(allHistories.Where(history =>
                history.TerminationReason ==
                nameof(EnemyLifetimeTerminationReason.GameOver)),
            history =>
            {
                Assert.False(history.FullyObserved);
                Assert.True(history.EndedAtScenarioBoundary);
            });
        Assert.All(allFires.Where(evt => evt.ConfirmedSource),
            evt => Assert.NotNull(evt.GameplayIdentity));
    }

    [Fact]
    public void Level7StartupSelectsItsProductionTankerAndSpikerWave()
    {
        GameplayStartupConfiguration startup = new(
            7, Player.DefaultStartingLives, 1.0, 4225);
        TempestGame game = new(startup);

        Assert.Same(LevelConfiguration.Level7Production,
            game.CurrentLevel.Configuration);
        Assert.True(game.CurrentLevel.UsesProductionLedger);
        Assert.Equal(LevelEnemyComposition.FlippersTankersAndSpikers,
            game.CurrentLevel.Configuration.NormalEnemyComposition);
        Assert.True(game.CurrentLevel.Configuration.UsesLevel7SpikerFiringPolicy);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    public void EnablingActorTelemetryPreservesLevelGameplayAndRandomConsumption(
        int displayedLevel)
    {
        PassivityRun disabled =
            RunPassivityProbe(displayedLevel, captureTelemetry: false);
        PassivityRun enabled =
            RunPassivityProbe(displayedLevel, captureTelemetry: true);

        Assert.Equal(disabled.RandomCallCounts, enabled.RandomCallCounts);
        Assert.Equal(disabled.GameplayFrames, enabled.GameplayFrames);
        Assert.True(enabled.CapturedFiringEvents > 0);
    }

    [Fact]
    public void SameLaneTankerAndSpikerShotsRetainTheirActualActorIdentities()
    {
        MixedEnemyProbe probe = CreateMixedEnemyProbe(tankers: 2, spikers: 1);
        RunObservedSteps(probe.Game, probe.Observer, 3);

        AdaptiveActorEvent[] fires = probe.Observer.Events
            .Where(evt => evt.Kind == AdaptiveActorEventKind.EnemyFired)
            .ToArray();
        AdaptiveActorEvent[] tankerFires = fires
            .Where(evt => evt.Species == "Tanker")
            .ToArray();
        AdaptiveActorEvent spikerFire = Assert.Single(fires,
            evt => evt.Species == "Spiker");

        Assert.Equal(2, tankerFires.Length);
        Assert.Equal(2, tankerFires.Select(evt => evt.ActorId).Distinct().Count());
        Assert.Equal(2, tankerFires.Select(evt => evt.GameplayIdentity).Distinct().Count());
        Assert.All(tankerFires, evt => Assert.True(evt.ConfirmedSource));
        Assert.True(spikerFire.ConfirmedSource);
        Assert.All(tankerFires, evt => Assert.Equal(4, evt.Lane));
        Assert.Equal(4, spikerFire.Lane);
        Assert.NotEqual(tankerFires[0].ActorId, tankerFires[1].ActorId);
    }

    [Fact]
    public void SuccessfulShotsRemainInHistoriesAfterTheirProjectilesDisappear()
    {
        MixedEnemyProbe probe = CreateMixedEnemyProbe(tankers: 1, spikers: 1);
        RunObservedSteps(probe.Game, probe.Observer, 240);

        AdaptiveActorEvent[] fires = probe.Observer.Events
            .Where(evt => evt.Kind == AdaptiveActorEventKind.EnemyFired &&
                evt.ConfirmedSource)
            .ToArray();
        Assert.NotEmpty(fires);
        Assert.Contains(fires, evt =>
            evt.CorrelatedProjectileId is { } projectileId &&
            !probe.Observer.ActiveProjectileIds.Contains(projectileId));

        foreach (AdaptiveActorFiringHistory history in
                 probe.Observer.ActorFiringHistories)
        {
            AdaptiveActorEvent[] actorFires = fires
                .Where(evt => evt.ActorId == history.ActorId)
                .ToArray();
            Assert.Equal(history.SuccessfulShotCount, actorFires.Length);
            Assert.Equal(history.SuccessfulShotTicks,
                actorFires.Select(evt => evt.Tick));
            Assert.Equal(history.InterShotIntervals,
                actorFires.Skip(1).Select(evt => evt.IntervalSincePriorShotTicks!.Value));
        }
    }

    [Fact]
    public void CapacityRejectedTankerAttemptDoesNotCreateEventOrReloadDelay()
    {
        MixedEnemyProbe probe = CreateMixedEnemyProbe(
            tankers: 1, spikers: 0, fillProjectileCapacity: true);
        Tanker tanker = Assert.Single(probe.Game.Tankers);
        int priorPressureRolls = probe.Random.PressureRolls;

        RunObservedSteps(probe.Game, probe.Observer, 3);

        Assert.Equal(3, probe.Game.EnemyBullets.Count);
        Assert.Equal(1, probe.Random.PressureRolls - priorPressureRolls);
        Assert.Equal(0, tanker.ShotDelayTicks);
        Assert.DoesNotContain(probe.Game.EnemyActorTelemetryEvents,
            evt => evt.Kind == EnemyActorTelemetryEventKind.Fired);
    }

    [Fact]
    public void UnknownAttributionRemainsUnknownForAnOtherwiseRealCapturedShot()
    {
        MixedEnemyProbe probe = CreateMixedEnemyProbe(tankers: 1, spikers: 0);
        RunObservedSteps(probe.Game, probe.Observer, 3);
        EnemyActorTelemetryEvent source = Assert.Single(
            probe.Game.EnemyActorTelemetryEvents,
            evt => evt.Kind == EnemyActorTelemetryEventKind.Fired);
        EnemyBullet projectile = Assert.IsType<EnemyBullet>(source.Projectile);

        AdaptiveActorEvent unknown =
            AdaptiveActorEventObserver.CreateUnknownFiringEvent(
                source.SimulationUpdate, projectile, "UnknownProjectile");

        Assert.Equal("Unknown", unknown.Species);
        Assert.Equal("Unknown", unknown.ActorId);
        Assert.Null(unknown.GameplayIdentity);
        Assert.False(unknown.ConfirmedSource);
        Assert.Equal("UnknownProjectile", unknown.CorrelatedProjectileId);
    }

    [Fact]
    public void SpikerReentryStartsANewLifetimeWithoutChangingGameplayIdentity()
    {
        MixedEnemyProbe probe = CreateMixedEnemyProbe(tankers: 0, spikers: 1);
        RunObservedSteps(probe.Game, probe.Observer, 700);

        AdaptiveActorFiringHistory[] histories = probe.Observer.ActorFiringHistories
            .Where(history => history.Species == "Spiker")
            .ToArray();
        Assert.True(histories.Length >= 2);
        Assert.Single(histories.Select(history => history.PhysicalActorId).Distinct());
        Assert.Single(histories.Select(history => history.GameplayIdentity).Distinct());
        Assert.Equal(histories.Length,
            histories.Select(history => history.ActorId).Distinct().Count());
    }

    private static TempestGame CreateGameWithActiveFlipper()
    {
        TempestGame game = new(random: new AlwaysSuccessfulRandom());
        Egg egg = game.Eggs[0];
        egg.BeginApproach();
        for (int tick = 0; tick < 80 && egg.State != EggState.ReadyToHatch; tick++)
            egg.Update(game.CurrentLevel);
        Assert.Equal(EggState.ReadyToHatch, egg.State);
        game.RunOneStep();

        Flipper flipper = Assert.Single(game.Flippers);
        for (int tick = 0; tick < 4; tick++)
            game.RunOneStep();
        Assert.Contains(flipper, game.Flippers);
        return game;
    }

    private static AdaptiveLevelScenario CreateLevel7Scenario(int seed) =>
        new(
            Level: 7,
            RandomSeed: seed,
            TickLimit: 12_000,
            BehaviorProfile: AdaptiveBehaviorProfile.CompletionFocusedLevel7,
            ZapperPolicy: SuperZapperPolicy.Disabled,
            StartingLives: Player.DefaultStartingLives,
            RimSpeedMultiplier: 1.0,
            ExistingInvincibilityDiagnostic: false,
            EnemyFiringOpportunityHz:
                GameplayStartupConfiguration.DefaultEnemyFiringOpportunityHz,
            ScenarioId: "Level7-CompletionFocused");

    private static MixedEnemyProbe CreateMixedEnemyProbe(
        int tankers,
        int spikers,
        bool fillProjectileCapacity = false)
    {
        AlwaysSuccessfulRandom random = new();
        TempestGame game = new(
            LevelConfiguration.Level7Production,
            random: random);
        List<Egg> eggs = GetPrivateList<Egg>(game.CurrentLevel, "eggs");
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        List<Tanker> tankerActors = GetPrivateList<Tanker>(game, "tankers");
        List<Spiker> spikerActors = GetPrivateList<Spiker>(game, "spikers");
        List<object> collisionOrder =
            GetPrivateList<object>(game, "developmentCollisionOrder");

        for (int index = 0; index < tankers; index++)
        {
            Egg egg = eggs[0];
            ledger.CommitOriginalAsTanker(egg.OriginalSlotId);
            eggs.Remove(egg);
            Tanker tanker = new(4, egg.OriginalSlotId);
            tankerActors.Add(tanker);
            collisionOrder.Add(tanker);
        }
        for (int index = 0; index < spikers; index++)
        {
            Egg egg = eggs[0];
            ledger.CommitOriginalAsSpiker(egg.OriginalSlotId);
            eggs.Remove(egg);
            Spiker spiker = new(4, originalSlotId: egg.OriginalSlotId);
            spikerActors.Add(spiker);
            collisionOrder.Add(spiker);
        }

        if (fillProjectileCapacity)
        {
            List<EnemyBullet> bullets =
                GetPrivateList<EnemyBullet>(game, "enemyBullets");
            List<object> projectileCollisionOrder =
                GetPrivateList<object>(game, "developmentCollisionOrder");
            foreach (EnemyBullet bullet in Enumerable.Range(0, 3)
                         .Select(_ => new EnemyBullet(0, 0)))
            {
                bullets.Add(bullet);
                projectileCollisionOrder.Add(bullet);
            }
        }

        game.EnableEnemyActorTelemetryCapture();
        AdaptiveActorEventObserver observer = new();
        return new MixedEnemyProbe(game, observer, random);
    }

    private static void RunObservedSteps(
        TempestGame game,
        AdaptiveActorEventObserver observer,
        int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            observer.ObserveStepStart(game, tick);
            game.RunOneStep();
            observer.ObserveStepEnd(game, tick);
        }
    }

    private static List<T> GetPrivateList<T>(object instance, string name)
    {
        FieldInfo field = instance.GetType().GetField(
            name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException(
                $"Could not find test collection '{name}'.");
        return (List<T>)(field.GetValue(instance)
            ?? throw new InvalidOperationException(
                $"Test collection '{name}' is null."));
    }

    private static PassivityRun RunPassivityProbe(
        int displayedLevel,
        bool captureTelemetry)
    {
        CountingRandom random = new(4225);
        TempestGame game = new(
            startingProductionLevel: displayedLevel,
            random: random);
        if (captureTelemetry)
            game.EnableEnemyActorTelemetryCapture();

        List<int> randomCallCounts = [];
        List<string> gameplayFrames = [];
        for (int tick = 0; tick < 1_200; tick++)
        {
            game.RunOneStep();
            randomCallCounts.Add(random.Calls);
            gameplayFrames.Add(CaptureGameplayFrame(game, tick));
        }
        return new PassivityRun(
            randomCallCounts,
            gameplayFrames,
            game.EnemyActorTelemetryEvents.Count);
    }

    private static string CaptureGameplayFrame(TempestGame game, int tick)
    {
        static string Number(float value) =>
            value.ToString("R", CultureInfo.InvariantCulture);

        string tankers = string.Join(";", game.Tankers.Select(actor =>
            $"{actor.OriginalSlotId},{actor.EdgeIndex},{Number(actor.Height)}," +
            $"{actor.State},{actor.ShotDelayTicks}"));
        string spikers = string.Join(";", game.Spikers.Select(actor =>
            $"{actor.OriginalSlotId},{actor.EdgeIndex},{Number(actor.Height)}," +
            $"{actor.State},{actor.ShotDelayTicks},{Number(actor.Growth)}"));
        string flippers = string.Join(";", game.Flippers.Select(actor =>
            $"{actor.EdgeIndex},{Number(actor.Height)},{actor.State},{actor.ShotDelayTicks}"));
        string bullets = string.Join(";", game.EnemyBullets.Select(actor =>
            $"{actor.EdgeIndex},{Number(actor.Height)},{Number(actor.MovementSpeed)}"));
        string eggs = string.Join(";", game.Eggs.Select(actor =>
            $"{actor.OriginalSlotId},{actor.EdgeIndex},{Number(actor.Height)},{actor.State}"));
        string spikes = string.Join(";", game.CurrentLevel.Spikes.Select(actor =>
            $"{actor.EdgeIndex},{Number(actor.Height)}"));
        return $"{tick}|{game.State}|{game.Player.Lives}|{game.Player.EdgeIndex}|" +
            $"{Number(game.Player.EdgePosition)}|{Number(game.Player.Depth)}|" +
            $"{game.Score.Score}|{game.CurrentLevel.RemainingEnemies}|" +
            $"{game.CurrentLevel.ReserveEggs}|{game.EnemyBullets.Count}|" +
            $"{tankers}|{spikers}|{flippers}|{bullets}|{eggs}|{spikes}|" +
            $"{game.SuperZapperChargesRemaining}|{game.EnemyFiringOpportunityHz:R}";
    }

    private sealed record PassivityRun(
        IReadOnlyList<int> RandomCallCounts,
        IReadOnlyList<string> GameplayFrames,
        int CapturedFiringEvents);

    private static string EventKey(AdaptiveActorEvent evt) =>
        $"{evt.Tick}|{evt.Kind}|{evt.Species}|{evt.ActorId}|{evt.Lane}|" +
        $"{evt.Height:0.###}|{evt.State}|{evt.TerminationReason}|" +
        $"{evt.CorrelatedProjectileId}|{evt.GameplayIdentity}|" +
        $"{evt.ConfirmedSource}|{evt.IntervalSincePriorShotTicks}|" +
        $"{evt.ConfiguredFiringCadenceHz}";

    private sealed record MixedEnemyProbe(
        TempestGame Game,
        AdaptiveActorEventObserver Observer,
        AlwaysSuccessfulRandom Random);

    private sealed class AlwaysSuccessfulRandom : Random
    {
        public int PressureRolls { get; private set; }

        public override int Next(int minValue, int maxValue)
        {
            if (minValue == 0 && maxValue == 256)
            {
                PressureRolls++;
                return 255;
            }
            return minValue;
        }

        public override double NextDouble() => 0;
    }

    private sealed class CountingRandom(int seed) : Random
    {
        private readonly Random inner = new(seed);

        public int Calls { get; private set; }

        public override int Next(int minValue, int maxValue)
        {
            Calls++;
            return inner.Next(minValue, maxValue);
        }

        public override double NextDouble()
        {
            Calls++;
            return inner.NextDouble();
        }
    }
}
