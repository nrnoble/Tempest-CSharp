namespace Tempest.Game.Debug;
using System.Globalization;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;

public enum GameplayFileMode
{
	Record,
	Playback
}

public enum PresentationSelectionKind
{
	DefaultAtariPortrait,
	AtariCompatibilityAlias,
	BaselinePortraitDiagnostic,
	LegacyFourThree,
	HeadlessPlayback,
	InputDiagnostic
}

public readonly record struct PresentationSelection(PresentationSelectionKind Kind)
{
	public bool UsesAtariPresentation =>
		Kind is PresentationSelectionKind.DefaultAtariPortrait or
			PresentationSelectionKind.AtariCompatibilityAlias;

	public bool WasAtariAliasSpecified =>
		Kind == PresentationSelectionKind.AtariCompatibilityAlias;

	public PresentationMode RendererMode =>
		Kind == PresentationSelectionKind.LegacyFourThree
			? PresentationMode.Legacy
			: PresentationMode.ExperimentalPortrait;
}

public sealed record GameplayFileCommand(
	GameplayFileMode Mode, string Path, int? StartingDisplayedLevel = null,
	int? StartingLives = null, double? RimSpeedMultiplier = null,
	bool ScreenshotKeyDiagnostic = false, float? Level7SpikerSpeedOverride = null,
	float? Level9SpikerSpeedOverride = null,
	int? PulsarCycleUpdates = null,
	int? PulsarHazardUpdates = null,
	float? PulsarPulseAudioRate = null);

public readonly record struct TubeYGainOptions(float Gain, bool WasExplicitlySpecified)
{
	public const float DefaultGain = AtariPresentationAdapter.DefaultTubeYGain;
}

public readonly record struct TubeDepthYGainOptions(float Gain, bool WasExplicitlySpecified)
{
	public const float DefaultGain = AtariPresentationAdapter.DefaultTubeDepthYGain;
}

public readonly record struct TubeScaleOptions(float Scale, bool WasExplicitlySpecified)
{
	public const float DefaultScale = 1f;
}

public readonly record struct TubeVerticalOffsetOptions(
	float Offset, bool WasExplicitlySpecified)
{
	public const float DefaultOffset = 0f;
}

public readonly record struct ScoreSizeOptions(float Multiplier, bool WasExplicitlySpecified)
{
	public const float DefaultMultiplier = AtariHudVector.DefaultScoreSizeMultiplier;
	public const float MinimumMultiplier = 0.5f;
	public const float MaximumMultiplier = 1.5f;

	public static ScoreSizeOptions Default { get; } =
		new(DefaultMultiplier, WasExplicitlySpecified: false);
}

/// <summary>
/// Parses the development/testing command-line switches. These are controlled engineering tools
/// for exercising one mechanic in isolation; they are not the finished arcade level-selection or
/// progression system. No flags = normal Level 1. --level N starts a fresh production game at
/// that level and continues normal campaign progression; --start-level N restricts the same
/// continuing startup to production campaign levels. Level 10 preserves its accepted Level-7-like
/// gameplay on its open geometry. Legacy --levelN-test selectors remain
/// terminal diagnostics. Scenario flags are mutually exclusive; --enemy-bullets-test (opt-in
/// Flipper firing), --lives (starting-life override), --rim-speed, --game-over-density and
/// --level7-spiker-speed and --level9-spiker-speed (bounded level-specific calibration overrides)
/// compose with normal play.
/// --speed changes only the interactive host-loop target rate;
/// --spinner-sensitivity scales live horizontal mouse/spinner input only.
/// --background-opacity changes only the black framebuffer clear, not rendered content or recordings.
/// --portrait-perspective calibrates the shared portrait projection only and is not recording data.
/// Interactive gameplay defaults to the accepted Atari portrait presentation.
/// --atari-presentation is a valueless compatibility alias; it is not recording data.
/// --baseline-portrait-presentation selects the old portrait projection for development comparison.
/// --calibration-guides enables fixed development-only guides in Atari presentation.
/// --tube-y-gain changes the rendered source cross-section Y proportion.
/// --tube-depth-y-gain scales the depth-dependent Atari camera-origin Y displacement.
/// --tube-scale uniformly scales the presented tube and attached artwork.
/// --tube-vertical-offset translates the complete presentation in screen space.
/// --gameplay-playback selects a seeded Level 1 profile;
/// --gameplay-playback-level4 selects a distinct profile on the production Level 4 configuration.
/// Both playback commands return to live input when their seeded profile ends.
/// --record-gameplay records production input with startup metadata; --playback-file restores that
/// metadata and rejects simulation overrides. Numeric Spiker calibration overrides may be
/// recorded as startup metadata. --speed remains an interactive presentation option and is never
/// part of recording identity. Recording and playback accept the file selector alongside
/// compatible options.
/// --input-diagnostic instead opens a standalone development-only input window with no gameplay.
/// --visible-test-player runs continuous adaptive production play in the normal visible window.
/// </summary>
public sealed class DebugController
{
	public const int PulsarSimulationUpdateRate = 60;
	public const int Level14RomEnemyFiringSimulationUpdateRate = 60;
	public const int Level14RomEnemyFiringDefaultHoldoffUpdates = 41;
	public const double Level14RomEnemyFiringRequested683Milliseconds = 683.333;
	public const double Level14RomEnemyFiringRequested1536Milliseconds = 1536.0;
	public const int PulsarPulseBaselineUpdates = 39;
	public const int PulsarPulseMaximumUpdates = 180;
	public const int PulsarCycleBaselineUpdates = 181;
	public const int PulsarCycleCandidateBaselineUpdates = 120;
	public const int PulsarHazardCandidateBaselineUpdates = 16;
	public const double PulsarSourceWaveMilliseconds = 5880.0 / 22050.0 * 1000.0;
	public const double PulsarMeaningfulWaveMilliseconds = 5680.0 / 22050.0 * 1000.0;

	public static bool IsSupportedPulsarDiagnosticLevel(int? startingLevel) =>
		startingLevel is 200 or >= 17 and <= 99;

	public static int PulsarDefaultCycleUpdates(int startingLevel) =>
		startingLevel is 200 or >= 17 and <= 32
			? PulsarCycleCandidateBaselineUpdates
			: PulsarCycleBaselineUpdates;

	public static int PulsarDefaultHazardUpdates(int startingLevel) =>
		startingLevel is 200 or >= 17 and <= 32
			? PulsarHazardCandidateBaselineUpdates
			: PulsarPulseBaselineUpdates;

	public static bool TryParseLevel14RomEnemyFiringDiagnostic(
		IReadOnlyList<string> arguments,
		out bool enabled,
		out float? requestedMilliseconds,
		out int? effectiveUpdates,
		out string? error)
	{
		enabled = false;
		requestedMilliseconds = null;
		effectiveUpdates = null;
		error = null;

		int flagCount = arguments.Count(argument =>
			argument == "--level14-rom-enemy-firing");
		if (flagCount > 1)
		{
			error = "--level14-rom-enemy-firing may be specified only once.";
			return false;
		}
		enabled = flagCount == 1;

		int holdoffCount = arguments.Count(argument =>
			argument == "--level14-enemy-shot-holdoff-ms");
		int inlineHoldoffCount = arguments.Count(argument =>
			argument.StartsWith("--level14-enemy-shot-holdoff-ms=", StringComparison.Ordinal));
		if (holdoffCount > 1)
		{
			error = "--level14-enemy-shot-holdoff-ms may be specified only once.";
			return false;
		}
		if (inlineHoldoffCount > 0)
		{
			error = "--level14-enemy-shot-holdoff-ms requires a separate value argument.";
			return false;
		}

		if (!enabled && holdoffCount == 1)
		{
			error = "--level14-enemy-shot-holdoff-ms requires --level14-rom-enemy-firing.";
			return false;
		}

		if (enabled)
		{
			if (!TryParseStartingLevel(arguments, out int? startingLevel, out error) ||
				startingLevel != 14)
			{
				error = "--level14-rom-enemy-firing requires direct Level 14 startup with --level 14 or --start-level 14.";
				return false;
			}

			float requested = (float)Level14RomEnemyFiringRequested683Milliseconds;
			if (holdoffCount == 1)
			{
				int optionIndex = Array.FindIndex(
					arguments.ToArray(),
					argument => argument == "--level14-enemy-shot-holdoff-ms");
				if (optionIndex + 1 >= arguments.Count ||
					arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal) ||
					!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
						CultureInfo.InvariantCulture, out requested) ||
					!float.IsFinite(requested) ||
					requested <= 0 ||
					requested > 86_400_000)
				{
					error = "--level14-enemy-shot-holdoff-ms requires a finite positive invariant-culture value no greater than 86400000 ms.";
					return false;
				}
			}

			double unquantizedUpdates =
				requested * Level14RomEnemyFiringSimulationUpdateRate / 1000.0;
			int roundedUpdates = (int)Math.Round(unquantizedUpdates,
				MidpointRounding.AwayFromZero);
			if (roundedUpdates < 1)
				roundedUpdates = 1;

