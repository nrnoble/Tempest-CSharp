using Tempest.Game.Debug;
using Tempest.Game.Systems;

namespace Tempest.Game.AttractMode;

public sealed record AttractDemonstrationDefinition(
	string RecordingPath,
	int ExpectedStartingLevel,
	GameplayRecording Recording);

public sealed record RequiredAttractAssets(
	IReadOnlyList<AttractDemonstrationDefinition> Demonstrations,
	string TitlePath);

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
	public const string TitleFileName = "AttractMode-Title.png";

	private static readonly (string FileName, int StartingLevel)[] RequiredDemonstrations =
	[
		("level-7-1.json", 7),
		("level-1-1.json", 1),
		("level-2-1.json", 2),
		("level-5-1.json", 5)
	];

	public static RequiredAttractAssets LoadRequired(string directory)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(directory);
		string fullDirectory = Path.GetFullPath(directory);
		if (!Directory.Exists(fullDirectory))
			throw new DirectoryNotFoundException(
				$"The required attract asset directory does not exist: {fullDirectory}");

		List<AttractDemonstrationDefinition> demonstrations = [];
		foreach ((string fileName, int expectedLevel) in RequiredDemonstrations)
		{
			string path = Path.Combine(fullDirectory, fileName);
			if (!File.Exists(path))
				throw new FileNotFoundException(
					$"Required attract recording is missing: {fileName}", path);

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
					$"Required attract recording '{fileName}' is invalid: {exception.Message}",
					exception);
			}

			int actualLevel = recording.StartupConfiguration.StartingDisplayedLevel;
			if (actualLevel != expectedLevel)
				throw new InvalidDataException(
					$"Required attract recording '{fileName}' starts at Level {actualLevel}; " +
					$"expected Level {expectedLevel}.");
			if (!ReferenceEquals(
					recording.Replay.StartingConfiguration,
					recording.StartupConfiguration.ResolveStartingConfiguration()))
				throw new InvalidDataException(
					$"Required attract recording '{fileName}' has incompatible playback metadata.");

			demonstrations.Add(new AttractDemonstrationDefinition(
				path, expectedLevel, recording));
		}

		string titlePath = Path.Combine(fullDirectory, TitleFileName);
		if (!File.Exists(titlePath))
			throw new FileNotFoundException(
				$"Required attract title image is missing: {TitleFileName}", titlePath);
		if (new FileInfo(titlePath).Length == 0)
			throw new InvalidDataException(
				$"Required attract title image is empty: {TitleFileName}");

		return new RequiredAttractAssets(demonstrations.AsReadOnly(), titlePath);
	}
}
