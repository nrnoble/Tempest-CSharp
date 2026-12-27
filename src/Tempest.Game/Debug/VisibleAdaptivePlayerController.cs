using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Systems;

namespace Tempest.Game.Debug;

public enum VisibleAdaptiveRunOutcome
{
    Running,
    CompletedThroughTerminalLevel,
    GameOver,
    Timeout
}

public sealed class VisibleAdaptivePlayerController
{
    public const int DeathTelemetryHistoryCapacity = 160;
    public const int DefaultStartingLevel = 1;
    public const int TerminalLevel = 99;
    public const int StartingLives = 3;
    public const int DefaultRandomSeed = 4225;
    public const int MaximumTicksPerLevel = 12_000;
    public const int MaximumTicks =
        MaximumTicksPerLevel * (TerminalLevel - DefaultStartingLevel + 1);

    private readonly AdaptiveOffensivePlayerPolicy policy;
    private readonly Queue<AdaptivePlayerControllerDecision> telemetryHistory = new();
    private readonly List<AdaptivePlayerDeathEvent> deathEvents = [];
    private readonly bool captureDeathTelemetry;
    private readonly bool boundedCampaign;
    private int levelTicks;
    private int lastDisplayedLevel;

    public TempestGame Game { get; }
    public GameplayStartupConfiguration StartupConfiguration { get; }
    public int RandomSeed { get; }
    public int StartingLevel { get; }
    public int EndingLevel { get; }
    public int MaximumTicksForRun { get; }
    public AdaptiveOffensivePlayerPolicy Policy => policy;
    public bool IsActive => Outcome == VisibleAdaptiveRunOutcome.Running;
    public int Ticks { get; private set; }
    internal int LevelTicks => levelTicks;
    public PlayerInput LastInput { get; private set; }
    public bool LastRestartPressed { get; private set; }
    public AdaptiveOffensiveSnapshot? LastSnapshot { get; private set; }
    public int HighestDisplayedLevelReached { get; private set; }
    public VisibleAdaptiveRunOutcome Outcome { get; private set; }
    public IReadOnlyList<AdaptivePlayerControllerDecision> RecentControllerDecisions =>
        Array.AsReadOnly(telemetryHistory.ToArray());
    public IReadOnlyList<AdaptivePlayerDeathEvent> DeathEvents =>
        Array.AsReadOnly(deathEvents.ToArray());

    public VisibleAdaptivePlayerController(
        int randomSeed, IAudioEvents audioEvents,
        AdaptiveOffensivePlayerPolicy? policy = null,
        bool captureDeathTelemetry = false,
        bool boundedCampaign = false,
        int startingLives = StartingLives,
        int endingLevel = TerminalLevel)
        : this(
            randomSeed, audioEvents, DefaultStartingLevel, policy,
            captureDeathTelemetry, boundedCampaign, startingLives, endingLevel)
    {
    }

    public VisibleAdaptivePlayerController(
        int randomSeed, IAudioEvents audioEvents, int startingLevel,
        AdaptiveOffensivePlayerPolicy? policy = null,
        bool captureDeathTelemetry = false,
        bool boundedCampaign = false,
        int startingLives = StartingLives,
        int endingLevel = TerminalLevel)
    {
        if (randomSeed < 0)
            throw new ArgumentOutOfRangeException(nameof(randomSeed));
        if (startingLevel < DefaultStartingLevel ||
            startingLevel > TerminalLevel)
            throw new ArgumentOutOfRangeException(
                nameof(startingLevel),
                $"The visible Test Player starting level must be from " +
                $"{DefaultStartingLevel} through {TerminalLevel}.");
        if (endingLevel < DefaultStartingLevel ||
            endingLevel > TerminalLevel)
            throw new ArgumentOutOfRangeException(nameof(endingLevel));
        if (startingLevel > endingLevel)
            throw new ArgumentException(
                "The ending level cannot precede the starting level.",
                nameof(endingLevel));
        if (startingLives <= 0)
            throw new ArgumentOutOfRangeException(nameof(startingLives));
        ArgumentNullException.ThrowIfNull(audioEvents);

        RandomSeed = randomSeed;
        StartingLevel = startingLevel;
        EndingLevel = endingLevel;
        this.boundedCampaign = boundedCampaign;
        // Only bounded headless campaigns use the configurable boundary and matching tick budget.
        MaximumTicksForRun = boundedCampaign
            ? MaximumTicksPerLevel * (EndingLevel - StartingLevel + 1)
            : int.MaxValue;
        this.policy = policy ?? new AdaptiveOffensivePlayerPolicy();
        this.captureDeathTelemetry = captureDeathTelemetry;
        StartupConfiguration = new(
            StartingLevel, startingLives, 1.0, RandomSeed);
        Game = boundedCampaign
            ? new TempestGame(
                random: new Random(randomSeed),
                startingLives: startingLives,
                audioEvents: audioEvents,
                startingProductionLevel: StartingLevel,
                terminalDisplayedLevel: EndingLevel,
                invincible: false)
            : new TempestGame(
                StartupConfiguration,
                audioEvents: audioEvents,
                invincible: false);
        if (captureDeathTelemetry)
            Game.EnablePlayerDeathTelemetryCapture();
        lastDisplayedLevel =
            Game.CurrentLevel.Configuration.DisplayedLevel;
        HighestDisplayedLevelReached = lastDisplayedLevel;
    }

