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
    public void InsertAtTopPreservesEveryExistingRecord()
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
        LeaderboardEntry[] expected = original.Entries.ToArray();

        Assert.True(original.TryInsert(
            1_100, "NEW", out ArcadeLeaderboard updated, out int rank));

        Assert.Equal(0, rank);
        Assert.Equal(expected, updated.Entries.Skip(1).ToArray());
        Assert.Equal("NEW", updated.Entries[0].Initials);
    }

    [Fact]
    public void InsertInMiddlePreservesDescendingOrderAndExistingEqualScoresAhead()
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
        Assert.Equal(9, updated.Entries.Length);
    }

    [Fact]
    public void FullLeaderboardUsesStrictCutoffAndDisplacesOnlyTheLowestRecord()
    {
        DateOnly oldestDate = new(2026, 1, 2);
        ArcadeLeaderboard leaderboard = ArcadeLeaderboard.Create(
            Enumerable.Range(0, ArcadeLeaderboard.Capacity).Select(index =>
                new LeaderboardEntry(
                    1_500 - index * 100,
                    $"A{(char)('A' + index % 26)} ",
                    oldestDate.AddDays(index))));
        LeaderboardEntry[] existing = leaderboard.Entries.ToArray();

        Assert.False(leaderboard.Qualifies(100));
        Assert.False(leaderboard.Qualifies(99));
        Assert.True(leaderboard.Qualifies(101));
        Assert.False(leaderboard.TryInsert(
            100, "NEW", out ArcadeLeaderboard unchanged, out int rank));
        Assert.Same(leaderboard, unchanged);
        Assert.Equal(-1, rank);
        Assert.True(leaderboard.TryGetQualificationRank(101, out int qualifyingRank));
        Assert.Equal(14, qualifyingRank);
        Assert.True(leaderboard.TryInsert(
            101, "NEW", out ArcadeLeaderboard updated, out _));

        Assert.Equal(existing[..14], updated.Entries[..14].ToArray());
        Assert.Equal("NEW", updated.Entries[14].Initials);
        Assert.DoesNotContain(existing[^1], updated.Entries);
    }

    [Fact]
    public void EmptyAndPartiallyPopulatedLeaderboardsAcceptEveryValidScore()
    {
        ArcadeLeaderboard empty = ArcadeLeaderboard.Create([]);
        ArcadeLeaderboard partial = ArcadeLeaderboard.Create(
        [
            new LeaderboardEntry(500, "AAA"),
            new LeaderboardEntry(400, "BBB")
        ]);

        Assert.True(empty.TryInsert(0, "NEW", out ArcadeLeaderboard fromEmpty, out int rank));
        Assert.Equal(0, rank);
        Assert.Single(fromEmpty.Entries);
        Assert.True(partial.TryInsert(
            300, "NEW", out ArcadeLeaderboard fromPartial, out rank));
        Assert.Equal(2, rank);
        Assert.Equal(3, fromPartial.Entries.Length);
    }

    [Fact]
    public void NonqualifyingScoreLeavesFullLeaderboardUnchanged()
    {
        ArcadeLeaderboard full = ArcadeLeaderboard.Create(
            Enumerable.Range(0, ArcadeLeaderboard.Capacity).Select(index =>
                new LeaderboardEntry(
                    1_500 - index * 100,
                    $"A{(char)('A' + index % 26)} ")));

        Assert.False(full.TryInsert(
            full.Entries[^1].Score, "NEW", out ArcadeLeaderboard updated, out int rank));

        Assert.Same(full, updated);
        Assert.Equal(-1, rank);
    }

    [Fact]
    public void SpinnerWrapsInBothDirectionsAndCompletesThreeInitials()
    {
        ArcadeLeaderboard leaderboard = ArcadeLeaderboard.CreateFactoryDefaults();
        Assert.True(leaderboard.TryInsert(20_000, "   ", out ArcadeLeaderboard provisional,
            out int rank));
        InitialsEntrySession session = new(provisional, 20_000, rank);

        Assert.Equal("   ", session.Initials);
        session.Advance(-1, confirmPressed: false);
        Assert.Equal("Z  ", session.Initials);
        session.Advance(1, confirmPressed: false);
        Assert.Equal("   ", session.Initials);
        session.Advance(1, confirmPressed: false);
        Assert.Equal("A  ", session.Initials);
        session.Advance(0, confirmPressed: true);
        Assert.Equal("A  ", session.Initials);
        session.Advance(1, confirmPressed: true);
        Assert.Equal("AA ", session.Initials);
        session.Advance(-1, confirmPressed: true);

        Assert.True(session.IsComplete);
        Assert.False(session.TimedOut);
        Assert.Equal(3, session.CursorIndex);
        Assert.Equal("AAZ", session.Initials);
    }

    [Fact]
    public void NewSessionStartsBlankWithoutInheritingRankOrPreviousSessionInitials()
    {
        ArcadeLeaderboard existing = ArcadeLeaderboard.Create(
        [
            new LeaderboardEntry(20_000, "XYZ"),
            new LeaderboardEntry(19_000, "OLD")
        ]);
        InitialsEntrySession first = new(existing, 20_000, 0);
        first.Advance(0, confirmPressed: false, 'N');
        InitialsEntrySession second = new(existing, 20_000, 0);

        Assert.Equal("   ", second.Initials);
        Assert.Equal("N  ", first.Initials);
        Assert.Equal("XYZ", existing.Entries[0].Initials);
    }

    [Theory]
    [InlineData('A', 'A')]
    [InlineData('a', 'A')]
    [InlineData('N', 'N')]
    [InlineData('n', 'N')]
    [InlineData('Z', 'Z')]
    [InlineData('z', 'Z')]
    public void KeyboardSelectionIsCaseInsensitiveAndDoesNotAdvance(
        char selectedLetter, char expectedLetter)
    {
        InitialsEntrySession session = CreateInitialsSession(out _);

        session.Advance(0, confirmPressed: false, selectedLetter);

        Assert.Equal(expectedLetter, session.Initials[0]);
        Assert.Equal(0, session.CursorIndex);
    }

    [Fact]
    public void NonalphabeticKeyboardInputDoesNotChangeSelection()
    {
        InitialsEntrySession session = CreateInitialsSession(out _);
        session.Advance(0, confirmPressed: false, 'N');

        session.Advance(0, confirmPressed: false, '7');

        Assert.Equal("N  ", session.Initials);
        Assert.Equal(0, session.CursorIndex);
    }

    [Fact]
    public void EnterConfirmsKeyboardOrSpinnerSelectionAndCompletesSubmission()
    {
        InitialsEntrySession session = CreateInitialsSession(out _);

        session.Advance(0, confirmPressed: true, 'n');
        session.Advance(1, confirmPressed: true);
        session.Advance(0, confirmPressed: true, 'n');

        Assert.True(session.IsComplete);
        Assert.Equal("NAN", session.Initials);
        Assert.Equal(3, session.CursorIndex);
    }

    [Fact]
    public void KeyboardAndSpinnerShareTheCurrentSelectionAndFireConfirmation()
    {
        InitialsEntrySession session = CreateInitialsSession(out _);

        session.Advance(0, confirmPressed: false, 'N');
        session.Advance(1, confirmPressed: false);
        Assert.Equal("O  ", session.Initials);
        session.Advance(-1, confirmPressed: false);
        session.Advance(0, confirmPressed: true);

        Assert.Equal(1, session.CursorIndex);
        Assert.Equal("N  ", session.Initials);
        session.Advance(1, confirmPressed: false);
        session.Advance(0, confirmPressed: false, 'R');
        Assert.Equal("NR ", session.Initials);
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
        Assert.Equal(" A ", session.Initials);
        Assert.Equal(" A ", session.Leaderboard.Entries[rank].Initials);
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

        controller.Update(new LeaderboardInput(0, true, 'A'));
        controller.Update(new LeaderboardInput(0, true, 'B'));
        controller.Update(new LeaderboardInput(0, true, 'C'));

        Assert.Equal(LeaderboardScreenPhase.Display, controller.Phase);
        Assert.Equal(1, store.SaveCount);
        Assert.Single(controller.Current.Entries.Where(entry =>
            entry.Score == 1_200));
        controller.BeginCompletedGame(1_200);
        Assert.Equal(1, store.SaveCount);
    }

    [Fact]
    public void ControllerAcceptsMixedKeyboardSpinnerAndConfirmationInput()
    {
        InMemoryStore store = new();
        LeaderboardPostGameController controller = new(CreateSequentialScores(), store);
        controller.BeginCompletedGame(1_200);

        controller.Update(new LeaderboardInput(0, true, 'N'));
        controller.Update(new LeaderboardInput(1, false));
        controller.Update(new LeaderboardInput(0, false, 'R'));
        controller.Update(new LeaderboardInput(0, true));
        controller.Update(new LeaderboardInput(-1, false));
        controller.Update(new LeaderboardInput(0, false, 'N'));
        controller.Update(new LeaderboardInput(0, true));

        Assert.Equal(LeaderboardScreenPhase.Display, controller.Phase);
        Assert.False(controller.IsEnteringInitials);
        Assert.Equal("NRN", controller.Current.Entries[0].Initials);
        Assert.Equal(1, store.SaveCount);
        Assert.Equal(QuitReason.Enter,
            InputSystem.GetQuitReason(false, enterPressed: true));
    }

    [Fact]
    public void ControllerAssignsSubmissionDateOnlyWhenInitialsAreComplete()
    {
        DateOnly submissionDate = new(2026, 12, 26);
        InMemoryStore store = new();
        LeaderboardPostGameController controller = new(
            CreateSequentialScores(),
            store,
            submissionDateProvider: () => submissionDate);

        controller.BeginCompletedGame(1_200);
        controller.Update(new LeaderboardInput(0, false, 'N'));
        Assert.All(controller.Screen.Leaderboard.Entries, entry =>
            Assert.Null(entry.SubmittedDate));
        controller.Update(new LeaderboardInput(0, true));
        controller.Update(new LeaderboardInput(0, true, 'R'));
        controller.Update(new LeaderboardInput(0, true, 'N'));

        Assert.Equal(submissionDate, controller.Current.Entries[0].SubmittedDate);
        Assert.Equal("NRN", controller.Current.Entries[0].Initials);
        Assert.Same(controller.Current, store.LastSaved);
    }

    [Fact]
    public void InterruptedSubmissionDoesNotChangeCurrentLeaderboard()
    {
        ArcadeLeaderboard original = CreateSequentialScores();
        LeaderboardPostGameController controller = new(original);
        controller.BeginCompletedGame(1_200);
        controller.Update(new LeaderboardInput(0, false, 'N'));

        Assert.NotSame(original, controller.Screen.Leaderboard);
        Assert.Same(original, controller.Current);
        Assert.Equal("AAA", controller.Current.Entries[0].Initials);
    }

    [Fact]
    public void NonqualifyingScoreSkipsInitialsAndRemainsRestartableOnDisplay()
    {
        ArcadeLeaderboard full = ArcadeLeaderboard.Create(
            Enumerable.Range(0, ArcadeLeaderboard.Capacity).Select(index =>
                new LeaderboardEntry(
                    1_500 - index * 100,
                    $"A{(char)('A' + index % 26)} ")));
        LeaderboardPostGameController controller = new(full);

        controller.BeginCompletedGame(100);

        Assert.Equal(LeaderboardScreenPhase.Display, controller.Phase);
        Assert.Equal(100, controller.Screen.EnteredScore);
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

    private static InitialsEntrySession CreateInitialsSession(
        out int rank)
    {
        ArcadeLeaderboard leaderboard = ArcadeLeaderboard.CreateFactoryDefaults();
        Assert.True(leaderboard.TryInsert(
            20_000, "   ", out ArcadeLeaderboard provisional, out rank));
        return new InitialsEntrySession(provisional, 20_000, rank);
    }

    private static ArcadeLeaderboard CreateEight(
        params (int Score, string Initials)[] entries) =>
        ArcadeLeaderboard.Create(entries.Select(entry =>
            new LeaderboardEntry(entry.Score, entry.Initials)));

    private sealed class InMemoryStore : ILeaderboardStore
    {
        public int SaveCount { get; private set; }
        public ArcadeLeaderboard? LastSaved { get; private set; }

        public LeaderboardLoadResult Load() =>
            new(ArcadeLeaderboard.CreateFactoryDefaults(), null);

        public void Save(ArcadeLeaderboard leaderboard)
        {
            SaveCount++;
            LastSaved = leaderboard;
        }
    }
}
