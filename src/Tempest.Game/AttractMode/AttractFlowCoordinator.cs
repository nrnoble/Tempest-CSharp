using Tempest.Game.Leaderboard;
using Tempest.Game.Systems;

namespace Tempest.Game.AttractMode;

public readonly record struct ApplicationFlowInput(
	bool StartPressed = false,
	PlayerInput PlayerInput = default,
	bool RestartPressed = false,
	LeaderboardInput LeaderboardInput = default,
	StartingLevelSelectionInput StartingLevelSelectionInput = default,
	bool PauseTogglePressed = false,
	bool ScreenshotPressed = false);

public sealed class AttractFlowCoordinator
{
	public const int BlackTransitionTicks = 15;
	public const int LeaderboardTicks = 700;
	public const int FinalWhiteTitleHoldTicks = 180;

	private readonly IReadOnlyList<AttractDemonstrationDefinition> demonstrations;
	private readonly Func<AttractDemonstrationDefinition, IAttractDemonstration> demoFactory;
	private readonly Func<TempestGame> playerGameFactory;
	private readonly Func<StartingLevelChoice, TempestGame>? selectedPlayerGameFactory;
	private readonly Func<int, bool> titleIsComplete;
	private readonly bool startingLevelSelectionCountdownEnabled;
	private readonly LeaderboardPostGameController leaderboardPostGame;
	private readonly IAudioSessionControl? audioSession;
	private BlackTransitionTarget blackTransitionTarget;
	private IAttractDemonstration? activeDemonstration;
	private TempestGame? playerGame;
	private StartingLevelSelectionSession? startingLevelSelection;
	private int finalWhiteTitleFramesDisplayed;

	public AttractFlowCoordinator(
		IReadOnlyList<AttractDemonstrationDefinition> demonstrations,
		Func<AttractDemonstrationDefinition, IAttractDemonstration> demoFactory,
		Func<TempestGame> playerGameFactory,
		LeaderboardPostGameController leaderboardPostGame,
		IAttractDemonstration? initialDemonstration = null,
		IAudioSessionControl? audioSession = null,
		Func<int, bool>? titleCompletion = null,
		Func<StartingLevelChoice, TempestGame>? selectedPlayerGameFactory = null,
		bool startingLevelSelectionCountdownEnabled =
			StartingLevelSelectionSession.CountdownEnabledByDefault)
	{
		ArgumentNullException.ThrowIfNull(demonstrations);
		ArgumentNullException.ThrowIfNull(demoFactory);
		ArgumentNullException.ThrowIfNull(playerGameFactory);
		ArgumentNullException.ThrowIfNull(leaderboardPostGame);
		if (demonstrations.Count == 0)
			throw new ArgumentException(
				"Attract mode requires at least one demonstration.", nameof(demonstrations));

		this.demonstrations = demonstrations;
		this.demoFactory = demoFactory;
		this.playerGameFactory = playerGameFactory;
		this.selectedPlayerGameFactory = selectedPlayerGameFactory;
		this.leaderboardPostGame = leaderboardPostGame;
		this.audioSession = audioSession;
		this.startingLevelSelectionCountdownEnabled =
			startingLevelSelectionCountdownEnabled;
		titleIsComplete = titleCompletion ?? AttractTitleVectorRenderer.IsComplete;
		audioSession?.Mute();
		if (initialDemonstration is not null &&
			initialDemonstration.StartingLevel !=
				demonstrations[CurrentDemonstrationIndex].ExpectedStartingLevel)
			throw new ArgumentException(
				"The initial attract demonstration does not match the first definition.",
				nameof(initialDemonstration));

		CurrentDemonstrationIndex = 0;
		activeDemonstration = initialDemonstration;
		BeginBlackTransition(BlackTransitionTarget.Demo);
		if (activeDemonstration is null)
			BeginFirstDemonstration();
	}

