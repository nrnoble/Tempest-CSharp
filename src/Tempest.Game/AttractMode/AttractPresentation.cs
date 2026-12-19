using Raylib_cs;
using Tempest.Game.Rendering;

namespace Tempest.Game.AttractMode;

public interface IAttractTitleRenderer : IDisposable
{
	void Draw(Action? beforeEndDrawing = null);
}

public sealed class PngAttractTitleRenderer : IAttractTitleRenderer
{
	private Texture2D texture;
	private bool disposed;

	public PngAttractTitleRenderer(string path)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(path);
		if (!File.Exists(path))
			throw new FileNotFoundException("The attract title image was not found.", path);

		texture = Raylib.LoadTexture(path);
		if (!Raylib.IsTextureValid(texture))
			throw new InvalidDataException(
				$"Raylib could not load the attract title image: {path}");
	}

	public void Draw(Action? beforeEndDrawing = null)
	{
		ObjectDisposedException.ThrowIf(disposed, this);
		Rectangle destination = FitWithinViewport(
			texture.Width,
			texture.Height,
			DisplayConfiguration.PortraitViewportLeft,
			0,
			DisplayConfiguration.PortraitViewportWidth,
			DisplayConfiguration.PortraitViewportHeight);
		Rectangle source = new(0, 0, texture.Width, texture.Height);

		Raylib.BeginDrawing();
		Raylib.ClearBackground(Color.Black);
		Raylib.DrawTexturePro(
			texture, source, destination, System.Numerics.Vector2.Zero, 0, Color.White);
		beforeEndDrawing?.Invoke();
		Raylib.EndDrawing();
	}

	public static Rectangle FitWithinViewport(
		int imageWidth,
		int imageHeight,
		int viewportLeft,
		int viewportTop,
		int viewportWidth,
		int viewportHeight)
	{
		if (imageWidth <= 0 || imageHeight <= 0 ||
			viewportWidth <= 0 || viewportHeight <= 0)
			throw new ArgumentOutOfRangeException(
				nameof(imageWidth), "Image and viewport dimensions must be positive.");

		float scale = MathF.Min(
			viewportWidth / (float)imageWidth,
			viewportHeight / (float)imageHeight);
		float width = imageWidth * scale;
		float height = imageHeight * scale;
		return new Rectangle(
			viewportLeft + (viewportWidth - width) / 2f,
			viewportTop + (viewportHeight - height) / 2f,
			width,
			height);
	}

	public void Dispose()
	{
		if (disposed)
			return;
		Raylib.UnloadTexture(texture);
		disposed = true;
	}
}

public static class AttractBlackScreenRenderer
{
	public static void Draw(Action? beforeEndDrawing = null)
	{
		Raylib.BeginDrawing();
		Raylib.ClearBackground(Color.Black);
		beforeEndDrawing?.Invoke();
		Raylib.EndDrawing();
	}
}
