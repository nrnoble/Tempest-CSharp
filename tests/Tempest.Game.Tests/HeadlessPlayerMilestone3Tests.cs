using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Xunit;

namespace Tempest.Game.Tests;

public sealed record AdaptiveSeedBankEntry(
    int Seed,
    AdaptiveLevelScenario Scenario,
    AdaptiveRunOutcome? ExpectedOutcome,
    string Provenance);

public static class AdaptiveFixedSeedBank
{
    public static IReadOnlyList<AdaptiveSeedBankEntry> Entries { get; } =
        Array.AsReadOnly([
            new AdaptiveSeedBankEntry(
                4225,
                CreateScenario(4225),
                AdaptiveRunOutcome.Completed,
                "Milestone 2 known completion fixture"),
            new AdaptiveSeedBankEntry(
                1981,
                CreateScenario(1981),
                AdaptiveRunOutcome.GameOver,
                "Milestone 2 known difficult fixture")
        ]);

    public static AdaptiveFixedSeedBankRunner CreateRunner(
        IAdaptivePlayerPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return new AdaptiveFixedSeedBankRunner(Entries, policy);
    }

    private static AdaptiveLevelScenario CreateScenario(int seed) =>
        new(
            Level: 1,
            RandomSeed: seed,
            TickLimit: 30_000,
            BehaviorProfile: AdaptiveBehaviorProfile.CompletionFocusedLevel1,
            ZapperPolicy: SuperZapperPolicy.Disabled,
            StartingLives: Player.DefaultStartingLives,
            RimSpeedMultiplier: 1.0,
            ExistingInvincibilityDiagnostic: false,
            ScenarioId: "Level1-CompletionFocused");
}

public sealed record AdaptiveRunTelemetry(
    string ScenarioId,
    string PolicyId,
    string ScenarioMethod,
    int Level,
    int Seed,
    int TickLimit,
    bool ExistingInvincibilityDiagnostic,
    SuperZapperPolicy ZapperPolicy,
    double EnemyFiringOpportunityHz,
    AdaptiveRunOutcome Outcome,
    int Ticks,
    IReadOnlyList<AdaptiveActorEvent> Events)
{
    public IReadOnlyList<AdaptiveActorFiringHistory> ActorFiringHistories
    { get; init; } = Array.Empty<AdaptiveActorFiringHistory>();
    public int UnknownAttributionEventCount => Events.Count(evt =>
        evt.Kind == AdaptiveActorEventKind.EnemyFired &&
        !evt.ConfirmedSource);
}

public enum AdaptiveActorEventKind
{
    ActorAppeared,
    ActorStateChanged,
    ActorRimArrived,
    ActorDestroyed,
    EnemyFired,
    FiringOpportunityIneligible,
    EligibleFiringDecision,
    FiringRandomCheckRejected,
    ProjectileAllocationRejected,
    PlayerDeath,
    PlayerReconstructed,
    RunTerminated
}

public sealed record AdaptiveActorEvent(
    int Tick,
    AdaptiveActorEventKind Kind,
    string Species,
    string ActorId,
    int Lane,
    float Height,
    string? State,
    string? TerminationReason,
    string? CorrelatedProjectileId)
{
    public int? GameplayIdentity { get; init; }
    public int? CargoIdentity { get; init; }
    public string FlipperOrigin { get; init; } = "NotApplicable";
    public bool ConfirmedSource { get; init; }
    public int? IntervalSincePriorShotTicks { get; init; }
    public double? ConfiguredFiringCadenceHz { get; init; }
}

public sealed record AdaptiveActorFiringHistory(
    string ActorId,
    string PhysicalActorId,
    string Species,
    int? GameplayIdentity,
    IReadOnlyList<int> SuccessfulShotTicks,
    IReadOnlyList<int> InterShotIntervals,
    string? TerminationReason,
    bool WasDestroyed,
    bool ReachedRim,
    bool FullyObserved,
    bool EndedAtScenarioBoundary)
{
    public bool HasFired => SuccessfulShotTicks.Count > 0;
    public int SuccessfulShotCount => SuccessfulShotTicks.Count;
    public int? CargoIdentity { get; init; }
    public string FlipperOrigin { get; init; } = "NotApplicable";
    public int FirstObservedTick { get; init; }
    public int? LifetimeEndTick { get; init; }
    public int ObservedExposureDuration =>
        LifetimeEndTick is { } endTick
            ? Math.Max(0, endTick - FirstObservedTick)
            : 0;
    public int EligibleFiringDecisionCount { get; init; }
    public bool RunBoundaryCensored { get; init; }
    public bool PlayerDeathReconstructionInterrupted { get; init; }
}

public interface IAdaptiveRunObserver
{
    void ObserveStepStart(TempestGame game, int tick);
    void ObserveStepEnd(TempestGame game, int tick);
    void ObserveRunCompleted(TempestGame game, AdaptiveRunResult result);
}

public sealed class AdaptiveActorEventObserver : IAdaptiveRunObserver
{
    private readonly Dictionary<Flipper, string> flipperIds =
        new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<Egg, string> eggIds =
        new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<EnemyBullet, string> bulletIds =
        new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<Flipper, (int Lane, float Height, FlipperState State)>
        priorFlippers = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<Egg, (int Lane, float Height, EggState State)>
        priorEggs = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<EnemyBullet> priorBullets =
        new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<EnemyBullet> capturedProjectiles =
        new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<Enemy, ActorTracking> enemyActors =
        new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<Tanker, (int Lane, float Height, TankerState State)>
        priorTankers = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<Spiker, (int Lane, float Height, SpikerState State)>
        priorSpikers = new(ReferenceEqualityComparer.Instance);
    private readonly List<AdaptiveActorEvent> events = [];
    private int sourceEventIndex;
    private int nextPhysicalActorId;
    private int priorLives;
    private LevelState priorState;

    public IReadOnlyList<AdaptiveActorEvent> Events =>
        Array.AsReadOnly(events.ToArray());

    public IReadOnlyList<AdaptiveActorFiringHistory> ActorFiringHistories =>
        Array.AsReadOnly(enemyActors.Values
            .SelectMany(actor => actor.Lifetimes)
            .Select(lifetime => lifetime.ToResult())
            .OrderBy(lifetime => lifetime.ActorId, StringComparer.Ordinal)
            .ToArray());

    public IReadOnlySet<string> ActiveProjectileIds { get; private set; } =
        new HashSet<string>(StringComparer.Ordinal);

