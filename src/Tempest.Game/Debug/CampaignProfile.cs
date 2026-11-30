using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tempest.Game.Debug;

public sealed record CampaignProfileFinalState(
	int RecordingFrameCount,
	string CompletionReason,
	int DisplayedLevel,
	string LevelState,
	int Score,
	int Lives);

public sealed record CampaignProfileCheckpoint(
	int Level,
	string Phase,
	int RecordingFrame,
	int DisplayedLevel,
	string LevelState,
	int Score,
	int Lives,
	int RemainingOrdinaryIdentities,
	int ReserveOriginalCount,
	int ActiveEggCount,
	int ActiveFlipperCount,
	int ActiveTankerCount,
	int ActiveSpikerCount,
	int ActivePulsarCount,
	int ActiveFuseballCount,
	int UnresolvedTankerCargoCount,
	int SuperZapperChargesRemaining);

public sealed record CampaignProfile(
	int ProfileVersion,
	string RecordingIdentity,
	int RecordingExpectedFrameCount,
	CampaignProfileFinalState BaselineFinalState,
	IReadOnlyList<CampaignProfileCheckpoint> Checkpoints);

public sealed record CampaignProfileMismatch(
	CampaignProfileCheckpoint? Expected,
	GameplayStateSummary? Actual,
	CampaignProfileCheckpoint? LastPassing,
	IReadOnlyList<string> Differences);

public sealed record CampaignProfileComparison(
	bool Passed,
	CampaignProfileMismatch? Mismatch,
	CampaignProfileCheckpoint? LastPassing);

public static class CampaignProfileFile
{
	public const int CurrentProfileVersion = 1;

	private static readonly JsonSerializerOptions ReadOptions = new()
	{
		PropertyNameCaseInsensitive = false,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
	};

	public static CampaignProfile Load(string path)
	{
		ArgumentException.ThrowIfNullOrEmpty(path);
		if (!File.Exists(path))
			throw new FileNotFoundException("Campaign profile not found.", path);

		CampaignProfile profile = JsonSerializer.Deserialize<CampaignProfile>(
			File.ReadAllText(path), ReadOptions) ??
			throw new InvalidDataException("Campaign profile is empty.");

		if (profile.ProfileVersion != CurrentProfileVersion)
			throw new InvalidDataException(
				$"Unsupported campaign profile version {profile.ProfileVersion}; " +
				$"expected {CurrentProfileVersion}.");
		if (string.IsNullOrWhiteSpace(profile.RecordingIdentity))
			throw new InvalidDataException("Campaign profile RecordingIdentity is required.");
		if (profile.Checkpoints is null || profile.Checkpoints.Count == 0)
			throw new InvalidDataException("Campaign profile must contain checkpoints.");

		HashSet<string> identifiers = new(StringComparer.Ordinal);
		int previousFrame = -1;
		foreach (CampaignProfileCheckpoint checkpoint in profile.Checkpoints)
		{
			string identifier = $"{checkpoint.Level}/{checkpoint.Phase}";
			if (!identifiers.Add(identifier))
				throw new InvalidDataException(
					$"Duplicate campaign checkpoint identifier: {identifier}");
			if (checkpoint.RecordingFrame <= previousFrame)
				throw new InvalidDataException(
					"Campaign checkpoints must be in strictly increasing recording-frame order.");
			previousFrame = checkpoint.RecordingFrame;
		}

		return profile;
	}
}
