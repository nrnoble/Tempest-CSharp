using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Systems;

namespace Tempest.Game.Debug;

public sealed record GameplayRecording(
	GameplayStartupConfiguration StartupConfiguration,
	PlayerInputReplay Replay,
	GameplayFailureReplayMetadata? FailureReplayMetadata = null);

public static class GameplayRecordingFile
{
	public const string FormatIdentifier = "tempest-gameplay-input";
	public const int CurrentFormatVersion = 2;
	public const string Level1Scenario = "level1";
	public const string ProductionScenario = "production";

	// Older recordings omitted the then-default cadence, so keep their playback stable.
	private const double LegacyDefaultEnemyFiringOpportunityHz = 27.34375;
	// Existing recordings predate score-based bonus lives; absent metadata preserves replay behavior.
	private const int LegacyBonusLifeInterval = BonusLifeConfiguration.Disabled;

	private static readonly JsonSerializerOptions SerializerOptions = new()
	{
		WriteIndented = true,
		UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
	};

	public static string PrepareOutputPath(string path)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(path);
		string fullPath = Path.GetFullPath(path);
		if (File.Exists(fullPath) || Directory.Exists(fullPath))
			throw new IOException($"The gameplay recording destination already exists: {fullPath}");

		string? directory = Path.GetDirectoryName(fullPath);
		if (directory is null)
			throw new ArgumentException("The gameplay recording path must include a directory.", nameof(path));
		Directory.CreateDirectory(directory);
		if (File.Exists(fullPath) || Directory.Exists(fullPath))
			throw new IOException($"The gameplay recording destination already exists: {fullPath}");