    public int Step(PlayerInputRecorder? recorder = null)
    {
        if (!IsActive)
            return 0;
        if (recorder is not null &&
            recorder.StartupConfiguration != StartupConfiguration)
            throw new ArgumentException(
                "Visible adaptive recording metadata must match the controller startup.",
                nameof(recorder));

        int livesBeforeStep = Game.Player.Lives;
        AdaptiveOffensiveSnapshot snapshot =
            AdaptiveOffensiveSnapshot.Capture(Game, Ticks);
        LastSnapshot = snapshot;
        PlayerInput intended = policy.GetInput(snapshot, Game.CurrentLevel);
        (PlayerInput gated, bool restartPressed) =
            GameplayPlaybackSession.ApplyPlaybackInputGates(
                Game, new PlayerInputFrame(Ticks, intended));
        LastInput = gated;
        LastRestartPressed = restartPressed;
        // Capture before simulation so an exception still leaves the failing input replayable.
        recorder?.CaptureTick(Ticks, gated, restartPressed);
        if (captureDeathTelemetry)
            RecordDecision(snapshot, intended, gated);
        long deathCauseSequenceBeforeStep = Game.PlayerDeathCauseSequence;
        Game.RunOneStep(gated, restartPressed);
        if (captureDeathTelemetry)
            CompleteCurrentDecisionTelemetry();
        if (captureDeathTelemetry &&
            Game.PlayerDeathCauseSequence != deathCauseSequenceBeforeStep &&
            Game.LastPlayerDeathCause is { } cause)
            RecordDeath(cause, snapshot, intended, gated, livesBeforeStep);
        Ticks++;
        levelTicks++;
        if (captureDeathTelemetry &&
            Game.Player.Lives < livesBeforeStep)
            CompletePendingDeath(Game.Player.Lives);

        int displayedLevel =
            Game.CurrentLevel.Configuration.DisplayedLevel;
        if (displayedLevel != lastDisplayedLevel)
        {
            if (displayedLevel != lastDisplayedLevel + 1)
                throw new InvalidOperationException(
                    "Visible adaptive play skipped a campaign level.");
            lastDisplayedLevel = displayedLevel;
            HighestDisplayedLevelReached = Math.Max(
                HighestDisplayedLevelReached, displayedLevel);
            levelTicks = 0;
        }

        if (Game.GameOver)
            Outcome = VisibleAdaptiveRunOutcome.GameOver;
        else if (boundedCampaign)
        {
            if (displayedLevel > EndingLevel)
                throw new InvalidOperationException(
                    "Visible adaptive play entered a level beyond its terminal boundary.");
            if (Game.LevelComplete &&
                displayedLevel == EndingLevel)
                Outcome = VisibleAdaptiveRunOutcome.CompletedThroughTerminalLevel;
            else if (Ticks >= MaximumTicksForRun ||
                     levelTicks >= MaximumTicksPerLevel)
                Outcome = VisibleAdaptiveRunOutcome.Timeout;
        }

        return 1;
    }

    internal void SetAudioEvents(IAudioEvents audioEvents)
    {
        ArgumentNullException.ThrowIfNull(audioEvents);
        Game.SetAudioEvents(audioEvents);
    }

    private void RecordDecision(
        AdaptiveOffensiveSnapshot snapshot,
        PlayerInput intendedInput,
        PlayerInput actualInput)
    {
        telemetryHistory.Enqueue(new AdaptivePlayerControllerDecision(
            Ticks,
            levelTicks,
            snapshot.DisplayedLevel,
            snapshot.PlayerLane,
            snapshot.PlayerLanePosition,
            snapshot.PlayerDepth,
            Game.Score.Score,
            snapshot.Lives,
            snapshot.SuperZapperChargesRemaining,
            snapshot.PlayerShotAvailable,
            snapshot.PlayerShotCapacityAvailable,
            snapshot.PlayerShotReloadTicksRemaining,
            snapshot.PlayerShotLimit,
            snapshot.PlayerShots,
            policy.SelectedTargetKind,
            policy.ActiveManeuver,
            intendedInput,
            actualInput,
            CaptureRelevantThreats(snapshot),
            Array.AsReadOnly(
                Game.PlayerShotProjectileInterceptions.ToArray())));
        while (telemetryHistory.Count > DeathTelemetryHistoryCapacity)
            telemetryHistory.Dequeue();
    }

