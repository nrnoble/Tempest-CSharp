using System.Numerics;
using Raylib_cs;
using Tempest.Game.AttractMode;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class AttractGameplayHudVectorTests
{
	[Fact]
	public void PressStartUsesExistingVectorFontTextColorAndCenteredPosition()
	{
		List<(Vector2 Start, Vector2 End)> expected = [];
		VectorFont.DrawCenteredText(
			AttractGameplayHudVector.PressStartText,
			AttractGameplayHudVector.GetPressStartCenter(
				PresentationMode.ExperimentalPortrait),
			AttractGameplayHudVector.PressStartGlyphScale,
			(start, end) => expected.Add((start, end)));

		AtariHudLine[] actual = AttractGameplayHudVector.RenderPressStart(
			PresentationMode.ExperimentalPortrait).ToArray();

		Assert.Equal("PRESS START", AttractGameplayHudVector.PressStartText);
		Assert.NotEmpty(actual);
		Assert.Equal(expected.Count, actual.Length);
		Assert.Equal(
			expected.Select(line => (line.Start, line.End)),
			actual.Select(line => (line.Start, line.End)));
		Assert.All(actual, line =>
			Assert.Equal(Color.Red, line.Color));
		Assert.Equal(
			AttractGameplayHudVector.GetPressStartCenter(
				PresentationMode.ExperimentalPortrait).X,
			(actual.Min(line => line.Start.X < line.End.X
				? line.Start.X : line.End.X) +
			 actual.Max(line => line.Start.X > line.End.X
				? line.Start.X : line.End.X)) / 2f);
	}

	[Fact]
	public void PressStartIsStableBelowHudInformationAndAboveTubeWithinPortrait()
	{
		AtariHudLine[] prompt = AttractGameplayHudVector.RenderPressStart(
			PresentationMode.ExperimentalPortrait).ToArray();
		float promptTop = prompt.Min(line => MathF.Min(line.Start.Y, line.End.Y));
		float promptBottom = prompt.Max(line => MathF.Max(line.Start.Y, line.End.Y));

		Assert.True(promptTop > AtariHudVector.ScoreBaselineY);
		Assert.True(promptTop > AtariHudVector.LevelBaselineY);
		Assert.True(promptTop > AtariHudVector.SecondaryBaselineY);
		Assert.True(promptBottom < VectorRenderer.DevelopmentPortraitGuideTopY);
		Assert.All(prompt, line =>
		{
			Assert.InRange(line.Start.X, 0, DisplayConfiguration.PortraitLogicalWidth);
			Assert.InRange(line.End.X, 0, DisplayConfiguration.PortraitLogicalWidth);
			Assert.InRange(line.Start.Y, 0, DisplayConfiguration.PortraitLogicalHeight);
			Assert.InRange(line.End.Y, 0, DisplayConfiguration.PortraitLogicalHeight);
		});

		Assert.Equal(
			prompt,
			AttractGameplayHudVector.RenderPressStart(
				PresentationMode.ExperimentalPortrait));
	}
}
