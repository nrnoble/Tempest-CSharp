using Tempest.Game;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level35ProductionTests
{
    [Fact]
    public void ProductionIdentityAndProgressionContinueAfterLevelThirtyFive()
    {
        LevelConfiguration level35 = LevelConfiguration.Level35Production;

        Assert.Same(level35, LevelProgression.GetProductionLevel(35));
        Assert.Same(level35, LevelProgression.GetDirectStartLevel(35));
        Assert.Same(level35,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level34Production));
        Assert.Same(LevelConfiguration.Level36Production,
            LevelProgression.GetNextProductionLevel(level35));
        Assert.Same(LevelConfiguration.Level43Production,
            LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level36Production,
            LevelProgression.GetProductionLevel(36));
        Assert.Equal((34, 35, 35, 2, 2, 3),
            (level35.ProgressionIndex, level35.DisplayedLevel,
             level35.EffectiveGameplayParameterLevel, level35.BoardIndex,
             level35.PaletteIndex,
             RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(35)));

        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "35"], out int? startLevel, out _));
        Assert.Equal(35, startLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--level", "35"], out int? legacyLevel, out _));
        Assert.Equal(35, legacyLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "36"], out int? nextStartLevel, out _));
        Assert.Equal(36, nextStartLevel);
    }

    [Fact]
    public void DirectStartupAndNaturalThirtyFourToThirtyFiveTransition()
    {
        TempestGame direct = new(startingProductionLevel: 35, startingLives: 9);
        Assert.Same(LevelConfiguration.Level35Production, direct.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, direct.State);
        Assert.Equal(27, direct.CurrentLevel.EnemySupply);
        Assert.Empty(direct.CurrentLevel.Spikes);
        Assert.Empty(direct.Spikers);

        TempestGame game = new(startingProductionLevel: 34, startingLives: 5);
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level35Production, game.CurrentLevel.Configuration);
        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(LevelConfiguration.Level35Production, game.CurrentLevel.Configuration);
    }

    [Fact]
    public void SettledCapsCargoAndTuningAreConfigured()
    {
        LevelConfiguration level35 = LevelConfiguration.Level35Production;

        Assert.Equal((27, 7, 0, 5, 1, 2, 0, 0, 1, 3, 1, 5),
            (Level35WaveSelection.OrdinaryEnemySupply,
             Level35WaveSelection.MaximumPhysicalEnemySlots,
             Level35WaveSelection.MinimumFlippers,
             Level35WaveSelection.MaximumFlippers,
             Level35WaveSelection.MinimumTankers,
             Level35WaveSelection.MaximumTankers,
             Level35WaveSelection.MinimumSpikers,
             Level35WaveSelection.MaximumSpikers,
             Level35WaveSelection.MinimumPulsars,
             Level35WaveSelection.MaximumPulsars,
             Level35WaveSelection.MinimumFuseballs,
             Level35WaveSelection.MaximumFuseballs));
        Assert.False(level35.AllowsOrdinaryFlipperSelection);
        Assert.Null(level35.StartingSpikeHeight);
        Assert.Equal(BelowRimFlipperProgram.EightAdvanceTurn, level35.BelowRimFlipperProgram);
        Assert.True(level35.UsesLevel35RomWavePolicy);
        Assert.True(level35.PreservesCargoIdentityOnDeath);

        Assert.Equal(new byte[] { 0x01, 0x01, 0x03, 0x01 },
            Level35WaveSelection.TankerCargoTypeVector);
        Assert.Equal(new[]
        {
            TankerCargoSpecies.Flipper,
            TankerCargoSpecies.Fuseball
        }, Level35WaveSelection.SupportedTankerCargoSpecies);

        Assert.Equal(3.09375f, level35.Flipper.ClimbSpeed);
        Assert.Equal(20, level35.FlipperShotHoldoffTicks);
        Assert.Equal(3, level35.MaximumActiveEnemyShots);
        Assert.Equal(5f, level35.EnemyBulletMovementSpeed);
        Assert.True(level35.EnemyBulletMovementSpeed > level35.Flipper.ClimbSpeed);
    }

    [Fact]
    public void CanonicalLevelThreePresentationAndRepeatedFlipperSemantics()
    {
        TempestGame level3Game = new(startingProductionLevel: 3);
        TempestGame level35Game = new(startingProductionLevel: 35);

        Assert.Same(LevelConfiguration.Level3Mixed.Definition,
            level35Game.CurrentLevel.Configuration.Definition);
        Assert.Equal(RomTubeMappingCatalog.ResolveShapeRow(35),
            RomTubeMappingCatalog.ResolveShapeRow(3));
        Assert.Equal(BelowRimFlipperProgram.EightAdvanceTurn,
            LevelConfiguration.Level35Production.BelowRimFlipperProgram);
        Assert.False(level35Game.CurrentLevel.Configuration.AllowsOrdinaryFlipperSelection);
        Assert.NotNull(level3Game.CurrentLevel);
    }

    [Fact]
    public void PolicyInventoryAndProductionValidationRecognizeLevelThirtyFive()
    {
        Assert.Empty(LevelPolicyValidator.ValidateProduction());
        IReadOnlyList<LevelPolicyCapability> capabilities =
            LevelPolicyValidator.InventoryProductionCapabilities();
        Assert.Equal(43, capabilities.Count);

        LevelPolicyCapability level35 = Assert.Single(
            capabilities, capability => capability.DisplayedLevel == 35);
        Assert.Equal("UsesLevel35RomWavePolicy", level35.PrimaryRomWavePolicy);
        Assert.Equal(35, level35.EffectiveGameplayParameterLevel);
        Assert.Equal(27, level35.OrdinaryEnemySupply);
        Assert.Equal(7, level35.MaximumPhysicalEnemySlots);
        Assert.Equal(3, level35.CanonicalPresentationOwner);
        Assert.Equal(2, level35.ShapeRow);
        Assert.Equal(2, level35.PaletteCycleIndex);
        Assert.False(level35.IsTerminal);
        Assert.DoesNotContain(capabilities,
            capability => capability.DisplayedLevel >= 44);
    }

    [Fact]
    public void ProductionEggAndTankerDispatchUseLevelThirtyFivePolicy()
    {
        TempestGame game = new(startingProductionLevel: 35,
            random: new MinimumRandomSource());
        Egg egg = game.Eggs.First();

        Assert.True(game.CurrentLevel.Configuration.UsesLevel35RomWavePolicy);
        Assert.False(game.CurrentLevel.Configuration.UsesLevel34RomWavePolicy);
        Assert.IsType<Pulsar>(CreateProductionEnemy(game, egg));

        TempestGame tankerGame = new(
            startingProductionLevel: 35,
            random: new FuseballCargoSelectionRandom());
        Level3WaveLedger ledger = tankerGame.CurrentLevel.Level3Ledger!;
        Egg pulsarEgg = tankerGame.Eggs.Single(candidate =>
            candidate.OriginalSlotId == 0);
        Egg tankerEgg = tankerGame.Eggs.Single(candidate =>
            candidate.OriginalSlotId == 2);
        RemoveEgg(tankerGame.CurrentLevel, pulsarEgg);
        ledger.CommitOriginalAsPulsar(pulsarEgg.OriginalSlotId);
        Pulsar pulsar = new(0, 0,
            originalSlotId: pulsarEgg.OriginalSlotId,
            movementConfiguration: tankerGame.CurrentLevel.Configuration.PulsarMovement);
        GetPrivateList<Pulsar>(tankerGame, "pulsars").Add(pulsar);

        Tanker tanker = Assert.IsType<Tanker>(
            CreateProductionEnemy(tankerGame, tankerEgg));
        Assert.Equal(TankerCargoSpecies.Fuseball, tanker.CargoSpecies);
        Assert.Equal(new[]
        {
            TankerCargoSpecies.Fuseball,
            TankerCargoSpecies.Fuseball
        }, ledger.GetCargoIdsForOriginal(tanker.OriginalSlotId)
            .Select(ledger.GetCargoSpecies));
    }

    [Fact]
    public void InvincibleModeSupportsLevelThirtyFive()
    {
        TempestGame game = new(startingProductionLevel: 35,
            startingLives: 10,
            invincible: true);
        Assert.True(game.Invincible);
        Assert.Same(LevelConfiguration.Level35Production,
            game.CurrentLevel.Configuration);
    }

    private static Enemy CreateProductionEnemy(TempestGame game, Egg egg)
    {
        System.Reflection.MethodInfo factory = typeof(TempestGame).GetMethod(
            "CreateLevel3MixedEnemy",
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)
            ?? throw new InvalidOperationException(
                "The production mixed-enemy factory was not found.");
        return Assert.IsAssignableFrom<Enemy>(factory.Invoke(game, [egg]));
    }

    private sealed class MinimumRandomSource : Random
    {
        public override int Next(int minValue, int maxValue) => minValue;
        public override double NextDouble() => 0;
    }

    private sealed class FuseballCargoSelectionRandom : Random
    {
        public override int Next(int minValue, int maxValue) =>
            minValue == 0 && maxValue == 2 ? 1 :
            minValue == 0 && maxValue == 4 ? 2 : 0;
        public override double NextDouble() => 0;
    }

    private static List<T> GetPrivateList<T>(object instance, string name)
    {
        System.Reflection.FieldInfo field = instance.GetType().GetField(
            name,
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)
            ?? throw new InvalidOperationException(
                $"The '{name}' collection was not found.");
        return (List<T>)(field.GetValue(instance)
            ?? throw new InvalidOperationException(
                $"The '{name}' collection is null."));
    }

    private static void RemoveEgg(Level level, Egg egg)
    {
        System.Reflection.FieldInfo field = typeof(Level).GetField(
            "eggs",
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)
            ?? throw new InvalidOperationException(
                "The Level Egg collection was not found.");
        List<Egg> eggs = (List<Egg>)(field.GetValue(level)
            ?? throw new InvalidOperationException(
                "The Level Egg collection is null."));
        Assert.True(eggs.Remove(egg));
    }
}
