using System.Security;
using Tempest.Game.Systems;

namespace Tempest.Game.Leaderboard;

public sealed class LeaderboardPostGameController
{
    private readonly ILeaderboardStore? store;
    private readonly Action<string>? warningSink;
    private InitialsEntrySession? initialsEntry;
    private int completedScore;
    private bool completedGameHandled;

    public LeaderboardPostGameController(
        ArcadeLeaderboard leaderboard,
        ILeaderboardStore? store = null,
        Action<string>? warningSink = null,
        int bonusLifeInterval = BonusLifeConfiguration.DefaultInterval)
    {
        Current = leaderboard ?? throw new ArgumentNullException(nameof(leaderboard));
        BonusLifeConfiguration.Validate(bonusLifeInterval);
        BonusLifeInterval = bonusLifeInterval;
        this.store = store;
        this.warningSink = warningSink;
    }

    public ArcadeLeaderboard Current { get; private set; }
    public int BonusLifeInterval { get; }
    public LeaderboardScreenPhase Phase { get; private set; } = LeaderboardScreenPhase.Hidden;
    public bool IsActive => Phase != LeaderboardScreenPhase.Hidden;
    public bool IsEnteringInitials => Phase == LeaderboardScreenPhase.EnteringInitials;
    public bool AllowsRestart => Phase == LeaderboardScreenPhase.Display;
    public LeaderboardScreenModel Screen
    {
        get
        {
            ArcadeLeaderboard table = initialsEntry?.Leaderboard ?? Current;
            return new LeaderboardScreenModel(
                Phase,
                table,
                initialsEntry?.Rank,
                initialsEntry?.CursorIndex ?? 0,
                initialsEntry?.Initials ?? "   ",
                completedScore,
                BonusLifeInterval);
        }
    }

    public void BeginCompletedGame(int score)
    {
        if (completedGameHandled)
            return;
        completedGameHandled = true;
        completedScore = score;
        if (!Current.TryInsert(
                score,
                "   ",
                out ArcadeLeaderboard provisional,
                out int rank))
        {
            Phase = LeaderboardScreenPhase.Display;
            return;
        }

        initialsEntry = new InitialsEntrySession(provisional, score, rank);
        Phase = LeaderboardScreenPhase.EnteringInitials;
    }

    public void Update(LeaderboardInput input)
    {
        if (initialsEntry is null || Phase != LeaderboardScreenPhase.EnteringInitials)
            return;

        initialsEntry.Advance(input.SpinnerDirection, input.ConfirmPressed);
        if (!initialsEntry.IsComplete)
            return;

        Current = initialsEntry.Leaderboard;
        SaveCurrent();
        Phase = LeaderboardScreenPhase.Display;
    }

    public void ResetForNewGame()
    {
        initialsEntry = null;
        completedScore = 0;
        completedGameHandled = false;
        Phase = LeaderboardScreenPhase.Hidden;
    }

    private void SaveCurrent()
    {
        if (store is null)
            return;

        try
        {
            store.Save(Current);
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or
            NotSupportedException or SecurityException)
        {
            warningSink?.Invoke(
                $"Leaderboard could not be saved; the completed score remains active for this process. {exception.Message}");
        }
    }
}
