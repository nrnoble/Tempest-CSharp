using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using SoundTouch;

namespace Tempest.Game.Systems;

public enum PulsarPreparationMode
{
    OriginalBaseline,
    SoundTouchPrepared
}

public readonly record struct PulsarAudioPreparationInfo(
    PulsarPreparationMode Mode,
    double SourceDurationMilliseconds,
    double PreparedDurationMilliseconds,
    int SourceFrameCount,
    int PreparedFrameCount);

public static class PulsarAudioPreparation
{
    public const int SourceSampleRate = 22050;
    public const int SourceFrameCount = 5880;
    public const double SourceDurationMilliseconds =
        SourceFrameCount * 1000.0 / SourceSampleRate;
    public const double BaselineToleranceMilliseconds = 0.01;
    public const double MaximumPreparedTailDifferenceMilliseconds = 2.0;
    private const string SourceSha256 =
        "7E9474741C68B457C76264B0360F9AFBD39D5A7DD35B0A7EF290D8A294AF1D16";

    public sealed record PreparedPulsarPcm(
        PulsarAudioPreparationInfo Info,
        short[] Pcm);

    public static PreparedPulsarPcm Prepare(
        string sourcePath,
        double effectiveTargetMilliseconds)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourcePath);
        if (!double.IsFinite(effectiveTargetMilliseconds) ||
            effectiveTargetMilliseconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(effectiveTargetMilliseconds),
                "The effective Pulsar hazard duration must be finite and positive.");

        byte[] fileBytes = File.ReadAllBytes(sourcePath);
        string sha256 = Convert.ToHexString(SHA256.HashData(fileBytes));
        if (!sha256.Equals(SourceSha256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                $"The authoritative Pulsar source SHA-256 mismatch: {sha256}");

        short[] sourcePcm = ReadPcm16(fileBytes, out int channels, out int sampleRate);
        if (channels != 1 || sampleRate != SourceSampleRate ||
            sourcePcm.Length != SourceFrameCount)
            throw new InvalidDataException(
                "The authoritative Pulsar source must be mono, 22050 Hz PCM16, 5880 frames.");

        if (Math.Abs(effectiveTargetMilliseconds - SourceDurationMilliseconds) <=
            BaselineToleranceMilliseconds)
        {
            return new PreparedPulsarPcm(
                new PulsarAudioPreparationInfo(
                    PulsarPreparationMode.OriginalBaseline,
                    SourceDurationMilliseconds,
                    SourceDurationMilliseconds,
                    sourcePcm.Length,
                    sourcePcm.Length),
                sourcePcm);
        }

        int targetFrameCount = (int)Math.Round(
            effectiveTargetMilliseconds * SourceSampleRate / 1000.0,
            MidpointRounding.AwayFromZero);
        if (targetFrameCount < 1)
            throw new ArgumentOutOfRangeException(nameof(effectiveTargetMilliseconds),
                "The effective Pulsar hazard duration resolves to no PCM frames.");

        float[] floatInput = new float[sourcePcm.Length];
        for (int index = 0; index < sourcePcm.Length; index++)
            floatInput[index] = sourcePcm[index] / 32768.0f;

        var processor = new SoundTouchProcessor
        {
            Channels = 1,
            SampleRate = SourceSampleRate,
            Rate = 1.0,
            Pitch = 1.0,
            Tempo = sourcePcm.Length / (double)targetFrameCount
        };

        processor.PutSamples(floatInput.AsSpan(), floatInput.Length);
        processor.Flush();

        var prepared = new List<short>(targetFrameCount);
        float[] receive = new float[4096];
        while (true)
        {
            int received = processor.ReceiveSamples(receive.AsSpan(), receive.Length);
            if (received == 0)
                break;
            for (int index = 0; index < received; index++)
            {
                float value = Math.Clamp(receive[index], -1.0f, 1.0f);
                prepared.Add((short)Math.Round(
                    value * short.MaxValue,
                    MidpointRounding.AwayFromZero));
            }
        }

        double preparedDurationMilliseconds =
            prepared.Count * 1000.0 / SourceSampleRate;
        double tailDifferenceMilliseconds =
            Math.Abs(preparedDurationMilliseconds - effectiveTargetMilliseconds);
        if (tailDifferenceMilliseconds > MaximumPreparedTailDifferenceMilliseconds)
        {
            throw new InvalidOperationException(
                $"SoundTouch preparation mismatch: target " +
                $"{effectiveTargetMilliseconds.ToString("0.000", CultureInfo.InvariantCulture)} ms, " +
                $"prepared {preparedDurationMilliseconds.ToString("0.000", CultureInfo.InvariantCulture)} ms " +
                $"(difference {tailDifferenceMilliseconds.ToString("0.000", CultureInfo.InvariantCulture)} ms).");
        }

        return new PreparedPulsarPcm(
            new PulsarAudioPreparationInfo(
                PulsarPreparationMode.SoundTouchPrepared,
                SourceDurationMilliseconds,
                preparedDurationMilliseconds,
                sourcePcm.Length,
                prepared.Count),
            prepared.ToArray());
    }

    public static byte[] CreatePcm16Wav(short[] pcm)
    {
        ArgumentNullException.ThrowIfNull(pcm);
        const int headerSize = 44;
        byte[] wav = new byte[headerSize + pcm.Length * 2];
        Buffer.BlockCopy(Encoding.ASCII.GetBytes("RIFF"), 0, wav, 0, 4);
        BitConverter.TryWriteBytes(wav.AsSpan(4, 4), wav.Length - 8);
        Buffer.BlockCopy(Encoding.ASCII.GetBytes("WAVEfmt "), 0, wav, 8, 8);
        BitConverter.TryWriteBytes(wav.AsSpan(16, 4), 16);
        BitConverter.TryWriteBytes(wav.AsSpan(20, 2), (short)1);
        BitConverter.TryWriteBytes(wav.AsSpan(22, 2), (short)1);
        BitConverter.TryWriteBytes(wav.AsSpan(24, 4), SourceSampleRate);
        BitConverter.TryWriteBytes(wav.AsSpan(28, 4), SourceSampleRate * 2);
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

    private static short[] ReadPcm16(
        byte[] bytes,
        out int channels,
        out int sampleRate)
    {
        if (bytes.Length < 44 ||
            Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF" ||
            Encoding.ASCII.GetString(bytes, 8, 4) != "WAVE")
            throw new InvalidDataException("The Pulsar source is not a RIFF/WAVE file.");

        channels = BitConverter.ToUInt16(bytes, 22);
        sampleRate = (int)BitConverter.ToUInt32(bytes, 24);
        int bitsPerSample = BitConverter.ToUInt16(bytes, 34);
        if (channels != 1 || sampleRate != SourceSampleRate || bitsPerSample != 16)
            throw new InvalidDataException(
                "The Pulsar source must use mono 22050 Hz signed PCM16.");

        int dataOffset = -1;
        int dataLength = 0;
        int offset = 12;
        while (offset + 8 <= bytes.Length)
        {
            string id = Encoding.ASCII.GetString(bytes, offset, 4);
            int length = BitConverter.ToInt32(bytes, offset + 4);
            int payload = offset + 8;
            if (id == "data")
            {
                dataOffset = payload;
                dataLength = length;
                break;
            }
            offset = payload + length;
        }

        if (dataOffset < 0 || dataLength < 2 ||
            dataOffset + dataLength > bytes.Length ||
            dataLength % 2 != 0)
            throw new InvalidDataException(
                "The Pulsar source does not contain a valid PCM16 data chunk.");

        short[] pcm = new short[dataLength / 2];
        Buffer.BlockCopy(bytes, dataOffset, pcm, 0, dataLength);
        return pcm;
    }
}
