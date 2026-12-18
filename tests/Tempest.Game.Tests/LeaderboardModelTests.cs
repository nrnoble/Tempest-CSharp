using Tempest.Game.Leaderboard;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class LeaderboardModelTests
{
    [Fact]
    public void FactoryDefaultsAreEightRomBackedDescendingEntries()
    {
        ArcadeLeaderboard leaderboard = ArcadeLeaderboard.CreateFactoryDefaults();

        Assert.Equal(8, leaderboard.Entries.Length);
        Assert.Equal(
            ["EJD", "DES", "RRR", "MPH", "DFT", "SDL", "MJP", "BEH"],
            leaderboard.Entries.Select(entry => entry.Initials));
        Assert.Equal(10_101, leaderboard.TopEntry.Score);
        Assert.All(leaderboard.Entries, entry => Assert.Equal(10_101, entry.Score));
    }

    [Theory]
    [InlineData(0, "EJD")]
    [InlineData(1, "DES")]
    public void FactoryDefaultInitialsUseDisplayOrder(int rank, string initials)
    {
        ArcadeLeaderboard leaderboard = ArcadeLeaderboard.CreateFactoryDefaults();

        Assert.Equal(initials, leaderboard.Entries[rank].Initials);
    }

    [Fact]
    public void PlayerEnteredInitialsAreNotReversed()
    {
        ArcadeLeaderboard leaderboard = ArcadeLeaderboard.CreateFactoryDefaults();

        Assert.True(leaderboard.TryInsert(20_000, "ABC",
            out ArcadeLeaderboard updated, out int rank));

        Assert.Equal("ABC", updated.Entries[rank].Initials);
    }

    [Fact]
    public void InsertKeepsDescendingOrderAndExistingEqualScoresAhead()
    {
        ArcadeLeaderboard original = CreateEight(
            (1_000, "AAA"),
            (900, "BBB"),
            (800, "CCC"),
            (700, "DDD"),
            (600, "EEE"),
            (500, "FFF"),
            (400, "GGG"),
            (300, "HHH"));

        Assert.True(original.TryInsert(800, "NEW", out ArcadeLeaderboard updated, out int rank));

        Assert.Equal(3, rank);
        Assert.Equal("CCC", updated.Entries[2].Initials);
        Assert.Equal("NEW", updated.Entries[3].Initials);
        Assert.Equal("GGG", updated.Entries[7].Initials);
        Assert.Equal(8, updated.Entries.Length);
    }

    [Fact]
    public void QualificationBoundaryIsStrictlyAboveTheLowestEntry()
    {
        ArcadeLeaderboard leaderboard = CreateSequentialScores();

        Assert.False(leaderboard.Qualifies(300));
        Assert.False(leaderboard.Qualifies(299));
        Assert.True(leaderboard.Qualifies(301));
        Assert.False(leaderboard.TryInsert(300, "NEW", out _, out int rank));
        Assert.Equal(-1, rank);
        Assert.True(leaderboard.TryGetQualificationRank(301, out int qualifyingRank));
        Assert.Equal(7, qualifyingRank);
    }

    [Fact]
    public void SpinnerWrapsInBothDirectionsAndCompletesThreeInitials()
    {
        ArcadeLeaderboard leaderboard = ArcadeLeaderboard.CreateFactoryDefaults();
        Assert.True(leaderboard.TryInsert(20_000, "   ", out ArcadeLeaderboard provisional,
            out int rank));
        InitialsEntrySession session = new(provisional, 20_000, rank);

        session.Advance(-1, confirmPressed: false);
        Assert.Equal(" AA", session.Initials);
        session.Advance(1, confirmPressed: false);
        Assert.Equal("AAA", session.Initials);
        session.Advance(1, confirmPressed: true);
        session.Advance(1, confirmPressed: true);
        session.Advance(1, confirmPressed: true);

        Assert.True(session.IsComplete);
        Assert.False(session.TimedOut);
        Assert.Equal(3, session.CursorIndex);
        Assert.Equal("BBB", session.Initials);
    }

    [Fact]
    public void TimeoutPreservesConfirmedCharactersAndSpacesRemainingPositions()
    {
        ArcadeLeaderboard leaderboard = ArcadeLeaderboard.CreateFactoryDefaults();
        Assert.True(leaderboard.TryInsert(20_000, "   ", out ArcadeLeaderboard provisional,
            out int rank));
        InitialsEntrySession session = new(provisional, 20_000, rank);
        session.Advance(0, confirmPressed: true);
        session.Advance(1, confirmPressed: true);

        while (!session.IsComplete)
            session.Advance(0, confirmPressed: false);

        Assert.True(session.TimedOut);
        Assert.Equal(InitialsEntrySession.TimeoutTicks, session.ElapsedTicks);
        Assert.Equal("AB ", session.Initials);
        Assert.Equal("AB ", session.Leaderboard.Entries[rank].Initials);
    }

    [Fact]
    public void FirePressEdgeSuppressesHeldInputAndInitialTransitionPress()
    {
        PressEdge edge = new(requireReleaseFirst: true);

        Assert.False(edge.Observe(true));
        Assert.False(edge.Observe(true));
        Assert.False(edge.Observe(false));
        Assert.True(edge.Observe(true));
        Assert.False(edge.Observe(true));
        Assert.False(edge.Observe(false));
        Assert.True(edge.Observe(true));
    }

    [Fact]
    public void ControllerFinalizesOnceAndRejectsDuplicateCompletedGame()
    {
        InMemoryStore store = new();
        LeaderboardPostGameController controller = new(
            CreateSequentialScores(), store);

        controller.BeginCompletedGame(1_200);
        Assert.Equal(LeaderboardScreenPhase.EnteringInitials, controller.Phase);
        Assert.Equal(1_200, controller.Screen.EnteredScore);
        controller.BeginCompletedGame(1_200);

        controller.Update(new LeaderboardInput(0, true));
        controller.Update(new LeaderboardInput(0, true));
        controller.Update(new LeaderboardInput(0, true));

        Assert.Equal(LeaderboardScreenPhase.Display, controller.Phase);
        Assert.Equal(1, store.SaveCount);
        Assert.Single(controller.Current.Entries.Where(entry =>
            entry.Score == 1_200));
        controller.BeginCompletedGame(1_200);
        Assert.Equal(1, store.SaveCount);
    }

    [Fact]
    public void NonqualifyingScoreSkipsInitialsAndRemainsRestartableOnDisplay()
    {
        LeaderboardPostGameController controller = new(CreateSequentialScores());

        controller.BeginCompletedGame(300);

        Assert.Equal(LeaderboardScreenPhase.Display, controller.Phase);
        Assert.Equal(300, controller.Screen.EnteredScore);
        Assert.False(controller.IsEnteringInitials);
        Assert.True(controller.AllowsRestart);
    }

    private static ArcadeLeaderboard CreateSequentialScores() =>
        CreateEight(
            (1_000, "AAA"),
            (900, "BBB"),
            (800, "CCC"),
            (700, "DDD"),
            (600, "EEE"),
            (500, "FFF"),
            (400, "GGG"),
            (300, "HHH"));

    private static ArcadeLeaderboard CreateEight(
        params (int Score, string Initials)[] entries) =>
        ArcadeLeaderboard.Create(entries.Select(entry =>
            new LeaderboardEntry(entry.Score, entry.Initials)));

    private sealed class InMemoryStore : ILeaderboardStore
    {
        public int SaveCount { get; private set; }

        public LeaderboardLoadResult Load() =>
            new(ArcadeLeaderboard.CreateFactoryDefaults(), null);

        public void Save(ArcadeLeaderboard leaderboard) =>
            SaveCount++;
    }
}
