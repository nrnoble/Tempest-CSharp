using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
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
    bool FiringEligible = true,
    int SuperZapperDestructionDelay = -1,
    int PendingSuperZapperDelay = 0);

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
    PulsarMovementConfiguration? PulsarCargoMovement = null,
    int ShotDelayTicks = -1,
    int SuperZapperDestructionDelay = -1,
    int PendingSuperZapperDelay = 0,
    IReadOnlyList<int>? PotentialCargoReleaseLanes = null);

public readonly record struct AdaptiveOffensiveFuseball(
    int Identity,
    int Lane,
    float Height,
    int W,
    FuseballState State,
    float ClimbSpeed,
    IReadOnlyList<FuseballForecast>? Trajectory = null,
    IReadOnlyList<int>? EarliestRimCollisionTicks = null,
    int SuperZapperDestructionDelay = -1,
    int PendingSuperZapperDelay = 0);

public readonly record struct AdaptiveOffensiveSpiker(
    int Identity,
    int Lane,
    float Height,
    SpikerState State,
    float ClimbSpeed,
    bool FiringEligible = true,
    int CollisionOrder = -1,
    int SuperZapperDestructionDelay = -1,
    int PendingSuperZapperDelay = 0);

public readonly record struct AdaptiveOffensivePulsar(
    int Identity,
    int Lane,
    float Height,
    PulsarState State,
    float TurnAngle,
    float TotalTurnAngle,
    float ClimbSpeed,
    IReadOnlyList<PulsarForecast>? Trajectory = null,
    bool IsTankerCargo = false,
    int SuperZapperDestructionDelay = -1,
    int PendingSuperZapperDelay = 0);

public readonly record struct AdaptiveOffensiveSpike(
    int Lane,
    float Height,
    int CollisionOrder = -1);

public readonly record struct AdaptiveOffensiveEnemyBullet(
    int Lane,
    float Height,
    float MovementSpeed,
    int CollisionOrder = -1,
    string? SourceKind = null,
    string? SourceIdentity = null);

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
    bool PlayerShotCapacityAvailable = true,
    int PlayerShotLimit = TempestGame.MaximumShots,
    int ExitPreparationTicksRemaining = 0,
    float ExitZoomZOffset = 5,
    bool EnemyEntryComplete = false,
    IReadOnlyList<int>? FutureEnemyFiringOpportunityTicks = null,
    int MaximumActiveEnemyShots = 4,
    int TankerShotHoldoffTicks = Tanker.BulletTimerResetTicks,
    float EnemyBulletMovementSpeed = EnemyBullet.DefaultMovementSpeed)
{
    public const int PredictionHorizonUpdates = 220;

    public static AdaptiveOffensiveSnapshot Capture(TempestGame game, int tick)
    {
        ArgumentNullException.ThrowIfNull(game);
        IReadOnlyDictionary<Enemy, int> superZapperDestructionDelays =
            game.PredictSuperZapperDestructionDelays();
        IReadOnlyList<AdaptiveOffensiveSpike> spikes = Array.AsReadOnly(
            game.CurrentLevel.Spikes
                .Select(spike => new AdaptiveOffensiveSpike(
                    spike.EdgeIndex, spike.Height,
                    game.GetDevelopmentCollisionOrder(spike)))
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
                    flipper.Height < EnemyFiringGovernor.MaximumFiringHeight,
                    superZapperDestructionDelays.GetValueOrDefault(
                        flipper, -1),
                    flipper.PendingZapTicks))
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
                        tanker.Height > 0 &&
                        tanker.Height <= EnemyFiringGovernor.MaximumFiringHeight,
                        tanker.CargoSpecies,
                        tanker.CargoSpecies == TankerCargoSpecies.Pulsar
                            ? PredictTankerCargoReleaseLanes(
                                game.CurrentLevel, tanker.EdgeIndex,
                                game.PredictTankerCargoReleaseCount(
                                    tanker, tankerWillBeRemoved: true))
                            : Array.Empty<int>(),
                        tanker.CargoSpecies == TankerCargoSpecies.Pulsar
                            ? game.CurrentLevel.Configuration.PulsarMovement
                            : null,
                        tanker.ShotDelayTicks,
                        superZapperDestructionDelays.GetValueOrDefault(
                            tanker, -1),
                        tanker.PendingZapTicks,
                        tanker.CargoSpecies == TankerCargoSpecies.Pulsar
                            ? PredictTankerCargoReleaseLanes(
                                game.CurrentLevel, tanker.EdgeIndex,
                                tanker.LatentCargoCount)
                            : Array.Empty<int>());
                })
                .ToArray()),
            Array.AsReadOnly(game.Fuseballs
                .Select(fuseball =>
                {
                    int? pendingGenericSupply =
                        (game.CurrentLevel.Configuration.UsesLevel11DerivedGenericPendingSupplyPolicy ||
                         game.CurrentLevel.Configuration.UsesLevel12RomWavePolicy ||
                         game.CurrentLevel.Configuration.UsesLevel13RomWavePolicy ||
                         game.CurrentLevel.Configuration.UsesLevel14RomWavePolicy ||
                         game.CurrentLevel.Configuration.UsesLevel16RomWavePolicy)
                            ? game.CurrentLevel.Level3Ledger!.PendingGenericOriginalCount
                            : null;
                    return new AdaptiveOffensiveFuseball(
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
                            PredictionHorizonUpdates),
                        fuseball.PredictEarliestRimCollisionTicks(
                            game.CurrentLevel,
                            PredictionHorizonUpdates,
                            game.HurryUp,
                            pendingGenericSupply),
                        superZapperDestructionDelays.GetValueOrDefault(
                            fuseball, -1),
                        fuseball.PendingZapTicks);
                })
                .ToArray()),
            Array.AsReadOnly(game.Spikers
                .Select(spiker => new AdaptiveOffensiveSpiker(
                    40_000 + spiker.OriginalSlotId,
                    spiker.EdgeIndex,
                    spiker.Height,
                    spiker.State,
                    spiker.Speed,
                    spiker.ShotDelayTicks == 0 &&
                    spiker.Height < EnemyFiringGovernor.MaximumFiringHeight,
                    game.GetDevelopmentCollisionOrder(spiker),
                    superZapperDestructionDelays.GetValueOrDefault(
                        spiker, -1),
                    spiker.PendingZapTicks))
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
                    pulsar.IsTankerCargo,
                    superZapperDestructionDelays.GetValueOrDefault(
                        pulsar, -1),
                    pulsar.PendingZapTicks))
                .ToArray()),
            spikes,
            Array.AsReadOnly(game.EnemyBullets
                .Select(bullet =>
                {
                    (string? sourceKind, string? sourceIdentity) =
                        game.GetPlayerDeathProjectileSource(bullet);
                    return new AdaptiveOffensiveEnemyBullet(
                        bullet.EdgeIndex, bullet.Height, bullet.MovementSpeed,
                        game.GetDevelopmentCollisionOrder(bullet),
                        sourceKind, sourceIdentity);
                })
                .ToArray()),
            pulsePhase,
            cycleUpdates,
            safeUpdates,
            game.Pulsing,
            game.PredictPulsingTrajectory(PredictionHorizonUpdates),
            game.PlayerShotReloadTicksRemaining,
            game.PlayerShotCapacityAvailable,
            TempestGame.MaximumShots,
            game.ExitPreparationTicksRemaining,
            Projection.ZOffset,
            game.AllEnemyEntryObligationsResolved,
            game.PredictEnemyFiringOpportunityUpdates(
                PredictionHorizonUpdates),
            game.CurrentLevel.Configuration.MaximumActiveEnemyShots,
            game.CurrentLevel.Configuration.FlipperShotHoldoffTicks,
            game.CurrentLevel.Configuration.EnemyBulletMovementSpeed);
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
    TankerCargoSpecies? CargoSpecies = null,
    int PredictedSpikeHits = 0,
    int PredictedProjectileHits = 0,
    int AdditionalSpikerFireAllowance = 0,
    int AdditionalTankerFireAllowance = 0,
    int ExistingTankerObstructionCount = 0);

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

public sealed record AdaptiveExitRoutePlan(
    int DestinationLane,
    IReadOnlyList<int> RemainingRoute,
    int AdditionalShotsRequired);

public sealed class AdaptiveOffensivePlayerPolicy
{
    private enum RimFlipperMovementSafety
    {
        Unsafe,
        SafeWithoutShot,
        SafeWithExistingShot,
        SafeWithNewShot
    }

    private const float BoundaryCrossingEpsilonDegrees = 0.002f;
    private const int DefensiveLookaheadTicks = 14;
    private const int RimDefenseLookaheadTicks = 60;
    private const int MaximumOpenRimRouteLength = 3;
    private const int MaximumPredictedSpikerShots = 20;
    // 171 maximum preparation ticks, about 130 ExitZoom updates, and a full
    // 16-lane route fit within this development-only prediction bound.
    private const int MaximumExitSimulationUpdates = 360;
    private const int MaximumExitClearingShots =
        (int)(Level.Depth / Spike.ShorteningPerHit) + 1;
    private const float ImmediateProjectileThreatDepth = 48f;
    private const int MaximumPredictionIndex =
        AdaptiveOffensiveSnapshot.PredictionHorizonUpdates;

    private int? selectedTargetIdentity;
    private int? completedTankerIdentity;
    private int? completedTankerLane;
    private int previousLives = -1;

    public int ProjectileDefenseFireCount { get; private set; }
    public int ObstructionClearFireCount { get; private set; }
    public int OffensiveFireCount { get; private set; }
    public int DefensiveMoveCount { get; private set; }
    public int ProactiveEscapeWindowMoveCount { get; private set; }
    public int EmergencyZapperCount { get; private set; }
    public int OffensiveZapperCount { get; private set; }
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
    public int RimFlipperAttackCommitCount { get; private set; }
    public int RimFlipperAttackShotCount { get; private set; }
    public int RimFlipperAttackPlanCompletionCount { get; private set; }
    public int ExitRouteReplanCount { get; private set; }
    public int ExitSpikeClearFireCount { get; private set; }
    public int ExitNoSafeRouteCount { get; private set; }
    public AdaptiveOffensiveTargetKind? SelectedTargetKind { get; private set; }
    public AdaptiveOffensiveManeuver? ActiveManeuver { get; private set; }
    public AdaptiveOpenRimDefenseManeuver? ActiveOpenRimDefenseManeuver
        { get; private set; }
    public AdaptiveExitRoutePlan? ActiveExitRoutePlan { get; private set; }

    public PlayerInput GetInput(AdaptiveOffensiveSnapshot snapshot, Level level)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(level);

        if (previousLives >= 0 && snapshot.Lives < previousLives)
        {
            ClearManeuver();
            ActiveOpenRimDefenseManeuver = null;
            ActiveExitRoutePlan = null;
            completedTankerIdentity = null;
            completedTankerLane = null;
        }
        previousLives = snapshot.Lives;
        RefreshCompletedTankerAttack(snapshot);

        if (snapshot.State is LevelState.AvoidSpikes or
            LevelState.ExitDelay or LevelState.ExitZoom)
        {
            ActiveOpenRimDefenseManeuver = null;
            return GetSpikeExitInput(snapshot, level);
        }

        ActiveExitRoutePlan = null;
        if (snapshot.State is not (LevelState.Playing or LevelState.Approach))
        {
            ActiveOpenRimDefenseManeuver = null;
            return default;
        }

        bool hasCredibleImminentLethalThreat =
            HasCredibleImminentLethalThreat(snapshot, level);
        ValidatedOrdinarySurvivalAction survivalAction = default;
        bool hasValidatedOrdinaryAction =
            hasCredibleImminentLethalThreat &&
            TryGetValidatedOrdinarySurvivalAction(
                snapshot, level, out survivalAction);
        if (!hasValidatedOrdinaryAction &&
            TryGetPredictiveLastResortZapperInput(
                snapshot, level, out PlayerInput predictiveZapperInput))
            return predictiveZapperInput;

