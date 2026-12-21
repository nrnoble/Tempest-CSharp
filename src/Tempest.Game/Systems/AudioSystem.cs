using Raylib_cs;

namespace Tempest.Game.Systems;

public sealed class AudioSystem : IAudioEvents, IDisposable
{
    private const int VoicesPerSound = 4;
    private static readonly (AudioEvent Event, string FileName)[] Assets =
    [
        (AudioEvent.PlayerMove, "tick.wav"),
        (AudioEvent.PlayerShot, "shot.wav"),
        (AudioEvent.EnemyBullet, "bullet.wav"),
        (AudioEvent.SpikeHit, "spikeshot.wav"),
        (AudioEvent.PulsarPulse, "pulse.wav"),
        (AudioEvent.ZapResolution, "zap.wav"),
        (AudioEvent.PlayerKilledByBullet, "killedbybullet.wav"),
        (AudioEvent.PlayerKilledByEnemy, "killedbyflipper.wav"),
        (AudioEvent.EnemyDestroyed, "flippershot.wav"),
        (AudioEvent.ZoomIn, "zoomin.wav"),
        (AudioEvent.ZoomOut, "zoomout.wav")
    ];

    private readonly Dictionary<AudioEvent, Sound[]> sounds = [];
    private double? cachedPulsarTargetMilliseconds;
    private PulsarAudioPreparationInfo? pulsarPreparationInfo;
    private Sound[]? originalPulsarVoices;
    private Sound[]? preparedPulsarVoices;
    private bool disposed;

    public PulsarAudioPreparationInfo? PulsarPreparationInfo => pulsarPreparationInfo;

    public AudioSystem()
    {
        if (!Raylib.IsAudioDeviceReady())
            throw new InvalidOperationException("The Raylib audio device must be initialized before loading sounds.");

        try
        {
            foreach ((AudioEvent audioEvent, string fileName) in Assets)
                Load(audioEvent, fileName);
            LoadSynthesized(
                AudioEvent.BonusLife,
                BonusLifeAudioSynthesis.CreateWav());
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    public void Play(AudioEvent audioEvent)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        Sound[] voices = sounds[audioEvent];
        if (audioEvent == AudioEvent.PlayerShot)
        {
            Sound voice = voices[0];
            if (Raylib.IsSoundPlaying(voice))
                Raylib.StopSound(voice);

            Raylib.PlaySound(voice);
            return;
        }

        foreach (Sound voice in voices)
        {
            if (Raylib.IsSoundPlaying(voice))
                continue;

            Raylib.PlaySound(voice);
            return;
        }
    }

    public void StopAllSounds()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        foreach (Sound[] voices in sounds.Values)
        {
            foreach (Sound voice in voices)
            {
                if (Raylib.IsSoundValid(voice) && Raylib.IsSoundPlaying(voice))
                    Raylib.StopSound(voice);
            }
        }
    }

