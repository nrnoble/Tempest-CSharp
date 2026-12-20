using System.Diagnostics;
using Tempest.Game.Debug;
using Tempest.Game.Levels;
using Xunit;

namespace Tempest.Game.Tests;

public enum AdaptiveSamplingMode
{
    Randomized
}

public enum AdaptiveDuplicateSeedPolicy
{
    RejectAndRegenerate
}

public sealed record AdaptiveSamplingConfiguration(
    int SamplingSeed,
    int RequestedRunCount,
    AdaptiveDuplicateSeedPolicy DuplicatePolicy =
        AdaptiveDuplicateSeedPolicy.RejectAndRegenerate)
{
    public const int MaximumRequestedRunCount = 10_000;

    public void Validate()
    {
        if (SamplingSeed < 0)
            throw new ArgumentOutOfRangeException(nameof(SamplingSeed));
        if (RequestedRunCount < 1 ||
            RequestedRunCount > MaximumRequestedRunCount)
            throw new ArgumentOutOfRangeException(
                nameof(RequestedRunCount),
                $"Run count must be from 1 through {MaximumRequestedRunCount}.");
        if (DuplicatePolicy !=
            AdaptiveDuplicateSeedPolicy.RejectAndRegenerate)
            throw new ArgumentOutOfRangeException(nameof(DuplicatePolicy));
    }
}

public sealed record AdaptiveGeneratedSeedSet(
    int SamplingSeed,
    IReadOnlyList<int> GameplaySeeds)
{
    public static AdaptiveGeneratedSeedSet Generate(
        AdaptiveSamplingConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        configuration.Validate();

        Random random = new(configuration.SamplingSeed);
        List<int> seeds = new(configuration.RequestedRunCount);
        HashSet<int> used = new();
        int attempts = 0;
        int maximumAttempts =
            checked(configuration.RequestedRunCount * 128);

        while (seeds.Count < configuration.RequestedRunCount)
        {
            if (++attempts > maximumAttempts)
                throw new InvalidOperationException(
                    "Seed sampling failed to produce the complete unique run population.");
            int seed = (int)random.NextInt64(
                0,
                (long)int.MaxValue + 1);
            if (!used.Add(seed))
                continue;
            seeds.Add(seed);
        }

        return new AdaptiveGeneratedSeedSet(
            configuration.SamplingSeed,
            Array.AsReadOnly(seeds.ToArray()));
    }
}

public sealed record AdaptiveRandomizedExperimentScenario(
    AdaptiveLevelScenario BaseScenario,
    AdaptiveSamplingConfiguration Sampling,
    TimeSpan PerRunExecutionTimeout,
    TimeSpan ExperimentExecutionTimeout,
    AdaptiveSamplingMode SamplingMode =
        AdaptiveSamplingMode.Randomized)
{
    public void Validate()
    {
        ArgumentNullException.ThrowIfNull(BaseScenario);
        BaseScenario.Validate();
        ArgumentNullException.ThrowIfNull(Sampling);
        Sampling.Validate();
        if (SamplingMode != AdaptiveSamplingMode.Randomized)
            throw new ArgumentOutOfRangeException(nameof(SamplingMode));
        if (PerRunExecutionTimeout <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(PerRunExecutionTimeout));
        if (ExperimentExecutionTimeout <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(ExperimentExecutionTimeout));
    }
}

public enum AdaptiveRunExecutionStatus
{
    GameplayResult,
    InfrastructureFailure
}

public sealed record AdaptiveRandomizedRunRecord(
    int Seed,
    AdaptiveRunExecutionStatus ExecutionStatus,
    AdaptiveRunResult? Result,
    IReadOnlyList<AdaptiveActorEvent> Events,
    string? InfrastructureError,
    TimeSpan Elapsed)
{
    public IReadOnlyList<AdaptiveActorFiringHistory> ActorFiringHistories
    { get; init; } = Array.Empty<AdaptiveActorFiringHistory>();
}

public sealed record AdaptiveShotCountDistribution(
    int ZeroSuccessfulShots,
    int OneSuccessfulShot,
    int TwoSuccessfulShots,
    int ThreeOrMoreSuccessfulShots,
    int Denominator)
{
    public static AdaptiveShotCountDistribution Create(
        IReadOnlyList<AdaptivePhysicalActorFiringMeasure> actors)
    {
        ArgumentNullException.ThrowIfNull(actors);
        return new(
            actors.Count(actor => actor.SuccessfulShotCount == 0),
            actors.Count(actor => actor.SuccessfulShotCount == 1),
            actors.Count(actor => actor.SuccessfulShotCount == 2),
            actors.Count(actor => actor.SuccessfulShotCount >= 3),
            actors.Count);
    }
}

public sealed record AdaptiveRepeatFireStatistics(
    int MoreThanOneNumerator,
    int MoreThanOneDenominator,
    double? MoreThanOnePercentage,
    int FiredThenRepeatedNumerator,
    int FiredThenRepeatedDenominator,
    double? FiredThenRepeatedPercentage);

public sealed record AdaptiveFiringTimingSummary(
    IReadOnlyList<int> InterShotIntervals,
    IReadOnlyList<int> TimeToFirstSuccessfulShot,
    IReadOnlyList<int> SubsequentInterShotIntervals)
{
    public static AdaptiveFiringTimingSummary Create(
        IReadOnlyList<AdaptiveActorFiringHistory> histories)
    {
        ArgumentNullException.ThrowIfNull(histories);
        List<int> intervals = [];
        List<int> toFirst = [];
        List<int> subsequent = [];
        foreach (AdaptiveActorFiringHistory history in histories)
        {
            intervals.AddRange(history.InterShotIntervals);
            if (history.SuccessfulShotTicks.Count > 0)
            {
                toFirst.Add(Math.Max(0,
                    history.SuccessfulShotTicks[0] - history.FirstObservedTick));
            }
            if (history.InterShotIntervals.Count > 0)
                subsequent.AddRange(history.InterShotIntervals);
        }
        return new(
            Array.AsReadOnly(intervals.ToArray()),
            Array.AsReadOnly(toFirst.ToArray()),
            Array.AsReadOnly(subsequent.ToArray()));
    }
}

