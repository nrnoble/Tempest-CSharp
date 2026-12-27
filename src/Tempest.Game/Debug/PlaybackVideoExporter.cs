using System.Diagnostics;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;

namespace Tempest.Game.Debug;

public sealed record PlaybackVideoExportResult(
	int FramesProcessed,
	TimeSpan RecordingDuration,
	TimeSpan ConversionElapsed,
	double EffectiveEncodingFramesPerSecond,
	double ConversionSpeed,
	long OutputFileBytes,
	string OutputPath,
	GameplayStateSummary FinalState);

public interface IPlaybackVideoFrameRenderer : IDisposable
{
	int Width { get; }
	int Height { get; }
	byte[] CaptureFrame();
}

public delegate IPlaybackVideoFrameRenderer PlaybackVideoFrameRendererFactory(
	TempestGame game);

public sealed class PlaybackVideoExporter
{
	public const int FramesPerSecond = 60;
	public const int OutputWidth = DisplayConfiguration.PortraitViewportWidth;
	public const int OutputHeight = DisplayConfiguration.PortraitViewportHeight;
	private static readonly int RgbFrameSize = OutputWidth * OutputHeight * 3;

	private readonly GameplayRecording recording;
	private readonly string recordingPath;
	private readonly IPlaybackVideoEncoder encoder;
	private readonly PlaybackVideoFrameRendererFactory frameRendererFactory;

