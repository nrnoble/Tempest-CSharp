namespace Tempest.Game.Leaderboard;

public sealed class InitialsEntrySession
{
    public const int TimeoutTicks = 3_072;
    private const int FirstCharacterIndex = 0;
    private const int SpaceCharacterIndex = 26;
    private readonly char[] initials = [' ', ' ', ' '];
    private readonly int remainingTicksBeforeTimeout;
    private int elapsedTicks;

    public InitialsEntrySession(ArcadeLeaderboard leaderboard, int score, int rank)
    {
        ArgumentNullException.ThrowIfNull(leaderboard);
        if (rank is < 0 or >= ArcadeLeaderboard.Capacity)
            throw new ArgumentOutOfRangeException(nameof(rank));
        if (score is < 0 or > LeaderboardEntry.MaximumScore)
            throw new ArgumentOutOfRangeException(nameof(score));
        if (leaderboard.Entries[rank].Score != score)
            throw new ArgumentException(
                "The selected rank must contain the provisional leaderboard score.",
                nameof(rank));

        Leaderboard = leaderboard;
        Score = score;
        Rank = rank;
        remainingTicksBeforeTimeout = TimeoutTicks;
        UpdateProvisionalEntry();
    }

    public ArcadeLeaderboard Leaderboard { get; private set; }
    public int Score { get; }
    public int Rank { get; }
    public int CursorIndex { get; private set; }
    public int ElapsedTicks => elapsedTicks;
    public bool IsComplete { get; private set; }
    public bool TimedOut { get; private set; }
    public string Initials => new(initials);

    public void Advance(int spinnerDirection, bool confirmPressed) =>
        Advance(spinnerDirection, confirmPressed, null);

    public void Advance(
        int spinnerDirection, bool confirmPressed, char? selectedLetter)
    {
        if (IsComplete)
            return;
        if (spinnerDirection is not -1 and not 0 and not 1)
            throw new ArgumentOutOfRangeException(
                nameof(spinnerDirection), "Spinner direction must be -1, 0, or 1.");

        if (spinnerDirection != 0)
        {
            int characterIndex = CursorIndex < LeaderboardEntry.InitialsLength
                ? CharacterIndex(initials[CursorIndex])
                : FirstCharacterIndex;
            characterIndex = (characterIndex + spinnerDirection + SpaceCharacterIndex + 1) %
                (SpaceCharacterIndex + 1);
            initials[CursorIndex] = CharacterAt(characterIndex);
            UpdateProvisionalEntry();
        }

        if (selectedLetter.HasValue &&
            TryNormalizeCharacter(selectedLetter.Value, out char normalizedCharacter))
        {
            initials[CursorIndex] = normalizedCharacter;
            UpdateProvisionalEntry();
        }

        if (confirmPressed)
        {
            CursorIndex++;
            if (CursorIndex == LeaderboardEntry.InitialsLength)
                Complete(timedOut: false);
        }

        if (!IsComplete)
        {
            elapsedTicks++;
            if (elapsedTicks >= remainingTicksBeforeTimeout)
                Complete(timedOut: true);
        }
    }

    private void Complete(bool timedOut)
    {
        for (int index = CursorIndex; index < initials.Length; index++)
            initials[index] = ' ';
        IsComplete = true;
        TimedOut = timedOut;
        UpdateProvisionalEntry();
    }

    private void UpdateProvisionalEntry()
    {
        Leaderboard = Leaderboard.Replace(
            Rank,
            new LeaderboardEntry(Score, Initials));
    }

    private static int CharacterIndex(char character) =>
        character == ' ' ? SpaceCharacterIndex : character - 'A';

    private static char CharacterAt(int index) =>
        index == SpaceCharacterIndex ? ' ' : (char)('A' + index);

    private static bool TryNormalizeCharacter(char character, out char normalizedCharacter)
    {
        normalizedCharacter = character is >= 'a' and <= 'z'
            ? (char)(character - ('a' - 'A'))
            : character;
        return normalizedCharacter is >= 'A' and <= 'Z';
    }
}
