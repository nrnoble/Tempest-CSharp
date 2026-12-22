using System.Reflection;
using Tempest.Game.Gameplay;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class PulsarTimingProductionCorrectionTests
{
    [Theory]
    [InlineData(17, null)]
    [InlineData(33, 4)]
    [InlineData(48, 4)]
    [InlineData(49, 6)]
    [InlineData(64, 6)]
    [InlineData(65, 8)]
    [InlineData(81, 8)]
    [InlineData(99, 8)]
    [InlineData(200, null)]
    public void ProductionPulseBeatMatchesTheRomLevelRange(int level, int? expectedBeat)
    {
        TempestGame game = new(
            startingProductionLevel: level,
            random: new Random(1981),
            invincible: true);

        Assert.Equal(expectedBeat, game.CurrentLevel.Configuration.ProductionPulsarPulseBeat);
    }

    [Theory]
    [InlineData(4, 40, 7)]
    [InlineData(6, 28, 5)]
    [InlineData(8, 20, 3)]
    public void SignedOscillatorPreservesRomBoundariesAndCycleDuty(
        int pulseBeat, int cyclePasses, int destructivePasses)
    {
        PulsarTimingOscillator oscillator = new(pulseBeat);
        int observedDestructivePasses = 0;

        Assert.Equal(PulsarTimingOscillator.InitialPulseValue, oscillator.PulseValue);
        Assert.Equal(pulseBeat, oscillator.PulseDirection);
        for (int pass = 1; pass <= cyclePasses; pass++)
        {
            oscillator.AdvanceRomPass();
            Assert.InRange(oscillator.PulseValue, -0x43, 0x11);
            Assert.Equal(pulseBeat, Math.Abs(oscillator.PulseDirection));
            if (oscillator.IsDestructive)
                observedDestructivePasses++;
        }

        Assert.Equal(PulsarTimingOscillator.InitialPulseValue, oscillator.PulseValue);
        Assert.Equal(pulseBeat, oscillator.PulseDirection);
        Assert.Equal(destructivePasses, observedDestructivePasses);
        Assert.Equal(destructivePasses / (double)cyclePasses,
            oscillator.HazardRomPasses / (double)oscillator.CycleRomPasses);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(8)]
    public void FixedPointCadenceDoesNotAccumulateDrift(int pulseBeat)
    {
        PulsarTimingOscillator oscillator = new(pulseBeat);
        for (int update = 1; update <= 3840; update++)
        {
            oscillator.AdvanceSimulationUpdate();
            int expectedNumerator = update *
                PulsarTimingOscillator.SimulationCadenceNumerator;
            Assert.Equal(
                expectedNumerator / PulsarTimingOscillator.SimulationCadenceDenominator,
                oscillator.RomPasses);
            Assert.Equal(
                expectedNumerator % PulsarTimingOscillator.SimulationCadenceDenominator,
                oscillator.CadenceRemainder);
        }

        Assert.Equal(1750, oscillator.RomPasses);
        Assert.Equal(0, oscillator.CadenceRemainder);
    }

    [Theory]
    [InlineData(4, 1)]
    [InlineData(6, 1)]
    [InlineData(8, 1)]
    public void SixtyHertzObservationPreservesDutyAndConsecutiveCycleCadence(
        int pulseBeat, int seed)
    {
        PulsarTimingOscillator oscillator = new(pulseBeat);
        List<int> hazardStarts = [];
        int destructiveUpdates = 0;
        const int updates = 60_000;
        Random random = new(seed);

        for (int update = 0; update < updates; update++)
        {
            bool wasDestructive = oscillator.IsDestructive;
            oscillator.AdvanceSimulationUpdate();
            if (!wasDestructive && oscillator.IsDestructive)
                hazardStarts.Add(update);
            if (oscillator.IsDestructive)
                destructiveUpdates++;

            if (update % 97 == 0)
                random.Next();
        }

        double expectedDuty =
            oscillator.HazardRomPasses / (double)oscillator.CycleRomPasses;
        Assert.InRange(
            destructiveUpdates / (double)updates,
            expectedDuty - .001,
            expectedDuty + .001);
        Assert.True(hazardStarts.Count > 10);

        double expectedCycleUpdates =
            oscillator.CycleRomPasses *
            (double)PulsarTimingOscillator.SimulationCadenceDenominator /
            PulsarTimingOscillator.SimulationCadenceNumerator;
        foreach (int cycleUpdates in hazardStarts.Zip(
                     hazardStarts.Skip(1), (start, next) => next - start).Take(100))
        {
            Assert.InRange(cycleUpdates,
                (int)Math.Floor(expectedCycleUpdates),
                (int)Math.Ceiling(expectedCycleUpdates));
        }
    }

    [Theory]
    [InlineData(4, 87, 88, 15, 16, 72, 73)]
    [InlineData(6, 61, 62, 11, 11, 50, 51)]
    [InlineData(8, 43, 44, 6, 7, 37, 38)]
    public void SixtyHertzTransitionsUseOnlyExpectedQuantizedIntervals(
        int pulseBeat,
        int minimumCycle,
        int maximumCycle,
        int minimumHazard,
        int maximumHazard,
        int minimumSafe,
        int maximumSafe)
    {
        PulsarTimingOscillator oscillator = new(pulseBeat);
        List<int> hazardStarts = [];
        List<int> safeStarts = [];

        for (int update = 1; update <= 2_000; update++)
        {
            bool wasDestructive = oscillator.IsDestructive;
            oscillator.AdvanceSimulationUpdate();
            if (!wasDestructive && oscillator.IsDestructive)
                hazardStarts.Add(update);
            else if (wasDestructive && !oscillator.IsDestructive)
                safeStarts.Add(update);
        }

        int[] cycleUpdates = hazardStarts.Zip(
            hazardStarts.Skip(1), (start, next) => next - start).ToArray();
        int[] hazardUpdates = hazardStarts.Zip(
            safeStarts, (start, safe) => safe - start).ToArray();
        int[] safeUpdates = safeStarts.Zip(
            hazardStarts.Skip(1), (safe, next) => next - safe).ToArray();

        Assert.NotEmpty(cycleUpdates);
        Assert.NotEmpty(hazardUpdates);
        Assert.NotEmpty(safeUpdates);
        Assert.All(cycleUpdates, duration =>
            Assert.InRange(duration, minimumCycle, maximumCycle));
        Assert.All(hazardUpdates, duration =>
            Assert.InRange(duration, minimumHazard, maximumHazard));
        Assert.All(safeUpdates, duration =>
            Assert.InRange(duration, minimumSafe, maximumSafe));
        Assert.Contains(minimumHazard, hazardUpdates);
        Assert.Contains(maximumHazard, hazardUpdates);
    }

    [Theory]
    [InlineData(33, 4, 88, 15, 72, 1462.857142857, 256.0)]
    [InlineData(49, 6, 61, 11, 50, 1024.0, 182.857142857)]
    [InlineData(65, 8, 44, 7, 37, 731.428571429, 109.714285714)]
    [InlineData(81, 8, 44, 7, 37, 731.428571429, 109.714285714)]
    public void IntegratedProductionClockUsesTheCorrectOscillator(
        int level,
        int beat,
        int representativeCycleUpdates,
        int representativeHazardUpdates,
        int representativeSafeUpdates,
        double cycleMilliseconds,
        double hazardMilliseconds)
    {
        TempestGame game = new(
            startingProductionLevel: level,
            random: new Random(1981),
            invincible: true);
        PulsarTimingOscillator expected = new(beat);

        Assert.Equal(representativeCycleUpdates, game.PulsarCycleUpdates);
        Assert.Equal(representativeHazardUpdates, game.PulsarHazardUpdates);
        Assert.Equal(representativeSafeUpdates, game.PulsarSafeUpdates);
        Assert.Equal(cycleMilliseconds, game.PulsarCycleEffectiveMilliseconds, 6);
        Assert.Equal(hazardMilliseconds, game.PulsarHazardEffectiveMilliseconds, 6);
        Assert.False(game.Pulsing);
        for (int update = 0; update < 600; update++)
        {
            expected.AdvanceSimulationUpdate();
            InvokePrivate(game, "AdvancePulseClock");
            Assert.Equal(expected.PulseValue, game.PulsePhase);
            Assert.Equal(expected.IsDestructive, game.Pulsing);
        }
    }

    [Fact]
    public void Levels17And200RetainTheirAcceptedConfiguredTiming()
    {
        foreach (int level in new[] { 17, 200 })
        {
            TempestGame game = new(
                startingProductionLevel: level,
                random: new Random(1981),
                invincible: true);

            Assert.Equal(120, game.PulsarCycleUpdates);
            Assert.Equal(16, game.PulsarHazardUpdates);
            Assert.Equal(104, game.PulsarSafeUpdates);
            Assert.Equal(2000.0, game.PulsarCycleEffectiveMilliseconds);
            Assert.Equal(16 * 1000.0 / 60,
                game.PulsarHazardEffectiveMilliseconds, 10);
        }
    }

    [Fact]
    public void CorrectedClockContinuesWithoutPulsarsAndSynchronizedActorsDoNotRestartIt()
    {
        RecordingAudioEvents audio = new();
        TempestGame game = new(
            startingProductionLevel: 65,
            random: new Random(1981),
            audioEvents: audio,
            invincible: true);
        PulsarTimingOscillator expected = new(8);
        List<Pulsar> pulsars = GetPrivateList<Pulsar>(game, "pulsars");

        for (int update = 0; update < 100; update++)
        {
            expected.AdvanceSimulationUpdate();
            InvokePrivate(game, "AdvancePulseClock");
        }

        Assert.Empty(pulsars);
        Assert.Equal(expected.PulseValue, game.PulsePhase);
        Assert.Empty(audio.PlayedEvents);

        pulsars.Add(new Pulsar(0, 100, 0,
            game.CurrentLevel.Configuration.PulsarMovement));
        pulsars.Add(new Pulsar(1, 100, 1,
            game.CurrentLevel.Configuration.PulsarMovement));
        bool observedSynchronizedHazard = game.Pulsing;
        int stopEventsBeforeEntry = audio.PulsarPulseStopCount;
        int safetyBound = 0;
        while (!observedSynchronizedHazard && safetyBound++ < 100)
        {
            bool wasPulsing = game.Pulsing;
            expected.AdvanceSimulationUpdate();
            InvokePrivate(game, "AdvancePulseClock");
            observedSynchronizedHazard |= !wasPulsing && game.Pulsing;
        }

        Assert.True(observedSynchronizedHazard);
        Assert.Equal(stopEventsBeforeEntry + 1, audio.PulsarPulseStopCount);
        Assert.All(pulsars,
            pulsar => Assert.Equal(game.Pulsing,
                Pulsar.IsLanePulsing(pulsar.Height, game.Pulsing)));
    }

    private static List<T> GetPrivateList<T>(object instance, string name) =>
        (List<T>)(instance.GetType().GetField(
            name, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(instance)
            ?? throw new InvalidOperationException($"Private list '{name}' was not found."));

    private static object? InvokePrivate(object instance, string name)
    {
        MethodInfo method = instance.GetType().GetMethod(
            name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"Private method '{name}' was not found.");
        return method.Invoke(instance, null);
    }

    private sealed class RecordingAudioEvents : IAudioEvents
    {
        private readonly List<AudioEvent> events = [];

        public IReadOnlyList<AudioEvent> PlayedEvents => events;
        public int PulsarPulsePlayCount =>
            events.Count(audioEvent => audioEvent == AudioEvent.PulsarPulse);
        public int PulsarPulseStopCount =>
            events.Count(audioEvent => audioEvent == AudioEvent.PulsarPulseStop);

        public void Play(AudioEvent audioEvent) => events.Add(audioEvent);
    }
}
