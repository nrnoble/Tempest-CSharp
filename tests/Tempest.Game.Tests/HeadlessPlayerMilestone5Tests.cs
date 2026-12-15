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
