using Tempest.Game.Levels;

namespace Tempest.Game.AttractMode;

public readonly record struct StartingLevelChoice(
	int DisplayedLevel,
	int CompletionBonus);

public static class StartingLevelCatalog
{
	private static readonly StartingLevelChoice[] Catalog =
	[
		new(1, 0),
		new(3, 6_000),
		new(5, 16_000),
		new(7, 32_000),
		new(9, 54_000),
		new(11, 74_000),
		new(13, 94_000),
		new(15, 114_000),
		new(17, 134_000),
		new(20, 152_000),
		new(22, 170_000),
		new(24, 188_000),
		new(26, 208_000),
		new(28, 226_000),
		new(31, 248_000),
		new(33, 266_000),
		new(36, 300_000),
		new(40, 340_000),
		new(44, 382_000),
		new(47, 415_000),
		new(49, 439_000),
		new(52, 472_000),
		new(56, 531_000),
		new(60, 581_000),
		new(63, 624_000),
		new(65, 656_000),
		new(73, 766_000),
		new(81, 898_000)
	];

	public static IReadOnlyList<StartingLevelChoice> Choices { get; } =
		Array.AsReadOnly(Catalog);

	public static StartingLevelChoice Get(int index)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(index);
		ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Choices.Count);
		return Choices[index];
	}

	public static bool IsProductionChoice(StartingLevelChoice choice) =>
		LevelProgression.GetProductionLevel(choice.DisplayedLevel) is not null;
}

public sealed class StartingLevelSelectionSession
{
	public const int VisibleChoiceCount = 4;
	public const int CountdownSeconds = 10;
	public const int UpdatesPerSecond = 60;
	public const int CountdownUpdates =
		CountdownSeconds * UpdatesPerSecond;
	public const bool CountdownEnabledByDefault = false;

	private int elapsedUpdates;

	public StartingLevelSelectionSession(
		bool countdownEnabled = CountdownEnabledByDefault)
	{
		CountdownEnabled = countdownEnabled;
	}

	public int SelectedIndex { get; private set; }
	public int FirstVisibleIndex { get; private set; }
	public bool IsConfirmed { get; private set; }
	public bool TimedOut { get; private set; }
	public bool CountdownEnabled { get; }
	public int DisplayedCountdown =>
		CountdownSeconds - Math.Min(
			elapsedUpdates / UpdatesPerSecond, CountdownSeconds);
	public StartingLevelChoice SelectedChoice =>
		StartingLevelCatalog.Get(SelectedIndex);
	public int HighlightColumn => SelectedIndex - FirstVisibleIndex;
	public IReadOnlyList<StartingLevelChoice> VisibleChoices =>
		StartingLevelCatalog.Choices
			.Skip(FirstVisibleIndex)
			.Take(VisibleChoiceCount)
			.ToArray();

	public void Update(int spinnerDirection, bool confirmPressed)
	{
		if (IsConfirmed)
			return;

		MoveSelection(Math.Sign(spinnerDirection));
		if (confirmPressed)
		{
			Confirm();
			return;
		}

		if (!CountdownEnabled)
			return;

		elapsedUpdates++;
		if (elapsedUpdates >= CountdownUpdates)
		{
			TimedOut = true;
			Confirm();
		}
	}

	public void MoveSelection(int direction)
	{
		if (IsConfirmed)
			return;

		SelectedIndex = Math.Clamp(
			SelectedIndex + Math.Sign(direction),
			0,
			StartingLevelCatalog.Choices.Count - 1);
		FirstVisibleIndex = Math.Clamp(
			Math.Max(
				FirstVisibleIndex,
				SelectedIndex - VisibleChoiceCount + 1),
			0,
			StartingLevelCatalog.Choices.Count - VisibleChoiceCount);
		if (SelectedIndex < FirstVisibleIndex)
			FirstVisibleIndex = SelectedIndex;
	}

	private void Confirm() => IsConfirmed = true;
}
