namespace Tempest.Game.Systems;

public enum AudioEvent
{
    PlayerMove,
    PlayerShot,
    EnemyBullet,
    SpikeHit,
    PulsarPulse,
    ZapResolution,
    PlayerKilledByBullet,
    PlayerKilledByEnemy,
    EnemyDestroyed,
    ZoomIn,
    ZoomOut,
    BonusLife
}

public interface IAudioEvents
{
    void Play(AudioEvent audioEvent);
    void ConfigurePlaybackRate(AudioEvent audioEvent, float rate) { }
    void ConfigurePulsarPulse(double effectiveHazardDurationMilliseconds, float playbackRate) { }
}

public interface IAudioSessionControl
{
    bool IsMuted { get; }
    void Mute();
    void ClearAndUnmute();
}

public sealed class AudioOutputSession : IAudioEvents, IAudioSessionControl
{
    private readonly IAudioEvents output;
    private readonly Action clearPendingOutput;

    public AudioOutputSession(IAudioEvents output, Action clearPendingOutput)
    {
        this.output = output ?? throw new ArgumentNullException(nameof(output));
        this.clearPendingOutput = clearPendingOutput ??
            throw new ArgumentNullException(nameof(clearPendingOutput));
    }

    public bool IsMuted { get; private set; }

    public void Play(AudioEvent audioEvent)
    {
        if (!IsMuted)
            output.Play(audioEvent);
    }

    public void ConfigurePlaybackRate(AudioEvent audioEvent, float rate) =>
        output.ConfigurePlaybackRate(audioEvent, rate);

    public void ConfigurePulsarPulse(
        double effectiveHazardDurationMilliseconds,
        float playbackRate) =>
        output.ConfigurePulsarPulse(effectiveHazardDurationMilliseconds, playbackRate);

    public void Mute()
    {
        IsMuted = true;
        clearPendingOutput();
    }

    public void ClearAndUnmute()
    {
        clearPendingOutput();
        IsMuted = false;
    }
}

public sealed class SilentAudioEvents : IAudioEvents
{
    public static SilentAudioEvents Instance { get; } = new();

    private SilentAudioEvents() { }

    public void Play(AudioEvent audioEvent) { }
}
