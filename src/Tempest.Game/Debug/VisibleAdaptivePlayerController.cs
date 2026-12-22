using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Systems;

namespace Tempest.Game.Debug;

public enum VisibleAdaptiveRunOutcome
{
    Running,
    CompletedThroughTerminalLevel,
    GameOver,
    Timeout
}

public sealed class VisibleAdaptivePlayerController
{
    public const int DefaultStartingLevel = 1;
    public const int TerminalLevel = 64;
    public const int StartingLives = 20;
    public const int DefaultRandomSeed = 4225;
    public const int MaximumTicksPerLevel = 12_000;
    public const int MaximumTicks =
        MaximumTicksPerLevel * (TerminalLevel - DefaultStartingLevel + 1);

    private readonly AdaptiveOffensivePlayerPolicy policy;
    private int levelTicks;
    private int lastDisplayedLevel;

    public TempestGame Game { get; }
    public int RandomSeed { get; }
    public int StartingLevel { get; }
    public int MaximumTicksForRun { get; }
    public AdaptiveOffensivePlayerPolicy Policy => policy;
    public bool IsActive => Outcome == VisibleAdaptiveRunOutcome.Running;
    public int Ticks { get; private set; }
    public PlayerInput LastInput { get; private set; }
    public AdaptiveOffensiveSnapshot? LastSnapshot { get; private set; }
    public int HighestDisplayedLevelReached { get; private set; }
    public VisibleAdaptiveRunOutcome Outcome { get; private set; }

    public VisibleAdaptivePlayerController(
        int randomSeed, IAudioEvents audioEvents,
        AdaptiveOffensivePlayerPolicy? policy = null)
        : this(
            randomSeed, audioEvents, DefaultStartingLevel, policy)
    {
    }

    public VisibleAdaptivePlayerController(
        int randomSeed, IAudioEvents audioEvents, int startingLevel,
        AdaptiveOffensivePlayerPolicy? policy = null)
    {
        if (randomSeed < 0)
            throw new ArgumentOutOfRangeException(nameof(randomSeed));
        if (startingLevel < DefaultStartingLevel ||
            startingLevel > TerminalLevel)
            throw new ArgumentOutOfRangeException(
                nameof(startingLevel),
                $"The visible Test Player starting level must be from " +
                $"{DefaultStartingLevel} through {TerminalLevel}.");
        ArgumentNullException.ThrowIfNull(audioEvents);

        RandomSeed = randomSeed;
        StartingLevel = startingLevel;
        MaximumTicksForRun =
            MaximumTicksPerLevel * (TerminalLevel - StartingLevel + 1);
        this.policy = policy ?? new AdaptiveOffensivePlayerPolicy();
        Game = new TempestGame(
            random: new Random(randomSeed),
            startingLives: StartingLives,
            audioEvents: audioEvents,
            startingProductionLevel: StartingLevel,
            terminalDisplayedLevel: TerminalLevel,
            invincible: false);
        lastDisplayedLevel =
            Game.CurrentLevel.Configuration.DisplayedLevel;
        HighestDisplayedLevelReached = lastDisplayedLevel;
    }

    public int Step()
    {
        if (!IsActive)
            return 0;

        AdaptiveOffensiveSnapshot snapshot =
            AdaptiveOffensiveSnapshot.Capture(Game, Ticks);
        LastSnapshot = snapshot;
        PlayerInput intended = policy.GetInput(snapshot, Game.CurrentLevel);
        (PlayerInput gated, bool restartPressed) =
            GameplayPlaybackSession.ApplyPlaybackInputGates(
                Game, new PlayerInputFrame(Ticks, intended));
        LastInput = gated;
        Game.RunOneStep(gated, restartPressed);
        Ticks++;
        levelTicks++;

        int displayedLevel =
            Game.CurrentLevel.Configuration.DisplayedLevel;
        if (displayedLevel != lastDisplayedLevel)
        {
            if (displayedLevel != lastDisplayedLevel + 1)
                throw new InvalidOperationException(
                    "Visible adaptive play skipped a campaign level.");
            lastDisplayedLevel = displayedLevel;
            HighestDisplayedLevelReached = Math.Max(
                HighestDisplayedLevelReached, displayedLevel);
            levelTicks = 0;
        }

        if (Game.GameOver)
            Outcome = VisibleAdaptiveRunOutcome.GameOver;
        else if (displayedLevel > TerminalLevel)
            throw new InvalidOperationException(
                "Visible adaptive play entered a level beyond its terminal boundary.");
        else if (Game.LevelComplete &&
                 displayedLevel == TerminalLevel)
            Outcome = VisibleAdaptiveRunOutcome.CompletedThroughTerminalLevel;
        else if (Ticks >= MaximumTicksForRun ||
                 levelTicks >= MaximumTicksPerLevel)
            Outcome = VisibleAdaptiveRunOutcome.Timeout;

        return 1;
    }

    public string GetCompletionMessage() => Outcome switch
    {
        VisibleAdaptiveRunOutcome.CompletedThroughTerminalLevel =>
            $"Visible adaptive Test Player completed Levels {StartingLevel}-{TerminalLevel} " +
            $"with seed {RandomSeed} in {Ticks} simulation ticks and " +
            $"{Game.Player.Lives} lives.",
        VisibleAdaptiveRunOutcome.GameOver =>
            $"Visible adaptive Test Player seed {RandomSeed} reached Game Over after " +
            $"{Ticks} simulation ticks " +
            $"at Level {Game.CurrentLevel.Configuration.DisplayedLevel}.",
        VisibleAdaptiveRunOutcome.Timeout =>
            $"Visible adaptive Test Player seed {RandomSeed} stopped at its bounded limit after " +
            $"{Ticks} simulation ticks " +
            $"at Level {Game.CurrentLevel.Configuration.DisplayedLevel}.",
        _ => "Visible adaptive Test Player is still running."
    };
}
