using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Systems;

namespace Tempest.Game.Debug;

public enum AdaptiveOffensiveTargetKind
{
    Flipper,
    Tanker,
    Fuseball,
    Spiker,
    Spike,
    Pulsar
}

public readonly record struct AdaptiveOffensivePlayerShot(
    int Lane,
    float Height);

public readonly record struct AdaptiveOffensiveFlipper(
    int Identity,
    int Lane,
    int DestinationLane,
    float Height,
    FlipperState State,
    bool IsTankerCargo,
    float ClimbSpeed,
    IReadOnlyList<FlipperForecast>? Trajectory = null,
    bool FiringEligible = true);

public readonly record struct AdaptiveOffensiveTanker(
    int Identity,
    int Lane,
    float Height,
    TankerState State,
    float ClimbSpeed,
    bool IsVulnerable,
    float? ProtectingSpikeHeight,
    bool FiringEligible = true,
    TankerCargoSpecies CargoSpecies = TankerCargoSpecies.Flipper,
    IReadOnlyList<int>? CargoReleaseLanes = null,
    PulsarMovementConfiguration? PulsarCargoMovement = null);

public readonly record struct AdaptiveOffensiveFuseball(
    int Identity,
    int Lane,
    float Height,
    int W,
    FuseballState State,
    float ClimbSpeed,
    IReadOnlyList<FuseballForecast>? Trajectory = null);

public readonly record struct AdaptiveOffensiveSpiker(
    int Identity,
    int Lane,
    float Height,
    SpikerState State,
    float ClimbSpeed,
    bool FiringEligible = true);

public readonly record struct AdaptiveOffensivePulsar(
    int Identity,
    int Lane,
    float Height,
    PulsarState State,
    float TurnAngle,
    float TotalTurnAngle,
    float ClimbSpeed,
    IReadOnlyList<PulsarForecast>? Trajectory = null,
    bool IsTankerCargo = false);

public readonly record struct AdaptiveOffensiveSpike(
    int Lane,
    float Height);

public readonly record struct AdaptiveOffensiveEnemyBullet(
    int Lane,
    float Height,
    float MovementSpeed);

public sealed record AdaptiveOffensiveSnapshot(
    int Tick,
    int DisplayedLevel,
    LevelState State,
    int PlayerLane,
    float PlayerLanePosition,
    float PlayerDepth,
    int Lives,
    int SuperZapperChargesRemaining,
    bool PlayerShotAvailable,
    IReadOnlyList<AdaptiveOffensivePlayerShot> PlayerShots,
    IReadOnlyList<AdaptiveOffensiveFlipper> Flippers,
    IReadOnlyList<AdaptiveOffensiveTanker> Tankers,
    IReadOnlyList<AdaptiveOffensiveFuseball> Fuseballs,
    IReadOnlyList<AdaptiveOffensiveSpiker> Spikers,
    IReadOnlyList<AdaptiveOffensivePulsar> Pulsars,
    IReadOnlyList<AdaptiveOffensiveSpike> Spikes,
    IReadOnlyList<AdaptiveOffensiveEnemyBullet> EnemyBullets,
    int PulsePhase,
    int PulsarCycleUpdates,
    int PulsarSafeUpdates,
    bool Pulsing,
    IReadOnlyList<bool> PulsingTrajectory,
    int PlayerShotReloadTicksRemaining = 0,
    bool PlayerShotCapacityAvailable = true)
{
    public const int PredictionHorizonUpdates = 220;

    public static AdaptiveOffensiveSnapshot Capture(TempestGame game, int tick)
    {
        ArgumentNullException.ThrowIfNull(game);
        IReadOnlyList<AdaptiveOffensiveSpike> spikes = Array.AsReadOnly(
            game.CurrentLevel.Spikes
                .Select(spike => new AdaptiveOffensiveSpike(
                    spike.EdgeIndex, spike.Height))
                .ToArray());
        int pulsePhase = game.PulsePhase;
        int cycleUpdates = game.PulsarCycleUpdates;
        int safeUpdates = game.PulsarSafeUpdates;
        Func<int, bool> pulseBlockedAtUpdate = update =>
        {
            if (game.CurrentLevel.Configuration.PulsarBehavior is not
                { BlockLaneFlipInitiationDuringHazard: true } ||
                cycleUpdates <= 0)
                return false;
            int futurePhase = (pulsePhase + update) % cycleUpdates;
            return futurePhase >= safeUpdates;
        };

        return new AdaptiveOffensiveSnapshot(
            tick,
            game.CurrentLevel.Configuration.DisplayedLevel,
            game.State,
            game.Player.EdgeIndex,
            game.Player.EdgePosition,
            game.Player.Depth,
            game.Player.Lives,
            game.SuperZapperChargesRemaining,
            game.CanPlayerFire,
            Array.AsReadOnly(game.Shots
                .Select(shot => new AdaptiveOffensivePlayerShot(
                    shot.EdgeIndex, shot.Height))
                .ToArray()),
            Array.AsReadOnly(game.Flippers
                .Select((flipper, index) => new AdaptiveOffensiveFlipper(
                    GetFlipperIdentity(flipper, index),
                    flipper.EdgeIndex,
                    flipper.DestinationEdge,
                    flipper.Height,
                    flipper.State,
                    flipper.IsTankerCargo,
                    game.CurrentLevel.Configuration.Flipper.ClimbSpeed,
                    flipper.PredictTrajectory(
                        game.CurrentLevel,
                        game.Player.EdgeIndex,
                        PredictionHorizonUpdates),
                    flipper.ShotDelayTicks == 0 &&
                    flipper.Height < EnemyFiringGovernor.MaximumFiringHeight))
                .ToArray()),
            Array.AsReadOnly(game.Tankers
                .Select(tanker =>
                {
                    float? protectingSpikeHeight = spikes
                        .Where(spike => spike.Lane == tanker.EdgeIndex &&
                            spike.Height > 0)
                        .Select(spike => (float?)spike.Height)
                        .Max();
                    return new AdaptiveOffensiveTanker(
                        10_000 + tanker.OriginalSlotId,
                        tanker.EdgeIndex,
                        tanker.Height,
                        tanker.State,
                        tanker.ClimbSpeed,
                        protectingSpikeHeight is null ||
                            protectingSpikeHeight.Value < tanker.Height,
                            protectingSpikeHeight,
                        tanker.ShotDelayTicks == 0 &&
                        tanker.State == TankerState.Climbing &&
                        tanker.Height < Tanker.BulletFiringCeiling,
                        tanker.CargoSpecies,
                        tanker.CargoSpecies == TankerCargoSpecies.Pulsar
                            ? PredictTankerCargoReleaseLanes(
                                game.CurrentLevel, tanker.EdgeIndex,
                                game.PredictTankerCargoReleaseCount(
                                    tanker, tankerWillBeRemoved: true))
                            : Array.Empty<int>(),
                        tanker.CargoSpecies == TankerCargoSpecies.Pulsar
                            ? game.CurrentLevel.Configuration.PulsarMovement
                            : null);
                })
                .ToArray()),
            Array.AsReadOnly(game.Fuseballs
                .Select(fuseball => new AdaptiveOffensiveFuseball(
                    fuseball.CargoUnitId >= 0
                        ? 20_000 + fuseball.CargoUnitId
                        : 30_000 + fuseball.OriginalSlotId,
                    fuseball.EdgeIndex,
                    fuseball.Height,
                    fuseball.W,
                    fuseball.State,
                    fuseball.ClimbSpeed,
                    fuseball.PredictTrajectory(
                        game.CurrentLevel,
                        game.Player.EdgeIndex,
                        PredictionHorizonUpdates)))
                .ToArray()),
            Array.AsReadOnly(game.Spikers
                .Select(spiker => new AdaptiveOffensiveSpiker(
                    40_000 + spiker.OriginalSlotId,
                    spiker.EdgeIndex,
                    spiker.Height,
                    spiker.State,
                    spiker.Speed,
                    spiker.ShotDelayTicks == 0 &&
                    spiker.Height < EnemyFiringGovernor.MaximumFiringHeight))
                .ToArray()),
            Array.AsReadOnly(game.Pulsars
                .Select(pulsar => new AdaptiveOffensivePulsar(
                    pulsar.IsTankerCargo
                        ? 90_000 + pulsar.CargoUnitId
                        : 100_000 + pulsar.OriginalSlotId,
                    pulsar.EdgeIndex,
                    pulsar.Height,
                    pulsar.State,
                    pulsar.TurnAngle,
                    pulsar.TotalTurnAngle,
                    pulsar.MovementConfiguration.ThresholdHeight is float threshold &&
                        pulsar.Height <= threshold
                        ? pulsar.MovementConfiguration.DeepSideTowardRimSpeed
                        : pulsar.MovementConfiguration.FixedSpeed,
                    pulsar.PredictTrajectory(
                        game.CurrentLevel,
                        game.Player.EdgeIndex,
                        PredictionHorizonUpdates,
                        pulseBlockedAtUpdate,
                        game.HurryUp,
                        game.CurrentLevel.Level3Ledger?.PendingGenericOriginalCount),
                    pulsar.IsTankerCargo))
                .ToArray()),
            spikes,
            Array.AsReadOnly(game.EnemyBullets
                .Select(bullet => new AdaptiveOffensiveEnemyBullet(
                    bullet.EdgeIndex, bullet.Height, bullet.MovementSpeed))
                .ToArray()),
            pulsePhase,
            cycleUpdates,
            safeUpdates,
            game.Pulsing,
            game.PredictPulsingTrajectory(PredictionHorizonUpdates),
            game.PlayerShotReloadTicksRemaining,
            game.PlayerShotCapacityAvailable);
    }

    private static int GetFlipperIdentity(Flipper flipper, int index) =>
        flipper.IsTankerCargo
            ? 50_000 + flipper.CargoUnitId
            : flipper.OriginalSlotId >= 0
                ? 60_000 + flipper.OriginalSlotId
                : 70_000 + index;

    private static IReadOnlyList<int> PredictTankerCargoReleaseLanes(
        Level level, int tankerLane, int cargoCount)
    {
        if (cargoCount <= 0)
            return Array.Empty<int>();
        int first;
        int second;
        if (level.Continuous)
        {
            first = level.PreviousEdge(tankerLane);
            second = level.NextEdge(tankerLane);
        }
        else
        {
            first = level.TryGetAdjacentLane(
                tankerLane, -1, out int adjacentFirst)
                ? adjacentFirst
                : tankerLane;
            second = level.TryGetAdjacentLane(
                tankerLane, 1, out int adjacentSecond)
                ? adjacentSecond
                : tankerLane;
        }
        return new[] { first, second }
            .Take(Math.Min(cargoCount, Tanker.CarriedCargoUnitCount))
            .ToArray();
    }
}