    internal static AdaptiveActorEvent CreateUnknownFiringEvent(
        int tick,
        EnemyBullet projectile,
        string projectileId) =>
        new(
            tick,
            AdaptiveActorEventKind.EnemyFired,
            "Unknown",
            "Unknown",
            projectile.EdgeIndex,
            projectile.Height,
            null,
            "Unknown",
            projectileId);

    public void ObserveStepStart(TempestGame game, int tick)
    {
        priorLives = game.Player.Lives;
        priorState = game.State;
        priorFlippers.Clear();
        foreach (Flipper flipper in game.Flippers)
        {
            GetFlipperId(flipper);
            priorFlippers[flipper] =
                (flipper.EdgeIndex, flipper.Height, flipper.State);
        }
        priorEggs.Clear();
        foreach (Egg egg in game.Eggs)
        {
            GetEggId(egg);
            priorEggs[egg] = (egg.EdgeIndex, egg.Height, egg.State);
        }
        priorBullets.Clear();
        foreach (EnemyBullet bullet in game.EnemyBullets)
        {
            GetBulletId(bullet);
            priorBullets.Add(bullet);
        }
        priorTankers.Clear();
        foreach (Tanker tanker in game.Tankers)
        {
            GetActorTracking(tanker, tick);
            priorTankers[tanker] =
                (tanker.EdgeIndex, tanker.Height, tanker.State);
        }
        priorSpikers.Clear();
        foreach (Spiker spiker in game.Spikers)
        {
            GetActorTracking(spiker, tick);
            priorSpikers[spiker] =
                (spiker.EdgeIndex, spiker.Height, spiker.State);
        }
    }

    public void ObserveStepEnd(TempestGame game, int tick)
    {
        ObserveProductionTelemetry(game, tick);

        foreach (Flipper flipper in game.Flippers)
        {
            string actorId = GetFlipperId(flipper);
            if (!priorFlippers.TryGetValue(flipper, out var before))
            {
                ActorTracking appearedTracking = GetActorTracking(flipper, tick);
                events.Add(new AdaptiveActorEvent(
                    tick, AdaptiveActorEventKind.ActorAppeared,
                    "Flipper", actorId, flipper.EdgeIndex,
                    flipper.Height, flipper.State.ToString(), null, null)
                {
                    GameplayIdentity = appearedTracking.GameplayIdentity,
                    CargoIdentity = appearedTracking.CargoIdentity,
                    FlipperOrigin = appearedTracking.FlipperOrigin
                });
                continue;
            }

            if (before.State != flipper.State)
                events.Add(new AdaptiveActorEvent(
                    tick, AdaptiveActorEventKind.ActorStateChanged,
                    "Flipper", actorId, flipper.EdgeIndex,
                    flipper.Height, flipper.State.ToString(), null, null));
            if (before.Height < Level.Depth &&
                flipper.Height >= Level.Depth)
                events.Add(new AdaptiveActorEvent(
                    tick, AdaptiveActorEventKind.ActorRimArrived,
                    "Flipper", actorId, flipper.EdgeIndex,
                    flipper.Height, flipper.State.ToString(), null, null));
        }

        foreach (Flipper flipper in priorFlippers.Keys)
        {
            if (game.Flippers.Contains(flipper))
                continue;
            var before = priorFlippers[flipper];
            events.Add(new AdaptiveActorEvent(
                tick, AdaptiveActorEventKind.ActorDestroyed,
                "Flipper", GetFlipperId(flipper), before.Lane,
                before.Height, before.State.ToString(), null, null));
        }

        foreach (Egg egg in game.Eggs)
        {
            string actorId = GetEggId(egg);
            if (!priorEggs.TryGetValue(egg, out var before))
            {
                events.Add(new AdaptiveActorEvent(
                    tick, AdaptiveActorEventKind.ActorAppeared,
                    "Egg", actorId, egg.EdgeIndex,
                    egg.Height, egg.State.ToString(), null, null));
            }
            else if (before.State != egg.State)
            {
                events.Add(new AdaptiveActorEvent(
                    tick, AdaptiveActorEventKind.ActorStateChanged,
                    "Egg", actorId, egg.EdgeIndex,
                    egg.Height, egg.State.ToString(), null, null));
            }
        }

        foreach (Egg egg in priorEggs.Keys)
        {
            if (game.Eggs.Contains(egg))
                continue;
            var before = priorEggs[egg];
            events.Add(new AdaptiveActorEvent(
                tick, AdaptiveActorEventKind.ActorDestroyed,
                "Egg", GetEggId(egg), before.Lane,
                before.Height, before.State.ToString(), null, null));
        }

        foreach (Tanker tanker in game.Tankers)
        {
            ActorTracking actor = GetActorTracking(tanker);
            EnsureCurrentLifetime(actor, isActive: tanker.State == TankerState.Climbing, startTick: tick);
            if (!priorTankers.TryGetValue(tanker, out var before))
            {
                AddActorEvent(tick, AdaptiveActorEventKind.ActorAppeared,
                    actor, tanker.EdgeIndex, tanker.Height, tanker.State.ToString());
                continue;
            }
            if (before.State != tanker.State)
                AddActorEvent(tick, AdaptiveActorEventKind.ActorStateChanged,
                    actor, tanker.EdgeIndex, tanker.Height, tanker.State.ToString());
            if (before.Height < Level.Depth && tanker.Height >= Level.Depth)
                AddActorEvent(tick, AdaptiveActorEventKind.ActorRimArrived,
                    actor, tanker.EdgeIndex, tanker.Height, tanker.State.ToString());
        }
        foreach (Tanker tanker in priorTankers.Keys)
        {
            if (!game.Tankers.Contains(tanker))
                EndUnknownLifetime(tick, tanker);
        }

        foreach (Spiker spiker in game.Spikers)
        {
            ActorTracking actor = GetActorTracking(spiker);
            EnsureCurrentLifetime(
                actor,
                isActive: spiker.State is SpikerState.Building or SpikerState.Retreating,
                startTick: tick);
            if (!priorSpikers.TryGetValue(spiker, out var before))
            {
                AddActorEvent(tick, AdaptiveActorEventKind.ActorAppeared,
                    actor, spiker.EdgeIndex, spiker.Height, spiker.State.ToString());
                continue;
            }
            if (before.State != spiker.State)
                AddActorEvent(tick, AdaptiveActorEventKind.ActorStateChanged,
                    actor, spiker.EdgeIndex, spiker.Height, spiker.State.ToString());
            if (before.Height < Level.Depth && spiker.Height >= Level.Depth)
                AddActorEvent(tick, AdaptiveActorEventKind.ActorRimArrived,
                    actor, spiker.EdgeIndex, spiker.Height, spiker.State.ToString());
        }
        foreach (Spiker spiker in priorSpikers.Keys)
        {
            if (!game.Spikers.Contains(spiker))
                EndUnknownLifetime(tick, spiker);
        }

        foreach (EnemyBullet bullet in game.EnemyBullets)
        {
            if (priorBullets.Contains(bullet))
                continue;
            if (capturedProjectiles.Contains(bullet))
                continue;
            string bulletId = GetBulletId(bullet);
            events.Add(CreateUnknownFiringEvent(tick, bullet, bulletId));
        }
        ActiveProjectileIds = new HashSet<string>(
            game.EnemyBullets.Select(GetBulletId),
            StringComparer.Ordinal);

        if (game.Player.Lives < priorLives)
        {
            events.Add(new AdaptiveActorEvent(
                tick, AdaptiveActorEventKind.PlayerDeath,
                "Player", "Player", game.Player.EdgeIndex,
                game.Player.Depth, game.State.ToString(),
                null, null));
        }
        if (priorState == LevelState.PlayerDying &&
            game.State != LevelState.PlayerDying &&
            game.Player.Lives == priorLives &&
            game.Player.Lives > 0)
        {
            events.Add(new AdaptiveActorEvent(
                tick, AdaptiveActorEventKind.PlayerReconstructed,
                "Player", "Player", game.Player.EdgeIndex,
                game.Player.Depth, game.State.ToString(),
                null, null));
        }
    }

