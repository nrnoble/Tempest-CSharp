using Tempest.Game.Gameplay;

namespace Tempest.Game.Debug;

internal enum EnemyActorTelemetryEventKind
{
    Fired,
    FiringOpportunityIneligible,
    EligibleFiringDecision,
    FiringRandomCheckRejected,
    ProjectileAllocationRejected,
    LifetimeEnded
}

internal enum EnemyLifetimeTerminationReason
{
    DestroyedByPlayerShot,
    DestroyedBySuperZapper,
    ReachedRim,
    PlayerDeathReconstructionInterrupted,
    NaturalCargoRelease,
    ReturnedToReserve,
    LevelCompleted,
    ScenarioTimedOut,
    GameOver,
    Unknown
}

internal sealed record EnemyActorTelemetryEvent(
    int SimulationUpdate,
    EnemyActorTelemetryEventKind Kind,
    Enemy Actor,
    EnemyBullet? Projectile,
    EnemyLifetimeTerminationReason? TerminationReason,
    double FiringCadenceHz);
