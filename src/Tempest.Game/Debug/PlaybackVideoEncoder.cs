using System.Diagnostics;
using System.Text;

namespace Tempest.Game.Debug;

public sealed record PlaybackVideoEncodingOptions(
	int Width,
	int Height,
	int FramesPerSecond);

public interface IPlaybackVideoEncoder
{
	string ExecutablePath { get; }
	void Validate(CancellationToken cancellationToken);
	IPlaybackVideoEncodingSession Start(
		string outputPath,
		PlaybackVideoEncodingOptions options);
}

public interface IPlaybackVideoEncodingSession : IDisposable
{
	string FinalOutputPath { get; }
	void WriteFrame(ReadOnlySpan<byte> rgb24Frame, CancellationToken cancellationToken);
	void Complete(CancellationToken cancellationToken);
	void Abort();
}

public sealed class FfmpegPlaybackVideoEncoder : IPlaybackVideoEncoder
{
	internal static readonly TimeSpan StartupTimeout = TimeSpan.FromSeconds(15);
	private static readonly TimeSpan EncodingExitTimeout = TimeSpan.FromSeconds(30);

	public FfmpegPlaybackVideoEncoder(string? explicitExecutablePath = null)
	{
		ExecutablePath = ResolveExecutable(explicitExecutablePath);
	}

	public string ExecutablePath { get; }

	public static string ResolveExecutable(string? explicitExecutablePath = null)
	{
		if (!string.IsNullOrWhiteSpace(explicitExecutablePath))
		{
			string fullPath = Path.GetFullPath(explicitExecutablePath);
			if (!Path.IsPathRooted(explicitExecutablePath))
				throw new ArgumentException(
					"--ffmpeg-path must specify a full executable path.",
					nameof(explicitExecutablePath));
			if (!File.Exists(fullPath))
				throw new FileNotFoundException(
					$"The selected FFmpeg executable does not exist: {fullPath}",
					fullPath);
			return fullPath;
		}

		string path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
		foreach (string directory in path.Split(
			Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
		{
			string candidate = Path.Combine(directory.Trim('"'), "ffmpeg.exe");
			if (File.Exists(candidate))
				return Path.GetFullPath(candidate);
		}

		throw new FileNotFoundException(
			"FFmpeg was not found through PATH. Install or expose ffmpeg.exe, or use --ffmpeg-path with a full executable path.");
	}

	public void Validate(CancellationToken cancellationToken)
	{
		using Process process = CreateProcess(
			ExecutablePath,
			["-hide_banner", "-encoders"]);
		process.StartInfo.RedirectStandardOutput = true;
		BoundedProcessOutput stdout = new();
		BoundedProcessOutput stderr = new();
		try
		{
			process.Start();
			stdout.AttachStdout(process);
			stderr.AttachStderr(process);
			process.BeginOutputReadLine();
			process.BeginErrorReadLine();
			WaitForExit(process, StartupTimeout, cancellationToken,
				"FFmpeg capability check timed out.");
			stdout.WaitForCompletion();
			stderr.WaitForCompletion();
		}
		catch (OperationCanceledException)
		{
			TryKill(process);
			throw;
		}
		catch (Exception exception) when (
			exception is InvalidOperationException or System.ComponentModel.Win32Exception)
		{
			throw new VideoEncodingException(
				$"Could not start the selected FFmpeg executable '{ExecutablePath}': {exception.Message}",
				exception);
		}

		if (process.ExitCode != 0)
		{
			throw new VideoEncodingException(
				$"FFmpeg capability check failed with exit code {process.ExitCode}.\n{stderr.Text}");
		}
		if (!stdout.Text.Contains("libx264", StringComparison.OrdinalIgnoreCase))
		{
			throw new VideoEncodingException(
				$"The selected FFmpeg executable does not provide the required libx264 H.264 encoder: {ExecutablePath}");
		}
	}

	public IPlaybackVideoEncodingSession Start(
		string outputPath,
		PlaybackVideoEncodingOptions options)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);
		ArgumentNullException.ThrowIfNull(options);
		return new FfmpegPlaybackVideoEncodingSession(ExecutablePath, outputPath, options);
	}

