namespace Tempest.Game.Systems;

internal readonly record struct PokeyRegisterUpdate(
    long ClockCycle,
    PokeyRegister Register,
    byte Value);

internal enum PokeyRegister
{
    Audf,
    Audc
}

internal sealed class PokeyAudioSynthesis
{
    internal const double ClockHz = 1_512_000;
    internal const int NormalPrescalerClocks = 28;
    internal const int SampleRate = 22_050;
    internal const int Polynomial5InitialState = 0b1_1111;
    internal const int Polynomial17InitialState = 0x1_FFFF;

    private int prescalerClock = NormalPrescalerClocks;
    private int frequencyCounter;
    private int polynomial5 = Polynomial5InitialState;
    private int polynomial17 = Polynomial17InitialState;
    private bool squareHigh = true;
    private byte audf;
    private byte audc;
    private bool poly5Output = true;
    private bool poly17Output = true;

    internal byte Audf => audf;
    internal byte Audc => audc;
    internal bool PureTone => (audc & 0x20) != 0;
    internal bool VolumeOnly => (audc & 0x40) != 0;
    internal bool NotPoly5 => (audc & 0x80) != 0;
    internal int Volume => audc & 0x0F;

    internal void Write(PokeyRegister register, byte value)
    {
        switch (register)
        {
            case PokeyRegister.Audf:
                audf = value;
                break;
            case PokeyRegister.Audc:
                audc = value;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(register));
        }
    }

    internal void AdvanceChipClocks(int clocks, ref double outputSum)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(clocks);
        for (int clock = 0; clock < clocks; clock++)
        {
            outputSum += Output;
            // Polynomial counters run at the chip clock; AUDF changes only on
            // the normal 28-clock channel divider cadence.
            AdvancePolynomials();
            if (--prescalerClock > 0)
                continue;

            prescalerClock = NormalPrescalerClocks;
            if (frequencyCounter == 0)
            {
                frequencyCounter = audf;
                squareHigh = !squareHigh;
                continue;
            }
            frequencyCounter--;
        }
    }

    internal double Output
    {
        get
        {
            if (Volume == 0)
                return 0;

            bool polarity = VolumeOnly ||
                (PureTone
                    ? squareHigh
                    : poly17Output && (NotPoly5 || poly5Output));
            double amplitude = Volume / 15.0;
            return polarity ? amplitude : -amplitude;
        }
    }

    internal void AdvancePrescalerForTest()
    {
        if (frequencyCounter == 0)
        {
            frequencyCounter = audf;
            squareHigh = !squareHigh;
            return;
        }
        frequencyCounter--;
    }

    internal int Polynomial5State => polynomial5;
    internal int Polynomial17State => polynomial17;
    internal bool Polynomial5Output => poly5Output;
    internal bool Polynomial17Output => poly17Output;
    internal int RemainingFrequencyCounter => frequencyCounter;
    internal bool SquareHigh => squareHigh;

    private void AdvancePolynomials()
    {
        polynomial5 = AdvancePolynomial5(polynomial5);
        polynomial17 = AdvancePolynomial17(polynomial17);
        poly5Output = (polynomial5 & 1) != 0;
        poly17Output = (polynomial17 & 1) != 0;
    }

    internal static int AdvancePolynomial5(int state)
    {
        int feedback = ((state >> 4) ^ (state >> 2)) & 1;
        return ((state << 1) & 0x1F) | feedback;
    }

    internal static int AdvancePolynomial17(int state)
    {
        int feedback = ((state >> 16) ^ (state >> 11)) & 1;
        return ((state << 1) & 0x1_FFFF) | feedback;
    }

    internal static short[] Render(
        IReadOnlyList<PokeyRegisterUpdate> updates,
        long durationClockCycles,
        double peakGain = 0.20)
    {
        ArgumentNullException.ThrowIfNull(updates);
        if (durationClockCycles <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(durationClockCycles), "POKEY render duration must be positive.");
        if (!double.IsFinite(peakGain) || peakGain <= 0 || peakGain > 1)
            throw new ArgumentOutOfRangeException(
                nameof(peakGain), "POKEY output gain must be finite and in (0, 1].");

        PokeyAudioSynthesis synthesis = new();
        int frameCount = checked((int)Math.Ceiling(
            durationClockCycles * (double)SampleRate / ClockHz));
        double[] samples = new double[frameCount];
        long currentClock = 0;
        int updateIndex = 0;

        for (int index = 0; index < updates.Count; index++)
        {
            if (updates[index].ClockCycle < 0 ||
                updates[index].ClockCycle > durationClockCycles)
                throw new ArgumentOutOfRangeException(
                    nameof(updates),
                    "POKEY register updates must fall within the rendered duration.");
            if (index > 0 &&
                updates[index].ClockCycle < updates[index - 1].ClockCycle)
                throw new ArgumentException(
                    "POKEY register updates must be in ascending clock order.",
                    nameof(updates));
        }

        for (int frame = 0; frame < frameCount; frame++)
        {
            long sampleEndClock = Math.Min(
                durationClockCycles,
                (long)Math.Floor((frame + 1L) * ClockHz / SampleRate));
            if (sampleEndClock <= currentClock)
                continue;

            double outputSum = 0;
            while (updateIndex < updates.Count &&
                   updates[updateIndex].ClockCycle < sampleEndClock)
            {
                PokeyRegisterUpdate update = updates[updateIndex++];
                int clocks = checked((int)(update.ClockCycle - currentClock));
                synthesis.AdvanceChipClocks(clocks, ref outputSum);
                currentClock = update.ClockCycle;
                synthesis.Write(update.Register, update.Value);
            }

            int remainingClocks = checked((int)(sampleEndClock - currentClock));
            synthesis.AdvanceChipClocks(remainingClocks, ref outputSum);
            currentClock = sampleEndClock;
            samples[frame] = outputSum / (sampleEndClock -
                (long)Math.Floor(frame * ClockHz / SampleRate));
        }

        RemoveDcAndConvertToPcm16(samples, peakGain);
        short[] pcm = new short[samples.Length];
        for (int index = 0; index < pcm.Length; index++)
        {
            pcm[index] = (short)Math.Round(
                samples[index] * short.MaxValue,
                MidpointRounding.AwayFromZero);
        }
        return pcm;
    }

    private static void RemoveDcAndConvertToPcm16(
        double[] samples,
        double peakGain)
    {
        // A small high-pass removes POKEY's unipolar/DC component while the
        // brief edge envelope prevents avoidable buffer-boundary clicks.
        const double highPassHertz = 20;
        double pole = Math.Exp(-Math.Tau * highPassHertz / SampleRate);
        double previousInput = 0;
        double previousOutput = 0;
        int attackFrames = Math.Max(1, SampleRate / 500);
        int releaseFrames = Math.Max(1, SampleRate / 250);

        for (int index = 0; index < samples.Length; index++)
        {
            double input = samples[index];
            double output = input - previousInput + pole * previousOutput;
            previousInput = input;
            previousOutput = output;

            double edge = Math.Min(
                1,
                Math.Min(
                    (index + 1.0) / attackFrames,
                    (samples.Length - index) / (double)releaseFrames));
            samples[index] = Math.Clamp(output * peakGain * edge, -1, 1);
        }
    }
}
