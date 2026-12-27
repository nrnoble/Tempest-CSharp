// Composition root and fixed-rate main loop. Program only wires command-line selection, the
// Raylib window, input and rendering together; all gameplay simulation belongs in TempestGame so
// it stays headless-testable. Keep it that way — logic added here is invisible to the test suite.
//
// Development command-line modes (see DebugController): --level N starts a fresh supported
// production game and continues progression; --start-level N limits this to campaign levels.
// --gameplay-playback runs the seeded Level 1 input
// profile; --gameplay-playback-level4 runs the distinct profile on production Level 4;
// --level2-test, --level3-test, --level4-test, --level6-test and --level7-test
// select direct development configurations;
// --level3-geometry-test selects plus-board geometry only; --spiker-test, --tanker-test,
// --fuseball-test and --pulsar-test select isolated scenarios.
// These scenario selectors are mutually
// exclusive; --enemy-bullets-test, --lives, --speed and --game-over-density compose with existing
// scenarios. --game-over-density only changes the procedural visible speck count, not mark size;
// --level7-spiker-speed and --level9-spiker-speed fix their level's Spiker movement only for calibration runs;
// --spinner-sensitivity scales only live horizontal mouse/spinner input;
// File recordings use --record-gameplay <file> with optional production startup;
// file playback restores startup identity, pauses with Space, steps with Right, and reconstructs
// backward with Left while paused. F9 pauses live play and F10 requests a screenshot; these
// process controls stay outside PlayerInput and the recording.
// Interactive gameplay defaults to the accepted Atari portrait presentation.
// --atari-presentation remains a valueless compatibility alias;
// --baseline-portrait-presentation selects the old portrait projection for development comparison;
// --legacy-presentation selects the separate established 4:3 presentation;
// --portrait-perspective calibrates only the explicit old portrait diagnostic;
// Level 7 uses its production gameplay geometry for both the tube and gameplay entities;
// --calibration-guides enables fixed DEVELOPMENT-ONLY viewport guides;
// --background-opacity changes only the cleared background alpha for visual comparison;
// --tube-y-gain changes DEVELOPMENT-ONLY vertical tube proportion;
// --tube-depth-y-gain scales the depth-dependent Atari Y contribution;
// --tube-scale uniformly scales the DEVELOPMENT-ONLY presented tube and attached artwork;
// --tube-vertical-offset translates the complete DEVELOPMENT-ONLY presentation in screen space;
// Level 10 uses its accepted +50 placement; Levels 15 and 16 have their own accepted defaults.
// Normal play progresses Level 1 through terminal Level 16.
using System.Globalization;
using System.Text.Json;
using Raylib_cs;
using Tempest.Game;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;
using Tempest.Game.Debug;
using Tempest.Game.Levels;
using Tempest.Game.Gameplay;
using Tempest.Game.Leaderboard;
using Tempest.Game.AttractMode;

if (args.Contains("--help", StringComparer.Ordinal))
{
    Console.WriteLine(
        "Interactive gameplay defaults to the accepted Atari portrait presentation.\n" +
        "  --visible-test-player runs continuous adaptive production play in this visible window with 3 lives by default and normal damage; --lives N overrides it; optional --level N starts from N.\n" +
        "  --reproduce-level N with --visible-test-player reconstructs the original campaign headlessly and opens paused at Level N's approach boundary; use --level N, --lives N and --test-player-seed N for the original start.\n" +
        "  --headless-campaign-runner runs sequential seeded campaigns without rendering or audio; default Levels 1-96, with optional --starting-level N, --ending-level N, --session-duration 5m, --starting-seed N, --seed-count N, and --output-directory <path>; press Q to stop after the current campaign; add --record-campaign-failures for visible replays.\n" +
        "  --record-gameplay <file> may record the visible Test Player's executed adaptive inputs.\n" +
        "  --export-playback-video <recording> [output.mp4] converts a deterministic recording to a silent 960x1280 H.264 video; omitting output uses a non-conflicting MP4 beside the recording; optional --ffmpeg-path <full-path-to-ffmpeg.exe>.\n" +
        "  --speed <0.25..4.0> adjusts visible playback pacing without changing fixed simulation ticks.\n" +
        "  --test-player-seed <N> sets the visible adaptive player RNG seed (decimal integer 0..2147483647); default 4225.\n" +
        "  --invincible enables the DEVELOPMENT-ONLY global Blaster diagnostic; enemy threats remain active but cannot destroy the Blaster.\n" +
        "  --atari-presentation is a redundant compatibility alias.\n" +
        "  --baseline-portrait-presentation selects the old portrait projection for development-only comparison.\n" +
        "  --legacy-presentation selects the separate legacy 4:3 presentation.\n" +
        "  --capture-live-at-tick <N> captures the normal final Raylib frame and exits after live simulation tick N.\n" +
        "  --pulsar-cycle-ms <value> sets the total Pulsar global cycle for production Levels 17-99 or Level 200.\n" +
        "  --pulsar-hazard-ms <value> sets the destructive interval for that production/session cycle.\n" +
        "  --pulsar-audio-rate <value> changes only complete pulse.wav playback for Levels 17-99 or 200.\n" +
        "  --modulation <1..120 Hz> sets the Pulsar eight-step POKEY volume-sequence repetition; default 30.76 Hz.\n" +
        "  --sound-duration <100..2000 ms> limits one Pulsar sound event's audible duration; omitted preserves the level lifecycle.\n" +
        "  --StartingScore <value> starts a direct diagnostic game at a score from 0 through 999999.\n" +
        "  --BonusLives <value> awards one life per score interval: 0, 5000, 10000, 15000, or 20000 (default 20000).\n" +
        "  --ScoreSize <value> scales only the active gameplay score; default 0.75, range 0.5 through 1.5.\n" +
        "  --enemy-firing-hz <value> sets the shared Flipper/Tanker/Spiker firing-opportunity cadence; default 20 Hz is PROJECT TRANSLATION, not an arcade/MAME measurement.\n" +
        "  --level14-rom-enemy-firing enables the DEVELOPMENT-ONLY Level 14 ROM-shaped Tanker firing governor; requires --level 14 or --start-level 14.\n" +
        "  --level14-enemy-shot-holdoff-ms <value> quantizes the successful-shot recharge for that diagnostic (default 683.333 ms / 41 updates).\n" +
        "  Ready comparisons: --start-level 14 --level14-rom-enemy-firing --level14-enemy-shot-holdoff-ms 683.333\n" +
        "  Nominal Atari-gate candidate: --start-level 14 --level14-rom-enemy-firing --level14-enemy-shot-holdoff-ms 1536\n" +
        "Development-only Atari presentation calibration:\n" +
        "  --tube-depth-y-gain <value> scales the depth-dependent vertical camera-origin\n" +
        "  contribution. 1 preserves it, 0 removes it, negative values reverse it.\n" +
        "  Default is 0.3 for Level 13 and 1 for other supported levels, including Level 14.\n" +
        "  Any finite signed invariant-culture value is accepted. Requires the accepted Atari presentation\n" +
        "  and --level, --start-level, or --playback-file; the presentation is the interactive default.\n" +
        "  It does not change model Y, common placement, HUD, or depth-size ratio.\n" +
        "  Levels 1-6 use separate projections and have no camera-origin term.\n" +
        "  --portrait-perspective applies only with --baseline-portrait-presentation.\n" +
        "See README.md for other development options.\n" +
        "  --background-opacity <0..1> changes only the black background transparency for manual overlay calibration; it does not fade vectors or load/align a reference image (default 1).");
    return 0;
}

if (PlaybackVideoExportCli.IsRequested(args))
{
    using CancellationTokenSource exportCancellation = new();
    ConsoleCancelEventHandler cancellationHandler = (_, eventArgs) =>
    {
        eventArgs.Cancel = true;
        exportCancellation.Cancel();
    };
    Console.CancelKeyPress += cancellationHandler;
    try
    {
        return PlaybackVideoExportCli.Run(
            args, Console.Out, Console.Error,
            cancellationToken: exportCancellation.Token);
    }
    finally
    {
        Console.CancelKeyPress -= cancellationHandler;
    }
}

bool attractModeEnabled = ApplicationStartupPolicy.UsesAttractMode(args);

if (args.Contains("--level1-four-flipper-cap-test", StringComparer.Ordinal))
{
    Console.Error.WriteLine(
        "--level1-four-flipper-cap-test was removed; production Level 1 now applies the four-Flipper limit automatically.");
    return 2;
}

if (args.Contains("--level2-four-flipper-cap-test", StringComparer.Ordinal))
{
    Console.Error.WriteLine(
        "--level2-four-flipper-cap-test was removed; " +
        "production Level 2 now applies the four-Flipper limit automatically.");
    return 2;
}

if (!DebugController.TryParseInvincible(args,
    out bool invincible, out string? invincibleError))
{
    Console.Error.WriteLine(invincibleError);
    return 2;
}

if (!DebugController.TryParseVisibleAdaptiveTestPlayer(args,
    out bool visibleAdaptiveTestPlayerEnabled, out string? visibleAdaptiveTestPlayerError))
{
    Console.Error.WriteLine(visibleAdaptiveTestPlayerError);
    return 2;
}
if (!DebugController.TryParseVisibleAdaptiveTestPlayerSeed(
    args,
    out int visibleAdaptiveTestPlayerRandomSeed,
    out string? visibleAdaptiveTestPlayerSeedError))
{
    Console.Error.WriteLine(visibleAdaptiveTestPlayerSeedError);
    return 2;
}
if (!DebugController.TryParseVisibleAdaptiveReconstructionLevel(
    args,
    out int? visibleAdaptiveReproductionLevel,
    out string? visibleAdaptiveReconstructionError))
{
    Console.Error.WriteLine(visibleAdaptiveReconstructionError);
    return 2;
}
if (HeadlessCampaignSessionCli.IsRequested(args))
    return HeadlessCampaignSessionCli.Run(args, Console.Out, Console.Error);