    private IReadOnlyList<AdaptivePlayerThreatDiagnostic> CaptureRelevantThreats(
        AdaptiveOffensiveSnapshot snapshot)
    {
        int? targetLane = policy.ActiveManeuver?.DestinationLane;
        List<AdaptivePlayerThreatDiagnostic> threats = [];
        bool Include(int lane) =>
            lane == snapshot.PlayerLane ||
            targetLane == lane ||
            Game.CurrentLevel.TryGetAdjacentLane(
                snapshot.PlayerLane, -1, out int previous) &&
                previous == lane ||
            Game.CurrentLevel.TryGetAdjacentLane(
                snapshot.PlayerLane, 1, out int next) &&
                next == lane;

        foreach (AdaptiveOffensiveEnemyBullet bullet in snapshot.EnemyBullets)
        {
            if (!Include(bullet.Lane))
                continue;
            threats.Add(new(
                "EnemyProjectile",
                bullet.SourceIdentity is null
                    ? $"projectile:{bullet.CollisionOrder}"
                    : $"projectile:{bullet.CollisionOrder}<-{bullet.SourceIdentity}",
                bullet.Lane,
                bullet.Height,
                bullet.SourceKind,
                true));
        }
        foreach (AdaptiveOffensiveFlipper flipper in snapshot.Flippers)
        {
            if (!Include(flipper.Lane))
                continue;
            threats.Add(new(
                "Flipper",
                $"flipper:{flipper.Identity}",
                flipper.Lane,
                flipper.Height,
                flipper.State.ToString(),
                flipper.FiringEligible));
        }
        foreach (AdaptiveOffensiveTanker tanker in snapshot.Tankers)
        {
            if (!Include(tanker.Lane))
                continue;
            threats.Add(new(
                "Tanker",
                $"tanker:{tanker.Identity}",
                tanker.Lane,
                tanker.Height,
                tanker.State.ToString(),
                tanker.FiringEligible));
        }
        foreach (AdaptiveOffensiveFuseball fuseball in snapshot.Fuseballs)
        {
            if (!Include(fuseball.Lane))
                continue;
            threats.Add(new(
                "Fuseball",
                $"fuseball:{fuseball.Identity}",
                fuseball.Lane,
                fuseball.Height,
                fuseball.State.ToString(),
                false));
        }
        foreach (AdaptiveOffensiveSpiker spiker in snapshot.Spikers)
        {
            if (!Include(spiker.Lane))
                continue;
            threats.Add(new(
                "Spiker",
                $"spiker:{spiker.Identity}",
                spiker.Lane,
                spiker.Height,
                spiker.State.ToString(),
                spiker.FiringEligible));
        }
        foreach (AdaptiveOffensivePulsar pulsar in snapshot.Pulsars)
        {
            if (!Include(pulsar.Lane))
                continue;
            threats.Add(new(
                "Pulsar",
                $"pulsar:{pulsar.Identity}",
                pulsar.Lane,
                pulsar.Height,
                pulsar.State.ToString(),
                false));
        }
        foreach (AdaptiveOffensiveSpike spike in snapshot.Spikes)
        {
            if (!Include(spike.Lane))
                continue;
            threats.Add(new(
                "Spike",
                $"spike:{spike.CollisionOrder}",
                spike.Lane,
                spike.Height,
                null,
                false));
        }
        return threats;
    }

    private void RecordDeath(
        PlayerDeathCauseDiagnostic productionCause,
        AdaptiveOffensiveSnapshot snapshot,
        PlayerInput intendedInput,
        PlayerInput actualInput,
        int livesBefore)
    {
        AdaptivePlayerControllerDecision[] history =
            telemetryHistory.ToArray();
        deathEvents.Add(new AdaptivePlayerDeathEvent(
            Ticks,
            levelTicks,
            snapshot.DisplayedLevel,
            productionCause,
            Game.Player.EdgeIndex,
            Game.Player.EdgePosition,
            Game.Player.Depth,
            Game.Score.Score,
            livesBefore,
            null,
            snapshot.SuperZapperChargesRemaining,
            snapshot.PlayerShots.Count,
            snapshot.PlayerShotCapacityAvailable,
            snapshot.PlayerShotReloadTicksRemaining,
            snapshot.PlayerShotLimit,
            policy.SelectedTargetKind,
            policy.ActiveManeuver,
            intendedInput,
            actualInput,
            CreateTankerObservation(history),
            Array.AsReadOnly(history),
            history[^1].RelevantThreats));
    }

