using System.Text;
using Tempest.Game.Debug;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class PlaybackVideoExportTests
{
	[Fact]
	public void PortraitFramePackerCropsCenteredPixelsAndFlipsBottomUpRows()
	{
		byte[] fullFrame =
		[
			10, 10, 10, 11, 11, 11, 12, 12, 12, 13, 13, 13,
			20, 20, 20, 21, 21, 21, 22, 22, 22, 23, 23, 23,
			30, 30, 30, 31, 31, 31, 32, 32, 32, 33, 33, 33
		];

		byte[] cropped = PortraitFramePacker.CropRgb24(
			fullFrame, 4, 3, 1, 2, sourceIsBottomUp: true);

		Assert.Equal(
			[31, 31, 31, 32, 32, 32,
			 21, 21, 21, 22, 22, 22,
			 11, 11, 11, 12, 12, 12],
			cropped);
	}

	[Fact]
	public void ExporterStepsOncePerFrameAndPreservesTheDeterministicFinalState()
	{
		WithPaths((recordingPath, outputPath) =>
		{
			GameplayStartupConfiguration startup = new(5, 10, 1.25, 9127);
			PlayerInputFrame[] frames =
			[
				new(0, new PlayerInput(true, 0, false, true)),
				new(2, new PlayerInput(false, 0.5f, true, false)),
				new(4, default, RestartPressed: true)
			];
			GameplayRecording recording = CreateRecording(startup, 6, frames);
			File.WriteAllText(recordingPath, "{}");
			FakeEncoder encoder = new(outputPath);
			FakeFrameRenderer renderer = new();
			PlaybackVideoExporter exporter = new(
				recordingPath, recording, encoder, _ => renderer);

			PlaybackVideoExportResult result = exporter.Export(outputPath);

			GameplayPlaybackSession expected = new(
				startup, new PlayerInputReplay(
					startup.RandomSeed, 6, frames, startup.ResolveStartingConfiguration()),
				SilentAudioEvents.Instance);
			while (expected.StepForward()) { }
			Assert.Equal(6, result.FramesProcessed);
			Assert.Equal(6, renderer.CaptureCount);
			Assert.Equal(6, encoder.Session?.FrameCount);
			Assert.Equal(PlaybackVideoExporter.OutputWidth, renderer.Width);
			Assert.Equal(PlaybackVideoExporter.OutputHeight, renderer.Height);
			Assert.Equal(expected.GetStateSummary().Boundary, result.FinalState.Boundary);
			Assert.Equal(expected.GetStateSummary().Score, result.FinalState.Score);
			Assert.Equal(expected.GetStateSummary().PlayerLane, result.FinalState.PlayerLane);
			Assert.Equal(expected.GetStateSummary().PlayerLanePosition,
				result.FinalState.PlayerLanePosition);
			Assert.Equal(expected.GetStateSummary().Flippers, result.FinalState.Flippers);
			Assert.Equal(TimeSpan.FromSeconds(0.1), result.RecordingDuration);
			Assert.Equal(new FileInfo(outputPath).Length, result.OutputFileBytes);
		});
	}

	[Fact]
	public void InvalidRecordingIsRejectedBeforeEncoderOrRendererInitialization()
	{
		WithPaths((recordingPath, outputPath) =>
		{
			File.WriteAllText(recordingPath, """{"Version":99}""");
			bool encoderCreated = false;
			bool rendererCreated = false;
			using StringWriter output = new();
			using StringWriter error = new();

			int exitCode = PlaybackVideoExportCli.Run(
				["--export-playback-video", recordingPath, outputPath],
				output, error,
				encoderFactory: _ =>
				{
					encoderCreated = true;
					return new FakeEncoder(outputPath);
				},
				frameRendererFactory: _ =>
				{
					rendererCreated = true;
					return new FakeFrameRenderer();
				});

			Assert.Equal(PlaybackVideoExportCli.InvalidRecordingExitCode, exitCode);
			Assert.Contains("INVALID RECORDING", error.ToString());
			Assert.False(encoderCreated);
			Assert.False(rendererCreated);
		});
	}

	[Fact]
	public void ExportCommandRejectsInteractiveOptionsAndMissingArguments()
	{
		Assert.False(PlaybackVideoExportCli.TryParse(
			["--export-playback-video"], out _, out string? missing));
		Assert.Contains("recording path", missing);
		Assert.False(PlaybackVideoExportCli.TryParse(
			["--export-playback-video", "input.json", "output.mp4", "--speed", "2"],
			out _, out string? unsupported));
		Assert.Contains("Unsupported video export option", unsupported);
		Assert.False(PlaybackVideoExportCli.TryParse(
			["--export-playback-video", "input.json", "output.mp4",
			 "--ffmpeg-path", "ffmpeg.exe"], out _, out _));
		Assert.True(PlaybackVideoExportCli.TryParse(
			["--export-playback-video", "input.json"], out PlaybackVideoExportCommand? automatic,
			out _));
		Assert.Null(automatic!.OutputPath);
		Assert.True(PlaybackVideoExportCli.TryParse(
			["--export-playback-video", "input.json", "output.mp4"],
			out PlaybackVideoExportCommand? explicitOutput, out _));
		Assert.Equal("output.mp4", explicitOutput!.OutputPath);
		Assert.True(PlaybackVideoExportCli.TryParse(
			["--export-playback-video", "input.json",
			 "--ffmpeg-path", Path.GetFullPath("ffmpeg.exe")],
			out PlaybackVideoExportCommand? automaticWithFfmpeg, out _));
		Assert.Null(automaticWithFfmpeg!.OutputPath);
	}

	[Fact]
	public void DefaultOutputUsesTheRecordingDirectoryNameAndCapitalization()
	{
		WithPaths((recordingPath, _) =>
		{
			string directory = Path.GetDirectoryName(recordingPath)!;
			recordingPath = Path.Combine(directory, "Levels 1-16 Recording.JSON");
			SaveRecording(recordingPath, 1);
			string relativeRecordingPath = Path.GetRelativePath(
				Environment.CurrentDirectory, recordingPath);
			FakeEncoder encoder = new(null);
			PlaybackVideoExporter exporter = new(
				relativeRecordingPath,
				CreateRecording(new GameplayStartupConfiguration(1, 3, 1, 1981), 1),
				encoder,
				_ => new FakeFrameRenderer());

			PlaybackVideoExportResult result = exporter.Export(null);

			string expected = Path.Combine(directory, "Levels 1-16 Recording.mp4");
			Assert.Equal(expected, result.OutputPath);
			Assert.True(File.Exists(expected));
		}, extension: ".mp4");
	}

	[Fact]
	public void DefaultOutputUsesFirstAvailableNumberedName()
	{
		WithPaths((recordingPath, _) =>
		{
			SaveRecording(recordingPath, 1);
			string baseOutput = Path.ChangeExtension(recordingPath, ".mp4");
			File.WriteAllText(baseOutput, "preserved");

			PlaybackVideoExportResult result = ExportAutomatically(recordingPath);

			string expected = Path.Combine(
				Path.GetDirectoryName(recordingPath)!,
				"recording-2.mp4");
			Assert.Equal(expected, result.OutputPath);
			Assert.Equal("preserved", File.ReadAllText(baseOutput));
			Assert.True(File.Exists(expected));
		});
	}

	[Fact]
	public void DefaultOutputContinuesNumberingAfterMultipleExistingFiles()
	{
		WithPaths((recordingPath, _) =>
		{
			SaveRecording(recordingPath, 1);
			string directory = Path.GetDirectoryName(recordingPath)!;
			File.WriteAllText(Path.Combine(directory, "recording.mp4"), "base");
			File.WriteAllText(Path.Combine(directory, "recording-2.mp4"), "two");
			File.WriteAllText(Path.Combine(directory, "recording-3.mp4"), "three");

			PlaybackVideoExportResult result = ExportAutomatically(recordingPath);

			Assert.Equal(
				Path.Combine(directory, "recording-4.mp4"),
				result.OutputPath);
		});
	}

	[Fact]
	public void DefaultOutputFillsNumberingGaps()
	{
		WithPaths((recordingPath, _) =>
		{
			SaveRecording(recordingPath, 1);
			string directory = Path.GetDirectoryName(recordingPath)!;
			File.WriteAllText(Path.Combine(directory, "recording.mp4"), "base");
			File.WriteAllText(Path.Combine(directory, "recording-3.mp4"), "three");

			PlaybackVideoExportResult result = ExportAutomatically(recordingPath);

			Assert.Equal(
				Path.Combine(directory, "recording-2.mp4"),
				result.OutputPath);
		});
	}

	[Fact]
	public void EncoderFailureAbortsTheSessionAndDoesNotLeaveACompletedOutput()
	{
		WithPaths((recordingPath, outputPath) =>
		{
			GameplayRecording recording = CreateRecording(
				new GameplayStartupConfiguration(1, 3, 1, 1981), 2);
			File.WriteAllText(recordingPath, "{}");
			FakeEncoder encoder = new(outputPath)
			{
				WriteException = new VideoEncodingException("simulated encoder failure")
			};

			VideoEncodingException exception = Assert.Throws<VideoEncodingException>(() =>
				new PlaybackVideoExporter(
					recordingPath, recording, encoder, _ => new FakeFrameRenderer())
					.Export(outputPath));

			Assert.Contains("simulated encoder failure", exception.Message);
			Assert.True(encoder.Session?.WasAborted);
			Assert.False(File.Exists(outputPath));
			Assert.Equal([recordingPath], Directory.GetFiles(
				Path.GetDirectoryName(recordingPath)!));
		});
	}

	[Fact]
	public void CancellationAbortsAndRemovesTheIncompleteOutput()
	{
		WithPaths((recordingPath, outputPath) =>
		{
			GameplayRecording recording = CreateRecording(
				new GameplayStartupConfiguration(1, 3, 1, 1981), 3);
			File.WriteAllText(recordingPath, "{}");
			using CancellationTokenSource cancellation = new();
			FakeEncoder encoder = new(outputPath)
			{
				CancelAfterFrame = 2,
				Cancellation = cancellation
			};

			Assert.Throws<OperationCanceledException>(() =>
				new PlaybackVideoExporter(
					recordingPath, recording, encoder, _ => new FakeFrameRenderer())
					.Export(outputPath, cancellationToken: cancellation.Token));

			Assert.True(encoder.Session?.WasAborted);
			Assert.False(File.Exists(outputPath));
			Assert.Equal([recordingPath], Directory.GetFiles(
				Path.GetDirectoryName(recordingPath)!));
		});
	}

	[Fact]
	public void ExistingOutputAndInputAliasAreRejectedWithoutOverwrite()
	{
		WithPaths((recordingPath, outputPath) =>
		{
			GameplayRecording recording = CreateRecording(
				new GameplayStartupConfiguration(1, 3, 1, 1981), 1);
			File.WriteAllText(recordingPath, "original");
			PlaybackVideoExporter exporter = new(
				recordingPath, recording, new FakeEncoder(outputPath),
				_ => new FakeFrameRenderer());

			Assert.Throws<ArgumentException>(() => exporter.Export(recordingPath));
			Assert.Equal("original", File.ReadAllText(recordingPath));

			File.WriteAllText(outputPath, "preserved");
			Assert.Throws<IOException>(() => exporter.Export(outputPath));
			Assert.Equal("preserved", File.ReadAllText(outputPath));
		});
	}

	[Fact]
	public void InvalidInputAndOutputPathsAreRejectedBeforeEncoding()
	{
		WithPaths((recordingPath, outputPath) =>
		{
			using StringWriter output = new();
			using StringWriter error = new();
			bool encoderCreated = false;

			int exitCode = PlaybackVideoExportCli.Run(
				["--export-playback-video", recordingPath],
				output, error,
				encoderFactory: _ =>
				{
					encoderCreated = true;
					return new FakeEncoder(null);
				});

			Assert.Equal(PlaybackVideoExportCli.InvalidRecordingExitCode, exitCode);
			Assert.False(encoderCreated);

			SaveRecording(recordingPath, 1);
			PlaybackVideoExporter exporter = new(
				recordingPath,
				CreateRecording(new GameplayStartupConfiguration(1, 3, 1, 1981), 1),
				new FakeEncoder(outputPath),
				_ => new FakeFrameRenderer());
			string invalidOutput = Path.ChangeExtension(outputPath, ".txt");
			Assert.Throws<ArgumentException>(() => exporter.Export(invalidOutput));
			Assert.False(File.Exists(invalidOutput));
		});
	}

	[Fact]
	public async Task ConcurrentAutomaticExportsUseDifferentNonConflictingPaths()
	{
		string directory = Path.Combine(
			Path.GetTempPath(), $"tempest-video-export-race-{Guid.NewGuid():N}");
		Directory.CreateDirectory(directory);
		try
		{
			string recordingPath = Path.Combine(directory, "recording.json");
			SaveRecording(recordingPath, 1);
			GameplayRecording recording =
				GameplayRecordingFile.LoadRecording(recordingPath);
			using ManualResetEventSlim firstFrame = new();
			using ManualResetEventSlim releaseFirst = new();
			FakeEncoder firstEncoder = new(null)
			{
				OnWriteFrame = () =>
				{
					firstFrame.Set();
					Assert.True(releaseFirst.Wait(TimeSpan.FromSeconds(10)));
				}
			};
			PlaybackVideoExporter firstExporter = new(
				recordingPath, recording, firstEncoder, _ => new FakeFrameRenderer());

			Task<PlaybackVideoExportResult> first =
				Task.Run(() => firstExporter.Export(null));
			Assert.True(firstFrame.Wait(TimeSpan.FromSeconds(10)));

			PlaybackVideoExportResult second;
			PlaybackVideoExportResult firstResult;
			try
			{
				PlaybackVideoExporter secondExporter = new(
					recordingPath, recording, new FakeEncoder(null),
					_ => new FakeFrameRenderer());
				second = secondExporter.Export(null);
			}
			finally
			{
				releaseFirst.Set();
			}
			firstResult = await first.WaitAsync(TimeSpan.FromSeconds(10));

			Assert.Equal(Path.Combine(directory, "recording.mp4"), firstResult.OutputPath);
			Assert.Equal(Path.Combine(directory, "recording-2.mp4"), second.OutputPath);
			Assert.True(new FileInfo(firstResult.OutputPath).Length > 0);
			Assert.True(new FileInfo(second.OutputPath).Length > 0);
		}
		finally
		{
			Directory.Delete(directory, recursive: true);
		}
	}

	[Fact]
	public void CliExportUsesSilentPlaybackBeforeAnyAudioDeviceInitialization()
	{
		WithPaths((recordingPath, outputPath) =>
		{
			SaveRecording(recordingPath, 1);
			using StringWriter output = new();
			using StringWriter error = new();
			Assert.False(Raylib_cs.Raylib.IsAudioDeviceReady());

			int exitCode = PlaybackVideoExportCli.Run(
				["--export-playback-video", recordingPath, outputPath],
				output,
				error,
				encoderFactory: _ => new FakeEncoder(outputPath),
				frameRendererFactory: _ => new FakeFrameRenderer());

			Assert.Equal(PlaybackVideoExportCli.SuccessExitCode, exitCode);
			Assert.False(Raylib_cs.Raylib.IsAudioDeviceReady());
			Assert.Empty(error.ToString());
		});
	}

	[Fact]
	public void RealFfmpegExportCreatesCompletedPortraitMp4WhenAvailable()
	{
		string ffmpegPath;
		try
		{
			ffmpegPath = FfmpegPlaybackVideoEncoder.ResolveExecutable();
		}
		catch (FileNotFoundException)
		{
			return;
		}

		WithPaths((recordingPath, outputPath) =>
		{
			SaveRecording(recordingPath, 12);
			using StringWriter output = new();
			using StringWriter error = new();

			int exitCode = PlaybackVideoExportCli.Run(
				["--export-playback-video", recordingPath, outputPath,
				 "--ffmpeg-path", ffmpegPath],
				output, error);

			Assert.Equal(PlaybackVideoExportCli.SuccessExitCode, exitCode);
			Assert.Empty(error.ToString());
			Assert.True(File.Exists(outputPath));
			Assert.True(new FileInfo(outputPath).Length > 0);
			Assert.Contains("Frames processed: 12.", output.ToString());
		}, extension: ".mp4");
	}

	private static GameplayRecording CreateRecording(
		GameplayStartupConfiguration startup,
		int durationTicks,
		params PlayerInputFrame[] frames) =>
		new(startup,
			new PlayerInputReplay(
				startup.RandomSeed,
				durationTicks,
				frames,
				startup.ResolveStartingConfiguration()));

	private static void SaveRecording(string path, int durationTicks)
	{
		GameplayStartupConfiguration startup = new(1, 3, 1, 1981);
		PlayerInputRecorder recorder = new(startup);
		for (int tick = 0; tick < durationTicks; tick++)
			recorder.CaptureTick(tick, default);
		GameplayRecordingFile.SaveNew(path, recorder);
	}

	private static void WithPaths(
		Action<string, string> action,
		string extension = ".mp4")
	{
		string directory = Path.Combine(
			Path.GetTempPath(), $"tempest-video-export-tests-{Guid.NewGuid():N}");
		Directory.CreateDirectory(directory);
		try
		{
			action(
				Path.Combine(directory, "recording.json"),
				Path.Combine(directory, $"output{extension}"));
		}
		finally
		{
			if (Directory.Exists(directory))
				Directory.Delete(directory, recursive: true);
		}
	}

	private static PlaybackVideoExportResult ExportAutomatically(string recordingPath)
	{
		GameplayRecording recording = GameplayRecordingFile.LoadRecording(recordingPath);
		return new PlaybackVideoExporter(
			recordingPath,
			recording,
			new FakeEncoder(null),
			_ => new FakeFrameRenderer()).Export(null);
	}

	private sealed class FakeEncoder : IPlaybackVideoEncoder
	{
		private readonly string? outputPath;

		public FakeEncoder(string? outputPath)
		{
			this.outputPath = outputPath;
		}

		public string ExecutablePath => "fake-ffmpeg";
		public FakeEncodingSession? Session { get; private set; }
		public VideoEncodingException? WriteException { get; init; }
		public int? CancelAfterFrame { get; init; }
		public CancellationTokenSource? Cancellation { get; init; }
		public Action? OnWriteFrame { get; init; }

		public void Validate(CancellationToken cancellationToken) =>
			cancellationToken.ThrowIfCancellationRequested();

		public IPlaybackVideoEncodingSession Start(
			string ignoredOutputPath,
			PlaybackVideoEncodingOptions options)
		{
			Assert.Equal(PlaybackVideoExporter.OutputWidth, options.Width);
			Assert.Equal(PlaybackVideoExporter.OutputHeight, options.Height);
			Assert.Equal(PlaybackVideoExporter.FramesPerSecond, options.FramesPerSecond);
			Session = new FakeEncodingSession(
				ignoredOutputPath, outputPath ?? ignoredOutputPath, WriteException,
				CancelAfterFrame, Cancellation, OnWriteFrame);
			return Session;
		}
	}

	private sealed class FakeEncodingSession : IPlaybackVideoEncodingSession
	{
		private readonly string requestedOutputPath;
		private readonly string actualOutputPath;
		private readonly VideoEncodingException? writeException;
		private readonly int? cancelAfterFrame;
		private readonly CancellationTokenSource? cancellation;
		private readonly Action? onWriteFrame;

		public FakeEncodingSession(
			string requestedOutputPath,
			string actualOutputPath,
			VideoEncodingException? writeException,
			int? cancelAfterFrame,
			CancellationTokenSource? cancellation,
			Action? onWriteFrame)
		{
			this.requestedOutputPath = requestedOutputPath;
			this.actualOutputPath = actualOutputPath;
			this.writeException = writeException;
			this.cancelAfterFrame = cancelAfterFrame;
			this.cancellation = cancellation;
			this.onWriteFrame = onWriteFrame;
		}

		public string FinalOutputPath => requestedOutputPath;
		public int FrameCount { get; private set; }
		public bool WasAborted { get; private set; }

		public void WriteFrame(
			ReadOnlySpan<byte> rgb24Frame,
			CancellationToken cancellationToken)
		{
			FrameCount++;
			onWriteFrame?.Invoke();
			if (writeException is not null)
				throw writeException;
			if (FrameCount == cancelAfterFrame)
			{
				cancellation!.Cancel();
				cancellationToken.ThrowIfCancellationRequested();
			}
		}

		public void Complete(CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			File.WriteAllText(actualOutputPath, "completed");
		}

		public void Abort()
		{
			WasAborted = true;
		}

		public void Dispose()
		{
		}
	}

	private sealed class FakeFrameRenderer : IPlaybackVideoFrameRenderer
	{
		private readonly byte[] frame = new byte[
			PlaybackVideoExporter.OutputWidth *
			PlaybackVideoExporter.OutputHeight * 3];

		public int Width => PlaybackVideoExporter.OutputWidth;
		public int Height => PlaybackVideoExporter.OutputHeight;
		public int CaptureCount { get; private set; }

		public byte[] CaptureFrame()
		{
			CaptureCount++;
			return frame;
		}

		public void Dispose() { }
	}
}