if (HeadlessAdaptivePlayerCli.IsRequested(args))
    return HeadlessAdaptivePlayerCli.Run(args, Console.Out, Console.Error);

if (!DebugController.TryParseBackgroundOpacityOptions(args,
    out BackgroundOpacityOptions backgroundOpacityOptions, out string? backgroundOpacityError))
{
    Console.Error.WriteLine(backgroundOpacityError);
    return 2;
}

if (!DebugController.TryParsePresentationSelection(args,
    out PresentationSelection presentationSelection, out string? presentationSelectionError))
{
    Console.Error.WriteLine(presentationSelectionError);
    return 2;
}

if (!DebugController.TryParsePortraitPerspective(args,
    out float? portraitPerspective, out string? portraitPerspectiveError))
{
    Console.Error.WriteLine(portraitPerspectiveError);
    return 2;
}

bool atariPresentationEnabled = presentationSelection.UsesAtariPresentation;
bool headlessPlaybackAnalysis =
    presentationSelection.Kind == PresentationSelectionKind.HeadlessPlayback;

if (!DebugController.TryParseCalibrationGuides(args,
    out bool calibrationGuidesEnabled, out string? calibrationGuidesError))
{
    Console.Error.WriteLine(calibrationGuidesError);
    return 2;
}

if (!DebugController.TryParseTubeYGainOptions(args,
    out TubeYGainOptions tubeYGainOptions, out string? tubeYGainError))
{
    Console.Error.WriteLine(tubeYGainError);
    return 2;
}

if (!DebugController.TryParseTubeDepthYGainOptions(args,
    out TubeDepthYGainOptions tubeDepthYGainOptions, out string? tubeDepthYGainError))
{
    Console.Error.WriteLine(tubeDepthYGainError);
    return 2;
}

if (!DebugController.TryParseTubeScaleOptions(args,
    out TubeScaleOptions tubeScaleOptions, out string? tubeScaleError))
{
    Console.Error.WriteLine(tubeScaleError);
    return 2;
}

if (!DebugController.TryParseTubeVerticalOffsetOptions(args,
    out TubeVerticalOffsetOptions tubeVerticalOffsetOptions,
    out string? tubeVerticalOffsetError))
{
    Console.Error.WriteLine(tubeVerticalOffsetError);
    return 2;
}

if (!DebugController.TryParseAtariHudCalibrationOptions(args,
    out AtariHudCalibrationOptions hudCalibrationOptions,
    out string? hudCalibrationError))
{
    Console.Error.WriteLine(hudCalibrationError);
    return 2;
}

if (!DebugController.TryParseScoreSizeOptions(args,
    out ScoreSizeOptions scoreSizeOptions, out string? scoreSizeError))
{
    Console.Error.WriteLine(scoreSizeError);
    return 2;
}
if (scoreSizeOptions.WasExplicitlySpecified)
{
    hudCalibrationOptions = hudCalibrationOptions with
    {
        ScoreSizeMultiplier = scoreSizeOptions.Multiplier
    };
}

if (!DebugController.TryParseStartingScore(args,
    out int? startingScore, out string? startingScoreError))
{
    Console.Error.WriteLine(startingScoreError);
    return 2;
}
if (!DebugController.TryParseBonusLives(args,
    out int bonusLifeInterval, out string? bonusLivesError))
{
    Console.Error.WriteLine(bonusLivesError);
    return 2;
}
bool bonusLivesExplicitlySpecified =
    args.Contains("--BonusLives", StringComparer.Ordinal);

// Keep deterministic file analysis ahead of every Raylib window, input, audio and pacing setup.
if (headlessPlaybackAnalysis)
{
    if (portraitPerspective is not null)
    {
        Console.Error.WriteLine(
            "--portrait-perspective applies only with --baseline-portrait-presentation, not headless playback analysis.");
        return 2;
    }
    return HeadlessGameplayPlaybackCli.Run(args, Console.Out, Console.Error);
}

if (!DebugController.TryParseInteractiveSpeedOptions(args,
    out InteractiveSpeedOptions speedOptions, out string? speedError))
{
    Console.Error.WriteLine(speedError);
    return 2;
}

if (!DebugController.TryParseSpinnerSensitivityOptions(args,
    out SpinnerSensitivityOptions spinnerSensitivityOptions, out string? spinnerSensitivityError))
{
    Console.Error.WriteLine(spinnerSensitivityError);
    return 2;
}

if (DebugController.UseInputDiagnostic(args) &&
    spinnerSensitivityOptions.WasExplicitlySpecified)
{
    Console.Error.WriteLine("--spinner-sensitivity applies only to live gameplay input, not --input-diagnostic.");
    return 2;
}

if (DebugController.UseInputDiagnostic(args) &&
    args.Contains("--speed", StringComparer.Ordinal))
{
    Console.Error.WriteLine("--speed applies to interactive Tempest gameplay, not --input-diagnostic.");
    return 2;
}

if (DebugController.UseInputDiagnostic(args) && portraitPerspective is not null)
{
    Console.Error.WriteLine(
        "--portrait-perspective applies only to --baseline-portrait-presentation, not --input-diagnostic.");
    return 2;
}

if (!DebugController.TryParseRimSpeedMultiplier(args,
    out double rimSpeedMultiplier, out string? rimSpeedError))
{
    Console.Error.WriteLine(rimSpeedError);
    return 2;
}

if (!DebugController.TryParseLevel7SpikerSpeedOverride(args,
    out float? level7SpikerSpeedOverride, out string? level7SpikerSpeedError))
{
    Console.Error.WriteLine(level7SpikerSpeedError);
    return 2;
}

if (!DebugController.TryParseLevel9SpikerSpeedOverride(args,
    out float? level9SpikerSpeedOverride, out string? level9SpikerSpeedError))
{
    Console.Error.WriteLine(level9SpikerSpeedError);
    return 2;
}

if (level7SpikerSpeedOverride is not null &&
    level9SpikerSpeedOverride is not null)
{
    Console.Error.WriteLine("Level 7 and Level 9 Spiker speed overrides are mutually exclusive.");
    return 2;
}

if (DebugController.UseInputDiagnostic(args) && level7SpikerSpeedOverride is not null)
{
    Console.Error.WriteLine("--level7-spiker-speed applies only to Level 7 gameplay, not --input-diagnostic.");
    return 2;
}

if (DebugController.UseInputDiagnostic(args) && level9SpikerSpeedOverride is not null)
{
    Console.Error.WriteLine("--level9-spiker-speed applies only to Level 9 gameplay, not --input-diagnostic.");
    return 2;
}

if (!DebugController.TryParseGameOverDensityMultiplier(args,
    out double gameOverDensityMultiplier, out string? gameOverDensityError))
{
    Console.Error.WriteLine(gameOverDensityError);
    return 2;
}

if (!DebugController.TryParseGameplayFileCommand(args,
    out GameplayFileCommand? gameplayFileCommand, out string? commandLineError))
{
    Console.Error.WriteLine(commandLineError);
    return 2;
}

if (!DebugController.TryParseStartingLevel(args,
    out int? startingProductionLevel, out string? startingLevelError))
{
    Console.Error.WriteLine(startingLevelError);
    return 2;
}

if (!DebugController.TryParseEnemyFiringOpportunityHz(args,
    out double enemyFiringOpportunityHz, out string? enemyFiringOpportunityError))
{
    Console.Error.WriteLine(enemyFiringOpportunityError);
    return 2;
}

if (!DebugController.TryParseLevel14RomEnemyFiringDiagnostic(args,
    out bool level14RomEnemyFiring,
    out float? level14EnemyShotHoldoffRequestedMilliseconds,
    out int? level14EnemyShotHoldoffUpdates,
    out string? level14EnemyFiringError))
{
    Console.Error.WriteLine(level14EnemyFiringError);
    return 2;
}

if (!DebugController.TryParsePulsarDiagnosticOptionCompatibility(args,
    out string? pulsarDiagnosticCompatibilityError))
{
    Console.Error.WriteLine(pulsarDiagnosticCompatibilityError);
    return 2;
}

if (!DebugController.TryParsePulsarCycleMs(args,
    out float? pulsarCycleRequestedMs,
    out int? pulsarCycleUpdates,
    out string? pulsarCycleError))
{
    Console.Error.WriteLine(pulsarCycleError);
    return 2;
}

if (!DebugController.TryParsePulsarHazardMs(args,
    out float? pulsarHazardRequestedMs,
    out int? pulsarHazardUpdates,
    out string? pulsarHazardError))
{
    Console.Error.WriteLine(pulsarHazardError);
    return 2;
}

if (!DebugController.TryParsePulsarPulseAudioRate(args,
    out float? pulsarPulseAudioRate,
    out string? pulsarPulseAudioRateError))
{
    Console.Error.WriteLine(pulsarPulseAudioRateError);
    return 2;
}

if (!DebugController.TryParsePulsarModulation(args,
    out double pulsarModulationHz,
    out string? pulsarModulationError))
{
    Console.Error.WriteLine(pulsarModulationError);
    return 2;
}

