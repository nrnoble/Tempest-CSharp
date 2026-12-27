using Tempest.Game.AttractMode;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Leaderboard;
using Tempest.Game.Levels;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class AttractModeTests
{
	[Fact]
	public void DefaultAndOrdinaryGameplayOptionsSelectAttractMode()
	{
		Assert.True(ApplicationStartupPolicy.UsesAttractMode([]));
		Assert.True(ApplicationStartupPolicy.UsesAttractMode(["--level", "10", "--lives", "5"]));
		Assert.True(ApplicationStartupPolicy.UsesAttractMode(
			["--level", "10", "--lives", "5", "--speed", "60"]));
	}

	[Fact]
	public void SpecializedExecutionModesContinueToBypassAttractMode()
	{
		Assert.False(ApplicationStartupPolicy.UsesAttractMode(["--headless-playback", "a.json"]));
		Assert.False(ApplicationStartupPolicy.UsesAttractMode(["--input-diagnostic"]));
		Assert.False(ApplicationStartupPolicy.UsesAttractMode(
			["--playback-file", "a.json"]));
		Assert.False(ApplicationStartupPolicy.UsesAttractMode(
			["--record-gameplay", "a.json"]));
		Assert.False(ApplicationStartupPolicy.UsesAttractMode(["--level2-test"]));
		Assert.False(ApplicationStartupPolicy.UsesAttractMode(
			["--level", "17", "--capture-live-at-tick", "0"]));
	}

	[Fact]
	public void AudioOutputSessionSuppressesAndClearsUntilRealGameplayStarts()
	{
		RecordingAudioOutput output = new();
		AudioOutputSession session = new(output, output.Clear);

		session.Play(AudioEvent.PlayerMove);
		Assert.Equal([AudioEvent.PlayerMove], output.PlayedEvents);

		session.Mute();
		Assert.True(session.IsMuted);
		Assert.Empty(output.PlayedEvents);
		session.Play(AudioEvent.PlayerShot);
		Assert.Empty(output.PlayedEvents);

		session.ClearAndUnmute();
		Assert.False(session.IsMuted);
		session.Play(AudioEvent.PlayerShot);
		Assert.Equal([AudioEvent.PlayerShot], output.PlayedEvents);
	}

	[Fact]
	public void AttractDemoUsesSilentSessionAndStartRestoresNormalAudio()
	{
		RecordingAudioOutput output = new();
		AudioOutputSession audioSession = new(output, output.Clear);
		AttractFlowHarness harness = new(audioSession: audioSession, demoAudio: audioSession);
		PlaceInPhase(harness.Flow, ApplicationFlowPhase.AttractDemo);

		harness.Flow.Update();

		Assert.True(audioSession.IsMuted);
		Assert.Empty(output.PlayedEvents);
		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		Assert.False(audioSession.IsMuted);

		audioSession.Play(AudioEvent.PlayerShot);
		Assert.Equal([AudioEvent.PlayerShot], output.PlayedEvents);
	}

	[Theory]
	[InlineData(ApplicationFlowPhase.BlackTransition)]
	[InlineData(ApplicationFlowPhase.AttractDemo)]
	[InlineData(ApplicationFlowPhase.AttractLeaderboard)]
	[InlineData(ApplicationFlowPhase.AttractTitle)]
	public void EveryAttractPresentationPhaseKeepsAudioMuted(ApplicationFlowPhase phase)
	{
		RecordingAudioOutput output = new();
		AudioOutputSession audioSession = new(output, output.Clear);
		AttractFlowHarness harness = new(audioSession: audioSession);
		PlaceInPhase(harness.Flow, phase);

		audioSession.Play(AudioEvent.EnemyDestroyed);

		Assert.True(audioSession.IsMuted);
		Assert.Empty(output.PlayedEvents);
	}

	[Fact]
	public void ReturningToAttractClearsPlayerAudioAndSuppressesTheNewCycle()
	{
		RecordingAudioOutput output = new();
		AudioOutputSession audioSession = new(output, output.Clear);
		AttractFlowHarness harness = new(audioSession: audioSession, demoAudio: audioSession);
		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		audioSession.Play(AudioEvent.PlayerShot);
		harness.Flow.ActiveGame.CurrentLevel.State = LevelState.GameOver;
		harness.Flow.Update();

		Advance(harness.Flow, AttractFlowCoordinator.LeaderboardTicks);

		Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
		Assert.True(audioSession.IsMuted);
		Assert.Empty(output.PlayedEvents);
		Advance(harness.Flow, AttractFlowCoordinator.BlackTransitionTicks);
		harness.Flow.Update();
		Assert.True(audioSession.IsMuted);
		Assert.Empty(output.PlayedEvents);
	}

	[Fact]
	public void AttractFactoryCanSelectEverySupportedStartingLevel()
	{
		int index = 0;
		AdaptiveAttractDemonstrationFactory factory = new(
			nextRandomIndex: upperBound =>
			{
				Assert.Equal(16, upperBound);
				return index++;
			},
			nextRandomSeed: () => 4_225);

		int[] selected = Enumerable.Range(0, 16)
			.Select(_ => factory.Create().StartingLevel)
			.ToArray();

		Assert.Equal(Enumerable.Range(1, 16), selected);
	}

	[Fact]
	public void AttractFactoryAllowsIndependentRepeatedSelections()
	{
		AdaptiveAttractDemonstrationFactory factory = new(
			nextRandomIndex: _ => 6,
			nextRandomSeed: () => 4_225);

		AdaptiveAttractDemonstration first = factory.Create();
		AdaptiveAttractDemonstration second = factory.Create();

		Assert.Equal(7, first.StartingLevel);
		Assert.Equal(first.StartingLevel, second.StartingLevel);
		Assert.Equal(4_225, first.Controller.RandomSeed);
		Assert.Equal(4_225, second.Controller.RandomSeed);
		Assert.NotSame(first, second);
		Assert.NotSame(first.Game, second.Game);
		Assert.NotSame(first.Controller.Policy, second.Controller.Policy);
	}

	[Fact]
	public void AttractFactoryRejectsAnInvalidRandomIndex()
	{
		AdaptiveAttractDemonstrationFactory factory = new(
			nextRandomIndex: upperBound => upperBound,
			nextRandomSeed: () => 4_225);

		InvalidOperationException exception =
			Assert.Throws<InvalidOperationException>(factory.Create);

		Assert.Contains("expected a value from 0 through 15", exception.Message);
	}

	[Fact]
	public void AdaptiveAttractDemonstrationUsesOrdinaryGameplayAndFreshController()
	{
		AdaptiveAttractDemonstration demonstration =
			new(7, 4_225);

		Assert.Equal(7, demonstration.StartingLevel);
		Assert.Equal(7,
			demonstration.Game.CurrentLevel.Configuration.DisplayedLevel);
		Assert.Equal(Player.DefaultStartingLives, demonstration.Game.Player.Lives);
		Assert.False(demonstration.Game.Invincible);
		Assert.True(demonstration.Game.NaturalProgressionEnabled);
		Assert.Equal(LevelState.Playing, demonstration.Game.State);
		Assert.Equal(0, demonstration.Controller.Ticks);

		demonstration.Step();

		Assert.Equal(1, demonstration.Controller.Ticks);
		Assert.NotNull(demonstration.Controller.LastSnapshot);
	}

	[Fact]
	public void AdaptiveAttractDemonstrationDoesNotRecoverFromGameOver()
	{
		AdaptiveAttractDemonstration demonstration =
			new(1, 4_225);
		demonstration.Game.CurrentLevel.State = LevelState.GameOver;

		demonstration.Step();
		int gameOverTicks = demonstration.Controller.Ticks;
		demonstration.Step();

		Assert.Equal(VisibleAdaptiveRunOutcome.GameOver,
			demonstration.Controller.Outcome);
		Assert.Equal(gameOverTicks, demonstration.Controller.Ticks);
		Assert.False(demonstration.IsComplete);
		Assert.Equal(1,
			demonstration.Game.CurrentLevel.Configuration.DisplayedLevel);
		Assert.True(demonstration.Game.GameOver);
	}

	[Theory]
	[InlineData(1)]
	[InlineData(2)]
	[InlineData(3)]
	[InlineData(4)]
	[InlineData(5)]
	[InlineData(6)]
	[InlineData(7)]
	[InlineData(8)]
	[InlineData(9)]
	[InlineData(10)]
	[InlineData(11)]
	[InlineData(12)]
	[InlineData(13)]
	[InlineData(14)]
	[InlineData(15)]
	[InlineData(16)]
	public void AdaptiveAttractDemonstrationCompletesApproachBeforeHandoff(
		int startingLevel)
	{
		const int seed = 4_225;
		AdaptiveAttractDemonstration demonstration =
			new(startingLevel, seed);
		int maximumTicks = VisibleAdaptivePlayerController.MaximumTicksPerLevel;

		for (int tick = 0;
			tick < maximumTicks &&
			demonstration.Controller.IsActive &&
			(demonstration.Game.CurrentLevel.Configuration.DisplayedLevel ==
				startingLevel ||
			 demonstration.Game.State != LevelState.Playing);
			tick++)
		{
			demonstration.Step();
		}

		string diagnostic =
			$"Level {startingLevel}, seed {seed}, ticks " +
			$"{demonstration.Controller.Ticks}, state {demonstration.Game.State}, " +
			$"displayed level " +
			$"{demonstration.Game.CurrentLevel.Configuration.DisplayedLevel}.";
		Assert.NotEqual(
			VisibleAdaptiveRunOutcome.GameOver,
			demonstration.Controller.Outcome);
		Assert.True(
			demonstration.Game.CurrentLevel.Configuration.DisplayedLevel ==
				startingLevel + 1,
			diagnostic);
		Assert.Equal(LevelState.Playing, demonstration.Game.State);
		Assert.Null(demonstration.Game.CurrentApproach);
		Assert.False(demonstration.IsComplete,
			"The destination arrival must remain visible for one draw.");

		int arrivalTicks = demonstration.Controller.Ticks;
		demonstration.Step();

		Assert.True(demonstration.IsComplete);
		Assert.Equal(arrivalTicks, demonstration.Controller.Ticks);
		Assert.Equal(startingLevel + 1,
			demonstration.Game.CurrentLevel.Configuration.DisplayedLevel);
		Assert.Equal(LevelState.Playing, demonstration.Game.State);
	}

	[Fact]
	public void InitialBlackAndDemoTransitionUseExactlyFifteenTicks()
	{
		AttractFlowHarness harness = new();

		Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
		Assert.Equal(7, harness.Flow.ActiveDemonstration!.StartingLevel);
		Advance(harness.Flow, 14);
		Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
		Assert.Equal(14, harness.Flow.PhaseElapsedTicks);
		harness.Flow.Update();

		Assert.Equal(ApplicationFlowPhase.AttractDemo, harness.Flow.Phase);
		Assert.Equal(0, harness.Flow.PhaseElapsedTicks);
		Assert.Equal(7, harness.Flow.ActiveDemonstration!.StartingLevel);
		Assert.Equal(0, harness.CreatedDemos[0].Steps);
	}

	[Fact]
	public void DemoToLeaderboardAndTitleTransitionsHaveExactDurationsAndOrder()
	{
		AttractFlowHarness harness = new(demoTicks: 2);
		harness.Flow.Update();
		Advance(harness.Flow, 14);
		Assert.Equal(ApplicationFlowPhase.AttractDemo, harness.Flow.Phase);

		harness.Flow.Update();
		Assert.Equal(ApplicationFlowPhase.AttractDemo, harness.Flow.Phase);
		harness.Flow.Update();
		Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
		Assert.Null(harness.Flow.ActiveDemonstration);
		Advance(harness.Flow, 14);
		Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
		harness.Flow.Update();
		Assert.Equal(ApplicationFlowPhase.AttractLeaderboard, harness.Flow.Phase);

		Advance(harness.Flow, 699);
		Assert.Equal(ApplicationFlowPhase.AttractLeaderboard, harness.Flow.Phase);
		harness.Flow.Update();
		Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
		Advance(harness.Flow, 15);
		Assert.Equal(ApplicationFlowPhase.AttractTitle, harness.Flow.Phase);

		AdvanceToNaturalTitleCompletion(harness.Flow);
		Assert.Equal(ApplicationFlowPhase.AttractTitle, harness.Flow.Phase);
		AdvanceThroughFinalWhiteTitleHold(harness.Flow);
		Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
		Assert.Equal(1, harness.Flow.CurrentDemonstrationIndex);
		Assert.Equal(1, harness.Flow.ActiveDemonstration!.StartingLevel);
		Advance(harness.Flow, 15);
		Assert.Equal(ApplicationFlowPhase.AttractDemo, harness.Flow.Phase);
		Assert.Equal(1, harness.Flow.ActiveDemonstration.StartingLevel);
	}

	[Fact]
	public void TitleCompletionPredicateControlsHoldWithoutFixedAnimationDuration()
	{
		AttractFlowHarness harness = new(
			titleCompletion: elapsedTicks => elapsedTicks >= 750);
		PlaceInPhase(harness.Flow, ApplicationFlowPhase.AttractTitle);

		Advance(harness.Flow, 750);
		Assert.Equal(ApplicationFlowPhase.AttractTitle, harness.Flow.Phase);
		Assert.Equal(750, harness.Flow.PhaseElapsedTicks);
		Advance(harness.Flow,
			AttractFlowCoordinator.FinalWhiteTitleHoldTicks - 1);
		Assert.Equal(ApplicationFlowPhase.AttractTitle, harness.Flow.Phase);
		harness.Flow.Update();

		Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
		Assert.Equal(0, harness.Flow.PhaseElapsedTicks);
		Assert.Equal(1, harness.Flow.CurrentDemonstrationIndex);
	}

	[Fact]
	public void RepeatedTitleCyclesRestartAtTickZeroBeforeCompletion()
	{
		AttractFlowHarness harness = new(
			demoTicks: 1,
			titleCompletion: elapsedTicks => elapsedTicks >= 2);

		for (int cycle = 0; cycle < 3; cycle++)
		{
			AdvanceTo(harness.Flow, ApplicationFlowPhase.AttractTitle);
			Assert.Equal(0, harness.Flow.PhaseElapsedTicks);
			Advance(harness.Flow, 2);
			Assert.Equal(ApplicationFlowPhase.AttractTitle, harness.Flow.Phase);
			AdvanceThroughFinalWhiteTitleHold(harness.Flow);
			Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
			AdvanceTo(harness.Flow, ApplicationFlowPhase.AttractDemo);
		}
	}

	[Fact]
	public void FinalWhiteTitleFrameIsDisplayedForExactlyOneHundredEightyFrames()
	{
		AttractFlowHarness harness = new();
		PlaceInPhase(harness.Flow, ApplicationFlowPhase.AttractTitle);
		AdvanceToNaturalTitleCompletion(harness.Flow);
		AttractTitleVectorLine[] expected =
			AttractTitleVectorRenderer.Render(harness.Flow.PhaseElapsedTicks).ToArray();

		Assert.NotEmpty(expected);
		Assert.All(expected, line => Assert.Equal(Raylib_cs.Color.White, line.Color));
		for (int displayedFrame = 1;
			displayedFrame <= AttractFlowCoordinator.FinalWhiteTitleHoldTicks;
			displayedFrame++)
		{
			Assert.Equal(ApplicationFlowPhase.AttractTitle, harness.Flow.Phase);
			Assert.True(AttractTitleVectorRenderer.IsComplete(
				harness.Flow.PhaseElapsedTicks));
			Assert.Equal(expected, AttractTitleVectorRenderer.Render(
				harness.Flow.PhaseElapsedTicks));

			harness.Flow.Update();

			if (displayedFrame < AttractFlowCoordinator.FinalWhiteTitleHoldTicks)
				Assert.Equal(ApplicationFlowPhase.AttractTitle, harness.Flow.Phase);
		}

		Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
	}

	[Fact]
	public void FirstAndLastTwoFinalWhiteTitleFramesKeepTheCoordinatorInTitle()
	{
		AttractFlowHarness harness = new();
		PlaceInPhase(harness.Flow, ApplicationFlowPhase.AttractTitle);
		AdvanceToNaturalTitleCompletion(harness.Flow);
		int terminalTick = harness.Flow.PhaseElapsedTicks;

		harness.Flow.Update();
		Assert.Equal(ApplicationFlowPhase.AttractTitle, harness.Flow.Phase);
		Assert.Equal(terminalTick, harness.Flow.PhaseElapsedTicks);

		Advance(harness.Flow, AttractFlowCoordinator.FinalWhiteTitleHoldTicks - 3);
		Assert.Equal(ApplicationFlowPhase.AttractTitle, harness.Flow.Phase);
		Assert.Equal(terminalTick, harness.Flow.PhaseElapsedTicks);
		harness.Flow.Update();
		Assert.Equal(ApplicationFlowPhase.AttractTitle, harness.Flow.Phase);
		Assert.Equal(terminalTick, harness.Flow.PhaseElapsedTicks);
		harness.Flow.Update();

		Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
	}

	[Fact]
	public void StartInterruptsImmediatelyDuringFinalWhiteTitleHold()
	{
		AttractFlowHarness harness = new();
		PlaceInPhase(harness.Flow, ApplicationFlowPhase.AttractTitle);
		AdvanceToNaturalTitleCompletion(harness.Flow);
		Advance(harness.Flow, 100);
		Assert.Equal(ApplicationFlowPhase.AttractTitle, harness.Flow.Phase);

		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));

		Assert.Equal(ApplicationFlowPhase.PlayerGame, harness.Flow.Phase);
		Assert.Equal(1, harness.PlayerGamesCreated);
	}

	[Fact]
	public void FourDemonstrationCyclesRepeatInExactSevenOneTwoFiveOrder()
	{
		AttractFlowHarness harness = new(demoTicks: 1);
		List<int> observed = [];

		for (int cycle = 0; cycle < 5; cycle++)
		{
			AdvanceTo(harness.Flow, ApplicationFlowPhase.AttractDemo);
			observed.Add(harness.Flow.ActiveDemonstration!.StartingLevel);
			AdvanceThroughDemoLeaderboardAndTitle(harness.Flow);
		}

		Assert.Equal([7, 1, 2, 5, 7], observed);
	}

	[Fact]
	public void PressStartVisibilityFollowsOnlyAllFourAttractDemonstrations()
	{
		AttractFlowHarness harness = new(demoTicks: 1);
		List<int> visibleLevels = [];

		for (int demonstration = 0; demonstration < 4; demonstration++)
		{
			AdvanceTo(harness.Flow, ApplicationFlowPhase.AttractDemo);
			Assert.True(harness.Flow.IsAttractDemonstration);
			visibleLevels.Add(harness.Flow.ActiveDemonstration!.StartingLevel);
			AdvanceThroughDemoLeaderboardAndTitle(harness.Flow);
		}

		Assert.Equal([7, 1, 2, 5], visibleLevels);
		Assert.False(harness.Flow.IsAttractDemonstration);
	}

	[Fact]
	public void PressStartVisibilityExcludesEveryNonDemonstrationPresentation()
	{
		AttractFlowHarness harness = new(demoTicks: 1);

		Assert.False(harness.Flow.IsAttractDemonstration);
		PlaceInPhase(harness.Flow, ApplicationFlowPhase.AttractLeaderboard);
		Assert.False(harness.Flow.IsAttractDemonstration);
		PlaceInPhase(harness.Flow, ApplicationFlowPhase.AttractTitle);
		Assert.False(harness.Flow.IsAttractDemonstration);
		PlaceInPhase(harness.Flow, ApplicationFlowPhase.AttractDemo);
		Assert.True(harness.Flow.IsAttractDemonstration);

		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		Assert.Equal(ApplicationFlowPhase.PlayerGame, harness.Flow.Phase);
		Assert.False(harness.Flow.IsAttractDemonstration);
	}

	[Fact]
	public void OrdinaryPlaybackRemainsOutsideAttractDemonstrationPresentation()
	{
		Assert.False(ApplicationStartupPolicy.UsesAttractMode(
			["--playback-file", "ordinary-gameplay.json"]));
		Assert.False(ApplicationStartupPolicy.UsesAttractMode(
			["--headless-playback", "ordinary-gameplay.json"]));
	}

	[Theory]
	[InlineData(ApplicationFlowPhase.BlackTransition)]
	[InlineData(ApplicationFlowPhase.AttractDemo)]
	[InlineData(ApplicationFlowPhase.AttractLeaderboard)]
	[InlineData(ApplicationFlowPhase.AttractTitle)]
	public void StartInterruptsEveryAttractPhaseWithoutLeakingLiveInput(
		ApplicationFlowPhase phase)
	{
		AttractFlowHarness harness = new(demoTicks: 10);
		PlaceInPhase(harness.Flow, phase);
		TempestGame? previousDemo = harness.Flow.ActiveDemonstration?.Game;

		harness.Flow.Update(new ApplicationFlowInput(
			StartPressed: true,
			PlayerInput: new PlayerInput(
				Fire: true,
				MouseDeltaX: 500,
				Left: true,
				Right: true,
				ZapPressed: true,
				ControllerAxis: 1)));

		Assert.Equal(ApplicationFlowPhase.PlayerGame, harness.Flow.Phase);
		Assert.Null(harness.Flow.ActiveDemonstration);
		Assert.NotSame(previousDemo, harness.Flow.ActiveGame);
		Assert.Equal(1, harness.Flow.ActiveGame.CurrentLevel.Configuration.DisplayedLevel);
		Assert.Equal(0, harness.Flow.ActiveGame.Score.Score);
		Assert.Equal(Player.DefaultStartingLives, harness.Flow.ActiveGame.Player.Lives);
		Assert.Empty(harness.Flow.ActiveGame.Shots);
		Assert.Equal(1, harness.PlayerGamesCreated);
	}

	[Fact]
	public void StartUsesPreservedLevelTenFiveLifePlayerConfiguration()
	{
		string[] arguments = ["--level", "10", "--lives", "5"];
		Assert.True(DebugController.TryParseStartingLevel(
			arguments, out int? startingLevel, out string? error));
		Assert.Null(error);
		GameplayStartupConfiguration startup = new(
			startingLevel!.Value,
			DebugController.GetStartingLives(arguments),
			1.0,
			1981);
		AttractFlowHarness harness = new(
			playerGameFactory: () => new TempestGame(startup));

		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));

		Assert.Equal(ApplicationFlowPhase.PlayerGame, harness.Flow.Phase);
		Assert.Equal(10, harness.Flow.PlayerGame!.CurrentLevel.Configuration.DisplayedLevel);
		Assert.Equal(5, harness.Flow.PlayerGame.Player.Lives);
		Assert.Equal(
			[7],
			harness.CreatedDemos.Select(demo => demo.StartingLevel));
	}

	[Fact]
	public void OrdinaryStartOpensFreshSelectionAndFireStartsSelectedLevel()
	{
		AttractFlowHarness harness = new(
			selectedPlayerGameFactory: choice => new TempestGame(
				startingProductionLevel: choice.DisplayedLevel,
				startingLives: 5,
				startingLevelCompletionBonus: new(
					choice.DisplayedLevel, choice.CompletionBonus)));

		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		Assert.Equal(ApplicationFlowPhase.StartingLevelSelection, harness.Flow.Phase);
		Assert.Equal(1, harness.Flow.StartingLevelSelection.SelectedChoice.DisplayedLevel);
		Assert.Equal(10, harness.Flow.StartingLevelSelection.DisplayedCountdown);
		Assert.Equal(0, harness.PlayerGamesCreated);

		harness.Flow.Update(new ApplicationFlowInput(
			StartingLevelSelectionInput: new(1, false)));
		harness.Flow.Update(new ApplicationFlowInput(
			StartingLevelSelectionInput: new(1, true)));

		Assert.Equal(ApplicationFlowPhase.PlayerGame, harness.Flow.Phase);
		Assert.Equal(1, harness.PlayerGamesCreated);
		Assert.Equal(5, harness.Flow.PlayerGame!.CurrentLevel.Configuration.DisplayedLevel);
		Assert.Equal(5, harness.Flow.PlayerGame.Player.Lives);
		Assert.Equal(16_000,
			harness.Flow.PlayerGame.StartingLevelCompletionBonus!.Points);
		Assert.Empty(harness.Flow.PlayerGame.Shots);
		Assert.Equal(new StartingLevelChoice(5, 16_000),
			harness.LastSelectedChoice);
	}

	[Fact]
	public void SelectionTimeoutStartsTheCurrentChoiceAndDoesNotConfirmTwice()
	{
		AttractFlowHarness harness = new(
			selectedPlayerGameFactory: choice => new TempestGame(
				startingProductionLevel: choice.DisplayedLevel,
				startingLevelCompletionBonus: new(
					choice.DisplayedLevel, choice.CompletionBonus)),
			startingLevelSelectionCountdownEnabled: true);
		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		harness.Flow.Update(new ApplicationFlowInput(
			StartingLevelSelectionInput: new(1, false)));
		for (int tick = 1; tick < StartingLevelSelectionSession.CountdownUpdates; tick++)
		{
			harness.Flow.Update();
		}
		Assert.Equal(ApplicationFlowPhase.PlayerGame, harness.Flow.Phase);

		harness.Flow.Update(new ApplicationFlowInput(
			StartingLevelSelectionInput: new(-1, true)));

		Assert.Equal(1, harness.PlayerGamesCreated);
		Assert.Equal(3,
			harness.Flow.PlayerGame!.CurrentLevel.Configuration.DisplayedLevel);
	}

	[Fact]
	public void SelectionCountdownIsDisabledByDefaultWithoutBlockingFire()
	{
		AttractFlowHarness harness = new(
			selectedPlayerGameFactory: choice => new TempestGame(
				startingProductionLevel: choice.DisplayedLevel,
				startingLevelCompletionBonus: new(
					choice.DisplayedLevel, choice.CompletionBonus)));
		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));

		Advance(harness.Flow,
			StartingLevelSelectionSession.CountdownUpdates + 60);

		Assert.Equal(ApplicationFlowPhase.StartingLevelSelection, harness.Flow.Phase);
		Assert.False(harness.Flow.StartingLevelSelection.IsConfirmed);
		Assert.Equal(10, harness.Flow.StartingLevelSelection.DisplayedCountdown);
		harness.Flow.Update(new ApplicationFlowInput(
			StartingLevelSelectionInput: new(0, true)));
		Assert.Equal(ApplicationFlowPhase.PlayerGame, harness.Flow.Phase);
	}

	[Fact]
	public void EnabledSelectionCountdownFreezesWhileGloballyPaused()
	{
		AttractFlowHarness harness = new(
			selectedPlayerGameFactory: choice => new TempestGame(
				startingProductionLevel: choice.DisplayedLevel),
			startingLevelSelectionCountdownEnabled: true);
		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		Advance(harness.Flow, 61);
		int countdown = harness.Flow.StartingLevelSelection.DisplayedCountdown;

		harness.Flow.Update(new ApplicationFlowInput(PauseTogglePressed: true));
		AdvanceWithInput(
			harness.Flow,
			StartingLevelSelectionSession.CountdownUpdates,
			new ApplicationFlowInput(
				StartingLevelSelectionInput: new(1, true)));

		Assert.True(harness.Flow.IsPaused);
		Assert.Equal(countdown, harness.Flow.StartingLevelSelection.DisplayedCountdown);
		Assert.False(harness.Flow.StartingLevelSelection.IsConfirmed);
		Assert.Equal(0, harness.Flow.StartingLevelSelection.SelectedIndex);
		harness.Flow.Update(new ApplicationFlowInput(PauseTogglePressed: true));
		Assert.False(harness.Flow.IsPaused);
		Assert.Equal(countdown, harness.Flow.StartingLevelSelection.DisplayedCountdown);
	}

	[Fact]
	public void PausedPlayerGameRightArrowAdvancesOneOrdinaryTickAndStaysPaused()
	{
		GameplayStartupConfiguration startup = new(1, 3, 1.0, 4225);
		TempestGame expected = new(startup);
		AttractFlowHarness harness = new(
			playerGameFactory: () => new TempestGame(startup));
		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		harness.Flow.Update(new ApplicationFlowInput(PauseTogglePressed: true));

		harness.Flow.Update(new ApplicationFlowInput(PausedSingleStepPressed: true));
		expected.RunOneStep();

		Assert.True(harness.Flow.IsPaused);
		TempestGame actual = harness.Flow.PlayerGame!;
		Assert.Equal(expected.State, actual.State);
		Assert.Equal(expected.PulsePhase, actual.PulsePhase);
		Assert.Equal(expected.Player.EdgePosition, actual.Player.EdgePosition);
		Assert.Equal(expected.Eggs.Count, actual.Eggs.Count);

		harness.Flow.Update(default);
		Assert.Equal(expected.PulsePhase, actual.PulsePhase);
		Assert.Equal(expected.Player.EdgePosition, actual.Player.EdgePosition);

		harness.Flow.Update(new ApplicationFlowInput(PausedSingleStepPressed: true));
		expected.RunOneStep();
		Assert.True(harness.Flow.IsPaused);
		Assert.Equal(expected.PulsePhase, actual.PulsePhase);
		Assert.Equal(expected.Player.EdgePosition, actual.Player.EdgePosition);
		Assert.Equal(expected.Eggs.Count, actual.Eggs.Count);
	}

	[Fact]
	public void SelectionRemainsMutedUntilConfirmedPlayerGameStarts()
	{
		RecordingAudioOutput output = new();
		AudioOutputSession audioSession = new(output, output.Clear);
		AttractFlowHarness harness = new(
			audioSession: audioSession,
			demoAudio: audioSession,
			selectedPlayerGameFactory: choice => new TempestGame(
				startingProductionLevel: choice.DisplayedLevel,
				audioEvents: audioSession,
				startingLevelCompletionBonus: new(
					choice.DisplayedLevel, choice.CompletionBonus)));

		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		Assert.Equal(ApplicationFlowPhase.StartingLevelSelection, harness.Flow.Phase);
		Assert.True(audioSession.IsMuted);
		audioSession.Play(AudioEvent.PlayerShot);
		Assert.Empty(output.PlayedEvents);

		harness.Flow.Update(new ApplicationFlowInput(
			StartingLevelSelectionInput: new(0, true)));

		Assert.Equal(ApplicationFlowPhase.PlayerGame, harness.Flow.Phase);
		Assert.False(audioSession.IsMuted);
		audioSession.Play(AudioEvent.PlayerShot);
		Assert.Equal([AudioEvent.PlayerShot], output.PlayedEvents);
	}

	[Fact]
	public void NonStartAttractInputNeverReachesDemoOrCreatesPlayerGame()
	{
		AttractFlowHarness harness = new(demoTicks: 2);
		PlaceInPhase(harness.Flow, ApplicationFlowPhase.AttractDemo);
		TempestGame demoGame = harness.Flow.ActiveDemonstration!.Game;
		int initialLane = demoGame.Player.EdgeIndex;

		harness.Flow.Update(new ApplicationFlowInput(
			PlayerInput: new PlayerInput(true, 1_000, true, true, true, 1)));

		Assert.Equal(0, harness.PlayerGamesCreated);
		Assert.Equal(ApplicationFlowPhase.AttractDemo, harness.Flow.Phase);
		Assert.Equal(initialLane, demoGame.Player.EdgeIndex);
		Assert.Empty(demoGame.Shots);
	}

	[Fact]
	public void DemoCompletionNeverQualifiesScoresSavesOrEntersInitials()
	{
		InMemoryLeaderboardStore store = new();
		AttractFlowHarness harness = new(store: store);
		PlaceInPhase(harness.Flow, ApplicationFlowPhase.AttractDemo);
		harness.Flow.ActiveDemonstration!.Game.Score.Add(1_000_000);

		harness.Flow.Update();

		Assert.Equal(LeaderboardScreenPhase.Hidden, harness.PostGame.Phase);
		Assert.Equal(0, store.SaveCount);
		Assert.DoesNotContain(harness.PostGame.Current.Entries,
			entry => entry.Score == 1_000_000);
	}

	[Fact]
	public void AttractLeaderboardIsDisplayOnlyAndUsesAcceptedCurrentTable()
	{
		AttractFlowHarness harness = new();
		PlaceInPhase(harness.Flow, ApplicationFlowPhase.AttractLeaderboard);

		LeaderboardScreenModel model = harness.Flow.AttractLeaderboardScreen;

		Assert.Equal(LeaderboardScreenPhase.Display, model.Phase);
		Assert.Same(harness.PostGame.Current, model.Leaderboard);
		Assert.Null(model.HighlightedRank);
		Assert.Equal(0, model.EnteredScore);
		Assert.Equal(LeaderboardScreenPhase.Hidden, harness.PostGame.Phase);
	}

	[Fact]
	public void CompletedNonqualifyingPlayerGameReturnsToFreshDemoAfterSevenHundredDisplayTicks()
	{
		AttractFlowHarness harness = new();
		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		harness.Flow.ActiveGame.CurrentLevel.State = LevelState.GameOver;
		harness.Flow.Update();

		Assert.Equal(ApplicationFlowPhase.PlayerPostGame, harness.Flow.Phase);
		Advance(harness.Flow, 699);
		Assert.Equal(ApplicationFlowPhase.PlayerPostGame, harness.Flow.Phase);
		harness.Flow.Update();

		Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
		Assert.Equal(0, harness.Flow.PhaseElapsedTicks);
		Assert.Equal(0, harness.Flow.CurrentDemonstrationIndex);
		Assert.Equal(1, harness.Flow.ActiveDemonstration!.StartingLevel);
		Assert.NotSame(harness.CreatedDemos[0],
			harness.Flow.ActiveDemonstration);
	}

	[Fact]
	public void ActiveInitialsEntryIgnoresStartAndDoesNotUsePostGameAttractTimer()
	{
		AttractFlowHarness harness = new();
		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		harness.Flow.ActiveGame.Score.Add(20_000);
		harness.Flow.ActiveGame.CurrentLevel.State = LevelState.GameOver;
		harness.Flow.Update();
		TempestGame completedGame = harness.Flow.ActiveGame;

		for (int tick = 0; tick < AttractFlowCoordinator.LeaderboardTicks; tick++)
		{
			harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		}

		Assert.Equal(ApplicationFlowPhase.PlayerPostGame, harness.Flow.Phase);
		Assert.True(harness.Flow.IsEnteringInitials);
		Assert.Same(completedGame, harness.Flow.ActiveGame);
		Assert.Equal(1, harness.PlayerGamesCreated);
		Assert.Equal(0, harness.Flow.PhaseElapsedTicks);
	}

	[Fact]
	public void StartFromPermittedPostGameDisplayCreatesFreshLevelOneSession()
	{
		AttractFlowHarness harness = new();
		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		TempestGame completed = harness.Flow.ActiveGame;
		completed.CurrentLevel.State = LevelState.GameOver;
		harness.Flow.Update();

		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));

		Assert.Equal(ApplicationFlowPhase.PlayerGame, harness.Flow.Phase);
		Assert.NotSame(completed, harness.Flow.ActiveGame);
		Assert.Equal(1, harness.Flow.ActiveGame.CurrentLevel.Configuration.DisplayedLevel);
		Assert.Equal(0, harness.Flow.ActiveGame.Score.Score);
		Assert.Equal(2, harness.PlayerGamesCreated);
	}

	[Fact]
	public void EveryCoordinatorStateMapsToOneExclusivePresentation()
	{
		AttractFlowHarness harness = new();
		Assert.Equal(ApplicationPresentation.Black, harness.Flow.Presentation);
		PlaceInPhase(harness.Flow, ApplicationFlowPhase.AttractDemo);
		Assert.Equal(ApplicationPresentation.Gameplay, harness.Flow.Presentation);
		AdvanceThroughDemo(harness.Flow);
		Advance(harness.Flow, 15);
		Assert.Equal(ApplicationPresentation.Leaderboard, harness.Flow.Presentation);
		Advance(harness.Flow, 700);
		Advance(harness.Flow, 15);
		Assert.Equal(ApplicationPresentation.Title, harness.Flow.Presentation);
		harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
		Assert.Equal(ApplicationPresentation.Gameplay, harness.Flow.Presentation);
		harness.Flow.ActiveGame.CurrentLevel.State = LevelState.GameOver;
		harness.Flow.Update();
		Assert.Equal(ApplicationPresentation.Leaderboard, harness.Flow.Presentation);
	}

	[Theory]
	[InlineData(ApplicationFlowPhase.BlackTransition)]
	[InlineData(ApplicationFlowPhase.AttractDemo)]
	[InlineData(ApplicationFlowPhase.AttractLeaderboard)]
	[InlineData(ApplicationFlowPhase.AttractTitle)]
	[InlineData(ApplicationFlowPhase.StartingLevelSelection)]
	[InlineData(ApplicationFlowPhase.PlayerGame)]
	[InlineData(ApplicationFlowPhase.PlayerPostGame)]
	public void GlobalPauseFreezesEveryApplicationPhaseAndRejectsAccumulatedInput(
		ApplicationFlowPhase phase)
	{
		AttractFlowHarness harness = CreateHarnessInPhase(phase);
		PhaseSnapshot before = Snapshot(harness.Flow);

		harness.Flow.Update(new ApplicationFlowInput(PauseTogglePressed: true));
		harness.Flow.Update(new ApplicationFlowInput(
			StartPressed: true,
			PlayerInput: new(true, 10_000, true, true, true, 1),
			RestartPressed: true,
			LeaderboardInput: new(1, true),
			StartingLevelSelectionInput: new(1, true)));

		Assert.True(harness.Flow.IsPaused);
		Assert.Equal(before, Snapshot(harness.Flow));
		harness.Flow.Update(new ApplicationFlowInput(PauseTogglePressed: true));
		Assert.False(harness.Flow.IsPaused);
		Assert.Equal(before, Snapshot(harness.Flow));
	}

	[Theory]
	[InlineData(ApplicationFlowPhase.BlackTransition)]
	[InlineData(ApplicationFlowPhase.AttractDemo)]
	[InlineData(ApplicationFlowPhase.AttractLeaderboard)]
	[InlineData(ApplicationFlowPhase.AttractTitle)]
	[InlineData(ApplicationFlowPhase.StartingLevelSelection)]
	[InlineData(ApplicationFlowPhase.PlayerGame)]
	[InlineData(ApplicationFlowPhase.PlayerPostGame)]
	public void GlobalScreenshotRequestIsAvailableInEveryApplicationPhaseWhilePaused(
		ApplicationFlowPhase phase)
	{
		AttractFlowHarness harness = CreateHarnessInPhase(phase);
		PhaseSnapshot before = Snapshot(harness.Flow);
		harness.Flow.Update(new ApplicationFlowInput(PauseTogglePressed: true));

		harness.Flow.Update(new ApplicationFlowInput(ScreenshotPressed: true));

		Assert.True(harness.Flow.ScreenshotRequested);
		Assert.Equal(before, Snapshot(harness.Flow));
		harness.Flow.Update();
		Assert.False(harness.Flow.ScreenshotRequested);
		Assert.Equal(before, Snapshot(harness.Flow));
	}

	[Theory]
	[InlineData(LevelState.GameOverPresentation)]
	[InlineData(LevelState.GameOverAnimation)]
	public void GlobalPauseFreezesGameOverPresentationAndVectorAnimation(
		LevelState gameOverState)
	{
		AttractFlowHarness harness =
			CreateHarnessInPhase(ApplicationFlowPhase.PlayerGame);
		TempestGame game = harness.Flow.ActiveGame;
		game.CurrentLevel.State = gameOverState;
		if (gameOverState == LevelState.GameOverAnimation)
			game.GameOverEffect.Start();
		PhaseSnapshot before = Snapshot(harness.Flow);
		int effectElapsedTicks = game.GameOverEffect.ElapsedTicks;
		bool effectComplete = game.GameOverEffect.IsComplete;

		harness.Flow.Update(new ApplicationFlowInput(PauseTogglePressed: true));
		Advance(harness.Flow, 500);

		Assert.Equal(before, Snapshot(harness.Flow));
		Assert.Equal(effectElapsedTicks, game.GameOverEffect.ElapsedTicks);
		Assert.Equal(effectComplete, game.GameOverEffect.IsComplete);
	}

	private static void PlaceInPhase(
		AttractFlowCoordinator flow, ApplicationFlowPhase phase)
	{
		AdvanceTo(flow, phase);
	}

	private static void AdvanceTo(
		AttractFlowCoordinator flow, ApplicationFlowPhase target)
	{
		int guard = 0;
		while (flow.Phase != target)
		{
			flow.Update();
			guard++;
			Assert.True(guard < 5_000, $"Did not reach {target}.");
		}
	}

	private static void Advance(AttractFlowCoordinator flow, int ticks)
	{
		for (int tick = 0; tick < ticks; tick++)
			flow.Update();
	}

	private static void AdvanceWithInput(
		AttractFlowCoordinator flow, int ticks, ApplicationFlowInput input)
	{
		for (int tick = 0; tick < ticks; tick++)
			flow.Update(input);
	}

	private static void AdvanceThroughDemo(AttractFlowCoordinator flow)
	{
		while (flow.Phase == ApplicationFlowPhase.AttractDemo)
			flow.Update();
	}

	private static void AdvanceToNaturalTitleCompletion(AttractFlowCoordinator flow)
	{
		int guard = 0;
		while (!AttractTitleVectorRenderer.IsComplete(flow.PhaseElapsedTicks))
		{
			flow.Update();
			guard++;
			Assert.True(guard < 1_000, "The ROM title state did not complete.");
		}
	}

	private static void AdvanceThroughFinalWhiteTitleHold(
		AttractFlowCoordinator flow)
	{
		Advance(flow, AttractFlowCoordinator.FinalWhiteTitleHoldTicks - 1);
		Assert.Equal(ApplicationFlowPhase.AttractTitle, flow.Phase);
		flow.Update();
	}

	private static void AdvanceThroughDemoLeaderboardAndTitle(
		AttractFlowCoordinator flow)
	{
		AdvanceThroughDemo(flow);
		AdvanceTo(flow, ApplicationFlowPhase.AttractLeaderboard);
		AdvanceTo(flow, ApplicationFlowPhase.AttractTitle);
		AdvanceTo(flow, ApplicationFlowPhase.BlackTransition);
	}

	private static AttractFlowHarness CreateHarnessInPhase(ApplicationFlowPhase phase)
	{
		AttractFlowHarness harness = new(
			demoTicks: 10,
			selectedPlayerGameFactory: choice => new TempestGame(
				startingProductionLevel: choice.DisplayedLevel));
		switch (phase)
		{
			case ApplicationFlowPhase.StartingLevelSelection:
				harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
				break;
			case ApplicationFlowPhase.PlayerGame:
				harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
				harness.Flow.Update(new ApplicationFlowInput(
					StartingLevelSelectionInput: new(0, true)));
				break;
			case ApplicationFlowPhase.PlayerPostGame:
				harness.Flow.Update(new ApplicationFlowInput(StartPressed: true));
				harness.Flow.Update(new ApplicationFlowInput(
					StartingLevelSelectionInput: new(0, true)));
				harness.Flow.ActiveGame.CurrentLevel.State = LevelState.GameOver;
				harness.Flow.Update();
				break;
			default:
				PlaceInPhase(harness.Flow, phase);
				break;
		}

		Assert.Equal(phase, harness.Flow.Phase);
		return harness;
	}

	private static PhaseSnapshot Snapshot(AttractFlowCoordinator flow)
	{
		int? selectedIndex = flow.IsStartingLevelSelection
			? flow.StartingLevelSelection.SelectedIndex
			: null;
		int? countdown = flow.IsStartingLevelSelection
			? flow.StartingLevelSelection.DisplayedCountdown
			: null;
		int demoSteps = flow.ActiveDemonstration is FakeDemonstration fake
			? fake.Steps
			: 0;
		LevelState? gameState = flow.Phase is
			ApplicationFlowPhase.PlayerGame or
			ApplicationFlowPhase.PlayerPostGame
			? flow.ActiveGame.State
			: null;
		int? gameOverTicks = flow.Phase is
			ApplicationFlowPhase.PlayerGame or
			ApplicationFlowPhase.PlayerPostGame
			? flow.ActiveGame.GameOverPresentationElapsedTicks
			: null;
		return new(
			flow.Phase,
			flow.PhaseElapsedTicks,
			flow.CurrentDemonstrationIndex,
			demoSteps,
			selectedIndex,
			countdown,
			gameState,
			gameOverTicks);
	}

	private sealed record PhaseSnapshot(
		ApplicationFlowPhase Phase,
		int PhaseElapsedTicks,
		int DemonstrationIndex,
		int DemonstrationSteps,
		int? SelectedIndex,
		int? Countdown,
		LevelState? GameState,
		int? GameOverTicks);

	private sealed class AttractFlowHarness
	{
		private readonly int demoTicks;

		public AttractFlowHarness(
			int demoTicks = 1,
			InMemoryLeaderboardStore? store = null,
			Func<TempestGame>? playerGameFactory = null,
			Func<StartingLevelChoice, TempestGame>? selectedPlayerGameFactory = null,
			IAudioSessionControl? audioSession = null,
			IAudioEvents? demoAudio = null,
			Func<int, bool>? titleCompletion = null,
			bool startingLevelSelectionCountdownEnabled =
				StartingLevelSelectionSession.CountdownEnabledByDefault)
		{
			this.demoTicks = demoTicks;
			int[] demonstrationLevels = [7, 1, 2, 5];
			int createdDemoIndex = 0;
			PostGame = new LeaderboardPostGameController(
				ArcadeLeaderboard.CreateFactoryDefaults(),
				store);
			Flow = new AttractFlowCoordinator(
				() =>
				{
					int startingLevel =
						demonstrationLevels[
							createdDemoIndex++ % demonstrationLevels.Length];
					FakeDemonstration demo = new(
						startingLevel, this.demoTicks, demoAudio);
					CreatedDemos.Add(demo);
					return demo;
				},
				() =>
				{
					PlayerGamesCreated++;
					return playerGameFactory?.Invoke() ?? new TempestGame();
				},
				PostGame,
				audioSession: audioSession,
				titleCompletion: titleCompletion,
				selectedPlayerGameFactory: selectedPlayerGameFactory is null
					? null
					: choice =>
					{
						PlayerGamesCreated++;
						LastSelectedChoice = choice;
						return selectedPlayerGameFactory(choice);
					},
				startingLevelSelectionCountdownEnabled:
					startingLevelSelectionCountdownEnabled);
		}

		public AttractFlowCoordinator Flow { get; }
		public LeaderboardPostGameController PostGame { get; }
		public List<FakeDemonstration> CreatedDemos { get; } = [];
		public int PlayerGamesCreated { get; private set; }
		public StartingLevelChoice? LastSelectedChoice { get; private set; }
	}

	private sealed class FakeDemonstration : IAttractDemonstration
	{
		private int remainingSteps;

		public FakeDemonstration(
			int startingLevel,
			int steps,
			IAudioEvents? audioEvents = null)
		{
			StartingLevel = startingLevel;
			remainingSteps = steps;
			Game = new TempestGame(
				startingProductionLevel: startingLevel,
				audioEvents: audioEvents);
			this.audioEvents = audioEvents;
		}

		private readonly IAudioEvents? audioEvents;
		public TempestGame Game { get; }
		public bool IsComplete => remainingSteps == 0;
		public int StartingLevel { get; }
		public int Steps { get; private set; }

		public void Step()
		{
			if (remainingSteps == 0)
				return;
			audioEvents?.Play(AudioEvent.PlayerMove);
			remainingSteps--;
			Steps++;
		}
	}

	private sealed class RecordingAudioOutput : IAudioEvents
	{
		public List<AudioEvent> PlayedEvents { get; } = [];

		public void Play(AudioEvent audioEvent) =>
			PlayedEvents.Add(audioEvent);

		public void Clear() => PlayedEvents.Clear();
	}

	private sealed class InMemoryLeaderboardStore : ILeaderboardStore
	{
		public int SaveCount { get; private set; }

		public LeaderboardLoadResult Load() =>
			new(ArcadeLeaderboard.CreateFactoryDefaults(), null);

		public void Save(ArcadeLeaderboard leaderboard) =>
			SaveCount++;
	}
}
