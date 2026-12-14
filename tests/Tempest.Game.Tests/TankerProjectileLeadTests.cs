using Tempest.Game;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class TankerProjectileLeadTests
{
    [Theory]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    [InlineData(23)]
    [InlineData(24)]
    [InlineData(25)]
    [InlineData(26)]
    [InlineData(31)]
    [InlineData(32)]
    [InlineData(33)]
    public void ProductionTankerShotKeepsLeadAcrossSupportedLevels(int displayedLevel)
    {
        (TempestGame game, Tanker tanker, EnemyBullet bullet,
            float tankerHeight, float bulletHeight) =
            FireProductionTankerShot(displayedLevel);

        LevelConfiguration configuration = Assert.IsType<LevelConfiguration>(
            LevelProgression.GetDirectStartLevel(displayedLevel));
        Assert.Equal(configuration.Flipper.ClimbSpeed, tanker.ClimbSpeed);
        Assert.Equal(configuration.EnemyBulletMovementSpeed, bullet.MovementSpeed);
        Assert.Equal(tanker.Height, bullet.Height);
        for (int tick = 0; tick < 8; tick++)
        {
            game.RunOneStep();
            Assert.True(bullet.Height > tanker.Height);
        }

        Assert.True(bullet.Height - bulletHeight > tanker.Height - tankerHeight);
    }

    [Fact]
    public void LevelsOneThroughTwentyKeepTheExistingProjectileMovementSpeed()
    {
        for (int displayedLevel = 1; displayedLevel <= 20; displayedLevel++)
        {
            LevelConfiguration configuration = Assert.IsType<LevelConfiguration>(
                LevelProgression.GetDirectStartLevel(displayedLevel));

            Assert.Equal(
                EnemyBullet.DefaultMovementSpeed,
                configuration.EnemyBulletMovementSpeed);
        }
    }

    [Fact]
    public void LevelsTwentyOneThroughTwentySixShareOneSpeedAboveTheirTankerMovement()
    {
        LevelConfiguration[] configurations = Enumerable.Range(21, 6)
            .Select(displayedLevel => Assert.IsType<LevelConfiguration>(
                LevelProgression.GetDirectStartLevel(displayedLevel)))
            .ToArray();
        float sharedSpeed = Assert.Single(
            configurations.Select(configuration => configuration.EnemyBulletMovementSpeed)
                .Distinct());

        Assert.All(configurations, configuration =>
            Assert.True(sharedSpeed > configuration.Flipper.ClimbSpeed));
    }

    [Fact]
    public void LevelTwentyOneSpikerShotUsesSharedSpeedAndOutpacesItsSpiker()
    {
        LevelConfiguration configuration = LevelConfiguration.Level21Production;
        Level level = new(configuration);
        Spiker spiker = new(edgeIndex: 2,
            speed: Level21WaveSelection.MediumSpikerSpeed);
        EnemyBullet? shot = null;

        for (int tick = 0; tick < 1000 && shot is null; tick++)
        {
            shot = spiker.Update(
                level, static () => true, static (_, _) => 100,
                enemyBulletMovementSpeed: configuration.EnemyBulletMovementSpeed);
        }

        EnemyBullet projectile = Assert.IsType<EnemyBullet>(shot);
        Assert.Equal(configuration.EnemyBulletMovementSpeed, projectile.MovementSpeed);
        Assert.True(projectile.MovementSpeed > spiker.Speed);

        for (int tick = 0; tick < 5; tick++)
        {
            projectile.Advance();
            spiker.Update(level, static () => true, static (_, _) => 100,
                enemyBulletMovementSpeed: configuration.EnemyBulletMovementSpeed);
        }

        Assert.True(projectile.Height > spiker.Height);
    }

    private (TempestGame Game, Tanker Tanker, EnemyBullet Bullet,
        float TankerHeight, float BulletHeight)
        FireProductionTankerShot(int displayedLevel)
    {
        TempestGame game = new(
            startingProductionLevel: displayedLevel,
            random: new TankerShotRandom());
        foreach (Egg egg in game.Eggs)
        {
            egg.BeginApproach();
            for (int tick = 0; tick < 100 && egg.State != EggState.ReadyToHatch; tick++)
                egg.Update(game.CurrentLevel);
            Assert.Equal(EggState.ReadyToHatch, egg.State);
        }

        for (int tick = 0; tick < 500 && game.Tankers.Count == 0; tick++)
            game.RunOneStep();
        Tanker tanker;
        if (displayedLevel == 33)
        {
            Assert.NotEmpty(game.Tankers);
            tanker = game.Tankers[0];
        }
        else
            tanker = Assert.Single(game.Tankers);

        EnemyBullet? bullet = null;
        for (int tick = 0; tick < 100 && bullet is null; tick++)
        {
            game.RunOneStep();
            bullet = game.EnemyBullets.FirstOrDefault(candidate =>
                candidate.EdgeIndex == tanker.EdgeIndex &&
                candidate.Height == tanker.Height);
        }

        EnemyBullet firedBullet = Assert.IsType<EnemyBullet>(bullet);
        return (game, tanker, firedBullet, tanker.Height, firedBullet.Height);
    }

    private sealed class TankerShotRandom : Random
    {
        public override int Next(int minValue, int maxValue) =>
            minValue == 0 && maxValue == 101 ? 100 :
            minValue == 0 && maxValue == 256 ? 255 :
            minValue;
    }
}
