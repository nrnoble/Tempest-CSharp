namespace Tempest.Game.Debug;

public static class CampaignProfileComparisonEngine
{
	public static CampaignProfileComparison Match(
		CampaignProfile profile,
		IEnumerable<(int Frame, GameplayStateSummary Summary)> actualCheckpoints)
	{
		ArgumentNullException.ThrowIfNull(profile);
		ArgumentNullException.ThrowIfNull(actualCheckpoints);

		Dictionary<int, GameplayStateSummary> actualByFrame =
			actualCheckpoints.ToDictionary(item => item.Frame, item => item.Summary);

		CampaignProfileCheckpoint? lastPassing = null;
		foreach (CampaignProfileCheckpoint expected in profile.Checkpoints)
		{
			if (!actualByFrame.TryGetValue(expected.RecordingFrame, out GameplayStateSummary? actual))
			{
				return new CampaignProfileComparison(
					false,
					new CampaignProfileMismatch(
						expected,
						null,
						lastPassing,
						[$"recordingFrame = missing (expected {expected.RecordingFrame})"]),
					lastPassing);
			}

			IReadOnlyList<string> differences = Differences(expected, actual);
			if (differences.Count != 0)
			{
				return new CampaignProfileComparison(
					false,
					new CampaignProfileMismatch(expected, actual, lastPassing, differences),
					lastPassing);
			}
			lastPassing = expected;
		}

		return new CampaignProfileComparison(true, null, lastPassing);
	}

	public static IReadOnlyList<string> Differences(
		CampaignProfileCheckpoint expected,
		GameplayStateSummary actual)
	{
		List<string> differences = [];
		Add(differences, "displayedLevel", expected.DisplayedLevel, actual.CurrentDisplayedLevel);
		Add(differences, "levelState", expected.LevelState, actual.LevelState.ToString());
		Add(differences, "recordingFrame", expected.RecordingFrame, actual.Boundary);
		Add(differences, "score", expected.Score, actual.Score);
		Add(differences, "lives", expected.Lives, actual.RemainingLives);
		Add(differences, "remainingOrdinaryIdentities",
			expected.RemainingOrdinaryIdentities, actual.RemainingOrdinaryIdentities);
		Add(differences, "reserveOriginalCount",
			expected.ReserveOriginalCount, actual.ReserveOriginalCount);
		Add(differences, "activeEggCount", expected.ActiveEggCount, actual.ActiveEggCount);
		Add(differences, "activeFlipperCount", expected.ActiveFlipperCount, actual.ActiveFlipperCount);
		Add(differences, "activeTankerCount", expected.ActiveTankerCount, actual.ActiveTankerCount);
		Add(differences, "activeSpikerCount", expected.ActiveSpikerCount, actual.ActiveSpikerCount);
		Add(differences, "activePulsarCount", expected.ActivePulsarCount, actual.ActivePulsarCount);
		Add(differences, "activeFuseballCount", expected.ActiveFuseballCount, actual.ActiveFuseballCount);
		Add(differences, "unresolvedTankerCargoCount",
			expected.UnresolvedTankerCargoCount, actual.UnresolvedTankerCargoCount);
		Add(differences, "superZapperChargesRemaining",
			expected.SuperZapperChargesRemaining, actual.SuperZapperChargesRemaining);
		return differences;
	}

	private static void Add(
		ICollection<string> differences,
		string name,
		int expected,
		int actual)
	{
		if (expected != actual)
			differences.Add($"{name} = {actual} (expected {expected})");
	}

	private static void Add(
		ICollection<string> differences,
		string name,
		string expected,
		string actual)
	{
		if (!string.Equals(expected, actual, StringComparison.Ordinal))
			differences.Add($"{name} = {actual} (expected {expected})");
	}
}
