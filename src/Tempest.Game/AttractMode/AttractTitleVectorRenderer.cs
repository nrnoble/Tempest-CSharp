using System.Numerics;
using Raylib_cs;
using Tempest.Game.Rendering;

namespace Tempest.Game.AttractMode;

public enum AttractTitleStage
{
	RectangleContraction,
	LogoExpansion,
	LayerConvergence,
	FinalOutline
}

public enum AttractTitleElement
{
	Rectangle,
	Logo,
	Copyright
}

public readonly record struct AttractTitleVectorLine(
	Vector2 Start,
	Vector2 End,
	Color Color,
	AttractTitleElement Element,
	int LayerIndex);

public readonly record struct AttractTitleVectorStroke(
	Vector2 Start,
	Vector2 End);

public sealed record AttractTitleLetterGeometry(
	char Letter,
	IReadOnlyList<AttractTitleVectorStroke> Strokes,
	Vector2 End);

public sealed record AttractTitleLetterPlacement(
	AttractTitleLetterGeometry Geometry,
	Vector2 Origin);

public readonly record struct AttractTitleAnimationState(
	AttractTitleStage Stage,
	int LowerScaleExtent,
	int UpperScaleExtent)
{
	public bool IsComplete =>
		Stage == AttractTitleStage.FinalOutline;
}

public static class RomTitleGeometry
{
	// ROM $3f4e supplies spacing; $3f7a/$3f88/$3fa2/$3fc0/$3fd4 supply letter strokes.
	private static readonly AttractTitleLetterGeometry T = CreateLetter('T',
		[(0, 128, true), (-80, 0, false), (160, 0, true)]);
	private static readonly AttractTitleLetterGeometry E = CreateLetter('E',
		[(-80, 0, true), (-20, -64, true), (112, 0, true),
			(-112, 0, false), (-20, -64, true), (132, 0, true)]);
	private static readonly AttractTitleLetterGeometry M = CreateLetter('M',
		[(-32, 0, true), (48, 128, true), (16, 0, true),
			(32, -88, true), (32, 88, true), (16, 0, true),
			(48, -128, true), (-32, 0, true)]);
	private static readonly AttractTitleLetterGeometry P = CreateLetter('P',
		[(-16, 0, true), (0, 128, true), (92, 0, true),
			(26, -72, true), (-118, 0, true)]);
	private static readonly AttractTitleLetterGeometry S = CreateLetter('S',
		[(-16, -40, true), (144, 0, true), (0, 56, true),
			(-112, 32, true), (16, 40, true), (100, 0, true), (-12, -32, true)]);

	public static IReadOnlyList<AttractTitleVectorStroke> RectangleStrokes { get; } =
	[
		new(new Vector2(-500, -540), new Vector2(500, -540)),
		new(new Vector2(500, -540), new Vector2(500, 540)),
		new(new Vector2(500, 540), new Vector2(-500, 540)),
		new(new Vector2(-500, 540), new Vector2(-500, -540))
	];

	public static IReadOnlyList<AttractTitleLetterPlacement> LogoLetters { get; } =
		BuildLogoLetters();

	public static int LogoStrokeCount => LogoLetters.Sum(letter => letter.Geometry.Strokes.Count);

	private static IReadOnlyList<AttractTitleLetterPlacement> BuildLogoLetters()
	{
		List<AttractTitleLetterPlacement> letters = [];
		Vector2 beam = new(-432, 256);
		AddLetter(letters, T, ref beam);
		beam += new Vector2(96, 0);
		AddLetter(letters, E, ref beam);
		beam += new Vector2(36, 0);
		AddLetter(letters, M, ref beam);
		beam += new Vector2(52, 0);
		AddLetter(letters, P, ref beam);
		beam += new Vector2(248, 72);
		AddLetter(letters, E, ref beam);
		beam += new Vector2(22, 40);
		AddLetter(letters, S, ref beam);
		beam += new Vector2(96, -96);
		AddLetter(letters, T, ref beam);
		return letters.AsReadOnly();
	}

	private static void AddLetter(
		List<AttractTitleLetterPlacement> letters,
		AttractTitleLetterGeometry geometry,
		ref Vector2 beam)
	{
		letters.Add(new AttractTitleLetterPlacement(geometry, beam));
		beam += geometry.End;
	}

	private static AttractTitleLetterGeometry CreateLetter(
		char letter,
		params (float DeltaX, float DeltaY, bool Draw)[] steps)
	{
		List<AttractTitleVectorStroke> strokes = [];
		Vector2 current = Vector2.Zero;
		foreach ((float deltaX, float deltaY, bool draw) in steps)
		{
			Vector2 next = current + new Vector2(deltaX, deltaY);
			if (draw)
				strokes.Add(new AttractTitleVectorStroke(current, next));
			current = next;
		}

		return new AttractTitleLetterGeometry(letter, strokes.AsReadOnly(), current);
	}
}

