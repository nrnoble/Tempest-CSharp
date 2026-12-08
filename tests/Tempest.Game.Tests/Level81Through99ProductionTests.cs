using System.Reflection;
using System.Numerics;
using Raylib_cs;
using Tempest.Game;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level81Through99ProductionTests
{
    [Theory]
    [InlineData(81)]
    [InlineData(82)]
    [InlineData(97)]
    [InlineData(98)]
    [InlineData(99)]
    public void LateLevelProductionPlayerRenderingDoesNotThrow(int displayedLevel)
    {
        TempestGame game = new(
            startingProductionLevel: displayedLevel,
            random: new Random(1234),
            invincible: true);
        game.CurrentLevel.State = LevelState.Playing;
        VectorRenderer renderer = new(game, atariPresentationEnabled: true);
        for (int lane = 0; lane < game.CurrentLevel.PlayableLaneCount; lane++)
        {
            game.Player.ResetPosition(lane, .5f);
            List<(Vector2 Start, Vector2 End, Color Color)> lines = [];

            renderer.DrawPlayer(
                game.CurrentLevel.Definition.Points,
                (start, end, color) => lines.Add((start, end, color)));

            Assert.Equal(6, lines.Count);
            Assert.All(lines, line =>
            {
                Assert.True(float.IsFinite(line.Start.X));
                Assert.True(float.IsFinite(line.Start.Y));
                Assert.True(float.IsFinite(line.End.X));
                Assert.True(float.IsFinite(line.End.Y));
            });
        }
    }

    [Fact]
    public void EveryLevel99SelectedCanonicalTubeRendersProductionPlayer()
    {
        for (int tubeIndex = 0; tubeIndex < 16; tubeIndex++)
        {
            LevelConfiguration resolved = LevelConfiguration.ResolveLevel99Configuration(
                (minimum, maximum) =>
                {
                    if (minimum == 81 && maximum == 96)
                        return 81;
                    if (minimum == 0 && maximum == 15)
                        return tubeIndex;
                    throw new InvalidOperationException();
                }) with
            {
                IsTerminalLevel99 = false
            };
            TempestGame game = new(
                resolved,
                random: new Random(1234),
                invincible: true);
            game.CurrentLevel.State = LevelState.Playing;
            VectorRenderer renderer = new(game, atariPresentationEnabled: true);
            List<(Vector2 Start, Vector2 End, Color Color)> tubeLines = [];
            List<(Vector2 Start, Vector2 End, Color Color)> lines = [];
            renderer.DrawTube(
                (start, end, color) => tubeLines.Add((start, end, color)));

            renderer.DrawPlayer(
                game.CurrentLevel.Definition.Points,
                (start, end, color) => lines.Add((start, end, color)));

            Assert.Equal(6, lines.Count);
            Assert.All(lines, line =>
            {
                Assert.True(float.IsFinite(line.Start.X));
                Assert.True(float.IsFinite(line.Start.Y));
                Assert.True(float.IsFinite(line.End.X));
                Assert.True(float.IsFinite(line.End.Y));
            });

            renderer.GetPlayerEdge(
                game.CurrentLevel.Definition.Points,
                out Vector2 nearStart,
                out Vector2 nearEnd);
            int lane = game.Player.EdgeIndex;
            int nextLane = game.CurrentLevel.NextEdge(lane);
            Assert.InRange(nextLane, 0, tubeLines.Count - 1);
            Vector2 tangent = nearEnd - nearStart;
            float tangentLength = tangent.Length();
            Assert.True(tangentLength > 0);
            Vector2 leftNormal = new(
                -tangent.Y / tangentLength,
                tangent.X / tangentLength);
            Vector2 interior = ((tubeLines[lane].End - tubeLines[lane].Start) +
                (tubeLines[nextLane].End - tubeLines[nextLane].Start)) * .5f;
            float interiorSide = Vector2.Dot(leftNormal, interior);
            Assert.True(float.IsFinite(interiorSide));
            Vector2 center = nearEnd - tangent * game.Player.EdgePosition;
            float outwardSide = Vector2.Dot(
                leftNormal,
                lines[0].End - center);
            Assert.True(outwardSide * interiorSide < 0);
        }
    }

    [Fact]
    public void EveryLateLevelHatchesProductionEnemiesWithoutThrowing()
    {
        for (int level = 81; level <= 99; level++)
        {
            TempestGame game = new(
                startingProductionLevel: level,
                random: new Random(1234),
                invincible: true);
            VectorRenderer renderer = new(game, atariPresentationEnabled: true);

            bool sawTanker = false;
            bool sawTankerCargo = false;
            for (int tick = 0; tick < 1200; tick++)
            {
                game.RunOneStep();
                sawTanker |= game.Tankers.Count > 0;
                sawTankerCargo |= game.Flippers.Any(enemy => enemy.IsTankerCargo) ||
                    game.Pulsars.Any(enemy => enemy.IsTankerCargo) ||
                    game.Fuseballs.Any(enemy => enemy.IsTankerCargo);
                if (tick % 120 == 0)
                {
                    List<(Vector2 Start, Vector2 End, Color Color)> lines = [];
                    renderer.DrawPlayer(
                        game.CurrentLevel.Definition.Points,
                        (start, end, color) => lines.Add((start, end, color)));
                    Assert.Equal(6, lines.Count);
                }
            }

            Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
            Assert.Contains(ledger.UnresolvedOriginalIds,
                id => ledger.GetOriginalType(id) != Level3OriginalType.Unselected);
            Assert.True(sawTanker, $"Level {level} did not admit a Tanker.");
            Assert.True(sawTankerCargo, $"Level {level} did not release Tanker cargo.");
        }
    }

    [Theory]
    [InlineData(81)]
    [InlineData(96)]
    [InlineData(97)]
    [InlineData(98)]
    [InlineData(99)]
    public void LateLevelAdmissionResolvesSpeciesAndTankerCargo(int level)
    {
        Level3OriginalType? original = Level39Through43WaveSelection.SelectOriginalType(
            (min, _) => min, level, 0, 0, 0, 0, 0, 0);
        TankerCargoSpecies? cargo = Level39Through43WaveSelection.SelectTankerCargoSpecies(
            (min, _) => min, level, 0, 0, 0);

        Assert.NotNull(original);
        Assert.Equal(TankerCargoSpecies.Flipper, cargo);
        Assert.Equal(TankerCargoSpecies.Pulsar,
            Level39Through43WaveSelection.SelectTankerCargoSpecies(
                (_, _) => 2, level, 0, 0, 0));
        Assert.Equal(TankerCargoSpecies.Fuseball,
            Level39Through43WaveSelection.SelectTankerCargoSpecies(
                (_, _) => 3, level, 0, 0, 0));
        Assert.Equal(43, Level39Through43WaveSelection.OrdinaryEnemySupply(level));
        Assert.Equal(3, Level39Through43WaveSelection.MaximumTankersForLevel(level));
        Assert.Equal(3, Level39Through43WaveSelection.MaximumPulsars(level));
        Assert.Equal(3, Level39Through43WaveSelection.MaximumFuseballs(level));
        Assert.Equal(1, Level39Through43WaveSelection.MaximumSpikers(level));
        Assert.Equal(1, Level39Through43WaveSelection.MinimumSpikers(level));
    }

    [Theory]
    [InlineData(81)]
    [InlineData(97)]
    [InlineData(99)]
    public void ThirdSelectedTankerCanReenterThroughProductionAdmission(int level)
    {
        TempestGame game = new(startingProductionLevel: level, random: new Random(1234));
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        for (int id = 0; id < 3; id++)
        {
            if (ledger.GetOriginalState(id) == Level3OriginalState.Reserve)
                ledger.MarkOriginalEgg(id);
            ledger.CommitOriginalAsTanker(id);
        }

        game.CurrentLevel.ResetAfterDeath();
        if (ledger.GetOriginalState(2) == Level3OriginalState.Reserve)
            ledger.MarkOriginalEgg(2);
        FieldInfo tankersField = typeof(TempestGame).GetField(
            "tankers", BindingFlags.Instance | BindingFlags.NonPublic)!;
        List<Tanker> tankers = Assert.IsType<List<Tanker>>(tankersField.GetValue(game));
        tankers.Add(new Tanker(edgeIndex: 1, originalSlotId: 0));
        tankers.Add(new Tanker(edgeIndex: 2, originalSlotId: 1));
        Egg egg = new(edgeIndex: 0, movementDirection: 1, originalSlotId: 2);
        MethodInfo admission = typeof(TempestGame).GetMethod(
            "CreateLevel3MixedEnemy", BindingFlags.Instance | BindingFlags.NonPublic)!;

        Assert.IsType<Tanker>(admission.Invoke(game, [egg]));
    }

    [Fact]
    public void EveryLateLevelHasTheSettledSupplyCompositionAndSpeedFamily()
    {
        for (int level = 81; level <= 96; level++)
        {
            LevelConfiguration configuration =
                LevelProgression.GetProductionLevel(level) ??
                throw new ArgumentOutOfRangeException(nameof(level));
            float movement =
                level % 2 == 1 ? 5.0f : 5.96875f;

            Assert.Equal(43, Level81Through99WaveSelection.OrdinaryEnemySupply(level));
            Assert.Equal(48, Level81Through99WaveSelection.HardEnemySupply(level));
            Assert.Equal(43, configuration.EnemySupply);
            Assert.Equal(1, Level81Through99WaveSelection.MinimumTankers);
            Assert.Equal(0, Level81Through99WaveSelection.MinimumFlippers);
            Assert.Equal(1, Level81Through99WaveSelection.MinimumPulsars);
            Assert.Equal(1, Level81Through99WaveSelection.MinimumFuseballs);
            Assert.Equal(1, Level81Through99WaveSelection.MinimumSpikers);
            Assert.Equal(3, Level81Through99WaveSelection.MaximumTankers);
            Assert.Equal(5, Level81Through99WaveSelection.MaximumFlippers);
            Assert.Equal(3, Level81Through99WaveSelection.MaximumPulsars);
            Assert.Equal(3, Level81Through99WaveSelection.MaximumFuseballs);
            Assert.Equal(1, Level81Through99WaveSelection.MaximumSpikers);
            Assert.Equal(6, Level81Through99WaveSelection.MaximumPhysicalEnemySlots);
            Assert.Equal(level, configuration.EffectiveGameplayParameterLevel);
            Assert.Equal(movement, configuration.Flipper.ClimbSpeed);
            Assert.Equal(movement, configuration.TankerMovementSpeed);
            Assert.Equal(movement * 2f, configuration.FuseballMovementSpeed);
            Assert.Equal(movement + 2f, configuration.EnemyBulletMovementSpeed);
            Assert.True(configuration.EnemyBulletMovementSpeed >
                configuration.TankerMovementSpeed);
            Assert.Equal(level % 2 == 1 ? 10 : 20,
                configuration.PulsarLaneFlipIntervalTicks);
            Assert.Equal(10, configuration.FlipperShotHoldoffTicks);
            Assert.Equal(4, configuration.MaximumActiveEnemyShots);
            Assert.Equal(1.5f, Level81Through99WaveSelection.MediumSpikerSpeed);
            Assert.Equal(5, CyclePaletteResolver.ResolvePaletteIndex(level));
            Assert.False(configuration.SuppressOrdinaryTubeWireframe);
            Assert.True(configuration.UsesLevel81Through96RomWavePolicy);

            int canonical = ((level - 1) % 16) + 1;
            Assert.Equal(canonical - 1, configuration.BoardIndex);
        }
    }

    [Fact]
    public void Levels97And98Alias81And82Semantics()
    {
        LevelConfiguration level97 =
            LevelProgression.GetProductionLevel(97) ??
            throw new InvalidOperationException();
        LevelConfiguration level98 =
            LevelProgression.GetProductionLevel(98) ??
            throw new InvalidOperationException();

        Assert.Equal(81, level97.EffectiveGameplayParameterLevel);
        Assert.Equal(82, level98.EffectiveGameplayParameterLevel);
        Assert.Same(LevelConfiguration.Level81Production.Definition, level97.Definition);
        Assert.Same(LevelConfiguration.Level82Production.Definition, level98.Definition);
        Assert.Equal(0, level97.BoardIndex);
        Assert.Equal(1, level98.BoardIndex);
        Assert.Equal(43, level97.EnemySupply);
        Assert.Equal(43, level98.EnemySupply);
        Assert.Equal(10, level97.PulsarLaneFlipIntervalTicks);
        Assert.Equal(20, level98.PulsarLaneFlipIntervalTicks);
        Assert.Equal(5, level97.PaletteIndex);
        Assert.Equal(5, level98.PaletteIndex);
        Assert.False(level97.SuppressOrdinaryTubeWireframe);
        Assert.False(level98.SuppressOrdinaryTubeWireframe);
    }

    [Fact]
    public void Level99UsesOnlyThe81Through96PoolWithIndependentTubeSelection()
    {
        for (int parameterSeed = 81; parameterSeed <= 96; parameterSeed++)
        {
            int parameterCalls = 0;
            int tubeCalls = 0;
            int nextParameter = parameterSeed;
            int nextTube = (parameterSeed - 81) % 16;
            int parameter = 0;
            int tube = 0;

            int RandomInclusive(int minimum, int maximum)
            {
                if (minimum == 81 && maximum == 96)
                {
                    parameterCalls++;
                    return nextParameter;
                }
                if (minimum == 0 && maximum == 15)
                {
                    tubeCalls++;
                    return nextTube;
                }
                throw new InvalidOperationException();
            }

            LevelConfiguration resolved =
                LevelConfiguration.ResolveLevel99Configuration(RandomInclusive);
            parameter = resolved.EffectiveGameplayParameterLevel;
            tube = resolved.BoardIndex;

            Assert.Equal(parameterSeed, parameter);
            Assert.Equal((parameterSeed - 81) % 16, tube);
            Assert.Equal(99, resolved.DisplayedLevel);
            Assert.True(resolved.IsTerminalLevel99);
            Assert.False(resolved.SuppressOrdinaryTubeWireframe);
            Assert.Equal(1, parameterCalls);
            Assert.Equal(1, tubeCalls);
            Assert.InRange(parameter, 81, 96);
            Assert.InRange(tube, 0, 15);
        }
    }

    [Fact]
    public void Level99ProgressionAndRepeatedWaveLifecycleRemainAt99()
    {
        TempestGame game = new(
            startingProductionLevel: 99,
            random: new Random(123456),
            startingLives: 5);
        game.Score.Add(777);
        game.Player.Lives = 2;
        Assert.True(game.SuperZapper.TryActivate(
            [], game.Player.EdgeIndex, 16, continuous: true));
        Assert.True(game.SuperZapper.TryActivate(
            [], game.Player.EdgeIndex, 16, continuous: true));

        Level first = game.CurrentLevel;
        Assert.Equal(99, first.Configuration.DisplayedLevel);
        Assert.True(first.Configuration.IsTerminalLevel99);
        Assert.InRange(first.Configuration.EffectiveGameplayParameterLevel, 81, 96);
        Assert.InRange(first.Configuration.BoardIndex, 0, 15);
        Assert.Null(LevelProgression.GetNextProductionLevel(first.Configuration));

        Level3WaveLedger ledger = first.Level3Ledger ??
            throw new InvalidOperationException();
        foreach (int id in ledger.UnresolvedOriginalIds.Order())
        {
            if (ledger.GetOriginalState(id) == Level3OriginalState.Reserve)
                ledger.MarkOriginalEgg(id);
            ledger.CommitOriginalAsFlipper(id);
            ledger.MarkOriginalDestroyed(id);
        }
        first.ResetAfterDeath();
        game.RunOneStep();
        Assert.Equal(LevelState.ExitDelay, game.State);
        for (int tick = 0; tick < 21; tick++)
            game.RunOneStep();
        Assert.Equal(LevelState.ExitZoom, game.State);
        foreach (Spike spike in game.Spikes)
            spike.Height = 0;
        for (int tick = 0; tick < 1000 && ReferenceEquals(first, game.CurrentLevel); tick++)
            game.RunOneStep();

        Assert.NotSame(first, game.CurrentLevel);
        Assert.Equal(99, game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.True(game.CurrentLevel.Configuration.IsTerminalLevel99);
        Assert.InRange(game.CurrentLevel.Configuration.EffectiveGameplayParameterLevel, 81, 96);
        Assert.InRange(game.CurrentLevel.Configuration.BoardIndex, 0, 15);
        Assert.Equal(777, game.Score.Score);
        Assert.Equal(2, game.Player.Lives);
        Assert.Equal(2, game.SuperZapperChargesRemaining);
        Assert.Equal(LevelState.Approach, game.State);
        Assert.Null(LevelProgression.GetProductionLevel(100));
    }

    [Fact]
    public void ProgressionEndsAt99AndDirectStartupSupportsEveryLateBoundary()
    {
        Assert.Same(LevelConfiguration.Level81Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level80Production));
        Assert.Same(LevelConfiguration.Level97Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level96Production));
        Assert.Same(LevelConfiguration.Level98Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level97Production));
        Assert.Same(LevelConfiguration.Level99Production,
            LevelProgression.GetNextProductionLevel(LevelConfiguration.Level98Production));
        Assert.Null(LevelProgression.GetNextProductionLevel(LevelConfiguration.Level99Production));
        Assert.Same(LevelConfiguration.Level99Production,
            LevelProgression.GetLastProductionLevel());

        for (int level = 81; level <= 99; level++)
        {
            Assert.True(Tempest.Game.Debug.DebugController.TryParseStartingLevel(
                ["--start-level", level.ToString()],
                out int? startLevel,
                out _));
            Assert.Equal(level, startLevel);
        }

        Assert.Null(LevelProgression.GetProductionLevel(100));
    }
}
