using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level44Through48ProductionTests
{
    [Fact]
    public void ProductionConfigurationAndSupplyAreExplicit()
    {
        LevelConfiguration[] levels =
        [
            LevelConfiguration.Level44Production,
            LevelConfiguration.Level45Production,
            LevelConfiguration.Level46Production,
            LevelConfiguration.Level47Production,
            LevelConfiguration.Level48Production
        ];
        int[] supplies = [33, 34, 35, 36, 37];
        int[] hardSupplies = [37, 38, 39, 41, 42];
        int[] tankers = [2, 3, 3, 3, 3];

        for (int index = 0; index < levels.Length; index++)
        {
            int displayedLevel = 44 + index;
            LevelConfiguration level = levels[index];
            Assert.Equal(displayedLevel, level.DisplayedLevel);
            Assert.Equal(43 + index, level.ProgressionIndex);
            Assert.Equal(displayedLevel, level.EffectiveGameplayParameterLevel);
            Assert.Equal(supplies[index], level.EnemySupply);
            Assert.Equal(hardSupplies[index],
                Level44Through48WaveSelection.HardEnemySupply(displayedLevel));
            Assert.Equal(tankers[index],
                Level44Through48WaveSelection.MaximumTankers(displayedLevel));
            Assert.Equal(5,
                Level44Through48WaveSelection.MaximumFlippers);
            Assert.Equal(3,
                Level44Through48WaveSelection.MaximumPulsars(displayedLevel));
            Assert.Equal(3,
                Level44Through48WaveSelection.MaximumFuseballs(displayedLevel));
            Assert.Equal(1,
                Level44Through48WaveSelection.MaximumSpikers);
            Assert.Equal(0xD8,
                Level44Through48WaveSelection.SpikerSpeedRaw);
            Assert.Equal(1.5625f,
                Level44Through48WaveSelection.MediumSpikerSpeed);
            Assert.Same(level,
                LevelProgression.GetProductionLevel(displayedLevel));
            Assert.Same(level,
                LevelProgression.GetDirectStartLevel(displayedLevel));
        }

        Assert.Equal(2,
            Level44Through48WaveSelection.MaximumTankers(44));
        Assert.Equal(3,
            Level44Through48WaveSelection.MaximumTankers(45));
    }

    [Fact]
    public void RepeatedTubeOwnersAndSpikerPolicyReuseAcceptedFamilies()
    {
        Assert.Same(LevelConfiguration.Level12Production.Definition,
            LevelConfiguration.Level44Production.Definition);
        Assert.Same(LevelConfiguration.Level13Production.Definition,
            LevelConfiguration.Level45Production.Definition);
        Assert.Same(LevelConfiguration.Level14Production.Definition,
            LevelConfiguration.Level46Production.Definition);
        Assert.Same(LevelConfiguration.Level15Production.Definition,
            LevelConfiguration.Level47Production.Definition);
        Assert.Same(LevelConfiguration.Level16Production.Definition,
            LevelConfiguration.Level48Production.Definition);

        Assert.Equal(new[] { 12, 13, 14, 15, 16 },
            new[]
            {
                RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(44),
                RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(45),
                RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(46),
                RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(47),
                RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(48)
            });

        foreach (LevelConfiguration level in
            new[]
            {
                LevelConfiguration.Level44Production,
                LevelConfiguration.Level45Production,
                LevelConfiguration.Level46Production,
                LevelConfiguration.Level47Production,
                LevelConfiguration.Level48Production
            })
        {
            Assert.True(level.SuppressInterimSpikerGrowthRetreat);
            Assert.True(level.CycleSpikerThroughUnselectedLanes);
            Assert.True(level.PreservesCargoIdentityOnDeath);
        }
    }

    [Fact]
    public void Level43SpeedAndBehaviorRemainDistinctFromLevels44Through48()
    {
        Assert.Equal(1.5f,
            Level27WaveSelection.MediumSpikerSpeed);
        Assert.Equal(0xD0,
            Level27WaveSelection.SpikerSpeedRaw);
        Assert.True(LevelConfiguration.Level43Production
            .SuppressInterimSpikerGrowthRetreat);
        Assert.True(LevelConfiguration.Level43Production
            .CycleSpikerThroughUnselectedLanes);

        foreach (LevelConfiguration level in
            new[]
            {
                LevelConfiguration.Level44Production,
                LevelConfiguration.Level45Production,
                LevelConfiguration.Level46Production,
                LevelConfiguration.Level47Production,
                LevelConfiguration.Level48Production
            })
        {
            Assert.True(level.SuppressInterimSpikerGrowthRetreat);
            Assert.True(level.CycleSpikerThroughUnselectedLanes);
        }

        Assert.Equal(1.5625f,
            ActiveSpikerSpeedResolver.Resolve(
                eligible: true,
                Level44Through48WaveSelection.SpikerSpeedRaw,
                Level44Through48WaveSelection.MediumSpikerSpeed));
        Assert.Equal(1.5f,
            ActiveSpikerSpeedResolver.Resolve(
                eligible: true,
                Level27WaveSelection.SpikerSpeedRaw,
                Level27WaveSelection.MediumSpikerSpeed));
    }

    [Fact]
    public void SpikerGrowthAndLaneRecyclePolicyAreInherited()
    {
        for (int displayedLevel = 44; displayedLevel <= 64; displayedLevel++)
        {
            LevelConfiguration levelConfiguration =
                LevelProgression.GetProductionLevel(displayedLevel)!;
            Level level = new(levelConfiguration);
            int initialLane = Math.Min(7, level.PlayableLaneCount - 1);
            float speed = displayedLevel <= 48
                ? Level44Through48WaveSelection.MediumSpikerSpeed
                : Level49Through64WaveSelection.MediumSpikerSpeed;
            Spiker spiker = new(
                edgeIndex: initialLane, speed: speed, originalSlotId: 3);
            bool survivedPastGrowthThreshold = false;

            for (int tick = 0; tick < 1000 &&
                 spiker.State != SpikerState.Retreating; tick++)
            {
                spiker.Update(level,
                    shouldRetreat: () => true,
                    randomInclusive: (_, _) => 100,
                    allowGrowthRetreatShot: false,
                    allowInterimGrowthRetreat:
                        !level.Configuration.SuppressInterimSpikerGrowthRetreat);

                if (spiker.Growth > 100)
                    survivedPastGrowthThreshold = true;
            }

            Assert.True(survivedPastGrowthThreshold);
            Assert.Equal(SpikerState.Retreating, spiker.State);

            typeof(Spiker).GetProperty(nameof(Spiker.State))!
                .SetValue(spiker, SpikerState.ReturnedToReserve);
            spiker.RestartForPendingSupplyAtNextUnselectedLane(
                level.PlayableLaneCount,
                randomInclusive: (minimum, maximum) => minimum);
            Assert.Equal(SpikerState.Building, spiker.State);
            Assert.NotEqual(initialLane, spiker.EdgeIndex);
        }
    }

    [Fact]
    public void ProgressionDirectStartupAndTerminalBoundaryAreCoherent()
    {
        Assert.Same(LevelConfiguration.Level44Production,
            LevelProgression.GetNextProductionLevel(
                LevelConfiguration.Level43Production));
        Assert.Same(LevelConfiguration.Level45Production,
            LevelProgression.GetNextProductionLevel(
                LevelConfiguration.Level44Production));
        Assert.Same(LevelConfiguration.Level46Production,
            LevelProgression.GetNextProductionLevel(
                LevelConfiguration.Level45Production));
        Assert.Same(LevelConfiguration.Level47Production,
            LevelProgression.GetNextProductionLevel(
                LevelConfiguration.Level46Production));
        Assert.Same(LevelConfiguration.Level48Production,
            LevelProgression.GetNextProductionLevel(
                LevelConfiguration.Level47Production));
        Assert.Same(LevelConfiguration.Level49Production,
            LevelProgression.GetNextProductionLevel(
                LevelConfiguration.Level48Production));
        Assert.Same(LevelConfiguration.Level99Production,
            LevelProgression.GetLastProductionLevel());

        for (int level = 44; level <= 48; level++)
        {
            Assert.True(Tempest.Game.Debug.DebugController.TryParseStartingLevel(
                ["--start-level", level.ToString()], out int? startLevel, out _));
            Assert.Equal(level, startLevel);
            Assert.NotNull(LevelProgression.GetDirectStartLevel(level));
        }

        Assert.NotNull(LevelProgression.GetProductionLevel(81));
        Assert.NotNull(LevelProgression.GetDirectStartLevel(81));
    }

    [Fact]
    public void TankerCargoAndPerTypeCapsRemainIndependent()
    {
        Assert.Equal(
            new[] { TankerCargoSpecies.Flipper,
                    TankerCargoSpecies.Pulsar,
                    TankerCargoSpecies.Fuseball },
            Level44Through48WaveSelection.SupportedTankerCargoSpecies(44));

        Assert.Equal(Level3OriginalType.Spiker,
            Level44Through48WaveSelection.SelectOriginalType(
                (_, _) => 0,
                44,
                activeTankers: 1,
                activeSpikers: 0,
                activePulsars: 1,
                activeFuseballUnits: 1,
                activeFlipperUnits: 0,
                activeEnemyUnits: 3));
    }
}