	public PlaybackVideoExporter(
		string recordingPath,
		GameplayRecording recording,
		IPlaybackVideoEncoder encoder,
		PlaybackVideoFrameRendererFactory frameRendererFactory)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(recordingPath);
		this.recordingPath = Path.GetFullPath(recordingPath);
		this.recording = recording ?? throw new ArgumentNullException(nameof(recording));
		this.encoder = encoder ?? throw new ArgumentNullException(nameof(encoder));
		this.frameRendererFactory = frameRendererFactory ??
			throw new ArgumentNullException(nameof(frameRendererFactory));
	}

	public PlaybackVideoExportResult Export(
		string? outputPath,
		Action<int, int>? progress = null,
		CancellationToken cancellationToken = default)
	{
		if (outputPath is not null)
			ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);
		using PlaybackVideoOutputReservation outputReservation =
			ReserveOutputPath(outputPath);
		string fullOutputPath = outputReservation.OutputPath;
		if (recording.Replay.DurationTicks <= 0)
			throw new ArgumentException(
				"The gameplay recording must contain at least one simulation tick.",
				nameof(outputPath));
		encoder.Validate(cancellationToken);
		GameplayPlaybackSession session = GameplayPlaybackSession.FromRecording(
			recording, SilentAudioEvents.Instance);
		Stopwatch stopwatch = Stopwatch.StartNew();

		using IPlaybackVideoFrameRenderer renderer = frameRendererFactory(session.Game);
		if (renderer.Width != OutputWidth || renderer.Height != OutputHeight)
		{
			throw new InvalidOperationException(
				$"The playback frame renderer returned {renderer.Width}x{renderer.Height}; expected {OutputWidth}x{OutputHeight}.");
		}
		using IPlaybackVideoEncodingSession encoding = encoder.Start(
			fullOutputPath,
			new PlaybackVideoEncodingOptions(
				OutputWidth, OutputHeight, FramesPerSecond));
		bool completed = false;
		try
		{
			int progressInterval = Math.Max(
				1,
				(recording.Replay.DurationTicks + 19) / 20);
			int nextProgressFrame = progressInterval;
			while (session.StepForward())
			{
				cancellationToken.ThrowIfCancellationRequested();
				byte[] frame = renderer.CaptureFrame();
				if (frame.Length != RgbFrameSize)
				{
					throw new InvalidOperationException(
						$"The playback frame renderer returned {frame.Length} bytes; expected {RgbFrameSize} bytes of RGB24.");
				}
				encoding.WriteFrame(frame, cancellationToken);
				if (session.CurrentBoundary >= nextProgressFrame)
				{
					progress?.Invoke(
						session.CurrentBoundary,
						session.RecordingDurationTicks);
					nextProgressFrame += progressInterval;
				}
			}

			outputReservation.ReleaseForFinalization();
			encoding.Complete(cancellationToken);
			completed = true;
		}
		finally
		{
			if (!completed)
				encoding.Abort();
		}

		stopwatch.Stop();
		FileInfo output = new(fullOutputPath);
		if (!output.Exists || output.Length <= 0)
		{
			if (output.Exists)
				File.Delete(fullOutputPath);
			throw new VideoEncodingException(
				$"FFmpeg completed without producing a non-empty video: {fullOutputPath}");
		}

		TimeSpan duration = TimeSpan.FromSeconds(
			session.RecordingDurationTicks / (double)FramesPerSecond);
		double effectiveFps = stopwatch.Elapsed.TotalSeconds > 0
			? session.CurrentBoundary / stopwatch.Elapsed.TotalSeconds
			: 0;
		double conversionSpeed = stopwatch.Elapsed.TotalSeconds > 0
			? duration.TotalSeconds / stopwatch.Elapsed.TotalSeconds
			: 0;
		return new PlaybackVideoExportResult(
			session.CurrentBoundary,
			duration,
			stopwatch.Elapsed,
			effectiveFps,
			conversionSpeed,
			output.Length,
			fullOutputPath,
			session.GetStateSummary());
	}

	private PlaybackVideoOutputReservation ReserveOutputPath(string? outputPath)
	{
		bool automatic = outputPath is null;
		string requestedPath = outputPath ?? Path.ChangeExtension(recordingPath, ".mp4");
		string fullOutputPath = ValidateOutputPath(requestedPath);
		string? directory = Path.GetDirectoryName(fullOutputPath)!;
		Directory.CreateDirectory(directory);
		string fileName = Path.GetFileNameWithoutExtension(fullOutputPath);
		string extension = Path.GetExtension(fullOutputPath);

		for (int sequence = 1; ; sequence++)
		{
			string candidatePath = sequence == 1
				? fullOutputPath
				: Path.Combine(directory,
					FormattableString.Invariant($"{fileName}-{sequence}{extension}"));
			try
			{
				return new PlaybackVideoOutputReservation(candidatePath);
			}
			catch (IOException) when (
				automatic &&
				(File.Exists(candidatePath) || Directory.Exists(candidatePath)))
			{
			}
			catch (IOException exception) when (!automatic)
			{
				throw new IOException(
					$"The video output destination is unavailable: {candidatePath}",
					exception);
			}
		}
	}

	private string ValidateOutputPath(string outputPath)
	{
		string fullOutputPath = Path.GetFullPath(outputPath);
		if (string.Equals(
			Path.TrimEndingDirectorySeparator(fullOutputPath),
			Path.TrimEndingDirectorySeparator(recordingPath),
			StringComparison.OrdinalIgnoreCase))
			throw new ArgumentException(
				"The video output path must differ from the input recording path.",
				nameof(outputPath));
		string? directory = Path.GetDirectoryName(fullOutputPath);
		if (directory is null)
			throw new ArgumentException(
				"The video output path must include a containing directory.",
				nameof(outputPath));
		if (!string.Equals(Path.GetExtension(fullOutputPath), ".mp4",
			StringComparison.OrdinalIgnoreCase))
			throw new ArgumentException(
				"The video output path must have an .mp4 extension.",
				nameof(outputPath));
		return fullOutputPath;
	}

	private sealed class PlaybackVideoOutputReservation : IDisposable
	{
		private FileStream? stream;

		public PlaybackVideoOutputReservation(string outputPath)
		{
			OutputPath = Path.GetFullPath(outputPath);
			stream = new FileStream(
				OutputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
		}

		public string OutputPath { get; }

		public void ReleaseForFinalization()
		{
			FileStream reservation = stream ??
				throw new InvalidOperationException(
					"The video output reservation was already released.");
			stream = null;
			try
			{
				reservation.Dispose();
				File.Delete(OutputPath);
			}
			catch (Exception exception) when (
				exception is IOException or UnauthorizedAccessException or
					System.Security.SecurityException)
			{
				try
				{
					reservation.Dispose();
				}
				finally
				{
					stream = File.Open(
						OutputPath, FileMode.Open, FileAccess.Write, FileShare.None);
				}
				throw;
			}
		}

		public void Dispose()
		{
			FileStream? reservation = stream;
			stream = null;
			if (reservation is null)
				return;
			reservation.Dispose();
			File.Delete(OutputPath);
		}
	}
}
