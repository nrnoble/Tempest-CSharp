namespace Tempest.Game.Systems;

public enum ScoreAwardSource
{
    OrdinaryGameplay,
    StartingLevelCompletionBonus
}

public sealed class ScoreSystem
{
    // The limit applies only to diagnostic construction; normal point addition remains unchanged.
    public const int MaximumInitialScore = 999_999;
    private readonly Action<int>? awardBonusLives;
    private long awardedThresholdCount;

    public ScoreSystem(
        int initialScore = 0,
        int bonusLifeInterval = BonusLifeConfiguration.DefaultInterval,
        Action<int>? awardBonusLives = null)
    {
        if (initialScore is < 0 or > MaximumInitialScore)
            throw new ArgumentOutOfRangeException(
                nameof(initialScore),
                $"The initial score must be between 0 and {MaximumInitialScore}.");
        BonusLifeConfiguration.Validate(bonusLifeInterval);

        Score = initialScore;
        BonusLifeInterval = bonusLifeInterval;
        this.awardBonusLives = awardBonusLives;
        awardedThresholdCount = bonusLifeInterval == BonusLifeConfiguration.Disabled
            ? 0
            : initialScore / bonusLifeInterval;
    }

    public int Score { get; private set; }
    public int BonusLifeInterval { get; }

    public void Add(
        int points,
        ScoreAwardSource source = ScoreAwardSource.OrdinaryGameplay)
    {
        if (source is not ScoreAwardSource.OrdinaryGameplay and
            not ScoreAwardSource.StartingLevelCompletionBonus)
            throw new ArgumentOutOfRangeException(nameof(source));

        long accumulatedScore = (long)Score + points;
        Score += points;

        if (source == ScoreAwardSource.StartingLevelCompletionBonus)
        {
            if (BonusLifeInterval != BonusLifeConfiguration.Disabled &&
                accumulatedScore > 0)
            {
                awardedThresholdCount = accumulatedScore / BonusLifeInterval;
            }
            return;
        }

        if (BonusLifeInterval == BonusLifeConfiguration.Disabled ||
            accumulatedScore <= 0)
            return;

        long thresholdCount = accumulatedScore / BonusLifeInterval;
        if (thresholdCount <= awardedThresholdCount)
            return;

        int awards = checked((int)(thresholdCount - awardedThresholdCount));
        awardedThresholdCount = thresholdCount;
        awardBonusLives?.Invoke(awards);
    }

    public void Reset()
    {
        Score = 0;
        awardedThresholdCount = 0;
    }

    public static int CalculateLevelBonus(int board, int color)
    {
        var level = board + color * 16;
        return level * 3000 + level * color * 500 + color * 2000 + (level > 3 ? level * 4100 : 0);
    }
}
