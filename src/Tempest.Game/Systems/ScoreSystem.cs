namespace Tempest.Game.Systems;

public sealed class ScoreSystem
{
    // The limit applies only to diagnostic construction; normal point addition remains unchanged.
    public const int MaximumInitialScore = 999_999;

    public ScoreSystem(int initialScore = 0)
    {
        if (initialScore is < 0 or > MaximumInitialScore)
            throw new ArgumentOutOfRangeException(
                nameof(initialScore),
                $"The initial score must be between 0 and {MaximumInitialScore}.");

        Score = initialScore;
    }

    public int Score { get; private set; }
    public void Add(int points) => Score += points;
    public void Reset() => Score = 0;

    public static int CalculateLevelBonus(int board, int color)
    {
        var level = board + color * 16;
        return level * 3000 + level * color * 500 + color * 2000 + (level > 3 ? level * 4100 : 0);
    }
}