	public ApplicationFlowPhase Phase { get; private set; }
	public int PhaseElapsedTicks { get; private set; }
	public int CurrentDemonstrationIndex { get; private set; }
	public IAttractDemonstration? ActiveDemonstration => activeDemonstration;
	public TempestGame? PlayerGame => playerGame;
	public TempestGame ActiveGame => Phase == ApplicationFlowPhase.PlayerGame ||
		Phase == ApplicationFlowPhase.PlayerPostGame
			? playerGame ?? throw new InvalidOperationException("The player game is not active.")
			: activeDemonstration?.Game ??
				throw new InvalidOperationException("The attract demonstration is not active.");
	public bool IsPlayerGame => Phase == ApplicationFlowPhase.PlayerGame;
	public bool IsStartingLevelSelection =>
		Phase == ApplicationFlowPhase.StartingLevelSelection;
	public bool IsPlayerPostGame => Phase == ApplicationFlowPhase.PlayerPostGame;
	public bool IsAttractDemonstration => Phase == ApplicationFlowPhase.AttractDemo;
	public bool IsEnteringInitials =>
		Phase == ApplicationFlowPhase.PlayerPostGame &&
		leaderboardPostGame.IsEnteringInitials;
	public bool IsPaused { get; private set; }
	public bool ScreenshotRequested { get; private set; }
	public LeaderboardScreenModel AttractLeaderboardScreen => new(
		LeaderboardScreenPhase.Display,
		leaderboardPostGame.Current,
		null,
		0,
		"   ",
		0,
		leaderboardPostGame.BonusLifeInterval);
	public LeaderboardScreenModel PlayerPostGameScreen => leaderboardPostGame.Screen;
	public StartingLevelSelectionSession StartingLevelSelection =>
		startingLevelSelection ??
		throw new InvalidOperationException(
			"The starting-level selection session is not active.");
	public ApplicationPresentation Presentation => Phase switch
	{
		ApplicationFlowPhase.BlackTransition => ApplicationPresentation.Black,
		ApplicationFlowPhase.AttractDemo => ApplicationPresentation.Gameplay,
		ApplicationFlowPhase.AttractLeaderboard => ApplicationPresentation.Leaderboard,
		ApplicationFlowPhase.AttractTitle => ApplicationPresentation.Title,
		ApplicationFlowPhase.StartingLevelSelection =>
			ApplicationPresentation.StartingLevelSelection,
		ApplicationFlowPhase.PlayerGame => ApplicationPresentation.Gameplay,
		ApplicationFlowPhase.PlayerPostGame => ApplicationPresentation.Leaderboard,
		_ => throw new ArgumentOutOfRangeException()
	};

	public void Update(ApplicationFlowInput input = default)
	{
		ScreenshotRequested = input.ScreenshotPressed;
		if (input.PauseTogglePressed)
		{
			IsPaused = !IsPaused;
			return;
		}
		if (IsPaused)
			return;

		if (input.StartPressed && CanStartPlayerGame())
		{
			BeginPlayerStart();
			return;
		}

		switch (Phase)
		{
			case ApplicationFlowPhase.BlackTransition:
				AdvanceBlackTransition();
				break;
			case ApplicationFlowPhase.AttractDemo:
				AdvanceDemonstration();
				break;
			case ApplicationFlowPhase.AttractLeaderboard:
				AdvanceTimedPresentation(LeaderboardTicks,
					() => BeginBlackTransition(BlackTransitionTarget.Title));
				break;
			case ApplicationFlowPhase.AttractTitle:
				AdvanceTitle();
				break;
			case ApplicationFlowPhase.StartingLevelSelection:
				AdvanceStartingLevelSelection(input.StartingLevelSelectionInput);
				break;
			case ApplicationFlowPhase.PlayerGame:
				AdvancePlayerGame(input);
				break;
			case ApplicationFlowPhase.PlayerPostGame:
				AdvancePlayerPostGame(input);
				break;
			default:
				throw new InvalidOperationException($"Unsupported application phase {Phase}.");
		}
	}

	private bool CanStartPlayerGame() =>
		Phase is ApplicationFlowPhase.BlackTransition or
			ApplicationFlowPhase.AttractDemo or
			ApplicationFlowPhase.AttractLeaderboard or
			ApplicationFlowPhase.AttractTitle ||
		Phase == ApplicationFlowPhase.PlayerPostGame &&
			leaderboardPostGame.AllowsRestart;

	public void StartPlayerGame()
	{
		activeDemonstration = null;
		startingLevelSelection = null;
		leaderboardPostGame.ResetForNewGame();
		audioSession?.ClearAndUnmute();
		playerGame = playerGameFactory();
		Phase = ApplicationFlowPhase.PlayerGame;
		PhaseElapsedTicks = 0;
	}

	private void BeginPlayerStart()
	{
		if (selectedPlayerGameFactory is null)
		{
			StartPlayerGame();
			return;
		}

		activeDemonstration = null;
		leaderboardPostGame.ResetForNewGame();
		startingLevelSelection = new StartingLevelSelectionSession(
			startingLevelSelectionCountdownEnabled);
		Phase = ApplicationFlowPhase.StartingLevelSelection;
		PhaseElapsedTicks = 0;
	}

