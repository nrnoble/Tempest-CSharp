namespace Tempest.Game.Leaderboard;

public enum LeaderboardScreenPhase
{
    Hidden,
    EnteringInitials,
    Display
}

public readonly record struct LeaderboardScreenModel(
    LeaderboardScreenPhase Phase,
    ArcadeLeaderboard Leaderboard,
    int? HighlightedRank,
    int CursorIndex,
    string Initials,
    int EnteredScore);
