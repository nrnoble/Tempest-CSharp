using System.Reflection;
using Raylib_cs;
using Tempest.Game.Debug;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class TotalLevelTimeTests
{
    [Fact]
    public void NewGameAndDirectLevelStartAtZero()
    {
        Assert.Equal(0, new TempestGame().TotalLevelTimeSimulationTicks);
        Assert.Equal(
            0,
            new TempestGame(startingProductionLevel: 27)
                .TotalLevelTimeSimulationTicks);
    }

    [Fact]
    public void SimulationUpdatesAdvanceCompletedWholeSeconds()
    {
        TempestGame game = new();

        game.RunOneStep();
        Assert.Equal(1, game.TotalLevelTimeSimulationTicks);
        Assert.Equal("00:00:00", game.TotalLevelTime);

        Step(game, TempestGame.SimulationUpdatesPerSecond - 1);
        Assert.Equal(
            TempestGame.SimulationUpdatesPerSecond,
            game.TotalLevelTimeSimulationTicks);
        Assert.Equal("00:00:01", game.TotalLevelTime);
    }

    [Theory]
    [InlineData(3_600, "00:01:00")]
    [InlineData(216_000, "01:00:00")]
    [InlineData(5_445_240, "25:12:34")]
    public void DurationFormattingSupportsRolloverAndLongDurations(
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
    public void DeathAndReconstructionPreserveLevelTime()
    {
        TempestGame game = new();
        Step(game, 10);
        game.Player.Lives = 2;
        Level level = game.CurrentLevel;

        Assert.True(InvokeKillPlayer(game));
        Step(game, TempestGame.PlayerDeathTicks);

        Assert.Same(level, game.CurrentLevel);
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Equal(
            10 + TempestGame.PlayerDeathTicks,
            game.TotalLevelTimeSimulationTicks);
    }

    [Fact]
    public void ExitCompletesBeforeTimerFreezesDuringApproach()
    {
        TempestGame game = new();
        Step(game, 7);
        for (int enemy = 0; enemy < game.CurrentLevel.EnemySupply; enemy++)
            game.CurrentLevel.RecordEnemyDestroyed();
        game.CurrentLevel.ResetAfterDeath();

        game.RunOneStep();

        Assert.Equal(LevelState.ExitDelay, game.State);
        Assert.Equal(8, game.TotalLevelTimeSimulationTicks);
        for (int update = 0;
             update < 200 && game.State != LevelState.Approach;
             update++)
            game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.True(game.TotalLevelTimeSimulationTicks > 8);
        long completedLevelTime = game.TotalLevelTimeSimulationTicks;
        long gameTimeAtExit = game.TotalGameTimeSimulationTicks;

        Step(game, LevelApproach.DurationTicks - 1);

        Assert.Equal(LevelState.Approach, game.State);
        Assert.Equal(
            completedLevelTime,
            game.TotalLevelTimeSimulationTicks);
        Assert.Equal(
            gameTimeAtExit + LevelApproach.DurationTicks - 1,
            game.TotalGameTimeSimulationTicks);
    }

    [Fact]
    public void NextLevelResetsWhenApproachCompletes()
    {
        TempestGame game = new();
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        Step(game, 1);
        long completedLevelTime = game.TotalLevelTimeSimulationTicks;
        Assert.Equal(LevelState.Approach, game.State);

        Step(game, LevelApproach.DurationTicks - 1);
        Assert.Equal(
            completedLevelTime,
            game.TotalLevelTimeSimulationTicks);

        Step(game, 1);
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Equal(0, game.TotalLevelTimeSimulationTicks);

        Step(game, 1);
        Assert.Equal(1, game.TotalLevelTimeSimulationTicks);
    }

    [Fact]
    public void TerminalCompletionFreezesLevelTimeWithoutStartingAnApproach()
    {
        TempestGame game = new(terminalDisplayedLevel: 1);
        Step(game, 9);
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);

        game.RunOneStep();

        Assert.Equal(LevelState.Complete, game.State);
        Assert.Null(game.CurrentApproach);
        long completedLevelTime = game.TotalLevelTimeSimulationTicks;
        Step(game, 100);
        Assert.Equal(completedLevelTime, game.TotalLevelTimeSimulationTicks);
    }

    [Fact]
    public void GameOverFreezesAndNewGameResetsLevelTime()
    {
        TempestGame game = new(startingProductionLevel: 4);
        Step(game, 15);
        game.Player.Lives = 1;
        Assert.True(InvokeKillPlayer(game));
        Step(game, TempestGame.PlayerDeathTicks);
        Assert.Equal(LevelState.GameOverPresentation, game.State);
        long frozenTicks = game.TotalLevelTimeSimulationTicks;

        Step(game, 500);

        Assert.True(game.GameOver);
        Assert.Equal(frozenTicks, game.TotalLevelTimeSimulationTicks);
        game.RunOneStep(restartPressed: true);
        Assert.Equal(0, game.TotalLevelTimeSimulationTicks);
        Assert.Equal("00:00:00", game.TotalLevelTime);
    }

    [Fact]
    public void PauseDoesNotAdvanceLevelTime()
    {
        TempestGame game = new();
        Step(game, 12);
        bool paused = true;

        if (InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: false))
            game.RunOneStep();
        Assert.Equal(12, game.TotalLevelTimeSimulationTicks);

        if (InputSystem.ShouldRunLiveSimulation(paused, stepForwardPressed: true))
            game.RunOneStep();
        Assert.Equal(13, game.TotalLevelTimeSimulationTicks);
    }

    [Theory]
    [InlineData(0.25, 15)]
    [InlineData(1.0, 60)]
    [InlineData(4.0, 240)]
    public void SpeedChangesExecutedUpdatesNotTheirMeaning(
        double multiplier,
        int expectedDisplayedFps)
    {
        Assert.True(
            InteractiveSpeedOptions.TryCreate(multiplier, out InteractiveSpeedOptions? options));
        TempestGame game = new();

        Step(game, options!.TargetFramesPerSecond);

        Assert.Equal(expectedDisplayedFps, options.TargetFramesPerSecond);
        Assert.Equal(
            expectedDisplayedFps / TempestGame.SimulationUpdatesPerSecond,
            game.TotalLevelTimeSimulationTicks /
                TempestGame.SimulationUpdatesPerSecond);
    }

    [Fact]
    public void RenderingDoesNotAdvanceLevelTime()
    {
        TempestGame game = new();
        VectorRenderer renderer = new(game);
        game.RunOneStep();

        for (int draw = 0; draw < 10; draw++)
            _ = renderer.RenderPortraitDevelopmentDiagnostics();

        Assert.Equal(1, game.TotalLevelTimeSimulationTicks);
    }

    [Fact]
    public void DiagnosticEntriesUseExactColorsAndSharedTimeColumn()
    {
        TempestGame game = new();
        VectorRenderer renderer = new(game);
        Step(game, TempestGame.SimulationUpdatesPerSecond);
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Step(game, TempestGame.SimulationUpdatesPerSecond);

        IReadOnlyList<PresentationTextVectorLine> lines =
            renderer.RenderPortraitDevelopmentDiagnostics();
        PresentationTextVectorLine[] gameLabel =
            lines.Where(line => line.Text == "GAME TIME:").ToArray();
        PresentationTextVectorLine[] levelLabel =
            lines.Where(line => line.Text == "LEVEL TIME:").ToArray();
        PresentationTextVectorLine[] gameValue =
            lines.Where(line => line.Text == "00:00:02").ToArray();
        PresentationTextVectorLine[] levelValue =
            lines.Where(line => line.Text == "00:00:01").ToArray();

        Assert.NotEmpty(gameLabel);
        Assert.NotEmpty(levelLabel);
        Assert.NotEmpty(gameValue);
        Assert.NotEmpty(levelValue);
        Assert.All(gameLabel, line => Assert.Equal(Color.Green, line.Color));
        Assert.All(gameValue, line => Assert.Equal(Color.Green, line.Color));
        Assert.All(levelLabel, line => Assert.Equal(Color.Blue, line.Color));
        Assert.All(levelValue, line => Assert.Equal(Color.Blue, line.Color));
        Assert.Equal(MinX(gameLabel), MinX(levelLabel));
        Assert.Equal(MinX(gameValue), MinX(levelValue));
        Assert.True(MinX(gameValue) > MaxX(gameLabel));
        Assert.True(MinX(levelValue) > MaxX(levelLabel));
        Assert.True(MaxY(gameLabel) < MinY(levelLabel));
        Assert.Equal(
            DisplayConfiguration.DevelopmentDiagnosticHostLineAdvance,
            MinY(levelLabel) - MinY(gameLabel),
            precision: 3);
        Assert.All(
            gameLabel.Concat(levelLabel).Concat(gameValue).Concat(levelValue),
            line =>
            {
                Assert.True(line.Start.X < DisplayConfiguration.PortraitViewportLeft);
                Assert.True(line.End.X < DisplayConfiguration.PortraitViewportLeft);
            });
        PresentationTextVectorLine[] speedLines =
            lines.Where(line => line.Text == "Speed: 100%").ToArray();
        Assert.NotEmpty(speedLines);
        Assert.True(MinY(speedLines) > MaxY(levelLabel));
    }

    [Fact]
    public void MainGameplayHudDoesNotContainEitherTimer()
    {
        TempestGame game = new();
        IReadOnlyList<AtariHudLine> initialHud = AtariHudVector.Render(game);

        Step(game, 10);

        Assert.Equal(initialHud, AtariHudVector.Render(game));
    }

    private static float MinX(IEnumerable<PresentationTextVectorLine> lines) =>
        lines.Min(line => MathF.Min(line.Start.X, line.End.X));

    private static float MaxX(IEnumerable<PresentationTextVectorLine> lines) =>
        lines.Max(line => MathF.Max(line.Start.X, line.End.X));

    private static float MinY(IEnumerable<PresentationTextVectorLine> lines) =>
        lines.Min(line => MathF.Min(line.Start.Y, line.End.Y));

    private static float MaxY(IEnumerable<PresentationTextVectorLine> lines) =>
        lines.Max(line => MathF.Max(line.Start.Y, line.End.Y));

    private static void Step(TempestGame game, int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
            game.RunOneStep();
    }

    private static bool InvokeKillPlayer(TempestGame game) =>
        (bool)typeof(TempestGame).GetMethod(
            "KillPlayer",
            BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(game, null)!;
}
