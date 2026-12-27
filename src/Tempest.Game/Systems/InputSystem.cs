using Raylib_cs;

namespace Tempest.Game.Systems;

public readonly record struct PlayerInput(
	bool Fire, float MouseDeltaX, bool Left, bool Right, bool ZapPressed = false,
	float ControllerAxis = 0);

public readonly record struct LeaderboardInput(
	int SpinnerDirection, bool ConfirmPressed, char? SelectedLetter = null);

public readonly record struct StartingLevelSelectionInput(
	int SpinnerDirection, bool ConfirmPressed);

public readonly record struct PlaybackControlInput(
	bool PauseTogglePressed, bool ForwardNavigationPressed, bool ShiftDown,
	bool BackwardNavigationPressed = false);

public readonly record struct LiveControlInput(
	bool PauseTogglePressed, bool ScreenshotPressed, bool StepForwardPressed = false);

public readonly record struct SpeedControlInput(
	bool IncreasePressed, bool DecreasePressed);

public readonly record struct VisibleWindowControlInput(
	bool BorderlessFullscreenTogglePressed,
	bool MouseReleasePressed,
	bool MouseRecaptureClicked);

public readonly record struct PlaybackScreenshotInput(
	bool LeftControlDown,
	bool RightControlDown,
	bool LeftShiftDown,
	bool RightShiftDown,
	bool SPressed)
{
	public bool ControlDown => LeftControlDown || RightControlDown;
	public bool ShiftDown => LeftShiftDown || RightShiftDown;
	public bool IsScreenshotCommand => ControlDown && ShiftDown && SPressed;
}

public enum QuitReason
{
	WindowShouldClose
}

public sealed class InputSystem
{
	public const KeyboardKey StartGameKey = KeyboardKey.One;
	public const KeyboardKey BorderlessFullscreenKey = KeyboardKey.F3;
	public const KeyboardKey MouseReleaseKey = KeyboardKey.F4;
	public const KeyboardKey LivePauseKey = KeyboardKey.F5;
	public const KeyboardKey LiveScreenshotKey = KeyboardKey.F6;
	// Avoid drift from a centered left stick; keyboard and spinner movement are unchanged.
	private const float ControllerDeadZone = 0.15f;
	private readonly PressEdge leaderboardConfirmEdge = new(requireReleaseFirst: true);
	private readonly PressEdge leaderboardEnterConfirmEdge = new(requireReleaseFirst: true);
	private readonly PressEdge startingLevelSelectionConfirmEdge =
		new(requireReleaseFirst: true);
	private readonly HeldKeyRepeater increaseSpeedRepeat = new();
	private readonly HeldKeyRepeater decreaseSpeedRepeat = new();
	private readonly HeldKeyRepeater liveStepRepeat = new();
	private readonly HeldKeyRepeater playbackStepRepeat = new();
	private bool windowFocused = true;
	private bool mouseCaptured = true;
	private bool suppressNextMouseDelta;
	private bool suppressPlayerHeldControlsUntilReleased;

	public bool RestartPressed() =>
		windowFocused && IsRestartPressed(
			Raylib.IsKeyPressed(KeyboardKey.R), Raylib.IsKeyPressed(KeyboardKey.P));

	public bool StartGamePressed() =>
		windowFocused && IsStartGamePressed(Raylib.IsKeyPressed(StartGameKey));

	public VisibleWindowControlInput ReadVisibleWindowControls()
	{
		bool focused = Raylib.IsWindowFocused();
		return new(
			focused && Raylib.IsKeyPressed(BorderlessFullscreenKey),
			focused && Raylib.IsKeyPressed(MouseReleaseKey),
			focused && Raylib.IsMouseButtonPressed(MouseButton.Left));
	}

