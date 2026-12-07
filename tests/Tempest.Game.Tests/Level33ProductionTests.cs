using System.Numerics;
using System.Reflection;
using Raylib_cs;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level33ProductionTests
{
    [Fact]
    public void ProductionIdentityReusesLevelOnePresentationAndAddsThirdPaletteCycle()
    {
        LevelConfiguration level33 = LevelConfiguration.Level33Production;

        Assert.Same(level33, LevelProgression.GetProductionLevel(33));
        Assert.Same(level33, LevelProgression.GetDirectStartLevel(33));
        Assert.Same(level33,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level32Production));
        Assert.Same(LevelConfiguration.Level34Production,
            LevelProgression.GetNextProductionLevel(level33));
        Assert.Same(LevelConfiguration.Level35Production,
            LevelProgression.GetProductionLevel(35));
        Assert.Same(LevelConfiguration.Level43Production,
            LevelProgression.GetLastProductionLevel());
        Assert.Same(LevelConfiguration.Level1.Definition, level33.Definition);
        Assert.Equal((32, 33, 33, 0, 2, 0, 1, 2),
            (level33.ProgressionIndex, level33.DisplayedLevel,
             level33.EffectiveGameplayParameterLevel, level33.BoardIndex,
             level33.PaletteIndex, RomTubeMappingCatalog.ResolveShapeRow(33),
             RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(33),
             RomPaletteCatalog.PaletteIndexForDisplayedLevel(33)));
        Assert.Equal(AtariPresentationCalibration.ForDisplayedLevel(1),
            AtariPresentationCalibration.ForDisplayedLevel(33));
        Assert.Equal(
            RomPresentationMetadataCatalog.ForDisplayedLevel(1).TubeTableIndex,
            RomPresentationMetadataCatalog.ForDisplayedLevel(33).TubeTableIndex);

        TempestGame level1Game = new(startingProductionLevel: 1);
        TempestGame level33Game = new(startingProductionLevel: 33);
        VectorRenderer level1Renderer = new(level1Game, atariPresentationEnabled: true);
        VectorRenderer level33Renderer = new(level33Game, atariPresentationEnabled: true);

        Assert.Equal(CaptureTubeGeometry(level1Renderer), CaptureTubeGeometry(level33Renderer));
        Assert.Equal(level1Renderer.ProjectTankerCenter(new Tanker(3, 0)),
            level33Renderer.ProjectTankerCenter(new Tanker(3, 0)));
    }

    [Fact]
    public void DirectStartupAndNaturalLevelThirtyTwoToThirtyThreeTransitionUseProduction()
    {
        TempestGame direct = new(startingProductionLevel: 33, startingLives: 9);
        Assert.Same(LevelConfiguration.Level33Production, direct.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, direct.State);
        Assert.Equal(33, direct.CurrentLevel.EnemySupply);
        Assert.Empty(direct.CurrentLevel.Spikes);
        Assert.Empty(direct.Spikers);

        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "33"], out int? startLevel, out _));
        Assert.Equal(33, startLevel);
        Assert.True(DebugController.TryParseStartingLevel(
            ["--level", "33"], out int? legacyLevel, out _));
        Assert.Equal(33, legacyLevel);
        Assert.False(DebugController.TryParseStartingLevel(
            ["--start-level", "44"], out _, out _));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new TempestGame(startingProductionLevel: 44));

        TempestGame game = new(startingProductionLevel: 32, startingLives: 5);
        game.Spikes.Single(spike => spike.EdgeIndex == game.Player.EdgeIndex).Height = 0;
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Same(LevelConfiguration.Level33Production, game.CurrentLevel.Configuration);
        for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(LevelConfiguration.Level33Production, game.CurrentLevel.Configuration);
        Assert.Equal(33, game.CurrentLevel.EnemySupply);
        Assert.Empty(game.CurrentLevel.Spikes);
    }

    [Fact]
    public void LevelThirtyThreeConfigurationUsesSettledSpeciesCapsAndProjectSpeed()
    {
        LevelConfiguration level33 = LevelConfiguration.Level33Production;

        Assert.Equal((33, 7, 0, 5, 1, 2, 0, 0, 1, 3, 1, 5),
            (Level33WaveSelection.OrdinaryEnemySupply,
             Level33WaveSelection.MaximumPhysicalEnemySlots,
             Level33WaveSelection.MinimumFlippers,
             Level33WaveSelection.MaximumFlippers,
             Level33WaveSelection.MinimumTankers,
             Level33WaveSelection.MaximumTankers,
             Level33WaveSelection.MinimumSpikers,
             Level33WaveSelection.MaximumSpikers,
             Level33WaveSelection.MinimumPulsars,
             Level33WaveSelection.MaximumPulsars,
             Level33WaveSelection.MinimumFuseballs,
             Level33WaveSelection.MaximumFuseballs));
        Assert.False(level33.AllowsOrdinaryFlipperSelection);
        Assert.Null(level33.StartingSpikeHeight);
        Assert.Equal(BelowRimFlipperProgram.Straight07, level33.BelowRimFlipperProgram);
        Assert.True(level33.UsesLevel33RomWavePolicy);
        Assert.True(level33.UsesGenericRomDeathReconstruction);
        Assert.True(level33.PreservesCargoIdentityOnDeath);

        Assert.Equal(0x94, Level33WaveSelection.FlipperTankerSpeedRaw);
        Assert.Equal(3.09375f, level33.Flipper.ClimbSpeed);
        Assert.Equal(3.09375f, Level33WaveSelection.MediumFlipperTankerSpeed);
        Assert.Equal(20, level33.FlipperShotHoldoffTicks);
        Assert.Equal(3, level33.MaximumActiveEnemyShots);
        Assert.Equal(0xC0, Level33WaveSelection.EnemyShotSpeedRaw);
        Assert.Equal(5f, level33.EnemyBulletMovementSpeed);
        Assert.True(level33.EnemyBulletMovementSpeed > level33.Flipper.ClimbSpeed);

        Assert.Equal(0xA0, Level33WaveSelection.PulsarThresholdRaw);
        Assert.Equal(0x06, Level33WaveSelection.PulsarPulseBeatRaw);
        Assert.Equal(0x14, Level33WaveSelection.PulsarFlipRateRaw);
        Assert.False(Level33WaveSelection.MediumPulsarFiringEnabled);
        Assert.Equal(1.375f, level33.PulsarMovement.FixedSpeed);
        Assert.Equal(3.09375f, level33.PulsarMovement.DeepSideTowardRimSpeed);
        Assert.Equal(0xC0, Level33WaveSelection.FuseballMovementFlagRaw);
        Assert.Equal(0xC0, Level33WaveSelection.FuseballMovementProbabilityRaw);
    }

    [Fact]
    public void LevelThirtyThreeSelectorUsesTypedHomogeneousCargoAndSevenUnitEnvelope()
    {
        Assert.Equal(new byte[] { 0x01, 0x01, 0x03, 0x01 },
            Level33WaveSelection.TankerCargoTypeVector);
        Assert.Equal(new[]
        {
            TankerCargoSpecies.Flipper,
            TankerCargoSpecies.Fuseball
        }, Level33WaveSelection.SupportedTankerCargoSpecies);

        Assert.Equal(Level3OriginalType.Pulsar,
            Level33WaveSelection.SelectOriginalType(
                MinimumRandom, 0, 0, 0, 0, activeEnemyUnits: 0));
        Assert.False(Level33WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Flipper, activeEnemyUnits: 0));
        Assert.False(Level33WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Spiker, activeEnemyUnits: 0));
        Assert.True(Level33WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 5));
        Assert.False(Level33WaveSelection.CanAdmitOriginalType(
            Level3OriginalType.Tanker, activeEnemyUnits: 6));
        Assert.True(Level33WaveSelection.CanAdmitCargo(activeEnemyUnits: 6));
        Assert.False(Level33WaveSelection.CanAdmitCargo(activeEnemyUnits: 7));
        Assert.Equal(2, Level33WaveSelection.GetTankerCargoChildCapacity(activeEnemyUnits: 5));
        Assert.Equal(1, Level33WaveSelection.GetTankerCargoChildCapacity(activeEnemyUnits: 6));
        Assert.Equal(0, Level33WaveSelection.GetTankerCargoChildCapacity(activeEnemyUnits: 7));

        Assert.Equal(TankerCargoSpecies.Fuseball,
            Level33WaveSelection.SelectTankerCargoSpecies(
                MinimumRandom, activeFlipperUnits: 4, activeFuseballUnits: 0));
        Assert.Equal(TankerCargoSpecies.Flipper,
            Level33WaveSelection.SelectTankerCargoSpecies(
                MinimumRandom, activeFlipperUnits: 0, activeFuseballUnits: 2));
        Assert.Equal(TankerCargoSpecies.Fuseball,
            Level33WaveSelection.SelectTankerCargoSpecies(
                MinimumRandom, activeFlipperUnits: 4, activeFuseballUnits: 1));
    }

    [Fact]
    public void ProductionEggDispatchUsesLevelThirtyThreeSelectorBeforeEarlierBaselines()
    {
        TempestGame game = new(startingProductionLevel: 33, random: new MinimumRandomSource());
        Egg egg = game.Eggs.First();

        Assert.True(game.CurrentLevel.Configuration.UsesLevel33RomWavePolicy);
        Assert.False(game.CurrentLevel.Configuration.UsesLevel32RomWavePolicy);
        Assert.False(game.CurrentLevel.Configuration.UsesLevel11ParameterDevelopmentBaseline);
        Assert.IsType<Pulsar>(CreateProductionEnemy(game, egg));
        Assert.Equal(Level3OriginalType.Pulsar,
            game.CurrentLevel.Level3Ledger!.GetOriginalType(egg.OriginalSlotId));
    }

    [Fact]
    public void ProductionTankerDispatchSelectsOneTypedFuseballCargoPair()
    {
        TempestGame game = new(
            startingProductionLevel: 33,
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
        Assert.Empty(game.Spikers);
    }

    [Fact]
    public void ThirdCyclePaletteUsesObservedRoleTranslationWithoutClaimingRawBytes()
    {
        Assert.Equal(Color.Yellow, CyclePaletteResolver.ResolveTubeColor(33));
        Assert.Equal(Color.Blue, CyclePaletteResolver.ResolveBlasterLaneColor(33));
        Assert.Equal(CyclePaletteResolver.Cyan, CyclePaletteResolver.ResolveTankerColor(33));
        Assert.Equal(Color.Green, CyclePaletteResolver.ResolveFlipperColor(33));
        Assert.Equal(Color.Magenta, CyclePaletteResolver.ResolvePulsarColor(33));
        Assert.Equal(Color.Red, AtariHudVector.ResolveScoreColor(33));
        Assert.Equal(Color.Yellow, AtariHudVector.ResolveLevelColor(33));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => RomPaletteCatalog.RawBlockForPaletteIndex(2));

        Assert.Equal(new Color(255, 255, 0, 255),
            CyclePaletteResolver.ResolveBlasterLaneColor(1));
        Assert.Equal(Color.Red, CyclePaletteResolver.ResolveTubeColor(17));
        Assert.Equal(Color.Blue, CyclePaletteResolver.ResolveTankerColor(17));
    }

    [Fact]
    public void FuseballCargoTankerGetsSmallMulticolorMarkerWithoutChangingFlipperTankerGlyph()
    {
        TempestGame game = new(startingProductionLevel: 33);
        GetPrivateList<Tanker>(game, "tankers").Add(
            new Tanker(3, 0, cargoSpecies: TankerCargoSpecies.Flipper));
        GetPrivateList<Tanker>(game, "tankers").Add(
            new Tanker(7, 1, cargoSpecies: TankerCargoSpecies.Fuseball));

        List<(Vector2 Start, Vector2 End, Color Color)> lines = [];
        new VectorRenderer(game).DrawTankers(
            (start, end, color) => lines.Add((start, end, color)));

        Assert.Equal(32, lines.Count(line => line.Color == CyclePaletteResolver.Cyan));
        Assert.Equal(1, lines.Count(line => line.Color == Color.Red));
        Assert.Equal(1, lines.Count(line => line.Color == Color.Green));
        Assert.Equal(1, lines.Count(line => line.Color == Color.Blue));
        Assert.Equal(1, lines.Count(line => line.Color == Color.Yellow));
    }

    [Fact]
    public void PolicyInventoryReportsLevelThirtyThreeAndNewTerminalBoundary()
    {
        Assert.Empty(LevelPolicyValidator.ValidateProduction());

        IReadOnlyList<LevelPolicyCapability> capabilities =
            LevelPolicyValidator.InventoryProductionCapabilities();
        Assert.Equal(43, capabilities.Count);

        LevelPolicyCapability level32 = Assert.Single(
            capabilities, capability => capability.DisplayedLevel == 32);
        Assert.False(level32.IsTerminal);

        LevelPolicyCapability level33 = Assert.Single(
            capabilities, capability => capability.DisplayedLevel == 33);
        Assert.Equal("UsesLevel33RomWavePolicy", level33.PrimaryRomWavePolicy);
        Assert.Equal(33, level33.EffectiveGameplayParameterLevel);
        Assert.Equal(33, level33.OrdinaryEnemySupply);
        Assert.Equal(7, level33.MaximumPhysicalEnemySlots);
        Assert.Equal(new[] { TankerCargoSpecies.Flipper, TankerCargoSpecies.Fuseball },
            level33.TankerCargoSpecies);
        Assert.Equal(1, level33.CanonicalPresentationOwner);
        Assert.Equal(0, level33.ShapeRow);
        Assert.Equal(2, level33.PaletteCycleIndex);
        Assert.Equal(BelowRimFlipperProgram.Straight07, level33.BelowRimFlipperProgram);
        Assert.True(level33.UsesGenericRomDeathReconstruction);
        Assert.Equal(20, level33.FlipperShotHoldoffTicks);
        Assert.Equal(3, level33.MaximumActiveEnemyShots);
        Assert.Equal(5f, level33.EnemyBulletMovementSpeed);
        Assert.False(level33.IsTerminal);
        Assert.Same(LevelConfiguration.Level34Production,
            LevelProgression.GetProductionLevel(34));
    }

    private static List<(Vector2 Start, Vector2 End)> CaptureTubeGeometry(
        VectorRenderer renderer)
    {
        List<(Vector2 Start, Vector2 End)> lines = [];
        renderer.DrawTube((start, end, _) => lines.Add((start, end)));
        return lines;
    }

    private static Enemy CreateProductionEnemy(TempestGame game, Egg egg)
    {
        MethodInfo factory = typeof(TempestGame).GetMethod(
            "CreateLevel3MixedEnemy", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The production mixed-enemy factory was not found.");
        return Assert.IsAssignableFrom<Enemy>(factory.Invoke(game, [egg]));
    }

    private static List<T> GetPrivateList<T>(object instance, string name)
    {
        FieldInfo field = instance.GetType().GetField(
            name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"The '{name}' collection was not found.");
        return (List<T>)(field.GetValue(instance)
            ?? throw new InvalidOperationException($"The '{name}' collection is null."));
    }

    private static void RemoveEgg(Level level, Egg egg)
    {
        FieldInfo field = typeof(Level).GetField(
            "eggs", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The Level Egg collection was not found.");
        List<Egg> eggs = (List<Egg>)(field.GetValue(level)
            ?? throw new InvalidOperationException("The Level Egg collection is null."));
        Assert.True(eggs.Remove(egg));
    }

    private static int MinimumRandom(int minimum, int maximum) => minimum;

    private sealed class FuseballCargoSelectionRandom : Random
    {
        public override int Next(int minValue, int maxValue) =>
            minValue == 0 && maxValue == 2 ? 1 :
            minValue == 0 && maxValue == 4 ? 2 :
            minValue;
    }

    private sealed class MinimumRandomSource : Random
    {
        public override int Next(int minValue, int maxValue) => minValue;
        public override double NextDouble() => 0;
    }
}
