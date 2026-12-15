using System.Text.Json;
using Tempest.Game.Debug;
using Tempest.Game.Levels;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class CampaignProfileTests
{
	[Fact]
	public void ProfileLoadsAndRecognizesAcceptedVersion()
	{
		CampaignProfile profile = CampaignProfileFile.Load(ProfilePath());

		Assert.Equal(CampaignProfileFile.CurrentProfileVersion, profile.ProfileVersion);
		Assert.Equal("TEMP/GameplayRecordings/lvl1-16.json", profile.RecordingIdentity);
		Assert.Equal(35350, profile.RecordingExpectedFrameCount);
		Assert.Equal(32, profile.Checkpoints.Count);
	}

	[Theory]
	[InlineData("{")]
	[InlineData("""{"profileVersion":99,"recordingIdentity":"x","recordingExpectedFrameCount":1,"baselineFinalState":{},"checkpoints":[]}""")]
	public void ProfileRejectsMalformedOrUnsupportedJson(string json)
	{
		string directory = Path.Combine(Path.GetTempPath(), $"tempest-profile-test-{Guid.NewGuid():N}");
		Directory.CreateDirectory(directory);
		string path = Path.Combine(directory, "profile.json");
		try
		{
			File.WriteAllText(path, json);
			Assert.ThrowsAny<Exception>(() => CampaignProfileFile.Load(path));
		}
		finally
		{
			Directory.Delete(directory, recursive: true);
		}
	}

	[Fact]
	public void DifferentFieldReportsFirstCheckpointAndLastPassing()
	{
		CampaignProfile profile = CampaignProfileFile.Load(ProfilePath());
		GameplayRecording recording = GameplayRecordingFile.LoadRecording(RecordingPath());
		List<(int Frame, GameplayStateSummary Summary)> actual = [];
		foreach (CampaignProfileCheckpoint checkpoint in profile.Checkpoints.Take(3))
		{
			GameplayPlaybackSession session = new(
				recording.StartupConfiguration, recording.Replay, SilentAudioEvents.Instance);
			session.RunToBoundary(checkpoint.RecordingFrame);
			actual.Add((checkpoint.RecordingFrame, session.GetStateSummary()));
		}

		CampaignProfileCheckpoint[] alignedCheckpoints = profile.Checkpoints
			.Take(3)
			.Select((checkpoint, index) =>
				AlignCheckpointToSummary(checkpoint, actual[index].Summary))
			.ToArray();
		CampaignProfileCheckpoint differing =
			alignedCheckpoints[2] with { Score = alignedCheckpoints[2].Score + 1 };
		CampaignProfile profileCandidate = profile with
		{
			Checkpoints = profile.Checkpoints
				.Select((checkpoint, index) =>
					index < alignedCheckpoints.Length
						? index == 2 ? differing : alignedCheckpoints[index]
						: checkpoint)
				.ToArray()
		};

		CampaignProfileComparison result =
			CampaignProfileComparisonEngine.Match(
				profileCandidate,
				actual);

		Assert.False(result.Passed);
		Assert.NotNull(result.Mismatch);
		Assert.Equal(2, result.Mismatch.Expected?.Level);
		Assert.Contains(result.Mismatch.Differences,
			difference => difference.StartsWith("score =", StringComparison.Ordinal));
		Assert.NotNull(result.LastPassing);
		Assert.Equal(1, result.LastPassing.Level);
		Assert.Equal("ExitZoom", result.LastPassing.Phase);
	}

	private static CampaignProfileCheckpoint AlignCheckpointToSummary(
		CampaignProfileCheckpoint checkpoint,
		GameplayStateSummary summary) =>
		checkpoint with
		{
			DisplayedLevel = summary.CurrentDisplayedLevel,
			LevelState = summary.LevelState.ToString(),
			RecordingFrame = summary.Boundary,
			Score = summary.Score,
			Lives = summary.RemainingLives,
			RemainingOrdinaryIdentities = summary.RemainingOrdinaryIdentities,
			ReserveOriginalCount = summary.ReserveOriginalCount,
			ActiveEggCount = summary.ActiveEggCount,
			ActiveFlipperCount = summary.ActiveFlipperCount,
			ActiveTankerCount = summary.ActiveTankerCount,
			ActiveSpikerCount = summary.ActiveSpikerCount,
			ActivePulsarCount = summary.ActivePulsarCount,
			ActiveFuseballCount = summary.ActiveFuseballCount,
			UnresolvedTankerCargoCount = summary.UnresolvedTankerCargoCount,
			SuperZapperChargesRemaining = summary.SuperZapperChargesRemaining
		};

	[Fact]
	public void AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry()
	{
		CampaignProfile profile = CampaignProfileFile.Load(ProfilePath());
		byte[] profileBefore = File.ReadAllBytes(ProfilePath());
		GameplayRecording recording = GameplayRecordingFile.LoadRecording(RecordingPath());
		GameplayPlaybackSession session = new(
			recording.StartupConfiguration, recording.Replay, SilentAudioEvents.Instance);

		Dictionary<int, GameplayStateSummary> actual = new();
		int previousLevel = session.GetStateSummary().CurrentDisplayedLevel;
		LevelState previousState = session.GetStateSummary().LevelState;
		Capture(actual, session.GetStateSummary(), profile);

		while (session.StepForward())
		{
			GameplayStateSummary summary = session.GetStateSummary();
			if (summary.CurrentDisplayedLevel is >= 1 and <= 16)
			{
				if (summary.LevelState == LevelState.Playing &&
					(previousLevel != summary.CurrentDisplayedLevel ||
					 previousState != LevelState.Playing))
					actual[summary.Boundary] = summary;
				if (summary.LevelState == LevelState.ExitZoom &&
					(previousLevel != summary.CurrentDisplayedLevel ||
					 previousState != LevelState.ExitZoom))
					actual[summary.Boundary] = summary;
			}
			previousLevel = summary.CurrentDisplayedLevel;
			previousState = summary.LevelState;
		}

		CampaignProfileComparison comparison =
			CampaignProfileComparisonEngine.Match(profile,
				actual.Select(item => (item.Key, item.Value)));
		Assert.True(comparison.Passed,
			FormatMismatch(comparison.Mismatch));

		GameplayStateSummary finalState = session.GetStateSummary();
		Assert.Equal(profile.BaselineFinalState.RecordingFrameCount, finalState.Boundary);
		Assert.Equal(profile.BaselineFinalState.RecordingFrameCount,
			finalState.RecordingDurationTicks);
		Assert.True(finalState.IsRecordingComplete);
		Assert.Equal("RecordingCompleted",
			profile.BaselineFinalState.CompletionReason);
		Assert.Equal(profile.BaselineFinalState.DisplayedLevel,
			finalState.CurrentDisplayedLevel);
		Assert.Equal(profile.BaselineFinalState.LevelState,
			finalState.LevelState.ToString());
		Assert.Equal(profile.BaselineFinalState.Score, finalState.Score);
		Assert.Equal(profile.BaselineFinalState.Lives, finalState.RemainingLives);
		Assert.Equal(profileBefore, File.ReadAllBytes(ProfilePath()));
	}

	private static void Capture(
		IDictionary<int, GameplayStateSummary> actual,
		GameplayStateSummary summary,
		CampaignProfile profile)
	{
		CampaignProfileCheckpoint? initial = profile.Checkpoints.FirstOrDefault(
			checkpoint => checkpoint.RecordingFrame == 0);
		if (initial is not null &&
			summary.CurrentDisplayedLevel == initial.DisplayedLevel &&
			summary.LevelState.ToString() == initial.LevelState)
			actual[0] = summary;
	}

	private static string FormatMismatch(CampaignProfileMismatch? mismatch)
	{
		if (mismatch?.Expected is null)
			return "Campaign profile mismatch.";

		string lastPassing = mismatch.LastPassing is null
			? "none"
			: $"Level {mismatch.LastPassing.Level} / {mismatch.LastPassing.Phase}";
		return
			"Campaign profile mismatch\n" +
			$"First failing checkpoint:\nLevel {mismatch.Expected.Level} / {mismatch.Expected.Phase}\n" +
			"Differences:\n" + string.Join("\n", mismatch.Differences) + "\n" +
			$"Last passing checkpoint: {lastPassing}";
	}

	private static string ProfilePath()
	{
		DirectoryInfo? directory = new(AppContext.BaseDirectory);
		while (directory is not null)
		{
			string path = Path.Combine(directory.FullName,
				"tests", "Tempest.Game.Tests", "TestData", "lvl1-16-profile.json");
			if (File.Exists(path))
				return path;
			directory = directory.Parent;
		}
		throw new FileNotFoundException("Campaign profile test data was not found.");
	}

	private static string RecordingPath()
	{
		DirectoryInfo? directory = new(AppContext.BaseDirectory);
		while (directory is not null)
		{
			string path = Path.Combine(directory.FullName,
				"TEMP", "GameplayRecordings", "lvl1-16.json");
			if (File.Exists(path))
				return path;
			directory = directory.Parent;
		}
		throw new FileNotFoundException("Accepted campaign recording was not found.");
	}
}
