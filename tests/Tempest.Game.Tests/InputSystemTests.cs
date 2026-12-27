using Tempest.Game;
using Tempest.Game.Debug;
using Tempest.Game.Leaderboard;
using Tempest.Game.Levels;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class InputSystemTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void F5AndF6PressEdgesMapOnlyToLivePauseAndScreenshot(
        bool pausePressed, bool screenshotPressed)
    {
        LiveControlInput controls =
            InputSystem.CreateLiveControlInput(pausePressed, screenshotPressed);

        Assert.Equal(pausePressed, controls.PauseTogglePressed);
        Assert.Equal(screenshotPressed, controls.ScreenshotPressed);
    }

    [Fact]
    public void RequestedKeyboardAssignmentsAreDistinctFromRetiredKeys()
    {
        Assert.Equal(Raylib_cs.KeyboardKey.One, InputSystem.StartGameKey);
        Assert.Equal(Raylib_cs.KeyboardKey.F3, InputSystem.BorderlessFullscreenKey);
        Assert.Equal(Raylib_cs.KeyboardKey.F4, InputSystem.MouseReleaseKey);
        Assert.Equal(Raylib_cs.KeyboardKey.F5, InputSystem.LivePauseKey);
        Assert.Equal(Raylib_cs.KeyboardKey.F6, InputSystem.LiveScreenshotKey);
        Assert.NotEqual(Raylib_cs.KeyboardKey.F9, InputSystem.LivePauseKey);
        Assert.NotEqual(Raylib_cs.KeyboardKey.F10, InputSystem.LiveScreenshotKey);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void TopRowOneMapsToTheExistingStartCommand(
        bool onePressed, bool expected)
    {
        Assert.Equal(expected, InputSystem.IsStartGamePressed(onePressed));
    }

    [Fact]
    public void LiveRightArrowMapsToPausedSingleStepWithoutChangingPauseInput()
    {
        LiveControlInput controls =
            InputSystem.CreateLiveControlInput(
                pausePressed: false, screenshotPressed: false, rightArrowPressed: true);

        Assert.True(controls.StepForwardPressed);
        Assert.False(controls.PauseTogglePressed);
        Assert.False(controls.ScreenshotPressed);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public void LivePauseChangesOnlyOnTheMappedPausePressEdge(
        bool initiallyPaused, bool pausePressed, bool expectedPaused)
    {
        Assert.Equal(expectedPaused,
            InputSystem.ToggleLivePause(initiallyPaused, pausePressed));
    }

    [Theory]
    [InlineData(false, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public void LiveSimulationRunsNormallyOrOnceForEachPausedStepRequest(
        bool isPaused, bool stepPressed, bool expectedRun)
    {
        Assert.Equal(expectedRun,
            InputSystem.ShouldRunLiveSimulation(isPaused, stepPressed));
    }

    [Fact]
    public void HeldKeyRepeaterActsImmediatelyThenUsesDelayAndFixedInterval()
    {
        HeldKeyRepeater repeater = new();

        Assert.True(repeater.Observe(true, down: true, pressed: true, 10));
        Assert.False(repeater.Observe(true, true, false, 10.399));
        Assert.True(repeater.Observe(true, true, false, 10.4));
        Assert.False(repeater.Observe(true, true, false, 10.479));
        Assert.True(repeater.Observe(true, true, false, 10.48));
    }

    [Fact]
    public void HeldKeyRepeaterStopsOnReleaseAndRequiresANewPress()
    {
        HeldKeyRepeater repeater = new();

        Assert.True(repeater.Observe(true, true, true, 20));
        Assert.True(repeater.Observe(true, true, false, 20.4));
        Assert.False(repeater.Observe(true, false, false, 20.41));
        Assert.False(repeater.Observe(true, false, false, 30));
        Assert.True(repeater.Observe(true, true, true, 30.01));
    }

    [Fact]
    public void HeldKeyRepeaterDoesNotContinueAfterDisableOrFocusLoss()
    {
        HeldKeyRepeater repeater = new();

        Assert.True(repeater.Observe(true, true, true, 40));
        Assert.False(repeater.Observe(false, true, false, 40.1));
        Assert.False(repeater.Observe(true, true, false, 50));
        Assert.False(repeater.Observe(true, false, false, 50.01));
        Assert.True(repeater.Observe(true, true, true, 50.02));
    }

    [Fact]
    public void HeldKeyRepeaterSkipsCatchUpActionsAfterLongFrameGap()
    {
        HeldKeyRepeater repeater = new();

        Assert.True(repeater.Observe(true, true, true, 60));
        Assert.True(repeater.Observe(true, true, false, 61));
        Assert.False(repeater.Observe(true, true, false, 61.079));
        Assert.True(repeater.Observe(true, true, false, 61.08));
    }

    [Fact]
    public void ConflictingSpeedRepeatActionsRemainDeterministic()
    {
        InteractiveSpeedController controller = new(InteractiveSpeedOptions.Normal);

        Assert.False(controller.ProcessControls(new SpeedControlInput(true, true)));
        Assert.Equal(100, controller.Options.DisplayPercentage);
    }

    [Fact]
    public void PausedStepSuppressesOnlyRightArrowMovement()
    {
        PlayerInput input = new(
            Fire: true,
            MouseDeltaX: 0.5f,
            Left: true,
            Right: true,
            ZapPressed: true,
            ControllerAxis: -0.25f);

        PlayerInput stepped =
            InputSystem.ExcludePausedStepMovement(input, steppingWhilePaused: true);

        Assert.Equal(input with { Right = false }, stepped);
        Assert.Equal(input,
            InputSystem.ExcludePausedStepMovement(input, steppingWhilePaused: false));
    }

    [Fact]
    public void PausedNormalGameplayStepUsesExactlyOneOrdinarySimulationUpdate()
    {
        GameplayStartupConfiguration startup = new(1, 3, 1.0, 4225);
        TempestGame actual = new(startup);
        TempestGame expected = new(startup);
        bool paused = true;
        PlayerInput stepInput = new(
            Fire: true, MouseDeltaX: 0, Left: false, Right: true);
        stepInput = InputSystem.ExcludePausedStepMovement(
            stepInput, steppingWhilePaused: true);

        if (InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: true))
            actual.RunOneStep(stepInput);
        expected.RunOneStep(stepInput);

        Assert.True(paused);
        Assert.Equal(expected.State, actual.State);
        Assert.Equal(expected.Player.EdgePosition, actual.Player.EdgePosition);
        Assert.Equal(expected.Shots.Count, actual.Shots.Count);
        Assert.Equal(expected.PulsePhase, actual.PulsePhase);

        if (InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: false))
            actual.RunOneStep(stepInput);
        Assert.Equal(expected.PulsePhase, actual.PulsePhase);

        if (InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: true))
            actual.RunOneStep(stepInput);
        expected.RunOneStep(stepInput);
        Assert.True(paused);
        Assert.Equal(expected.PulsePhase, actual.PulsePhase);
        Assert.Equal(expected.Player.EdgePosition, actual.Player.EdgePosition);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    public void RestartAcceptsEitherPressEdgeAsOneRequest(bool r, bool p, bool expected)
    {
        Assert.Equal(expected, InputSystem.IsRestartPressed(r, p));
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(false, true, false)]
    [InlineData(true, true, true)]
    public void QuitPreservesOnlyWindowClose(bool close, bool enter, bool expected)
    {
        Assert.Equal(expected, InputSystem.IsQuitRequested(close, enter));
    }

    [Theory]
    [InlineData(false, false, null)]
    [InlineData(true, false, QuitReason.WindowShouldClose)]
    [InlineData(false, true, null)]
    [InlineData(true, true, QuitReason.WindowShouldClose)]
    public void QuitReasonIdentifiesOnlyTheWindowCloseSignal(
        bool close, bool enter, QuitReason? expected)
    {
        Assert.Equal(expected, InputSystem.GetQuitReason(close, enter));
    }

    [Theory]
    [InlineData(false, false, null)]
    [InlineData(true, false, QuitReason.WindowShouldClose)]
    [InlineData(false, true, null)]
    [InlineData(true, true, QuitReason.WindowShouldClose)]
    public void LeaderboardReservationNeverTurnsEnterIntoAnExit(
        bool close, bool enter, QuitReason? expected)
    {
        Assert.Equal(expected,
            InputSystem.GetQuitReason(
                close, enter, enterReservedForLeaderboard: true));
    }

    [Theory]
    [InlineData("normal gameplay")]
    [InlineData("attract gameplay")]
    [InlineData("startup title animation")]
    [InlineData("paused gameplay")]
    [InlineData("starting-level selection")]
    [InlineData("other interactive presentation")]
    public void MainEnterDoesNotExitInteractivePresentation(string presentation)
    {
        _ = presentation;

        Assert.Null(InputSystem.GetQuitReason(
            windowShouldClose: false,
            enterPressed: true,
            enterReservedForLeaderboard: false));
    }

    [Fact]
    public void KeypadEnterDoesNotExit()
    {
        Assert.NotEqual(Raylib_cs.KeyboardKey.Enter, Raylib_cs.KeyboardKey.KpEnter);
        Assert.Null(InputSystem.GetQuitReason(
            windowShouldClose: false,
            enterPressed: false,
            keypadEnterPressed: true,
            enterReservedForLeaderboard: false));
        Assert.False(InputSystem.IsQuitRequested(
            windowShouldClose: false,
            enterPressed: false,
            keypadEnterPressed: true,
            enterReservedForLeaderboard: false));
    }

    [Fact]
    public void LeaderboardEnterEdgeConfirmsOnePositionPerDeliberatePress()
    {
        ArcadeLeaderboard leaderboard = ArcadeLeaderboard.CreateFactoryDefaults();
        Assert.True(leaderboard.TryInsert(
            20_000, "   ", out ArcadeLeaderboard provisional, out int rank));
        InitialsEntrySession session = new(provisional, 20_000, rank);
        PressEdge enterEdge = new(requireReleaseFirst: true);

        Assert.False(enterEdge.Observe(true));
        session.Advance(0, enterEdge.Observe(true));
        Assert.Equal(0, session.CursorIndex);
        Assert.False(enterEdge.Observe(false));
        session.Advance(0, enterEdge.Observe(true));
        for (int tick = 0; tick < 10; tick++)
            session.Advance(0, enterEdge.Observe(true));

        Assert.Equal(1, session.CursorIndex);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    public void RightPressAndRepeatEventsMapToOneForwardNavigationAction(
        bool rightArrowPressed, bool rightArrowRepeated, bool expectedNavigation)
    {
        PlaybackControlInput controls =
            InputSystem.CreatePlaybackControlInput(
                spacePressed: false, rightArrowPressed, rightArrowRepeated, shiftDown: true);

        Assert.False(controls.PauseTogglePressed);
        Assert.Equal(expectedNavigation, controls.ForwardNavigationPressed);
        Assert.True(controls.ShiftDown);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    public void LeftPressAndRepeatEventsMapToOneBackwardNavigationAction(
        bool leftArrowPressed, bool leftArrowRepeated, bool expectedNavigation)
    {
        PlaybackControlInput controls =
            InputSystem.CreatePlaybackControlInput(
                spacePressed: false,
                rightArrowPressed: false,
                rightArrowRepeated: false,
                shiftDown: true,
                leftArrowPressed,
                leftArrowRepeated);

        Assert.False(controls.PauseTogglePressed);
        Assert.False(controls.ForwardNavigationPressed);
        Assert.Equal(expectedNavigation, controls.BackwardNavigationPressed);
        Assert.True(controls.ShiftDown);
    }

    [Theory]
    [InlineData(LevelState.GameOver)]
    [InlineData(LevelState.Complete)]
    public void PAliasAndRUseIdenticalExistingRestartOrReplay(LevelState state)
    {
        TempestGame fromR = new(level3GeometryTest: true, startingLives: 5);
        TempestGame fromP = new(level3GeometryTest: true, startingLives: 5);
        foreach (TempestGame game in new[] { fromR, fromP })
        {
            game.Score.Add(125);
            game.Player.Lives = 2;
            game.CurrentLevel.State = state;
        }
        Level previousR = fromR.CurrentLevel;
        Level previousP = fromP.CurrentLevel;

        fromR.RunOneStep(restartPressed: InputSystem.IsRestartPressed(true, false));
        fromP.RunOneStep(restartPressed: InputSystem.IsRestartPressed(false, true));

        Assert.NotSame(previousR, fromR.CurrentLevel);
        Assert.NotSame(previousP, fromP.CurrentLevel);
        Assert.Same(fromR.CurrentLevel.Configuration, fromP.CurrentLevel.Configuration);
        Assert.Equal(fromR.State, fromP.State);
        Assert.Equal(fromR.Score.Score, fromP.Score.Score);
        Assert.Equal(fromR.Player.Lives, fromP.Player.Lives);
        Assert.Equal(fromR.SuperZapperChargesRemaining, fromP.SuperZapperChargesRemaining);

        // Subsequent held frames have no new press edge at the Raylib boundary.
        Level restarted = fromP.CurrentLevel;
        fromP.CurrentLevel.State = state;
        for (int frame = 0; frame < 5; frame++)
            fromP.RunOneStep(restartPressed: InputSystem.IsRestartPressed(false, false));
        Assert.Same(restarted, fromP.CurrentLevel);
        Assert.Equal(state, fromP.State);
    }

    [Theory]
    [InlineData(LevelState.Playing)]
    [InlineData(LevelState.PlayerDying)]
    [InlineData(LevelState.ExitDelay)]
    [InlineData(LevelState.ExitZoom)]
    [InlineData(LevelState.ReverseZoom)]
    [InlineData(LevelState.AvoidSpikes)]
    public void PAliasDoesNotEnableRestartOutsideExistingEndStates(LevelState state)
    {
        TempestGame game = new(startingLives: 5);
        Level level = game.CurrentLevel;
        game.Score.Add(125);
        game.CurrentLevel.State = state;

        game.RunOneStep(restartPressed: InputSystem.IsRestartPressed(false, true));

        Assert.Same(level, game.CurrentLevel);
        Assert.Equal(125, game.Score.Score);
    }
}