public sealed record AdaptivePhysicalActorFiringMeasure(
    string PhysicalActorId,
    string Species,
    string FlipperOrigin,
    int? GameplayIdentity,
    int? CargoIdentity,
    int SuccessfulShotCount,
    int EligibleFiringDecisionCount,
    IReadOnlyList<AdaptiveActorFiringHistory> Lifetimes);

public sealed record AdaptiveFiringRunSummary(
    int Seed,
    int Level,
    string Species,
    string FlipperOrigin,
    int PhysicalActorDenominator,
    int EligibleActorDenominator,
    int ZeroVerifiedEligibleOpportunityActors,
    AdaptiveShotCountDistribution ShotDistribution,
    AdaptiveRepeatFireStatistics RepeatFire,
    AdaptiveFiringTimingSummary Timing,
    IReadOnlyDictionary<string, int> TerminationCounts);

public sealed record AdaptiveFiringSeedDifference(
    int Seed,
    double? MetricA,
    double? MetricB,
    double? Difference);

public sealed record AdaptivePairedFiringSummary(
    string Species,
    string FlipperOrigin,
    string Metric,
    string VariantAId,
    string VariantBId,
    string DifferenceDirection,
    int PairedSeedCount,
    double? MeanDifference,
    double? MedianDifference,
    double? StandardDeviationDifference,
    double? IqrDifference,
    double? Lower95PercentileBootstrap,
    double? Upper95PercentileBootstrap,
    IReadOnlyList<AdaptiveFiringSeedDifference> SeedDifferences);

public sealed record AdaptivePairedDifferenceStatistics(
    int PairedSeedCount,
    double? MeanDifference,
    double? MedianDifference,
    double? StandardDeviationDifference,
    double? IqrDifference,
    double? Lower95PercentileBootstrap,
    double? Upper95PercentileBootstrap);

public static class AdaptiveFiringAggregation
{
    public static IReadOnlyList<AdaptivePhysicalActorFiringMeasure> PhysicalActors(
        IReadOnlyList<AdaptiveActorFiringHistory> histories,
        string species,
        string? flipperOrigin = null)
    {
        ArgumentNullException.ThrowIfNull(histories);
        return histories
            .Where(history => history.Species == species)
            .Where(history => flipperOrigin is null ||
                history.FlipperOrigin == flipperOrigin)
            .GroupBy(history => history.PhysicalActorId, StringComparer.Ordinal)
            .Select(group => new AdaptivePhysicalActorFiringMeasure(
                group.Key,
                species,
                flipperOrigin ?? group.First().FlipperOrigin,
                group.Select(history => history.GameplayIdentity)
                    .FirstOrDefault(identity => identity is not null),
                group.Select(history => history.CargoIdentity)
                    .FirstOrDefault(identity => identity is not null),
                group.Sum(history => history.SuccessfulShotCount),
                group.Sum(history => history.EligibleFiringDecisionCount),
                Array.AsReadOnly(group.ToArray())))
            .OrderBy(actor => actor.PhysicalActorId, StringComparer.Ordinal)
            .ToArray();
    }

    public static AdaptiveFiringRunSummary CreateRunSummary(
        int seed,
        int level,
        string species,
        string flipperOrigin,
        IReadOnlyList<AdaptiveActorFiringHistory> histories)
    {
        IReadOnlyList<AdaptivePhysicalActorFiringMeasure> actors =
            flipperOrigin == "NotApplicable"
                ? PhysicalActors(histories, species)
                : PhysicalActors(histories, species, flipperOrigin);
        AdaptiveShotCountDistribution distribution =
            AdaptiveShotCountDistribution.Create(actors);
        int repeated = actors.Count(actor => actor.SuccessfulShotCount > 1);
        int firedAtLeastOnce = actors.Count(actor => actor.SuccessfulShotCount >= 1);
        int firedThenRepeated = actors.Count(actor =>
            actor.SuccessfulShotCount >= 2);
        int eligible = actors.Count(actor =>
            actor.EligibleFiringDecisionCount > 0);
        int zeroEligible = actors.Count(actor =>
            actor.EligibleFiringDecisionCount == 0);

        IReadOnlyList<AdaptiveActorFiringHistory> filtered =
            histories
                .Where(history => history.Species == species)
                .Where(history => flipperOrigin == "NotApplicable" ||
                    history.FlipperOrigin == flipperOrigin)
                .ToArray();
        IReadOnlyDictionary<string, int> terminationCounts =
            filtered
                .GroupBy(history => history.TerminationReason ?? "Unknown")
                .ToDictionary(
                    group => group.Key,
                    group => group.Count(),
                    StringComparer.Ordinal);

        return new(
            seed,
            level,
            species,
            flipperOrigin,
            actors.Count,
            eligible,
            zeroEligible,
            distribution,
            new(
                repeated,
                actors.Count,
                actors.Count == 0 ? null : repeated * 100.0 / actors.Count,
                firedThenRepeated,
                firedAtLeastOnce,
                firedAtLeastOnce == 0
                    ? null
                    : firedThenRepeated * 100.0 / firedAtLeastOnce),
            AdaptiveFiringTimingSummary.Create(filtered),
            terminationCounts);
    }

    public static AdaptivePairedFiringSummary CreatePairedRepeatFireSummary(
        IReadOnlyList<AdaptiveABPair> pairs,
        string species,
        string flipperOrigin,
        string? variantAId = null,
        string? variantBId = null)
    {
        ArgumentNullException.ThrowIfNull(pairs);
        List<AdaptiveFiringSeedDifference> differences = [];
        foreach (AdaptiveABPair pair in pairs)
        {
            AdaptiveFiringRunSummary a =
                CreateRunSummary(pair.Seed, pair.ResultA.FinalDisplayedLevel,
                    species, flipperOrigin, pair.ActorFiringHistoriesA);
            AdaptiveFiringRunSummary b =
                CreateRunSummary(pair.Seed, pair.ResultB.FinalDisplayedLevel,
                    species, flipperOrigin, pair.ActorFiringHistoriesB);
            double? metricA = a.RepeatFire.FiredThenRepeatedPercentage;
            double? metricB = b.RepeatFire.FiredThenRepeatedPercentage;
            differences.Add(new(
                pair.Seed,
                metricA,
                metricB,
                metricA is { } aValue && metricB is { } bValue
                    ? bValue - aValue
                    : null));
        }

        double[] defined = differences
            .Select(difference => difference.Difference)
            .OfType<double>()
            .ToArray();
        AdaptivePairedDifferenceStatistics statistics =
            CalculatePairedDifferenceStatistics(
                Array.ConvertAll(defined, value => (double?)value),
                samplingSeed: 0x5EED,
                resamples: 10_000);

        if (pairs.Count > 0)
        {
            variantAId ??= pairs[0].ResultA.VariantId;
            variantBId ??= pairs[0].ResultB.VariantId;
        }
        variantAId ??= "VariantA";
        variantBId ??= "VariantB";

        return new(
            species,
            flipperOrigin,
            "FiredAtLeastOnceThenFiredAgainPercentage",
            variantAId,
            variantBId,
            $"{variantBId}-Minus-{variantAId}",
            statistics.PairedSeedCount,
            statistics.MeanDifference,
            statistics.MedianDifference,
            statistics.StandardDeviationDifference,
            statistics.IqrDifference,
            statistics.Lower95PercentileBootstrap,
            statistics.Upper95PercentileBootstrap,
            Array.AsReadOnly(differences.ToArray()));
    }

