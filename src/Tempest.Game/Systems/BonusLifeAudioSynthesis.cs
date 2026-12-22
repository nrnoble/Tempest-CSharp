using System.Text;

namespace Tempest.Game.Systems;

public static class BonusLifeAudioSynthesis
{
    public const int SampleRate = PokeyAudioSynthesis.SampleRate;
    public static int FrameCount =>
        TempestAudioPrograms.UseRomInformedAudioCandidate
            ? (int)Math.Ceiling(
                TempestAudioPrograms.BonusTerminationIrq *
                TempestAudioPrograms.SequencerClockCycles *
                (double)SampleRate /
                PokeyAudioSynthesis.ClockHz)
            : LegacyFrameCount;
    public static double DurationMilliseconds =>
        FrameCount * 1000.0 / SampleRate;
    private const double LegacyPeakAmplitude = 0.112;

    private const int LegacyFrameCount = 20_496;
    private static readonly (int EndFrame, double StartHz, double EndHz)[] LegacyContour =
    [
        (5292, 441, 2200),
        (9702, 565, 2205),
        (12348, 760, 3150),
        (15435, 1300, 2450),
        (17199, 760, 2450),
        (LegacyFrameCount, 1838, 2450)
    ];

    public static short[] CreatePcm16() =>
        TempestAudioPrograms.UseRomInformedAudioCandidate
            ? TempestAudioPrograms.CreateBonusPcm16()
            : CreateLegacyPcm16();

    public static short[] CreateLegacyPcm16()
    {
        short[] pcm = new short[LegacyFrameCount];
        double phase = 0;
        int frameStart = 0;
        foreach ((int endFrame, double startHz, double endHz) in LegacyContour)
        {
            int segmentFrames = endFrame - frameStart;
            for (int frame = frameStart; frame < endFrame; frame++)
            {
                double progress = (frame - frameStart + 1.0) / segmentFrames;
                double frequency = startHz + (endHz - startHz) * progress;
                phase += Math.Tau * frequency / SampleRate;

                // A pulse-like fundamental plus a restrained third harmonic approximates
                // the supplied arcade-style chirp without its source WAV at runtime.
                double oscillator =
                    Math.Sign(Math.Sin(phase)) * 0.68 +
                    Math.Sin(phase * 3) * 0.20;
                double edge = Math.Min(
                    1,
                    Math.Min((frame - frameStart + 1) / 88.0,
                        (endFrame - frame) / 154.0));
                double rhythm = 0.90 + 0.10 * Math.Sin(progress * Math.PI);
                pcm[frame] = (short)Math.Round(
                    short.MaxValue * LegacyPeakAmplitude * oscillator * edge * rhythm,
                    MidpointRounding.AwayFromZero);
            }
            frameStart = endFrame;
        }
        return pcm;
    }

    public static byte[] CreateWav()
    {
        short[] pcm = CreatePcm16();
        const int headerSize = 44;
        byte[] wav = new byte[headerSize + pcm.Length * 2];
        Buffer.BlockCopy(Encoding.ASCII.GetBytes("RIFF"), 0, wav, 0, 4);
        BitConverter.TryWriteBytes(wav.AsSpan(4, 4), wav.Length - 8);
        Buffer.BlockCopy(Encoding.ASCII.GetBytes("WAVEfmt "), 0, wav, 8, 8);
        BitConverter.TryWriteBytes(wav.AsSpan(16, 4), 16);
        BitConverter.TryWriteBytes(wav.AsSpan(20, 2), (short)1);
        BitConverter.TryWriteBytes(wav.AsSpan(22, 2), (short)1);
        BitConverter.TryWriteBytes(wav.AsSpan(24, 4), SampleRate);
        BitConverter.TryWriteBytes(wav.AsSpan(28, 4), SampleRate * 2);
        BitConverter.TryWriteBytes(wav.AsSpan(32, 2), (short)2);
        BitConverter.TryWriteBytes(wav.AsSpan(34, 2), (short)16);
        Buffer.BlockCopy(Encoding.ASCII.GetBytes("data"), 0, wav, 36, 4);
        BitConverter.TryWriteBytes(wav.AsSpan(40, 4), pcm.Length * 2);
        for (int index = 0; index < pcm.Length; index++)
            BitConverter.TryWriteBytes(
                wav.AsSpan(headerSize + index * 2, 2),
                pcm[index]);
        return wav;
    }
}
