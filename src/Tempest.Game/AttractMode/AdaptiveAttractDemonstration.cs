using System.Security.Cryptography;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Systems;

namespace Tempest.Game.AttractMode;

public interface IAttractDemonstration
{
	TempestGame Game { get; }
	bool IsComplete { get; }
	int StartingLevel { get; }
	void Step();
}

public sealed class AdaptiveAttractDemonstration : IAttractDemonstration
{
	private bool approachArrivalPending;
	private bool handoffReady;

	public AdaptiveAttractDemonstration(
		int startingLevel,
		int randomSeed,
		IAudioEvents? audioEvents = null)
	{
		Controller = new VisibleAdaptivePlayerController(
			randomSeed,
			audioEvents ?? SilentAudioEvents.Instance,
			startingLevel,
			startingLives: Player.DefaultStartingLives);
		StartingLevel = startingLevel;
	}

	public VisibleAdaptivePlayerController Controller { get; }
	public TempestGame Game => Controller.Game;
	public bool IsComplete => handoffReady;
	public int StartingLevel { get; }

	public void Step()
	{
		if (handoffReady)
			return;
		if (approachArrivalPending)
		{
			handoffReady = true;
			return;
		}

		Controller.Step();
		int displayedLevel =
			Game.CurrentLevel.Configuration.DisplayedLevel;
		approachArrivalPending =
			displayedLevel == StartingLevel + 1 &&
			Game.State == Levels.LevelState.Playing &&
			Game.CurrentApproach is null;
	}
}

public sealed class AdaptiveAttractDemonstrationFactory
{
	public const int MinimumStartingLevel = 1;
	public const int MaximumStartingLevel = 16;

	private readonly Func<int, int> nextRandomIndex;
	private readonly Func<int> nextRandomSeed;
	private readonly IAudioEvents audioEvents;

	public AdaptiveAttractDemonstrationFactory(
		IAudioEvents? audioEvents = null,
		Func<int, int>? nextRandomIndex = null,
		Func<int>? nextRandomSeed = null)
	{
		this.audioEvents = audioEvents ?? SilentAudioEvents.Instance;
		this.nextRandomIndex =
			nextRandomIndex ?? (upperBound =>
				RandomNumberGenerator.GetInt32(upperBound));
		this.nextRandomSeed =
			nextRandomSeed ?? (() => RandomNumberGenerator.GetInt32(int.MaxValue));
	}

	public AdaptiveAttractDemonstration Create()
	{
		int selectableLevelCount =
			MaximumStartingLevel - MinimumStartingLevel + 1;
		int selectedIndex = nextRandomIndex(selectableLevelCount);
		if (selectedIndex < 0 || selectedIndex >= selectableLevelCount)
			throw new InvalidOperationException(
				$"The attract random source returned {selectedIndex}; expected a value " +
				$"from 0 through {selectableLevelCount - 1}.");

		return new AdaptiveAttractDemonstration(
			MinimumStartingLevel + selectedIndex,
			nextRandomSeed(),
			audioEvents);
	}
}
