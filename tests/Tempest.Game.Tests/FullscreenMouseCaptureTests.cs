using System.Numerics;
using Raylib_cs;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class FullscreenMouseCaptureTests
{
    [Fact]
    public void AcceptedWindowLayoutExactlyReproducesCurrentPresentation()
    {
        VisibleHostLayout layout = VisibleHostLayout.Create(1600, 1280);

        Assert.Equal(new Rectangle(320, 0, 960, 1280), layout.PortraitViewport);
        Assert.Equal(320, layout.PortraitViewportLeft);
        Assert.Equal(1.6f, layout.PortraitOutputScale);
        AssertCamera(
            DisplayConfiguration.ExperimentalPortraitPlayfieldCamera,
            layout.PortraitPlayfieldCamera);
        AssertCamera(DisplayConfiguration.ExperimentalPortraitHudCamera,
            layout.PortraitHudCamera);
        AssertCamera(DisplayConfiguration.PresentationCamera, layout.LegacyCamera);
    }

    [Fact]
    public void LandscapeFullscreenUsesPortraitHeightAndCentersSideMargins()
    {
        VisibleHostLayout layout = VisibleHostLayout.Create(1920, 1080);

        Assert.Equal(new Rectangle(555, 0, 810, 1080), layout.PortraitViewport);
        Assert.Equal(new Rectangle(240, 0, 1440, 1080), layout.LegacyViewport);
        AssertCenteredAspectPreservingLayout(layout);
    }

    [Fact]
    public void PortraitHostFitsWidthAndCentersVerticalLetterbox()
    {
        VisibleHostLayout layout = VisibleHostLayout.Create(1080, 1920);

        Assert.Equal(new Rectangle(0, 240, 1080, 1440), layout.PortraitViewport);
        AssertCenteredAspectPreservingLayout(layout);
    }

    [Fact]
    public void UltrawideHostDoesNotStretchPortraitPresentation()
    {
        VisibleHostLayout layout = VisibleHostLayout.Create(3440, 1440);

        Assert.Equal(new Rectangle(1180, 0, 1080, 1440), layout.PortraitViewport);
        AssertCenteredAspectPreservingLayout(layout);
    }

    [Theory]
    [InlineData(1601, 1281)]
    [InlineData(1919, 1079)]
    [InlineData(1001, 1801)]
    public void UnusualHostDimensionsRemainCenteredInsideTheFramebuffer(
        int width, int height)
    {
        VisibleHostLayout layout = VisibleHostLayout.Create(width, height);

        Assert.Equal(3f / 4f,
            layout.PortraitViewport.Width / layout.PortraitViewport.Height);
        AssertCenteredAspectPreservingLayout(layout);
    }

    [Fact]
    public void PortraitCameraScissorAndViewportDescribeTheSameFittedSurface()
    {
        VisibleHostLayout layout = VisibleHostLayout.Create(1920, 1080);

        Vector2 topLeft =
            Raylib.GetWorldToScreen2D(Vector2.Zero, layout.PortraitHudCamera);
        Vector2 bottomRight = Raylib.GetWorldToScreen2D(
            new(DisplayConfiguration.PortraitLogicalWidth,
                DisplayConfiguration.PortraitLogicalHeight),
            layout.PortraitHudCamera);
        Assert.Equal(new Vector2(layout.PortraitViewportLeft,
            layout.PortraitViewportTop), topLeft);
        Assert.Equal(new Vector2(
            layout.PortraitViewportLeft + layout.PortraitViewportWidth,
            layout.PortraitViewportTop + layout.PortraitViewportHeight), bottomRight);
        Assert.Equal(1.35f, layout.PortraitOutputScale);
        Assert.Equal(layout.PortraitOutputScale *
            DisplayConfiguration.PortraitPlayfieldScale,
            layout.PortraitPlayfieldCamera.Zoom);
        Assert.Equal(new Vector2(960, 540),
            layout.PortraitPlayfieldCamera.Offset);
    }

    [Fact]
    public void GameplayBorderUsesTheActiveVisibleLayout()
    {
        VisibleHostLayout layout = VisibleHostLayout.Create(1920, 1080);
        List<Rectangle> borders = [];

        VectorRenderer renderer = new(
            new TempestGame(), portraitViewportBorderEnabled: true);
        renderer.SetVisibleHostLayout(layout);
        renderer.DrawPortraitViewportBorder(
            (rectangle, _, _) => borders.Add(rectangle));

        Assert.Equal(layout.PortraitViewport, Assert.Single(borders));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(16)]
    [InlineData(99)]
    public void ResponsivePlayfieldPreservesAcceptedTubeGeometryWithoutClipping(int level)
    {
        VisibleHostLayout accepted = DisplayConfiguration.AcceptedVisibleHostLayout;
        VisibleHostLayout fullscreen = VisibleHostLayout.Create(1920, 1080);
        TempestGame game = new(LevelProgression.GetProductionLevel(level)!);
        VectorRenderer renderer = new(game, atariPresentationEnabled: true);
        List<(Vector2 Start, Vector2 End)> tube = [];
        renderer.DrawTube((start, end, _) => tube.Add((start, end)));

        foreach ((Vector2 start, Vector2 end) in tube)
        {
            AssertResponsivePoint(
                Raylib.GetWorldToScreen2D(start, accepted.PortraitPlayfieldCamera),
                Raylib.GetWorldToScreen2D(start, fullscreen.PortraitPlayfieldCamera),
                accepted, fullscreen);
            AssertResponsivePoint(
                Raylib.GetWorldToScreen2D(end, accepted.PortraitPlayfieldCamera),
                Raylib.GetWorldToScreen2D(end, fullscreen.PortraitPlayfieldCamera),
                accepted, fullscreen);
        }
    }

    [Fact]
    public void F3UsesRisingEdgeAndSavesOriginalGeometry()
    {
        VisibleWindowController controller = new();
        WindowGeometry original = new(1600, 1280, 120, 40, 2);

        Assert.Equal(VisibleWindowAction.None,
            controller.ObserveToggle(false, true, original).Action);
        VisibleWindowTransition entered =
            controller.ObserveToggle(true, true, original);

        Assert.Equal(VisibleWindowAction.EnterBorderlessFullscreen,
            entered.Action);
        Assert.True(controller.IsBorderlessFullscreen);
        Assert.Equal(original, controller.SavedWindowGeometry);
        Assert.Equal(VisibleWindowAction.None,
            controller.ObserveToggle(true, true, new(1920, 1080, 0, 0, 2)).Action);
    }

    [Fact]
    public void F3IgnoresUnfocusedToggleAndRestoresExactWindowGeometry()
    {
        VisibleWindowController controller = new();
        WindowGeometry original = new(1600, 1280, -160, 25, 0);
        controller.ObserveToggle(true, true, original);
        controller.ObserveToggle(false, true, original);

        Assert.Equal(VisibleWindowAction.None,
            controller.ObserveToggle(true, false, new(1920, 1080, 0, 0, 0)).Action);
        controller.ObserveToggle(false, false, original);
        VisibleWindowTransition restored =
            controller.ObserveToggle(true, true, new(1920, 1080, 0, 0, 0));

        Assert.Equal(VisibleWindowAction.RestoreWindowedGeometry, restored.Action);
        Assert.Equal(original, restored.Geometry);
        Assert.False(controller.IsBorderlessFullscreen);
    }

    [Fact]
    public void WindowRestorationHasABoundedRetryWindow()
    {
        VisibleWindowController controller = new();
        WindowGeometry original = new(1600, 1280, 100, 20, 1);
        controller.ObserveToggle(true, true, original);
        controller.ObserveToggle(false, true, original);
        controller.ObserveToggle(true, true, new(1920, 1080, 0, 0, 1));
        WindowGeometry fullscreen = new(1920, 1080, 0, 0, 1);

        Assert.Equal(VisibleWindowAction.RestoreWindowedGeometry,
            controller.ObserveRestoration(fullscreen).Action);
        Assert.Equal(VisibleWindowAction.RestoreWindowedGeometry,
            controller.ObserveRestoration(fullscreen).Action);
        Assert.Equal(VisibleWindowAction.None,
            controller.ObserveRestoration(fullscreen).Action);
    }

    [Fact]
    public void F4ReleaseShowsCursorAndRepeatedPressedStateIsIdempotent()
    {
        RecordingMouseCaptureDevice device = new();
        MouseCaptureController controller = new(device);
        Assert.Equal(MouseCaptureAction.None,
            controller.Observe(
                focused: true, releasePressed: false, recaptureClicked: false).Action);

        MouseCaptureTransition released =
            controller.Observe(
                focused: true, releasePressed: true, recaptureClicked: false);
        Assert.Equal(MouseCaptureAction.Release, released.Action);
        Assert.True(controller.IsReleased);
        Assert.Equal(1, device.ReleaseCount);
        Assert.True(device.CursorVisible);
        Assert.False(device.CursorHiddenOnly);
        Assert.Equal(MouseCaptureAction.None,
            controller.Observe(
                focused: true, releasePressed: true, recaptureClicked: false).Action);
        Assert.Equal(1, device.ReleaseCount);
    }

    [Fact]
    public void FocusLossPreservesReleaseAndFocusRegainDefersOneNativeCapture()
    {
        RecordingMouseCaptureDevice device = new();
        MouseCaptureController controller = new(device);
        controller.Observe(
            focused: true, releasePressed: false, recaptureClicked: false);
        controller.Observe(
            focused: true, releasePressed: true, recaptureClicked: false);

        MouseCaptureTransition blurred = controller.Observe(
            focused: false, releasePressed: false, recaptureClicked: false);
        Assert.True(blurred.FocusChanged);
        Assert.True(controller.IsReleased);
        Assert.Equal(0, device.CaptureCount);
        Assert.Equal(MouseCaptureAction.None,
            controller.Observe(
                focused: false, releasePressed: false, recaptureClicked: false).Action);

        MouseCaptureTransition focusRegained = controller.Observe(
            focused: true, releasePressed: false, recaptureClicked: false);
        Assert.Equal(MouseCaptureAction.None, focusRegained.Action);
        Assert.True(focusRegained.FocusChanged);
        Assert.True(focusRegained.ResetHeldInput);
        Assert.True(controller.IsReleased);
        Assert.Equal(0, device.CaptureCount);

        MouseCaptureTransition recaptured = controller.Observe(
            focused: true, releasePressed: false, recaptureClicked: false);
        Assert.Equal(MouseCaptureAction.Recapture, recaptured.Action);
        Assert.True(recaptured.ResetHeldInput);
        Assert.True(controller.IsCaptured);
        Assert.Equal(1, device.CaptureCount);
        Assert.False(device.CursorVisible);
        Assert.False(device.CursorHiddenOnly);

        Assert.Equal(MouseCaptureAction.None,
            controller.Observe(
                focused: true, releasePressed: false, recaptureClicked: false).Action);
        Assert.Equal(1, device.CaptureCount);
    }

    [Fact]
    public void CursorHiddenAloneDoesNotMarkReleasedMouseAsCaptured()
    {
        RecordingMouseCaptureDevice device = new();
        MouseCaptureController controller = new(device);
        controller.Observe(
            focused: true, releasePressed: false, recaptureClicked: false);
        controller.Observe(
            focused: true, releasePressed: true, recaptureClicked: false);
        device.HideWithoutCapture();

        Assert.True(device.CursorHiddenOnly);
        Assert.True(controller.IsReleased);
        Assert.Equal(0, device.CaptureCount);
    }

    [Fact]
    public void FocusedClickRecapturesAndMarksTheClickForConsumption()
    {
        RecordingMouseCaptureDevice device = new();
        MouseCaptureController controller = new(device);
        controller.Observe(
            focused: true, releasePressed: false, recaptureClicked: false);
        controller.Observe(
            focused: true, releasePressed: true, recaptureClicked: false);

        MouseCaptureTransition recaptured = controller.Observe(
            focused: true, releasePressed: false, recaptureClicked: true);

        Assert.Equal(MouseCaptureAction.Recapture, recaptured.Action);
        Assert.True(recaptured.ResetHeldInput);
        Assert.True(controller.IsCaptured);
        Assert.Equal(1, device.CaptureCount);
        bool requireRelease = recaptured.ResetHeldInput;
        Assert.True(InputSystem.ShouldSuppressHeldControlState(
            heldControlActive: true, ref requireRelease));
        Assert.True(requireRelease);
    }

    [Fact]
    public void MouseMovementAloneCannotRecapture()
    {
        RecordingMouseCaptureDevice device = new();
        MouseCaptureController controller = new(device);
        controller.Observe(
            focused: true, releasePressed: false, recaptureClicked: false);
        controller.Observe(
            focused: true, releasePressed: true, recaptureClicked: false);

        MouseCaptureTransition movementOnly = controller.Observe(
            focused: true, releasePressed: false, recaptureClicked: false);

        Assert.Equal(MouseCaptureAction.None, movementOnly.Action);
        Assert.True(controller.IsReleased);
        Assert.Equal(0, device.CaptureCount);
    }

    [Fact]
    public void MouseDeltaIsDiscardedWhileReleasedAndOnceAfterRecapture()
    {
        bool suppressNext = true;

        Assert.Equal(0, InputSystem.FilterMouseDelta(
            25, captureActive: false, ref suppressNext));
        Assert.True(suppressNext);
        Assert.Equal(0, InputSystem.FilterMouseDelta(
            31, captureActive: true, ref suppressNext));
        Assert.False(suppressNext);
        Assert.Equal(12, InputSystem.FilterMouseDelta(
            12, captureActive: true, ref suppressNext));
    }

    [Fact]
    public void HeldPlayerControlRequiresReleaseBeforeNormalInputResumes()
    {
        bool requireRelease = true;

        Assert.True(InputSystem.ShouldSuppressHeldControlState(
            heldControlActive: true, ref requireRelease));
        Assert.True(requireRelease);
        Assert.True(InputSystem.ShouldSuppressHeldControlState(
            heldControlActive: false, ref requireRelease));
        Assert.False(requireRelease);
        Assert.False(InputSystem.ShouldSuppressHeldControlState(
            heldControlActive: true, ref requireRelease));
    }

    private sealed class RecordingMouseCaptureDevice : IMouseCaptureDevice
    {
        public int CaptureCount { get; private set; }
        public int ReleaseCount { get; private set; }
        public bool CursorVisible { get; private set; } = true;
        public bool CursorHiddenOnly { get; private set; }

        public void Capture()
        {
            CaptureCount++;
            CursorVisible = false;
            CursorHiddenOnly = false;
        }

        public void Release()
        {
            ReleaseCount++;
            CursorVisible = true;
            CursorHiddenOnly = false;
        }

        public void HideWithoutCapture()
        {
            CursorVisible = false;
            CursorHiddenOnly = true;
        }
    }

    private static void AssertCenteredAspectPreservingLayout(VisibleHostLayout layout)
    {
        float horizontalRemainder =
            layout.HostWidth - layout.PortraitViewport.Width;
        float verticalRemainder =
            layout.HostHeight - layout.PortraitViewport.Height;
        Assert.InRange(MathF.Abs(
            horizontalRemainder - layout.PortraitViewport.X * 2), 0, 1);
        Assert.InRange(MathF.Abs(
            verticalRemainder - layout.PortraitViewport.Y * 2), 0, 1);
        Assert.InRange(layout.PortraitViewport.X, 0, layout.HostWidth);
        Assert.InRange(layout.PortraitViewport.Y, 0, layout.HostHeight);
        Assert.True(layout.PortraitViewport.X + layout.PortraitViewport.Width <=
            layout.HostWidth);
        Assert.True(layout.PortraitViewport.Y + layout.PortraitViewport.Height <=
            layout.HostHeight);
    }

    private static void AssertCamera(Camera2D expected, Camera2D actual)
    {
        Assert.Equal(expected.Target, actual.Target);
        Assert.Equal(expected.Offset, actual.Offset);
        Assert.Equal(expected.Rotation, actual.Rotation);
        Assert.Equal(expected.Zoom, actual.Zoom);
    }

    private static void AssertResponsivePoint(
        Vector2 acceptedPoint,
        Vector2 fullscreenPoint,
        VisibleHostLayout accepted,
        VisibleHostLayout fullscreen)
    {
        float acceptedX = (acceptedPoint.X - accepted.PortraitViewport.X) /
            accepted.PortraitViewport.Width;
        float acceptedY = (acceptedPoint.Y - accepted.PortraitViewport.Y) /
            accepted.PortraitViewport.Height;
        float fullscreenX =
            (fullscreenPoint.X - fullscreen.PortraitViewport.X) /
            fullscreen.PortraitViewport.Width;
        float fullscreenY =
            (fullscreenPoint.Y - fullscreen.PortraitViewport.Y) /
            fullscreen.PortraitViewport.Height;

        Assert.InRange(MathF.Abs(acceptedX - fullscreenX), 0, .0001f);
        Assert.InRange(MathF.Abs(acceptedY - fullscreenY), 0, .0001f);
        Assert.InRange(fullscreenX, 0, 1);
        Assert.InRange(fullscreenY, 0, 1);
    }
}