    private static AdaptiveTankerAttackObservation CreateTankerObservation(
        IReadOnlyList<AdaptivePlayerControllerDecision> history)
    {
        AdaptivePlayerControllerDecision[] attempts = history
            .Where(decision =>
                decision.ActiveManeuver?.TargetKind ==
                AdaptiveOffensiveTargetKind.Tanker)
            .ToArray();
        if (attempts.Length == 0)
            return new(
                false, false, null, null, 0, 0, 0, 0, 0, 0, 0, 0,
                null, null,
                null, null, 0);

        int? targetIdentity = attempts.Last().ActiveManeuver?.TargetIdentity;
        float[] targetHeights = attempts
            .SelectMany(decision => decision.RelevantThreats
                .Where(threat =>
                    threat.Kind == "Tanker" &&
                    threat.Identity == $"tanker:{targetIdentity}")
                .Select(threat => threat.Depth))
            .Distinct()
            .ToArray();
        return new(
            true,
            attempts[^1].GlobalTick == history[^1].GlobalTick,
            attempts[0].GlobalTick,
            attempts[^1].GlobalTick,
            attempts.Count(decision => decision.IntendedInput.Fire),
            attempts.Count(decision =>
                !decision.PlayerShotCapacityAvailable),
            attempts.Count(decision =>
                decision.PlayerShotReloadTicksRemaining > 0),
            attempts.Count(decision =>
                decision.RelevantThreats.Any(
                    threat => threat.Kind == "EnemyProjectile")),
            attempts.Count(decision =>
                decision.RelevantThreats.Any(
                    threat =>
                        threat.Kind == "EnemyProjectile" &&
                        threat.State == nameof(Tanker))),
            attempts.Max(decision =>
                decision.RelevantThreats.Count(threat =>
                    threat.Kind == "EnemyProjectile" &&
                    threat.Lane ==
                    decision.ActiveManeuver?.DestinationLane)),
            attempts.Count(decision =>
                decision.PlayerShotProjectileInterceptions.Count > 0),
            attempts.Sum(decision =>
                decision.PlayerShotProjectileInterceptions.Count),
            attempts[^1].ActiveManeuver?.PlannedShots,
            attempts[^1].ActiveManeuver?.CommittedShots,
            targetHeights.Length == 0 ? null : targetHeights.Min(),
            targetHeights.Length == 0 ? null : targetHeights.Max(),
            targetHeights.Length);
    }

    private void CompletePendingDeath(int livesAfter)
    {
        int index = deathEvents.FindLastIndex(death => death.LivesAfter is null);
        if (index >= 0)
            deathEvents[index] = deathEvents[index] with
            {
                LivesAfter = livesAfter
            };
    }

    private void CompleteCurrentDecisionTelemetry()
    {
        if (telemetryHistory.Count == 0)
            return;
        AdaptivePlayerControllerDecision[] decisions =
            telemetryHistory.ToArray();
        decisions[^1] = decisions[^1] with
        {
            PlayerShotProjectileInterceptions =
                Array.AsReadOnly(
                    Game.PlayerShotProjectileInterceptions.ToArray())
        };
        telemetryHistory.Clear();
        foreach (AdaptivePlayerControllerDecision decision in decisions)
            telemetryHistory.Enqueue(decision);
    }

    public string GetCompletionMessage() => Outcome switch
    {
        VisibleAdaptiveRunOutcome.CompletedThroughTerminalLevel =>
            $"Visible adaptive Test Player completed Levels {StartingLevel}-{EndingLevel} " +
            $"with seed {RandomSeed} in {Ticks} simulation ticks and " +
            $"{Game.Player.Lives} lives.",
        VisibleAdaptiveRunOutcome.GameOver =>
            $"Visible adaptive Test Player seed {RandomSeed} reached Game Over after " +
            $"{Ticks} simulation ticks " +
            $"at Level {Game.CurrentLevel.Configuration.DisplayedLevel}.",
        VisibleAdaptiveRunOutcome.Timeout =>
            $"Visible adaptive Test Player seed {RandomSeed} stopped at its bounded limit after " +
            $"{Ticks} simulation ticks " +
            $"at Level {Game.CurrentLevel.Configuration.DisplayedLevel}.",
        _ => "Visible adaptive Test Player is still running."
    };
}
