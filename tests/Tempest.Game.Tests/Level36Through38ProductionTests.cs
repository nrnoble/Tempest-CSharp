using Tempest.Game;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level36Through38ProductionTests
{
    [Fact]
    public void ProductionIdentityProgressionAndTerminalBoundaryAreConfigured()
    {
        LevelConfiguration[] levels =
        [
            LevelConfiguration.Level36Production,
            LevelConfiguration.Level37Production,
            LevelConfiguration.Level38Production
        ];

        for (int index = 0; index < levels.Length; index++)
        {
            LevelConfiguration level = levels[index];
            int displayedLevel = 36 + index;

            Assert.Same(level, LevelProgression.GetProductionLevel(displayedLevel));
            Assert.Same(level, LevelProgression.GetDirectStartLevel(displayedLevel));
            Assert.Equal(displayedLevel, level.DisplayedLevel);
            Assert.Equal(35 + index, level.ProgressionIndex);
            Assert.Equal(displayedLevel, level.EffectiveGameplayParameterLevel);
            Assert.Equal(31, level.EnemySupply);
            Assert.Equal(20f, level.StartingSpikeHeight);
            Assert.Equal(2, level.PaletteIndex);
            Assert.True(level.UsesLevel36Through38RomWavePolicy);
            Assert.True(level.PreservesCargoIdentityOnDeath);
            Assert.False(level.AllowsOrdinaryFlipperSelection);
        }

        Assert.Same(LevelConfiguration.Level37Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level36Production));
        Assert.Same(LevelConfiguration.Level38Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level37Production));
        Assert.Same(LevelConfiguration.Level39Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level38Production));
        Assert.Same(LevelConfiguration.Level64Production,
            LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level44Production,
            LevelProgression.GetProductionLevel(44));

        Assert.Same(LevelConfiguration.Level4Candidate.Definition,
            LevelConfiguration.Level36Production.Definition);
        Assert.Same(LevelConfiguration.Level5Production.Definition,
            LevelConfiguration.Level37Production.Definition);
        Assert.Same(LevelConfiguration.Level6Production.Definition,
            LevelConfiguration.Level38Production.Definition);
        Assert.Equal(new[] { 4, 5, 6 }, levels.Select(level =>
            RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(level.DisplayedLevel)));
    }

    [Fact]
    public void SharedCompositionAndTypedTankerCargoMatchTheConfiguredWave()
    {
        Assert.Equal(
            (31, 7, 0, 3, 1, 2, 0, 0, 1, 3, 1, 5),
            (Level36Through38WaveSelection.OrdinaryEnemySupply,
             Level36Through38WaveSelection.MaximumPhysicalEnemySlots,
             Level36Through38WaveSelection.MinimumFlippers,
             Level36Through38WaveSelection.MaximumFlippers,
             Level36Through38WaveSelection.MinimumTankers,
             Level36Through38WaveSelection.MaximumTankers,
             Level36Through38WaveSelection.MinimumSpikers,
             Level36Through38WaveSelection.MaximumSpikers,
             Level36Through38WaveSelection.MinimumPulsars,
             Level36Through38WaveSelection.MaximumPulsars,
             Level36Through38WaveSelection.MinimumFuseballs,
             Level36Through38WaveSelection.MaximumFuseballs));
        Assert.Equal(
            new byte[] { 0x01, 0x01, 0x02, 0x03 },
            Level36Through38WaveSelection.TankerCargoTypeVector);
        Assert.Equal(
            new[]
            {
                TankerCargoSpecies.Flipper,
                TankerCargoSpecies.Pulsar,
                TankerCargoSpecies.Fuseball
            },
            Level36Through38WaveSelection.SupportedTankerCargoSpecies);

        foreach (LevelConfiguration level in new[]
                 {
                     LevelConfiguration.Level36Production,
                     LevelConfiguration.Level37Production,
                     LevelConfiguration.Level38Production
                 })
        {
            Assert.Equal(20, level.FlipperShotHoldoffTicks);
            Assert.Equal(3, level.MaximumActiveEnemyShots);
            Assert.Equal(5f, level.EnemyBulletMovementSpeed);
            Assert.Equal(3.09375f, level.Flipper.ClimbSpeed);
        }
    }

    [Fact]
    public void TankerCargoUsesEachLevelsSelectedSharedMovementOwner()
    {
        Assert.Equal(
            TankerCargoMovementProgram.Straight07,
            new Tanker(0, 0).GetCargoMovementProgram(
                LevelConfiguration.Level36Production, TankerReleaseKind.Natural));
        Assert.Equal(
            TankerCargoMovementProgram.Existing,
            new Tanker(0, 0).GetCargoMovementProgram(
                LevelConfiguration.Level37Production, TankerReleaseKind.Natural));
        Assert.Equal(
            TankerCargoMovementProgram.EightAdvanceTurn,
            new Tanker(0, 0).GetCargoMovementProgram(
                LevelConfiguration.Level38Production, TankerReleaseKind.Natural));
    }

    [Fact]
    public void SelectorSatisfiesRequiredSpeciesBeforeRandomAvailableChoices()
    {
        Level3OriginalType required = Assert.IsType<Level3OriginalType>(
            Level36Through38WaveSelection.SelectOriginalType(
                (_, _) => 1,
                activeTankers: 0,
                activePulsars: 0,
                activeFuseballUnits: 0,
                activeFlipperUnits: 0,
                activeEnemyUnits: 0));
        Assert.Equal(Level3OriginalType.Fuseball, required);

        Level3OriginalType firstAvailable = Assert.IsType<Level3OriginalType>(
            Level36Through38WaveSelection.SelectOriginalType(
                (minimum, _) => minimum,
                activeTankers: 1,
                activePulsars: 1,
                activeFuseballUnits: 1,
                activeFlipperUnits: 0,
                activeEnemyUnits: 3));
        Level3OriginalType lastAvailable = Assert.IsType<Level3OriginalType>(
            Level36Through38WaveSelection.SelectOriginalType(
                (_, maximum) => maximum,
                activeTankers: 1,
                activePulsars: 1,
                activeFuseballUnits: 1,
                activeFlipperUnits: 0,
                activeEnemyUnits: 3));

        Assert.Equal(Level3OriginalType.Tanker, firstAvailable);
        Assert.Equal(Level3OriginalType.Fuseball, lastAvailable);
        Assert.True(Level36Through38WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 5));
        Assert.False(Level36Through38WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 6));
        Assert.Equal(2, Level36Through38WaveSelection.GetTankerCargoChildCapacity(5));
        Assert.Equal(1, Level36Through38WaveSelection.GetTankerCargoChildCapacity(6));
        Assert.Equal(0, Level36Through38WaveSelection.GetTankerCargoChildCapacity(7));
    }

    [Fact]
    public void NaturalProgressionAndDirectStartStopAtLevelFortyThree()
    {
        TempestGame game = new(
            startingProductionLevel: 35, startingLives: 5, invincible: true);
        LevelConfiguration[] expectedLevels =
        [
            LevelConfiguration.Level36Production,
            LevelConfiguration.Level37Production,
            LevelConfiguration.Level38Production,
            LevelConfiguration.Level39Production,
            LevelConfiguration.Level40Production,
            LevelConfiguration.Level41Production,
            LevelConfiguration.Level42Production,
            LevelConfiguration.Level43Production
        ];

        foreach (LevelConfiguration expected in expectedLevels)
        {
            game.CurrentLevel.State = LevelState.ExitZoom;
            game.Player.AdvanceExit(Level.Depth - 12);
            game.RunOneStep();
            Assert.Equal(LevelState.Approach, game.State);
            Assert.Same(expected, game.CurrentLevel.Configuration);

            for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
                game.RunOneStep();

            Assert.Equal(LevelState.Playing, game.State);
            Assert.Same(expected, game.CurrentLevel.Configuration);
        }

        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "43"], out int? startLevel, out _));
        Assert.Equal(43, startLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--level", "43"], out int? legacyStartLevel, out _));
        Assert.Equal(43, legacyStartLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "44"], out int? start44, out _));
        Assert.Equal(44, start44);
    }
}
