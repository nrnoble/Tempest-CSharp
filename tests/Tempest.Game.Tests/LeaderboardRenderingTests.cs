using System.Numerics;
using Raylib_cs;
using Tempest.Game.Leaderboard;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class LeaderboardRenderingTests
{
    [Fact]
    public void ScreenRendersWithoutGameplayAndCoversFifteenFiniteRows()
    {
        LeaderboardScreenModel model = new(
            LeaderboardScreenPhase.Display,
            ArcadeLeaderboard.CreateFactoryDefaults(),
            null,
            0,
            "   ",
            0);

        LeaderboardVectorLine[] lines = LeaderboardVectorRenderer.Render(model).ToArray();

        Assert.NotEmpty(lines);
        Assert.Contains(lines, line => line.Color == Color.Red);
        Assert.Contains(lines, line => line.Color == Color.Blue);
        Assert.All(lines, line =>
        {
            Assert.True(float.IsFinite(line.Start.X));
            Assert.True(float.IsFinite(line.Start.Y));
            Assert.True(float.IsFinite(line.End.X));
            Assert.True(float.IsFinite(line.End.Y));
            Assert.InRange(line.Start.X, 0, DisplayConfiguration.PortraitLogicalWidth);
            Assert.InRange(line.End.X, 0, DisplayConfiguration.PortraitLogicalWidth);
            Assert.InRange(line.Start.Y, 0, DisplayConfiguration.PortraitLogicalHeight);
            Assert.InRange(line.End.Y, 0, DisplayConfiguration.PortraitLogicalHeight);
        });
    }

    [Fact]
    public void DisplayUsesCompactArcadeTextAndFifteenPeriodRanks()
    {
        LeaderboardScreenModel model = new(
            LeaderboardScreenPhase.Display,
            ArcadeLeaderboard.CreateFactoryDefaults(),
            null,
            0,
            "   ",
            24_265);

        LeaderboardVectorLine[] lines = LeaderboardVectorRenderer.Render(model).ToArray();

        Assert.Contains(lines, line => line.Text == " 10101 EJD");
        Assert.Contains(lines, line => line.Text == "24265");
        Assert.Contains(lines, line => line.Text == "PRESS START");
        Assert.Contains(lines, line => line.Text == "HIGH SCORES");
        Assert.Contains(lines, line => line.Text == "BONUS EVERY 20000");
        Assert.DoesNotContain(lines, line => line.Text == "1 PLAYER");
        Assert.DoesNotContain(lines, line => line.Text == "PRESS R TO RESTART");
        Assert.DoesNotContain(lines, line => line.Text == "CREDITS 1");
        Assert.Equal(
            Enumerable.Range(1, 15).Select(rank => $"{rank}."),
            lines.Select(line => line.Text)
                .Where(text => text.EndsWith(".", StringComparison.Ordinal) &&
                    int.TryParse(text[..^1], out _))
                .Distinct());

        (Vector2 Min, Vector2 Max) heading = GetBounds(lines, "HIGH SCORES");
        (Vector2 Min, Vector2 Max) firstRow = GetBounds(lines, "1.");
        (Vector2 Min, Vector2 Max) lastRow = GetBounds(lines, "15.");
        LeaderboardVectorLine[] rowLines = lines
            .Where(line => line.Color == Color.Blue)
            .ToArray();
        Assert.InRange(heading.Max.X - heading.Min.X, 200, 320);
        Assert.True(heading.Max.Y < firstRow.Min.Y);
        Assert.True(lastRow.Max.Y < 600);
        Assert.True(rowLines.Max(line => line.End.X) -
            rowLines.Min(line => line.Start.X) < 430);
    }

    [Fact]
    public void EnteredScoreUsesAcceptedGameplayDigitGeometryScaleAndAnchor()
    {
        LeaderboardScreenModel model = new(
            LeaderboardScreenPhase.Display,
            ArcadeLeaderboard.CreateFactoryDefaults(),
            null,
            0,
            "   ",
            0);
        AtariHudCalibrationOptions calibration = new();
        AtariHudLine[] expected = AtariHudVector.RenderGameplayScore(
            0,
            calibration.ResolvedScoreRight,
            134 + AtariHudVector.DigitHeight * calibration.ResolvedScoreScale,
            calibration.ResolvedScoreScale,
            AtariHudVector.ScoreColor).ToArray();

        LeaderboardVectorLine[] actual = LeaderboardVectorRenderer.Render(model)
            .Where(line => line.Text == "0")
            .ToArray();

        Assert.NotEmpty(actual);
        Assert.Equal(expected.Length, actual.Length);
        for (int index = 0; index < expected.Length; index++)
        {
            Assert.Equal(expected[index].Start, actual[index].Start);
            Assert.Equal(expected[index].End, actual[index].End);
            Assert.Equal(expected[index].Color, actual[index].Color);
        }
        Assert.Equal(calibration.ResolvedScoreRight,
            actual.Max(line => MathF.Max(line.Start.X, line.End.X)), precision: 3);
    }

    [Fact]
    public void DisplayAndInitialsEntryKeepSameEnteredScorePresentationAndRows()
    {
        ArcadeLeaderboard original = ArcadeLeaderboard.CreateFactoryDefaults();
        Assert.True(original.TryInsert(141_925, "NRN",
            out ArcadeLeaderboard leaderboard, out int rank));
        LeaderboardScreenModel display = new(
            LeaderboardScreenPhase.Display,
            leaderboard,
            null,
            0,
            "   ",
            141_925);
        LeaderboardScreenModel initials = display with
        {
            Phase = LeaderboardScreenPhase.EnteringInitials,
            HighlightedRank = rank,
            CursorIndex = 0,
            Initials = "NRN"
        };
        LeaderboardVectorLine[] displayLines =
            LeaderboardVectorRenderer.Render(display).ToArray();
        LeaderboardVectorLine[] initialsLines =
            LeaderboardVectorRenderer.Render(initials).ToArray();

        Assert.Equal(
            displayLines.Where(line =>
                line.Text == "141925" && line.Color == AtariHudVector.ScoreColor),
            initialsLines.Where(line =>
                line.Text == "141925" && line.Color == AtariHudVector.ScoreColor));
        for (int index = 0; index < leaderboard.Entries.Length; index++)
        {
            LeaderboardEntry entry = leaderboard.Entries[index];
            bool selected = index == rank;
            LeaderboardVectorLine[] expectedRow =
                LeaderboardVectorRenderer.RenderPresentationRow(
                    index, entry.Score, entry.Initials, selected).ToArray();
            Color expectedRankColor = selected ? Color.White : Color.Blue;
            float rowTop = 274 + index * 22;
            LeaderboardVectorLine[] actualRow = initialsLines
                .Where(line =>
                    line.Color == expectedRankColor &&
                    MathF.Max(line.Start.Y, line.End.Y) >= rowTop &&
                    MathF.Min(line.Start.Y, line.End.Y) <= rowTop + 16 &&
                    (line.Text == $"{index + 1}." ||
                     line.Text == entry.Initials ||
                     line.Text == entry.Score.ToString(
                         System.Globalization.CultureInfo.InvariantCulture)))
                .ToArray();

            Assert.Equal(expectedRow, actualRow);
        }
    }

    [Fact]
    public void InitialsEntryHighlightsQualifyingRowAndCurrentCharacter()
    {
        ArcadeLeaderboard original = ArcadeLeaderboard.CreateFactoryDefaults();
        Assert.True(original.TryInsert(50_000, "ABC",
            out ArcadeLeaderboard leaderboard, out int rank));
        LeaderboardScreenModel model = new(
            LeaderboardScreenPhase.EnteringInitials,
            leaderboard,
            rank,
            1,
            "ABC",
            50_000);

        LeaderboardVectorLine[] lines = LeaderboardVectorRenderer.Render(model).ToArray();

        Assert.Contains(lines, line => line.Color == Color.White);
        Assert.Contains(lines, line => line.Color == Color.Yellow);
        Assert.Contains(lines, line =>
            MathF.Abs(line.Start.Y - line.End.Y) < 0.001f &&
            line.Start.X < line.End.X);
    }

    [Fact]
    public void DatedRowsAlignConsistentlyAndMissingDatesRemainBlank()
    {
        ArcadeLeaderboard leaderboard = ArcadeLeaderboard.Create(
        [
            new LeaderboardEntry(12_000, "NRN", new DateOnly(2026, 12, 1)),
            new LeaderboardEntry(2_000, "OLD")
        ]);
        LeaderboardScreenModel model = new(
            LeaderboardScreenPhase.Display,
            leaderboard,
            null,
            0,
            "   ",
            0);

        LeaderboardVectorLine[] lines =
            LeaderboardVectorRenderer.Render(model).ToArray();

        Assert.Contains(lines, line => line.Text == "DEC-01-2026");
        Assert.DoesNotContain(lines, line =>
            line.Text is "UNKNOWN" or "--- -- ----");
        Assert.Equal(
            GetBounds(lines, "DEC-01-2026").Min.Y,
            GetBounds(lines, "NRN").Min.Y,
            precision: 3);
    }

    [Fact]
    public void VectorFontSupportsEveryLeaderboardInitial()
    {
        for (char character = 'A'; character <= 'Z'; character++)
        {
            List<Vector2> points = [];
            VectorFont.DrawText(character.ToString(), Vector2.Zero, 1,
                (start, end) =>
                {
                    points.Add(start);
                    points.Add(end);
                });
            Assert.NotEmpty(points);
        }
    }

    [Fact]
    public void RowsUseOneCommonRightEdgeForFiveSixAndSevenDigitScores()
    {
        (int Score, string Initials)[] values =
        [
            (99_999, "NRN"),
            (100_000, "ABC"),
            (141_925, "DEF"),
            (999_999, "GHI"),
            (9_999_999, "XYZ")
        ];
        LeaderboardVectorLine[][] rows = values
            .Select((value, index) =>
                LeaderboardVectorRenderer.RenderPresentationRow(
                    index,
                    value.Score,
                    value.Initials).ToArray())
            .ToArray();

        float[] rightEdges = rows.Select((row, index) =>
            GetBounds(row, values[index].Score.ToString(
                System.Globalization.CultureInfo.InvariantCulture)).Max.X).ToArray();

        Assert.All(rightEdges, right => Assert.Equal(rightEdges[0], right, precision: 3));
        Assert.All(rows, row => Assert.All(row, line =>
        {
            Assert.InRange(line.Start.X, 0, DisplayConfiguration.PortraitLogicalWidth);
            Assert.InRange(line.End.X, 0, DisplayConfiguration.PortraitLogicalWidth);
        }));
        Assert.All(rows, row =>
            Assert.Contains(row, line => line.Color == Color.Blue));
        Assert.All(rows, row => Assert.True(
            GetBounds(row, row.First().Text).Min.X > 0));
        for (int index = 0; index < rows.Length; index++)
        {
            Assert.True(GetBounds(
                rows[index],
                values[index].Score.ToString(
                    System.Globalization.CultureInfo.InvariantCulture)).Min.X > 250);
        }
    }

    [Fact]
    public void SevenDigitScoreHasTwoCharacterInitialsGapAndStableRowLayout()
    {
        LeaderboardVectorLine[] lines =
            LeaderboardVectorRenderer.RenderPresentationRow(
                0, 9_999_999, "WWW").ToArray();
        (Vector2 Min, Vector2 Max) initials = GetBounds(lines, "WWW");
        (Vector2 Min, Vector2 Max) score = GetBounds(lines, "9999999");
        (Vector2 Min, Vector2 Max) rank = GetBounds(lines, "1.");

        Assert.Equal(131.55f, rank.Min.X, precision: 3);
        Assert.Equal(180, initials.Min.X, precision: 3);
        Assert.True(score.Min.X - initials.Max.X >=
            2 * VectorFont.CharacterAdvance * 1.55f);
        Assert.True(score.Max.X < DisplayConfiguration.PortraitLogicalWidth);
    }

    [Fact]
    public void DisplayAndInitialsEntryShareCorrectedScoreAlignment()
    {
        ArcadeLeaderboard original = ArcadeLeaderboard.CreateFactoryDefaults();
        Assert.True(original.TryInsert(141_925, "NRN",
            out ArcadeLeaderboard leaderboard, out int rank));
        LeaderboardScreenModel display = new(
            LeaderboardScreenPhase.Display,
            leaderboard,
            null,
            0,
            "   ",
            141_925);
        LeaderboardScreenModel initials = display with
        {
            Phase = LeaderboardScreenPhase.EnteringInitials,
            HighlightedRank = rank,
            CursorIndex = 0,
            Initials = "NRN"
        };

        float displayRight =
            GetBounds(LeaderboardVectorRenderer.Render(display), "141925").Max.X;
        float initialsRight =
            GetBounds(LeaderboardVectorRenderer.Render(initials), "141925").Max.X;

        Assert.Equal(displayRight, initialsRight, precision: 3);
    }

    [Fact]
    public void HudUsesInjectedPersistedHighScoreAndInitials()
    {
        TempestGame game = new();
        LeaderboardEntry entry = new(123_456, "ZED");

        AtariHudLine[] lines = AtariHudVector.Render(
            game,
            new AtariHudCalibrationOptions(),
            entry).ToArray();

        Assert.Contains(lines, line => line.Color == AtariHudVector.HighScoreColor);
        Assert.Contains(lines, line => line.Color == AtariHudVector.InitialsColor);
        Assert.NotEqual(
            AtariHudVector.Render(game, new AtariHudCalibrationOptions(),
                new LeaderboardEntry(111_111, "AAA")),
            lines);
    }

    private static (Vector2 Min, Vector2 Max) GetBounds(
        IReadOnlyList<LeaderboardVectorLine> lines,
        string text)
    {
        LeaderboardVectorLine[] selected = lines
            .Where(line => line.Text == text)
            .ToArray();
        Assert.NotEmpty(selected);
        return (
            new Vector2(
                selected.Min(line => MathF.Min(line.Start.X, line.End.X)),
                selected.Min(line => MathF.Min(line.Start.Y, line.End.Y))),
            new Vector2(
                selected.Max(line => MathF.Max(line.Start.X, line.End.X)),
                selected.Max(line => MathF.Max(line.Start.Y, line.End.Y))));
    }
}
