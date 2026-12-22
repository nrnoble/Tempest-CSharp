using System.Reflection;
using Raylib_cs;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class PulsarBehaviorProductionTests
{
    [Theory]
    [InlineData(17)]
    [InlineData(32)]
    [InlineData(33)]
    [InlineData(64)]
    [InlineData(65)]
    [InlineData(81)]
    [InlineData(99)]
    [InlineData(200)]
    public void DiagnosticOverridesResolveWithoutChangingWaveIdentity(int displayedLevel)
    {
        TempestGame baseline = new(
            startingProductionLevel: displayedLevel,
            random: new Random(1981),
            startingLives: 20);
        TempestGame cycleOnly = new(
            startingProductionLevel: displayedLevel,
            random: new Random(1981),
            startingLives: 20,
            pulsarCycleUpdates: 90);
        TempestGame hazardOnly = new(
            startingProductionLevel: displayedLevel,
            random: new Random(1981),
            startingLives: 20,
            pulsarHazardUpdates: 18);
        TempestGame audioOnly = new(
            startingProductionLevel: displayedLevel,
            random: new Random(1981),
            startingLives: 20,
            pulsarPulseAudioRate: 1.2f);

        int baselineCycle = baseline.PulsarCycleUpdates;
        int baselineHazard = baseline.PulsarHazardUpdates;
        Assert.Equal(90, cycleOnly.PulsarCycleUpdates);
        Assert.Equal(baselineHazard, cycleOnly.PulsarHazardUpdates);
        Assert.Equal(baselineCycle, hazardOnly.PulsarCycleUpdates);
        Assert.Equal(18, hazardOnly.PulsarHazardUpdates);
        Assert.Equal(baselineCycle, audioOnly.PulsarCycleUpdates);
        Assert.Equal(baselineHazard, audioOnly.PulsarHazardUpdates);
        Assert.Equal(1.2f, audioOnly.PulsarPulseAudioRate);
        Assert.Equal(baseline.CurrentLevel.Configuration.MaximumPulsars,
            cycleOnly.CurrentLevel.Configuration.MaximumPulsars);
        Assert.Equal(baseline.CurrentLevel.Configuration.MaximumPulsars,
            hazardOnly.CurrentLevel.Configuration.MaximumPulsars);
    }

    [Fact]
    public void SharedPulsarPolicyAndAudioAreScopedToProductionLevels17Through32()
    {
        PulsarBehaviorConfiguration expected =
            PulsarBehaviorConfiguration.ProductionLevels17To32;

        foreach (int displayedLevel in Enumerable.Range(17, 16))
        {
            RecordingAudioEvents audio = new();
            TempestGame game = new(
                startingProductionLevel: displayedLevel,
                random: new Random(1981),
                audioEvents: audio);
            LevelConfiguration configuration = game.CurrentLevel.Configuration;

            Assert.Equal(displayedLevel, configuration.DisplayedLevel);
            Assert.Equal<PulsarBehaviorConfiguration?>(expected, configuration.PulsarBehavior);
            Assert.Equal(expected.CycleUpdates, game.PulsarCycleUpdates);
            Assert.Equal(expected.HazardUpdates, game.PulsarHazardUpdates);
            Assert.Equal(104, game.PulsarSafeUpdates);
            Assert.Equal<double?>(16 * 1000.0 / 60,
                audio.PulsarPreparationDurationMilliseconds);
            Assert.Equal(1.0f, audio.PulsarPulseRate);
        }

        foreach (int displayedLevel in new[] { 16, 33 })
        {
            RecordingAudioEvents audio = new();
            TempestGame game = new(
                startingProductionLevel: displayedLevel,
                random: new Random(1981),
                audioEvents: audio);

            Assert.Null(game.CurrentLevel.Configuration.PulsarBehavior);
            Assert.Null(audio.PulsarPreparationDurationMilliseconds);
            Assert.Empty(audio.PlayedEvents);
        }

        Assert.Equal(expected, LevelConfiguration.Level200PulsarDiagnostic.PulsarBehavior);
    }

    [Fact]
    public void PulsarPromotionPreservesEachLevelWaveConfiguration()
    {
        ProductionWaveSnapshot[] expected =
        [
            new(17, 20, 7, [0, 3, 1, 1, 0, 0, 2, 5, 0, 0], null, 0x01, null,
                0x07, 0xAF, 0x28, null, true, true, BelowRimFlipperProgram.Straight07),
            new(18, 21, 7, [0, 3, 1, 1, 0, 0, 2, 5, 0, 0], null, 0x01, null,
                0x0B, 0xAC, 0x14, null, true, true, BelowRimFlipperProgram.EightAdvanceTurn),
            new(19, 22, 7, [0, 3, 1, 1, 0, 0, 2, 3, 0, 0], null, 0x01, null,
                0x19, 0xA9, 0x14, null, true, true, BelowRimFlipperProgram.EightAdvanceTurn),
            new(20, 23, 7, [0, 4, 1, 1, 1, 2, 2, 2, 0, 0], 0xE0, 0x01, null,
                0x24, 0xA6, 0x14, null, true, false, BelowRimFlipperProgram.Straight07),
            new(21, 24, 7, [0, 4, 1, 1, 1, 2, 2, 3, 0, 0], 0xD8, 0x01, null,
                0x53, 0x94, 0x14, 0xA0, true, true, BelowRimFlipperProgram.Level5SpikeSensitive),
            new(22, 25, 7, [0, 4, 1, 2, 1, 2, 1, 3, 1, 1], 0xD4, 0x01, null,
                0x0B, 0x94, 0x14, 0xA0, true, true, BelowRimFlipperProgram.EightAdvanceTurn),
            new(23, 26, 7, [0, 4, 1, 1, 1, 2, 2, 2, 1, 1], 0xD0, 0x01, null,
                0x24, 0x9D, 0x14, 0xA0, true, false, BelowRimFlipperProgram.Existing),
            new(24, 27, 7, [0, 5, 1, 1, 1, 2, 2, 2, 1, 1], 0xC8, 0x01, null,
                0x19, 0x9A, 0x28, 0xA0, true, false, BelowRimFlipperProgram.Level8ConstantFlip),
            new(25, 28, 7, [0, 4, 1, 1, 1, 2, 2, 2, 1, 1], 0xC0, 0x01, null,
                0x53, 0x97, 0x14, 0xA0, true, false, BelowRimFlipperProgram.Level9SpikeSensitive),
            new(26, 29, 7, [0, 5, 1, 1, 1, 1, 2, 2, 0, 0], 0xB8, 0x01, null,
                0x87, 0x9D, 0x28, 0xA0, true, false,
                BelowRimFlipperProgram.PlayerRelativeFlipAwayFourAdvance),
            new(27, 27, 7, [0, 5, 1, 1, 1, 2, 2, 2, 1, 1], 0xB0, 0x01, null,
                null, 0x9D, 0x28, 0xA0, true, false, BelowRimFlipperProgram.Level11Repeating24),
            new(28, 29, 7, [0, 5, 1, 2, 1, 1, 1, 3, 1, 1], 0xA8, 0x03, 0x01,
                0x19, 0x92, 0x14, 0xA0, true, false, BelowRimFlipperProgram.Level12ConstantFlip),
            new(29, 27, 7, [0, 5, 1, 1, 1, 2, 2, 2, 1, 1], 0xA0, 0x01, 0x01,
                null, 0x94, 0x14, 0xA0, true, false, BelowRimFlipperProgram.Level9SpikeSensitive),
            new(30, 29, 7, [0, 5, 1, 2, 1, 1, 1, 3, 1, 1], 0xA0, 0x02, 0x03,
                null, 0x9D, 0x14, 0xA0, true, false, BelowRimFlipperProgram.Existing),
            new(31, 31, 7, [0, 5, 1, 3, 1, 1, 1, 4, 1, 1], 0xA0, 0x02, 0x03,
                null, 0x60, 0x14, 0xA0, true, false, BelowRimFlipperProgram.Level11Repeating24),
            new(32, 27, 7, [0, 5, 1, 1, 1, 2, 2, 2, 1, 1], 0xA8, 0x01, 0x01,
                null, 0x8B, 0x28, 0xA0, true, false, BelowRimFlipperProgram.Level16Repeating24)
        ];

        foreach (ProductionWaveSnapshot baseline in expected)
        {
            LevelConfiguration configuration =
                LevelProgression.GetProductionLevel(baseline.DisplayedLevel)
                ?? throw new InvalidOperationException(
                    $"Production Level {baseline.DisplayedLevel} was not found.");
            ProductionWaveSnapshot actual =
                CaptureProductionWaveSnapshot(configuration);

            AssertProductionWaveSnapshot(baseline, actual);
            float? expectedSpikeHeight = baseline.StartingSpikeHeightRaw is int rawHeight
                ? (0xF0 - rawHeight) * Level.Depth / 224f
                : null;
            Assert.Equal(expectedSpikeHeight, configuration.StartingSpikeHeight);
            Assert.Equal(baseline.DisplayedLevel is 27 or 28,
                configuration.UsesLevel27RomWavePolicy);
        }
    }

    [Theory]
    [InlineData(17)]
    [InlineData(18)]
    [InlineData(19)]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    [InlineData(23)]
    [InlineData(24)]
    [InlineData(25)]
    [InlineData(26)]
    [InlineData(27)]
    [InlineData(28)]
    [InlineData(29)]
    [InlineData(30)]
    [InlineData(31)]
    [InlineData(32)]
    public void ConfiguredPulseClockUsesOneHundredTwentyUpdatesAndHoldsSixteenHazardUpdates(
        int displayedLevel)
    {
        RecordingAudioEvents audio = new();
        TempestGame game = new(
            startingProductionLevel: displayedLevel,
            random: new Random(1981),
            audioEvents: audio);
        List<Pulsar> pulsars = GetPrivateList<Pulsar>(game, "pulsars");
        pulsars.Add(new Pulsar(
            height: 100,
            movementConfiguration: game.CurrentLevel.Configuration.PulsarMovement));
        pulsars.Add(new Pulsar(
            edgeIndex: 1,
            height: 100,
            movementConfiguration: game.CurrentLevel.Configuration.PulsarMovement));
        SetField(game, "pulsarCycleInitialized", true);

        for (int update = 1; update <= 120; update++)
        {
            InvokePrivate(game, "AdvanceConfiguredPulsarPulseClock");

            int expectedPhase = update % 120;
            Assert.Equal(expectedPhase, game.PulsePhase);
            Assert.Equal(expectedPhase >= 104, game.Pulsing);
            if (expectedPhase >= 104)
                Assert.Equal(1, game.PulsarDeformationAmount);
            if (expectedPhase == 41)
                Assert.Equal(0, game.PulsarDeformationAmount);
        }

        Assert.Equal(1, audio.PlayedEvents.Count(
            audioEvent => audioEvent == AudioEvent.PulsarPulse));
        Assert.Equal(1, audio.PlayedEvents.Count(
            audioEvent => audioEvent == AudioEvent.PulsarPulseStop));
        Assert.Equal(0, game.PulsePhase);
        Assert.False(game.Pulsing);
    }

    [Fact]
    public void FirstPulsarStartsACompleteSafeIntervalBeforeItsFirstPulse()
    {
        RecordingAudioEvents audio = new();
        TempestGame game = new(
            startingProductionLevel: 18,
            random: new Random(1981),
            audioEvents: audio);
        Assert.True(game.PulsarSafeCycleStartsNow);
        GetPrivateList<Pulsar>(game, "pulsars").Add(new Pulsar(
            height: 100,
            movementConfiguration: game.CurrentLevel.Configuration.PulsarMovement));

        InvokePrivate(game, "AdvanceConfiguredPulsarPulseClock");
        Assert.Equal(0, game.PulsePhase);
        Assert.Empty(audio.PlayedEvents);
        for (int update = 1; update < game.PulsarSafeUpdates; update++)
        {
            InvokePrivate(game, "AdvanceConfiguredPulsarPulseClock");
            Assert.False(game.Pulsing);
            Assert.Empty(audio.PlayedEvents);
        }

        InvokePrivate(game, "AdvanceConfiguredPulsarPulseClock");
        Assert.Equal(game.PulsarSafeUpdates, game.PulsePhase);
        Assert.True(game.Pulsing);
        Assert.Equal(new[] { AudioEvent.PulsarPulseStop }, audio.PlayedEvents);
    }

    [Fact]
    public void ActiveGlobalPulsarAudioCancelsWhenLastPulsarOrLifeEnds()
    {
        RecordingAudioEvents absentAudio = new();
        TempestGame absentGame = new(
            startingProductionLevel: 18,
            random: new Random(1981),
            audioEvents: absentAudio,
            invincible: true);
        List<Pulsar> absentPulsars =
            GetPrivateList<Pulsar>(absentGame, "pulsars");
        absentPulsars.Add(new Pulsar(
            height: 100,
            movementConfiguration:
                absentGame.CurrentLevel.Configuration.PulsarMovement));
        SetField(absentGame, "pulsarCycleInitialized", true);
        for (int update = 0; update < absentGame.PulsarCycleUpdates; update++)
            InvokePrivate(absentGame, "AdvanceConfiguredPulsarPulseClock");
        Assert.Equal(1, absentAudio.PlayedEvents.Count(
            eventName => eventName == AudioEvent.PulsarPulse));

        absentPulsars.Clear();
        absentGame.RunOneStep();
        Assert.Contains(AudioEvent.PulsarPulse, absentAudio.StoppedEvents);

        RecordingAudioEvents deathAudio = new();
        TempestGame deathGame = new(
            startingProductionLevel: 18,
            random: new Random(1981),
            audioEvents: deathAudio);
        List<Pulsar> deathPulsars =
            GetPrivateList<Pulsar>(deathGame, "pulsars");
        deathPulsars.Add(new Pulsar(
            height: 100,
            movementConfiguration:
                deathGame.CurrentLevel.Configuration.PulsarMovement));
        SetField(deathGame, "pulsarCycleInitialized", true);
        for (int update = 0; update < deathGame.PulsarCycleUpdates; update++)
            InvokePrivate(deathGame, "AdvanceConfiguredPulsarPulseClock");
        Assert.True(deathPulsars.Count > 0);

        bool killed = (bool)InvokePrivate(deathGame, "KillPlayer")!;
        Assert.True(killed);
        Assert.Contains(AudioEvent.PulsarPulse, deathAudio.StoppedEvents);
    }

    [Fact]
    public void EveryPromotedLevelCompletesBoundedProductionPathSmokeWithItsOwnWaveLimits()
    {
        foreach (int displayedLevel in Enumerable.Range(17, 16))
        {
            TempestGame game = new(
                startingProductionLevel: displayedLevel,
                random: new Random(displayedLevel),
                startingLives: 100,
                invincible: true);
            Level level = game.CurrentLevel;
            Level3WaveLedger ledger = level.Level3Ledger
                ?? throw new InvalidOperationException("The production wave ledger was not initialized.");
            bool observedPulsar = game.Pulsars.Count > 0;

            Assert.Equal(level.Configuration.EnemySupply, ledger.OriginalCount);
            for (int tick = 0; tick < 1200 && game.State == LevelState.Playing; tick++)
            {
                int previousPulsarCount = game.Pulsars.Count;
                game.RunOneStep();
                observedPulsar |= game.Pulsars.Count > 0;

                Assert.InRange(game.Pulsars.Count, 0,
                    PulsarMaximumForLevel(displayedLevel));
                Assert.All(game.Pulsars, pulsar =>
                    Assert.Equal(level.Configuration.PulsarMovement,
                        pulsar.MovementConfiguration));
                if (game.Pulsars.Count > previousPulsarCount)
                {
                    Assert.Equal(0, game.PulsePhase);
                    Assert.False(game.Pulsing);
                }
            }

            Assert.True(observedPulsar,
                $"Level {displayedLevel} did not admit a Pulsar during the bounded smoke run.");
            Assert.Same(level, game.CurrentLevel);
            InvokePrivate(game, "ValidateLevel3WaveRepresentation");
        }
    }

    [Theory]
    [InlineData(17)]
    [InlineData(18)]
    [InlineData(24)]
    [InlineData(32)]
    public void OrdinaryPulsarAdmissionWaitsForSafeCycleStart(int displayedLevel)
    {
        MutableChoiceRandom random = new();
        TempestGame game = new(
            startingProductionLevel: displayedLevel,
            random: random);
        Level level = game.CurrentLevel;
        Level3WaveLedger ledger = level.Level3Ledger
            ?? throw new InvalidOperationException("The production wave ledger was not initialized.");
        List<Egg> eggs = GetPrivateList<Egg>(level, "eggs");
        List<Pulsar> pulsars = GetPrivateList<Pulsar>(game, "pulsars");
        List<object> collisionOrder = GetPrivateList<object>(game, "developmentCollisionOrder");

        Egg activePulseEgg = eggs[0];
        ledger.CommitOriginalAsPulsar(activePulseEgg.OriginalSlotId);
        eggs.Remove(activePulseEgg);
        Pulsar activePulsar = new(
            activePulseEgg.EdgeIndex,
            height: 100,
            originalSlotId: activePulseEgg.OriginalSlotId,
            movementConfiguration: level.Configuration.PulsarMovement);
        pulsars.Add(activePulsar);
        collisionOrder.Add(activePulsar);

        Egg waitingEgg = eggs[0];
        SetField(game, "pulsarCycleInitialized", true);
        SetField(game, "pulsePhase", game.PulsarSafeUpdates);
        SetField(game, "pulsarSafeCycleStartsNow", false);
        SetProperty(game, nameof(TempestGame.Pulsing), true);

        Assert.Null(InvokePrivate(game, "CreateLevel3MixedEnemy", waitingEgg));
        Assert.Equal(Level3OriginalState.Egg,
            ledger.GetOriginalState(waitingEgg.OriginalSlotId));
        Assert.Equal(Level3OriginalType.Unselected,
            ledger.GetOriginalType(waitingEgg.OriginalSlotId));
        Assert.Single(pulsars);

        SetField(game, "pulsePhase", 50);
        SetProperty(game, nameof(TempestGame.Pulsing), false);
        Assert.Null(InvokePrivate(game, "CreateLevel3MixedEnemy", waitingEgg));
        Assert.Equal(Level3OriginalType.Unselected,
            ledger.GetOriginalType(waitingEgg.OriginalSlotId));

        if (displayedLevel == 18)
        {
            Egg tankerEgg = eggs[1];
            random.ChooseLast = true;
            Tanker tanker = Assert.IsType<Tanker>(
                InvokePrivate(game, "CreateLevel3MixedEnemy", tankerEgg));
            eggs.Remove(tankerEgg);
            InvokePrivate(game, "AddHatchedEnemy", tanker);
            Assert.Single(game.Tankers);
        }

        random.ChooseLast = false;
        SetField(game, "pulsePhase", 119);
        SetProperty(game, nameof(TempestGame.Pulsing), true);
        InvokePrivate(game, "AdvanceConfiguredPulsarPulseClock");

        Assert.Equal(0, game.PulsePhase);
        Assert.True(game.PulsarSafeCycleStartsNow);
        Pulsar admitted = Assert.IsType<Pulsar>(
            InvokePrivate(game, "CreateLevel3MixedEnemy", waitingEgg));
        eggs.Remove(waitingEgg);
        InvokePrivate(game, "AddHatchedEnemy", admitted);

        Assert.Equal(2, pulsars.Count);
        Assert.Equal(Level3OriginalType.Pulsar,
            ledger.GetOriginalType(waitingEgg.OriginalSlotId));
        InvokePrivate(game, "ValidateLevel3WaveRepresentation");
    }

    [Fact]
    public void PendingPulsarWaitsForNextBoundaryWhenCapacityOpensMidSafeCycle()
    {
        TempestGame game = new(
            startingProductionLevel: 18,
            random: new MutableChoiceRandom());
        Level level = game.CurrentLevel;
        Level3WaveLedger ledger = level.Level3Ledger!;
        List<Egg> eggs = GetPrivateList<Egg>(level, "eggs");
        List<Pulsar> pulsars = GetPrivateList<Pulsar>(game, "pulsars");
        List<object> collisionOrder = GetPrivateList<object>(game, "developmentCollisionOrder");

        void ActivatePulsar(int originalId, int edgeIndex)
        {
            ledger.CommitOriginalAsPulsar(originalId);
            Pulsar pulsar = new(
                edgeIndex,
                height: 100,
                originalSlotId: originalId,
                movementConfiguration: level.Configuration.PulsarMovement);
            pulsars.Add(pulsar);
            collisionOrder.Add(pulsar);
        }

        Egg firstEgg = eggs[0];
        ActivatePulsar(firstEgg.OriginalSlotId, firstEgg.EdgeIndex);
        eggs.Remove(firstEgg);
        Egg waitingEgg = eggs[0];

        SetField(game, "pulsarCycleInitialized", true);
        SetField(game, "pulsePhase", 20);
        SetField(game, "pulsarSafeCycleStartsNow", false);
        SetProperty(game, nameof(TempestGame.Pulsing), false);
        Assert.Null(InvokePrivate(game, "CreateLevel3MixedEnemy", waitingEgg));

        foreach (Egg egg in eggs.Skip(1).ToArray())
        {
            ActivatePulsar(egg.OriginalSlotId, egg.EdgeIndex);
            eggs.Remove(egg);
        }
        for (int originalId = 4; pulsars.Count < Level18WaveSelection.MaximumPulsars;
             originalId++)
        {
            ledger.MarkOriginalEgg(originalId);
            ActivatePulsar(originalId, originalId % level.Configuration.PlayableLaneCount);
        }
        Assert.Equal(Level18WaveSelection.MaximumPulsars, pulsars.Count);

        SetField(game, "pulsePhase", game.PulsarCycleUpdates - 1);
        SetProperty(game, nameof(TempestGame.Pulsing), true);
        InvokePrivate(game, "AdvanceConfiguredPulsarPulseClock");
        Assert.Null(InvokePrivate(game, "CreateLevel3MixedEnemy", waitingEgg));
        Assert.Equal(Level3OriginalState.Egg,
            ledger.GetOriginalState(waitingEgg.OriginalSlotId));

        Pulsar destroyed = pulsars[^1];
        ledger.MarkOriginalDestroyed(destroyed.OriginalSlotId);
        pulsars.Remove(destroyed);
        collisionOrder.Remove(destroyed);
        SetField(game, "pulsePhase", 50);
        SetProperty(game, nameof(TempestGame.Pulsing), false);
        SetField(game, "pulsarSafeCycleStartsNow", false);

        Assert.Null(InvokePrivate(game, "CreateLevel3MixedEnemy", waitingEgg));
        Assert.Equal(Level3OriginalState.Egg,
            ledger.GetOriginalState(waitingEgg.OriginalSlotId));
        Assert.Equal(Level18WaveSelection.MaximumPulsars - 1, pulsars.Count);

        SetField(game, "pulsePhase", game.PulsarCycleUpdates - 1);
        SetProperty(game, nameof(TempestGame.Pulsing), true);
        InvokePrivate(game, "AdvanceConfiguredPulsarPulseClock");
        Pulsar admitted = Assert.IsType<Pulsar>(
            InvokePrivate(game, "CreateLevel3MixedEnemy", waitingEgg));
        eggs.Remove(waitingEgg);
        InvokePrivate(game, "AddHatchedEnemy", admitted);

        Assert.Equal(Level18WaveSelection.MaximumPulsars, pulsars.Count);
        Assert.Equal(Level3OriginalState.ActivePulsar,
            ledger.GetOriginalState(waitingEgg.OriginalSlotId));
        InvokePrivate(game, "ValidateLevel3WaveRepresentation");
    }

    [Theory]
    [InlineData(17)]
    [InlineData(32)]
    public void PulsarIdentitySurvivesPlayerDeathAndReentersAtAnInitialSafeBoundary(
        int displayedLevel)
    {
        TempestGame game = new(
            startingProductionLevel: displayedLevel,
            random: new Random(1981),
            startingLives: 100);
        Level level = game.CurrentLevel;
        Level3WaveLedger ledger = level.Level3Ledger
            ?? throw new InvalidOperationException("The production wave ledger was not initialized.");
        List<Egg> eggs = GetPrivateList<Egg>(level, "eggs");
        List<Pulsar> pulsars = GetPrivateList<Pulsar>(game, "pulsars");
        List<object> collisionOrder = GetPrivateList<object>(game, "developmentCollisionOrder");

        Egg original = eggs[0];
        int originalId = original.OriginalSlotId;
        ledger.CommitOriginalAsPulsar(originalId);
        eggs.Remove(original);
        Pulsar pulsar = new(
            original.EdgeIndex,
            height: 100,
            originalSlotId: originalId,
            movementConfiguration: level.Configuration.PulsarMovement);
        pulsars.Add(pulsar);
        collisionOrder.Add(pulsar);

        Assert.True((bool)(InvokePrivate(game, "KillPlayer")
            ?? throw new InvalidOperationException("Player death did not start.")));
        for (int tick = 0; tick < TempestGame.PlayerDeathTicks; tick++)
            game.RunOneStep();

        Assert.Equal(LevelState.Playing, game.State);
        Assert.Empty(game.Pulsars);
        Level3OriginalType expectedTypeAfterDeath =
            level.Configuration.UsesGenericRomDeathReconstruction &&
            !level.Configuration.PreservesCargoIdentityOnDeath
                ? Level3OriginalType.Unselected
                : Level3OriginalType.Pulsar;
        Assert.Equal(expectedTypeAfterDeath, ledger.GetOriginalType(originalId));
        Assert.Contains(originalId, ledger.UnresolvedOriginalIds);

        bool observedPulsarReentry = false;
        for (int tick = 0; tick < 3000 && !observedPulsarReentry; tick++)
        {
            game.RunOneStep();
            if (game.Pulsars.Count == 0)
                continue;

            observedPulsarReentry = true;
            Assert.Equal(0, game.PulsePhase);
            Assert.False(game.Pulsing);
        }

        Assert.True(observedPulsarReentry,
            "The reconstructed unresolved wave did not admit a Pulsar.");
        Assert.Equal(level.Configuration.EnemySupply, ledger.OriginalCount);
        Assert.Contains(originalId, ledger.UnresolvedOriginalIds);
        Assert.Same(level, game.CurrentLevel);
    }

    [Fact]
    public void ProductionPresentationRestoresGlyphAndExcludesTransitioningPulsars()
    {
        TempestGame game = new(
            startingProductionLevel: 18,
            random: new Random(1981));
        VectorRenderer renderer = new(game, atariPresentationEnabled: true);
        List<Pulsar> pulsars = GetPrivateList<Pulsar>(game, "pulsars");
        Pulsar settled = new(edgeIndex: 0, height: 100);
        Pulsar transitioning = new(edgeIndex: 5, height: 100);
        SetProperty(transitioning, nameof(Pulsar.State), PulsarState.Flipping);
        pulsars.Add(settled);
        SetProperty(game, nameof(TempestGame.Pulsing), true);
        SetField(game, "pulsePhase", game.PulsarSafeUpdates);
        SetField(game, "pulseZh", 12f);

        List<(System.Numerics.Vector2 Start, System.Numerics.Vector2 End, Color Color)> glyphLines = [];
        renderer.DrawPulsars((start, end, color) =>
            glyphLines.Add((start, end, color)));
        Assert.NotEmpty(glyphLines);
        Assert.All(glyphLines, line => Assert.Equal(Color.White, line.Color));
        Assert.True(Pulsar.IsDestructivelyEligible(settled, pulsing: true));
        Assert.False(Pulsar.IsDestructivelyEligible(transitioning, pulsing: true));

        pulsars.Add(transitioning);
        for (int phase = 0; phase < 16; phase++)
        {
            SetField(game, "pulsePhase", game.PulsarSafeUpdates + phase);
            List<Color> laneColors = [];
            renderer.DrawPulsingLaneBoundaries((_, _, color) => laneColors.Add(color));

            Assert.Equal(2, laneColors.Count);
            Color expected = phase / 2 % 2 == 0 ? Color.White : Color.Green;
            Assert.Equal(expected,
                PulsarPresentationPolicy.ProductionLevels17To32.ResolveLanePulseColor(phase, 2));
            Assert.All(laneColors, color =>
                Assert.Equal(expected, color));
        }

        Assert.Contains(renderer.ResolveTubePrimitives(), primitive =>
            primitive.Kind == TubePrimitiveKind.OuterRimConnector &&
            primitive.EdgeIndex == 0 &&
            !primitive.Visible);
        Assert.Contains(renderer.ResolveTubePrimitives(), primitive =>
            primitive.Kind == TubePrimitiveKind.OuterRimConnector &&
            primitive.EdgeIndex == 5 &&
            primitive.Visible);

        pulsars.Remove(transitioning);
        SetProperty(game, nameof(TempestGame.Pulsing), false);
        SetField(game, "pulsePhase", 0);
        SetField(game, "pulseZh", 0f);
        glyphLines.Clear();
        renderer.DrawPulsars((start, end, color) =>
            glyphLines.Add((start, end, color)));
        Assert.NotEmpty(glyphLines);
        Assert.All(glyphLines, line =>
            Assert.Equal(Color.Yellow, line.Color));
        Assert.Contains(renderer.ResolveTubePrimitives(), primitive =>
            primitive.Kind == TubePrimitiveKind.OuterRimConnector &&
            primitive.EdgeIndex == 0 &&
            primitive.Visible);
    }

    private static List<T> GetPrivateList<T>(object instance, string name) =>
        (List<T>)(instance.GetType().GetField(
            name, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(instance)
            ?? throw new InvalidOperationException($"Private list '{name}' was not found."));

    private static void SetField(object instance, string name, object value)
    {
        FieldInfo field = instance.GetType().GetField(
            name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"Private field '{name}' was not found.");
        field.SetValue(instance, value);
    }

    private static void SetProperty(object instance, string name, object value)
    {
        PropertyInfo property = instance.GetType().GetProperty(
            name, BindingFlags.Instance | BindingFlags.Public)
            ?? throw new InvalidOperationException($"Property '{name}' was not found.");
        property.SetValue(instance, value);
    }

    private static object? InvokePrivate(object instance, string name, params object[] arguments)
    {
        MethodInfo method = instance.GetType().GetMethod(
            name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"Private method '{name}' was not found.");
        return method.Invoke(instance, arguments);
    }

    private static int PulsarMaximumForLevel(int displayedLevel) =>
        displayedLevel switch
        {
            17 => Level17WaveSelection.MaximumPulsars,
            18 => Level18WaveSelection.MaximumPulsars,
            19 => Level19WaveSelection.MaximumPulsars,
            20 => Level20WaveSelection.MaximumPulsars,
            21 => Level21WaveSelection.MaximumPulsars,
            22 => Level22WaveSelection.MaximumPulsars,
            23 => Level23WaveSelection.MaximumPulsars,
            24 => Level24WaveSelection.MaximumPulsars,
            25 => Level25WaveSelection.MaximumPulsars,
            26 => Level26WaveSelection.MaximumPulsars,
            27 => Level27WaveSelection.MaximumPulsars,
            28 => Level28WaveSelection.MaximumPulsars,
            29 => Level29WaveSelection.MaximumPulsars,
            30 => Level30WaveSelection.MaximumPulsars,
            31 => Level31WaveSelection.MaximumPulsars,
            32 => Level32WaveSelection.MaximumPulsars,
            _ => throw new ArgumentOutOfRangeException(nameof(displayedLevel))
        };

    private static ProductionWaveSnapshot CaptureProductionWaveSnapshot(
        LevelConfiguration configuration) =>
        configuration.DisplayedLevel switch
        {
            17 => CreateProductionWaveSnapshot(configuration,
                Level17WaveSelection.MaximumPhysicalEnemySlots,
                [0, 3, 1, 1, 0, 0, 2, 5, 0, 0], null, Level17WaveSelection.TankerCargoType,
                null, Level17WaveSelection.FlipperMovementProgram,
                Level17WaveSelection.FlipperSpeedRaw, Level17WaveSelection.PulsarFlipRateRaw,
                null, configuration.UsesLevel17RomWavePolicy),
            18 => CreateProductionWaveSnapshot(configuration,
                Level18WaveSelection.MaximumPhysicalEnemySlots,
                [0, 3, 1, 1, 0, 0, 2, 5, 0, 0], null, Level18WaveSelection.TankerCargoType,
                null, Level18WaveSelection.FlipperMovementProgram,
                Level18WaveSelection.FlipperSpeedRaw, Level18WaveSelection.PulsarFlipRateRaw,
                null, configuration.UsesLevel18RomWavePolicy),
            19 => CreateProductionWaveSnapshot(configuration,
                Level19WaveSelection.MaximumPhysicalEnemySlots,
                [0, 3, 1, 1, 0, 0, 2, 3, 0, 0], null, Level19WaveSelection.TankerCargoType,
                null, Level19WaveSelection.FlipperMovementProgram,
                Level19WaveSelection.FlipperSpeedRaw, Level19WaveSelection.PulsarFlipRateRaw,
                null, configuration.UsesLevel19RomWavePolicy),
            20 => CreateProductionWaveSnapshot(configuration,
                Level20WaveSelection.MaximumPhysicalEnemySlots,
                [0, 4, 1, 1, 1, 2, 2, 2, 0, 0], Level20WaveSelection.StartingSpikeHeightRaw,
                Level20WaveSelection.TankerCargoType, null,
                Level20WaveSelection.FlipperMovementProgram, Level20WaveSelection.FlipperSpeedRaw,
                Level20WaveSelection.PulsarFlipRateRaw, null,
                configuration.UsesLevel20RomWavePolicy),
            21 => CreateProductionWaveSnapshot(configuration,
                Level21WaveSelection.MaximumPhysicalEnemySlots,
                [0, 4, 1, 1, 1, 2, 2, 3, 0, 0], Level21WaveSelection.StartingSpikeHeightRaw,
                Level21WaveSelection.TankerCargoType, null,
                Level21WaveSelection.FlipperMovementProgram, Level21WaveSelection.FlipperSpeedRaw,
                Level21WaveSelection.PulsarFlipRateRaw, Level21WaveSelection.PulsarThresholdRaw,
                configuration.UsesLevel21RomWavePolicy),
            22 => CreateProductionWaveSnapshot(configuration,
                Level22WaveSelection.MaximumPhysicalEnemySlots,
                [0, 4, 1, 2, 1, 2, 1, 3, 1, 1], Level22WaveSelection.StartingSpikeHeightRaw,
                Level22WaveSelection.TankerCargoType, null,
                Level22WaveSelection.FlipperMovementProgram, Level22WaveSelection.FlipperSpeedRaw,
                Level22WaveSelection.PulsarFlipRateRaw, Level22WaveSelection.PulsarThresholdRaw,
                configuration.UsesLevel22RomWavePolicy),
            23 => CreateProductionWaveSnapshot(configuration,
                Level23WaveSelection.MaximumPhysicalEnemySlots,
                [0, 4, 1, 1, 1, 2, 2, 2, 1, 1], Level23WaveSelection.StartingSpikeHeightRaw,
                Level23WaveSelection.TankerCargoType, null,
                Level23WaveSelection.FlipperMovementProgram, Level23WaveSelection.FlipperSpeedRaw,
                Level23WaveSelection.PulsarFlipRateRaw, Level23WaveSelection.PulsarThresholdRaw,
                configuration.UsesLevel23RomWavePolicy),
            24 => CreateProductionWaveSnapshot(configuration,
                Level24WaveSelection.MaximumPhysicalEnemySlots,
                [0, 5, 1, 1, 1, 2, 2, 2, 1, 1], Level24WaveSelection.StartingSpikeHeightRaw,
                Level24WaveSelection.TankerCargoType, null,
                Level24WaveSelection.FlipperMovementProgram, Level24WaveSelection.FlipperSpeedRaw,
                Level24WaveSelection.PulsarFlipRateRaw, Level24WaveSelection.PulsarThresholdRaw,
                configuration.UsesLevel24RomWavePolicy),
            25 => CreateProductionWaveSnapshot(configuration,
                Level25WaveSelection.MaximumPhysicalEnemySlots,
                [0, 4, 1, 1, 1, 2, 2, 2, 1, 1], Level25WaveSelection.StartingSpikeHeightRaw,
                Level25WaveSelection.TankerCargoType, null,
                Level25WaveSelection.FlipperMovementProgram, Level25WaveSelection.FlipperSpeedRaw,
                Level25WaveSelection.PulsarFlipRateRaw, Level25WaveSelection.PulsarThresholdRaw,
                configuration.UsesLevel25RomWavePolicy),
            26 => CreateProductionWaveSnapshot(configuration,
                Level26WaveSelection.MaximumPhysicalEnemySlots,
                [0, 5, 1, 1, 1, 1, 2, 2, 0, 0], Level26WaveSelection.StartingSpikeHeightRaw,
                Level26WaveSelection.TankerCargoType, null,
                Level26WaveSelection.FlipperMovementProgram, Level26WaveSelection.FlipperSpeedRaw,
                Level26WaveSelection.PulsarFlipRateRaw, Level26WaveSelection.PulsarThresholdRaw,
                configuration.UsesLevel26RomWavePolicy),
            27 => CreateProductionWaveSnapshot(configuration,
                Level27WaveSelection.MaximumPhysicalEnemySlots,
                [0, 5, 1, 1, 1, 2, 2, 2, 1, 1], Level27WaveSelection.StartingSpikeHeightRaw,
                Level27WaveSelection.TankerCargoType, null,
                null, Level27WaveSelection.FlipperSpeedRaw,
                Level27WaveSelection.PulsarFlipRateRaw, Level27WaveSelection.PulsarThresholdRaw,
                configuration.UsesLevel27RomWavePolicy),
            28 => CreateProductionWaveSnapshot(configuration,
                Level28WaveSelection.MaximumPhysicalEnemySlots,
                [0, 5, 1, 2, 1, 1, 1, 3, 1, 1], Level28WaveSelection.StartingSpikeHeightRaw,
                Level28WaveSelection.TankerCargoTypeFirst, Level28WaveSelection.TankerCargoTypeSecond,
                Level28WaveSelection.FlipperMovementProgram, Level28WaveSelection.FlipperSpeedRaw,
                Level28WaveSelection.PulsarFlipRateRaw, Level28WaveSelection.PulsarThresholdRaw,
                configuration.UsesLevel28RomWavePolicy),
            29 => CreateProductionWaveSnapshot(configuration,
                Level29WaveSelection.MaximumPhysicalEnemySlots,
                [0, 5, 1, 1, 1, 2, 2, 2, 1, 1], Level29WaveSelection.StartingSpikeHeightRaw,
                Level29WaveSelection.TankerCargoTypeFirst, Level29WaveSelection.TankerCargoTypeSecond,
                null, Level29WaveSelection.FlipperSpeedRaw,
                Level29WaveSelection.PulsarFlipRateRaw, Level29WaveSelection.PulsarThresholdRaw,
                configuration.UsesLevel29RomWavePolicy),
            30 => CreateProductionWaveSnapshot(configuration,
                Level30WaveSelection.MaximumPhysicalEnemySlots,
                [0, 5, 1, 2, 1, 1, 1, 3, 1, 1], Level30WaveSelection.StartingSpikeHeightRaw,
                Level30WaveSelection.TankerCargoTypeFirst, Level30WaveSelection.TankerCargoTypeSecond,
                null, Level30WaveSelection.FlipperSpeedRaw,
                Level30WaveSelection.PulsarFlipRateRaw, Level30WaveSelection.PulsarThresholdRaw,
                configuration.UsesLevel30RomWavePolicy),
            31 => CreateProductionWaveSnapshot(configuration,
                Level31WaveSelection.MaximumPhysicalEnemySlots,
                [0, 5, 1, 3, 1, 1, 1, 4, 1, 1], Level31WaveSelection.StartingSpikeHeightRaw,
                Level31WaveSelection.TankerCargoTypeFirst, Level31WaveSelection.TankerCargoTypeSecond,
                null, Level31WaveSelection.FlipperSpeedRaw,
                Level31WaveSelection.PulsarFlipRateRaw, Level31WaveSelection.PulsarThresholdRaw,
                configuration.UsesLevel31RomWavePolicy),
            32 => CreateProductionWaveSnapshot(configuration,
                Level32WaveSelection.MaximumPhysicalEnemySlots,
                [0, 5, 1, 1, 1, 2, 2, 2, 1, 1], Level32WaveSelection.StartingSpikeHeightRaw,
                Level32WaveSelection.TankerCargoTypeFirst, Level32WaveSelection.TankerCargoTypeSecond,
                null, Level32WaveSelection.FlipperSpeedRaw,
                Level32WaveSelection.PulsarFlipRateRaw, Level32WaveSelection.PulsarThresholdRaw,
                configuration.UsesLevel32RomWavePolicy),
            _ => throw new ArgumentOutOfRangeException(nameof(configuration))
        };

    private static ProductionWaveSnapshot CreateProductionWaveSnapshot(
        LevelConfiguration configuration,
        int maximumPhysicalEnemySlots,
        int[] speciesLimits,
        int? startingSpikeHeightRaw,
        int? tankerCargoTypeFirst,
        int? tankerCargoTypeSecond,
        int? flipperMovementProgramRaw,
        int flipperSpeedRaw,
        int pulsarFlipRateRaw,
        int? pulsarThresholdRaw,
        bool usesLevelWavePolicy) =>
        new(
            configuration.DisplayedLevel,
            configuration.EnemySupply,
            maximumPhysicalEnemySlots,
            speciesLimits,
            startingSpikeHeightRaw,
            tankerCargoTypeFirst,
            tankerCargoTypeSecond,
            flipperMovementProgramRaw,
            flipperSpeedRaw,
            pulsarFlipRateRaw,
            pulsarThresholdRaw,
            usesLevelWavePolicy,
            configuration.AllowsOrdinaryFlipperSelection,
            configuration.BelowRimFlipperProgram);

    private static void AssertProductionWaveSnapshot(
        ProductionWaveSnapshot expected,
        ProductionWaveSnapshot actual)
    {
        Assert.Equal(expected.DisplayedLevel, actual.DisplayedLevel);
        Assert.Equal(expected.OrdinaryEnemySupply, actual.OrdinaryEnemySupply);
        Assert.Equal(expected.MaximumPhysicalEnemySlots, actual.MaximumPhysicalEnemySlots);
        Assert.Equal(expected.SpeciesLimits, actual.SpeciesLimits);
        Assert.Equal(expected.StartingSpikeHeightRaw, actual.StartingSpikeHeightRaw);
        Assert.Equal(expected.TankerCargoTypeFirst, actual.TankerCargoTypeFirst);
        Assert.Equal(expected.TankerCargoTypeSecond, actual.TankerCargoTypeSecond);
        Assert.Equal(expected.FlipperMovementProgramRaw, actual.FlipperMovementProgramRaw);
        Assert.Equal(expected.FlipperSpeedRaw, actual.FlipperSpeedRaw);
        Assert.Equal(expected.PulsarFlipRateRaw, actual.PulsarFlipRateRaw);
        Assert.Equal(expected.PulsarThresholdRaw, actual.PulsarThresholdRaw);
        Assert.Equal(expected.UsesLevelWavePolicy, actual.UsesLevelWavePolicy);
        Assert.Equal(expected.AllowsOrdinaryFlipperSelection, actual.AllowsOrdinaryFlipperSelection);
        Assert.Equal(expected.BelowRimFlipperProgram, actual.BelowRimFlipperProgram);
    }

    private sealed record ProductionWaveSnapshot(
        int DisplayedLevel,
        int OrdinaryEnemySupply,
        int MaximumPhysicalEnemySlots,
        int[] SpeciesLimits,
        int? StartingSpikeHeightRaw,
        int? TankerCargoTypeFirst,
        int? TankerCargoTypeSecond,
        int? FlipperMovementProgramRaw,
        int FlipperSpeedRaw,
        int PulsarFlipRateRaw,
        int? PulsarThresholdRaw,
        bool UsesLevelWavePolicy,
        bool AllowsOrdinaryFlipperSelection,
        BelowRimFlipperProgram BelowRimFlipperProgram);

    private sealed class RecordingAudioEvents : IAudioEvents
    {
        public List<AudioEvent> PlayedEvents { get; } = [];
        public List<AudioEvent> StoppedEvents { get; } = [];
        public double? PulsarPreparationDurationMilliseconds { get; private set; }
        public float PulsarPulseRate { get; private set; } = 1;

        public void Play(AudioEvent audioEvent) => PlayedEvents.Add(audioEvent);
        public void Stop(AudioEvent audioEvent) => StoppedEvents.Add(audioEvent);

        public void ConfigurePulsarPulse(
            double effectiveHazardDurationMilliseconds,
            float playbackRate)
        {
            PulsarPreparationDurationMilliseconds = effectiveHazardDurationMilliseconds;
            PulsarPulseRate = playbackRate;
        }
    }

    private sealed class MutableChoiceRandom : Random
    {
        public bool ChooseLast { get; set; }

        public override int Next(int minValue, int maxValue) =>
            ChooseLast && maxValue > minValue ? maxValue - 1 : minValue;
    }
}
