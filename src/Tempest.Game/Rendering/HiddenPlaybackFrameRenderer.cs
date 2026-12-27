using System.Runtime.InteropServices;
using Raylib_cs;
using Tempest.Game.Debug;

namespace Tempest.Game.Rendering;

public sealed class HiddenPlaybackFrameRenderer : IPlaybackVideoFrameRenderer
{
	private readonly VectorRenderer renderer;
	private readonly RenderTexture2D renderTexture;
	private bool disposed;

	public HiddenPlaybackFrameRenderer(TempestGame game)
	{
		ArgumentNullException.ThrowIfNull(game);
		// The hidden window establishes OpenGL state only. No audio or interactive loop is used.
		Raylib.SetTraceLogLevel(TraceLogLevel.Warning);
		Raylib.SetConfigFlags(ConfigFlags.HiddenWindow);
		Raylib.InitWindow(
			VectorRenderer.ScreenWidth,
			VectorRenderer.ScreenHeight,
			"Tempest C# - Offline Video Export");
		if (!Raylib.IsWindowReady())
		{
			Raylib.CloseWindow();
			throw new InvalidOperationException(
				"Raylib could not initialize the hidden graphics context required for video export.");
		}

		renderTexture = Raylib.LoadRenderTexture(
			VectorRenderer.ScreenWidth, VectorRenderer.ScreenHeight);
		if (!Raylib.IsRenderTextureValid(renderTexture))
		{
			Raylib.CloseWindow();
			throw new InvalidOperationException(
				"Raylib could not create the hidden render texture required for video export.");
		}
		renderer = new VectorRenderer(game, atariPresentationEnabled: true);
	}

	public int Width => DisplayConfiguration.PortraitViewportWidth;
	public int Height => DisplayConfiguration.PortraitViewportHeight;

	public byte[] CaptureFrame()
	{
		ObjectDisposedException.ThrowIf(disposed, this);
		Raylib.BeginTextureMode(renderTexture);
		try
		{
			// This is the same accepted full-canvas draw content used by the visible renderer.
			renderer.DrawContent(presentationMode: PresentationMode.ExperimentalPortrait);
		}
		finally
		{
			Raylib.EndTextureMode();
		}

		Image image = Raylib.LoadImageFromTexture(renderTexture.Texture);
		try
		{
			if (!Raylib.IsImageValid(image))
				throw new InvalidOperationException(
					"Raylib could not read the completed offscreen frame from the GPU.");
			if (image.Width != VectorRenderer.ScreenWidth ||
				image.Height != VectorRenderer.ScreenHeight)
			{
				throw new InvalidOperationException(
					$"Raylib returned an unexpected offscreen image size {image.Width}x{image.Height}.");
			}
			Raylib.ImageFormat(ref image, PixelFormat.UncompressedR8G8B8);
			int fullFrameLength = checked(image.Width * image.Height * 3);
			byte[] fullFrame = new byte[fullFrameLength];
			unsafe
			{
				Marshal.Copy((nint)image.Data, fullFrame, 0, fullFrame.Length);
			}

			// OpenGL render textures are read back bottom-up; pack the 3:4 crop top-down for FFmpeg.
			return PortraitFramePacker.CropRgb24(
				fullFrame,
				image.Width,
				image.Height,
				DisplayConfiguration.PortraitViewportLeft,
				Width,
				sourceIsBottomUp: true);
		}
		finally
		{
			Raylib.UnloadImage(image);
		}
	}

	public void Dispose()
	{
		if (disposed)
			return;
		disposed = true;
		Raylib.UnloadRenderTexture(renderTexture);
		Raylib.CloseWindow();
	}
}
