namespace Tempest.Game.Debug;

public sealed record GameplayFailureReplayEvent(
    string Classification,
    int DisplayedLevel,
    int GlobalTick,
    int ReplayBoundary,
    string Detail);

public sealed record GameplayFailureReplayMetadata(
    int SchemaVersion,
    int CampaignSeed,
    int StartingDisplayedLevel,
    int StartingLives,
    int TerminalDisplayedLevel,
    string CampaignResultsReference,
    int RecordedDurationTicks,
    string SourceRevision,
    IReadOnlyList<GameplayFailureReplayEvent> Events)
{
    public GameplayFailureReplayEvent? PrimaryEvent { get; init; } =
        Events?.FirstOrDefault();
}
