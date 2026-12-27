using Tempest.Game.AttractMode;
using Tempest.Game.Leaderboard;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class StartupTitleFlowTests
{
	[Fact]
	public void NormalInteractiveStartupUsesTitleWhileDirectLevelKeepsExistingStartup()
	{
		Assert.True(ApplicationStartupPolicy.StartsWithTitleAnimation([]));
		Assert.True(ApplicationStartupPolicy.StartsWithTitleAnimation(["--lives", "5"]));
		Assert.False(ApplicationStartupPolicy.StartsWithTitleAnimation(
			["--level", "10", "--lives", "5"]));
		Assert.False(ApplicationStartupPolicy.StartsWithTitleAnimation(
			["--playback-file", "gameplay.json"]));
		Assert.False(ApplicationStartupPolicy.StartsWithTitleAnimation(
			["--headless-playback", "gameplay.json"]));
	}

	[Fact]
	public void NormalStartupBeginsAtTitleWithoutAdvancingTheAttractSimulation()
	{
		TestDemonstration demonstration = new();
		AttractFlowCoordinator flow = CreateFlow(
			demonstration,
			startWithTitle: true);

		Assert.Equal(ApplicationFlowPhase.AttractTitle, flow.Phase);
		Assert.Equal(ApplicationPresentation.Title, flow.Presentation);
		Assert.Equal(0, flow.PhaseElapsedTicks);
		Assert.Equal(0, demonstration.Steps);
		Assert.Same(demonstration, flow.ActiveDemonstration);
	}

	[Fact]
	public void StartupTitleCompletesItsNormalHoldThenShowsTheInitialDemo()
	{
		TestDemonstration demonstration = new();
		AttractFlowCoordinator flow = CreateFlow(
			demonstration,
			titleCompletion: elapsed => elapsed >= 2,
			startWithTitle: true);

		flow.Update();
		flow.Update();
		Assert.Equal(ApplicationFlowPhase.AttractTitle, flow.Phase);
		Assert.True(flow.PhaseElapsedTicks >= 2);

		for (int frame = 1;
			frame < AttractFlowCoordinator.FinalWhiteTitleHoldTicks;
			frame++)
		{
			flow.Update();
		}
		Assert.Equal(ApplicationFlowPhase.AttractTitle, flow.Phase);
		flow.Update();

		Assert.Equal(ApplicationFlowPhase.BlackTransition, flow.Phase);
		Assert.Equal(0, flow.CurrentDemonstrationIndex);
		Assert.Same(demonstration, flow.ActiveDemonstration);
		for (int tick = 0; tick < AttractFlowCoordinator.BlackTransitionTicks; tick++)
			flow.Update();

		Assert.Equal(ApplicationFlowPhase.AttractDemo, flow.Phase);
		Assert.Equal(0, demonstration.Steps);
		flow.Update();
		Assert.Equal(1, demonstration.Steps);
	}

	[Fact]
	public void StartInterruptsStartupTitleAndUsesTheExistingSelectionPath()
	{
		StartingLevelChoice? selectedChoice = null;
		AttractFlowCoordinator flow = CreateFlow(
			new TestDemonstration(),
			startWithTitle: true,
			selectedPlayerGameFactory: choice =>
			{
				selectedChoice = choice;
				return new TempestGame(startingProductionLevel: choice.DisplayedLevel);
			});

		flow.Update(new ApplicationFlowInput(StartPressed: true));

		Assert.Equal(ApplicationFlowPhase.StartingLevelSelection, flow.Phase);
		Assert.Equal(1, flow.StartingLevelSelection.SelectedChoice.DisplayedLevel);
		Assert.Null(selectedChoice);
		flow.Update(new ApplicationFlowInput(
			StartingLevelSelectionInput: new(1, true)));
		Assert.Equal(ApplicationFlowPhase.PlayerGame, flow.Phase);
		Assert.NotNull(selectedChoice);
		Assert.Equal(3, flow.ActiveGame.CurrentLevel.Configuration.DisplayedLevel);
	}

	[Fact]
	public void DirectLevelAttractStartupRetainsTheExistingInitialDemoTransition()
	{
		AttractFlowCoordinator flow = CreateFlow(
			new TestDemonstration(),
			startWithTitle: false);

		Assert.Equal(ApplicationFlowPhase.BlackTransition, flow.Phase);
		for (int tick = 0; tick < AttractFlowCoordinator.BlackTransitionTicks; tick++)
			flow.Update();
		Assert.Equal(ApplicationFlowPhase.AttractDemo, flow.Phase);
	}

	private static AttractFlowCoordinator CreateFlow(
		IAttractDemonstration demonstration,
		Func<int, bool>? titleCompletion = null,
		bool startWithTitle = false,
		Func<StartingLevelChoice, TempestGame>? selectedPlayerGameFactory = null)
	{
		LeaderboardPostGameController postGame = new(
			ArcadeLeaderboard.CreateFactoryDefaults());
		return new AttractFlowCoordinator(
			() => demonstration,
			() => new TempestGame(),
			postGame,
			initialDemonstration: demonstration,
			titleCompletion: titleCompletion,
			selectedPlayerGameFactory: selectedPlayerGameFactory,
			startWithTitle: startWithTitle);
	}

	private sealed class TestDemonstration : IAttractDemonstration
	{
		public int StartingLevel => 7;
		public TempestGame Game { get; } = new();
		public bool IsComplete => false;
		public int Steps { get; private set; }

		public void Step() => Steps++;
	}
}