public sealed class AttractTitleVectorRenderer : IAttractTitleRenderer
{
	// PROJECT TRANSLATION: three fixed-step C# updates represent one ROM display update.
	public const int TicksPerRomUpdate = 3;
	public const string CopyrightText = "© MCMLXXX ATARI";

	private const int RectangleInitialLowerExtent = 0x18;
	private const int RectangleInitialUpperExtent = 0x19;
	private const int RectangleMaximumUpperExtent = 0xA0;
	private const int LogoTerminalExtent = 0x2F;
	private const int LogoUpperExtentDecayStart = 0x80;
	private const int TerminalRomUpdate = 165;
	private const float InitialLogoScale = .0146f;
	private const float FinalLogoScale = .46f;
	private static readonly Color[] LayerColors =
	[
		Color.Green,
		Color.Yellow,
		Color.Red,
		Color.Blue
	];
	private static readonly Vector2 RectangleOrigin = new(
		DisplayConfiguration.PortraitLogicalWidth / 2f,
		340);
	private static readonly Vector2 LogoOrigin = new(294, 370);
	private bool disposed;

	public static AttractTitleStage GetStage(int elapsedTicks) =>
		GetAnimationState(elapsedTicks).Stage;

	public static AttractTitleAnimationState GetAnimationState(int elapsedTicks)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(elapsedTicks);

		int requestedUpdate = elapsedTicks / TicksPerRomUpdate;
		int romUpdate = Math.Min(requestedUpdate, TerminalRomUpdate);
		int lower = RectangleInitialLowerExtent;
		int upper = RectangleInitialUpperExtent;
		bool rectanglePhase = true;

		for (int update = 0; update < romUpdate; update++)
		{
			if (rectanglePhase)
			{
				if (upper < RectangleMaximumUpperExtent)
					upper += 0x14;
				if (upper >= 0x50)
				{
					lower += 0x08;
					if (lower >= upper)
					{
						rectanglePhase = false;
						lower = 0xA0;
						upper = 0xA0;
					}
				}
			}
			else
			{
				AdvanceLogoState(ref lower, ref upper);
			}
		}