    public static AdaptivePairedDifferenceStatistics
        CalculatePairedDifferenceStatistics(
            IReadOnlyList<double?> pairedDifferences,
            int samplingSeed,
            int resamples)
    {
        ArgumentNullException.ThrowIfNull(pairedDifferences);
        if (samplingSeed < 0)
            throw new ArgumentOutOfRangeException(nameof(samplingSeed));
        if (resamples < 1)
            throw new ArgumentOutOfRangeException(nameof(resamples));

        double[] defined = pairedDifferences
            .OfType<double>()
            .ToArray();
        if (defined.Length == 0)
        {
            return new(
                0,
                null,
                null,
                null,
                null,
                null,
                null);
        }

        double[] bootstrap = BootstrapPercentileDifferences(
            defined,
            samplingSeed,
            resamples);
        double[] ordered = defined.Order().ToArray();
        double[] orderedBootstrap = bootstrap.Order().ToArray();

        return new(
            defined.Length,
            AdaptiveFiringMean(defined),
            AdaptiveFiringMedian(ordered),
            AdaptiveFiringSampleStandardDeviation(defined),
            AdaptiveFiringIqr(ordered),
            AdaptiveFiringPercentile(orderedBootstrap, 0.025),
            AdaptiveFiringPercentile(orderedBootstrap, 0.975));
    }

    private static double[] BootstrapPercentileDifferences(
        IReadOnlyCollection<double> values,
        int samplingSeed,
        int resamples)
    {
        if (values.Count == 0)
            return [];
        if (resamples < 1)
            throw new ArgumentOutOfRangeException(nameof(resamples));
        double[] source = values.ToArray();
        Random random = new(samplingSeed);
        double[] result = new double[resamples];
        for (int sample = 0; sample < resamples; sample++)
        {
            double sum = 0;
            for (int index = 0; index < source.Length; index++)
                sum += source[random.Next(source.Length)];
            result[sample] = sum / source.Length;
        }
        return result;
    }

    private static double? AdaptiveFiringMean(IReadOnlyCollection<double> values) =>
        values.Count == 0 ? null : values.Average();

    private static double? AdaptiveFiringMedian(IReadOnlyCollection<double> ordered) =>
        ordered.Count == 0
            ? null
            : ordered.Count % 2 == 1
                ? ordered.ElementAt(ordered.Count / 2)
                : (ordered.ElementAt(ordered.Count / 2 - 1) +
                    ordered.ElementAt(ordered.Count / 2)) / 2.0;

    private static double? AdaptiveFiringSampleStandardDeviation(
        IReadOnlyCollection<double> values)
    {
        if (values.Count < 2)
            return null;
        double mean = values.Average();
        double sumSquared = values.Sum(value => (value - mean) * (value - mean));
        return Math.Sqrt(sumSquared / (values.Count - 1));
    }

    private static double? AdaptiveFiringIqr(IReadOnlyCollection<double> ordered) =>
        ordered.Count < 2
            ? null
            : AdaptiveFiringPercentile(ordered.ToArray(), 0.75) -
                AdaptiveFiringPercentile(ordered.ToArray(), 0.25);

    private static double AdaptiveFiringPercentile(
        IReadOnlyList<double> ordered,
        double percentile)
    {
        if (ordered.Count == 0)
            throw new ArgumentException("Percentile requires values.",
                nameof(ordered));
        double position = (ordered.Count - 1) * percentile;
        int lower = (int)Math.Floor(position);
        int upper = (int)Math.Ceiling(position);
        if (lower == upper)
            return ordered[lower];
        return ordered[lower] +
            (ordered[upper] - ordered[lower]) * (position - lower);
    }
}