		return fullPath;
	}

	public static void SaveNew(string path, PlayerInputRecorder recording)
		=> SaveNew(path, recording, null);

	public static void SaveNew(
		string path,
		PlayerInputRecorder recording,
		GameplayFailureReplayMetadata? failureReplayMetadata)
	{
		ArgumentNullException.ThrowIfNull(recording);

		string fullPath = PrepareOutputPath(path);
		ValidateFailureReplayMetadata(
			recording, failureReplayMetadata, fullPath);
		RecordingDocumentV2 document = new()
		{
			Format = FormatIdentifier,
			Version = CurrentFormatVersion,
			RandomSeed = recording.RandomSeed,
			StartingScenario = ProductionScenario,
			StartingDisplayedLevel = recording.StartupConfiguration.StartingDisplayedLevel,
			StartingLives = recording.StartupConfiguration.StartingLives,
			RimSpeedMultiplier = recording.StartupConfiguration.RimSpeedMultiplier,
			Level7SpikerSpeedOverride =
				recording.StartupConfiguration.Level7SpikerSpeedOverride,
			Level9SpikerSpeedOverride =
				recording.StartupConfiguration.Level9SpikerSpeedOverride,
			Level7SpikerMatchesTankerSpeed =
				recording.StartupConfiguration.Level7SpikerMatchesTankerSpeed,
			PulsarCycleUpdates =
				recording.StartupConfiguration.StartingDisplayedLevel == 200
					? recording.StartupConfiguration.PulsarCycleUpdates ??
						DebugController.PulsarCycleCandidateBaselineUpdates
					: recording.StartupConfiguration.PulsarCycleUpdates,
			PulsarHazardUpdates =
				recording.StartupConfiguration.StartingDisplayedLevel == 200
					? recording.StartupConfiguration.PulsarHazardUpdates ??
						DebugController.PulsarHazardCandidateBaselineUpdates
					: recording.StartupConfiguration.PulsarHazardUpdates,
			PulsarPulseAudioRate =
				recording.StartupConfiguration.StartingDisplayedLevel == 200
					? recording.StartupConfiguration.PulsarPulseAudioRate
					: recording.StartupConfiguration.PulsarPulseAudioRate != 1.0f
						? recording.StartupConfiguration.PulsarPulseAudioRate
						: null,
			Level14RomEnemyFiring =
				recording.StartupConfiguration.Level14RomEnemyFiring,
			Level14EnemyShotHoldoffRequestedMilliseconds =
				recording.StartupConfiguration.Level14EnemyShotHoldoffRequestedMilliseconds,
			Level14EnemyShotHoldoffUpdates =
				recording.StartupConfiguration.Level14EnemyShotHoldoffUpdates,
			EnemyFiringOpportunityHz =
				recording.StartupConfiguration.EnemyFiringOpportunityHz,
			BonusLifeInterval =
				recording.StartupConfiguration.BonusLifeInterval,
			DurationTicks = recording.DurationTicks,
			FailureReplay = failureReplayMetadata,
			Frames = ToRecordedFrames(recording.Frames)
		};
		byte[] contents = JsonSerializer.SerializeToUtf8Bytes(document, SerializerOptions);
		string temporaryPath = $"{fullPath}.{Guid.NewGuid():N}.tmp";
		bool temporaryFileCreated = false;
		try
		{
			using (FileStream stream = new(temporaryPath, FileMode.CreateNew,
				FileAccess.Write, FileShare.None))
			{
				temporaryFileCreated = true;
				stream.Write(contents);
				stream.Flush(flushToDisk: true);
			}

			File.Move(temporaryPath, fullPath);
			temporaryFileCreated = false;
		}
		catch
		{
			if (temporaryFileCreated)
				File.Delete(temporaryPath);
			throw;
		}
	}

	public static PlayerInputReplay Load(string path)
		=> LoadRecording(path).Replay;

	public static GameplayRecording LoadRecording(string path)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(path);
		string json = File.ReadAllText(path, Encoding.UTF8);
		using JsonDocument envelope = JsonDocument.Parse(json);
		JsonElement root = envelope.RootElement;
		if (root.ValueKind != JsonValueKind.Object ||
			!root.TryGetProperty("Version", out JsonElement versionElement) ||
			!versionElement.TryGetInt32(out int version))
			throw new InvalidDataException("The gameplay recording must declare an integer format version.");

		return version switch
		{
			1 => LoadVersion1(json),
			CurrentFormatVersion => LoadVersion2(json),
			_ => throw new InvalidDataException(
				$"Unsupported gameplay recording version {version}; supported versions are 1 and {CurrentFormatVersion}.")
		};
	}

	private static GameplayRecording LoadVersion1(string json)
	{
		RecordingDocumentV1 document = JsonSerializer.Deserialize<RecordingDocumentV1>(
			json, SerializerOptions) ??
			throw new JsonException("The gameplay recording file is empty.");
		ValidateCommonFields(document.Format, document.Version, document.RandomSeed,
			document.DurationTicks, document.Frames);
		if (document.StartingScenario != Level1Scenario)
			throw new InvalidDataException(
				$"Unsupported version-1 gameplay recording starting scenario '{document.StartingScenario}'.");

		GameplayStartupConfiguration startup = new(1, Player.DefaultStartingLives, 1.0,
			document.RandomSeed,
			enemyFiringOpportunityHz: LegacyDefaultEnemyFiringOpportunityHz,
			bonusLifeInterval: LegacyBonusLifeInterval);
		PlayerInputFrame[] frames = ParseFrames(document.Frames, document.DurationTicks);
		return new GameplayRecording(startup, new PlayerInputReplay(document.RandomSeed,
			document.DurationTicks, frames, startup.ResolveStartingConfiguration()));
	}

	private static GameplayRecording LoadVersion2(string json)
	{
		RecordingDocumentV2 document = JsonSerializer.Deserialize<RecordingDocumentV2>(
			json, SerializerOptions) ??
			throw new JsonException("The gameplay recording file is empty.");
		ValidateCommonFields(document.Format, document.Version, document.RandomSeed,
			document.DurationTicks, document.Frames);
		if (document.StartingScenario != ProductionScenario)
			throw new InvalidDataException(
				$"Unsupported version-2 gameplay recording starting scenario '{document.StartingScenario}'.");
		if (!DebugController.IsSupportedPulsarDiagnosticLevel(document.StartingDisplayedLevel) &&
			(document.PulsarCycleUpdates is not null ||
			 document.PulsarHazardUpdates is not null ||
			 document.PulsarPulseAudioRate is not null))
			throw new InvalidDataException(
				"Pulsar diagnostic metadata is invalid outside production Levels 17-99 or Level 200.");
		if (document.StartingDisplayedLevel != 14 &&
			(document.Level14RomEnemyFiring ||
			 document.Level14EnemyShotHoldoffRequestedMilliseconds is not null ||
			 document.Level14EnemyShotHoldoffUpdates is not null))
			throw new InvalidDataException(
				"Level 14 ROM enemy-firing diagnostic metadata is invalid outside direct Level 14 startup.");

		GameplayStartupConfiguration startup;
		try
		{
			startup = new GameplayStartupConfiguration(document.StartingDisplayedLevel,
				document.StartingLives, document.RimSpeedMultiplier, document.RandomSeed,
				document.Level7SpikerSpeedOverride,
				document.Level7SpikerMatchesTankerSpeed,
				document.Level9SpikerSpeedOverride,
				document.PulsarCycleUpdates,
				document.PulsarHazardUpdates,
				document.PulsarPulseAudioRate ?? 1.0f,
				document.Level14RomEnemyFiring,
				document.Level14EnemyShotHoldoffRequestedMilliseconds,
				document.Level14EnemyShotHoldoffUpdates,
				document.EnemyFiringOpportunityHz ??
					LegacyDefaultEnemyFiringOpportunityHz,
				document.BonusLifeInterval ?? LegacyBonusLifeInterval);
		}
		catch (ArgumentException exception)
		{
			throw new InvalidDataException(
				$"The version-2 gameplay recording has invalid startup metadata: {exception.Message}",
				exception);
		}

		PlayerInputFrame[] frames = ParseFrames(document.Frames, document.DurationTicks);
		PlayerInputRecorder validationRecorder = new(startup);
		ValidateFailureReplayMetadata(
			validationRecorder, document.FailureReplay, "(loaded recording)",
			document.DurationTicks);
		return new GameplayRecording(
			startup,
			new PlayerInputReplay(document.RandomSeed, document.DurationTicks, frames,
				startup.ResolveStartingConfiguration()),
			document.FailureReplay);
	}

	private static void ValidateCommonFields(
		string? format, int version, int randomSeed, int durationTicks,
		RecordedFrame?[]? frames)
	{
		if (format != FormatIdentifier)
			throw new InvalidDataException($"Unsupported gameplay recording format '{format}'.");
		if (randomSeed < 0)
			throw new InvalidDataException("The gameplay recording random seed must be non-negative.");
		if (durationTicks < 0)
			throw new InvalidDataException("The gameplay recording duration cannot be negative.");
		if (frames is null || frames.Length != durationTicks)
			throw new InvalidDataException(
				"The gameplay recording duration must equal its exact input frame count.");
		if (version is not 1 and not CurrentFormatVersion)
			throw new InvalidDataException($"Unsupported gameplay recording version {version}.");
	}

	private static void ValidateFailureReplayMetadata(
		PlayerInputRecorder recording,
		GameplayFailureReplayMetadata? metadata,
		string recordingPath,
		int? recordedDurationTicks = null)
	{
		if (metadata is null)
			return;
		int durationTicks = recordedDurationTicks ?? recording.DurationTicks;
		if (metadata.SchemaVersion != 1)
			throw new InvalidDataException(
				$"The failure replay metadata in '{recordingPath}' has unsupported schema version {metadata.SchemaVersion}.");
		if (metadata.CampaignSeed != recording.RandomSeed ||
			metadata.StartingDisplayedLevel !=
				recording.StartupConfiguration.StartingDisplayedLevel ||
			metadata.StartingLives != recording.StartupConfiguration.StartingLives)
			throw new InvalidDataException(
				"The failure replay campaign identity does not match the recording startup.");
		if (metadata.RecordedDurationTicks != durationTicks)
			throw new InvalidDataException(
				"The failure replay duration does not match the recording duration.");
		if (metadata.TerminalDisplayedLevel <
			metadata.StartingDisplayedLevel ||
			metadata.TerminalDisplayedLevel >
				VisibleAdaptivePlayerController.TerminalLevel)
			throw new InvalidDataException(
				"The failure replay terminal campaign boundary is invalid.");
		if (string.IsNullOrWhiteSpace(metadata.CampaignResultsReference))
			throw new InvalidDataException(
				"The failure replay must reference its campaign results.");
		if (metadata.Events is null || metadata.Events.Count == 0)
			throw new InvalidDataException(
				"The failure replay must identify at least one recorded event.");
		foreach (GameplayFailureReplayEvent replayEvent in metadata.Events)
		{
			if (string.IsNullOrWhiteSpace(replayEvent.Classification) ||
				replayEvent.GlobalTick < 0 ||
				replayEvent.ReplayBoundary < 0 ||
				replayEvent.ReplayBoundary > durationTicks)
				throw new InvalidDataException(
					"The failure replay contains invalid event metadata.");
		}
	}

	private static PlayerInputFrame[] ParseFrames(
		RecordedFrame?[]? recordedFrames, int durationTicks)
	{
		if (recordedFrames is null || recordedFrames.Length != durationTicks)
			throw new InvalidDataException(
				"The gameplay recording duration must equal its exact input frame count.");

		PlayerInputFrame[] frames = new PlayerInputFrame[recordedFrames.Length];
		for (int index = 0; index < recordedFrames.Length; index++)
		{
			RecordedFrame? frame = recordedFrames[index];
			if (frame is null || frame.Input is null)
				throw new InvalidDataException($"Gameplay recording frame {index} is incomplete.");
			if (frame.SimulationTick != index)
				throw new InvalidDataException(
					$"Gameplay recording frames must be ordered and contiguous; expected tick {index}.");
			if (!float.IsFinite(frame.Input.MouseDeltaX) ||
				!float.IsFinite(frame.Input.ControllerAxis))
				throw new InvalidDataException(
					$"Gameplay recording frame {index} contains a non-finite input value.");

			frames[index] = new PlayerInputFrame(index,
				new PlayerInput(frame.Input.Fire, frame.Input.MouseDeltaX, frame.Input.Left,
					frame.Input.Right, frame.Input.ZapPressed, frame.Input.ControllerAxis),
				frame.RestartPressed);
		}

		return frames;
	}

	private static RecordedFrame[] ToRecordedFrames(
		IReadOnlyList<PlayerInputFrame> frames) =>
		frames.Select(frame => new RecordedFrame
		{
			SimulationTick = frame.SimulationTick,
			RestartPressed = frame.RestartPressed,
			Input = new RecordedInput
			{
				Fire = frame.Input.Fire,
				MouseDeltaX = frame.Input.MouseDeltaX,
				Left = frame.Input.Left,
				Right = frame.Input.Right,
				ZapPressed = frame.Input.ZapPressed,
				ControllerAxis = frame.Input.ControllerAxis
			}
		}).ToArray();

	private sealed class RecordingDocumentV1
	{
		public required string? Format { get; init; }
		public required int Version { get; init; }
		public required int RandomSeed { get; init; }
		public required string? StartingScenario { get; init; }
		public required int DurationTicks { get; init; }
		public required RecordedFrame?[]? Frames { get; init; }
	}

	private sealed class RecordingDocumentV2
	{
		public required string? Format { get; init; }
		public required int Version { get; init; }
		public required int RandomSeed { get; init; }
		public required string? StartingScenario { get; init; }
		public required int StartingDisplayedLevel { get; init; }
		public required int StartingLives { get; init; }
		public required double RimSpeedMultiplier { get; init; }
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public float? Level7SpikerSpeedOverride { get; init; }
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
		public bool Level7SpikerMatchesTankerSpeed { get; init; }
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public float? Level9SpikerSpeedOverride { get; init; }
		// DEVELOPMENT ONLY: exact fixed-step values for Level 200; absent on production recordings.
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public int? PulsarCycleUpdates { get; init; }
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public int? PulsarHazardUpdates { get; init; }
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public float? PulsarPulseAudioRate { get; init; }
		// DEVELOPMENT ONLY: Level 14 ROM-shaped Tanker firing diagnostic metadata.
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
		public bool Level14RomEnemyFiring { get; init; }
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public float? Level14EnemyShotHoldoffRequestedMilliseconds { get; init; }
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public int? Level14EnemyShotHoldoffUpdates { get; init; }
		// DEVELOPMENT ONLY: candidate firing-opportunity cadence override.
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public double? EnemyFiringOpportunityHz { get; init; }
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public int? BonusLifeInterval { get; init; }
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public GameplayFailureReplayMetadata? FailureReplay { get; init; }
		public required int DurationTicks { get; init; }
		public required RecordedFrame?[]? Frames { get; init; }
	}

	private sealed class RecordedFrame
	{
		public required int SimulationTick { get; init; }
		public required bool RestartPressed { get; init; }
		public required RecordedInput? Input { get; init; }
	}

	private sealed class RecordedInput
	{
		public required bool Fire { get; init; }
		public required float MouseDeltaX { get; init; }
		public required bool Left { get; init; }
		public required bool Right { get; init; }
		public required bool ZapPressed { get; init; }
		public required float ControllerAxis { get; init; }
	}
}
