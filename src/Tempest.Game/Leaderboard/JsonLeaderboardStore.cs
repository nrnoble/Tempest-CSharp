using System.Globalization;
using System.Security;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tempest.Game.Leaderboard;

public sealed class JsonLeaderboardStore : ILeaderboardStore
{
    public const string FormatIdentifier = "tempest-arcade-leaderboard";
    public const int CurrentFormatVersion = 1;

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    public JsonLeaderboardStore(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        Path = System.IO.Path.GetFullPath(path);
    }

    public string Path { get; }

    public LeaderboardLoadResult Load()
    {
        if (!File.Exists(Path))
            return new(ArcadeLeaderboard.CreateFactoryDefaults(), null);

        try
        {
            string json = File.ReadAllText(Path);
            LeaderboardDocument document =
                JsonSerializer.Deserialize<LeaderboardDocument>(json, SerializerOptions) ??
                throw new JsonException("The leaderboard file is empty.");
            if (document.Format != FormatIdentifier)
                throw new InvalidDataException(
                    $"Unsupported leaderboard format '{document.Format}'.");
            if (document.Version != CurrentFormatVersion)
                throw new InvalidDataException(
                    $"Unsupported leaderboard version {document.Version}.");
            if (document.Entries is not { Length: <= ArcadeLeaderboard.Capacity })
                throw new InvalidDataException(
                    $"The leaderboard cannot contain more than {ArcadeLeaderboard.Capacity} entries.");

            LeaderboardEntry[] entries = document.Entries.Select((entry, index) =>
            {
                if (entry is null)
                    throw new InvalidDataException(
                        $"Leaderboard entry {index + 1} is missing.");
                if (entry.Initials is null)
                    throw new InvalidDataException(
                        $"Leaderboard entry {index + 1} is missing initials.");
                try
                {
                    DateOnly? submittedDate = null;
                    if (entry.Date is not null)
                    {
                        if (!DateOnly.TryParseExact(
                                entry.Date,
                                "MMM-dd-yyyy",
                                CultureInfo.InvariantCulture,
                                DateTimeStyles.None,
                                out DateOnly parsedDate) ||
                            !string.Equals(
                                entry.Date,
                                LeaderboardEntry.FormatSubmittedDate(parsedDate),
                                StringComparison.Ordinal))
                        {
                            throw new InvalidDataException(
                                $"Leaderboard entry {index + 1} has an invalid date.");
                        }

                        submittedDate = parsedDate;
                    }

                    return new LeaderboardEntry(
                        entry.Score,
                        entry.Initials,
                        submittedDate);
                }
                catch (Exception exception) when (
                    exception is ArgumentException or ArgumentOutOfRangeException)
                {
                    throw new InvalidDataException(
                        $"Leaderboard entry {index + 1} is invalid: {exception.Message}",
                        exception);
                }
            }).ToArray();

            return new(ArcadeLeaderboard.Create(entries), null);
        }
        catch (Exception exception) when (
            exception is JsonException or IOException or UnauthorizedAccessException or
            NotSupportedException or SecurityException or InvalidDataException or
            ArgumentException)
        {
            return new(
                ArcadeLeaderboard.CreateFactoryDefaults(),
                $"Leaderboard could not be loaded; factory entries are active and the existing file was not changed. {exception.Message}");
        }
    }

    public void Save(ArcadeLeaderboard leaderboard)
    {
        ArgumentNullException.ThrowIfNull(leaderboard);
        string? directory = System.IO.Path.GetDirectoryName(Path) ??
            throw new InvalidOperationException(
                "The leaderboard path must include a directory.");
        Directory.CreateDirectory(directory);

        LeaderboardDocument document = new()
        {
            Format = FormatIdentifier,
            Version = CurrentFormatVersion,
            Entries = leaderboard.Entries.Select(entry => new StoredLeaderboardEntry
            {
                Score = entry.Score,
                Initials = entry.Initials,
                Date = entry.SubmittedDate is { } submittedDate
                    ? LeaderboardEntry.FormatSubmittedDate(submittedDate)
                    : null
            }).ToArray()
        };
        byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(document, SerializerOptions);
        string temporaryPath =
            $"{Path}.{Guid.NewGuid():N}.tmp";
        bool temporaryFileCreated = false;
        try
        {
            using (FileStream stream = new(
                temporaryPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None))
            {
                temporaryFileCreated = true;
                stream.Write(bytes);
                stream.Flush(flushToDisk: true);
            }

            File.Move(temporaryPath, Path, overwrite: true);
            temporaryFileCreated = false;
        }
        finally
        {
            if (temporaryFileCreated && File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    private sealed class LeaderboardDocument
    {
        public required string? Format { get; init; }
        public required int Version { get; init; }
        public required StoredLeaderboardEntry?[]? Entries { get; init; }
    }

    private sealed class StoredLeaderboardEntry
    {
        public required int Score { get; init; }
        public required string? Initials { get; init; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Date { get; init; }
    }
}