	internal static Process CreateProcess(
		string executablePath,
		IEnumerable<string> arguments)
	{
		ProcessStartInfo startInfo = new()
		{
			FileName = executablePath,
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardInput = false,
			RedirectStandardError = true,
			RedirectStandardOutput = false
		};
		foreach (string argument in arguments)
			startInfo.ArgumentList.Add(argument);
		return new Process { StartInfo = startInfo };
	}

	internal static void WaitForExit(
		Process process,
		TimeSpan timeout,
		CancellationToken cancellationToken,
		string timeoutMessage)
	{
		DateTime deadline = DateTime.UtcNow + timeout;
		while (!process.HasExited)
		{
			cancellationToken.ThrowIfCancellationRequested();
			TimeSpan remaining = deadline - DateTime.UtcNow;
			if (remaining <= TimeSpan.Zero)
			{
				TryKill(process);
				throw new TimeoutException(timeoutMessage);
			}
			process.WaitForExit((int)Math.Min(100, remaining.TotalMilliseconds));
		}
		process.WaitForExit();
	}

	internal static void TryKill(Process process)
	{
		try
		{
			if (!process.HasExited)
				process.Kill(entireProcessTree: true);
		}
		catch (InvalidOperationException)
		{
		}
		catch (System.ComponentModel.Win32Exception)
		{
		}
	}

	private sealed class FfmpegPlaybackVideoEncodingSession : IPlaybackVideoEncodingSession
	{
		private const int DiagnosticCapacity = 64 * 1024;
		private readonly Process process;
		private readonly Stream input;
		private readonly string temporaryOutputPath;
		private readonly BoundedProcessOutput stderr;
		private bool completed;
		private bool aborted;

		public FfmpegPlaybackVideoEncodingSession(
			string executablePath,
			string outputPath,
			PlaybackVideoEncodingOptions options)
		{
			ValidateOptions(options);
			FinalOutputPath = Path.GetFullPath(outputPath);
			string directory = Path.GetDirectoryName(FinalOutputPath) ??
				throw new ArgumentException(
					"The video output path must have a containing directory.",
					nameof(outputPath));
			Directory.CreateDirectory(directory);
			temporaryOutputPath = Path.Combine(directory,
				$".tempest-{Guid.NewGuid():N}.mp4");

			process = CreateProcess(executablePath,
			[
				"-hide_banner",
				"-loglevel", "error",
				"-n",
				"-f", "rawvideo",
				"-pix_fmt", "rgb24",
				"-video_size", $"{options.Width}x{options.Height}",
				"-framerate", options.FramesPerSecond.ToString(
					System.Globalization.CultureInfo.InvariantCulture),
				"-i", "pipe:0",
				"-an",
				"-c:v", "libx264",
				"-preset", "veryfast",
				"-crf", "18",
				"-pix_fmt", "yuv420p",
				"-r", options.FramesPerSecond.ToString(
					System.Globalization.CultureInfo.InvariantCulture),
				"-movflags", "+faststart",
				temporaryOutputPath
			]);
			process.StartInfo.RedirectStandardInput = true;
			stderr = new BoundedProcessOutput(DiagnosticCapacity);
			try
			{
				process.Start();
				stderr.AttachStderr(process);
				process.BeginErrorReadLine();
				input = process.StandardInput.BaseStream;
			}
			catch
			{
				process.Dispose();
				DeleteTemporaryOutput();
				throw;
			}
		}

		public string FinalOutputPath { get; }

		public void WriteFrame(
			ReadOnlySpan<byte> rgb24Frame,
			CancellationToken cancellationToken)
		{
			EnsureActive();
			cancellationToken.ThrowIfCancellationRequested();
			try
			{
				input.Write(rgb24Frame);
				input.Flush();
			}
			catch (Exception exception) when (
				exception is IOException or ObjectDisposedException)
			{
				throw new VideoEncodingException(
					"FFmpeg stopped accepting video frames. " +
					$"{stderr.Text}".Trim(), exception);
			}
		}

