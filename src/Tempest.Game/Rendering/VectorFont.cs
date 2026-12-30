using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace Tempest.Game.Rendering;

public static class VectorFont
{
    public const float CharacterAdvance = 6;
    public const float SpaceAdvance = 4;

    private static readonly IReadOnlyDictionary<char, Vector2[][]> GlyphStrokes =
        new Dictionary<char, Vector2[][]>
        {
            ['G'] =
            [
                [new(5, 1), new(4, 0), new(1, 0), new(0, 1), new(0, 6), new(1, 7), new(4, 7), new(5, 6), new(5, 4)],
                [new(5, 4), new(3, 4)]
            ],
            ['A'] =
            [
                [new(0, 7), new(0, 1), new(1, 0), new(4, 0), new(5, 1), new(5, 7)],
                [new(0, 4), new(5, 4)]
            ],
            ['B'] =
            [
                [new(0, 0), new(4, 0), new(5, 1), new(5, 2.5f), new(4, 3.5f),
                    new(0, 3.5f)],
                [new(0, 0), new(0, 7), new(4, 7), new(5, 6), new(5, 4.5f),
                    new(4, 3.5f)]
            ],
            ['C'] =
            [
                [new(5, 1), new(4, 0), new(1, 0), new(0, 1), new(0, 6),
                    new(1, 7), new(4, 7), new(5, 6)]
            ],
            ['M'] =
            [
                [new(0, 7), new(0, 0), new(2.5f, 3), new(5, 0), new(5, 7)]
            ],
            ['E'] =
            [
                [new(5, 0), new(0, 0), new(0, 7), new(5, 7)],
                [new(0, 3.5f), new(4, 3.5f)]
            ],
            ['F'] =
            [
                [new(5, 0), new(0, 0), new(0, 7)],
                [new(0, 3.5f), new(4, 3.5f)]
            ],
            ['O'] =
            [
                [new(1, 0), new(4, 0), new(5, 1), new(5, 6), new(4, 7), new(1, 7), new(0, 6), new(0, 1), new(1, 0)]
            ],
            ['V'] =
            [
                [new(0, 0), new(2.5f, 7), new(5, 0)]
            ],
            ['R'] =
            [
                [new(0, 7), new(0, 0), new(4, 0), new(5, 1), new(5, 2), new(4, 3), new(0, 3)],
                [new(3, 3), new(5, 7)]
            ],
            ['I'] =
            [
                [new(0, 0), new(5, 0)],
                [new(2.5f, 0), new(2.5f, 7)],
                [new(0, 7), new(5, 7)]
            ],
            ['H'] =
            [
                [new(0, 0), new(0, 7)],
                [new(5, 0), new(5, 7)],
                [new(0, 3.5f), new(5, 3.5f)]
            ],
            ['J'] =
            [
                [new(5, 0), new(5, 6), new(4, 7), new(1, 7), new(0, 6), new(0, 5)]
            ],
            ['D'] =
            [
                [new(0, 0), new(3, 0), new(5, 1), new(5, 6), new(4, 7), new(0, 7), new(0, 0)]
            ],
            ['S'] =
            [
                [new(5, 0), new(1, 0), new(0, 1), new(0, 2.5f), new(1, 3.5f),
                    new(4, 3.5f), new(5, 4.5f), new(5, 6), new(4, 7), new(0, 7)]
            ],
            ['P'] =
            [
                [new(0, 7), new(0, 0), new(4, 0), new(5, 1), new(5, 2), new(4, 3), new(0, 3)]
            ],
            ['K'] =
            [
                [new(0, 0), new(0, 7)],
                [new(5, 0), new(0, 3.5f), new(5, 7)]
            ],
            ['L'] =
            [
                [new(0, 0), new(0, 7), new(5, 7)]
            ],
            ['N'] =
            [
                [new(0, 7), new(0, 0), new(5, 7), new(5, 0)]
            ],
            ['Q'] =
            [
                [new(1, 0), new(4, 0), new(5, 1), new(5, 6), new(4, 7),
                    new(1, 7), new(0, 6), new(0, 1), new(1, 0)],
                [new(3, 5), new(5.5f, 7.5f)]
            ],
            ['T'] =
            [
                [new(0, 0), new(5, 0)],
                [new(2.5f, 0), new(2.5f, 7)]
            ],
            ['U'] =
            [
                [new(0, 0), new(0, 6), new(1, 7), new(4, 7), new(5, 6), new(5, 0)]
            ],
            ['W'] =
            [
                [new(0, 0), new(1.25f, 7), new(2.5f, 3.5f), new(3.75f, 7), new(5, 0)]
            ],
            ['X'] =
            [
                [new(0, 0), new(5, 7)],
                [new(5, 0), new(0, 7)]
            ],
            ['Y'] =
            [
                [new(0, 0), new(2.5f, 3.5f), new(5, 0)],
                [new(2.5f, 3.5f), new(2.5f, 7)]
            ],
            ['Z'] =
            [
                [new(0, 0), new(5, 0), new(0, 7), new(5, 7)]
            ],
            ['-'] =
            [
                [new(0, 3.5f), new(5, 3.5f)]
            ],
            ['0'] =
            [
                [new(1, 0), new(4, 0), new(5, 1), new(5, 6), new(4, 7),
                    new(1, 7), new(0, 6), new(0, 1), new(1, 0)]
            ],
            ['1'] =
            [
                [new(1, 1), new(2.5f, 0), new(2.5f, 7)],
                [new(1, 7), new(4, 7)]
            ],
            ['2'] =
            [
                [new(0, 1), new(1, 0), new(4, 0), new(5, 1), new(5, 2),
                    new(0, 6), new(0, 7), new(5, 7)]
            ],
            ['3'] =
            [
                [new(0, 0), new(4, 0), new(5, 1), new(4, 3.5f),
                    new(5, 6), new(4, 7), new(0, 7)],
                [new(1, 3.5f), new(4, 3.5f)]
            ],
            ['4'] =
            [
                [new(4, 7), new(4, 0), new(0, 4), new(5, 4)]
            ],
            ['5'] =
            [
                [new(5, 0), new(0, 0), new(0, 3.5f), new(4, 3.5f),
                    new(5, 4.5f), new(5, 6), new(4, 7), new(0, 7)]
            ],
            ['6'] =
            [
                [new(4, 0), new(1, 0), new(0, 1), new(0, 6),
                    new(1, 7), new(4, 7), new(5, 6), new(5, 5),
                    new(4, 4), new(0, 4)]
            ],
            ['7'] =
            [
                [new(0, 0), new(5, 0), new(2, 7)]
            ],
            ['8'] =
            [
                [new(1, 0), new(4, 0), new(5, 1), new(5, 2), new(4, 3.5f),
                    new(5, 5), new(5, 6), new(4, 7), new(1, 7), new(0, 6),
                    new(0, 5), new(1, 3.5f), new(0, 2), new(0, 1), new(1, 0)],
                [new(1, 3.5f), new(4, 3.5f)]
            ],
            ['9'] =
            [
                [new(5, 4), new(1, 4), new(0, 3), new(0, 1), new(1, 0),
                    new(4, 0), new(5, 1), new(5, 6), new(4, 7), new(1, 7)]
            ],
            ['.'] =
            [
                [new(0, 6.5f), new(0.5f, 7)]
            ],
            ['/'] =
            [
                [new(5, 0), new(0, 7)]
            ],
            [':'] =
            [
                [new(2, 1), new(2.5f, 1.5f)],
                [new(2, 5.5f), new(2.5f, 6)]
            ],
            ['%'] =
            [
                [new(5, 0), new(0, 7)],
                [new(0.5f, 0), new(1.5f, 0), new(2, 0.5f), new(2, 1.5f),
                    new(1.5f, 2), new(0.5f, 2), new(0, 1.5f), new(0, 0.5f),
                    new(0.5f, 0)],
                [new(3.5f, 5), new(4.5f, 5), new(5, 5.5f), new(5, 6.5f),
                    new(4.5f, 7), new(3.5f, 7), new(3, 6.5f), new(3, 5.5f),
                    new(3.5f, 5)]
            ]
        };

