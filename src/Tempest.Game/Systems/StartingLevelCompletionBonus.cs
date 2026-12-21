namespace Tempest.Game.Systems;

public sealed class StartingLevelCompletionBonus
{
	public StartingLevelCompletionBonus(int startingLevel, int points)
	{
		ArgumentOutOfRangeException.ThrowIfLessThan(startingLevel, 1);
		ArgumentOutOfRangeException.ThrowIfNegative(points);
		StartingLevel = startingLevel;
		Points = points;
	}

	public int StartingLevel { get; }
	public int Points { get; }
	public bool IsAwarded { get; private set; }
	public bool IsExpired { get; private set; }
	public bool IsPending => !IsAwarded && !IsExpired;

	internal bool AwardIfApplicable(int completedLevel, ScoreSystem score)
	{
		ArgumentNullException.ThrowIfNull(score);
		if (!IsPending || completedLevel != StartingLevel)
			return false;

		IsAwarded = true;
		score.Add(Points, ScoreAwardSource.StartingLevelCompletionBonus);
		return true;
	}

	internal void Expire() => IsExpired = true;
}