		if (rectanglePhase)
			return new(
				AttractTitleStage.RectangleContraction,
				lower,
				upper);
		if (lower > LogoTerminalExtent)
			return new(AttractTitleStage.LogoExpansion, lower, upper);
		if (upper > LogoTerminalExtent)
			return new(AttractTitleStage.LayerConvergence, lower, upper);
		return new(AttractTitleStage.FinalOutline, lower, upper);
	}

	public static bool IsComplete(int elapsedTicks) =>
		GetAnimationState(elapsedTicks).IsComplete;

	public static IReadOnlyList<AttractTitleVectorLine> Render(int elapsedTicks)
	{
		AttractTitleAnimationState state = GetAnimationState(elapsedTicks);
		List<AttractTitleVectorLine> lines = [];
		switch (state.Stage)
		{
			case AttractTitleStage.RectangleContraction:
				AddRectangleLayers(
					lines,
					state.LowerScaleExtent,
					state.UpperScaleExtent);
				break;
			case AttractTitleStage.LogoExpansion:
			case AttractTitleStage.LayerConvergence:
				AddLogoLayers(
					lines,
					state.LowerScaleExtent,
					state.UpperScaleExtent,
					isFinal: false);
				break;
			case AttractTitleStage.FinalOutline:
				AddLogoLayers(
					lines,
					state.LowerScaleExtent,
					state.UpperScaleExtent,
					isFinal: true);
				break;
			default:
				throw new ArgumentOutOfRangeException();
		}

		AddCopyright(lines, state.IsComplete ? Color.White : Color.Green);
		return lines.AsReadOnly();
	}

	public void Draw(
		int elapsedTicks,
		Action? beforeEndDrawing = null,
		VisibleHostLayout? visibleHostLayout = null)
	{
		VisibleHostLayout layout =
			visibleHostLayout ?? DisplayConfiguration.AcceptedVisibleHostLayout;
		ObjectDisposedException.ThrowIf(disposed, this);
		Raylib.BeginDrawing();
		Raylib.ClearBackground(Color.Black);
		Raylib.BeginScissorMode(
			layout.PortraitViewportLeft,
			layout.PortraitViewportTop,
			layout.PortraitViewportWidth,
			layout.PortraitViewportHeight);
		Raylib.BeginMode2D(layout.PortraitHudCamera);
		foreach (AttractTitleVectorLine line in Render(elapsedTicks))
			Raylib.DrawLineV(line.Start, line.End, line.Color);
		Raylib.EndMode2D();
		Raylib.EndScissorMode();
		beforeEndDrawing?.Invoke();
		Raylib.EndDrawing();
	}

	public void Dispose() => disposed = true;

	private static void AddRectangleLayers(
		List<AttractTitleVectorLine> lines,
		int lowerExtent,
		int upperExtent)
	{
		ForEachExtent(lowerExtent, upperExtent, (extent, layerIndex) =>
		{
			// Keep the ROM extent order while mapping VEC wrap boundaries smoothly to host space.
			float progress = (extent - RectangleInitialLowerExtent) /
				(float)(RectangleMaximumUpperExtent - RectangleInitialLowerExtent);
			float scale = .54f * MathF.Pow(.01f / .54f, progress);
			Color color = LayerColors[layerIndex % LayerColors.Length];
			foreach (AttractTitleVectorStroke stroke in RomTitleGeometry.RectangleStrokes)
				AddLine(lines, Transform(stroke.Start, scale, RectangleOrigin),
					Transform(stroke.End, scale, RectangleOrigin),
					color, AttractTitleElement.Rectangle, layerIndex);
		});
	}

	private static void AddLogoLayers(
		List<AttractTitleVectorLine> lines,
		int lowerExtent,
		int upperExtent,
		bool isFinal)
	{
		ForEachExtent(lowerExtent, upperExtent, (extent, layerIndex) =>
		{
			// The host scale is monotonic as the ROM extent moves from $A0 to $2F.
			float progress = (0xA0 - extent) /
				(float)(0xA0 - LogoTerminalExtent);
			float scale = InitialLogoScale *
				MathF.Pow(FinalLogoScale / InitialLogoScale, progress);
			Color color = isFinal
				? Color.White
				: LayerColors[layerIndex % LayerColors.Length];
			foreach (AttractTitleLetterPlacement letter in RomTitleGeometry.LogoLetters)
			{
				foreach (AttractTitleVectorStroke stroke in letter.Geometry.Strokes)
				{
					AddLine(lines,
						Transform(stroke.Start + letter.Origin, scale, LogoOrigin),
						Transform(stroke.End + letter.Origin, scale, LogoOrigin),
						color, AttractTitleElement.Logo, layerIndex);
				}
			}
		});
	}

	private static void ForEachExtent(
		int lowerExtent,
		int upperExtent,
		Action<int, int> drawExtent)
	{
		int extent = lowerExtent;
		int layerIndex = 0;
		while (true)
		{
			drawExtent(extent, layerIndex);
			extent += 2;
			if (extent >= upperExtent)
				break;
			layerIndex++;
		}
	}

	private static void AddCopyright(
		List<AttractTitleVectorLine> lines,
		Color color)
	{
		const float scale = 1.8f;
		const float centerY = 522;
		float totalWidth = VectorFont.GetAdvanceWidth(CopyrightText) * scale;
		float startX = DisplayConfiguration.PortraitLogicalWidth / 2f - totalWidth / 2f;
		Vector2 position = new(startX, centerY - 7 * scale / 2f);
		VectorFont.DrawText(
			CopyrightText,
			position,
			scale,
			(start, end) => AddLine(lines, start, end,
				color, AttractTitleElement.Copyright, -1));
		AddCopyrightSymbol(lines, position, scale, color);
	}

	private static void AddCopyrightSymbol(
		List<AttractTitleVectorLine> lines,
		Vector2 position,
		float scale,
		Color color)
	{
		Vector2[] outline =
		[
			new(1, 0),
			new(4, 0),
			new(5, 1),
			new(5, 6),
			new(4, 7),
			new(1, 7),
			new(0, 6),
			new(0, 1),
			new(1, 0)
		];
		Vector2[] letter =
		[
			new(3.5f, 2),
			new(3, 1.5f),
			new(2, 1.5f),
			new(1.5f, 2),
			new(1.5f, 5),
			new(2, 5.5f),
			new(3, 5.5f),
			new(3.5f, 5)
		];
		AddPolyline(lines, position, scale, outline, color);
		AddPolyline(lines, position, scale, letter, color);
	}

	private static void AddPolyline(
		List<AttractTitleVectorLine> lines,
		Vector2 position,
		float scale,
		IReadOnlyList<Vector2> points,
		Color color)
	{
		for (int index = 1; index < points.Count; index++)
			AddLine(lines,
				position + points[index - 1] * scale,
				position + points[index] * scale,
				color, AttractTitleElement.Copyright, -1);
	}

	private static void AddLine(
		List<AttractTitleVectorLine> lines,
		Vector2 start,
		Vector2 end,
		Color color,
		AttractTitleElement element,
		int layerIndex) =>
		lines.Add(new AttractTitleVectorLine(start, end, color, element, layerIndex));

	private static Vector2 Transform(Vector2 point, float scale, Vector2 origin) =>
		origin + new Vector2(point.X * scale, -point.Y * scale);

	private static void AdvanceLogoState(ref int lower, ref int upper)
	{
		if (lower >= 0x30)
			lower--;
		if (lower >= LogoUpperExtentDecayStart)
			return;

		upper--;
		if (upper < lower)
			upper = lower;
	}
}