    public static void DrawGameOver(
        Vector2 center,
        float scale,
        Action<Vector2, Vector2> drawLine)
    {
        DrawCenteredText("GAME OVER", center, scale, drawLine);
    }

    public static void DrawCenteredText(
        string text,
        Vector2 center,
        float scale,
        Action<Vector2, Vector2> drawLine)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(drawLine);
        if (!float.IsFinite(scale) || scale <= 0)
            throw new ArgumentOutOfRangeException(nameof(scale));

        float width = GetAdvanceWidth(text);
        float x = center.X - width * scale / 2;
        float y = center.Y - 7 * scale / 2;
        DrawText(text, new Vector2(x, y), scale, drawLine);
    }

    public static void DrawText(
        string text,
        Vector2 position,
        float scale,
        Action<Vector2, Vector2> drawLine)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(drawLine);
        if (!float.IsFinite(scale) || scale <= 0)
            throw new ArgumentOutOfRangeException(nameof(scale));

        float x = position.X;
        foreach (char character in text)
        {
            if (TryGetGlyph(character, out Vector2[][]? strokes))
            {
                foreach (Vector2[] stroke in strokes)
                {
                    for (int index = 1; index < stroke.Length; index++)
                    {
                        Vector2 start = new(x + stroke[index - 1].X * scale,
                            position.Y + stroke[index - 1].Y * scale);
                        Vector2 end = new(x + stroke[index].X * scale,
                            position.Y + stroke[index].Y * scale);
                        drawLine(start, end);
                    }
                }
            }

            x += (character == ' ' ? SpaceAdvance : CharacterAdvance) * scale;
        }
    }

    public static float GetVisibleRight(string text, float scale = 1)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (!float.IsFinite(scale) || scale <= 0)
            throw new ArgumentOutOfRangeException(nameof(scale));

        float x = 0;
        float visibleRight = float.NegativeInfinity;
        foreach (char character in text)
        {
            if (TryGetGlyph(character, out Vector2[][]? strokes))
            {
                foreach (Vector2[] stroke in strokes)
                foreach (Vector2 point in stroke)
                    visibleRight = MathF.Max(visibleRight, x + point.X * scale);
            }
            x += (character == ' ' ? SpaceAdvance : CharacterAdvance) * scale;
        }
        return float.IsNegativeInfinity(visibleRight) ? 0 : visibleRight;
    }

    public static void DrawRightAlignedText(
        string text,
        Vector2 rightPosition,
        float scale,
        Action<Vector2, Vector2> drawLine)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(drawLine);
        DrawText(
            text,
            new Vector2(rightPosition.X - GetVisibleRight(text, scale), rightPosition.Y),
            scale,
            drawLine);
    }

    public static float GetAdvanceWidth(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return text.Length == 0
            ? 0
            : GetCursorAdvance(text) - 1;
    }

    public static float GetCursorAdvance(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return text.Sum(character =>
            character == ' ' ? SpaceAdvance : CharacterAdvance);
    }

    private static bool TryGetGlyph(
        char character,
        [NotNullWhen(true)] out Vector2[][]? strokes)
    {
        char normalized = character is >= 'a' and <= 'z'
            ? (char)(character - ('a' - 'A'))
            : character;
        return GlyphStrokes.TryGetValue(normalized, out strokes);
    }
}