    public void ConfigurePlaybackRate(AudioEvent audioEvent, float rate)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!float.IsFinite(rate) || rate <= 0)
            throw new ArgumentOutOfRangeException(nameof(rate),
                "Audio playback rate must be finite and positive.");
        if (!sounds.TryGetValue(audioEvent, out Sound[]? voices))
            throw new ArgumentException("The audio event has no loaded playback voices.",
                nameof(audioEvent));

        foreach (Sound voice in voices)
            Raylib.SetSoundPitch(voice, rate);
    }

    public void ConfigurePulsarPulse(
        double effectiveHazardDurationMilliseconds,
        float playbackRate)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!double.IsFinite(effectiveHazardDurationMilliseconds) ||
            effectiveHazardDurationMilliseconds <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(effectiveHazardDurationMilliseconds),
                "The effective Pulsar hazard duration must be finite and positive.");
        if (!float.IsFinite(playbackRate) || playbackRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(playbackRate),
                "The Pulsar playback rate must be finite and positive.");

        if (cachedPulsarTargetMilliseconds is double cached &&
            Math.Abs(cached - effectiveHazardDurationMilliseconds) <= 0.000001 &&
            pulsarPreparationInfo is not null)
        {
            ConfigurePlaybackRate(AudioEvent.PulsarPulse, playbackRate);
            return;
        }

        string sourcePath = Path.Combine(
            AppContext.BaseDirectory, "sfx", "pulse.wav");
        PulsarAudioPreparation.PreparedPulsarPcm prepared =
            PulsarAudioPreparation.Prepare(sourcePath, effectiveHazardDurationMilliseconds);

        if (prepared.Info.Mode == PulsarPreparationMode.OriginalBaseline)
        {
            if (preparedPulsarVoices is not null)
            {
                UnloadVoices(preparedPulsarVoices);
                preparedPulsarVoices = null;
            }
            if (originalPulsarVoices is not null)
                sounds[AudioEvent.PulsarPulse] = originalPulsarVoices;
            ConfigurePlaybackRate(AudioEvent.PulsarPulse, playbackRate);
        }
        else
        {
            ReplacePulsarVoices(prepared.Pcm);
            ConfigurePlaybackRate(AudioEvent.PulsarPulse, playbackRate);
        }

        cachedPulsarTargetMilliseconds = effectiveHazardDurationMilliseconds;
        pulsarPreparationInfo = prepared.Info;
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        List<Sound[]> ownedVoiceSets = [];
        if (originalPulsarVoices is not null)
            ownedVoiceSets.Add(originalPulsarVoices);
        if (preparedPulsarVoices is not null)
            ownedVoiceSets.Add(preparedPulsarVoices);
        foreach (Sound[] voices in ownedVoiceSets)
        {
            for (int index = voices.Length - 1; index >= 0; index--)
            {
                if (!Raylib.IsSoundValid(voices[index]))
                    continue;

                if (index == 0)
                    Raylib.UnloadSound(voices[index]);
                else
                    Raylib.UnloadSoundAlias(voices[index]);
            }
        }
        foreach ((AudioEvent audioEvent, Sound[] voices) in
            sounds.Where(pair => pair.Key != AudioEvent.PulsarPulse))
        {
            for (int index = voices.Length - 1; index >= 0; index--)
            {
                if (!Raylib.IsSoundValid(voices[index]))
                    continue;
                if (index == 0)
                    Raylib.UnloadSound(voices[index]);
                else
                    Raylib.UnloadSoundAlias(voices[index]);
            }
        }

        sounds.Clear();
        originalPulsarVoices = null;
        preparedPulsarVoices = null;
    }

    private void ReplacePulsarVoices(short[] pcm)
    {
        if (preparedPulsarVoices is not null)
        {
            UnloadVoices(preparedPulsarVoices);
            preparedPulsarVoices = null;
        }

        byte[] wav = PulsarAudioPreparation.CreatePcm16Wav(pcm);
        Wave wave = Raylib.LoadWaveFromMemory(".wav", wav);
        if (!Raylib.IsWaveValid(wave))
            throw new InvalidOperationException(
                "Raylib could not create the prepared Pulsar PCM wave.");

        Sound preparedSound;
        try
        {
            preparedSound = Raylib.LoadSoundFromWave(wave);
            if (!Raylib.IsSoundValid(preparedSound))
                throw new InvalidOperationException(
                    "Raylib could not create the prepared Pulsar sound.");
        }
        finally
        {
            Raylib.UnloadWave(wave);
        }

        Sound[] voices = new Sound[VoicesPerSound];
        voices[0] = preparedSound;
        for (int index = 1; index < voices.Length; index++)
        {
            voices[index] = Raylib.LoadSoundAlias(preparedSound);
            if (!Raylib.IsSoundValid(voices[index]))
                throw new InvalidOperationException(
                    "Raylib could not create a prepared Pulsar playback voice.");
        }
        preparedPulsarVoices = voices;
        sounds[AudioEvent.PulsarPulse] = voices;
    }

    private static void UnloadVoices(Sound[] voices)
    {
        for (int index = voices.Length - 1; index >= 0; index--)
        {
            if (!Raylib.IsSoundValid(voices[index]))
                continue;
            if (index == 0)
                Raylib.UnloadSound(voices[index]);
            else
                Raylib.UnloadSoundAlias(voices[index]);
        }
    }

    private void Load(AudioEvent audioEvent, string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "sfx", fileName);
        if (!File.Exists(path))
            throw new FileNotFoundException($"Required sound asset was not found: {path}", path);

        Sound[] voices = new Sound[audioEvent == AudioEvent.PlayerShot ? 1 : VoicesPerSound];
        voices[0] = Raylib.LoadSound(path);
        if (!Raylib.IsSoundValid(voices[0]))
            throw new InvalidOperationException($"Raylib could not load sound asset: {path}");

        sounds.Add(audioEvent, voices);
        if (audioEvent == AudioEvent.PulsarPulse)
            originalPulsarVoices = voices;
        for (int index = 1; index < voices.Length; index++)
        {
            voices[index] = Raylib.LoadSoundAlias(voices[0]);
            if (!Raylib.IsSoundValid(voices[index]))
                throw new InvalidOperationException($"Raylib could not create a playback voice for: {path}");
        }
    }

    private void LoadSynthesized(AudioEvent audioEvent, byte[] wavBytes)
    {
        Wave wave = Raylib.LoadWaveFromMemory(".wav", wavBytes);
        if (!Raylib.IsWaveValid(wave))
            throw new InvalidOperationException(
                $"Raylib could not create synthesized audio for {audioEvent}.");

        Sound synthesized;
        try
        {
            synthesized = Raylib.LoadSoundFromWave(wave);
            if (!Raylib.IsSoundValid(synthesized))
                throw new InvalidOperationException(
                    $"Raylib could not load synthesized audio for {audioEvent}.");
        }
        finally
        {
            Raylib.UnloadWave(wave);
        }

        Sound[] voices = new Sound[VoicesPerSound];
        voices[0] = synthesized;
        try
        {
            sounds.Add(audioEvent, voices);
            for (int index = 1; index < voices.Length; index++)
            {
                voices[index] = Raylib.LoadSoundAlias(voices[0]);
                if (!Raylib.IsSoundValid(voices[index]))
                    throw new InvalidOperationException(
                        $"Raylib could not create a synthesized playback voice for {audioEvent}.");
            }
        }
        catch
        {
            if (sounds.ContainsKey(audioEvent))
                sounds.Remove(audioEvent);
            UnloadVoices(
                voices.Where(voice => Raylib.IsSoundValid(voice)).ToArray());
            throw;
        }
    }
}