	public void ObserveWindowInputState(
		bool focused,
		bool captured,
		bool resetPendingMouseDelta,
		bool resetHeldInput)
	{
		windowFocused = focused;
		mouseCaptured = captured;
		if (resetPendingMouseDelta)
		{
			DiscardMouseDelta();
			suppressNextMouseDelta = true;
		}
		if (!resetHeldInput)
			return;

		suppressPlayerHeldControlsUntilReleased = true;
		increaseSpeedRepeat.Reset(requireReleaseWhileDown: true);
		decreaseSpeedRepeat.Reset(requireReleaseWhileDown: true);
		liveStepRepeat.Reset(requireReleaseWhileDown: true);
		playbackStepRepeat.Reset(requireReleaseWhileDown: true);
		leaderboardConfirmEdge.Reset();
		leaderboardEnterConfirmEdge.Reset();
		startingLevelSelectionConfirmEdge.Reset();
	}

	public LiveControlInput ReadLiveControls(bool pausedStepRepeatEnabled = true)
	{
		bool focused = Raylib.IsWindowFocused();
		bool rightDown = focused && Raylib.IsKeyDown(KeyboardKey.Right);
		return CreateLiveControlInput(
			focused && Raylib.IsKeyPressed(LivePauseKey),
			focused && Raylib.IsKeyPressed(LiveScreenshotKey),
			liveStepRepeat.Observe(
				pausedStepRepeatEnabled && focused,
				rightDown,
				focused && Raylib.IsKeyPressed(KeyboardKey.Right),
				Raylib.GetTime()));
	}

	public SpeedControlInput ReadSpeedControls()
	{
		bool focused = Raylib.IsWindowFocused();
		double now = Raylib.GetTime();
		bool upDown = focused && Raylib.IsKeyDown(KeyboardKey.Up);
		bool downDown = focused && Raylib.IsKeyDown(KeyboardKey.Down);
		return new(
			increaseSpeedRepeat.Observe(
				focused, upDown, focused && Raylib.IsKeyPressed(KeyboardKey.Up), now),
			decreaseSpeedRepeat.Observe(
				focused, downDown, focused && Raylib.IsKeyPressed(KeyboardKey.Down), now));
	}

	public void DiscardMouseDelta()
	{
		_ = Raylib.GetMouseDelta();
	}

	public PlaybackControlInput ReadPlaybackControls(bool pausedForwardRepeatEnabled = true)
	{
		bool focused = Raylib.IsWindowFocused();
		bool rightDown = focused && Raylib.IsKeyDown(KeyboardKey.Right);
		return CreatePlaybackControlInput(
			focused && Raylib.IsKeyPressed(KeyboardKey.Space),
			playbackStepRepeat.Observe(
				pausedForwardRepeatEnabled && focused,
				rightDown,
				focused && Raylib.IsKeyPressed(KeyboardKey.Right),
				Raylib.GetTime()),
			false,
			focused &&
				(Raylib.IsKeyDown(KeyboardKey.LeftShift) ||
				 Raylib.IsKeyDown(KeyboardKey.RightShift)),
			focused && Raylib.IsKeyPressed(KeyboardKey.Left),
			focused && Raylib.IsKeyPressedRepeat(KeyboardKey.Left));
	}

	public void ResetPausedStepRepeat() => liveStepRepeat.Reset();

	public PlaybackScreenshotInput ReadPlaybackScreenshotInput() =>
		windowFocused
			? new(
				Raylib.IsKeyDown(KeyboardKey.LeftControl),
				Raylib.IsKeyDown(KeyboardKey.RightControl),
				Raylib.IsKeyDown(KeyboardKey.LeftShift),
				Raylib.IsKeyDown(KeyboardKey.RightShift),
				(bool)Raylib.IsKeyPressed(KeyboardKey.S))
			: default;

	public static PlaybackControlInput CreatePlaybackControlInput(
		bool spacePressed, bool rightArrowPressed, bool rightArrowRepeated, bool shiftDown,
		bool leftArrowPressed = false, bool leftArrowRepeated = false) =>
		new(spacePressed, rightArrowPressed || rightArrowRepeated, shiftDown,
			leftArrowPressed || leftArrowRepeated);

