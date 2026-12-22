namespace Tempest.Game.Systems;

internal readonly record struct PulsarAudioSynthesisInfo(
    double SafeDurationMilliseconds,
    double? RequestedSoundDurationMilliseconds,
    double MaximumAudibleDurationMilliseconds,
    double PreparedDurationMilliseconds,
    int FrameCount,
    double ModulationHz);

internal static class TempestAudioPrograms
{
    internal const string MamePulsarFileName = "MAME-Pulse.wav";
    internal static bool UseRomInformedAudioCandidate => true;
    internal static bool UseMamePulsarPlayback => true;
    internal static string PulsarAudioFileName =>
        UseMamePulsarPlayback ? MamePulsarFileName : "pulse.wav";
    internal const double SequencerHz = 246.09375;
    internal const long SequencerClockCycles = 6_144;
    internal const int BonusTerminationIrq = 295;
    internal const double PulsarPlaybackGuardMilliseconds = 100;
    internal const byte PulsarInitialAudf = 0xB0;
    internal const double MinimumPulsarModulationHz = 1;
    internal const double MaximumPulsarModulationHz = 120;
    internal const double MinimumPulsarSoundDurationMilliseconds = 100;
    internal const double MaximumPulsarSoundDurationMilliseconds = 2_000;
    internal static double DefaultPulsarModulationHz =>
        SequencerHz / PulsarAudcSequence.Length;

    internal static readonly byte[] BonusDividerRuns = [0x40, 0x30, 0x20, 0x18, 0x14, 0x12, 0x10];
    internal static readonly byte[] PulsarAudcSequence =
        [0xD8, 0xDA, 0xDC, 0xDE, 0xD0, 0xD2, 0xD4, 0xD6];

    internal static IReadOnlyList<PokeyRegisterUpdate> CreateBonusRegisterUpdates()
    {
        // ROM sound block 4 writes the control register first, then drives AUDF4
        // through seven divider descents before zeroing AUDC4 at IRQ 295.
        List<PokeyRegisterUpdate> updates =
        [
            new(0, PokeyRegister.Audc, 0xA8),
            new(0, PokeyRegister.Audf, 0x40)
        ];
        int irq = 1;
        for (int runIndex = 0; runIndex < BonusDividerRuns.Length; runIndex++)
        {
            byte startDivider = BonusDividerRuns[runIndex];
            if (runIndex > 0)
            {
                updates.Add(new(
                    irq++ * SequencerClockCycles,
                    PokeyRegister.Audf,
                    startDivider));
            }
            for (int offset = 1; offset < startDivider; offset++)
            {
                updates.Add(new(
                    irq++ * SequencerClockCycles,
                    PokeyRegister.Audf,
                    (byte)(startDivider - offset)));
            }
        }

        updates.Add(new(
            BonusTerminationIrq * SequencerClockCycles,
            PokeyRegister.Audc,
            0));
        return updates;
    }

    internal static short[] CreateBonusPcm16() =>
        PokeyAudioSynthesis.Render(
            CreateBonusRegisterUpdates(),
            BonusTerminationIrq * SequencerClockCycles);

    internal static PulsarAudioSynthesisInfo GetPulsarProgramInfo(
        double effectiveSafeDurationMilliseconds) =>
        GetPulsarProgramInfo(
            effectiveSafeDurationMilliseconds,
            DefaultPulsarModulationHz);

    internal static PulsarAudioSynthesisInfo GetPulsarProgramInfo(
        double effectiveSafeDurationMilliseconds,
        double modulationHz)
        => GetPulsarProgramInfo(
            effectiveSafeDurationMilliseconds,
            modulationHz,
            requestedSoundDurationMilliseconds: null,
            playbackRate: 1.0f);

    internal static PulsarAudioSynthesisInfo GetPulsarProgramInfo(
        double effectiveSafeDurationMilliseconds,
        double modulationHz,
        double? requestedSoundDurationMilliseconds,
        float playbackRate)
    {
        short[] pcm = CreatePulsarSafePcm(
            effectiveSafeDurationMilliseconds,
            modulationHz,
            requestedSoundDurationMilliseconds,
            playbackRate);
        return new(
            effectiveSafeDurationMilliseconds,
            requestedSoundDurationMilliseconds,
            ResolvePulsarMaximumAudibleDuration(
                effectiveSafeDurationMilliseconds,
                requestedSoundDurationMilliseconds),
            pcm.Length * 1000.0 / PokeyAudioSynthesis.SampleRate,
            pcm.Length,
            modulationHz);
    }

    internal static short[] CreatePulsarSafePcm(
        double effectiveSafeDurationMilliseconds) =>
        CreatePulsarSafePcm(
            effectiveSafeDurationMilliseconds,
            DefaultPulsarModulationHz);

