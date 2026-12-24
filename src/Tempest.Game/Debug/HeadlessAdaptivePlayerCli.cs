using System.Globalization;
using System.Text;

namespace Tempest.Game.Debug;

public static class HeadlessAdaptivePlayerCli
{
    public const int SuccessExitCode = 0;
    public const int InvalidCommandExitCode = 2;
    public const int BoundedFailureExitCode = 1;

    public static bool IsRequested(IEnumerable<string> arguments) =>
        arguments.Contains("--headless-test-player", StringComparer.Ordinal);

    public static int Run(
        IReadOnlyList<string> arguments,
        TextWriter output,
        TextWriter errors)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(errors);
        if (!TryParse(arguments, out HeadlessOptions options, out string? error))
        {
            errors.WriteLine(error);
            return InvalidCommandExitCode;
        }

        HeadlessAdaptiveCampaignRunResult result =
            new HeadlessAdaptiveCampaignRunner().Run(
                options.Seed,
                options.StartingLevel,
                TimeSpan.FromSeconds(options.TimeoutSeconds),
                options.StartingLives);
        output.WriteLine(
            $"HEADLESS-ADAPTIVE-CAMPAIGN seed={result.RandomSeed} " +
            $"start={result.StartingLevel} outcome={result.StopReason} " +
            $"ticks={result.TotalSimulationTicks} " +
            $"simulatedSeconds={result.SimulatedGameplaySeconds.ToString("0.###", CultureInfo.InvariantCulture)} " +
            $"elapsed={FormatElapsed(result.WallClockElapsed)} " +
            $"level={result.FinalDisplayedLevel} " +
            $"highestLevel={result.HighestDisplayedLevelReached} " +
            $"score={result.FinalScore} lives={result.FinalLives} " +
            $"deaths={result.DeathCount}");
        foreach (AdaptivePlayerDeathEvent death in result.DeathEvents)
        {
            output.WriteLine(
                $"DEATH level={death.DisplayedLevel} tick={death.GlobalTick} " +
                $"levelTick={death.LevelRelativeTick} " +
                $"cause={death.ProductionCause.Cause} " +
                $"actor={death.ProductionCause.ResponsibleActorKind}:{death.ProductionCause.ResponsibleActorIdentity} " +
                $"threatLane={death.ProductionCause.ResponsibleLane} " +
                $"threatDepth={death.ProductionCause.ResponsibleDepth.ToString("R", CultureInfo.InvariantCulture)} " +
                $"blasterLane={death.BlasterLane} " +
                $"blasterDepth={death.BlasterDepth.ToString("R", CultureInfo.InvariantCulture)} " +
                $"score={death.Score} lives={death.LivesBefore}->{FormatNullable(death.LivesAfter)} " +
                $"zappers={death.SuperZapperCharges} " +
                $"shots={death.ActivePlayerShotCount}/{death.PlayerShotLimit} " +
                $"reload={death.PlayerShotReloadTicksRemaining} " +
                $"target={death.SelectedTargetKind} " +
                $"tankerAttempt={death.TankerAttack.AttemptObserved} " +
                $"tankerActiveAtDeath={death.TankerAttack.ActiveAtDeath} " +
                $"tankerAttemptTicks={death.TankerAttack.FirstAttemptTick}-{death.TankerAttack.LastAttemptTick} " +
                $"tankerFireTicks={death.TankerAttack.FireCommandTicks} " +
                $"tankerCapacityTicks={death.TankerAttack.CapacityConstrainedTicks} " +
                $"tankerReloadTicks={death.TankerAttack.ReloadConstrainedTicks} " +
                $"tankerProjectileTicks={death.TankerAttack.EnemyProjectilesPresentDuringAttackTicks} " +
                $"tankerShotTicks={death.TankerAttack.TankerProjectilesPresentDuringAttackTicks} " +
                $"tankerProjectilePeak={death.TankerAttack.MaximumEnemyProjectilesInTankerLane} " +
                $"tankerInterceptionTicks={death.TankerAttack.PlayerShotInterceptionTicks} " +
                $"tankerInterceptions={death.TankerAttack.PlayerShotInterceptions} " +
                $"tankerPlanShots={death.TankerAttack.LastCommittedShots}/" +
                $"{death.TankerAttack.LastPlannedShots} " +
                $"tankerHeight={death.TankerAttack.MinimumObservedTargetHeight}-" +
                $"{death.TankerAttack.MaximumObservedTargetHeight} " +
                $"tankerHeightSamples={death.TankerAttack.DistinctObservedTargetHeights}");
            foreach (AdaptivePlayerControllerDecision decision in
                     death.PrecedingDecisions.TakeLast(12))
            {
                StringBuilder threats = new();
                foreach (AdaptivePlayerThreatDiagnostic threat in decision.RelevantThreats)
                {
                    if (threats.Length > 0)
                        threats.Append(';');
                    threats.Append(threat.Kind)
                        .Append('@')
                        .Append(threat.Lane)
                        .Append(':')
                        .Append(threat.Depth.ToString(
                            "R", CultureInfo.InvariantCulture));
                }
                output.WriteLine(
                    $"  CONTROLLER tick={decision.GlobalTick} " +
                    $"lane={decision.BlasterLane} depth={decision.BlasterDepth.ToString("R", CultureInfo.InvariantCulture)} " +
                    $"target={decision.ActiveManeuver?.TargetKind} " +
                    $"stage={decision.ActiveManeuver?.Stage} " +
                    $"intended={FormatInput(decision.IntendedInput)} " +
                    $"actual={FormatInput(decision.ActualInput)} " +
                    $"threats={threats}");
            }
        }
        return result.StopReason ==
            HeadlessAdaptiveCampaignStopReason.CompletedThroughTerminalLevel
                ? SuccessExitCode
                : BoundedFailureExitCode;
    }

    internal static bool TryParse(
        IReadOnlyList<string> arguments,
        out HeadlessOptions options,
        out string? error)
    {
        options = default;
        error = null;
        if (arguments.Count(argument =>
                argument == "--headless-test-player") != 1)
        {
            error = "--headless-test-player must be specified exactly once.";
            return false;
        }
        string[] conflictingOptions =
        [
            "--visible-test-player", "--invincible",
            "--start-level", "--record-gameplay", "--playback-file",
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
            error = $"--headless-test-player cannot be combined with {conflict}.";
            return false;
        }
        if (!DebugController.TryParseStartingLevel(
                arguments, out int? startingLevel, out error))
            return false;
        int effectiveStartingLevel = startingLevel ?? 1;
        if (effectiveStartingLevel is < 1 or > 99)
        {
            error = "--headless-test-player supports --level values from 1 through 99.";
            return false;
        }
        if (!DebugController.TryParseStartingLives(
                arguments,
                VisibleAdaptivePlayerController.StartingLives,
                out int startingLives,
                out _,
                out error))
            return false;
        if (!DebugController.TryParseVisibleAdaptiveTestPlayerSeed(
                arguments, out int seed, out error))
            return false;
        if (!TryParsePositiveIntegerOption(
                arguments,
                "--headless-timeout-seconds",
                300,
                out int timeoutSeconds,
                out error))
            return false;
        options = new HeadlessOptions(
            seed, effectiveStartingLevel, timeoutSeconds, startingLives);
        return true;
    }

    private static bool TryParsePositiveIntegerOption(
        IReadOnlyList<string> arguments,
        string option,
        int defaultValue,
        out int value,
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
            !int.TryParse(
                arguments[index + 1],
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out value) ||
            value <= 0)
        {
            error = $"{option} requires a positive decimal integer.";
            return false;
        }
        return true;
    }

    private static string FormatElapsed(TimeSpan elapsed) =>
        $"{elapsed.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture)}s";

    private static string FormatNullable(int? value) =>
        value?.ToString(CultureInfo.InvariantCulture) ?? "?";

    private static string FormatInput(Tempest.Game.Systems.PlayerInput input)
    {
        string movement = input.Left ? "L" : input.Right ? "R" : "-";
        return $"{movement}/{(input.Fire ? "F" : "-")}/{(input.ZapPressed ? "Z" : "-")}";
    }

    internal readonly record struct HeadlessOptions(
        int Seed,
        int StartingLevel,
        int TimeoutSeconds,
        int StartingLives);
}
