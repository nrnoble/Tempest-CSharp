using System.Globalization;

namespace Tempest.Game.Debug;

public static class HeadlessCampaignSessionCli
{
    public const int SuccessExitCode = 0;
    public const int InvalidCommandExitCode = 2;
    public const int BoundedFailureExitCode = 1;
    public const string DefaultOutputDirectory =
        @"UserData\HeadlessCampaigns";
    public static readonly TimeSpan DefaultSessionDuration =
        TimeSpan.FromHours(1);

    public static bool IsRequested(IEnumerable<string> arguments) =>
        arguments.Contains("--headless-campaign-runner", StringComparer.Ordinal);

    public static int Run(
        IReadOnlyList<string> arguments,
        TextWriter output,
        TextWriter errors)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(errors);
        if (!TryParse(arguments, out HeadlessCampaignSessionOptions options,
                out string? error))
        {
            errors.WriteLine(error);
            return InvalidCommandExitCode;
        }

        using CancellationTokenSource cancellation = new();
        ConsoleCancelEventHandler interruptHandler = (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            cancellation.Cancel();
            output.WriteLine(
                "Ctrl+C received; stopping after the current simulation tick and persisting results.");
        };
        Console.CancelKeyPress += interruptHandler;
        try
        {
            HeadlessCampaignSessionRunResult session =
                new HeadlessCampaignSessionRunner(
                    stopRequest:
                        new ConsoleHeadlessCampaignSessionStopRequest(output)).Run(
                    options,
                    cancellation.Token,
                    output.WriteLine);
            output.WriteLine(
                $"Results saved to {session.ResultsDirectory}");
            bool hadBoundedFailure =
                session.Summary.Timeouts > 0 ||
                session.Summary.Exceptions > 0 ||
                session.Summary.InterruptedCampaigns > 0 ||
                session.Summary.CompletionStatus ==
                    HeadlessCampaignSessionStopReason.Interrupted;
            return hadBoundedFailure
                ? BoundedFailureExitCode
                : SuccessExitCode;
        }
        catch (Exception exception) when (
            exception is not OutOfMemoryException and
                not StackOverflowException and
                not AccessViolationException)
        {
            errors.WriteLine(
                $"Headless campaign runner failed: {exception.Message}");
            return BoundedFailureExitCode;
        }
        finally
        {
            Console.CancelKeyPress -= interruptHandler;
        }
    }

    internal static bool TryParse(
        IReadOnlyList<string> arguments,
        out HeadlessCampaignSessionOptions options,
        out string? error)
    {
        options = null!;
        error = null;
        if (arguments.Count(argument =>
                argument == "--headless-campaign-runner") != 1)
        {
            error =
                "--headless-campaign-runner must be specified exactly once.";
            return false;
        }
        if (arguments.Count(argument =>
                argument == "--record-campaign-failures") > 1)
        {
            error =
                "--record-campaign-failures may be specified only once.";
            return false;
        }

        string[] conflictingOptions =
        [
            "--headless-test-player", "--visible-test-player",
            "--invincible", "--start-level", "--record-gameplay",
            "--playback-file", "--gameplay-playback",
            "--gameplay-playback-level4", "--input-diagnostic"
        ];
        string? conflict = conflictingOptions.FirstOrDefault(option =>
            arguments.Contains(option, StringComparer.Ordinal));
        if (conflict is not null)
        {
            error =
                $"--headless-campaign-runner cannot be combined with {conflict}.";
            return false;
        }
        if (!RejectUnknownArguments(arguments, out error))
            return false;
        if (!DebugController.TryParseStartingLevel(
                arguments, out int? parsedLevel, out error))
            return false;
        if (!TryReadInteger(
                arguments, "--starting-level",
                VisibleAdaptivePlayerController.DefaultStartingLevel,
                VisibleAdaptivePlayerController.DefaultStartingLevel,
                out int explicitStartingLevel,
                out error))
            return false;
        bool hasStartingLevel =
            arguments.Contains("--starting-level", StringComparer.Ordinal);
        if (hasStartingLevel && parsedLevel is not null)
        {
            error =
                "--level and --starting-level are mutually exclusive.";
            return false;
        }
        int startingLevel = hasStartingLevel
            ? explicitStartingLevel
            : parsedLevel ?? VisibleAdaptivePlayerController.DefaultStartingLevel;
        if (startingLevel is <
                VisibleAdaptivePlayerController.DefaultStartingLevel or >
                VisibleAdaptivePlayerController.TerminalLevel)
        {
            error =
                $"Starting level must be from {VisibleAdaptivePlayerController.DefaultStartingLevel} " +
                $"through {VisibleAdaptivePlayerController.TerminalLevel}.";
            return false;
        }
        if (!TryReadInteger(
                arguments, "--ending-level",
                HeadlessCampaignSessionOptions.DefaultEndingLevel,
                VisibleAdaptivePlayerController.DefaultStartingLevel,
                out int endingLevel,
                out error))
            return false;
        if (endingLevel >
            VisibleAdaptivePlayerController.TerminalLevel)
        {
            error =
                $"--ending-level must be from {VisibleAdaptivePlayerController.DefaultStartingLevel} " +
                $"through {VisibleAdaptivePlayerController.TerminalLevel}.";
            return false;
        }
        if (startingLevel > endingLevel)
        {
            error =
                "--starting-level cannot exceed --ending-level; specify an explicit " +
                "--ending-level when the omitted default of 96 would be lower.";
            return false;
        }
        if (!DebugController.TryParseStartingLives(
                arguments,
                VisibleAdaptivePlayerController.StartingLives,
                out int startingLives,
                out _,
                out error))
            return false;
        if (!TryReadInteger(
                arguments, "--starting-seed",
                VisibleAdaptivePlayerController.DefaultRandomSeed,
                0,
                out int startingSeed,
                out error))
            return false;
        if (!TryReadOptionalInteger(
                arguments, "--seed-count", 1,
                out int? seedCount, out error))
            return false;
        if (seedCount is not null &&
            (long)startingSeed + seedCount.Value - 1 > int.MaxValue)
        {
            error =
                "--seed-count selects a sequential seed range beyond int.MaxValue.";
            return false;
        }
        if (!TryReadDuration(
                arguments, "--session-duration",
                DefaultSessionDuration, out TimeSpan sessionDuration, out error))
            return false;
        if (!TryReadPositiveSeconds(
                arguments, "--campaign-timeout-seconds",
                (int)HeadlessAdaptiveCampaignRunner.DefaultWallClockTimeout
                    .TotalSeconds,
                out TimeSpan campaignTimeout, out error))
            return false;
        if (!TryReadString(
                arguments, "--output-directory",
                DefaultOutputDirectory, out string? parsedOutputDirectory,
                out error))
            return false;
        string outputDirectory =
            parsedOutputDirectory ?? DefaultOutputDirectory;

        options = new(
            startingSeed,
            seedCount,
            startingLevel,
            startingLives,
            sessionDuration,
            campaignTimeout,
            outputDirectory,
            arguments.Contains("--record-campaign-failures", StringComparer.Ordinal),
            endingLevel);
        return true;
    }

    private static bool RejectUnknownArguments(
        IReadOnlyList<string> arguments,
        out string? error)
    {
        HashSet<string> options = new(StringComparer.Ordinal)
        {
            "--headless-campaign-runner", "--level", "--starting-level",
            "--ending-level", "--lives",
            "--starting-seed", "--seed-count", "--session-duration",
            "--campaign-timeout-seconds", "--output-directory",
            "--record-campaign-failures"
        };
        for (int index = 0; index < arguments.Count; index++)
        {
            if (!options.Contains(arguments[index]))
            {
                if (index == 0 || options.Contains(arguments[index - 1]))
                {
                    error = $"Unrecognized value or option '{arguments[index]}'.";
                    return false;
                }
            }
            else if (arguments[index] != "--headless-campaign-runner" &&
                arguments[index] != "--record-campaign-failures")
            {
                if (index + 1 >= arguments.Count ||
                    options.Contains(arguments[index + 1]))
                {
                    error = $"{arguments[index]} requires a value.";
                    return false;
                }
                index++;
            }
        }
        error = null;
        return true;
    }

    private static bool TryReadInteger(
        IReadOnlyList<string> arguments,
        string option,
        int defaultValue,
        int minimum,
        out int value,
        out string? error)
    {
        value = defaultValue;
        if (!TryReadString(arguments, option, null, out string? text, out error))
            return false;
        if (text is null)
            return true;
        if (!int.TryParse(
                text, NumberStyles.None, CultureInfo.InvariantCulture, out value) ||
            value < minimum)
        {
            error = $"{option} requires a decimal integer of at least {minimum}.";
            return false;
        }
        return true;
    }

    private static bool TryReadOptionalInteger(
        IReadOnlyList<string> arguments,
        string option,
        int minimum,
        out int? value,
        out string? error)
    {
        value = null;
        if (!TryReadString(arguments, option, null, out string? text, out error))
            return false;
        if (text is null)
            return true;
        if (!int.TryParse(
                text, NumberStyles.None, CultureInfo.InvariantCulture,
                out int parsed) ||
            parsed < minimum)
        {
            error = $"{option} requires a positive decimal integer.";
            return false;
        }
        value = parsed;
        return true;
    }

    private static bool TryReadPositiveSeconds(
        IReadOnlyList<string> arguments,
        string option,
        int defaultSeconds,
        out TimeSpan duration,
        out string? error)
    {
        duration = TimeSpan.FromSeconds(defaultSeconds);
        if (!TryReadInteger(
                arguments, option, defaultSeconds, 1, out int seconds, out error))
            return false;
        duration = TimeSpan.FromSeconds(seconds);
        return true;
    }

    private static bool TryReadDuration(
        IReadOnlyList<string> arguments,
        string option,
        TimeSpan defaultValue,
        out TimeSpan duration,
        out string? error)
    {
        duration = defaultValue;
        if (!TryReadString(arguments, option, null, out string? text, out error))
            return false;
        if (text is null)
            return true;
        if (TryParseCompactDuration(text, out duration) ||
            TimeSpan.TryParseExact(
                text,
                @"hh\:mm\:ss",
                CultureInfo.InvariantCulture,
                out duration) ||
            TimeSpan.TryParseExact(
                text,
                @"d\.hh\:mm\:ss",
                CultureInfo.InvariantCulture,
                out duration))
        {
            if (duration > TimeSpan.Zero)
                return true;
        }
        error =
            $"{option} requires a positive duration such as 5m, 1h, 4h, or 00:05:00.";
        return false;
    }

    private static bool TryParseCompactDuration(
        string text,
        out TimeSpan duration)
    {
        duration = TimeSpan.Zero;
        if (text.Length < 2)
            return false;
        char suffix = char.ToLowerInvariant(text[^1]);
        if (suffix is not ('s' or 'm' or 'h'))
            return false;
        if (!double.TryParse(
                text[..^1], NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out double value) ||
            !double.IsFinite(value) ||
            value <= 0)
            return false;
        double seconds = suffix switch
        {
            's' => value,
            'm' => value * 60,
            'h' => value * 3600,
            _ => 0
        };
        if (seconds > TimeSpan.MaxValue.TotalSeconds)
            return false;
        duration = TimeSpan.FromSeconds(seconds);
        return true;
    }

    private static bool TryReadString(
        IReadOnlyList<string> arguments,
        string option,
        string? defaultValue,
        out string? value,
        out string? error)
    {
        value = defaultValue;
        error = null;
        int count = arguments.Count(argument =>
            argument == option);
        if (count > 1)
        {
            error = $"{option} may be specified only once.";
            return false;
        }
        if (count == 0)
            return true;
        int index = Array.IndexOf(arguments.ToArray(), option);
        if (index + 1 >= arguments.Count ||
            string.IsNullOrWhiteSpace(arguments[index + 1]))
        {
            error = $"{option} requires a value.";
            return false;
        }
        value = arguments[index + 1];
        return true;
    }
}