    public void ObserveRunCompleted(
        TempestGame game,
        AdaptiveRunResult result)
    {
        EnemyLifetimeTerminationReason completionReason = result.Outcome switch
        {
            AdaptiveRunOutcome.Completed =>
                EnemyLifetimeTerminationReason.LevelCompleted,
            AdaptiveRunOutcome.Timeout =>
                EnemyLifetimeTerminationReason.ScenarioTimedOut,
            _ => EnemyLifetimeTerminationReason.GameOver
        };
        foreach (Flipper flipper in game.Flippers)
            EndLifetime(result.Ticks, flipper, completionReason);
        foreach (Tanker tanker in game.Tankers)
            EndLifetime(result.Ticks, tanker, completionReason);
        foreach (Spiker spiker in game.Spikers)
            EndLifetime(result.Ticks, spiker, completionReason);

        events.Add(new AdaptiveActorEvent(
            result.Ticks,
            AdaptiveActorEventKind.RunTerminated,
            "Run",
            $"Seed-{result.Seed}",
            game.Player.EdgeIndex,
            game.Player.Depth,
            game.State.ToString(),
            result.Outcome.ToString(),
            null));
    }

    private void ObserveProductionTelemetry(TempestGame game, int tick)
    {
        IReadOnlyList<EnemyActorTelemetryEvent> sourceEvents =
            game.EnemyActorTelemetryEvents;
        while (sourceEventIndex < sourceEvents.Count)
        {
            EnemyActorTelemetryEvent source = sourceEvents[sourceEventIndex++];
            ActorTracking actor = GetActorTracking(source.Actor, source.SimulationUpdate);
            switch (source.Kind)
            {
                case EnemyActorTelemetryEventKind.Fired:
                    EnsureCurrentLifetime(actor, IsActive(source.Actor), source.SimulationUpdate);
                    RecordFiring(tick, source, actor);
                    break;
                case EnemyActorTelemetryEventKind.FiringOpportunityIneligible:
                    EnsureCurrentLifetime(actor, IsActive(source.Actor), source.SimulationUpdate);
                    AddFiringOutcomeEvent(tick, AdaptiveActorEventKind.FiringOpportunityIneligible,
                        actor, source);
                    break;
                case EnemyActorTelemetryEventKind.EligibleFiringDecision:
                    EnsureCurrentLifetime(actor, IsActive(source.Actor), source.SimulationUpdate);
                    actor.CurrentLifetime.AddEligibleFiringDecision();
                    AddFiringOutcomeEvent(tick, AdaptiveActorEventKind.EligibleFiringDecision,
                        actor, source);
                    break;
                case EnemyActorTelemetryEventKind.FiringRandomCheckRejected:
                    EnsureCurrentLifetime(actor, IsActive(source.Actor), source.SimulationUpdate);
                    AddFiringOutcomeEvent(tick, AdaptiveActorEventKind.FiringRandomCheckRejected,
                        actor, source);
                    break;
                case EnemyActorTelemetryEventKind.ProjectileAllocationRejected:
                    EnsureCurrentLifetime(actor, IsActive(source.Actor), source.SimulationUpdate);
                    AddFiringOutcomeEvent(tick, AdaptiveActorEventKind.ProjectileAllocationRejected,
                        actor, source);
                    break;
                case EnemyActorTelemetryEventKind.LifetimeEnded:
                    if (source.TerminationReason is { } reason)
                        EndLifetime(tick, source.Actor, reason);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(source.Kind));
            }
        }
    }

    private void AddFiringOutcomeEvent(
        int tick,
        AdaptiveActorEventKind kind,
        ActorTracking actor,
        EnemyActorTelemetryEvent source)
    {
        events.Add(new AdaptiveActorEvent(
            tick,
            kind,
            actor.Species,
            actor.CurrentLifetime.ActorId,
            source.Actor.EdgeIndex,
            source.Actor.Height,
            null,
            null,
            null)
        {
            GameplayIdentity = actor.GameplayIdentity,
            CargoIdentity = actor.CargoIdentity,
            FlipperOrigin = actor.FlipperOrigin,
            ConfirmedSource = true,
            ConfiguredFiringCadenceHz = source.FiringCadenceHz
        });
    }

    private void RecordFiring(
        int tick,
        EnemyActorTelemetryEvent source,
        ActorTracking actor)
    {
        if (source.Projectile is not { } projectile)
            return;
        int? interval = actor.CurrentLifetime.AddSuccessfulShot(tick);
        string projectileId = GetBulletId(projectile);
        capturedProjectiles.Add(projectile);
        events.Add(new AdaptiveActorEvent(
            tick,
            AdaptiveActorEventKind.EnemyFired,
            actor.Species,
            actor.CurrentLifetime.ActorId,
            projectile.EdgeIndex,
            projectile.Height,
            null,
            null,
            projectileId)
        {
            GameplayIdentity = actor.GameplayIdentity,
            CargoIdentity = actor.CargoIdentity,
            FlipperOrigin = actor.FlipperOrigin,
            ConfirmedSource = true,
            IntervalSincePriorShotTicks = interval,
            ConfiguredFiringCadenceHz = source.FiringCadenceHz
        });
    }

    private void AddActorEvent(
        int tick,
        AdaptiveActorEventKind kind,
        ActorTracking actor,
        int lane,
        float height,
        string? state)
    {
        events.Add(new AdaptiveActorEvent(
            tick, kind, actor.Species,
            actor.CurrentLifetime.ActorId, lane, height,
            state, null, null)
        {
            GameplayIdentity = actor.GameplayIdentity,
            CargoIdentity = actor.CargoIdentity,
            FlipperOrigin = actor.FlipperOrigin
        });
    }

    private void EndUnknownLifetime(int tick, Enemy actor)
    {
        ActorTracking tracking = GetActorTracking(actor);
        if (tracking.CurrentLifetime.TerminationReason is not null)
            return;
        EndLifetime(tick, actor, EnemyLifetimeTerminationReason.Unknown);
    }

    private void EndLifetime(
        int tick,
        Enemy actor,
        EnemyLifetimeTerminationReason reason)
    {
        ActorTracking tracking = GetActorTracking(actor);
        if (!tracking.CurrentLifetime.End(reason, tick))
            return;
        bool destroyed = reason is
            EnemyLifetimeTerminationReason.DestroyedByPlayerShot or
            EnemyLifetimeTerminationReason.DestroyedBySuperZapper;
        events.Add(new AdaptiveActorEvent(
            tick,
            destroyed
                ? AdaptiveActorEventKind.ActorDestroyed
                : reason == EnemyLifetimeTerminationReason.ReachedRim
                    ? AdaptiveActorEventKind.ActorRimArrived
                    : AdaptiveActorEventKind.ActorStateChanged,
            tracking.Species,
            tracking.CurrentLifetime.ActorId,
            actor.EdgeIndex,
            actor.Height,
            null,
            reason.ToString(),
            null)
        {
            GameplayIdentity = tracking.GameplayIdentity,
            CargoIdentity = tracking.CargoIdentity,
            FlipperOrigin = tracking.FlipperOrigin
        });
    }

    private void EnsureCurrentLifetime(
        ActorTracking actor,
        bool isActive,
        int startTick)
    {
        if (isActive && actor.CurrentLifetime.TerminationReason is not null)
            actor.StartNewLifetime(startTick);
    }

    private static bool IsActive(Enemy actor) => actor switch
    {
        Flipper => true,
        Tanker tanker => tanker.State == TankerState.Climbing,
        Spiker spiker => spiker.State is
            SpikerState.Building or SpikerState.Retreating,
        _ => true
    };

    private ActorTracking GetActorTracking(Enemy actor, int? observedTick = null)
    {
        if (enemyActors.TryGetValue(actor, out ActorTracking? tracking))
            return tracking;

        string species = actor switch
        {
            Tanker => "Tanker",
            Spiker => "Spiker",
            Flipper => "Flipper",
            _ => actor.GetType().Name
        };
        int? gameplayIdentity = actor switch
        {
            Tanker tanker when tanker.OriginalSlotId >= 0 => tanker.OriginalSlotId,
            Spiker spiker when spiker.OriginalSlotId >= 0 => spiker.OriginalSlotId,
            Flipper cargoFlipperIdentity when cargoFlipperIdentity.IsTankerCargo =>
                cargoFlipperIdentity.CargoUnitId,
            Flipper ordinaryFlipperIdentity when ordinaryFlipperIdentity.OriginalSlotId >= 0 =>
                ordinaryFlipperIdentity.OriginalSlotId,
            _ => null
        };
        int? cargoIdentity = actor is Flipper cargoFlipper &&
            cargoFlipper.IsTankerCargo
                ? cargoFlipper.CargoUnitId
                : null;
        string flipperOrigin = actor is Flipper cargoFlipperWhenOrigin
            ? cargoFlipperWhenOrigin.IsTankerCargo
                ? "TankerCargo"
                : "Ordinary"
            : "NotApplicable";
        string physicalActorId = actor is Flipper flipper
            ? GetFlipperId(flipper)
            : $"{species}-{nextPhysicalActorId++}";
        tracking = new ActorTracking(
            physicalActorId,
            species,
            gameplayIdentity,
            cargoIdentity,
            flipperOrigin,
            observedTick ?? 0);
        enemyActors.Add(actor, tracking);
        return tracking;
    }

    private string GetFlipperId(Flipper flipper)
    {
        if (flipperIds.TryGetValue(flipper, out string? id))
            return id;
        id = flipper.IsTankerCargo
            ? $"Flipper-Cargo-{flipper.CargoUnitId}-{flipperIds.Count}"
            : $"Flipper-Ordinary-{flipper.OriginalSlotId}-{flipperIds.Count}";
        flipperIds.Add(flipper, id);
        return id;
    }

    private string GetEggId(Egg egg)
    {
        if (eggIds.TryGetValue(egg, out string? id))
            return id;
        id = $"Egg-{eggIds.Count}";
        eggIds.Add(egg, id);
        return id;
    }

    private string GetBulletId(EnemyBullet bullet)
    {
        if (bulletIds.TryGetValue(bullet, out string? id))
            return id;
        id = $"EnemyBullet-{bulletIds.Count}";
        bulletIds.Add(bullet, id);
        return id;
    }

    private sealed class ActorTracking(
        string physicalActorId,
        string species,
        int? gameplayIdentity,
        int? cargoIdentity,
        string flipperOrigin,
        int firstObservedTick)
    {
        public string Species => species;
        public int? GameplayIdentity => gameplayIdentity;
        public int? CargoIdentity => cargoIdentity;
        public string FlipperOrigin => flipperOrigin;
        public List<ActorLifetimeBuilder> Lifetimes { get; } =
            [new(physicalActorId, species, gameplayIdentity, cargoIdentity,
                flipperOrigin, 0, firstObservedTick)];
        public ActorLifetimeBuilder CurrentLifetime => Lifetimes[^1];

        public void StartNewLifetime(int startTick)
        {
            if (CurrentLifetime.TerminationReason is null)
                return;
            Lifetimes.Add(new ActorLifetimeBuilder(
                physicalActorId, species, gameplayIdentity, cargoIdentity,
                flipperOrigin, Lifetimes.Count, startTick));
        }
    }

    private sealed class ActorLifetimeBuilder(
        string physicalActorId,
        string species,
        int? gameplayIdentity,
        int? cargoIdentity,
        string flipperOrigin,
        int lifetimeIndex,
        int firstObservedTick)
    {
        private readonly List<int> shotTicks = [];
        private readonly List<int> shotIntervals = [];
        private int? lifetimeEndTick;
        private int eligibleFiringDecisionCount;
        public string ActorId =>
            $"{physicalActorId}-Lifetime-{lifetimeIndex}";
        public string? TerminationReason { get; private set; }

        public void AddEligibleFiringDecision() =>
            eligibleFiringDecisionCount++;

        public int? AddSuccessfulShot(int tick)
        {
            int? interval = shotTicks.Count == 0
                ? null
                : tick - shotTicks[^1];
            if (interval is { } ticks)
                shotIntervals.Add(ticks);
            shotTicks.Add(tick);
            return interval;
        }

        public bool End(EnemyLifetimeTerminationReason reason, int endTick)
        {
            if (TerminationReason is not null)
                return false;
            TerminationReason = reason.ToString();
            lifetimeEndTick = endTick;
            return true;
        }

        public AdaptiveActorFiringHistory ToResult()
        {
            EnemyLifetimeTerminationReason? reason =
                Enum.TryParse(TerminationReason, out EnemyLifetimeTerminationReason parsed)
                    ? parsed
                    : null;
            bool destroyed = reason is
                EnemyLifetimeTerminationReason.DestroyedByPlayerShot or
                EnemyLifetimeTerminationReason.DestroyedBySuperZapper;
            bool endedAtScenarioBoundary = reason is
                EnemyLifetimeTerminationReason.LevelCompleted or
                EnemyLifetimeTerminationReason.ScenarioTimedOut or
                EnemyLifetimeTerminationReason.GameOver;
            return new AdaptiveActorFiringHistory(
                ActorId,
                physicalActorId,
                species,
                gameplayIdentity,
                Array.AsReadOnly(shotTicks.ToArray()),
                Array.AsReadOnly(shotIntervals.ToArray()),
                TerminationReason,
                destroyed,
                reason == EnemyLifetimeTerminationReason.ReachedRim,
                reason is not (
                    EnemyLifetimeTerminationReason.PlayerDeathReconstructionInterrupted or
                    EnemyLifetimeTerminationReason.LevelCompleted or
                    EnemyLifetimeTerminationReason.ScenarioTimedOut or
                    EnemyLifetimeTerminationReason.GameOver or
                    EnemyLifetimeTerminationReason.Unknown),
                endedAtScenarioBoundary)
            {
                CargoIdentity = cargoIdentity,
                FlipperOrigin = flipperOrigin,
                FirstObservedTick = firstObservedTick,
                LifetimeEndTick = lifetimeEndTick,
                EligibleFiringDecisionCount = eligibleFiringDecisionCount,
                RunBoundaryCensored = endedAtScenarioBoundary,
                PlayerDeathReconstructionInterrupted =
                    reason == EnemyLifetimeTerminationReason.PlayerDeathReconstructionInterrupted
            };
        }
    }
}