	public QuitReason? ReadQuitReason() =>
		GetQuitReason(Raylib.WindowShouldClose());

	public static bool IsRestartPressed(bool rPressed, bool pPressed) =>
		rPressed || pPressed;

	public static bool IsStartGamePressed(bool onePressed) =>
		onePressed;

	public static LiveControlInput CreateLiveControlInput(
		bool pausePressed, bool screenshotPressed, bool rightArrowPressed = false) =>
		new(pausePressed, screenshotPressed, rightArrowPressed);

	public static bool ToggleLivePause(bool isPaused, bool pauseTogglePressed) =>
		pauseTogglePressed ? !isPaused : isPaused;

	public static bool ShouldRunLiveSimulation(
		bool isPaused, bool stepForwardPressed) =>
		!isPaused || stepForwardPressed;

	public static PlayerInput ExcludePausedStepMovement(
		PlayerInput input, bool steppingWhilePaused) =>
		steppingWhilePaused ? input with { Right = false } : input;

	public static QuitReason? GetQuitReason(bool windowShouldClose) =>
		windowShouldClose ? QuitReason.WindowShouldClose : null;

	public static QuitReason? GetQuitReason(
		bool windowShouldClose,
		bool enterPressed,
		bool enterReservedForLeaderboard = false) =>
		GetQuitReason(
			windowShouldClose,
			enterPressed,
			keypadEnterPressed: false,
			enterReservedForLeaderboard);

	public static QuitReason? GetQuitReason(
		bool windowShouldClose,
		bool enterPressed,
		bool keypadEnterPressed,
		bool enterReservedForLeaderboard)
	{
		_ = enterPressed;
		_ = keypadEnterPressed;
		_ = enterReservedForLeaderboard;
		return GetQuitReason(windowShouldClose);
	}

	public static bool IsQuitRequested(
		bool windowShouldClose,
		bool enterPressed,
		bool enterReservedForLeaderboard = false) =>
		GetQuitReason(
			windowShouldClose, enterPressed, enterReservedForLeaderboard) is not null;

	public static bool IsQuitRequested(
		bool windowShouldClose,
		bool enterPressed,
		bool keypadEnterPressed,
		bool enterReservedForLeaderboard) =>
		GetQuitReason(
			windowShouldClose,
			enterPressed,
			keypadEnterPressed,
			enterReservedForLeaderboard) is not null;

	public static bool IsSuperZapperPressed(bool spacePressed, bool rightMousePressed) =>
		spacePressed || rightMousePressed;

	public PlayerInput ReadPlayer(float spinnerSensitivityMultiplier = 1.0f)
	{
		float mouseDeltaX = ReadMouseDeltaX(spinnerSensitivityMultiplier);
		if (!windowFocused)
			return default;

		bool fireButtonDown =
			Raylib.IsKeyDown(KeyboardKey.LeftControl) ||
			Raylib.IsKeyDown(KeyboardKey.RightControl) ||
			Raylib.IsMouseButtonDown(MouseButton.Left);

		bool left = Raylib.IsKeyDown(KeyboardKey.Left);
		bool right = Raylib.IsKeyDown(KeyboardKey.Right);
		float controllerAxis = Raylib.IsGamepadAvailable(0)
			? Raylib.GetGamepadAxisMovement(0, GamepadAxis.LeftX)
			: 0;
		if (MathF.Abs(controllerAxis) < ControllerDeadZone)
			controllerAxis = 0;
		bool zapPressed = IsSuperZapperPressed(
			Raylib.IsKeyPressed(KeyboardKey.Space),
			Raylib.IsMouseButtonPressed(MouseButton.Right));
		bool hasHeldInput = fireButtonDown || left || right || zapPressed ||
			MathF.Abs(controllerAxis) >= ControllerDeadZone;
		if (ShouldSuppressHeldControlState(hasHeldInput, ref suppressPlayerHeldControlsUntilReleased))
			return default;

		return new PlayerInput(fireButtonDown, mouseDeltaX, left, right, zapPressed, controllerAxis);
	}

