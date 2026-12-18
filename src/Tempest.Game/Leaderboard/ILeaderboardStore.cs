namespace Tempest.Game.Leaderboard;

public readonly record struct LeaderboardLoadResult(
    ArcadeLeaderboard Leaderboard,
    string? Warning);

public interface ILeaderboardStore
{
    LeaderboardLoadResult Load();
    void Save(ArcadeLeaderboard leaderboard);
}