    internal static short[] CreatePulsarSafePcm(
        double effectiveSafeDurationMilliseconds,
        double modulationHz)
        => CreatePulsarSafePcm(
            effectiveSafeDurationMilliseconds,
            modulationHz,
            requestedSoundDurationMilliseconds: null,
            playbackRate: 1.0f);

    internal static short[] CreatePulsarSafePcm(
        double effectiveSafeDurationMilliseconds,
        double modulationHz,
        double? requestedSoundDurationMilliseconds,
        float playbackRate)
    {
        if (!double.IsFinite(effectiveSafeDurationMilliseconds) ||
            effectiveSafeDurationMilliseconds <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(effectiveSafeDurationMilliseconds),
                "The effective Pulsar safe duration must be finite and positive.");
        if (!IsValidPulsarModulation(modulationHz))
            throw new ArgumentOutOfRangeException(
                nameof(modulationHz),
                $"Pulsar modulation must be finite and from {MinimumPulsarModulationHz} through {MaximumPulsarModulationHz} Hz.");
        if (requestedSoundDurationMilliseconds is double requested &&
            !IsValidPulsarSoundDuration(requested))
            throw new ArgumentOutOfRangeException(
                nameof(requestedSoundDurationMilliseconds),
                $"Pulsar sound duration must be finite and from {MinimumPulsarSoundDurationMilliseconds} through {MaximumPulsarSoundDurationMilliseconds} ms.");
        if (!float.IsFinite(playbackRate) || playbackRate <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(playbackRate),
                "Pulsar playback rate must be finite and positive.");

        double preparedDurationMilliseconds =
            requestedSoundDurationMilliseconds is null
                ? effectiveSafeDurationMilliseconds + PulsarPlaybackGuardMilliseconds
                : ResolvePulsarMaximumAudibleDuration(
                    effectiveSafeDurationMilliseconds,
                    requestedSoundDurationMilliseconds) * playbackRate;
        long durationCycles = checked((long)Math.Ceiling(
            preparedDurationMilliseconds * PokeyAudioSynthesis.ClockHz / 1000));
        return PokeyAudioSynthesis.Render(
            CreatePulsarRegisterUpdates(durationCycles, modulationHz),
            durationCycles);
    }

    internal static IReadOnlyList<PokeyRegisterUpdate>
        CreatePulsarRegisterUpdates(long durationCycles) =>
        CreatePulsarRegisterUpdates(
            durationCycles,
            DefaultPulsarModulationHz);

    internal static IReadOnlyList<PokeyRegisterUpdate>
        CreatePulsarRegisterUpdates(long durationCycles, double modulationHz)
    {
        if (durationCycles <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(durationCycles),
                "Pulsar POKEY duration must be positive.");
        if (!IsValidPulsarModulation(modulationHz))
            throw new ArgumentOutOfRangeException(
                nameof(modulationHz),
                $"Pulsar modulation must be finite and from {MinimumPulsarModulationHz} through {MaximumPulsarModulationHz} Hz.");

        double stepHz = modulationHz * PulsarAudcSequence.Length;
        int stepCount = checked((int)Math.Floor(
            durationCycles * stepHz / PokeyAudioSynthesis.ClockHz) + 1);
        List<PokeyRegisterUpdate> updates = [];
        for (int step = 0; step < stepCount; step++)
        {
            long clockCycle = checked((long)Math.Round(
                step * PokeyAudioSynthesis.ClockHz / stepHz,
                MidpointRounding.AwayFromZero));
            updates.Add(new(
                clockCycle,
                PokeyRegister.Audc,
                PulsarAudcSequence[step % PulsarAudcSequence.Length]));

            // Preserve the ROM register ordering even though AUDF remains inaudible
            // while the amplitude program uses VOLUME_ONLY.
            if (step % 2 == 0)
                updates.Add(new(
                    clockCycle,
                    PokeyRegister.Audf,
                    (byte)(PulsarInitialAudf - step / 2)));
        }
        return updates;
    }

    internal static bool IsValidPulsarModulation(double modulationHz) =>
        double.IsFinite(modulationHz) &&
        modulationHz >= MinimumPulsarModulationHz &&
        modulationHz <= MaximumPulsarModulationHz;

    internal static bool IsValidPulsarSoundDuration(double durationMilliseconds) =>
        double.IsFinite(durationMilliseconds) &&
        durationMilliseconds >= MinimumPulsarSoundDurationMilliseconds &&
        durationMilliseconds <= MaximumPulsarSoundDurationMilliseconds;

    internal static double ResolvePulsarMaximumAudibleDuration(
        double effectiveSafeDurationMilliseconds,
        double? requestedSoundDurationMilliseconds) =>
        requestedSoundDurationMilliseconds is double requested
            ? Math.Min(effectiveSafeDurationMilliseconds, requested)
            : effectiveSafeDurationMilliseconds;

    internal static byte[] CreatePcm16Wav(short[] pcm) =>
        PulsarAudioPreparation.CreatePcm16Wav(pcm);
}
