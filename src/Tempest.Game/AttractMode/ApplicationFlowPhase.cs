using Tempest.Game.Debug;

namespace Tempest.Game.AttractMode;

public enum ApplicationFlowPhase
{
	BlackTransition,
	AttractDemo,
	AttractLeaderboard,
	AttractTitle,
	StartingLevelSelection,
	PlayerGame,
	PlayerPostGame
}

public enum ApplicationPresentation
{
	Black,
	Gameplay,
	Leaderboard,
	Title,
	StartingLevelSelection
}

public static class ApplicationStartupPolicy
{
	public static bool UsesAttractMode(IReadOnlyList<string> arguments)
	{
		ArgumentNullException.ThrowIfNull(arguments);
		return !DebugController.RequiresImmediateExecution(arguments);
	}

	public static bool StartsWithTitleAnimation(IReadOnlyList<string> arguments)
	{
		ArgumentNullException.ThrowIfNull(arguments);
		return UsesAttractMode(arguments) &&
			!arguments.Contains("--level", StringComparer.Ordinal);
	}
}
