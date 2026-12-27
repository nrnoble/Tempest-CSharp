using System.Numerics;
using Raylib_cs;
using Tempest.Game.Rendering;

namespace Tempest.Game.AttractMode;

public interface IAttractTitleRenderer : IDisposable
{
	void Draw(
		int elapsedTicks,
		Action? beforeEndDrawing = null,
		VisibleHostLayout? visibleHostLayout = null);
}

public static class AttractGameplayHudVector
{
	public const string PressStartText = "PRESS START";
	public const float PressStartGlyphScale = 2f;
	public const float PortraitCenterY = 92f;
	public static readonly Color PressStartColor = Color.Red;

	public static Vector2 GetPressStartCenter(PresentationMode presentationMode) =>
		presentationMode switch
		{
			PresentationMode.ExperimentalPortrait =>
				new(DisplayConfiguration.PortraitLogicalWidth / 2f, PortraitCenterY),
			PresentationMode.Legacy =>
				new(DisplayConfiguration.LogicalWidth / 2f, PortraitCenterY),
			_ => throw new ArgumentOutOfRangeException(nameof(presentationMode))
		};

	public static IReadOnlyList<AtariHudLine> RenderPressStart(
		PresentationMode presentationMode)
	{
		List<AtariHudLine> lines = [];
		VectorFont.DrawCenteredText(
			PressStartText,
			GetPressStartCenter(presentationMode),
			PressStartGlyphScale,
			(start, end) => lines.Add(new AtariHudLine(
				start, end, PressStartColor)));
		return lines.AsReadOnly();
	}

	public static void Draw(
		PresentationMode presentationMode,
		VisibleHostLayout? visibleHostLayout = null)
	{
		VisibleHostLayout layout =
			visibleHostLayout ?? DisplayConfiguration.AcceptedVisibleHostLayout;
		bool portrait =
			presentationMode == PresentationMode.ExperimentalPortrait;
		if (portrait)
			Raylib.BeginScissorMode(
				layout.PortraitViewportLeft,
				layout.PortraitViewportTop,
				layout.PortraitViewportWidth,
				layout.PortraitViewportHeight);
		Raylib.BeginMode2D(portrait
			? layout.PortraitHudCamera
			: layout.LegacyCamera);
		foreach (AtariHudLine line in RenderPressStart(presentationMode))
			Raylib.DrawLineV(line.Start, line.End, line.Color);
		Raylib.EndMode2D();
		if (portrait)
			Raylib.EndScissorMode();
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