public sealed record AdaptiveFixedSeedRun(
    AdaptiveSeedBankEntry Entry,
    AdaptiveRunResult Result,
    AdaptiveRunTelemetry Telemetry);

public sealed class AdaptiveFixedSeedBankRunner
{
    private readonly IReadOnlyList<AdaptiveSeedBankEntry> entries;
    private readonly IAdaptivePlayerPolicy policy;

    public AdaptiveFixedSeedBankRunner(
        IReadOnlyList<AdaptiveSeedBankEntry> entries,
        IAdaptivePlayerPolicy policy)
    {
        this.entries = entries ?? throw new ArgumentNullException(nameof(entries));
        this.policy = policy ?? throw new ArgumentNullException(nameof(policy));
    }

    public IReadOnlyList<AdaptiveFixedSeedRun> RunAll(
        AdaptiveActorEventObserver? observerFactory = null)
    {
        List<AdaptiveFixedSeedRun> runs = [];
        foreach (AdaptiveSeedBankEntry entry in entries)
        {
            AdaptiveActorEventObserver observer =
                observerFactory ?? new AdaptiveActorEventObserver();
            AdaptiveRunResult result =
                new AdaptiveHeadlessRunHarness(
                    entry.Scenario,
                    policy,
                    [observer]).Run();
            result = result with
            {
                ScenarioId = entry.Scenario.ScenarioId,
                PolicyId = policy.GetType().Name,
                ScenarioMethod = entry.Scenario.BehaviorProfile.ToString()
            };
            AdaptiveRunTelemetry telemetry = CreateTelemetry(
                entry.Scenario,
                result,
                observer.Events,
                observer.ActorFiringHistories,
                policy.GetType().Name);
            runs.Add(new AdaptiveFixedSeedRun(entry, result, telemetry));
        }
        return Array.AsReadOnly(runs.ToArray());
    }

