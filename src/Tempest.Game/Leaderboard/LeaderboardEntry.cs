namespace Tempest.Game.Leaderboard;

public readonly record struct LeaderboardEntry
{
    public const int MaximumScore = 999_999;
    public const int InitialsLength = 3;

    public LeaderboardEntry(int score, string initials)
    {
        if (score is < 0 or > MaximumScore)
            throw new ArgumentOutOfRangeException(
                nameof(score),
                $"A leaderboard score must be between 0 and {MaximumScore}.");
        if (!AreInitialsValid(initials))
            throw new ArgumentException(
                "Leaderboard initials must contain exactly three uppercase A-Z characters or spaces.",
                nameof(initials));

        Score = score;
        Initials = initials;
    }

    public int Score { get; }
    public string Initials { get; }

    public static bool AreInitialsValid(string? initials) =>
        initials is { Length: InitialsLength } &&
        initials.All(character => character is ' ' or (>= 'A' and <= 'Z'));
}
