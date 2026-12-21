using System.Reflection;
using Tempest.Game.AttractMode;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class StartingLevelSelectionTests
{
	[Fact]
	public void CatalogContainsTheExactImmutableProductionChoices()
	{
		(int level, int bonus)[] expected =
		[
			(1, 0), (3, 6_000), (5, 16_000), (7, 32_000), (9, 54_000),
			(11, 74_000), (13, 94_000), (15, 114_000), (17, 134_000),
			(20, 152_000), (22, 170_000), (24, 188_000), (26, 208_000),
			(28, 226_000), (31, 248_000), (33, 266_000), (36, 300_000),
			(40, 340_000), (44, 382_000), (47, 415_000), (49, 439_000),
			(52, 472_000), (56, 531_000), (60, 581_000), (63, 624_000),
			(65, 656_000), (73, 766_000), (81, 898_000)
		];

		Assert.Equal(expected,
			StartingLevelCatalog.Choices.Select(
				choice => (choice.DisplayedLevel, choice.CompletionBonus)));
		Assert.Equal(28, StartingLevelCatalog.Choices.Distinct().Count());
		Assert.Equal(28, StartingLevelCatalog.Choices
			.Select(choice => choice.DisplayedLevel)
			.Distinct().Count());
		Assert.All(StartingLevelCatalog.Choices, choice =>
		{
			Assert.True(StartingLevelCatalog.IsProductionChoice(choice));
			Assert.NotNull(LevelProgression.GetProductionLevel(
				choice.DisplayedLevel));
		});
	}

	[Fact]
	public void SelectionStartsAtLevelOneWithFourVisibleChoices()
	{
		StartingLevelSelectionSession session = new();

		Assert.Equal(0, session.SelectedIndex);
		Assert.Equal(0, session.FirstVisibleIndex);
		Assert.Equal(0, session.HighlightColumn);
		Assert.Equal(1, session.SelectedChoice.DisplayedLevel);
		Assert.Equal([1, 3, 5, 7],
			session.VisibleChoices.Select(choice => choice.DisplayedLevel));
		Assert.Equal(10, session.DisplayedCountdown);
		Assert.False(session.CountdownEnabled);
	}

	[Fact]
	public void SpinnerMovementClampsAndScrollsOneChoiceAtEitherWindowEdge()
	{
		StartingLevelSelectionSession session = new();
		session.MoveSelection(-1);
		Assert.Equal(0, session.SelectedIndex);
		Assert.Equal(0, session.FirstVisibleIndex);

		for (int move = 0; move < 3; move++)
			session.MoveSelection(1);
		Assert.Equal(3, session.SelectedIndex);
		Assert.Equal(3, session.HighlightColumn);
		Assert.Equal(0, session.FirstVisibleIndex);

		session.MoveSelection(1);
		Assert.Equal(4, session.SelectedIndex);
		Assert.Equal(1, session.FirstVisibleIndex);
		Assert.Equal(3, session.HighlightColumn);
		Assert.Equal([3, 5, 7, 9],
			session.VisibleChoices.Select(choice => choice.DisplayedLevel));

		for (int move = 0; move < 23; move++)
			session.MoveSelection(1);
		Assert.Equal(27, session.SelectedIndex);
		Assert.Equal(24, session.FirstVisibleIndex);
		Assert.Equal(3, session.HighlightColumn);
		Assert.Equal([63, 65, 73, 81],
			session.VisibleChoices.Select(choice => choice.DisplayedLevel));
		session.MoveSelection(1);
		Assert.Equal(27, session.SelectedIndex);

		session.MoveSelection(-1);
		Assert.Equal(26, session.SelectedIndex);
		Assert.Equal(24, session.FirstVisibleIndex);
		Assert.Equal(2, session.HighlightColumn);
		for (int move = 0; move < 26; move++)
			session.MoveSelection(-1);
		Assert.Equal(0, session.SelectedIndex);
		Assert.Equal(0, session.FirstVisibleIndex);
		Assert.Equal([1, 3, 5, 7],
			session.VisibleChoices.Select(choice => choice.DisplayedLevel));
	}

	[Fact]
	public void FourChoiceWindowCanReachTheFirstAndLastBoundaries()
	{
		StartingLevelSelectionSession session = new();
		for (int index = 0; index < 27; index++)
			session.MoveSelection(1);

		Assert.Equal([63, 65, 73, 81],
			session.VisibleChoices.Select(choice => choice.DisplayedLevel));
		Assert.Equal(24, session.FirstVisibleIndex);
		Assert.Equal(3, session.HighlightColumn);
	}

	[Fact]
	public void CountdownUsesSixtyFixedUpdatesPerSecondAndMovementDoesNotResetIt()
	{
		StartingLevelSelectionSession session = new(countdownEnabled: true);
		for (int tick = 0; tick < 59; tick++)
			session.Update(0, false);
		Assert.Equal(10, session.DisplayedCountdown);

		session.Update(1, false);
		Assert.Equal(9, session.DisplayedCountdown);
		Assert.Equal(1, session.SelectedIndex);

		for (int tick = 60; tick < 600; tick++)
			session.Update(0, false);
		Assert.Equal(0, session.DisplayedCountdown);
		Assert.True(session.IsConfirmed);
		Assert.True(session.TimedOut);
		Assert.Equal(3, session.SelectedChoice.DisplayedLevel);
	}

	[Fact]
	public void DisabledCountdownDoesNotAdvanceOrAutomaticallyConfirm()
	{
		StartingLevelSelectionSession session = new();

		for (int tick = 0; tick < StartingLevelSelectionSession.CountdownUpdates + 60;
			tick++)
			session.Update(0, false);

		Assert.False(session.IsConfirmed);
		Assert.False(session.TimedOut);
		Assert.Equal(10, session.DisplayedCountdown);
		session.MoveSelection(1);
		Assert.Equal(3, session.SelectedChoice.DisplayedLevel);
		session.Update(0, true);
		Assert.True(session.IsConfirmed);
		Assert.False(session.TimedOut);
	}

	[Fact]
	public void FireConfirmsOnceAndFreezesSelection()
	{
		StartingLevelSelectionSession session = new();
		session.Update(1, false);
		session.Update(0, true);
		StartingLevelChoice confirmed = session.SelectedChoice;

		session.Update(1, true);

		Assert.True(session.IsConfirmed);
		Assert.False(session.TimedOut);
		Assert.Equal(confirmed, session.SelectedChoice);
	}

	[Fact]
	public void FireMenuEdgeRequiresAReleasedFreshPress()
	{
		PressEdge edge = new(requireReleaseFirst: true);
		Assert.False(edge.Observe(true));
		Assert.False(edge.Observe(false));
		Assert.True(edge.Observe(true));
		Assert.False(edge.Observe(true));
		Assert.False(edge.Observe(false));
		Assert.True(edge.Observe(true));
	}

	[Fact]
	public void SelectionFireIsHeldBehindAReleaseGateBeforeGameplay()
	{
		bool suppressUntilReleased = true;
		PlayerInput held =
			InputSystem.ApplyStartingLevelSelectionFireReleaseGate(
				new PlayerInput(true, 7, false, false),
				ref suppressUntilReleased);
		Assert.False(held.Fire);
		Assert.True(suppressUntilReleased);
		Assert.Equal(7, held.MouseDeltaX);

		PlayerInput released =
			InputSystem.ApplyStartingLevelSelectionFireReleaseGate(
				default, ref suppressUntilReleased);
		Assert.False(suppressUntilReleased);
		Assert.False(released.Fire);

		PlayerInput freshPress =
			InputSystem.ApplyStartingLevelSelectionFireReleaseGate(
				new PlayerInput(true, 0, false, false),
				ref suppressUntilReleased);
		Assert.True(freshPress.Fire);
	}

	[Fact]
	public void RendererShowsFourChoicesLabelsTubeGeometryAndNoDisabledCountdown()
	{
		StartingLevelSelectionSession session = new();
		StartingLevelSelectionVectorLine[] lines =
			StartingLevelSelectionVectorRenderer.Render(session).ToArray();

		Assert.DoesNotContain(lines, line =>
			line.Element == StartingLevelSelectionElement.Countdown);
		Assert.Equal(4, lines
			.Where(line => line.Element == StartingLevelSelectionElement.ChoiceLevel)
			.Select(line => line.Text)
			.Distinct()
			.Count());
		Assert.Equal(4, lines
			.Where(line => line.Element == StartingLevelSelectionElement.ChoiceBonus)
			.Select(line => line.Text)
			.Distinct()
			.Count());
		Assert.Contains(lines, line =>
			line.Element == StartingLevelSelectionElement.Tube);
		Assert.Equal(4, lines.Count(line =>
			line.Element == StartingLevelSelectionElement.Highlight));
		Assert.All(lines, line =>
		{
			Assert.True(float.IsFinite(line.Start.X));
			Assert.True(float.IsFinite(line.Start.Y));
			Assert.True(float.IsFinite(line.End.X));
			Assert.True(float.IsFinite(line.End.Y));
		});
	}

	[Fact]
	public void RendererShowsCountdownOnlyWhenExplicitlyEnabled()
	{
		StartingLevelSelectionSession session = new(countdownEnabled: true);

		string countdown = Assert.Single(
			StartingLevelSelectionVectorRenderer.Render(session)
				.Where(line =>
					line.Element == StartingLevelSelectionElement.Countdown)
				.Select(line => line.Text)
				.Distinct());

		Assert.Equal("TIME10", countdown);
	}

	[Fact]
	public void AllBonusesRenderAsUninterruptedDecimalDigits()
	{
		HashSet<string> rendered = [];
		for (int first = 0;
			first < StartingLevelCatalog.Choices.Count;
			first += StartingLevelSelectionSession.VisibleChoiceCount)
		{
			StartingLevelChoice[] choices = StartingLevelCatalog.Choices
				.Skip(first)
				.Take(StartingLevelSelectionSession.VisibleChoiceCount)
				.ToArray();
			if (choices.Length != StartingLevelSelectionSession.VisibleChoiceCount)
			{
				choices = StartingLevelCatalog.Choices
					.TakeLast(StartingLevelSelectionSession.VisibleChoiceCount)
					.ToArray();
			}

			StartingLevelSelectionScreenModel model =
				new(choices, 0, 10, CountdownEnabled: false);
			foreach (StartingLevelSelectionVectorLine line in
				StartingLevelSelectionVectorRenderer.Render(model))
			{
				if (line.Element == StartingLevelSelectionElement.ChoiceBonus)
					rendered.Add(line.Text);
			}
		}

		Assert.Equal(
			StartingLevelCatalog.Choices
				.Select(choice => choice.CompletionBonus.ToString())
				.OrderBy(text => text),
			rendered.OrderBy(text => text));
		Assert.All(rendered, text =>
		{
			Assert.DoesNotContain(" ", text);
			Assert.DoesNotContain(",", text);
			Assert.All(text, character => Assert.True(char.IsDigit(character)));
		});
	}

	[Fact]
	public void FourColumnPresentationAndHighlightStayInsidePortraitViewport()
	{
		StartingLevelSelectionSession session = new();
		for (int index = 0; index < StartingLevelCatalog.Choices.Count - 1; index++)
		{
			StartingLevelSelectionVectorLine[] lines =
				StartingLevelSelectionVectorRenderer.Render(session).ToArray();

			Assert.All(lines, line =>
			{
				Assert.InRange(line.Start.X, 0, 600);
				Assert.InRange(line.End.X, 0, 600);
			});
			Assert.Equal(4, lines
				.Where(line => line.Element == StartingLevelSelectionElement.ChoiceLevel)
				.Select(line => line.Text)
				.Distinct()
				.Count());
			Assert.Equal(4, lines
				.Count(line => line.Element == StartingLevelSelectionElement.Highlight));
			foreach (int column in Enumerable.Range(
				0, StartingLevelSelectionSession.VisibleChoiceCount))
			{
				float columnMin = 90 + column * 140 - 58;
				float columnMax = 90 + column * 140 + 58;
				StartingLevelSelectionVectorLine[] columnHighlights = lines
					.Where(line =>
						line.Element == StartingLevelSelectionElement.Highlight &&
						Math.Min(line.Start.X, line.End.X) >= columnMin &&
						Math.Max(line.Start.X, line.End.X) <= columnMax)
					.ToArray();
				Assert.Equal(
					column == session.HighlightColumn ? 4 : 0,
					columnHighlights.Length);
				StartingLevelSelectionVectorLine[] columnTubes = lines
					.Where(line =>
						line.Element == StartingLevelSelectionElement.Tube &&
						Math.Min(line.Start.X, line.End.X) >=
							90 + column * 140 - 70 &&
						Math.Max(line.Start.X, line.End.X) <=
							90 + column * 140 + 70)
					.ToArray();
				Assert.NotEmpty(columnTubes);
				float tubeMinY = columnTubes
					.SelectMany(line => new[] { line.Start.Y, line.End.Y })
					.Min();
				float tubeMaxY = columnTubes
					.SelectMany(line => new[] { line.Start.Y, line.End.Y })
					.Max();
				Assert.InRange(tubeMaxY - tubeMinY, 0, 78.01f);
			}
			StartingLevelSelectionVectorLine[] tubeLines = lines
				.Where(line => line.Element == StartingLevelSelectionElement.Tube)
				.ToArray();
			Assert.NotEmpty(tubeLines);
			session.MoveSelection(1);
		}

		StartingLevelSelectionVectorLine[] finalLines =
			StartingLevelSelectionVectorRenderer.Render(session).ToArray();
		Assert.Equal([63, 65, 73, 81], finalLines
			.Where(line => line.Element == StartingLevelSelectionElement.ChoiceLevel)
			.Select(line => int.Parse(line.Text))
			.Distinct());
		Assert.All(finalLines
			.Where(line =>
				line.Element is StartingLevelSelectionElement.ChoiceLevel or
					StartingLevelSelectionElement.ChoiceBonus or
					StartingLevelSelectionElement.Highlight or
					StartingLevelSelectionElement.Tube),
			line =>
			{
				Assert.InRange(line.Start.X, 0, 600);
				Assert.InRange(line.End.X, 0, 600);
			});
		float highlightMinX = finalLines
			.Where(line => line.Element == StartingLevelSelectionElement.Highlight)
			.SelectMany(line => new[] { line.Start.X, line.End.X })
			.Min();
		float highlightMaxX = finalLines
			.Where(line => line.Element == StartingLevelSelectionElement.Highlight)
			.SelectMany(line => new[] { line.Start.X, line.End.X })
			.Max();
		Assert.InRange(highlightMaxX - highlightMinX, 115.99f, 116.01f);
	}

	[Fact]
	public void CompletionBonusIsAddedAfterSuccessfulExitExactlyOnce()
	{
		StartingLevelCompletionBonus bonus = new(9, 54_000);
		TempestGame game = new(
			startingProductionLevel: 9,
			startingLevelCompletionBonus: bonus);
		game.Score.Add(1_000);

		CompleteSuccessfulExit(game);

		Assert.Equal(55_000, game.Score.Score);
		Assert.Equal(4, game.Player.Lives);
		Assert.False(bonus.IsPending);
		Assert.True(bonus.IsAwarded);
		Assert.Equal(10, game.CurrentLevel.Configuration.DisplayedLevel);

		CompleteSuccessfulExit(game);
		Assert.Equal(55_000, game.Score.Score);
		Assert.Equal(4, game.Player.Lives);
	}

	[Fact]
	public void PendingBonusSurvivesOrdinaryDeathButFinalGameOverAwardsNothing()
	{
		StartingLevelCompletionBonus ordinaryBonus = new(7, 32_000);
		TempestGame ordinaryDeath = new(
			startingProductionLevel: 7,
			startingLives: 2,
			startingLevelCompletionBonus: ordinaryBonus);
		InvokeKillPlayer(ordinaryDeath);
		for (int tick = 0; tick < TempestGame.PlayerDeathTicks; tick++)
			ordinaryDeath.RunOneStep();

		Assert.True(ordinaryBonus.IsPending);
		Assert.Equal(0, ordinaryDeath.Score.Score);
		Assert.Equal(1, ordinaryDeath.Player.Lives);
		Assert.Equal(7, ordinaryDeath.CurrentLevel.Configuration.DisplayedLevel);

		StartingLevelCompletionBonus failedBonus = new(7, 32_000);
		TempestGame failedGame = new(
			startingProductionLevel: 7,
			startingLives: 1,
			startingLevelCompletionBonus: failedBonus);
		InvokeKillPlayer(failedGame);
		for (int tick = 0; tick < TempestGame.PlayerDeathTicks; tick++)
			failedGame.RunOneStep();
		for (int tick = 0; tick < 1000 && !failedGame.GameOver; tick++)
			failedGame.RunOneStep();

		Assert.True(failedGame.GameOver);
		Assert.True(failedBonus.IsPending);
		Assert.Equal(0, failedGame.Score.Score);
	}

	[Fact]
	public void LevelOneZeroBonusUsesTheSameLifecycle()
	{
		StartingLevelCompletionBonus bonus = new(1, 0);
		TempestGame game = new(startingLevelCompletionBonus: bonus);

		CompleteSuccessfulExit(game);

		Assert.True(bonus.IsAwarded);
		Assert.Equal(0, game.Score.Score);
		Assert.Equal(Player.DefaultStartingLives, game.Player.Lives);
		Assert.Equal(2, game.CurrentLevel.Configuration.DisplayedLevel);
	}

	[Fact]
	public void DirectGameWithoutSelectionHasNoStartingLevelBonus()
	{
		TempestGame game = new(startingProductionLevel: 9);

		Assert.Null(game.StartingLevelCompletionBonus);
		CompleteSuccessfulExit(game);
		Assert.Equal(0, game.Score.Score);
		Assert.Equal(10, game.CurrentLevel.Configuration.DisplayedLevel);
	}

	private static void CompleteSuccessfulExit(TempestGame game) =>
		typeof(TempestGame).GetMethod(
			"CompleteSuccessfulExit",
			BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(game, null);

	private static void InvokeKillPlayer(TempestGame game) =>
		typeof(TempestGame).GetMethod(
			"KillPlayer",
			BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(game, null);
}