    public static AdaptiveRunTelemetry CreateTelemetry(
        AdaptiveLevelScenario scenario,
        AdaptiveRunResult result,
        IReadOnlyList<AdaptiveActorEvent> events,
        IReadOnlyList<AdaptiveActorFiringHistory> actorFiringHistories,
        string policyId) =>
        new AdaptiveRunTelemetry(
            scenario.ScenarioId,
            policyId,
            scenario.BehaviorProfile.ToString(),
            scenario.Level,
            scenario.RandomSeed,
            scenario.TickLimit,
            scenario.ExistingInvincibilityDiagnostic,
            scenario.ZapperPolicy,
            scenario.EnemyFiringOpportunityHz,
            result.Outcome,
            result.Ticks,
            events)
        {
            ActorFiringHistories = actorFiringHistories
        };
}

public sealed record AdaptiveABVariant(
    string Id,
    string ChangedVariable,
    string ChangedValue,
    Func<AdaptiveLevelScenario, AdaptiveLevelScenario> Apply);

public sealed record AdaptiveABPair(
    int Seed,
    AdaptiveRunResult ResultA,
    AdaptiveRunResult ResultB,
    IReadOnlyList<AdaptiveActorEvent> EventsA,
    IReadOnlyList<AdaptiveActorEvent> EventsB)
{
    public IReadOnlyList<AdaptiveActorFiringHistory> ActorFiringHistoriesA
    { get; init; } = Array.Empty<AdaptiveActorFiringHistory>();
    public IReadOnlyList<AdaptiveActorFiringHistory> ActorFiringHistoriesB
    { get; init; } = Array.Empty<AdaptiveActorFiringHistory>();
}

