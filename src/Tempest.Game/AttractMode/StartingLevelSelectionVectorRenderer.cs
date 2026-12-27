using System.Globalization;
using System.Numerics;
using Raylib_cs;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;

namespace Tempest.Game.AttractMode;

public enum StartingLevelSelectionElement
{
	Copyright,
	PlayerHeading,
	Title,
	Instruction,
	Endpoint,
	ChoiceLabel,
	ChoiceLevel,
	Tube,
	ChoiceBonus,
	Highlight,
	Countdown
}

public readonly record struct StartingLevelSelectionVectorLine(
	Vector2 Start,
	Vector2 End,
	Color Color,
	StartingLevelSelectionElement Element,
	string Text = "");

public readonly record struct StartingLevelSelectionScreenModel(
	IReadOnlyList<StartingLevelChoice> VisibleChoices,
	int HighlightColumn,
	int Countdown,
	bool CountdownEnabled);

public static class StartingLevelSelectionVectorRenderer
{
	private const float ColumnStart = 90;
	private const float ColumnAdvance = 140;
	private const float HighlightWidth = 116;
	private const float HighlightTop = 385;
	private const float HighlightBottom = 590;
	private const float TubeTop = 455;
	private const float TubeWidth = 90;
	private const float TubeHeight = 78;

	public static StartingLevelSelectionScreenModel CreateScreenModel(
		StartingLevelSelectionSession session)
	{
		ArgumentNullException.ThrowIfNull(session);
		return new(
			session.VisibleChoices,
			session.HighlightColumn,
			session.DisplayedCountdown,
			session.CountdownEnabled);
	}

	public static IReadOnlyList<StartingLevelSelectionVectorLine> Render(
		StartingLevelSelectionScreenModel model)
	{
		if (model.VisibleChoices.Count != StartingLevelSelectionSession.VisibleChoiceCount)
			throw new ArgumentException(
				"The selection screen requires exactly four visible choices.",
				nameof(model));
		if (model.HighlightColumn is < 0 or >=
			StartingLevelSelectionSession.VisibleChoiceCount)
			throw new ArgumentOutOfRangeException(nameof(model));
		ArgumentOutOfRangeException.ThrowIfLessThan(model.Countdown, 0);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(
			model.Countdown, StartingLevelSelectionSession.CountdownSeconds);

		List<StartingLevelSelectionVectorLine> lines = [];
		float centerX = DisplayConfiguration.PortraitLogicalWidth / 2f;
		AddCentered(lines, AttractTitleVectorRenderer.CopyrightText,
			new(centerX, 72), 1.8f, Color.White,
			StartingLevelSelectionElement.Copyright);
		AddCentered(lines, "PLAYER 1", new(centerX, 150), 4.1f, Color.White,
			StartingLevelSelectionElement.PlayerHeading);
		AddCentered(lines, "RATE YOURSELF", new(centerX, 215), 3.0f, Color.Green,
			StartingLevelSelectionElement.Title);
		AddCentered(lines, "SPIN KNOB TO CHANGE", new(centerX, 280), 2.0f,
			CyclePaletteResolver.Cyan, StartingLevelSelectionElement.Instruction);
		AddCentered(lines, "PRESS FIRE TO SELECT", new(centerX, 315), 2.0f,
			Color.Yellow, StartingLevelSelectionElement.Instruction);
		AddCentered(lines, "NOVICE", new(ColumnStart, 365), 1.7f, Color.Red,
			StartingLevelSelectionElement.Endpoint);
		AddCentered(lines, "EXPERT",
			new(ColumnStart + ColumnAdvance * 3, 365), 1.7f, Color.Red,
			StartingLevelSelectionElement.Endpoint);

		for (int column = 0; column < model.VisibleChoices.Count; column++)
		{
			StartingLevelChoice choice = model.VisibleChoices[column];
			float columnX = ColumnStart + column * ColumnAdvance;
			AddCentered(lines, "LEVEL", new(columnX, 405), 1.25f, Color.Green,
				StartingLevelSelectionElement.ChoiceLabel);
			AddCentered(lines, "HOLE", new(columnX, 425), 1.25f, Color.Green,
				StartingLevelSelectionElement.ChoiceLabel);
			AddCentered(lines, choice.DisplayedLevel.ToString(
				CultureInfo.InvariantCulture),
				new(columnX, 445), 1.65f, Color.Green,
				StartingLevelSelectionElement.ChoiceLevel);
			AddTube(lines, choice.DisplayedLevel, columnX);
			AddCentered(lines, "BONUS", new(columnX, 558), 1.15f, Color.Green,
				StartingLevelSelectionElement.ChoiceLabel);
			AddCentered(lines, choice.CompletionBonus.ToString(
				"D0", CultureInfo.InvariantCulture),
				new(columnX, 578), 1.35f, Color.Red,
				StartingLevelSelectionElement.ChoiceBonus);
		}

		float highlightX = ColumnStart + model.HighlightColumn * ColumnAdvance;
		AddHighlight(lines, highlightX);
		if (model.CountdownEnabled)
			AddCentered(lines, $"TIME{model.Countdown}",
				new(centerX, 685), 3.0f, Color.Green,
				StartingLevelSelectionElement.Countdown);
		return lines;
	}

