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
        (AudioEvent.PulsarPulse, TempestAudioPrograms.PulsarAudioFileName),
        (AudioEvent.ZapResolution, "zap.wav"),
        (AudioEvent.PlayerKilledByBullet, "killedbybullet.wav"),
        (AudioEvent.PlayerKilledByEnemy, "killedbyflipper.wav"),
        (AudioEvent.EnemyDestroyed, "flippershot.wav"),
        (AudioEvent.ZoomIn, "zoomin.wav"),
        (AudioEvent.ZoomOut, "zoomout.wav")
    ];

    private readonly Dictionary<AudioEvent, Sound[]> sounds = [];
    private double? cachedPulsarTargetMilliseconds;
    private double? cachedPulsarSafeMilliseconds;
    private double? pulsarSoundDurationMilliseconds;
    private float cachedPulsarPlaybackRate = 1.0f;
    private double pulsarModulationHz =
        TempestAudioPrograms.DefaultPulsarModulationHz;
    private PulsarAudioPreparationInfo? pulsarPreparationInfo;
    private PulsarAudioSynthesisInfo? pulsarSynthesisInfo;
    private Sound[]? originalPulsarVoices;
    private Sound[]? preparedPulsarVoices;
    private int nextPlayerMoveVoice;
    private bool disposed;

    public PulsarAudioPreparationInfo? PulsarPreparationInfo => pulsarPreparationInfo;
    internal PulsarAudioSynthesisInfo? PulsarSynthesisInfo => pulsarSynthesisInfo;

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
        if (audioEvent == AudioEvent.PulsarPulse)
        {
            if (TempestAudioPrograms.UseMamePulsarPlayback)
                PlayPulsarRecording();
            else if (TempestAudioPrograms.UseRomInformedAudioCandidate)
                PlayPulsarSynthesis();
            return;
        }
        if (audioEvent == AudioEvent.PulsarPulseStop)
        {
            if (TempestAudioPrograms.UseMamePulsarPlayback ||
                TempestAudioPrograms.UseRomInformedAudioCandidate)
                StopPulsarSound();
            else
                PlayLoadedSound(AudioEvent.PulsarPulse);
            return;
        }

        PlayLoadedSound(audioEvent);
    }

    public void Stop(AudioEvent audioEvent)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (audioEvent != AudioEvent.PulsarPulse)
            return;
        StopPulsarSound();
    }

    private void PlayLoadedSound(AudioEvent audioEvent)
    {
        Sound[] voices = sounds[audioEvent];
        if (audioEvent == AudioEvent.PlayerShot)
        {
            Sound voice = voices[0];
            if (Raylib.IsSoundPlaying(voice))
                Raylib.StopSound(voice);

            Raylib.PlaySound(voice);
            return;
        }

        if (audioEvent == AudioEvent.PlayerMove)
        {
            for (int offset = 0; offset < voices.Length; offset++)
            {
                int index = (nextPlayerMoveVoice + offset) % voices.Length;
                if (Raylib.IsSoundPlaying(voices[index]))
                    continue;

                nextPlayerMoveVoice = (index + 1) % voices.Length;
                Raylib.PlaySound(voices[index]);
                return;
            }

            int recycledIndex = nextPlayerMoveVoice;
            nextPlayerMoveVoice = (nextPlayerMoveVoice + 1) % voices.Length;
            Raylib.StopSound(voices[recycledIndex]);
            Raylib.PlaySound(voices[recycledIndex]);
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

    private void PlayPulsarRecording()
    {
        Sound voice = sounds[AudioEvent.PulsarPulse][0];
        if (Raylib.IsSoundPlaying(voice))
            Raylib.StopSound(voice);
        Raylib.PlaySound(voice);
    }

    private void PlayPulsarSynthesis()
    {
        Sound voice = sounds[AudioEvent.PulsarPulse][0];
        if (Raylib.IsSoundPlaying(voice))
            Raylib.StopSound(voice);
        Raylib.PlaySound(voice);
    }

    private void StopPulsarSound()
    {
        foreach (Sound voice in sounds[AudioEvent.PulsarPulse])
        {
            if (Raylib.IsSoundPlaying(voice))
                Raylib.StopSound(voice);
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

    public void PauseAllSounds()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        foreach (Sound[] voices in sounds.Values)
        {
            foreach (Sound voice in voices)
            {
                if (Raylib.IsSoundValid(voice) && Raylib.IsSoundPlaying(voice))
                    Raylib.PauseSound(voice);
            }
        }
    }

    public void ResumeAllSounds()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        foreach (Sound[] voices in sounds.Values)
        {
            foreach (Sound voice in voices)
            {
                if (Raylib.IsSoundValid(voice))
                    Raylib.ResumeSound(voice);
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
        if (audioEvent == AudioEvent.PulsarPulse &&
            TempestAudioPrograms.UseMamePulsarPlayback)
            return;

        foreach (Sound voice in voices)
            Raylib.SetSoundPitch(voice, rate);
    }

    public void ConfigurePulsarPulse(
        double effectiveHazardDurationMilliseconds,
        float playbackRate)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (TempestAudioPrograms.UseMamePulsarPlayback ||
            TempestAudioPrograms.UseRomInformedAudioCandidate)
            return;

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
            ReplacePulsarVoices(prepared.Pcm, VoicesPerSound);
            ConfigurePlaybackRate(AudioEvent.PulsarPulse, playbackRate);
        }

        cachedPulsarTargetMilliseconds = effectiveHazardDurationMilliseconds;
        pulsarPreparationInfo = prepared.Info;
    }

    public void ConfigurePulsarSafePhase(
        double effectiveSafeDurationMilliseconds,
        float playbackRate)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (TempestAudioPrograms.UseMamePulsarPlayback ||
            !TempestAudioPrograms.UseRomInformedAudioCandidate)
            return;
        if (!double.IsFinite(effectiveSafeDurationMilliseconds) ||
            effectiveSafeDurationMilliseconds <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(effectiveSafeDurationMilliseconds),
                "The effective Pulsar safe duration must be finite and positive.");
        if (!float.IsFinite(playbackRate) || playbackRate <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(playbackRate),
                "The Pulsar playback rate must be finite and positive.");

        if (cachedPulsarSafeMilliseconds is double cached &&
            Math.Abs(cached - effectiveSafeDurationMilliseconds) <= 0.000001 &&
            pulsarSynthesisInfo?.ModulationHz == pulsarModulationHz &&
            pulsarSynthesisInfo?.RequestedSoundDurationMilliseconds ==
                pulsarSoundDurationMilliseconds &&
            cachedPulsarPlaybackRate == playbackRate)
        {
            ConfigurePlaybackRate(AudioEvent.PulsarPulse, playbackRate);
            return;
        }

        StopPulsarSound();
        short[] pcm =
            TempestAudioPrograms.CreatePulsarSafePcm(
                effectiveSafeDurationMilliseconds,
                pulsarModulationHz,
                pulsarSoundDurationMilliseconds,
                playbackRate);
        ReplacePulsarVoices(pcm, voiceCount: 1);
        ConfigurePlaybackRate(AudioEvent.PulsarPulse, playbackRate);
        cachedPulsarSafeMilliseconds = effectiveSafeDurationMilliseconds;
        cachedPulsarPlaybackRate = playbackRate;
        pulsarSynthesisInfo = new(
            effectiveSafeDurationMilliseconds,
            pulsarSoundDurationMilliseconds,
            TempestAudioPrograms.ResolvePulsarMaximumAudibleDuration(
                effectiveSafeDurationMilliseconds,
                pulsarSoundDurationMilliseconds),
            pcm.Length * 1000.0 / PokeyAudioSynthesis.SampleRate,
            pcm.Length,
            pulsarModulationHz);
    }

    public void ConfigurePulsarModulation(double modulationHz)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!TempestAudioPrograms.IsValidPulsarModulation(modulationHz))
            throw new ArgumentOutOfRangeException(
                nameof(modulationHz),
                $"Pulsar modulation must be finite and from {TempestAudioPrograms.MinimumPulsarModulationHz} through {TempestAudioPrograms.MaximumPulsarModulationHz} Hz.");

        if (pulsarModulationHz == modulationHz)
            return;
        pulsarModulationHz = modulationHz;
        cachedPulsarSafeMilliseconds = null;
    }

    public void ConfigurePulsarSoundDuration(double? durationMilliseconds)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (durationMilliseconds is double duration &&
            !TempestAudioPrograms.IsValidPulsarSoundDuration(duration))
            throw new ArgumentOutOfRangeException(
                nameof(durationMilliseconds),
                $"Pulsar sound duration must be finite and from {TempestAudioPrograms.MinimumPulsarSoundDurationMilliseconds} through {TempestAudioPrograms.MaximumPulsarSoundDurationMilliseconds} ms.");

        if (pulsarSoundDurationMilliseconds == durationMilliseconds)
            return;
        pulsarSoundDurationMilliseconds = durationMilliseconds;
        cachedPulsarSafeMilliseconds = null;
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

    private void ReplacePulsarVoices(short[] pcm, int voiceCount)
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

        Sound[] voices = new Sound[voiceCount];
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

        Sound[] voices = new Sound[
            audioEvent is AudioEvent.PlayerShot or AudioEvent.PulsarPulse
                ? 1
                : VoicesPerSound];
        voices[0] = AudioAssetLoader.LoadSound(path);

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
