using System.Globalization;
using System.Security;
using System.Text.Json;
using Tempest.Game.Rendering;

namespace Tempest.Game.Debug;

public sealed record PlaybackVideoExportCommand(
	string RecordingPath,
	string? OutputPath,
	string? FfmpegPath);

public static class PlaybackVideoExportCli
{
	public const int SuccessExitCode = 0;
	public const int InvalidCommandExitCode = 2;
	public const int InvalidRecordingExitCode = 3;
	public const int ExportFailureExitCode = 4;
	public const int CanceledExitCode = 130;

	public static bool IsRequested(IReadOnlyList<string> arguments) =>
		arguments.Contains("--export-playback-video", StringComparer.Ordinal) ||
		arguments.Contains("--ffmpeg-path", StringComparer.Ordinal);

	public static int Run(
		IReadOnlyList<string> arguments,
		TextWriter standardOutput,
		TextWriter standardError,
		ApplicationPaths? applicationPaths = null,
		Func<string?, IPlaybackVideoEncoder>? encoderFactory = null,
		PlaybackVideoFrameRendererFactory? frameRendererFactory = null,
		CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(arguments);
		ArgumentNullException.ThrowIfNull(standardOutput);
		ArgumentNullException.ThrowIfNull(standardError);

		if (!TryParse(arguments, out PlaybackVideoExportCommand? command, out string? parseError))
		{
			standardError.WriteLine(
				$"INVALID COMMAND ({InvalidCommandExitCode}): {parseError}");
			return InvalidCommandExitCode;
		}

		ApplicationPaths paths = applicationPaths ?? ApplicationPaths.Current;
		string recordingPath = Path.GetFullPath(
			paths.ResolveGameplayRecordingPath(command!.RecordingPath));
		GameplayRecording recording;
		try
		{
			recording = GameplayRecordingFile.LoadRecording(recordingPath);
		}
		catch (Exception exception) when (IsRecordingLoadFailure(exception))
		{
			standardError.WriteLine(
				$"INVALID RECORDING ({InvalidRecordingExitCode}): {exception.Message}");
			return InvalidRecordingExitCode;
		}

		try
		{
			IPlaybackVideoEncoder encoder =
				(encoderFactory ?? (path => new FfmpegPlaybackVideoEncoder(path)))(
					command.FfmpegPath);
			PlaybackVideoExporter exporter = new(
				recordingPath,
				recording,
				encoder,
				frameRendererFactory ?? (game => new HiddenPlaybackFrameRenderer(game)));
			PlaybackVideoExportResult result = exporter.Export(
				command.OutputPath,
				(current, total) =>
					standardOutput.WriteLine(
						$"Export progress: {current}/{total} frames " +
						$"({current * 100.0 / Math.Max(total, 1):0.##}%)."),
				cancellationToken);

			standardOutput.WriteLine(
				$"Input recording duration: {result.RecordingDuration.TotalSeconds:0.###} seconds.");
			standardOutput.WriteLine($"Frames processed: {result.FramesProcessed}.");
			standardOutput.WriteLine(
				$"Conversion elapsed: {result.ConversionElapsed.TotalSeconds:0.###} seconds.");
			standardOutput.WriteLine(
				$"Effective encoding FPS: {result.EffectiveEncodingFramesPerSecond:0.##}.");
			standardOutput.WriteLine(
				$"Conversion speed: {result.ConversionSpeed:0.##}x real time.");
			standardOutput.WriteLine(
				$"Output file size: {result.OutputFileBytes} bytes.");
			standardOutput.WriteLine($"Output video: {result.OutputPath}");
			return SuccessExitCode;
		}
		catch (OperationCanceledException)
		{
			standardError.WriteLine(
				$"CANCELED ({CanceledExitCode}): Video export was canceled; no completed MP4 was retained.");
			return CanceledExitCode;
		}
		catch (Exception exception) when (IsExportFailure(exception))
		{
			standardError.WriteLine(
				$"EXPORT FAILED ({ExportFailureExitCode}): {exception.Message}");
			return ExportFailureExitCode;
		}
	}

	internal static bool TryParse(
		IReadOnlyList<string> arguments,
		out PlaybackVideoExportCommand? command,
		out string? error)
	{
		command = null;
		error = null;
		int exportIndex = -1;
		int ffmpegIndex = -1;
		for (int index = 0; index < arguments.Count; index++)
		{
			switch (arguments[index])
			{
				case "--export-playback-video":
					if (exportIndex >= 0)
					{
						error = "--export-playback-video may be specified only once.";
						return false;
					}
					exportIndex = index;
					break;
				case "--ffmpeg-path":
					if (ffmpegIndex >= 0)
					{
						error = "--ffmpeg-path may be specified only once.";
						return false;
					}
					ffmpegIndex = index;
					break;
			}
		}

		if (exportIndex != 0)
		{
			error =
				"--export-playback-video <recording> [output.mp4] must be the first option.";
			return false;
		}
		if (arguments.Count < 2 ||
			string.IsNullOrWhiteSpace(arguments[1]) ||
			arguments[1].StartsWith("--", StringComparison.Ordinal))
		{
			error =
				"--export-playback-video requires a recording path.";
			return false;
		}

		string? outputPath = null;
		int optionIndex = 2;
		if (optionIndex < arguments.Count &&
			arguments[optionIndex] != "--ffmpeg-path")
		{
			if (string.IsNullOrWhiteSpace(arguments[optionIndex]) ||
				arguments[optionIndex].StartsWith("--", StringComparison.Ordinal))
			{
				error = $"Unsupported video export option '{arguments[optionIndex]}'.";
				return false;
			}
			outputPath = arguments[optionIndex++];
		}

		string? ffmpegPath = null;
		for (int index = optionIndex; index < arguments.Count; index++)
		{
			if (arguments[index] != "--ffmpeg-path")
			{
				error = $"Unsupported video export option '{arguments[index]}'.";
				return false;
			}
			if (index + 1 >= arguments.Count ||
				string.IsNullOrWhiteSpace(arguments[index + 1]) ||
				arguments[index + 1].StartsWith("--", StringComparison.Ordinal))
			{
				error = "--ffmpeg-path requires a full executable path.";
				return false;
			}
			ffmpegPath = arguments[++index];
			if (!Path.IsPathRooted(ffmpegPath))
			{
				error = "--ffmpeg-path requires a full executable path.";
				return false;
			}
		}

		command = new PlaybackVideoExportCommand(
			arguments[1], outputPath, ffmpegPath);
		return true;
	}

	private static bool IsRecordingLoadFailure(Exception exception) =>
		exception is IOException or InvalidDataException or UnauthorizedAccessException or
			ArgumentException or NotSupportedException or JsonException or SecurityException;

	private static bool IsExportFailure(Exception exception) =>
		exception is IOException or InvalidDataException or UnauthorizedAccessException or
			ArgumentException or NotSupportedException or VideoEncodingException or
			TimeoutException or InvalidOperationException or FileNotFoundException or
			SecurityException or System.ComponentModel.Win32Exception;
}