			requestedMilliseconds = holdoffCount == 1
				? requested
				: (float)Level14RomEnemyFiringRequested683Milliseconds;
			effectiveUpdates = roundedUpdates;
		}
		return true;
	}

	public static bool TryParsePulsarDiagnosticOptionCompatibility(
		IReadOnlyList<string> arguments,
		out string? error)
	{
		error = null;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index] == "--pulsar-pulse-duration-ms" ||
				arguments[index].StartsWith("--pulsar-pulse-duration-ms=", StringComparison.Ordinal))
			{
				error = "--pulsar-pulse-duration-ms is obsolete and is no longer supported; " +
					"use --pulsar-hazard-ms <value> for the destructive interval " +
					"and --pulsar-cycle-ms <value> for the complete Pulsar global cycle.";
				return false;
			}
		}
		return true;
	}

	public static bool TryParsePulsarCycleMs(
		IReadOnlyList<string> arguments,
		out float? requestedMilliseconds,
		out int? effectiveUpdates,
		out string? error)
	{
		requestedMilliseconds = null;
		effectiveUpdates = null;
		error = null;

		if (!TryParsePulsarDiagnosticOptionCompatibility(arguments, out error))
			return false;

		int optionIndex = -1;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith("--pulsar-cycle-ms=", StringComparison.Ordinal))
			{
				error = "--pulsar-cycle-ms requires a separate value argument.";
				return false;
			}
			if (arguments[index] != "--pulsar-cycle-ms")
				continue;
			if (optionIndex >= 0)
			{
				error = "--pulsar-cycle-ms may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		if (!TryParseStartingLevel(arguments, out int? startingLevel, out error) ||
			!IsSupportedPulsarDiagnosticLevel(startingLevel))
		{
			error = "--pulsar-cycle-ms is only valid with --start-level 17-99 or --start-level 200, or with --level 17-99.";
			return false;
		}
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal) ||
			!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
				CultureInfo.InvariantCulture, out float requested) ||
			!float.IsFinite(requested) ||
			requested <= 0)
		{
			error = "--pulsar-cycle-ms requires a finite positive invariant-culture value.";
			return false;
		}

		double unquantizedUpdates = requested * PulsarSimulationUpdateRate / 1000.0;
		int roundedUpdates = (int)Math.Round(unquantizedUpdates,
			MidpointRounding.AwayFromZero);
		if (roundedUpdates < 1)
			roundedUpdates = 1;

		requestedMilliseconds = requested;
		effectiveUpdates = roundedUpdates;
		return true;
	}

	public static bool TryParsePulsarHazardMs(
		IReadOnlyList<string> arguments,
		out float? requestedMilliseconds,
		out int? effectiveUpdates,
		out string? error)
	{
		requestedMilliseconds = null;
		effectiveUpdates = null;
		error = null;

		if (!TryParsePulsarDiagnosticOptionCompatibility(arguments, out error))
			return false;

		int optionIndex = -1;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith("--pulsar-hazard-ms=", StringComparison.Ordinal))
			{
				error = "--pulsar-hazard-ms requires a separate value argument.";
				return false;
			}
			if (arguments[index] != "--pulsar-hazard-ms")
				continue;
			if (optionIndex >= 0)
			{
				error = "--pulsar-hazard-ms may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		if (!TryParseStartingLevel(arguments, out int? startingLevel, out error) ||
			!IsSupportedPulsarDiagnosticLevel(startingLevel))
		{
			error = "--pulsar-hazard-ms is only valid with --start-level 17-99 or --start-level 200, or with --level 17-99.";
			return false;
		}
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal) ||
			!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
				CultureInfo.InvariantCulture, out float requested) ||
			!float.IsFinite(requested) ||
			requested <= 0)
		{
			error = "--pulsar-hazard-ms requires a finite positive invariant-culture value.";
			return false;
		}

		int roundedUpdates = (int)Math.Round(
			requested * PulsarSimulationUpdateRate / 1000.0,
			MidpointRounding.AwayFromZero);
		if (roundedUpdates < 1)
			roundedUpdates = 1;

		requestedMilliseconds = requested;
		effectiveUpdates = roundedUpdates;
		return true;
	}

	public static bool TryParsePulsarPulseAudioRate(
		IReadOnlyList<string> arguments,
		out float? playbackRate,
		out string? error)
	{
		playbackRate = null;
		error = null;

		int optionIndex = -1;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith("--pulsar-audio-rate=", StringComparison.Ordinal))
			{
				error = "--pulsar-audio-rate requires a separate value argument.";
				return false;
			}
			if (arguments[index] != "--pulsar-audio-rate")
				continue;
			if (optionIndex >= 0)
			{
				error = "--pulsar-audio-rate may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		if (!TryParsePulsarDiagnosticOptionCompatibility(arguments, out error))
			return false;
		if (!TryParseStartingLevel(arguments, out int? startingLevel, out error) ||
			!IsSupportedPulsarDiagnosticLevel(startingLevel))
		{
			error = "--pulsar-audio-rate is only valid with --start-level 17-99 or --start-level 200, or with --level 17-99.";
			return false;
		}
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal) ||
			!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
				CultureInfo.InvariantCulture, out float rate) ||
			!float.IsFinite(rate) ||
			rate <= 0)
		{
			error = "--pulsar-audio-rate requires a finite positive invariant-culture value.";
			return false;
		}

		playbackRate = rate;
		return true;
	}

	public static bool TryParsePulsarModulation(
		IReadOnlyList<string> arguments,
		out double modulationHz,
		out string? error)
	{
		modulationHz = TempestAudioPrograms.DefaultPulsarModulationHz;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith("--modulation=", StringComparison.Ordinal))
			{
				error = "--modulation requires a separate value argument.";
				return false;
			}
			if (arguments[index] != "--modulation")
				continue;
			if (optionIndex >= 0)
			{
				error = "--modulation may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		const string requirement =
			"--modulation requires a finite invariant-culture value from 1 through 120 Hz.";
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal) ||
			!double.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
				CultureInfo.InvariantCulture, out double parsed) ||
			!TempestAudioPrograms.IsValidPulsarModulation(parsed))
		{
			error = requirement;
			return false;
		}

		modulationHz = parsed;
		return true;
	}

	public static bool TryParsePulsarSoundDuration(
		IReadOnlyList<string> arguments,
		out double? durationMilliseconds,
		out string? error)
	{
		durationMilliseconds = null;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith("--sound-duration=", StringComparison.Ordinal))
			{
				error = "--sound-duration requires a separate value argument.";
				return false;
			}
			if (arguments[index] != "--sound-duration")
				continue;
			if (optionIndex >= 0)
			{
				error = "--sound-duration may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		const string requirement =
			"--sound-duration requires a finite invariant-culture value from 100 through 2000 ms.";
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal) ||
			!double.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
				CultureInfo.InvariantCulture, out double parsed) ||
			!TempestAudioPrograms.IsValidPulsarSoundDuration(parsed))
		{
			error = requirement;
			return false;
		}

		durationMilliseconds = parsed;
		return true;
	}

	public static bool TryParseInvincible(
		IReadOnlyList<string> arguments,
		out bool invincible,
		out string? error)
	{
		invincible = false;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			string option = arguments[index];
			if (option.StartsWith("--invincible=", StringComparison.Ordinal))
			{
				error = "--invincible takes no value.";
				return false;
			}
			if (option.StartsWith("--invincib", StringComparison.Ordinal) &&
				option != "--invincible")
			{
				error = $"Unknown invincibility option '{option}'; use --invincible.";
				return false;
			}
			if (option != "--invincible")
				continue;
			if (optionIndex >= 0)
			{
				error = "--invincible may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		invincible = optionIndex >= 0;
		return true;
	}

	public static bool TryParseBackgroundOpacityOptions(
		IReadOnlyList<string> arguments,
		out BackgroundOpacityOptions options,
		out string? error)
	{
		options = new BackgroundOpacityOptions(BackgroundOpacityOptions.DefaultOpacity, false);
		error = null;
		int optionIndex = -1;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith("--background-opacity=", StringComparison.Ordinal))
			{
				error = "--background-opacity requires a separate value argument.";
				return false;
			}
			if (arguments[index] != "--background-opacity")
				continue;
			if (optionIndex >= 0)
			{
				error = "--background-opacity may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		const string requirement =
			"--background-opacity requires a finite invariant-culture value between 0 and 1 inclusive.";
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal) ||
			!double.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
				CultureInfo.InvariantCulture, out double parsed) ||
			!double.IsFinite(parsed) || parsed < 0 || parsed > 1)
		{
			error = requirement;
			return false;
		}
		if (HeadlessGameplayPlaybackCli.IsRequested(arguments))
		{
			error = "--background-opacity applies only to an interactive window, not headless playback analysis.";
			return false;
		}
		options = new BackgroundOpacityOptions((float)parsed, true);
		return true;
	}

	public static bool TryParseStartingLevel(
		IReadOnlyList<string> arguments,
		out int? startingLevel,
		out string? error)
	{
		startingLevel = null;
		error = null;
		int optionIndex = -1;
		string? selectedOption = null;

		for (int index = 0; index < arguments.Count; index++)
		{
			string option = arguments[index];
			if (option.StartsWith("--start-level=", StringComparison.Ordinal))
			{
				error = "--start-level requires a separate value argument.";
				return false;
			}
			if (option is not ("--level" or "--start-level"))
				continue;
			if (optionIndex >= 0)
			{
				error = selectedOption == option
					? $"{option} may be specified only once."
					: "--level and --start-level are mutually exclusive.";
				return false;
			}
			optionIndex = index;
			selectedOption = option;
		}

		if (optionIndex < 0)
			return true;

		int highestLevel = LevelProgression.GetLastProductionLevel().DisplayedLevel;
		string requirement =
			$"{selectedOption} requires an implemented production campaign level (currently ending at Level {highestLevel}).";
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = requirement;
			return false;
		}
		if (!int.TryParse(arguments[optionIndex + 1], NumberStyles.Integer,
			CultureInfo.InvariantCulture, out int parsed) ||
			(selectedOption == "--start-level"
				? LevelProgression.GetDirectStartLevel(parsed)
				: LevelProgression.GetProductionLevel(parsed)) is null)
		{
			error = requirement;
			return false;
		}

		startingLevel = parsed;
		return true;
	}

	public static bool TryParsePortraitPerspective(
		IReadOnlyList<string> arguments,
		out float? perspective,
		out string? error)
	{
		perspective = null;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index] != "--portrait-perspective")
				continue;
			if (optionIndex >= 0)
			{
				error = "--portrait-perspective may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;

		string requirement =
			"--portrait-perspective requires a finite signed 32-bit floating-point value. " +
			"Values outside the automated validated envelope are experimental and may cause " +
			"clipping or rendering failures. Use 0 for the neutral portrait projection.";
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = requirement;
			return false;
		}
		if (!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
			CultureInfo.InvariantCulture, out float parsed) ||
			!float.IsFinite(parsed))
		{
			error = requirement;
			return false;
		}

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index] == "--legacy-presentation")
			{
				error = "--portrait-perspective cannot be combined with --legacy-presentation; omit the perspective option to use the unchanged legacy reference.";
				return false;
			}
		}

		perspective = parsed;
		return true;
	}

	public static bool TryParseAtariPresentation(
		IReadOnlyList<string> arguments,
		out bool enabled,
		out string? error)
	{
		enabled = false;
		error = null;
		string? removedOption = arguments.FirstOrDefault(option => option is
			"--atari-tube-prototype" or
			"--atari-tube-rn000f-diagnostic" or
			"--atari-tube-reference-shape-diagnostic" or
			"--level7-visible-runtime-diagnostic" or
			"--level7-framebuffer-diagnostic");
		if (removedOption is not null)
		{
			error = removedOption.StartsWith("--level7-", StringComparison.Ordinal)
				? $"{removedOption} was removed after the Level 7 presentation reconstruction was accepted."
				: $"{removedOption} was removed with the obsolete Level 7 prototype.";
			return false;
		}

		int optionCount = 0;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith("--atari-presentation=", StringComparison.Ordinal))
			{
				error = "--atari-presentation does not take a value.";
				return false;
			}
			if (arguments[index] != "--atari-presentation")
				continue;
			optionCount++;
			if (index + 1 < arguments.Count &&
				!arguments[index + 1].StartsWith("--", StringComparison.Ordinal))
			{
				error = "--atari-presentation does not take a value.";
				return false;
			}
		}

		if (optionCount > 1)
		{
			error = "--atari-presentation may be specified only once.";
			return false;
		}
		if (optionCount == 0)
			return true;
		if (arguments.Contains("--legacy-presentation", StringComparer.Ordinal))
		{
			error = "--atari-presentation is portrait-only and cannot be combined with --legacy-presentation.";
			return false;
		}
		if (arguments.Contains("--baseline-portrait-presentation", StringComparer.Ordinal))
		{
			error = "--atari-presentation cannot be combined with --baseline-portrait-presentation.";
			return false;
		}
		if (arguments.Contains("--portrait-perspective", StringComparer.Ordinal))
		{
			error = "--portrait-perspective requires --baseline-portrait-presentation and cannot be combined with --atari-presentation.";
			return false;
		}

		enabled = true;
		return true;
	}

	public static bool TryParseBaselinePortraitPresentation(
		IReadOnlyList<string> arguments,
		out bool enabled,
		out string? error)
	{
		enabled = false;
		error = null;
		int optionCount = 0;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith(
				"--baseline-portrait-presentation=", StringComparison.Ordinal))
			{
				error = "--baseline-portrait-presentation does not take a value.";
				return false;
			}
			if (arguments[index] != "--baseline-portrait-presentation")
				continue;
			optionCount++;
			if (index + 1 < arguments.Count &&
				!arguments[index + 1].StartsWith("--", StringComparison.Ordinal))
			{
				error = "--baseline-portrait-presentation does not take a value.";
				return false;
			}
		}

		if (optionCount > 1)
		{
			error = "--baseline-portrait-presentation may be specified only once.";
			return false;
		}
		if (optionCount == 0)
			return true;
		if (arguments.Contains("--atari-presentation", StringComparer.Ordinal))
		{
			error = "--baseline-portrait-presentation cannot be combined with --atari-presentation.";
			return false;
		}
		if (arguments.Contains("--legacy-presentation", StringComparer.Ordinal))
		{
			error = "--baseline-portrait-presentation cannot be combined with --legacy-presentation.";
			return false;
		}

		enabled = true;
		return true;
	}

	public static bool TryParsePresentationSelection(
		IReadOnlyList<string> arguments,
		out PresentationSelection selection,
		out string? error)
	{
		selection = default;
		error = null;
		if (!TryParseAtariPresentation(arguments, out bool atariAliasSpecified, out error) ||
			!TryParseBaselinePortraitPresentation(arguments,
				out bool baselinePortraitSpecified, out error))
			return false;

		if (arguments.Contains("--portrait-perspective", StringComparer.Ordinal) &&
			!baselinePortraitSpecified)
		{
			error = "--portrait-perspective applies to the old portrait projection and requires --baseline-portrait-presentation.";
			return false;
		}

		bool headlessPlaybackAnalysis = HeadlessGameplayPlaybackCli.IsRequested(arguments);
		bool inputDiagnostic = UseInputDiagnostic(arguments);
		if (!TryValidateAtariPresentationContext(
			atariAliasSpecified, headlessPlaybackAnalysis, inputDiagnostic, out error))
			return false;
		if (baselinePortraitSpecified && (headlessPlaybackAnalysis || inputDiagnostic))
		{
			error = "--baseline-portrait-presentation applies only to interactive Tempest rendering.";
			return false;
		}

		PresentationSelectionKind kind = headlessPlaybackAnalysis
			? PresentationSelectionKind.HeadlessPlayback
			: inputDiagnostic
				? PresentationSelectionKind.InputDiagnostic
				: baselinePortraitSpecified
					? PresentationSelectionKind.BaselinePortraitDiagnostic
					: arguments.Contains("--legacy-presentation", StringComparer.Ordinal)
						? PresentationSelectionKind.LegacyFourThree
						: atariAliasSpecified
							? PresentationSelectionKind.AtariCompatibilityAlias
							: PresentationSelectionKind.DefaultAtariPortrait;
		selection = new PresentationSelection(kind);
		return true;
	}

	public static bool TryValidateAtariPresentationContext(
		bool enabled,
		bool headlessPlaybackAnalysis,
		bool inputDiagnostic,
		out string? error)
	{
		error = null;
		if (!enabled)
			return true;
		if (headlessPlaybackAnalysis)
		{
			error = "--atari-presentation applies only to interactive rendering, not headless playback analysis.";
			return false;
		}

		if (inputDiagnostic)
		{
			error = "--atari-presentation applies only to interactive Tempest rendering, not --input-diagnostic.";
			return false;
		}
		return true;
	}

	public static bool TryParseCalibrationGuides(
		IReadOnlyList<string> arguments,
		out bool enabled,
		out string? error)
	{
		enabled = false;
		error = null;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith("--calibration-guides=", StringComparison.Ordinal))
			{
				error = "--calibration-guides does not take a value.";
				return false;
			}
			if (arguments[index] != "--calibration-guides")
				continue;
			if (enabled)
			{
				error = "--calibration-guides may be specified only once.";
				return false;
			}
			if (index + 1 < arguments.Count &&
				!arguments[index + 1].StartsWith("--", StringComparison.Ordinal))
			{
				error = "--calibration-guides does not take a value.";
				return false;
			}
			enabled = true;
		}
		if (enabled &&
			(!TryParsePresentationSelection(arguments, out PresentationSelection selection,
				out error) || !selection.UsesAtariPresentation))
		{
			error ??= "--calibration-guides requires the accepted Atari presentation; it is incompatible with baseline portrait and 4:3 modes.";
			return false;
		}
		return true;
	}

	public static bool TryParseTubeYGainOptions(
		IReadOnlyList<string> arguments,
		out TubeYGainOptions options,
		out string? error)
	{
		options = new TubeYGainOptions(TubeYGainOptions.DefaultGain, false);
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith("--tube-y-gain=", StringComparison.Ordinal))
			{
				error = "--tube-y-gain requires a separate value argument.";
				return false;
			}
			if (arguments[index] != "--tube-y-gain")
				continue;
			if (optionIndex >= 0)
			{
				error = "--tube-y-gain may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;

		const string requirement = "--tube-y-gain requires a positive finite invariant-culture value.";
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = requirement;
			return false;
		}
		if (!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
			CultureInfo.InvariantCulture, out float parsed) ||
			!float.IsFinite(parsed) ||
			parsed <= 0)
		{
			error = requirement;
			return false;
		}

		if (!TryParsePresentationSelection(arguments, out PresentationSelection selection,
			out error))
			return false;
		if (!selection.UsesAtariPresentation)
		{
			error = "--tube-y-gain requires the accepted Atari presentation and is incompatible with baseline portrait and 4:3 modes.";
			return false;
		}

		if (!TryParseStartingLevel(arguments, out int? startingLevel, out error))
			return false;
		if (startingLevel is not null ||
			arguments.Contains("--playback-file", StringComparer.Ordinal))
		{
			options = new TubeYGainOptions(parsed, true);
			return true;
		}

		error = "--tube-y-gain requires --level, --start-level, or --playback-file.";
		return false;
	}

	public static bool TryParseTubeDepthYGainOptions(
		IReadOnlyList<string> arguments,
		out TubeDepthYGainOptions options,
		out string? error)
	{
		options = new TubeDepthYGainOptions(TubeDepthYGainOptions.DefaultGain, false);
		error = null;
		int optionIndex = -1;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith("--tube-depth-y-gain=", StringComparison.Ordinal))
			{
				error = "--tube-depth-y-gain requires a separate value argument.";
				return false;
			}
			if (arguments[index] != "--tube-depth-y-gain")
				continue;
			if (optionIndex >= 0)
			{
				error = "--tube-depth-y-gain may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		const string requirement =
			"--tube-depth-y-gain requires a finite signed invariant-culture value.";
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal) ||
			!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
				CultureInfo.InvariantCulture, out float parsed) || !float.IsFinite(parsed))
		{
			error = requirement;
			return false;
		}
		if (!TryParsePresentationSelection(arguments, out PresentationSelection selection, out error))
			return false;
		if (!selection.UsesAtariPresentation)
		{
			error = "--tube-depth-y-gain requires the accepted Atari presentation and is incompatible with baseline portrait and 4:3 modes.";
			return false;
		}
		if (!TryParseStartingLevel(arguments, out int? startingLevel, out error))
			return false;
		if (startingLevel is not null ||
			arguments.Contains("--playback-file", StringComparer.Ordinal))
		{
			options = new TubeDepthYGainOptions(parsed, true);
			return true;
		}
		error = "--tube-depth-y-gain requires --level, --start-level, or --playback-file.";
		return false;
	}

	public static bool TryParseTubeScaleOptions(
		IReadOnlyList<string> arguments,
		out TubeScaleOptions options,
		out string? error)
	{
		options = new TubeScaleOptions(TubeScaleOptions.DefaultScale, false);
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith("--tube-scale=", StringComparison.Ordinal))
			{
				error = "--tube-scale requires a separate value argument.";
				return false;
			}
			if (arguments[index] != "--tube-scale")
				continue;
			if (optionIndex >= 0)
			{
				error = "--tube-scale may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;

		const string requirement =
			"--tube-scale requires a positive finite invariant-culture value.";
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = requirement;
			return false;
		}
		if (!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
			CultureInfo.InvariantCulture, out float parsed) ||
			!float.IsFinite(parsed) || parsed <= 0)
		{
			error = requirement;
			return false;
		}

		if (!TryParsePresentationSelection(arguments, out PresentationSelection selection,
			out error))
			return false;
		if (!selection.UsesAtariPresentation)
		{
			error = "--tube-scale requires the accepted Atari presentation and is incompatible with baseline portrait and 4:3 modes.";
			return false;
		}

		if (!TryParseStartingLevel(arguments, out int? startingLevel, out error))
			return false;
		if (startingLevel is not null ||
			arguments.Contains("--playback-file", StringComparer.Ordinal))
		{
			options = new TubeScaleOptions(parsed, true);
			return true;
		}

		error = "--tube-scale requires --level, --start-level, or --playback-file.";
		return false;
	}

	public static bool TryParseTubeVerticalOffsetOptions(
		IReadOnlyList<string> arguments,
		out TubeVerticalOffsetOptions options,
		out string? error)
	{
		options = new TubeVerticalOffsetOptions(
			TubeVerticalOffsetOptions.DefaultOffset, false);
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index].StartsWith("--tube-vertical-offset=", StringComparison.Ordinal))
			{
				error = "--tube-vertical-offset requires a separate value argument.";
				return false;
			}
			if (arguments[index] != "--tube-vertical-offset")
				continue;
			if (optionIndex >= 0)
			{
				error = "--tube-vertical-offset may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;

		const string requirement =
			"--tube-vertical-offset requires a finite signed invariant-culture value.";
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = requirement;
			return false;
		}
		if (!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
			CultureInfo.InvariantCulture, out float parsed) ||
			!float.IsFinite(parsed))
		{
			error = requirement;
			return false;
		}

		if (!TryParsePresentationSelection(arguments, out PresentationSelection selection,
			out error))
			return false;
		if (!selection.UsesAtariPresentation)
		{
			error = "--tube-vertical-offset requires the accepted Atari presentation and is incompatible with baseline portrait and 4:3 modes.";
			return false;
		}

		if (!TryParseStartingLevel(arguments, out int? startingLevel, out error))
			return false;
		if (startingLevel is not null ||
			arguments.Contains("--playback-file", StringComparer.Ordinal))
		{
			options = new TubeVerticalOffsetOptions(parsed, true);
			return true;
		}

		error = "--tube-vertical-offset requires --level, --start-level, or --playback-file.";
		return false;
	}

	public static bool TryParseAtariHudCalibrationOptions(
		IReadOnlyList<string> arguments,
		out AtariHudCalibrationOptions options,
		out string? error)
	{
		options = new AtariHudCalibrationOptions();
		error = null;

		float? scoreRight = null;
		float? scoreBaselineY = null;
		float? scoreScale = null;
		float? highScoreStartX = null;
		float? highScoreBaselineY = null;
		float? highScoreScale = null;
		float? levelStartX = null;
		float? levelBaselineY = null;
		float? levelScale = null;
		float? reserveLifeStartX = null;
		float? reserveLifeBaselineY = null;
		float? reserveLifeScale = null;
		float? reserveLifeAdvance = null;
		HashSet<string> seen = new(StringComparer.Ordinal);

		for (int index = 0; index < arguments.Count; index++)
		{
			string argument = arguments[index];
			if (argument.StartsWith("--hud-", StringComparison.Ordinal))
			{
				int equalsIndex = argument.IndexOf('=');
				if (equalsIndex >= 0)
				{
					error = $"{argument[..equalsIndex]} requires a separate value argument.";
					return false;
				}
			}

			bool isScale = argument is "--hud-score-scale" or "--hud-high-scale" or
				"--hud-level-scale" or "--hud-lives-scale";
			bool isCoordinate = argument is "--hud-score-x" or "--hud-score-y" or
				"--hud-high-x" or "--hud-high-y" or "--hud-level-x" or
				"--hud-level-y" or "--hud-lives-x" or "--hud-lives-y";
			bool isLivesAdvance = argument == "--hud-lives-advance";
			if (!isScale && !isCoordinate && !isLivesAdvance)
				continue;

			if (!seen.Add(argument))
			{
				error = $"{argument} may be specified only once.";
				return false;
			}
			if (index + 1 >= arguments.Count ||
				arguments[index + 1].StartsWith("--", StringComparison.Ordinal))
			{
				error = isScale
					? $"{argument} requires a positive finite invariant-culture value."
					: $"{argument} requires a finite signed invariant-culture value.";
				return false;
			}

			string value = arguments[++index];
			if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture,
					out float parsed) ||
				!float.IsFinite(parsed) ||
				(isScale && parsed <= 0))
			{
				error = isScale
					? $"{argument} requires a positive finite invariant-culture value."
					: $"{argument} requires a finite signed invariant-culture value.";
				return false;
			}

			switch (argument)
			{
				case "--hud-score-x": scoreRight = parsed; break;
				case "--hud-score-y": scoreBaselineY = parsed; break;
				case "--hud-score-scale": scoreScale = parsed; break;
				case "--hud-high-x": highScoreStartX = parsed; break;
				case "--hud-high-y": highScoreBaselineY = parsed; break;
				case "--hud-high-scale": highScoreScale = parsed; break;
				case "--hud-level-x": levelStartX = parsed; break;
				case "--hud-level-y": levelBaselineY = parsed; break;
				case "--hud-level-scale": levelScale = parsed; break;
				case "--hud-lives-x": reserveLifeStartX = parsed; break;
				case "--hud-lives-y": reserveLifeBaselineY = parsed; break;
				case "--hud-lives-scale": reserveLifeScale = parsed; break;
				case "--hud-lives-advance": reserveLifeAdvance = parsed; break;
			}
		}

		bool anyExplicit = seen.Count > 0;
		if (anyExplicit)
		{
			if (!TryParsePresentationSelection(arguments, out PresentationSelection selection,
				out error))
				return false;
			if (!selection.UsesAtariPresentation)
			{
				error = "Atari HUD calibration controls require the accepted Atari presentation and are incompatible with baseline portrait and 4:3 modes.";
				return false;
			}
		}

		options = new AtariHudCalibrationOptions(
			scoreRight,
			scoreBaselineY,
			scoreScale,
			highScoreStartX,
			highScoreBaselineY,
			highScoreScale,
			levelStartX,
			levelBaselineY,
			levelScale,
			reserveLifeStartX,
			reserveLifeBaselineY,
			reserveLifeScale,
			reserveLifeAdvance);
		return true;
	}

	public static bool TryParseScoreSizeOptions(
		IReadOnlyList<string> arguments,
		out ScoreSizeOptions options,
		out string? error)
	{
		options = ScoreSizeOptions.Default;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			string argument = arguments[index];
			if (!argument.Equals("--ScoreSize", StringComparison.Ordinal) &&
				!argument.StartsWith("--ScoreSize=", StringComparison.Ordinal))
				continue;
			if (argument.Contains('='))
			{
				error = "--ScoreSize requires a separate value argument.";
				return false;
			}
			if (optionIndex >= 0)
			{
				error = "--ScoreSize may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = "--ScoreSize requires a finite multiplier from 0.5 through 1.5.";
			return false;
		}
		if (!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
				CultureInfo.InvariantCulture, out float multiplier) ||
			!float.IsFinite(multiplier) ||
			multiplier < ScoreSizeOptions.MinimumMultiplier ||
			multiplier > ScoreSizeOptions.MaximumMultiplier)
		{
			error = "--ScoreSize requires a finite multiplier from 0.5 through 1.5.";
			return false;
		}

		options = new ScoreSizeOptions(multiplier, WasExplicitlySpecified: true);
		return true;
	}

	public static bool TryParseStartingScore(
		IReadOnlyList<string> arguments,
		out int? startingScore,
		out string? error)
	{
		startingScore = null;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			string argument = arguments[index];
			if (!argument.Equals("--StartingScore", StringComparison.Ordinal) &&
				!argument.StartsWith("--StartingScore=", StringComparison.Ordinal))
				continue;
			if (argument.Contains('='))
			{
				error = "--StartingScore requires a separate value argument.";
				return false;
			}
			if (optionIndex >= 0)
			{
				error = "--StartingScore may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		string requirement =
			$"--StartingScore requires an integer value from 0 through " +
			$"{ScoreSystem.MaximumInitialScore}.";
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = requirement;
			return false;
		}
		if (!int.TryParse(arguments[optionIndex + 1], NumberStyles.Integer,
				CultureInfo.InvariantCulture, out int parsed) ||
			parsed is < 0 or > ScoreSystem.MaximumInitialScore)
		{
			error = requirement;
			return false;
		}

		startingScore = parsed;
		return true;
	}

	public static bool TryParseBonusLives(
		IReadOnlyList<string> arguments,
		out int interval,
		out string? error)
	{
		interval = BonusLifeConfiguration.DefaultInterval;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			string argument = arguments[index];
			if (!argument.Equals("--BonusLives", StringComparison.Ordinal) &&
				!argument.StartsWith("--BonusLives=", StringComparison.Ordinal))
				continue;
			if (argument.Contains('='))
			{
				error = "--BonusLives requires a separate value argument.";
				return false;
			}
			if (optionIndex >= 0)
			{
				error = "--BonusLives may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		const string requirement =
			"--BonusLives requires one of: 0, 5000, 10000, 15000, 20000.";
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal) ||
			!int.TryParse(arguments[optionIndex + 1], NumberStyles.Integer,
				CultureInfo.InvariantCulture, out int parsed) ||
			!BonusLifeConfiguration.IsSupported(parsed))
		{
			error = requirement;
			return false;
		}

		interval = parsed;
		return true;
	}

	public static bool TryParseGameOverDensityMultiplier(
		IReadOnlyList<string> arguments,
		out double multiplier,
		out string? error)
	{
		// This is Neal's accepted manual calibration for the current four-burst translation.
		multiplier = 2.0;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index] != "--game-over-density")
				continue;
			if (optionIndex >= 0)
			{
				error = "--game-over-density may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = "--game-over-density requires a positive finite numeric value.";
			return false;
		}
		if (!double.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
			CultureInfo.InvariantCulture, out double parsed) ||
			!double.IsFinite(parsed) || parsed <= 0)
		{
			error = "--game-over-density requires a positive finite numeric value.";
			return false;
		}

		multiplier = parsed;
		return true;
	}

	public static bool TryParseRimSpeedMultiplier(
		IReadOnlyList<string> arguments,
		out double multiplier,
		out string? error)
	{
		multiplier = 1.0;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index] != "--rim-speed")
				continue;
			if (optionIndex >= 0)
			{
				error = "--rim-speed may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = "--rim-speed requires a positive finite numeric value.";
			return false;
		}
		if (!double.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
			CultureInfo.InvariantCulture, out double parsed) ||
			!double.IsFinite(parsed) || parsed <= 0)
		{
			error = "--rim-speed requires a positive finite numeric value.";
			return false;
		}

		multiplier = parsed;
		return true;
	}

	public static bool TryParseLevel7SpikerSpeedOverride(
		IReadOnlyList<string> arguments,
		out float? speed,
		out string? error)
	{
		speed = null;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index] != "--level7-spiker-speed")
				continue;
			if (optionIndex >= 0)
			{
				error = "--level7-spiker-speed may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = BuildLevel7SpikerSpeedError();
			return false;
		}
		if (!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
			CultureInfo.InvariantCulture, out float parsed) ||
			!float.IsFinite(parsed) ||
		parsed < GameplayStartupConfiguration.MinimumLevel7SpikerSpeedOverride ||
		parsed > GameplayStartupConfiguration.MaximumLevel7SpikerSpeedOverride)
		{
			error = BuildLevel7SpikerSpeedError();
			return false;
		}

		speed = parsed;
		return true;
	}

	private static string BuildLevel7SpikerSpeedError() =>
		$"--level7-spiker-speed requires a finite value from " +
		$"{GameplayStartupConfiguration.MinimumLevel7SpikerSpeedOverride.ToString("0.000", CultureInfo.InvariantCulture)} through " +
		$"{GameplayStartupConfiguration.MaximumLevel7SpikerSpeedOverride.ToString("0.000", CultureInfo.InvariantCulture)}.";

	public static bool TryParseLevel9SpikerSpeedOverride(
		IReadOnlyList<string> arguments,
		out float? speed,
		out string? error)
	{
		speed = null;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index] != "--level9-spiker-speed")
				continue;
			if (optionIndex >= 0)
			{
				error = "--level9-spiker-speed may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = BuildLevel9SpikerSpeedError();
			return false;
		}
		if (!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
			CultureInfo.InvariantCulture, out float parsed) ||
			!float.IsFinite(parsed) ||
			parsed < GameplayStartupConfiguration.MinimumLevel9SpikerSpeedOverride ||
			parsed > GameplayStartupConfiguration.MaximumLevel9SpikerSpeedOverride)
		{
			error = BuildLevel9SpikerSpeedError();
			return false;
		}

		speed = parsed;
		return true;
	}

	private static string BuildLevel9SpikerSpeedError() =>
		$"--level9-spiker-speed requires a finite value from " +
		$"{GameplayStartupConfiguration.MinimumLevel9SpikerSpeedOverride.ToString("0.000", CultureInfo.InvariantCulture)} through " +
		$"{GameplayStartupConfiguration.MaximumLevel9SpikerSpeedOverride.ToString("0.000", CultureInfo.InvariantCulture)}.";

	public static bool TryParseEnemyFiringOpportunityHz(
		IReadOnlyList<string> arguments,
		out double opportunityHz,
		out string? error)
	{
		opportunityHz = GameplayStartupConfiguration.DefaultEnemyFiringOpportunityHz;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index] != "--enemy-firing-hz")
				continue;
			if (optionIndex >= 0)
			{
				error = "--enemy-firing-hz may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = "--enemy-firing-hz requires a finite positive firing-opportunity rate in Hz.";
			return false;
		}
		if (!double.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
				CultureInfo.InvariantCulture, out opportunityHz) ||
			!double.IsFinite(opportunityHz) ||
			opportunityHz <= 0)
		{
			error = "--enemy-firing-hz requires a finite positive firing-opportunity rate in Hz.";
			return false;
		}

		return true;
	}

	public static bool TryParseInteractiveSpeedOptions(
		IReadOnlyList<string> arguments,
		out InteractiveSpeedOptions options,
		out string? error)
	{
		options = InteractiveSpeedOptions.Normal;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index] != "--speed")
				continue;
			if (optionIndex >= 0)
			{
				error = "--speed may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = "--speed requires a finite numeric multiplier from 0.25 through 4.0.";
			return false;
		}
		if (!double.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
			CultureInfo.InvariantCulture, out double multiplier) ||
			!InteractiveSpeedOptions.TryCreate(multiplier, out InteractiveSpeedOptions? parsed))
		{
			error = "--speed requires a finite numeric multiplier from 0.25 through 4.0.";
			return false;
		}

		options = parsed;
		return true;
	}

	public static bool TryParseSpinnerSensitivityOptions(
		IReadOnlyList<string> arguments,
		out SpinnerSensitivityOptions options,
		out string? error)
	{
		options = SpinnerSensitivityOptions.Default;
		error = null;
		int optionIndex = -1;

		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index] != "--spinner-sensitivity")
				continue;
			if (optionIndex >= 0)
			{
				error = "--spinner-sensitivity may be specified only once.";
				return false;
			}
			optionIndex = index;
		}

		if (optionIndex < 0)
			return true;
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = "--spinner-sensitivity requires a finite numeric multiplier from 0.1 through 4.0.";
			return false;
		}
		if (!float.TryParse(arguments[optionIndex + 1], NumberStyles.Float,
			CultureInfo.InvariantCulture, out float multiplier) ||
			!SpinnerSensitivityOptions.TryCreate(multiplier, out SpinnerSensitivityOptions? parsed))
		{
			error = "--spinner-sensitivity requires a finite numeric multiplier from 0.1 through 4.0.";
			return false;
		}

		options = parsed;
		return true;
	}

	public static bool TryParseGameplayFileCommand(
		IReadOnlyList<string> arguments,
		out GameplayFileCommand? command,
		out string? error)
	{
		command = null;
		error = null;
		if (!TryParsePortraitPerspective(arguments, out _, out error))
			return false;
		if (!TryParsePresentationSelection(arguments, out _, out error))
			return false;
		if (!TryParseEnemyFiringOpportunityHz(arguments, out _, out error))
			return false;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index] == "--level7-spiker-match-tanker-speed")
			{
				error = "--level7-spiker-match-tanker-speed is no longer needed; " +
					"normal Level 7 Spikers now use the accepted Tanker movement rate.";
				return false;
			}
		}

		int optionIndex = -1;
		GameplayFileMode mode = default;

		for (int index = 0; index < arguments.Count; index++)
		{
			GameplayFileMode? foundMode = arguments[index] switch
			{
				"--record-gameplay" => GameplayFileMode.Record,
				"--playback-file" => GameplayFileMode.Playback,
				_ => null
			};
			if (foundMode is null)
				continue;
			if (optionIndex >= 0)
			{
				error = "Recording and file playback are mutually exclusive and may be specified only once.";
				return false;
			}

			optionIndex = index;
			mode = foundMode.Value;
		}

		if (optionIndex < 0)
			return true;
		bool visibleAdaptiveTestPlayer =
			arguments.Contains("--visible-test-player", StringComparer.Ordinal);
		if (visibleAdaptiveTestPlayer)
		{
			if (mode != GameplayFileMode.Record)
			{
				error = "--visible-test-player cannot be combined with --playback-file.";
				return false;
			}
			if (!TryParseVisibleAdaptiveTestPlayer(
				    arguments, out _, out error) ||
			    !TryParseVisibleAdaptiveTestPlayerSeed(
				    arguments, out _, out error))
				return false;
		}
		if (!TryParseStartingLevel(arguments, out int? startingLevel, out error))
			return false;
		if (!TryParsePulsarDiagnosticOptionCompatibility(arguments, out error))
			return false;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (arguments[index] is "--pulsar-cycle-ms" or "--pulsar-hazard-ms" or
				"--pulsar-audio-rate")
			{
				if (mode == GameplayFileMode.Playback)
				{
					error = "--playback-file restores Pulsar calibration from recording metadata; " +
						$"'{arguments[index]}' is not allowed.";
					return false;
				}
			}
			if (arguments[index] is "--level14-rom-enemy-firing" or
				"--level14-enemy-shot-holdoff-ms")
			{
				if (mode == GameplayFileMode.Playback)
				{
					error = "--playback-file restores Level 14 diagnostic calibration from recording metadata; " +
						$"'{arguments[index]}' is not allowed.";
					return false;
				}
			}
		}
		int? pulsarCycleUpdates = null;
		int? pulsarHazardUpdates = null;
		float? pulsarPulseAudioRate = null;
		if (!TryParsePulsarCycleMs(arguments, out _, out pulsarCycleUpdates, out error))
			return false;
		if (!TryParsePulsarHazardMs(arguments, out _, out pulsarHazardUpdates, out error))
			return false;
		if (!TryParsePulsarPulseAudioRate(arguments, out pulsarPulseAudioRate, out error))
			return false;
		int effectiveCycleUpdates =
			pulsarCycleUpdates ??
			(startingLevel is int cycleLevel
				? PulsarDefaultCycleUpdates(cycleLevel)
				: PulsarCycleCandidateBaselineUpdates);
		int effectiveHazardUpdates =
			pulsarHazardUpdates ??
			(startingLevel is int hazardLevel
				? PulsarDefaultHazardUpdates(hazardLevel)
				: PulsarHazardCandidateBaselineUpdates);
		if (effectiveHazardUpdates >= effectiveCycleUpdates)
		{
			error = "Pulsar destructive duration must be less than the total cycle duration.";
			return false;
		}
		if (!TryParseBackgroundOpacityOptions(arguments, out _, out error))
			return false;
		if (!TryParseTubeYGainOptions(arguments, out _, out error))
			return false;
		if (!TryParseTubeScaleOptions(arguments, out _, out error))
			return false;
		if (!TryParseTubeVerticalOffsetOptions(arguments, out _, out error))
			return false;
		if (!TryParseAtariHudCalibrationOptions(arguments, out _, out error))
			return false;
		if (!TryParseScoreSizeOptions(arguments, out _, out error))
			return false;
		if (!TryParseBonusLives(arguments, out _, out error))
			return false;
		int pathIndex = optionIndex + 1;
		if (pathIndex >= arguments.Count || string.IsNullOrWhiteSpace(arguments[pathIndex]) ||
			arguments[pathIndex].StartsWith("--", StringComparison.Ordinal))
		{
			error = $"The {arguments[optionIndex]} option requires an explicit file path.";
			return false;
		}
		if (!TryParseInteractiveSpeedOptions(arguments, out _, out error))
			return false;
		if (!TryParseSpinnerSensitivityOptions(arguments, out _, out error))
			return false;
		if (!TryParseLevel7SpikerSpeedOverride(arguments,
			out float? level7SpikerSpeedOverride, out error))
			return false;
		if (!TryParseLevel9SpikerSpeedOverride(arguments,
			out float? level9SpikerSpeedOverride, out error))
			return false;
		if (level7SpikerSpeedOverride is not null &&
			level9SpikerSpeedOverride is not null)
		{
			error = "Level 7 and Level 9 Spiker speed overrides are mutually exclusive.";
			return false;
		}
		if (mode == GameplayFileMode.Playback &&
			(level7SpikerSpeedOverride is not null ||
			 level9SpikerSpeedOverride is not null))
		{
			error = level7SpikerSpeedOverride is not null
				? "--playback-file restores Level 7 Spiker calibration from recording metadata; direct diagnostic options are not allowed."
				: "--playback-file restores Level 9 Spiker calibration from recording metadata; direct diagnostic options are not allowed.";
			return false;
		}

		int? startingLives = null;
		double? rimSpeedMultiplier = null;
		bool densitySeen = false;
		bool screenshotKeyDiagnostic = false;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (index == optionIndex)
			{
				index++;
				continue;
			}

			string option = arguments[index];
			if (option == "--level7-spiker-speed")
			{
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}
			if (option == "--level9-spiker-speed")
			{
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}
			if (option is "--pulsar-cycle-ms" or "--pulsar-hazard-ms" or
				"--pulsar-audio-rate" or "--modulation" or "--sound-duration")
			{
				if (mode == GameplayFileMode.Playback &&
					option is not ("--modulation" or "--sound-duration"))
				{
					error = "--playback-file restores Pulsar calibration from recording metadata; " +
						$"'{option}' is not allowed.";
					return false;
				}
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}
			if (option == "--visible-test-player")
			{
				if (mode != GameplayFileMode.Record)
				{
					error = "--visible-test-player cannot be combined with --playback-file.";
					return false;
				}
				continue;
			}
			if (option == "--test-player-seed")
			{
				if (!visibleAdaptiveTestPlayer)
				{
					error = "--test-player-seed requires --visible-test-player or --headless-test-player.";
					return false;
				}
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}
			if (IsGameplayScenarioOption(option))
			{
				error = $"Gameplay file modes cannot be combined with special scenario option '{option}'.";
				return false;
			}

			if (option is "--level" or "--start-level" or "--lives" or "--rim-speed")
			{
				if (mode == GameplayFileMode.Playback)
				{
					error = $"--playback-file restores simulation startup values from the recording; '{option}' is not allowed.";
					return false;
				}
				if ((option == "--lives" && startingLives is not null) ||
					(option == "--rim-speed" && rimSpeedMultiplier is not null))
				{
					error = $"{option} may be specified only once.";
					return false;
				}
				if (!TryReadOptionValue(arguments, ref index, option, out string? value, out error))
					return false;

				if (option is "--level" or "--start-level")
				{
					// The shared parser validates both startup modes against the campaign chain.
					if (!TryParseStartingLevel(arguments, out startingLevel, out error))
						return false;
				}
				else if (option == "--lives")
				{
					if (!TryParseStartingLives(
						    arguments, Player.DefaultStartingLives, out int lives,
						    out _, out error))
						return false;
					startingLives = lives;
				}
				else
				{
					if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture,
						out double multiplier) || !double.IsFinite(multiplier) || multiplier <= 0)
					{
						error = "--rim-speed requires a positive finite numeric value.";
						return false;
					}
					rimSpeedMultiplier = multiplier;
				}
				continue;
			}

			if (option == "--speed")
			{
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}

			if (option == "--enemy-firing-hz")
			{
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}

			if (option == "--BonusLives")
			{
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}

			if (option == "--invincible")
				continue;

			if (option == "--background-opacity")
			{
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}

			if (option == "--portrait-perspective")
			{
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}
			if (option == "--baseline-portrait-presentation")
				continue;
			if (option is "--atari-presentation" or "--calibration-guides")
				continue;

			if (option == "--tube-y-gain")
			{
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}

			if (option == "--tube-depth-y-gain")
			{
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}

			if (option == "--tube-scale")
			{
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}

			if (option == "--tube-vertical-offset")
			{
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}

			if (option is "--hud-score-x" or "--hud-score-y" or "--hud-score-scale" or
				"--hud-high-x" or "--hud-high-y" or "--hud-high-scale" or
				"--hud-level-x" or "--hud-level-y" or "--hud-level-scale" or
				"--hud-lives-x" or "--hud-lives-y" or "--hud-lives-scale" or
				"--hud-lives-advance")
			{
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}

			if (option == "--spinner-sensitivity")
			{
				if (mode == GameplayFileMode.Playback)
				{
					error = "--spinner-sensitivity applies only to live horizontal mouse/spinner input; recorded playback already contains effective input.";
					return false;
				}
				if (!TryReadOptionValue(arguments, ref index, option, out _, out error))
					return false;
				continue;
			}

			if (option == "--game-over-density")
			{
				if (densitySeen)
				{
					error = "--game-over-density may be specified only once.";
					return false;
				}
				if (!TryReadOptionValue(arguments, ref index, option, out string? density, out error))
					return false;
				if (!double.TryParse(density, NumberStyles.Float, CultureInfo.InvariantCulture,
					out double parsedDensity) || !double.IsFinite(parsedDensity) || parsedDensity <= 0)
				{
					error = "--game-over-density requires a positive finite numeric value.";
					return false;
				}
				densitySeen = true;
				continue;
			}

			if (option == "--screenshot-key-diagnostic")
			{
				if (mode != GameplayFileMode.Playback)
				{
					error = "--screenshot-key-diagnostic is available only with --playback-file.";
					return false;
				}
				if (screenshotKeyDiagnostic)
				{
					error = "--screenshot-key-diagnostic may be specified only once.";
					return false;
				}
				screenshotKeyDiagnostic = true;
				continue;
			}

			error = $"Unknown gameplay file option or argument '{option}'.";
			return false;
		}

		if (level9SpikerSpeedOverride is not null && startingLevel != 9)
		{
			error = "--level9-spiker-speed is only valid with --level 9.";
			return false;
		}

		command = new GameplayFileCommand(mode, arguments[pathIndex], startingLevel,
			startingLives, rimSpeedMultiplier, screenshotKeyDiagnostic,
			level7SpikerSpeedOverride, level9SpikerSpeedOverride,
			pulsarCycleUpdates, pulsarHazardUpdates, pulsarPulseAudioRate);
		return true;
	}

	private static bool TryReadOptionValue(
		IReadOnlyList<string> arguments, ref int index, string option,
		out string? value, out string? error)
	{
		value = null;
		error = null;
		if (index + 1 >= arguments.Count ||
			arguments[index + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = $"{option} requires a value.";
			return false;
		}

		value = arguments[++index];
		return true;
	}

	private static bool IsGameplayScenarioOption(string option) =>
		option is "--visible-test-player" or
			"--level2-test" or "--level3-test" or "--level4-test" or
			"--level6-test" or "--level7-test" or "--level3-geometry-test" or
			"--spiker-test" or "--tanker-test" or "--fuseball-test" or
			"--pulsar-test" or "--enemy-bullets-test" or "--input-diagnostic" or
			"--gameplay-playback" or "--gameplay-playback-level4";

	public static bool RequiresImmediateExecution(IEnumerable<string> arguments)
	{
		ArgumentNullException.ThrowIfNull(arguments);
		if (HeadlessGameplayPlaybackCli.IsRequested(arguments.ToArray()))
			return true;

		return arguments.Any(argument =>
			IsGameplayScenarioOption(argument) ||
			argument is "--record-gameplay" or "--playback-file" or
				"--invincible" or "--StartingScore" or "--capture-live-at-tick" or
				"--level14-rom-enemy-firing" or "--level14-enemy-shot-holdoff-ms" or
				"--level7-spiker-speed" or "--level9-spiker-speed" or
				"--pulsar-cycle-ms" or "--pulsar-hazard-ms" or "--pulsar-audio-rate" or
				"--baseline-portrait-presentation" or "--portrait-perspective" or
				"--calibration-guides" or "--background-opacity" or
				"--tube-y-gain" or "--tube-depth-y-gain" or
				"--tube-scale" or "--tube-vertical-offset" or
				"--game-over-density" or "--hud-score-x" or "--hud-score-y" or
				"--hud-score-scale" or "--hud-high-x" or "--hud-high-y" or
				"--hud-high-scale" or "--hud-level-x" or "--hud-level-y" or
				"--hud-level-scale" or "--hud-lives-x" or "--hud-lives-y" or
				"--hud-lives-scale" or "--hud-lives-advance");
	}

	public static bool UseInputDiagnostic(IEnumerable<string> arguments) =>
		arguments.Contains("--input-diagnostic", StringComparer.Ordinal);

	public static bool UseGameplayPlayback(IEnumerable<string> arguments) =>
		arguments.Contains("--gameplay-playback", StringComparer.Ordinal);

	public static bool TryParseVisibleAdaptiveTestPlayer(
		IReadOnlyList<string> arguments,
		out bool enabled,
		out string? error)
	{
		enabled = false;
		error = null;
		int count = arguments.Count(argument =>
			argument == "--visible-test-player");
		if (count > 1)
		{
			error = "--visible-test-player may be specified only once.";
			return false;
		}
		enabled = count == 1;
		if (!enabled)
			return TryParseVisibleAdaptiveReconstructionLevel(
				arguments, out _, out error);

		if (arguments.Contains("--invincible", StringComparer.Ordinal))
		{
			error = "--visible-test-player always uses normal damage and cannot be combined with --invincible.";
			return false;
		}
		if (!TryParseStartingLives(
			    arguments, VisibleAdaptivePlayerController.StartingLives,
			    out _, out _, out error))
			return false;
		string[] conflictingOptions =
		[
			"--start-level", "--playback-file",
			"--gameplay-playback", "--gameplay-playback-level4",
			"--input-diagnostic", "--level2-test", "--level3-test",
			"--level3-geometry-test", "--level4-test", "--level6-test",
			"--level7-test", "--spiker-test", "--tanker-test",
			"--fuseball-test", "--pulsar-test", "--enemy-bullets-test"
		];
		string? conflict = conflictingOptions.FirstOrDefault(option =>
			arguments.Contains(option, StringComparer.Ordinal));
		if (conflict is not null)
		{
			error = $"--visible-test-player cannot be combined with {conflict}.";
			return false;
		}
		if (!TryParseStartingLevel(
			    arguments, out int? startingLevel, out error))
			return false;
		if (startingLevel > VisibleAdaptivePlayerController.TerminalLevel)
		{
			error = $"--visible-test-player supports direct --level starts from " +
				$"{VisibleAdaptivePlayerController.DefaultStartingLevel} through " +
				$"{VisibleAdaptivePlayerController.TerminalLevel}.";
			return false;
		}
		if (!TryParseVisibleAdaptiveReconstructionLevel(
			    arguments, out _, out error))
			return false;
		return true;
	}

	public static bool TryParseVisibleAdaptiveReconstructionLevel(
		IReadOnlyList<string> arguments,
		out int? requestedDisplayedLevel,
		out string? error)
	{
		const string option = "--reproduce-level";
		requestedDisplayedLevel = null;
		error = null;
		if (arguments.Any(argument =>
			    argument.StartsWith(
				    $"{option}=", StringComparison.Ordinal)))
		{
			error = $"{option} requires a separate value argument.";
			return false;
		}
		int count = arguments.Count(argument => argument == option);
		if (count > 1)
		{
			error = $"{option} may be specified only once.";
			return false;
		}
		if (count == 0)
			return true;
		if (!arguments.Contains("--visible-test-player",
			    StringComparer.Ordinal))
		{
			error = $"{option} requires --visible-test-player.";
			return false;
		}
		if (arguments.Contains("--record-gameplay", StringComparer.Ordinal))
		{
			error =
				$"{option} cannot be combined with --record-gameplay; recording begins at the reconstruction boundary.";
			return false;
		}

		int optionIndex = arguments
			.Select((argument, index) => (argument, index))
			.First(item => item.argument == option)
			.index;
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--",
				StringComparison.Ordinal) ||
			!int.TryParse(
				arguments[optionIndex + 1],
				NumberStyles.Integer,
				CultureInfo.InvariantCulture,
				out int parsed))
		{
			error =
				$"{option} requires an implemented production campaign level from 1 through {VisibleAdaptivePlayerController.TerminalLevel}.";
			return false;
		}
		if (LevelProgression.GetProductionLevel(parsed) is null)
		{
			error =
				$"{option} requires an implemented production campaign level from 1 through {VisibleAdaptivePlayerController.TerminalLevel}.";
			return false;
		}
		if (!TryParseStartingLevel(
			    arguments, out int? startingLevel, out error))
			return false;
		int originalStartingLevel =
			startingLevel ??
			VisibleAdaptivePlayerController.DefaultStartingLevel;
		if (parsed <= originalStartingLevel)
		{
			error =
				$"{option} must follow the original campaign starting Level {originalStartingLevel}.";
			return false;
		}

		requestedDisplayedLevel = parsed;
		return true;
	}

	public static bool TryParseVisibleAdaptiveTestPlayerSeed(
		IReadOnlyList<string> arguments,
		out int randomSeed,
		out string? error)
	{
		const string option = "--test-player-seed";
		randomSeed = VisibleAdaptivePlayerController.DefaultRandomSeed;
		error = null;
		int optionCount = arguments.Count(argument =>
			argument == option);
		if (optionCount > 1)
		{
			error = $"{option} may be specified only once.";
			return false;
		}
		if (optionCount == 0)
			return true;
		if (!arguments.Contains("--visible-test-player", StringComparer.Ordinal) &&
			!arguments.Contains("--headless-test-player", StringComparer.Ordinal))
		{
			error = $"{option} requires --visible-test-player or --headless-test-player.";
			return false;
		}

		int optionIndex = arguments
			.Select((argument, index) => (argument, index))
			.First(item => item.argument == option)
			.index;
		if (optionIndex + 1 >= arguments.Count ||
			arguments[optionIndex + 1].StartsWith("--",
				StringComparison.Ordinal))
		{
			error = $"{option} requires a decimal integer from 0 through {int.MaxValue}.";
			return false;
		}
		string value = arguments[optionIndex + 1];
		if (!int.TryParse(value, NumberStyles.None,
			    CultureInfo.InvariantCulture, out randomSeed))
		{
			error = $"{option} must be a decimal integer from 0 through {int.MaxValue}.";
			return false;
		}
		return true;
	}

	public static bool UseVisibleAdaptiveTestPlayer(
		IEnumerable<string> arguments) =>
		arguments.Contains("--visible-test-player", StringComparer.Ordinal);

	public static bool UseDirectProductionLevelStart(IEnumerable<string> arguments) =>
		arguments.Contains("--level", StringComparer.Ordinal) ||
		arguments.Contains("--start-level", StringComparer.Ordinal);

	public static bool UseLevel4GameplayPlayback(IEnumerable<string> arguments) =>
		arguments.Contains("--gameplay-playback-level4", StringComparer.Ordinal);

	public static bool UseSpikerWave(IEnumerable<string> arguments) =>
		arguments.Contains("--spiker-test", StringComparer.Ordinal);

	// DEVELOPMENT ONLY: this fixed launch configuration is terminal and never enables progression.
	public static bool UseLevel2Test(IEnumerable<string> arguments) =>
		arguments.Contains("--level2-test", StringComparer.Ordinal);

	// DEVELOPMENT ONLY: direct access to the production-shaped mixed Level 3 wave.
	public static bool UseLevel3Test(IEnumerable<string> arguments) =>
		arguments.Contains("--level3-test", StringComparer.Ordinal);

	// DEVELOPMENT ONLY: direct access to the isolated Level 4 production candidate.
	public static bool UseLevel4Test(IEnumerable<string> arguments) =>
		arguments.Contains("--level4-test", StringComparer.Ordinal);

	// DEVELOPMENT ONLY: direct access to the production Level 6 wave and Flipper firing phase.
	public static bool UseLevel6Test(IEnumerable<string> arguments) =>
		arguments.Contains("--level6-test", StringComparer.Ordinal);

	// DEVELOPMENT ONLY: direct access to the production Level 7 wave and movement/firing policies.
	public static bool UseLevel7Test(IEnumerable<string> arguments) =>
		arguments.Contains("--level7-test", StringComparer.Ordinal);

	// DEVELOPMENT ONLY: validates the source-derived plus board, not a production mixed wave.
	public static bool UseLevel3GeometryTest(IEnumerable<string> arguments) =>
		arguments.Contains("--level3-geometry-test", StringComparer.Ordinal);

	public static bool UseEnemyBulletsTest(IEnumerable<string> arguments) =>
		arguments.Contains("--enemy-bullets-test", StringComparer.Ordinal);

	public static bool UseTankerTest(IEnumerable<string> arguments) =>
		arguments.Contains("--tanker-test", StringComparer.Ordinal);

	public static bool UseFuseballTest(IEnumerable<string> arguments) =>
		arguments.Contains("--fuseball-test", StringComparer.Ordinal);

	public static bool UsePulsarTest(IEnumerable<string> arguments) =>
		arguments.Contains("--pulsar-test", StringComparer.Ordinal);

	public static bool HasConflictingScenarios(IEnumerable<string> arguments) =>
		(UseVisibleAdaptiveTestPlayer(arguments) ? 1 : 0) +
		(UseGameplayPlayback(arguments) ? 1 : 0) +
		(UseLevel4GameplayPlayback(arguments) ? 1 : 0) +
		(UseDirectProductionLevelStart(arguments) &&
		 !UseVisibleAdaptiveTestPlayer(arguments) ? 1 : 0) +
		(UseLevel2Test(arguments) ? 1 : 0) + (UseLevel3Test(arguments) ? 1 : 0) +
		(UseLevel4Test(arguments) ? 1 : 0) + (UseLevel6Test(arguments) ? 1 : 0) +
		(UseLevel7Test(arguments) ? 1 : 0) +
		(UseLevel3GeometryTest(arguments) ? 1 : 0) +
		(UseTankerTest(arguments) ? 1 : 0) +
		(UseSpikerWave(arguments) ? 1 : 0) + (UseFuseballTest(arguments) ? 1 : 0) +
		(UsePulsarTest(arguments) ? 1 : 0) > 1;

	// Ordinary non-file launches retain the legacy fallback. Strict Test Player and file-mode
	// parsing uses TryParseStartingLives so invalid explicit values cannot be silently replaced.
	public static int GetStartingLives(IReadOnlyList<string> arguments)
	{
		return TryParseStartingLives(
			arguments, Player.DefaultStartingLives, out int lives, out _, out _)
			? lives
			: Player.DefaultStartingLives;
	}

	public static bool TryParseStartingLives(
		IReadOnlyList<string> arguments,
		int defaultStartingLives,
		out int startingLives,
		out bool wasExplicitlySpecified,
		out string? error)
	{
		ArgumentNullException.ThrowIfNull(arguments);
		startingLives = defaultStartingLives;
		wasExplicitlySpecified = false;
		error = null;
		int count = arguments.Count(argument =>
			argument == "--lives");
		if (count > 1)
		{
			error = "--lives may be specified only once.";
			return false;
		}
		if (count == 0)
			return true;

		wasExplicitlySpecified = true;
		int index = arguments
			.Select((argument, optionIndex) => (argument, optionIndex))
			.First(item => item.argument == "--lives")
			.optionIndex;
		if (index + 1 >= arguments.Count ||
			arguments[index + 1].StartsWith("--", StringComparison.Ordinal))
		{
			error = "--lives requires a value.";
			return false;
		}
		if (!int.TryParse(
			    arguments[index + 1],
			    NumberStyles.Integer,
			    CultureInfo.InvariantCulture,
			    out startingLives) ||
			startingLives <= 0)
		{
			error = "--lives requires a positive integer value.";
			return false;
		}

		return true;
	}
}
