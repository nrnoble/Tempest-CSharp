using Raylib_cs;

namespace Tempest.Game.Systems;

internal static class AudioAssetLoader
{
    private const ushort Mp3WaveFormat = 0x0055;

    internal static Sound LoadSound(string path)
    {
        Wave wave = LoadWave(path);
        if (!Raylib.IsWaveValid(wave))
            throw new InvalidOperationException(
                $"Raylib could not decode sound asset: {path}");

        try
        {
            Sound sound = Raylib.LoadSoundFromWave(wave);
            if (!Raylib.IsSoundValid(sound))
                throw new InvalidOperationException(
                    $"Raylib could not load sound asset: {path}");
            return sound;
        }
        finally
        {
            Raylib.UnloadWave(wave);
        }
    }

    internal static Wave LoadWave(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException(
                $"Required sound asset was not found: {path}", path);

        byte[]? embeddedMp3 = TryReadEmbeddedMp3(path);
        return embeddedMp3 is null
            ? Raylib.LoadWave(path)
            : Raylib.LoadWaveFromMemory(".mp3", embeddedMp3);
    }

    private static byte[]? TryReadEmbeddedMp3(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        if (bytes.Length < 12 ||
            !bytes.AsSpan(0, 4).SequenceEqual("RIFF"u8) ||
            !bytes.AsSpan(8, 4).SequenceEqual("WAVE"u8))
            return null;

        bool isMp3 = false;
        byte[]? data = null;
        int offset = 12;
        while (offset + 8 <= bytes.Length)
        {
            int chunkLength = BitConverter.ToInt32(bytes, offset + 4);
            int payloadOffset = offset + 8;
            if (chunkLength < 0 ||
                payloadOffset > bytes.Length - chunkLength)
                throw new InvalidDataException(
                    $"The WAV container has an invalid chunk length: {path}");

            if (bytes.AsSpan(offset, 4).SequenceEqual("fmt "u8))
            {
                if (chunkLength < 2)
                    throw new InvalidDataException(
                        $"The WAV format chunk is incomplete: {path}");
                isMp3 = BitConverter.ToUInt16(bytes, payloadOffset) == Mp3WaveFormat;
            }
            else if (bytes.AsSpan(offset, 4).SequenceEqual("data"u8))
            {
                data = bytes.AsSpan(payloadOffset, chunkLength).ToArray();
            }

            offset = payloadOffset + chunkLength + (chunkLength & 1);
        }

        if (!isMp3)
            return null;
        if (data is null || data.Length == 0)
            throw new InvalidDataException(
                $"The MP3 WAV has no encoded audio data: {path}");
        return data;
    }
}
