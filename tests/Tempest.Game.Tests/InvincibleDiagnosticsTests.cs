using System.Reflection;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class InvincibleDiagnosticsTests
{
    [Fact]
    public void EnemyBulletDestroysBlasterNormallyWhenDiagnosticIsOmitted()
    {
        TempestGame game = new(startingLives: 10);
        EnemyBullet bullet = new(game.Player.EdgeIndex, Level.Depth - 3);
        GetGameList<EnemyBullet>(game, "enemyBullets").Add(bullet);

        game.RunOneStep();

        Assert.Equal(LevelState.PlayerDying, game.State);
        Assert.Equal(10, game.Player.Lives);
        Assert.Equal(60, game.DeathTicks);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(16)]
    [InlineData(24)]
    public void InvincibleEnemyBulletHasNoLifeOrDeathStateAtRepresentativeLevels(int level)
    {
        TempestGame game = new(
            startingLives: 10,
            startingProductionLevel: level,
            invincible: true);
        int lives = game.Player.Lives;

        for (int hit = 0; hit < 3; hit++)
        {
            EnemyBullet bullet = new(game.Player.EdgeIndex, Level.Depth - 3);
            GetGameList<EnemyBullet>(game, "enemyBullets").Add(bullet);
            game.RunOneStep();

            Assert.True(game.Invincible);
            Assert.Equal(LevelState.Playing, game.State);
            Assert.Equal(lives, game.Player.Lives);
            Assert.Equal(0, game.DeathTicks);
            Assert.Equal(0, game.DeathPresentation.ElapsedTicks);
        }

        for (int tick = 0; tick < 120; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Equal(lives, game.Player.Lives);
        Assert.Equal(0, game.DeathTicks);
        Assert.Equal(0, game.DeathPresentation.ElapsedTicks);

        game.RunOneStep(new PlayerInput(true, 0, false, false));
        Assert.NotEmpty(game.Shots);
        game.RunOneStep(new PlayerInput(false, 1, false, false, true));
        Assert.Equal(LevelState.Playing, game.State);
        Assert.True(game.SuperZapper.ChargesRemaining >= 0);
    }

    [Fact]
    public void InvincibleSpikeContactPreservesPlayingStateAndEnemyBulletSimulation()
    {
        TempestGame game = new(startingLives: 10, invincible: true);
        game.CurrentLevel.CreateSpike(game.Player.EdgeIndex, 60);
        EnemyBullet bullet = new(game.Player.EdgeIndex, Level.Depth - 3);
        GetGameList<EnemyBullet>(game, "enemyBullets").Add(bullet);

        game.RunOneStep();

        Assert.Equal(LevelState.Playing, game.State);
        Assert.Equal(10, game.Player.Lives);
        Assert.Equal(0, game.DeathTicks);
        Assert.Equal(60, Assert.Single(game.Spikes).Height);
    }

    [Fact]
    public void InvincibleDoesNotChangeUnsupportedDirectLevelBoundary()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new TempestGame(startingProductionLevel: 100, invincible: true));
        TempestGame level34 = new(startingProductionLevel: 34, invincible: true);
        Assert.True(level34.Invincible);
        Assert.Same(LevelConfiguration.Level34Production, level34.CurrentLevel.Configuration);
        TempestGame level25 = new(startingProductionLevel: 25, invincible: true);
        Assert.True(level25.Invincible);
        Assert.Same(LevelConfiguration.Level25Production, level25.CurrentLevel.Configuration);
        TempestGame level26 = new(startingProductionLevel: 26, invincible: true);
        Assert.True(level26.Invincible);
        Assert.Same(LevelConfiguration.Level26Production, level26.CurrentLevel.Configuration);
        TempestGame level27 = new(startingProductionLevel: 27, invincible: true);
        Assert.True(level27.Invincible);
        Assert.Same(LevelConfiguration.Level27Production, level27.CurrentLevel.Configuration);
        TempestGame level28 = new(startingProductionLevel: 28, invincible: true);
        Assert.True(level28.Invincible);
        Assert.Same(LevelConfiguration.Level28Production, level28.CurrentLevel.Configuration);
        TempestGame level29 = new(startingProductionLevel: 29, invincible: true);
        Assert.True(level29.Invincible);
        Assert.Same(LevelConfiguration.Level29Production, level29.CurrentLevel.Configuration);
    }

    private static List<T> GetGameList<T>(object instance, string fieldName)
    {
        FieldInfo field = instance.GetType().GetField(
            fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"No field '{fieldName}'.");
        return Assert.IsAssignableFrom<List<T>>(field.GetValue(instance));
    }
}
