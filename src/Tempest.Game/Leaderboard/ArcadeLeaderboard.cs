using System.Collections.Immutable;

namespace Tempest.Game.Leaderboard;

public sealed class ArcadeLeaderboard
{
    public const int Capacity = 15;

    private ArcadeLeaderboard(ImmutableArray<LeaderboardEntry> entries)
    {
        Entries = entries;
    }

    public ImmutableArray<LeaderboardEntry> Entries { get; }
    public LeaderboardEntry TopEntry => Entries.IsEmpty
        ? new LeaderboardEntry(0, "   ")
        : Entries[0];

    public static ArcadeLeaderboard Create(IEnumerable<LeaderboardEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        LeaderboardEntry[] materialized = entries.ToArray();
        if (materialized.Length > Capacity)
            throw new ArgumentException(
                $"A leaderboard cannot contain more than {Capacity} entries.",
                nameof(entries));
        for (int index = 0; index < materialized.Length; index++)
        {
            LeaderboardEntry entry = materialized[index];
            if (entry.Score is < 0 or > LeaderboardEntry.MaximumScore ||
                !LeaderboardEntry.AreInitialsValid(entry.Initials))
                throw new ArgumentException(
                    $"Leaderboard entry {index + 1} is invalid.",
                    nameof(entries));
            if (index > 0 && entry.Score > materialized[index - 1].Score)
                throw new ArgumentException(
                    "Leaderboard entries must be ordered by descending score.",
                    nameof(entries));
        }

        return new ArcadeLeaderboard([.. materialized]);
    }

    public static ArcadeLeaderboard CreateFactoryDefaults()
    {
        // ROM storage reverses each three-letter record; these are the decoded
        // display-order values used only at factory initialization.
        const int factoryScore = 10_101;
        return Create(
        [
            new LeaderboardEntry(factoryScore, "EJD"),
            new LeaderboardEntry(factoryScore, "DES"),
            new LeaderboardEntry(factoryScore, "RRR"),
            new LeaderboardEntry(factoryScore, "MPH"),
            new LeaderboardEntry(factoryScore, "DFT"),
            new LeaderboardEntry(factoryScore, "SDL"),
            new LeaderboardEntry(factoryScore, "MJP"),
            new LeaderboardEntry(factoryScore, "BEH")
        ]);
    }

    public bool Qualifies(int score) =>
        IsScoreValid(score) &&
        (Entries.Length < Capacity || score > Entries[^1].Score);

    public bool TryGetQualificationRank(int score, out int rank)
    {
        rank = -1;
        if (!Qualifies(score))
            return false;

        rank = 0;
        while (rank < Entries.Length && Entries[rank].Score >= score)
            rank++;
        return true;
    }

    public bool TryInsert(
        int score,
        string initials,
        out ArcadeLeaderboard updated,
        out int insertionRank)
    {
        if (!TryGetQualificationRank(score, out insertionRank))
        {
            updated = this;
            insertionRank = -1;
            return false;
        }

        LeaderboardEntry entry = new(score, initials);
        List<LeaderboardEntry> next = [.. Entries];
        next.Insert(insertionRank, entry);
        if (next.Count > Capacity)
            next.RemoveAt(Capacity);
        updated = Create(next);
        return true;
    }

    public ArcadeLeaderboard Replace(int rank, LeaderboardEntry entry)
    {
        if (rank is < 0 or >= Capacity)
            throw new ArgumentOutOfRangeException(nameof(rank));
        LeaderboardEntry[] updated = Entries.ToArray();
        updated[rank] = entry;
        return Create(updated);
    }

    private static bool IsScoreValid(int score) =>
        score is >= 0 and <= LeaderboardEntry.MaximumScore;
}
