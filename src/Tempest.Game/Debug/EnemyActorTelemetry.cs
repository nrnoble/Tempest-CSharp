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
    double FiringCadenceHz)
{
    public int DisplayedLevel { get; init; }
    public string? ActorState { get; init; }
    public int ActorLane { get; init; }
    public float ActorHeight { get; init; }
    public int? ProjectileLane { get; init; }
    public float? ProjectileHeight { get; init; }
}