	public LeaderboardInput ReadLeaderboard(float spinnerSensitivityMultiplier = 1.0f)
	{
		float mouseDeltaX = ReadMouseDeltaX(spinnerSensitivityMultiplier);
		if (!windowFocused)
			return default;
		bool leftDown = Raylib.IsKeyDown(KeyboardKey.Left);
		bool rightDown = Raylib.IsKeyDown(KeyboardKey.Right);
		float controllerAxis = Raylib.IsGamepadAvailable(0)
			? Raylib.GetGamepadAxisMovement(0, GamepadAxis.LeftX)
			: 0;
		if (MathF.Abs(controllerAxis) < ControllerDeadZone)
			controllerAxis = 0;

		float direction = mouseDeltaX + controllerAxis +
			(rightDown ? 1 : 0) - (leftDown ? 1 : 0);
		bool fireDown =
			Raylib.IsKeyDown(KeyboardKey.LeftControl) ||
			Raylib.IsKeyDown(KeyboardKey.RightControl) ||
			Raylib.IsMouseButtonDown(MouseButton.Left);
		bool enterDown = Raylib.IsKeyDown(KeyboardKey.Enter);
		char? selectedLetter = null;
		bool letterHeld = false;
		for (int offset = 0; offset < 26; offset++)
		{
			KeyboardKey key = (KeyboardKey)((int)KeyboardKey.A + offset);
			letterHeld |= Raylib.IsKeyDown(key);
			if (Raylib.IsKeyPressed(key))
				selectedLetter = (char)('A' + offset);
		}
		bool hasHeldInput = leftDown || rightDown || fireDown || enterDown ||
			letterHeld || MathF.Abs(controllerAxis) >= ControllerDeadZone;
		if (ShouldSuppressHeldControlState(
			hasHeldInput, ref suppressPlayerHeldControlsUntilReleased))
			return default;

		return new LeaderboardInput(
			Math.Sign(direction),
			leaderboardConfirmEdge.Observe(fireDown) |
				leaderboardEnterConfirmEdge.Observe(enterDown),
			selectedLetter);
	}

	public void ResetLeaderboardConfirmEdge()
	{
		leaderboardConfirmEdge.Reset();
		leaderboardEnterConfirmEdge.Reset();
	}

	public StartingLevelSelectionInput ReadStartingLevelSelection(
		float spinnerSensitivityMultiplier = 1.0f) =>
		ReadMenuInput(spinnerSensitivityMultiplier, startingLevelSelectionConfirmEdge);

	public void ResetStartingLevelSelectionConfirmEdge() =>
		startingLevelSelectionConfirmEdge.Reset();

	private StartingLevelSelectionInput ReadMenuInput(
		float spinnerSensitivityMultiplier,
		PressEdge confirmEdge)
	{
		float mouseDeltaX = ReadMouseDeltaX(spinnerSensitivityMultiplier);
		if (!windowFocused)
			return default;
		float controllerAxis = Raylib.IsGamepadAvailable(0)
			? Raylib.GetGamepadAxisMovement(0, GamepadAxis.LeftX)
			: 0;
		if (MathF.Abs(controllerAxis) < ControllerDeadZone)
			controllerAxis = 0;

		bool leftDown = Raylib.IsKeyDown(KeyboardKey.Left);
		bool rightDown = Raylib.IsKeyDown(KeyboardKey.Right);
		float direction = mouseDeltaX + controllerAxis +
			(rightDown ? 1 : 0) - (leftDown ? 1 : 0);
		bool fireDown = IsFireDown();
		bool hasHeldInput = leftDown || rightDown || fireDown ||
			MathF.Abs(controllerAxis) >= ControllerDeadZone;
		if (ShouldSuppressHeldControlState(
			hasHeldInput, ref suppressPlayerHeldControlsUntilReleased))
			return default;
		return new StartingLevelSelectionInput(
			Math.Sign(direction),
			confirmEdge.Observe(fireDown));
	}

