using System.Text.Json;
using Tempest.Game.Leaderboard;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class LeaderboardPersistenceTests
{
    [Fact]
    public void MissingFileReturnsFactoryEntriesWithoutCreatingData()
    {
        string root = NewTemporaryRoot();
        try
        {
            string path = Path.Combine(root, "UserData", "Leaderboard", "leaderboard.json");
            JsonLeaderboardStore store = new(path);

            LeaderboardLoadResult result = store.Load();

            Assert.Null(result.Warning);
            Assert.Equal(
                ArcadeLeaderboard.CreateFactoryDefaults().Entries.ToArray(),
                result.Leaderboard.Entries.ToArray());
            Assert.False(File.Exists(path));
            Assert.False(Directory.Exists(Path.GetDirectoryName(path)));
        }
        finally
        {
            Delete(root);
        }
    }

    [Fact]
    public void LegacyEightEntriesWithoutDatesSurviveAStoreRestart()
    {
        string root = NewTemporaryRoot();
        try
        {
            string path = Path.Combine(root, "leaderboard.json");
            ArcadeLeaderboard expected = ArcadeLeaderboard.Create(
                Enumerable.Range(0, 8).Select(index =>
                    new LeaderboardEntry(80_000 - index * 1_000, $"A{(char)('A' + index)} ")));
            new JsonLeaderboardStore(path).Save(expected);

            LeaderboardLoadResult result = new JsonLeaderboardStore(path).Load();

            Assert.Null(result.Warning);
            Assert.Equal(expected.Entries.ToArray(), result.Leaderboard.Entries.ToArray());
            Assert.All(result.Leaderboard.Entries, entry =>
                Assert.Null(entry.SubmittedDate));
            Assert.Empty(Directory.GetFiles(root, "*.tmp"));
        }
        finally
        {
            Delete(root);
        }
    }

    [Fact]
    public void AllFifteenEntriesAndDatesSurviveAStoreRestart()
    {
        string root = NewTemporaryRoot();
        try
        {
            string path = Path.Combine(root, "leaderboard.json");
            ArcadeLeaderboard expected = ArcadeLeaderboard.Create(
                Enumerable.Range(0, ArcadeLeaderboard.Capacity).Select(index =>
                    new LeaderboardEntry(
                        150_000 - index * 1_000,
                        $"A{(char)('A' + index % 26)} ",
                        index == 7 ? null : new DateOnly(2026, 1, 1).AddDays(index))));
            JsonLeaderboardStore store = new(path);

            store.Save(expected);
            LeaderboardLoadResult result = store.Load();

            Assert.Null(result.Warning);
            Assert.Equal(15, result.Leaderboard.Entries.Length);
            Assert.Equal(expected.Entries.ToArray(), result.Leaderboard.Entries.ToArray());
        }
        finally
        {
            Delete(root);
        }
    }

    [Fact]
    public void ExistingSavedInitialsAndDatesAreNotMigratedOrRewritten()
    {
        string root = NewTemporaryRoot();
        try
        {
            string path = Path.Combine(root, "leaderboard.json");
            ArcadeLeaderboard existing = ArcadeLeaderboard.Create(
                Enumerable.Range(0, 8).Select(index =>
                    new LeaderboardEntry(
                        80_000 - index * 1_000,
                        index == 0 ? "DJE" : index == 1 ? "SED" : "ABC",
                        index == 2 ? null : new DateOnly(2026, 12, index + 1))));
            JsonLeaderboardStore store = new(path);
            store.Save(existing);
            string originalJson = File.ReadAllText(path);

            LeaderboardLoadResult result = store.Load();

            Assert.Null(result.Warning);
            Assert.Equal(existing.Entries.ToArray(), result.Leaderboard.Entries.ToArray());
            Assert.Equal(originalJson, File.ReadAllText(path));
        }
        finally
        {
            Delete(root);
        }
    }

    [Fact]
    public void LegacyDocumentWithoutDateFieldsLoadsWithBlankDates()
    {
        string root = NewTemporaryRoot();
        try
        {
            string path = Path.Combine(root, "leaderboard.json");
            var entries = Enumerable.Range(0, 8).Select(index => new
            {
                Score = 800 - index * 100,
                Initials = "OLD"
            });
            File.WriteAllText(path, JsonSerializer.Serialize(new
            {
                Format = JsonLeaderboardStore.FormatIdentifier,
                Version = JsonLeaderboardStore.CurrentFormatVersion,
                Entries = entries
            }));

            LeaderboardLoadResult result = new JsonLeaderboardStore(path).Load();

            Assert.Null(result.Warning);
            Assert.Equal(8, result.Leaderboard.Entries.Length);
            Assert.All(result.Leaderboard.Entries, entry =>
                Assert.Null(entry.SubmittedDate));
            Assert.DoesNotContain("\"Date\"", File.ReadAllText(path),
                StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Delete(root);
        }
    }

    [Fact]
    public void SavedDateUsesRequiredEnglishUppercaseFormat()
    {
        string root = NewTemporaryRoot();
        try
        {
            string path = Path.Combine(root, "leaderboard.json");
            ArcadeLeaderboard leaderboard = ArcadeLeaderboard.Create(
            [
                new LeaderboardEntry(1_000, "NRN", new DateOnly(2026, 12, 1))
            ]);

            new JsonLeaderboardStore(path).Save(leaderboard);
            string json = File.ReadAllText(path);

            Assert.Contains("\"Date\": \"DEC-01-2026\"", json);
        }
        finally
        {
            Delete(root);
        }
    }

    [Theory]
    [InlineData("{ not json")]
    [InlineData("""{"format":"other","version":1,"entries":[]}""")]
    [InlineData("""{"format":"tempest-arcade-leaderboard","version":99,"entries":[]}""")]
    public void MalformedOrUnsupportedFileFallsBackWithoutOverwrite(string json)
    {
        string root = NewTemporaryRoot();
        try
        {
            string path = Path.Combine(root, "leaderboard.json");
            File.WriteAllText(path, json);
            JsonLeaderboardStore store = new(path);

            LeaderboardLoadResult result = store.Load();

            Assert.NotNull(result.Warning);
            Assert.Equal(8, result.Leaderboard.Entries.Length);
            Assert.Equal(json, File.ReadAllText(path));
        }
        finally
        {
            Delete(root);
        }
    }

    [Theory]
    [InlineData(-1, "AAA")]
    [InlineData(1_000_000, "AAA")]
    [InlineData(100, "A")]
    [InlineData(100, "aAA")]
    [InlineData(100, "A1A")]
    public void InvalidStoredEntryIsRejectedWithoutOverwrite(int score, string initials)
    {
        string root = NewTemporaryRoot();
        try
        {
            string path = Path.Combine(root, "leaderboard.json");
            var entries = Enumerable.Range(0, 8).Select(index => new
            {
                Score = 100 - index,
                Initials = "AAA"
            }).ToArray();
            entries[0] = new { Score = score, Initials = initials };
            string json = JsonSerializer.Serialize(new
            {
                format = JsonLeaderboardStore.FormatIdentifier,
                version = JsonLeaderboardStore.CurrentFormatVersion,
                entries
            });
            File.WriteAllText(path, json);

            LeaderboardLoadResult result = new JsonLeaderboardStore(path).Load();

            Assert.NotNull(result.Warning);
            Assert.Equal(json, File.ReadAllText(path));
        }
        finally
        {
            Delete(root);
        }
    }

    [Fact]
    public void AtomicSaveReplacesExistingFileAndLeavesNoTemporaryFile()
    {
        string root = NewTemporaryRoot();
        try
        {
            string path = Path.Combine(root, "leaderboard.json");
            File.WriteAllText(path, "old");
            JsonLeaderboardStore store = new(path);
            ArcadeLeaderboard leaderboard = ArcadeLeaderboard.CreateFactoryDefaults();

            store.Save(leaderboard);
            store.Save(leaderboard);

            Assert.DoesNotContain("old", File.ReadAllText(path));
            Assert.Empty(Directory.GetFiles(root, "*.tmp"));
            Assert.Null(store.Load().Warning);
        }
        finally
        {
            Delete(root);
        }
    }

    [Fact]
    public void NoStoreControllerDoesNotTouchGenuineUserData()
    {
        string root = NewTemporaryRoot();
        try
        {
            string path = Path.Combine(root, "UserData", "Leaderboard", "leaderboard.json");
            LeaderboardPostGameController controller = new(
                ArcadeLeaderboard.CreateFactoryDefaults());
            controller.BeginCompletedGame(50_000);
            while (controller.IsEnteringInitials)
                controller.Update(new Systems.LeaderboardInput(0, true));

            Assert.True(controller.AllowsRestart);
            Assert.False(File.Exists(path));
            Assert.False(Directory.Exists(Path.GetDirectoryName(path)));
        }
        finally
        {
            Delete(root);
        }
    }

    private static string NewTemporaryRoot()
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            "TempestLeaderboardTests",
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private static void Delete(string path)
    {
        if (Directory.Exists(path))
            Directory.Delete(path, recursive: true);
    }
}