if (!DebugController.TryParsePulsarSoundDuration(args,
    out double? pulsarSoundDurationMilliseconds,
    out string? pulsarSoundDurationError))
{
    Console.Error.WriteLine(pulsarSoundDurationError);
    return 2;
}

int captureLiveAtTick = -1;
int captureOptionIndex = Array.FindIndex(args, argument =>
    argument.Equals("--capture-live-at-tick", StringComparison.Ordinal));
if (captureOptionIndex >= 0)
{
    if (Array.FindIndex(args, argument =>
        argument.Equals("--capture-live-at-tick", StringComparison.Ordinal)) != captureOptionIndex ||
        captureOptionIndex + 1 >= args.Length ||
        !int.TryParse(args[captureOptionIndex + 1], NumberStyles.Integer,
            CultureInfo.InvariantCulture, out captureLiveAtTick) ||
        captureLiveAtTick < 0)
    {
        Console.Error.WriteLine(
            "--capture-live-at-tick requires a non-negative invariant-culture integer tick.");
        return 2;
    }
    if (args[captureOptionIndex + 1].StartsWith("-", StringComparison.Ordinal))
    {
        Console.Error.WriteLine(
            "--capture-live-at-tick requires a non-negative invariant-culture integer tick.");
        return 2;
    }
}

if (startingProductionLevel is int diagnosticLevel &&
    DebugController.IsSupportedPulsarDiagnosticLevel(diagnosticLevel))
{
    int effectiveCycleUpdates =
        pulsarCycleUpdates ?? DebugController.PulsarDefaultCycleUpdates(diagnosticLevel);
    int effectiveHazardUpdates =
        pulsarHazardUpdates ?? DebugController.PulsarDefaultHazardUpdates(diagnosticLevel);
    if (effectiveHazardUpdates >= effectiveCycleUpdates)
    {
        Console.Error.WriteLine("Pulsar destructive duration must be less than the total cycle duration.");
        return 2;
    }
    int effectiveSafeUpdates = effectiveCycleUpdates - effectiveHazardUpdates;
    float effectiveAudioRate = pulsarPulseAudioRate ?? 1.0f;
    double effectiveCycleMilliseconds =
        effectiveCycleUpdates * 1000.0 / DebugController.PulsarSimulationUpdateRate;
    double effectiveHazardMilliseconds =
        effectiveHazardUpdates * 1000.0 / DebugController.PulsarSimulationUpdateRate;
    double effectiveSafeMilliseconds =
        effectiveSafeUpdates * 1000.0 / DebugController.PulsarSimulationUpdateRate;
    float requestedCycleMilliseconds =
        pulsarCycleRequestedMs ??
        (float)(DebugController.PulsarDefaultCycleUpdates(diagnosticLevel) * 1000.0 / 60.0);
    float requestedHazardMilliseconds =
        pulsarHazardRequestedMs ??
        (float)(DebugController.PulsarDefaultHazardUpdates(diagnosticLevel) * 1000.0 / 60.0);
}

if (DebugController.UseInputDiagnostic(args) &&
    args.Contains("--start-level", StringComparer.Ordinal))
{
    Console.Error.WriteLine("--start-level applies to gameplay, not --input-diagnostic.");
    return 2;
}

PresentationMode presentationMode = presentationSelection.RendererMode;

if (level9SpikerSpeedOverride is not null && startingProductionLevel != 9)
{
    Console.Error.WriteLine("--level9-spiker-speed is only valid with --level 9.");
    return 2;
}

if (DebugController.HasConflictingScenarios(args))
{
    Console.Error.WriteLine("--visible-test-player, --level N, --start-level N, --gameplay-playback, --gameplay-playback-level4, --level2-test, --level3-test, --level4-test, --level6-test, --level7-test, --level3-geometry-test, --tanker-test, --spiker-test, --fuseball-test and --pulsar-test are mutually exclusive.");
    return 2;
}

if (spinnerSensitivityOptions.WasExplicitlySpecified)
{
    string multiplier = spinnerSensitivityOptions.Multiplier.ToString(
        "G", CultureInfo.InvariantCulture);
    Console.WriteLine(
        $"Spinner sensitivity: {multiplier}x live horizontal spinner/mouse response relative to current behavior.");
}

if (tubeYGainOptions.WasExplicitlySpecified)
{
    Console.WriteLine(
        $"DEVELOPMENT ONLY — tube source cross-section Y gain {tubeYGainOptions.Gain.ToString("G", CultureInfo.InvariantCulture)}; " +
        "applies across the active Atari-presentation level; perspective is unchanged.");
}

if (tubeDepthYGainOptions.WasExplicitlySpecified)
{
    Console.WriteLine(
        $"DEVELOPMENT ONLY — Atari depth-dependent Y gain {tubeDepthYGainOptions.Gain.ToString("G", CultureInfo.InvariantCulture)}; " +
        "1 preserves the current depth-Y contribution, 0 removes it; depth-size ratio is unchanged.");
}

if (tubeScaleOptions.WasExplicitlySpecified)
{
    Console.WriteLine(
        $"DEVELOPMENT ONLY — presented tube uniform scale {tubeScaleOptions.Scale.ToString("G", CultureInfo.InvariantCulture)}; " +
        "applies across the active Atari-presentation level.");
}

if (tubeVerticalOffsetOptions.WasExplicitlySpecified)
{
    Console.WriteLine(
        $"DEVELOPMENT ONLY — presented tube vertical offset {tubeVerticalOffsetOptions.Offset.ToString("G", CultureInfo.InvariantCulture)}; " +
        "positive values move down and negative values move up.");
}

if (hudCalibrationOptions.HasExplicitOverrides)
{
    Console.WriteLine(
        "DEVELOPMENT ONLY — Atari HUD calibration overrides active; " +
        "HUD X/Y values use 600x800 portrait logical coordinates, positive X moves right, and positive Y moves down.");
}

if (scoreSizeOptions.WasExplicitlySpecified)
{
    Console.WriteLine(
        $"DEVELOPMENT ONLY — gameplay score size {scoreSizeOptions.Multiplier.ToString("G", CultureInfo.InvariantCulture)}; " +
        "the rightmost digit remains anchored and other HUD elements are unchanged.");
}

if (level7SpikerSpeedOverride is float fixedSpikerSpeed)
{
    Console.WriteLine(
        $"Level 7 Spiker calibration active: fixed {fixedSpikerSpeed.ToString("0.000", CultureInfo.InvariantCulture)} " +
        "depth units per active step; production speed variation is suppressed on Level 7 only.");
}

if (level9SpikerSpeedOverride is float fixedLevel9SpikerSpeed)
{
    Console.WriteLine(
        $"DEVELOPMENT ONLY — Level 9 Spiker calibration override active: " +
        $"fixed {fixedLevel9SpikerSpeed.ToString("0.000", CultureInfo.InvariantCulture)} " +
        "depth units per active step; production speed variation is suppressed on Level 9 only.");
}

// DEVELOPMENT ONLY: observe the same Raylib input framework without running game actions.
if (DebugController.UseInputDiagnostic(args))
    return InputDiagnostic.Run(backgroundOpacityOptions);

Projection.K = 70;
Projection.ZOffset = 5;
Projection.PortraitPerspective = presentationMode == PresentationMode.ExperimentalPortrait
    ? portraitPerspective ?? Projection.PortraitPerspectiveDefault
    : Projection.PortraitPerspectiveDefault;

