using System.Globalization;
using System.Numerics;
using Raylib_cs;
using Tempest.Game.Leaderboard;
using Tempest.Game.Systems;

namespace Tempest.Game.Rendering;

public readonly record struct LeaderboardVectorLine(
    Vector2 Start,
    Vector2 End,
    Color Color,
    string Text = "");

public static class LeaderboardVectorRenderer
{
    private const float RowStartY = 274;
    private const float RowAdvance = 28;
    private const float RowScale = 2.2f;
    private const float EnteredScoreTopY = 134;
    private const float RankStartX = 208;
    private const float InitialsStartX = 240;
    private const float ScoreStartX = 310;
    private static readonly float ScoreColumnRightX =
        ScoreStartX +
        2 * VectorFont.CharacterAdvance * RowScale +
        VectorFont.GetVisibleRight("999999", RowScale);
    private static readonly Color TitleColor = Color.Red;
    private static readonly Color RowColor = Color.Blue;
    private static readonly Color HighlightColor = Color.White;
    private static readonly Color InformationColor = Color.Green;
    private static readonly Color PromptColor = CyclePaletteResolver.Cyan;
    private static readonly Color CursorColor = Color.Yellow;

    public static IReadOnlyList<LeaderboardVectorLine> Render(
        LeaderboardScreenModel model)
    {
        if (model.Phase == LeaderboardScreenPhase.Hidden)
            return [];
        if (model.Leaderboard.Entries.Length != ArcadeLeaderboard.Capacity)
            throw new ArgumentException(
                "The leaderboard screen requires exactly eight entries.",
                nameof(model));

        List<LeaderboardVectorLine> lines = [];
        LeaderboardEntry highScore = model.Leaderboard.TopEntry;
        AddCentered(lines, $"{new string(AtariHudVector.FormatFixedSixPositionScore(highScore.Score))} {highScore.Initials}",
            new Vector2(DisplayConfiguration.PortraitLogicalWidth / 2f, 120), 2.05f,
            InformationColor);
        AtariHudCalibrationOptions gameplayScoreDefaults = new();
        float enteredScoreBaselineY = EnteredScoreTopY +
            AtariHudVector.DigitHeight * gameplayScoreDefaults.ResolvedScoreScale;
        foreach (AtariHudLine line in AtariHudVector.RenderGameplayScore(
            model.EnteredScore,
            gameplayScoreDefaults.ResolvedScoreRight,
            enteredScoreBaselineY,
            gameplayScoreDefaults.ResolvedScoreScale,
            AtariHudVector.ScoreColor))
        {
            lines.Add(new LeaderboardVectorLine(
                line.Start,
                line.End,
                line.Color,
                AtariHudVector.FormatGameplayScore(model.EnteredScore)));
        }
        AddCentered(lines, "PRESS START",
            new Vector2(DisplayConfiguration.PortraitLogicalWidth / 2f, 157), 2.1f,
            TitleColor);
        AddCentered(lines, "HIGH SCORES",
            new Vector2(DisplayConfiguration.PortraitLogicalWidth / 2f, 230), 4.25f,
            TitleColor);

        for (int index = 0; index < ArcadeLeaderboard.Capacity; index++)
        {
            LeaderboardEntry entry = model.Leaderboard.Entries[index];
            Color color = model.HighlightedRank == index ? HighlightColor : RowColor;
            AddRow(lines, index, entry.Score, entry.Initials, color);
        }

        if (model.Phase == LeaderboardScreenPhase.EnteringInitials)
        {
            AddCentered(lines, "ENTER YOUR INITIALS",
                new Vector2(DisplayConfiguration.PortraitLogicalWidth / 2f, 645), 2.4f,
                PromptColor);
            AddCentered(lines, "SPIN KNOB TO CHANGE",
                new Vector2(DisplayConfiguration.PortraitLogicalWidth / 2f, 690), 1.8f,
                InformationColor);
            AddCentered(lines, "PRESS FIRE TO SELECT",
                new Vector2(DisplayConfiguration.PortraitLogicalWidth / 2f, 725), 1.8f,
                Color.Yellow);
            if (model.HighlightedRank is int rank && model.CursorIndex is >= 0 and < 3)
            {
                float x = InitialsStartX + model.CursorIndex * 6 * RowScale;
                float y = RowStartY + rank * RowAdvance + 7 * RowScale + 5;
                lines.Add(new LeaderboardVectorLine(
                    new Vector2(x, y),
                    new Vector2(x + 5 * RowScale, y),
                    CursorColor));
            }
        }
        else
        {
            AddCentered(lines,
                BonusLifeConfiguration.GetLeaderboardMessage(model.BonusLifeInterval),
                new Vector2(DisplayConfiguration.PortraitLogicalWidth / 2f, 719), 2.4f,
                PromptColor);
        }

        return lines;
    }

