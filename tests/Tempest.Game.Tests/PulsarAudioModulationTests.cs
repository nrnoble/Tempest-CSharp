using Tempest.Game.Debug;
using Tempest.Game.Systems;
using Xunit;
using Xunit.Abstractions;

namespace Tempest.Game.Tests;

public sealed class PulsarAudioModulationTests
{
    private readonly ITestOutputHelper output;

    public PulsarAudioModulationTests(ITestOutputHelper output) =>
        this.output = output;

    [Fact]
    public void ModulationCommandLineDefaultsToRomDerivedNominalFrequency()
    {
        Assert.True(DebugController.TryParsePulsarModulation(
            [], out double modulationHz, out string? error));

        Assert.Null(error);
        Assert.Equal(
            TempestAudioPrograms.DefaultPulsarModulationHz,
            modulationHz,
            12);
        Assert.Equal(30.76, modulationHz, 2);
    }

    [Theory]
    [InlineData("30.76", 30.76)]
    [InlineData("40", 40)]
    [InlineData("50", 50)]
    [InlineData("60", 60)]
    [InlineData("70", 70)]
    public void ModulationCommandLineAcceptsDiagnosticFrequencies(
        string value,
        double expected)
    {
        Assert.True(DebugController.TryParsePulsarModulation(
            ["--modulation", value], out double actual, out string? error));

        Assert.Null(error);
        Assert.Equal(expected, actual, 12);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("0.99")]
    [InlineData("120.01")]
    [InlineData("not-a-number")]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    public void ModulationCommandLineRejectsInvalidValues(string value)
    {
        Assert.False(DebugController.TryParsePulsarModulation(
            ["--modulation", value], out _, out string? error));

        Assert.Contains("--modulation", error);
        Assert.Contains("1 through 120 Hz", error);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("next-option")]
    [InlineData("inline")]
    [InlineData("duplicate")]
    public void ModulationCommandLineRejectsMissingInlineAndDuplicateOptions(string scenario)
    {
        string[] arguments = scenario switch
        {
            "missing" => ["--modulation"],
            "next-option" => ["--modulation", "--level", "17"],
            "inline" => ["--modulation=60"],
            _ => ["--modulation", "40", "--modulation", "60"]
        };
        Assert.False(DebugController.TryParsePulsarModulation(
            arguments, out _, out string? error));
        Assert.Contains("--modulation", error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(0.99)]
    [InlineData(120.01)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void PulsarSynthesisRejectsInvalidModulation(double modulationHz)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            TempestAudioPrograms.CreatePulsarSafePcm(100, modulationHz));
    }

    [Theory]
    [InlineData("--record-gameplay")]
    [InlineData("--playback-file")]
    public void ModulationIsAcceptedAsAudioOnlyGameplayFileOption(string selector)
    {
        string[] arguments = selector == "--record-gameplay"
            ? [selector, "session.json", "--level", "17", "--modulation", "60"]
            : [selector, "session.json", "--modulation", "60"];
        Assert.True(DebugController.TryParseGameplayFileCommand(
            arguments,
            out _, out string? error), error);
    }