bool level2Test = DebugController.UseLevel2Test(args);
bool level3Test = DebugController.UseLevel3Test(args);
bool level4Test = DebugController.UseLevel4Test(args);
bool level6Test = DebugController.UseLevel6Test(args);
bool level7Test = DebugController.UseLevel7Test(args);
bool level3GeometryTest = DebugController.UseLevel3GeometryTest(args);
bool level4Playback = DebugController.UseLevel4GameplayPlayback(args);
PlayerInputReplay? playback = null;
PlayerInputRecorder? recording = null;
GameplayStartupConfiguration? gameplayStartupConfiguration = null;
VisiblePlaybackController? visiblePlaybackController = null;
VisibleAdaptivePlayerController? visibleAdaptivePlayerController = null;
VisibleAdaptiveReconstructionResult? visibleAdaptiveReconstruction = null;
bool visibleAdaptiveOutcomeReported = false;
string? recordingPath = null;
string? loadedPlaybackPath = null;
GameplayRecording? loadedPlaybackRecording = null;
GameplayFailureReplayMetadata? loadedFailureReplay = null;
try
{
    if (gameplayFileCommand is { Mode: GameplayFileMode.Record })
    {
        recordingPath = GameplayRecordingFile.PrepareOutputPath(
            ApplicationPaths.Current.ResolveGameplayRecordingPath(gameplayFileCommand.Path));
        int randomSeed = visibleAdaptiveTestPlayerEnabled
            ? visibleAdaptiveTestPlayerRandomSeed
            : Random.Shared.Next();
        gameplayStartupConfiguration = visibleAdaptiveTestPlayerEnabled
            ? new GameplayStartupConfiguration(
                startingProductionLevel ??
                    VisibleAdaptivePlayerController.DefaultStartingLevel,
                gameplayFileCommand.StartingLives ??
                    VisibleAdaptivePlayerController.StartingLives,
                1.0,
                randomSeed)
            : new GameplayStartupConfiguration(
                gameplayFileCommand.StartingDisplayedLevel ??
                    LevelConfiguration.Level1.DisplayedLevel,
                gameplayFileCommand.StartingLives ??
                    Player.DefaultStartingLives,
                gameplayFileCommand.RimSpeedMultiplier ?? 1.0,
                randomSeed,
                gameplayFileCommand.Level7SpikerSpeedOverride,
                level9SpikerSpeedOverride:
                    gameplayFileCommand.Level9SpikerSpeedOverride,
                pulsarCycleUpdates: pulsarCycleUpdates,
                pulsarHazardUpdates: pulsarHazardUpdates,
                pulsarPulseAudioRate: pulsarPulseAudioRate ?? 1.0f,
                level14RomEnemyFiring: level14RomEnemyFiring,
                level14EnemyShotHoldoffRequestedMilliseconds:
                    level14EnemyShotHoldoffRequestedMilliseconds,
                level14EnemyShotHoldoffUpdates:
                    level14EnemyShotHoldoffUpdates,
                enemyFiringOpportunityHz: enemyFiringOpportunityHz,
                bonusLifeInterval: bonusLifeInterval);
        recording = new PlayerInputRecorder(gameplayStartupConfiguration);
        Console.WriteLine(
            $"Gameplay recording active: {recordingPath} (Level {gameplayStartupConfiguration.StartingDisplayedLevel}, " +
            $"{gameplayStartupConfiguration.StartingLives} lives, rim speed {gameplayStartupConfiguration.RimSpeedMultiplier}, " +
            $"seed {randomSeed}). Close the window normally to save.");
    }
    else if (gameplayFileCommand is { Mode: GameplayFileMode.Playback })
    {
        string playbackPath = Path.GetFullPath(
            ApplicationPaths.Current.ResolveGameplayRecordingPath(gameplayFileCommand.Path));
        GameplayRecording file = GameplayRecordingFile.LoadRecording(playbackPath);
        gameplayStartupConfiguration = file.StartupConfiguration;
        loadedFailureReplay = file.FailureReplayMetadata;
        if (args.Contains("--enemy-firing-hz", StringComparer.Ordinal))
        {
            gameplayStartupConfiguration = gameplayStartupConfiguration with {
                EnemyFiringOpportunityHz = enemyFiringOpportunityHz
            };
        }
        if (bonusLivesExplicitlySpecified)
        {
            gameplayStartupConfiguration = gameplayStartupConfiguration with {
                BonusLifeInterval = bonusLifeInterval
            };
        }
        playback = file.Replay;
        loadedPlaybackRecording = file with {
            StartupConfiguration = gameplayStartupConfiguration
        };
        loadedPlaybackPath = playbackPath;
        Console.WriteLine($"Gameplay file playback active: {playbackPath}");
        if (loadedFailureReplay is not null)
        {
            Console.WriteLine(
                $"Failure replay: campaign seed {loadedFailureReplay.CampaignSeed}, " +
                $"start Level {loadedFailureReplay.StartingDisplayedLevel}, " +
                $"{loadedFailureReplay.Events.Count} recorded event(s), " +
                $"results {loadedFailureReplay.CampaignResultsReference}.");
            foreach (GameplayFailureReplayEvent replayEvent in
                loadedFailureReplay.Events)
            {
                Console.WriteLine(
                    $"  {replayEvent.Classification}: Level {replayEvent.DisplayedLevel}, " +
                    $"tick {replayEvent.GlobalTick}, boundary {replayEvent.ReplayBoundary}; " +
                    $"{replayEvent.Detail}");
            }
        }
    }
    else
    {
        playback = DebugController.UseGameplayPlayback(args)
            ? GameplayPlayback.CreateLevel1()
            : level4Playback
                ? GameplayPlayback.CreateLevel4()
                : null;
    }
}
catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or
    ArgumentException or NotSupportedException or JsonException or System.Security.SecurityException)
{
    Console.Error.WriteLine($"Could not prepare gameplay file mode: {exception.Message}");
    return 2;
}

if (visibleAdaptiveReproductionLevel is int requestedReproductionLevel)
{
    if (!DebugController.TryParseStartingLives(
        args,
        VisibleAdaptivePlayerController.StartingLives,
        out int reconstructionStartingLives,
        out _,
        out string? reconstructionLivesError))
    {
        Console.Error.WriteLine(reconstructionLivesError);
        return 2;
    }
    using CancellationTokenSource reconstructionCancellation = new();
    ConsoleCancelEventHandler cancellationHandler = (_, eventArgs) =>
    {
        eventArgs.Cancel = true;
        reconstructionCancellation.Cancel();
        Console.WriteLine(
            "Ctrl+C received; stopping after the current reconstruction tick.");
    };
    Console.CancelKeyPress += cancellationHandler;
    try
    {
        int originalStartingLevel =
            startingProductionLevel ??
            VisibleAdaptivePlayerController.DefaultStartingLevel;
        visibleAdaptivePlayerController = new(
            visibleAdaptiveTestPlayerRandomSeed,
            SilentAudioEvents.Instance,
            originalStartingLevel,
            boundedCampaign: true,
            startingLives: reconstructionStartingLives);
        Console.WriteLine(
            $"Reconstructing seed {visibleAdaptiveTestPlayerRandomSeed} from Level " +
            $"{originalStartingLevel} to Level {requestedReproductionLevel}; " +
            $"{reconstructionStartingLives} starting lives.");
        visibleAdaptiveReconstruction =
            new VisibleAdaptiveLevelReconstructor().Run(
                visibleAdaptivePlayerController,
                requestedReproductionLevel,
                cancellationToken: reconstructionCancellation.Token,
                progress: progress =>
                    Console.WriteLine(
                        $"Reconstruction seed {progress.RandomSeed}: " +
                        $"Level {progress.CurrentDisplayedLevel}/{progress.RequestedDisplayedLevel}, " +
                        $"tick {progress.GlobalTick}, " +
                        $"elapsed {progress.Elapsed.TotalSeconds:0.###}s."));
        if (!visibleAdaptiveReconstruction.ReachedLevelEntry)
        {
            Console.Error.WriteLine(
                $"Could not reconstruct Level {requestedReproductionLevel}: " +
                $"{visibleAdaptiveReconstruction.Outcome} at tick " +
                $"{visibleAdaptivePlayerController.Ticks}, Level " +
                $"{visibleAdaptivePlayerController.Game.CurrentLevel.Configuration.DisplayedLevel}, " +
                $"{visibleAdaptivePlayerController.Game.Player.Lives} lives.");
            return 1;
        }
        Console.WriteLine(
            $"Reconstruction reached Level {requestedReproductionLevel} approach after " +
            $"{visibleAdaptivePlayerController.Ticks} ticks, score " +
            $"{visibleAdaptivePlayerController.Game.Score.Score}, " +
            $"{visibleAdaptivePlayerController.Game.Player.Lives} lives, elapsed " +
            $"{visibleAdaptiveReconstruction.WallClockElapsed.TotalSeconds:0.###}s. " +
            "The visible window will open paused.");
    }
    catch (Exception exception) when (
        exception is not OutOfMemoryException and
        not StackOverflowException and
        not AccessViolationException)
    {
        Console.Error.WriteLine(
            $"Level reconstruction failed at tick " +
            $"{visibleAdaptivePlayerController?.Ticks ?? 0}, Level " +
            $"{visibleAdaptivePlayerController?.Game.CurrentLevel.Configuration.DisplayedLevel}: " +
            $"{exception.Message}");
        return 1;
    }
    finally
    {
        Console.CancelKeyPress -= cancellationHandler;
    }
}

int? deterministicSeed = gameplayStartupConfiguration?.RandomSeed ??
    playback?.RandomSeed ?? recording?.RandomSeed;
backgroundOpacityOptions.ConfigureBeforeWindowInitialization(Raylib.SetConfigFlags);
Raylib.InitWindow(VectorRenderer.ScreenWidth, VectorRenderer.ScreenHeight,
    attractModeEnabled
        ? "Tempest C# - Attract Mode" :
    visibleAdaptiveTestPlayerEnabled
        ? visibleAdaptiveReproductionLevel is int reconstructedLevel
            ? $"Tempest C# - Adaptive Reconstruction Seed {visibleAdaptiveTestPlayerRandomSeed} - Level {reconstructedLevel} - Paused"
            : $"Tempest C# - Continuous Adaptive Test Player from Level {startingProductionLevel ?? VisibleAdaptivePlayerController.DefaultStartingLevel}" :
    recording is not null
        ? $"Tempest C# - Recording Level {recording.StartupConfiguration.StartingDisplayedLevel}" :
    playback is not null
        ? loadedFailureReplay is not null
            ? $"Tempest C# - Failure Replay Seed {loadedFailureReplay.CampaignSeed} - Level {playback.StartingConfiguration.DisplayedLevel}"
            : $"Tempest C# - Deterministic Gameplay Playback - Level {playback.StartingConfiguration.DisplayedLevel}" :
    startingProductionLevel is int selectedLevel
        ? $"Tempest C# - Development Level {selectedLevel}" :
    level2Test ? "Tempest C# - Development Level 2 Square Test" :
    level3Test ? "Tempest C# - Development Level 3 Mixed Wave Test" :
    level4Test ? "Tempest C# - Development Level 4 Production Candidate" :
    level6Test ? "Tempest C# - Development Level 6 Production Test" :
    level7Test ? "Tempest C# - Development Level 7 Production Test" :
    level3GeometryTest ? "Tempest C# - Development Level 3 Geometry Diagnostic" :
    "Tempest C# - Level 1");