public sealed record AdaptiveRunAggregate(
    int RequestedRuns,
    int GeneratedSeeds,
    int AttemptedRuns,
    int CompletedRuns,
    int GameOverRuns,
    int TimeoutRuns,
    int InfrastructureFailures,
    int MissingRuns,
    int TotalAccountedForRuns,
    double CompletedPercentage,
    double GameOverPercentage,
    double TimeoutPercentage,
    double? AverageTicks,
    int? MinimumTicks,
    int? MaximumTicks,
    double? MedianTicks,
    double? AverageScore,
    double? MedianScore,
    double? AverageLives,
    double? AverageDeathsPerRun,
    int TotalPlayerDeaths,
    int TotalSuperZapperActivations,
    int TotalSimulationTicks,
    TimeSpan TotalExperimentElapsed,
    double? AggregateSimulationThroughput)
{
    public static AdaptiveRunAggregate Create(
        AdaptiveRandomizedExperimentReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        IReadOnlyList<AdaptiveRunResult> valid =
            report.Runs
                .Where(run => run.ExecutionStatus ==
                    AdaptiveRunExecutionStatus.GameplayResult)
                .Select(run => run.Result)
                .Where(result => result is not null)
                .Cast<AdaptiveRunResult>()
                .ToArray();

        int count = valid.Count;
        int completed = valid.Count(result =>
            result.Outcome == AdaptiveRunOutcome.Completed);
        int gameOver = valid.Count(result =>
            result.Outcome == AdaptiveRunOutcome.GameOver);
        int timeout = valid.Count(result =>
            result.Outcome == AdaptiveRunOutcome.Timeout);
        int[] ticks = valid.Select(result => result.Ticks).ToArray();
        int[] scores = valid.Select(result => result.Score).ToArray();
        int simulationTicks = ticks.Sum();

        return new AdaptiveRunAggregate(
            report.RequestedRunCount,
            report.GeneratedSeedCount,
            report.AttemptedRunCount,
            completed,
            gameOver,
            timeout,
            report.InfrastructureFailureCount,
            report.MissingRunCount,
            report.TotalAccountedForRuns,
            count == 0 ? 0 : completed * 100.0 / count,
            count == 0 ? 0 : gameOver * 100.0 / count,
            count == 0 ? 0 : timeout * 100.0 / count,
            count == 0 ? null : ticks.Average(),
            count == 0 ? null : ticks.Min(),
            count == 0 ? null : ticks.Max(),
            Median(ticks),
            count == 0 ? null : valid.Average(result => result.Score),
            Median(scores),
            count == 0 ? null : valid.Average(result => result.FinalLives),
            count == 0 ? null :
                valid.Average(result => result.PlayerDeaths),
            valid.Sum(result => result.PlayerDeaths),
            valid.Sum(result => result.ZapperUsed ? 1 : 0),
            simulationTicks,
            report.Elapsed,
            report.Elapsed.TotalSeconds > 0
                ? simulationTicks / report.Elapsed.TotalSeconds
                : null);
    }

    private static double? Median(IReadOnlyCollection<int> values)
    {
        if (values.Count == 0)
            return null;
        int[] ordered = values.Order().ToArray();
        int middle = ordered.Length / 2;
        return ordered.Length % 2 == 1
            ? ordered[middle]
            : (ordered[middle - 1] + ordered[middle]) / 2.0;
    }
}

public sealed record AdaptiveRandomizedExperimentReport(
    AdaptiveRandomizedExperimentScenario Scenario,
    AdaptiveGeneratedSeedSet GeneratedSeeds,
    IReadOnlyList<AdaptiveRandomizedRunRecord> Runs,
    TimeSpan Elapsed,
    bool OverallTimeout)
{
    public int RequestedRunCount => Scenario.Sampling.RequestedRunCount;
    public int GeneratedSeedCount => GeneratedSeeds.GameplaySeeds.Count;
    public int AttemptedRunCount => Runs.Count;
    public int CompletedRunCount => Runs.Count(run =>
        run.Result?.Outcome == AdaptiveRunOutcome.Completed);
    public int GameOverRunCount => Runs.Count(run =>
        run.Result?.Outcome == AdaptiveRunOutcome.GameOver);
    public int TimeoutRunCount => Runs.Count(run =>
        run.Result?.Outcome == AdaptiveRunOutcome.Timeout);
    public int InfrastructureFailureCount => Runs.Count(run =>
        run.ExecutionStatus ==
        AdaptiveRunExecutionStatus.InfrastructureFailure);
    public int MissingRunCount =>
        Math.Max(0, RequestedRunCount - AttemptedRunCount);
    public int TotalAccountedForRuns =>
        AttemptedRunCount + MissingRunCount;
    public bool IsPartial =>
        OverallTimeout ||
        MissingRunCount > 0 ||
        InfrastructureFailureCount > 0;
}

public sealed class AdaptiveRandomizedExperimentRunner
{
    private readonly IAdaptivePlayerPolicy policy;

    public AdaptiveRandomizedExperimentRunner(
        IAdaptivePlayerPolicy policy)
    {
        this.policy = policy ??
            throw new ArgumentNullException(nameof(policy));
    }

    public AdaptiveRandomizedExperimentReport Run(
        AdaptiveRandomizedExperimentScenario scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        scenario.Validate();

        AdaptiveGeneratedSeedSet seedSet =
            AdaptiveGeneratedSeedSet.Generate(scenario.Sampling);
        List<AdaptiveRandomizedRunRecord> runs = [];
        Stopwatch experimentStopwatch = Stopwatch.StartNew();
        bool overallTimeout = false;

        foreach (int seed in seedSet.GameplaySeeds)
        {
            if (experimentStopwatch.Elapsed >
                scenario.ExperimentExecutionTimeout)
            {
                overallTimeout = true;
                break;
            }

            AdaptiveLevelScenario runScenario =
                scenario.BaseScenario with
                {
                    RandomSeed = seed
                };
            Stopwatch runStopwatch = Stopwatch.StartNew();
            try
            {
                AdaptiveActorEventObserver observer =
                    new();
                AdaptiveRunResult result =
                    new AdaptiveHeadlessRunHarness(
                        runScenario,
                        policy,
                        [observer]).Run();
                runStopwatch.Stop();
                if (runStopwatch.Elapsed >
                    scenario.PerRunExecutionTimeout)
                {
                    runs.Add(new AdaptiveRandomizedRunRecord(
                        seed,
                        AdaptiveRunExecutionStatus.InfrastructureFailure,
                        null,
                        observer.Events,
                        $"Per-run execution timeout exceeded: " +
                        $"{runStopwatch.Elapsed}.",
                        runStopwatch.Elapsed)
                    {
                        ActorFiringHistories = observer.ActorFiringHistories
                    });
                }
                else
                {
                    runs.Add(new AdaptiveRandomizedRunRecord(
                        seed,
                        AdaptiveRunExecutionStatus.GameplayResult,
                        result,
                        observer.Events,
                        null,
                        runStopwatch.Elapsed)
                    {
                        ActorFiringHistories = observer.ActorFiringHistories
                    });
                }
            }
            catch (Exception exception)
            {
                runStopwatch.Stop();
                runs.Add(new AdaptiveRandomizedRunRecord(
                    seed,
                    AdaptiveRunExecutionStatus.InfrastructureFailure,
                    null,
                    Array.Empty<AdaptiveActorEvent>(),
                    exception.GetType().Name + ": " +
                    exception.Message,
                    runStopwatch.Elapsed));
            }
        }

        experimentStopwatch.Stop();
        return new AdaptiveRandomizedExperimentReport(
            scenario,
            seedSet,
            Array.AsReadOnly(runs.ToArray()),
            experimentStopwatch.Elapsed,
            overallTimeout);
    }
}