public sealed class AdaptiveABExperimentRunner
{
    public IReadOnlyList<AdaptiveABPair> Run(
        IReadOnlyList<int> gameplaySeeds,
        AdaptiveLevelScenario baseScenario,
        IAdaptivePlayerPolicy policy,
        AdaptiveABVariant variantA,
        AdaptiveABVariant variantB)
    {
        ArgumentNullException.ThrowIfNull(gameplaySeeds);
        if (gameplaySeeds.Count == 0)
            throw new ArgumentException(
                "At least one gameplay seed is required.",
                nameof(gameplaySeeds));
        if (gameplaySeeds.Any(seed => seed < 0))
            throw new ArgumentOutOfRangeException(
                nameof(gameplaySeeds),
                "Gameplay seeds must be non-negative.");

        IReadOnlyList<AdaptiveSeedBankEntry> entries =
            gameplaySeeds.Select(seed =>
                new AdaptiveSeedBankEntry(
                    seed,
                    baseScenario with
                    {
                        RandomSeed = seed
                    },
                    null,
                    "Reproducibly generated shared gameplay seed")).ToArray();
        return Run(
            entries,
            baseScenario,
            policy,
            variantA,
            variantB);
    }

    public IReadOnlyList<AdaptiveABPair> Run(
        IReadOnlyList<AdaptiveSeedBankEntry> seedBank,
        AdaptiveLevelScenario baseScenario,
        IAdaptivePlayerPolicy policy,
        AdaptiveABVariant variantA,
        AdaptiveABVariant variantB)
    {
        ArgumentNullException.ThrowIfNull(seedBank);
        ArgumentNullException.ThrowIfNull(baseScenario);
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(variantA);
        ArgumentNullException.ThrowIfNull(variantB);

        List<AdaptiveABPair> pairs = [];
        foreach (AdaptiveSeedBankEntry entry in seedBank)
        {
            AdaptiveLevelScenario scenarioA =
                variantA.Apply(entry.Scenario);
            AdaptiveLevelScenario scenarioB =
                variantB.Apply(entry.Scenario);
            if (scenarioA.Equals(entry.Scenario) &&
                scenarioB.Equals(entry.Scenario))
                throw new InvalidOperationException(
                    "Neither A/B variant changes the shared base scenario.");
            if (scenarioA.Equals(scenarioB))
                throw new InvalidOperationException(
                    "A/B variants A and B must have distinct effective configurations.");
            if (scenarioA.RandomSeed != entry.Seed ||
                scenarioB.RandomSeed != entry.Seed)
                throw new InvalidOperationException(
                    "A/B variants changed the seed-bank identity.");

            AdaptiveActorEventObserver observerA =
                new();
            AdaptiveActorEventObserver observerB =
                new();
            AdaptiveRunResult resultA =
                new AdaptiveHeadlessRunHarness(
                    scenarioA, policy, [observerA]).Run() with
                {
                    VariantId = variantA.Id,
                    EffectiveVariantConfiguration =
                        new Dictionary<string, string>
                        {
                            [variantA.ChangedVariable] =
                                variantA.ChangedValue
                        }
                };
            AdaptiveRunResult resultB =
                new AdaptiveHeadlessRunHarness(
                    scenarioB, policy, [observerB]).Run() with
                {
                    VariantId = variantB.Id,
                    EffectiveVariantConfiguration =
                        new Dictionary<string, string>
                        {
                            [variantB.ChangedVariable] =
                                variantB.ChangedValue
                        }
                };

            if (resultA.Seed != entry.Seed ||
                resultB.Seed != entry.Seed)
                throw new InvalidOperationException(
                    "A/B seed pairing lost the seed-bank identity.");

            pairs.Add(new AdaptiveABPair(
                entry.Seed,
                resultA,
                resultB,
                observerA.Events,
                observerB.Events)
            {
                ActorFiringHistoriesA = observerA.ActorFiringHistories,
                ActorFiringHistoriesB = observerB.ActorFiringHistories
            });
        }
        return Array.AsReadOnly(pairs.ToArray());
    }
}

[Collection("Level 2 tests")]
public sealed class HeadlessPlayerMilestone3Tests
{
    [Fact]
    public void FixedSeedBankContainsKnown4225And1981Fixtures()
    {
        Assert.Collection(
            AdaptiveFixedSeedBank.Entries,
            entry =>
            {
                Assert.Equal(4225, entry.Seed);
                Assert.Equal(AdaptiveRunOutcome.Completed,
                    entry.ExpectedOutcome);
            },
            entry =>
            {
                Assert.Equal(1981, entry.Seed);
                Assert.Equal(AdaptiveRunOutcome.GameOver,
                    entry.ExpectedOutcome);
            });
    }

    [Fact]
    public void FixedSeedBankExecutionCapturesBothKnownOutcomes()
    {
        IReadOnlyList<AdaptiveFixedSeedRun> runs =
            AdaptiveFixedSeedBank.CreateRunner(
                new CompletionFocusedLevel1Policy()).RunAll();

        AdaptiveFixedSeedRun completion =
            Assert.Single(runs, run => run.Entry.Seed == 4225);
        AdaptiveFixedSeedRun difficult =
            Assert.Single(runs, run => run.Entry.Seed == 1981);

        Assert.Equal(AdaptiveRunOutcome.Completed,
            completion.Result.Outcome);
        Assert.Equal(AdaptiveRunOutcome.GameOver,
            difficult.Result.Outcome);
        Assert.Equal(4225, completion.Telemetry.Seed);
        Assert.Equal(1981, difficult.Telemetry.Seed);
    }

    [Fact]
    public void RunMetadataPreservesScenarioAndPolicyIdentity()
    {
        AdaptiveLevelScenario scenario =
            AdaptiveFixedSeedBank.Entries[0].Scenario;
        AdaptiveActorEventObserver observer =
            new();
        AdaptiveRunResult result =
            new AdaptiveHeadlessRunHarness(
                scenario,
                new CompletionFocusedLevel1Policy(),
                [observer]).Run();

        Assert.Equal("Level1-CompletionFocused", result.ScenarioId);
        Assert.Equal("CompletionFocusedLevel1Policy", result.PolicyId);
        Assert.Equal("CompletionFocusedLevel1",
            result.ScenarioMethod);
        Assert.False(result.ExistingInvincibilityDiagnostic);
        Assert.Equal(
            GameplayStartupConfiguration.DefaultEnemyFiringOpportunityHz,
            result.EnemyFiringOpportunityHz);
        Assert.Equal("Disabled",
            result.EffectiveVariantConfiguration["SuperZapperPolicy"]);
    }