Raylib.DisableCursor();
InteractiveSpeedController speedController = new(speedOptions);
Raylib.SetTargetFPS(speedController.Options.TargetFramesPerSecond);
AttractFlowCoordinator? attractFlow = null;
IAttractTitleRenderer? attractTitleRenderer = null;

try
{
    Raylib.InitAudioDevice();
    if (!Raylib.IsAudioDeviceReady())
        throw new InvalidOperationException("Raylib could not initialize the audio device.");

    using AudioSystem audio = new();
    audio.ConfigurePulsarModulation(pulsarModulationHz);
    audio.ConfigurePulsarSoundDuration(pulsarSoundDurationMilliseconds);
    AudioOutputSession audioSession = new(audio, audio.StopAllSounds);
    if (attractModeEnabled)
        audioSession.Mute();
    if (gameplayFileCommand is { Mode: GameplayFileMode.Playback })
    {
        GameplayRecording replayRecording = loadedPlaybackRecording ??
            throw new InvalidOperationException("File playback has no validated recording.");
        visiblePlaybackController = new(
            GameplayPlaybackSession.FromRecording(replayRecording, audio, invincible));
    }
    else if (DebugController.UseGameplayPlayback(args))
    {
        PlayerInputReplay replay = playback ??
            throw new InvalidOperationException("The Level 1 playback profile was not initialized.");
        GameplayStartupConfiguration startup = new(1, Player.DefaultStartingLives,
            1.0, replay.RandomSeed, enemyFiringOpportunityHz: enemyFiringOpportunityHz,
            bonusLifeInterval: bonusLifeInterval);
        visiblePlaybackController = new(new GameplayPlaybackSession(
            startup, replay, audio, invincible));
    }
    else if (visibleAdaptiveTestPlayerEnabled)
    {
        if (visibleAdaptivePlayerController is null)
        {
            if (!DebugController.TryParseStartingLives(
                args,
                VisibleAdaptivePlayerController.StartingLives,
                out int visibleStartingLives,
                out _,
                out string? visibleLivesError))
                throw new InvalidOperationException(visibleLivesError);
            Console.WriteLine(
                $"Visible adaptive Test Player using deterministic seed " +
                $"{visibleAdaptiveTestPlayerRandomSeed}.");
            visibleAdaptivePlayerController = new VisibleAdaptivePlayerController(
                visibleAdaptiveTestPlayerRandomSeed, audio,
                startingLevel: startingProductionLevel ??
                    VisibleAdaptivePlayerController.DefaultStartingLevel,
                startingLives: visibleStartingLives);
        }
        else
        {
            visibleAdaptivePlayerController.SetAudioEvents(audio);
        }
    }

    AdaptiveAttractDemonstrationFactory? attractDemonstrationFactory =
        attractModeEnabled
            ? new AdaptiveAttractDemonstrationFactory(audioSession)
            : null;
    IAttractDemonstration? initialAttractDemonstration =
        attractDemonstrationFactory?.Create();
    TempestGame CreateConfiguredPlayerGame(
        StartingLevelChoice? selectedStartingLevel = null) =>
        gameplayStartupConfiguration is not null
            ? new TempestGame(gameplayStartupConfiguration, audioEvents: audioSession,
                invincible: invincible)
            : new TempestGame(DebugController.UseSpikerWave(args),
                random: deterministicSeed is int seed ? new Random(seed) : null,
                startingLives: DebugController.GetStartingLives(args),
                enemyBulletsTest: DebugController.UseEnemyBulletsTest(args),
                tankerTest: DebugController.UseTankerTest(args),
                fuseballTest: DebugController.UseFuseballTest(args),
                pulsarTest: DebugController.UsePulsarTest(args),
                level2Test: level2Test,
                level3Test: level3Test,
                level3GeometryTest: level3GeometryTest,
                level4Test: level4Test || level4Playback,
                audioEvents: audioSession,
                level6Test: level6Test,
                level7Test: level7Test,
                rimSpeedMultiplier: rimSpeedMultiplier,
                startingProductionLevel:
                    selectedStartingLevel?.DisplayedLevel ?? startingProductionLevel,
                level7SpikerSpeedOverride: level7SpikerSpeedOverride,
                level9SpikerSpeedOverride: level9SpikerSpeedOverride,
                invincible: invincible,
                pulsarCycleUpdates: pulsarCycleUpdates,
                pulsarHazardUpdates: pulsarHazardUpdates,
                pulsarPulseAudioRate: pulsarPulseAudioRate ?? 1.0f,
                level14RomEnemyFiring: level14RomEnemyFiring,
                level14EnemyShotHoldoffRequestedMilliseconds:
                    level14EnemyShotHoldoffRequestedMilliseconds,
                level14EnemyShotHoldoffUpdates: level14EnemyShotHoldoffUpdates,
                enemyFiringOpportunityHz: enemyFiringOpportunityHz,
                bonusLifeInterval: bonusLifeInterval,
                startingLevelCompletionBonus: selectedStartingLevel is
                    StartingLevelChoice selected
                    ? new StartingLevelCompletionBonus(
                        selected.DisplayedLevel, selected.CompletionBonus)
                    : null,
                startingScore: startingScore ?? 0);
    TempestGame game = initialAttractDemonstration?.Game ??
        visiblePlaybackController?.Session.Game ??
        visibleAdaptivePlayerController?.Game ??
        CreateConfiguredPlayerGame();
    if (game.Level14RomEnemyFiring)
    {
        Console.WriteLine(
            "DEVELOPMENT-ONLY Level 14 ROM enemy-firing diagnostic: " +
            $"requested holdoff={game.Level14EnemyShotHoldoffRequestedMilliseconds?.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
            $"effective={game.Level14EnemyShotHoldoffUpdates} fixed updates/" +
            $"{(game.Level14EnemyShotHoldoffUpdates * 1000.0 / DebugController.Level14RomEnemyFiringSimulationUpdateRate).ToString("0.###", CultureInfo.InvariantCulture)} ms.");
    }
    if (DebugController.IsSupportedPulsarDiagnosticLevel(game.CurrentLevel.Configuration.DisplayedLevel))
    {
        float requestedCycleMilliseconds =
            pulsarCycleRequestedMs ??
            (float)(DebugController.PulsarDefaultCycleUpdates(game.CurrentLevel.Configuration.DisplayedLevel) * 1000.0 /
                DebugController.PulsarSimulationUpdateRate);
        float requestedHazardMilliseconds =
            pulsarHazardRequestedMs ??
            (float)(DebugController.PulsarDefaultHazardUpdates(game.CurrentLevel.Configuration.DisplayedLevel) * 1000.0 /
                DebugController.PulsarSimulationUpdateRate);
        PulsarAudioSynthesisInfo? synthesisInfo =
            audio.PulsarSynthesisInfo;
        if (TempestAudioPrograms.UseMamePulsarPlayback)
        {
            Console.WriteLine(
                $"DEVELOPMENT ONLY — Level {game.CurrentLevel.Configuration.DisplayedLevel} Pulsar audio: " +
                $"requested cycle={requestedCycleMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"effective cycle={game.PulsarCycleUpdates} updates/{game.PulsarCycleEffectiveMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"requested hazard={requestedHazardMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"effective hazard={game.PulsarHazardUpdates} updates/{game.PulsarHazardEffectiveMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"safe={game.PulsarSafeUpdates} updates/{(game.PulsarSafeUpdates * 1000.0 / DebugController.PulsarSimulationUpdateRate).ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"audio={TempestAudioPrograms.MamePulsarFileName}; playback rate=1.0.");
        }
        else if (TempestAudioPrograms.UseRomInformedAudioCandidate &&
            synthesisInfo is not null)
        {
            Console.WriteLine(
                $"DEVELOPMENT ONLY — Level {game.CurrentLevel.Configuration.DisplayedLevel} Pulsar audio: " +
                $"requested cycle={requestedCycleMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"effective cycle={game.PulsarCycleUpdates} updates/{game.PulsarCycleEffectiveMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"requested hazard={requestedHazardMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"effective hazard={game.PulsarHazardUpdates} updates/{game.PulsarHazardEffectiveMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"safe={game.PulsarSafeUpdates} updates/{synthesisInfo.Value.SafeDurationMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"audio=ROM-informed POKEY; " +
                $"modulation={synthesisInfo.Value.ModulationHz.ToString("0.###", CultureInfo.InvariantCulture)} Hz; " +
                $"requested sound duration={(synthesisInfo.Value.RequestedSoundDurationMilliseconds is double requestedDuration ? requestedDuration.ToString("0.###", CultureInfo.InvariantCulture) + " ms" : "default lifecycle")}; " +
                $"maximum audible={synthesisInfo.Value.MaximumAudibleDurationMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"prepared={synthesisInfo.Value.PreparedDurationMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"requested audio rate={game.PulsarPulseAudioRate.ToString("0.###", CultureInfo.InvariantCulture)}.");
        }
        else
        {
            PulsarAudioPreparationInfo? preparationInfo =
                audio.PulsarPreparationInfo;
            string preparationMode = preparationInfo?.Mode switch
            {
                PulsarPreparationMode.OriginalBaseline =>
                    "original/baseline bypass",
                PulsarPreparationMode.SoundTouchPrepared =>
                    "SoundTouch prepared",
                _ => "original/baseline bypass"
            };
            double sourceDuration =
                preparationInfo?.SourceDurationMilliseconds ??
                PulsarAudioPreparation.SourceDurationMilliseconds;
            double preparedDuration =
                preparationInfo?.PreparedDurationMilliseconds ??
                sourceDuration;
            Console.WriteLine(
                $"DEVELOPMENT ONLY — Level {game.CurrentLevel.Configuration.DisplayedLevel} Pulsar audio: " +
                $"requested cycle={requestedCycleMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"effective cycle={game.PulsarCycleUpdates} updates/{game.PulsarCycleEffectiveMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"requested hazard={requestedHazardMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"effective hazard={game.PulsarHazardUpdates} updates/{game.PulsarHazardEffectiveMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"safe={game.PulsarSafeUpdates} updates/{(game.PulsarSafeUpdates * 1000.0 / DebugController.PulsarSimulationUpdateRate).ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"audio={preparationMode}; " +
                $"source={sourceDuration.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"prepared={preparedDuration.ToString("0.###", CultureInfo.InvariantCulture)} ms; " +
                $"requested audio rate={game.PulsarPulseAudioRate.ToString("0.###", CultureInfo.InvariantCulture)}; " +
                $"effective Raylib playback rate={game.PulsarPulseAudioRate.ToString("0.###", CultureInfo.InvariantCulture)}.");
        }
        if (game.PulsarPulseAudioRate != 1.0f)
        {
            string warning = TempestAudioPrograms.UseMamePulsarPlayback
                ? $"DEVELOPMENT-ONLY WARNING — Pulsar audio-rate override is ignored by the normal {TempestAudioPrograms.MamePulsarFileName} playback; simulation transitions remain unchanged."
                : TempestAudioPrograms.UseRomInformedAudioCandidate
                ? "DEVELOPMENT-ONLY WARNING — Pulsar audio-rate override intentionally changes the synthesized POKEY pitch and playback duration; simulation transitions remain unchanged."
                : "DEVELOPMENT-ONLY WARNING — Pulsar audio-rate override intentionally changes Raylib coupled pitch/rate after pitch-preserved preparation; simulation hazard end and physical playback may no longer align.";
            Console.WriteLine(warning);
        }
    }
    InputSystem input = new();
    VisibleWindowController visibleWindowController = new();
    MouseCaptureController mouseCaptureController = new();
    bool leaderboardFlowEnabled =
        playback is null &&
        recording is null &&
        visiblePlaybackController is null &&
        visibleAdaptivePlayerController is null &&
        !invincible &&
        !level2Test &&
        !level3Test &&
        !level4Test &&
        !level6Test &&
        !level7Test &&
        !level3GeometryTest &&
        !DebugController.UseSpikerWave(args) &&
        !DebugController.UseTankerTest(args) &&
        !DebugController.UseFuseballTest(args) &&
        !DebugController.UsePulsarTest(args) &&
        !DebugController.UseEnemyBulletsTest(args);
    LeaderboardPostGameController? leaderboardPostGame = null;
    if (leaderboardFlowEnabled)
    {
        JsonLeaderboardStore leaderboardStore = new(
            ApplicationPaths.Current.LeaderboardFilePath);
        LeaderboardLoadResult loadResult = leaderboardStore.Load();
        if (loadResult.Warning is not null)
            Console.Error.WriteLine(loadResult.Warning);
        leaderboardPostGame = new LeaderboardPostGameController(
            loadResult.Leaderboard,
            leaderboardStore,
            Console.Error.WriteLine,
            bonusLifeInterval);
    }
    if (attractModeEnabled)
    {
        if (leaderboardPostGame is null)
            throw new InvalidOperationException(
                "Attract mode requires the accepted leaderboard front end.");

        attractFlow = new AttractFlowCoordinator(
            () => (attractDemonstrationFactory ??
                throw new InvalidOperationException(
                    "The attract demonstration factory is not available.")).Create(),
            () => CreateConfiguredPlayerGame(),
            leaderboardPostGame,
            initialAttractDemonstration,
            audioSession,
            selectedPlayerGameFactory: startingProductionLevel is null
                ? selected => CreateConfiguredPlayerGame(selected)
                : null);
        game = attractFlow.ActiveGame;
        attractTitleRenderer = new AttractTitleVectorRenderer();
    }
    VectorRenderer renderer = new(
        game, gameOverDensityMultiplier, atariPresentationEnabled,
        tubeYGainOptions.WasExplicitlySpecified ? tubeYGainOptions.Gain : null,
        tubeScaleOptions.WasExplicitlySpecified ? tubeScaleOptions.Scale : null,
        tubeVerticalOffsetOptions.WasExplicitlySpecified
            ? tubeVerticalOffsetOptions.Offset
            : null,
        calibrationGuidesEnabled,
        hudCalibrationOptions,
        tubeDepthYGainOptions.WasExplicitlySpecified
            ? tubeDepthYGainOptions.Gain
            : null,
        backgroundClearColor: backgroundOpacityOptions.BackgroundClearColor,
        highScoreProvider: leaderboardPostGame is null
            ? null
            : () => leaderboardPostGame.Current.TopEntry);
    renderer.SetGameplaySpeedPercent(speedController.Options.DisplayPercentage);
    VisibleHostLayout visibleHostLayout = VisibleHostLayout.Create(
        Raylib.GetScreenWidth(), Raylib.GetScreenHeight());
    renderer.SetVisibleHostLayout(visibleHostLayout);
    PlaybackScreenshotCapture screenshotCapture = new(
        ApplicationPaths.Current, Raylib.TakeScreenshot, Console.Out, Console.Error);
    PlaybackScreenshotKeyDiagnostic? screenshotKeyDiagnostic =
        gameplayFileCommand is { ScreenshotKeyDiagnostic: true }
            ? new PlaybackScreenshotKeyDiagnostic(
                Directory.GetCurrentDirectory(), Console.Out)
            : null;
    int activeDisplayedLevel = game.CurrentLevel.Configuration.DisplayedLevel;
    int simulationTick = visibleAdaptivePlayerController?.Ticks ?? 0;
    bool livePaused = visibleAdaptiveReconstruction is not null;
    bool suppressPlayerFireUntilReleased = false;
    bool playbackCompletionReported = false;
    bool captureCompleted = false;
    bool captureRequestedThisStep = false;
    bool visibleAdaptiveSessionEnded = false;

    while (true)
    {
        VisibleWindowControlInput visibleWindowControls =
            input.ReadVisibleWindowControls();
        bool windowFocused = Raylib.IsWindowFocused();
        MouseCaptureTransition mouseCaptureTransition =
            mouseCaptureController.Observe(
                windowFocused,
                visibleWindowControls.MouseReleasePressed,
                visibleWindowControls.MouseRecaptureClicked);
        input.ObserveWindowInputState(
            windowFocused,
            mouseCaptureController.IsCaptured,
            mouseCaptureTransition.Action != MouseCaptureAction.None ||
                mouseCaptureTransition.FocusChanged,
            mouseCaptureTransition.ResetHeldInput);

        var windowPosition = Raylib.GetWindowPosition();
        WindowGeometry currentWindowGeometry = new(
            Raylib.GetScreenWidth(),
            Raylib.GetScreenHeight(),
            (int)windowPosition.X,
            (int)windowPosition.Y,
            Raylib.GetCurrentMonitor());
        VisibleWindowTransition windowTransition =
            visibleWindowController.ObserveToggle(
                visibleWindowControls.BorderlessFullscreenTogglePressed,
                windowFocused,
                currentWindowGeometry);
        if (windowTransition.Action == VisibleWindowAction.EnterBorderlessFullscreen)
            Raylib.ToggleBorderlessWindowed();
        else if (windowTransition.Action == VisibleWindowAction.RestoreWindowedGeometry)
        {
            WindowGeometry saved = windowTransition.Geometry!.Value;
            Raylib.ToggleBorderlessWindowed();
            Raylib.SetWindowSize(saved.Width, saved.Height);
            Raylib.SetWindowPosition(saved.X, saved.Y);
        }
        else
        {
            // Raylib/GLFW may apply a borderless transition over a frame boundary.
            VisibleWindowTransition pendingRestoration =
                visibleWindowController.ObserveRestoration(currentWindowGeometry);
            if (pendingRestoration.Action ==
                VisibleWindowAction.RestoreWindowedGeometry)
            {
                WindowGeometry saved = pendingRestoration.Geometry!.Value;
                Raylib.SetWindowSize(saved.Width, saved.Height);
                Raylib.SetWindowPosition(saved.X, saved.Y);
            }
        }

        int visibleHostWidth = Raylib.GetScreenWidth();
        int visibleHostHeight = Raylib.GetScreenHeight();
        if (visibleHostLayout.HostWidth != visibleHostWidth ||
            visibleHostLayout.HostHeight != visibleHostHeight)
        {
            visibleHostLayout = VisibleHostLayout.Create(
                visibleHostWidth, visibleHostHeight);
            renderer.SetVisibleHostLayout(visibleHostLayout);
        }

        bool enterReservedForLeaderboard =
            attractFlow?.IsEnteringInitials == true ||
            leaderboardPostGame?.IsEnteringInitials == true;
        QuitReason? quitReason =
            input.ReadQuitReason(enterReservedForLeaderboard);
        if (quitReason is not null)
        {
            Console.WriteLine($"Exit reason: {quitReason}");
            break;
        }

        if (speedController.ProcessControls(input.ReadSpeedControls()))
        {
            Raylib.SetTargetFPS(speedController.Options.TargetFramesPerSecond);
            renderer.SetGameplaySpeedPercent(
                speedController.Options.DisplayPercentage);
        }

        if (attractFlow is not null)
        {
            LiveControlInput liveControls = input.ReadLiveControls(
                attractFlow.IsPaused && attractFlow.IsPlayerGame);
            captureRequestedThisStep = false;
            if (liveControls.PauseTogglePressed)
            {
                bool wasPaused = attractFlow.IsPaused;
                attractFlow.Update(new ApplicationFlowInput(
                    PauseTogglePressed: true,
                    ScreenshotPressed: liveControls.ScreenshotPressed));
                if (attractFlow.IsPaused != wasPaused)
                {
                    input.ResetPausedStepRepeat();
                    if (attractFlow.IsPaused)
                        audio.PauseAllSounds();
                    else
                        audio.ResumeAllSounds();
                }
                input.DiscardMouseDelta();
                input.ResetLeaderboardConfirmEdge();
                input.ResetStartingLevelSelectionConfirmEdge();
                if (attractFlow.IsPaused)
                    suppressPlayerFireUntilReleased = true;
            }
            else if (attractFlow.IsPaused)
            {
                input.ResetLeaderboardConfirmEdge();
                input.ResetStartingLevelSelectionConfirmEdge();
                if (liveControls.StepForwardPressed && attractFlow.IsPlayerGame)
                {
                    TempestGame playerGame = attractFlow.PlayerGame ??
                        throw new InvalidOperationException(
                            "The player game is not active.");
                    PlayerInput stepInput =
                        InputSystem.ExcludePausedStepMovement(
                            playerGame.DeathTicks == 0 &&
                            (!playerGame.IsExiting ||
                                playerGame.ExitMovementInputEnabled)
                                ? input.ReadPlayer(
                                    spinnerSensitivityOptions.Multiplier)
                                : default,
                            steppingWhilePaused: true);
                    stepInput =
                        InputSystem.ApplyStartingLevelSelectionFireReleaseGate(
                            stepInput, ref suppressPlayerFireUntilReleased);
                    bool restartPressed = input.RestartPressed() &&
                        (playerGame.GameOver || playerGame.LevelComplete);
                    attractFlow.Update(new ApplicationFlowInput(
                        PlayerInput: stepInput,
                        RestartPressed: restartPressed,
                        ScreenshotPressed: liveControls.ScreenshotPressed,
                        PausedSingleStepPressed: true));
                    simulationTick++;
                }
                else
                {
                    input.DiscardMouseDelta();
                    attractFlow.Update(new ApplicationFlowInput(
                        ScreenshotPressed: liveControls.ScreenshotPressed));
                }
            }
            else if (attractFlow.IsPlayerGame)
            {
                TempestGame playerGame = attractFlow.PlayerGame ??
                    throw new InvalidOperationException("The player game is not active.");
                bool restartPressed = input.RestartPressed() &&
                    (playerGame.GameOver || playerGame.LevelComplete);
                PlayerInput playerInput =
                    playerGame.DeathTicks == 0 &&
                    (!playerGame.IsExiting || playerGame.ExitMovementInputEnabled)
                        ? input.ReadPlayer(spinnerSensitivityOptions.Multiplier)
                        : default;
                playerInput =
                    InputSystem.ApplyStartingLevelSelectionFireReleaseGate(
                        playerInput, ref suppressPlayerFireUntilReleased);
                attractFlow.Update(new ApplicationFlowInput(
                    RestartPressed: restartPressed, PlayerInput: playerInput,
                    ScreenshotPressed: liveControls.ScreenshotPressed));
                simulationTick++;
                if (captureLiveAtTick >= 0 &&
                    simulationTick == captureLiveAtTick &&
                    !captureCompleted)
                {
                    captureCompleted = true;
                    captureRequestedThisStep = true;
                }
            }
            else if (attractFlow.IsPlayerPostGame)
            {
                if (!attractFlow.IsEnteringInitials &&
                    input.RestartPressed())
                {
                    input.DiscardMouseDelta();
                    input.ResetLeaderboardConfirmEdge();
                    input.ResetStartingLevelSelectionConfirmEdge();
                    attractFlow.Update(new ApplicationFlowInput(
                        StartPressed: true,
                        ScreenshotPressed: liveControls.ScreenshotPressed));
                    simulationTick = 0;
                }
                else
                {
                    LeaderboardInput leaderboardInput =
                        input.ReadLeaderboard(spinnerSensitivityOptions.Multiplier);
                    attractFlow.Update(new ApplicationFlowInput(
                        LeaderboardInput: leaderboardInput,
                        ScreenshotPressed: liveControls.ScreenshotPressed));
                }
            }
            else if (attractFlow.IsStartingLevelSelection)
            {
                StartingLevelSelectionInput selectionInput =
                    input.ReadStartingLevelSelection(
                        spinnerSensitivityOptions.Multiplier);
                attractFlow.Update(new ApplicationFlowInput(
                    StartingLevelSelectionInput: selectionInput,
                    ScreenshotPressed: liveControls.ScreenshotPressed));
                if (attractFlow.IsPlayerGame)
                {
                    suppressPlayerFireUntilReleased = true;
                    input.ResetStartingLevelSelectionConfirmEdge();
                    simulationTick = 0;
                }
            }
            else
            {
                bool startPressed = input.RestartPressed();
                input.DiscardMouseDelta();
                attractFlow.Update(new ApplicationFlowInput(
                    StartPressed: startPressed,
                    ScreenshotPressed: liveControls.ScreenshotPressed));
                if (startPressed)
                {
                    input.ResetLeaderboardConfirmEdge();
                    input.ResetStartingLevelSelectionConfirmEdge();
                    simulationTick = 0;
                }
            }

            if (attractFlow.Presentation == ApplicationPresentation.Gameplay)
            {
                TempestGame activeGame = attractFlow.ActiveGame;
                if (!ReferenceEquals(game, activeGame))
                {
                    game = activeGame;
                    renderer.SetGame(game);
                }
            }
            int displayedLevel = game.CurrentLevel.Configuration.DisplayedLevel;
            if (displayedLevel != activeDisplayedLevel)
            {
                activeDisplayedLevel = displayedLevel;
                Raylib.SetWindowTitle(
                    attractFlow.IsPlayerGame
                        ? $"Tempest C# - Level {activeDisplayedLevel}"
                        : $"Tempest C# - Attract Mode - Level {activeDisplayedLevel}");
            }

            Action? attractScreenshotCaptureAfterRender = null;
            if (attractFlow.ScreenshotRequested || captureRequestedThisStep)
            {
                attractScreenshotCaptureAfterRender = () =>
                    screenshotCapture.TryCaptureLive(
                        game.CurrentLevel.Configuration.DisplayedLevel, simulationTick);
            }

            Action? gameplayHudOverlayAfterRender = attractScreenshotCaptureAfterRender;
            if (attractFlow.IsAttractDemonstration)
            {
                gameplayHudOverlayAfterRender = () =>
                {
                    AttractGameplayHudVector.Draw(
                        presentationMode, visibleHostLayout);
                    attractScreenshotCaptureAfterRender?.Invoke();
                };
            }

            switch (attractFlow.Presentation)
            {
                case ApplicationPresentation.Black:
                    AttractBlackScreenRenderer.Draw(attractScreenshotCaptureAfterRender);
                    break;
                case ApplicationPresentation.Gameplay:
                    renderer.Draw(null, gameplayHudOverlayAfterRender, presentationMode);
                    break;
                case ApplicationPresentation.Leaderboard:
                    LeaderboardScreenModel screen = attractFlow.IsPlayerPostGame
                        ? attractFlow.PlayerPostGameScreen
                        : attractFlow.AttractLeaderboardScreen;
                    LeaderboardVectorRenderer.Draw(
                        screen, attractScreenshotCaptureAfterRender, visibleHostLayout);
                    break;
                case ApplicationPresentation.Title:
                    (attractTitleRenderer ??
                        throw new InvalidOperationException(
                            "The attract title renderer is not available."))
                        .Draw(
                            attractFlow.PhaseElapsedTicks,
                            attractScreenshotCaptureAfterRender,
                            visibleHostLayout);
                    break;
                case ApplicationPresentation.StartingLevelSelection:
                    StartingLevelSelectionVectorRenderer.Draw(
                        attractFlow.StartingLevelSelection,
                        attractScreenshotCaptureAfterRender,
                        visibleHostLayout);
                    break;
                default:
                    throw new InvalidOperationException(
                        $"Unsupported attract presentation {attractFlow.Presentation}.");
            }

            if (captureCompleted)
                break;
            continue;
        }

        bool liveScreenshotRequested = false;
        bool playbackControlsHandled = false;
        if (visiblePlaybackController is { IsActive: true } playbackController)
        {
            bool wasPaused = playbackController.IsPaused;
            simulationTick += playbackController.ProcessControls(
                input.ReadPlaybackControls(playbackController.IsPaused));
            if (playbackController.IsPaused != wasPaused)
            {
                if (playbackController.IsPaused)
                    audio.PauseAllSounds();
                else
                    audio.ResumeAllSounds();
            }
            if (!ReferenceEquals(game, playbackController.Session.Game))
            {
                game = playbackController.Session.Game;
                renderer.SetGame(game);
            }
            playbackControlsHandled = true;
        }

        if (visiblePlaybackController?.TryMarkCompletionReported() == true)
        {
            int duration = visiblePlaybackController.Session.RecordingDurationTicks;
            string completionState = visiblePlaybackController.IsPaused
                ? "paused at final boundary."
                : "live controls resumed.";
            Console.WriteLine(
                $"Gameplay playback completed after {duration} simulation ticks; {completionState}");
            playbackCompletionReported = true;
        }

        if (!playbackControlsHandled)
        {
            LiveControlInput liveControls = input.ReadLiveControls(livePaused);
            bool wasLivePaused = livePaused;
            livePaused = InputSystem.ToggleLivePause(livePaused, liveControls.PauseTogglePressed);
            if (livePaused != wasLivePaused)
            {
                input.ResetPausedStepRepeat();
                if (livePaused)
                    audio.PauseAllSounds();
                else
                {
                    audio.ResumeAllSounds();
                    if (visibleAdaptiveReproductionLevel is int resumedLevel)
                        Raylib.SetWindowTitle(
                            $"Tempest C# - Adaptive Reconstruction Seed " +
                            $"{visibleAdaptiveTestPlayerRandomSeed} - " +
                            $"Level {game.CurrentLevel.Configuration.DisplayedLevel}");
                }
            }
            liveScreenshotRequested = liveControls.ScreenshotPressed;

            bool steppingWhilePaused =
                livePaused && liveControls.StepForwardPressed;
            if (!InputSystem.ShouldRunLiveSimulation(
                    livePaused, liveControls.StepForwardPressed))
            {
                input.DiscardMouseDelta();
            }
            else
            {
                bool replaying = playback is not null && playback.IsActiveAt(simulationTick);
                if (playback is not null && visiblePlaybackController is null &&
                    !replaying && !playbackCompletionReported)
                {
                    Console.WriteLine($"Gameplay playback completed after {simulationTick} simulation ticks; live controls resumed.");
                    playbackCompletionReported = true;
                }

                if (visibleAdaptivePlayerController is not null)
                {
                    simulationTick += visibleAdaptivePlayerController.Step(recording);
                    if (!visibleAdaptivePlayerController.IsActive &&
                        !visibleAdaptiveOutcomeReported)
                    {
                        Console.WriteLine(
                            visibleAdaptivePlayerController.GetCompletionMessage());
                        visibleAdaptiveOutcomeReported = true;
                        visibleAdaptiveSessionEnded =
                            visibleAdaptivePlayerController.Outcome ==
                                VisibleAdaptiveRunOutcome.GameOver;
                    }
                }
                else
                {
                    PlayerInput effectiveInput = default;
                    bool effectiveRestartPressed = false;
                    bool leaderboardStepHandled = false;
                    if (leaderboardPostGame?.IsActive == true)
                    {
                        LeaderboardInput leaderboardInput =
                            input.ReadLeaderboard(spinnerSensitivityOptions.Multiplier);
                        if (leaderboardPostGame.AllowsRestart &&
                            input.RestartPressed())
                        {
                            game.RunOneStep(restartPressed: true);
                            leaderboardPostGame.ResetForNewGame();
                            input.ResetLeaderboardConfirmEdge();
                        }
                        else
                        {
                            leaderboardPostGame.Update(leaderboardInput);
                        }
                        leaderboardStepHandled = true;
                    }
                    else if (replaying)
                    {
                        // The built-in Level 4 demo keeps its terminal diagnostic startup, which the
                        // production-only playback session intentionally does not model.
                        (effectiveInput, effectiveRestartPressed) =
                            GameplayPlaybackSession.ApplyPlaybackInputGates(
                                game, playback!.GetFrame(simulationTick));
                    }
                    else if (game.GameOver || game.LevelComplete)
                        effectiveRestartPressed = input.RestartPressed();
                    else if (game.DeathTicks == 0 &&
                        (!game.IsExiting || game.ExitMovementInputEnabled))
                    {
                        effectiveInput = input.ReadPlayer(
                            spinnerSensitivityOptions.Multiplier);
                        effectiveInput = InputSystem.ExcludePausedStepMovement(
                            effectiveInput, steppingWhilePaused);
                    }

                    if (!leaderboardStepHandled)
                    {
                        game.RunOneStep(effectiveInput, effectiveRestartPressed);
                        recording?.CaptureTick(
                            simulationTick, effectiveInput, effectiveRestartPressed);
                        if (leaderboardPostGame is not null && game.GameOver)
                            leaderboardPostGame.BeginCompletedGame(game.Score.Score);
                    }
                    simulationTick++;
                }
                if (captureLiveAtTick >= 0 &&
                    simulationTick == captureLiveAtTick &&
                    !captureCompleted)
                {
                    captureCompleted = true;
                    string pulsarState = game.Pulsars.Count == 0
                        ? "none"
                        : string.Join("; ", game.Pulsars.Select(pulsar =>
                            $"edge={pulsar.EdgeIndex},height={pulsar.Height:0.###},state={pulsar.State},lanePulsing={Pulsar.IsLanePulsing(pulsar.Height, game.Pulsing)}"));
                    Console.WriteLine(
                        $"LIVE-CAPTURE-TICK displayedLevel={game.CurrentLevel.Configuration.DisplayedLevel}; " +
                        $"effectivePresentationLevel={game.CurrentLevel.Configuration.EffectivePresentationLevel}; " +
                        $"developmentOnly={game.CurrentLevel.Configuration.IsDevelopmentOnly}; " +
                        $"gameState={game.State}; tick={simulationTick}; Pulsing={game.Pulsing}; " +
                        $"pulsePhase={game.PulsePhase}; cycleUpdates={game.PulsarCycleUpdates}; " +
                        $"safeUpdates={game.PulsarSafeUpdates}; hazardUpdates={game.PulsarHazardUpdates}; " +
                        $"pulsars=[{pulsarState}]");
                    captureRequestedThisStep = true;
                }
            }
        }

        if (!level2Test && !level3Test && !level4Test && !level6Test && !level7Test &&
            !level3GeometryTest &&
            game.CurrentLevel.Configuration.DisplayedLevel != activeDisplayedLevel)
        {
            activeDisplayedLevel = game.CurrentLevel.Configuration.DisplayedLevel;
            Raylib.SetWindowTitle(
                loadedFailureReplay is null
                    ? $"Tempest C# - Level {activeDisplayedLevel}"
                    : $"Tempest C# - Failure Replay Seed {loadedFailureReplay.CampaignSeed} - Level {activeDisplayedLevel}");
        }

        PlaybackOverlayStatus? overlayStatus =
            visiblePlaybackController is { IsPaused: true } pausedPlayback
                ? new PlaybackOverlayStatus(
                    pausedPlayback.Session.CurrentBoundary,
                    pausedPlayback.Session.RecordingDurationTicks)
                : null;
        Action? screenshotCaptureAfterRender = null;
        if (gameplayFileCommand is { Mode: GameplayFileMode.Playback } &&
            visiblePlaybackController is { IsActive: true, IsPaused: true } pausedFilePlayback)
        {
            PlaybackScreenshotInput screenshotInput = input.ReadPlaybackScreenshotInput();
            bool f12Pressed = screenshotKeyDiagnostic is not null &&
                (bool)Raylib.IsKeyPressed(KeyboardKey.F12);
            screenshotKeyDiagnostic?.Observe(
                screenshotInput.ControlDown,
                screenshotInput.ShiftDown,
                screenshotInput.SPressed,
                f12Pressed);
            bool captureRequested = PlaybackScreenshotCapture.IsCaptureRequested(
                filePlaybackActive: true, playbackPaused: true, screenshotInput);
            if (captureRequested)
            {
                screenshotCaptureAfterRender = () =>
                {
                    screenshotCapture.TryCapture(
                        filePlaybackActive: true,
                        playbackPaused: true,
                        input: screenshotInput,
                        game.CurrentLevel.Configuration.DisplayedLevel,
                        pausedFilePlayback.Session.CurrentBoundary);
                    if (screenshotKeyDiagnostic is not null)
                    {
                        string? requestedPath = screenshotCapture.LastRequestedPath;
                        screenshotKeyDiagnostic.RecordProjectCapture(
                            screenshotCapture.LastRaylibPath,
                            requestedPath,
                            requestedPath is not null && File.Exists(requestedPath),
                            screenshotCapture.LastFileLength);
                    }
                };
            }
        }

        if (liveScreenshotRequested || captureRequestedThisStep)
        {
            screenshotCaptureAfterRender = () =>
                screenshotCapture.TryCaptureLive(
                    game.CurrentLevel.Configuration.DisplayedLevel, simulationTick);
        }

        if (leaderboardPostGame?.IsActive == true)
            LeaderboardVectorRenderer.Draw(
                leaderboardPostGame.Screen,
                screenshotCaptureAfterRender,
                visibleHostLayout);
        else
            renderer.Draw(
                overlayStatus,
                screenshotCaptureAfterRender,
                presentationMode);
        if (captureCompleted || visibleAdaptiveSessionEnded)
            break;
        }

    if (recording is not null)
    {
        string outputPath = recordingPath ??
            throw new InvalidOperationException("The recording destination was not initialized.");
        try
        {
            GameplayRecordingFile.SaveNew(outputPath, recording);
            Console.WriteLine($"Gameplay recording saved: {recording.DurationTicks} simulation ticks to {outputPath}");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or
            ArgumentException or NotSupportedException or System.Security.SecurityException)
        {
            Console.Error.WriteLine($"Gameplay recording was not saved: {exception.Message}");
            return 1;
        }
    }
}
finally
{
    attractTitleRenderer?.Dispose();
    Raylib.EnableCursor();
    if (Raylib.IsAudioDeviceReady())
        Raylib.CloseAudioDevice();
    Raylib.CloseWindow();
}
return 0;