[Collection("Level 2 tests")]
public sealed class HeadlessPlayerMilestone4Tests
{
    [Fact]
    public void FixedSamplingSeedReproducesOrderedGameplaySeeds()
    {
        AdaptiveSamplingConfiguration sampling =
            new(123456, 20);
        AdaptiveGeneratedSeedSet first =
            AdaptiveGeneratedSeedSet.Generate(sampling);
        AdaptiveGeneratedSeedSet second =
            AdaptiveGeneratedSeedSet.Generate(sampling);

        Assert.Equal(first.GameplaySeeds, second.GameplaySeeds);
        Assert.Equal(20, first.GameplaySeeds.Count);
        Assert.Equal(first.GameplaySeeds.Count,
            first.GameplaySeeds.Distinct().Count());
    }

    [Fact]
    public void DifferentSamplingSeedsProduceDifferentOrderedSequences()
    {
        AdaptiveGeneratedSeedSet first =
            AdaptiveGeneratedSeedSet.Generate(
                new AdaptiveSamplingConfiguration(100, 20));
        AdaptiveGeneratedSeedSet second =
            AdaptiveGeneratedSeedSet.Generate(
                new AdaptiveSamplingConfiguration(101, 20));

        Assert.NotEqual(first.GameplaySeeds, second.GameplaySeeds);
    }

