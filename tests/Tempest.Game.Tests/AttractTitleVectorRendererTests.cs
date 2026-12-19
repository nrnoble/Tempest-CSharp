using Tempest.Game.AttractMode;
using Tempest.Game.Rendering;
using Raylib_cs;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class AttractTitleVectorRendererTests
{
	[Fact]
	public void RomGeometryDefinesRectangleAndSevenLetterLogo()
	{
		Assert.Equal(4, RomTitleGeometry.RectangleStrokes.Count);
		Assert.Equal("TEMPEST", string.Concat(
			RomTitleGeometry.LogoLetters.Select(letter => letter.Geometry.Letter)));
		Assert.Equal(34, RomTitleGeometry.LogoStrokeCount);
		Assert.Same(RomTitleGeometry.LogoLetters[0].Geometry,
			RomTitleGeometry.LogoLetters[6].Geometry);
		Assert.Same(RomTitleGeometry.LogoLetters[1].Geometry,
			RomTitleGeometry.LogoLetters[4].Geometry);
		Assert.All(RomTitleGeometry.LogoLetters.SelectMany(letter => letter.Geometry.Strokes),
			stroke => Assert.NotEqual(stroke.Start, stroke.End));
	}

	[Theory]
	[InlineData(0, AttractTitleStage.RectangleContraction)]
	[InlineData(59, AttractTitleStage.RectangleContraction)]
	[InlineData(60, AttractTitleStage.LogoExpansion)]
	[InlineData(398, AttractTitleStage.LogoExpansion)]
	[InlineData(399, AttractTitleStage.LayerConvergence)]
	[InlineData(494, AttractTitleStage.LayerConvergence)]
	[InlineData(495, AttractTitleStage.FinalOutline)]
	[InlineData(500, AttractTitleStage.FinalOutline)]
	public void AnimationUsesTheExpectedStageOrder(
		int tick,
		AttractTitleStage expectedStage)
	{
		Assert.Equal(expectedStage, AttractTitleVectorRenderer.GetStage(tick));
		AttractTitleVectorLine[] geometry = GetGeometry(
			AttractTitleVectorRenderer.Render(tick));

		AttractTitleElement expectedElement =
			expectedStage == AttractTitleStage.RectangleContraction
				? AttractTitleElement.Rectangle
				: AttractTitleElement.Logo;
		Assert.All(geometry, line => Assert.Equal(expectedElement, line.Element));
	}

	[Fact]
	public void RomScaleRangesAdvanceFromRectangleThroughNaturalConvergence()
	{
		AttractTitleAnimationState initialRectangle =
			AttractTitleVectorRenderer.GetAnimationState(0);
		AttractTitleAnimationState lateRectangle =
			AttractTitleVectorRenderer.GetAnimationState(59);
		AttractTitleAnimationState initialLogo =
			AttractTitleVectorRenderer.GetAnimationState(60);
		AttractTitleAnimationState convergence =
			AttractTitleVectorRenderer.GetAnimationState(399);
		AttractTitleAnimationState terminal =
			AttractTitleVectorRenderer.GetAnimationState(495);

		Assert.Equal((0x18, 0x19),
			(initialRectangle.LowerScaleExtent, initialRectangle.UpperScaleExtent));
		Assert.True(lateRectangle.LowerScaleExtent >
			initialRectangle.LowerScaleExtent);
		Assert.Equal((0xA0, 0xA0),
			(initialLogo.LowerScaleExtent, initialLogo.UpperScaleExtent));
		Assert.Equal(0x2F, convergence.LowerScaleExtent);
		Assert.True(convergence.UpperScaleExtent > convergence.LowerScaleExtent);
		Assert.Equal((0x2F, 0x2F),
			(terminal.LowerScaleExtent, terminal.UpperScaleExtent));
		Assert.True(terminal.IsComplete);
	}

	[Fact]
	public void RectangleContractsAndLogoExpandsThenConverges()
	{
		AttractTitleVectorLine[] earlyRectangle = GetGeometry(
			AttractTitleVectorRenderer.Render(0));
		AttractTitleVectorLine[] lateRectangle = GetGeometry(
			AttractTitleVectorRenderer.Render(59));
		float earlyWidth = GetWidth(earlyRectangle);
		float lateWidth = GetWidth(lateRectangle);
		Assert.True(earlyWidth > lateWidth);
		Assert.Equal(4, earlyRectangle.Length);
		Assert.Equal(12, lateRectangle.Length);

		AttractTitleVectorLine[] earlyLogo = GetGeometry(
			AttractTitleVectorRenderer.Render(60));
		AttractTitleVectorLine[] convergingLogo = GetGeometry(
			AttractTitleVectorRenderer.Render(399));
		AttractTitleVectorLine[] finalLogo = GetGeometry(
			AttractTitleVectorRenderer.Render(495));
		Assert.True(GetWidth(convergingLogo) > GetWidth(earlyLogo));
		Assert.True(GetWidth(finalLogo) > GetWidth(convergingLogo) * .9f);
		Assert.Equal(RomTitleGeometry.LogoStrokeCount, earlyLogo.Length);
		Assert.True(convergingLogo.Length > finalLogo.Length);
		Assert.Equal(RomTitleGeometry.LogoStrokeCount, finalLogo.Length);
	}

	[Theory]
	[InlineData(0)]
	[InlineData(59)]
	[InlineData(60)]
	[InlineData(200)]
	[InlineData(398)]
	[InlineData(399)]
	[InlineData(494)]
	[InlineData(495)]
	[InlineData(500)]
	public void RenderedFramesAreFiniteBoundedDeterministicAndNonDegenerate(int tick)
	{
		AttractTitleVectorLine[] first =
			AttractTitleVectorRenderer.Render(tick).ToArray();
		AttractTitleVectorLine[] second =
			AttractTitleVectorRenderer.Render(tick).ToArray();

		Assert.Equal(first, second);
		Assert.InRange(first.Length, 40, 700);
		Assert.All(first, line =>
		{
			Assert.NotEqual(line.Start, line.End);
			AssertFiniteAndBounded(line.Start.X, DisplayConfiguration.PortraitLogicalWidth);
			AssertFiniteAndBounded(line.Start.Y, DisplayConfiguration.PortraitLogicalHeight);
			AssertFiniteAndBounded(line.End.X, DisplayConfiguration.PortraitLogicalWidth);
			AssertFiniteAndBounded(line.End.Y, DisplayConfiguration.PortraitLogicalHeight);
		});
	}

	[Fact]
	public void LayerOrderingAndColorsRemainStableWithinEachRenderedFrame()
	{
		AttractTitleVectorLine[] lines = GetGeometry(
			AttractTitleVectorRenderer.Render(300));
		int[] layerIndices = lines.Select(line => line.LayerIndex)
			.Distinct()
			.ToArray();

		Assert.Equal(Enumerable.Range(0, layerIndices.Length), layerIndices);
		Assert.True(layerIndices.Length > 4);
		Assert.Single(lines.Where(line => line.LayerIndex == 0)
			.Select(line => line.Color)
			.Distinct());
		Assert.Equal(
			lines.Where(line => line.LayerIndex == 0).Select(line => line.Color).Distinct(),
			AttractTitleVectorRenderer.Render(300)
				.Where(line => line.LayerIndex == 0)
				.Select(line => line.Color)
				.Distinct());
	}

	[Fact]
	public void FinalFrameIsOneLargeWhiteRomLogoWithWhiteCopyright()
	{
		AttractTitleVectorLine[] geometry = GetGeometry(
			AttractTitleVectorRenderer.Render(495));
		AttractTitleVectorLine[] copyright = GetCopyright(
			AttractTitleVectorRenderer.Render(495));
		float finalWidth = GetWidth(geometry);
		float previousCandidateMaximumScale = .4f;
		float previousCandidateWidth =
			(GetLogoMaximumX() - GetLogoMinimumX()) * previousCandidateMaximumScale;

		Assert.Equal(RomTitleGeometry.LogoStrokeCount, geometry.Length);
		Assert.Single(geometry.Select(line => line.LayerIndex).Distinct());
		Assert.All(geometry, line => Assert.Equal(Color.White, line.Color));
		Assert.All(copyright, line => Assert.Equal(Color.White, line.Color));
		Assert.True(finalWidth > previousCandidateWidth * 1.1f);
		Assert.InRange(geometry.Min(line => MathF.Min(line.Start.Y, line.End.Y)), 150, 260);
		Assert.InRange(geometry.Max(line => MathF.Max(line.Start.Y, line.End.Y)), 200, 320);
		Assert.InRange(copyright.Min(line => MathF.Min(line.Start.Y, line.End.Y)), 500, 530);
		Assert.InRange(copyright.Max(line => MathF.Max(line.Start.Y, line.End.Y)), 520, 540);
	}

	[Fact]
	public void TerminalPresentationRemainsIdenticalThroughoutFinalWhiteTitleHold()
	{
		const int terminalTick = 495;
		AttractTitleVectorLine[] terminal =
			AttractTitleVectorRenderer.Render(terminalTick).ToArray();

		Assert.NotEmpty(terminal);
		for (int tick = terminalTick;
			tick < terminalTick + AttractFlowCoordinator.FinalWhiteTitleHoldTicks;
			tick++)
		{
			Assert.Equal(terminal, AttractTitleVectorRenderer.Render(tick));
		}

		Assert.All(terminal, line =>
			Assert.Equal(Color.White, line.Color));
		Assert.False(AttractTitleVectorRenderer.Render(terminalTick).All(line =>
			line.Element == AttractTitleElement.Copyright));
	}

	[Fact]
	public void CopyrightPositionIsStableAndBecomesWhiteOnlyAtCompletion()
	{
		const string requiredText = AttractTitleVectorRenderer.CopyrightText;
		AttractTitleVectorLine[] early = GetCopyright(
			AttractTitleVectorRenderer.Render(0));
		AttractTitleVectorLine[] late = GetCopyright(
			AttractTitleVectorRenderer.Render(495));

		Assert.Equal("© MCMLXXX ATARI", requiredText);
		Assert.NotEmpty(early);
		Assert.Equal(
			early.Select(line => (line.Start, line.End)),
			late.Select(line => (line.Start, line.End)));
		Assert.DoesNotContain(early, line =>
			line.Start.Y < 500 || line.End.Y < 500);
		Assert.All(early, line => Assert.Equal(-1, line.LayerIndex));
		Assert.All(early, line => Assert.Equal(Color.Green, line.Color));
		Assert.All(late, line => Assert.Equal(Color.White, line.Color));
	}

	[Fact]
	public void CompletionComesFromTerminalRomStateRatherThanA500TickDuration()
	{
		Assert.False(AttractTitleVectorRenderer.IsComplete(494));
		Assert.True(AttractTitleVectorRenderer.IsComplete(495));
		Assert.True(AttractTitleVectorRenderer.IsComplete(10_000));
		Assert.Null(typeof(AttractFlowCoordinator).GetField("TitleTicks"));
		Assert.Null(typeof(AttractTitleVectorRenderer).GetField("TitleTicks"));
		Assert.Null(typeof(RequiredAttractAssets).GetProperty("TitlePath"));
		Assert.DoesNotContain(typeof(AttractTitleVectorRenderer).Assembly.GetTypes(),
			type => type.Name == "PngAttractTitleRenderer");
	}

	[Fact]
	public void TitleRendererInterfaceReceivesElapsedTicksAndOwnsNoRaylibResources()
	{
		System.Reflection.MethodInfo draw = typeof(IAttractTitleRenderer)
			.GetMethod(nameof(IAttractTitleRenderer.Draw))!;

		Assert.Equal(typeof(int), draw.GetParameters()[0].ParameterType);
		AttractTitleVectorRenderer renderer = new();
		renderer.Dispose();
		renderer.Dispose();

		Assert.Throws<ObjectDisposedException>(() => renderer.Draw(0));
	}

	[Fact]
	public void AssetCatalogLoadsFourRecordingsWithoutTitlePng()
	{
		string sourceDirectory = Path.Combine(AppContext.BaseDirectory, "AttractMode");
		string directory = Path.Combine(
			Path.GetTempPath(), $"tempest-attract-vector-{Guid.NewGuid():N}");
		Directory.CreateDirectory(directory);
		try
		{
			foreach (string source in Directory.EnumerateFiles(sourceDirectory, "*.json"))
				File.Copy(source, Path.Combine(directory, Path.GetFileName(source)));

			RequiredAttractAssets assets =
				AttractDemonstrationCatalog.LoadRequired(directory);

			Assert.Equal(4, assets.Demonstrations.Count);
			Assert.Empty(Directory.EnumerateFiles(directory, "*.png"));
		}
		finally
		{
			Directory.Delete(directory, recursive: true);
		}
	}

	private static AttractTitleVectorLine[] GetGeometry(
		IReadOnlyList<AttractTitleVectorLine> lines) =>
		lines.Where(line => line.Element != AttractTitleElement.Copyright).ToArray();

	private static AttractTitleVectorLine[] GetCopyright(
		IReadOnlyList<AttractTitleVectorLine> lines) =>
		lines.Where(line => line.Element == AttractTitleElement.Copyright).ToArray();

	private static float GetWidth(IReadOnlyList<AttractTitleVectorLine> lines) =>
		lines.Max(line => MathF.Max(line.Start.X, line.End.X)) -
		lines.Min(line => MathF.Min(line.Start.X, line.End.X));

	private static float GetLogoMinimumX() =>
		RomTitleGeometry.LogoLetters
			.SelectMany(letter => letter.Geometry.Strokes.SelectMany(stroke =>
				new[] { stroke.Start.X, stroke.End.X })
				.Select(x => x + letter.Origin.X))
			.Min();

	private static float GetLogoMaximumX() =>
		RomTitleGeometry.LogoLetters
			.SelectMany(letter => letter.Geometry.Strokes.SelectMany(stroke =>
				new[] { stroke.Start.X, stroke.End.X })
				.Select(x => x + letter.Origin.X))
			.Max();

	private static void AssertFiniteAndBounded(float value, float upperBound)
	{
		Assert.True(float.IsFinite(value));
		Assert.InRange(value, 0, upperBound);
	}
}
