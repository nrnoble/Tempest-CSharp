using System.Numerics;
using Raylib_cs;
using Tempest.Game;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level34ProductionTests
{
    [Fact]
    public void ProductionIdentityUsesLevelTwoShapeAndThirtyFourCampaignPosition()
    {
        LevelConfiguration level34 = LevelConfiguration.Level34Production;

        Assert.Same(level34, LevelProgression.GetProductionLevel(34));
        Assert.Same(level34, LevelProgression.GetDirectStartLevel(34));
        Assert.Same(level34,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level33Production));
        Assert.Same(LevelConfiguration.Level35Production,
            LevelProgression.GetNextProductionLevel(level34));
        Assert.Same(LevelConfiguration.Level38Production,
            LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level2Square.Definition, level34.Definition);
        Assert.Equal((33, 34, 34, 1, 2, 1, 2, 2),
            (level34.ProgressionIndex, level34.DisplayedLevel,
             level34.EffectiveGameplayParameterLevel, level34.BoardIndex,
             level34.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(34),
             RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(34),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(34)));
    }

    [Fact]
    public void DirectStartupAndNaturalThirtyThreeToThirtyFourTransitionUseProduction()
    {
        TempestGame direct = new(startingProductionLevel: 34, startingLives: 9);
        Assert.Same(LevelConfiguration.Level34Production, direct.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, direct.State);
        Assert.Equal(27, direct.CurrentLevel.EnemySupply);
        Assert.Empty(direct.CurrentLevel.Spikes);
        Assert.Empty(direct.Spikers);

        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "34"], out int? startLevel, out _));
        Assert.Equal(34, startLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--level", "34"], out int? legacyLevel, out _));
        Assert.Equal(34, legacyLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "36"], out int? nextStartLevel, out _));
        Assert.Equal(36, nextStartLevel);
        Assert.False(DebugController.TryParseStartingLevel(
            ["--start-level", "39"], out _, out _));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new TempestGame(startingProductionLevel: 39));

        TempestGame game = new(startingProductionLevel: 33, startingLives: 5);
        Assert.Empty(game.Spikes);
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level34Production, game.CurrentLevel.Configuration);
        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(LevelConfiguration.Level34Production, game.CurrentLevel.Configuration);
        Assert.Equal(27, game.CurrentLevel.EnemySupply);
        Assert.Empty(game.CurrentLevel.Spikes);
    }

    [Fact]
    public void SettledCapsSelectorCargoAndTuningAreConfigured()
    {
        LevelConfiguration level34 = LevelConfiguration.Level34Production;

        Assert.Equal((27, 7, 0, 5, 1, 2, 0, 0, 1, 3, 1, 5),
            (Level34WaveSelection.OrdinaryEnemySupply,
             Level34WaveSelection.MaximumPhysicalEnemySlots,
             Level34WaveSelection.MinimumFlippers,
             Level34WaveSelection.MaximumFlippers,
             Level34WaveSelection.MinimumTankers,
             Level34WaveSelection.MaximumTankers,
             Level34WaveSelection.MinimumSpikers,
             Level34WaveSelection.MaximumSpikers,
             Level34WaveSelection.MinimumPulsars,
             Level34WaveSelection.MaximumPulsars,
             Level34WaveSelection.MinimumFuseballs,
             Level34WaveSelection.MaximumFuseballs));
        Assert.False(level34.AllowsOrdinaryFlipperSelection);
        Assert.Null(level34.StartingSpikeHeight);
        Assert.Equal(BelowRimFlipperProgram.EightAdvanceTurn, level34.BelowRimFlipperProgram);
        Assert.True(level34.UsesLevel34RomWavePolicy);
        Assert.True(level34.PreservesCargoIdentityOnDeath);

        Assert.Equal(new byte[] { 0x01, 0x01, 0x03, 0x01 },
            Level34WaveSelection.TankerCargoTypeVector);
        Assert.Equal(new[]
        {
            TankerCargoSpecies.Flipper,
            TankerCargoSpecies.Fuseball
        }, Level34WaveSelection.SupportedTankerCargoSpecies);

        Assert.Equal(3.09375f, level34.Flipper.ClimbSpeed);
        Assert.Equal(20, level34.FlipperShotHoldoffTicks);
        Assert.Equal(3, level34.MaximumActiveEnemyShots);
        Assert.Equal(5f, level34.EnemyBulletMovementSpeed);
        Assert.True(level34.EnemyBulletMovementSpeed > level34.Flipper.ClimbSpeed);
        Assert.Equal(0xA0, Level34WaveSelection.PulsarThresholdRaw);
        Assert.Equal(0x04, Level34WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x13, Level34WaveSelection.PulsarFlipRateRaw);
        Assert.False(Level34WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(0xC0, Level34WaveSelection.FuseballMovementFlagRaw);
        Assert.Equal(0xC0, Level34WaveSelection.FuseballMovementProbabilityRaw);
    }

    [Fact]
    public void ProductionEggDispatchUsesLevelThirtyFourSelector()
    {
        TempestGame game = new(startingProductionLevel: 34,
            random: new MinimumRandomSource());
        Egg egg = game.Eggs.First();

        Assert.True(game.CurrentLevel.Configuration.UsesLevel34RomWavePolicy);
        Assert.False(game.CurrentLevel.Configuration.UsesLevel33RomWavePolicy);
        Assert.IsType<Pulsar>(CreateProductionEnemy(game, egg));
    }

    [Fact]
    public void ProductionTankerDispatchUsesHomogeneousTypedCargoPair()
    {
        TempestGame game = new(
            startingProductionLevel: 34,
            random: new FuseballCargoSelectionRandom());
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        Egg pulsarEgg = game.Eggs.Single(egg => egg.OriginalSlotId == 0);
        Egg tankerEgg = game.Eggs.Single(egg => egg.OriginalSlotId == 2);
        RemoveEgg(game.CurrentLevel, pulsarEgg);
        ledger.CommitOriginalAsPulsar(pulsarEgg.OriginalSlotId);

        Pulsar pulsar = new(0, 0,
            originalSlotId: pulsarEgg.OriginalSlotId,
            movementConfiguration: game.CurrentLevel.Configuration.PulsarMovement);
        GetPrivateList<Pulsar>(game, "pulsars").Add(pulsar);
        List<object> collisionOrder = GetPrivateList<object>(
            game, "developmentCollisionOrder");
        collisionOrder.Add(pulsar);

        Tanker tanker = Assert.IsType<Tanker>(CreateProductionEnemy(game, tankerEgg));
        Assert.Equal(TankerCargoSpecies.Fuseball, tanker.CargoSpecies);
        Assert.Equal(Level3OriginalType.Tanker,
            ledger.GetOriginalType(tankerEgg.OriginalSlotId));
        Assert.Equal(new[]
        {
            TankerCargoSpecies.Fuseball,
            TankerCargoSpecies.Fuseball
        }, ledger.GetCargoIdsForOriginal(tanker.OriginalSlotId)
            .Select(ledger.GetCargoSpecies));
        Assert.DoesNotContain(TankerCargoSpecies.Flipper,
            ledger.GetCargoIdsForOriginal(tanker.OriginalSlotId)
                .Select(ledger.GetCargoSpecies));
    }

    [Fact]
    public void CanonicalLevelTwoPresentationAndCycleTwoPaletteAreReused()
    {
        TempestGame level2Game = new(startingProductionLevel: 2);
        TempestGame level34Game = new(startingProductionLevel: 34);
        VectorRenderer level2Renderer = new(level2Game, atariPresentationEnabled: true);
        VectorRenderer level34Renderer = new(level34Game, atariPresentationEnabled: true);

        Assert.Equal(CaptureTubeGeometry(level2Renderer),
            CaptureTubeGeometry(level34Renderer));
        Assert.Equal(level2Renderer.ProjectTankerCenter(new Tanker(3, 0)),
            level34Renderer.ProjectTankerCenter(new Tanker(3, 0)));
        Assert.Equal(Color.Yellow, CyclePaletteResolver.ResolveTubeColor(34));
        Assert.Equal(Color.Blue, CyclePaletteResolver.ResolveBlasterLaneColor(34));
        Assert.Equal(CyclePaletteResolver.Cyan, CyclePaletteResolver.ResolveTankerColor(34));
    }

    [Fact]
    public void PolicyInventoryReportsLevelThirtyFourAndUnsupportedThirtyFive()
    {
        Assert.Empty(LevelPolicyValidator.ValidateProduction());
        IReadOnlyList<LevelPolicyCapability> capabilities =
            LevelPolicyValidator.InventoryProductionCapabilities();
        Assert.Equal(38, capabilities.Count);

        LevelPolicyCapability level34 = Assert.Single(
            capabilities, capability => capability.DisplayedLevel == 34);
        Assert.Equal("UsesLevel34RomWavePolicy", level34.PrimaryRomWavePolicy);
        Assert.Equal(34, level34.EffectiveGameplayParameterLevel);
        Assert.Equal(27, level34.OrdinaryEnemySupply);
        Assert.Equal(7, level34.MaximumPhysicalEnemySlots);
        Assert.Equal(2, level34.CanonicalPresentationOwner);
        Assert.Equal(1, level34.ShapeRow);
        Assert.Equal(2, level34.PaletteCycleIndex);
        Assert.Equal(BelowRimFlipperProgram.EightAdvanceTurn, level34.BelowRimFlipperProgram);
        Assert.True(level34.UsesGenericRomDeathReconstruction);
        Assert.Equal(20, level34.FlipperShotHoldoffTicks);
        Assert.Equal(3, level34.MaximumActiveEnemyShots);
        Assert.Equal(5f, level34.EnemyBulletMovementSpeed);
        Assert.False(level34.IsTerminal);
        Assert.DoesNotContain(capabilities,
            capability => capability.DisplayedLevel >= 39);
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

    private static List<(Vector2 Start, Vector2 End)> CaptureTubeGeometry(
        VectorRenderer renderer)
    {
        List<(Vector2 Start, Vector2 End)> lines = [];
        renderer.DrawTube((start, end, _) => lines.Add((start, end)));
        return lines;
    }

    private static List<T> GetPrivateList<T>(object instance, string name)
    {
        System.Reflection.FieldInfo field = instance.GetType().GetField(
            name,
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"The '{name}' collection was not found.");
        return (List<T>)(field.GetValue(instance)
            ?? throw new InvalidOperationException($"The '{name}' collection is null."));
    }

    private static void RemoveEgg(Level level, Egg egg)
    {
        System.Reflection.FieldInfo field = typeof(Level).GetField(
            "eggs",
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The Level Egg collection was not found.");
        List<Egg> eggs = (List<Egg>)(field.GetValue(level)
            ?? throw new InvalidOperationException("The Level Egg collection is null."));
        Assert.True(eggs.Remove(egg));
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
            minValue == 0 && maxValue == 4 ? 2 :
            minValue;
    }
}
