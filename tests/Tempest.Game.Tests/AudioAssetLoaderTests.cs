using System.Reflection;
using Raylib_cs;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class AudioAssetLoaderTests
{
    [Fact]
    public void RuntimeContainsBothNormalPulsarAndLaneTickAssets()
    {
        Assert.True(TempestAudioPrograms.UseMamePulsarPlayback);
        Assert.Equal("MAME-Pulse.wav",
            TempestAudioPrograms.PulsarAudioFileName);
        Assert.True(File.Exists(RuntimeAsset(
            TempestAudioPrograms.PulsarAudioFileName)));
        Assert.True(File.Exists(RuntimeAsset("tick.wav")));
    }

    [Fact]
    public void RaylibAssetLoaderDecodesEmbeddedMp3WavAndOrdinaryPcmWav()
    {
        Wave pulsar = AudioAssetLoader.LoadWave(RuntimeAsset(
            TempestAudioPrograms.PulsarAudioFileName));
        try
        {
            Assert.True(Raylib.IsWaveValid(pulsar));
            Assert.Equal(44_100, (int)pulsar.SampleRate);
            Assert.Equal(2, (int)pulsar.Channels);
            Assert.Equal(16, (int)pulsar.SampleSize);
            Assert.Equal(9_979L, Convert.ToInt64(pulsar.FrameCount));
        }
        finally
        {
            if (Raylib.IsWaveValid(pulsar))
                Raylib.UnloadWave(pulsar);
        }

        Wave tick = AudioAssetLoader.LoadWave(RuntimeAsset("tick.wav"));
        try
        {
            Assert.True(Raylib.IsWaveValid(tick));
            Assert.Equal(22_050, (int)tick.SampleRate);
            Assert.Equal(1, (int)tick.Channels);
            Assert.Equal(16, (int)tick.SampleSize);
            Assert.Equal(389L, Convert.ToInt64(tick.FrameCount));
        }
        finally
        {
            if (Raylib.IsWaveValid(tick))
                Raylib.UnloadWave(tick);
        }
    }

    [Fact]
    public void NormalRaylibPlaybackUsesOneUnmodifiedPulsarVoiceAndBoundedTickVoices()
    {
        bool ownsAudioDevice = !Raylib.IsAudioDeviceReady();
        if (ownsAudioDevice)
            Raylib.InitAudioDevice();
        Assert.True(Raylib.IsAudioDeviceReady());

        AudioSystem? audio = null;
        try
        {
            audio = new AudioSystem();
            audio.ConfigurePulsarModulation(60);
            audio.ConfigurePulsarSoundDuration(100);
            audio.ConfigurePulsarSafePhase(600, 2.0f);
            audio.ConfigurePlaybackRate(AudioEvent.PulsarPulse, 2.0f);

            Dictionary<AudioEvent, Sound[]> sounds = GetPrivateField<
                Dictionary<AudioEvent, Sound[]>>(audio, "sounds");
            Assert.Single(sounds[AudioEvent.PulsarPulse]);
            Assert.Equal(4, sounds[AudioEvent.PlayerMove].Length);
            Assert.Null(audio.PulsarPreparationInfo);
            Assert.Null(audio.PulsarSynthesisInfo);

            audio.Play(AudioEvent.PulsarPulse);
            Sound pulsar = Assert.Single(sounds[AudioEvent.PulsarPulse]);
            Assert.True(Raylib.IsSoundPlaying(pulsar));

            DateTime deadline = DateTime.UtcNow.AddSeconds(3);
            while (Raylib.IsSoundPlaying(pulsar) &&
                   DateTime.UtcNow < deadline)
                Thread.Sleep(10);
            Assert.False(Raylib.IsSoundPlaying(pulsar));

            Thread.Sleep(50);
            Assert.False(Raylib.IsSoundPlaying(pulsar));

            for (int tick = 0; tick < 100; tick++)
                audio.Play(AudioEvent.PlayerMove);
            Assert.Equal(4, sounds[AudioEvent.PlayerMove].Length);
            Assert.All(sounds[AudioEvent.PlayerMove],
                voice => Assert.True(Raylib.IsSoundValid(voice)));

            audio.Play(AudioEvent.PulsarPulse);
            audio.Stop(AudioEvent.PulsarPulse);
            Assert.False(Raylib.IsSoundPlaying(pulsar));
        }
        finally
        {
            audio?.Dispose();
            if (ownsAudioDevice && Raylib.IsAudioDeviceReady())
                Raylib.CloseAudioDevice();
        }
    }

    [Fact]
    public void DisposedAudioSystemRejectsFurtherPlayback()
    {
        bool ownsAudioDevice = !Raylib.IsAudioDeviceReady();
        if (ownsAudioDevice)
            Raylib.InitAudioDevice();
        Assert.True(Raylib.IsAudioDeviceReady());

        AudioSystem audio = new();
        try
        {
            audio.Dispose();
            Assert.Throws<ObjectDisposedException>(
                () => audio.Play(AudioEvent.PlayerMove));
        }
        finally
        {
            audio.Dispose();
            if (ownsAudioDevice && Raylib.IsAudioDeviceReady())
                Raylib.CloseAudioDevice();
        }
    }

    private static string RuntimeAsset(string fileName) =>
        Path.Combine(AppContext.BaseDirectory, "sfx", fileName);

    private static T GetPrivateField<T>(object target, string fieldName)
        where T : class =>
        target.GetType().GetField(
            fieldName,
            BindingFlags.Instance | BindingFlags.NonPublic)?
            .GetValue(target) as T ??
        throw new InvalidOperationException(
            $"Private field '{fieldName}' was not found.");
}
