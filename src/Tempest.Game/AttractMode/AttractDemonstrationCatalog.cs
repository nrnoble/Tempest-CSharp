using System.Security.Cryptography;
using System.Text;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Systems;

namespace Tempest.Game.AttractMode;

public sealed record AttractRecordingManifestEntry(
	string FileName,
	int ExpectedStartingLevel,
	int ExpectedStartingLives,
	string AcceptedSha256,
	int InformationalRandomSeed,
	int InformationalDurationTicks);

public sealed record AttractRecordingContentWarning(
	string FileName,
	string AcceptedSha256,
	string ActualSha256,
	int AcceptedRandomSeed,
	int ActualRandomSeed,
	int AcceptedDurationTicks,
	int ActualDurationTicks)
{
	public string Message =>
		$"Required attract recording '{FileName}' differs from the accepted baseline " +
		$"(accepted SHA-256 {AcceptedSha256}, actual SHA-256 {ActualSha256}; " +
		$"accepted seed/duration {AcceptedRandomSeed}/{AcceptedDurationTicks}, " +
		$"actual seed/duration {ActualRandomSeed}/{ActualDurationTicks}). " +
		"Functional playback validation continues.";
}

public sealed record AttractDemonstrationDefinition(
	string RecordingPath,
	int ExpectedStartingLevel,
	GameplayRecording Recording);

public sealed record RequiredAttractAssets(
	IReadOnlyList<AttractDemonstrationDefinition> Demonstrations,
	IReadOnlyList<AttractRecordingContentWarning> ContentWarnings);

public interface IAttractDemonstration
{
	TempestGame Game { get; }
	bool IsComplete { get; }
	int StartingLevel { get; }
	void Step();
}

public sealed class RecordedAttractDemonstration : IAttractDemonstration
{
	private readonly GameplayPlaybackSession session;

	public RecordedAttractDemonstration(
		AttractDemonstrationDefinition definition,
		IAudioEvents? audioEvents = null)
	{
		ArgumentNullException.ThrowIfNull(definition);
		session = new GameplayPlaybackSession(
			definition.Recording.StartupConfiguration,
			definition.Recording.Replay,
			audioEvents);
	}

	public TempestGame Game => session.Game;
	public bool IsComplete => session.IsRecordingComplete;
	public int StartingLevel => session.StartupConfiguration.StartingDisplayedLevel;

	public void Step() => session.StepForward();
}

public static class AttractDemonstrationCatalog
{
	private static readonly (string FileName, int StartingLevel)[] AcceptedDemonstrationOrder =
	[
		("level-7-1.json", 7),
		("level-1-1.json", 1),
		("level-2-1.json", 2),
		("level-5-1.json", 5)
	];

	private static readonly AttractRecordingManifestEntry[] AcceptedRecordingManifest =
	[
		new("level-7-1.json", 7, 5,
			"1AEECF2EC2EF084544E6B92C2DB69B48BA3DAC3D2519AD26596318193319714E",
			992_046_536, 2_147),
		new("level-1-1.json", 1, Player.DefaultStartingLives,
			"BE1B10F2462605DFFD3F1DF5BF9F87D0F75B7C52A9FFD0229CA265EA0B5DDC8F",
			1_182_223_117, 1_006),
		new("level-2-1.json", 2, Player.DefaultStartingLives,
			"2DD7620EC214B99E2F19E6175D97761D21D40C93EC73596BEDEAE043284E02CD",
			1_961_915_735, 1_117),
		new("level-5-1.json", 5, Player.DefaultStartingLives,
			"44B03F4E20EF38A51EB177B8A37B506824CC830871AAB8C12BDA29120FD84546",
			335_675_790, 2_334)
	];

	public static IReadOnlyList<AttractRecordingManifestEntry> RecordingManifest { get; } =
		Array.AsReadOnly(AcceptedRecordingManifest);

	public static RequiredAttractAssets LoadRequired(string directory) =>
		LoadRequired(directory, AcceptedRecordingManifest);

	internal static RequiredAttractAssets LoadRequired(
		string directory,
		IReadOnlyList<AttractRecordingManifestEntry> manifest)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(directory);
		ArgumentNullException.ThrowIfNull(manifest);
		ValidateManifestOrder(manifest);
		string fullDirectory = Path.GetFullPath(directory);
		if (!Directory.Exists(fullDirectory))
			throw new DirectoryNotFoundException(
				$"The required attract asset directory does not exist: {fullDirectory}");