public sealed record AdaptiveOffensiveTarget(
    int Identity,
    AdaptiveOffensiveTargetKind Kind,
    int AimLane,
    float Height,
    float Score,
    float RimArrivalTicks,
    int InterceptionTicks,
    int MovementTicks,
    int RequiredHits,
    int CommittedHits,
    int PlannedShots,
    bool Vulnerable,
    bool Obstructed,
    bool SpikeProtected,
    bool IsTankerCargo,
    TankerCargoSpecies? CargoSpecies = null);

public enum AdaptiveOffensiveManeuverStage
{
    Moving,
    Firing,
    Retreating
}

public sealed record AdaptiveOffensiveManeuver(
    int TargetIdentity,
    AdaptiveOffensiveTargetKind TargetKind,
    int DestinationLane,
    IReadOnlyList<int> Route,
    int NextRouteIndex,
    int PlannedShots,
    int CommittedShots,
    int PlannedShotObstructions,
    int StartedTick,
    AdaptiveOffensiveManeuverStage Stage,
    IReadOnlyList<int> ExitRoute,
    int NextExitRouteIndex = 0);

public sealed record AdaptiveOpenRimDefenseManeuver(
    IReadOnlyList<int> Route,
    int NextRouteIndex,
    bool TimedPassage);

public sealed class AdaptiveOffensivePlayerPolicy
{
    private const float BoundaryCrossingEpsilonDegrees = 0.002f;
    private const int DefensiveLookaheadTicks = 14;
    private const int RimDefenseLookaheadTicks = 60;
    private const int MaximumOpenRimRouteLength = 3;
    private const float ImmediateProjectileThreatDepth = 48f;
    private const int MaximumPredictionIndex =
        AdaptiveOffensiveSnapshot.PredictionHorizonUpdates;

    private int? selectedTargetIdentity;
    private int previousLives = -1;

    public int ProjectileDefenseFireCount { get; private set; }
    public int ObstructionClearFireCount { get; private set; }
    public int OffensiveFireCount { get; private set; }
    public int DefensiveMoveCount { get; private set; }
    public int EmergencyZapperCount { get; private set; }
    public int ManeuverReplanCount { get; private set; }
    public int FuseballRimBlockCount { get; private set; }
    public int FuseballAttackCommitCount { get; private set; }
    public int FuseballAttackShotCount { get; private set; }
    public int FuseballAttackPlanCompletionCount { get; private set; }
    public int PulsarHazardAvoidanceCount { get; private set; }
    public int PulsarAttackRetreatCount { get; private set; }
    public int SpikerAttackCommitCount { get; private set; }
    public int SpikerAttackShotCount { get; private set; }
    public int SpikerAttackPlanCompletionCount { get; private set; }
    public int SpikerAttackAbandonmentCount { get; private set; }
    public int ConsecutiveDefensiveTicks { get; private set; }
    public int LongestDefensiveStreak { get; private set; }
    public int TargetSwitchCount { get; private set; }
    public int OpenRimHoldFireCount { get; private set; }
    public int OpenRimMoveFireCount { get; private set; }
    public int OpenRimReloadWaitCount { get; private set; }
    public int OpenRimTimedPassageCount { get; private set; }
    public int OpenRimShortRouteCount { get; private set; }
    public AdaptiveOffensiveTargetKind? SelectedTargetKind { get; private set; }
    public AdaptiveOffensiveManeuver? ActiveManeuver { get; private set; }
    public AdaptiveOpenRimDefenseManeuver? ActiveOpenRimDefenseManeuver
        { get; private set; }

    public PlayerInput GetInput(AdaptiveOffensiveSnapshot snapshot, Level level)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(level);

        if (previousLives >= 0 && snapshot.Lives < previousLives)
        {
            ClearManeuver();
            ActiveOpenRimDefenseManeuver = null;
        }
        previousLives = snapshot.Lives;

        if (snapshot.State is LevelState.AvoidSpikes or
            LevelState.ExitDelay or LevelState.ExitZoom)
        {
            ActiveOpenRimDefenseManeuver = null;
            return GetSpikeExitInput(snapshot, level);
        }

        if (snapshot.State is not (LevelState.Playing or LevelState.Approach))
        {
            ActiveOpenRimDefenseManeuver = null;
            return default;
        }

        if (TryGetDefensiveInput(snapshot, level, out PlayerInput defensiveInput))
        {
            ConsecutiveDefensiveTicks++;
            LongestDefensiveStreak = Math.Max(
                LongestDefensiveStreak, ConsecutiveDefensiveTicks);
            return defensiveInput;
        }
        ConsecutiveDefensiveTicks = 0;

        IReadOnlyList<AdaptiveOffensiveTarget> ranked = RankTargets(snapshot, level);
        AdaptiveOffensiveManeuver? maneuver =
            ContinueManeuver(snapshot, level, ranked);
        if (maneuver is null)
        {
            RecordIncompleteSpikerAbandonment(ActiveManeuver);
            ActiveManeuver = null;
            foreach (AdaptiveOffensiveTarget candidate in ranked)
            {
                if (!TryPlanManeuver(
                        snapshot, level, candidate, out maneuver))
                    continue;
                SelectTarget(candidate);
                ActiveManeuver = maneuver;
                break;
            }
        }
        if (maneuver is null)
            return default;

        if (maneuver.Stage == AdaptiveOffensiveManeuverStage.Retreating)
            return RetreatOneLane(snapshot, level, maneuver);

        AdaptiveOffensiveTarget? target = ranked.FirstOrDefault(
            candidate => candidate.Identity == maneuver.TargetIdentity);
        if (target is null)
            return default;

        if (maneuver.Stage == AdaptiveOffensiveManeuverStage.Moving)
        {
            int nextLane = maneuver.Route[maneuver.NextRouteIndex];
            bool fire = snapshot.PlayerShotAvailable &&
                ShouldFireDuringMovement(snapshot);
            ActiveManeuver = maneuver with
            {
                NextRouteIndex = maneuver.NextRouteIndex + 1,
                Stage = maneuver.NextRouteIndex + 1 >= maneuver.Route.Count
                    ? AdaptiveOffensiveManeuverStage.Firing
                    : AdaptiveOffensiveManeuverStage.Moving
            };
            return MoveOneLaneTo(nextLane, snapshot, level, fire);
        }

        if (target.AimLane != maneuver.DestinationLane)
        {
            ManeuverReplanCount++;
            ClearManeuver();
            return default;
        }

        if (maneuver.CommittedShots >= maneuver.PlannedShots ||
            (target.Kind == AdaptiveOffensiveTargetKind.Pulsar &&
             !IsLaneSafeAtTick(snapshot, maneuver.DestinationLane, 1)))
        {
            if (target.Kind == AdaptiveOffensiveTargetKind.Pulsar &&
                maneuver.ExitRoute.Count > 0)
            {
                PulsarAttackRetreatCount++;
                ActiveManeuver = maneuver with
                {
                    Stage = AdaptiveOffensiveManeuverStage.Retreating
                };
                return RetreatOneLane(
                    snapshot, level, ActiveManeuver);
            }
            ClearManeuver();
            return default;
        }

        if (snapshot.PlayerLane != maneuver.DestinationLane ||
            !snapshot.PlayerShotAvailable ||
            !target.Vulnerable)
            return default;

