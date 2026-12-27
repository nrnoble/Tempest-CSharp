using System.Numerics;
using Raylib_cs;

namespace Tempest.Game.Rendering;

public readonly record struct VisibleHostLayout
{
    public int HostWidth { get; init; }
    public int HostHeight { get; init; }
    public Rectangle PortraitViewport { get; init; }
    public Rectangle LegacyViewport { get; init; }
    public float PortraitOutputScale { get; init; }
    public Camera2D PortraitPlayfieldCamera { get; init; }
    public Camera2D PortraitHudCamera { get; init; }
    public Camera2D LegacyCamera { get; init; }

    public int PortraitViewportLeft => (int)PortraitViewport.X;
    public int PortraitViewportTop => (int)PortraitViewport.Y;
    public int PortraitViewportWidth => (int)PortraitViewport.Width;
    public int PortraitViewportHeight => (int)PortraitViewport.Height;

    public static VisibleHostLayout Create(int hostWidth, int hostHeight)
    {
        if (hostWidth <= 0)
            throw new ArgumentOutOfRangeException(nameof(hostWidth));
        if (hostHeight <= 0)
            throw new ArgumentOutOfRangeException(nameof(hostHeight));

        Rectangle portraitViewport = FitAspectRatio(
            hostWidth, hostHeight,
            DisplayConfiguration.PortraitLogicalWidth,
            DisplayConfiguration.PortraitLogicalHeight);
        float portraitOutputScale =
            portraitViewport.Height / DisplayConfiguration.PortraitLogicalHeight;
        Rectangle legacyViewport = FitAspectRatio(
            hostWidth, hostHeight,
            DisplayConfiguration.LogicalWidth,
            DisplayConfiguration.LogicalHeight);
        float legacyScale = legacyViewport.Height / DisplayConfiguration.LogicalHeight;
        Vector2 portraitCenter = RectangleCenter(portraitViewport);
        float playfieldZoom =
            portraitOutputScale * DisplayConfiguration.PortraitPlayfieldScale;
        float targetY = (portraitViewport.Height / 2f -
            portraitOutputScale * DisplayConfiguration.PortraitPlayfieldVerticalTranslation) /
            playfieldZoom;

        return new()
        {
            HostWidth = hostWidth,
            HostHeight = hostHeight,
            PortraitViewport = portraitViewport,
            LegacyViewport = legacyViewport,
            PortraitOutputScale = portraitOutputScale,
            PortraitPlayfieldCamera = new()
            {
                Target = new(DisplayConfiguration.LogicalWidth / 2f, targetY),
                Offset = portraitCenter,
                Rotation = 0,
                Zoom = playfieldZoom
            },
            PortraitHudCamera = new()
            {
                Target = Vector2.Zero,
                Offset = new(portraitViewport.X, portraitViewport.Y),
                Rotation = 0,
                Zoom = portraitOutputScale
            },
            LegacyCamera = new()
            {
                Target = Vector2.Zero,
                Offset = new(legacyViewport.X, legacyViewport.Y),
                Rotation = 0,
                Zoom = legacyScale
            }
        };
    }

    public Camera2D GetPlayfieldCamera(PresentationMode mode) =>
        mode switch
        {
            PresentationMode.Legacy => LegacyCamera,
            PresentationMode.ExperimentalPortrait => PortraitPlayfieldCamera,
            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };

    public float ToHostGuideY(float acceptedHostY) =>
        PortraitViewport.Y +
        acceptedHostY * PortraitViewport.Height / DisplayConfiguration.WindowHeight;

    private static Rectangle FitAspectRatio(
        int hostWidth, int hostHeight, int logicalWidth, int logicalHeight)
    {
        // Use whole aspect-ratio units so camera and integer scissor coordinates remain identical.
        int divisor = GreatestCommonDivisor(logicalWidth, logicalHeight);
        int aspectWidth = logicalWidth / divisor;
        int aspectHeight = logicalHeight / divisor;
        int width;
        int height;
        if ((long)hostWidth * logicalHeight <= (long)hostHeight * logicalWidth)
        {
            width = hostWidth - hostWidth % aspectWidth;
            height = width / aspectWidth * aspectHeight;
        }
        else
        {
            height = hostHeight - hostHeight % aspectHeight;
            width = height / aspectHeight * aspectWidth;
        }

        if (width <= 0 || height <= 0)
            throw new ArgumentException(
                $"Host dimensions {hostWidth}x{hostHeight} are too small for the visible layout.");

        return new(
            (hostWidth - width) / 2,
            (hostHeight - height) / 2,
            width,
            height);
    }

    private static int GreatestCommonDivisor(int left, int right)
    {
        while (right != 0)
        {
            (left, right) = (right, left % right);
        }

        return left;
    }

    private static Vector2 RectangleCenter(Rectangle rectangle) =>
        new(rectangle.X + rectangle.Width / 2f, rectangle.Y + rectangle.Height / 2f);
}