		List<AttractDemonstrationDefinition> demonstrations = [];
		List<AttractRecordingContentWarning> warnings = [];
		foreach (AttractRecordingManifestEntry manifestEntry in manifest)
		{
			string path = Path.Combine(fullDirectory, manifestEntry.FileName);
			if (!File.Exists(path))
				throw new FileNotFoundException(
					$"Required attract recording is missing: {manifestEntry.FileName}", path);

			GameplayRecording recording;
			try
			{
				recording = GameplayRecordingFile.LoadRecording(path);
			}
			catch (Exception exception) when (
				exception is IOException or UnauthorizedAccessException or
				System.Text.Json.JsonException or InvalidDataException or ArgumentException)
			{
				throw new InvalidDataException(
					$"Required attract recording '{manifestEntry.FileName}' is invalid: " +
					$"{exception.Message}",
					exception);
			}

			int actualLevel = recording.StartupConfiguration.StartingDisplayedLevel;
			if (actualLevel != manifestEntry.ExpectedStartingLevel)
				throw new InvalidDataException(
					$"Required attract recording '{manifestEntry.FileName}' starts at " +
					$"Level {actualLevel}; expected Level {manifestEntry.ExpectedStartingLevel}.");
			if (recording.StartupConfiguration.StartingLives !=
				manifestEntry.ExpectedStartingLives)
				throw new InvalidDataException(
					$"Required attract recording '{manifestEntry.FileName}' starts with " +
					$"{recording.StartupConfiguration.StartingLives} lives; expected " +
					$"{manifestEntry.ExpectedStartingLives}.");
			ValidateOrdinaryProductionConfiguration(manifestEntry.FileName,
				recording.StartupConfiguration);
			if (recording.Replay.DurationTicks <= 0)
				throw new InvalidDataException(
					$"Required attract recording '{manifestEntry.FileName}' has an invalid " +
					"or impossible playback duration.");
			if (!ReferenceEquals(
					recording.Replay.StartingConfiguration,
					recording.StartupConfiguration.ResolveStartingConfiguration()))
				throw new InvalidDataException(
					$"Required attract recording '{manifestEntry.FileName}' has incompatible " +
					"playback metadata.");

			try
			{
				_ = new RecordedAttractDemonstration(
					new AttractDemonstrationDefinition(
						path, manifestEntry.ExpectedStartingLevel, recording));
			}
			catch (Exception exception) when (
				exception is ArgumentException or InvalidOperationException)
			{
				throw new InvalidDataException(
					$"Required attract recording '{manifestEntry.FileName}' could not " +
					$"initialize playback: {exception.Message}", exception);
			}

			string actualSha256 = ComputeNormalizedSha256(path);
			if (!StringComparer.Ordinal.Equals(
				manifestEntry.AcceptedSha256, actualSha256))
			{
				warnings.Add(new AttractRecordingContentWarning(
					manifestEntry.FileName,
					manifestEntry.AcceptedSha256,
					actualSha256,
					manifestEntry.InformationalRandomSeed,
					recording.StartupConfiguration.RandomSeed,
					manifestEntry.InformationalDurationTicks,
					recording.Replay.DurationTicks));
			}

			demonstrations.Add(new AttractDemonstrationDefinition(
				path, manifestEntry.ExpectedStartingLevel, recording));
		}

		return new RequiredAttractAssets(
			demonstrations.AsReadOnly(),
			warnings.AsReadOnly());
	}

	private static void ValidateManifestOrder(
		IReadOnlyList<AttractRecordingManifestEntry> manifest)
	{
		bool matchesOrder =
			manifest.Count == AcceptedDemonstrationOrder.Length &&
			manifest.Select((entry, index) =>
				(entry.FileName, entry.ExpectedStartingLevel))
				.SequenceEqual(AcceptedDemonstrationOrder);
		if (!matchesOrder)
			throw new InvalidDataException(
				"The required attract demonstration order must be Levels 7, 1, 2, 5.");
	}

	private static void ValidateOrdinaryProductionConfiguration(
		string fileName,
		GameplayStartupConfiguration startup)
	{
		// Accepted demonstrations were recorded before bonus lives were introduced.
		bool isCompatible =
			startup.RimSpeedMultiplier == 1.0 &&
			startup.EnemyFiringOpportunityHz == 20.0 &&
			startup.BonusLifeInterval == BonusLifeConfiguration.Disabled &&
			startup.Level7SpikerSpeedOverride is null &&
			!startup.Level7SpikerMatchesTankerSpeed &&
			startup.Level9SpikerSpeedOverride is null &&
			startup.PulsarCycleUpdates is null &&
			startup.PulsarHazardUpdates is null &&
			startup.PulsarPulseAudioRate == 1.0f &&
			!startup.Level14RomEnemyFiring &&
			startup.Level14EnemyShotHoldoffRequestedMilliseconds is null &&
			startup.Level14EnemyShotHoldoffUpdates is null;
		if (!isCompatible)
			throw new InvalidDataException(
				$"Required attract recording '{fileName}' has incompatible gameplay " +
				"startup configuration.");
	}

	private static string ComputeNormalizedSha256(string path)
	{
		// Git normalizes these JSON assets to LF; normalize line endings so accepted
		// fingerprints remain stable across CRLF and LF checkouts.
		string normalized = File.ReadAllText(path, Encoding.UTF8)
			.Replace("\r\n", "\n", StringComparison.Ordinal)
			.Replace('\r', '\n');
		byte[] bytes = Encoding.UTF8.GetBytes(normalized);
		return Convert.ToHexString(SHA256.HashData(bytes));
	}
}