		public void Complete(CancellationToken cancellationToken)
		{
			EnsureActive();
			try
			{
				input.Dispose();
				WaitForExit(process, EncodingExitTimeout, cancellationToken,
					"FFmpeg did not finalize the exported video within 30 seconds.");
				stderr.WaitForCompletion();
			}
			catch (OperationCanceledException)
			{
				Abort();
				throw;
			}

			if (process.ExitCode != 0)
				throw new VideoEncodingException(
					$"FFmpeg exited with code {process.ExitCode} while encoding.\n{stderr.Text}".Trim());
			if (!File.Exists(temporaryOutputPath))
				throw new VideoEncodingException(
					"FFmpeg exited successfully but did not create the expected video file.");
			try
			{
				File.Move(temporaryOutputPath, FinalOutputPath, overwrite: false);
			}
			catch (Exception exception) when (
				exception is IOException or UnauthorizedAccessException or
					System.Security.SecurityException)
			{
				throw new VideoEncodingException(
					$"Could not finalize the exported video at '{FinalOutputPath}': {exception.Message}",
					exception);
			}
			completed = true;
		}

		public void Abort()
		{
			if (aborted)
				return;
			aborted = true;
			try
			{
				input.Dispose();
			}
			catch (ObjectDisposedException)
			{
			}
			TryKill(process);
			try
			{
				if (!process.HasExited)
					process.WaitForExit(1000);
			}
			catch (InvalidOperationException)
			{
			}
			stderr.WaitForCompletion();
			DeleteTemporaryOutput();
		}

		public void Dispose()
		{
			if (!completed)
				Abort();
			process.Dispose();
		}

		private void EnsureActive()
		{
			if (completed || aborted)
				throw new InvalidOperationException(
					"The FFmpeg encoding session is no longer active.");
			if (process.HasExited)
			{
				throw new VideoEncodingException(
					$"FFmpeg exited unexpectedly with code {process.ExitCode}.\n{stderr.Text}".Trim());
			}
		}

		private void DeleteTemporaryOutput()
		{
			try
			{
				if (File.Exists(temporaryOutputPath))
					File.Delete(temporaryOutputPath);
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}

		private static void ValidateOptions(PlaybackVideoEncodingOptions options)
		{
			if (options.Width <= 0 || options.Height <= 0 || options.FramesPerSecond <= 0)
				throw new ArgumentOutOfRangeException(nameof(options),
					"Video width, height, and frame rate must be positive.");
		}
	}
}

public sealed class VideoEncodingException : Exception
{
	public VideoEncodingException(string message)
		: base(message) { }

	public VideoEncodingException(string message, Exception innerException)
		: base(message, innerException) { }
}

internal sealed class BoundedProcessOutput
{
	private const int DefaultCapacity = 256 * 1024;
	private readonly int capacity;
	private readonly StringBuilder text = new();
	private readonly object sync = new();
	private bool truncated;

	public BoundedProcessOutput(int capacity = DefaultCapacity)
	{
		if (capacity <= 0)
			throw new ArgumentOutOfRangeException(nameof(capacity));
		this.capacity = capacity;
	}

	public string Text
	{
		get
		{
			lock (sync)
			{
				return truncated ? text + "\n[diagnostics truncated]" : text.ToString();
			}
		}
	}

	public void AttachStdout(Process process)
	{
		process.OutputDataReceived += Append;
	}

	public void AttachStderr(Process process)
	{
		process.ErrorDataReceived += Append;
	}

	public void WaitForCompletion() { }

	private void Append(object? _, DataReceivedEventArgs args)
	{
		if (args.Data is not null)
			Append(args.Data);
	}

	private void Append(string line)
	{
		lock (sync)
		{
			if (text.Length >= capacity)
			{
				truncated = true;
				return;
			}
			if (text.Length > 0)
				text.AppendLine();
			int available = capacity - text.Length;
			text.Append(line.AsSpan(0, Math.Min(line.Length, available)));
			if (line.Length > available)
				truncated = true;
		}
	}
}
