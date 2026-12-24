using Tempest.Game.Systems;

namespace Tempest.Game.Debug;

public enum PlayerDeathCauseKind
{
    EnemyProjectile,
    RimFlipper,
    Fuseball,
    Pulsar,
    Spike,
    OtherProductionCollision,
    Unknown
}

public sealed record PlayerDeathCauseDiagnostic(
    long Sequence,
    int SimulationUpdate,
    int DisplayedLevel,
    PlayerDeathCauseKind Cause,
    string? ResponsibleActorKind,
    string? ResponsibleActorIdentity,
    int ResponsibleLane,
    float ResponsibleDepth,
    string? Detail = null,
    string? ProjectileIdentity = null,
    string? ProjectileSourceKind = null,
    string? ProjectileSourceIdentity = null);

public sealed record PlayerShotProjectileInterceptionDiagnostic(
    int SimulationUpdate,
    int Lane,
    float PlayerShotDepth,
    float EnemyProjectileDepth,
    string? ProjectileSourceKind,
    string? ProjectileSourceIdentity);

public sealed record AdaptivePlayerThreatDiagnostic(
    string Kind,
    string Identity,
    int Lane,
    float Depth,
    string? State,
    bool FiringEligible);

public sealed record AdaptivePlayerControllerDecision(
    int GlobalTick,
    int LevelRelativeTick,
    int DisplayedLevel,
    int BlasterLane,
    float BlasterLanePosition,
    float BlasterDepth,
    int Score,
    int Lives,
    int SuperZapperCharges,
    bool PlayerShotAvailable,
    bool PlayerShotCapacityAvailable,
    int PlayerShotReloadTicksRemaining,
    int PlayerShotLimit,
    IReadOnlyList<AdaptiveOffensivePlayerShot> ActivePlayerShots,
    AdaptiveOffensiveTargetKind? SelectedTargetKind,
    AdaptiveOffensiveManeuver? ActiveManeuver,
    PlayerInput IntendedInput,
    PlayerInput ActualInput,
    IReadOnlyList<AdaptivePlayerThreatDiagnostic> RelevantThreats,
    IReadOnlyList<PlayerShotProjectileInterceptionDiagnostic>
        PlayerShotProjectileInterceptions);

public sealed record AdaptiveTankerAttackObservation(
    bool AttemptObserved,
    bool ActiveAtDeath,
    int? FirstAttemptTick,
    int? LastAttemptTick,
    int FireCommandTicks,
    int CapacityConstrainedTicks,
    int ReloadConstrainedTicks,
    int EnemyProjectilesPresentDuringAttackTicks,
    int TankerProjectilesPresentDuringAttackTicks,
    int MaximumEnemyProjectilesInTankerLane,
    int PlayerShotInterceptionTicks,
    int PlayerShotInterceptions,
    int? LastPlannedShots,
    int? LastCommittedShots,
    float? MinimumObservedTargetHeight,
    float? MaximumObservedTargetHeight,
    int DistinctObservedTargetHeights);

public sealed record AdaptivePlayerDeathEvent(
    int GlobalTick,
    int LevelRelativeTick,
    int DisplayedLevel,
    PlayerDeathCauseDiagnostic ProductionCause,
    int BlasterLane,
    float BlasterLanePosition,
    float BlasterDepth,
    int Score,
    int LivesBefore,
    int? LivesAfter,
    int SuperZapperCharges,
    int ActivePlayerShotCount,
    bool PlayerShotCapacityAvailable,
    int PlayerShotReloadTicksRemaining,
    int PlayerShotLimit,
    AdaptiveOffensiveTargetKind? SelectedTargetKind,
    AdaptiveOffensiveManeuver? ActiveManeuver,
    PlayerInput IntendedInput,
    PlayerInput ActualInput,
    AdaptiveTankerAttackObservation TankerAttack,
    IReadOnlyList<AdaptivePlayerControllerDecision> PrecedingDecisions,
    IReadOnlyList<AdaptivePlayerThreatDiagnostic> ImmediateThreats);