    public static IReadOnlyList<LeaderboardVectorLine> RenderPresentationRow(
        int rank,
        int score,
        string initials,
        bool highlighted = false)
    {
        if (rank is < 0 or >= ArcadeLeaderboard.Capacity)
            throw new ArgumentOutOfRangeException(nameof(rank));
        if (score < 0)
            throw new ArgumentOutOfRangeException(nameof(score));
        if (!LeaderboardEntry.AreInitialsValid(initials))
            throw new ArgumentException("Initials must be a valid three-character field.",
                nameof(initials));

        List<LeaderboardVectorLine> lines = [];
        AddRow(
            lines,
            rank,
            score,
            initials,
            highlighted ? HighlightColor : RowColor);
        return lines;
    }

    public static void Draw(
        LeaderboardScreenModel model,
        Action? beforeEndDrawing = null)
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        Raylib.BeginScissorMode(
            DisplayConfiguration.PortraitViewportLeft,
            0,
            DisplayConfiguration.PortraitViewportWidth,
            DisplayConfiguration.PortraitViewportHeight);
        Raylib.BeginMode2D(DisplayConfiguration.ExperimentalPortraitHudCamera);
        foreach (LeaderboardVectorLine line in Render(model))
            Raylib.DrawLineV(line.Start, line.End, line.Color);
        Raylib.EndMode2D();
        Raylib.EndScissorMode();
        beforeEndDrawing?.Invoke();
        Raylib.EndDrawing();
    }

    private static void AddCentered(
        List<LeaderboardVectorLine> lines,
        string text,
        Vector2 center,
        float scale,
        Color color) =>
        VectorFont.DrawCenteredText(
            text,
            center,
            scale,
            (start, end) => lines.Add(new(start, end, color, text)));

    private static void AddText(
        List<LeaderboardVectorLine> lines,
        string text,
        Vector2 position,
        float scale,
        Color color) =>
        VectorFont.DrawText(
            text,
            position,
            scale,
            (start, end) => lines.Add(new(start, end, color, text)));

    private static void AddRow(
        List<LeaderboardVectorLine> lines,
        int rank,
        int score,
        string initials,
        Color color)
    {
        float y = RowStartY + rank * RowAdvance;
        AddText(lines, $"{rank + 1}.", new Vector2(RankStartX, y), RowScale, color);
        AddText(lines, initials, new Vector2(InitialsStartX, y), RowScale, color);
        AddRightAlignedText(
            lines,
            score.ToString(CultureInfo.InvariantCulture),
            new Vector2(ScoreColumnRightX, y),
            RowScale,
            color);
    }

    private static void AddRightAlignedText(
        List<LeaderboardVectorLine> lines,
        string text,
        Vector2 rightPosition,
        float scale,
        Color color) =>
        VectorFont.DrawRightAlignedText(
            text,
            rightPosition,
            scale,
            (start, end) => lines.Add(new(start, end, color, text)));
}
