using System.Reflection;
using Raylib_cs;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level65Through80ProductionTests
{
    [Fact]
    public void EveryLevelHasTheSettledSupplyCapsAndSpikerSpeed()
    {
        for (int level = 65; level <= 80; level++)
        {
            LevelConfiguration configuration =
                LevelProgression.GetProductionLevel(level) ??
                throw new ArgumentOutOfRangeException(nameof(level));

            Assert.Equal(level - 30, Level65Through80WaveSelection.OrdinaryEnemySupply(level));
            Assert.Equal(level - 30,
                Level65Through80WaveSelection.HardEnemySupply(level) -
                ((level - 30) >> 3) -
                (((level - 30) >> 2) & 1));
            Assert.Equal(1, Level65Through80WaveSelection.MinimumTankers);
            Assert.Equal(0, Level65Through80WaveSelection.MinimumFlippers);
            Assert.Equal(1, Level65Through80WaveSelection.MinimumPulsars);
            Assert.Equal(1, Level65Through80WaveSelection.MinimumFuseballs);
            Assert.Equal(1, Level65Through80WaveSelection.MinimumSpikers);
            Assert.Equal(3, Level65Through80WaveSelection.MaximumTankers);
            Assert.Equal(5, Level65Through80WaveSelection.MaximumFlippers);
            Assert.Equal(3, Level65Through80WaveSelection.MaximumPulsars);
            Assert.Equal(3, Level65Through80WaveSelection.MaximumFuseballs);
            Assert.Equal(1, Level65Through80WaveSelection.MaximumSpikers);
            Assert.Equal(1.5f, Level65Through80WaveSelection.MediumSpikerSpeed);
            Assert.Equal(level, configuration.EffectiveGameplayParameterLevel);
        }
    }

    [Fact]
    public void AlternatingRuntimeSpeedFamiliesAndTankerShotLeadAreConfigured()
    {
        for (int level = 65; level <= 80; level++)
        {
            LevelConfiguration configuration =
                LevelProgression.GetProductionLevel(level) ??
                throw new ArgumentOutOfRangeException(nameof(level));
            bool odd = level % 2 == 1;
            float movement = odd ? 5.0f : 5.96875f;
            float fuseball = odd ? 10.0f : 11.9375f;
            float projectile = odd ? 7.0f : 7.96875f;

            Assert.Equal(movement, configuration.Flipper.ClimbSpeed);
            Assert.Equal(movement, configuration.TankerMovementSpeed);
            Assert.Equal(fuseball, configuration.FuseballMovementSpeed);
            Assert.Equal(projectile, configuration.EnemyBulletMovementSpeed);
            Assert.True(configuration.EnemyBulletMovementSpeed >
                configuration.TankerMovementSpeed);
            Assert.Equal(10,
                configuration.FlipperShotHoldoffTicks);
            Assert.Equal(4,
                configuration.MaximumActiveEnemyShots);
        }
    }

    [Fact]
    public void PulsarMovementAndTimingConfigurationUsesRangeRules()
    {
        for (int level = 65; level <= 80; level++)
        {
            LevelConfiguration configuration =
                LevelProgression.GetProductionLevel(level) ??
                throw new ArgumentOutOfRangeException(nameof(level));
            float movement = Level65Through80WaveSelection.MediumFlipperTankerSpeed(level);

            Assert.Equal(1.375f, configuration.PulsarMovement.FixedSpeed);
            Assert.Equal(movement, configuration.PulsarMovement.DeepSideTowardRimSpeed);
            Assert.Equal(Level65Through80WaveSelection.PulsarThresholdRaw, 0xC0);
            Assert.Equal(0x08, Level65Through80WaveSelection.PulseAccumulatorStepRaw);
            Assert.Equal(0x08, configuration.PulseAccumulatorStep);
            Assert.Equal(level % 2 == 1 ? 10 : 20,
                configuration.PulsarLaneFlipIntervalTicks);
        }
    }

    [Fact]
    public void RepeatingShapesInvisibleTubePaletteAndProgressionAreConfigured()
    {
        for (int level = 65; level <= 80; level++)
        {
            LevelConfiguration configuration =
                LevelProgression.GetProductionLevel(level) ??
                throw new ArgumentOutOfRangeException(nameof(level));
            int canonical = ((level - 1) % 16) + 1;

            Assert.Equal(canonical - 1, configuration.BoardIndex);
            Assert.Equal(4, configuration.PaletteIndex);
            Assert.True(configuration.SuppressOrdinaryTubeWireframe);
            Assert.Equal(4, CyclePaletteResolver.ResolvePaletteIndex(level));
            Assert.Equal(Color.Blue,
                CyclePaletteResolver.ResolveTubeColor(level));
            Assert.Equal(Color.Yellow,
                AtariHudVector.ResolveReserveLifeColor(level));
            Assert.Equal(level, configuration.DisplayedLevel);

            Assert.True(Tempest.Game.Debug.DebugController.TryParseStartingLevel(
                ["--start-level", level.ToString()],
                out int? startLevel,
                out _));
            Assert.Equal(level, startLevel);
        }

        Assert.Same(LevelConfiguration.Level65Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level64Production));
        Assert.Same(LevelConfiguration.Level81Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level80Production));
        Assert.Same(LevelConfiguration.Level99Production,
            LevelProgression.GetLastProductionLevel());
        Assert.NotNull(LevelProgression.GetProductionLevel(81));
        Assert.NotNull(LevelProgression.GetDirectStartLevel(81));
    }
}