    [Fact]
    public void TelemetryObservesRealSimulationStateEvents()
    {
        AdaptiveLevelScenario scenario =
            AdaptiveFixedSeedBank.Entries[0].Scenario;
        AdaptiveActorEventObserver observer =
            new();
        AdaptiveRunResult result =
            new AdaptiveHeadlessRunHarness(
                scenario,
                new CompletionFocusedLevel1Policy(),
                [observer]).Run();

        Assert.NotEmpty(observer.Events);
        Assert.Contains(observer.Events, evt =>
            evt.Kind is AdaptiveActorEventKind.ActorAppeared &&
            evt.Species is "Flipper" or "Egg");
        Assert.Contains(observer.Events, evt =>
            evt.Kind == AdaptiveActorEventKind.RunTerminated &&
            evt.TerminationReason == result.Outcome.ToString());
    }

    [Fact]
    public void ActorCorrelationUsesDeterministicTelemetryOnlyKeys()
    {
        AdaptiveFixedSeedRun run =
            AdaptiveFixedSeedBank.CreateRunner(
                new CompletionFocusedLevel1Policy()).RunAll()
                .Single(entry => entry.Entry.Seed == 4225);
        AdaptiveActorEvent[] actorEvents =
            run.Telemetry.Events
                .Where(evt =>
                    evt.Kind is AdaptiveActorEventKind.ActorAppeared or
                        AdaptiveActorEventKind.ActorStateChanged or
                        AdaptiveActorEventKind.ActorRimArrived)
                .ToArray();

        Assert.NotEmpty(actorEvents);
        Assert.All(actorEvents, evt =>
        {
            Assert.NotEmpty(evt.ActorId);
            Assert.DoesNotContain("Ledger", evt.ActorId);
        });
        Assert.Contains(actorEvents, evt =>
            evt.ActorId.StartsWith("Flipper-", StringComparison.Ordinal));
    }

    [Fact]
    public void TelemetryCanCorrelateEnemyFiringWhenItOccurs()
    {
        AdaptiveActorEventObserver observer =
            new();
        AdaptiveLevelScenario scenario =
            AdaptiveFixedSeedBank.Entries[0].Scenario;
        new AdaptiveHeadlessRunHarness(
            scenario,
            new CompletionFocusedLevel1Policy(),
            [observer]).Run();

        AdaptiveActorEvent[] firingEvents =
            observer.Events
                .Where(evt => evt.Kind == AdaptiveActorEventKind.EnemyFired)
                .ToArray();
        if (firingEvents.Length == 0)
            return;

        Assert.All(firingEvents, evt =>
        {
            Assert.NotNull(evt.CorrelatedProjectileId);
            Assert.StartsWith("EnemyBullet-", evt.CorrelatedProjectileId);
            Assert.True(evt.ConfirmedSource);
            Assert.Equal("Flipper", evt.Species);
            Assert.StartsWith("Flipper-", evt.ActorId);
        });
    }

    [Fact]
    public void ObserverDisabledAndEnabledRunsHaveIdenticalGameplayResults()
    {
        AdaptiveLevelScenario scenario =
            AdaptiveFixedSeedBank.Entries[0].Scenario;
        AdaptiveRunResult disabled =
            new AdaptiveHeadlessRunHarness(
                scenario,
                new CompletionFocusedLevel1Policy()).Run();
        AdaptiveActorEventObserver observer =
            new();
        AdaptiveRunResult enabled =
            new AdaptiveHeadlessRunHarness(
                scenario,
                new CompletionFocusedLevel1Policy(),
                [observer]).Run();

        Assert.Equal(disabled.Outcome, enabled.Outcome);
        Assert.Equal(disabled.Ticks, enabled.Ticks);
        Assert.Equal(disabled.FinalLives, enabled.FinalLives);
        Assert.Equal(disabled.Score, enabled.Score);
        Assert.Equal(disabled.FinalState, enabled.FinalState);
        Assert.Equal(disabled.FinalDisplayedLevel,
            enabled.FinalDisplayedLevel);
        Assert.Equal(disabled.FireInputCount,
            enabled.FireInputCount);
    }

    [Fact]
    public void TwoFreshRunsProduceIdenticalOrderedEventSequences()
    {
        AdaptiveLevelScenario scenario =
            AdaptiveFixedSeedBank.Entries[0].Scenario;
        AdaptiveActorEventObserver firstObserver =
            new();
        AdaptiveActorEventObserver secondObserver =
            new();
        AdaptiveRunResult first =
            new AdaptiveHeadlessRunHarness(
                scenario,
                new CompletionFocusedLevel1Policy(),
                [firstObserver]).Run();
        AdaptiveRunResult second =
            new AdaptiveHeadlessRunHarness(
                scenario,
                new CompletionFocusedLevel1Policy(),
                [secondObserver]).Run();

        Assert.Equal(first.Outcome, second.Outcome);
        Assert.Equal(first.Ticks, second.Ticks);
        Assert.Equal(firstObserver.Events.Count,
            secondObserver.Events.Count);
        Assert.Equal(
            firstObserver.Events.Select(EventKey),
            secondObserver.Events.Select(EventKey));
    }

    [Fact]
    public void Level1FiringCadenceChangesFlipperOpportunitiesDeterministically()
    {
        AdaptiveLevelScenario scenario27 =
            AdaptiveFixedSeedBank.Entries[0].Scenario with
            {
                EnemyFiringOpportunityHz = 27.34375
            };
        AdaptiveLevelScenario scenario20 =
            scenario27 with
            {
                EnemyFiringOpportunityHz = 20.0
            };

        AdaptiveActorEventObserver observer27 = new();
        AdaptiveRunResult result27 =
            new AdaptiveHeadlessRunHarness(
                scenario27,
                new CompletionFocusedLevel1Policy(),
                [observer27]).Run();
        AdaptiveActorEventObserver replay27 = new();
        AdaptiveRunResult replayResult27 =
            new AdaptiveHeadlessRunHarness(
                scenario27,
                new CompletionFocusedLevel1Policy(),
                [replay27]).Run();
        AdaptiveActorEventObserver observer20 = new();
        AdaptiveRunResult result20 =
            new AdaptiveHeadlessRunHarness(
                scenario20,
                new CompletionFocusedLevel1Policy(),
                [observer20]).Run();
        AdaptiveActorEventObserver replay20 = new();
        AdaptiveRunResult replayResult20 =
            new AdaptiveHeadlessRunHarness(
                scenario20,
                new CompletionFocusedLevel1Policy(),
                [replay20]).Run();

        Assert.Equal(result27.Ticks, replayResult27.Ticks);
        Assert.Equal(result20.Ticks, replayResult20.Ticks);
        Assert.Equal(FiringOpportunityKeys(observer27),
            FiringOpportunityKeys(replay27));
        Assert.Equal(FiringOpportunityKeys(observer20),
            FiringOpportunityKeys(replay20));
        Assert.True(FiringOpportunityKeys(observer27).Length >
            FiringOpportunityKeys(observer20).Length);
    }

