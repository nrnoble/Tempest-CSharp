using System.Globalization;
using Tempest.Game.Debug;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class InteractiveSpeedOptionsTests
{
	[Fact]
	public void OmittedAndExplicitNormalSpeedHaveEquivalentOptionsAndRetainSixtyFps()
	{
		Assert.True(DebugController.TryParseInteractiveSpeedOptions(
			[], out InteractiveSpeedOptions omitted, out string? omittedError));
		Assert.True(DebugController.TryParseInteractiveSpeedOptions(
			["--speed", "1"], out InteractiveSpeedOptions explicitNormal,
			out string? explicitError));

		Assert.Null(omittedError);
		Assert.Null(explicitError);
		Assert.Equal(InteractiveSpeedOptions.Normal, omitted);
		Assert.Equal(omitted, explicitNormal);
		Assert.Equal(1.0, omitted.Multiplier);
		Assert.Equal(100, omitted.DisplayPercentage);
		Assert.Equal(60, omitted.TargetFramesPerSecond);
	}

	[Fact]
	public void HalfSpeedInitializesAndDisplaysWholePercentage()
	{
		Assert.True(DebugController.TryParseInteractiveSpeedOptions(
			["--speed", "0.5"], out InteractiveSpeedOptions options, out _));

		Assert.Equal(50, options.DisplayPercentage);
		Assert.Equal(30, options.TargetFramesPerSecond);
	}

	[Fact]
	public void UpAndDownAdjustExactlyOnePercentagePoint()
	{
		InteractiveSpeedController controller = new(InteractiveSpeedOptions.Normal);

		Assert.True(controller.ProcessControls(new SpeedControlInput(
			IncreasePressed: true, DecreasePressed: false)));
		Assert.Equal(101, controller.Options.DisplayPercentage);
		Assert.True(controller.ProcessControls(new SpeedControlInput(
			IncreasePressed: false, DecreasePressed: true)));
		Assert.Equal(100, controller.Options.DisplayPercentage);
	}

	[Fact]
	public void RepeatedAdjustmentsDoNotAccumulateFloatingPointDrift()
	{
		InteractiveSpeedController controller = new(InteractiveSpeedOptions.Normal);

		for (int adjustment = 0; adjustment < 200; adjustment++)
			controller.ProcessControls(new SpeedControlInput(true, false));
		for (int adjustment = 0; adjustment < 200; adjustment++)
			controller.ProcessControls(new SpeedControlInput(false, true));

		Assert.Equal(100m, controller.Options.Percentage);
		Assert.Equal(1.0, controller.Options.Multiplier);
		Assert.Equal(60, controller.Options.TargetFramesPerSecond);
	}

	[Fact]
	public void RuntimeAdjustmentsStopAtExistingSupportedLimits()
	{
		Assert.True(InteractiveSpeedOptions.TryCreate(0.25, out InteractiveSpeedOptions? minimum));
		Assert.True(InteractiveSpeedOptions.TryCreate(4.0, out InteractiveSpeedOptions? maximum));

		InteractiveSpeedController minimumController = new(minimum!);
		InteractiveSpeedController maximumController = new(maximum!);

		Assert.False(minimumController.ProcessControls(new SpeedControlInput(false, true)));
		Assert.Equal(25, minimumController.Options.DisplayPercentage);
		Assert.False(maximumController.ProcessControls(new SpeedControlInput(true, false)));
		Assert.Equal(400, maximumController.Options.DisplayPercentage);
	}

	[Fact]
	public void NormalAdaptiveAndPlaybackOptionsUseTheSameRuntimeAdjustment()
	{
		string[][] modeArguments =
		[
			["--level", "7", "--speed", "0.5"],
			["--visible-test-player", "--speed", "0.5"],
			["--playback-file", "gameplay.json", "--speed", "0.5"]
		];

		foreach (string[] arguments in modeArguments)
		{
			Assert.True(DebugController.TryParseInteractiveSpeedOptions(
				arguments, out InteractiveSpeedOptions options, out _));
			InteractiveSpeedController controller = new(options);
			Assert.True(controller.ProcessControls(new SpeedControlInput(true, false)));
			Assert.Equal(51, controller.Options.DisplayPercentage);
		}
	}

	[Fact]
	public void SpeedOptionsDoNotChangeFixedStepSimulationResults()
	{
		Assert.True(InteractiveSpeedOptions.TryCreate(0.5, out InteractiveSpeedOptions? slow));
		Assert.True(InteractiveSpeedOptions.TryCreate(2.0, out InteractiveSpeedOptions? fast));
		TempestGame slowPaced = new(new GameplayStartupConfiguration(1, 3, 1.0, 4225));
		TempestGame fastPaced = new(new GameplayStartupConfiguration(1, 3, 1.0, 4225));

		for (int tick = 0; tick < 25; tick++)
		{
			PlayerInput input = new(tick % 3 == 0, 0, false, tick % 5 == 0);
			slowPaced.RunOneStep(input);
			fastPaced.RunOneStep(input);
		}

		Assert.Equal(30, slow!.TargetFramesPerSecond);
		Assert.Equal(120, fast!.TargetFramesPerSecond);
		Assert.Equal(slowPaced.State, fastPaced.State);
		Assert.Equal(slowPaced.Score.Score, fastPaced.Score.Score);
		Assert.Equal(slowPaced.Player.EdgeIndex, fastPaced.Player.EdgeIndex);
		Assert.Equal(slowPaced.Player.EdgePosition, fastPaced.Player.EdgePosition);
		Assert.Equal(slowPaced.Shots.Count, fastPaced.Shots.Count);
		Assert.Equal(slowPaced.Eggs.Count, fastPaced.Eggs.Count);
	}

	[Theory]
	[InlineData("0.5", 30)]
	[InlineData("0.9", 54)]
	[InlineData("0.95", 57)]
	[InlineData("1", 60)]
	[InlineData("1.0", 60)]
	[InlineData("2", 120)]
	[InlineData("4", 240)]
	public void ConvertsSpeedToNearestIntegerTargetFps(string text, int expectedFps)
	{
		Assert.True(DebugController.TryParseInteractiveSpeedOptions(
			["--speed", text], out InteractiveSpeedOptions options, out string? error));

		Assert.Null(error);
		Assert.Equal(expectedFps, options.TargetFramesPerSecond);
	}

	[Fact]
	public void TargetFpsMidpointsRoundAwayFromZero()
	{
		Assert.True(DebugController.TryParseInteractiveSpeedOptions(
			["--speed", "1.125"], out InteractiveSpeedOptions options, out _));

		Assert.Equal(68, options.TargetFramesPerSecond);
	}

	[Theory]
	[InlineData("0.25", 15)]
	[InlineData("4.0", 240)]
	public void AcceptsInclusiveSupportedBounds(string text, int expectedFps)
	{
		Assert.True(DebugController.TryParseInteractiveSpeedOptions(
			["--speed", text], out InteractiveSpeedOptions options, out string? error));

		Assert.Null(error);
		Assert.Equal(expectedFps, options.TargetFramesPerSecond);
	}

	[Theory]
	[InlineData("0")]
	[InlineData("-1")]
	[InlineData("0.249")]
	[InlineData("4.001")]
	[InlineData("NaN")]
	[InlineData("Infinity")]
	[InlineData("-Infinity")]
	[InlineData("not-a-number")]
	public void RejectsUnsupportedOrInvalidSpeedValues(string value)
	{
		Assert.False(DebugController.TryParseInteractiveSpeedOptions(
			["--speed", value], out _, out string? error));

		Assert.Contains("0.25 through 4.0", error);
	}

	[Fact]
	public void ParsesSpeedUsingInvariantDecimalNotation()
	{
		CultureInfo originalCulture = CultureInfo.CurrentCulture;
		try
		{
			CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
			Assert.True(DebugController.TryParseInteractiveSpeedOptions(
				["--speed", "0.95"], out InteractiveSpeedOptions options,
				out string? error));

			Assert.Null(error);
			Assert.Equal(0.95, options.Multiplier);
			Assert.Equal(57, options.TargetFramesPerSecond);
		}
		finally
		{
			CultureInfo.CurrentCulture = originalCulture;
		}
	}

	[Fact]
	public void RejectsMissingOptionValueAndDuplicateSpeedOptions()
	{
		foreach (string[] arguments in new[]
		{
			new[] { "--speed" },
			new[] { "--speed", "--lives", "10" },
			new[] { "--speed", "1", "--speed", "2" }
		})
		{
			Assert.False(DebugController.TryParseInteractiveSpeedOptions(
				arguments, out _, out string? error));
			Assert.NotNull(error);
		}

		Assert.Contains("only once", GetError(["--speed", "1", "--speed", "2"]));
	}

	[Fact]
	public void FileModesAcceptSpeedWithoutAddingItToRecordingIdentity()
	{
		string[] recordingArguments =
			["--record-gameplay", "session.json", "--speed", "0.5", "--level", "5"];
		string[] playbackArguments =
			["--playback-file", "session.json", "--speed", "2"];

		Assert.True(DebugController.TryParseInteractiveSpeedOptions(
			recordingArguments, out InteractiveSpeedOptions recordingSpeed, out _));
		Assert.True(DebugController.TryParseGameplayFileCommand(
			recordingArguments, out GameplayFileCommand? recordingCommand, out string? recordError));
		Assert.Null(recordError);
		Assert.Equal(30, recordingSpeed.TargetFramesPerSecond);
		Assert.Null(recordingCommand!.RimSpeedMultiplier);
		Assert.Equal(5, recordingCommand.StartingDisplayedLevel);

		Assert.True(DebugController.TryParseInteractiveSpeedOptions(
			playbackArguments, out InteractiveSpeedOptions playbackSpeed, out _));
		Assert.True(DebugController.TryParseGameplayFileCommand(
			playbackArguments, out GameplayFileCommand? playbackCommand, out string? playbackError));
		Assert.Null(playbackError);
		Assert.Equal(120, playbackSpeed.TargetFramesPerSecond);
		Assert.Null(playbackCommand!.StartingDisplayedLevel);
		Assert.Null(playbackCommand.StartingLives);
		Assert.Null(playbackCommand.RimSpeedMultiplier);
	}

	[Fact]
	public void FileModesRejectInvalidOrRepeatedSpeedOptions()
	{
		foreach (string[] arguments in new[]
		{
			new[] { "--record-gameplay", "session.json", "--speed", "0" },
			new[] { "--playback-file", "session.json", "--speed", "5" },
			new[] { "--record-gameplay", "session.json", "--speed", "1",
				"--speed", "2" }
		})
		{
			Assert.False(DebugController.TryParseGameplayFileCommand(
				arguments, out GameplayFileCommand? command, out string? error));
			Assert.Null(command);
			Assert.NotNull(error);
		}
	}

	private static string? GetError(string[] arguments)
	{
		DebugController.TryParseInteractiveSpeedOptions(arguments, out _, out string? error);
		return error;
	}
}