	public bool IsFireDown() =>
		Raylib.IsKeyDown(KeyboardKey.LeftControl) ||
		Raylib.IsKeyDown(KeyboardKey.RightControl) ||
		Raylib.IsMouseButtonDown(MouseButton.Left);

	public static PlayerInput ApplyStartingLevelSelectionFireReleaseGate(
		PlayerInput input,
		ref bool suppressUntilReleased)
	{
		if (!suppressUntilReleased)
			return input;
		if (!input.Fire)
		{
			suppressUntilReleased = false;
			return input;
		}

		return input with { Fire = false };
	}

	public static float ScaleMouseDeltaX(float mouseDeltaX, float multiplier) =>
		mouseDeltaX * multiplier;

	public static float FilterMouseDelta(
		float mouseDeltaX,
		bool captureActive,
		ref bool suppressNext)
	{
		if (!captureActive)
			return 0;
		if (!suppressNext)
			return mouseDeltaX;

		suppressNext = false;
		return 0;
	}

	public static bool ShouldSuppressHeldControlState(
		bool heldControlActive,
		ref bool requireRelease)
	{
		if (!requireRelease)
			return false;
		if (!heldControlActive)
			requireRelease = false;
		return true;
	}

	private float ReadMouseDeltaX(float spinnerSensitivityMultiplier)
	{
		float delta = Raylib.GetMouseDelta().X;
		return ScaleMouseDeltaX(
			FilterMouseDelta(
				delta, windowFocused && mouseCaptured, ref suppressNextMouseDelta),
			spinnerSensitivityMultiplier);
	}
}

public sealed class HeldKeyRepeater
{
	public const double InitialRepeatDelaySeconds = 0.4;
	public const double RepeatIntervalSeconds = 0.08;

	private bool active;
	private bool requireRelease;
	private double nextRepeatAt;

	public bool Observe(bool enabled, bool down, bool pressed, double nowSeconds)
	{
		if (!double.IsFinite(nowSeconds))
			throw new ArgumentOutOfRangeException(nameof(nowSeconds));
		if (!enabled)
		{
			Reset(down);
			return false;
		}
		if (requireRelease)
		{
			if (!down)
			{
				requireRelease = false;
				active = false;
			}
			return false;
		}
		if (!down)
		{
			active = false;
			nextRepeatAt = 0;
			return false;
		}
		if (!active)
		{
			if (!pressed)
			{
				requireRelease = true;
				return false;
			}

			active = true;
			nextRepeatAt = nowSeconds + InitialRepeatDelaySeconds;
			return true;
		}
		if (nowSeconds < nextRepeatAt)
			return false;

		// Skip elapsed intervals rather than generating catch-up actions in a single frame.
		nextRepeatAt = nowSeconds + RepeatIntervalSeconds;
		return true;
	}

	public void Reset(bool requireReleaseWhileDown = false)
	{
		active = false;
		requireRelease = requireReleaseWhileDown;
		nextRepeatAt = 0;
	}
}

public sealed class PressEdge
{
	private bool previousDown;
	private bool requireRelease;

	public PressEdge(bool requireReleaseFirst = false)
	{
		Reset(requireReleaseFirst);
	}

	public bool Observe(bool down)
	{
		if (requireRelease)
		{
			if (!down)
				requireRelease = false;
			previousDown = down;
			return false;
		}

		bool pressed = down && !previousDown;
		previousDown = down;
		return pressed;
	}

	public void Reset(bool requireReleaseFirst = true)
	{
		previousDown = false;
		requireRelease = requireReleaseFirst;
	}
}
