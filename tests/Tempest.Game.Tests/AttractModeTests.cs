using System.Text.Json.Nodes;
using Tempest.Game.AttractMode;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Leaderboard;
using Tempest.Game.Levels;
using Tempest.Game.Systems;
using Xunit;
using Xunit.Abstractions;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class AttractModeTests
{
	private static readonly string AttractAssetDirectory =
		Path.Combine(AppContext.BaseDirectory, "AttractMode");
	private readonly ITestOutputHelper output;

	public AttractModeTests(ITestOutputHelper output) => this.output = output;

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
	public void RequiredAssetsRestoreExactDemoOrderMetadataAndNaturalEndpoints()
	{
		RequiredAttractAssets assets =
			AttractDemonstrationCatalog.LoadRequired(AttractAssetDirectory);

		ReportContentWarnings(assets);
		Assert.Empty(assets.ContentWarnings);
		Assert.Equal([7, 1, 2, 5],
			assets.Demonstrations.Select(definition =>
				definition.ExpectedStartingLevel));
		Assert.Equal(
			[
				("level-7-1.json", 7, 5, 992_046_536, 2_147),
				("level-1-1.json", 1, Player.DefaultStartingLives,
					1_182_223_117, 1_006),
				("level-2-1.json", 2, Player.DefaultStartingLives,
					1_961_915_735, 1_117),
				("level-5-1.json", 5, Player.DefaultStartingLives,
					335_675_790, 2_334)
			],
			assets.Demonstrations.Select(definition =>
				(Path.GetFileName(definition.RecordingPath),
				definition.Recording.StartupConfiguration.StartingDisplayedLevel,
				definition.Recording.StartupConfiguration.StartingLives,
				definition.Recording.StartupConfiguration.RandomSeed,
				definition.Recording.Replay.DurationTicks)));
		Assert.All(assets.Demonstrations, definition =>
		{
			GameplayStartupConfiguration startup = definition.Recording.StartupConfiguration;
			Assert.Equal(1.0, startup.RimSpeedMultiplier);
			Assert.Equal(20.0, startup.EnemyFiringOpportunityHz);
		});
		foreach (AttractDemonstrationDefinition definition in assets.Demonstrations)
		{
			byte[] original = File.ReadAllBytes(definition.RecordingPath);
			RecordedAttractDemonstration demo = new(definition);
			ValidateNaturalPlayback(
				demo,
				definition.ExpectedStartingLevel,
				definition.Recording.Replay.DurationTicks);
			Assert.Equal(original, File.ReadAllBytes(definition.RecordingPath));
		}
	}

	[Fact]
	public void ChangedButCompatibleRecordingEmitsWarningAndStillPassesPlayback()
	{
		using RecordingDirectory directory = CopyAttractRecordings();
		ModifyRecording(directory, "level-7-1.json", document =>
			document["RandomSeed"] = 992_046_537);

		RequiredAttractAssets assets =
			AttractDemonstrationCatalog.LoadRequired(directory.Path);

		AttractRecordingContentWarning warning =
			Assert.Single(assets.ContentWarnings);
		ReportContentWarnings(assets);
		Assert.Equal("level-7-1.json", warning.FileName);
		Assert.NotEqual(warning.AcceptedSha256, warning.ActualSha256);
		Assert.Equal(992_046_536, warning.AcceptedRandomSeed);
		Assert.Equal(992_046_537, warning.ActualRandomSeed);
		ValidateAllNaturalPlayback(assets);
	}

	[Fact]
	public void MalformedChangedRecordingStillFailsInsteadOfOnlyWarning()
	{
		using RecordingDirectory directory = CopyAttractRecordings();
		File.WriteAllText(
			Path.Combine(directory.Path, "level-7-1.json"), "{ invalid json");

		Assert.Throws<InvalidDataException>(() =>
			AttractDemonstrationCatalog.LoadRequired(directory.Path));
	}

	[Fact]
	public void IncompatibleChangedRecordingStillFailsInsteadOfOnlyWarning()
	{
		using RecordingDirectory directory = CopyAttractRecordings();
		ModifyRecording(directory, "level-7-1.json", document =>
			document["StartingLives"] = 4);

		InvalidDataException exception = Assert.Throws<InvalidDataException>(() =>
			AttractDemonstrationCatalog.LoadRequired(directory.Path));
		Assert.Contains("starts with 4 lives", exception.Message);
		Assert.Contains("expected 5", exception.Message);
	}

	[Fact]
	public void WrongStartingLevelStillFails()
	{
		using RecordingDirectory directory = CopyAttractRecordings();
		ModifyRecording(directory, "level-1-1.json", document =>
			document["StartingDisplayedLevel"] = 2);

		InvalidDataException exception = Assert.Throws<InvalidDataException>(() =>
			AttractDemonstrationCatalog.LoadRequired(directory.Path));
		Assert.Contains("expected Level 1", exception.Message);
	}

	[Fact]
	public void IncorrectDemonstrationManifestOrderFails()
	{
		AttractRecordingManifestEntry[] incorrectOrder =
			AttractDemonstrationCatalog.RecordingManifest.Reverse().ToArray();

		InvalidDataException exception = Assert.Throws<InvalidDataException>(() =>
			AttractDemonstrationCatalog.LoadRequired(
				AttractAssetDirectory, incorrectOrder));
		Assert.Contains("Levels 7, 1, 2, 5", exception.Message);
	}

	[Fact]
	public void RecordingInitializationFailureStillFails()
	{
		GameplayStartupConfiguration startup = new(7, 5, 1.0, 123);
		LevelConfiguration mismatchedConfiguration = LevelConfiguration.Level1;
		PlayerInputReplay replay = new(123, 1,
		[
			new PlayerInputFrame(0, default)
		], mismatchedConfiguration);
		GameplayRecording recording = new(startup, replay);
		AttractDemonstrationDefinition definition =
			new("cannot-initialize.json", 7, recording);

		Assert.Throws<ArgumentException>(() =>
			new RecordedAttractDemonstration(definition));
	}

	[Fact]
	public void PlaybackStepFailureStillFailsValidation()
	{
		FailingDemonstration demonstration = new(7);

		InvalidDataException exception = Assert.Throws<InvalidDataException>(() =>
			ValidateNaturalPlayback(demonstration, 7, 1));
		Assert.Contains("could not advance", exception.Message);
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
	public void CompletedNonqualifyingPlayerGameReturnsToCycleOneAfterSevenHundredDisplayTicks()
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
		Assert.Equal(7, harness.Flow.ActiveDemonstration!.StartingLevel);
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

	[Fact]
	public void MissingRecordingFailsClearlyInsteadOfSubstitutingAnAsset()
	{
		string directory = Path.Combine(
			Path.GetTempPath(), $"tempest-attract-{Guid.NewGuid():N}");
		Directory.CreateDirectory(directory);
		try
		{
			FileNotFoundException exception = Assert.Throws<FileNotFoundException>(() =>
				AttractDemonstrationCatalog.LoadRequired(directory));

			Assert.Contains("level-7-1.json", exception.Message);
		}
		finally
		{
			Directory.Delete(directory, recursive: true);
		}
	}

	private void ReportContentWarnings(RequiredAttractAssets assets)
	{
		foreach (AttractRecordingContentWarning warning in assets.ContentWarnings)
			output.WriteLine($"WARNING: {warning.Message}");
	}

	private static void ValidateAllNaturalPlayback(RequiredAttractAssets assets)
	{
		foreach (AttractDemonstrationDefinition definition in assets.Demonstrations)
		{
			ValidateNaturalPlayback(
				new RecordedAttractDemonstration(definition),
				definition.ExpectedStartingLevel,
				definition.Recording.Replay.DurationTicks);
		}
	}

	private static void ValidateNaturalPlayback(
		IAttractDemonstration demonstration,
		int expectedStartingLevel,
		int expectedDurationTicks)
	{
		Assert.True(expectedDurationTicks > 0);
		Assert.Equal(expectedStartingLevel, demonstration.StartingLevel);
		Assert.Equal(
			expectedStartingLevel,
			demonstration.Game.CurrentLevel.Configuration.DisplayedLevel);
		int steps = 0;
		while (!demonstration.IsComplete)
		{
			try
			{
				demonstration.Step();
			}
			catch (Exception exception)
			{
				throw new InvalidDataException(
					$"The Level {expectedStartingLevel} attract recording could not " +
					$"advance at tick {steps}.", exception);
			}
			steps++;
			Assert.True(steps <= expectedDurationTicks,
				"The attract recording exceeded its declared duration.");
		}

		Assert.Equal(expectedDurationTicks, steps);
		demonstration.Step();
		Assert.True(demonstration.IsComplete);
	}

	private static RecordingDirectory CopyAttractRecordings()
	{
		RecordingDirectory directory = new();
		foreach (string file in Directory.EnumerateFiles(
			AttractAssetDirectory, "level-*.json"))
			File.Copy(file, Path.Combine(directory.Path, Path.GetFileName(file)));
		return directory;
	}

	private static void ModifyRecording(
		RecordingDirectory directory,
		string fileName,
		Action<JsonObject> modify)
	{
		string path = Path.Combine(directory.Path, fileName);
		JsonObject document = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
		modify(document);
		File.WriteAllText(path, document.ToJsonString(new()
		{
			WriteIndented = true
		}));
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
			RequiredAttractAssets assets =
				AttractDemonstrationCatalog.LoadRequired(AttractAssetDirectory);
			PostGame = new LeaderboardPostGameController(
				ArcadeLeaderboard.CreateFactoryDefaults(),
				store);
			Flow = new AttractFlowCoordinator(
				assets.Demonstrations,
				definition =>
				{
					FakeDemonstration demo = new(
						definition.ExpectedStartingLevel, this.demoTicks, demoAudio);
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

	private sealed class FailingDemonstration(int startingLevel) : IAttractDemonstration
	{
		public TempestGame Game { get; } =
			new(startingProductionLevel: startingLevel);
		public bool IsComplete { get; private set; }
		public int StartingLevel { get; } = startingLevel;

		public void Step() =>
			throw new InvalidOperationException("Synthetic playback failure.");
	}

	private sealed class RecordingDirectory : IDisposable
	{
		public RecordingDirectory()
		{
			Path = System.IO.Path.Combine(
				System.IO.Path.GetTempPath(),
				$"tempest-attract-{Guid.NewGuid():N}");
			Directory.CreateDirectory(Path);
		}

		public string Path { get; }

		public void Dispose()
		{
			Directory.Delete(Path, recursive: true);
		}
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