	private void AdvanceStartingLevelSelection(
		StartingLevelSelectionInput input)
	{
		StartingLevelSelectionSession selection = StartingLevelSelection;
		selection.Update(input.SpinnerDirection, input.ConfirmPressed);
		PhaseElapsedTicks++;
		if (!selection.IsConfirmed)
			return;

		StartingLevelChoice choice = selection.SelectedChoice;
		activeDemonstration = null;
		audioSession?.ClearAndUnmute();
		playerGame = selectedPlayerGameFactory!(
			choice);
		startingLevelSelection = null;
		Phase = ApplicationFlowPhase.PlayerGame;
		PhaseElapsedTicks = 0;
	}

	private void AdvanceBlackTransition()
	{
		PhaseElapsedTicks++;
		if (PhaseElapsedTicks < BlackTransitionTicks)
			return;

		PhaseElapsedTicks = 0;
		Phase = blackTransitionTarget switch
		{
			BlackTransitionTarget.Demo => ApplicationFlowPhase.AttractDemo,
			BlackTransitionTarget.Leaderboard => ApplicationFlowPhase.AttractLeaderboard,
			BlackTransitionTarget.Title => ApplicationFlowPhase.AttractTitle,
			_ => throw new InvalidOperationException(
				$"Unsupported black-screen target {blackTransitionTarget}.")
		};
		if (Phase == ApplicationFlowPhase.AttractTitle)
		{
			finalWhiteTitleFramesDisplayed =
				titleIsComplete(PhaseElapsedTicks) ? 1 : 0;
		}
	}

	private void AdvanceDemonstration()
	{
		IAttractDemonstration demonstration = activeDemonstration ??
			throw new InvalidOperationException("The attract demo session is not active.");
		demonstration.Step();
		if (demonstration.IsComplete)
		{
			activeDemonstration = null;
			BeginBlackTransition(BlackTransitionTarget.Leaderboard);
		}
	}

	private void AdvanceTimedPresentation(int durationTicks, Action completed)
	{
		PhaseElapsedTicks++;
		if (PhaseElapsedTicks < durationTicks)
			return;

		PhaseElapsedTicks = 0;
		completed();
	}

	private void AdvanceTitle()
	{
		if (!titleIsComplete(PhaseElapsedTicks))
		{
			PhaseElapsedTicks++;
			if (titleIsComplete(PhaseElapsedTicks))
				finalWhiteTitleFramesDisplayed = 1;
			return;
		}

		// The update-then-draw loop displays the first terminal frame in the same
		// iteration that reaches it. Count that draw before advancing the hold.
		if (finalWhiteTitleFramesDisplayed >= FinalWhiteTitleHoldTicks)
		{
			PhaseElapsedTicks = 0;
			AdvanceDemonstrationIndex();
			return;
		}

		finalWhiteTitleFramesDisplayed++;
	}

	private void AdvanceDemonstrationIndex()
	{
		CurrentDemonstrationIndex =
			(CurrentDemonstrationIndex + 1) % demonstrations.Count;
		activeDemonstration =
			demoFactory(demonstrations[CurrentDemonstrationIndex]);
		BeginBlackTransition(BlackTransitionTarget.Demo);
	}

	private void AdvancePlayerGame(ApplicationFlowInput input)
	{
		TempestGame game = playerGame ??
			throw new InvalidOperationException("The player game is not active.");
		game.RunOneStep(input.PlayerInput, input.RestartPressed);
		if (!game.GameOver)
			return;

		leaderboardPostGame.BeginCompletedGame(game.Score.Score);
		Phase = ApplicationFlowPhase.PlayerPostGame;
		PhaseElapsedTicks = 0;
	}

	private void AdvancePlayerPostGame(ApplicationFlowInput input)
	{
		if (leaderboardPostGame.IsEnteringInitials)
		{
			leaderboardPostGame.Update(input.LeaderboardInput);
			PhaseElapsedTicks = 0;
			return;
		}

		PhaseElapsedTicks++;
		if (PhaseElapsedTicks >= LeaderboardTicks)
		{
			leaderboardPostGame.ResetForNewGame();
			ReturnToAttractMode();
		}
	}

	private void ReturnToAttractMode()
	{
		audioSession?.Mute();
		CurrentDemonstrationIndex = 0;
		playerGame = null;
		BeginFirstDemonstration();
		BeginBlackTransition(BlackTransitionTarget.Demo);
	}

	private void BeginFirstDemonstration() =>
		activeDemonstration =
			demoFactory(demonstrations[CurrentDemonstrationIndex]);

	private void BeginBlackTransition(BlackTransitionTarget target)
	{
		blackTransitionTarget = target;
		Phase = ApplicationFlowPhase.BlackTransition;
		PhaseElapsedTicks = 0;
		finalWhiteTitleFramesDisplayed = 0;
	}

	private enum BlackTransitionTarget
	{
		Demo,
		Leaderboard,
		Title
	}
}