    [Fact]
    public void InvalidSamplingAndRunCountsAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AdaptiveSamplingConfiguration(-1, 20).Validate());
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AdaptiveSamplingConfiguration(1, 0).Validate());
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AdaptiveSamplingConfiguration(
                1,
                AdaptiveSamplingConfiguration.MaximumRequestedRunCount + 1)
                .Validate());
    }

    [Fact]
    public void PilotTankerPairedStatisticsUseVariantBMinusVariantA()
    {
        double[] differences =
        [
            15.384615, 12.5, 11.111111, 0, 20, 0, 12.5, 12.5, 0, 30,
            22.222222, 20, 0, 16.666667, 0, 9.090909, 33.333333,
            14.285714, 14.285714, 28.571429
        ];

        AdaptivePairedDifferenceStatistics statistics =
            AdaptiveFiringAggregation.CalculatePairedDifferenceStatistics(
                Array.ConvertAll(differences, value => (double?)value),
                0x5EED,
                10_000);

        Assert.Equal(20, statistics.PairedSeedCount);
        Assert.Equal(13.6226, statistics.MeanDifference.GetValueOrDefault(), 3);
        Assert.Equal(13.3929, statistics.MedianDifference.GetValueOrDefault(), 3);
        Assert.Equal(10.2784,
            statistics.StandardDeviationDifference.GetValueOrDefault(), 3);
        Assert.Equal(13.1818, statistics.IqrDifference.GetValueOrDefault(), 3);
        Assert.Equal(9.2424,
            statistics.Lower95PercentileBootstrap.GetValueOrDefault(), 3);
        Assert.Equal(18.0066,
            statistics.Upper95PercentileBootstrap.GetValueOrDefault(), 3);
    }

    [Fact]
    public void PilotSpikerPairedStatisticsUseCorrectedBootstrap()
    {
        double[] differences =
        [
            20.123839, 16.742081, 37.5, 31.746032, 46.060606, 20,
            11.004785, 17.647059, 31.111111, 15, 31.25, 29.411765,
            -3.589744, -35.603715, 17.647059, 53.968254, -34.444444,
            15.073529, -15.873016, -19.607843
        ];

        AdaptivePairedDifferenceStatistics statistics =
            AdaptiveFiringAggregation.CalculatePairedDifferenceStatistics(
                Array.ConvertAll(differences, value => (double?)value),
                0x5EED,
                10_000);

        Assert.Equal(20, statistics.PairedSeedCount);
        Assert.Equal(14.2584, statistics.MeanDifference.GetValueOrDefault(), 3);
        Assert.Equal(17.6471, statistics.MedianDifference.GetValueOrDefault(), 3);
        Assert.Equal(24.6838,
            statistics.StandardDeviationDifference.GetValueOrDefault(), 3);
        Assert.Equal(23.7897, statistics.IqrDifference.GetValueOrDefault(), 3);
        Assert.Equal(3.4233,
            statistics.Lower95PercentileBootstrap.GetValueOrDefault(), 3);
        Assert.Equal(24.5121,
            statistics.Upper95PercentileBootstrap.GetValueOrDefault(), 3);
    }

    [Fact]
    public void PairedBootstrapIsReproducibleAndHandlesDirectionAndEdgeCases()
    {
        double?[] positive = [10.0, 20.0];
        double?[] negative = [-10.0, -20.0];
        double?[] zero = [0.0, 0.0];
        double?[] missing = [null];

        AdaptivePairedDifferenceStatistics first =
            AdaptiveFiringAggregation.CalculatePairedDifferenceStatistics(
                positive, 0x5EED, 10_000);
        AdaptivePairedDifferenceStatistics repeated =
            AdaptiveFiringAggregation.CalculatePairedDifferenceStatistics(
                positive, 0x5EED, 10_000);
        AdaptivePairedDifferenceStatistics reversed =
            AdaptiveFiringAggregation.CalculatePairedDifferenceStatistics(
                negative, 0x5EED, 10_000);
        AdaptivePairedDifferenceStatistics single =
            AdaptiveFiringAggregation.CalculatePairedDifferenceStatistics(
                zero, 0x5EED, 10_000);
        AdaptivePairedDifferenceStatistics noData =
            AdaptiveFiringAggregation.CalculatePairedDifferenceStatistics(
                missing, 0x5EED, 10_000);

        Assert.Equal(first.Lower95PercentileBootstrap,
            repeated.Lower95PercentileBootstrap);
        Assert.Equal(first.Upper95PercentileBootstrap,
            repeated.Upper95PercentileBootstrap);
        Assert.True(first.MeanDifference > 0);
        Assert.True(reversed.MeanDifference < 0);
        Assert.True(first.Lower95PercentileBootstrap <=
            first.Upper95PercentileBootstrap);
        Assert.Equal(0.0, single.MeanDifference);
        Assert.Equal(0.0, single.Lower95PercentileBootstrap);
        Assert.Equal(0.0, single.Upper95PercentileBootstrap);
        Assert.Equal(0, noData.PairedSeedCount);
        Assert.Null(noData.Lower95PercentileBootstrap);
        Assert.Null(noData.Upper95PercentileBootstrap);
    }

    [Fact]
    public void PairedSummaryMetadataPreservesExplicitReversedVariantOrder()
    {
        AdaptivePairedFiringSummary summary =
            AdaptiveFiringAggregation.CreatePairedRepeatFireSummary(
                Array.Empty<AdaptiveABPair>(),
                "Tanker",
                "NotApplicable",
                "27.34375Hz",
                "20Hz");

        Assert.Equal("27.34375Hz", summary.VariantAId);
        Assert.Equal("20Hz", summary.VariantBId);
        Assert.Equal("20Hz-Minus-27.34375Hz",
            summary.DifferenceDirection);
    }

    [Fact]
    public void FiringDistributionUsesExplicitShotAndRepeatDenominators()
    {
        AdaptiveActorFiringHistory[] histories =
        [
            CreateFiringHistory("Tanker-0-Lifetime-0", "Tanker-0", "Tanker",
                100, 150, [], 0),
            CreateFiringHistory("Tanker-1-Lifetime-0", "Tanker-1", "Tanker",
                100, 151, [120], 1),
            CreateFiringHistory("Tanker-2-Lifetime-0", "Tanker-2", "Tanker",
                100, 152, [120, 140], 2),
            CreateFiringHistory("Tanker-3-Lifetime-0", "Tanker-3", "Tanker",
                100, 153, [110, 120, 130], 3)
        ];

        AdaptiveFiringRunSummary summary =
            AdaptiveFiringAggregation.CreateRunSummary(
                4225, 7, "Tanker", "NotApplicable", histories);

        Assert.Equal(4, summary.PhysicalActorDenominator);
        Assert.Equal(3, summary.EligibleActorDenominator);
        Assert.Equal(1, summary.ZeroVerifiedEligibleOpportunityActors);
        Assert.Equal(1, summary.ShotDistribution.ZeroSuccessfulShots);
        Assert.Equal(1, summary.ShotDistribution.OneSuccessfulShot);
        Assert.Equal(1, summary.ShotDistribution.TwoSuccessfulShots);
        Assert.Equal(1, summary.ShotDistribution.ThreeOrMoreSuccessfulShots);
        Assert.Equal(4, summary.ShotDistribution.Denominator);
        Assert.Equal(2, summary.RepeatFire.MoreThanOneNumerator);
        Assert.Equal(4, summary.RepeatFire.MoreThanOneDenominator);
        Assert.Equal(50.0, summary.RepeatFire.MoreThanOnePercentage);
        Assert.Equal(2, summary.RepeatFire.FiredThenRepeatedNumerator);
        Assert.Equal(3, summary.RepeatFire.FiredThenRepeatedDenominator);
        Assert.Equal(66.66666666666666,
            summary.RepeatFire.FiredThenRepeatedPercentage.GetValueOrDefault(),
            6);
        Assert.Equal(3, summary.Timing.InterShotIntervals.Count);
    }

    [Fact]
    public void AggregateSyntheticFixtureUsesAllGameplayOutcomes()
    {
        AdaptiveRandomizedExperimentScenario scenario =
            CreateScenario(123, 3);
        AdaptiveGeneratedSeedSet seeds =
            AdaptiveGeneratedSeedSet.Generate(scenario.Sampling);
        AdaptiveRandomizedRunRecord[] runs =
        [
            CreateGameplayRecord(10, AdaptiveRunOutcome.Completed, 100,
                2, 100, 1),
            CreateGameplayRecord(20, AdaptiveRunOutcome.GameOver, 200,
                0, 50, 2),
            CreateGameplayRecord(30, AdaptiveRunOutcome.Timeout, 300,
                1, 25, 0)
        ];
        AdaptiveRandomizedExperimentReport report =
            new(scenario, seeds, runs, TimeSpan.FromSeconds(3), false);
        AdaptiveRunAggregate aggregate =
            AdaptiveRunAggregate.Create(report);

        Assert.Equal(3, aggregate.TotalAccountedForRuns);
        Assert.Equal(1, aggregate.CompletedRuns);
        Assert.Equal(1, aggregate.GameOverRuns);
        Assert.Equal(1, aggregate.TimeoutRuns);
        Assert.Equal(200.0, aggregate.AverageTicks.GetValueOrDefault());
        Assert.Equal(100, aggregate.MinimumTicks.GetValueOrDefault());
        Assert.Equal(300, aggregate.MaximumTicks.GetValueOrDefault());
        Assert.Equal(200.0, aggregate.MedianTicks.GetValueOrDefault());
        Assert.Equal(58.333333333333336,
            aggregate.AverageScore.GetValueOrDefault(), 6);
        Assert.Equal(100.0 / 3.0,
            aggregate.CompletedPercentage, 6);
        Assert.Equal(3, aggregate.TotalPlayerDeaths);
    }

    [Fact]
    public void EmptyAggregateReportsUnavailableSamplesAndZeroPercentages()
    {
        AdaptiveRandomizedExperimentScenario scenario =
            CreateScenario(123, 2);
        AdaptiveRandomizedExperimentReport report =
            new(
                scenario,
                AdaptiveGeneratedSeedSet.Generate(scenario.Sampling),
                [
                    new AdaptiveRandomizedRunRecord(
                        1,
                        AdaptiveRunExecutionStatus.InfrastructureFailure,
                        null,
                        Array.Empty<AdaptiveActorEvent>(),
                        "Synthetic failure",
                        TimeSpan.Zero)
                ],
                TimeSpan.FromSeconds(1),
                false);

        AdaptiveRunAggregate aggregate =
            AdaptiveRunAggregate.Create(report);

        Assert.Null(aggregate.AverageTicks);
        Assert.Null(aggregate.MedianTicks);
        Assert.Null(aggregate.AverageScore);
        Assert.Equal(0, aggregate.CompletedPercentage);
        Assert.Equal(1, aggregate.InfrastructureFailures);
        Assert.Equal(2, aggregate.TotalAccountedForRuns);
    }

    [Fact]
    public void IdenticalExperimentsReproduceSeedsOutcomesAndGameplayAggregates()
    {
        AdaptiveRandomizedExperimentScenario scenario =
            CreateScenario(424242, 4);
        AdaptiveRandomizedExperimentRunner runner =
            new(new CompletionFocusedLevel1Policy());

        AdaptiveRandomizedExperimentReport first = runner.Run(scenario);
        AdaptiveRandomizedExperimentReport second = runner.Run(scenario);

        Assert.Equal(first.GeneratedSeeds.GameplaySeeds,
            second.GeneratedSeeds.GameplaySeeds);
        Assert.Equal(
            first.Runs.Select(NormalizedGameplayResult),
            second.Runs.Select(NormalizedGameplayResult));

        AdaptiveRunAggregate firstAggregate =
            AdaptiveRunAggregate.Create(first);
        AdaptiveRunAggregate secondAggregate =
            AdaptiveRunAggregate.Create(second);
        Assert.Equal(firstAggregate.CompletedRuns,
            secondAggregate.CompletedRuns);
        Assert.Equal(firstAggregate.GameOverRuns,
            secondAggregate.GameOverRuns);
        Assert.Equal(firstAggregate.TimeoutRuns,
            secondAggregate.TimeoutRuns);
        Assert.Equal(firstAggregate.AverageTicks,
            secondAggregate.AverageTicks);
        Assert.Equal(firstAggregate.AverageScore,
            secondAggregate.AverageScore);
    }

    [Fact]
    public void SelectedGeneratedRunReproducesIndependently()
    {
        AdaptiveRandomizedExperimentScenario scenario =
            CreateScenario(8080, 4);
        AdaptiveRandomizedExperimentReport experiment =
            new AdaptiveRandomizedExperimentRunner(
                new CompletionFocusedLevel1Policy()).Run(scenario);
        AdaptiveRandomizedRunRecord selected =
            Assert.Single(experiment.Runs
                .Where(run =>
                    run.ExecutionStatus ==
                    AdaptiveRunExecutionStatus.GameplayResult)
                .Take(1));
        Assert.NotNull(selected.Result);

        AdaptiveRunResult replay =
            new AdaptiveHeadlessRunHarness(
                scenario.BaseScenario with
                {
                    RandomSeed = selected.Seed
                },
                new CompletionFocusedLevel1Policy()).Run();

        Assert.Equal(selected.Result.Outcome, replay.Outcome);
        Assert.Equal(selected.Result.Ticks, replay.Ticks);
        Assert.Equal(selected.Result.FinalLives, replay.FinalLives);
        Assert.Equal(selected.Result.Score, replay.Score);
        Assert.Equal(selected.Result.FinalState, replay.FinalState);
        Assert.Equal(selected.Result.FinalDisplayedLevel,
            replay.FinalDisplayedLevel);
    }

    [Fact]
    public void CompletePopulationAccountingCountsEveryRequestedRun()
    {
        AdaptiveRandomizedExperimentScenario scenario =
            CreateScenario(1234, 3);
        AdaptiveRandomizedExperimentReport report =
            new(
                scenario,
                AdaptiveGeneratedSeedSet.Generate(scenario.Sampling),
                [
                    CreateGameplayRecord(1, AdaptiveRunOutcome.Completed,
                        100, 2, 100, 0),
                    CreateGameplayRecord(2, AdaptiveRunOutcome.GameOver,
                        200, 0, 50, 1),
                    CreateGameplayRecord(3, AdaptiveRunOutcome.Timeout,
                        300, 1, 25, 0)
                ],
                TimeSpan.FromSeconds(1),
                false);

        Assert.Equal(3, report.RequestedRunCount);
        Assert.Equal(3, report.GeneratedSeedCount);
        Assert.Equal(3, report.AttemptedRunCount);
        Assert.Equal(3, report.CompletedRunCount +
            report.GameOverRunCount + report.TimeoutRunCount);
        Assert.Equal(3, report.TotalAccountedForRuns);
        Assert.False(report.IsPartial);
    }

    [Fact]
    public void SmallRandomizedLevel1SampleRemainsBounded()
    {
        AdaptiveRandomizedExperimentScenario scenario =
            CreateScenario(20261214, 20);
        AdaptiveRandomizedExperimentReport report =
            new AdaptiveRandomizedExperimentRunner(
                new CompletionFocusedLevel1Policy()).Run(scenario);

        Assert.Equal(20, report.RequestedRunCount);
        Assert.Equal(20, report.GeneratedSeedCount);
        Assert.Equal(
            report.AttemptedRunCount +
            report.InfrastructureFailureCount,
            report.AttemptedRunCount);
        Assert.Equal(report.RequestedRunCount,
            report.TotalAccountedForRuns);
        AdaptiveRunAggregate aggregate =
            AdaptiveRunAggregate.Create(report);
        Console.WriteLine(
            $"Randomized sample: samplingSeed={scenario.Sampling.SamplingSeed}; " +
            $"requested={report.RequestedRunCount}; generated={report.GeneratedSeedCount}; " +
            $"attempted={report.AttemptedRunCount}; completed={report.CompletedRunCount}; " +
            $"gameOver={report.GameOverRunCount}; timeout={report.TimeoutRunCount}; " +
            $"failures={report.InfrastructureFailureCount}; elapsed={report.Elapsed}; " +
            $"seeds=[{string.Join(",", report.GeneratedSeeds.GameplaySeeds)}]; " +
            $"avgTicks={aggregate.AverageTicks:0.###}; minTicks={aggregate.MinimumTicks}; " +
            $"maxTicks={aggregate.MaximumTicks}; medianTicks={aggregate.MedianTicks:0.###}; " +
            $"avgScore={aggregate.AverageScore:0.###}; medianScore={aggregate.MedianScore:0.###}; " +
            $"avgLives={aggregate.AverageLives:0.###}; deaths={aggregate.TotalPlayerDeaths}; " +
            $"avgDeaths={aggregate.AverageDeathsPerRun:0.###}; " +
            $"zapper={aggregate.TotalSuperZapperActivations}; " +
            $"totalTicks={aggregate.TotalSimulationTicks}; " +
            $"throughput={aggregate.AggregateSimulationThroughput:0.###}.");
    }

    [Fact]
    public void FixedSeedBankAnd4225FixtureRemainAvailable()
    {
        Assert.Equal(4225,
            AdaptiveFixedSeedBank.Entries[0].Seed);
        AdaptiveRunResult completion =
            new AdaptiveHeadlessRunHarness(
                AdaptiveFixedSeedBank.Entries[0].Scenario,
                new CompletionFocusedLevel1Policy()).Run();
        Assert.Equal(AdaptiveRunOutcome.Completed,
            completion.Outcome);

        AdaptiveFixedSeedRun difficult =
            AdaptiveFixedSeedBank.CreateRunner(
                new CompletionFocusedLevel1Policy()).RunAll()
                .Single(run => run.Entry.Seed == 1981);
        Assert.Equal(AdaptiveRunOutcome.GameOver,
            difficult.Result.Outcome);
    }

    [Fact]
    public void GeneratedSeedsAreRetainedInEveryRunRecord()
    {
        AdaptiveRandomizedExperimentScenario scenario =
            CreateScenario(7777, 3);
        AdaptiveRandomizedExperimentReport report =
            new AdaptiveRandomizedExperimentRunner(
                new CompletionFocusedLevel1Policy()).Run(scenario);

        Assert.Equal(
            report.GeneratedSeeds.GameplaySeeds,
            report.Runs.Select(run => run.Seed));
        Assert.All(report.Runs, run =>
            Assert.Contains(run.Seed,
                report.GeneratedSeeds.GameplaySeeds));
    }

    [Fact]
    public void PartialInfrastructureReportIsNotCountedAsGameplayOutcome()
    {
        AdaptiveRandomizedExperimentScenario scenario =
            CreateScenario(8888, 2);
        AdaptiveRandomizedExperimentReport report =
            new(
                scenario,
                AdaptiveGeneratedSeedSet.Generate(scenario.Sampling),
                [
                    new AdaptiveRandomizedRunRecord(
                        10,
                        AdaptiveRunExecutionStatus.InfrastructureFailure,
                        null,
                        Array.Empty<AdaptiveActorEvent>(),
                        "Synthetic infrastructure failure",
                        TimeSpan.FromMilliseconds(1))
                ],
                TimeSpan.FromMilliseconds(1),
                false);

        Assert.True(report.IsPartial);
        Assert.Equal(1, report.InfrastructureFailureCount);
        Assert.Equal(1, report.MissingRunCount);
        Assert.Equal(2, report.TotalAccountedForRuns);
        AdaptiveRunAggregate aggregate =
            AdaptiveRunAggregate.Create(report);
        Assert.Equal(0, aggregate.CompletedRuns);
        Assert.Equal(0, aggregate.GameOverRuns);
        Assert.Equal(0, aggregate.TimeoutRuns);
        Assert.Equal(0, aggregate.CompletedPercentage);
    }

    [Fact]
    public void GeneratedSeedSetCanBePairedAcrossABVariants()
    {
        AdaptiveGeneratedSeedSet seeds =
            AdaptiveGeneratedSeedSet.Generate(
                new AdaptiveSamplingConfiguration(5150, 2));
        AdaptiveABVariant variantA =
            new(
                "A",
                "EnemyFiringOpportunityHz",
                "27.34375",
                scenario => scenario with
                {
                    EnemyFiringOpportunityHz = 27.34375
                });
        AdaptiveABVariant variantB =
            new(
                "B",
                "EnemyFiringOpportunityHz",
                "20",
                scenario => scenario with
                {
                    EnemyFiringOpportunityHz = 20.0
                });

        IReadOnlyList<AdaptiveABPair> pairs =
            new AdaptiveABExperimentRunner().Run(
                seeds.GameplaySeeds,
                AdaptiveFixedSeedBank.Entries[0].Scenario,
                new CompletionFocusedLevel1Policy(),
                variantA,
                variantB);

        Assert.Equal(seeds.GameplaySeeds,
            pairs.Select(pair => pair.Seed));
        Assert.All(pairs, pair =>
            Assert.Equal(pair.ResultA.Seed, pair.ResultB.Seed));
    }

    private static AdaptiveActorFiringHistory CreateFiringHistory(
        string actorId,
        string physicalActorId,
        string species,
        int firstTick,
        int endTick,
        IReadOnlyList<int> shotTicks,
        int eligibleOpportunityCount)
    {
        List<int> intervals = [];
        for (int index = 1; index < shotTicks.Count; index++)
            intervals.Add(shotTicks[index] - shotTicks[index - 1]);
        return new(
            actorId,
            physicalActorId,
            species,
            null,
            Array.AsReadOnly(shotTicks.ToArray()),
            Array.AsReadOnly(intervals.ToArray()),
            "ReachedRim",
            false,
            true,
            true,
            false)
        {
            FlipperOrigin = "NotApplicable",
            FirstObservedTick = firstTick,
            LifetimeEndTick = endTick,
            EligibleFiringDecisionCount = eligibleOpportunityCount
        };
    }

    private static AdaptiveRandomizedExperimentScenario CreateScenario(
        int samplingSeed,
        int runCount) =>
        new(
            AdaptiveFixedSeedBank.Entries[0].Scenario,
            new AdaptiveSamplingConfiguration(samplingSeed, runCount),
            TimeSpan.FromSeconds(10),
            TimeSpan.FromSeconds(300));

    private static AdaptiveRandomizedRunRecord CreateGameplayRecord(
        int seed,
        AdaptiveRunOutcome outcome,
        int ticks,
        int lives,
        int score,
        int deaths) =>
        new(
            seed,
            AdaptiveRunExecutionStatus.GameplayResult,
            new AdaptiveRunResult(
                seed,
                1,
                outcome,
                ticks,
                lives,
                score,
                LevelState.Approach,
                outcome == AdaptiveRunOutcome.Completed ? 2 : 1,
                false,
                0,
                0,
                0,
                TimeSpan.FromMilliseconds(ticks),
                60.0)
            {
                PlayerDeaths = deaths
            },
            Array.Empty<AdaptiveActorEvent>(),
            null,
            TimeSpan.FromMilliseconds(ticks));

    private static string NormalizedGameplayResult(
        AdaptiveRandomizedRunRecord record) =>
        record.Result is null
            ? $"Infrastructure:{record.InfrastructureError}"
            : $"{record.Seed}:{record.Result.Outcome}:{record.Result.Ticks}:" +
              $"{record.Result.FinalLives}:{record.Result.Score}:" +
              $"{record.Result.FinalState}:{record.Result.FinalDisplayedLevel}:" +
              $"{record.Result.PlayerDeaths}";
}