    [Theory]
    [InlineData(30.76)]
    [InlineData(40)]
    [InlineData(50)]
    [InlineData(60)]
    [InlineData(70)]
    public void PulsarVolumeScheduleUsesRequestedCompletePatternFrequency(
        double modulationHz)
    {
        const long durationCycles = 5L * 1_512_000;
        PokeyRegisterUpdate[] updates =
            TempestAudioPrograms.CreatePulsarRegisterUpdates(
                durationCycles, modulationHz).ToArray();
        PokeyRegisterUpdate[] volumeUpdates = updates
            .Where(update => update.Register == PokeyRegister.Audc)
            .ToArray();

        Assert.Equal(
            TempestAudioPrograms.PulsarAudcSequence,
            volumeUpdates.Take(8).Select(update => update.Value));
        Assert.All(volumeUpdates, update =>
        {
            Assert.True((update.Value & 0x40) != 0);
            Assert.Equal(0, update.Value & 0x20);
        });
        for (int step = 0; step < volumeUpdates.Length; step++)
        {
            long expectedCycle = (long)Math.Round(
                step * PokeyAudioSynthesis.ClockHz /
                (modulationHz * TempestAudioPrograms.PulsarAudcSequence.Length),
                MidpointRounding.AwayFromZero);
            Assert.Equal(expectedCycle, volumeUpdates[step].ClockCycle);
        }

        double finalPatternStarts =
            (volumeUpdates[volumeUpdates.Length - 8].ClockCycle *
             1000.0 / PokeyAudioSynthesis.ClockHz);
        double initialPatternStarts =
            volumeUpdates[0].ClockCycle * 1000.0 / PokeyAudioSynthesis.ClockHz;
        double measured =
            (volumeUpdates.Length - 8) /
            8.0 /
            ((finalPatternStarts - initialPatternStarts) / 1000.0);
        Assert.InRange(measured, modulationHz - 0.001, modulationHz + 0.001);
    }

    [Theory]
    [InlineData(30.76)]
    [InlineData(40)]
    [InlineData(50)]
    [InlineData(60)]
    [InlineData(70)]
    public void GeneratedPcmExhibitsRequestedModulationFrequency(
        double modulationHz)
    {
        short[] pcm = TempestAudioPrograms.CreatePulsarSafePcm(
            1900, modulationHz);
        short[] repeat = TempestAudioPrograms.CreatePulsarSafePcm(
            1900, modulationHz);

        double measured = MeasureEnvelopeFrequency(pcm);
        output.WriteLine(
            $"requested={modulationHz:0.###} Hz; measured PCM envelope={measured:0.###} Hz");
        Assert.Equal(pcm, repeat);
        Assert.InRange(measured, modulationHz - 1.1, modulationHz + 1.1);
        Assert.DoesNotContain(pcm, sample =>
            sample is short.MinValue or short.MaxValue);
    }

    [Fact]
    public void DifferentModulationValuesProduceDifferentPcmRhythms()
    {
        short[] thirty = TempestAudioPrograms.CreatePulsarSafePcm(600, 30.76);
        short[] sixty = TempestAudioPrograms.CreatePulsarSafePcm(600, 60);

        Assert.NotEqual(thirty, sixty);
        Assert.InRange(MeasureEnvelopeFrequency(thirty), 29.66, 31.86);
        Assert.InRange(MeasureEnvelopeFrequency(sixty), 58.9, 61.1);
    }

    private static double MeasureEnvelopeFrequency(short[] pcm)
    {
        const int blockFrames = 4;
        int startBlock = PokeyAudioSynthesis.SampleRate / blockFrames / 10;
        double[] envelope = Enumerable
            .Range(0, pcm.Length / blockFrames)
            .Skip(startBlock)
            .Select(block => pcm
                .Skip(block * blockFrames)
                .Take(blockFrames)
                .Average(sample => Math.Abs((int)sample)))
            .ToArray();
        double mean = envelope.Average();
        double bestCorrelation = double.MinValue;
        int bestLagBlocks = 0;
        double envelopeRate = PokeyAudioSynthesis.SampleRate / (double)blockFrames;

        for (int lagBlocks = (int)Math.Floor(envelopeRate / 80);
             lagBlocks <= (int)Math.Ceiling(envelopeRate / 25);
             lagBlocks++)
        {
            double covariance = 0;
            double xVariance = 0;
            double yVariance = 0;
            for (int index = lagBlocks; index < envelope.Length; index++)
            {
                double x = envelope[index] - mean;
                double y = envelope[index - lagBlocks] - mean;
                covariance += x * y;
                xVariance += x * x;
                yVariance += y * y;
            }

            double correlation = covariance /
                Math.Sqrt(xVariance * yVariance);
            if (correlation <= bestCorrelation)
                continue;
            bestCorrelation = correlation;
            bestLagBlocks = lagBlocks;
        }

        return bestLagBlocks == 0 ? 0 : envelopeRate / bestLagBlocks;
    }
}
