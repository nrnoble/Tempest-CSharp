using Raylib_cs;

namespace Tempest.Game.Systems;

public readonly record struct WindowGeometry(
    int Width,
    int Height,
    int X,
    int Y,
    int Monitor);

public enum VisibleWindowAction
{
    None,
    EnterBorderlessFullscreen,
    RestoreWindowedGeometry
}

public readonly record struct VisibleWindowTransition(
    VisibleWindowAction Action,
    WindowGeometry? Geometry = null);

public sealed class VisibleWindowController
{
    public const int MaximumRestorationAttempts = 3;

    private WindowGeometry? savedWindowGeometry;
    private WindowGeometry? pendingRestoration;
    private int restorationAttemptsRemaining;
    private bool toggleWasPressed;

    public bool IsBorderlessFullscreen { get; private set; }
    public WindowGeometry? SavedWindowGeometry => savedWindowGeometry;

    public VisibleWindowTransition ObserveToggle(
        bool togglePressed,
        bool focused,
        WindowGeometry currentGeometry)
    {
        bool newPress = togglePressed && !toggleWasPressed;
        toggleWasPressed = togglePressed;
        if (!newPress || !focused)
            return default;

        if (!IsBorderlessFullscreen)
        {
            savedWindowGeometry = currentGeometry;
            IsBorderlessFullscreen = true;
            pendingRestoration = null;
            restorationAttemptsRemaining = 0;
            return new(VisibleWindowAction.EnterBorderlessFullscreen);
        }

        WindowGeometry saved = savedWindowGeometry ??
            throw new InvalidOperationException(
                "Borderless fullscreen has no saved window geometry.");
        IsBorderlessFullscreen = false;
        pendingRestoration = saved;
        restorationAttemptsRemaining = MaximumRestorationAttempts - 1;
        return new(VisibleWindowAction.RestoreWindowedGeometry, saved);
    }

    public VisibleWindowTransition ObserveRestoration(WindowGeometry currentGeometry)
    {
        if (pendingRestoration is not WindowGeometry saved)
            return default;
        if (Matches(currentGeometry, saved) || restorationAttemptsRemaining == 0)
        {
            pendingRestoration = null;
            restorationAttemptsRemaining = 0;
            return default;
        }

        restorationAttemptsRemaining--;
        return new(VisibleWindowAction.RestoreWindowedGeometry, saved);
    }

    private static bool Matches(WindowGeometry actual, WindowGeometry expected) =>
        actual.Width == expected.Width &&
        actual.Height == expected.Height &&
        actual.X == expected.X &&
        actual.Y == expected.Y;
}

public enum MouseCaptureAction
{
    None,
    Release,
    Recapture
}

public readonly record struct MouseCaptureTransition(
    MouseCaptureAction Action,
    bool FocusChanged,
    bool ResetHeldInput);

public interface IMouseCaptureDevice
{
    void Capture();
    void Release();
}

public sealed class RaylibMouseCaptureDevice : IMouseCaptureDevice
{
    public void Capture()
    {
        // DisableCursor selects GLFW's disabled mode, which both hides and confines.
        // A subsequent HideCursor selects hidden-only mode and replaces confinement.
        Raylib.DisableCursor();
    }

    public void Release()
    {
        Raylib.EnableCursor();
        Raylib.ShowCursor();
    }
}

public sealed class MouseCaptureController
{
    private readonly IMouseCaptureDevice device;
    private bool wasFocused;
    private bool initialized;
    private bool releaseWasPressed;
    private bool deferredRecapturePending;

    public bool IsCaptured { get; private set; } = true;
    public bool IsReleased => !IsCaptured;

    public MouseCaptureController() : this(new RaylibMouseCaptureDevice())
    {
    }

    public MouseCaptureController(IMouseCaptureDevice device)
    {
        this.device = device ?? throw new ArgumentNullException(nameof(device));
    }

    public MouseCaptureTransition Observe(
        bool focused,
        bool releasePressed,
        bool recaptureClicked)
    {
        if (!initialized)
        {
            initialized = true;
            wasFocused = focused;
        }

        bool focusChanged = focused != wasFocused;
        bool focusRegained = focusChanged && focused;
        bool newReleasePress = releasePressed && !releaseWasPressed;
        releaseWasPressed = releasePressed;
        bool clickRecapture = focused && IsReleased && recaptureClicked;
        bool completeDeferredRecapture =
            focused && IsReleased && deferredRecapturePending;
        if (!focused)
            deferredRecapturePending = false;

        MouseCaptureAction action = MouseCaptureAction.None;
        if (clickRecapture || completeDeferredRecapture)
        {
            device.Capture();
            IsCaptured = true;
            deferredRecapturePending = false;
            action = MouseCaptureAction.Recapture;
        }
        else if (newReleasePress && focused && IsCaptured)
        {
            device.Release();
            IsCaptured = false;
            action = MouseCaptureAction.Release;
        }
        else if (focusRegained && IsReleased)
        {
            // Raylib focus events can become visible before the native focus transition
            // is fully applied. One later frame is the only deferred attempt.
            deferredRecapturePending = true;
        }

        wasFocused = focused;
        return new(
            action,
            focusChanged,
            action == MouseCaptureAction.Recapture || focusRegained);
    }
}
