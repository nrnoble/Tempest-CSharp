using System.Numerics;
using Raylib_cs;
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
	private static readonly string AttractAssetDirectory =
		Path.Combine(AppContext.BaseDirectory, "AttractMode");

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

		Assert.Equal([7, 1, 2, 5],
			assets.Demonstrations.Select(definition =>
				definition.ExpectedStartingLevel));
		Assert.Equal(
			[
				("level-7-1.json", 7, 1_437_324_797, 1_789),
				("level-1-1.json", 1, 1_182_223_117, 1_006),
				("level-2-1.json", 2, 1_961_915_735, 1_117),
				("level-5-1.json", 5, 335_675_790, 2_334)
			],
			assets.Demonstrations.Select(definition =>
				(Path.GetFileName(definition.RecordingPath),
				definition.Recording.StartupConfiguration.StartingDisplayedLevel,
				definition.Recording.StartupConfiguration.RandomSeed,
				definition.Recording.Replay.DurationTicks)));
		Assert.All(assets.Demonstrations, definition =>
		{
			GameplayStartupConfiguration startup = definition.Recording.StartupConfiguration;
			Assert.Equal(Player.DefaultStartingLives, startup.StartingLives);
			Assert.Equal(1.0, startup.RimSpeedMultiplier);
			Assert.Equal(20.0, startup.EnemyFiringOpportunityHz);
		});
		Assert.Equal(
			AttractDemonstrationCatalog.TitleFileName,
			Path.GetFileName(assets.TitlePath));

		foreach (AttractDemonstrationDefinition definition in assets.Demonstrations)
		{
			byte[] original = File.ReadAllBytes(definition.RecordingPath);
			RecordedAttractDemonstration demo = new(definition);
			Assert.Equal(definition.ExpectedStartingLevel, demo.StartingLevel);
			Assert.Equal(
				definition.ExpectedStartingLevel,
				demo.Game.CurrentLevel.Configuration.DisplayedLevel);
			int steps = 0;
			while (!demo.IsComplete)
			{
				demo.Step();
				steps++;
			}

			Assert.Equal(definition.Recording.Replay.DurationTicks, steps);
			demo.Step();
			Assert.True(demo.IsComplete);
			Assert.Equal(original, File.ReadAllBytes(definition.RecordingPath));
		}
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

		Advance(harness.Flow, 499);
		Assert.Equal(ApplicationFlowPhase.AttractTitle, harness.Flow.Phase);
		harness.Flow.Update();
		Assert.Equal(ApplicationFlowPhase.BlackTransition, harness.Flow.Phase);
		Assert.Equal(1, harness.Flow.CurrentDemonstrationIndex);
		Assert.Equal(1, harness.Flow.ActiveDemonstration!.StartingLevel);
		Advance(harness.Flow, 15);
		Assert.Equal(ApplicationFlowPhase.AttractDemo, harness.Flow.Phase);
		Assert.Equal(1, harness.Flow.ActiveDemonstration.StartingLevel);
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

	[Fact]
	public void TitleFitPreservesAspectRatioAndCentersWithoutClipping()
	{
		Rectangle destination = PngAttractTitleRenderer.FitWithinViewport(
			imageWidth: 1_200,
			imageHeight: 800,
			viewportLeft: 320,
			viewportTop: 0,
			viewportWidth: 960,
			viewportHeight: 1_280);

		Assert.Equal(1.5f, destination.Width / destination.Height, 5);
		Assert.Equal(320, destination.X);
		Assert.Equal(960, destination.Width);
		Assert.InRange(destination.Y, 0, 1_280);
		Assert.True(destination.X >= 320);
		Assert.True(destination.X + destination.Width <= 1_280);
		Assert.True(destination.Y + destination.Height <= 1_280);
		Assert.Equal(new Vector2(800, 640),
			new Vector2(destination.X + destination.Width / 2,
				destination.Y + destination.Height / 2));
	}

	[Fact]
	public void MissingRecordingFailsClearlyInsteadOfSubstitutingAnAsset()
	{
		string directory = Path.Combine(
			Path.GetTempPath(), $"tempest-attract-{Guid.NewGuid():N}");
		Directory.CreateDirectory(directory);
		try
		{
			File.WriteAllText(
				Path.Combine(directory, AttractDemonstrationCatalog.TitleFileName),
				"x");
			FileNotFoundException exception = Assert.Throws<FileNotFoundException>(() =>
				AttractDemonstrationCatalog.LoadRequired(directory));

			Assert.Contains("level-7-1.json", exception.Message);
		}
		finally
		{
			Directory.Delete(directory, recursive: true);
		}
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

	private static void AdvanceThroughDemo(AttractFlowCoordinator flow)
	{
		while (flow.Phase == ApplicationFlowPhase.AttractDemo)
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

	private sealed class AttractFlowHarness
	{
		private readonly int demoTicks;

		public AttractFlowHarness(
			int demoTicks = 1,
			InMemoryLeaderboardStore? store = null,
			Func<TempestGame>? playerGameFactory = null,
			IAudioSessionControl? audioSession = null,
			IAudioEvents? demoAudio = null)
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
				audioSession: audioSession);
		}

		public AttractFlowCoordinator Flow { get; }
		public LeaderboardPostGameController PostGame { get; }
		public List<FakeDemonstration> CreatedDemos { get; } = [];
		public int PlayerGamesCreated { get; private set; }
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
