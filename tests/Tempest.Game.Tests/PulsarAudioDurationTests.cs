using System.Reflection;
using Tempest.Game.Gameplay;
using Tempest.Game;
using Tempest.Game.Debug;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class PulsarAudioDurationTests
{
    [Fact]
    public void SoundDurationCommandLineDefaultsToExistingLifecycle()
    {
        Assert.True(DebugController.TryParsePulsarSoundDuration(
            [], out double? duration, out string? error));

        Assert.Null(error);
        Assert.Null(duration);
    }

    [Theory]
    [InlineData("100", 100)]
    [InlineData("200", 200)]
    [InlineData("300", 300)]
    [InlineData("350", 350)]
    [InlineData("400", 400)]
    [InlineData("500", 500)]
    [InlineData("1000", 1000)]
    [InlineData("2000", 2000)]
    public void SoundDurationCommandLineAcceptsSupportedRange(
        string value,
        double expected)
    {
        Assert.True(DebugController.TryParsePulsarSoundDuration(
            ["--sound-duration", value],
            out double? actual,
            out string? error));

        Assert.Null(error);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("99.999")]
    [InlineData("2000.001")]
    [InlineData("not-a-number")]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    public void SoundDurationCommandLineRejectsInvalidValues(string value)
    {
        Assert.False(DebugController.TryParsePulsarSoundDuration(
            ["--sound-duration", value],
            out _,
            out string? error));

        Assert.Contains("--sound-duration", error);
        Assert.Contains("100 through 2000 ms", error);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("next-option")]
    [InlineData("inline")]
    [InlineData("duplicate")]
    public void SoundDurationCommandLineRejectsMissingInlineAndDuplicateOptions(
        string scenario)
    {
        string[] arguments = scenario switch
        {
            "missing" => ["--sound-duration"],
            "next-option" => ["--sound-duration", "--level", "17"],
            "inline" => ["--sound-duration=350"],
            _ => ["--sound-duration", "200", "--sound-duration", "350"]
        };

        Assert.False(DebugController.TryParsePulsarSoundDuration(
            arguments, out _, out string? error));
        Assert.Contains("--sound-duration", error);
    }

    [Theory]
    [InlineData("--record-gameplay")]
    [InlineData("--playback-file")]
    public void SoundDurationIsAcceptedAsAudioOnlyGameplayFileOption(string selector)
    {
        string[] arguments = selector == "--record-gameplay"
            ? [selector, "session.json", "--level", "17", "--sound-duration", "350"]
            : [selector, "session.json", "--sound-duration", "350"];

        Assert.True(DebugController.TryParseGameplayFileCommand(
            arguments,
            out _,
            out string? error), error);
    }

    [Theory]
    [InlineData(1733.3333333333333)]
    [InlineData(2366.6666666666665)]
    public void OmittedDurationPreservesSafePhasePlusPlaybackGuard(
        double safeDurationMilliseconds)
    {
        PulsarAudioSynthesisInfo info =
            TempestAudioPrograms.GetPulsarProgramInfo(
                safeDurationMilliseconds);

        Assert.Null(info.RequestedSoundDurationMilliseconds);
        Assert.Equal(
            safeDurationMilliseconds,
            info.MaximumAudibleDurationMilliseconds,
            8);
        Assert.Equal(
            safeDurationMilliseconds +
                TempestAudioPrograms.PulsarPlaybackGuardMilliseconds,
            info.PreparedDurationMilliseconds,
            2);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(300)]
    [InlineData(350)]
    [InlineData(500)]
    [InlineData(1000)]
    public void ExplicitDurationBoundsPreparedAudiblePlayback(
        double requestedDurationMilliseconds)
    {
        PulsarAudioSynthesisInfo info =
            TempestAudioPrograms.GetPulsarProgramInfo(
                1733.3333333333333,
                TempestAudioPrograms.DefaultPulsarModulationHz,
                requestedDurationMilliseconds,
                playbackRate: 1.0f);

        Assert.Equal(
            requestedDurationMilliseconds,
            info.MaximumAudibleDurationMilliseconds);
        AssertPreparedDuration(
            info.PreparedDurationMilliseconds,
            requestedDurationMilliseconds);
    }

    [Fact]
    public void DestructivePhaseCapsRequestedDuration()
    {
        const double safeDurationMilliseconds = 1733.3333333333333;
        PulsarAudioSynthesisInfo info =
            TempestAudioPrograms.GetPulsarProgramInfo(
                safeDurationMilliseconds,
                30.76,
                requestedSoundDurationMilliseconds: 2000,
                playbackRate: 1.0f);

        Assert.Equal(
            safeDurationMilliseconds,
            info.MaximumAudibleDurationMilliseconds);
        AssertPreparedDuration(
            info.PreparedDurationMilliseconds,
            safeDurationMilliseconds);
    }

    [Theory]
    [InlineData(30.76)]
    [InlineData(50)]
    [InlineData(60)]
    public void ModulationAndDurationRemainIndependent(double modulationHz)
    {
        PulsarAudioSynthesisInfo info =
            TempestAudioPrograms.GetPulsarProgramInfo(
                1733.3333333333333,
                modulationHz,
                requestedSoundDurationMilliseconds: 350,
                playbackRate: 1.0f);

        Assert.Equal(modulationHz, info.ModulationHz);
        Assert.Equal(350, info.MaximumAudibleDurationMilliseconds);
        AssertPreparedDuration(info.PreparedDurationMilliseconds, 350);
    }

    [Fact]
    public void PlaybackRateDoesNotChangeExplicitAudibleDuration()
    {
        PulsarAudioSynthesisInfo info =
            TempestAudioPrograms.GetPulsarProgramInfo(
                1733.3333333333333,
                60,
                requestedSoundDurationMilliseconds: 350,
                playbackRate: 1.25f);

        Assert.Equal(350, info.MaximumAudibleDurationMilliseconds);
        AssertPreparedDuration(info.PreparedDurationMilliseconds, 437.5);
        Assert.Equal(
            350,
            info.PreparedDurationMilliseconds / 1.25,
            2);
    }

    [Fact]
    public void MultiplePulsarsShareOneNonRestartingSoundAndExitCancelsIt()
    {
        RecordingAudioEvents audio = new();
        TempestGame game = new(
            startingProductionLevel: 18,
            random: new Random(1981),
            audioEvents: audio);
        List<Pulsar> pulsars =
            GetPrivateField<List<Pulsar>>(game, "pulsars");
        pulsars.Add(new Pulsar(
            height: 100,
            movementConfiguration: game.CurrentLevel.Configuration.PulsarMovement));
        pulsars.Add(new Pulsar(
            height: 200,
            movementConfiguration: game.CurrentLevel.Configuration.PulsarMovement));

        InvokePrivate(game, "StartPulsarAudioProgramForSafePhase");
        InvokePrivate(game, "StartPulsarAudioProgramForSafePhase");
        Assert.Equal(1, audio.PlayedEvents.Count(
            audioEvent => audioEvent == AudioEvent.PulsarPulse));

        InvokePrivate(game, "BeginExit");
        Assert.Single(audio.StoppedEvents);
        Assert.Equal(AudioEvent.PulsarPulse, audio.StoppedEvents[0]);
    }

    [Theory]
    [InlineData(17, 1733.3333333333333, 1833.3333333333333)]
    [InlineData(33, 1206.8571428571429, 1306.8571428571429)]
    [InlineData(49, 841.1428571428571, 941.1428571428571)]
    [InlineData(65, 621.7142857142857, 721.7142857142857)]
    [InlineData(81, 621.7142857142857, 721.7142857142857)]
    [InlineData(200, 1733.3333333333333, 1833.3333333333333)]
    public void RepresentativeLevelsRetainExistingDefaultDuration(
        int level,
        double expectedSafeMilliseconds,
        double expectedPreparedMilliseconds)
    {
        TempestGame game = new(startingProductionLevel: level);
        double safeMilliseconds = game.PulsarSafeEffectiveMilliseconds;
        PulsarAudioSynthesisInfo info =
            TempestAudioPrograms.GetPulsarProgramInfo(safeMilliseconds);

        Assert.Equal(expectedSafeMilliseconds, info.SafeDurationMilliseconds, 8);
        Assert.Equal(
            expectedSafeMilliseconds,
            info.MaximumAudibleDurationMilliseconds,
            8);
        AssertPreparedDuration(
            info.PreparedDurationMilliseconds,
            expectedPreparedMilliseconds);
    }

    private static void AssertPreparedDuration(
        double actual,
        double exactRequestedDuration)
    {
        double oneFrameMilliseconds =
            1000.0 / PokeyAudioSynthesis.SampleRate;
        Assert.InRange(
            actual,
            exactRequestedDuration,
            exactRequestedDuration + oneFrameMilliseconds);
    }

    private static T GetPrivateField<T>(object target, string fieldName)
        where T : class =>
        target.GetType().GetField(
            fieldName,
            BindingFlags.Instance | BindingFlags.NonPublic)?
            .GetValue(target) as T ??
        throw new InvalidOperationException(
            $"Private field '{fieldName}' was not found on {target.GetType().Name}.");

    private static object? InvokePrivate(object target, string methodName) =>
        target.GetType().GetMethod(
            methodName,
            BindingFlags.Instance | BindingFlags.NonPublic)?
            .Invoke(target, null);

    private sealed class RecordingAudioEvents : IAudioEvents
    {
        public List<AudioEvent> PlayedEvents { get; } = [];
        public List<AudioEvent> StoppedEvents { get; } = [];

        public void Play(AudioEvent audioEvent) => PlayedEvents.Add(audioEvent);
        public void Stop(AudioEvent audioEvent) => StoppedEvents.Add(audioEvent);
    }
}
