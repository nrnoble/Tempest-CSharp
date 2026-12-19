using Tempest.Game.Debug;

namespace Tempest.Game.AttractMode;

public enum ApplicationFlowPhase
{
	BlackTransition,
	AttractDemo,
	AttractLeaderboard,
	AttractTitle,
	PlayerGame,
	PlayerPostGame
}

public enum ApplicationPresentation
{
	Black,
	Gameplay,
	Leaderboard,
	Title
}

public static class ApplicationStartupPolicy
{
	public static bool UsesAttractMode(IReadOnlyList<string> arguments)
	{
		ArgumentNullException.ThrowIfNull(arguments);
		return !DebugController.RequiresImmediateExecution(arguments);
	}
}
