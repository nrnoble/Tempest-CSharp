using System.Security.Cryptography;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class PokeyAudioSynthesisTests
{
    [Fact]
    public void NominalClockAndPrescalerImplementExpectedDividerPeriod()
    {
        Assert.Equal(1_512_000, PokeyAudioSynthesis.ClockHz);
        Assert.Equal(28, PokeyAudioSynthesis.NormalPrescalerClocks);
        Assert.Equal(
            TempestAudioPrograms.SequencerHz,
            PokeyAudioSynthesis.ClockHz /
                TempestAudioPrograms.SequencerClockCycles,
            10);

        PokeyAudioSynthesis synthesis = new();
        synthesis.Write(PokeyRegister.Audf, 2);
        int firstToggle = CountPrescalerStepsUntilSquareToggle(synthesis);
        int secondToggle = CountPrescalerStepsUntilSquareToggle(synthesis);

        Assert.Equal(1, firstToggle);
        Assert.Equal(3, secondToggle);
    }

    [Fact]
    public void PureToneUsesAuDfPlusOnePrescalerIntervals()
    {
        PokeyAudioSynthesis synthesis = new();
        synthesis.Write(PokeyRegister.Audf, 0);
        synthesis.Write(PokeyRegister.Audc, 0xA8);

        bool initial = synthesis.SquareHigh;
        synthesis.AdvancePrescalerForTest();
        Assert.NotEqual(initial, synthesis.SquareHigh);
        synthesis.AdvancePrescalerForTest();
        Assert.Equal(initial, synthesis.SquareHigh);

        synthesis.Write(PokeyRegister.Audf, 4);
        bool before = synthesis.SquareHigh;
        for (int step = 0; step < 5; step++)
            synthesis.AdvancePrescalerForTest();
        Assert.NotEqual(before, synthesis.SquareHigh);
    }

    [Fact]
    public void PolynomialGeneratorsUseLockedSequencesAndFullPeriods()
    {
        int poly5 = PokeyAudioSynthesis.Polynomial5InitialState;
        int[] firstFive = new int[5];
        for (int index = 0; index < firstFive.Length; index++)
        {
            firstFive[index] = poly5;
            poly5 = PokeyAudioSynthesis.AdvancePolynomial5(poly5);
        }
        Assert.Equal([0x1F, 0x1E, 0x1C, 0x18, 0x11], firstFive);

        poly5 = PokeyAudioSynthesis.Polynomial5InitialState;
        for (int step = 1; step <= 31; step++)
            poly5 = PokeyAudioSynthesis.AdvancePolynomial5(poly5);
        Assert.Equal(PokeyAudioSynthesis.Polynomial5InitialState, poly5);

        int poly17 = PokeyAudioSynthesis.Polynomial17InitialState;
        int[] firstFour = new int[4];
        for (int index = 0; index < firstFour.Length; index++)
        {
            firstFour[index] = poly17;
            poly17 = PokeyAudioSynthesis.AdvancePolynomial17(poly17);
        }
        Assert.Equal([0x1FFFF, 0x1FFFE, 0x1FFFC, 0x1FFF8], firstFour);

        for (int step = 4; step < 131_071; step++)
            poly17 = PokeyAudioSynthesis.AdvancePolynomial17(poly17);
        Assert.Equal(PokeyAudioSynthesis.Polynomial17InitialState, poly17);
    }

    [Fact]
    public void AudcDecodesPureToneNoiseGateVolumeOnlyAndVolume()
    {
        PokeyAudioSynthesis synthesis = new();
        synthesis.Write(PokeyRegister.Audc, 0xA8);
        Assert.True(synthesis.PureTone);
        Assert.False(synthesis.VolumeOnly);
        Assert.True(synthesis.NotPoly5);
        Assert.Equal(8, synthesis.Volume);

        synthesis.Write(PokeyRegister.Audc, 0x01);
        Assert.False(synthesis.PureTone);
        Assert.False(synthesis.NotPoly5);
        Assert.Equal(1, synthesis.Volume);

        synthesis.Write(PokeyRegister.Audc, 0x4F);
        Assert.True(synthesis.VolumeOnly);
        Assert.Equal(15, synthesis.Volume);
        synthesis.Write(PokeyRegister.Audc, 0x40);
        Assert.Equal(0, synthesis.Output);
    }

    [Fact]
    public void BonusProgramMatchesRomRegisterRunsTimingAndTermination()
    {
        PokeyRegisterUpdate[] updates =
            TempestAudioPrograms.CreateBonusRegisterUpdates().ToArray();

        Assert.Equal(
            (PokeyRegister.Audc, (byte)0xA8),
            (updates[0].Register, updates[0].Value));
        Assert.Equal(
            (PokeyRegister.Audf, (byte)0x40),
            (updates[1].Register, updates[1].Value));
        Assert.All(updates.Take(2), update => Assert.Equal(0, update.ClockCycle));

        PokeyRegisterUpdate[] dividerUpdates =
            updates.Where(update => update.Register == PokeyRegister.Audf).ToArray();
        Assert.Equal(222, dividerUpdates.Length);
        int offset = 0;
        foreach (byte start in TempestAudioPrograms.BonusDividerRuns)
        {
            Assert.Equal(
                start,
                dividerUpdates[offset].Value);
            Assert.Equal(1, dividerUpdates[offset + start - 1].Value);
            offset += start;
        }
        Assert.Equal(222, offset);
        Assert.Equal(
            TempestAudioPrograms.BonusTerminationIrq,
            updates[^1].ClockCycle /
                TempestAudioPrograms.SequencerClockCycles);
        Assert.Equal(PokeyRegister.Audc, updates[^1].Register);
        Assert.Equal(0, updates[^1].Value);
    }

    [Fact]
    public void BonusAndPulsarProgramsProduceDeterministicBoundedPcm()
    {
        short[] bonus = TempestAudioPrograms.CreateBonusPcm16();
        short[] repeat = TempestAudioPrograms.CreateBonusPcm16();
        short[] pulsar = TempestAudioPrograms.CreatePulsarSafePcm(1200);

        Assert.Equal(BonusLifeAudioSynthesis.FrameCount, bonus.Length);
        Assert.Equal(bonus, repeat);
        Assert.Equal(
            Convert.ToHexString(SHA256.HashData(
                MemoryMarshalAsBytes(bonus))),
            Convert.ToHexString(SHA256.HashData(
                MemoryMarshalAsBytes(repeat))));
        Assert.Contains(bonus, sample => sample != 0);
        Assert.Contains(pulsar, sample => sample != 0);
        Assert.InRange(
            bonus.Max(sample => Math.Abs((int)sample)),
            1,
            short.MaxValue);
        Assert.InRange(
            pulsar.Max(sample => Math.Abs((int)sample)),
            1,
            short.MaxValue);
        Assert.InRange(
            BonusLifeAudioSynthesis.DurationMilliseconds,
            1190,
            1210);
        Assert.True(
            pulsar.Length * 1000.0 / PokeyAudioSynthesis.SampleRate >= 1300);
    }

    [Fact]
    public void BonusProgramPreservesAcceptedPcmBaseline()
    {
        short[] pcm = TempestAudioPrograms.CreateBonusPcm16();
        string hash =
            Convert.ToHexString(SHA256.HashData(MemoryMarshalAsBytes(pcm)));

        Assert.Equal(
            "8D4EB3BD4F9EB7639024BCAC763759F2F880AF32B611FA0BF1B2C302B9CB15E8",
            hash);
    }

    [Fact]
    public void PulsarProgramMatchesRomRegisterRunsTimingAndOrdering()
    {
        const long durationCycles = 10 * TempestAudioPrograms.SequencerClockCycles;
        PokeyRegisterUpdate[] updates =
            TempestAudioPrograms.CreatePulsarRegisterUpdates(
                durationCycles).ToArray();
        Assert.Equal(0, updates[0].ClockCycle);
        Assert.Equal(PokeyRegister.Audc, updates[0].Register);
        Assert.Equal(0xD8, updates[0].Value);
        Assert.Equal(PokeyRegister.Audf, updates[1].Register);
        Assert.Equal(TempestAudioPrograms.PulsarInitialAudf, updates[1].Value);

        PokeyRegisterUpdate[] volumeUpdates =
            updates.Where(update =>
                update.Register == PokeyRegister.Audc).ToArray();
        Assert.Equal(
            new byte[]
            {
                0xD8, 0xDA, 0xDC, 0xDE, 0xD0, 0xD2,
                0xD4, 0xD6, 0xD8, 0xDA, 0xDC
            },
            volumeUpdates.Select(update => update.Value).ToArray());
        Assert.Equal(
            Enumerable.Range(0, volumeUpdates.Length)
                .Select(index =>
                    index * TempestAudioPrograms.SequencerClockCycles),
            volumeUpdates.Select(update => update.ClockCycle));

        PokeyRegisterUpdate[] dividerUpdates =
            updates.Where(update =>
                update.Register == PokeyRegister.Audf).ToArray();
        Assert.Equal(
            new byte[] { 0xB0, 0xAF, 0xAE, 0xAD, 0xAC, 0xAB },
            dividerUpdates.Select(update => update.Value).ToArray());
        Assert.Equal(
            Enumerable.Range(0, dividerUpdates.Length)
                .Select(index =>
                    2L * index * TempestAudioPrograms.SequencerClockCycles),
            dividerUpdates.Select(update => update.ClockCycle));

        for (int irq = 0; irq < 10; irq += 2)
        {
            long expectedCycle = irq * TempestAudioPrograms.SequencerClockCycles;
            PokeyRegisterUpdate[] sameCycle =
                updates.Where(update => update.ClockCycle == expectedCycle).ToArray();
            Assert.Equal(
                [PokeyRegister.Audc, PokeyRegister.Audf],
                sameCycle.Select(update => update.Register));
        }

        Assert.All(volumeUpdates, update =>
            Assert.True((update.Value & 0x40) != 0));
        Assert.All(volumeUpdates, update =>
            Assert.Equal(0, update.Value & 0x20));

        short[] pcm = TempestAudioPrograms.CreatePulsarSafePcm(40);
        Assert.Equal(
            TempestAudioPrograms.GetPulsarProgramInfo(40).FrameCount,
            pcm.Length);
    }

    [Fact]
    public void PulsarProgramProducesDeterministicThirtyHertzVolumeEnvelope()
    {
        const long durationCycles = 48 * TempestAudioPrograms.SequencerClockCycles;
        PokeyRegisterUpdate[] updates =
            TempestAudioPrograms.CreatePulsarRegisterUpdates(
                durationCycles).ToArray();
        short[] pcm = PokeyAudioSynthesis.Render(updates, durationCycles);
        short[] repeat = PokeyAudioSynthesis.Render(updates, durationCycles);

        double expectedHz =
            TempestAudioPrograms.SequencerHz /
            TempestAudioPrograms.PulsarAudcSequence.Length;
        Assert.Equal(30.76171875, expectedHz, 8);
        Assert.Equal(pcm, repeat);
        Assert.InRange(pcm.Max(sample => Math.Abs((int)sample)), 1, short.MaxValue);

        double cycleCorrelation = CalculateEnvelopeCorrelation(
            pcm,
            RoundToFrames(1000.0 / expectedHz));
        double halfCycleCorrelation = CalculateEnvelopeCorrelation(
            pcm,
            RoundToFrames(500.0 / expectedHz));
        Assert.True(cycleCorrelation >= 0.75, cycleCorrelation.ToString());
        Assert.True(
            cycleCorrelation > halfCycleCorrelation + 0.25,
            $"cycle={cycleCorrelation}; half={halfCycleCorrelation}");

        int zeroTransitionFrame = RoundToFrames(
            4 * TempestAudioPrograms.SequencerClockCycles *
            1000.0 / PokeyAudioSynthesis.ClockHz);
        int minimum = pcm
            .Skip(zeroTransitionFrame - 2)
            .Take(5)
            .Min();
        Assert.True(minimum < -4_000, minimum.ToString());
    }

    [Fact]
    public void PulsarVolumeOnlyProgramSuppressesRejectedPolynomialNoise()
    {
        const long durationCycles = 48 * TempestAudioPrograms.SequencerClockCycles;
        IReadOnlyList<PokeyRegisterUpdate> romUpdates =
            TempestAudioPrograms.CreatePulsarRegisterUpdates(durationCycles);
        PokeyRegisterUpdate[] rejectedNoiseUpdates =
            romUpdates.Select(update =>
                update.Register == PokeyRegister.Audc
                    ? update with { Value = (byte)(update.Value & 0x0F) }
                    : update).ToArray();

        short[] romPcm =
            PokeyAudioSynthesis.Render(romUpdates, durationCycles);
        short[] rejectedPcm =
            PokeyAudioSynthesis.Render(rejectedNoiseUpdates, durationCycles);
        double romHighFrequencyEnergy =
            CalculateHighFrequencyRatio(romPcm);
        double rejectedHighFrequencyEnergy =
            CalculateHighFrequencyRatio(rejectedPcm);

        Assert.True(
            romHighFrequencyEnergy < rejectedHighFrequencyEnergy / 2,
            $"ROM={romHighFrequencyEnergy}; rejected={rejectedHighFrequencyEnergy}");
    }

    private static int CountPrescalerStepsUntilSquareToggle(
        PokeyAudioSynthesis synthesis)
    {
        bool initial = synthesis.SquareHigh;
        for (int step = 1; step <= 8; step++)
        {
            synthesis.AdvancePrescalerForTest();
            if (synthesis.SquareHigh != initial)
                return step;
        }
        throw new InvalidOperationException("The pure square did not toggle.");
    }

    private static byte[] MemoryMarshalAsBytes(short[] samples)
    {
        byte[] bytes = new byte[samples.Length * 2];
        Buffer.BlockCopy(samples, 0, bytes, 0, bytes.Length);
        return bytes;
    }

    private static int RoundToFrames(double milliseconds) =>
        (int)Math.Round(
            milliseconds * PokeyAudioSynthesis.SampleRate / 1000,
            MidpointRounding.AwayFromZero);

    private static double CalculateEnvelopeCorrelation(
        short[] pcm,
        int lagFrames)
    {
        const int blockFrames = PokeyAudioSynthesis.SampleRate / 1000;
        double[] envelope = Enumerable
            .Range(0, pcm.Length / blockFrames)
            .Skip(8)
            .Select(block => pcm
                .Skip(block * blockFrames)
                .Take(blockFrames)
                .Average(sample => Math.Abs((int)sample)))
            .ToArray();
        int lagBlocks = Math.Max(1, lagFrames / blockFrames);
        double mean = envelope.Average();
        double variance = envelope.Sum(value =>
            (value - mean) * (value - mean));
        if (variance == 0)
            return 0;
        double covariance = 0;
        for (int index = lagBlocks; index < envelope.Length; index++)
            covariance += (envelope[index] - mean) *
                (envelope[index - lagBlocks] - mean);
        return covariance / variance;
    }

    private static double CalculateHighFrequencyRatio(short[] pcm)
    {
        int start = RoundToFrames(10);
        int length = Math.Min(pcm.Length - start, RoundToFrames(180));
        if (length <= 0)
            return 0;

        double energy = 0;
        for (int hertz = 4_000;
             hertz <= 10_000;
             hertz += 200)
        {
            double angularStep =
                Math.Tau * hertz / PokeyAudioSynthesis.SampleRate;
            double real = 0;
            double imaginary = 0;
            for (int index = 0; index < length; index++)
            {
                double sample = pcm[start + index];
                double angle = angularStep * index;
                real += sample * Math.Cos(angle);
                imaginary += sample * Math.Sin(angle);
            }
            energy += real * real + imaginary * imaginary;
        }
        double totalEnergy = pcm
            .Skip(start)
            .Take(length)
            .Sum(sample => sample * (double)sample);
        return energy / totalEnergy;
    }
}