        bool clearingObstruction =
            CountInterferingProjectiles(snapshot, target) > 0;
        if (clearingObstruction)
            ObstructionClearFireCount++;
        else
            OffensiveFireCount++;
        AdaptiveOffensiveManeuver advancedManeuver = maneuver with
        {
            CommittedShots = maneuver.CommittedShots + 1
        };
        if (target.Kind == AdaptiveOffensiveTargetKind.Spiker)
        {
            SpikerAttackShotCount++;
            if (advancedManeuver.CommittedShots >=
                advancedManeuver.PlannedShots)
                SpikerAttackPlanCompletionCount++;
        }
        else if (target.Kind == AdaptiveOffensiveTargetKind.Fuseball)
        {
            FuseballAttackShotCount++;
            if (advancedManeuver.CommittedShots >=
                advancedManeuver.PlannedShots)
                FuseballAttackPlanCompletionCount++;
        }
        ActiveManeuver = advancedManeuver;
        return Fire();
    }

    private PlayerInput RetreatOneLane(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        AdaptiveOffensiveManeuver maneuver)
    {
        if (maneuver.NextExitRouteIndex >= maneuver.ExitRoute.Count)
        {
            ClearManeuver();
            return default;
        }

        int nextLane = maneuver.ExitRoute[maneuver.NextExitRouteIndex];
        bool isLastLane =
            maneuver.NextExitRouteIndex + 1 >= maneuver.ExitRoute.Count;
        if (!IsLaneSafeAtTick(snapshot, nextLane, 1))
        {
            ManeuverReplanCount++;
            if (TryGetSafeAdjacentLane(
                    snapshot, level, out int safeLane))
            {
                ClearManeuver();
                return MoveOneLaneTo(
                    safeLane, snapshot, level,
                    snapshot.PlayerShotAvailable &&
                    ShouldFireDuringMovement(snapshot));
            }
            if (snapshot.SuperZapperChargesRemaining > 0)
            {
                ClearManeuver();
                EmergencyZapperCount++;
                return Zap();
            }
            return default;
        }

        if (!isLastLane)
        {
            ActiveManeuver = maneuver with
            {
                NextExitRouteIndex = maneuver.NextExitRouteIndex + 1
            };
        }
        else
            ClearManeuver();
        return MoveOneLaneTo(nextLane, snapshot, level,
            snapshot.PlayerShotAvailable &&
            ShouldFireDuringMovement(snapshot));
    }

    private PlayerInput GetSpikeExitInput(
        AdaptiveOffensiveSnapshot snapshot,
        Level level)
    {
        ClearManeuver();
        AdaptiveOffensiveSpike? currentSpike = snapshot.Spikes
            .Where(spike => spike.Lane == snapshot.PlayerLane)
            .OrderByDescending(spike => spike.Height)
            .Select(spike => (AdaptiveOffensiveSpike?)spike)
            .FirstOrDefault();
        if (snapshot.State == LevelState.ExitZoom &&
            currentSpike is not null &&
            snapshot.PlayerShotAvailable &&
            snapshot.PlayerShots.Count(shot =>
                shot.Lane == snapshot.PlayerLane &&
                shot.Height > currentSpike.Value.Height) < 3)
            return Fire();

        if (snapshot.Spikes.Count == 0)
            return default;
        int targetLane = Enumerable.Range(0, level.PlayableLaneCount)
            .Select(lane => new
            {
                Lane = lane,
                Height = snapshot.Spikes
                    .Where(spike => spike.Lane == lane)
                    .Select(spike => spike.Height)
                    .DefaultIfEmpty()
                    .Max()
            })
            .OrderBy(candidate => candidate.Height)
            .ThenBy(candidate => LaneDistance(
                level, snapshot.PlayerLane, candidate.Lane))
            .ThenBy(candidate => candidate.Lane)
            .First().Lane;
        if (targetLane == snapshot.PlayerLane)
            return snapshot.State == LevelState.ExitZoom &&
                snapshot.PlayerShotAvailable
                ? Fire()
                : default;

        IReadOnlyList<int> route = BuildRouteOptions(
                snapshot.PlayerLane, targetLane, level)
            .FirstOrDefault(candidate =>
                candidate.All(lane => level.IsPlayableLane(lane))) ??
            Array.Empty<int>();
        return route.Count > 0
            ? MoveOneLaneTo(route[0], snapshot, level, fire: false)
            : default;
    }

    private bool TryGetDefensiveInput(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        out PlayerInput input)
    {
        AdaptiveOffensiveEnemyBullet? immediateThreat = snapshot.EnemyBullets
            .Where(bullet => bullet.Lane == snapshot.PlayerLane)
            .Where(bullet =>
                Level.Depth - bullet.Height <= ImmediateProjectileThreatDepth)
            .OrderByDescending(bullet => bullet.Height)
            .Select(bullet => (AdaptiveOffensiveEnemyBullet?)bullet)
            .FirstOrDefault();
        bool safeEscape = TryGetSafeAdjacentLane(
            snapshot, level, out int safeLane);
        bool pulsarHazard =
            IsPulsarLaneUnsafeAtTick(snapshot, snapshot.PlayerLane, 1);
        if (pulsarHazard)
        {
            ActiveOpenRimDefenseManeuver = null;
            bool canShootPulsar =
                snapshot.PlayerShotAvailable &&
                CanInterceptPulsarThreat(snapshot, snapshot.PlayerLane);
            if (canShootPulsar || safeEscape)
            {
                PulsarHazardAvoidanceCount++;
                if (ActiveManeuver?.TargetKind ==
                    AdaptiveOffensiveTargetKind.Pulsar)
                {
                    PulsarAttackRetreatCount++;
                    ClearManeuver();
                }
                DefensiveMoveCount += safeEscape ? 1 : 0;
                OffensiveFireCount += canShootPulsar ? 1 : 0;
                input = safeEscape
                    ? MoveOneLaneTo(
                        safeLane, snapshot, level, canShootPulsar)
                    : Fire();
                return true;
            }
            if (snapshot.SuperZapperChargesRemaining > 0)
            {
                ClearManeuver();
                EmergencyZapperCount++;
                input = Zap();
                return true;
            }
        }

        bool canShootBullet = immediateThreat is not null &&
            snapshot.PlayerShotAvailable &&
            CanInterceptProjectile(snapshot, immediateThreat.Value);
        if (immediateThreat is not null &&
            (canShootBullet || safeEscape))
        {
            ActiveOpenRimDefenseManeuver = null;
            ProjectileDefenseFireCount += canShootBullet ? 1 : 0;
            DefensiveMoveCount += safeEscape ? 1 : 0;
            input = safeEscape
                ? MoveOneLaneTo(safeLane, snapshot, level, canShootBullet)
                : Fire();
            return true;
        }

        AdaptiveOffensiveFlipper? rimThreat = snapshot.Flippers
            .Select(flipper => new
            {
                Flipper = flipper,
                CollisionTick = EstimateRimCollisionTick(
                    snapshot, flipper)
            })
            .Where(candidate => candidate.CollisionTick is >= 0 and
                <= RimDefenseLookaheadTicks)
            .OrderBy(candidate => candidate.CollisionTick)
            .Select(candidate =>
                (AdaptiveOffensiveFlipper?)candidate.Flipper)
            .FirstOrDefault();
        if (rimThreat is AdaptiveOffensiveFlipper threat)
        {
            if (!level.Continuous &&
                TryGetOpenTubeRimDefensiveInput(
                    snapshot, level, threat, out input))
                return true;

            bool canShootThreat =
                snapshot.PlayerShotAvailable &&
                CanInterceptRimFlipper(snapshot, threat);
            if (canShootThreat || safeEscape)
            {
                DefensiveMoveCount += safeEscape ? 1 : 0;
                OffensiveFireCount += canShootThreat ? 1 : 0;
                input = safeEscape
                    ? MoveOneLaneTo(safeLane, snapshot, level, canShootThreat)
                    : Fire();
                return true;
            }

            if (snapshot.SuperZapperChargesRemaining > 0)
            {
                EmergencyZapperCount++;
                input = Zap();
                return true;
            }
        }

        if (!level.Continuous &&
            TryContinueOpenRimDefenseManeuver(
                snapshot, level, out input))
            return true;
        if (level.Continuous)
            ActiveOpenRimDefenseManeuver = null;

        if (immediateThreat is not null &&
            snapshot.SuperZapperChargesRemaining > 0)
        {
            EmergencyZapperCount++;
            input = Zap();
            return true;
        }

        input = default;
        return false;
    }

    private bool TryGetOpenTubeRimDefensiveInput(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        AdaptiveOffensiveFlipper threat,
        out PlayerInput input)
    {
        if (snapshot.PlayerShotAvailable &&
            TryFindRimInterceptionTick(
                snapshot, threat, 0, out int interceptionTick) &&
            IsOpenRimLaneSafeUntil(
                snapshot, snapshot.PlayerLane, interceptionTick, threat.Identity))
        {
            ActiveOpenRimDefenseManeuver = null;
            OpenRimHoldFireCount++;
            OffensiveFireCount++;
            input = Fire();
            return true;
        }

        if (snapshot.PlayerShotAvailable &&
            TryFindRimInterceptionTick(snapshot, threat, 0, out _) &&
            TryGetOpenRimRoute(
                snapshot, level, threat, ignoreThreat: true,
                out IReadOnlyList<int> fireRoute, out bool timedFirePassage))
        {
            int destination = fireRoute[0];
            ActiveOpenRimDefenseManeuver = fireRoute.Count > 1
                ? new AdaptiveOpenRimDefenseManeuver(
                    fireRoute, 1, timedFirePassage)
                : null;
            if (timedFirePassage)
                OpenRimTimedPassageCount++;
            if (fireRoute.Count > 1)
                OpenRimShortRouteCount++;
            OpenRimMoveFireCount++;
            DefensiveMoveCount++;
            OffensiveFireCount++;
            input = MoveOneLaneTo(destination, snapshot, level, fire: true);
            return true;
        }

        if (!snapshot.PlayerShotAvailable &&
            snapshot.PlayerShotCapacityAvailable &&
            snapshot.PlayerShotReloadTicksRemaining is > 0 and <= 3 &&
            TryFindRimInterceptionTick(
                snapshot, threat,
                snapshot.PlayerShotReloadTicksRemaining,
                out interceptionTick) &&
            IsOpenRimLaneSafeUntil(
                snapshot, snapshot.PlayerLane,
                interceptionTick, threat.Identity))
        {
            ActiveOpenRimDefenseManeuver = null;
            OpenRimReloadWaitCount++;
            input = default;
            return true;
        }

        if (TryGetOpenRimRoute(
                snapshot, level, threat, ignoreThreat: false,
                out IReadOnlyList<int> route, out bool timedPassage))
        {
            int destination = route[0];
            ActiveOpenRimDefenseManeuver = route.Count > 1
                ? new AdaptiveOpenRimDefenseManeuver(
                    route, 1, timedPassage)
                : null;
            if (timedPassage)
                OpenRimTimedPassageCount++;
            if (route.Count > 1)
                OpenRimShortRouteCount++;
            DefensiveMoveCount++;
            bool fire = snapshot.PlayerShotAvailable &&
                ShouldFireDuringMovement(snapshot);
            input = MoveOneLaneTo(destination, snapshot, level, fire);
            return true;
        }

        if (snapshot.SuperZapperChargesRemaining > 0)
        {
            ActiveOpenRimDefenseManeuver = null;
            EmergencyZapperCount++;
            input = Zap();
            return true;
        }

        ActiveOpenRimDefenseManeuver = null;
        input = default;
        return true;
    }

    private bool TryContinueOpenRimDefenseManeuver(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        out PlayerInput input)
    {
        AdaptiveOpenRimDefenseManeuver? maneuver =
            ActiveOpenRimDefenseManeuver;
        if (maneuver is null)
        {
            input = default;
            return false;
        }
        if (maneuver.NextRouteIndex >= maneuver.Route.Count)
        {
            ActiveOpenRimDefenseManeuver = null;
            input = default;
            return false;
        }

        int nextRouteIndex = maneuver.NextRouteIndex;
        IReadOnlyList<int> remainingRoute =
            maneuver.Route.Skip(nextRouteIndex).ToArray();
        if (remainingRoute.Count == 0 ||
            !IsOpenRimRouteSafe(
                snapshot, remainingRoute, DefensiveLookaheadTicks))
        {
            ManeuverReplanCount++;
            ActiveOpenRimDefenseManeuver = null;
            input = default;
            return false;
        }

        int destination = remainingRoute[0];
        ActiveOpenRimDefenseManeuver =
            nextRouteIndex + 1 >= maneuver.Route.Count
                ? null
                : maneuver with { NextRouteIndex = nextRouteIndex + 1 };
        DefensiveMoveCount++;
        input = MoveOneLaneTo(
            destination, snapshot, level,
            snapshot.PlayerShotAvailable &&
            ShouldFireDuringMovement(snapshot));
        return true;
    }

    private static bool TryGetOpenRimRoute(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        AdaptiveOffensiveFlipper threat,
        bool ignoreThreat,
        out IReadOnlyList<int> route,
        out bool timedPassage)
    {
        int collisionTick =
            EstimateRimCollisionTick(snapshot, threat) ??
            RimDefenseLookaheadTicks;
        int safetyHorizon = Math.Clamp(
            collisionTick + 1,
            DefensiveLookaheadTicks,
            RimDefenseLookaheadTicks);
        List<(IReadOnlyList<int> Route, bool TimedPassage)> candidates = [];
        foreach (int length in Enumerable.Range(
                     1, MaximumOpenRimRouteLength))
        {
            foreach (int direction in OpenRimDirections(snapshot.PlayerLane, level))
            {
                IReadOnlyList<int>? candidate =
                    BuildStraightOpenRimRoute(
                        snapshot.PlayerLane, direction, length, level);
                if (candidate is null ||
                    !IsOpenRimRouteSafe(
                        snapshot, candidate, safetyHorizon,
                        ignoreThreat ? threat.Identity : null))
                    continue;

                bool candidateUsesTimedPassage = !ignoreThreat &&
                    candidate
                        .Select((lane, index) => new
                        {
                            Lane = lane,
                            Tick = index + 1
                        })
                        .Any(step =>
                            !IsLaneSafeAtTick(
                                snapshot, step.Lane, step.Tick) &&
                            IsOpenRimLaneSafeAtTick(
                                snapshot, step.Lane, step.Tick));
                candidates.Add((candidate, candidateUsesTimedPassage));
            }
        }
        if (candidates.Count > 0)
        {
            (route, timedPassage) = candidates
                .OrderBy(candidate => candidate.Route.Count)
                .ThenByDescending(candidate => EndpointClearance(
                    level, candidate.Route[^1]))
                .ThenBy(candidate => candidate.Route[0])
                .First();
            return true;
        }
        route = Array.Empty<int>();
        timedPassage = false;
        return false;
    }

    private static IReadOnlyList<int>? BuildStraightOpenRimRoute(
        int fromLane,
        int direction,
        int length,
        Level level)
    {
        List<int> route = new(length);
        int lane = fromLane;
        for (int index = 0; index < length; index++)
        {
            if (!level.TryGetAdjacentLane(
                    lane, direction, out int destination))
                return null;
            route.Add(destination);
            lane = destination;
        }
        return route;
    }

    private static IReadOnlyList<int> OpenRimDirections(
        int lane, Level level)
    {
        if (lane == 0)
            return [1];
        if (lane == level.PlayableLaneCount - 1)
            return [-1];
        return [1, -1];
    }

    private static int EndpointClearance(Level level, int lane) =>
        Math.Min(lane, level.PlayableLaneCount - 1 - lane);

    private static bool IsOpenRimRouteSafe(
        AdaptiveOffensiveSnapshot snapshot,
        IReadOnlyList<int> route,
        int safetyHorizon,
        int? ignoredFlipperIdentity = null)
    {
        if (route.Count == 0 ||
            route.Count > MaximumOpenRimRouteLength)
            return false;
        for (int index = 0; index < route.Count; index++)
        {
            if (!IsOpenRimLaneSafeAtTick(
                    snapshot, route[index], index + 1,
                    ignoredFlipperIdentity))
                return false;
        }

        int destination = route[^1];
        int finalTick = Math.Max(route.Count, safetyHorizon);
        for (int tick = route.Count + 1; tick <= finalTick; tick++)
        {
            if (!IsOpenRimLaneSafeAtTick(
                    snapshot, destination, tick,
                    ignoredFlipperIdentity))
                return false;
        }
        return true;
    }

    private static bool IsOpenRimLaneSafeUntil(
        AdaptiveOffensiveSnapshot snapshot,
        int lane,
        int finalTick,
        int ignoredFlipperIdentity)
    {
        for (int tick = 1; tick <= finalTick; tick++)
            if (!IsOpenRimLaneSafeAtTick(
                    snapshot, lane, tick, ignoredFlipperIdentity))
                return false;
        return true;
    }

    public IReadOnlyList<AdaptiveOffensiveTarget> RankTargets(
        AdaptiveOffensiveSnapshot snapshot, Level level)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(level);
        List<AdaptiveOffensiveTarget> targets = [];

        foreach (AdaptiveOffensiveFlipper flipper in snapshot.Flippers)
            targets.Add(EvaluateFlipper(snapshot, level, flipper));
        foreach (AdaptiveOffensiveTanker tanker in snapshot.Tankers)
            targets.Add(EvaluateTanker(snapshot, level, tanker));
        foreach (AdaptiveOffensiveFuseball fuseball in snapshot.Fuseballs)
            targets.Add(EvaluateFuseball(snapshot, level, fuseball));
        foreach (AdaptiveOffensiveSpiker spiker in snapshot.Spikers)
            targets.Add(EvaluateSpiker(snapshot, level, spiker));
        foreach (AdaptiveOffensivePulsar pulsar in snapshot.Pulsars)
            targets.Add(EvaluatePulsar(snapshot, level, pulsar));

        AddUsefulSpikeTargets(snapshot, level, targets);

        return targets
            .Where(target => target.Kind !=
                AdaptiveOffensiveTargetKind.Spiker || target.Vulnerable)
            .Where(target => target.RimArrivalTicks >= 0 ||
                target.Kind == AdaptiveOffensiveTargetKind.Spike)
            .Where(target =>
                target.CommittedHits < target.PlannedShots ||
                target.Kind == AdaptiveOffensiveTargetKind.Spiker &&
                target.Identity == selectedTargetIdentity)
            .OrderByDescending(target =>
                target.Score +
                (selectedTargetIdentity == target.Identity ? 35f : 0f))
            .ThenBy(target => target.MovementTicks)
            .ThenBy(target => target.InterceptionTicks)
            .ThenBy(target => target.Identity)
            .ToArray();
    }

    private AdaptiveOffensiveTarget EvaluateFlipper(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        AdaptiveOffensiveFlipper flipper)
    {
        (int lane, float height, int movementTicks, int interceptionTicks) =
            SolveFlipperInterception(snapshot, level, flipper);
        float arrival = RimArrivalTicks(height, flipper.ClimbSpeed);
        bool obstructed = HasLaneObstruction(snapshot, lane, height);
        int plannedShots = CalculatePlannedShots(
            snapshot, lane, height, 1, movementTicks, interceptionTicks,
            includeSafetyShot: flipper.FiringEligible);
        int committed = CountCommittedShots(snapshot, lane, plannedShots);
        float score = 135f + UrgencyScore(arrival) -
            movementTicks * 1.25f - interceptionTicks * 0.15f;
        if (height >= 370f)
            score += 110f;
        if (obstructed)
            score -= 20f;
        if (IsLaneUnsafe(snapshot, lane))
            score -= 80f;
        return new AdaptiveOffensiveTarget(
            flipper.Identity,
            AdaptiveOffensiveTargetKind.Flipper,
            lane,
            height,
            score,
            arrival,
            interceptionTicks,
            movementTicks,
            1,
            committed,
            plannedShots,
            Vulnerable: true,
            obstructed,
            SpikeProtected: false,
            flipper.IsTankerCargo);
    }

    private AdaptiveOffensiveTarget EvaluateTanker(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        AdaptiveOffensiveTanker tanker)
    {
        float arrival = RimArrivalTicks(
            tanker.Height, tanker.ClimbSpeed);
        int movement = MovementTicks(
            snapshot, level, tanker.Lane);
        int interception = InterceptionTicks(
            snapshot.PlayerDepth,
            tanker.Height,
            tanker.ClimbSpeed,
            movement);
        bool obstructed = HasLaneObstruction(
            snapshot, tanker.Lane, tanker.Height);
        bool protectedBySpike = !tanker.IsVulnerable ||
            tanker.State != TankerState.Climbing;
        int plannedShots = CalculatePlannedShots(
            snapshot, tanker.Lane, tanker.Height,
            Tanker.PlayerHitsToDestroy, movement, interception,
            includeSafetyShot: !protectedBySpike &&
                tanker.FiringEligible);
        int committed = CountCommittedShots(
            snapshot, tanker.Lane, plannedShots);
        float score = 118f + UrgencyScore(arrival) -
            movement * 0.9f - interception * 0.08f;
        if (protectedBySpike)
            score -= 500f;
        if (obstructed)
            score -= 18f;
        return new AdaptiveOffensiveTarget(
            tanker.Identity,
            AdaptiveOffensiveTargetKind.Tanker,
            tanker.Lane,
            tanker.Height,
            score,
            arrival,
            interception,
            movement,
            Tanker.PlayerHitsToDestroy,
            committed,
            plannedShots,
            Vulnerable: !protectedBySpike,
            obstructed,
            protectedBySpike,
            IsTankerCargo: false,
            CargoSpecies: tanker.CargoSpecies);
    }

    private AdaptiveOffensiveTarget EvaluateFuseball(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        AdaptiveOffensiveFuseball fuseball)
    {
        (int lane, float height, int w, FuseballState state) =
            ForecastFuseball(fuseball, 0);
        int movement = MovementTicks(snapshot, level, lane);
        int shotTicks = InterceptionTicks(
            snapshot.PlayerDepth, height,
            state is FuseballState.Climbing or FuseballState.TerminalRimward
                ? fuseball.ClimbSpeed
                : 0f,
            movement);
        (lane, height, w, state) = ForecastFuseball(fuseball, shotTicks);
        movement = MovementTicks(snapshot, level, lane);
        int interception = InterceptionTicks(
            snapshot.PlayerDepth, height,
            state is FuseballState.Climbing or FuseballState.TerminalRimward
                ? fuseball.ClimbSpeed
                : 0f,
            movement);
        float arrival = RimArrivalTicks(height,
            state is FuseballState.Climbing or FuseballState.TerminalRimward
                ? fuseball.ClimbSpeed
                : 0f);
        bool vulnerable = state == FuseballState.TerminalRimward ||
            w is > 1 and < 7;
        bool obstructed = HasLaneObstruction(snapshot, lane, height);
        int plannedShots = CalculatePlannedShots(
            snapshot, lane, height, 1, movement, interception,
            includeSafetyShot: false);
        int committed = CountCommittedShots(snapshot, lane, plannedShots);
        float score = 115f + UrgencyScore(arrival) -
            movement * 1.1f - interception * 0.12f;
        if (!vulnerable)
            score -= 35f;
        return new AdaptiveOffensiveTarget(
            fuseball.Identity,
            AdaptiveOffensiveTargetKind.Fuseball,
            lane,
            height,
            score,
            arrival,
            interception,
            movement,
            1,
            committed,
            plannedShots,
            vulnerable,
            obstructed,
            SpikeProtected: false,
            IsTankerCargo: false);
    }

    private AdaptiveOffensiveTarget EvaluateSpiker(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        AdaptiveOffensiveSpiker spiker)
    {
        float arrival = spiker.State is SpikerState.Building
            ? RimArrivalTicks(spiker.Height, spiker.ClimbSpeed)
            : RimArrivalTicks(spiker.Height, 0);
        int movement = MovementTicks(snapshot, level, spiker.Lane);
        int interception = InterceptionTicks(
            snapshot.PlayerDepth,
            spiker.Height,
            spiker.State == SpikerState.Building ? spiker.ClimbSpeed : 0,
            movement);
        bool obstructed = HasLaneObstruction(
            snapshot, spiker.Lane, spiker.Height);
        float score = 20f + UrgencyScore(arrival) -
            movement * 1.5f - interception * 0.08f;
        AdaptiveOffensiveSpike? obstructionSpike = snapshot.Spikes
            .Where(spike => spike.Lane == spiker.Lane && spike.Height > 300)
            .OrderByDescending(spike => spike.Height)
            .Select(spike => (AdaptiveOffensiveSpike?)spike)
            .FirstOrDefault();
        if (obstructionSpike is not null)
            score += 24f;
        // A committed Spiker attack reserves one ordinary hit, every currently
        // obstructing projectile, and one possible additional projectile.  The
        // last allowance is independent of the current reload flag because it
        // can change while the player is executing the attack.
        int plannedShots = 1 +
            CountInterferingProjectiles(
                snapshot, spiker.Lane, spiker.Height,
                movement, interception) +
            1;
        return new AdaptiveOffensiveTarget(
            spiker.Identity,
            AdaptiveOffensiveTargetKind.Spiker,
            spiker.Lane,
            spiker.Height,
            score,
            arrival,
            interception,
            movement,
            1,
            CountCommittedShots(snapshot, spiker.Lane, plannedShots),
            plannedShots,
            Vulnerable: spiker.State == SpikerState.Building,
            obstructed,
            SpikeProtected: false,
            IsTankerCargo: false);
    }

    private AdaptiveOffensiveTarget EvaluatePulsar(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        AdaptiveOffensivePulsar pulsar)
    {
        (int lane, float height, int movement, int interception) =
            SolvePulsarInterception(snapshot, level, pulsar);
        float arrival = PulsarRimArrivalTicks(pulsar);
        bool obstructed = HasLaneObstruction(snapshot, lane, height);
        int plannedShots = CalculatePlannedShots(
            snapshot, lane, height, 1, movement, interception,
            includeSafetyShot: false);
        int committed = CountCommittedShots(
            snapshot, lane, plannedShots);
        float score = 128f + UrgencyScore(arrival) -
            movement * 1.05f - interception * 0.12f;
        if (height >= 370f)
            score += 95f;
        if (obstructed)
            score -= 20f;
        return new AdaptiveOffensiveTarget(
            pulsar.Identity,
            AdaptiveOffensiveTargetKind.Pulsar,
            lane,
            height,
            score,
            arrival,
            interception,
            movement,
            1,
            committed,
            plannedShots,
            Vulnerable: true,
            obstructed,
            SpikeProtected: false,
            pulsar.IsTankerCargo);
    }

    private void AddUsefulSpikeTargets(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        ICollection<AdaptiveOffensiveTarget> targets)
    {
        foreach (AdaptiveOffensiveTanker tanker in snapshot.Tankers
                     .Where(candidate => !candidate.IsVulnerable &&
                         candidate.ProtectingSpikeHeight is > 0))
        {
            AdaptiveOffensiveSpike spike = snapshot.Spikes.First(candidate =>
                candidate.Lane == tanker.Lane &&
                candidate.Height == tanker.ProtectingSpikeHeight);
            int movement = MovementTicks(snapshot, level, spike.Lane);
            int interception = InterceptionTicks(
                snapshot.PlayerDepth, tanker.Height, 0, movement);
            float tankerArrival = RimArrivalTicks(
                tanker.Height, tanker.ClimbSpeed);
            int hitsRequired = Math.Max(1,
                (int)Math.Floor(
                    (spike.Height - tanker.Height) /
                    Spike.ShorteningPerHit) + 1);
            int plannedShots = hitsRequired +
                CountInterferingProjectiles(
                    snapshot, spike.Lane, spike.Height,
                    movement, interception);
            targets.Add(new AdaptiveOffensiveTarget(
                80_000 + spike.Lane,
                AdaptiveOffensiveTargetKind.Spike,
                spike.Lane,
                spike.Height,
                145f + UrgencyScore(tankerArrival) - movement * 1.2f,
                tankerArrival,
                interception,
                movement,
                hitsRequired,
                CountCommittedShots(snapshot, spike.Lane, plannedShots),
                plannedShots,
                Vulnerable: true,
                HasLaneObstruction(snapshot, spike.Lane, spike.Height),
                SpikeProtected: false,
                IsTankerCargo: false));
        }
    }

    private (int Lane, float Height, int MovementTicks, int InterceptionTicks)
        SolveFlipperInterception(
            AdaptiveOffensiveSnapshot snapshot,
            Level level,
            AdaptiveOffensiveFlipper flipper)
    {
        int interception = InterceptionTicks(
            snapshot.PlayerDepth, flipper.Height, flipper.ClimbSpeed, 0);
        FlipperForecast forecast = ForecastFlipper(flipper, interception);
        int movement = ChooseFlipperAimLane(
            snapshot, level, forecast, out int lane);
        for (int pass = 0; pass < 2; pass++)
        {
            interception = InterceptionTicks(
                snapshot.PlayerDepth, forecast.Height,
                flipper.ClimbSpeed, movement);
            forecast = ForecastFlipper(flipper, interception);
            movement = ChooseFlipperAimLane(
                snapshot, level, forecast, out lane);
        }
        return (lane, forecast.Height, movement, interception);
    }

    private (int Lane, float Height, int MovementTicks, int InterceptionTicks)
        SolvePulsarInterception(
            AdaptiveOffensiveSnapshot snapshot,
            Level level,
            AdaptiveOffensivePulsar pulsar)
    {
        int interception = InterceptionTicks(
            snapshot.PlayerDepth, pulsar.Height,
            PulsarTowardRimSpeed(pulsar), 0);
        PulsarForecast forecast = ForecastPulsar(pulsar, interception);
        int movement = MovementTicks(snapshot, level, forecast.Lane);
        for (int pass = 0; pass < 2; pass++)
        {
            interception = InterceptionTicks(
                snapshot.PlayerDepth, forecast.Height,
                PulsarTowardRimSpeed(pulsar), movement);
            forecast = ForecastPulsar(pulsar, interception);
            movement = MovementTicks(snapshot, level, forecast.Lane);
        }
        return (forecast.Lane, forecast.Height, movement, interception);
    }

    private static int ChooseFlipperAimLane(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        FlipperForecast forecast,
        out int lane)
    {
        int[] candidates = forecast.State == FlipperState.Flipping
            ? [forecast.Lane, forecast.DestinationLane]
            : [forecast.Lane];
        lane = candidates
            .Distinct()
            .OrderBy(candidate => LaneDistance(
                level, snapshot.PlayerLane, candidate))
            .ThenBy(candidate => candidate)
            .First();
        return MovementTicks(snapshot, level, lane);
    }

    private static FlipperForecast ForecastFlipper(
        AdaptiveOffensiveFlipper flipper, int ticks)
    {
        if (flipper.Trajectory is not { Count: > 0 } trajectory)
        {
            return new FlipperForecast(
                flipper.Lane, flipper.DestinationLane,
                flipper.Height, flipper.State);
        }
        return trajectory[Math.Clamp(ticks, 0, trajectory.Count - 1)];
    }

    private static PulsarForecast ForecastPulsar(
        AdaptiveOffensivePulsar pulsar, int ticks)
    {
        if (pulsar.Trajectory is not { Count: > 0 } trajectory)
        {
            return new PulsarForecast(
                pulsar.Lane, pulsar.Height, pulsar.State,
                pulsar.TurnAngle, pulsar.TotalTurnAngle);
        }
        return trajectory[Math.Clamp(ticks, 0, trajectory.Count - 1)];
    }

    private static float PulsarTowardRimSpeed(
        AdaptiveOffensivePulsar pulsar) =>
        pulsar.State is PulsarState.Climbing or PulsarState.Flipping
            ? pulsar.ClimbSpeed
            : 0;

    private static float PulsarRimArrivalTicks(
        AdaptiveOffensivePulsar pulsar)
    {
        if (pulsar.Trajectory is not { Count: > 0 } trajectory)
            return RimArrivalTicks(
                pulsar.Height, PulsarTowardRimSpeed(pulsar));
        for (int tick = 0; tick < trajectory.Count; tick++)
            if (trajectory[tick].Height >= Level.Depth)
                return tick;
        return float.MaxValue;
    }

    private static (int Lane, float Height, int W, FuseballState State)
        ForecastFuseball(AdaptiveOffensiveFuseball fuseball, int ticks)
    {
        if (fuseball.Trajectory is not { Count: > 0 } trajectory)
            return (fuseball.Lane, fuseball.Height, fuseball.W, fuseball.State);
        FuseballForecast forecast =
            trajectory[Math.Clamp(ticks, 0, trajectory.Count - 1)];
        return (forecast.Lane, forecast.Height, forecast.W, forecast.State);
    }

    private AdaptiveOffensiveManeuver? ContinueManeuver(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        IReadOnlyList<AdaptiveOffensiveTarget> ranked)
    {
        if (ActiveManeuver is not { } maneuver)
            return null;
        if (maneuver.Stage == AdaptiveOffensiveManeuverStage.Retreating)
            return maneuver;

        AdaptiveOffensiveTarget? target = ranked.FirstOrDefault(
            candidate => candidate.Identity == maneuver.TargetIdentity);
        if (target is null || !target.Vulnerable)
        {
            if (maneuver.TargetKind == AdaptiveOffensiveTargetKind.Pulsar &&
                snapshot.PlayerLane == maneuver.DestinationLane &&
                maneuver.ExitRoute.Count > 0)
                return maneuver with
                {
                    Stage = AdaptiveOffensiveManeuverStage.Retreating
                };
            return null;
        }

        AdaptiveOffensiveTarget retained = target;
        AdaptiveOffensiveTarget best = ranked.Count > 0 ? ranked[0] : retained;
        if (maneuver.TargetKind != AdaptiveOffensiveTargetKind.Spiker &&
            best.Identity != retained.Identity &&
            best.Score > retained.Score + 100f &&
            best.RimArrivalTicks + 35f < retained.RimArrivalTicks)
        {
            ManeuverReplanCount++;
            return null;
        }

        if (maneuver.NextRouteIndex > 0)
        {
            int expectedLane = maneuver.Route[maneuver.NextRouteIndex - 1];
            if (snapshot.PlayerLane != expectedLane)
            {
                ManeuverReplanCount++;
                return null;
            }
        }
        if (maneuver.Stage == AdaptiveOffensiveManeuverStage.Firing &&
            (snapshot.PlayerLane != maneuver.DestinationLane ||
             retained.AimLane != maneuver.DestinationLane))
        {
            ManeuverReplanCount++;
            return null;
        }
        if (maneuver.Stage == AdaptiveOffensiveManeuverStage.Moving)
        {
            if (maneuver.NextRouteIndex >= maneuver.Route.Count)
                return maneuver with
                {
                    Stage = AdaptiveOffensiveManeuverStage.Firing
                };
            for (int index = maneuver.NextRouteIndex;
                 index < maneuver.Route.Count;
                 index++)
            {
                int arrivalTick =
                    index - maneuver.NextRouteIndex + 1;
                int plannedReleaseTick =
                    CalculatePlannedTankerReleaseTick(
                        retained,
                        maneuver.Route.Count -
                        maneuver.NextRouteIndex);
                if (IsLaneSafeAtTick(
                        snapshot, maneuver.Route[index], arrivalTick,
                        retained, plannedReleaseTick))
                    continue;
                ManeuverReplanCount++;
                return null;
            }
            int nextLane = maneuver.Route[maneuver.NextRouteIndex];
            if (!AreAdjacent(level, snapshot.PlayerLane, nextLane))
            {
                ManeuverReplanCount++;
                return null;
            }
        }
        return maneuver;
    }

    private bool TryPlanManeuver(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        AdaptiveOffensiveTarget target,
        out AdaptiveOffensiveManeuver? maneuver)
    {
        maneuver = null;
        if (!target.Vulnerable || target.CommittedHits >= target.PlannedShots)
            return false;

        foreach (IReadOnlyList<int> route in BuildRouteOptions(
                     snapshot.PlayerLane, target.AimLane, level))
        {
            if (route.Select((lane, index) =>
                    IsRimFuseballBarrierAtTick(
                        snapshot, lane, index + 1))
                .Any(blocked => blocked))
                FuseballRimBlockCount++;
            IReadOnlyList<int> exitRoute =
                target.Kind == AdaptiveOffensiveTargetKind.Pulsar
                    ? BuildPulsarExitRoute(
                        snapshot, level, route, target)
                    : Array.Empty<int>();
            if (!IsRouteSafe(snapshot, route, exitRoute, target))
                continue;
            int obstructionCount = CountInterferingProjectiles(
                snapshot, target);
            maneuver = new AdaptiveOffensiveManeuver(
                target.Identity,
                target.Kind,
                target.AimLane,
                route,
                NextRouteIndex: 0,
                target.PlannedShots,
                CountCommittedShots(
                    snapshot, target.AimLane, target.PlannedShots),
                obstructionCount,
                snapshot.Tick,
                route.Count == 0
                    ? AdaptiveOffensiveManeuverStage.Firing
                    : AdaptiveOffensiveManeuverStage.Moving,
                exitRoute);
            return true;
        }
        return false;
    }

    private static bool IsRimFuseballBarrierAtTick(
        AdaptiveOffensiveSnapshot snapshot,
        int lane,
        int ticks)
    {
        foreach (AdaptiveOffensiveFuseball fuseball in snapshot.Fuseballs)
        {
            (int forecastLane, float height, int w,
                FuseballState state) = ForecastFuseball(fuseball, ticks);
            if (forecastLane == lane &&
                height == Level.Depth &&
                state == FuseballState.Lateral &&
                w is > 1 and < 7)
                return true;
        }
        return false;
    }

    private static IReadOnlyList<IReadOnlyList<int>> BuildRouteOptions(
        int fromLane,
        int toLane,
        Level level)
    {
        if (fromLane == toLane)
            return [Array.Empty<int>()];

        int direction = level.FindShortestDirection(fromLane, toLane);
        List<IReadOnlyList<int>> routes =
            [BuildRoute(fromLane, toLane, direction, level)];
        if (level.Continuous)
            routes.Add(BuildRoute(fromLane, toLane, -direction, level));
        return routes
            .OrderBy(route => route.Count)
            .ToArray();
    }

    private static IReadOnlyList<int> BuildRoute(
        int fromLane,
        int toLane,
        int direction,
        Level level)
    {
        List<int> route = [];
        int lane = fromLane;
        for (int step = 0;
             step < level.PlayableLaneCount && lane != toLane;
             step++)
        {
            if (!level.TryGetAdjacentLane(
                    lane,
                    direction > 0 ? -1 : 1,
                    out int next))
                break;
            route.Add(next);
            lane = next;
        }
        return route.Count > 0 && lane == toLane
            ? route.ToArray()
            : Array.Empty<int>();
    }

    private static bool IsRouteSafe(
        AdaptiveOffensiveSnapshot snapshot,
        IReadOnlyList<int> route,
        IReadOnlyList<int> exitRoute,
        AdaptiveOffensiveTarget target)
    {
        int? plannedTankerReleaseTick =
            target.Kind == AdaptiveOffensiveTargetKind.Tanker &&
            target.CargoSpecies == TankerCargoSpecies.Pulsar
                ? CalculatePlannedTankerReleaseTick(
                    target, route.Count)
                : null;
        if (route.Count == 0 && snapshot.PlayerLane != target.AimLane)
            return false;
        for (int index = 0; index < route.Count; index++)
            if (!IsLaneSafeAtTick(
                    snapshot, route[index], index + 1,
                    target, plannedTankerReleaseTick))
                return false;

        int firingTicks = Math.Max(1,
            target.InterceptionTicks - route.Count);
        int projectedAttackEnd = route.Count +
            Math.Min(firingTicks, DefensiveLookaheadTicks);
        if (target.Kind == AdaptiveOffensiveTargetKind.Pulsar)
        {
            int remainingShots =
                Math.Max(1, target.PlannedShots - target.CommittedHits);
            projectedAttackEnd = route.Count +
                1 + (remainingShots - 1) * 3;
        }
        int safetyEnd = Math.Min(
            MaximumPredictionIndex,
            target.Kind == AdaptiveOffensiveTargetKind.Tanker &&
            target.CargoSpecies == TankerCargoSpecies.Pulsar &&
            plannedTankerReleaseTick.HasValue
                ? Math.Max(
                    projectedAttackEnd,
                    plannedTankerReleaseTick.Value +
                    DefensiveLookaheadTicks)
                : projectedAttackEnd);
        for (int tick = route.Count + 1; tick <= safetyEnd; tick++)
            if (!IsLaneSafeAtTick(
                    snapshot, target.AimLane, tick,
                    target, plannedTankerReleaseTick))
                return false;

        if (target.Kind == AdaptiveOffensiveTargetKind.Pulsar &&
            exitRoute.Count == 0)
            return false;
        for (int index = 0; index < exitRoute.Count; index++)
        {
            int exitTick = safetyEnd + index + 1;
            if (exitTick > MaximumPredictionIndex ||
                !IsLaneSafeAtTick(
                    snapshot, exitRoute[index], exitTick,
                    target, plannedTankerReleaseTick))
                return false;
        }
        return true;
    }

    private static int CalculatePlannedTankerReleaseTick(
        AdaptiveOffensiveTarget target, int remainingMovementTicks)
    {
        if (target.Kind != AdaptiveOffensiveTargetKind.Tanker ||
            target.CargoSpecies != TankerCargoSpecies.Pulsar)
            return MaximumPredictionIndex + 1;
        return Math.Min(
            MaximumPredictionIndex,
            Math.Max(
                1,
                target.InterceptionTicks - target.MovementTicks +
                remainingMovementTicks));
    }

    private static IReadOnlyList<int> BuildPulsarExitRoute(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        IReadOnlyList<int> route,
        AdaptiveOffensiveTarget target)
    {
        int remainingShots =
            Math.Max(1, target.PlannedShots - target.CommittedHits);
        int exitTick =
            route.Count + 1 + (remainingShots - 1) * 3 + 1;
        foreach (int direction in new[] { 1, -1 })
        {
            if (level.TryGetAdjacentLane(
                    target.AimLane, direction, out int lane) &&
                IsLaneSafeAtTick(snapshot, lane, exitTick))
                return [lane];
        }
        return Array.Empty<int>();
    }

    private void SelectTarget(AdaptiveOffensiveTarget target)
    {
        if (selectedTargetIdentity != target.Identity)
        {
            if (selectedTargetIdentity is not null)
                TargetSwitchCount++;
            selectedTargetIdentity = target.Identity;
            SelectedTargetKind = target.Kind;
            if (target.Kind == AdaptiveOffensiveTargetKind.Fuseball)
                FuseballAttackCommitCount++;
            else if (target.Kind == AdaptiveOffensiveTargetKind.Spiker)
                SpikerAttackCommitCount++;
        }
    }

    private void ClearManeuver()
    {
        RecordIncompleteSpikerAbandonment(ActiveManeuver);
        ActiveManeuver = null;
        selectedTargetIdentity = null;
        SelectedTargetKind = null;
    }

    private void RecordIncompleteSpikerAbandonment(
        AdaptiveOffensiveManeuver? maneuver)
    {
        if (maneuver is
            {
                TargetKind: AdaptiveOffensiveTargetKind.Spiker,
                CommittedShots: int committed,
                PlannedShots: int planned
            } &&
            committed < planned)
            SpikerAttackAbandonmentCount++;
    }

    private static bool CanInterceptProjectile(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveEnemyBullet projectile)
    {
        if (snapshot.PlayerLane != projectile.Lane)
            return false;
        float relativeClosingSpeed =
            Shot.MovementSpeed + projectile.MovementSpeed;
        float meetingTicks = (snapshot.PlayerDepth - projectile.Height) /
            relativeClosingSpeed;
        return meetingTicks >= 0 &&
            meetingTicks <=
                Math.Max(1, (snapshot.PlayerDepth - projectile.Height) /
                    Math.Max(projectile.MovementSpeed, 0.01f));
    }

    private static bool CanInterceptRimFlipper(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveFlipper flipper) =>
        TryFindRimInterceptionTick(snapshot, flipper, 0, out _);

    private static bool TryFindRimInterceptionTick(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveFlipper flipper,
        int shotReleaseDelay,
        out int interceptionTick)
    {
        if (snapshot.PlayerLane != flipper.Lane &&
            snapshot.PlayerLane != flipper.DestinationLane)
        {
            interceptionTick = -1;
            return false;
        }

        int collisionTick =
            EstimateRimCollisionTick(snapshot, flipper) ?? 0;
        int limit = collisionTick > 0
            ? collisionTick
            : RimDefenseLookaheadTicks;
        for (int tick = shotReleaseDelay + 1; tick <= limit; tick++)
        {
            FlipperForecast forecast = ForecastFlipper(flipper, tick);
            bool matchingLane =
                forecast.Lane == snapshot.PlayerLane ||
                (forecast.State == FlipperState.Flipping &&
                 forecast.DestinationLane == snapshot.PlayerLane);
            float shotHeight =
                snapshot.PlayerDepth -
                Shot.MovementSpeed * (tick - shotReleaseDelay);
            float separation = forecast.Height - shotHeight;
            if (matchingLane && separation > 0 && separation < 16)
            {
                interceptionTick = tick;
                return true;
            }
        }
        interceptionTick = -1;
        return false;
    }

    private static int? EstimateRimCollisionTick(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveFlipper flipper)
    {
        if (flipper.Trajectory is not { Count: > 0 } trajectory)
        {
            return flipper.Height >= Level.Depth &&
                flipper.Lane == snapshot.PlayerLane
                ? 0
                : null;
        }
        for (int tick = 1;
             tick < Math.Min(trajectory.Count, RimDefenseLookaheadTicks + 1);
             tick++)
        {
            FlipperForecast forecast = trajectory[tick];
            if (forecast.Height >= Level.Depth &&
                forecast.Lane == snapshot.PlayerLane)
                return tick;
        }
        return null;
    }

    private static bool CanInterceptPulsarThreat(
        AdaptiveOffensiveSnapshot snapshot,
        int lane)
    {
        float shotHeight = snapshot.PlayerDepth - Shot.MovementSpeed;
        foreach (AdaptiveOffensivePulsar pulsar in snapshot.Pulsars)
        {
            PulsarForecast forecast = ForecastPulsar(pulsar, 1);
            float separation = forecast.Height - shotHeight;
            if (forecast.Lane == lane &&
                separation > 0 && separation < 16)
                return true;
        }
        return false;
    }

    private static bool ShouldFireDuringMovement(
        AdaptiveOffensiveSnapshot snapshot)
    {
        AdaptiveOffensiveEnemyBullet? bullet = snapshot.EnemyBullets
            .Where(candidate => candidate.Lane == snapshot.PlayerLane)
            .Where(candidate =>
                Level.Depth - candidate.Height <=
                    ImmediateProjectileThreatDepth)
            .OrderByDescending(candidate => candidate.Height)
            .Select(candidate =>
                (AdaptiveOffensiveEnemyBullet?)candidate)
            .FirstOrDefault();
        if (bullet is not null &&
            CanInterceptProjectile(snapshot, bullet.Value))
            return true;

        return snapshot.Flippers.Any(flipper =>
                flipper.Lane == snapshot.PlayerLane &&
                CanInterceptRimFlipper(snapshot, flipper)) ||
            CanInterceptPulsarThreat(snapshot, snapshot.PlayerLane);
    }

    private static bool HasLaneObstruction(
        AdaptiveOffensiveSnapshot snapshot, int lane, float targetHeight) =>
        snapshot.EnemyBullets.Any(bullet =>
            bullet.Lane == lane && bullet.Height > targetHeight);

    private static bool IsLaneUnsafe(
        AdaptiveOffensiveSnapshot snapshot, int lane) =>
        !IsLaneSafeAtTick(snapshot, lane, 1);

    private static bool IsLaneSafeAtTick(
        AdaptiveOffensiveSnapshot snapshot,
        int lane,
        int ticks,
        AdaptiveOffensiveTarget? plannedTarget = null,
        int? plannedTankerReleaseTick = null) =>
        IsLaneSafeAtTick(
            snapshot, lane, ticks, false,
            plannedTarget, plannedTankerReleaseTick);

    private static bool IsOpenRimLaneSafeAtTick(
        AdaptiveOffensiveSnapshot snapshot,
        int lane,
        int ticks,
        int? ignoredFlipperIdentity = null) =>
        IsLaneSafeAtTick(
            snapshot, lane, ticks,
            allowTimedOpenRimPassage: true,
            plannedTarget: null,
            plannedTankerReleaseTick: null,
            ignoredFlipperIdentity: ignoredFlipperIdentity);

    private static bool IsLaneSafeAtTick(
        AdaptiveOffensiveSnapshot snapshot,
        int lane,
        int ticks,
        bool allowTimedOpenRimPassage,
        AdaptiveOffensiveTarget? plannedTarget,
        int? plannedTankerReleaseTick,
        int? ignoredFlipperIdentity = null)
    {
        if (snapshot.Spikes.Any(spike =>
                spike.Lane == lane &&
                spike.Height > Level.Depth))
            return false;

        foreach (AdaptiveOffensiveEnemyBullet bullet in snapshot.EnemyBullets
                     .Where(candidate => candidate.Lane == lane))
        {
            float projectedHeight =
                bullet.Height + bullet.MovementSpeed * ticks;
            if (projectedHeight <= Level.Depth &&
                Level.Depth - projectedHeight < 8)
                return false;
        }

        foreach (AdaptiveOffensiveFlipper flipper in snapshot.Flippers)
        {
            if (ignoredFlipperIdentity == flipper.Identity)
                continue;
            FlipperForecast forecast = ForecastFlipper(flipper, ticks);
            bool occupiesRimLane =
                forecast.Height >= Level.Depth &&
                (!allowTimedOpenRimPassage ||
                 forecast.State != FlipperState.Flipping) &&
                (forecast.Lane == lane ||
                 forecast.State == FlipperState.Flipping &&
                 forecast.DestinationLane == lane);
            if (occupiesRimLane)
                return false;
        }

        foreach (AdaptiveOffensiveFuseball fuseball in snapshot.Fuseballs)
        {
            (int fuseballLane, float height, int w, FuseballState state) =
                ForecastFuseball(fuseball, ticks);
            if (fuseballLane == lane &&
                height == Level.Depth &&
                state == FuseballState.Lateral &&
                w is > 1 and < 7)
                return false;
        }

        return !IsPulsarLaneUnsafeAtTick(
            snapshot, lane, ticks,
            plannedTarget, plannedTankerReleaseTick);
    }

    private static bool IsPulsarLaneUnsafeAtTick(
        AdaptiveOffensiveSnapshot snapshot,
        int lane,
        int ticks,
        AdaptiveOffensiveTarget? plannedTarget = null,
        int? plannedTankerReleaseTick = null)
    {
        bool pulsing = IsDestructivePulseAtTick(snapshot, ticks);
        foreach (AdaptiveOffensivePulsar pulsar in snapshot.Pulsars)
        {
            PulsarForecast forecast = ForecastPulsar(pulsar, ticks);
            if (forecast.Lane != lane)
                continue;

            if (Level.Depth - forecast.Height < 8)
            {
                if (forecast.State is not
                        (PulsarState.Flipping or
                         PulsarState.FlippingWithoutClimb) ||
                    Pulsar.IsWithinFlipKillAngle(
                        forecast.TotalTurnAngle, forecast.TurnAngle))
                    return true;
                continue;
            }

            if (pulsing &&
                Pulsar.IsLanePulsing(forecast.Height, pulsing) &&
                forecast.State is PulsarState.Climbing or
                    PulsarState.Descending)
                return true;
        }

        foreach (AdaptiveOffensiveTanker tanker in snapshot.Tankers.Where(
                     candidate =>
                         candidate.CargoSpecies ==
                         TankerCargoSpecies.Pulsar))
        {
            if (tanker.CargoReleaseLanes is not { Count: > 0 } releaseLanes ||
                !releaseLanes.Contains(lane) ||
                tanker.PulsarCargoMovement is not
                    PulsarMovementConfiguration movement)
                continue;
            int? releaseTick = PredictTankerReleaseTick(
                snapshot, tanker, plannedTarget,
                plannedTankerReleaseTick);
            // Production shot releases can become active on this same update;
            // no post-release grace interval is assumed.
            if (!releaseTick.HasValue || ticks < releaseTick.Value)
                continue;

            float releaseHeight =
                tanker.Height +
                tanker.ClimbSpeed * Math.Max(
                    0, releaseTick.Value - 1);
            float cargoHeight = PredictReleasedPulsarCargoHeight(
                releaseHeight, movement,
                ticks - releaseTick.Value + 1);
            if (Level.Depth - cargoHeight < 8 ||
                pulsing && Pulsar.IsLanePulsing(
                    cargoHeight, pulsing))
                return true;
        }
        return false;
    }

    private static bool IsDestructivePulseAtTick(
        AdaptiveOffensiveSnapshot snapshot,
        int ticks)
    {
        if (ticks <= 0)
            return snapshot.Pulsing;
        if (snapshot.DisplayedLevel >= 33 &&
            ticks < snapshot.PulsingTrajectory.Count)
            return snapshot.PulsingTrajectory[ticks];
        if (snapshot.PulsarCycleUpdates <= 0)
            return snapshot.Pulsing;
        int phase =
            (snapshot.PulsePhase + ticks) %
            snapshot.PulsarCycleUpdates;
        return phase >= snapshot.PulsarSafeUpdates;
    }

    private static int? PredictTankerReleaseTick(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveTanker tanker,
        AdaptiveOffensiveTarget? plannedTarget,
        int? plannedTankerReleaseTick)
    {
        int? releaseTick = PredictNaturalTankerReleaseTick(tanker);
        foreach (AdaptiveOffensivePlayerShot shot in snapshot.PlayerShots
                     .Where(candidate => candidate.Lane == tanker.Lane))
        {
            int? shotReleaseTick =
                PredictShotTankerHitTick(shot, tanker);
            if (shotReleaseTick.HasValue &&
                (!releaseTick.HasValue ||
                 shotReleaseTick.Value < releaseTick.Value))
                releaseTick = shotReleaseTick;
        }
        if (plannedTarget is not null &&
            plannedTarget.Kind ==
                AdaptiveOffensiveTargetKind.Tanker &&
            plannedTarget.Identity == tanker.Identity &&
            plannedTarget.CargoSpecies ==
                TankerCargoSpecies.Pulsar &&
            plannedTankerReleaseTick.HasValue &&
            (!releaseTick.HasValue ||
             plannedTankerReleaseTick.Value < releaseTick.Value))
            releaseTick = plannedTankerReleaseTick;
        return releaseTick;
    }

    private static int? PredictNaturalTankerReleaseTick(
        AdaptiveOffensiveTanker tanker)
    {
        if (tanker.State != TankerState.Climbing ||
            tanker.ClimbSpeed <= 0)
            return null;
        for (int tick = 1; tick <=
             AdaptiveOffensiveSnapshot.PredictionHorizonUpdates;
             tick++)
        {
            if (tanker.Height + tanker.ClimbSpeed * tick >
                Tanker.CargoReleaseThreshold)
                return tick;
        }
        return null;
    }

    private static int? PredictShotTankerHitTick(
        AdaptiveOffensivePlayerShot shot,
        AdaptiveOffensiveTanker tanker)
    {
        for (int tick = 1; tick <=
             AdaptiveOffensiveSnapshot.PredictionHorizonUpdates;
             tick++)
        {
            float shotHeight = shot.Height - Shot.MovementSpeed * tick;
            if (shotHeight < 0)
                return null;
            float tankerHeight =
                tanker.Height + tanker.ClimbSpeed * (tick - 1);
            if (shotHeight < tankerHeight)
                return tick;
        }
        return null;
    }

    private static float PredictReleasedPulsarCargoHeight(
        float releaseHeight,
        PulsarMovementConfiguration movement,
        int updates)
    {
        float height = releaseHeight;
        for (int update = 0; update < updates; update++)
        {
            float speed = movement.ThresholdHeight is float threshold &&
                height <= threshold
                    ? movement.DeepSideTowardRimSpeed
                    : movement.FixedSpeed;
            height = MathF.Min(Level.Depth, height + speed);
        }
        return height;
    }

    private static bool TryGetSafeAdjacentLane(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        out int safeLane)
    {
        foreach (int direction in new[] { 1, -1 })
        {
            if (level.TryGetAdjacentLane(
                    snapshot.PlayerLane, direction, out int lane) &&
                IsLaneSafeAtTick(snapshot, lane, 1))
            {
                safeLane = lane;
                return true;
            }
        }
        safeLane = snapshot.PlayerLane;
        return false;
    }

    private static PlayerInput Fire() =>
        new(Fire: true, MouseDeltaX: 0, Left: false, Right: false);

    private static PlayerInput Zap() =>
        new(Fire: false, MouseDeltaX: 0, Left: false, Right: false,
            ZapPressed: true);

    private static PlayerInput MoveOneLaneTo(
        int destinationLane,
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        bool fire)
    {
        int laneIndexDelta = 0;
        if (level.TryGetAdjacentLane(snapshot.PlayerLane, 1, out int next) &&
            next == destinationLane)
            laneIndexDelta = 1;
        else if (level.TryGetAdjacentLane(
                     snapshot.PlayerLane, -1, out int previous) &&
            previous == destinationLane)
            laneIndexDelta = -1;
        else
            throw new InvalidOperationException(
                "Adaptive Test Player attempted a non-adjacent lane transition.");

        float crossingAngle;
        if (laneIndexDelta > 0)
        {
            crossingAngle = level.CalculateLaneTransitionAngle(
                snapshot.PlayerLane, destinationLane);
        }
        else
        {
            int angleDestination = level.Continuous
                ? level.NextEdge(snapshot.PlayerLane)
                : destinationLane;
            crossingAngle = level.CalculateLaneTransitionAngle(
                snapshot.PlayerLane, angleDestination);
        }
        float boundaryDistance = laneIndexDelta > 0
            ? 1f - snapshot.PlayerLanePosition
            : snapshot.PlayerLanePosition;
        float normalizedMovement =
            (boundaryDistance * crossingAngle +
                BoundaryCrossingEpsilonDegrees) /
            Player.TestPlayerNormalizedLaneDegrees;
        float mouseDelta =
            normalizedMovement * laneIndexDelta /
            (TempestGame.TestPlayerSpinnerSensitivity *
                level.ClockwiseLaneIndexDelta);
        return new PlayerInput(
            fire, mouseDelta, Left: false, Right: false);
    }

    private static int MovementTicks(
        AdaptiveOffensiveSnapshot snapshot, Level level, int targetLane)
    {
        return LaneDistance(level, snapshot.PlayerLane, targetLane);
    }

    private static int InterceptionTicks(
        float playerDepth,
        float targetHeight,
        float targetClimbSpeed,
        int movementTicks)
    {
        float distance = Math.Max(0, playerDepth - targetHeight);
        float closingSpeed =
            Shot.MovementSpeed + Math.Max(0, targetClimbSpeed);
        int shotTicks = (int)Math.Ceiling(
            distance / Math.Max(Shot.MovementSpeed, closingSpeed));
        return Math.Min(MaximumPredictionIndex,
            movementTicks + shotTicks);
    }

    private static int CalculatePlannedShots(
        AdaptiveOffensiveSnapshot snapshot,
        int lane,
        float targetHeight,
        int requiredHits,
        int movementTicks,
        int interceptionTicks,
        bool includeSafetyShot = true)
    {
        int obstructions = CountInterferingProjectiles(
            snapshot, lane, targetHeight, movementTicks, interceptionTicks);
        int uncertaintyAllowance = includeSafetyShot
            ? Math.Max(1, obstructions)
            : obstructions;
        return requiredHits + uncertaintyAllowance;
    }

    private static int CountInterferingProjectiles(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveTarget target) =>
        CountInterferingProjectiles(
            snapshot,
            target.AimLane,
            target.Height,
            target.MovementTicks,
            target.InterceptionTicks);

    private static int CountInterferingProjectiles(
        AdaptiveOffensiveSnapshot snapshot,
        int lane,
        float targetHeight,
        int movementTicks,
        int interceptionTicks)
    {
        int count = 0;
        foreach (AdaptiveOffensiveEnemyBullet bullet in snapshot.EnemyBullets
                     .Where(candidate => candidate.Lane == lane))
        {
            float projectedBulletHeight =
                bullet.Height + bullet.MovementSpeed * movementTicks;
            if (projectedBulletHeight <= targetHeight ||
                projectedBulletHeight > Level.Depth)
                continue;

            float meetingTicks =
                (Level.Depth - projectedBulletHeight) /
                (Shot.MovementSpeed + bullet.MovementSpeed);
            float targetTicks =
                Math.Max(0,
                    Level.Depth - targetHeight) / Shot.MovementSpeed;
            if (meetingTicks >= 0 &&
                meetingTicks <= targetTicks + 1 &&
                meetingTicks <= interceptionTicks + 1)
                count++;
        }
        return count;
    }

    private static int CountCommittedShots(
        AdaptiveOffensiveSnapshot snapshot, int lane, int requiredHits)
    {
        int committed = snapshot.PlayerShots.Count(shot => shot.Lane == lane);
        return Math.Min(requiredHits, committed);
    }

    private static bool AreAdjacent(
        Level level, int fromLane, int toLane) =>
        (level.TryGetAdjacentLane(fromLane, -1, out int previous) &&
         previous == toLane) ||
        (level.TryGetAdjacentLane(fromLane, 1, out int next) &&
         next == toLane);

    private static float RimArrivalTicks(float height, float climbSpeed)
    {
        if (climbSpeed <= 0)
            return float.MaxValue;
        return Math.Max(0, Level.Depth - height) / climbSpeed;
    }

    private static float UrgencyScore(float rimArrivalTicks) =>
        700f / (Math.Min(rimArrivalTicks, 700f) + 12f);

    private static int LaneDistance(Level level, int from, int to)
    {
        if (!level.Continuous)
            return Math.Abs(from - to);
        int count = level.PlayableLaneCount;
        int forward = (to - from + count) % count;
        int backward = (from - to + count) % count;
        return Math.Min(forward, backward);
    }
}
