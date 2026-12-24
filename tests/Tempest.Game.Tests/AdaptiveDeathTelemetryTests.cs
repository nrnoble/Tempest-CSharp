using System.Reflection;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Systems;
using Xunit;
using Xunit.Abstractions;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class AdaptiveDeathTelemetryTests(ITestOutputHelper output)
{
    [Fact]
    public void EnemyProjectileDeathUsesProductionCollisionSource()
    {
        TempestGame game = new(
            random: new Random(4225),
            startingLives: 20,
            startingProductionLevel: 1);
        game.EnablePlayerDeathTelemetryCapture();
        Flipper source = new(game.Player.EdgeIndex, Level.Depth - 20);
        EnemyBullet projectile = new(
            game.Player.EdgeIndex,
            Level.Depth - 5);
        InvokePrivate(game, "RecordEnemyFired", source, projectile);
        AddEnemyBullet(game, projectile);

        game.RunOneStep();

        Assert.Equal(LevelState.PlayerDying, game.State);
        PlayerDeathCauseDiagnostic death =
            Assert.IsType<PlayerDeathCauseDiagnostic>(game.LastPlayerDeathCause);
        Assert.Equal(PlayerDeathCauseKind.EnemyProjectile, death.Cause);
        Assert.Equal(nameof(Flipper), death.ResponsibleActorKind);
        Assert.Equal(nameof(Flipper), death.ProjectileSourceKind);
        Assert.StartsWith("projectile:", death.ProjectileIdentity);
        Assert.NotNull(death.ProjectileSourceIdentity);
        Assert.Equal(game.Player.EdgeIndex, death.ResponsibleLane);
    }

    [Fact]
    public void DirectDevelopmentKillRemainsExplicitlyUnknown()
    {
        TempestGame game = new(
            random: new Random(4225),
            startingLives: 20,
            startingProductionLevel: 1);
        game.EnablePlayerDeathTelemetryCapture();

        InvokePrivate(game, "KillPlayer");

        PlayerDeathCauseDiagnostic death =
            Assert.IsType<PlayerDeathCauseDiagnostic>(game.LastPlayerDeathCause);
        Assert.Equal(PlayerDeathCauseKind.Unknown, death.Cause);
        Assert.Null(death.ResponsibleActorKind);
        Assert.Null(death.ProjectileSourceIdentity);
        Assert.Equal(1, game.PlayerDeathCauseSequence);
    }

    [Fact]
    public void PlayerShotProjectileInterceptionUsesProductionCollision()
    {
        TempestGame game = new(
            random: new Random(4225),
            startingLives: 20,
            startingProductionLevel: 1);
        game.EnablePlayerDeathTelemetryCapture();
        Tanker source = new(game.Player.EdgeIndex, originalSlotId: 3);
        EnemyBullet projectile = new(game.Player.EdgeIndex, 120);
        InvokePrivate(game, "RecordEnemyFired", source, projectile);
        AddEnemyBullet(game, projectile);
        Shot shot = new() { EdgeIndex = game.Player.EdgeIndex, Height = 118 };
        GetPrivateList<Shot>(game, "shots").Add(shot);

        game.RunOneStep();

        PlayerShotProjectileInterceptionDiagnostic interception =
            Assert.Single(game.PlayerShotProjectileInterceptions);
        Assert.Equal(game.Player.EdgeIndex, interception.Lane);
        Assert.Equal(nameof(Tanker), interception.ProjectileSourceKind);
        Assert.Equal("tanker:3", interception.ProjectileSourceIdentity);
        Assert.DoesNotContain(projectile, game.EnemyBullets);
    }

    [Fact]
    public void ControllerHistoryUsesGlobalAndLevelRelativeTicksAndStaysBounded()
    {
        VisibleAdaptivePlayerController controller = new(
            4225,
            SilentAudioEvents.Instance,
            captureDeathTelemetry: true);
        int desiredTicks = VisibleAdaptivePlayerController.DeathTelemetryHistoryCapacity + 25;

        while (controller.IsActive && controller.Ticks < desiredTicks)
            controller.Step();

        IReadOnlyList<AdaptivePlayerControllerDecision> history =
            controller.RecentControllerDecisions;
        Assert.Equal(
            VisibleAdaptivePlayerController.DeathTelemetryHistoryCapacity,
            history.Count);
        Assert.Equal(controller.Ticks - history.Count, history[0].GlobalTick);
        Assert.Equal(controller.Ticks - 1, history[^1].GlobalTick);
        Assert.Equal(
            history.Count - 1,
            history[^1].GlobalTick - history[0].GlobalTick);
        Assert.All(history, decision =>
            Assert.Equal(decision.GlobalTick, decision.LevelRelativeTick));
    }

    [Fact]
    public void OptInTelemetryDoesNotChangeDeterministicAdaptiveGameplay()
    {
        const int maximumTicks = 1_000;
        VisibleAdaptivePlayerController withoutTelemetry = RunController(
            captureDeathTelemetry: false,
            maximumTicks);
        VisibleAdaptivePlayerController withTelemetry = RunController(
            captureDeathTelemetry: true,
            maximumTicks);

        Assert.Equal(withoutTelemetry.Outcome, withTelemetry.Outcome);
        Assert.Equal(withoutTelemetry.Ticks, withTelemetry.Ticks);
        Assert.Equal(
            withoutTelemetry.HighestDisplayedLevelReached,
            withTelemetry.HighestDisplayedLevelReached);
        Assert.Equal(
            withoutTelemetry.Game.CurrentLevel.Configuration.DisplayedLevel,
            withTelemetry.Game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(
            withoutTelemetry.Game.State,
            withTelemetry.Game.State);
        Assert.Equal(
            withoutTelemetry.Game.Player.Lives,
            withTelemetry.Game.Player.Lives);
        Assert.Equal(
            withoutTelemetry.Game.Score.Score,
            withTelemetry.Game.Score.Score);
        Assert.Equal(
            CaptureGameplayState(withoutTelemetry.Game),
            CaptureGameplayState(withTelemetry.Game));
        Assert.Equal(
            CapturePolicyState(withoutTelemetry.Policy),
            CapturePolicyState(withTelemetry.Policy));
        Assert.Empty(withoutTelemetry.DeathEvents);
        Assert.Empty(withoutTelemetry.RecentControllerDecisions);
        Assert.Equal(
            VisibleAdaptivePlayerController.DeathTelemetryHistoryCapacity,
            withTelemetry.RecentControllerDecisions.Count);
    }

    [Fact]
    public void DeathTelemetryDoesNotConsumeGameplayRandomNumbers()
    {
        (int Calls, string State) withoutTelemetry =
            RunTelemetryRandomProbe(captureTelemetry: false);
        (int Calls, string State) withTelemetry =
            RunTelemetryRandomProbe(captureTelemetry: true);

        Assert.Equal(withoutTelemetry.Calls, withTelemetry.Calls);
        Assert.Equal(withoutTelemetry.State, withTelemetry.State);
    }

    [Fact]
    public void HeadlessRunnerReportsAnExplicitWallClockTimeout()
    {
        HeadlessAdaptiveCampaignRunResult result =
            new HeadlessAdaptiveCampaignRunner().Run(
                4225,
                startingLevel: 1,
                TimeSpan.FromTicks(1),
                startingLives: 20);

        Assert.Equal(
            HeadlessAdaptiveCampaignStopReason.WallClockTimeout,
            result.StopReason);
        Assert.Equal(0, result.TotalSimulationTicks);
        Assert.Equal(20, result.FinalLives);
        Assert.Empty(result.DeathEvents);
    }

    [Fact]
    [Trait("Category", "AdaptiveFullCampaignTelemetry")]
    public void FullCampaignSeed4225RunsTwiceWithMatchingDeathTelemetry()
    {
        HeadlessAdaptiveCampaignRunner runner = new();
        TimeSpan timeout = TimeSpan.FromMinutes(8);
        HeadlessAdaptiveCampaignRunResult first =
            runner.Run(4225, startingLevel: 1, timeout, startingLives: 20);
        HeadlessAdaptiveCampaignRunResult repeated =
            runner.Run(4225, startingLevel: 1, timeout, startingLives: 20);

        output.WriteLine(
            $"HEADLESS-CAMPAIGN seed=4225; stop={first.StopReason}; " +
            $"ticks={first.TotalSimulationTicks}; " +
            $"simulatedSeconds={first.SimulatedGameplaySeconds:0.###}; " +
            $"elapsedSeconds={first.WallClockElapsed.TotalSeconds:0.###}; " +
            $"level={first.FinalDisplayedLevel}; score={first.FinalScore}; " +
            $"lives={first.FinalLives}; deaths={first.DeathCount}");
        foreach (AdaptivePlayerDeathEvent death in first.DeathEvents)
        {
            output.WriteLine(
                $"DEATH level={death.DisplayedLevel}; tick={death.GlobalTick}; " +
                $"levelTick={death.LevelRelativeTick}; cause={death.ProductionCause.Cause}; " +
                $"detail={death.ProductionCause.Detail}; actor={death.ProductionCause.ResponsibleActorKind}; " +
                $"source={death.ProductionCause.ProjectileSourceKind}:{death.ProductionCause.ProjectileSourceIdentity}; " +
                $"blasterLane={death.BlasterLane}; threatLane={death.ProductionCause.ResponsibleLane}; " +
                $"shots={death.ActivePlayerShotCount}/{death.PlayerShotLimit}; " +
                $"reload={death.PlayerShotReloadTicksRemaining}; zappers={death.SuperZapperCharges}; " +
                $"target={death.SelectedTargetKind}; " +
                $"input={death.IntendedInput}; tankerAttempt={death.TankerAttack.AttemptObserved}; " +
                $"tankerActive={death.TankerAttack.ActiveAtDeath}; " +
                $"tankerTicks={death.TankerAttack.FirstAttemptTick}-{death.TankerAttack.LastAttemptTick}; " +
                $"tankerFire={death.TankerAttack.FireCommandTicks}; " +
                $"tankerCapacity={death.TankerAttack.CapacityConstrainedTicks}; " +
                $"tankerReload={death.TankerAttack.ReloadConstrainedTicks}; " +
                $"tankerProjectileTicks={death.TankerAttack.EnemyProjectilesPresentDuringAttackTicks}; " +
                $"tankerShotTicks={death.TankerAttack.TankerProjectilesPresentDuringAttackTicks}; " +
                $"tankerProjectilePeak={death.TankerAttack.MaximumEnemyProjectilesInTankerLane}; " +
                $"tankerInterceptionTicks={death.TankerAttack.PlayerShotInterceptionTicks}; " +
                $"tankerInterceptions={death.TankerAttack.PlayerShotInterceptions}; " +
                $"tankerPlanShots={death.TankerAttack.LastCommittedShots}/" +
                $"{death.TankerAttack.LastPlannedShots}; " +
                $"tankerHeight={death.TankerAttack.MinimumObservedTargetHeight}-" +
                $"{death.TankerAttack.MaximumObservedTargetHeight}; " +
                $"history={death.PrecedingDecisions.Count}");
        }

        Assert.Equal(
            HeadlessAdaptiveCampaignStopReason.CompletedThroughTerminalLevel,
            first.StopReason);
        Assert.Equal(first.StopReason, repeated.StopReason);
        Assert.Equal(first.TotalSimulationTicks, repeated.TotalSimulationTicks);
        Assert.Equal(first.FinalDisplayedLevel, repeated.FinalDisplayedLevel);
        Assert.Equal(
            first.HighestDisplayedLevelReached,
            repeated.HighestDisplayedLevelReached);
        Assert.Equal(first.FinalScore, repeated.FinalScore);
        Assert.Equal(first.FinalLives, repeated.FinalLives);
        Assert.DoesNotContain(
            first.DeathEvents,
            death =>
                death.ProductionCause.Cause ==
                PlayerDeathCauseKind.Fuseball);
        Assert.Equal(
            first.DeathEvents.Select(DeathSignature),
            repeated.DeathEvents.Select(DeathSignature));
        Assert.All(first.DeathEvents, death =>
        {
            Assert.InRange(
                death.PrecedingDecisions.Count,
                1,
                VisibleAdaptivePlayerController.DeathTelemetryHistoryCapacity);
            Assert.Equal(death.GlobalTick, death.PrecedingDecisions[^1].GlobalTick);
            Assert.NotEqual(PlayerDeathCauseKind.OtherProductionCollision, death.ProductionCause.Cause);
            Assert.Equal(death.LivesBefore - 1, death.LivesAfter);
            Assert.Equal(
                death.BlasterLane,
                death.ProductionCause.ResponsibleLane);
        });
    }

    private static VisibleAdaptivePlayerController RunController(
        bool captureDeathTelemetry,
        int maximumTicks)
    {
        VisibleAdaptivePlayerController controller = new(
            4225,
            SilentAudioEvents.Instance,
            captureDeathTelemetry: captureDeathTelemetry,
            startingLives: 20);
        while (controller.IsActive && controller.Ticks < maximumTicks)
            controller.Step();
        return controller;
    }

    private static string CaptureGameplayState(TempestGame game) =>
        string.Join(
            "|",
            game.State,
            game.CurrentLevel.Configuration.DisplayedLevel,
            game.Player.EdgeIndex,
            game.Player.EdgePosition,
            game.Player.Depth,
            game.Player.Lives,
            game.Score.Score,
            game.SuperZapperChargesRemaining,
            game.Shots.Count,
            game.EnemyBullets.Count,
            game.Flippers.Count,
            game.Tankers.Count,
            game.Spikers.Count,
            game.Fuseballs.Count,
            game.Pulsars.Count,
            game.CurrentLevel.ReserveEggs);

    private static string CapturePolicyState(AdaptiveOffensivePlayerPolicy policy) =>
        string.Join(
            "|",
            policy.ProjectileDefenseFireCount,
            policy.OffensiveFireCount,
            policy.DefensiveMoveCount,
            policy.EmergencyZapperCount,
            policy.OffensiveZapperCount,
            policy.ManeuverReplanCount,
            policy.TargetSwitchCount,
            policy.FuseballAttackCommitCount,
            policy.SpikerAttackCommitCount,
            policy.RimFlipperAttackCommitCount);

    private static (int Calls, string State) RunTelemetryRandomProbe(
        bool captureTelemetry)
    {
        CountingRandom random = new(4225);
        TempestGame game = new(
            random: random,
            startingLives: 20,
            startingProductionLevel: 1);
        if (captureTelemetry)
            game.EnablePlayerDeathTelemetryCapture();
        for (int tick = 0; tick < 1_200; tick++)
            game.RunOneStep();
        return (
            random.Calls,
            CaptureGameplayState(game));
    }

    private static string DeathSignature(AdaptivePlayerDeathEvent death) =>
        string.Join(
            "|",
            death.GlobalTick,
            death.LevelRelativeTick,
            death.DisplayedLevel,
            death.ProductionCause.Cause,
            death.ProductionCause.ProjectileSourceIdentity,
            death.ProductionCause.ResponsibleActorIdentity,
            death.ProductionCause.ResponsibleLane,
            death.ProductionCause.ResponsibleDepth,
            death.LivesBefore,
            death.LivesAfter,
            death.IntendedInput,
            death.ActualInput);

    private static object? InvokePrivate(
        object instance,
        string methodName,
        params object[] arguments) =>
        instance.GetType().GetMethod(
            methodName,
            BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(
            instance, arguments);

    private static void AddEnemyBullet(TempestGame game, EnemyBullet bullet)
    {
        GetPrivateList<EnemyBullet>(game, "enemyBullets").Add(bullet);
        GetPrivateList<object>(game, "developmentCollisionOrder").Add(bullet);
    }

    private static List<T> GetPrivateList<T>(object instance, string fieldName) =>
        (List<T>)(instance.GetType().GetField(
            fieldName,
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(instance) ??
            throw new InvalidOperationException($"Field '{fieldName}' was null."));

    private sealed class CountingRandom(int seed) : Random(seed)
    {
        public int Calls { get; private set; }

        public override int Next()
        {
            Calls++;
            return base.Next();
        }

        public override int Next(int maxValue)
        {
            Calls++;
            return base.Next(maxValue);
        }

        public override int Next(int minValue, int maxValue)
        {
            Calls++;
            return base.Next(minValue, maxValue);
        }

        public override double NextDouble()
        {
            Calls++;
            return base.NextDouble();
        }

        public override float NextSingle()
        {
            Calls++;
            return base.NextSingle();
        }
    }
}
