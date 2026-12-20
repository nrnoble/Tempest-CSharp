using Tempest.Game.AttractMode;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Leaderboard;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class StartingScoreDiagnosticTests
{
	[Theory]
	[InlineData(0)]
	[InlineData(999_100)]
	[InlineData(999_999)]
	public void StartingScoreParsesAcceptedSixDigitValues(int expected)
	{
		Assert.True(DebugController.TryParseStartingScore(
			["--StartingScore", expected.ToString(
				System.Globalization.CultureInfo.InvariantCulture)],
			out int? actual,
			out string? error));

		Assert.Equal(expected, actual);
		Assert.Null(error);
	}

	[Theory]
	[InlineData("-1")]
	[InlineData("1000000")]
	[InlineData("not-a-number")]
	[InlineData("1.5")]
	[InlineData("")]
	public void StartingScoreRejectsInvalidValues(string value)
	{
		Assert.False(DebugController.TryParseStartingScore(
			["--StartingScore", value],
			out int? startingScore,
			out string? error));

		Assert.Null(startingScore);
		Assert.NotNull(error);
	}

	[Fact]
	public void StartingScoreRejectsMissingDuplicateAndInlineValues()
	{
		string[][] invalidArguments =
		[
			["--StartingScore"],
			["--StartingScore", "--level", "9"],
			["--StartingScore=999100"],
			["--StartingScore", "999100", "--StartingScore", "999200"]
		];

		foreach (string[] arguments in invalidArguments)
		{
			Assert.False(DebugController.TryParseStartingScore(
				arguments, out _, out string? error));
			Assert.NotNull(error);
		}
	}

	[Fact]
	public void StartingScoreSelectsDirectDiagnosticStartupAndPreservesOrdinaryDefault()
	{
		Assert.True(ApplicationStartupPolicy.UsesAttractMode([]));
		Assert.False(ApplicationStartupPolicy.UsesAttractMode(
			["--StartingScore", "999100"]));
		Assert.False(ApplicationStartupPolicy.UsesAttractMode(
			["--level", "9", "--StartingScore", "999100"]));

		TempestGame ordinary = new();
		TempestGame diagnostic = new(startingScore: 999_100);

		Assert.Equal(0, ordinary.Score.Score);
		Assert.Equal(1, diagnostic.CurrentLevel.Configuration.DisplayedLevel);
		Assert.Equal(999_100, diagnostic.Score.Score);
	}

	[Fact]
	public void StartingScoreComposesWithExistingDirectDiagnosticArguments()
	{
		string[] arguments =
		[
			"--level", "9",
			"--StartingScore", "999100",
			"--speed", "1",
			"--invincible",
			"--ScoreSize", "0.75",
			"--lives", "7"
		];

		Assert.True(DebugController.TryParseStartingLevel(
			arguments, out int? level, out _));
		Assert.True(DebugController.TryParseStartingScore(
			arguments, out int? score, out _));
		Assert.True(DebugController.TryParseInteractiveSpeedOptions(
			arguments, out InteractiveSpeedOptions speed, out _));
		Assert.True(DebugController.TryParseInvincible(
			arguments, out bool invincible, out _));
		Assert.True(DebugController.TryParseScoreSizeOptions(
			arguments, out ScoreSizeOptions scoreSize, out _));

		TempestGame game = new(
			startingProductionLevel: level,
			startingLives: DebugController.GetStartingLives(arguments),
			invincible: invincible,
			startingScore: score!.Value);

		Assert.Equal(9, game.CurrentLevel.Configuration.DisplayedLevel);
		Assert.Equal(999_100, game.Score.Score);
		Assert.Equal(7, game.Player.Lives);
		Assert.True(game.Invincible);
		Assert.Equal(1.0, speed.Multiplier);
		Assert.Equal(0.75f, scoreSize.Multiplier);
		Assert.False(ApplicationStartupPolicy.UsesAttractMode(arguments));
	}

	[Fact]
	public void StartingScoreInitializationIsSideEffectFreeAndAppliedOnce()
	{
		RecordingAudioEvents audio = new();
		TempestGame game = new(
			startingLives: 6,
			audioEvents: audio,
			startingScore: 999_100);

		Assert.Equal(999_100, game.Score.Score);
		Assert.Equal(6, game.Player.Lives);
		Assert.Empty(audio.Events);

		game.RunOneStep();

		Assert.Equal(999_100, game.Score.Score);
		Assert.Equal(6, game.Player.Lives);
		Assert.Empty(audio.Events);
	}

	[Fact]
	public void DiagnosticInitializationThenUsesExistingScoreArithmetic()
	{
		TempestGame game = new(startingScore: 999_900);

		game.Score.Add(150);

		Assert.Equal(1_000_050, game.Score.Score);
		Assert.Equal("1000050", AtariHudVector.FormatGameplayScore(game.Score.Score));
	}

	[Fact]
	public void ExistingHudAndLeaderboardBoundariesRemainSeparate()
	{
		Assert.Equal(
			"     0",
			new string(AtariHudVector.FormatFixedSixPositionScore(1_000_000)));
		Assert.Equal("1000000", AtariHudVector.FormatGameplayScore(1_000_000));

		ArcadeLeaderboard leaderboard = ArcadeLeaderboard.CreateFactoryDefaults();
		Assert.False(leaderboard.Qualifies(1_000_000));
		Assert.Throws<ArgumentOutOfRangeException>(
			() => new LeaderboardEntry(1_000_000, "ABC"));
	}

	private sealed class RecordingAudioEvents : IAudioEvents
	{
		public List<AudioEvent> Events { get; } = [];

		public void Play(AudioEvent audioEvent) => Events.Add(audioEvent);
	}
}
