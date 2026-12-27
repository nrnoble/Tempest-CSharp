using System.Numerics;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class VectorFontTests
{
    [Fact]
    public void AvoidSpikesTextUsesDeterministicSharedVectorGlyphsAtTheRequestedSizeAndCenter()
    {
        const string text = "AVOID SPIKES";
        Vector2 center = new(400, 288);
        const float scale = 8;
        List<(Vector2 Start, Vector2 End)> first = [];
        List<(Vector2 Start, Vector2 End)> second = [];

        VectorFont.DrawCenteredText(text, center, scale, (start, end) => first.Add((start, end)));
        VectorFont.DrawCenteredText(text, center, scale, (start, end) => second.Add((start, end)));

        Assert.Equal(59, first.Count);
        Assert.NotEmpty(first);
        Assert.Equal(first, second);
        Vector2[] points = first.SelectMany(line => new[] { line.Start, line.End }).ToArray();
        Assert.Equal(center, BoundsCenter(points));
        Assert.Equal(new Vector2(552, 56), BoundsSize(points));
        Assert.All(points, point =>
        {
            Assert.True(float.IsFinite(point.X));
            Assert.True(float.IsFinite(point.Y));
        });
    }

    [Fact]
    public void GameOverKeepsItsExistingGlyphGeometryScaleAndCenterThroughTheSharedPath()
    {
        Vector2 center = new(400, 300);
        List<(Vector2 Start, Vector2 End)> gameOver = [];
        List<(Vector2 Start, Vector2 End)> sharedPath = [];

        VectorFont.DrawGameOver(center, 4, (start, end) => gameOver.Add((start, end)));
        VectorFont.DrawCenteredText("GAME OVER", center, 4,
            (start, end) => sharedPath.Add((start, end)));

        Assert.Equal(44, gameOver.Count);
        Assert.Equal(gameOver, sharedPath);
        Vector2[] points = gameOver.SelectMany(line => new[] { line.Start, line.End }).ToArray();
        Assert.Equal(center, BoundsCenter(points));
        Assert.Equal(new Vector2(204, 28), BoundsSize(points));
    }

    [Fact]
    public void PlaybackStatusDigitsAndSlashUseDeterministicVectorGlyphs()
    {
        const string text = "PAUSED  4820 / 7260";
        Vector2 center = new(400, 570);
        List<(Vector2 Start, Vector2 End)> first = [];
        List<(Vector2 Start, Vector2 End)> second = [];

        VectorFont.DrawCenteredText(text, center, 2,
            (start, end) => first.Add((start, end)));
        VectorFont.DrawCenteredText(text, center, 2,
            (start, end) => second.Add((start, end)));

        Assert.NotEmpty(first);
        Assert.Equal(first, second);
        Assert.Equal(center, BoundsCenter(
            first.SelectMany(line => new[] { line.Start, line.End })));
    }

    [Theory]
    [InlineData("Speed: 100%")]
    [InlineData("Lives: 5")]
    public void MixedCaseDiagnosticTextUsesEveryLetterAndPunctuationGlyph(string mixedCase)
    {
        List<(Vector2 Start, Vector2 End)> actual = [];
        List<(Vector2 Start, Vector2 End)> uppercase = [];

        VectorFont.DrawText(mixedCase, Vector2.Zero, 2,
            (start, end) => actual.Add((start, end)));
        VectorFont.DrawText(mixedCase.ToUpperInvariant(), Vector2.Zero, 2,
            (start, end) => uppercase.Add((start, end)));

        Assert.NotEmpty(actual);
        Assert.Equal(uppercase, actual);
        Assert.Equal(
            VectorFont.GetVisibleRight(mixedCase.ToUpperInvariant()),
            VectorFont.GetVisibleRight(mixedCase));
        Assert.Equal(
            VectorFont.GetVisibleRight(mixedCase, 2),
            actual.Max(line => MathF.Max(line.Start.X, line.End.X)));
        if (mixedCase.EndsWith('%'))
            Assert.True(
                VectorFont.GetVisibleRight(mixedCase.ToUpperInvariant(), 2) >
                VectorFont.GetVisibleRight(mixedCase[..^1], 2));
    }

    private static Vector2 BoundsCenter(IEnumerable<Vector2> points)
    {
        Vector2[] values = points.ToArray();
        return new Vector2(
            (values.Min(point => point.X) + values.Max(point => point.X)) / 2,
            (values.Min(point => point.Y) + values.Max(point => point.Y)) / 2);
    }

    private static Vector2 BoundsSize(IEnumerable<Vector2> points)
    {
        Vector2[] values = points.ToArray();
        return new Vector2(
            values.Max(point => point.X) - values.Min(point => point.X),
            values.Max(point => point.Y) - values.Min(point => point.Y));
    }
}
