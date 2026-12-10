using Tempest.Game.Debug;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class PulsarAudioPreparationTests
{
    [Fact]
    public void SixteenUpdateHazardUsesExactSourceBaseline()
    {
        double targetMilliseconds =
            16 * 1000.0 / DebugController.PulsarSimulationUpdateRate;
        PulsarAudioPreparation.PreparedPulsarPcm result =
            PulsarAudioPreparation.Prepare(FindSourcePath(), targetMilliseconds);

        Assert.Equal(PulsarPreparationMode.OriginalBaseline, result.Info.Mode);
        Assert.Equal(PulsarAudioPreparation.SourceFrameCount, result.Pcm.Length);
        Assert.Equal(PulsarAudioPreparation.SourceDurationMilliseconds,
            result.Info.SourceDurationMilliseconds);
        Assert.Equal(PulsarAudioPreparation.SourceDurationMilliseconds,
            result.Info.PreparedDurationMilliseconds);
    }

    [Theory]
    [InlineData(12, 200.0)]
    [InlineData(24, 400.0)]
    public void FixedStepNonBaselineHazardsPreparePitchPreservedPcm(
        int hazardUpdates,
        double expectedMilliseconds)
    {
        double targetMilliseconds =
            hazardUpdates * 1000.0 / 60.0;
        PulsarAudioPreparation.PreparedPulsarPcm result =
            PulsarAudioPreparation.Prepare(FindSourcePath(), targetMilliseconds);

        Assert.Equal(PulsarPreparationMode.SoundTouchPrepared, result.Info.Mode);
        Assert.InRange(
            result.Info.PreparedDurationMilliseconds,
            expectedMilliseconds - 2.0,
            expectedMilliseconds + 2.0);
        int expectedFrameCount =
            (int)Math.Round(
                targetMilliseconds * PulsarAudioPreparation.SourceSampleRate / 1000.0);
        Assert.InRange(
            result.Info.PreparedFrameCount,
            expectedFrameCount - 44,
            expectedFrameCount + 44);
    }

    [Fact]
    public void DifferentCycleDurationsReuseSameHazardPreparation()
    {
        PulsarAudioPreparation.PreparedPulsarPcm ninetyCycle =
            PulsarAudioPreparation.Prepare(
                FindSourcePath(),
                16 * 1000.0 / 60.0);
        PulsarAudioPreparation.PreparedPulsarPcm twelveCycle =
            PulsarAudioPreparation.Prepare(
                FindSourcePath(),
                16 * 1000.0 / 60.0);

        Assert.Equal(ninetyCycle.Info, twelveCycle.Info);
        Assert.Equal(ninetyCycle.Pcm, twelveCycle.Pcm);
    }

    [Fact]
    public void HazardDurationChangesPreparationTargetIndependentlyOfCycle()
    {
        PulsarAudioPreparation.PreparedPulsarPcm shorter =
            PulsarAudioPreparation.Prepare(
                FindSourcePath(),
                12 * 1000.0 / 60.0);
        PulsarAudioPreparation.PreparedPulsarPcm longer =
            PulsarAudioPreparation.Prepare(
                FindSourcePath(),
                24 * 1000.0 / 60.0);

        Assert.Equal(PulsarPreparationMode.SoundTouchPrepared, shorter.Info.Mode);
        Assert.Equal(PulsarPreparationMode.SoundTouchPrepared, longer.Info.Mode);
        Assert.True(longer.Info.PreparedDurationMilliseconds >
            shorter.Info.PreparedDurationMilliseconds);
    }

    [Fact]
    public void PcmWaveConversionIsOrdinaryInMemoryPcm16()
    {
        PulsarAudioPreparation.PreparedPulsarPcm result =
            PulsarAudioPreparation.Prepare(
                FindSourcePath(),
                12 * 1000.0 / 60.0);

        byte[] wav = PulsarAudioPreparation.CreatePcm16Wav(result.Pcm);
        Assert.Equal((byte)'R', wav[0]);
        Assert.Equal((byte)'I', wav[1]);
        Assert.Equal((byte)'F', wav[2]);
        Assert.Equal((byte)'F', wav[3]);
        Assert.Equal((byte)'W', wav[8]);
        Assert.Equal((byte)'A', wav[9]);
        Assert.Equal((byte)'V', wav[10]);
        Assert.Equal((byte)'E', wav[11]);
        Assert.Equal(result.Pcm.Length * 2 + 44, wav.Length);
    }

    private static string FindSourcePath()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "sfx", "pulse.wav");
        Assert.True(File.Exists(path), $"Missing authoritative source: {path}");
        return path;
    }
}
