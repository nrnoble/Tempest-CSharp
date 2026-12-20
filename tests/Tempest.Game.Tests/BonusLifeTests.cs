using System.Reflection;
using System.Numerics;
using System.Text.Json;
using Raylib_cs;
using Tempest.Game.AttractMode;
using Tempest.Game.Debug;
using Tempest.Game.Levels;
using Tempest.Game.Leaderboard;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class BonusLifeTests
{
    [Fact]
    public void BonusLivesParsingDefaultsAndSupportsOnlyApprovedIntervals()
    {
        Assert.True(DebugController.TryParseBonusLives([], out int defaultInterval,
            out string? defaultError));
        Assert.Equal(20_000, defaultInterval);
        Assert.Null(defaultError);

        foreach (int expected in new[] { 0, 5_000, 10_000, 15_000, 20_000 })
        {
            Assert.True(DebugController.TryParseBonusLives(
                ["--BonusLives", expected.ToString(
                    System.Globalization.CultureInfo.InvariantCulture)],
                out int actual, out string? error), error);
            Assert.Equal(expected, actual);
            Assert.Null(error);
        }
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("1")]
    [InlineData("5000.0")]
    [InlineData("not-a-number")]
    [InlineData("")]
    public void BonusLivesParsingRejectsUnsupportedAndMalformedValues(string value)
    {
        Assert.False(DebugController.TryParseBonusLives(
            ["--BonusLives", value], out _, out string? error));
        Assert.NotNull(error);
    }

    [Fact]
    public void BonusLivesParsingRejectsMissingDuplicateAndInlineValues()
    {
        string[][] invalid =
        [
            ["--BonusLives"],
            ["--BonusLives", "--level", "9"],
            ["--BonusLives=5000"],
            ["--BonusLives", "5000", "--BonusLives", "10000"]
        ];

        foreach (string[] arguments in invalid)
        {
            Assert.False(DebugController.TryParseBonusLives(arguments, out _, out string? error));
            Assert.NotNull(error);
        }
    }

    [Fact]
    public void BonusLivesComposesWithExistingStartupAndRecordingOptions()
    {
        string[] arguments =
        [
            "--record-gameplay", "session.json",
            "--level", "9",
            "--ScoreSize", "0.75",
            "--BonusLives", "5000"
        ];

        Assert.True(DebugController.TryParseGameplayFileCommand(
            arguments, out GameplayFileCommand? command, out string? error), error);
        Assert.Equal(GameplayFileMode.Record, command!.Mode);
        Assert.True(DebugController.TryParseStartingScore(
            ["--StartingScore", "19000", "--BonusLives", "5000"],
            out int? startingScore, out _));
        Assert.True(DebugController.TryParseBonusLives(arguments, out int interval, out _));
        Assert.True(DebugController.TryParseScoreSizeOptions(arguments, out _, out _));
        Assert.Equal(19_000, startingScore);
        Assert.Equal(5_000, interval);
        Assert.False(ApplicationStartupPolicy.UsesAttractMode(arguments));
        Assert.True(ApplicationStartupPolicy.UsesAttractMode(
            ["--BonusLives", "5000"]));
    }

    [Theory]
    [InlineData(4_999, 0)]
    [InlineData(5_000, 1)]
    [InlineData(5_001, 1)]
    [InlineData(21_000, 4)]
    public void ScoreCrossingsAwardTheExpectedLives(int points, int expectedAwards)
    {
        TempestGame game = new(bonusLifeInterval: 5_000);

        game.Score.Add(points);

        Assert.Equal(3 + expectedAwards, game.Player.Lives);
    }

    [Fact]
    public void MultipleCrossingsAreAwardedSynchronouslyAndNeverRepeated()
    {
        TempestGame game = new(bonusLifeInterval: 5_000);
        game.Score.Add(4_000);

        game.Score.Add(17_000);

        Assert.Equal(21_000, game.Score.Score);
        Assert.Equal(7, game.Player.Lives);
        for (int tick = 0; tick < 3; tick++)
            game.RunOneStep();
        _ = AtariHudVector.Render(game, new AtariHudCalibrationOptions(),
            ArcadeLeaderboard.CreateFactoryDefaults().TopEntry).ToArray();
        Assert.Equal(7, game.Player.Lives);
    }

    [Fact]
    public void DisabledBonusLivesPreserveOrdinaryScoreAndLifeLifecycle()
    {
        TempestGame game = new(startingLives: 2, bonusLifeInterval: 0);

        game.Score.Add(100_000);

        Assert.Equal(100_000, game.Score.Score);
        Assert.Equal(2, game.Player.Lives);
    }

    [Fact]
    public void EarnedLifeIsAvailableBeforeSubsequentDeathProcessing()
    {
        TempestGame game = new(startingLives: 1, bonusLifeInterval: 5_000);

        game.Score.Add(5_000);
        Assert.Equal(2, game.Player.Lives);

        InvokeKillPlayer(game);
        for (int tick = 0; tick < TempestGame.PlayerDeathTicks; tick++)
            game.RunOneStep();

        Assert.False(game.GameOver);
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Equal(1, game.Player.Lives);
        Assert.Equal(5_000, game.Score.Score);
    }

    [Fact]
    public void DeathLevelTransitionAndUnrelatedUpdatesDoNotRepeatAwards()
    {
        TempestGame game = new(startingLives: 3, bonusLifeInterval: 10_000);
        game.Score.Add(10_000);
        Assert.Equal(4, game.Player.Lives);

        InvokeKillPlayer(game);
        for (int tick = 0; tick < TempestGame.PlayerDeathTicks; tick++)
            game.RunOneStep();
        Assert.Equal(3, game.Player.Lives);

        CompleteSuccessfulExit(game);
        Assert.Equal(3, game.Player.Lives);
        for (int tick = 0; tick < 5; tick++)
            game.RunOneStep();
        Assert.Equal(3, game.Player.Lives);
    }

    [Fact]
    public void PauseAndResumeDoNotRepeatAnAward()
    {
        TempestGame game = new(bonusLifeInterval: 5_000);
        FakeAttractDemonstration demonstration = new(game);
        AttractDemonstrationDefinition definition =
            new("ignored.json", 1, null!);
        AttractFlowCoordinator flow = new(
            [definition],
            _ => demonstration,
            () => game,
            new LeaderboardPostGameController(
                ArcadeLeaderboard.CreateFactoryDefaults()),
            demonstration);
        flow.StartPlayerGame();
        game.Score.Add(5_000);

        flow.Update(new ApplicationFlowInput(PauseTogglePressed: true));
        flow.Update();
        Assert.True(flow.IsPaused);
        Assert.Equal(4, game.Player.Lives);

        flow.Update(new ApplicationFlowInput(PauseTogglePressed: true));
        flow.Update();
        Assert.False(flow.IsPaused);
        Assert.Equal(4, game.Player.Lives);
    }

    [Fact]
    public void NewGameResetsScoreBaselineAndAllowsTheThresholdToAwardAgain()
    {
        TempestGame game = new(startingLives: 2, bonusLifeInterval: 10_000);
        game.Score.Add(10_000);
        Assert.Equal(3, game.Player.Lives);

        InvokeResetGame(game);

        Assert.Equal(0, game.Score.Score);
        Assert.Equal(2, game.Player.Lives);
        game.Score.Add(10_000);
        Assert.Equal(3, game.Player.Lives);
    }

    [Fact]
    public void StartingLevelCompletionBonusUsesTheSameImmediateAwards()
    {
        StartingLevelCompletionBonus bonus = new(9, 54_000);
        TempestGame game = new(
            startingProductionLevel: 9,
            startingLevelCompletionBonus: bonus,
            bonusLifeInterval: 20_000);
        game.Score.Add(1_000);

        CompleteSuccessfulExit(game);

        Assert.Equal(55_000, game.Score.Score);
        Assert.Equal(5, game.Player.Lives);
        Assert.True(bonus.IsAwarded);
        CompleteSuccessfulExit(game);
        Assert.Equal(5, game.Player.Lives);
    }

    [Fact]
    public void StartingScoreSetsBaselineWithoutHistoricalAwards()
    {
        TempestGame game = new(startingScore: 999_100, bonusLifeInterval: 20_000);

        Assert.Equal(999_100, game.Score.Score);
        Assert.Equal(3, game.Player.Lives);

        game.Score.Add(899);
        Assert.Equal(3, game.Player.Lives);
        game.Score.Add(1);
        Assert.Equal(4, game.Player.Lives);
    }

    [Theory]
    [InlineData(0, "NO BONUS LIVES")]
    [InlineData(5_000, "BONUS EVERY 5000")]
    [InlineData(10_000, "BONUS EVERY 10000")]
    [InlineData(15_000, "BONUS EVERY 15000")]
    [InlineData(20_000, "BONUS EVERY 20000")]
    public void LeaderboardUsesActiveCenteredMessageWithoutChangingLayout(
        int interval,
        string expectedMessage)
    {
        LeaderboardScreenModel baseline = CreateLeaderboardModel(20_000);
        LeaderboardScreenModel configured = CreateLeaderboardModel(interval);
        LeaderboardVectorLine[] baselineLines =
            LeaderboardVectorRenderer.Render(baseline).ToArray();
        LeaderboardVectorLine[] configuredLines =
            LeaderboardVectorRenderer.Render(configured).ToArray();

        Assert.Contains(configuredLines, line =>
            line.Text == expectedMessage && line.Color == CyclePaletteResolver.Cyan);
        (Vector2 Min, Vector2 Max) bounds =
            GetBounds(configuredLines, expectedMessage);
        Assert.Equal(DisplayConfiguration.PortraitLogicalWidth / 2f,
            (bounds.Min.X + bounds.Max.X) / 2f, precision: 3);
        Assert.Equal(
            baselineLines.Where(line => line.Text != "BONUS EVERY 20000"),
            configuredLines.Where(line => line.Text != expectedMessage));
    }

    [Fact]
    public void EveryBonusLivesConfigurationRemainsLeaderboardEligible()
    {
        foreach (int interval in new[] { 0, 5_000, 10_000, 15_000, 20_000 })
        {
            LeaderboardPostGameController controller = new(
                ArcadeLeaderboard.CreateFactoryDefaults(),
                bonusLifeInterval: interval);

            controller.BeginCompletedGame(20_000);

            Assert.Equal(LeaderboardScreenPhase.EnteringInitials, controller.Phase);
            Assert.Equal(interval, controller.Screen.BonusLifeInterval);
        }
    }

    [Fact]
    public void NewRecordingsPersistBonusLives()
    {
        string path = Path.Combine(Path.GetTempPath(), $"tempest-bonus-{Guid.NewGuid():N}.json");
        try
        {
            GameplayStartupConfiguration startup =
                new(1, 3, 1.0, 1981, bonusLifeInterval: 5_000);
            PlayerInputRecorder recorder = new(startup);
            recorder.CaptureTick(0, default);

            GameplayRecordingFile.SaveNew(path, recorder);

            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
            Assert.Equal(5_000,
                document.RootElement.GetProperty("BonusLifeInterval").GetInt32());
            GameplayRecording recording = GameplayRecordingFile.LoadRecording(path);
            Assert.Equal(5_000, recording.StartupConfiguration.BonusLifeInterval);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    [Fact]
    public void LegacyRecordingsLoadWithBonusLivesDisabled()
    {
        string path = Path.Combine(Path.GetTempPath(),
            $"tempest-legacy-bonus-{Guid.NewGuid():N}.json");
        try
        {
            File.WriteAllText(path,
                """
                {
                  "Format": "tempest-gameplay-input",
                  "Version": 1,
                  "RandomSeed": 1981,
                  "StartingScenario": "level1",
                  "DurationTicks": 0,
                  "Frames": []
                }
                """);

            GameplayRecording recording = GameplayRecordingFile.LoadRecording(path);

            Assert.Equal(BonusLifeConfiguration.Disabled,
                recording.StartupConfiguration.BonusLifeInterval);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    private static LeaderboardScreenModel CreateLeaderboardModel(int interval) =>
        new(
            LeaderboardScreenPhase.Display,
            ArcadeLeaderboard.CreateFactoryDefaults(),
            null,
            0,
            "   ",
            24_265,
            interval);

    private static (Vector2 Min, Vector2 Max) GetBounds(
        IReadOnlyList<LeaderboardVectorLine> lines,
        string text)
    {
        LeaderboardVectorLine[] selected =
            lines.Where(line => line.Text == text).ToArray();
        Assert.NotEmpty(selected);
        return (
            new Vector2(
                selected.Min(line => MathF.Min(line.Start.X, line.End.X)),
                selected.Min(line => MathF.Min(line.Start.Y, line.End.Y))),
            new Vector2(
                selected.Max(line => MathF.Max(line.Start.X, line.End.X)),
                selected.Max(line => MathF.Max(line.Start.Y, line.End.Y))));
    }

    private static void CompleteSuccessfulExit(TempestGame game) =>
        typeof(TempestGame).GetMethod(
            "CompleteSuccessfulExit",
            BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(game, null);

    private static void InvokeKillPlayer(TempestGame game) =>
        typeof(TempestGame).GetMethod(
            "KillPlayer",
            BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(game, null);

    private static void InvokeResetGame(TempestGame game) =>
        typeof(TempestGame).GetMethod(
            "ResetGame",
            BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(game, null);

    private sealed class FakeAttractDemonstration(TempestGame game)
        : IAttractDemonstration
    {
        public TempestGame Game { get; } = game;
        public bool IsComplete => false;
        public int StartingLevel => 1;
        public void Step() { }
    }
}