        if (TryGetDefensiveInput(snapshot, level, out PlayerInput defensiveInput))
        {
            ConsecutiveDefensiveTicks++;
            LongestDefensiveStreak = Math.Max(
                LongestDefensiveStreak, ConsecutiveDefensiveTicks);
            return SelectExecutableOrdinaryInput(
                snapshot, level, defensiveInput,
                hasCredibleImminentLethalThreat,
                hasValidatedOrdinaryAction, survivalAction);
        }
        ConsecutiveDefensiveTicks = 0;

        if (TryGetOffensiveZapperInput(
                snapshot, out PlayerInput offensiveZapperInput))
            return offensiveZapperInput;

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
            return SelectExecutableOrdinaryInput(
                snapshot, level, default,
                hasCredibleImminentLethalThreat,
                hasValidatedOrdinaryAction, survivalAction);

        return SelectExecutableOrdinaryInput(
            snapshot, level, ExecuteManeuver(snapshot, level, ranked, maneuver),
            hasCredibleImminentLethalThreat,
            hasValidatedOrdinaryAction, survivalAction);
    }

    private PlayerInput SelectExecutableOrdinaryInput(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        PlayerInput proposedInput,
        bool hasCredibleImminentLethalThreat,
        bool hasValidatedAction,
        ValidatedOrdinarySurvivalAction validatedAction)
    {
        bool validatedProactively = false;
        if (!hasValidatedAction &&
            HasCredibleLongHorizonLethalThreat(snapshot, level) &&
            TryGetValidatedOrdinarySurvivalAction(
                snapshot, level, out validatedAction))
        {
            hasValidatedAction = true;
            validatedProactively = true;
        }

        // Rim-Flipper maneuvers already prove final-step movement and shot
        // timing through their specialized safety evaluator.
        if (!hasValidatedAction ||
            proposedInput.ZapPressed ||
            ActiveManeuver is
            {
                TargetKind: AdaptiveOffensiveTargetKind.Flipper
            } rimManeuver &&
                snapshot.Flippers.Any(flipper =>
                    flipper.Identity == rimManeuver.TargetIdentity &&
                    flipper.Height >= Level.Depth) ||
            ActiveOpenRimDefenseManeuver is not null ||
            IsOrdinaryInputSurvivable(
                snapshot, level, proposedInput))
            return proposedInput;

        ClearManeuver();
        ActiveOpenRimDefenseManeuver = null;
        PlayerInput validatedInput = BuildValidatedOrdinaryInput(
            snapshot, level, validatedAction);
        if (proposedInput.Fire && !validatedInput.Fire)
        {
            PlayerInput firingInput = validatedInput with { Fire = true };
            if (IsOrdinaryInputSurvivable(
                    snapshot, level, firingInput))
                validatedInput = firingInput;
        }
        if (validatedInput.MouseDeltaX != 0 ||
            validatedInput.Left ||
            validatedInput.Right ||
            validatedInput.ControllerAxis != 0)
        {
            DefensiveMoveCount++;
            if (validatedProactively &&
                !hasCredibleImminentLethalThreat)
                ProactiveEscapeWindowMoveCount++;
        }
        return validatedInput;
    }

    private PlayerInput ExecuteManeuver(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        IReadOnlyList<AdaptiveOffensiveTarget> ranked,
        AdaptiveOffensiveManeuver maneuver)
    {
        if (maneuver.Stage == AdaptiveOffensiveManeuverStage.Retreating)
            return RetreatOneLane(snapshot, level, maneuver);

        AdaptiveOffensiveTarget? target = ranked.FirstOrDefault(
            candidate => candidate.Identity == maneuver.TargetIdentity);
        if (target is null)
            return default;

        if (maneuver.Stage == AdaptiveOffensiveManeuverStage.Moving)
        {
            int nextLane = maneuver.Route[maneuver.NextRouteIndex];
            RimFlipperMovementSafety movementSafety =
                RimFlipperMovementSafety.SafeWithoutShot;
            if (target.Kind == AdaptiveOffensiveTargetKind.Flipper &&
                IsRimFlipperTarget(snapshot, target.Identity))
            {
                movementSafety = EvaluateRimFlipperMovementSafety(
                    snapshot, target, nextLane);
                if (movementSafety == RimFlipperMovementSafety.Unsafe)
                {
                    ManeuverReplanCount++;
                    ClearManeuver();
                    return default;
                }
            }
            bool fire = movementSafety == RimFlipperMovementSafety.SafeWithNewShot ||
                movementSafety != RimFlipperMovementSafety.SafeWithExistingShot &&
                snapshot.PlayerShotAvailable &&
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
        if (target.Kind is
                AdaptiveOffensiveTargetKind.Spiker or
                AdaptiveOffensiveTargetKind.Tanker &&
            advancedManeuver.CommittedShots >=
                advancedManeuver.PlannedShots)
        {
            if (target.Kind == AdaptiveOffensiveTargetKind.Tanker)
            {
                completedTankerIdentity = target.Identity;
                completedTankerLane = maneuver.DestinationLane;
            }
            ActiveManeuver = advancedManeuver;
            ClearManeuver();
        }
        else
            ActiveManeuver = advancedManeuver;
        if (target.Kind == AdaptiveOffensiveTargetKind.Flipper &&
            IsRimFlipperTarget(snapshot, target.Identity))
        {
            RimFlipperAttackShotCount++;
            if (advancedManeuver.CommittedShots >=
                advancedManeuver.PlannedShots)
                RimFlipperAttackPlanCompletionCount++;
        }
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
        if (snapshot.Spikes.Count == 0)
        {
            ActiveExitRoutePlan = null;
            return default;
        }

        AdaptiveExitRoutePlan? plan = ActiveExitRoutePlan;
        int requiredShots = 0;
        if (plan is not null &&
            (!TryEvaluateExitRoute(
                    snapshot,
                    plan.DestinationLane,
                    plan.RemainingRoute,
                    out requiredShots) ||
             snapshot.PlayerLane == plan.DestinationLane &&
             plan.RemainingRoute.Count > 0 ||
             plan.RemainingRoute.Count > 0 &&
             !AreAdjacent(
                 level,
                 snapshot.PlayerLane,
                 plan.RemainingRoute[0])))
        {
            ExitRouteReplanCount++;
            plan = null;
        }
        else if (plan is not null)
            plan = plan with { AdditionalShotsRequired = requiredShots };

        if (plan is null &&
            !TryPlanExitRoute(snapshot, level, out plan))
        {
            ActiveExitRoutePlan = null;
            ExitNoSafeRouteCount++;
            return default;
        }
        if (plan is null)
            throw new InvalidOperationException(
                "Exit-route planning returned no plan after reporting success.");

        ActiveExitRoutePlan = plan;
        if (plan.RemainingRoute.Count > 0)
        {
            int nextLane = plan.RemainingRoute[0];
            ActiveExitRoutePlan = plan with
            {
                RemainingRoute = plan.RemainingRoute.Skip(1).ToArray()
            };
            return MoveOneLaneTo(
                nextLane, snapshot, level, fire: false);
        }

        if (snapshot.State == LevelState.ExitZoom &&
            plan.AdditionalShotsRequired > 0 &&
            snapshot.PlayerShotAvailable)
        {
            ExitSpikeClearFireCount++;
            return Fire();
        }
        return default;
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
            IsPulsarLaneUnsafeAtTick(
                snapshot, snapshot.PlayerLane, 1,
                includePotentialCargoSafetyEnvelope: false);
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

        if (snapshot.Fuseballs.Any(fuseball =>
                fuseball.EarliestRimCollisionTicks is not null) &&
            !IsFuseballLaneSafeAtTick(
                snapshot, snapshot.PlayerLane, 1) &&
            safeEscape)
        {
            ActiveOpenRimDefenseManeuver = null;
            ClearManeuver();
            DefensiveMoveCount++;
            input = MoveOneLaneTo(
                safeLane, snapshot, level,
                snapshot.PlayerShotAvailable &&
                ShouldFireDuringMovement(snapshot));
            return true;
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

        if (ActiveManeuver?.TargetKind ==
                AdaptiveOffensiveTargetKind.Flipper &&
            TryGetRimFlipperOffensiveInput(
                snapshot, level, out input))
            return true;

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
            if (level.Continuous &&
                TryGetRimFlipperOffensiveInput(
                    snapshot, level, out input))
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

        if (TryGetRimFlipperOffensiveInput(
                snapshot, level, out input))
            return true;

        if (!level.Continuous &&
            TryContinueOpenRimDefenseManeuver(
                snapshot, level, out input))
            return true;
        if (level.Continuous)
            ActiveOpenRimDefenseManeuver = null;

        input = default;
        return false;
    }

    private bool TryGetPredictiveLastResortZapperInput(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        out PlayerInput input)
    {
        input = default;
        if (snapshot.State != LevelState.Playing ||
            snapshot.SuperZapperChargesRemaining == 0 ||
            !HasNearTermZappableThreat(snapshot, level) ||
            !TryFindFirstUnavoidableCollision(
                snapshot, level, out LastResortCollision collision))
            return false;

        if (!collision.Candidates.SelectMany(candidate => candidate.Threats)
                .Any(threat =>
                    threat.SuperZapperDestructionDelay > 0 &&
                    threat.SuperZapperDestructionDelay <= collision.Tick))
            return false;
        if (TryFindSafeMovementRoute(
                snapshot, level, RimDefenseLookaheadTicks,
                applySuperZapper: false, out _))
            return false;
        if (!TryFindSafeMovementRoute(
                snapshot, level, RimDefenseLookaheadTicks,
                applySuperZapper: true, out _))
            return false;

        ClearManeuver();
        ActiveOpenRimDefenseManeuver = null;
        EmergencyZapperCount++;
        input = Zap();
        return true;
    }

    private bool HasNearTermZappableThreat(
        AdaptiveOffensiveSnapshot snapshot,
        Level level)
    {
        HashSet<int> relevantLanes = [snapshot.PlayerLane];
        foreach (int direction in new[] { -1, 1 })
            if (level.TryGetAdjacentLane(
                    snapshot.PlayerLane, direction, out int adjacent))
                relevantLanes.Add(adjacent);
        if (ActiveManeuver is { } maneuver)
        {
            relevantLanes.Add(maneuver.DestinationLane);
            foreach (int lane in maneuver.Route)
                relevantLanes.Add(lane);
            foreach (int lane in maneuver.ExitRoute)
                relevantLanes.Add(lane);
        }
        if (ActiveOpenRimDefenseManeuver is { } rimManeuver)
            foreach (int lane in rimManeuver.Route)
                relevantLanes.Add(lane);

        for (int tick = 1; tick <= DefensiveLookaheadTicks; tick++)
        {
            AdaptiveOffensiveSnapshot projected =
                RemoveTargetsWithExpiredPendingZap(snapshot, tick);
            foreach (int lane in relevantLanes)
                if (GetLastResortThreats(projected, lane, tick).Any(
                        threat =>
                            threat.SuperZapperDestructionDelay > 0 &&
                            threat.SuperZapperDestructionDelay <= tick))
                    return true;
        }
        return false;
    }

    private static bool HasCredibleImminentLethalThreat(
        AdaptiveOffensiveSnapshot snapshot, Level level) =>
        HasCredibleLethalThreat(
            snapshot, level, 1, DefensiveLookaheadTicks);

    private static bool HasCredibleLongHorizonLethalThreat(
        AdaptiveOffensiveSnapshot snapshot, Level level) =>
        HasCredibleLethalThreat(
            snapshot, level,
            DefensiveLookaheadTicks + 1,
            RimDefenseLookaheadTicks);

    private static bool HasCredibleLethalThreat(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        int firstTick,
        int lastTick)
    {
        HashSet<int> relevantLanes = [snapshot.PlayerLane];
        foreach (int direction in new[] { -1, 1 })
            if (level.TryGetAdjacentLane(
                    snapshot.PlayerLane, direction, out int adjacent))
                relevantLanes.Add(adjacent);

        for (int tick = firstTick; tick <= lastTick; tick++)
        {
            AdaptiveOffensiveSnapshot projected =
                RemoveTargetsWithExpiredPendingZap(snapshot, tick);
            foreach (int lane in relevantLanes)
                if (GetLastResortThreats(projected, lane, tick).Count > 0)
                    return true;
        }
        return false;
    }

    private static bool TryFindFirstUnavoidableCollision(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        out LastResortCollision collision)
    {
        Dictionary<int, int> firstLaneByReachableLane =
            new() { [snapshot.PlayerLane] = snapshot.PlayerLane };
        for (int tick = 1; tick <= RimDefenseLookaheadTicks; tick++)
        {
            AdaptiveOffensiveSnapshot projected =
                RemoveTargetsWithExpiredPendingZap(snapshot, tick);
            HashSet<int> nextLanes =
                BuildNextReachableLanes(
                    firstLaneByReachableLane.Keys, level);
            List<LastResortCollisionCandidate> candidates = [];
            Dictionary<int, int> safeFirstLanes = [];
            foreach (int lane in nextLanes)
            {
                int firstLane = tick == 1
                    ? lane
                    : FirstLaneForReachableCandidate(
                        lane, firstLaneByReachableLane, level);
                IReadOnlyList<LastResortThreat> threats =
                    GetLastResortThreats(projected, lane, tick);
                if (threats.Count > 0)
                {
                    candidates.Add(new(lane, threats, firstLane));
                    continue;
                }
                if (IsLaneSafeAtTick(projected, lane, tick))
                {
                    safeFirstLanes.TryAdd(lane, firstLane);
                    continue;
                }
                candidates.Add(new(
                    lane,
                    [new(
                        $"Unknown:{lane}:{tick}",
                        LastResortThreatKind.Unknown,
                        -1, lane, -1,
                        IsPlayerShotEvaluable: false)],
                    firstLane));
            }

            if (safeFirstLanes.Count == 0)
            {
                collision = new(tick, candidates, projected);
                return true;
            }
            firstLaneByReachableLane = safeFirstLanes;
        }

        collision = default;
        return false;
    }

    private static HashSet<int> BuildNextReachableLanes(
        IEnumerable<int> reachableLanes,
        Level level)
    {
        HashSet<int> lanes = [];
        foreach (int lane in reachableLanes)
        {
            lanes.Add(lane);
            foreach (int direction in new[] { -1, 1 })
                if (level.TryGetAdjacentLane(
                        lane, direction, out int adjacent))
                    lanes.Add(adjacent);
        }
        return lanes;
    }

    private static bool TryFindSafeMovementRoute(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        int horizon,
        bool applySuperZapper,
        out int nextLane)
    {
        Dictionary<int, int> firstLaneByReachableLane =
            new() { [snapshot.PlayerLane] = snapshot.PlayerLane };
        for (int tick = 1; tick <= horizon; tick++)
        {
            AdaptiveOffensiveSnapshot projected = applySuperZapper
                ? RemoveTargetsDestroyedBySuperZapper(
                    RemoveTargetsWithExpiredPendingZap(snapshot, tick), tick)
                : RemoveTargetsWithExpiredPendingZap(snapshot, tick);
            Dictionary<int, int> nextFirstLanes = [];
            foreach (int candidate in BuildNextReachableLanes(
                         firstLaneByReachableLane.Keys, level))
            {
                if (!IsLaneSafeAtTick(projected, candidate, tick))
                    continue;
                int firstLane = tick == 1
                    ? candidate
                    : FirstLaneForReachableCandidate(
                        candidate, firstLaneByReachableLane, level);
                nextFirstLanes.TryAdd(candidate, firstLane);
            }
            if (nextFirstLanes.Count == 0)
            {
                nextLane = default;
                return false;
            }
            firstLaneByReachableLane = nextFirstLanes;
        }
        nextLane = firstLaneByReachableLane.Values.Contains(
            snapshot.PlayerLane)
                ? snapshot.PlayerLane
                : firstLaneByReachableLane.Values.First();
        return true;
    }

    private static int FirstLaneForReachableCandidate(
        int candidate,
        IReadOnlyDictionary<int, int> firstLaneByReachableLane,
        Level level)
    {
        foreach ((int predecessor, int firstLane) in
                 firstLaneByReachableLane)
            if (BuildNextReachableLanes([predecessor], level)
                    .Contains(candidate))
                return firstLane;
        throw new InvalidOperationException(
            "Safe-route candidate did not have a reachable predecessor.");
    }

    private static bool TryGetValidatedOrdinarySurvivalAction(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        out ValidatedOrdinarySurvivalAction action)
    {
        if (TryFindSafeMovementRoute(
                snapshot, level, RimDefenseLookaheadTicks,
                applySuperZapper: false, out int nextLane))
        {
            action = new(
                snapshot.Tick, snapshot.DisplayedLevel, snapshot.PlayerLane,
                nextLane, RequiredFire: false,
                GetImminentThreatKeys(snapshot, level));
            return true;
        }

        if (!TryFindFirstUnavoidableCollision(
                snapshot, level, out LastResortCollision collision))
        {
            action = default;
            return false;
        }

        foreach (LastResortCollisionCandidate candidate in
                 collision.Candidates)
        {
            if (!CanOrdinaryShotsClearThreats(
                    collision.ProjectedSnapshot!, snapshot.PlayerLane,
                    candidate.Threats, collision.Tick,
                    allowImmediateShot: true))
                continue;

            bool requiredFire =
                !CanOrdinaryShotsClearThreats(
                    collision.ProjectedSnapshot!, snapshot.PlayerLane,
                    candidate.Threats, collision.Tick,
                    allowImmediateShot: false);
            int candidateNextLane = candidate.FirstLane;
            if (!CanMoveToLaneDuringNextUpdate(
                    snapshot, level, candidateNextLane))
                continue;
            if (requiredFire &&
                (!snapshot.PlayerShotAvailable ||
                 !snapshot.PlayerShotCapacityAvailable ||
                 snapshot.PlayerShots.Count >= snapshot.PlayerShotLimit))
                continue;

            action = new(
                snapshot.Tick, snapshot.DisplayedLevel, snapshot.PlayerLane,
                candidateNextLane, requiredFire,
                candidate.Threats.Select(threat => threat.Key).ToArray());
            return true;
        }

        action = default;
        return false;
    }

    private static string[] GetImminentThreatKeys(
        AdaptiveOffensiveSnapshot snapshot,
        Level level) =>
        Enumerable.Range(1, DefensiveLookaheadTicks)
            .SelectMany(tick =>
            {
                AdaptiveOffensiveSnapshot projected =
                    RemoveTargetsWithExpiredPendingZap(snapshot, tick);
                return BuildNextReachableLanes(
                        [snapshot.PlayerLane], level)
                    .SelectMany(lane =>
                        GetLastResortThreats(projected, lane, tick))
                    .Select(threat => threat.Key);
            })
            .Distinct()
            .ToArray();

    private static bool IsOrdinaryInputSurvivable(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        PlayerInput input)
    {
        int nextLane = ProjectPlayerLane(snapshot, level, input);
        if (!CanMoveToLaneDuringNextUpdate(snapshot, level, nextLane))
            return false;

        Dictionary<int, int> firstLaneByReachableLane =
            new() { [nextLane] = nextLane };
        for (int tick = 1; tick <= RimDefenseLookaheadTicks; tick++)
        {
            AdaptiveOffensiveSnapshot projected =
                RemoveTargetsWithExpiredPendingZap(snapshot, tick);
            Dictionary<int, int> nextFirstLanes = [];
            IEnumerable<int> candidateLanes = tick == 1
                ? [nextLane]
                : BuildNextReachableLanes(
                    firstLaneByReachableLane.Keys, level);
            foreach (int candidate in candidateLanes)
            {
                IReadOnlyList<LastResortThreat> threats =
                    GetLastResortThreats(projected, candidate, tick);
                bool safe = IsLaneSafeAtTick(
                    projected, candidate, tick);
                if (!safe && threats.Count > 0 && tick == 1)
                    safe = CanOrdinaryShotsClearThreats(
                        projected, snapshot.PlayerLane, threats, tick,
                        allowImmediateShot: input.Fire);
                if (!safe)
                    continue;
                nextFirstLanes.TryAdd(
                    candidate,
                    tick == 1
                        ? candidate
                        : FirstLaneForReachableCandidate(
                            candidate, firstLaneByReachableLane, level));
            }
            if (nextFirstLanes.Count == 0)
                return false;
            firstLaneByReachableLane = nextFirstLanes;
        }
        return true;
    }

    private static PlayerInput BuildValidatedOrdinaryInput(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        ValidatedOrdinarySurvivalAction action)
    {
        if (!action.IsCurrent(snapshot))
            throw new InvalidOperationException(
                "A validated ordinary survival action was stale before execution.");
        if (action.NextLane == snapshot.PlayerLane)
            return action.RequiredFire ? Fire() : default;
        return MoveOneLaneTo(
            action.NextLane, snapshot, level, action.RequiredFire);
    }

    private static int ProjectPlayerLane(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        PlayerInput input)
    {
        Player projected = new();
        projected.ResetPosition(
            snapshot.PlayerLane, snapshot.PlayerLanePosition);
        projected.MoveAlongTube(
            input.MouseDeltaX *
            TempestGame.TestPlayerSpinnerSensitivity *
            level.ClockwiseLaneIndexDelta +
            (input.Right ? TempestGame.PlayerSpeed : 0) -
            (input.Left ? TempestGame.PlayerSpeed : 0) +
            input.ControllerAxis * TempestGame.PlayerSpeed,
            level);
        return projected.EdgeIndex;
    }

    private static bool CanMoveToLaneDuringNextUpdate(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        int nextLane) =>
        nextLane == snapshot.PlayerLane ||
        level.TryGetAdjacentLane(
            snapshot.PlayerLane, 1, out int clockwise) &&
            clockwise == nextLane ||
        level.TryGetAdjacentLane(
            snapshot.PlayerLane, -1, out int counterclockwise) &&
            counterclockwise == nextLane;

    private static AdaptiveOffensiveSnapshot
        RemoveTargetsWithExpiredPendingZap(
            AdaptiveOffensiveSnapshot snapshot,
            int tick) =>
        snapshot with
        {
            Flippers = snapshot.Flippers.Where(enemy =>
                enemy.PendingSuperZapperDelay <= 0 ||
                enemy.PendingSuperZapperDelay > tick).ToArray(),
            Tankers = snapshot.Tankers.Where(enemy =>
                enemy.PendingSuperZapperDelay <= 0 ||
                enemy.PendingSuperZapperDelay > tick).ToArray(),
            Fuseballs = snapshot.Fuseballs.Where(enemy =>
                enemy.PendingSuperZapperDelay <= 0 ||
                enemy.PendingSuperZapperDelay > tick).ToArray(),
            Spikers = snapshot.Spikers.Where(enemy =>
                enemy.PendingSuperZapperDelay <= 0 ||
                enemy.PendingSuperZapperDelay > tick).ToArray(),
            Pulsars = snapshot.Pulsars.Where(enemy =>
                enemy.PendingSuperZapperDelay <= 0 ||
                enemy.PendingSuperZapperDelay > tick).ToArray()
        };

    private static AdaptiveOffensiveSnapshot
        RemoveTargetsDestroyedBySuperZapper(
            AdaptiveOffensiveSnapshot snapshot,
            int tick) =>
        snapshot with
        {
            Flippers = snapshot.Flippers.Where(enemy =>
                enemy.SuperZapperDestructionDelay <= 0 ||
                enemy.SuperZapperDestructionDelay > tick).ToArray(),
            Fuseballs = snapshot.Fuseballs.Where(enemy =>
                enemy.SuperZapperDestructionDelay <= 0 ||
                enemy.SuperZapperDestructionDelay > tick).ToArray(),
            Spikers = snapshot.Spikers.Where(enemy =>
                enemy.SuperZapperDestructionDelay <= 0 ||
                enemy.SuperZapperDestructionDelay > tick).ToArray(),
            Pulsars = snapshot.Pulsars.Where(enemy =>
                enemy.SuperZapperDestructionDelay <= 0 ||
                enemy.SuperZapperDestructionDelay > tick).ToArray()
        };

    private static bool CanOrdinaryShotsClearThreats(
        AdaptiveOffensiveSnapshot snapshot,
        int firingLane,
        IReadOnlyList<LastResortThreat> threats,
        int collisionTick,
        bool allowImmediateShot = true)
    {
        List<LastResortThreat> distinctThreats = threats
            .DistinctBy(threat => threat.Key)
            .ToList();
        if (distinctThreats.Count == 0)
            return true;
        if (distinctThreats.Any(threat =>
                threat.Kind == LastResortThreatKind.PredictedCargo))
            return false;
        if (distinctThreats.Any(threat => !threat.IsPlayerShotEvaluable))
            return true;

        List<PredictedLastResortShot> shots =
            BuildOrdinaryShotOpportunities(
                snapshot, firingLane, collisionTick, allowImmediateShot);
        bool[,] possibleShots =
            new bool[distinctThreats.Count, shots.Count];
        for (int threatIndex = 0;
             threatIndex < distinctThreats.Count;
             threatIndex++)
        {
            for (int shotIndex = 0; shotIndex < shots.Count; shotIndex++)
                possibleShots[threatIndex, shotIndex] =
                    CanShotInterceptLastResortThreat(
                        snapshot,
                        distinctThreats[threatIndex],
                        shots[shotIndex],
                        collisionTick);
        }

        return CanMatchEveryThreatToShot(
            possibleShots, distinctThreats.Count, shots.Count);
    }

    private static List<PredictedLastResortShot> BuildOrdinaryShotOpportunities(
        AdaptiveOffensiveSnapshot snapshot,
        int firingLane,
        int collisionTick,
        bool allowImmediateShot)
    {
        List<PredictedLastResortShot> shots = snapshot.PlayerShots
            .Where(shot => shot.Lane == firingLane)
            .Select(shot => new PredictedLastResortShot(
                firingLane, shot.Height, 0))
            .ToList();
        int activeShotCount = snapshot.PlayerShots.Count;
        if (!snapshot.PlayerShotCapacityAvailable ||
            activeShotCount >= snapshot.PlayerShotLimit)
            return shots;

        List<int> activeShotExitTicks = snapshot.PlayerShots
            .Select(shot =>
                Math.Max(1,
                    (int)Math.Ceiling(
                        Math.Max(0, shot.Height) /
                        Shot.MovementSpeed)))
            .ToList();
        int releaseTick = snapshot.PlayerShotAvailable && allowImmediateShot
            ? 0
            : Math.Max(
                1,
                snapshot.PlayerShotAvailable
                    ? 0
                    : snapshot.PlayerShotReloadTicksRemaining);
        while (releaseTick <= collisionTick)
        {
            activeShotExitTicks.RemoveAll(tick => tick <= releaseTick);
            if (activeShotExitTicks.Count >= snapshot.PlayerShotLimit)
            {
                releaseTick = activeShotExitTicks.Min();
                continue;
            }

            shots.Add(new(
                firingLane, snapshot.PlayerDepth, releaseTick));
            int exitTick = releaseTick + Math.Max(
                1,
                (int)Math.Ceiling(
                    snapshot.PlayerDepth / Shot.MovementSpeed));
            activeShotExitTicks.Add(exitTick);
            releaseTick += TempestGame.PlayerShotCooldownTicks;
        }
        return shots;
    }

    private static bool CanShotInterceptLastResortThreat(
        AdaptiveOffensiveSnapshot snapshot,
        LastResortThreat threat,
        PredictedLastResortShot shot,
        int collisionTick)
    {
        if (shot.Lane != threat.Lane)
            return false;

        for (int tick = shot.ReleaseTick + 1;
             tick <= collisionTick;
             tick++)
        {
            float shotHeight =
                shot.InitialHeight -
                Shot.MovementSpeed * (tick - shot.ReleaseTick);
            if (shotHeight < 0)
                return false;

            if (threat.Kind == LastResortThreatKind.Projectile)
            {
                AdaptiveOffensiveEnemyBullet bullet =
                    snapshot.EnemyBullets[threat.Index];
                float bulletHeight =
                    bullet.Height + bullet.MovementSpeed * (tick - 1);
                if (MathF.Abs(shotHeight - bulletHeight) <
                    Shot.MovementSpeed + bullet.MovementSpeed)
                    return true;
                continue;
            }

            if (threat.Kind == LastResortThreatKind.Flipper)
            {
                AdaptiveOffensiveFlipper flipper =
                    snapshot.Flippers[threat.Index];
                FlipperForecast forecast =
                    ForecastFlipper(flipper, tick - 1);
                if (ForecastLiesInLane(forecast, threat.Lane))
                {
                    float separation = forecast.Height - shotHeight;
                    if (separation > 0 && separation < 16)
                        return true;
                }
                continue;
            }

            if (threat.Kind == LastResortThreatKind.Pulsar)
            {
                PulsarForecast forecast = ForecastPulsar(
                    snapshot.Pulsars[threat.Index], tick - 1);
                if (forecast.Lane == threat.Lane)
                {
                    float separation = forecast.Height - shotHeight;
                    if (separation > 0 && separation < 16)
                        return true;
                }
                continue;
            }

            if (threat.Kind == LastResortThreatKind.Fuseball)
            {
                (int lane, float height, int _, FuseballState _) =
                    ForecastFuseball(
                    snapshot.Fuseballs[threat.Index], tick - 1);
                if (lane == threat.Lane)
                {
                    float separation = height - shotHeight;
                    if (separation > 0 && separation < 16)
                        return true;
                }
            }
        }
        return false;
    }

    private static bool CanMatchEveryThreatToShot(
        bool[,] possibleShots,
        int threatCount,
        int shotCount)
    {
        if (threatCount > shotCount)
            return false;

        int[] assignedThreat = Enumerable.Repeat(-1, shotCount).ToArray();
        bool TryAssign(int threat, bool[] visitedShots)
        {
            for (int shot = 0; shot < shotCount; shot++)
            {
                if (!possibleShots[threat, shot] || visitedShots[shot])
                    continue;
                visitedShots[shot] = true;
                if (assignedThreat[shot] < 0 ||
                    TryAssign(assignedThreat[shot], visitedShots))
                {
                    assignedThreat[shot] = threat;
                    return true;
                }
            }
            return false;
        }

        for (int threat = 0; threat < threatCount; threat++)
            if (!TryAssign(threat, new bool[shotCount]))
                return false;
        return true;
    }

    private static IReadOnlyList<LastResortThreat> GetLastResortThreats(
        AdaptiveOffensiveSnapshot snapshot,
        int lane,
        int tick)
    {
        List<LastResortThreat> threats = [];
        foreach (AdaptiveOffensiveSpike spike in
                 snapshot.Spikes.Where(candidate =>
                     candidate.Lane == lane && candidate.Height > Level.Depth))
            threats.Add(new(
                $"Spike:{spike.Lane}", LastResortThreatKind.Unknown,
                -1, lane, -1, IsPlayerShotEvaluable: false));

        for (int index = 0; index < snapshot.EnemyBullets.Count; index++)
        {
            AdaptiveOffensiveEnemyBullet bullet =
                snapshot.EnemyBullets[index];
            float height =
                bullet.Height + bullet.MovementSpeed * tick;
            if (bullet.Lane == lane &&
                height <= Level.Depth &&
                Level.Depth - height < 8)
                threats.Add(new(
                    $"Projectile:{index}", LastResortThreatKind.Projectile,
                    index, lane, -1, IsPlayerShotEvaluable: true));
        }

        for (int index = 0; index < snapshot.Flippers.Count; index++)
        {
            AdaptiveOffensiveFlipper flipper = snapshot.Flippers[index];
            FlipperForecast forecast = ForecastFlipper(flipper, tick);
            if (forecast.Height >= Level.Depth &&
                ForecastLiesInLane(forecast, lane))
                threats.Add(new(
                    $"Flipper:{flipper.Identity}",
                    LastResortThreatKind.Flipper, index, lane,
                    flipper.SuperZapperDestructionDelay,
                    IsPlayerShotEvaluable: true));
        }

        for (int index = 0; index < snapshot.Fuseballs.Count; index++)
        {
            AdaptiveOffensiveFuseball fuseball = snapshot.Fuseballs[index];
            if (CouldFuseballOccupyRimLaneAtTick(fuseball, lane, tick))
                threats.Add(new(
                    $"Fuseball:{fuseball.Identity}",
                    LastResortThreatKind.Fuseball, index, lane,
                    fuseball.SuperZapperDestructionDelay,
                    IsPlayerShotEvaluable: true));
        }

        bool pulsing = IsDestructivePulseAtTick(snapshot, tick);
        for (int index = 0; index < snapshot.Pulsars.Count; index++)
        {
            AdaptiveOffensivePulsar pulsar = snapshot.Pulsars[index];
            PulsarForecast forecast = ForecastPulsar(pulsar, tick);
            if (forecast.Lane != lane)
                continue;
            bool lethal = false;
            if (Level.Depth - forecast.Height < 8)
                lethal =
                    forecast.State is not
                        (PulsarState.Flipping or
                         PulsarState.FlippingWithoutClimb) ||
                    Pulsar.IsWithinFlipKillAngle(
                        forecast.TotalTurnAngle, forecast.TurnAngle);
            else if (pulsing &&
                     Pulsar.IsLanePulsing(forecast.Height, pulsing) &&
                     forecast.State is PulsarState.Climbing or
                         PulsarState.Descending)
                lethal = true;
            if (lethal)
                threats.Add(new(
                    $"Pulsar:{pulsar.Identity}",
                    LastResortThreatKind.Pulsar, index, lane,
                    pulsar.SuperZapperDestructionDelay,
                    IsPlayerShotEvaluable: true));
        }

        foreach (AdaptiveOffensiveTanker tanker in snapshot.Tankers.Where(
                     candidate =>
                         candidate.CargoSpecies ==
                         TankerCargoSpecies.Pulsar))
        {
            int? releaseTick = PredictTankerReleaseTick(
                snapshot, tanker, plannedTarget: null,
                plannedTankerReleaseTick: null);
            if (!releaseTick.HasValue || tick < releaseTick.Value ||
                !CanTankerCargoThreatenLane(
                    tanker, lane,
                    pulsing &&
                    MayGainCargoCapacityAtShotRelease(
                        snapshot, tanker, releaseTick.Value)) ||
                tanker.PulsarCargoMovement is not
                    PulsarMovementConfiguration movement)
                continue;
            float releaseHeight =
                tanker.Height +
                tanker.ClimbSpeed *
                Math.Max(0, releaseTick.Value - 1);
            float cargoHeight = PredictReleasedPulsarCargoHeight(
                releaseHeight, movement,
                tick - releaseTick.Value + 1);
            if (Level.Depth - cargoHeight < 8 ||
                pulsing && Pulsar.IsLanePulsing(cargoHeight, pulsing))
                threats.Add(new(
                    $"PredictedCargo:{tanker.Identity}",
                    tanker.CargoReleaseLanes?.Contains(lane) == true
                        ? LastResortThreatKind.Unknown
                        : LastResortThreatKind.PredictedCargo,
                    -1, lane, -1,
                    IsPlayerShotEvaluable: false));
        }
        return threats;
    }

    private static bool ForecastLiesInLane(
        FlipperForecast forecast, int lane) =>
        forecast.Lane == lane ||
        forecast.State == FlipperState.Flipping &&
        forecast.DestinationLane == lane;

    private readonly record struct LastResortCollision(
        int Tick,
        IReadOnlyList<LastResortCollisionCandidate> Candidates,
        AdaptiveOffensiveSnapshot? ProjectedSnapshot);

    private readonly record struct LastResortCollisionCandidate(
        int Lane,
        IReadOnlyList<LastResortThreat> Threats,
        int FirstLane = -1);

    private enum LastResortThreatKind
    {
        Projectile,
        Flipper,
        Fuseball,
        Pulsar,
        Unknown,
        PredictedCargo
    }

    private readonly record struct LastResortThreat(
        string Key,
        LastResortThreatKind Kind,
        int Index,
        int Lane,
        int SuperZapperDestructionDelay,
        bool IsPlayerShotEvaluable);

    private readonly record struct PredictedLastResortShot(
        int Lane,
        float InitialHeight,
        int ReleaseTick);

    private readonly record struct ValidatedOrdinarySurvivalAction(
        int EvaluationTick,
        int DisplayedLevel,
        int StartingLane,
        int NextLane,
        bool RequiredFire,
        IReadOnlyList<string> Threats)
    {
        // This value is consumed in the same decision call, so only tick,
        // level, and starting lane are needed to reject a stale application.
        public bool IsCurrent(AdaptiveOffensiveSnapshot snapshot) =>
            EvaluationTick == snapshot.Tick &&
            DisplayedLevel == snapshot.DisplayedLevel &&
            StartingLane == snapshot.PlayerLane;
    }

    private bool TryGetRimFlipperOffensiveInput(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        out PlayerInput input)
    {
        input = default;
        if (ActiveManeuver is { TargetKind: not AdaptiveOffensiveTargetKind.Flipper })
            return false;

        IReadOnlyList<AdaptiveOffensiveTarget> ranked =
            RankTargets(snapshot, level);
        if (ActiveManeuver is not null)
        {
            AdaptiveOffensiveManeuver? continued =
                ContinueManeuver(snapshot, level, ranked);
            if (continued is not null)
            {
                ActiveManeuver = continued;
                input = ExecuteRimFlipperOffensiveManeuver(
                    snapshot, level, ranked, continued);
                return true;
            }
            ClearManeuver();
        }

        foreach (AdaptiveOffensiveTarget candidate in ranked.Where(
                     target =>
                         target.Kind == AdaptiveOffensiveTargetKind.Flipper &&
                         IsRimFlipperTarget(snapshot, target.Identity)))
        {
            AdaptiveOffensiveFlipper flipper = snapshot.Flippers.First(
                item => item.Identity == candidate.Identity);
            if (!TryPlanRimFlipperManeuver(
                    snapshot, level, flipper, candidate,
                    out AdaptiveOffensiveManeuver? maneuver))
                continue;
            if (maneuver is null)
                continue;

            SelectTarget(candidate);
            RimFlipperAttackCommitCount++;
            ActiveManeuver = maneuver;
            input = ExecuteRimFlipperOffensiveManeuver(
                snapshot, level, ranked, maneuver);
            return true;
        }
        return false;
    }

    private PlayerInput ExecuteRimFlipperOffensiveManeuver(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        IReadOnlyList<AdaptiveOffensiveTarget> ranked,
        AdaptiveOffensiveManeuver maneuver)
    {
        PlayerInput input =
            ExecuteManeuver(snapshot, level, ranked, maneuver);
        if (input.MouseDeltaX != 0 ||
            input.Left ||
            input.Right ||
            input.ControllerAxis != 0)
            // A displaced route must not resume from a lane offense has changed.
            ActiveOpenRimDefenseManeuver = null;
        return input;
    }

    private bool TryGetOffensiveZapperInput(
        AdaptiveOffensiveSnapshot snapshot,
        out PlayerInput input)
    {
        input = default;
        if (snapshot.State != LevelState.Playing ||
            !snapshot.EnemyEntryComplete ||
            snapshot.SuperZapperChargesRemaining == 0)
            return false;

        int activeEnemies = snapshot.Flippers.Count +
            snapshot.Tankers.Count +
            snapshot.Fuseballs.Count +
            snapshot.Spikers.Count +
            snapshot.Pulsars.Count;
        bool rimCongestion =
            snapshot.Flippers.Count(enemy => enemy.Height >= Level.Depth) +
            snapshot.Tankers.Count(enemy => enemy.Height >= Level.Depth) +
            snapshot.Fuseballs.Count(enemy => enemy.Height >= Level.Depth) +
            snapshot.Spikers.Count(enemy => enemy.Height >= Level.Depth) +
            snapshot.Pulsars.Count(enemy => enemy.Height >= Level.Depth) >= 2;
        bool usefulPopulation =
            activeEnemies >= 2 &&
            (snapshot.SuperZapperChargesRemaining == 2 ||
             rimCongestion);
        if (!usefulPopulation)
            return false;

        ClearManeuver();
        ActiveOpenRimDefenseManeuver = null;
        OffensiveZapperCount++;
        input = Zap();
        return true;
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
                target.Kind is
                    AdaptiveOffensiveTargetKind.Spiker or
                    AdaptiveOffensiveTargetKind.Tanker &&
                target.Identity == selectedTargetIdentity)
            .Where(target =>
                target.Kind != AdaptiveOffensiveTargetKind.Tanker ||
                target.Identity != completedTankerIdentity)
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
        PredictedTankerAttack plan = PredictTankerAttack(
            snapshot, tanker, movement, interception);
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
            plan.ExistingUsefulShots,
            plan.PlannedShots,
            Vulnerable: !protectedBySpike && plan.Feasible,
            obstructed,
            protectedBySpike,
            IsTankerCargo: false,
            CargoSpecies: tanker.CargoSpecies,
            AdditionalTankerFireAllowance:
                plan.PossibleFutureProjectiles,
            ExistingTankerObstructionCount:
                plan.ExistingObstructions);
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
        int movement = MovementTicks(snapshot, level, spiker.Lane);
        PredictedSpikerAttack plan = PredictSpikerAttack(
            snapshot, spiker, movement);
        float arrival = spiker.State is SpikerState.Building
            ? RimArrivalTicks(spiker.Height, spiker.ClimbSpeed)
            : RimArrivalTicks(spiker.Height, 0);
        int interception = plan.SpikerHitTick > 0
            ? plan.SpikerHitTick
            : MaximumPredictionIndex;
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
        // PROJECT TRANSLATION: one extra shot covers a future Spiker projectile without
        // predicting RNG. The ordinary sequence itself is resolved with production update order.
        int plannedShots = plan.OrdinaryShots + 1;
        int existingLaneShots = snapshot.PlayerShots.Count(
            shot => shot.Lane == spiker.Lane);
        int committedShots = plan.ExistingUsefulShots + Math.Min(
            1, Math.Max(
                0, existingLaneShots - plan.ExistingUsefulShots));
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
            Math.Min(plannedShots, committedShots),
            plannedShots,
            Vulnerable: spiker.State == SpikerState.Building &&
                plan.SpikerHitTick > 0,
            obstructed,
            SpikeProtected: false,
            IsTankerCargo: false,
            PredictedSpikeHits: plan.SpikeHits,
            PredictedProjectileHits: plan.ProjectileHits,
            AdditionalSpikerFireAllowance: 1);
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
             retained.Kind == AdaptiveOffensiveTargetKind.Flipper &&
             IsRimFlipperTarget(snapshot, retained.Identity) &&
             !IsRimManeuverStillSafe(
                 snapshot, maneuver, retained) ||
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
            if (retained.Kind == AdaptiveOffensiveTargetKind.Flipper &&
                IsRimFlipperTarget(snapshot, retained.Identity) &&
                EvaluateRimFlipperMovementSafety(
                    snapshot, retained, nextLane) ==
                    RimFlipperMovementSafety.Unsafe)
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
        if (target.Kind == AdaptiveOffensiveTargetKind.Flipper &&
            IsRimFlipperTarget(snapshot, target.Identity) &&
            !snapshot.PlayerShotAvailable)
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
                target.CommittedHits,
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

    private static bool IsRimManeuverStillSafe(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveManeuver maneuver,
        AdaptiveOffensiveTarget target)
    {
        if (!snapshot.PlayerShotAvailable &&
            (!snapshot.PlayerShotCapacityAvailable ||
             snapshot.PlayerShotReloadTicksRemaining is <= 0 or > 3))
            return false;
        int releaseDelay = snapshot.PlayerShotAvailable
            ? 0
            : snapshot.PlayerShotReloadTicksRemaining;
        AdaptiveOffensiveFlipper? flipper = snapshot.Flippers
            .Where(item => item.Identity == target.Identity)
            .Select(item => (AdaptiveOffensiveFlipper?)item)
            .FirstOrDefault();
        if (flipper is null ||
            !TryFindRimInterceptionFromLane(
                snapshot, flipper.Value, maneuver.DestinationLane,
                releaseDelay, out int interceptionTick))
            return false;

        AdaptiveOffensiveTarget plannedTarget = target with
        {
            AimLane = maneuver.DestinationLane,
            InterceptionTicks = interceptionTick
        };
        for (int tick = 1; tick <= interceptionTick; tick++)
            if (!IsLaneSafeAtTick(
                    snapshot, maneuver.DestinationLane, tick,
                    plannedTarget))
                return false;
        return EvaluateRimFlipperMovementSafety(
            snapshot, plannedTarget, maneuver.DestinationLane) !=
            RimFlipperMovementSafety.Unsafe;
    }

    private static RimFlipperMovementSafety EvaluateRimFlipperMovementSafety(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveTarget target,
        int destinationLane)
    {
        if (IsLaneSafeAtTick(snapshot, destinationLane, 1))
            return RimFlipperMovementSafety.SafeWithoutShot;
        if (!IsLaneSafeAtTickIgnoringFlipper(
                snapshot, destinationLane, 1, target.Identity))
            return RimFlipperMovementSafety.Unsafe;

        AdaptiveOffensiveFlipper? flipper = snapshot.Flippers
            .Where(candidate => candidate.Identity == target.Identity)
            .Select(candidate => (AdaptiveOffensiveFlipper?)candidate)
            .FirstOrDefault();
        if (flipper is null)
            return RimFlipperMovementSafety.Unsafe;
        if (!WillFlipperCompleteLethalRimTransitionOnNextUpdate(
                flipper.Value, destinationLane))
            return RimFlipperMovementSafety.SafeWithoutShot;

        if (snapshot.PlayerShots.Any(shot =>
                CanRimShotInterceptOnNextUpdate(
                    snapshot, flipper.Value, shot.Lane, shot.Height)))
            return RimFlipperMovementSafety.SafeWithExistingShot;
        if (snapshot.PlayerShotAvailable &&
            snapshot.PlayerShotCapacityAvailable &&
            CanRimShotInterceptOnNextUpdate(
                snapshot, flipper.Value,
                snapshot.PlayerLane, snapshot.PlayerDepth))
            return RimFlipperMovementSafety.SafeWithNewShot;
        return RimFlipperMovementSafety.Unsafe;
    }

    private static bool WillFlipperCompleteLethalRimTransitionOnNextUpdate(
        AdaptiveOffensiveFlipper flipper,
        int destinationLane)
    {
        FlipperForecast before = ForecastFlipper(flipper, 0);
        FlipperForecast after = ForecastFlipper(flipper, 1);
        bool reachedRim =
            before.Height < Level.Depth &&
            after.Height >= Level.Depth;
        bool completedPivot =
            before.State == FlipperState.Flipping &&
            after.State != FlipperState.Flipping;
        return after.Height >= Level.Depth &&
            after.Lane == destinationLane &&
            (reachedRim || completedPivot);
    }

    private static bool CanRimShotInterceptOnNextUpdate(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveFlipper target,
        int shotLane,
        float initialShotHeight)
    {
        float updatedShotHeight =
            initialShotHeight - Shot.MovementSpeed;
        if (updatedShotHeight < 0)
            return false;

        bool matchingLane = target.State == FlipperState.Flipping
            ? shotLane == target.Lane ||
              shotLane == target.DestinationLane
            : shotLane == target.Lane;
        float separation = target.Height - updatedShotHeight;
        return matchingLane &&
            separation > 0 &&
            separation < 16 &&
            !HasImmediatePlayerShotInterception(
                snapshot, target.Identity,
                shotLane, updatedShotHeight);
    }

    private static bool HasImmediatePlayerShotInterception(
        AdaptiveOffensiveSnapshot snapshot,
        int ignoredFlipperIdentity,
        int lane,
        float shotHeight)
    {
        if (snapshot.Spikes.Any(spike =>
                spike.Lane == lane && shotHeight < spike.Height) ||
            snapshot.Tankers.Any(tanker =>
                tanker.Lane == lane && shotHeight < tanker.Height) ||
            snapshot.Spikers.Any(spiker =>
                spiker.Lane == lane && shotHeight < spiker.Height) ||
            snapshot.EnemyBullets.Any(bullet =>
                bullet.Lane == lane && shotHeight < bullet.Height))
            return true;
        foreach (AdaptiveOffensiveFlipper flipper in snapshot.Flippers)
        {
            if (flipper.Identity == ignoredFlipperIdentity ||
                flipper.Lane != lane &&
                (flipper.State != FlipperState.Flipping ||
                 flipper.DestinationLane != lane))
                continue;
            float separation = flipper.Height - shotHeight;
            if (separation > 0 && separation < 16)
                return true;
        }
        foreach (AdaptiveOffensiveFuseball fuseball in snapshot.Fuseballs)
        {
            (int forecastLane, float height, int w, _) =
                ForecastFuseball(fuseball, 0);
            float separation = height - shotHeight;
            if (forecastLane == lane &&
                w is > 1 and < 7 &&
                separation > 0 &&
                separation < 16)
                return true;
        }
        foreach (AdaptiveOffensivePulsar pulsar in snapshot.Pulsars)
        {
            PulsarForecast forecast = ForecastPulsar(pulsar, 0);
            float separation = forecast.Height - shotHeight;
            if (forecast.Lane == lane &&
                separation > 0 &&
                separation < 16)
                return true;
        }
        return false;
    }

    private static bool TryPlanRimFlipperManeuver(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        AdaptiveOffensiveFlipper flipper,
        AdaptiveOffensiveTarget target,
        out AdaptiveOffensiveManeuver? maneuver)
    {
        maneuver = null;
        int reloadDelay =
            snapshot.PlayerShotAvailable
                ? 0
                : snapshot.PlayerShotCapacityAvailable &&
                  snapshot.PlayerShotReloadTicksRemaining is > 0 and <= 3
                    ? snapshot.PlayerShotReloadTicksRemaining
                    : MaximumPredictionIndex + 1;
        if (reloadDelay > MaximumPredictionIndex)
            return false;

        int[] aimLanes = (flipper.Trajectory ?? Array.Empty<FlipperForecast>())
            .Take(RimDefenseLookaheadTicks + 1)
            .SelectMany(forecast =>
                new[] { forecast.Lane, forecast.DestinationLane })
            .Append(flipper.Lane)
            .Append(flipper.DestinationLane)
            .Distinct()
            .OrderBy(lane => LaneDistance(
                level, snapshot.PlayerLane, lane))
            .ThenBy(lane => lane)
            .ToArray();

        foreach (int aimLane in aimLanes)
        {
            foreach (IReadOnlyList<int> route in BuildRouteOptions(
                         snapshot.PlayerLane, aimLane, level))
            {
                int releaseDelay = Math.Max(route.Count, reloadDelay);
                if (!TryFindRimInterceptionFromLane(
                        snapshot, flipper, aimLane, releaseDelay,
                        out int interceptionTick))
                    continue;

                AdaptiveOffensiveTarget plannedTarget = target with
                {
                    AimLane = aimLane,
                    MovementTicks = route.Count,
                    InterceptionTicks = interceptionTick,
                    PlannedShots = 1,
                    CommittedHits = CountCommittedShots(
                        snapshot, aimLane, 1)
                };
                if (!IsRouteSafe(
                        snapshot, route, Array.Empty<int>(),
                        plannedTarget))
                    continue;
                if (route.Count > 0 &&
                    EvaluateRimFlipperMovementSafety(
                        snapshot, plannedTarget, route[0]) ==
                        RimFlipperMovementSafety.Unsafe)
                    continue;

                maneuver = new AdaptiveOffensiveManeuver(
                    flipper.Identity,
                    AdaptiveOffensiveTargetKind.Flipper,
                    aimLane,
                    route,
                    NextRouteIndex: 0,
                    PlannedShots: 1,
                    CommittedShots: plannedTarget.CommittedHits,
                    PlannedShotObstructions:
                        CountInterferingProjectiles(
                            snapshot, plannedTarget),
                    StartedTick: snapshot.Tick,
                    Stage: route.Count == 0
                        ? AdaptiveOffensiveManeuverStage.Firing
                        : AdaptiveOffensiveManeuverStage.Moving,
                    ExitRoute: Array.Empty<int>());
                return true;
            }
        }
        return false;
    }

    private static bool IsRimFlipperTarget(
        AdaptiveOffensiveSnapshot snapshot,
        int identity)
    {
        AdaptiveOffensiveFlipper flipper =
            snapshot.Flippers.First(item => item.Identity == identity);
        return flipper.Height >= Level.Depth;
    }

    private static bool IsRimFuseballBarrierAtTick(
        AdaptiveOffensiveSnapshot snapshot,
        int lane,
        int ticks)
    {
        foreach (AdaptiveOffensiveFuseball fuseball in snapshot.Fuseballs)
        {
            if (CouldFuseballOccupyRimLaneAtTick(
                    fuseball, lane, ticks))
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

    private static bool TryPlanExitRoute(
        AdaptiveOffensiveSnapshot snapshot,
        Level level,
        out AdaptiveExitRoutePlan? plan)
    {
        plan = null;
        var candidates = Enumerable.Range(0, level.PlayableLaneCount)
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
            .ThenBy(candidate => candidate.Lane);

        foreach (var candidate in candidates)
        {
            foreach (IReadOnlyList<int> route in BuildRouteOptions(
                         snapshot.PlayerLane, candidate.Lane, level))
            {
                if (!TryEvaluateExitRoute(
                        snapshot, candidate.Lane, route,
                        out int requiredShots))
                    continue;
                plan = new AdaptiveExitRoutePlan(
                    candidate.Lane,
                    route.ToArray(),
                    requiredShots);
                return true;
            }
        }
        return false;
    }

    private static bool TryEvaluateExitRoute(
        AdaptiveOffensiveSnapshot snapshot,
        int destinationLane,
        IReadOnlyList<int> remainingRoute,
        out int requiredShots)
    {
        for (int shots = 0; shots <= MaximumExitClearingShots; shots++)
        {
            if (!IsExitRouteViable(
                    snapshot,
                    destinationLane,
                    remainingRoute,
                    shots))
                continue;
            requiredShots = shots;
            return true;
        }
        requiredShots = 0;
        return false;
    }

    private static bool IsExitRouteViable(
        AdaptiveOffensiveSnapshot snapshot,
        int destinationLane,
        IReadOnlyList<int> remainingRoute,
        int additionalShots)
    {
        Dictionary<int, float> spikeHeights = snapshot.Spikes
            .GroupBy(spike => spike.Lane)
            .ToDictionary(
                group => group.Key,
                group => group.Max(spike => spike.Height));
        List<PredictedExitShot> shots = snapshot.PlayerShots
            .Select(shot => new PredictedExitShot(shot.Lane, shot.Height))
            .ToList();
        int currentLane = snapshot.PlayerLane;
        int nextRouteIndex = 0;
        float playerDepth = snapshot.PlayerDepth;
        float zoomZOffset = snapshot.ExitZoomZOffset;
        int preparationTicks =
            snapshot.State == LevelState.ExitZoom
                ? 0
                : Math.Max(0, snapshot.ExitPreparationTicksRemaining);
        int reloadTicks = snapshot.PlayerShotReloadTicksRemaining;
        bool exitTravel = snapshot.State == LevelState.ExitZoom;

        // ExitZoom resolves Blaster/Spike contact before moving or firing
        // player shots. Preserve that ordering in this bounded projection.
        for (int update = 0;
             update < MaximumExitSimulationUpdates;
             update++)
        {
            if (exitTravel)
            {
                if (zoomZOffset >= -40)
                {
                    zoomZOffset -= 2;
                    playerDepth = MathF.Max(0, playerDepth - 3);
                }
                else
                    playerDepth = MathF.Max(0, playerDepth - 3.2f);
            }

            if (spikeHeights.TryGetValue(
                    currentLane, out float currentSpikeHeight) &&
                currentSpikeHeight > playerDepth)
                return false;

            AdvancePredictedExitShots(shots, spikeHeights);

            bool move = nextRouteIndex < remainingRoute.Count;
            bool destinationHolding =
                !move && currentLane == destinationLane;
            if (exitTravel &&
                destinationHolding &&
                additionalShots > 0 &&
                reloadTicks == 0 &&
                shots.Count < snapshot.PlayerShotLimit)
            {
                shots.Add(new PredictedExitShot(currentLane, playerDepth));
                additionalShots--;
                reloadTicks = TempestGame.PlayerShotCooldownTicks - 1;
            }
            else if (reloadTicks > 0)
                reloadTicks--;

            if (move)
                currentLane = remainingRoute[nextRouteIndex++];

            if (exitTravel && playerDepth < 10)
                return additionalShots == 0 &&
                    nextRouteIndex == remainingRoute.Count;
            if (!exitTravel &&
                --preparationTicks <= 0)
                exitTravel = true;
        }
        return false;
    }

    private static void AdvancePredictedExitShots(
        List<PredictedExitShot> shots,
        Dictionary<int, float> spikeHeights)
    {
        for (int shotIndex = shots.Count - 1; shotIndex >= 0; shotIndex--)
        {
            PredictedExitShot shot = shots[shotIndex];
            shot.Height -= Shot.MovementSpeed;
            if (shot.Height < 0)
            {
                shots.RemoveAt(shotIndex);
                continue;
            }
            if (!spikeHeights.TryGetValue(
                    shot.Lane, out float spikeHeight) ||
                !(shot.Height < spikeHeight))
                continue;
            float shortened = spikeHeight - Spike.ShorteningPerHit;
            if (shortened <= 0)
                spikeHeights.Remove(shot.Lane);
            else
                spikeHeights[shot.Lane] = shortened;
            shots.RemoveAt(shotIndex);
        }
    }

    private sealed class PredictedExitShot(int lane, float height)
    {
        public int Lane { get; } = lane;
        public float Height { get; set; } = height;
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

    private void RefreshCompletedTankerAttack(
        AdaptiveOffensiveSnapshot snapshot)
    {
        if (completedTankerIdentity is not int identity ||
            completedTankerLane is not int lane)
            return;

        AdaptiveOffensiveTanker? tanker = snapshot.Tankers
            .Select(candidate => (AdaptiveOffensiveTanker?)candidate)
            .FirstOrDefault(candidate => candidate?.Identity == identity);
        if (tanker is null ||
            !snapshot.PlayerShots.Any(shot =>
                shot.Lane == lane &&
                shot.Height > tanker.Value.Height))
        {
            completedTankerIdentity = null;
            completedTankerLane = null;
        }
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
        => TryFindRimInterceptionFromLane(
            snapshot, flipper, snapshot.PlayerLane,
            shotReleaseDelay, out interceptionTick);

    private static bool TryFindRimInterceptionFromLane(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveFlipper flipper,
        int firingLane,
        int shotReleaseDelay,
        out int interceptionTick)
    {
        int collisionTick = EstimateRimCollisionTick(
            snapshot, flipper, firingLane) ?? 0;
        int limit = collisionTick > 0
            ? collisionTick
            : RimDefenseLookaheadTicks;
        for (int tick = shotReleaseDelay + 1; tick <= limit; tick++)
        {
            // Player shots update and collide before the Flipper advances.
            FlipperForecast forecast = ForecastFlipper(flipper, tick - 1);
            bool matchingLane =
                forecast.Lane == firingLane ||
                (forecast.State == FlipperState.Flipping &&
                 forecast.DestinationLane == firingLane);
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
        AdaptiveOffensiveFlipper flipper,
        int? playerLane = null)
    {
        int lane = playerLane ?? snapshot.PlayerLane;
        if (flipper.Trajectory is not { Count: > 0 } trajectory)
        {
            return flipper.Height >= Level.Depth &&
                flipper.Lane == lane
                ? 0
                : null;
        }
        for (int tick = 1;
             tick < Math.Min(trajectory.Count, RimDefenseLookaheadTicks + 1);
             tick++)
        {
            FlipperForecast forecast = trajectory[tick];
            if (forecast.Height >= Level.Depth &&
                forecast.Lane == lane)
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

    private static bool IsFuseballLaneSafeAtTick(
        AdaptiveOffensiveSnapshot snapshot, int lane, int ticks) =>
        snapshot.Fuseballs.All(fuseball =>
            !CouldFuseballOccupyRimLaneAtTick(fuseball, lane, ticks));

    private static bool CouldFuseballOccupyRimLaneAtTick(
        AdaptiveOffensiveFuseball fuseball, int lane, int ticks)
    {
        if (fuseball.EarliestRimCollisionTicks is
            { } earliest &&
            lane < earliest.Count)
        {
            return earliest[lane] <= ticks;
        }

        (int forecastLane, float height, int w,
            FuseballState state) = ForecastFuseball(fuseball, ticks);
        return forecastLane == lane &&
            height == Level.Depth &&
            state == FuseballState.Lateral &&
            w is > 1 and < 7;
    }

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

    private static bool IsLaneSafeAtTickIgnoringFlipper(
        AdaptiveOffensiveSnapshot snapshot,
        int lane,
        int ticks,
        int ignoredFlipperIdentity) =>
        IsLaneSafeAtTick(
            snapshot, lane, ticks,
            allowTimedOpenRimPassage: false,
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
            bool plannedInterception =
                plannedTarget is
                {
                    Kind: AdaptiveOffensiveTargetKind.Flipper,
                    Identity: int targetIdentity,
                    InterceptionTicks: int interceptionTick
                } &&
                targetIdentity == flipper.Identity &&
                (forecast.State == FlipperState.Flipping ||
                 ticks >= interceptionTick);
            if (occupiesRimLane && !plannedInterception)
                return false;
        }

        foreach (AdaptiveOffensiveFuseball fuseball in snapshot.Fuseballs)
        {
            if (CouldFuseballOccupyRimLaneAtTick(
                    fuseball, lane, ticks))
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
        int? plannedTankerReleaseTick = null,
        bool includePotentialCargoSafetyEnvelope = true)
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
            int? releaseTick = PredictTankerReleaseTick(
                snapshot, tanker, plannedTarget,
                plannedTankerReleaseTick);
            // Production shot releases can become active on this same update;
            // no post-release grace interval is assumed.
            if (!releaseTick.HasValue || ticks < releaseTick.Value ||
                !CanTankerCargoThreatenLane(
                    tanker, lane,
                    includePotentialCargoSafetyEnvelope &&
                    pulsing &&
                    MayGainCargoCapacityAtShotRelease(
                        snapshot, tanker, releaseTick.Value,
                        plannedTarget, plannedTankerReleaseTick)) ||
                tanker.PulsarCargoMovement is not
                    PulsarMovementConfiguration movement)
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

    private static bool CanTankerCargoThreatenLane(
        AdaptiveOffensiveTanker tanker,
        int lane,
        bool includePotentialLanes) =>
        tanker.CargoReleaseLanes?.Contains(lane) == true ||
        // Exact lanes model current production capacity. The separate potential
        // envelope is defensive-only: same-update removals can increase capacity
        // before a latent Pulsar becomes active during a destructive pulse.
        includePotentialLanes &&
        tanker.PotentialCargoReleaseLanes?.Contains(lane) == true;

    private static bool MayGainCargoCapacityAtShotRelease(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveTanker tanker,
        int releaseTick,
        AdaptiveOffensiveTarget? plannedTarget = null,
        int? plannedTankerReleaseTick = null)
    {
        bool existingShotReleasesTanker = snapshot.PlayerShots.Any(
            shot => PredictShotTankerHitTick(shot, tanker) == releaseTick);
        if (existingShotReleasesTanker)
            return snapshot.PlayerShots.Count > 1;

        bool plannedShotReleasesTanker =
            plannedTarget is not null &&
            plannedTarget.Kind ==
                AdaptiveOffensiveTargetKind.Tanker &&
            plannedTarget.Identity == tanker.Identity &&
            plannedTankerReleaseTick == releaseTick;
        return plannedShotReleasesTanker &&
            snapshot.PlayerShots.Count > 0;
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

    private readonly record struct PredictedSpikerAttack(
        int OrdinaryShots,
        int ExistingUsefulShots,
        int SpikeHits,
        int ProjectileHits,
        int SpikerHitTick);

    private readonly record struct PredictedSpikerSimulation(
        int ExistingUsefulShots,
        int SpikeHits,
        int ProjectileHits,
        int SpikerHitTick);

    private sealed class PredictedPlayerShot(
        float height,
        bool existing)
    {
        public float Height { get; set; } = height;
        public bool Existing { get; } = existing;
        public bool Active { get; set; } = true;
        public bool Contributed { get; set; }
    }

    private sealed class PredictedSpikerSpike(
        float height,
        int collisionOrder)
    {
        public float Height { get; set; } = height;
        public int CollisionOrder { get; set; } = collisionOrder;
        public bool Active { get; set; } = true;
    }

    private sealed class PredictedSpikerProjectile(
        float height,
        float movementSpeed,
        int collisionOrder)
    {
        public float Height { get; set; } = height;
        public float MovementSpeed { get; } = movementSpeed;
        public int CollisionOrder { get; } = collisionOrder;
        public bool Active { get; set; } = true;
    }

    private static PredictedSpikerAttack PredictSpikerAttack(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveSpiker spiker,
        int movementTicks)
    {
        for (int newShots = 0;
             newShots <= MaximumPredictedSpikerShots;
             newShots++)
        {
            PredictedSpikerSimulation simulation =
                SimulateSpikerAttack(
                    snapshot, spiker, movementTicks, newShots);
            if (simulation.SpikerHitTick > 0)
                return new PredictedSpikerAttack(
                    simulation.ExistingUsefulShots + newShots,
                    simulation.ExistingUsefulShots,
                    simulation.SpikeHits,
                    simulation.ProjectileHits,
                    simulation.SpikerHitTick);
        }

        return new PredictedSpikerAttack(
            0, 0, 0, 0, SpikerHitTick: -1);
    }

    private static PredictedSpikerSimulation SimulateSpikerAttack(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveSpiker spiker,
        int movementTicks,
        int newShotCount)
    {
        int spikerCollisionOrder = NormalizeCollisionOrder(
            spiker.CollisionOrder, -1, 0);
        int nextCollisionOrder = snapshot.Spikes
            .Where(spike => spike.Lane == spiker.Lane)
            .Select(spike => spike.CollisionOrder)
            .Concat(snapshot.EnemyBullets
                .Where(bullet => bullet.Lane == spiker.Lane)
                .Select(bullet => bullet.CollisionOrder))
            .Append(spiker.CollisionOrder)
            .DefaultIfEmpty(-1)
            .Max();
        nextCollisionOrder = Math.Max(
            nextCollisionOrder, spikerCollisionOrder) + 1;
        List<PredictedPlayerShot> shots = snapshot.PlayerShots
            .Where(shot => shot.Lane == spiker.Lane)
            .Select(shot => new PredictedPlayerShot(
                shot.Height, existing: true))
            .ToList();
        List<PredictedSpikerSpike> spikes = snapshot.Spikes
            .Where(spike => spike.Lane == spiker.Lane)
            .Select(spike => new PredictedSpikerSpike(
                spike.Height,
                NormalizeCollisionOrder(
                    spike.CollisionOrder, spiker.CollisionOrder, 1)))
            .ToList();
        List<PredictedSpikerProjectile> projectiles =
            snapshot.EnemyBullets
                .Where(bullet => bullet.Lane == spiker.Lane)
                .Select(bullet => new PredictedSpikerProjectile(
                    bullet.Height,
                    bullet.MovementSpeed,
                    NormalizeCollisionOrder(
                        bullet.CollisionOrder,
                        spiker.CollisionOrder, 2)))
                .ToList();
        int firstReleaseTick = movementTicks +
            (snapshot.PlayerShotAvailable
                ? 1
                : Math.Max(1, snapshot.PlayerShotReloadTicksRemaining));
        int nextReleaseTick = firstReleaseTick;
        int releasedShots = 0;
        int spikeHits = 0;
        int projectileHits = 0;
        int spikerHitTick = -1;
        float spikerHeight = spiker.Height;
        bool spikerAlive = true;

        for (int tick = 1;
             tick <= AdaptiveOffensiveSnapshot.PredictionHorizonUpdates &&
                 spikerAlive;
             tick++)
        {
            if (tick >= nextReleaseTick &&
                releasedShots < newShotCount &&
                shots.Count(shot => shot.Active) < snapshot.PlayerShotLimit)
            {
                shots.Add(new PredictedPlayerShot(
                    snapshot.PlayerDepth, existing: false));
                releasedShots++;
                nextReleaseTick = tick + TempestGame.PlayerShotCooldownTicks;
            }

            for (int shotIndex = shots.Count - 1;
                 shotIndex >= 0 && spikerAlive;
                 shotIndex--)
            {
                PredictedPlayerShot shot = shots[shotIndex];
                if (!shot.Active)
                    continue;
                shot.Height -= Shot.MovementSpeed;
                bool hit = TryResolvePredictedSpikerShotCollision(
                    shot,
                    ref spikerHeight,
                    ref spikerAlive,
                    spikerCollisionOrder,
                    spikes,
                    projectiles,
                    ref spikeHits,
                    ref projectileHits);
                if (hit)
                {
                    shot.Active = false;
                    shot.Contributed = true;
                    if (!spikerAlive)
                        spikerHitTick = tick;
                }
                else if (shot.Height < 0)
                    shot.Active = false;
            }

            if (!spikerAlive)
                break;

            foreach (PredictedSpikerProjectile projectile in projectiles
                         .Where(projectile => projectile.Active))
            {
                projectile.Height += projectile.MovementSpeed;
                if (projectile.Height > Level.Depth)
                    projectile.Active = false;
            }

            if (spiker.State == SpikerState.Building &&
                spikerHeight < Level.Depth - 4)
            {
                spikerHeight += spiker.ClimbSpeed;
                PredictedSpikerSpike? spike = spikes.FirstOrDefault(
                    candidate => candidate.Active);
                if (spike is null)
                    spikes.Add(new PredictedSpikerSpike(
                        spikerHeight, nextCollisionOrder++));
                else if (spikerHeight > spike.Height)
                    spike.Height = spikerHeight - 4;
            }
            else
                break;
        }

        int existingUsefulShots = shots.Count(
            shot => shot.Existing && shot.Contributed);
        return new PredictedSpikerSimulation(
            existingUsefulShots,
            spikeHits,
            projectileHits,
            spikerHitTick);
    }

    private static int NormalizeCollisionOrder(
        int collisionOrder, int spikerCollisionOrder, int fallbackOrder)
    {
        if (collisionOrder >= 0)
            return collisionOrder;
        if (spikerCollisionOrder < 0)
            return fallbackOrder;
        return spikerCollisionOrder + fallbackOrder;
    }

    private static bool TryResolvePredictedSpikerShotCollision(
        PredictedPlayerShot shot,
        ref float spikerHeight,
        ref bool spikerAlive,
        int spikerCollisionOrder,
        IReadOnlyList<PredictedSpikerSpike> spikes,
        IReadOnlyList<PredictedSpikerProjectile> projectiles,
        ref int spikeHits,
        ref int projectileHits)
    {
        int collisionOrder = 0;
        int collisionKind = 0;
        int collisionIndex = -1;
        void Consider(int order, int kind, int index)
        {
            if (collisionIndex < 0 || order < collisionOrder)
            {
                collisionOrder = order;
                collisionKind = kind;
                collisionIndex = index;
            }
        }

        for (int index = 0; index < spikes.Count; index++)
            if (spikes[index].Active && shot.Height < spikes[index].Height)
                Consider(spikes[index].CollisionOrder, 1, index);
        if (spikerAlive && shot.Height < spikerHeight)
            Consider(spikerCollisionOrder, 2, 0);
        for (int index = 0; index < projectiles.Count; index++)
            if (projectiles[index].Active &&
                shot.Height < projectiles[index].Height)
                Consider(projectiles[index].CollisionOrder, 3, index);
        if (collisionIndex < 0)
            return false;

        switch (collisionKind)
        {
            case 1:
                spikes[collisionIndex].Height -= Spike.ShorteningPerHit;
                spikeHits++;
                if (spikes[collisionIndex].Height <= 0)
                    spikes[collisionIndex].Active = false;
                return true;
            case 2:
                spikerAlive = false;
                return true;
            default:
                projectiles[collisionIndex].Active = false;
                projectileHits++;
                return true;
        }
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

    private readonly record struct PredictedTankerAttack(
        int PlannedShots,
        int ExistingUsefulShots,
        int ExistingObstructions,
        int PossibleFutureProjectiles,
        bool Feasible);

    private readonly record struct PredictedTankerPlayerShot(
        int Lane,
        float InitialTick,
        float InitialHeight,
        float TargetHitTick);

    private readonly record struct PredictedTankerProjectile(
        int Lane,
        int CreatedTick,
        float CreatedHeight);

    private static PredictedTankerAttack PredictTankerAttack(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveTanker tanker,
        int movementTicks,
        int interceptionTicks)
    {
        int existingObstructions = CountInterferingProjectiles(
            snapshot, tanker.Lane, tanker.Height,
            movementTicks, interceptionTicks);
        int usefulPlayerShots = CountUsefulTankerShots(
            snapshot, tanker);
        int plannedShots =
            Tanker.PlayerHitsToDestroy + existingObstructions;
        int possibleFutureProjectiles = 0;
        bool feasible = true;

        for (int pass = 0; pass < snapshot.PlayerShotLimit; pass++)
        {
            possibleFutureProjectiles =
                CountPossibleTankerProjectileInterceptions(
                    snapshot, tanker, movementTicks, interceptionTicks,
                    plannedShots, usefulPlayerShots);
            int completePlan =
                Tanker.PlayerHitsToDestroy + existingObstructions +
                possibleFutureProjectiles;
            feasible = completePlan <= snapshot.PlayerShotLimit;
            int boundedPlan = Math.Min(
                completePlan, snapshot.PlayerShotLimit);
            if (boundedPlan <= plannedShots)
                break;
            plannedShots = boundedPlan;
        }

        return new PredictedTankerAttack(
            plannedShots,
            Math.Min(plannedShots, usefulPlayerShots),
            existingObstructions,
            possibleFutureProjectiles,
            feasible);
    }

    private static int CountUsefulTankerShots(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveTanker tanker) =>
        snapshot.PlayerShots.Count(shot =>
            shot.Lane == tanker.Lane &&
            shot.Height > tanker.Height);

    private static int CountPossibleTankerProjectileInterceptions(
        AdaptiveOffensiveSnapshot snapshot,
        AdaptiveOffensiveTanker tanker,
        int movementTicks,
        int interceptionTicks,
        int plannedShots,
        int existingUsefulShots)
    {
        IReadOnlyList<PredictedTankerPlayerShot> playerShots =
            PredictTankerPlayerShots(
                snapshot, tanker, movementTicks, interceptionTicks,
                plannedShots, existingUsefulShots);
        if (playerShots.Count == 0)
            return 0;

        int lastShotHitTick = (int)Math.Ceiling(playerShots
            .Max(shot => shot.TargetHitTick));
        int currentHoldoff = tanker.ShotDelayTicks >= 0
            ? tanker.ShotDelayTicks
            : tanker.FiringEligible
                ? 0
                : snapshot.TankerShotHoldoffTicks;
        IReadOnlyList<int> opportunities =
            snapshot.FutureEnemyFiringOpportunityTicks is
                { Count: > 0 } futureOpportunities
                ? futureOpportunities
                : tanker.FiringEligible
                    ? new[] { 1 }
                    : Array.Empty<int>();
        List<PredictedTankerProjectile> possibleProjectiles = [];
        int possibleInterceptions = 0;

        foreach (int opportunity in opportunities)
        {
            if (opportunity > lastShotHitTick)
                break;

            float tankerHeight =
                tanker.Height + tanker.ClimbSpeed * opportunity;
            if (tanker.State != TankerState.Climbing ||
                tankerHeight <= 0 ||
                tankerHeight > EnemyFiringGovernor.MaximumFiringHeight)
                break;

            if (currentHoldoff > 0)
            {
                currentHoldoff--;
                continue;
            }

            int activeShotCount =
                CountExistingProjectilesAtTick(
                    snapshot, opportunity, playerShots) +
                possibleProjectiles.Count(projectile =>
                    projectile.CreatedHeight +
                    snapshot.EnemyBulletMovementSpeed *
                        (opportunity - projectile.CreatedTick) <=
                    Level.Depth &&
                    !ProjectileIsInterceptedByTick(
                        snapshot, projectile, opportunity, playerShots));
            if (activeShotCount >= snapshot.MaximumActiveEnemyShots)
                continue;

            PredictedTankerProjectile projectile =
                new(tanker.Lane, opportunity, tankerHeight);
            if (!CouldInterfereWithTankerShots(
                    snapshot, projectile, playerShots))
                continue;

            possibleInterceptions++;
            possibleProjectiles.Add(projectile);
            currentHoldoff = snapshot.TankerShotHoldoffTicks;
        }

        return possibleInterceptions;
    }

    private static IReadOnlyList<PredictedTankerPlayerShot>
        PredictTankerPlayerShots(
            AdaptiveOffensiveSnapshot snapshot,
            AdaptiveOffensiveTanker tanker,
            int movementTicks,
            int interceptionTicks,
            int plannedShots,
            int existingUsefulShots)
    {
        List<PredictedTankerPlayerShot> shots = snapshot.PlayerShots
            .Where(shot =>
                shot.Lane == tanker.Lane &&
                shot.Height > tanker.Height)
            .Select(shot => new PredictedTankerPlayerShot(
                tanker.Lane,
                0,
                shot.Height,
                (float)Math.Ceiling(
                    (shot.Height - tanker.Height) /
                    (Shot.MovementSpeed + tanker.ClimbSpeed))))
            .ToList();
        int remainingShots = Math.Max(
            0, plannedShots - existingUsefulShots);
        int reloadWait = snapshot.PlayerShotAvailable
            ? 0
            : snapshot.PlayerShotReloadTicksRemaining;
        if (!snapshot.PlayerShotCapacityAvailable &&
            snapshot.PlayerShots.Count > 0)
        {
            reloadWait = Math.Max(
                reloadWait,
                (int)Math.Ceiling(
                    snapshot.PlayerShots.Min(shot =>
                        Math.Max(0, shot.Height) / Shot.MovementSpeed)));
        }
        int firstShotTick = Math.Max(movementTicks, reloadWait);
        int firstHitTick = Math.Max(interceptionTicks, firstShotTick);
        for (int index = 0; index < remainingShots; index++)
        {
            int issueTick =
                firstShotTick + index * TempestGame.PlayerShotCooldownTicks;
            shots.Add(new PredictedTankerPlayerShot(
                tanker.Lane,
                issueTick,
                Level.Depth - Shot.MovementSpeed,
                firstHitTick + index *
                    TempestGame.PlayerShotCooldownTicks));
        }
        return shots;
    }

    private static int CountExistingProjectilesAtTick(
        AdaptiveOffensiveSnapshot snapshot,
        int tick,
        IReadOnlyList<PredictedTankerPlayerShot> playerShots) =>
        snapshot.EnemyBullets.Count(bullet =>
            bullet.Height + bullet.MovementSpeed * tick <= Level.Depth &&
            !ProjectileIsInterceptedByTick(
                snapshot,
                new PredictedTankerProjectile(
                    bullet.Lane, 0, bullet.Height),
                tick,
                playerShots,
                bullet.MovementSpeed));

    private static bool CouldInterfereWithTankerShots(
        AdaptiveOffensiveSnapshot snapshot,
        PredictedTankerProjectile projectile,
        IReadOnlyList<PredictedTankerPlayerShot> playerShots)
    {
        foreach (PredictedTankerPlayerShot shot in playerShots)
        {
            float? meetingTick = PredictProjectileInterceptionTick(
                projectile, shot,
                snapshot.EnemyBulletMovementSpeed);
            if (meetingTick <= shot.TargetHitTick)
                return true;
        }
        return false;
    }

    private static bool ProjectileIsInterceptedByTick(
        AdaptiveOffensiveSnapshot snapshot,
        PredictedTankerProjectile projectile,
        int tick,
        IReadOnlyList<PredictedTankerPlayerShot> playerShots,
        float? projectileSpeed = null)
    {
        float speed =
            projectileSpeed ?? snapshot.EnemyBulletMovementSpeed;
        return playerShots
            .Where(shot => shot.Lane == projectile.Lane)
            .Any(shot =>
        {
            float? meetingTick = PredictProjectileInterceptionTick(
                projectile, shot, speed);
            return meetingTick is float interception &&
                interception <= tick &&
                interception <= shot.TargetHitTick;
        });
    }

    private static float? PredictProjectileInterceptionTick(
        PredictedTankerProjectile projectile,
        PredictedTankerPlayerShot shot,
        float projectileSpeed)
    {
        float comparisonTick = Math.Max(
            projectile.CreatedTick, shot.InitialTick);
        float projectileHeight = projectile.CreatedHeight +
            projectileSpeed * (comparisonTick - projectile.CreatedTick);
        float shotHeight = shot.InitialHeight -
            Shot.MovementSpeed *
            Math.Max(0, comparisonTick - shot.InitialTick);
        if (comparisonTick > shot.TargetHitTick ||
            projectileHeight > Level.Depth ||
            shotHeight <= projectileHeight)
            return null;

        float meetingTick = comparisonTick +
            (shotHeight - projectileHeight) /
            (Shot.MovementSpeed + projectileSpeed);
        return meetingTick <= shot.TargetHitTick
            ? meetingTick
            : null;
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
