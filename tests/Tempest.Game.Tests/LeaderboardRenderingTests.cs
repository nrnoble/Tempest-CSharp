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
    public void ScreenRendersWithoutGameplayAndCoversEightFiniteRows()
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
    public void DisplayUsesCompactArcadeTextAndEightPeriodRanks()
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
            Enumerable.Range(1, 8).Select(rank => $"{rank}."),
            lines.Select(line => line.Text)
                .Where(text => text.Length is 2 &&
                    text[0] is >= '1' and <= '8' && text[1] == '.')
                .Distinct());

        (Vector2 Min, Vector2 Max) heading = GetBounds(lines, "HIGH SCORES");
        (Vector2 Min, Vector2 Max) firstRow = GetBounds(lines, "1.");
        (Vector2 Min, Vector2 Max) lastRow = GetBounds(lines, "8.");
        LeaderboardVectorLine[] rowLines = lines
            .Where(line => line.Color == Color.Blue)
            .ToArray();
        Assert.InRange(heading.Max.X - heading.Min.X, 200, 320);
        Assert.True(heading.Max.Y < firstRow.Min.Y);
        Assert.True(lastRow.Max.Y < 500);
        Assert.True(rowLines.Max(line => line.End.X) -
            rowLines.Min(line => line.Start.X) < 230);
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