	public static IReadOnlyList<StartingLevelSelectionVectorLine> Render(
		StartingLevelSelectionSession session) =>
		Render(CreateScreenModel(session));

	public static void Draw(
		StartingLevelSelectionSession session,
		Action? beforeEndDrawing = null,
		VisibleHostLayout? visibleHostLayout = null)
	{
		VisibleHostLayout layout =
			visibleHostLayout ?? DisplayConfiguration.AcceptedVisibleHostLayout;
		Raylib.BeginDrawing();
		Raylib.ClearBackground(Color.Black);
		Raylib.BeginScissorMode(
			layout.PortraitViewportLeft,
			layout.PortraitViewportTop,
			layout.PortraitViewportWidth,
			layout.PortraitViewportHeight);
		Raylib.BeginMode2D(layout.PortraitHudCamera);
		foreach (StartingLevelSelectionVectorLine line in Render(session))
			Raylib.DrawLineV(line.Start, line.End, line.Color);
		Raylib.EndMode2D();
		Raylib.EndScissorMode();
		beforeEndDrawing?.Invoke();
		Raylib.EndDrawing();
	}

	private static void AddTube(
		List<StartingLevelSelectionVectorLine> lines,
		int displayedLevel,
		float centerX)
	{
		LevelConfiguration configuration =
			LevelProgression.GetProductionLevel(displayedLevel) ??
			throw new InvalidOperationException(
				$"Starting Level {displayedLevel} has no production configuration.");
		IReadOnlyList<Vector2> points = configuration.Definition.Points;
		if (points.Count < 2)
			return;

		float minX = points.Min(point => point.X);
		float maxX = points.Max(point => point.X);
		float minY = points.Min(point => point.Y);
		float maxY = points.Max(point => point.Y);
		float width = Math.Max(maxX - minX, 1);
		float height = Math.Max(maxY - minY, 1);
		float scale = Math.Min(TubeWidth / width, TubeHeight / height);
		Vector2 origin = new(
			centerX - (minX + width / 2) * scale,
			TubeTop - minY * scale);
		Color tubeColor = CyclePaletteResolver.ResolveTubeColor(displayedLevel);
		for (int index = 1; index < points.Count; index++)
		{
			lines.Add(new(
				origin + points[index - 1] * scale,
				origin + points[index] * scale,
				tubeColor,
				StartingLevelSelectionElement.Tube));
		}
		if (configuration.Definition.Continuous)
		{
			lines.Add(new(
				origin + points[^1] * scale,
				origin + points[0] * scale,
				tubeColor,
				StartingLevelSelectionElement.Tube));
		}
	}

	private static void AddHighlight(
		List<StartingLevelSelectionVectorLine> lines,
		float centerX)
	{
		Vector2 upperLeft = new(centerX - HighlightWidth / 2, HighlightTop);
		Vector2 upperRight = new(centerX + HighlightWidth / 2, HighlightTop);
		Vector2 lowerRight = new(centerX + HighlightWidth / 2, HighlightBottom);
		Vector2 lowerLeft = new(centerX - HighlightWidth / 2, HighlightBottom);
		lines.Add(new(upperLeft, upperRight, Color.White,
			StartingLevelSelectionElement.Highlight));
		lines.Add(new(upperRight, lowerRight, Color.White,
			StartingLevelSelectionElement.Highlight));
		lines.Add(new(lowerRight, lowerLeft, Color.White,
			StartingLevelSelectionElement.Highlight));
		lines.Add(new(lowerLeft, upperLeft, Color.White,
			StartingLevelSelectionElement.Highlight));
	}

	private static void AddCentered(
		List<StartingLevelSelectionVectorLine> lines,
		string text,
		Vector2 center,
		float scale,
		Color color,
		StartingLevelSelectionElement element) =>
		VectorFont.DrawCenteredText(
			text,
			center,
			scale,
			(start, end) => lines.Add(new(start, end, color, element, text)));
}
