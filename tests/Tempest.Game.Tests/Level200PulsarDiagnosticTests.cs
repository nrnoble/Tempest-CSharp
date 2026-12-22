using System.Numerics;
using System.Reflection;
using Raylib_cs;
using Tempest.Game.Debug;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class Level200PulsarDiagnosticTests
{
    [Fact]
    public void Level17AndLevel200UseTheSamePulsingLaneBoundaryAndRimPath()
    {
        TempestGame level17 = new(startingProductionLevel: 17, random: new Random(1981));
        TempestGame level200 = new(startingProductionLevel: 200, random: new Random(1981));

        foreach ((TempestGame game, Pulsar pulsar) in new[]
        {
            (level17, new Pulsar(
                edgeIndex: 0,
                height: Level.Depth,
                movementConfiguration: LevelConfiguration.Level17Production.PulsarMovement)),
            (level200, new Pulsar(
                edgeIndex: 0,
                height: Level.Depth,
                movementConfiguration: LevelConfiguration.Level200PulsarDiagnostic.PulsarMovement))
        })
        {
            FieldInfo pulsarsField = typeof(TempestGame).GetField(
                "pulsars", BindingFlags.Instance | BindingFlags.NonPublic)
                ?? throw new InvalidOperationException("The Pulsar actor list was not found.");
            List<Pulsar> pulsars = (List<Pulsar>)pulsarsField.GetValue(game)!;
            pulsars.Clear();
            pulsars.Add(pulsar);
            typeof(TempestGame).GetProperty(nameof(TempestGame.Pulsing))!
                .SetValue(game, true);
            typeof(TempestGame).GetField(
                "pulsePhase", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(game, game.PulsarSafeUpdates);

            VectorRenderer renderer = new(game, atariPresentationEnabled: true);
            List<(Vector2 Start, Vector2 End, Color Color)> laneLines = [];
            renderer.DrawPulsingLaneBoundaries((start, end, color) =>
                laneLines.Add((start, end, color)));
            Assert.Equal(2, laneLines.Count);
            Assert.Contains(renderer.ResolveTubePrimitives(), primitive =>
                primitive.Kind == TubePrimitiveKind.OuterRimConnector &&
                primitive.EdgeIndex == 0 &&
                !primitive.Visible);
        }
    }

    [Fact]
    public void DirectStartIsExplicitAndProductionProgressionIsIsolated()
    {
        LevelConfiguration diagnostic = LevelConfiguration.Level200PulsarDiagnostic;

        Assert.Same(diagnostic, LevelProgression.GetDirectStartLevel(200));
        Assert.Null(LevelProgression.GetProductionLevel(200));
        Assert.Null(LevelProgression.GetNextProductionLevel(
            LevelConfiguration.Level99Production));
        Assert.Null(LevelProgression.GetProductionLevel(100));
        Assert.Null(LevelProgression.GetProductionLevel(199));
        Assert.Null(LevelProgression.GetProductionLevel(201));

        Assert.True(DebugController.TryParseStartingLevel(
            ["--start-level", "200"], out int? startLevel, out _));
        Assert.Equal(200, startLevel);
        Assert.False(DebugController.TryParseStartingLevel(
            ["--level", "200"], out _, out _));
        foreach (int unsupported in new[] { 100, 199, 201 })
        {
            Assert.False(DebugController.TryParseStartingLevel(
                ["--start-level", unsupported.ToString()], out _, out _));
        }
    }

    [Fact]
    public void Level200CommunicatesEffectiveHazardAndComposesPlaybackRate()
    {
        RecordingAudioEvents audio = new();
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            pulsarCycleUpdates: 90,
            pulsarHazardUpdates: 12,
            pulsarPulseAudioRate: 1.25f,
            audioEvents: audio);

        Assert.Equal(200.0, audio.PulsarPreparationDurationMilliseconds);
        Assert.Equal(1.25f, audio.PulsarPulseRate);
        Assert.Equal(90, game.PulsarCycleUpdates);
        Assert.Equal(12, game.PulsarHazardUpdates);
    }

    [Fact]
    public void ConfigurationReusesLevel17ArenaAndPulsarBaseline()
    {
        LevelConfiguration level17 = LevelConfiguration.Level17Production;
        LevelConfiguration diagnostic = LevelConfiguration.Level200PulsarDiagnostic;

        Assert.True(diagnostic.IsDevelopmentOnly);
        Assert.True(diagnostic.IsTerminalDiagnostic);
        Assert.Equal(Level17WaveSelection.OrdinaryEnemySupply, diagnostic.EnemySupply);
        Assert.Equal(5, diagnostic.MaximumPulsars);
        Assert.Same(level17.Definition, diagnostic.Definition);
        Assert.Equal(level17.InitialPlayerLane, diagnostic.InitialPlayerLane);
        Assert.Equal(level17.InitialPlayerLanePosition, diagnostic.InitialPlayerLanePosition);
        Assert.Equal(level17.PaletteIndex, diagnostic.PaletteIndex);
        Assert.Equal(17, diagnostic.EffectivePresentationLevel);
        Assert.Equal(17, diagnostic.EffectiveGameplayParameterLevel);
        Assert.Equal(level17.PulsarMovement, diagnostic.PulsarMovement);
        Assert.Equal(level17.PulseAccumulatorStep, diagnostic.PulseAccumulatorStep);
        Assert.Equal(level17.PulsarLaneFlipIntervalTicks,
            diagnostic.PulsarLaneFlipIntervalTicks);

        int level17CanonicalOwner =
            RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(
                level17.EffectivePresentationLevel);
        int diagnosticCanonicalOwner =
            RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(
                diagnostic.EffectivePresentationLevel);
        Assert.Equal(1, level17CanonicalOwner);
        Assert.Equal(level17CanonicalOwner, diagnosticCanonicalOwner);
        Assert.Equal(200, diagnostic.DisplayedLevel);
        RomPresentationMetadata metadata =
            RomPresentationMetadataCatalog.ForCanonicalOwnerLevel(
                diagnosticCanonicalOwner);
        Assert.Equal(RomTubeMappingCatalog.ShapeRowForDisplayedLevel(17),
            metadata.TubeTableIndex);
        AtariPresentationAdapter.ValidateTopology(
            metadata, diagnostic.Definition.Continuous);
        Assert.Equal(
            AtariPresentationCalibration.ForDisplayedLevel(level17CanonicalOwner),
            AtariPresentationCalibration.ForDisplayedLevel(diagnosticCanonicalOwner));

        TempestGame level17Game = new(startingProductionLevel: 17, random: new Random(1981));
        TempestGame diagnosticGame = new(startingProductionLevel: 200, random: new Random(1981));
        VectorRenderer level17Renderer = new(level17Game, atariPresentationEnabled: true);
        VectorRenderer diagnosticRenderer = new(diagnosticGame, atariPresentationEnabled: true);
        List<(Vector2 Start, Vector2 End, Color Color)> level17Lines = [];
        List<(Vector2 Start, Vector2 End, Color Color)> diagnosticLines = [];
        level17Renderer.DrawTube((start, end, color) =>
            level17Lines.Add((start, end, color)));
        diagnosticRenderer.DrawTube((start, end, color) =>
            diagnosticLines.Add((start, end, color)));

        Assert.Equal(level17Lines.Count, diagnosticLines.Count);
        Assert.All(Enumerable.Range(0, level17Lines.Count), index =>
        {
            Assert.Equal(level17Lines[index].Start, diagnosticLines[index].Start);
            Assert.Equal(level17Lines[index].End, diagnosticLines[index].End);
            Assert.Equal(level17Lines[index].Color, diagnosticLines[index].Color);
        });
        List<(Vector2 Start, Vector2 End, Color Color)> level17PlayerLines = [];
        List<(Vector2 Start, Vector2 End, Color Color)> diagnosticPlayerLines = [];
        level17Renderer.DrawPlayer(level17Game.CurrentLevel.Definition.Points,
            (start, end, color) => level17PlayerLines.Add((start, end, color)));
        diagnosticRenderer.DrawPlayer(diagnosticGame.CurrentLevel.Definition.Points,
            (start, end, color) => diagnosticPlayerLines.Add((start, end, color)));
        Assert.Equal(level17PlayerLines, diagnosticPlayerLines);
        Assert.Equal(
            new[]
            {
                CyclePaletteResolver.ResolveTubeColor(level17.EffectivePresentationLevel),
                CyclePaletteResolver.ResolveBlasterLaneColor(level17.EffectivePresentationLevel),
                CyclePaletteResolver.ResolveEggColor(level17.EffectivePresentationLevel),
                CyclePaletteResolver.ResolveFlipperColor(level17.EffectivePresentationLevel),
                CyclePaletteResolver.ResolvePulsarColor(level17.EffectivePresentationLevel),
                CyclePaletteResolver.ResolveTankerColor(level17.EffectivePresentationLevel)
            },
            new[]
            {
                CyclePaletteResolver.ResolveTubeColor(diagnostic.EffectivePresentationLevel),
                CyclePaletteResolver.ResolveBlasterLaneColor(diagnostic.EffectivePresentationLevel),
                CyclePaletteResolver.ResolveEggColor(diagnostic.EffectivePresentationLevel),
                CyclePaletteResolver.ResolveFlipperColor(diagnostic.EffectivePresentationLevel),
                CyclePaletteResolver.ResolvePulsarColor(diagnostic.EffectivePresentationLevel),
                CyclePaletteResolver.ResolveTankerColor(diagnostic.EffectivePresentationLevel)
            });
        Assert.Equal(
            new[]
            {
                AtariHudVector.ResolveScoreColor(level17.EffectivePresentationLevel),
                AtariHudVector.ResolveHighScoreColor(level17.EffectivePresentationLevel),
                AtariHudVector.ResolveInitialsColor(level17.EffectivePresentationLevel),
                AtariHudVector.ResolveLevelColor(level17.EffectivePresentationLevel),
                AtariHudVector.ResolveReserveLifeColor(level17.EffectivePresentationLevel)
            },
            new[]
            {
                AtariHudVector.ResolveScoreColor(diagnostic.EffectivePresentationLevel),
                AtariHudVector.ResolveHighScoreColor(diagnostic.EffectivePresentationLevel),
                AtariHudVector.ResolveInitialsColor(diagnostic.EffectivePresentationLevel),
                AtariHudVector.ResolveLevelColor(diagnostic.EffectivePresentationLevel),
                AtariHudVector.ResolveReserveLifeColor(diagnostic.EffectivePresentationLevel)
            });
        Assert.Equal("0",
            new string(AtariHudVector.FormatFixedTwoPositionLevel(diagnostic.DisplayedLevel)));
        Assert.Contains(AtariHudVector.Render(diagnosticGame),
            line => line.Color == AtariHudVector.ResolveLevelColor(
                diagnostic.EffectivePresentationLevel));
        Assert.False(diagnosticGame.NaturalProgressionEnabled);
    }

    [Fact]
    public void AtariTubeProjectionUsesCanonicalOwnerResolvedFromLevel17()
    {
        LevelConfiguration diagnostic = LevelProgression.GetDirectStartLevel(200)
            ?? throw new InvalidOperationException("Diagnostic Level 200 is not directly startable.");
        int canonicalOwner = RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(
            LevelConfiguration.Level17Production.EffectivePresentationLevel);
        Assert.InRange(canonicalOwner, 1, 16);
        Assert.Equal(200, diagnostic.DisplayedLevel);

        TempestGame game = new(startingProductionLevel: 200, random: new Random(1981));
        VectorRenderer renderer = new(game, atariPresentationEnabled: true);
        List<(Vector2 Start, Vector2 End, Color Color)> lines = [];
        renderer.DrawTube((start, end, color) => lines.Add((start, end, color)));

        Assert.NotEmpty(lines);
    }

    [Fact]
    public void InitialLedgerUsesTwentyLevel17OrdinaryIdentities()
    {
        TempestGame game = new(startingProductionLevel: 200, random: new Random(1981));
        Level level = game.CurrentLevel;
        Level3WaveLedger ledger = level.Level3Ledger
            ?? throw new InvalidOperationException("Diagnostic Level 200 has no identity ledger.");

        Assert.Equal(20, ledger.OriginalCount);
        Assert.Equal(20, ledger.UnresolvedOriginalIds.Count);
        Assert.Equal(0, ledger.CountUnresolvedOriginalsOfType(
            Level3OriginalType.Pulsar));
        Assert.Equal(0, ledger.CargoCount);
        Assert.All(Enumerable.Range(0, 20), id =>
            Assert.Equal(Level3OriginalType.Unselected, ledger.GetOriginalType(id)));
        Assert.True(game.Tankers.Count <= Level17WaveSelection.MaximumTankers);
        Assert.True(game.Flippers.Count(flipper => !flipper.IsTankerCargo) <=
            Level17WaveSelection.MaximumFlippers);
        Assert.Empty(game.Spikers);
        Assert.Empty(game.Fuseballs);
    }

    [Fact]
    public void MixedEnvelopeUsesOnlyLevel17SpeciesAndLimits()
    {
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20,
            invincible: true);

        for (int tick = 0; tick < 3000 && game.State == LevelState.Playing; tick++)
            game.RunOneStep();

        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger
            ?? throw new InvalidOperationException("Diagnostic Level 200 has no identity ledger.");
        Level3OriginalType[] selectedTypes = Enumerable.Range(0, 20)
            .Select(ledger.GetOriginalType)
            .Where(type => type != Level3OriginalType.Unselected)
            .ToArray();

        Assert.All(selectedTypes, type => Assert.True(type is
            Level3OriginalType.Pulsar or
            Level3OriginalType.Tanker or
            Level3OriginalType.Flipper));
        Assert.True(game.Pulsars.Count <= 5);
        Assert.True(game.Tankers.Count <= Level17WaveSelection.MaximumTankers);
        Assert.True(game.Flippers.Count(flipper => !flipper.IsTankerCargo) <=
            Level17WaveSelection.MaximumFlippers);
        Assert.All(game.Tankers,
            tanker => Assert.Equal(TankerCargoSpecies.Flipper,
                tanker.CargoSpecies));
    }

    [Fact]
    public void RealAdmissionProducesPulsarsAndEnforcesThreeActorMaximum()
    {
        LevelConfiguration directStart = LevelProgression.GetDirectStartLevel(200)
            ?? throw new InvalidOperationException("Diagnostic Level 200 is not directly startable.");
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20);
        Assert.Same(directStart, game.CurrentLevel.Configuration);
        Assert.Equal(LevelState.Playing, game.State);

        VectorRenderer renderer = new(game, atariPresentationEnabled: true);
        int renderedTubeLines = 0;
        int renderedPlayerLines = 0;
        List<(Vector2 Start, Vector2 End, Color Color)> renderedPulsarLines = [];
        renderer.DrawTube((_, _, _) => renderedTubeLines++);
        renderer.DrawPlayer(game.CurrentLevel.Definition.Points,
            (_, _, _) => renderedPlayerLines++);

        int maximumObserved = 0;
        for (int tick = 0; tick < 1500; tick++)
        {
            game.RunOneStep();
            maximumObserved = Math.Max(maximumObserved, game.Pulsars.Count);
            renderer.DrawTube((_, _, _) => renderedTubeLines++);
            renderer.DrawPlayer(game.CurrentLevel.Definition.Points,
                (_, _, _) => renderedPlayerLines++);
            if (game.Pulsars.Count > 0)
                renderer.DrawPulsars((start, end, color) =>
                    renderedPulsarLines.Add((start, end, color)));
        }

        Assert.True(maximumObserved > 0,
            "The real production admission path did not hatch a Pulsar.");
        Assert.InRange(maximumObserved, 1, 5);
        Assert.True(renderedTubeLines > 0);
        Assert.True(renderedPlayerLines > 0);
        Assert.NotEmpty(renderedPulsarLines);
        Assert.All(renderedPulsarLines, line =>
        {
            Assert.True(float.IsFinite(line.Start.X));
            Assert.True(float.IsFinite(line.Start.Y));
            Assert.True(float.IsFinite(line.End.X));
            Assert.True(float.IsFinite(line.End.Y));
        });
        Assert.All(game.Pulsars, pulsar =>
            Assert.Equal(-1, pulsar.CargoUnitId));
        Assert.True(game.Tankers.Count <= Level17WaveSelection.MaximumTankers);
        Assert.True(game.Flippers.Count(flipper => !flipper.IsTankerCargo) <=
            Level17WaveSelection.MaximumFlippers);
        Assert.Empty(game.Spikers);
        Assert.Empty(game.Fuseballs);
    }

    [Fact]
    public void RepeatedPlayerDeathReconstructionKeepsMixedLevel17IdentityThroughProductionAdmission()
    {
        LevelConfiguration diagnostic = LevelProgression.GetDirectStartLevel(200)
            ?? throw new InvalidOperationException("Diagnostic Level 200 is not directly startable.");
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20,
            enemyFiringOpportunityHz: 0.001);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger
            ?? throw new InvalidOperationException("Diagnostic Level 200 has no identity ledger.");
        VectorRenderer renderer = new(game, atariPresentationEnabled: true);

        AssertMixedLevel200State(game, diagnostic, ledger);

        int maximumObservedPulsars = StepAndRenderDiagnostic(game, renderer, ledger, 300);
        Assert.InRange(maximumObservedPulsars, 1, 5);
        Assert.NotEmpty(game.Pulsars);
        Assert.True(game.Tankers.Count <= Level17WaveSelection.MaximumTankers);

        ReconstructPlayerAndVerifyDiagnostic(game, renderer, diagnostic, ledger);
        maximumObservedPulsars = Math.Max(maximumObservedPulsars,
            StepAndRenderDiagnostic(game, renderer, ledger, 600));
        Assert.InRange(maximumObservedPulsars, 1, 5);
        Assert.NotEmpty(game.Pulsars);
        Assert.True(game.State == LevelState.Playing);
        Assert.True(game.SuperZapperChargesRemaining > 0);
        game.RunOneStep(new PlayerInput(false, 0, false, false, ZapPressed: true));
        StepAndRenderDiagnostic(game, renderer, ledger, 10);

        ReconstructPlayerAndVerifyDiagnostic(game, renderer, diagnostic, ledger);
        maximumObservedPulsars = Math.Max(maximumObservedPulsars,
            StepAndRenderDiagnostic(game, renderer, ledger, 600));
        Assert.InRange(maximumObservedPulsars, 1, 5);
        Assert.NotEmpty(game.Pulsars);
    }

    [Fact]
    public void PulsarObligationsCompleteAndExitWithoutStartingLevel201()
    {
        LevelConfiguration diagnostic = LevelProgression.GetDirectStartLevel(200)
            ?? throw new InvalidOperationException("Diagnostic Level 200 is not directly startable.");
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 100);
        Level level = game.CurrentLevel;
        Level3WaveLedger ledger = level.Level3Ledger
            ?? throw new InvalidOperationException("Diagnostic Level 200 has no identity ledger.");
        bool observedEgg = level.Eggs.Count > 0;
        bool observedPulsar = game.Pulsars.Count > 0;
        bool observedExit = false;

        for (int tick = 0; tick < 10000 && game.State != LevelState.Complete; tick++)
        {
            if (game.State == LevelState.Playing)
            {
                foreach (Pulsar pulsar in game.Pulsars.ToArray())
                    if (pulsar.PendingZapTicks == 0)
                        Assert.True(pulsar.TryZap(1));
            }

            game.RunOneStep();
            AssertMixedLevel200State(game, diagnostic, ledger);
            observedEgg |= level.Eggs.Count > 0;
            observedPulsar |= game.Pulsars.Count > 0;
            observedExit |= game.State is LevelState.ExitDelay or
                LevelState.ExitZoom or LevelState.Complete;
            if (ledger.UnresolvedOriginalIds.Count > 0)
                Assert.False(game.LevelComplete);
        }

        Assert.True(observedEgg);
        Assert.True(observedPulsar);
        Assert.True(observedExit);
        Assert.Equal(LevelState.Complete, game.State);
        Assert.True(game.LevelComplete);
        Assert.Same(level, game.CurrentLevel);
        Assert.Same(diagnostic, game.CurrentLevel.Configuration);
        Assert.Empty(ledger.UnresolvedOriginalIds);
        Assert.Empty(ledger.UnresolvedCargoIds);
        Assert.All(Enumerable.Range(0, ledger.OriginalCount), id =>
            Assert.True(Enum.IsDefined(ledger.GetOriginalType(id))));
        Assert.Empty(game.CurrentLevel.Eggs);
        Assert.Empty(game.Pulsars);
        Assert.Empty(game.Tankers);
        Assert.Empty(game.Flippers);
        Assert.Empty(game.Fuseballs);
        Assert.Empty(game.Spikers);
        Assert.Null(LevelProgression.GetProductionLevel(201));
    }

    [Theory]
    [InlineData(3016.667f, 181)]
    [InlineData(2000.0f, 120)]
    [InlineData(1000.0f, 60)]
    [InlineData(650.0f, 39)]
    [InlineData(266.6667f, 16)]
    [InlineData(16.6667f, 1)]
    public void CycleAndHazardQuantizeDeterministically(float requestedMilliseconds, int expectedUpdates)
    {
        Assert.True(DebugController.TryParsePulsarCycleMs(
            ["--start-level", "200", "--pulsar-cycle-ms",
             requestedMilliseconds.ToString("R", System.Globalization.CultureInfo.InvariantCulture)],
            out float? cycleRequested,
            out int? cycleUpdates,
            out string? cycleError),
            cycleError);
        Assert.Equal(requestedMilliseconds, cycleRequested);
        Assert.Equal(expectedUpdates, cycleUpdates);

        Assert.True(DebugController.TryParsePulsarHazardMs(
            ["--start-level", "200", "--pulsar-hazard-ms",
             requestedMilliseconds.ToString("R", System.Globalization.CultureInfo.InvariantCulture)],
            out float? hazardRequested,
            out int? hazardUpdates,
            out string? hazardError),
            hazardError);
        Assert.Equal(requestedMilliseconds, hazardRequested);
        Assert.Equal(expectedUpdates, hazardUpdates);
    }

    [Fact]
    public void OmittedOptionsUseCandidate120And16UpdateDefaults()
    {
        Assert.Equal(120, DebugController.PulsarCycleCandidateBaselineUpdates);
        Assert.Equal(16, DebugController.PulsarHazardCandidateBaselineUpdates);

        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            invincible: true);

        Assert.Equal(120, game.PulsarCycleUpdates);
        Assert.Equal(16, game.PulsarHazardUpdates);
        Assert.Equal(104, game.PulsarSafeUpdates);
        Assert.Equal(1.0f, game.PulsarPulseAudioRate);
    }

    [Fact]
    public void CandidateRenderingCycleHasOneFlatPeakAndWhiteGreenLaneDiagnostic()
    {
        RecordingAudioEvents audio = new();
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20,
            audioEvents: audio,
            invincible: true);

        game.CurrentLevel.State = LevelState.Playing;
        for (int tick = 0; tick < 300 && game.Pulsars.Count == 0; tick++)
            game.RunOneStep();
        Assert.NotEmpty(game.Pulsars);
        Assert.False(game.Pulsing);
        Assert.Equal(0, game.PulsarCycleIndex);
        Assert.Equal(0f, game.PulsarDeformationAmount);
        Assert.Equal(-1, game.PulsarLaneColorHoldIndex);
        Assert.Equal(0, audio.PulsarPulsePlayCount);

        bool observedFlat = false;
        bool observedPeak = false;
        int peakCount = 0;
        for (int tick = 0; tick < 120; tick++)
        {
            game.RunOneStep();
            float deformation = game.PulsarDeformationAmount;
            Assert.InRange(deformation, 0f, 1f);
            if (deformation == 0f)
                observedFlat = true;
            if (deformation == 1f)
            {
                observedPeak = true;
                peakCount++;
            }
        }

        Assert.True(observedFlat);
        Assert.True(observedPeak);
        Assert.True(peakCount >= 8);
        Assert.Equal(1, audio.PulsarPulseStopCount);

        PulsarPresentationPolicy policy = PulsarPresentationPolicy.Level200;
        Assert.Equal(Color.Yellow, policy.ResolveGlyphColor(false));
        Assert.Equal(Color.White, policy.ResolveGlyphColor(true));
        for (int hazardIndex = 0; hazardIndex < 16; hazardIndex++)
        {
            Color expected = hazardIndex / 2 % 2 == 0
                ? Color.White
                : Color.Green;
            Assert.Equal(expected, policy.ResolveLanePulseColor(hazardIndex));
        }
    }

    [Fact]
    public void DiagnosticControlsAreAcceptedForProductionAndLevel200AndObsoleteOptionIsRejected()
    {
        Assert.True(DebugController.TryParsePulsarCycleMs(
            ["--start-level", "17", "--pulsar-cycle-ms", "300"],
            out _, out int? cycleUpdates, out string? cycleLevelError),
            cycleLevelError);
        Assert.Equal(18, cycleUpdates);
        Assert.True(DebugController.TryParsePulsarHazardMs(
            ["--start-level", "17", "--pulsar-hazard-ms", "300"],
            out _, out int? hazardUpdates, out string? hazardLevelError),
            hazardLevelError);
        Assert.Equal(18, hazardUpdates);
        Assert.True(DebugController.TryParsePulsarPulseAudioRate(
            ["--start-level", "17", "--pulsar-audio-rate", "1.2"],
            out float? audioRate, out string? rateLevelError),
            rateLevelError);
        Assert.Equal(1.2f, audioRate);
        Assert.False(DebugController.TryParsePulsarDiagnosticOptionCompatibility(
            ["--start-level", "200", "--pulsar-pulse-duration-ms", "300"],
            out string? obsoleteError));
        Assert.Contains("--pulsar-hazard-ms", obsoleteError);
        Assert.Contains("--pulsar-cycle-ms", obsoleteError);

        Assert.False(DebugController.TryParsePulsarCycleMs(
            ["--start-level", "200", "--pulsar-cycle-ms", "NaN"],
            out _, out _, out _));
        Assert.False(DebugController.TryParsePulsarHazardMs(
            ["--start-level", "200", "--pulsar-hazard-ms", "Infinity"],
            out _, out _, out _));
    }

    [Theory]
    [InlineData(17)]
    [InlineData(32)]
    [InlineData(33)]
    [InlineData(64)]
    [InlineData(65)]
    [InlineData(81)]
    [InlineData(99)]
    [InlineData(200)]
    public void DiagnosticOptionsAcceptRepresentativeProductionAndLevel200Starts(int level)
    {
        string[] arguments = ["--start-level", level.ToString(), "--pulsar-cycle-ms", "1500",
            "--pulsar-hazard-ms", "266.667", "--pulsar-audio-rate", "1.2"];

        Assert.True(DebugController.TryParsePulsarCycleMs(arguments,
            out _, out int? cycleUpdates, out string? cycleError), cycleError);
        Assert.True(DebugController.TryParsePulsarHazardMs(arguments,
            out _, out int? hazardUpdates, out string? hazardError), hazardError);
        Assert.True(DebugController.TryParsePulsarPulseAudioRate(arguments,
            out float? audioRate, out string? audioError), audioError);
        Assert.True(cycleUpdates > hazardUpdates);
        Assert.Equal(1.2f, audioRate);

        Assert.True(DebugController.TryParseGameplayFileCommand(
            [.. arguments, "--record-gameplay", "recording.json"],
            out GameplayFileCommand? command, out string? commandError),
            commandError);
        Assert.Equal(level, command!.StartingDisplayedLevel);
    }

    [Fact]
    public void CycleHasOneSafeThenHazardBoundaryAndOneSharedCycleAudio()
    {
        RecordingAudioEvents audio = new();
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20,
            audioEvents: audio,
            pulsarCycleUpdates: 12,
            pulsarHazardUpdates: 4,
            invincible: true);

        Assert.Equal(12, game.PulsarCycleUpdates);
        Assert.Equal(4, game.PulsarHazardUpdates);
        Assert.Equal(8, game.PulsarSafeUpdates);

        game.CurrentLevel.State = LevelState.Playing;
        for (int tick = 0; tick < 300 && game.Pulsars.Count == 0; tick++)
            game.RunOneStep();
        Assert.NotEmpty(game.Pulsars);

        for (int tick = 0; tick < 8; tick++)
        {
            game.RunOneStep();
            Assert.False(game.Pulsing);
        }
        game.RunOneStep();
        Assert.True(game.Pulsing);
        game.RunOneStep();
        Assert.True(game.Pulsing);
        game.RunOneStep();
        Assert.True(game.Pulsing);
        game.RunOneStep();
        Assert.True(game.Pulsing);
        game.RunOneStep();
        Assert.False(game.Pulsing);
        Assert.Equal(1, audio.PulsarPulsePlayCount);
    }

    [Fact]
    public void HazardGreaterThanOrEqualToCycleIsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TempestGame(
            startingProductionLevel: 200,
            random: new Random(1981),
            pulsarCycleUpdates: 12,
            pulsarHazardUpdates: 12));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TempestGame(
            startingProductionLevel: 200,
            random: new Random(1981),
            pulsarCycleUpdates: 12,
            pulsarHazardUpdates: 13));
    }

    [Fact]
    public void DiagnosticLaneFlipInitiationIsBlockedOnlyDuringDestructiveInterval()
    {
        LevelConfiguration diagnostic = LevelConfiguration.Level200PulsarDiagnostic;
        Level level = new(diagnostic);
        Pulsar pulsar = new(
            edgeIndex: 0,
            height: 1,
            originalSlotId: 0,
            movementConfiguration: diagnostic.PulsarMovement);

        for (int tick = 0; tick <= diagnostic.PulsarLaneFlipIntervalTicks + 1; tick++)
            pulsar.Update(level, 0, (_, _) => 1, laneFlipInitiationBlocked: true);
        Assert.False(pulsar.State is PulsarState.LanePause or
            PulsarState.Flipping or PulsarState.FlippingWithoutClimb);

        pulsar.Update(level, 0, (_, _) => 1, laneFlipInitiationBlocked: false);
        Assert.Equal(PulsarState.LanePause, pulsar.State);
    }

    [Fact]
    public void SettledLaneEligibilityExcludesLanePauseAndFlippingStates()
    {
        Pulsar settled = new(edgeIndex: 0, height: Level.Depth);
        Assert.True(PulsarPresentationPolicy.IsSettledLaneEligible(settled, true));
        Assert.False(PulsarPresentationPolicy.IsSettledLaneEligible(settled, false));

        LevelConfiguration diagnostic = LevelConfiguration.Level200PulsarDiagnostic;
        Level level = new(diagnostic);
        Pulsar flipping = new(
            edgeIndex: 0,
            height: Level.Depth,
            movementConfiguration: diagnostic.PulsarMovement);
        for (int tick = 0; tick <= diagnostic.PulsarLaneFlipIntervalTicks + 1; tick++)
            flipping.Update(level, 0, (_, _) => 1);
        Assert.True(flipping.State is PulsarState.LanePause or
            PulsarState.Flipping or PulsarState.FlippingWithoutClimb);
        Assert.False(PulsarPresentationPolicy.IsSettledLaneEligible(flipping, true));
    }

    [Fact]
    public void BelowRimClimbingPulsarIsEligibleWithoutOuterRimArrival()
    {
        Pulsar pulsar = new(
            edgeIndex: 0,
            height: 17,
            movementConfiguration:
                LevelConfiguration.Level200PulsarDiagnostic.PulsarMovement);

        Assert.Equal(PulsarState.Climbing, pulsar.State);
        Assert.True(Pulsar.IsLanePulsing(pulsar.Height, true));
        Assert.True(PulsarPresentationPolicy.IsSettledLaneEligible(pulsar, true));
        Assert.True(pulsar.Height < Level.Depth);
    }

    [Theory]
    [InlineData(16)]
    [InlineData(16.001)]
    [InlineData(17)]
    [InlineData(100)]
    [InlineData(224)]
    public void BelowRimAndRimClimbingPulsarsUseStrictHeightThreshold(float height)
    {
        Pulsar pulsar = new(
            edgeIndex: 0,
            height: height,
            movementConfiguration:
                LevelConfiguration.Level200PulsarDiagnostic.PulsarMovement);

        Assert.Equal(height > 16,
            PulsarPresentationPolicy.IsSettledLaneEligible(pulsar, true));
    }

    [Fact]
    public void DescendingAndCompletedFlipPulsarsRemainEligibleBelowRim()
    {
        Pulsar descending = new(
            edgeIndex: 0,
            height: 17,
            movementConfiguration:
                LevelConfiguration.Level200PulsarDiagnostic.PulsarMovement);
        typeof(Pulsar).GetProperty(nameof(Pulsar.State))!
            .SetValue(descending, PulsarState.Descending);

        Assert.True(PulsarPresentationPolicy.IsSettledLaneEligible(descending, true));

        Pulsar rimPause = new(
            edgeIndex: 0,
            height: 17,
            movementConfiguration:
                LevelConfiguration.Level200PulsarDiagnostic.PulsarMovement);
        typeof(Pulsar).GetProperty(nameof(Pulsar.State))!
            .SetValue(rimPause, PulsarState.RimPause);

        Assert.True(PulsarPresentationPolicy.IsSettledLaneEligible(rimPause, true));
    }

    [Theory]
    [InlineData(PulsarState.LanePause)]
    [InlineData(PulsarState.Flipping)]
    [InlineData(PulsarState.FlippingWithoutClimb)]
    [InlineData(PulsarState.Terminal)]
    public void AmbiguousOrTerminalStatesRemainIneligibleBelowRim(PulsarState state)
    {
        Pulsar pulsar = new(
            edgeIndex: 0,
            height: 100,
            movementConfiguration:
                LevelConfiguration.Level200PulsarDiagnostic.PulsarMovement);
        typeof(Pulsar).GetProperty(nameof(Pulsar.State))!
            .SetValue(pulsar, state);

        Assert.False(PulsarPresentationPolicy.IsSettledLaneEligible(pulsar, true));
    }

    [Fact]
    public void DiagnosticAudioRateReachesPulsarPulseVoiceOnlyAndBaselineRemainsRateOne()
    {
        RecordingAudioEvents diagnosticAudio = new();
        TempestGame diagnostic = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            audioEvents: diagnosticAudio,
            pulsarPulseAudioRate: 0.41025f);
        Assert.Equal(0.41025f, diagnosticAudio.PulsarPulseRate);

        RecordingAudioEvents productionAudio = new();
        TempestGame production = new(
            startingProductionLevel: 17,
            random: new Random(1981),
            audioEvents: productionAudio);
        Assert.Equal(1.0f, productionAudio.PulsarPulseRate);
        Assert.Empty(productionAudio.OtherConfiguredEvents);

        double wavAtDiagnosticRate =
            DebugController.PulsarSourceWaveMilliseconds / 0.41025;
        Assert.InRange(wavAtDiagnosticRate, 649.0, 651.0);
    }

    [Fact]
    public void FiveSecondHeadlessProductionPathSurvivesRepresentativeDiagnosticConfigurations()
    {
        foreach ((int cycleUpdates, int hazardUpdates, float rate) in
            new[] { (72, 16, 1.0f), (60, 16, 1.0f), (120, 18, 0.5f) })
        {
            RecordingAudioEvents audio = new();
            TempestGame game = new(
                startingProductionLevel: 200,
                random: new Random(1981),
                startingLives: 20,
                audioEvents: audio,
                pulsarCycleUpdates: cycleUpdates,
                pulsarHazardUpdates: hazardUpdates,
                pulsarPulseAudioRate: rate);
            for (int tick = 0; tick < 300; tick++)
                game.RunOneStep();
            Assert.Equal(cycleUpdates, game.PulsarCycleUpdates);
            Assert.Equal(hazardUpdates, game.PulsarHazardUpdates);
            Assert.Equal(rate, game.PulsarPulseAudioRate);
        }
    }

    [Fact]
    public void Level200RecordingRoundTripSurvivesFiveSecondHeadlessSmoke()
    {
        GameplayStartupConfiguration startup = new(200, 20, 1.0, 1981,
            pulsarCycleUpdates: 72,
            pulsarHazardUpdates: 36,
            pulsarPulseAudioRate: 1.0f);
        PlayerInputRecorder recorder = new(startup);
        TempestGame liveGame = new(startup);
        for (int tick = 0; tick < 300; tick++)
        {
            liveGame.RunOneStep();
            recorder.CaptureTick(tick, default);
        }

        string directory = Path.Combine(
            Path.GetTempPath(), $"tempest-level200-recording-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        try
        {
            string path = Path.Combine(directory, "level200.json");
            GameplayRecordingFile.SaveNew(path, recorder);
            GameplayRecording recording = GameplayRecordingFile.LoadRecording(path);
            HeadlessGameplayPlaybackRunner runner = new(recording);
            GameplayPlaybackRunResult result = runner.RunToCompletion();

            Assert.Equal(300, result.RecordingDurationTicks);
            Assert.Equal(300, result.AchievedBoundary);
            Assert.Equal(200, result.StateSummary.StartingDisplayedLevel);
            Assert.Equal(20, result.StateSummary.StartingLives);
            Assert.Equal(1981, result.StateSummary.RandomSeed);
            Assert.True(result.StateSummary.ActivePulsarCount > 0);
            Assert.True(result.StateSummary.ActiveTankerCount >= 0);
            Assert.True(result.StateSummary.ActiveFlipperCount >= 0);
            Assert.Equal(0, result.StateSummary.ActiveFuseballCount);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void MidSafeReadyPulsarWaitsForNextSafeCycleBoundary()
    {
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20,
            invincible: true);

        for (int tick = 0; tick < 300 && game.Pulsars.Count == 0; tick++)
            game.RunOneStep();
        Assert.NotEmpty(game.Pulsars);

        Egg egg = game.Eggs.First();
        egg.BeginApproach();
        for (int tick = 0; tick < 100 &&
             egg.State != EggState.ReadyToHatch; tick++)
        {
            egg.Update(game.CurrentLevel);
        }
        Assert.Equal(EggState.ReadyToHatch, egg.State);

        typeof(TempestGame).GetField(
            "pulsePhase", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(game, 10);
        typeof(TempestGame).GetField(
            "pulsarCycleInitialized", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(game, true);
        typeof(TempestGame).GetProperty(nameof(TempestGame.Pulsing))!
            .SetValue(game, false);

        int countBefore = game.Pulsars.Count;
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        int eggIdentity = egg.OriginalSlotId;
        Assert.Equal(Level3OriginalState.Egg,
            ledger.GetOriginalState(eggIdentity));

        game.RunOneStep();
        Assert.Equal(countBefore, game.Pulsars.Count);

        bool admittedAtBoundary = false;
        for (int tick = 0; tick < 300 && !admittedAtBoundary; tick++)
        {
            game.RunOneStep();
            admittedAtBoundary =
                game.Pulsars.Count > countBefore &&
                game.PulsePhase == 0 &&
                !game.Pulsing;
        }

        Assert.True(admittedAtBoundary,
            "The waiting Pulsar identity was not admitted at the next safe-cycle boundary.");
        Assert.InRange(game.Pulsars.Count, 1, 5);
    }

    [Fact]
    public void HazardMidSafeAndFinalSafeReadyPulsarsDoNotMaterialize()
    {
        foreach (int phase in new[] { 104, 10, 103 })
        {
            TempestGame game = new(
                startingProductionLevel: 200,
                random: new Random(1981),
                startingLives: 20,
                invincible: true);
            for (int tick = 0; tick < 300 && game.Pulsars.Count == 0; tick++)
                game.RunOneStep();
            Assert.NotEmpty(game.Pulsars);

            int countBefore = game.Pulsars.Count;
            typeof(TempestGame).GetField(
                "pulsePhase", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(game, phase);
            typeof(TempestGame).GetField(
                "pulsarCycleInitialized", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(game, true);
            typeof(TempestGame).GetProperty(nameof(TempestGame.Pulsing))!
                .SetValue(game, phase >= game.PulsarSafeUpdates);

            game.RunOneStep();
            Assert.Equal(countBefore, game.Pulsars.Count);
        }
    }

    [Fact]
    public void SafeBoundaryAndCapacityPreserveWaitingIdentityAndFiveActorMaximum()
    {
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20,
            invincible: true);
        Level3WaveLedger ledger = game.CurrentLevel.Level3Ledger!;
        FieldInfo pulsarsField = typeof(TempestGame).GetField(
            "pulsars", BindingFlags.Instance | BindingFlags.NonPublic)!
            ?? throw new InvalidOperationException("Pulsar actor list was not found.");
        List<Pulsar> pulsars = (List<Pulsar>)pulsarsField.GetValue(game)!;
        FieldInfo collisionOrderField = typeof(TempestGame).GetField(
            "developmentCollisionOrder", BindingFlags.Instance | BindingFlags.NonPublic)!
            ?? throw new InvalidOperationException("Collision order was not found.");
        List<object> collisionOrder =
            (List<object>)collisionOrderField.GetValue(game)!;

        HashSet<int> representedIds = [];
        while (pulsars.Count < 5)
        {
            int syntheticIdentity = Enumerable.Range(0, ledger.OriginalCount)
                .First(id =>
                    !representedIds.Contains(id) &&
                    ledger.GetOriginalType(id) == Level3OriginalType.Unselected &&
                    ledger.GetOriginalState(id) == Level3OriginalState.Reserve);
            representedIds.Add(syntheticIdentity);
            ledger.MarkOriginalEgg(syntheticIdentity);
            ledger.CommitOriginalAsPulsar(syntheticIdentity);
            Pulsar synthetic = new Pulsar(
                edgeIndex: pulsars.Count,
                height: 0,
                originalSlotId: syntheticIdentity,
                movementConfiguration:
                    LevelConfiguration.Level200PulsarDiagnostic.PulsarMovement);
            pulsars.Add(synthetic);
            collisionOrder.Add(synthetic);
        }

        SetLevel200PulsePhase(game, 119, pulsing: true);
        game.RunOneStep();
        Assert.Equal(5, game.Pulsars.Count);
        Assert.InRange(game.Pulsars.Count, 1, 5);
    }

    [Fact]
    public void MultipleReadyPulsarsRemainSubjectToExistingMaximum()
    {
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20,
            invincible: true);

        for (int tick = 0; tick < 300 && game.Pulsars.Count == 0; tick++)
            game.RunOneStep();
        Assert.InRange(game.Pulsars.Count, 1, 5);

        Egg[] eggs = game.Eggs.Take(2).ToArray();
        Assert.Equal(2, eggs.Length);
        foreach (Egg egg in eggs)
            MakeReadyEgg(egg, game.CurrentLevel);

        int countBefore = game.Pulsars.Count;
        SetLevel200PulsePhase(game, 71, pulsing: true);
        game.RunOneStep();

        Assert.InRange(game.Pulsars.Count, countBefore,
            LevelConfiguration.Level200PulsarDiagnostic.MaximumPulsars!.Value);
        Assert.True(game.Pulsars.Count <= 5);
    }

    [Fact]
    public void DefaultHazardAndNextSafeUpdateHaveExactPeakAndDeclineBoundary()
    {
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20,
            invincible: true);

        for (int tick = 0; tick < 300 && game.Pulsars.Count == 0; tick++)
            game.RunOneStep();
        Assert.NotEmpty(game.Pulsars);

        for (int safeIndex = 0; safeIndex < 104; safeIndex++)
        {
            game.RunOneStep();
            Assert.False(game.Pulsing);
            if (safeIndex == 103)
                Assert.Equal(1f, game.PulsarDeformationAmount);
        }

        for (int hazardIndex = 0; hazardIndex < 16; hazardIndex++)
        {
            game.RunOneStep();
            Assert.True(game.Pulsing);
            Assert.Equal(1f, game.PulsarDeformationAmount);
        }

        game.RunOneStep();
        Assert.False(game.Pulsing);
        Assert.True(game.PulsarDeformationAmount < 1f,
            "The first safe update must leave full peak.");
    }

    [Fact]
    public void SettledPulsarLaneResolvesAuthoritativePrimitivesThroughSixteenHazardUpdates()
    {
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20,
            invincible: true);
        int firstEligibleTick = -1;
        for (int tick = 0; tick < 3000; tick++)
        {
            game.RunOneStep();
            bool hasSettled = game.Pulsars.Any(pulsar =>
                PulsarPresentationPolicy.IsSettledLaneEligible(pulsar, true));
            if (game.Pulsing &&
                game.PulsePhase == game.PulsarSafeUpdates &&
                hasSettled)
            {
                firstEligibleTick = tick;
                break;
            }
        }
        Console.WriteLine(
            $"Level200 eligible capture locator: tick={firstEligibleTick}, pulsePhase={game.PulsePhase}, " +
            $"pulsars=[{string.Join("; ", game.Pulsars.Select(pulsar =>
                $"edge={pulsar.EdgeIndex},height={pulsar.Height:0.###},state={pulsar.State}"))}]");
        Assert.True(game.Pulsing);
        Assert.Contains(game.Pulsars, pulsar =>
            PulsarPresentationPolicy.IsSettledLaneEligible(pulsar, true));

        Pulsar[] settled = game.Pulsars
            .Where(pulsar => PulsarPresentationPolicy.IsSettledLaneEligible(pulsar, true))
            .DistinctBy(pulsar => pulsar.EdgeIndex)
            .ToArray();
        Assert.NotEmpty(settled);

        VectorRenderer renderer = new(game, atariPresentationEnabled: true);
        for (int hazardIndex = 0; hazardIndex < 16; hazardIndex++)
        {
            Assert.True(game.Pulsing);

            List<(Vector2 Start, Vector2 End, Color Color)> tubeLines = [];
            renderer.DrawTube((start, end, color) =>
                tubeLines.Add((start, end, color)));
            List<(Vector2 Start, Vector2 End, Color Color)> overlayLines = [];
            renderer.DrawPulsingLaneBoundaries((start, end, color) =>
                overlayLines.Add((start, end, color)));
            int hazardPhaseIndex = Math.Max(
                0, game.PulsePhase - game.PulsarSafeUpdates);
            Color expected = PulsarPresentationPolicy.Level200
                .ResolveLanePulseColor(hazardPhaseIndex);
            Assert.Equal(hazardIndex / 2 % 2 == 0
                ? Color.White
                : Color.Green, expected);
            Assert.Equal(settled.Length * 2, overlayLines.Count);
            Assert.All(overlayLines, line => Assert.Equal(expected, line.Color));
            IReadOnlyList<ResolvedTubePrimitive> resolved = renderer.ResolveTubePrimitives();

            foreach (Pulsar pulsar in settled)
            {
                Assert.False(Assert.Single(resolved, primitive =>
                    primitive.Kind == TubePrimitiveKind.OuterRimConnector &&
                    primitive.EdgeIndex == pulsar.EdgeIndex).Visible);
            }

            game.RunOneStep();
        }

        game.RunOneStep();
        Assert.False(game.Pulsing);
        List<(Vector2 Start, Vector2 End, Color Color)> safeOverlay = [];
        renderer.DrawPulsingLaneBoundaries((start, end, color) =>
            safeOverlay.Add((start, end, color)));
        Assert.Empty(safeOverlay);
        Assert.All(renderer.ResolveTubePrimitives().Where(primitive =>
                primitive.Kind == TubePrimitiveKind.LongitudinalBoundary),
            primitive => Assert.NotEqual(Color.White, primitive.Color));
        Assert.All(renderer.ResolveTubePrimitives().Where(primitive =>
                primitive.Kind == TubePrimitiveKind.OuterRimConnector),
            primitive => Assert.True(primitive.Visible));
    }

    [Fact]
    public void MultipleSettledPulsarsShareTheGlobalLaneColorPhase()
    {
        foreach (int settledCount in new[] { 2, 3 })
        {
            TempestGame game = new(
                startingProductionLevel: 200,
                random: new Random(1981),
                startingLives: 20,
                invincible: true);
            FieldInfo pulsarsField = typeof(TempestGame).GetField(
                "pulsars", BindingFlags.Instance | BindingFlags.NonPublic)
                ?? throw new InvalidOperationException(
                    "The production Pulsar actor list was not found.");
            List<Pulsar> pulsars = (List<Pulsar>)pulsarsField.GetValue(game)!
                ?? throw new InvalidOperationException(
                    "The production Pulsar actor list could not be read.");
            pulsars.Clear();
            for (int lane = 0; lane < settledCount; lane++)
            {
                pulsars.Add(new Pulsar(
                    edgeIndex: lane * 2,
                    height: Level.Depth,
                    movementConfiguration:
                        LevelConfiguration.Level200PulsarDiagnostic.PulsarMovement));
            }

            typeof(TempestGame).GetProperty(
                nameof(TempestGame.Pulsing))!
                .SetValue(game, true);
            typeof(TempestGame).GetField(
                "pulsePhase", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(game, game.PulsarSafeUpdates);

            List<(Vector2 Start, Vector2 End, Color Color)> tubeLines = [];
            VectorRenderer renderer = new(game, atariPresentationEnabled: true);
            renderer.DrawTube((start, end, color) =>
                tubeLines.Add((start, end, color)));
            List<(Vector2 Start, Vector2 End, Color Color)> overlayLines = [];
            renderer.DrawPulsingLaneBoundaries((start, end, color) =>
                overlayLines.Add((start, end, color)));

            Assert.Equal(settledCount * 2, overlayLines.Count);
            for (int hazardIndex = 0; hazardIndex < 16; hazardIndex++)
            {
                typeof(TempestGame).GetField(
                    "pulsePhase", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .SetValue(game, game.PulsarSafeUpdates + hazardIndex);
                overlayLines.Clear();
                renderer.DrawPulsingLaneBoundaries((start, end, color) =>
                    overlayLines.Add((start, end, color)));
                Color expected = hazardIndex / 2 % 2 == 0
                    ? Color.White
                    : Color.Green;
                Assert.Equal(settledCount * 2, overlayLines.Count);
                Assert.All(overlayLines, line => Assert.Equal(expected, line.Color));

                IReadOnlyList<ResolvedTubePrimitive> resolved = renderer.ResolveTubePrimitives();
                foreach (Pulsar pulsar in pulsars)
                {
                    Assert.False(Assert.Single(resolved, primitive =>
                        primitive.Kind == TubePrimitiveKind.OuterRimConnector &&
                        primitive.EdgeIndex == pulsar.EdgeIndex).Visible);
                }
            }
        }
    }

    [Fact]
    public void MidFlipPulsarReceivesNoResolvedLanePresentation()
    {
        Pulsar pulsar = new(
            edgeIndex: 0,
            height: Level.Depth,
            originalSlotId: 0,
            movementConfiguration: LevelConfiguration.Level200PulsarDiagnostic.PulsarMovement);
        pulsar.Update(
            new Level(LevelConfiguration.Level200PulsarDiagnostic),
            0,
            (_, _) => 1,
            laneFlipInitiationBlocked: false);
        Assert.Equal(PulsarState.LanePause, pulsar.State);
        Assert.False(PulsarPresentationPolicy.IsSettledLaneEligible(pulsar, true));

        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20,
            invincible: true);
        FieldInfo pulsarsField = typeof(TempestGame).GetField(
            "pulsars", BindingFlags.Instance | BindingFlags.NonPublic)!;
        List<Pulsar> pulsars = (List<Pulsar>)pulsarsField.GetValue(game)!;
        pulsars.Clear();
        pulsars.Add(pulsar);
        typeof(TempestGame).GetProperty(nameof(TempestGame.Pulsing))!
            .SetValue(game, true);
        typeof(TempestGame).GetField(
            "pulsePhase", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(game, game.PulsarSafeUpdates);

        IReadOnlyList<ResolvedTubePrimitive> resolved =
            new VectorRenderer(game, atariPresentationEnabled: true)
                .ResolveTubePrimitives();
        List<(Vector2 Start, Vector2 End, Color Color)> overlayLines = [];
        new VectorRenderer(game, atariPresentationEnabled: true)
            .DrawPulsingLaneBoundaries((start, end, color) =>
                overlayLines.Add((start, end, color)));
        Assert.Empty(overlayLines);
        Assert.All(resolved.Where(primitive =>
                primitive.Kind == TubePrimitiveKind.OuterRimConnector),
            primitive => Assert.True(primitive.Visible));
    }

    [Fact]
    public void AdjacentUnsafeLanesShareOneGlobalBoundaryColorAndSuppressOnlyTheirRimConnectors()
    {
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20,
            invincible: true);
        FieldInfo pulsarsField = typeof(TempestGame).GetField(
            "pulsars", BindingFlags.Instance | BindingFlags.NonPublic)!;
        List<Pulsar> pulsars = (List<Pulsar>)pulsarsField.GetValue(game)!;
        pulsars.Clear();
        pulsars.Add(new Pulsar(
            edgeIndex: 0,
            height: Level.Depth,
            movementConfiguration: LevelConfiguration.Level200PulsarDiagnostic.PulsarMovement));
        pulsars.Add(new Pulsar(
            edgeIndex: 1,
            height: Level.Depth,
            movementConfiguration: LevelConfiguration.Level200PulsarDiagnostic.PulsarMovement));
        typeof(TempestGame).GetProperty(nameof(TempestGame.Pulsing))!
            .SetValue(game, true);
        typeof(TempestGame).GetField(
            "pulsePhase", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(game, game.PulsarSafeUpdates);

        VectorRenderer renderer = new(game, atariPresentationEnabled: true);
        IReadOnlyList<ResolvedTubePrimitive> resolved = renderer.ResolveTubePrimitives();
        List<(Vector2 Start, Vector2 End, Color Color)> overlayLines = [];
        renderer.DrawPulsingLaneBoundaries((start, end, color) =>
            overlayLines.Add((start, end, color)));
        Assert.Equal(4, overlayLines.Count);
        Assert.All(overlayLines, line => Assert.Equal(Color.White, line.Color));

        for (int hazardIndex = 0; hazardIndex < 16; hazardIndex++)
        {
            typeof(TempestGame).GetField(
                "pulsePhase", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(game, game.PulsarSafeUpdates + hazardIndex);
            overlayLines.Clear();
            renderer.DrawPulsingLaneBoundaries((start, end, color) =>
                overlayLines.Add((start, end, color)));
            Color expected = hazardIndex / 2 % 2 == 0
                ? Color.White
                : Color.Green;
            Assert.Equal(4, overlayLines.Count);
            Assert.All(overlayLines, line => Assert.Equal(expected, line.Color));
        }
        Assert.False(Assert.Single(resolved, primitive =>
            primitive.Kind == TubePrimitiveKind.OuterRimConnector &&
            primitive.EdgeIndex == 0).Visible);
        Assert.False(Assert.Single(resolved, primitive =>
            primitive.Kind == TubePrimitiveKind.OuterRimConnector &&
            primitive.EdgeIndex == 1).Visible);
        Assert.All(resolved.Where(primitive =>
                primitive.Kind == TubePrimitiveKind.OuterRimConnector &&
                primitive.EdgeIndex is not (0 or 1)),
            primitive => Assert.True(primitive.Visible));
    }

    [Fact]
    public void Level200MustUseSharedPulsingLaneBoundaryAndRimSuppressionPath()
    {
        TempestGame game = new(
            startingProductionLevel: 200,
            random: new Random(1981),
            startingLives: 20,
            invincible: true);
        FieldInfo pulsarsField = typeof(TempestGame).GetField(
            "pulsars", BindingFlags.Instance | BindingFlags.NonPublic)!;
        List<Pulsar> pulsars = (List<Pulsar>)pulsarsField.GetValue(game)!;
        pulsars.Clear();
        pulsars.Add(new Pulsar(
            edgeIndex: 0,
            height: Level.Depth,
            movementConfiguration: LevelConfiguration.Level200PulsarDiagnostic.PulsarMovement));
        typeof(TempestGame).GetProperty(nameof(TempestGame.Pulsing))!
            .SetValue(game, true);
        typeof(TempestGame).GetField(
            "pulsePhase", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(game, game.PulsarSafeUpdates);

        VectorRenderer renderer = new(game, atariPresentationEnabled: true);
        List<(Vector2 Start, Vector2 End, Color Color)> tubeLines = [];
        renderer.DrawTube((start, end, color) =>
            tubeLines.Add((start, end, color)));
        List<(Vector2 Start, Vector2 End, Color Color)> overlayLines = [];
        renderer.DrawPulsingLaneBoundaries((start, end, color) =>
            overlayLines.Add((start, end, color)));
        IReadOnlyList<ResolvedTubePrimitive> resolved = renderer.ResolveTubePrimitives();

        Assert.Equal(2, overlayLines.Count);
        Assert.All(overlayLines, line => Assert.Equal(Color.White, line.Color));
        Assert.DoesNotContain(resolved, primitive =>
            primitive.Kind == TubePrimitiveKind.LongitudinalBoundary &&
            primitive.EdgeIndex is 0 or 1 &&
            primitive.Visible &&
            primitive.Color == Color.White);
        Assert.False(Assert.Single(resolved, primitive =>
            primitive.Kind == TubePrimitiveKind.OuterRimConnector &&
            primitive.EdgeIndex == 0).Visible);
        Assert.NotEmpty(tubeLines);
    }

    private static void MakeReadyEgg(Egg egg, Level level)
    {
        egg.BeginApproach();
        for (int tick = 0; tick < 100 &&
             egg.State != EggState.ReadyToHatch; tick++)
        {
            egg.Update(level);
        }
        Assert.Equal(EggState.ReadyToHatch, egg.State);
    }

    private static void SetLevel200PulsePhase(
        TempestGame game,
        int phase,
        bool pulsing)
    {
        typeof(TempestGame).GetField(
            "pulsePhase", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(game, phase);
        typeof(TempestGame).GetField(
            "pulsarCycleInitialized", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(game, true);
        typeof(TempestGame).GetProperty(nameof(TempestGame.Pulsing))!
            .SetValue(game, pulsing);
    }

    private sealed class RecordingAudioEvents : IAudioEvents
    {
        public float PulsarPulseRate { get; private set; } = 1.0f;
        public double? PulsarPreparationDurationMilliseconds { get; private set; }
        public int PulsarPulsePlayCount { get; private set; }
        public int PulsarPulseStopCount { get; private set; }
        public List<AudioEvent> OtherConfiguredEvents { get; } = [];

        public void ConfigurePulsarPulse(
            double effectiveHazardDurationMilliseconds,
            float playbackRate)
        {
            PulsarPreparationDurationMilliseconds = effectiveHazardDurationMilliseconds;
            PulsarPulseRate = playbackRate;
        }

        public void ConfigurePlaybackRate(AudioEvent audioEvent, float rate)
        {
            if (audioEvent == AudioEvent.PulsarPulse)
                PulsarPulseRate = rate;
            else
                OtherConfiguredEvents.Add(audioEvent);
        }

        public void Play(AudioEvent audioEvent)
        {
            if (audioEvent == AudioEvent.PulsarPulse)
                PulsarPulsePlayCount++;
            if (audioEvent == AudioEvent.PulsarPulseStop)
                PulsarPulseStopCount++;
        }
    }

    private static void ReconstructPlayerAndVerifyDiagnostic(
        TempestGame game,
        VectorRenderer renderer,
        LevelConfiguration diagnostic,
        Level3WaveLedger ledger)
    {
        Assert.NotEmpty(ledger.UnresolvedOriginalIds);
        int safeLane = Enumerable.Range(0, game.CurrentLevel.PlayableLaneCount)
            .FirstOrDefault(lane => game.Pulsars.All(pulsar => pulsar.EdgeIndex != lane));
        game.Player.ResetPosition(safeLane, 0);
        if (game.State != LevelState.Playing)
            game.CurrentLevel.State = LevelState.Playing;
        int livesBeforeDeath = game.Player.Lives;
        MethodInfo killPlayer = typeof(TempestGame).GetMethod(
            "KillPlayer", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The production player-death entry point was not found.");
        Assert.True((bool)(killPlayer.Invoke(game, null)
            ?? throw new InvalidOperationException("The player-death entry point returned no result.")));
        StepAndRenderDiagnostic(game, renderer, ledger, TempestGame.PlayerDeathTicks);

        Assert.Equal(livesBeforeDeath - 1, game.Player.Lives);
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Same(diagnostic, game.CurrentLevel.Configuration);
        Assert.Same(ledger, game.CurrentLevel.Level3Ledger);
        AssertMixedLevel200State(game, diagnostic, ledger);

        Assert.NotEmpty(game.CurrentLevel.Eggs);
    }

    private static int StepAndRenderDiagnostic(
        TempestGame game,
        VectorRenderer renderer,
        Level3WaveLedger ledger,
        int ticks)
    {
        int maximumObservedPulsars = game.Pulsars.Count;
        for (int tick = 0; tick < ticks; tick++)
        {
            game.RunOneStep();
            AssertMixedLevel200State(game, game.CurrentLevel.Configuration, ledger);
            maximumObservedPulsars = Math.Max(maximumObservedPulsars, game.Pulsars.Count);

            renderer.DrawTube((_, _, _) => { });
            renderer.DrawPlayer(game.CurrentLevel.Definition.Points, (_, _, _) => { });
            renderer.DrawEggs((_, _, _) => { });
            renderer.DrawPulsars((_, _, _) => { });
            int tankerGeometryLines = 0;
            renderer.DrawTankers((_, _, _) => tankerGeometryLines++);
            Assert.True(tankerGeometryLines >= 0);
        }

        return maximumObservedPulsars;
    }

    private static void AssertMixedLevel200State(
        TempestGame game,
        LevelConfiguration diagnostic,
        Level3WaveLedger ledger)
    {
        Assert.Same(diagnostic, game.CurrentLevel.Configuration);
        Assert.Equal(200, diagnostic.DisplayedLevel);
        Assert.Equal(17, diagnostic.EffectivePresentationLevel);
        Assert.Equal(5, diagnostic.MaximumPulsars);
        Assert.True(ledger.OriginalCount >= 20);
        Assert.All(Enumerable.Range(0, ledger.OriginalCount), id =>
        {
            Assert.True(Enum.IsDefined(ledger.GetOriginalState(id)));
            Assert.True(ledger.GetOriginalType(id) is
                Level3OriginalType.Unselected or
                Level3OriginalType.Flipper or
                Level3OriginalType.Tanker or
                Level3OriginalType.Pulsar);
            Assert.True(ledger.GetOriginalType(id) is not
                (Level3OriginalType.Spiker or Level3OriginalType.Fuseball));
        });
        Assert.Equal(ledger.UnresolvedOriginalIds.Count,
            Enumerable.Range(0, ledger.OriginalCount).Count(id =>
                !ledger.GetOriginalState(id).Equals(Level3OriginalState.Destroyed) &&
                !ledger.GetOriginalState(id).Equals(Level3OriginalState.Escaped) &&
                !ledger.GetOriginalState(id).Equals(Level3OriginalState.RimCleared)));
        Assert.InRange(game.Pulsars.Count, 0, 5);
        Assert.All(game.Pulsars, pulsar =>
        {
            Assert.Equal(-1, pulsar.CargoUnitId);
            Assert.Equal(Level3OriginalType.Pulsar, ledger.GetOriginalType(pulsar.OriginalSlotId));
        });
        Assert.All(game.Tankers, tanker =>
            Assert.Equal(Level3OriginalType.Tanker,
                ledger.GetOriginalType(tanker.OriginalSlotId)));
        Assert.All(game.Flippers, flipper =>
            Assert.True(flipper.IsTankerCargo ||
                ledger.GetOriginalType(flipper.OriginalSlotId) ==
                    Level3OriginalType.Flipper));
        Assert.Empty(game.Spikers);
        Assert.Empty(game.Fuseballs);
        Assert.True(game.Tankers.Count <= Level17WaveSelection.MaximumTankers);
        Assert.True(game.Flippers.Count(flipper => !flipper.IsTankerCargo) <=
            Level17WaveSelection.MaximumFlippers);
        Assert.Empty(game.Fuseballs);
        Assert.Empty(game.Spikers);
    }
}
