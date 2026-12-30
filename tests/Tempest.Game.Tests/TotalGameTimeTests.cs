using Raylib_cs;
using Tempest.Game.Debug;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class TotalGameTimeTests
{
    [Fact]
    public void NewGameAndDirectLevelStartAtZero()
    {
        Assert.Equal(0, new TempestGame().TotalGameTimeSimulationTicks);
        Assert.Equal(
            0,
            new TempestGame(startingProductionLevel: 27).TotalGameTimeSimulationTicks);
    }

    [Fact]
    public void OneSimulationUpdateAdvancesOneTick()
    {
        TempestGame game = new();

        game.RunOneStep();

        Assert.Equal(1, game.TotalGameTimeSimulationTicks);
        Assert.Equal("00:00:00", game.TotalGameTime);
    }

    [Fact]
    public void SixtySimulationUpdatesProduceOneSecond()
    {
        TempestGame game = new();

        Step(game, TempestGame.SimulationUpdatesPerSecond);

        Assert.Equal(
            TempestGame.SimulationUpdatesPerSecond,
            game.TotalGameTimeSimulationTicks);
        Assert.Equal("00:00:01", game.TotalGameTime);
    }

    [Fact]
    public void PauseDoesNotAdvanceAndSingleStepDoesAdvance()
    {
        TempestGame game = new();
        Step(game, 12);
        bool paused = true;

        if (InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: false))
            game.RunOneStep();
        Assert.Equal(12, game.TotalGameTimeSimulationTicks);

        if (InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: true))
            game.RunOneStep();
        Assert.Equal(13, game.TotalGameTimeSimulationTicks);
    }

    [Theory]
    [InlineData(0.25, 15)]
    [InlineData(1.0, 60)]
    [InlineData(4.0, 240)]
    public void SpeedControlsChangeExecutedUpdatesNotTheirMeaning(
        double multiplier,
        int expectedDisplayedFps)
    {
        InteractiveSpeedOptions? options = null;
        Assert.True(InteractiveSpeedOptions.TryCreate(multiplier, out options));
        TempestGame game = new();

        Step(game, options.TargetFramesPerSecond);

        Assert.Equal(expectedDisplayedFps, options.TargetFramesPerSecond);
        Assert.Equal(
            options.TargetFramesPerSecond / TempestGame.SimulationUpdatesPerSecond,
            game.TotalGameTimeSimulationTicks /
                TempestGame.SimulationUpdatesPerSecond);
    }

    [Fact]
    public void RenderingDoesNotAdvanceTimer()
    {
        TempestGame game = new();
        VectorRenderer renderer = new(game);
        game.RunOneStep();

        for (int draw = 0; draw < 10; draw++)
            _ = renderer.RenderPortraitDevelopmentDiagnostics();

        Assert.Equal(1, game.TotalGameTimeSimulationTicks);
    }

    [Fact]
    public void DeathAndReconstructionPreserveGameTime()
    {
        TempestGame game = new();
        Step(game, 10);
        Level level = game.CurrentLevel;
        game.Player.Lives = 2;

        Assert.True(InvokeKillPlayer(game));
        Step(game, TempestGame.PlayerDeathTicks);

        Assert.Same(level, game.CurrentLevel);
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Equal(1, game.Player.Lives);
        Assert.Equal(10 + TempestGame.PlayerDeathTicks,
            game.TotalGameTimeSimulationTicks);
    }

    [Fact]
    public void LevelTransitionAndApproachPreserveGameTime()
    {
        TempestGame game = new();
        Step(game, 7);
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);

        game.RunOneStep();

        Assert.Equal(LevelState.Approach, game.State);
        Assert.Equal(8, game.TotalGameTimeSimulationTicks);
        Step(game, LevelApproach.DurationTicks);
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Equal(
            8 + LevelApproach.DurationTicks,
            game.TotalGameTimeSimulationTicks);
    }

    [Fact]
    public void GameOverEntryFreezesTimerAndRestartResetsIt()
    {
        TempestGame game = new(startingProductionLevel: 4);
        Step(game, 15);
        game.Player.Lives = 1;
        Assert.True(InvokeKillPlayer(game));
        Step(game, TempestGame.PlayerDeathTicks);
        Assert.Equal(LevelState.GameOverPresentation, game.State);
        long frozenTicks = game.TotalGameTimeSimulationTicks;

        Step(game, 500);

        Assert.True(game.GameOver);
        Assert.Equal(frozenTicks, game.TotalGameTimeSimulationTicks);
        game.RunOneStep(restartPressed: true);
        Assert.Equal(0, game.TotalGameTimeSimulationTicks);
        Assert.Equal("00:00:00", game.TotalGameTime);
        Assert.Equal(1, game.CurrentLevel.Configuration.DisplayedLevel);
    }

    [Theory]
    [InlineData(0, "00:00:00")]
    [InlineData(59, "00:00:00")]
    [InlineData(60, "00:00:01")]
    [InlineData(3_599, "00:00:59")]
    [InlineData(3_600, "00:01:00")]
    [InlineData(216_000, "01:00:00")]
    [InlineData(5_445_240, "25:12:34")]
    public void DurationFormattingUsesCompletedWholeSeconds(
        long ticks,
        string expected)
    {
        Assert.Equal(
            expected,
            SimulationTimeFormatter.FormatHhMmSs(
                ticks,
                TempestGame.SimulationUpdatesPerSecond));
    }

    [Fact]
    public void DiagnosticUsesExactLabelStyleAndPlacement()
    {
        TempestGame game = new();
        VectorRenderer renderer = new(game);
        Step(game, TempestGame.SimulationUpdatesPerSecond);

        IReadOnlyList<PresentationTextVectorLine> lines =
            renderer.RenderPortraitDevelopmentDiagnostics();
        PresentationTextVectorLine[] gameLabelLines =
            lines.Where(line => line.Text == "GAME TIME:").ToArray();
        float gameLabelY = gameLabelLines.Min(line =>
            MathF.Min(line.Start.Y, line.End.Y));
        float nextDiagnosticY =
            gameLabelY + DisplayConfiguration.DevelopmentDiagnosticHostLineAdvance;
        PresentationTextVectorLine[] timerLines =
            gameLabelLines.Concat(lines.Where(line =>
                line.Text == "00:00:01" &&
                line.Start.Y < nextDiagnosticY &&
                line.End.Y < nextDiagnosticY))
                .ToArray();
        PresentationTextVectorLine[] livesLines =
            lines.Where(line => line.Text == "Lives: 3").ToArray();
        PresentationTextVectorLine[] speedLines =
            lines.Where(line => line.Text == "Speed: 100%").ToArray();

        Assert.NotEmpty(timerLines);
        Assert.NotEmpty(livesLines);
        Assert.NotEmpty(speedLines);
        Assert.All(timerLines, line => Assert.Equal(Color.Green, line.Color));
        float timerY = timerLines.Min(line => MathF.Min(line.Start.Y, line.End.Y));
        float livesY = livesLines.Max(line => MathF.Max(line.Start.Y, line.End.Y));
        float speedY = speedLines.Min(line => MathF.Min(line.Start.Y, line.End.Y));
        Assert.True(timerY > livesY);
        Assert.True(speedY > timerY);
        Assert.All(timerLines, line =>
        {
            Assert.True(line.Start.X < DisplayConfiguration.PortraitViewportLeft);
            Assert.True(line.End.X < DisplayConfiguration.PortraitViewportLeft);
        });
    }

    [Fact]
    public void MainGameplayHudDoesNotContainGameTime()
    {
        TempestGame game = new();
        IReadOnlyList<AtariHudLine> initialHud = AtariHudVector.Render(game);

        game.RunOneStep();

        Assert.Equal(initialHud, AtariHudVector.Render(game));
    }

    private static void Step(TempestGame game, int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
            game.RunOneStep();
    }

    private static bool InvokeKillPlayer(TempestGame game) =>
        (bool)typeof(TempestGame).GetMethod(
            "KillPlayer",
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.Invoke(game, null)!;
}