    private static string[] FiringOpportunityKeys(
        AdaptiveActorEventObserver observer) =>
        observer.Events
            .Where(evt => evt.Species == "Flipper" &&
                evt.Kind is AdaptiveActorEventKind.FiringOpportunityIneligible or
                    AdaptiveActorEventKind.EligibleFiringDecision)
            .Select(evt => $"{evt.Tick}|{evt.ActorId}|{evt.Kind}")
            .ToArray();

    [Fact]
    public void Level1FiringHistorySeparatesEligibleOpportunitiesAndSuccessfulShots()
    {
        AdaptiveLevelScenario scenario =
            AdaptiveFixedSeedBank.Entries[0].Scenario;
        AdaptiveActorEventObserver observer = new();
        AdaptiveRunResult result =
            new AdaptiveHeadlessRunHarness(
                scenario,
                new CompletionFocusedLevel1Policy(),
                [observer]).Run();

        AdaptiveActorEvent[] successful =
            observer.Events
                .Where(evt => evt.Kind == AdaptiveActorEventKind.EnemyFired)
                .ToArray();
        AdaptiveActorFiringHistory[] flipperHistories =
            observer.ActorFiringHistories
                .Where(history => history.Species == "Flipper")
                .ToArray();
        int allocatedShotCount = flipperHistories
            .Sum(history => history.SuccessfulShotCount);

        Assert.Equal(successful.Length, allocatedShotCount);
        Assert.All(flipperHistories, history =>
            Assert.Equal("Ordinary", history.FlipperOrigin));
        Assert.All(successful, evt =>
            Assert.StartsWith("Flipper-Ordinary-", evt.ActorId));
        Assert.All(flipperHistories, history =>
            Assert.True(history.EligibleFiringDecisionCount >= 0));
        Assert.InRange(result.Ticks, 1, scenario.TickLimit);
    }

    [Fact]
    public void ABRunnerPairsBothSeedsAndPreservesVariantIdentity()
    {
        AdaptiveLevelScenario baseScenario =
            AdaptiveFixedSeedBank.Entries[0].Scenario;
        AdaptiveABVariant variantA =
            CreateCadenceVariant(
                "Base27",
                27.34375);
        AdaptiveABVariant variantB =
            CreateCadenceVariant(
                "Alternative20",
                20.0);

        IReadOnlyList<AdaptiveABPair> pairs =
            new AdaptiveABExperimentRunner().Run(
                AdaptiveFixedSeedBank.Entries,
                baseScenario,
                new CompletionFocusedLevel1Policy(),
                variantA,
                variantB);

        Assert.Equal(
            AdaptiveFixedSeedBank.Entries.Select(entry => entry.Seed),
            pairs.Select(pair => pair.Seed));
        Assert.All(pairs, pair =>
        {
            Assert.Equal("Base27", pair.ResultA.VariantId);
            Assert.Equal("Alternative20", pair.ResultB.VariantId);
            Assert.Equal("27.34375",
                pair.ResultA.EffectiveVariantConfiguration[
                    "EnemyFiringOpportunityHz"]);
            Assert.Equal("20",
                pair.ResultB.EffectiveVariantConfiguration[
                    "EnemyFiringOpportunityHz"]);
        });
    }

    [Fact]
    public void ABSmokeRunUsesSmallFixedBankWithoutFidelityConclusion()
    {
        IReadOnlyList<AdaptiveSeedBankEntry> smokeBank =
            Array.AsReadOnly([
                AdaptiveFixedSeedBank.Entries[0]
            ]);
        IReadOnlyList<AdaptiveABPair> pairs =
            new AdaptiveABExperimentRunner().Run(
                smokeBank,
                AdaptiveFixedSeedBank.Entries[0].Scenario,
                new CompletionFocusedLevel1Policy(),
                CreateCadenceVariant("InfrastructureA", 27.34375),
                CreateCadenceVariant("InfrastructureB", 20.0));

        Assert.Single(pairs);
        Assert.Equal(4225, pairs[0].Seed);
        Assert.Equal(pairs[0].ResultA.Seed, pairs[0].ResultB.Seed);
    }

    [Fact]
    public void ScenarioMethodMetadataIsExplicitAndInvincibilityIsObservable()
    {
        AdaptiveLevelScenario invincibleScenario =
            AdaptiveFixedSeedBank.Entries[0].Scenario with
            {
                ExistingInvincibilityDiagnostic = true,
                ScenarioId = "Level1-InvincibilityTelemetryTest"
            };
        AdaptiveRunResult result =
            new AdaptiveHeadlessRunHarness(
                invincibleScenario,
                new CompletionFocusedLevel1Policy()).Run();

        Assert.Equal("CompletionFocusedLevel1",
            result.ScenarioMethod);
        Assert.True(result.ExistingInvincibilityDiagnostic);
    }

    [Fact]
    public void SuperZapperMetadataRemainsDisabled()
    {
        AdaptiveRunResult result =
            new AdaptiveHeadlessRunHarness(
                AdaptiveFixedSeedBank.Entries[0].Scenario,
                new CompletionFocusedLevel1Policy()).Run();

        Assert.False(result.ZapperUsed);
        Assert.Equal("Disabled",
            result.EffectiveVariantConfiguration["SuperZapperPolicy"]);
    }

    [Fact]
    public void Existing1981ResultRemainsUnretriedGameOver()
    {
        AdaptiveFixedSeedRun run =
            AdaptiveFixedSeedBank.CreateRunner(
                new CompletionFocusedLevel1Policy()).RunAll()
                .Single(entry => entry.Entry.Seed == 1981);

        Assert.Equal(AdaptiveRunOutcome.GameOver,
            run.Result.Outcome);
        Assert.Equal(1981, run.Result.Seed);
    }

    private static AdaptiveABVariant CreateCadenceVariant(
        string id,
        double hz) =>
        new(
            id,
            "EnemyFiringOpportunityHz",
            hz.ToString("0.################"),
            scenario => scenario with
            {
                EnemyFiringOpportunityHz = hz
            });

    private static string EventKey(AdaptiveActorEvent evt) =>
        $"{evt.Tick}|{evt.Kind}|{evt.Species}|{evt.ActorId}|{evt.Lane}|{evt.Height:0.###}|{evt.State}|{evt.TerminationReason}|{evt.CorrelatedProjectileId}|{evt.GameplayIdentity}|{evt.ConfirmedSource}|{evt.IntervalSincePriorShotTicks}|{evt.ConfiguredFiringCadenceHz}";
}
