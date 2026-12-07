using System.Reflection;
using Raylib_cs;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level49Through64ProductionTests
{
    private static readonly int[] HardSupplies =
        [35, 36, 37, 38, 39, 41, 42, 43, 44, 45, 46, 47, 48, 50, 51, 52];

    private static readonly LevelConfiguration[] FirstCycleConfigurations =
    [
        LevelConfiguration.Level1,
        LevelConfiguration.Level2Square,
        LevelConfiguration.Level3Mixed,
        LevelConfiguration.Level4Candidate,
        LevelConfiguration.Level5Production,
        LevelConfiguration.Level6Production,
        LevelConfiguration.Level7Production,
        LevelConfiguration.Level8Production,
        LevelConfiguration.Level9Production,
        LevelConfiguration.Level10Production,
        LevelConfiguration.Level11Production,
        LevelConfiguration.Level12Production,
        LevelConfiguration.Level13Production,
        LevelConfiguration.Level14Production,
        LevelConfiguration.Level15Production,
        LevelConfiguration.Level16Production
    ];

    [Fact]
    public void EveryLevelHasTheSettledSupplySpeciesCapsAndSpikerSpeed()
    {
        for (int displayedLevel = 49; displayedLevel <= 64; displayedLevel++)
        {
            LevelConfiguration level = GetProductionLevel(displayedLevel);
            int index = displayedLevel - 49;

            Assert.Equal(displayedLevel - 18, level.EnemySupply);
            Assert.Equal(displayedLevel - 18,
                Level49Through64WaveSelection.OrdinaryEnemySupply(displayedLevel));
            Assert.Equal(HardSupplies[index],
                Level49Through64WaveSelection.HardEnemySupply(displayedLevel));
            Assert.Equal(1,
                Level49Through64WaveSelection.MinimumTankers);
            Assert.Equal(0,
                Level49Through64WaveSelection.MinimumFlippers);
            Assert.Equal(1,
                Level49Through64WaveSelection.MinimumPulsars);
            Assert.Equal(1,
                Level49Through64WaveSelection.MinimumFuseballs);
            Assert.Equal(1,
                Level49Through64WaveSelection.MinimumSpikers);
            Assert.Equal(3,
                Level49Through64WaveSelection.MaximumTankersForLevel(displayedLevel));
            Assert.Equal(5,
                Level49Through64WaveSelection.MaximumFlippers);
            Assert.Equal(3,
                Level49Through64WaveSelection.MaximumPulsarsForLevel(displayedLevel));
            Assert.Equal(3,
                Level49Through64WaveSelection.MaximumFuseballsForLevel(displayedLevel));
            Assert.Equal(1,
                Level49Through64WaveSelection.MaximumSpikers);
            Assert.Equal(0xD0,
                Level49Through64WaveSelection.SpikerSpeedRaw);
            Assert.Equal(1.5f,
                Level49Through64WaveSelection.MediumSpikerSpeed);
            Assert.Equal(1.5f,
                ActiveSpikerSpeedResolver.Resolve(
                    eligible: true,
                    Level49Through64WaveSelection.SpikerSpeedRaw,
                    Level49Through64WaveSelection.MediumSpikerSpeed));
            Assert.True(level.SuppressInterimSpikerGrowthRetreat);
            Assert.True(level.CycleSpikerThroughUnselectedLanes);
            Assert.True(level.PreservesCargoIdentityOnDeath);
            Assert.Equal(displayedLevel, level.EffectiveGameplayParameterLevel);
        }
    }

    [Fact]
    public void TheSixteenDisplayedLevelsReuseTheirCanonicalShapeAndFlipperPrograms()
    {
        for (int displayedLevel = 49; displayedLevel <= 64; displayedLevel++)
        {
            int owner = RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(
                displayedLevel);
            LevelConfiguration shape = FirstCycleConfigurations[owner - 1];
            LevelConfiguration level = GetProductionLevel(displayedLevel);

            Assert.Same(shape.Definition, level.Definition);
            Assert.Equal(
                LevelConfiguration.StartingSpikeHeightForDisplayedLevel(displayedLevel),
                level.StartingSpikeHeight);
            Assert.Equal(owner - 1, level.BoardIndex);
            Assert.Equal(shape.PlayableLaneCount, level.PlayableLaneCount);
            Assert.Equal(shape.FlipperPivotMode, level.FlipperPivotMode);
            Assert.Equal(shape.BelowRimFlipperProgram, level.BelowRimFlipperProgram);
            Assert.Same(shape.RomFlipperLaneAngles, level.RomFlipperLaneAngles);
        }
    }

    [Fact]
    public void ProgressionDirectStartupAndTerminalBoundaryCoverTheWholeCycle()
    {
        Assert.Same(LevelConfiguration.Level49Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level48Production));

        for (int displayedLevel = 49; displayedLevel <= 64; displayedLevel++)
        {
            LevelConfiguration level = GetProductionLevel(displayedLevel);
            Assert.Equal(displayedLevel - 1, level.ProgressionIndex);
            Assert.Equal(displayedLevel, level.DisplayedLevel);
            Assert.Equal(displayedLevel, level.EffectiveGameplayParameterLevel);
            Assert.Equal(3, level.PaletteIndex);
            Assert.Same(level, LevelProgression.GetDirectStartLevel(displayedLevel));
            Assert.Same(level, LevelProgression.GetProductionLevel(displayedLevel));
            Assert.True(Tempest.Game.Debug.DebugController.TryParseStartingLevel(
                ["--start-level", displayedLevel.ToString()],
                out int? startLevel,
                out _));
            Assert.Equal(displayedLevel, startLevel);
            if (displayedLevel < 64)
            {
                Assert.Same(GetProductionLevel(displayedLevel + 1),
                    LevelProgression.GetNextProductionLevel(level));
            }
        }

        Assert.Same(LevelConfiguration.Level64Production,
            LevelProgression.GetLastProductionLevel());
        Assert.Null(LevelProgression.GetNextProductionLevel(
            LevelConfiguration.Level64Production));
        Assert.Null(LevelProgression.GetProductionLevel(65));
        Assert.Null(LevelProgression.GetDirectStartLevel(65));
        Assert.False(Tempest.Game.Debug.DebugController.TryParseStartingLevel(
            ["--start-level", "65"], out _, out _));
    }

    [Fact]
    public void FourthCyclePaletteMatchesSuppliedVisualRolesAndPreservesShotColors()
    {
        Assert.Equal(2, CyclePaletteResolver.ResolvePaletteIndex(48));
        Assert.Equal(3, CyclePaletteResolver.ResolvePaletteIndex(49));
        Assert.Equal(3, CyclePaletteResolver.ResolvePaletteIndex(64));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => CyclePaletteResolver.ResolvePaletteIndex(65));

        Assert.Equal(CyclePaletteResolver.Cyan,
            CyclePaletteResolver.ResolveTubeColor(49));
        Assert.Equal(Color.Blue, CyclePaletteResolver.ResolveBlasterLaneColor(49));
        Assert.Equal(Color.Green, CyclePaletteResolver.ResolveFlipperColor(49));
        Assert.Equal(Color.Magenta, CyclePaletteResolver.ResolvePulsarColor(49));
        Assert.Equal(Color.Red, CyclePaletteResolver.ResolveTankerColor(49));
        Assert.Equal(Color.Yellow, CyclePaletteResolver.ResolveEggColor(49));
        Assert.Equal(Color.Red, AtariHudVector.ResolveScoreColor(49));
        Assert.Equal(CyclePaletteResolver.Cyan,
            AtariHudVector.ResolveLevelColor(49));
        Assert.Equal(Color.Blue, AtariHudVector.ResolveReserveLifeColor(49));
        Assert.Equal(
            CyclePaletteResolver.ResolvePlayerShotPalette(48),
            CyclePaletteResolver.ResolvePlayerShotPalette(49));
    }

    [Fact]
    public void PulsarsRemainWhiteWhilePulsingInTheFourthCycle()
    {
        TempestGame game = new(startingProductionLevel: 49);
        FieldInfo pulsarField = typeof(TempestGame).GetField(
            "pulsars", BindingFlags.Instance | BindingFlags.NonPublic)!;
        List<Pulsar> pulsars = Assert.IsType<List<Pulsar>>(
            pulsarField.GetValue(game));
        pulsars.Add(new Pulsar(edgeIndex: 1, height: 64));
        typeof(TempestGame).GetProperty(nameof(TempestGame.Pulsing))!
            .SetValue(game, true);

        List<Color> renderedColors = [];
        new VectorRenderer(game).DrawPulsars(
            (_, _, color) => renderedColors.Add(color));

        Assert.NotEmpty(renderedColors);
        Assert.All(renderedColors, color => Assert.Equal(Color.White, color));
    }

    [Fact]
    public void SpeciesCapsAndTypedCargoRemainSeparateFromAggregateAdmission()
    {
        IReadOnlyList<TankerCargoSpecies> cargo =
            Level49Through64WaveSelection.SupportedTankerCargoSpecies(49);
        Assert.Equal(
            new[] { TankerCargoSpecies.Flipper, TankerCargoSpecies.Pulsar,
                TankerCargoSpecies.Fuseball },
            cargo);

        Assert.Equal(Level3OriginalType.Spiker,
            Level49Through64WaveSelection.SelectOriginalType(
                (_, _) => 0,
                displayedLevel: 49,
                activeTankers: 1,
                activeSpikers: 0,
                activePulsars: 1,
                activeFuseballUnits: 1,
                activeFlipperUnits: 0,
                activeEnemyUnits: 3));
        Assert.NotEqual(Level3OriginalType.Spiker,
            Level49Through64WaveSelection.SelectOriginalType(
                (_, _) => 0,
                displayedLevel: 49,
                activeTankers: 1,
                activeSpikers: 1,
                activePulsars: 1,
                activeFuseballUnits: 1,
                activeFlipperUnits: 0,
                activeEnemyUnits: 4));
        Assert.Equal(Level3OriginalType.Spiker,
            Level49Through64WaveSelection.SelectOriginalType(
                (_, _) => 0,
                displayedLevel: 49,
                activeTankers: 3,
                activeSpikers: 0,
                activePulsars: 3,
                activeFuseballUnits: 3,
                activeFlipperUnits: 5,
                activeEnemyUnits: 0));
        Assert.NotEqual(Level3OriginalType.Spiker,
            Level49Through64WaveSelection.SelectOriginalType(
                (_, _) => 0,
                displayedLevel: 49,
                activeTankers: 3,
                activeSpikers: 1,
                activePulsars: 3,
                activeFuseballUnits: 3,
                activeFlipperUnits: 5,
                activeEnemyUnits: 0));
        Assert.True(Level49Through64WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 5));
        Assert.False(Level49Through64WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 6));
    }

    [Fact]
    public void AcceptedSpikerSpeedAndLifecyclePoliciesRemainDistinct()
    {
        Assert.Equal(1.5f, Level27WaveSelection.MediumSpikerSpeed);
        Assert.Equal(0xD0, Level27WaveSelection.SpikerSpeedRaw);
        Assert.True(LevelConfiguration.Level43Production
            .SuppressInterimSpikerGrowthRetreat);
        Assert.True(LevelConfiguration.Level43Production
            .CycleSpikerThroughUnselectedLanes);

        for (int displayedLevel = 44; displayedLevel <= 48; displayedLevel++)
        {
            Assert.Equal(0xD8,
                Level44Through48WaveSelection.SpikerSpeedRaw);
            Assert.Equal(1.5625f,
                Level44Through48WaveSelection.MediumSpikerSpeed);
            Assert.Equal(1.5625f,
                ActiveSpikerSpeedResolver.Resolve(
                    eligible: true,
                    Level44Through48WaveSelection.SpikerSpeedRaw,
                    Level44Through48WaveSelection.MediumSpikerSpeed));
        }
    }

    private static LevelConfiguration GetProductionLevel(int displayedLevel) =>
        LevelProgression.GetProductionLevel(displayedLevel) ??
        throw new ArgumentOutOfRangeException(nameof(displayedLevel));
}
