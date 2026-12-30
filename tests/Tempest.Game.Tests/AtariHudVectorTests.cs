using System.Numerics;
using System.Reflection;
using Raylib_cs;
using Tempest.Game.Leaderboard;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Tempest.Game.Gameplay;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class AtariHudVectorTests
{
	[Fact]
	public void FuseballPopupUsesAcceptedDigitGeometryAndDeterministicCenteredBounds()
	{
		FuseballScorePopup popup = new(3, 320, 1000);
		IReadOnlyList<AtariHudLine> first = AtariHudVector.RenderCenteredText(
			popup.Points.ToString(), new Vector2(400, 500), popup.AtariGlyphScale, Color.White);
		IReadOnlyList<AtariHudLine> second = AtariHudVector.RenderCenteredText(
			popup.Points.ToString(), new Vector2(400, 500), popup.AtariGlyphScale, Color.White);

		Assert.Equal(first, second);
		Assert.NotEmpty(first);
		Assert.All(first, line =>
		{
			Assert.True(float.IsFinite(line.Start.X));
			Assert.True(float.IsFinite(line.Start.Y));
			Assert.True(float.IsFinite(line.End.X));
			Assert.True(float.IsFinite(line.End.Y));
		});
		Assert.NotEqual(AtariHudVector.HudGlyphScale, popup.AtariGlyphScale);
		Assert.True(popup.AtariGlyphScale > 0);
		Assert.Equal(30, popup.RemainingTicks);
	}

	[Fact]
	public void FuseballPopupDigitOneRemainsOneAcceptedVerticalStroke()
	{
		IReadOnlyList<AtariHudLine> lines = AtariHudVector.RenderCenteredText(
			"1", new Vector2(400, 500), 0.5f, Color.White);

		AtariHudLine line = Assert.Single(lines);
		Assert.Equal(line.Start.X, line.End.X);
		Assert.True(line.Start.Y > line.End.Y);
	}

	[Fact]
	public void FuseballPopupMultiDigitTextKeepsDigitOrderAndOnlyDecimalDigits()
	{
		IReadOnlyList<AtariHudLine> lines = AtariHudVector.RenderCenteredText(
			"123", new Vector2(400, 500), 0.5f, Color.White);
		Assert.Contains(lines, line => line.Start.X < 400 &&
			line.End.X < 400);
		Assert.Contains(lines, line => line.Start.X > 400 &&
			line.End.X > 400);
		Assert.Throws<ArgumentException>(() =>
			AtariHudVector.RenderCenteredText(
				"A", new Vector2(400, 500), 0.5f, Color.White));
	}
	[Theory]
	[InlineData(0, "     0")]
	[InlineData(930, "   930")]
	[InlineData(38930, " 38930")]
	[InlineData(123456, "123456")]
	[InlineData(int.MaxValue, "483647")]
	public void ScoreUsesFixedRightJustifiedSixPositionField(int score, string expected)
	{
		Assert.Equal(expected.ToCharArray(), AtariHudVector.FormatFixedSixPositionScore(score));
	}

	[Theory]
	[InlineData(5, "     5")]
	[InlineData(10, "    10")]
	[InlineData(930, "   930")]
	public void PositiveScoresRemainRightJustifiedWithoutExtraLeadingZeroes(
		int score,
		string expected)
	{
		Assert.Equal(expected.ToCharArray(),
			AtariHudVector.FormatFixedSixPositionScore(score));
	}

	[Fact]
	public void DigitOneRendersOnlyOneVerticalSegment()
	{
		LevelConfiguration configuration =
			LevelProgression.GetProductionLevel(1) ??
			throw new InvalidOperationException("Level 1 configuration is unavailable.");
		TempestGame game = new(configuration, random: new Random(1));
		game.Score.Add(1);

		IReadOnlyList<AtariHudLine> scoreLines = AtariHudVector.Render(game)
			.Where(line => line.Color == AtariHudVector.ScoreColor)
			.Where(line =>
				(line.Start.X >= AtariHudVector.ScoreRight - 24 * AtariHudVector.HudGlyphScale &&
				 line.Start.X <= AtariHudVector.ScoreRight) ||
				(line.End.X >= AtariHudVector.ScoreRight - 24 * AtariHudVector.HudGlyphScale &&
				 line.End.X <= AtariHudVector.ScoreRight))
			.Where(line =>
				(line.Start.Y >= AtariHudVector.ScoreBaselineY -
					24 * AtariHudVector.HudGlyphScale &&
				 line.Start.Y <= AtariHudVector.ScoreBaselineY) ||
				(line.End.Y >= AtariHudVector.ScoreBaselineY -
					24 * AtariHudVector.HudGlyphScale &&
				 line.End.Y <= AtariHudVector.ScoreBaselineY))
			.ToArray();

		AtariHudLine line = Assert.Single(scoreLines);
		Assert.Equal(line.Start.X, line.End.X);
		Assert.True(line.Start.Y > line.End.Y);
	}

	[Fact]
	public void AcceptedAtariHudDefaultsAreEncodedExactly()
	{
		Assert.Equal(192.5f, AtariHudVector.ScoreRight);
		Assert.Equal(75f, AtariHudVector.ScoreBaselineY);
		Assert.Equal(1.50f, AtariHudVector.HudGlyphScale);
		Assert.Equal(316f, AtariHudVector.InitialsStartX);
		Assert.Equal(75f, AtariHudVector.LevelBaselineY);
		Assert.Equal(100f, AtariHudVector.ReserveLifeBaselineY);
	}

	[Fact]
	public void ScoreAndLevelRenderLiveStateDeterministicallyAndDoNotMutateGameplay()
	{
		LevelConfiguration configuration =
			LevelProgression.GetDirectStartLevel(10) ??
			throw new InvalidOperationException("Level 10 configuration is unavailable.");
		TempestGame game = new(configuration, random: new Random(1));
		game.Score.Add(4820);
		game.Player.Lives = 3;
		int scoreBefore = game.Score.Score;
		int livesBefore = game.Player.Lives;
		int levelBefore = game.CurrentLevel.Configuration.DisplayedLevel;

		IReadOnlyList<AtariHudLine> first = AtariHudVector.Render(game);
		IReadOnlyList<AtariHudLine> second = AtariHudVector.Render(game);

		Assert.Equal(first, second);
		Assert.NotEmpty(first);
		Assert.All(first, line =>
		{
			Assert.True(float.IsFinite(line.Start.X));
			Assert.True(float.IsFinite(line.Start.Y));
			Assert.True(float.IsFinite(line.End.X));
			Assert.True(float.IsFinite(line.End.Y));
		});
		Assert.Equal(scoreBefore, game.Score.Score);
		Assert.Equal(livesBefore, game.Player.Lives);
		Assert.Equal(levelBefore, game.CurrentLevel.Configuration.DisplayedLevel);
		Assert.Contains(first, line => line.Color.R == Color.Green.R &&
			line.Color.G == Color.Green.G && line.Color.B == Color.Green.B);
		Assert.Contains(first, line => line.Color.R == Color.Blue.R &&
			line.Color.G == Color.Blue.G && line.Color.B == Color.Blue.B);
		Assert.Contains(first, line => line.Color.R == Color.Yellow.R &&
			line.Color.G == Color.Yellow.G && line.Color.B == Color.Yellow.B);
	}

	[Fact]
	public void DirectLevelFifteenRendersItsDisplayedNumberInTheHud()
	{
		TempestGame game = new(startingProductionLevel: 15);

		Assert.Equal("15", new string(AtariHudVector.FormatFixedTwoPositionLevel(
			game.CurrentLevel.Configuration.DisplayedLevel)));
		Assert.Contains(AtariHudVector.Render(game),
			line => line.Color == AtariHudVector.LevelColor);
	}

	[Theory]
	[InlineData(3, 2)]
	[InlineData(1, 0)]
	[InlineData(0, 0)]
	[InlineData(27, 25)]
	public void ReserveLifeCountExcludesActiveBlasterAndCapsDisplay(int lives, int expected)
	{
		Assert.Equal(expected, AtariHudVector.GetReserveLifeCount(lives));
	}

	[Fact]
	public void ReserveLifeSymbolsStayLeftJustifiedBoundedAndDoNotChangeLives()
	{
		LevelConfiguration configuration =
			LevelProgression.GetProductionLevel(1) ??
			throw new InvalidOperationException("Level 1 configuration is unavailable.");
		TempestGame game = new(configuration, random: new Random(1));
		game.Player.Lives = 27;
		int livesBefore = game.Player.Lives;
		IReadOnlyList<AtariHudLine> lines = AtariHudVector.Render(game);

		IEnumerable<AtariHudLine> reserveLines = lines.Where(line =>
			line.Color.R == AtariHudVector.ReserveLifeColor.R &&
			line.Color.G == AtariHudVector.ReserveLifeColor.G &&
			line.Color.B == AtariHudVector.ReserveLifeColor.B);
		Assert.Equal(25 * 8, reserveLines.Count());
		Assert.Equal(livesBefore, game.Player.Lives);
		Assert.All(lines, line =>
		{
			Assert.InRange(line.Start.X, 0, DisplayConfiguration.PortraitLogicalWidth);
			Assert.InRange(line.Start.Y, 0, DisplayConfiguration.PortraitLogicalHeight);
			Assert.InRange(line.End.X, 0, DisplayConfiguration.PortraitLogicalWidth);
			Assert.InRange(line.End.Y, 0, DisplayConfiguration.PortraitLogicalHeight);
		});
		float firstStartX = reserveLines.Min(line => line.Start.X);
		Assert.True(firstStartX >= AtariHudVector.ReserveLifeStartX - 25);
	}

	[Theory]
	[InlineData(1, "1")]
	[InlineData(7, "7")]
	[InlineData(9, "9")]
	[InlineData(10, "10")]
	[InlineData(16, "16")]
	[InlineData(99, "99")]
	public void LevelUsesFixedTwoPositionLiveFormatting(int level, string expected)
	{
		Assert.Equal(expected.ToCharArray(),
			AtariHudVector.FormatFixedTwoPositionLevel(level));
	}

	[Fact]
	public void HighScoreAndInitialsAreFixedAndUppercase()
	{
		AtariHudLine[] lines = AtariHudVector.Render(
			new TempestGame(
				LevelProgression.GetProductionLevel(1) ??
				throw new InvalidOperationException("Level 1 configuration is unavailable."),
				random: new Random(1))).ToArray();

		Assert.Contains(lines, line => line.Color == AtariHudVector.HighScoreColor);
		Assert.Contains(lines, line => line.Color == AtariHudVector.InitialsColor);
	}

	[Fact]
	public void HudUsesIndependentPortraitLayoutScalesAndStableFieldAnchors()
	{
		Assert.True(AtariHudVector.HudGlyphScale > AtariHudVector.HighScoreGlyphScale);
		Assert.True(AtariHudVector.HudGlyphScale > AtariHudVector.InitialsGlyphScale);
		Assert.True(AtariHudVector.ReserveLifeScale > 0.35f);
		Assert.Equal(
			AtariHudVector.InitialsStartX,
			AtariHudVector.LevelStartX +
			(AtariHudVector.LevelFieldPositions - 1) * AtariHudVector.DigitAdvance *
			AtariHudVector.LevelGlyphScale +
			AtariHudVector.DigitAdvance * AtariHudVector.HighScoreGlyphScale +
			AtariHudVector.HighScoreInitialsGap);
		Assert.True(AtariHudVector.LevelBaselineY > AtariHudVector.SecondaryBaselineY);
		Assert.True(AtariHudVector.ReserveLifeBaselineY > AtariHudVector.ScoreBaselineY);
	}

	[Theory]
	[InlineData(93)]
	[InlineData(24_265)]
	[InlineData(123_456)]
	public void HighScoreRightmostDigitAlignsWithLevelRightmostDigitForAnyLength(int score)
	{
		TempestGame game = new(startingProductionLevel: 1);
		AtariHudLine[] lines = AtariHudVector.Render(
			game,
			new AtariHudCalibrationOptions(),
			new LeaderboardEntry(score, "NRN")).ToArray();

		float highRight = lines
			.Where(line => line.Color == AtariHudVector.HighScoreColor)
			.Where(line =>
				MathF.Abs(line.Start.Y - AtariHudVector.SecondaryBaselineY) < 0.001f ||
				MathF.Abs(line.End.Y - AtariHudVector.SecondaryBaselineY) < 0.001f)
			.Where(line =>
				MathF.Max(line.Start.X, line.End.X) <
				AtariHudVector.InitialsStartX)
			.Max(line => MathF.Max(line.Start.X, line.End.X));
		float levelRightmostDigitCenter = lines
			.Where(line => line.Color == AtariHudVector.LevelColor)
			.Average(line => (line.Start.X + line.End.X) / 2);

		float expectedLastDigitCenter =
			AtariHudVector.LevelStartX +
			(AtariHudVector.LevelFieldPositions - 1) * AtariHudVector.DigitAdvance *
			AtariHudVector.LevelGlyphScale +
			8 * AtariHudVector.LevelGlyphScale;
		Assert.Equal(expectedLastDigitCenter, levelRightmostDigitCenter);
		Assert.Equal(
			expectedLastDigitCenter + 8 * AtariHudVector.HighScoreGlyphScale,
			highRight);
	}

	[Fact]
	public void HighScoreInitialsHaveVisibleVectorSpacing()
	{
		TempestGame game = new(startingProductionLevel: 1);
		AtariHudLine[] secondaryLines = AtariHudVector.Render(
			game,
			new AtariHudCalibrationOptions(),
			new LeaderboardEntry(24_265, "NRN"))
			.Where(line => line.Color == AtariHudVector.HighScoreColor)
			.Where(line =>
				line.Start.Y <= AtariHudVector.SecondaryBaselineY &&
				line.End.Y <= AtariHudVector.SecondaryBaselineY)
			.ToArray();

		float highScoreRight = secondaryLines
			.Where(line => line.Start.X < AtariHudVector.InitialsStartX &&
				line.End.X < AtariHudVector.InitialsStartX)
			.Max(line => MathF.Max(line.Start.X, line.End.X));
		float initialsLeft = secondaryLines
			.Where(line => line.Start.X >= AtariHudVector.InitialsStartX ||
				line.End.X >= AtariHudVector.InitialsStartX)
			.Min(line => MathF.Min(line.Start.X, line.End.X));

		Assert.True(initialsLeft - highScoreRight >=
			AtariHudVector.HighScoreInitialsGap *
			AtariHudVector.HighScoreGlyphScale /
			AtariHudVector.HighScoreGlyphScale);
	}

	[Fact]
	public void ActiveScoreUsesCorrectedLeftHandAnchor()
	{
		TempestGame game = new(startingProductionLevel: 1);
		AtariHudLine[] activeScore = AtariHudVector.Render(
			game,
			new AtariHudCalibrationOptions(),
			new LeaderboardEntry(24_265, "NRN"))
			.Where(line => line.Color == AtariHudVector.ScoreColor)
			.Where(line =>
				MathF.Abs(line.Start.Y - AtariHudVector.ScoreBaselineY) < 0.001f ||
				MathF.Abs(line.End.Y - AtariHudVector.ScoreBaselineY) < 0.001f)
			.ToArray();

		Assert.NotEmpty(activeScore);
		Assert.Equal(
			AtariHudVector.ScoreRight,
			activeScore.Max(line => MathF.Max(line.Start.X, line.End.X)));
		Assert.True(AtariHudVector.ScoreRight < AtariHudVector.LevelStartX);
	}

	[Fact]
	public void ScoreRightJustificationIsStableWhenScoreGrows()
	{
		LevelConfiguration configuration =
			LevelProgression.GetProductionLevel(1) ??
			throw new InvalidOperationException("Level 1 configuration is unavailable.");

		TempestGame lowGame = new(configuration, random: new Random(1));
		lowGame.Score.Add(930);
		TempestGame highGame = new(configuration, random: new Random(1));
		highGame.Score.Add(123456);

		IReadOnlyList<AtariHudLine> lowLines = AtariHudVector.Render(lowGame);
		IReadOnlyList<AtariHudLine> highLines = AtariHudVector.Render(highGame);
		float lowScoreRight = lowLines
			.Where(line => line.Color == AtariHudVector.ScoreColor)
			.Where(line => MathF.Abs(line.Start.Y - AtariHudVector.ScoreBaselineY) < 0.001f ||
				MathF.Abs(line.End.Y - AtariHudVector.ScoreBaselineY) < 0.001f)
			.Max(line => MathF.Max(line.Start.X, line.End.X));
		float highScoreRight = highLines
			.Where(line => line.Color == AtariHudVector.ScoreColor)
			.Where(line => MathF.Abs(line.Start.Y - AtariHudVector.ScoreBaselineY) < 0.001f ||
				MathF.Abs(line.End.Y - AtariHudVector.ScoreBaselineY) < 0.001f)
			.Max(line => MathF.Max(line.Start.X, line.End.X));

		Assert.Equal(AtariHudVector.ScoreRight, lowScoreRight);
		Assert.Equal(AtariHudVector.ScoreRight, highScoreRight);
		Assert.True(lowLines.Where(line => line.Color == AtariHudVector.ScoreColor)
			.Where(line => MathF.Abs(line.Start.Y - AtariHudVector.ScoreBaselineY) < 0.001f ||
				MathF.Abs(line.End.Y - AtariHudVector.ScoreBaselineY) < 0.001f)
			.Min(line => MathF.Min(line.Start.X, line.End.X)) >
			highLines.Where(line => line.Color == AtariHudVector.ScoreColor)
				.Where(line => MathF.Abs(line.Start.Y - AtariHudVector.ScoreBaselineY) < 0.001f ||
					MathF.Abs(line.End.Y - AtariHudVector.ScoreBaselineY) < 0.001f)
				.Min(line => MathF.Min(line.Start.X, line.End.X)));
	}

	[Fact]
	public void PortraitDevelopmentDiagnosticsUseHostLeftApplicationArea()
	{
		Assert.True(DisplayConfiguration.DevelopmentDiagnosticHostLeft > 0);
		Assert.True(DisplayConfiguration.DevelopmentDiagnosticHostLeft <
			DisplayConfiguration.PortraitViewportLeft);
		Assert.True(DisplayConfiguration.DevelopmentDiagnosticHostLeft + 12 <
			DisplayConfiguration.PortraitViewportLeft);
	}

	[Fact]
	public void PortraitDevelopmentDiagnosticsUseVectorLetteringOutsideViewport()
	{
		TempestGame game = new(tankerTest: true);
		VectorRenderer renderer = new(game);

		IReadOnlyList<PresentationTextVectorLine> lines =
			renderer.RenderPortraitDevelopmentDiagnostics();
		IReadOnlyList<string> expectedText =
		[
			.. renderer.GetWaveHudLines(),
			"Lives: 3",
			"GAME TIME:",
			"00:00:00",
			"LEVEL TIME:",
			"Speed: 100%"
		];

		Assert.NotEmpty(lines);
		Assert.Equal(expectedText, lines.Select(line => line.Text).Distinct());
		Assert.All(lines, line =>
		{
			Assert.True(line.Start.X >=
				DisplayConfiguration.DevelopmentDiagnosticHostLeft);
			Assert.True(line.End.X >=
				DisplayConfiguration.DevelopmentDiagnosticHostLeft);
			Assert.True(line.Start.X <
				DisplayConfiguration.PortraitViewportLeft);
			Assert.True(line.End.X <
				DisplayConfiguration.PortraitViewportLeft);
		});
		Assert.All(
			lines.Where(line => line.Text.StartsWith("ORIGINAL ", StringComparison.Ordinal)),
			line => Assert.Equal(Color.Red, line.Color));
		Assert.All(
			lines.Where(line => line.Text.StartsWith("CARGO ", StringComparison.Ordinal)),
			line => Assert.Equal(Color.Magenta, line.Color));
		Assert.All(
			lines.Where(line => line.Text.StartsWith("ACTIVE ", StringComparison.Ordinal)),
			line => Assert.Equal(Color.Gray, line.Color));
	}

	[Theory]
	[InlineData(50)]
	[InlineData(100)]
	[InlineData(125)]
	public void PortraitDiagnosticsDisplayUpdatedWholeNumberGameplaySpeed(int percentage)
	{
		VectorRenderer renderer = new(new TempestGame());

		renderer.SetGameplaySpeedPercent(percentage);
		IReadOnlyList<string> renderedText =
			renderer.RenderPortraitDevelopmentDiagnostics()
				.Select(line => line.Text)
				.Distinct()
				.ToArray();

		Assert.Contains($"Speed: {percentage}%", renderedText);
	}

	[Fact]
	public void LivesDiagnosticReadsLiveGameStateAfterDeathAndBonusAward()
	{
		TempestGame game = new(startingLives: 5, bonusLifeInterval: 5_000);
		VectorRenderer renderer = new(game);

		Assert.Contains("Lives: 5", RenderedDiagnosticText(renderer));
		InvokeKillPlayer(game);
		for (int tick = 0; tick < TempestGame.PlayerDeathTicks; tick++)
			game.RunOneStep();
		Assert.Equal(4, game.Player.Lives);
		Assert.Contains("Lives: 4", RenderedDiagnosticText(renderer));

		game.Score.Add(5_000);
		Assert.Equal(5, game.Player.Lives);
		Assert.Contains("Lives: 5", RenderedDiagnosticText(renderer));
	}

	[Fact]
	public void LivesDiagnosticRespectsExplicitStartingLivesAndGameReplacement()
	{
		TempestGame initial = new(startingLives: 7);
		TempestGame replacement = new(startingLives: 2);
		VectorRenderer renderer = new(initial);

		Assert.Contains("Lives: 7", RenderedDiagnosticText(renderer));
		renderer.SetGame(replacement);
		Assert.Contains("Lives: 2", RenderedDiagnosticText(renderer));
		Assert.DoesNotContain("Lives: 7", RenderedDiagnosticText(renderer));
	}

	[Fact]
	public void LivesDiagnosticRemainsCurrentWhilePausedAndStepped()
	{
		TempestGame game = new(startingLives: 4);
		VectorRenderer renderer = new(game);
		bool paused = true;

		InvokeKillPlayer(game);
		Assert.True(paused);
		Assert.Contains("Lives: 4", RenderedDiagnosticText(renderer));

		for (int tick = 0; tick < TempestGame.PlayerDeathTicks; tick++)
		{
			Assert.Contains("Lives: 4", RenderedDiagnosticText(renderer));
			if (InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: true))
				game.RunOneStep();
		}

		Assert.True(paused);
		Assert.Equal(3, game.Player.Lives);
		Assert.Contains("Lives: 3", RenderedDiagnosticText(renderer));
	}

	[Fact]
	public void LivesAndSpeedDiagnosticsRemainOrderedWithoutOverlappingStatus()
	{
		VectorRenderer renderer = new(new TempestGame(level3Test: true));
		IReadOnlyList<PresentationTextVectorLine> lines =
			renderer.RenderPortraitDevelopmentDiagnostics();
		IEnumerable<PresentationTextVectorLine> livesLines =
			lines.Where(line => line.Text == "Lives: 3");
		IEnumerable<PresentationTextVectorLine> speedLines =
			lines.Where(line => line.Text == "Speed: 100%");
		IEnumerable<PresentationTextVectorLine> statusLines =
			lines.Where(line => line.Text == "LEVEL 3 MIXED WAVE TEST - DEVELOPMENT ONLY");

		Assert.NotEmpty(livesLines);
		Assert.NotEmpty(speedLines);
		Assert.NotEmpty(statusLines);
		float lowestLivesY = livesLines.Min(line =>
			MathF.Min(line.Start.Y, line.End.Y));
		float highestLivesY = livesLines.Max(line =>
			MathF.Max(line.Start.Y, line.End.Y));
		float lowestSpeedY = speedLines.Min(line =>
			MathF.Min(line.Start.Y, line.End.Y));
		float highestStatusY = statusLines.Max(line =>
			MathF.Max(line.Start.Y, line.End.Y));
		Assert.True(lowestLivesY > highestStatusY);
		Assert.True(lowestSpeedY > highestLivesY);
		Assert.True(lowestSpeedY > highestStatusY);
	}

	private static IReadOnlyList<string> RenderedDiagnosticText(VectorRenderer renderer) =>
		renderer.RenderPortraitDevelopmentDiagnostics()
			.Select(line => line.Text)
			.Distinct()
			.ToArray();

	private static void InvokeKillPlayer(TempestGame game) =>
		typeof(TempestGame).GetMethod(
			"KillPlayer",
			BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(game, null);

	[Fact]
	public void OmittedHudCalibrationPreservesEveryRefinedDefault()
	{
		AtariHudCalibrationOptions calibration = new();
		Assert.Equal(AtariHudVector.ScoreRight, calibration.ResolvedScoreRight);
		Assert.Equal(AtariHudVector.ScoreBaselineY, calibration.ResolvedScoreBaselineY);
		Assert.Equal(
			AtariHudVector.HudGlyphScale * AtariHudVector.DefaultScoreSizeMultiplier,
			calibration.ResolvedScoreScale);
		Assert.Equal(AtariHudVector.HighScoreStartX, calibration.ResolvedHighScoreStartX);
		Assert.Equal(AtariHudVector.SecondaryBaselineY, calibration.ResolvedHighScoreBaselineY);
		Assert.Equal(AtariHudVector.HighScoreGlyphScale, calibration.ResolvedHighScoreScale);
		Assert.Equal(AtariHudVector.LevelStartX, calibration.ResolvedLevelStartX);
		Assert.Equal(AtariHudVector.LevelBaselineY, calibration.ResolvedLevelBaselineY);
		Assert.Equal(AtariHudVector.LevelGlyphScale, calibration.ResolvedLevelScale);
		Assert.Equal(AtariHudVector.ReserveLifeStartX, calibration.ResolvedReserveLifeStartX);
		Assert.Equal(AtariHudVector.ReserveLifeBaselineY, calibration.ResolvedReserveLifeBaselineY);
		Assert.Equal(AtariHudVector.ReserveLifeScale, calibration.ResolvedReserveLifeScale);
		Assert.Equal(AtariHudVector.ReserveLifeAdvance, calibration.ResolvedReserveLifeAdvance);
	}

	[Fact]
	public void ScoreOverridesChangeOnlyStableRightEdgeBaselineAndScale()
	{
		LevelConfiguration configuration =
			LevelProgression.GetProductionLevel(1) ??
			throw new InvalidOperationException("Level 1 configuration is unavailable.");
		TempestGame game = new(configuration, random: new Random(1));
		game.Score.Add(930);
		IReadOnlyList<AtariHudLine> baseline = AtariHudVector.Render(game);
		IReadOnlyList<AtariHudLine> calibrated = AtariHudVector.Render(
			game,
			new AtariHudCalibrationOptions(
				ScoreRight: 250,
				ScoreBaselineY: 90,
				ScoreScale: 1.25f));

		IEnumerable<AtariHudLine> baselineScore = baseline.Where(line =>
			line.Color == AtariHudVector.ScoreColor);
		IEnumerable<AtariHudLine> calibratedScore = calibrated.Where(line =>
			line.Color == AtariHudVector.ScoreColor);
		Assert.Contains(calibratedScore, line =>
			MathF.Abs(line.Start.Y - 90) < 0.001f ||
			MathF.Abs(line.End.Y - 90) < 0.001f);
		Assert.True(baselineScore.Count() != 0);

		Assert.Equal(
			baseline.Where(line => line.Color != AtariHudVector.ScoreColor),
			calibrated.Where(line => line.Color != AtariHudVector.ScoreColor));
	}

	[Fact]
	public void ScoreSizeScalesOnlyActiveGameplayScore()
	{
		TempestGame game = new(startingProductionLevel: 1);
		game.Score.Add(123_269);
		IReadOnlyList<AtariHudLine> baseline = AtariHudVector.Render(game);
		IReadOnlyList<AtariHudLine> scaled = AtariHudVector.Render(
			game,
			new AtariHudCalibrationOptions(ScoreSizeMultiplier: 0.9f));

		bool IsActiveScore(AtariHudLine line) =>
			line.Color == AtariHudVector.ScoreColor &&
			MathF.Max(line.Start.X, line.End.X) <= AtariHudVector.ScoreRight &&
			(line.Start.Y >= AtariHudVector.ScoreBaselineY -
				AtariHudVector.DigitHeight * AtariHudVector.HudGlyphScale ||
				line.End.Y >= AtariHudVector.ScoreBaselineY -
				AtariHudVector.DigitHeight * AtariHudVector.HudGlyphScale) &&
			(line.Start.Y <= AtariHudVector.ScoreBaselineY ||
				line.End.Y <= AtariHudVector.ScoreBaselineY);

		Assert.NotEqual(
			baseline.Where(IsActiveScore),
			scaled.Where(IsActiveScore));
		Assert.Equal(
			baseline.Where(line => !IsActiveScore(line)),
			scaled.Where(line => !IsActiveScore(line)));
	}

	[Fact]
	public void GameplayScoreRightEdgeIsStableAcrossDigitCountsAndScales()
	{
		foreach (float scaleMultiplier in new[] { 1f, 0.9f, 0.8f })
		{
			float scale = AtariHudVector.HudGlyphScale * scaleMultiplier;
			foreach (int score in new[] { 99_999, 100_000, 123_269, 999_999, 9_999_999 })
			{
				IReadOnlyList<AtariHudLine> lines =
					AtariHudVector.RenderGameplayScore(
						score,
						AtariHudVector.ScoreRight,
						AtariHudVector.ScoreBaselineY,
						scale,
						AtariHudVector.ScoreColor);

				Assert.NotEmpty(lines);
				Assert.Equal(
					AtariHudVector.ScoreRight,
					lines.Max(line => MathF.Max(line.Start.X, line.End.X)),
					precision: 3);
			}
		}
	}

	[Theory]
	[InlineData(99_999, 1f)]
	[InlineData(100_000, 0.9f)]
	[InlineData(123_269, 0.9f)]
	[InlineData(999_999, 0.9f)]
	[InlineData(9_999_999, 0.8f)]
	public void GameplayScoresRemainInsidePortraitAtTestedScale(
		int score,
		float sizeMultiplier)
	{
		IReadOnlyList<AtariHudLine> lines = AtariHudVector.RenderGameplayScore(
			score,
			AtariHudVector.ScoreRight,
			AtariHudVector.ScoreBaselineY,
			AtariHudVector.HudGlyphScale * sizeMultiplier,
			AtariHudVector.ScoreColor);

		Assert.All(lines, line =>
		{
			Assert.InRange(
				line.Start.X,
				0,
				AtariHudVector.ScoreRight);
			Assert.InRange(
				line.End.X,
				0,
				AtariHudVector.ScoreRight);
		});
		Assert.True(lines.Min(line => MathF.Min(line.Start.X, line.End.X)) < 25);
		Assert.True(lines.Max(line => MathF.Max(line.Start.X, line.End.X)) <
			AtariHudVector.LevelStartX);
	}

	[Fact]
	public void GameplayScoreFormattingPreservesSevenDigitPresentationFixture()
	{
		Assert.Equal("9999999", AtariHudVector.FormatGameplayScore(9_999_999));
		Assert.Equal("0", AtariHudVector.FormatGameplayScore(0));
	}

	[Fact]
	public void HighGroupTranslationAndScaleKeepInternalOriginSpacing()
	{
		LevelConfiguration configuration =
			LevelProgression.GetProductionLevel(1) ??
			throw new InvalidOperationException("Level 1 configuration is unavailable.");
		TempestGame game = new(configuration, random: new Random(1));
		IReadOnlyList<AtariHudLine> baseline = AtariHudVector.Render(game);
		IReadOnlyList<AtariHudLine> lines = AtariHudVector.Render(
			game,
			new AtariHudCalibrationOptions(
				HighScoreStartX: 300,
				HighScoreBaselineY: 60,
				HighScoreScale: 0.5f));

		IEnumerable<AtariHudLine> high = lines.Where(line =>
			line.Color == AtariHudVector.HighScoreColor);
		IEnumerable<AtariHudLine> initials = lines.Where(line =>
			line.Color == AtariHudVector.InitialsColor);
		Assert.NotEmpty(high);
		Assert.NotEmpty(initials);
		Assert.All(high.Concat(initials), line =>
		{
			Assert.True(float.IsFinite(line.Start.X));
			Assert.True(float.IsFinite(line.Start.Y));
		});

		float baselineHighMaximumX = baseline
			.Where(line => line.Color == AtariHudVector.HighScoreColor)
			.Where(line =>
				MathF.Abs(line.Start.Y - AtariHudVector.SecondaryBaselineY) < 0.001f ||
				MathF.Abs(line.End.Y - AtariHudVector.SecondaryBaselineY) < 0.001f)
			.Where(line => line.Start.X < AtariHudVector.InitialsStartX &&
				line.End.X < AtariHudVector.InitialsStartX)
			.Max(line => MathF.Max(line.Start.X, line.End.X));
		float baselineInitialsMinimumX = baseline
			.Where(line => line.Color == AtariHudVector.InitialsColor)
			.Where(line => line.Start.X >= AtariHudVector.InitialsStartX ||
				line.End.X >= AtariHudVector.InitialsStartX)
			.Min(line => MathF.Min(line.Start.X, line.End.X));
		float calibratedInitialsOrigin =
			AtariHudVector.LevelStartX +
			(AtariHudVector.LevelFieldPositions - 1) * AtariHudVector.DigitAdvance *
			AtariHudVector.LevelGlyphScale +
			8 * (AtariHudVector.LevelGlyphScale - 0.5f) +
			30 +
			AtariHudVector.DigitAdvance * 0.5f +
			AtariHudVector.HighScoreInitialsGap *
			(0.5f / AtariHudVector.HighScoreGlyphScale);
		float calibratedHighMaximumX = high
			.Where(line =>
				MathF.Abs(line.Start.Y - 60) < 0.001f ||
				MathF.Abs(line.End.Y - 60) < 0.001f)
			.Where(line => line.Start.X < calibratedInitialsOrigin &&
				line.End.X < calibratedInitialsOrigin)
			.Max(line => MathF.Max(line.Start.X, line.End.X));
		float calibratedInitialsMinimumX = initials
			.Where(line => line.Start.X >= calibratedInitialsOrigin ||
				line.End.X >= calibratedInitialsOrigin)
			.Min(line => MathF.Min(line.Start.X, line.End.X));

		float baselineOffset = baselineInitialsMinimumX - baselineHighMaximumX;
		float calibratedOffset = calibratedInitialsMinimumX - calibratedHighMaximumX;
		float expectedScaleRatio = 0.5f / AtariHudVector.HighScoreGlyphScale;
		Assert.True(MathF.Abs(calibratedOffset - baselineOffset * expectedScaleRatio) < 0.001f);
	}

	[Fact]
	public void LevelAndLivesOverridesStayIndependent()
	{
		LevelConfiguration configuration =
			LevelProgression.GetProductionLevel(1) ??
			throw new InvalidOperationException("Level 1 configuration is unavailable.");
		TempestGame game = new(configuration, random: new Random(1));
		game.Player.Lives = 27;
		int livesBefore = game.Player.Lives;
		IReadOnlyList<AtariHudLine> lines = AtariHudVector.Render(
			game,
			new AtariHudCalibrationOptions(
				LevelStartX: 320,
				LevelBaselineY: 120,
				LevelScale: 1.2f,
				ReserveLifeStartX: 40,
				ReserveLifeBaselineY: 140,
				ReserveLifeScale: 0.8f,
				ReserveLifeAdvance: 30));

		IEnumerable<AtariHudLine> level = lines.Where(line =>
			line.Color == AtariHudVector.LevelColor);
		IEnumerable<AtariHudLine> reserve = lines.Where(line =>
			line.Color == AtariHudVector.ReserveLifeColor);
		Assert.NotEmpty(level);
		Assert.Equal(25 * 8, reserve.Count());
		Assert.True(reserve.All(line => line.Start.X >= 40 - 32 || line.End.X >= 40 - 32));
		Assert.Equal(livesBefore, game.Player.Lives);
	}

	[Fact]
	public void ExtremeFiniteHudProbesRemainDeterministicAndFinite()
	{
		LevelConfiguration configuration =
			LevelProgression.GetDirectStartLevel(10) ??
			throw new InvalidOperationException("Level 10 configuration is unavailable.");
		TempestGame game = new(configuration, random: new Random(1));
		game.Player.Lives = 25;
		AtariHudCalibrationOptions calibration = new(
			ScoreRight: 1000,
			ScoreBaselineY: -500,
			ScoreScale: 10,
			HighScoreStartX: -1000,
			HighScoreBaselineY: 1000,
			HighScoreScale: 10,
			LevelStartX: 2000,
			LevelBaselineY: -1000,
			LevelScale: 10,
			ReserveLifeStartX: -2000,
			ReserveLifeBaselineY: 2000,
			ReserveLifeScale: 10,
			ReserveLifeAdvance: -30);

		IReadOnlyList<AtariHudLine> first = AtariHudVector.Render(game, calibration);
		IReadOnlyList<AtariHudLine> second = AtariHudVector.Render(game, calibration);
		Assert.Equal(first, second);
		Assert.All(first, line =>
		{
			Assert.True(float.IsFinite(line.Start.X));
			Assert.True(float.IsFinite(line.Start.Y));
			Assert.True(float.IsFinite(line.End.X));
			Assert.True(float.IsFinite(line.End.Y));
		});
	}

	[Fact]
	public void VectorRendererRejectsHudOverridesWithoutAtariAndInvalidDirectScale()
	{
		LevelConfiguration configuration =
			LevelProgression.GetProductionLevel(1) ??
			throw new InvalidOperationException("Level 1 configuration is unavailable.");
		TempestGame game = new(configuration, random: new Random(1));

		Assert.Throws<ArgumentException>(() => new VectorRenderer(
			game,
			hudCalibration: new AtariHudCalibrationOptions(ScoreRight: 250)));
		Assert.Throws<ArgumentOutOfRangeException>(() => new VectorRenderer(
			game,
			atariPresentationEnabled: true,
			hudCalibration: new AtariHudCalibrationOptions(ScoreScale: 0)));
	}
}
