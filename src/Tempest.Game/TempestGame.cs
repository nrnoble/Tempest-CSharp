using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Systems;
using Tempest.Game.Rendering;
using Tempest.Game.Debug;

namespace Tempest.Game;

public sealed record Level14TankerFiringDecision(
    int SimulationUpdate,
    int ActorIdentity,
    int Lane,
    float Height,
    int ActiveEnemyShotCount,
    float? RequestedHoldoffMilliseconds,
    int EffectiveHoldoffUpdates,
    int RemainingRecharge,
    int Threshold,
    int RandomValue,
    bool ProbabilityPass,
    bool CapacityPass,
    bool ShotCreated);

/// <summary>
/// Owns the fixed 60 Hz gameplay simulation: player, shots, enemies, collision order,
/// death/reset handling and wave accounting. It has no rendering dependencies; the
/// renderer only reads the public state exposed here.
/// </summary>
/// <remarks>
/// Normal play progresses through the terminal Level 23 production configuration. Direct Level 2/3/4
/// access, the Level 3 geometry diagnostic, the configuration-based headless Level 3 mixed model,
/// and the Spiker, Tanker, Fuseball and Pulsar scenarios are development-only. Natural production
/// Flippers use a separate arcade-style firing phase; enemy bullets retain the existing accounting,
/// collision and travel paths.
/// </remarks>
public sealed class TempestGame
{
    public const int SimulationUpdatesPerSecond = 60;
    public const double SimulationStepSeconds = 1.0 / SimulationUpdatesPerSecond;
    // Length of the death sequence in simulation updates; a life is deducted on the last one.
    public const int PlayerDeathTicks = 60;
    // PROJECT APPROXIMATION: ROM shares this message with attract/credit prompts and sets no
    // Game Over-only hold duration for the simplified one-player flow.
    public const int GameOverTextDurationTicks = 120;
    internal const float PlayerSpeed = 0.05f;
    private const float SpinnerSensitivity = 0.0125f;
    internal const float TestPlayerSpinnerSensitivity = SpinnerSensitivity;
    internal const int MaximumShots = 10;
    private const int MaximumActiveProductionFlippers = 4;
    internal const int PlayerShotCooldownTicks = 3;
    private const int EnemyShotAnimationTicksPerFrame = 4;
    private const int EnemyShotAnimationFrameCount = 4;
    internal const float MinimumLevel7SpikerSpeedOverride =
        GameplayStartupConfiguration.MinimumLevel7SpikerSpeedOverride;
    internal const float MaximumLevel7SpikerSpeedOverride =
        GameplayStartupConfiguration.MaximumLevel7SpikerSpeedOverride;
    internal const float MinimumLevel9SpikerSpeedOverride =
        GameplayStartupConfiguration.MinimumLevel9SpikerSpeedOverride;
    internal const float MaximumLevel9SpikerSpeedOverride =
        GameplayStartupConfiguration.MaximumLevel9SpikerSpeedOverride;
    // $30 maps to Height 342.86 when arcade $F0/$10 map to project entry/rim 0/400; 343 is the
    // nearest integer C# shooter cutoff, not an exact conversion of the ROM's along coordinate.
    private const int MaximumEnemyFiringHeight = EnemyFiringGovernor.MaximumFiringHeight;
    private readonly List<Shot> shots = [];
    private readonly List<EnemyBullet> enemyBullets = [];
    private readonly List<Flipper> flippers = [];
    // Cargo released by a player shot waits here so the same shot and the same update cannot affect it.
    private readonly List<Flipper> shotReleasedCargoPendingActivation = [];
    private readonly List<Fuseball> shotReleasedFuseballCargoPendingActivation = [];
    private readonly List<Pulsar> shotReleasedPulsarCargoPendingActivation = [];
    private readonly List<Spiker> spikers = [];
    private readonly List<Tanker> tankers = [];
    private readonly List<Fuseball> fuseballs = [];
    private readonly List<Pulsar> pulsars = [];
    private readonly Dictionary<int, Level3OriginalType> pendingPulsarAdmissions = [];
    private readonly List<FuseballScorePopup> fuseballScorePopups = [];
    private readonly EnemyDestructionEffectPool enemyDestructionEffects = new();
    // Incitti resolves shot collisions in object-creation order, not nearest depth, so development
    // scenarios record spawn order here. Spikes survive life loss; enemies and bullets do not.
    private readonly List<object> developmentCollisionOrder = [];
    // Tanker scenario ledger. Original wave slots and Tanker cargo units are tracked separately;
    // this development scenario adds cargo on top of the configured original supply.
    // Rim-cleared identities are separate outcomes from kills; unresolved IDs survive life loss,
    // while runtime enemy objects do not.
    private readonly HashSet<int> unresolvedOriginalSlots = [];
    private readonly HashSet<int> destroyedOriginalSlots = [];
    private readonly HashSet<int> escapedOriginalSlots = [];
    private readonly HashSet<int> rimClearedOriginalSlots = [];
    private readonly HashSet<int> unresolvedCargoUnits = [];
    private readonly HashSet<int> resolvedCargoUnits = [];
    private readonly HashSet<int> rimClearedCargoUnits = [];
    // Identity-scoped policy survives life reconstruction; route counters remain on each Flipper.
    private readonly Dictionary<int, int> level7DeepCargoDirections = [];
    private readonly Random random;
    private readonly int startingLives;
    private readonly double rimSpeedMultiplier;
    private readonly float? level7SpikerSpeedOverride;
    private readonly float? level9SpikerSpeedOverride;
    private readonly StartingLevelCompletionBonus? startingLevelCompletionBonus;
    // Optional development boundary; ordinary gameplay leaves this null and follows the campaign.
    private readonly int? terminalDisplayedLevel;
    private IAudioEvents audioEvents;
    // New-game restarts target the original selection even after natural progression changes the active Level.
    private readonly LevelConfiguration launchConfiguration;
    // Development scenarios stay terminal even when their runtime uses the Level 1 configuration identity.
    private readonly bool naturalProgressionEnabled;
    private readonly bool spikerDevelopmentWave;
    private readonly bool enemyBulletsTest;
    private readonly bool tankerTest;
    private readonly bool level3Test;
    private readonly bool level4Test;
    private readonly bool level6Test;
    private readonly bool level7Test;
    private readonly bool level3GeometryTest;
    private readonly bool invincible;
    private Level? currentLevel;
    private int pulsePhase;
    private bool pulsarAudioActive;
    private bool pulsarCycleInitialized;
    private bool pulsarSafeCycleStartsNow;
    private int productionPulseUpdatesRemaining;
    private PulsarTimingOscillator? productionPulsarTimingOscillator;
    private readonly int? pulsarCycleUpdatesOverride;
    private readonly int? pulsarHazardUpdatesOverride;
    private readonly float pulsarPulseAudioRate;
    private readonly bool pulsarDiagnosticSession;
    private readonly bool level14RomEnemyFiring;
    private readonly int level14EnemyShotHoldoffUpdates;
    private readonly float? level14EnemyShotHoldoffRequestedMilliseconds;
    private readonly Queue<Level14TankerFiringDecision> level14TankerFiringTelemetry = new();
    private List<EnemyActorTelemetryEvent>? enemyActorTelemetryEvents;
    private Dictionary<EnemyBullet, Enemy>? playerDeathProjectileSources;
    private List<PlayerShotProjectileInterceptionDiagnostic>?
        playerShotProjectileInterceptions;
    private readonly EnemyFiringOpportunityScheduler enemyFiringOpportunityScheduler;
    private bool enemyFiringOpportunityReady;
    private float pulseZh;
    private int enemyShotAnimationSteps;
    private int fuseballAnimationTicks;
    private int nextCargoUnitId;
    private int shotTimer = 4;
    private int simulationUpdate;
    private long totalGameTimeSimulationTicks;
    private long totalLevelTimeSimulationTicks;
    private int exitDelayTicks;
    private int gameOverPresentationElapsedTicks;
    private int gameOverDisplayTimeCounter;

    public Player Player { get; }
    public Level CurrentLevel => currentLevel ??
        throw new InvalidOperationException("The current Level has not been initialized.");
    public PlayerDeathPresentation DeathPresentation { get; } = new(PlayerDeathTicks);
    public GameOverVectorBurstSequence GameOverEffect { get; }
    public int GameOverPresentationElapsedTicks => gameOverPresentationElapsedTicks;
    public bool GameOverMessageVisible => State == LevelState.GameOverPresentation &&
        (gameOverDisplayTimeCounter & 0x20) != 0;
    // The model controls rendering only; logical enemies stay frozen for existing reconstruction.
    public float EnemyRetractionProgress => State == LevelState.PlayerDying
        ? DeathPresentation.EnemyRetractionProgress
        : 0;
    public ScoreSystem Score { get; }
    public BonusLifeTubeColorAnimation BonusLifeTubeColorAnimation { get; } = new();
    public StartingLevelCompletionBonus? StartingLevelCompletionBonus =>
        startingLevelCompletionBonus;
    public SuperZapperSystem SuperZapper { get; } = new();
    public IReadOnlyList<Shot> Shots => shots;
    internal bool CanPlayerFire =>
        shotTimer >= PlayerShotCooldownTicks && shots.Count < MaximumShots;
    internal bool PlayerShotCapacityAvailable => shots.Count < MaximumShots;
    internal int PlayerShotReloadTicksRemaining =>
        Math.Max(0, PlayerShotCooldownTicks - shotTimer);
    internal IReadOnlyList<int> PredictEnemyFiringOpportunityUpdates(
        int horizonUpdates) =>
        enemyFiringOpportunityScheduler.PredictFutureOpportunityUpdates(
            horizonUpdates);
    internal int GetDevelopmentCollisionOrder(object target) =>
        developmentCollisionOrder.IndexOf(target);
    internal IReadOnlyDictionary<Enemy, int>
        PredictSuperZapperDestructionDelays()
    {
        if (SuperZapper.ChargesRemaining <= 0)
            return new Dictionary<Enemy, int>();

        IReadOnlyList<Enemy> sourceOrder =
            GetZapperSourceOrder().ToArray();
        if (SuperZapper.ChargesRemaining == 1)
        {
            Enemy? selected = SuperZapperSystem.SelectTarget(
                sourceOrder,
                Player.EdgeIndex,
                CurrentLevel.Definition.Points.Count,
                CurrentLevel.Continuous);
            return selected is null
                ? new Dictionary<Enemy, int>()
                : new Dictionary<Enemy, int>
                {
                    [selected] =
                        SuperZapperSystem.FirstDestructionDelayUpdates
                };
        }

        Dictionary<Enemy, int> delays =
            new(ReferenceEqualityComparer.Instance);
        int delay = SuperZapperSystem.FirstDestructionDelayUpdates;
        foreach (Enemy enemy in sourceOrder)
        {
            if (!SuperZapperSystem.IsEligibleTarget(enemy))
                continue;
            delays[enemy] = delay;
            delay += SuperZapperSystem.AdditionalTargetDelayUpdates;
        }
        return delays;
    }
    public IReadOnlyList<EnemyBullet> EnemyBullets => enemyBullets;
    public IReadOnlyList<Flipper> Flippers => flippers;
    public IReadOnlyList<Egg> Eggs => CurrentLevel.Eggs;
    public IReadOnlyList<Spiker> Spikers => spikers;
    public IReadOnlyList<Tanker> Tankers => tankers;
    public IReadOnlyList<Fuseball> Fuseballs => fuseballs;
    public IReadOnlyList<Pulsar> Pulsars => pulsars;
    public IReadOnlyList<FuseballScorePopup> FuseballScorePopups => fuseballScorePopups;
    public IReadOnlyList<EnemyDestructionEffect> EnemyDestructionEffects =>
        enemyDestructionEffects.Slots;
    public bool FuseballTest { get; }
    public bool PulsarTest { get; }
    public bool Level2Test { get; }
    public bool Level3Test => level3Test;
    public bool Level4Test => level4Test;
    public bool Level6Test => level6Test;
    public bool Level7Test => level7Test;
    public bool Level3GeometryTest => level3GeometryTest;
    // DEVELOPMENT ONLY: suppresses enemy destruction consequences without changing enemy detection.
    public bool Invincible => invincible;
    // DEVELOPMENT ONLY: opt-in Level 14 ROM-shaped Tanker firing governor.
    public bool Level14RomEnemyFiring => level14RomEnemyFiring;
    public float? Level14EnemyShotHoldoffRequestedMilliseconds =>
        level14EnemyShotHoldoffRequestedMilliseconds;
    public int Level14EnemyShotHoldoffUpdates => level14EnemyShotHoldoffUpdates;
    public double EnemyFiringOpportunityHz => enemyFiringOpportunityScheduler.OpportunityHz;
    public IReadOnlyCollection<Level14TankerFiringDecision>
        Level14TankerFiringTelemetry => level14TankerFiringTelemetry;
    internal IReadOnlyList<EnemyActorTelemetryEvent> EnemyActorTelemetryEvents =>
        enemyActorTelemetryEvents ??
        (IReadOnlyList<EnemyActorTelemetryEvent>)Array.Empty<EnemyActorTelemetryEvent>();
    internal PlayerDeathCauseDiagnostic? LastPlayerDeathCause { get; private set; }
    internal long PlayerDeathCauseSequence { get; private set; }
    internal IReadOnlyList<PlayerShotProjectileInterceptionDiagnostic>
        PlayerShotProjectileInterceptions =>
        playerShotProjectileInterceptions ??
        (IReadOnlyList<PlayerShotProjectileInterceptionDiagnostic>)
        Array.Empty<PlayerShotProjectileInterceptionDiagnostic>();
    public bool NaturalProgressionEnabled => naturalProgressionEnabled;
    public int? TerminalDisplayedLevel => terminalDisplayedLevel;
    internal int SimulationUpdate => simulationUpdate;
    public long TotalGameTimeSimulationTicks => totalGameTimeSimulationTicks;
    public string TotalGameTime =>
        SimulationTimeFormatter.FormatHhMmSs(
            totalGameTimeSimulationTicks,
            SimulationUpdatesPerSecond);
    public long TotalLevelTimeSimulationTicks => totalLevelTimeSimulationTicks;
    public string TotalLevelTime =>
        SimulationTimeFormatter.FormatHhMmSs(
            totalLevelTimeSimulationTicks,
            SimulationUpdatesPerSecond);
    public LevelApproach? CurrentApproach { get; private set; }
    public TransitionStarfield? CurrentTransitionStarfield { get; private set; }
    public bool HurryUp { get; private set; }
    public int PulsePhase => pulsePhase;
    public int PulsarCycleUpdates =>
        pulsarCycleUpdatesOverride ??
        CurrentLevel.Configuration.PulsarBehavior?.CycleUpdates ??
        productionPulsarTimingOscillator?.RepresentativeCycleUpdates ??
        DebugController.PulsarCycleBaselineUpdates;
    public int PulsarHazardUpdates =>
        pulsarHazardUpdatesOverride ??
        CurrentLevel.Configuration.PulsarBehavior?.HazardUpdates ??
        productionPulsarTimingOscillator?.RepresentativeHazardUpdates ??
        DebugController.PulsarPulseBaselineUpdates;
    public int PulsarSafeUpdates =>
        pulsarCycleUpdatesOverride is null &&
        pulsarHazardUpdatesOverride is null &&
        CurrentLevel.Configuration.PulsarBehavior is null &&
        productionPulsarTimingOscillator is not null
            ? productionPulsarTimingOscillator.RepresentativeSafeUpdates
            : PulsarCycleUpdates - PulsarHazardUpdates;
    internal IReadOnlyList<bool> PredictPulsingTrajectory(int updates)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(updates);
        // Levels 33+ use the signed ROM-influenced oscillator, whose value is
        // not a monotonic cycle phase and therefore cannot be extrapolated by modulo.
        if (productionPulsarTimingOscillator is not null &&
            pulsarCycleUpdatesOverride is null &&
            pulsarHazardUpdatesOverride is null &&
            CurrentLevel.Configuration.PulsarBehavior is null)
            return productionPulsarTimingOscillator
                .PredictDestructiveTrajectory(updates);

        bool[] trajectory = new bool[updates + 1];
        trajectory[0] = Pulsing;
        if (updates == 0)
            return trajectory;

        if (CurrentLevel.Configuration.PulsarBehavior is not null ||
            pulsarCycleUpdatesOverride is not null ||
            pulsarHazardUpdatesOverride is not null)
        {
            if (pulsars.Count == 0)
            {
                Array.Fill(trajectory, false);
                return trajectory;
            }

            int phase = pulsePhase;
            bool initialized = pulsarCycleInitialized;
            bool pulsing = Pulsing;
            for (int update = 1; update <= updates; update++)
            {
                if (!initialized)
                {
                    phase = 0;
                    initialized = true;
                    pulsing = false;
                }
                else
                {
                    phase = (phase + 1) % PulsarCycleUpdates;
                    pulsing = phase >= PulsarSafeUpdates;
                }
                trajectory[update] = pulsing;
            }
            return trajectory;
        }

        int legacyPhase = pulsePhase;
        int pulseUpdatesRemaining = productionPulseUpdatesRemaining;
        bool legacyPulsing = Pulsing;
        for (int update = 1; update <= updates; update++)
        {
            legacyPhase += CurrentLevel.Configuration.PulseAccumulatorStep;
            if (legacyPhase > 180)
                legacyPhase = 0;
            bool pulseStarted = !legacyPulsing &&
                legacyPhase > 70 && legacyPhase < 110;
            if (pulseStarted)
                pulseUpdatesRemaining =
                    DebugController.PulsarPulseBaselineUpdates;
            else if (pulseUpdatesRemaining > 0)
                pulseUpdatesRemaining--;
            legacyPulsing = pulseUpdatesRemaining > 0;
            trajectory[update] = legacyPulsing;
        }
        return trajectory;
    }
    public double PulsarCycleEffectiveMilliseconds =>
        pulsarCycleUpdatesOverride is null &&
        CurrentLevel.Configuration.PulsarBehavior is null &&
        productionPulsarTimingOscillator is not null
            ? productionPulsarTimingOscillator.NominalCycleMilliseconds
            : PulsarCycleUpdates * 1000.0 /
                PulsarBehaviorConfiguration.SimulationUpdatesPerSecond;
    public double PulsarHazardEffectiveMilliseconds =>
        pulsarHazardUpdatesOverride is null &&
        CurrentLevel.Configuration.PulsarBehavior is null &&
        productionPulsarTimingOscillator is not null
            ? productionPulsarTimingOscillator.NominalHazardMilliseconds
            : PulsarHazardUpdates * 1000.0 /
                PulsarBehaviorConfiguration.SimulationUpdatesPerSecond;
    public double PulsarSafeEffectiveMilliseconds =>
        PulsarCycleEffectiveMilliseconds - PulsarHazardEffectiveMilliseconds;
    public float PulsarPulseAudioRate =>
        IsPulsarDiagnosticSession ? pulsarPulseAudioRate : 1.0f;
    public int PulsarCycleIndex =>
        CurrentLevel.Configuration.PulsarBehavior is not null
            ? pulsePhase
            : 0;
    public float PulsarNormalizedCyclePosition =>
        CurrentLevel.Configuration.PulsarBehavior is not null &&
        PulsarCycleUpdates > 0
            ? (float)pulsePhase / PulsarCycleUpdates
            : 0;
    public float PulsarDeformationAmount =>
        CurrentLevel.Configuration.PulsarBehavior is not null
            ? pulseZh / 12f
            : 0;
    public int PulsarLaneColorHoldIndex =>
        Pulsing
            ? Math.Max(0, pulsePhase - PulsarSafeUpdates) / 2
            : -1;
    // PROJECT TRANSLATION: a dedicated four-step frame cadence; it is deterministic, not an
    // established arcade frequency, and advances only with simulation steps.
    public int EnemyShotAnimationFrame =>
        enemyShotAnimationSteps / EnemyShotAnimationTicksPerFrame;
    public bool Pulsing { get; private set; }
    public bool PulsarSafeCycleStartsNow =>
        pulsarSafeCycleStartsNow &&
        CurrentLevel.Configuration.PulsarBehavior is not null;
    public bool Level200SafeCycleStartsNow =>
        IsLevel200PulsarDiagnostic && PulsarSafeCycleStartsNow;
    public float PulseZh => pulseZh;
    // PROJECT TRANSLATION: the shared visual clock uses four frames and changes every four ticks.
    // It is simulation-tick driven and intentionally independent of Fuseball gameplay state.
    public int FuseballAnimationFrame => fuseballAnimationTicks / 4;
    public IReadOnlyList<Spike> Spikes => CurrentLevel.Spikes;
    private bool SpikeExitEnabled =>
        CurrentLevel.SpikerDevelopmentWave ||
        CurrentLevel.Configuration.ExitPolicy == LevelExitPolicy.AvoidSpikes;
    private bool IsLevel200PulsarDiagnostic =>
        CurrentLevel.Configuration.IsDevelopmentOnly &&
        CurrentLevel.Configuration.DisplayedLevel == 200;
    private bool IsPulsarDiagnosticSession => pulsarDiagnosticSession;
    private bool CanMaterializePulsar
    {
        get
        {
            if (CurrentLevel.Configuration.PulsarBehavior is not
                PulsarBehaviorConfiguration behavior)
                return true;

            return behavior.MaterializationPolicy switch
            {
                PulsarMaterializationPolicy.SafeCycleStart =>
                    PulsarSafeCycleStartsNow,
                _ => throw new InvalidOperationException(
                    $"Unsupported Pulsar materialization policy {behavior.MaterializationPolicy}.")
            };
        }
    }

    private void UpdateTransitionStarfieldForExit()
    {
        if (CurrentTransitionStarfield is not null)
        {
            CurrentTransitionStarfield.AdvancePresentationTick(recycling: true);
            return;
        }

        if (!TransitionStarfield.IsExitActivationDepth(Player.Depth, Level.Depth))
            return;

        int exitedLevel = CurrentLevel.Configuration.DisplayedLevel;
        int destinationLevel =
            LevelProgression.GetNextProductionLevel(CurrentLevel.Configuration)?.DisplayedLevel ??
            exitedLevel;
        CurrentTransitionStarfield = new TransitionStarfield(exitedLevel, destinationLevel);
    }
    private int PulsarUnitsForWaveSelection =>
        pulsars.Count + pendingPulsarAdmissions.Count;
    private bool HasProductionFlipperLimit =>
        naturalProgressionEnabled &&
        (ReferenceEquals(CurrentLevel.Configuration, LevelConfiguration.Level1) ||
         ReferenceEquals(CurrentLevel.Configuration, LevelConfiguration.Level2Square));
    private bool HasLevel3MixedAdmissionDiagnostic =>
        ReferenceEquals(CurrentLevel.Configuration, LevelConfiguration.Level3Mixed);
    private bool HasLevel4AdmissionDiagnostic =>
        ReferenceEquals(CurrentLevel.Configuration, LevelConfiguration.Level4Candidate);
    private bool HasLevel5AdmissionDiagnostic =>
        ReferenceEquals(CurrentLevel.Configuration, LevelConfiguration.Level5Production);
    private bool HasLevel6AdmissionDiagnostic =>
        ReferenceEquals(CurrentLevel.Configuration, LevelConfiguration.Level6Production);
    private bool HasLevel7AdmissionDiagnostic =>
        CurrentLevel.Configuration.UsesLevel7RomWavePolicy;
    private bool FlipperBulletFiringEnabled =>
        naturalProgressionEnabled || level6Test || level7Test ||
        enemyBulletsTest && !tankerTest && !spikerDevelopmentWave &&
        !CurrentLevel.UsesProductionLedger;
    public bool SpikeExitControlsEnabled =>
        SpikeExitEnabled &&
        State is LevelState.AvoidSpikes or LevelState.ExitDelay or LevelState.ExitZoom;
    public bool ExitMovementInputEnabled =>
        State == LevelState.ExitZoom || SpikeExitControlsEnabled;
    public bool ShouldShowAvoidSpikesWarning =>
        CurrentLevel.Configuration.ExitPolicy == LevelExitPolicy.AvoidSpikes &&
        (State is LevelState.AvoidSpikes or LevelState.ExitDelay) &&
        DeathTicks == 0;
    public bool ExitShotsVisible =>
        State is LevelState.ExitZoom or LevelState.ReverseZoom ||
        (SpikeExitEnabled && (State is LevelState.AvoidSpikes or LevelState.ExitDelay));
    public bool EnemyBulletsTest => enemyBulletsTest;
    public bool TankerTest => tankerTest;
    public int TankerOriginalSlotsRemaining => unresolvedOriginalSlots.Count;
    public int TankerOriginalSlotsDestroyed => destroyedOriginalSlots.Count;
    public int TankerOriginalSlotsEscaped => escapedOriginalSlots.Count;
    public int TankerOriginalSlotsRimCleared => rimClearedOriginalSlots.Count;
    public int TankerOriginalSlotsResolved =>
        destroyedOriginalSlots.Count + escapedOriginalSlots.Count + rimClearedOriginalSlots.Count;
    public int TankerLatentCargoUnits => tankers.Sum(tanker => tanker.LatentCargoCount) +
        (tankerTest && unresolvedOriginalSlots.Contains(0) && tankers.All(tanker => tanker.OriginalSlotId != 0)
            ? Tanker.CarriedFlipperCount
            : 0);
    public int TankerCargoUnitsRemaining => unresolvedCargoUnits.Count + TankerLatentCargoUnits;
    public int TankerMaterializedCargoUnits =>
        unresolvedCargoUnits.Count + resolvedCargoUnits.Count + rimClearedCargoUnits.Count;
    public int TankerCargoUnitsKilled => resolvedCargoUnits.Count;
    // Resolved is the aggregate terminal count; callers needing score-bearing outcomes use Killed.
    public int TankerCargoUnitsResolved => resolvedCargoUnits.Count + rimClearedCargoUnits.Count;
    public int TankerCargoUnitsRimCleared => rimClearedCargoUnits.Count;
    public int ActiveTankerCargoFlippers => flippers.Count(flipper => flipper.IsTankerCargo);
    public int PendingTankerCargoUnits => Math.Max(0, unresolvedCargoUnits.Count - ActiveTankerCargoFlippers);
    public int ActiveTankerOriginalEnemies =>
        tankers.Count + flippers.Count(flipper => !flipper.IsTankerCargo);
    public int TankerAccountingTotal => destroyedOriginalSlots.Count + escapedOriginalSlots.Count +
        rimClearedOriginalSlots.Count + unresolvedOriginalSlots.Count + unresolvedCargoUnits.Count +
        resolvedCargoUnits.Count + rimClearedCargoUnits.Count;
    public int TankerActiveTotal => Eggs.Count + tankers.Count + flippers.Count + spikers.Count;
    public int DeathTicks { get; private set; }
    public int SuperZapperChargesRemaining => SuperZapper.ChargesRemaining;
    internal bool AllEnemyEntryObligationsResolved =>
        CurrentLevel.ReserveEggs == 0 &&
        CurrentLevel.Level3CargoReserveEggs == 0 &&
        CurrentLevel.PendingTankerCargoEggs == 0 &&
        Eggs.Count == 0 &&
        pendingPulsarAdmissions.Count == 0 &&
        shotReleasedCargoPendingActivation.Count == 0 &&
        shotReleasedFuseballCargoPendingActivation.Count == 0 &&
        shotReleasedPulsarCargoPendingActivation.Count == 0 &&
        (CurrentLevel.Level3Ledger is null ||
         !CurrentLevel.Level3Ledger.HasLatentCargo &&
         !CurrentLevel.Level3Ledger.HasPendingShotActivation);
    public LevelState State => CurrentLevel.State;
    public bool GameOver => State == LevelState.GameOver;
    public bool LevelComplete => State == LevelState.Complete;
    public bool IsExiting => State is LevelState.ExitDelay or LevelState.ExitZoom or
        LevelState.AvoidSpikes or LevelState.ReverseZoom;
    public int ExitPreparationTicksRemaining =>
        State == LevelState.AvoidSpikes
            ? Math.Max(0, CurrentLevel.Configuration.AvoidSpikesWaitThreshold -
                exitDelayTicks + 21)
            : State == LevelState.ExitDelay
                ? Math.Max(0, 21 - exitDelayTicks)
                : 0;

    public TempestGame(bool spikerDevelopmentWave = false, Random? random = null,
        int startingLives = Player.DefaultStartingLives, bool enemyBulletsTest = false,
        bool tankerTest = false, bool fuseballTest = false, bool pulsarTest = false,
        bool level2Test = false, bool level3GeometryTest = false,
        LevelConfiguration? startingConfiguration = null, bool level3Test = false,
        bool level4Test = false, IAudioEvents? audioEvents = null, bool level6Test = false,
        bool level7Test = false, double rimSpeedMultiplier = 1.0,
        int? startingProductionLevel = null,
        float? level7SpikerSpeedOverride = null,
        float? level9SpikerSpeedOverride = null,
        bool invincible = false,
        int? pulsarCycleUpdates = null,
        int? pulsarHazardUpdates = null,
        float pulsarPulseAudioRate = 1.0f,
        bool level14RomEnemyFiring = false,
        float? level14EnemyShotHoldoffRequestedMilliseconds = null,
        int? level14EnemyShotHoldoffUpdates = null,
        double enemyFiringOpportunityHz =
            EnemyFiringOpportunityScheduler.DefaultOpportunityHz,
        StartingLevelCompletionBonus? startingLevelCompletionBonus = null,
        int startingScore = 0,
        int bonusLifeInterval = BonusLifeConfiguration.DefaultInterval,
        int? terminalDisplayedLevel = null)
    {
        if (!double.IsFinite(rimSpeedMultiplier) || rimSpeedMultiplier <= 0)
            throw new ArgumentOutOfRangeException(nameof(rimSpeedMultiplier),
                "The rim-speed multiplier must be a positive finite value.");
        if (level7SpikerSpeedOverride is float fixedSpikerSpeed &&
            (!float.IsFinite(fixedSpikerSpeed) ||
             fixedSpikerSpeed < MinimumLevel7SpikerSpeedOverride ||
             fixedSpikerSpeed > MaximumLevel7SpikerSpeedOverride))
            throw new ArgumentOutOfRangeException(nameof(level7SpikerSpeedOverride),
                $"The Level 7 Spiker speed override must be between " +
                $"{MinimumLevel7SpikerSpeedOverride:0.000} and {MaximumLevel7SpikerSpeedOverride:0.000}.");
        if (level9SpikerSpeedOverride is float level9Speed &&
            (!float.IsFinite(level9Speed) ||
             level9Speed < MinimumLevel9SpikerSpeedOverride ||
             level9Speed > MaximumLevel9SpikerSpeedOverride))
            throw new ArgumentOutOfRangeException(nameof(level9SpikerSpeedOverride),
                $"The Level 9 Spiker speed override must be between " +
                $"{MinimumLevel9SpikerSpeedOverride:0.000} and {MaximumLevel9SpikerSpeedOverride:0.000}.");
        if (level9SpikerSpeedOverride is not null &&
            startingProductionLevel != 9 &&
            startingConfiguration is not
                { DisplayedLevel: 9, UsesLevel9RomWavePolicy: true })
            throw new ArgumentException(
                "The Level 9 Spiker speed override is only valid for a Level 9 start.",
                nameof(level9SpikerSpeedOverride));
        if (level7SpikerSpeedOverride is not null &&
            level9SpikerSpeedOverride is not null)
            throw new ArgumentException(
                "Level 7 and Level 9 Spiker speed overrides are mutually exclusive.",
                nameof(level9SpikerSpeedOverride));
        LevelConfiguration? directConfiguration = startingProductionLevel is int displayedLevel
            ? LevelProgression.GetDirectStartLevel(displayedLevel)
            : null;
        int? startingDisplayedLevel =
            startingProductionLevel ?? directConfiguration?.DisplayedLevel;
        int effectiveDiagnosticCycleUpdates =
            pulsarCycleUpdates ??
            (startingDisplayedLevel is int cycleLevel
                ? DebugController.PulsarDefaultCycleUpdates(cycleLevel)
                : DebugController.PulsarCycleCandidateBaselineUpdates);
        int effectiveDiagnosticHazardUpdates =
            pulsarHazardUpdates ??
            (startingDisplayedLevel is int hazardLevel
                ? DebugController.PulsarDefaultHazardUpdates(hazardLevel)
                : DebugController.PulsarHazardCandidateBaselineUpdates);
        if ((pulsarCycleUpdates is int diagnosticCycleUpdates &&
             (!DebugController.IsSupportedPulsarDiagnosticLevel(startingDisplayedLevel) ||
              diagnosticCycleUpdates < 1)) ||
            (pulsarHazardUpdates is int diagnosticHazardUpdates &&
             (!DebugController.IsSupportedPulsarDiagnosticLevel(startingDisplayedLevel) ||
              diagnosticHazardUpdates < 1)))
            throw new ArgumentOutOfRangeException(
                "PulsarCycleUpdates/PulsarHazardUpdates",
                "Pulsar cycle and destructive durations must be positive.");
        if (pulsarCycleUpdates is not null || pulsarHazardUpdates is not null)
        {
            if (effectiveDiagnosticHazardUpdates >= effectiveDiagnosticCycleUpdates)
                throw new ArgumentOutOfRangeException(
                    nameof(pulsarHazardUpdates),
                    "Pulsar destructive duration must be less than the total cycle duration.");
        }
        if (!float.IsFinite(pulsarPulseAudioRate) || pulsarPulseAudioRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(pulsarPulseAudioRate),
                "Pulsar pulse audio rate must be finite and positive.");
        if (pulsarPulseAudioRate != 1.0f &&
            !DebugController.IsSupportedPulsarDiagnosticLevel(startingDisplayedLevel))
            throw new ArgumentException(
                "Pulsar pulse audio-rate override is only valid for production Levels 17-99 or Level 200.",
                nameof(pulsarPulseAudioRate));
        if (level14RomEnemyFiring &&
            (startingDisplayedLevel != 14 && startingConfiguration?.DisplayedLevel != 14))
            throw new ArgumentException(
                "The Level 14 ROM enemy-firing diagnostic requires direct Level 14 startup.",
                nameof(level14RomEnemyFiring));
        if (!level14RomEnemyFiring &&
            (level14EnemyShotHoldoffRequestedMilliseconds is not null ||
             level14EnemyShotHoldoffUpdates is not null))
            throw new ArgumentException(
                "Level 14 enemy-shot holdoff metadata requires the ROM enemy-firing diagnostic.",
                nameof(level14EnemyShotHoldoffUpdates));
        if (level14EnemyShotHoldoffRequestedMilliseconds is float requested &&
            (!float.IsFinite(requested) || requested <= 0))
            throw new ArgumentOutOfRangeException(
                nameof(level14EnemyShotHoldoffRequestedMilliseconds),
                "The requested Level 14 enemy-shot holdoff must be finite and positive.");
        if (level14EnemyShotHoldoffUpdates is int requestedUpdates && requestedUpdates < 1)
            throw new ArgumentOutOfRangeException(
                nameof(level14EnemyShotHoldoffUpdates),
                "The effective Level 14 enemy-shot holdoff must contain at least one update.");
        if (!double.IsFinite(enemyFiringOpportunityHz) || enemyFiringOpportunityHz <= 0)
            throw new ArgumentOutOfRangeException(nameof(enemyFiringOpportunityHz),
                "The enemy-firing opportunity cadence must be finite and positive.");
        BonusLifeConfiguration.Validate(bonusLifeInterval);
        if (terminalDisplayedLevel is int terminalLevel &&
            LevelProgression.GetProductionLevel(terminalLevel) is null)
            throw new ArgumentOutOfRangeException(
                nameof(terminalDisplayedLevel),
                "The terminal visible-player level must be a production campaign level.");
        if (startingProductionLevel is not null && directConfiguration is null)
            throw new ArgumentOutOfRangeException(nameof(startingProductionLevel),
                "The selected direct-start level is not implemented.");
        if ((level2Test ? 1 : 0) + (level3Test ? 1 : 0) +
            (level4Test ? 1 : 0) + (level6Test ? 1 : 0) + (level7Test ? 1 : 0) +
            (level3GeometryTest ? 1 : 0) +
            (spikerDevelopmentWave ? 1 : 0) + (tankerTest ? 1 : 0) +
            (fuseballTest ? 1 : 0) + (pulsarTest ? 1 : 0) > 1 ||
            startingProductionLevel is not null &&
            (startingConfiguration is not null || level2Test || level3Test || level4Test ||
             level3GeometryTest || level6Test || level7Test || spikerDevelopmentWave ||
             tankerTest || fuseballTest || pulsarTest) ||
            startingConfiguration is not null &&
            (level2Test || level3Test || level4Test || level3GeometryTest || spikerDevelopmentWave ||
             level6Test || level7Test || tankerTest || fuseballTest || pulsarTest))
            throw new ArgumentException("Level 2, Level 3 mixed, Level 4 candidate, Level 6 production, Level 7 production, Level 3 geometry, Tanker, Spiker, Fuseball and Pulsar development scenarios cannot be combined.");

        this.random = random ?? Random.Shared;
        GameOverEffect = new GameOverVectorBurstSequence(NextRandomInclusive);
        this.startingLives = startingLives > 0 ? startingLives : Player.DefaultStartingLives;
        Player = new Player(this.startingLives);
        Score = new ScoreSystem(startingScore, bonusLifeInterval, AwardBonusLives);
        this.rimSpeedMultiplier = rimSpeedMultiplier;
        this.level7SpikerSpeedOverride = level7SpikerSpeedOverride;
        this.level9SpikerSpeedOverride = level9SpikerSpeedOverride;
        this.invincible = invincible;
        this.audioEvents = audioEvents ?? SilentAudioEvents.Instance;
        pulsarCycleUpdatesOverride = pulsarCycleUpdates;
        pulsarHazardUpdatesOverride = pulsarHazardUpdates;
        this.pulsarPulseAudioRate = pulsarPulseAudioRate;
        pulsarDiagnosticSession =
            DebugController.IsSupportedPulsarDiagnosticLevel(startingDisplayedLevel);
        this.level14RomEnemyFiring = level14RomEnemyFiring;
        this.level14EnemyShotHoldoffUpdates =
            level14EnemyShotHoldoffUpdates ??
            DebugController.Level14RomEnemyFiringDefaultHoldoffUpdates;
        this.level14EnemyShotHoldoffRequestedMilliseconds =
            level14EnemyShotHoldoffRequestedMilliseconds ??
            (level14RomEnemyFiring
                ? (float)DebugController.Level14RomEnemyFiringRequested683Milliseconds
                : null);
        enemyFiringOpportunityScheduler =
            new EnemyFiringOpportunityScheduler(enemyFiringOpportunityHz);
        this.launchConfiguration = directConfiguration ?? startingConfiguration ?? (level2Test
            ? LevelConfiguration.Level2Square
            : level3Test
                ? LevelConfiguration.Level3Mixed
            : level4Test
                ? LevelConfiguration.Level4Candidate
            : level6Test
                ? LevelConfiguration.Level6Production
            : level7Test
                ? LevelConfiguration.Level7Production
            : level3GeometryTest
                ? LevelConfiguration.Level3Plus
            : LevelConfiguration.Level1);
        if (startingLevelCompletionBonus is { IsPending: false })
            throw new ArgumentException(
                "A starting-level completion bonus must be fresh and pending.",
                nameof(startingLevelCompletionBonus));
        if (startingLevelCompletionBonus is not null &&
            startingLevelCompletionBonus.StartingLevel !=
                launchConfiguration.DisplayedLevel)
            throw new ArgumentException(
                "The starting-level completion bonus must match the launched level.",
                nameof(startingLevelCompletionBonus));
        this.startingLevelCompletionBonus = startingLevelCompletionBonus;
        if (terminalDisplayedLevel is int terminalBoundary &&
            terminalBoundary < launchConfiguration.DisplayedLevel)
            throw new ArgumentOutOfRangeException(
                nameof(terminalDisplayedLevel),
                "The terminal visible-player level cannot precede the launch level.");
        this.terminalDisplayedLevel = terminalDisplayedLevel;
        this.spikerDevelopmentWave = spikerDevelopmentWave;
        this.enemyBulletsTest = enemyBulletsTest;
        this.tankerTest = tankerTest;
        this.level3Test = level3Test;
        this.level4Test = level4Test;
        this.level6Test = level6Test;
        this.level7Test = level7Test;
        this.level3GeometryTest = level3GeometryTest;
        // Direct starts keep the production simulation and campaign progression rules.
        naturalProgressionEnabled =
            (startingProductionLevel is not null &&
             directConfiguration?.IsDevelopmentOnly != true) ||
            (startingProductionLevel is null &&
             startingConfiguration is null &&
             !level2Test && !level3Test && !level4Test && !level6Test && !level7Test &&
             !spikerDevelopmentWave && !tankerTest &&
             !fuseballTest && !pulsarTest && !level3GeometryTest);
        FuseballTest = fuseballTest;
        PulsarTest = pulsarTest;
        Level2Test = level2Test;
        InitializeFreshWave(launchConfiguration);
    }

    private void UpdateProductionSpikerFiring()
    {
        LevelConfiguration configuration = CurrentLevel.Configuration;
        if (!CurrentLevel.UsesProductionLedger ||
            configuration.NormalEnemyComposition !=
                LevelEnemyComposition.FlippersTankersAndSpikers)
            return;

        foreach (Spiker spiker in spikers)
        {
            // PROJECT TRANSLATION: climbing and retreating actors remain live; reserve actors do not.
            bool lifecycleEligible = spiker.State is
                SpikerState.Building or SpikerState.Retreating;
            if (!EnemyFiringGovernor.TryFire(
                    lifecycleEligible,
                    spiker.Height,
                    spiker.EdgeIndex,
                    spiker.AdvanceShotDelay,
                    spiker.ReloadShotDelay,
                    enemyBullets.Count,
                    configuration.MaximumActiveEnemyShots,
                    configuration.FlipperShotHoldoffTicks,
                    spiker.ResolveProjectileMovementSpeed(
                        configuration.EnemyBulletMovementSpeed),
                    random.Next,
                    out EnemyBullet? bullet,
                    out EnemyFiringGovernor.FiringAttemptOutcome outcome))
            {
                RecordEnemyFiringAttempt(spiker, outcome);
                continue;
            }

            RecordEnemyFiringAttempt(
                spiker,
                EnemyFiringGovernor.FiringAttemptOutcome.Fired);

            EnemyBullet createdBullet = bullet
                ?? throw new InvalidOperationException("The firing governor reported a shot without a projectile.");
            enemyBullets.Add(createdBullet);
            developmentCollisionOrder.Add(createdBullet);
            RecordEnemyFired(spiker, createdBullet);
            audioEvents.Play(AudioEvent.EnemyBullet);
        }
    }

    private void UpdateSharedEnemyFiringPhase()
    {
        if (!enemyFiringOpportunityReady)
            return;

        // PROJECT TRANSLATION: retain the existing Tanker, Flipper, then Spiker host order;
        // C# actor identities are not mapped to the ROM's descending enemy slots.
        UpdateProductionTankerFiring();
        UpdateFlipperFiring();
        UpdateProductionSpikerFiring();
    }

    private void UpdateProductionTankerFiring()
    {
        if (!CurrentLevel.UsesProductionLedger)
            return;

        LevelConfiguration configuration = CurrentLevel.Configuration;
        foreach (Tanker tanker in tankers)
        {
            bool lifecycleEligible = tanker.State == TankerState.Climbing &&
                tanker.Height < Tanker.BulletFiringCeiling;
            bool fired = EnemyFiringGovernor.TryFire(
                lifecycleEligible,
                tanker.Height,
                tanker.EdgeIndex,
                tanker.AdvanceShotDelay,
                tanker.ReloadShotDelay,
                enemyBullets.Count,
                configuration.MaximumActiveEnemyShots,
                configuration.FlipperShotHoldoffTicks,
                configuration.EnemyBulletMovementSpeed,
                random.Next,
                out EnemyBullet? bullet,
                out EnemyFiringGovernor.FiringAttemptOutcome outcome);
            RecordEnemyFiringAttempt(tanker, outcome);
            if (!fired)
                continue;

            EnemyBullet createdBullet = bullet
                ?? throw new InvalidOperationException(
                    "The firing governor reported a shot without a projectile.");
            enemyBullets.Add(createdBullet);
            developmentCollisionOrder.Add(createdBullet);
            RecordEnemyFired(tanker, createdBullet);
            audioEvents.Play(AudioEvent.EnemyBullet);
        }
    }

    public TempestGame(
        LevelConfiguration startingConfiguration,
        Random? random = null,
        int startingLives = Player.DefaultStartingLives,
        IAudioEvents? audioEvents = null,
        double rimSpeedMultiplier = 1.0,
        float? level9SpikerSpeedOverride = null,
        bool invincible = false,
        double enemyFiringOpportunityHz =
            EnemyFiringOpportunityScheduler.DefaultOpportunityHz,
        int bonusLifeInterval = BonusLifeConfiguration.DefaultInterval)
        : this(spikerDevelopmentWave: false, random: random, startingLives: startingLives,
            startingConfiguration: startingConfiguration ??
                throw new ArgumentNullException(nameof(startingConfiguration)),
            audioEvents: audioEvents, rimSpeedMultiplier: rimSpeedMultiplier,
            level9SpikerSpeedOverride: level9SpikerSpeedOverride,
            invincible: invincible,
            enemyFiringOpportunityHz: enemyFiringOpportunityHz,
            bonusLifeInterval: bonusLifeInterval)
    {
    }

    public TempestGame(GameplayStartupConfiguration startupConfiguration,
        IAudioEvents? audioEvents = null,
        bool invincible = false,
        int? terminalDisplayedLevel = null)
        : this(random: CreateStartupRandom(startupConfiguration),
            startingLives: startupConfiguration.StartingLives,
            audioEvents: audioEvents,
            rimSpeedMultiplier: startupConfiguration.RimSpeedMultiplier,
            startingProductionLevel: startupConfiguration.StartingDisplayedLevel,
            level7SpikerSpeedOverride: startupConfiguration.Level7SpikerSpeedOverride,
            level9SpikerSpeedOverride: startupConfiguration.Level9SpikerSpeedOverride,
            invincible: invincible,
            pulsarCycleUpdates: startupConfiguration.PulsarCycleUpdates,
            pulsarHazardUpdates: startupConfiguration.PulsarHazardUpdates,
            pulsarPulseAudioRate: startupConfiguration.PulsarPulseAudioRate,
            level14RomEnemyFiring: startupConfiguration.Level14RomEnemyFiring,
            level14EnemyShotHoldoffRequestedMilliseconds:
                startupConfiguration.Level14EnemyShotHoldoffRequestedMilliseconds,
            level14EnemyShotHoldoffUpdates:
                startupConfiguration.Level14EnemyShotHoldoffUpdates,
            enemyFiringOpportunityHz:
                startupConfiguration.EnemyFiringOpportunityHz,
            bonusLifeInterval: startupConfiguration.BonusLifeInterval,
            terminalDisplayedLevel: terminalDisplayedLevel)
    {
    }

    internal void SetAudioEvents(IAudioEvents audioEvents)
    {
        this.audioEvents = audioEvents ??
            throw new ArgumentNullException(nameof(audioEvents));
        // Rebind presentation-dependent audio preparation without replaying historical events.
        ConfigurePulsarAudioForCurrentLevel();
    }

    internal void EnableEnemyActorTelemetryCapture()
    {
        if (simulationUpdate != 0)
            throw new InvalidOperationException(
                "Enemy actor telemetry must be enabled before simulation starts.");
        enemyActorTelemetryEvents = [];
    }

    internal void EnablePlayerDeathTelemetryCapture()
    {
        if (simulationUpdate != 0)
            throw new InvalidOperationException(
                "Player death telemetry must be enabled before simulation starts.");
        playerDeathProjectileSources =
            new Dictionary<EnemyBullet, Enemy>(ReferenceEqualityComparer.Instance);
        playerShotProjectileInterceptions = [];
    }

    private void RecordEnemyFired(Enemy actor, EnemyBullet projectile)
    {
        if (playerDeathProjectileSources is not null)
            playerDeathProjectileSources[projectile] = actor;
        enemyActorTelemetryEvents?.Add(new EnemyActorTelemetryEvent(
            simulationUpdate,
            EnemyActorTelemetryEventKind.Fired,
            actor,
            projectile,
            null,
            EnemyFiringOpportunityHz)
        {
            DisplayedLevel = CurrentLevel.Configuration.DisplayedLevel,
            ActorState = GetTelemetryActorState(actor),
            ActorLane = actor.EdgeIndex,
            ActorHeight = actor.Height,
            ProjectileLane = projectile.EdgeIndex,
            ProjectileHeight = projectile.Height
        });
    }

    private void RecordEnemyFiringAttempt(
        Enemy actor,
        EnemyFiringGovernor.FiringAttemptOutcome outcome)
    {
        if (enemyActorTelemetryEvents is null)
            return;

        EnemyActorTelemetryEvent CreateEvent(EnemyActorTelemetryEventKind kind) =>
            new(
                simulationUpdate,
                kind,
                actor,
                null,
                null,
                EnemyFiringOpportunityHz)
            {
                DisplayedLevel = CurrentLevel.Configuration.DisplayedLevel,
                ActorState = GetTelemetryActorState(actor),
                ActorLane = actor.EdgeIndex,
                ActorHeight = actor.Height
            };

        EnemyActorTelemetryEventKind kind = outcome switch
        {
            EnemyFiringGovernor.FiringAttemptOutcome.Ineligible =>
                EnemyActorTelemetryEventKind.FiringOpportunityIneligible,
            EnemyFiringGovernor.FiringAttemptOutcome.EligibleRandomCheckRejected =>
                EnemyActorTelemetryEventKind.FiringRandomCheckRejected,
            EnemyFiringGovernor.FiringAttemptOutcome.ProjectileAllocationRejected =>
                EnemyActorTelemetryEventKind.ProjectileAllocationRejected,
            EnemyFiringGovernor.FiringAttemptOutcome.Fired =>
                EnemyActorTelemetryEventKind.EligibleFiringDecision,
            _ => throw new ArgumentOutOfRangeException(nameof(outcome))
        };

        if (outcome != EnemyFiringGovernor.FiringAttemptOutcome.Ineligible)
        {
            enemyActorTelemetryEvents.Add(
                CreateEvent(EnemyActorTelemetryEventKind.EligibleFiringDecision));
        }

        if (kind != EnemyActorTelemetryEventKind.EligibleFiringDecision)
        {
            enemyActorTelemetryEvents.Add(CreateEvent(kind));
        }
    }

    private void RecordEnemyLifetimeEnded(
        Enemy actor,
        EnemyLifetimeTerminationReason reason)
    {
        if (actor is not (Tanker or Spiker or Flipper))
            return;
        enemyActorTelemetryEvents?.Add(new EnemyActorTelemetryEvent(
            simulationUpdate,
            EnemyActorTelemetryEventKind.LifetimeEnded,
            actor,
            null,
            reason,
            EnemyFiringOpportunityHz)
        {
            DisplayedLevel = CurrentLevel.Configuration.DisplayedLevel,
            ActorState = GetTelemetryActorState(actor),
            ActorLane = actor.EdgeIndex,
            ActorHeight = actor.Height
        });
    }

    private static string? GetTelemetryActorState(Enemy actor) => actor switch
    {
        Flipper flipper => flipper.State.ToString(),
        Tanker tanker => tanker.State.ToString(),
        Spiker spiker => spiker.State.ToString(),
        _ => null
    };

    private void RecordEnemyLifetimesInterruptedByPlayerDeath()
    {
        foreach (Flipper flipper in flippers)
            RecordEnemyLifetimeEnded(
                flipper,
                EnemyLifetimeTerminationReason.PlayerDeathReconstructionInterrupted);
        foreach (Tanker tanker in tankers)
            RecordEnemyLifetimeEnded(
                tanker,
                EnemyLifetimeTerminationReason.PlayerDeathReconstructionInterrupted);
        foreach (Spiker spiker in spikers)
            RecordEnemyLifetimeEnded(
                spiker,
                EnemyLifetimeTerminationReason.PlayerDeathReconstructionInterrupted);
    }

    private void RecordEnemyLifetimesEndedByGameOver()
    {
        foreach (Flipper flipper in flippers)
            RecordEnemyLifetimeEnded(
                flipper, EnemyLifetimeTerminationReason.GameOver);
        foreach (Tanker tanker in tankers)
            RecordEnemyLifetimeEnded(
                tanker, EnemyLifetimeTerminationReason.GameOver);
        foreach (Spiker spiker in spikers)
            RecordEnemyLifetimeEnded(
                spiker, EnemyLifetimeTerminationReason.GameOver);
    }

    private static Random CreateStartupRandom(
        GameplayStartupConfiguration startupConfiguration)
    {
        ArgumentNullException.ThrowIfNull(startupConfiguration);
        // The shared seeded stream must exist before startup construction consumes any game RNG.
        return new Random(startupConfiguration.RandomSeed);
    }

    public void RunOneStep(PlayerInput input = default, bool restartPressed = false)
    {
        if (State is not (LevelState.GameOverPresentation or
            LevelState.GameOverAnimation or LevelState.GameOver))
            totalGameTimeSimulationTicks++;
        if (State is LevelState.Playing or LevelState.PlayerDying or
            LevelState.ReverseZoom or LevelState.AvoidSpikes or
            LevelState.ExitDelay or LevelState.ExitZoom)
            totalLevelTimeSimulationTicks++;
        playerShotProjectileInterceptions?.Clear();
        if (playerDeathProjectileSources is not null)
        {
            foreach (EnemyBullet projectile in playerDeathProjectileSources.Keys
                         .Where(projectile => !enemyBullets.Contains(projectile))
                         .ToArray())
                playerDeathProjectileSources.Remove(projectile);
        }
        simulationUpdate++;
        CancelPulsarAudioIfNoPulsars();
        BonusLifeTubeColorAnimation.AdvanceDisplayStep();
        pulsarSafeCycleStartsNow = false;
        enemyShotAnimationSteps =
            (enemyShotAnimationSteps + 1) %
            (EnemyShotAnimationTicksPerFrame * EnemyShotAnimationFrameCount);
        // Advance existing records before shot scans so a newly captured age-zero effect is visible.
        enemyDestructionEffects.Advance();
        if (State == LevelState.Approach)
        {
            UpdateLevelApproach(input);
            return;
        }

        // The display continues to advance during death freezes even though enemy timers do not.
        SuperZapper.AdvanceDisplayStep();
        // Labels have their own short lifetime, including death/exit; gameplay entities freeze.
        foreach (FuseballScorePopup popup in fuseballScorePopups)
            popup.Update();
        fuseballScorePopups.RemoveAll(popup => popup.IsExpired);

        if (GameOver)
        {
            if (restartPressed)
                ResetGame();
        }
        else if (State == LevelState.GameOverPresentation)
        {
            UpdateGameOverPresentation();
        }
        else if (State == LevelState.GameOverAnimation)
        {
            UpdateGameOverAnimation();
        }
        else if (LevelComplete)
        {
            if (restartPressed)
            {
                if (naturalProgressionEnabled &&
                    LevelProgression.GetNextProductionLevel(CurrentLevel.Configuration) is null)
                    // A naturally reached terminal production level starts a fresh campaign.
                    ResetGame();
                else
                {
                    // Development scenarios replay their launch configuration, not a production next level.
                    InitializeFreshWave(launchConfiguration);
                    totalGameTimeSimulationTicks = 0;
                }
            }
        }
        else if (State == LevelState.ReverseZoom)
        {
            UpdateReverseZoom();
            // Active-exit projectiles keep resolving against Spikes during reverse zoom;
            // ordinary enemy simulation remains frozen.
            UpdatePlayerShots(spikesOnly: true);
        }
        else if (SpikeExitControlsEnabled || State == LevelState.ExitZoom)
        {
            UpdateExitSimulation(input);
        }
        else if (State == LevelState.ExitDelay)
        {
            exitDelayTicks++;
            if (exitDelayTicks > 20)
            {
                CurrentLevel.State = LevelState.ExitZoom;
                audioEvents.Play(AudioEvent.ZoomOut);
            }
        }
        else if (State == LevelState.PlayerDying)
        {
            UpdatePlayerDeath();
        }
        else
        {
            // The one shared pulse clock advances only during active play. Like the current C#
            // entity simulation, it freezes for the full PlayerDying interval.
            AdvancePulseClock();
            // PROJECT TRANSLATION: shared Flipper/Tanker/Spiker opportunities use a fixed-step
            // fractional cadence separate from the global 60-Hz entity simulation.
            enemyFiringOpportunityReady =
                enemyFiringOpportunityScheduler.AdvanceOneSimulationUpdate();
            // Order matters. Player firing and shot-versus-enemy collision run before enemy updates
            // and zap expiry, so an ordinary shot preempts a pending zap and a last-safe-tick kill
            // saves the player. Do not move the player-collision checks earlier.
            UpdatePlayer(input);
            if (input.ZapPressed && State == LevelState.Playing)
                SuperZapper.TryActivate(GetZapperSourceOrder(), Player.EdgeIndex,
                    CurrentLevel.Definition.Points.Count, CurrentLevel.Continuous);
            // Shared presentation state advances once in active play, including production Fuseballs
            // and the FuseballTest/Hurry-Up scenario. The modulo-16 clock wraps without touching
            // any entity gameplay state.
            fuseballAnimationTicks = (fuseballAnimationTicks + 1) % 16;
            UpdatePlayerShots();
            CancelPulsarAudioIfNoPulsars();
            UpdateEnemyBullets();
            if (CheckForLevelComplete())
                return;

            CurrentLevel.UpdateEggRelease();
            if (CurrentLevel.UsesProductionLedger)
                CurrentLevel.UpdateLevel3MixedEggs(
                    (CurrentLevel.Configuration.UsesLevel18Through23RomWavePolicy ||
                    CurrentLevel.Configuration.UsesLevel25RomWavePolicy ||
                    CurrentLevel.Configuration.UsesLevel26RomWavePolicy ||
                    CurrentLevel.Configuration.UsesLevel27RomWavePolicy)
                        ? CountProductionActiveEnemyUnitsIncludingPulsars()
                        : CountProductionActiveEnemyUnits(),
                    NextRandomInclusive);
            else
                CurrentLevel.UpdateEggs();
            HatchEggs();
            // Accepted delays count this activation tick; expiry skips that enemy's ordinary update.
            UpdateFlippers();
            UpdateTankers();
            // Runs after UpdateFlippers/UpdateTankers so shot-released cargo skips this tick's update.
            ActivateShotReleasedCargo();
            UpdateSpikers();
            UpdateFuseballs();
            UpdatePulsars();
            CancelPulsarAudioIfNoPulsars();
            UpdateSharedEnemyFiringPhase();
            // Once a collision starts death, stop active gameplay before later collisions,
            // all-rim completion or Hurry-Up can process on the same tick.
            CheckFlippersAgainstPlayer();
            if (State != LevelState.Playing)
                return;
            CheckFuseballsAgainstPlayer();
            if (State != LevelState.Playing)
                return;
            CheckPulsarsAgainstPlayer();
            if (State != LevelState.Playing)
                return;
            CheckEnemyBulletsAgainstPlayer();
            if (State != LevelState.Playing)
                return;
            CheckSpikesAgainstPlayer();
            if (State != LevelState.Playing)
                return;
            if (TryCompleteAllRim())
                return;
            LatchHurryUp();
            CheckForLevelComplete();
            if (CurrentLevel.UsesProductionLedger && State != LevelState.GameOver)
                ValidateLevel3WaveRepresentation();
        }
    }

    private void ResetGame()
    {
        startingLevelCompletionBonus?.Expire();
        simulationUpdate = 0;
        totalGameTimeSimulationTicks = 0;
        totalLevelTimeSimulationTicks = 0;
        BonusLifeTubeColorAnimation.Reset();
        Score.Reset();
        Player.Lives = startingLives;
        InitializeFreshWave(naturalProgressionEnabled
            ? LevelConfiguration.Level1
            : launchConfiguration);
    }

    private void AwardBonusLives(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        checked
        {
            Player.Lives += count;
        }
        audioEvents.Play(AudioEvent.BonusLife);
        BonusLifeTubeColorAnimation.Restart();
    }

    // Fresh initialization installs a new Level; life reconstruction deliberately retains it.
    // Detaching and rebinding the one SpikeCreated handler keeps old hazards out of the new wave.
    private void InitializeFreshWave(LevelConfiguration configuration, bool beginApproach = false)
    {
        if (!beginApproach)
            totalLevelTimeSimulationTicks = 0;

        int exitedLevel = currentLevel?.Configuration.DisplayedLevel ??
            configuration.DisplayedLevel;
        TransitionStarfield? transitionStarfield = beginApproach
            ? CurrentTransitionStarfield ??
                new TransitionStarfield(exitedLevel, configuration.DisplayedLevel)
            : null;
        CancelPulsarAudio();
        enemyFiringOpportunityScheduler.Reset();
        enemyFiringOpportunityReady = true;
        if (configuration.IsTerminalLevel99)
        {
            configuration =
                LevelConfiguration.ResolveLevel99Configuration(NextRandomInclusive);
        }
        pulsePhase = 0;
        pulsarCycleInitialized = false;
        productionPulsarTimingOscillator =
            configuration.ProductionPulsarPulseBeat is int pulseBeat
                ? new PulsarTimingOscillator(pulseBeat)
                : null;
        if (productionPulsarTimingOscillator is not null)
            pulsePhase = productionPulsarTimingOscillator.PulseValue;
        // A fresh Pulsar family wave starts at a safe boundary; its first admitted actor then
        // initializes the shared cycle and receives the complete safe interval.
        pulsarSafeCycleStartsNow = configuration.PulsarBehavior is not null;
        productionPulseUpdatesRemaining = 0;
        Pulsing = false;
        pendingPulsarAdmissions.Clear();
        enemyDestructionEffects.Clear();
        LevelApproach? approach = beginApproach
            ? new LevelApproach(exitedLevel, transitionStarfield)
            : null;
        if (currentLevel is not null)
            currentLevel.SpikeCreated -= OnSpikeCreated;

        developmentCollisionOrder.Clear();
        currentLevel = new Level(configuration, spikerDevelopmentWave, tankerTest,
            NextRandomInclusive, rimSpeedMultiplier);
        currentLevel.SpikeCreated += OnSpikeCreated;
        ConfigurePulsarAudioForCurrentLevel();
        developmentCollisionOrder.AddRange(currentLevel.Spikes);
        CurrentLevel.State = beginApproach ? LevelState.Approach : LevelState.Playing;
        CurrentApproach = approach;
        CurrentTransitionStarfield = transitionStarfield;
        if (beginApproach)
            audioEvents.Play(AudioEvent.ZoomIn);
        exitDelayTicks = 0;
        RestoreProjection();
        DeathTicks = 0;
        DeathPresentation.Reset();
        gameOverPresentationElapsedTicks = 0;
        gameOverDisplayTimeCounter = 0;
        GameOverEffect.Reset();
        HurryUp = false;
        SuperZapper.Reset();
        ResetPlayerPosition();
        shots.Clear();
        RecordEnemyLifetimesInterruptedByPlayerDeath();
        enemyBullets.Clear();
        flippers.Clear();
        shotReleasedCargoPendingActivation.Clear();
        shotReleasedFuseballCargoPendingActivation.Clear();
        shotReleasedPulsarCargoPendingActivation.Clear();
        spikers.Clear();
        tankers.Clear();
        fuseballs.Clear();
        pulsars.Clear();
        fuseballScorePopups.Clear();
        fuseballAnimationTicks = 0;
        ResetTankerLedger();
        if (CurrentLevel.UsesProductionLedger)
            ValidateLevel3WaveRepresentation();
    }

    private void ConfigurePulsarAudioForCurrentLevel()
    {
        bool hasPulsarProgram =
            PulsarTest ||
            CurrentLevel.Configuration.PulsarBehavior is not null ||
            productionPulsarTimingOscillator is not null ||
            pulsarCycleUpdatesOverride is not null ||
            pulsarHazardUpdatesOverride is not null;
        if (CurrentLevel.Configuration.PulsarBehavior is not null ||
            pulsarDiagnosticSession &&
            (pulsarCycleUpdatesOverride is not null ||
             pulsarHazardUpdatesOverride is not null ||
             pulsarPulseAudioRate != 1.0f))
        {
            audioEvents.ConfigurePulsarPulse(
                PulsarHazardEffectiveMilliseconds, PulsarPulseAudioRate);
        }
        else if (!hasPulsarProgram)
        {
            audioEvents.ConfigurePlaybackRate(AudioEvent.PulsarPulse, 1.0f);
        }
        if (hasPulsarProgram)
        {
            audioEvents.ConfigurePulsarSafePhase(
                PulsarSafeEffectiveMilliseconds, PulsarPulseAudioRate);
        }
    }

    private void OnSpikeCreated(Spike spike) => developmentCollisionOrder.Add(spike);

    private void ResetTankerLedger()
    {
        unresolvedOriginalSlots.Clear();
        destroyedOriginalSlots.Clear();
        escapedOriginalSlots.Clear();
        rimClearedOriginalSlots.Clear();
        unresolvedCargoUnits.Clear();
        resolvedCargoUnits.Clear();
        rimClearedCargoUnits.Clear();
        level7DeepCargoDirections.Clear();
        nextCargoUnitId = 0;
        if (tankerTest)
            for (int slotId = 0; slotId < CurrentLevel.EnemySupply; slotId++)
                unresolvedOriginalSlots.Add(slotId);
    }

    private void ResetTankerScenarioAfterDeath()
    {
        // Preserve unresolved cargo identities, but discard each runtime child's pending timer.
        // Gather surviving cargo identities before the runtime objects are discarded below.
        HashSet<int> cargoUnitsToReenter = CurrentLevel.PendingTankerCargoUnitIds.ToHashSet();
        foreach (Egg cargoEgg in Eggs.Where(egg => egg.CargoUnitId >= 0))
            cargoUnitsToReenter.Add(cargoEgg.CargoUnitId);
        foreach (Flipper cargo in flippers.Where(flipper => flipper.IsTankerCargo))
            if (unresolvedCargoUnits.Contains(cargo.CargoUnitId))
                cargoUnitsToReenter.Add(cargo.CargoUnitId);

        ResetPlayerPosition();
        shots.Clear();
        enemyBullets.Clear();
        flippers.Clear();
        shotReleasedCargoPendingActivation.Clear();
        shotReleasedFuseballCargoPendingActivation.Clear();
        shotReleasedPulsarCargoPendingActivation.Clear();
        spikers.Clear();
        tankers.Clear();
        developmentCollisionOrder.Clear();
        // A life loss rebuilds unresolved enemies as fresh Eggs, never resumed enemy objects.
        CurrentLevel.RestoreTankerEntries(unresolvedOriginalSlots, cargoUnitsToReenter);
        CurrentLevel.State = LevelState.Playing;
    }

    private void ResetAfterDeath()
    {
        enemyDestructionEffects.Clear();
        DeathPresentation.Reset();
        if (CurrentLevel.UsesProductionLedger)
        {
            bool clearPendingPulsarSelections =
                CurrentLevel.Configuration.UsesGenericRomDeathReconstruction &&
                !CurrentLevel.Configuration.PreservesCargoIdentityOnDeath;
            ValidateLevel3WaveRepresentation();
            ResetPlayerPosition();
            shots.Clear();
            RecordEnemyLifetimesInterruptedByPlayerDeath();
            enemyBullets.Clear();
            flippers.Clear();
            shotReleasedCargoPendingActivation.Clear();
            shotReleasedFuseballCargoPendingActivation.Clear();
            shotReleasedPulsarCargoPendingActivation.Clear();
            tankers.Clear();
            spikers.Clear();
            fuseballs.Clear();
            pulsars.Clear();
            fuseballScorePopups.Clear();
            developmentCollisionOrder.Clear();
            developmentCollisionOrder.AddRange(CurrentLevel.Spikes);
            if (CurrentLevel.Configuration.UsesLevel7RomWavePolicy)
                level7DeepCargoDirections.Clear();
            CurrentLevel.ResetAfterDeath(
                CurrentLevel.Configuration.UsesGenericRomDeathReconstruction);
            if (clearPendingPulsarSelections)
                pendingPulsarAdmissions.Clear();
            CurrentLevel.State = LevelState.Playing;
            ValidateLevel3WaveRepresentation();
            return;
        }

        // Reconstruction keeps the same Level/configuration; only a fresh wave creates a new Level.
        // Ordinary life loss: every active enemy, shot and bullet is discarded and unresolved
        // enemies re-enter as fresh Eggs. Destroyed enemies stay destroyed and score is kept.
        // Spikes are level geometry and persist.
        // Incitti's rimit belongs to the same-level attempt, not the reconstructed enemy objects.
        // Keep the latch even though fresh Eggs temporarily make its original trigger false.
        if (tankerTest)
        {
            ResetTankerScenarioAfterDeath();
            return;
        }

        ResetPlayerPosition();
        shots.Clear();
        RecordEnemyLifetimesInterruptedByPlayerDeath();
        enemyBullets.Clear();
        flippers.Clear();
        shotReleasedCargoPendingActivation.Clear();
        shotReleasedFuseballCargoPendingActivation.Clear();
        shotReleasedPulsarCargoPendingActivation.Clear();
        spikers.Clear();
        fuseballs.Clear();
        pulsars.Clear();
        fuseballScorePopups.Clear();
        developmentCollisionOrder.RemoveAll(target => target is not Spike);
        CurrentLevel.ResetAfterDeath();
        CurrentLevel.State = LevelState.Playing;
    }

    private void ResetPlayerPosition()
    {
        Player.ResetPosition(CurrentLevel.Configuration.InitialPlayerLane,
            CurrentLevel.Configuration.InitialPlayerLanePosition);
        shotTimer = 4;
    }

    private void UpdatePlayerDeath()
    {
        DeathPresentation.Advance();
        DeathTicks--;
        if (DeathTicks > 0)
            return;

        Player.Lives--;
        if (Player.Lives <= 0)
        {
            BeginGameOverPresentation();
            return;
        }

        ResetAfterDeath();
    }

    private void BeginGameOverPresentation()
    {
        // ROM's post-game flow is reduced to a display and vector interlude before the existing
        // terminal R-to-restart state; neither phase resumes combat or score accounting.
        RestoreProjection();
        enemyDestructionEffects.Clear();
        CurrentLevel.State = LevelState.GameOverPresentation;
        gameOverPresentationElapsedTicks = 0;
        gameOverDisplayTimeCounter = 0x20;
        GameOverEffect.Reset();
        shots.Clear();
        RecordEnemyLifetimesEndedByGameOver();
        enemyBullets.Clear();
        flippers.Clear();
        shotReleasedCargoPendingActivation.Clear();
        shotReleasedFuseballCargoPendingActivation.Clear();
        shotReleasedPulsarCargoPendingActivation.Clear();
        spikers.Clear();
        tankers.Clear();
        fuseballs.Clear();
        pulsars.Clear();
        fuseballScorePopups.Clear();
        developmentCollisionOrder.RemoveAll(target => target is not Spike);
        if (!tankerTest)
            CurrentLevel.ReturnSurvivorsToReserve();
    }

    private void UpdateGameOverPresentation()
    {
        gameOverPresentationElapsedTicks++;
        gameOverDisplayTimeCounter = (gameOverDisplayTimeCounter + 1) & 0xFF;
        if (gameOverPresentationElapsedTicks < GameOverTextDurationTicks)
            return;

        GameOverEffect.Start();
        CurrentLevel.State = LevelState.GameOverAnimation;
    }

    private void UpdateGameOverAnimation()
    {
        GameOverEffect.Advance();
        if (GameOverEffect.IsComplete)
            CurrentLevel.State = LevelState.GameOver;
    }

    private bool KillPlayer() => KillPlayerFrom(
        PlayerDeathCauseKind.Unknown);

    private bool KillPlayerFrom(
        PlayerDeathCauseKind cause,
        Enemy? responsibleActor = null,
        string? detail = null,
        EnemyBullet? responsibleProjectile = null)
    {
        // Single entry to the death lifecycle; the Playing guard prevents a second lethal event in
        // the same update from restarting the sequence or deducting another life.
        if (State != LevelState.Playing)
            return false;
        if (invincible)
            return false;

        RecordPlayerDeathCause(
            cause, responsibleActor, detail, responsibleProjectile);
        CancelPulsarAudio();
        DeathTicks = PlayerDeathTicks;
        DeathPresentation.Start();
        CurrentLevel.State = LevelState.PlayerDying;
        shots.Clear();
        return true;
    }

    private void RecordPlayerDeathCause(
        PlayerDeathCauseKind cause,
        Enemy? responsibleActor = null,
        string? detail = null,
        EnemyBullet? responsibleProjectile = null,
        Spike? responsibleSpike = null)
    {
        if (playerDeathProjectileSources is null)
            return;

        Enemy? projectileSource = responsibleProjectile is not null &&
            playerDeathProjectileSources.TryGetValue(
                responsibleProjectile, out Enemy? source)
                ? source
                : null;
        int lane = responsibleProjectile?.EdgeIndex ??
            responsibleActor?.EdgeIndex ??
            responsibleSpike?.EdgeIndex ??
            Player.EdgeIndex;
        float depth = responsibleProjectile?.Height ??
            responsibleActor?.Height ??
            responsibleSpike?.Height ??
            Player.Depth;
        LastPlayerDeathCause = new PlayerDeathCauseDiagnostic(
            ++PlayerDeathCauseSequence,
            simulationUpdate,
            CurrentLevel.Configuration.DisplayedLevel,
            cause,
            GetDiagnosticActorKind(
                responsibleActor ?? projectileSource),
            GetDiagnosticActorIdentity(
                responsibleActor ?? projectileSource),
            lane,
            depth,
            detail,
            responsibleProjectile is null
                ? null
                : $"projectile:{GetDevelopmentCollisionOrder(responsibleProjectile)}",
            GetDiagnosticActorKind(projectileSource),
            GetDiagnosticActorIdentity(projectileSource));
    }

    private string? GetDiagnosticActorIdentity(Enemy? actor) => actor switch
    {
        Flipper flipper when flipper.IsTankerCargo =>
            $"cargo-flipper:{flipper.CargoUnitId}",
        Flipper flipper when flipper.OriginalSlotId >= 0 =>
            $"original-flipper:{flipper.OriginalSlotId}",
        Flipper => $"flipper:{developmentCollisionOrder.IndexOf(actor)}",
        Tanker tanker => $"tanker:{tanker.OriginalSlotId}",
        Spiker spiker => $"spiker:{spiker.OriginalSlotId}",
        Fuseball fuseball when fuseball.IsTankerCargo =>
            $"cargo-fuseball:{fuseball.CargoUnitId}",
        Fuseball fuseball => $"original-fuseball:{fuseball.OriginalSlotId}",
        Pulsar pulsar when pulsar.IsTankerCargo =>
            $"cargo-pulsar:{pulsar.CargoUnitId}",
        Pulsar pulsar => $"original-pulsar:{pulsar.OriginalSlotId}",
        null => null,
        _ => $"other:{developmentCollisionOrder.IndexOf(actor)}"
    };

    private static string? GetDiagnosticActorKind(Enemy? actor) => actor switch
    {
        Flipper => nameof(Flipper),
        Tanker => nameof(Tanker),
        Spiker => nameof(Spiker),
        Fuseball => nameof(Fuseball),
        Pulsar => nameof(Pulsar),
        null => null,
        _ => actor.GetType().Name
    };

    internal (string? Kind, string? Identity)
        GetPlayerDeathProjectileSource(EnemyBullet projectile)
    {
        if (playerDeathProjectileSources is null ||
            !playerDeathProjectileSources.TryGetValue(projectile, out Enemy? source))
            return (null, null);
        return (
            GetDiagnosticActorKind(source),
            GetDiagnosticActorIdentity(source));
    }

    private void RecordPlayerShotProjectileInterception(
        Shot shot,
        EnemyBullet projectile)
    {
        if (playerShotProjectileInterceptions is null)
            return;
        (string? sourceKind, string? sourceIdentity) =
            GetPlayerDeathProjectileSource(projectile);
        playerShotProjectileInterceptions.Add(
            new PlayerShotProjectileInterceptionDiagnostic(
                simulationUpdate,
                projectile.EdgeIndex,
                shot.Height,
                projectile.Height,
                sourceKind,
                sourceIdentity));
    }

    private void UpdatePlayer(
        PlayerInput input,
        bool firingEnabled = true,
        int shotCooldownTicks = PlayerShotCooldownTicks)
    {
        UpdatePlayerFiring(input.Fire && firingEnabled, shotCooldownTicks);

        UpdatePlayerMovement(input);
    }

    private void UpdatePlayerMovement(PlayerInput input)
    {
        // Spinner delta is rotational; keys and the controller remain screen-direction controls.
        float spinnerMovement =
            input.MouseDeltaX * SpinnerSensitivity * CurrentLevel.ClockwiseLaneIndexDelta;
        float movement = spinnerMovement;
        if (input.Left)
            movement -= PlayerSpeed;
        if (input.Right)
            movement += PlayerSpeed;
        movement += input.ControllerAxis * PlayerSpeed;

        int laneTransitionCount = Player.MoveAlongTube(movement, CurrentLevel);
        for (int transition = 0; transition < laneTransitionCount; transition++)
            audioEvents.Play(AudioEvent.PlayerMove);
    }

    private void UpdateLevelApproach(PlayerInput input)
    {
        LevelApproach approach = CurrentApproach ??
            throw new InvalidOperationException("The approach state has no transition model.");
        UpdatePlayerMovement(input);
        if (approach.Advance())
        {
            totalLevelTimeSimulationTicks = 0;
            CurrentLevel.State = LevelState.Playing;
            CurrentApproach = null;
            CurrentTransitionStarfield = null;
        }
    }

    private IEnumerable<Enemy> GetZapperSourceOrder()
    {
        if (CurrentLevel.UsesProductionLedger ||
            CurrentLevel.SpikerDevelopmentWave || enemyBulletsTest || tankerTest ||
            naturalProgressionEnabled ||
            FuseballTest || PulsarTest)
            // Spikes are not Enemy instances; bullets remain in this source order and reject by default.
            return developmentCollisionOrder.OfType<Enemy>();

        // Normal Flipper waves keep creation order; their separate shot scan remains reversed.
        return flippers;
    }

    private void UpdatePlayerFiring(bool fireButtonDown, int cooldownTicks)
    {
        if (fireButtonDown && shotTimer >= cooldownTicks && shots.Count < MaximumShots)
        {
            shots.Add(new Shot { EdgeIndex = Player.EdgeIndex, Height = Player.Depth });
            shotTimer = 0;
            audioEvents.Play(AudioEvent.PlayerShot);
        }

        shotTimer++;
    }

    private void UpdatePlayerShots(bool spikesOnly = false)
    {
        for (int shotIndex = shots.Count - 1; shotIndex >= 0; shotIndex--)
        {
            Shot shot = shots[shotIndex];
            shot.Update();
            bool hit = shot.Height >= 0 && (spikesOnly
                ? CheckShotAgainstSpikes(shot)
                : (CurrentLevel.UsesProductionLedger ||
                CurrentLevel.SpikerDevelopmentWave || enemyBulletsTest || tankerTest ||
                FuseballTest || PulsarTest)
                    ? CheckShotAgainstDevelopmentTargets(shot)
                    : CheckShotAgainstFlippers(shot));
            if (hit || shot.Height < 0)
                shots.RemoveAt(shotIndex);
        }
    }

    private bool CheckShotAgainstSpikes(Shot shot)
    {
        foreach (Spike spike in CurrentLevel.Spikes)
        {
            if (!spike.IsHitBy(shot))
                continue;

            HitSpike(spike);
            return true;
        }

        return false;
    }

    private void HitSpike(Spike spike)
    {
        spike.Shorten();
        Score.Add(1);
        audioEvents.Play(AudioEvent.SpikeHit);
        if (!spike.IsDepleted)
            return;

        CurrentLevel.RemoveSpike(spike);
        developmentCollisionOrder.Remove(spike);
    }

    private bool CheckShotAgainstFlippers(Shot shot)
    {
        for (int flipperIndex = flippers.Count - 1; flipperIndex >= 0; flipperIndex--)
        {
            if (!flippers[flipperIndex].IsHitBy(shot))
                continue;

            Flipper flipper = flippers[flipperIndex];
            enemyDestructionEffects.Add(flipper.EdgeIndex, flipper.Height);
            RecordEnemyLifetimeEnded(
                flipper, EnemyLifetimeTerminationReason.DestroyedByPlayerShot);
            flippers.RemoveAt(flipperIndex);
            developmentCollisionOrder.Remove(flipper);
            CurrentLevel.RecordEnemyDestroyed();
            Score.Add(150);
            audioEvents.Play(AudioEvent.EnemyDestroyed);
            return true;
        }

        for (int bulletIndex = enemyBullets.Count - 1; bulletIndex >= 0; bulletIndex--)
        {
            EnemyBullet bullet = enemyBullets[bulletIndex];
            if (!bullet.IsHitBy(shot))
                continue;

            RecordPlayerShotProjectileInterception(shot, bullet);
            enemyDestructionEffects.Add(bullet.EdgeIndex, bullet.Height);
            enemyBullets.RemoveAt(bulletIndex);
            developmentCollisionOrder.Remove(bullet);
            Score.Add(25);
            return true;
        }

        return false;
    }

    private void HatchEggs()
    {
        if (CurrentLevel.UsesProductionLedger)
        {
            CurrentLevel.HatchReadyMixedEnemies(
                CreateLevel3MixedEnemy, AddHatchedEnemy);
            return;
        }

        // Active Flippers count through rim and delayed-zap states. Blocked Eggs are
        // the C# translation, not the ROM's literal pending-entry mechanism.
        while ((!HasProductionFlipperLimit ||
                flippers.Count < MaximumActiveProductionFlippers) &&
            (tankerTest
            ? CurrentLevel.HatchReadyEnemyWithIdentity(CreateTankerWaveEnemy)
            : CurrentLevel.HatchReadyEnemy(CreateHatchedEnemy)) is Enemy enemy)
            AddHatchedEnemy(enemy);
    }

    private void AddHatchedEnemy(Enemy enemy)
    {
        if (enemy is Flipper flipper)
            flippers.Add(flipper);
        else if (enemy is Spiker spiker)
            spikers.Add(spiker);
        else if (enemy is Tanker tanker)
            tankers.Add(tanker);
        else if (enemy is Fuseball fuseball)
            fuseballs.Add(fuseball);
        else if (enemy is Pulsar pulsar)
            pulsars.Add(pulsar);
        else
            throw new InvalidOperationException($"Unsupported hatched enemy type {enemy.GetType().Name}.");

        if (CurrentLevel.UsesProductionLedger || CurrentLevel.SpikerDevelopmentWave ||
            FlipperBulletFiringEnabled || tankerTest || FuseballTest || PulsarTest)
            developmentCollisionOrder.Add(enemy);
    }

    private Enemy? CreateLevel3MixedEnemy(Egg egg)
    {
        Level3WaveLedger ledger = CurrentLevel.Level3Ledger
            ?? throw new InvalidOperationException("Level 3 mixed wave has no identity ledger.");
        if (CurrentLevel.Configuration.UsesLevel32RomWavePolicy &&
            egg.CargoUnitId >= 0 &&
            !Level32WaveSelection.CanAdmitCargoFlipper(
                CountProductionActiveEnemyUnitsIncludingPulsars()))
            return null;
        if (CurrentLevel.Configuration.UsesLevel33RomWavePolicy &&
            egg.CargoUnitId >= 0 &&
            !Level33WaveSelection.CanAdmitCargo(
                CountProductionActiveEnemyUnitsIncludingPulsars()))
            return null;
        if (CurrentLevel.Configuration.UsesLevel34RomWavePolicy &&
            egg.CargoUnitId >= 0 &&
            !Level34WaveSelection.CanAdmitCargo(
                CountProductionActiveEnemyUnitsIncludingPulsars()))
            return null;
        if (CurrentLevel.Configuration.UsesLevel35RomWavePolicy &&
            egg.CargoUnitId >= 0 &&
            !Level35WaveSelection.CanAdmitCargo(
                CountProductionActiveEnemyUnitsIncludingPulsars()))
            return null;
        if (CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy &&
            egg.CargoUnitId >= 0 &&
            !Level36Through38WaveSelection.CanAdmitCargo(
                CountProductionActiveEnemyUnitsIncludingPulsars()))
            return null;
        if (CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy &&
            egg.CargoUnitId >= 0 &&
            !Level39Through43WaveSelection.CanAdmitCargo(
                CountProductionActiveEnemyUnitsIncludingPulsars()))
            return null;
        if (CurrentLevel.Configuration.UsesLevel16RomWavePolicy &&
            egg.CargoUnitId >= 0 &&
            !Level16WaveSelection.CanAdmitCargoFlipper(CountProductionActiveEnemyUnits()))
            return null;
        // Reserve one additional physical slot per carrier for its eventual second child.
        // A blocked hatch stays an Egg, including cargo re-entry, until capacity is available.
        if ((CurrentLevel.Configuration.UsesLevel11RomWavePolicy ||
             CurrentLevel.Configuration.UsesLevel12RomWavePolicy ||
             CurrentLevel.Configuration.UsesLevel13RomWavePolicy ||
             CurrentLevel.Configuration.UsesLevel14RomWavePolicy ||
             CurrentLevel.Configuration.UsesLevel11ParameterDevelopmentBaseline) &&
            (CountProductionActiveEnemyUnits() >=
                (CurrentLevel.Configuration.UsesLevel14RomWavePolicy
                    ? Level14WaveSelection.MaximumActiveEnemies
                    : CurrentLevel.Configuration.UsesLevel13RomWavePolicy
                        ? Level13WaveSelection.MaximumActiveEnemies
                        : CurrentLevel.Configuration.UsesLevel12RomWavePolicy
                            ? Level12WaveSelection.MaximumActiveEnemies
                            : Level11WaveSelection.MaximumActiveEnemies) ||
             CountProductionActiveEnemyUnits() + tankers.Count >=
                (CurrentLevel.Configuration.UsesLevel14RomWavePolicy
                    ? Level14WaveSelection.MaximumPhysicalEnemySlots
                    : CurrentLevel.Configuration.UsesLevel13RomWavePolicy
                        ? Level13WaveSelection.MaximumPhysicalEnemySlots
                        : CurrentLevel.Configuration.UsesLevel12RomWavePolicy
                            ? Level12WaveSelection.MaximumPhysicalEnemySlots
                            : Level11WaveSelection.MaximumPhysicalEnemySlots)))
            return null;
        Level3OriginalType? diagnosticType = null;
        if (HasLevel3MixedAdmissionDiagnostic &&
            !TrySelectLevel3DiagnosticType(egg, ledger, out diagnosticType))
            return null;
        if (HasLevel4AdmissionDiagnostic &&
            !TrySelectLevel4DiagnosticType(egg, ledger, out diagnosticType))
            return null;
        if (HasLevel5AdmissionDiagnostic &&
            !TrySelectLevel5DiagnosticType(egg, ledger, out diagnosticType))
            return null;
        if (HasLevel6AdmissionDiagnostic &&
            !TrySelectLevel6DiagnosticType(egg, ledger, out diagnosticType))
            return null;
        if (HasLevel7AdmissionDiagnostic &&
            !TrySelectLevel7DiagnosticType(egg, ledger, out diagnosticType))
            return null;

        if (egg.CargoUnitId >= 0)
        {
            if (egg.OriginalSlotId >= 0)
                throw new InvalidOperationException("A Level 3 Egg cannot hold both identity namespaces.");
            if (CurrentLevel.Configuration.UsesLevel19RomWavePolicy &&
                !Level19WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            if (CurrentLevel.Configuration.UsesLevel20RomWavePolicy &&
                !Level20WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            if (CurrentLevel.Configuration.UsesLevel21RomWavePolicy &&
                !Level21WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            if (CurrentLevel.Configuration.UsesLevel22RomWavePolicy &&
                !Level22WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            if (CurrentLevel.Configuration.UsesLevel23RomWavePolicy &&
                !Level23WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            if (CurrentLevel.Configuration.UsesLevel24RomWavePolicy &&
                !Level24WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            if (CurrentLevel.Configuration.UsesLevel25RomWavePolicy &&
                !Level25WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            if (CurrentLevel.Configuration.UsesLevel26RomWavePolicy &&
                !Level26WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            if (CurrentLevel.Configuration.UsesLevel29RomWavePolicy &&
                !Level29WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            if (CurrentLevel.Configuration.UsesLevel31RomWavePolicy &&
                !Level31WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            if (CurrentLevel.Configuration.UsesLevel30RomWavePolicy &&
                !Level30WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            if (CurrentLevel.Configuration.UsesLevel27RomWavePolicy &&
                !Level27WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            if (CurrentLevel.Configuration.UsesLevel18RomWavePolicy &&
                !Level18WaveSelection.CanAdmitCargoFlipper(
                    CountProductionActiveEnemyUnitsIncludingPulsars()))
                return null;
            TankerCargoSpecies cargoSpecies = ledger.GetCargoSpecies(egg.CargoUnitId);
            ledger.MarkCargoActive(egg.CargoUnitId);
            if (CurrentLevel.Configuration.UsesLevel33RomWavePolicy &&
                cargoSpecies == TankerCargoSpecies.Fuseball)
                return new Fuseball(egg.EdgeIndex, cargoUnitId: egg.CargoUnitId);
            if (CurrentLevel.Configuration.UsesLevel34RomWavePolicy &&
                cargoSpecies == TankerCargoSpecies.Fuseball)
                return new Fuseball(egg.EdgeIndex, cargoUnitId: egg.CargoUnitId);
            if (CurrentLevel.Configuration.UsesLevel35RomWavePolicy &&
                cargoSpecies == TankerCargoSpecies.Fuseball)
                return new Fuseball(egg.EdgeIndex, cargoUnitId: egg.CargoUnitId);
            if (CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy &&
                cargoSpecies == TankerCargoSpecies.Fuseball)
                return new Fuseball(egg.EdgeIndex, cargoUnitId: egg.CargoUnitId);
            if (CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy &&
                cargoSpecies == TankerCargoSpecies.Fuseball)
                return new Fuseball(egg.EdgeIndex, cargoUnitId: egg.CargoUnitId);
            if (CurrentLevel.Configuration.UsesLevel65Through80RomWavePolicy &&
                cargoSpecies == TankerCargoSpecies.Fuseball)
                return new Fuseball(
                    egg.EdgeIndex,
                    CurrentLevel.Configuration.FuseballMovementSpeed,
                    cargoUnitId: egg.CargoUnitId);
            if (CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy &&
                cargoSpecies == TankerCargoSpecies.Pulsar)
                return Pulsar.CreateFreshTankerCargo(
                    egg.EdgeIndex, egg.CargoUnitId,
                    CurrentLevel.Configuration.PulsarMovement);
            if (CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy &&
                cargoSpecies == TankerCargoSpecies.Pulsar)
                return Pulsar.CreateFreshTankerCargo(
                    egg.EdgeIndex, egg.CargoUnitId,
                    CurrentLevel.Configuration.PulsarMovement);
            if (CurrentLevel.Configuration.UsesLevel65Through80RomWavePolicy &&
                cargoSpecies == TankerCargoSpecies.Pulsar)
                return Pulsar.CreateFreshTankerCargo(
                    egg.EdgeIndex, egg.CargoUnitId,
                    CurrentLevel.Configuration.PulsarMovement);
            if (cargoSpecies != TankerCargoSpecies.Flipper)
                throw new InvalidOperationException(
                    $"No production actor factory is defined for Tanker cargo species {cargoSpecies}.");

            int? programmedDirection = level7DeepCargoDirections.TryGetValue(
                egg.CargoUnitId, out int direction) ? direction : null;
            bool useLevel5SpikeSensitiveProgram =
                CurrentLevel.Configuration.BelowRimFlipperProgram ==
                BelowRimFlipperProgram.Level5SpikeSensitive;
            bool useLevel9SpikeSensitiveProgram =
                CurrentLevel.Configuration.BelowRimFlipperProgram ==
                BelowRimFlipperProgram.Level9SpikeSensitive;
            // Re-entry cargo can pivot below the rim before rim pursuit assigns its direction.
            int? initialDirection = useLevel5SpikeSensitiveProgram
                ? CurrentLevel.FindReferenceShortestDirection(
                    egg.EdgeIndex, Player.EdgeIndex, NextRandomInclusive)
                : useLevel9SpikeSensitiveProgram ||
                  CurrentLevel.Configuration.BelowRimFlipperProgram ==
                    BelowRimFlipperProgram.EightAdvanceTurn ||
                  CurrentLevel.Configuration.UsesLevel17RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel16FlipperCargoReuse ||
                  CurrentLevel.Configuration.UsesLevel20RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel21RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel22RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel23RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel24RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel25RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel27RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel14RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel33RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel34RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel35RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy ||
                  CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy
                    ? egg.MovementDirection
                : null;
            return Flipper.CreateFreshTankerCargo(
                egg.EdgeIndex, egg.CargoUnitId, programmedDirection,
                useLevel5SpikeSensitiveProgram, initialDirection,
                useLevel9SpikeSensitiveProgram,
                CurrentLevel.Configuration.BelowRimFlipperProgram ==
                    BelowRimFlipperProgram.EightAdvanceTurn
                    ? TankerCargoMovementProgram.EightAdvanceTurn
                    : CurrentLevel.Configuration.UsesLevel17RomWavePolicy
                    ? TankerCargoMovementProgram.Level17Straight07
                    : CurrentLevel.Configuration.UsesLevel33RomWavePolicy
                    ? TankerCargoMovementProgram.Straight07
                    : CurrentLevel.Configuration.UsesLevel34RomWavePolicy
                    ? TankerCargoMovementProgram.EightAdvanceTurn
                    : CurrentLevel.Configuration.UsesLevel35RomWavePolicy
                    ? TankerCargoMovementProgram.EightAdvanceTurn
                    : CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy
                    ? CurrentLevel.Configuration.BelowRimFlipperProgram ==
                        BelowRimFlipperProgram.Straight07
                        ? TankerCargoMovementProgram.Straight07
                        : TankerCargoMovementProgram.Existing
                    : CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy
                    ? CurrentLevel.Configuration.BelowRimFlipperProgram switch
                    {
                        BelowRimFlipperProgram.Straight07 => TankerCargoMovementProgram.Straight07,
                        BelowRimFlipperProgram.PlayerRelativeFlipAwayFourAdvance =>
                            TankerCargoMovementProgram.PlayerRelativeFlipAwayFourAdvance,
                        BelowRimFlipperProgram.Level11Repeating24 =>
                            TankerCargoMovementProgram.Repeating24,
                        BelowRimFlipperProgram.Level16Repeating24 =>
                            TankerCargoMovementProgram.Repeating24,
                        _ => TankerCargoMovementProgram.Existing
                    }
                    : CurrentLevel.Configuration.UsesLevel20RomWavePolicy
                    ? TankerCargoMovementProgram.Straight07
                    : CurrentLevel.Configuration.UsesLevel21RomWavePolicy
                    ? TankerCargoMovementProgram.Existing
                    : CurrentLevel.Configuration.UsesLevel22RomWavePolicy
                    ? TankerCargoMovementProgram.EightAdvanceTurn
                    : CurrentLevel.Configuration.UsesLevel16FlipperCargoReuse
                    ? TankerCargoMovementProgram.Repeating24
                    : CurrentLevel.Configuration.UsesLevel25RomWavePolicy
                    ? TankerCargoMovementProgram.Straight07
                    : CurrentLevel.Configuration.UsesLevel26RomWavePolicy
                    ? TankerCargoMovementProgram.PlayerRelativeFlipAwayFourAdvance
                    : CurrentLevel.Configuration.UsesLevel30RomWavePolicy
                    ? TankerCargoMovementProgram.Straight07
                    : CurrentLevel.Configuration.UsesLevel27RomWavePolicy
                    ? TankerCargoMovementProgram.Repeating24
                    : CurrentLevel.Configuration.UsesLevel14RomWavePolicy
                        ? TankerCargoMovementProgram.Straight07
                        : TankerCargoMovementProgram.Existing);
        }

        int originalId = egg.OriginalSlotId;
        if (originalId < 0)
            throw new InvalidOperationException("A production Level 3 Egg has no stable identity.");

        Level3OriginalType selectedType = ledger.GetOriginalType(originalId);
        if (selectedType == Level3OriginalType.Unselected)
        {
            if (CurrentLevel.Configuration.PulsarBehavior is not null &&
                pendingPulsarAdmissions.TryGetValue(
                    originalId, out Level3OriginalType pendingType))
            {
                selectedType = pendingType;
            }
            else if (diagnosticType is Level3OriginalType admittedType)
            {
                selectedType = admittedType;
            }
            else if (CurrentLevel.Configuration.UsesLevel8RomWavePolicy)
            {
                Level3OriginalType? level8SelectedType = Level8WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    CountProductionActiveEnemyUnits(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level8SelectedType is null)
                    return null;
                selectedType = level8SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel9RomWavePolicy)
            {
                Level3OriginalType? level9SelectedType = Level9WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    CountProductionActiveEnemyUnits(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level9SelectedType is null)
                    return null;
                selectedType = level9SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel34RomWavePolicy)
            {
                Level3OriginalType? level34SelectedType =
                    Level34WaveSelection.SelectOriginalType(
                        NextRandomInclusive,
                        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Tanker),
                        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Pulsar),
                        GetLevel34FuseballUnits(ledger),
                        GetLevel34FlipperUnits(ledger),
                        CountProductionActiveEnemyUnitsIncludingPulsars());
                if (level34SelectedType is null)
                    return null;
                selectedType = level34SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy)
            {
                Level3OriginalType? level36To38SelectedType =
                    Level36Through38WaveSelection.SelectOriginalType(
                        NextRandomInclusive,
                        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Tanker),
                        GetLevel36Through38PulsarUnits(ledger),
                        GetLevel36Through38FuseballUnits(ledger),
                        GetLevel36Through38FlipperUnits(ledger),
                        CountProductionActiveEnemyUnitsIncludingPulsars());
                if (level36To38SelectedType is null)
                    return null;
                selectedType = level36To38SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy)
            {
                Level3OriginalType? level39To43SelectedType =
                    Level39Through43WaveSelection.SelectOriginalType(
                        NextRandomInclusive,
                        CurrentLevel.Configuration.DisplayedLevel,
                        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Tanker),
                            spikers.Count,
                        GetLevel39Through43PulsarUnits(ledger),
                        GetLevel39Through43FuseballUnits(ledger),
                        GetLevel39Through43FlipperUnits(ledger),
                        CountProductionActiveEnemyUnitsIncludingPulsars());
                if (level39To43SelectedType is null)
                    return null;
                selectedType = level39To43SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel35RomWavePolicy)
            {
                Level3OriginalType? level35SelectedType =
                    Level35WaveSelection.SelectOriginalType(
                        NextRandomInclusive,
                        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Tanker),
                        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Pulsar),
                        GetLevel35FuseballUnits(ledger),
                        GetLevel35FlipperUnits(ledger),
                        CountProductionActiveEnemyUnitsIncludingPulsars());
                if (level35SelectedType is null)
                    return null;
                selectedType = level35SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel33RomWavePolicy)
            {
                Level3OriginalType? level33SelectedType =
                    Level33WaveSelection.SelectOriginalType(
                        NextRandomInclusive,
                        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Tanker),
                        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Pulsar),
                        GetLevel33FuseballUnits(ledger),
                        GetLevel33FlipperUnits(ledger),
                        CountProductionActiveEnemyUnitsIncludingPulsars());
                if (level33SelectedType is null)
                    return null;
                selectedType = level33SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel32RomWavePolicy)
            {
                Level3OriginalType? level32SelectedType = Level32WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level32SelectedType is null)
                    return null;
                selectedType = level32SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel31RomWavePolicy)
            {
                Level3OriginalType? level31SelectedType = Level31WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level31SelectedType is null)
                    return null;
                selectedType = level31SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel11RomWavePolicy ||
                     CurrentLevel.Configuration.UsesLevel11ParameterDevelopmentBaseline)
            {
                Level3OriginalType? level11SelectedType = Level11WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnits(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level11SelectedType is null)
                    return null;
                selectedType = level11SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel12RomWavePolicy)
            {
                Level3OriginalType? level12SelectedType = Level12WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnits(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level12SelectedType is null)
                    return null;
                selectedType = level12SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel13RomWavePolicy)
            {
                Level3OriginalType? level13SelectedType = Level13WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnits(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level13SelectedType is null)
                    return null;
                selectedType = level13SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel16RomWavePolicy)
            {
                Level3OriginalType? level16SelectedType = Level16WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnits(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level16SelectedType is null)
                    return null;
                selectedType = level16SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel17RomWavePolicy)
            {
                Level3OriginalType? level17SelectedType = Level17WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    CountProductionActiveEnemyUnits(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level17SelectedType is null)
                    return null;
                selectedType = level17SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel18RomWavePolicy)
            {
                Level3OriginalType? level18SelectedType = Level18WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level18SelectedType is null)
                    return null;
                selectedType = level18SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel19RomWavePolicy)
            {
                Level3OriginalType? level19SelectedType = Level19WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level19SelectedType is null)
                    return null;
                selectedType = level19SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel20RomWavePolicy)
            {
                Level3OriginalType? level20SelectedType = Level20WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level20SelectedType is null)
                    return null;
                selectedType = level20SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel21RomWavePolicy)
            {
                Level3OriginalType? level21SelectedType = Level21WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level21SelectedType is null)
                    return null;
                selectedType = level21SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel22RomWavePolicy)
            {
                Level3OriginalType? level22SelectedType = Level22WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level22SelectedType is null)
                    return null;
                selectedType = level22SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel24RomWavePolicy)
            {
                Level3OriginalType? level24SelectedType = Level24WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level24SelectedType is null)
                    return null;
                selectedType = level24SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel30RomWavePolicy)
            {
                Level3OriginalType? level30SelectedType = Level30WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level30SelectedType is null)
                    return null;
                selectedType = level30SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel29RomWavePolicy)
            {
                Level3OriginalType? level29SelectedType = Level29WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level29SelectedType is null)
                    return null;
                selectedType = level29SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel27RomWavePolicy)
            {
                Level3OriginalType? levelSelectedType =
                    CurrentLevel.Configuration.UsesLevel28RomWavePolicy
                        ? Level28WaveSelection.SelectOriginalType(
                            NextRandomInclusive,
                            tankers.Count,
                            spikers.Count,
                            PulsarUnitsForWaveSelection,
                            fuseballs.Count,
                            CountProductionActiveEnemyUnitsIncludingPulsars(),
                            CountActiveAndLatentFlipperTypeUnits())
                        : Level27WaveSelection.SelectOriginalType(
                            NextRandomInclusive,
                            tankers.Count,
                            spikers.Count,
                            PulsarUnitsForWaveSelection,
                            fuseballs.Count,
                            CountProductionActiveEnemyUnitsIncludingPulsars(),
                            CountActiveAndLatentFlipperTypeUnits());
                if (levelSelectedType is null)
                    return null;
                selectedType = levelSelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel26RomWavePolicy)
            {
                Level3OriginalType? level26SelectedType = Level26WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level26SelectedType is null)
                    return null;
                selectedType = level26SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel25RomWavePolicy)
            {
                Level3OriginalType? level25SelectedType = Level25WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level25SelectedType is null)
                    return null;
                selectedType = level25SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel23RomWavePolicy)
            {
                Level3OriginalType? level23SelectedType = Level23WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    PulsarUnitsForWaveSelection,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnitsIncludingPulsars(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level23SelectedType is null)
                    return null;
                selectedType = level23SelectedType.Value;
            }
            else if (CurrentLevel.Configuration.UsesLevel14RomWavePolicy)
            {
                Level3OriginalType? level14SelectedType = Level14WaveSelection.SelectOriginalType(
                    NextRandomInclusive,
                    tankers.Count,
                    spikers.Count,
                    fuseballs.Count,
                    CountProductionActiveEnemyUnits(),
                    CountActiveAndLatentFlipperTypeUnits());
                if (level14SelectedType is null)
                    return null;
                selectedType = level14SelectedType.Value;
            }
            else
            {
                selectedType = CurrentLevel.Configuration.NormalEnemyComposition ==
                    LevelEnemyComposition.FlippersTankersAndSpikers
                    ? SelectLevel4OriginalType()
                    : SelectLevel3OriginalType();
            }
            if (selectedType == Level3OriginalType.Tanker &&
                !CurrentLevel.Configuration.UsesLevel7RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel8RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel16RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel32RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel33RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel34RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel35RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel18RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel19RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel20RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel21RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel22RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel23RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel24RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel25RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel26RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel27RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel29RomWavePolicy &&
                !HasLevel5AdmissionDiagnostic &&
                !HasLevel6AdmissionDiagnostic)
                Level3WaveSelection.SelectTwoFlipperCargo(NextRandomInclusive);
        }

        if (selectedType == Level3OriginalType.Spiker)
        {
            if (CurrentLevel.Configuration.UsesLevel33RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel34RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel35RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy)
                return null;
            if (CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy &&
                (spikers.Count >= Level39Through43WaveSelection.MaximumSpikers(
                     CurrentLevel.Configuration.DisplayedLevel) ||
                 !Level39Through43WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel32RomWavePolicy &&
                (spikers.Count >= Level32WaveSelection.MaximumSpikers ||
                 !Level32WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel31RomWavePolicy &&
                (spikers.Count >= Level31WaveSelection.MaximumSpikers ||
                 !Level31WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel30RomWavePolicy &&
                (spikers.Count >= Level30WaveSelection.MaximumSpikers ||
                 !Level30WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel29RomWavePolicy &&
                (spikers.Count >= Level29WaveSelection.MaximumSpikers ||
                 !Level29WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel28RomWavePolicy &&
                (spikers.Count >= Level28WaveSelection.MaximumSpikers ||
                 !Level28WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel27RomWavePolicy &&
                (spikers.Count >= Level27WaveSelection.MaximumSpikers ||
                 !Level27WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel26RomWavePolicy &&
                (spikers.Count >= Level26WaveSelection.MaximumSpikers ||
                 !Level26WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel25RomWavePolicy &&
                (spikers.Count >= Level25WaveSelection.MaximumSpikers ||
                 !Level25WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel24RomWavePolicy &&
                (spikers.Count >= Level24WaveSelection.MaximumSpikers ||
                 !Level24WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel23RomWavePolicy &&
                (spikers.Count >= Level23WaveSelection.MaximumSpikers ||
                 !Level23WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel22RomWavePolicy &&
                (spikers.Count >= Level22WaveSelection.MaximumSpikers ||
                 !Level22WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel21RomWavePolicy &&
                (spikers.Count >= Level21WaveSelection.MaximumSpikers ||
                 !Level21WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel20RomWavePolicy &&
                (spikers.Count >= Level20WaveSelection.MaximumSpikers ||
                 !Level20WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel16RomWavePolicy &&
                (spikers.Count >= Level16WaveSelection.MaximumSpikers ||
                 !Level16WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Spiker, CountProductionActiveEnemyUnits())))
                return null;
            if (!HasLevel5AdmissionDiagnostic && !HasLevel6AdmissionDiagnostic &&
                spikers.Count > 3)
                return null;

            float speed = CurrentLevel.Configuration.UsesLevel7RomWavePolicy
                ? level7SpikerSpeedOverride ?? Tanker.DevelopmentClimbSpeed
                : CurrentLevel.Configuration.UsesLevel9RomWavePolicy
                    ? level9SpikerSpeedOverride ??
                        LevelConfiguration.Level9ProductionSpikerSpeed
                    : CurrentLevel.Configuration.UsesLevel20RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level20WaveSelection.SpikerSpeedRaw,
                            Level20WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel21RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level21WaveSelection.SpikerSpeedRaw,
                            Level21WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel24RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level24WaveSelection.SpikerSpeedRaw,
                            Level24WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel25RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level25WaveSelection.SpikerSpeedRaw,
                            Level25WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel26RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level26WaveSelection.SpikerSpeedRaw,
                            Level26WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel32RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level32WaveSelection.SpikerSpeedRaw,
                            Level32WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel31RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level31WaveSelection.SpikerSpeedRaw,
                            Level31WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel30RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level30WaveSelection.SpikerSpeedRaw,
                            Level30WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel29RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level29WaveSelection.SpikerSpeedRaw,
                            Level29WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel27RomWavePolicy
                        ? CurrentLevel.Configuration.UsesLevel28RomWavePolicy
                            ? ActiveSpikerSpeedResolver.Resolve(
                                eligible: true,
                                Level28WaveSelection.SpikerSpeedRaw,
                                Level28WaveSelection.MediumSpikerSpeed)
                            : ActiveSpikerSpeedResolver.Resolve(
                                eligible: true,
                                Level27WaveSelection.SpikerSpeedRaw,
                                Level27WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel23RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level23WaveSelection.SpikerSpeedRaw,
                            Level23WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel22RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level22WaveSelection.SpikerSpeedRaw,
                            Level22WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel17RomWavePolicy
                        ? Level17WaveSelection.MediumSpikerSpeed
                    : CurrentLevel.Configuration.UsesLevel49Through64RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level49Through64WaveSelection.SpikerSpeedRaw,
                            Level49Through64WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel44Through48RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level44Through48WaveSelection.SpikerSpeedRaw,
                            Level44Through48WaveSelection.MediumSpikerSpeed)
                    : CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy
                        ? ActiveSpikerSpeedResolver.Resolve(
                            eligible: true,
                            Level27WaveSelection.SpikerSpeedRaw,
                            Level27WaveSelection.MediumSpikerSpeed)
                        : (CurrentLevel.Configuration.EffectiveGameplayParameterLevel - 1) / 48f +
                            2.5f + (float)(random.NextDouble() * 2);
            Spiker spiker = new(egg.EdgeIndex, speed, originalId);
            if (ledger.GetOriginalState(originalId) == Level3OriginalState.Egg)
                ledger.CommitOriginalAsSpiker(originalId);
            return spiker;
        }

        if (selectedType == Level3OriginalType.Tanker)
        {
            TankerCargoSpecies cargoSpecies = TankerCargoSpecies.Flipper;
            if (CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy)
            {
                int selectedTankers =
                    ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Tanker);
                if (ledger.GetOriginalType(originalId) == Level3OriginalType.Unselected)
                    selectedTankers++;
                int selectedTankerMaximum =
                    CurrentLevel.Configuration.UsesLevel81Through96RomWavePolicy
                        ? Level81Through99WaveSelection.MaximumTankers
                        : CurrentLevel.Configuration.UsesLevel49Through64RomWavePolicy
                        ? Level49Through64WaveSelection.MaximumTankersForLevel(
                            CurrentLevel.Configuration.DisplayedLevel)
                        : CurrentLevel.Configuration.UsesLevel44Through48RomWavePolicy
                        ? Level44Through48WaveSelection.MaximumTankers(
                            CurrentLevel.Configuration.DisplayedLevel)
                        : Level39Through43WaveSelection.MaximumTankers;
                if (selectedTankers > selectedTankerMaximum ||
                    !Level39Through43WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Tanker,
                        CountProductionActiveEnemyUnitsIncludingPulsars()))
                    return null;

                IReadOnlyList<int> existingCargo = ledger.GetCargoIdsForOriginal(originalId);
                if (existingCargo.Count == Tanker.CarriedCargoUnitCount)
                    cargoSpecies = ledger.GetTankerCargoSpecies(originalId);
                else
                {
                    TankerCargoSpecies? selectedCargoSpecies =
                        Level39Through43WaveSelection.SelectTankerCargoSpecies(
                            NextRandomInclusive,
                            CurrentLevel.Configuration.DisplayedLevel,
                            GetLevel39Through43FlipperUnits(ledger),
                            GetLevel39Through43PulsarUnits(ledger),
                            GetLevel39Through43FuseballUnits(ledger));
                    if (selectedCargoSpecies is null)
                        return null;
                    cargoSpecies = selectedCargoSpecies.Value;
                }
            }
            if (CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy)
            {
                int selectedTankers =
                    ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Tanker);
                if (ledger.GetOriginalType(originalId) == Level3OriginalType.Unselected)
                    selectedTankers++;
                if (selectedTankers > Level36Through38WaveSelection.MaximumTankers ||
                    !Level36Through38WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Tanker,
                        CountProductionActiveEnemyUnitsIncludingPulsars()))
                    return null;

                IReadOnlyList<int> existingCargo = ledger.GetCargoIdsForOriginal(originalId);
                if (existingCargo.Count == Tanker.CarriedCargoUnitCount)
                    cargoSpecies = ledger.GetTankerCargoSpecies(originalId);
                else
                {
                    TankerCargoSpecies? selectedCargoSpecies =
                        Level36Through38WaveSelection.SelectTankerCargoSpecies(
                            NextRandomInclusive,
                            GetLevel36Through38FlipperUnits(ledger),
                            GetLevel36Through38PulsarUnits(ledger),
                            GetLevel36Through38FuseballUnits(ledger));
                    if (selectedCargoSpecies is null)
                        return null;
                    cargoSpecies = selectedCargoSpecies.Value;
                }
            }
            if (CurrentLevel.Configuration.UsesLevel35RomWavePolicy)
            {
                int selectedTankers =
                    ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Tanker);
                if (ledger.GetOriginalType(originalId) == Level3OriginalType.Unselected)
                    selectedTankers++;
                if (selectedTankers > Level35WaveSelection.MaximumTankers ||
                    !Level35WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Tanker,
                        CountProductionActiveEnemyUnitsIncludingPulsars()))
                    return null;

                IReadOnlyList<int> existingCargo = ledger.GetCargoIdsForOriginal(originalId);
                if (existingCargo.Count == Tanker.CarriedCargoUnitCount)
                    cargoSpecies = ledger.GetTankerCargoSpecies(originalId);
                else
                {
                    TankerCargoSpecies? selectedCargoSpecies =
                        Level35WaveSelection.SelectTankerCargoSpecies(
                            NextRandomInclusive,
                            GetLevel35FlipperUnits(ledger),
                            GetLevel35FuseballUnits(ledger));
                    if (selectedCargoSpecies is null)
                        return null;
                    cargoSpecies = selectedCargoSpecies.Value;
                }
            }
            if (CurrentLevel.Configuration.UsesLevel34RomWavePolicy)
            {
                int selectedTankers =
                    ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Tanker);
                if (ledger.GetOriginalType(originalId) == Level3OriginalType.Unselected)
                    selectedTankers++;
                if (selectedTankers > Level34WaveSelection.MaximumTankers ||
                    !Level34WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Tanker,
                        CountProductionActiveEnemyUnitsIncludingPulsars()))
                    return null;

                IReadOnlyList<int> existingCargo = ledger.GetCargoIdsForOriginal(originalId);
                if (existingCargo.Count == Tanker.CarriedCargoUnitCount)
                    cargoSpecies = ledger.GetTankerCargoSpecies(originalId);
                else
                {
                    TankerCargoSpecies? selectedCargoSpecies =
                        Level34WaveSelection.SelectTankerCargoSpecies(
                            NextRandomInclusive,
                            GetLevel34FlipperUnits(ledger),
                            GetLevel34FuseballUnits(ledger));
                    if (selectedCargoSpecies is null)
                        return null;
                    cargoSpecies = selectedCargoSpecies.Value;
                }
            }
            if (CurrentLevel.Configuration.UsesLevel33RomWavePolicy)
            {
                int selectedTankers =
                    ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Tanker);
                if (ledger.GetOriginalType(originalId) == Level3OriginalType.Unselected)
                    selectedTankers++;
                if (selectedTankers > Level33WaveSelection.MaximumTankers ||
                    !Level33WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Tanker,
                        CountProductionActiveEnemyUnitsIncludingPulsars()))
                    return null;

                IReadOnlyList<int> existingCargo = ledger.GetCargoIdsForOriginal(originalId);
                if (existingCargo.Count == Tanker.CarriedCargoUnitCount)
                    cargoSpecies = ledger.GetTankerCargoSpecies(originalId);
                else
                {
                    TankerCargoSpecies? selectedCargoSpecies =
                        Level33WaveSelection.SelectTankerCargoSpecies(
                            NextRandomInclusive,
                            GetLevel33FlipperUnits(ledger),
                            GetLevel33FuseballUnits(ledger));
                    if (selectedCargoSpecies is null)
                        return null;
                    cargoSpecies = selectedCargoSpecies.Value;
                }
            }

            if (CurrentLevel.Configuration.UsesLevel32RomWavePolicy &&
                (tankers.Count >= Level32WaveSelection.MaximumTankers ||
                 !Level32WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel31RomWavePolicy &&
                (tankers.Count >= Level31WaveSelection.MaximumTankers ||
                 !Level31WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel30RomWavePolicy &&
                (tankers.Count >= Level30WaveSelection.MaximumTankers ||
                 !Level30WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel29RomWavePolicy &&
                (tankers.Count >= Level29WaveSelection.MaximumTankers ||
                 !Level29WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel28RomWavePolicy &&
                (tankers.Count >= Level28WaveSelection.MaximumTankers ||
                 !Level28WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel27RomWavePolicy &&
                (tankers.Count >= Level27WaveSelection.MaximumTankers ||
                 !Level27WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel26RomWavePolicy &&
                (tankers.Count >= Level26WaveSelection.MaximumTankers ||
                 !Level26WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel25RomWavePolicy &&
                (tankers.Count >= Level25WaveSelection.MaximumTankers ||
                 !Level25WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel24RomWavePolicy &&
                (tankers.Count >= Level24WaveSelection.MaximumTankers ||
                 !Level24WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel23RomWavePolicy &&
                (tankers.Count >= Level23WaveSelection.MaximumTankers ||
                 !Level23WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel22RomWavePolicy &&
                (tankers.Count >= Level22WaveSelection.MaximumTankers ||
                 !Level22WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel21RomWavePolicy &&
                (tankers.Count >= Level21WaveSelection.MaximumTankers ||
                 !Level21WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel20RomWavePolicy &&
                (tankers.Count >= Level20WaveSelection.MaximumTankers ||
                 !Level20WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel19RomWavePolicy &&
                (tankers.Count >= Level19WaveSelection.MaximumTankers ||
                 !Level19WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel18RomWavePolicy &&
                (tankers.Count >= Level18WaveSelection.MaximumTankers ||
                 !Level18WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker,
                     CountProductionActiveEnemyUnitsIncludingPulsars())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel17RomWavePolicy &&
                (tankers.Count >= Level17WaveSelection.MaximumTankers ||
                 !Level17WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker, CountProductionActiveEnemyUnits())))
                return null;
            if (CurrentLevel.Configuration.UsesLevel16RomWavePolicy &&
                (tankers.Count >= Level16WaveSelection.MaximumTankers ||
                 !Level16WaveSelection.CanAdmitOriginalType(
                     Level3OriginalType.Tanker, CountProductionActiveEnemyUnits())))
                return null;
            if ((CurrentLevel.Configuration.UsesLevel11RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel12RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel13RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel14RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel11ParameterDevelopmentBaseline) &&
                    CountProductionActiveEnemyUnits() + tankers.Count + 2 >
                        (CurrentLevel.Configuration.UsesLevel14RomWavePolicy
                            ? Level14WaveSelection.MaximumPhysicalEnemySlots
                            : CurrentLevel.Configuration.UsesLevel13RomWavePolicy
                                ? Level13WaveSelection.MaximumPhysicalEnemySlots
                                : CurrentLevel.Configuration.UsesLevel12RomWavePolicy
                                    ? Level12WaveSelection.MaximumPhysicalEnemySlots
                                    : Level11WaveSelection.MaximumPhysicalEnemySlots))
                return null;
            int maximumTankers = CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy
                ? CurrentLevel.Configuration.UsesLevel81Through96RomWavePolicy
                    ? Level81Through99WaveSelection.MaximumTankers
                    : CurrentLevel.Configuration.UsesLevel49Through64RomWavePolicy
                    ? Level49Through64WaveSelection.MaximumTankersForLevel(
                        CurrentLevel.Configuration.DisplayedLevel)
                    : CurrentLevel.Configuration.UsesLevel44Through48RomWavePolicy
                        ? Level44Through48WaveSelection.MaximumTankers(
                        CurrentLevel.Configuration.DisplayedLevel)
                    : Level39Through43WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy
                ? Level36Through38WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel35RomWavePolicy
                ? Level35WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel34RomWavePolicy
                ? Level34WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel33RomWavePolicy
                ? Level33WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel32RomWavePolicy
                ? Level32WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel31RomWavePolicy
                ? Level31WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel30RomWavePolicy
                ? Level30WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel29RomWavePolicy
                ? Level29WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel27RomWavePolicy
                ? CurrentLevel.Configuration.UsesLevel28RomWavePolicy
                    ? Level28WaveSelection.MaximumTankers
                    : Level27WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel26RomWavePolicy
                ? Level26WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel25RomWavePolicy
                ? Level25WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel24RomWavePolicy
                ? Level24WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel23RomWavePolicy
                ? Level23WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel22RomWavePolicy
                ? Level22WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel21RomWavePolicy
                ? Level21WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel19RomWavePolicy
                ? Level19WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel18RomWavePolicy
                ? Level18WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel20RomWavePolicy
                ? Level20WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel17RomWavePolicy
                ? Level17WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel16RomWavePolicy
                ? Level16WaveSelection.MaximumTankers
                : CurrentLevel.Configuration.UsesLevel7RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel8RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel9RomWavePolicy ||
                (CurrentLevel.Configuration.UsesLevel11RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel12RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel13RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel14RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel11ParameterDevelopmentBaseline)
                ? (CurrentLevel.Configuration.UsesLevel14RomWavePolicy
                    ? Level14WaveSelection.MaximumTankers
                    : CurrentLevel.Configuration.UsesLevel13RomWavePolicy
                        ? Level13WaveSelection.MaximumTankers
                        : CurrentLevel.Configuration.UsesLevel12RomWavePolicy
                            ? Level12WaveSelection.MaximumTankers
                            : 2)
                : 6;
            if (!HasLevel3MixedAdmissionDiagnostic && !HasLevel4AdmissionDiagnostic &&
                !HasLevel5AdmissionDiagnostic && !HasLevel6AdmissionDiagnostic &&
                !HasLevel7AdmissionDiagnostic &&
                tankers.Count >= maximumTankers)
                return null;

            bool unlimitedAmmunition = CurrentLevel.Configuration.UsesLevel16RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel17RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel18Through31RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel32RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel33RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel34RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel35RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy;
            int ammunition = unlimitedAmmunition ? 0 : NextRandomInclusive(1, 2);
            int timer = 16 + NextRandomInclusive(1, 64);
            Tanker tanker = new(egg.EdgeIndex, originalId,
                climbSpeed: CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy
                    ? Level36Through38WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel35RomWavePolicy
                    ? Level35WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel34RomWavePolicy
                    ? Level34WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel33RomWavePolicy
                    ? Level33WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel32RomWavePolicy
                    ? Level32WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel31RomWavePolicy
                    ? Level31WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel30RomWavePolicy
                    ? Level30WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel29RomWavePolicy
                    ? Level29WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel27RomWavePolicy
                    ? CurrentLevel.Configuration.UsesLevel28RomWavePolicy
                        ? Level28WaveSelection.MediumFlipperTankerSpeed
                        : Level27WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel26RomWavePolicy
                    ? Level26WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel25RomWavePolicy
                    ? Level25WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel24RomWavePolicy
                    ? Level24WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel23RomWavePolicy
                    ? Level23WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel22RomWavePolicy
                    ? Level22WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel21RomWavePolicy
                    ? Level21WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel20RomWavePolicy
                    ? Level20WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel19RomWavePolicy
                    ? Level19WaveSelection.MediumFlipperTankerSpeed
                    : CurrentLevel.Configuration.UsesLevel18RomWavePolicy
                        ? Level18WaveSelection.MediumFlipperTankerSpeed
                        : CurrentLevel.Configuration.UsesLevel17RomWavePolicy
                            ? Level17WaveSelection.MediumFlipperTankerSpeed
                            : Tanker.DevelopmentClimbSpeed,
                bulletAmmunition: ammunition, bulletTimer: timer,
                unlimitedBulletAmmunition: unlimitedAmmunition,
                cargoSpecies: cargoSpecies);
            if (ledger.GetOriginalState(originalId) == Level3OriginalState.Egg)
                ledger.CommitOriginalAsTanker(originalId, cargoSpecies);
            return tanker;
        }

        if (selectedType == Level3OriginalType.Pulsar)
        {
            if (!CanMaterializePulsar)
            {
                if (CurrentLevel.Configuration.PulsarBehavior is not null)
                    pendingPulsarAdmissions[originalId] = Level3OriginalType.Pulsar;
                return null;
            }

            int maximumPulsars = CurrentLevel.Configuration.MaximumPulsars ??
                (CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy
                ? Level39Through43WaveSelection.MaximumPulsars(CurrentLevel.Configuration.DisplayedLevel)
                : CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy
                ? Level36Through38WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel35RomWavePolicy
                ? Level35WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel34RomWavePolicy
                ? Level34WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel33RomWavePolicy
                ? Level33WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel32RomWavePolicy
                ? Level32WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel31RomWavePolicy
                ? Level31WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel30RomWavePolicy
                ? Level30WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel29RomWavePolicy
                ? Level29WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel27RomWavePolicy
                ? CurrentLevel.Configuration.UsesLevel28RomWavePolicy
                    ? Level28WaveSelection.MaximumPulsars
                    : Level27WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel26RomWavePolicy
                ? Level26WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel25RomWavePolicy
                ? Level25WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel24RomWavePolicy
                ? Level24WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel23RomWavePolicy
                ? Level23WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel22RomWavePolicy
                ? Level22WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel21RomWavePolicy
                ? Level21WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel20RomWavePolicy
                ? Level20WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel19RomWavePolicy
                ? Level19WaveSelection.MaximumPulsars
                : CurrentLevel.Configuration.UsesLevel18RomWavePolicy
                    ? Level18WaveSelection.MaximumPulsars
                    : Level17WaveSelection.MaximumPulsars);
            bool pulsarSlotAvailable = CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy
                ? Level39Through43WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy
                ? Level36Through38WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel35RomWavePolicy
                ? Level35WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel34RomWavePolicy
                ? Level34WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel33RomWavePolicy
                ? Level33WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel32RomWavePolicy
                ? Level32WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel31RomWavePolicy
                ? Level31WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel30RomWavePolicy
                ? Level30WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel29RomWavePolicy
                ? Level29WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel27RomWavePolicy
                ? CurrentLevel.Configuration.UsesLevel28RomWavePolicy
                    ? Level28WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                    : Level27WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel26RomWavePolicy
                ? Level26WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel25RomWavePolicy
                ? Level25WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel24RomWavePolicy
                ? Level24WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel23RomWavePolicy
                ? Level23WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel22RomWavePolicy
                ? Level22WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel21RomWavePolicy
                ? Level21WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel20RomWavePolicy
                ? Level20WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel19RomWavePolicy
                ? Level19WaveSelection.CanAdmitOriginalType(
                    Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                : CurrentLevel.Configuration.UsesLevel18RomWavePolicy
                    ? Level18WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Pulsar, CountProductionActiveEnemyUnitsIncludingPulsars())
                    : Level17WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Pulsar, CountProductionActiveEnemyUnits());
            int pendingOtherPulsars = pendingPulsarAdmissions.Count -
                (pendingPulsarAdmissions.ContainsKey(originalId) ? 1 : 0);
            if (pulsars.Count + pendingOtherPulsars >= maximumPulsars ||
                !pulsarSlotAvailable)
                return null;
            if (ledger.GetOriginalState(originalId) == Level3OriginalState.Egg)
                ledger.CommitOriginalAsPulsar(originalId);
            pendingPulsarAdmissions.Remove(originalId);
            return new Pulsar(
                egg.EdgeIndex, height: 0, originalSlotId: originalId,
                movementConfiguration: CurrentLevel.Configuration.PulsarMovement);
        }

        if (selectedType == Level3OriginalType.Fuseball)
        {
            if (CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy)
            {
                int selectedFuseballs = GetLevel39Through43FuseballUnits(ledger);
                if (ledger.GetOriginalType(originalId) == Level3OriginalType.Unselected)
                    selectedFuseballs++;
                if (selectedFuseballs >
                        Level39Through43WaveSelection.MaximumFuseballs(
                            CurrentLevel.Configuration.DisplayedLevel) ||
                    !Level39Through43WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Fuseball,
                        CountProductionActiveEnemyUnitsIncludingPulsars()))
                    return null;
            }
            if (CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy)
            {
                int selectedFuseballs = GetLevel36Through38FuseballUnits(ledger);
                if (ledger.GetOriginalType(originalId) == Level3OriginalType.Unselected)
                    selectedFuseballs++;
                if (selectedFuseballs > Level36Through38WaveSelection.MaximumFuseballs ||
                    !Level36Through38WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Fuseball,
                        CountProductionActiveEnemyUnitsIncludingPulsars()))
                    return null;
            }
            if (CurrentLevel.Configuration.UsesLevel35RomWavePolicy)
            {
                int selectedFuseballs = GetLevel35FuseballUnits(ledger);
                if (ledger.GetOriginalType(originalId) == Level3OriginalType.Unselected)
                    selectedFuseballs++;
                if (selectedFuseballs > Level35WaveSelection.MaximumFuseballs ||
                    !Level35WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Fuseball,
                        CountProductionActiveEnemyUnitsIncludingPulsars()))
                    return null;
            }
            if (CurrentLevel.Configuration.UsesLevel34RomWavePolicy)
            {
                int selectedFuseballs = GetLevel34FuseballUnits(ledger);
                if (ledger.GetOriginalType(originalId) == Level3OriginalType.Unselected)
                    selectedFuseballs++;
                if (selectedFuseballs > Level34WaveSelection.MaximumFuseballs ||
                    !Level34WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Fuseball,
                        CountProductionActiveEnemyUnitsIncludingPulsars()))
                    return null;
            }

            if (CurrentLevel.Configuration.UsesLevel33RomWavePolicy)
            {
                int selectedFuseballs = GetLevel33FuseballUnits(ledger);
                if (ledger.GetOriginalType(originalId) == Level3OriginalType.Unselected)
                    selectedFuseballs++;
                if (selectedFuseballs > Level33WaveSelection.MaximumFuseballs ||
                    !Level33WaveSelection.CanAdmitOriginalType(
                        Level3OriginalType.Fuseball,
                        CountProductionActiveEnemyUnitsIncludingPulsars()))
                    return null;
            }

            int maximumFuseballs = CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy
                ? Level39Through43WaveSelection.MaximumFuseballs(CurrentLevel.Configuration.DisplayedLevel)
                : CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy
                ? Level36Through38WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel35RomWavePolicy
                ? Level35WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel34RomWavePolicy
                ? Level34WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel33RomWavePolicy
                ? Level33WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel32RomWavePolicy
                ? Level32WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel31RomWavePolicy
                ? Level31WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel30RomWavePolicy
                ? Level30WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel29RomWavePolicy
                ? Level29WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel27RomWavePolicy
                ? CurrentLevel.Configuration.UsesLevel28RomWavePolicy
                    ? Level28WaveSelection.MaximumFuseballs
                    : Level27WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel26RomWavePolicy
                ? Level26WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel25RomWavePolicy
                ? Level25WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel24RomWavePolicy
                ? Level24WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel23RomWavePolicy
                ? Level23WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel22RomWavePolicy
                ? Level22WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel16RomWavePolicy
                ? Level16WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel14RomWavePolicy
                ? Level14WaveSelection.MaximumFuseballs
                : CurrentLevel.Configuration.UsesLevel13RomWavePolicy
                    ? Level13WaveSelection.MaximumFuseballs
                    : CurrentLevel.Configuration.UsesLevel12RomWavePolicy
                        ? Level12WaveSelection.MaximumFuseballs
                        : Level11WaveSelection.MaximumFuseballs;
            if (!CurrentLevel.Configuration.UsesLevel33RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel34RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel35RomWavePolicy &&
                !CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy &&
                fuseballs.Count >= maximumFuseballs)
                return null;
            if (ledger.GetOriginalState(originalId) == Level3OriginalState.Egg)
                ledger.CommitOriginalAsFuseball(originalId);
            return new Fuseball(
                egg.EdgeIndex,
                CurrentLevel.Configuration.FuseballMovementSpeed,
                originalSlotId: originalId);
        }

        if (selectedType != Level3OriginalType.Flipper)
            throw new InvalidOperationException($"Unsupported Level 3 original type {selectedType}.");

        Flipper flipper = new(egg.EdgeIndex, 0);
        flipper.SetOriginalSlotId(originalId);
        if (ledger.GetOriginalState(originalId) == Level3OriginalState.Egg)
            ledger.CommitOriginalAsFlipper(originalId);
        return flipper;
    }

    private bool TrySelectLevel3DiagnosticType(
        Egg egg,
        Level3WaveLedger ledger,
        out Level3OriginalType? selectedType)
    {
        Level3MixedAdmissionSnapshot snapshot = new(
            OrdinaryFlippers: flippers.Count(flipper => !flipper.IsTankerCargo),
            ReleasedCargoFlippers: flippers.Count(flipper => flipper.IsTankerCargo),
            PendingShotCargoFlippers: shotReleasedCargoPendingActivation.Count,
            ActiveTankers: tankers.Count,
            ActiveOtherEnemies: spikers.Count + fuseballs.Count + pulsars.Count,
            LatentTankerCargoFlippers: tankers.Sum(tanker => tanker.LatentCargoCount));

        if (egg.CargoUnitId >= 0)
        {
            // PROJECT DECISION: Released cargo bypasses species selection, but an ordinary
            // cargo reentry Egg still waits for a physical place.
            selectedType = Level3OriginalType.Flipper;
            return Level3MixedAdmissionPolicy.CanAdmitCargoReentry(snapshot);
        }

        Level3OriginalType retainedType = ledger.GetOriginalType(egg.OriginalSlotId);
        selectedType = Level3MixedAdmissionPolicy.SelectAdmissibleOriginalType(
            snapshot, retainedType);
        return selectedType is not null;
    }

    private bool TrySelectLevel4DiagnosticType(
        Egg egg,
        Level3WaveLedger ledger,
        out Level3OriginalType? selectedType)
    {
        Level4AdmissionSnapshot snapshot = new(
            OrdinaryFlippers: flippers.Count(flipper => !flipper.IsTankerCargo),
            ReleasedCargoFlippers: flippers.Count(flipper => flipper.IsTankerCargo),
            PendingShotCargoFlippers: shotReleasedCargoPendingActivation.Count,
            ActiveTankers: tankers.Count,
            ActiveSpikers: spikers.Count,
            ActiveOtherEnemies: fuseballs.Count + pulsars.Count);

        if (egg.CargoUnitId >= 0)
        {
            selectedType = Level3OriginalType.Flipper;
            return Level4AdmissionPolicy.CanAdmitCargoReentry(snapshot);
        }

        Level3OriginalType retainedType = ledger.GetOriginalType(egg.OriginalSlotId);
        if (retainedType != Level3OriginalType.Unselected)
        {
            selectedType = retainedType;
            return Level4AdmissionPolicy.CanAdmitRetainedOriginal(snapshot, retainedType);
        }

        selectedType = Level4AdmissionPolicy.SelectOrdinaryType(
            snapshot, NextRandomInclusive);
        return selectedType is not null;
    }

    private bool TrySelectLevel5DiagnosticType(
        Egg egg,
        Level3WaveLedger ledger,
        out Level3OriginalType? selectedType)
    {
        Level5AdmissionSnapshot snapshot = new(
            OrdinaryFlippers: flippers.Count(flipper => !flipper.IsTankerCargo),
            ReleasedCargoFlippers: flippers.Count(flipper => flipper.IsTankerCargo),
            PendingShotCargoFlippers: shotReleasedCargoPendingActivation.Count,
            OrdinaryTankers: tankers.Count(tanker =>
                !ledger.IsConvertedSpikerTanker(tanker.OriginalSlotId)),
            ConvertedTankers: tankers.Count(tanker =>
                ledger.IsConvertedSpikerTanker(tanker.OriginalSlotId)),
            ActiveSpikers: spikers.Count,
            ActiveOtherEnemies: fuseballs.Count + pulsars.Count,
            LatentTankerCargoFlippers: tankers.Sum(tanker => tanker.LatentCargoCount),
            ShortestSpikeHeight: CurrentLevel.Spikes.Count == 0
                ? null
                : CurrentLevel.Spikes.Min(spike => spike.Height));

        if (egg.CargoUnitId >= 0)
            throw new InvalidOperationException(
                "Canonical Level 5 reconstruction cannot hatch a cargo Flipper Egg.");

        Level3OriginalType retainedType = ledger.GetOriginalType(egg.OriginalSlotId);
        if (retainedType != Level3OriginalType.Unselected)
        {
            selectedType = retainedType;
            return Level5AdmissionPolicy.CanAdmitRetainedOriginal(
                snapshot,
                retainedType,
                ledger.IsConvertedSpikerTanker(egg.OriginalSlotId));
        }

        selectedType = Level5AdmissionPolicy.SelectOrdinaryType(snapshot);
        return selectedType is not null;
    }

    private bool TrySelectLevel6DiagnosticType(
        Egg egg,
        Level3WaveLedger ledger,
        out Level3OriginalType? selectedType)
    {
        if (egg.CargoUnitId >= 0)
            throw new InvalidOperationException(
                "Canonical Level 6 generic reconstruction cannot hatch a cargo Flipper Egg.");

        int originalId = egg.OriginalSlotId;
        if (ledger.GetOriginalType(originalId) != Level3OriginalType.Unselected)
            throw new InvalidOperationException(
                $"Level 6 generic obligation {originalId} retained a species commitment.");

        Level6AdmissionSnapshot snapshot = new(
            OrdinaryFlippers: flippers.Count(flipper => !flipper.IsTankerCargo),
            ReleasedCargoFlippers: flippers.Count(flipper => flipper.IsTankerCargo),
            PendingShotCargoFlippers: shotReleasedCargoPendingActivation.Count,
            OrdinaryTankers: tankers.Count(tanker =>
                !ledger.IsConvertedSpikerTanker(tanker.OriginalSlotId)),
            ConvertedTankers: tankers.Count(tanker =>
                ledger.IsConvertedSpikerTanker(tanker.OriginalSlotId)),
            ActiveSpikers: spikers.Count,
            ActiveOtherEnemies: fuseballs.Count + pulsars.Count,
            LatentTankerCargoFlippers: tankers.Sum(tanker => tanker.LatentCargoCount),
            PendingSegmentSpikeRomComparisonValue:
                Level6AdmissionPolicy.GetPendingSegmentSpikeRomComparisonValue(
                    CurrentLevel, egg.EdgeIndex));

        selectedType = Level6AdmissionPolicy.SelectOrdinaryType(snapshot);
        return selectedType is not null;
    }

    private bool TrySelectLevel7DiagnosticType(
        Egg egg,
        Level3WaveLedger ledger,
        out Level3OriginalType? selectedType)
    {
        Level7AdmissionSnapshot snapshot = GetLevel7AdmissionSnapshot(
            ledger,
            egg.CargoUnitId >= 0 ? null : egg.EdgeIndex);

        if (egg.CargoUnitId >= 0)
        {
            selectedType = Level3OriginalType.Flipper;
            return Level7WaveSelection.GetOpenPhysicalSlots(snapshot) > 0;
        }

        Level3OriginalType retainedType = ledger.GetOriginalType(egg.OriginalSlotId);
        if (retainedType != Level3OriginalType.Unselected)
        {
            selectedType = retainedType;
            return Level7WaveSelection.CanAdmitRetainedOriginal(
                snapshot, retainedType,
                ledger.IsConvertedSpikerTanker(egg.OriginalSlotId));
        }

        selectedType = Level7WaveSelection.SelectOrdinaryType(
            snapshot, NextRandomInclusive);
        return selectedType is not null;
    }

    private Level7AdmissionSnapshot GetLevel7AdmissionSnapshot(
        Level3WaveLedger ledger,
        int? pendingLane = null) =>
        new(
            OrdinaryFlippers: flippers.Count(flipper => !flipper.IsTankerCargo),
            ReleasedCargoFlippers: flippers.Count(flipper => flipper.IsTankerCargo),
            PendingShotCargoFlippers: shotReleasedCargoPendingActivation.Count,
            OrdinaryTankers: tankers.Count(tanker =>
                !ledger.IsConvertedSpikerTanker(tanker.OriginalSlotId)),
            ConvertedTankers: tankers.Count(tanker =>
                ledger.IsConvertedSpikerTanker(tanker.OriginalSlotId)),
            ActiveSpikers: spikers.Count,
            ActiveOtherEnemies: fuseballs.Count + pulsars.Count,
            LatentTankerCargoFlippers: tankers.Sum(tanker => tanker.LatentCargoCount),
            PendingSegmentSpikeRomComparisonValue: pendingLane is int lane
                ? Level7WaveSelection.GetPendingSegmentSpikeRomComparisonValue(
                    CurrentLevel, lane)
                : null);

    private Level3OriginalType SelectLevel3OriginalType()
        => Level3WaveSelection.SelectOriginalType(
            NextRandomInclusive,
            tankers.Count,
            CountProductionActiveEnemyUnits(),
            Eggs.Count);

    private Level3OriginalType SelectLevel4OriginalType()
        => Level3WaveSelection.SelectLevel4OriginalType(
            NextRandomInclusive,
            tankers.Count,
            spikers.Count,
            flippers.Count + tankers.Count + spikers.Count +
                shotReleasedCargoPendingActivation.Count,
            Eggs.Count,
            CurrentLevel.Configuration.AllowsOrdinaryFlipperSelection);

    private int CountProductionActiveEnemyUnits() =>
        flippers.Count + tankers.Count + spikers.Count + fuseballs.Count +
        shotReleasedCargoPendingActivation.Count +
        shotReleasedFuseballCargoPendingActivation.Count +
        shotReleasedPulsarCargoPendingActivation.Count;

    private int CountProductionActiveEnemyUnitsIncludingPulsars() =>
        CountProductionActiveEnemyUnits() + pulsars.Count;

    // The ROM reserves two latent Flipper slots for every active Tanker.
    private int CountActiveAndLatentFlipperTypeUnits() =>
        flippers.Count +
        shotReleasedCargoPendingActivation.Count +
        tankers.Sum(tanker => tanker.LatentCargoCount);

    private static int GetLevel33FlipperUnits(Level3WaveLedger ledger) =>
        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Flipper) +
        ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Flipper);

    private static int GetLevel33FuseballUnits(Level3WaveLedger ledger) =>
        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Fuseball) +
        ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Fuseball);

    private static int GetLevel34FlipperUnits(Level3WaveLedger ledger) =>
        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Flipper) +
        ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Flipper);

    private static int GetLevel34FuseballUnits(Level3WaveLedger ledger) =>
        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Fuseball) +
        ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Fuseball);
    private static int GetLevel35FlipperUnits(Level3WaveLedger ledger) =>
        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Flipper) +
        ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Flipper);
    private static int GetLevel35FuseballUnits(Level3WaveLedger ledger) =>
        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Fuseball) +
        ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Fuseball);
    private static int GetLevel36Through38FlipperUnits(Level3WaveLedger ledger) =>
        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Flipper) +
        ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Flipper);
    private static int GetLevel36Through38PulsarUnits(Level3WaveLedger ledger) =>
        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Pulsar) +
        ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Pulsar);
    private static int GetLevel36Through38FuseballUnits(Level3WaveLedger ledger) =>
        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Fuseball) +
        ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Fuseball);
    private static int GetLevel39Through43FlipperUnits(Level3WaveLedger ledger) =>
        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Flipper) +
        ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Flipper);
    private static int GetLevel39Through43PulsarUnits(Level3WaveLedger ledger) =>
        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Pulsar) +
        ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Pulsar);
    private static int GetLevel39Through43FuseballUnits(Level3WaveLedger ledger) =>
        ledger.CountUnresolvedOriginalsOfType(Level3OriginalType.Fuseball) +
        ledger.CountUnresolvedCargoSpecies(TankerCargoSpecies.Fuseball);

    private Enemy CreateTankerWaveEnemy(Egg egg)
    {
        if (egg.CargoUnitId >= 0)
        {
            // Released cargo returns as separate fresh Flipper entrants, not as a new Tanker.
            return Flipper.CreateFreshTankerCargo(
                egg.EdgeIndex, egg.CargoUnitId,
                useLevel5SpikeSensitiveProgram:
                    CurrentLevel.Configuration.BelowRimFlipperProgram ==
                    BelowRimFlipperProgram.Level5SpikeSensitive);
        }

        if (egg.OriginalSlotId == CurrentLevel.TankerSlotId && unresolvedOriginalSlots.Contains(egg.OriginalSlotId))
        {
            // In the isolated Tanker scenario, the enemy-bullet flag explicitly arms Tankers;
            // their Flipper cargo remains outside the production firing phase.
            // Incitti Tanker.Create: hasbullets = Rand(1,2), bullettime = 16 + Rand(64); the random
            // offset staggers the first shot instead of firing on a fixed early tick. Every hatch
            // draws fresh values, including the fresh Egg after a life loss, so firing state is
            // deliberately recreated rather than preserved across lives.
            return enemyBulletsTest
                ? new Tanker(egg.EdgeIndex, egg.OriginalSlotId,
                    climbSpeed: CurrentLevel.Configuration.TankerMovementSpeed,
                    bulletAmmunition: NextRandomInclusive(1, 2),
                    bulletTimer: 16 + NextRandomInclusive(1, 64))
                : new Tanker(egg.EdgeIndex, egg.OriginalSlotId,
                    climbSpeed: CurrentLevel.Configuration.TankerMovementSpeed);
        }

        Enemy enemy = CreateHatchedEnemy(egg.EdgeIndex);
        if (enemy is Flipper flipper)
            flipper.SetOriginalSlotId(egg.OriginalSlotId);
        return enemy;
    }

    private Enemy CreateHatchedEnemy(int lane)
    {
        // Development-only composition: all ten ordinary units hatch directly as Fuseballs.
        // Keep the existing Egg release cadence and ledger, without implying arcade progression.
        if (FuseballTest)
            return new Fuseball(
                lane,
                CurrentLevel.Configuration.FuseballMovementSpeed);

        // All ordinary wave units hatch directly as Pulsars only in this isolated test mode.
        if (PulsarTest)
            return new Pulsar(
                lane,
                height: 0,
                movementConfiguration: CurrentLevel.Configuration.PulsarMovement);

        if (CurrentLevel.SpikerDevelopmentWave && spikers.Count <= 3 &&
            flippers.Count + spikers.Count + Eggs.Count >= 4 && random.Next(-6, 2) <= 0)
        {
            // Fixed development speed avoids guessing BlitzMax's fractional Rand coercion.
            return new Spiker(lane, 3);
        }
        return CurrentLevel.Configuration.NormalEnemyComposition switch
        {
            LevelEnemyComposition.FlippersOnly => new Flipper(lane, 0),
            _ => throw new InvalidOperationException("The configured normal enemy composition is unsupported.")
        };
    }

    private bool CheckShotAgainstDevelopmentTargets(Shot shot)
    {
        // Incitti tests insertion order, not nearest depth. Level 1 keeps its old path.
        // A hit consumes the shot (return true), so a shot that destroys a Tanker can never also
        // hit the cargo created by that same release.
        foreach (object target in developmentCollisionOrder)
        {
            switch (target)
            {
                case Fuseball fuseball when fuseball.IsHitBy(shot):
                    fuseballs.Remove(fuseball);
                    developmentCollisionOrder.Remove(fuseball);
                    if (CurrentLevel.UsesProductionLedger)
                    {
                        if (fuseball.IsTankerCargo)
                            CurrentLevel.Level3Ledger!.MarkCargoDestroyed(fuseball.CargoUnitId);
                        else
                            CurrentLevel.Level3Ledger!.MarkOriginalDestroyed(fuseball.OriginalSlotId);
                    }
                    else
                        CurrentLevel.RecordEnemyDestroyed();
                    // Incitti rewards deeper kills: 250 at the rim, 1250 only at height zero.
                    Score.Add(fuseball.KillScore);
                    fuseballScorePopups.Add(new FuseballScorePopup(
                        fuseball.EdgeIndex, fuseball.Height, fuseball.KillScore));
                    audioEvents.Play(AudioEvent.EnemyDestroyed);
                    return true;
                case Pulsar pulsar when pulsar.IsHitBy(shot):
                    enemyDestructionEffects.Add(pulsar.EdgeIndex, pulsar.Height);
                    pulsars.Remove(pulsar);
                    developmentCollisionOrder.Remove(pulsar);
                    if (CurrentLevel.UsesProductionLedger)
                    {
                        if (pulsar.IsTankerCargo)
                            CurrentLevel.Level3Ledger!.MarkCargoDestroyed(pulsar.CargoUnitId);
                        else
                            CurrentLevel.Level3Ledger!.MarkOriginalDestroyed(pulsar.OriginalSlotId);
                    }
                    else
                        CurrentLevel.RecordEnemyDestroyed();
                    Score.Add(200);
                    audioEvents.Play(AudioEvent.EnemyDestroyed);
                    return true;
                case Spike spike when spike.IsHitBy(shot):
                    HitSpike(spike);
                    return true;
                case Spiker spiker when spiker.IsHitBy(shot):
                    enemyDestructionEffects.Add(spiker.EdgeIndex, spiker.Height);
                    RecordEnemyLifetimeEnded(
                        spiker, EnemyLifetimeTerminationReason.DestroyedByPlayerShot);
                    spikers.Remove(spiker);
                    developmentCollisionOrder.Remove(spiker);
                    if (CurrentLevel.UsesProductionLedger)
                        CurrentLevel.Level3Ledger!.MarkOriginalDestroyed(spiker.OriginalSlotId);
                    else
                        CurrentLevel.RecordEnemyDestroyed();
                    Score.Add(50);
                    audioEvents.Play(AudioEvent.EnemyDestroyed);
                    return true;
                case EnemyBullet enemyBullet when enemyBullet.IsHitBy(shot):
                    RecordPlayerShotProjectileInterception(shot, enemyBullet);
                    enemyDestructionEffects.Add(enemyBullet.EdgeIndex, enemyBullet.Height);
                    enemyBullets.Remove(enemyBullet);
                    developmentCollisionOrder.Remove(enemyBullet);
                    Score.Add(25);
                    return true;
                case Tanker tanker when tanker.IsHitBy(shot):
                    enemyDestructionEffects.Add(tanker.EdgeIndex, tanker.Height);
                    RecordEnemyLifetimeEnded(
                        tanker, EnemyLifetimeTerminationReason.DestroyedByPlayerShot);
                    tankers.Remove(tanker);
                    developmentCollisionOrder.Remove(tanker);
                    if (!CurrentLevel.UsesProductionLedger)
                    {
                        ResolveOriginalSlotDestroyed(tanker.OriginalSlotId);
                        Score.Add(200);
                    }
                    ReleaseTankerCargo(tanker, TankerReleaseKind.PlayerShotDestruction);
                    audioEvents.Play(AudioEvent.EnemyDestroyed);
                    return true;
                case Flipper flipper when flipper.IsHitBy(shot):
                    enemyDestructionEffects.Add(flipper.EdgeIndex, flipper.Height);
                    RecordEnemyLifetimeEnded(
                        flipper, EnemyLifetimeTerminationReason.DestroyedByPlayerShot);
                    flippers.Remove(flipper);
                    developmentCollisionOrder.Remove(flipper);
                    if (CurrentLevel.UsesProductionLedger && flipper.IsTankerCargo)
                    {
                        CurrentLevel.Level3Ledger!.MarkCargoDestroyed(flipper.CargoUnitId);
                        level7DeepCargoDirections.Remove(flipper.CargoUnitId);
                    }
                    else if (CurrentLevel.UsesProductionLedger)
                        CurrentLevel.Level3Ledger!.MarkOriginalDestroyed(flipper.OriginalSlotId);
                    else if (tankerTest)
                    {
                        if (flipper.IsTankerCargo)
                            ResolveCargoUnit(flipper.CargoUnitId);
                        else
                            ResolveOriginalSlotDestroyed(flipper.OriginalSlotId);
                    }
                    else
                    {
                        CurrentLevel.RecordEnemyDestroyed();
                    }
                    Score.Add(150);
                    audioEvents.Play(AudioEvent.EnemyDestroyed);
                    return true;
            }
        }
        return false;
    }

    private void UpdateSpikers()
    {
        // Most configurations return a retreating Spiker to reserve; canonical Level 7 keeps it
        // live until generic pending supply is exhausted.
        for (int index = 0; index < spikers.Count; index++)
        {
            Spiker spiker = spikers[index];
            if (spiker.AdvanceZapTimer())
            {
                RecordEnemyLifetimeEnded(
                    spiker, EnemyLifetimeTerminationReason.DestroyedBySuperZapper);
                spikers.RemoveAt(index--);
                developmentCollisionOrder.Remove(spiker);
                if (CurrentLevel.UsesProductionLedger)
                    CurrentLevel.Level3Ledger!.MarkOriginalDestroyed(spiker.OriginalSlotId);
                else
                    CurrentLevel.RecordEnemyDestroyed();
                Score.Add(50);
                audioEvents.Play(AudioEvent.ZapResolution);
                continue;
            }

            bool levelSpecificShotCapacityAvailable =
                (!CurrentLevel.Configuration.UsesLevel14RomWavePolicy &&
                 !CurrentLevel.Configuration.UsesLevel16RomWavePolicy &&
                 !CurrentLevel.Configuration.UsesLevel32RomWavePolicy &&
                 !CurrentLevel.Configuration.UsesLevel17RomWavePolicy &&
                 !CurrentLevel.Configuration.UsesLevel20RomWavePolicy &&
                 !CurrentLevel.Configuration.UsesLevel21RomWavePolicy &&
                 !CurrentLevel.Configuration.UsesLevel22RomWavePolicy &&
                 !CurrentLevel.Configuration.UsesLevel23RomWavePolicy &&
                 !CurrentLevel.Configuration.UsesLevel24RomWavePolicy &&
                 !CurrentLevel.Configuration.UsesLevel25RomWavePolicy &&
                 !CurrentLevel.Configuration.UsesLevel26RomWavePolicy &&
                 !CurrentLevel.Configuration.UsesLevel27RomWavePolicy) ||
                enemyBullets.Count < CurrentLevel.Configuration.MaximumActiveEnemyShots;
            SpikerState stateBeforeUpdate = spiker.State;
            EnemyBullet? bullet = spiker.Update(CurrentLevel,
                () => random.NextDouble() * 120 > 88,
                enemyBulletsTest ||
                CurrentLevel.Configuration.NormalEnemyComposition ==
                    LevelEnemyComposition.FlippersTankersAndSpikers
                    ? levelSpecificShotCapacityAvailable ? NextRandomInclusive : null
                    : null,
                allowGrowthRetreatShot:
                    !CurrentLevel.UsesProductionLedger &&
                    !CurrentLevel.Configuration.UsesLevel7SpikerFiringPolicy &&
                    !CurrentLevel.Configuration.UsesLevel9SpikerFiringPolicy &&
                    !CurrentLevel.Configuration.UsesLevel16RomWavePolicy,
                allowInterimGrowthRetreat:
                    !CurrentLevel.Configuration.SuppressInterimSpikerGrowthRetreat,
                enemyBulletMovementSpeed:
                    CurrentLevel.Configuration.EnemyBulletMovementSpeed);
            if (bullet is not null)
            {
                // Enemy bullets were already advanced this tick, so this one first moves next
                // tick. It remains independent of the Spiker's retreat/removal lifecycle.
                enemyBullets.Add(bullet);
                developmentCollisionOrder.Add(bullet);
                RecordEnemyFired(spiker, bullet);
                audioEvents.Play(AudioEvent.EnemyBullet);
            }

            if (stateBeforeUpdate != SpikerState.ReturnedToReserve &&
                spiker.State == SpikerState.ReturnedToReserve)
                RecordEnemyLifetimeEnded(
                    spiker, EnemyLifetimeTerminationReason.ReturnedToReserve);

            if (spiker.State != SpikerState.ReturnedToReserve)
                continue;

            int pendingGenericOriginals = HasLevel7AdmissionDiagnostic ||
                CurrentLevel.Configuration.UsesLevel9RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel11DerivedGenericPendingSupplyPolicy ||
                CurrentLevel.Configuration.UsesLevel12RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel13RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel14RomWavePolicy
                || CurrentLevel.Configuration.UsesLevel16RomWavePolicy
                || CurrentLevel.Configuration.UsesLevel20RomWavePolicy
                || CurrentLevel.Configuration.UsesLevel21RomWavePolicy
                || CurrentLevel.Configuration.UsesLevel22RomWavePolicy
                || CurrentLevel.Configuration.UsesLevel23RomWavePolicy
                || CurrentLevel.Configuration.UsesLevel24RomWavePolicy
                || CurrentLevel.Configuration.UsesLevel25RomWavePolicy
                || CurrentLevel.Configuration.UsesLevel26RomWavePolicy
                || CurrentLevel.Configuration.UsesLevel27RomWavePolicy
                || CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy
                ? CurrentLevel.Level3Ledger!.PendingGenericOriginalCount
                : 0;
            if (HasLevel7AdmissionDiagnostic &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel9RomWavePolicy &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel11DerivedGenericPendingSupplyPolicy &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel12RomWavePolicy &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel13RomWavePolicy &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if ((CurrentLevel.Configuration.UsesLevel14RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel16RomWavePolicy) &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel20RomWavePolicy &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel21RomWavePolicy &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel22RomWavePolicy &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel23RomWavePolicy &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel24RomWavePolicy &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel25RomWavePolicy &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel26RomWavePolicy &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel27RomWavePolicy &&
                pendingGenericOriginals > 0)
            {
                spiker.RestartForPendingSupplyAtRandomLane(
                    CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                continue;
            }
            if (CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy &&
                pendingGenericOriginals > 0)
            {
                if (CurrentLevel.Configuration.CycleSpikerThroughUnselectedLanes)
                    spiker.RestartForPendingSupplyAtNextUnselectedLane(
                        CurrentLevel.PlayableLaneCount, NextRandomInclusive);
                else
                    spiker.RestartForPendingSupply();
                continue;
            }
            spikers.RemoveAt(index--);
            developmentCollisionOrder.Remove(spiker);
            Level3WaveLedger ledger = CurrentLevel.Level3Ledger!;
            bool terminalLevel4Conversion = HasLevel4AdmissionDiagnostic &&
                ledger.PendingGenericOriginalCount == 0;
            bool terminalLevel5Conversion = HasLevel5AdmissionDiagnostic &&
                Level5AdmissionPolicy.ShouldConvertTerminalSpiker(
                    CurrentLevel.Configuration,
                    ledger.PendingGenericOriginalCount);
            bool terminalLevel6Conversion = HasLevel6AdmissionDiagnostic &&
                Level6AdmissionPolicy.ShouldConvertTerminalSpiker(
                    CurrentLevel.Configuration,
                    ledger.PendingGenericOriginalCount);
            bool level7Conversion = Level7WaveSelection.ShouldConvertTerminalSpiker(
                CurrentLevel.Configuration,
                pendingGenericOriginals);
            bool level11Conversion =
                (CurrentLevel.Configuration.UsesLevel11DerivedGenericPendingSupplyPolicy ||
                 CurrentLevel.Configuration.UsesLevel12RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel13RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel14RomWavePolicy) &&
                pendingGenericOriginals == 0;
            bool level16Conversion =
                CurrentLevel.Configuration.UsesLevel16RomWavePolicy &&
                Level16WaveSelection.ShouldConvertTerminalSpiker(pendingGenericOriginals);
            bool level20Conversion =
                CurrentLevel.Configuration.UsesLevel20RomWavePolicy &&
                pendingGenericOriginals == 0;
            bool level21Conversion =
                CurrentLevel.Configuration.UsesLevel21RomWavePolicy &&
                pendingGenericOriginals == 0;
            bool level22Conversion =
                CurrentLevel.Configuration.UsesLevel22RomWavePolicy &&
                pendingGenericOriginals == 0;
            bool level23Conversion =
                CurrentLevel.Configuration.UsesLevel23RomWavePolicy &&
                pendingGenericOriginals == 0;
            bool level24Conversion =
                CurrentLevel.Configuration.UsesLevel24RomWavePolicy &&
                pendingGenericOriginals == 0;
            bool level25Conversion =
                CurrentLevel.Configuration.UsesLevel25RomWavePolicy &&
                pendingGenericOriginals == 0;
            bool level26Conversion =
                CurrentLevel.Configuration.UsesLevel26RomWavePolicy &&
                pendingGenericOriginals == 0;
            bool level27Conversion =
                CurrentLevel.Configuration.UsesLevel27RomWavePolicy &&
                pendingGenericOriginals == 0;
            bool genericRomConversion = level7Conversion ||
                (CurrentLevel.Configuration.UsesLevel8RomWavePolicy &&
                 CurrentLevel.PendingGenericEnemyUnits == 0) ||
                Level9WaveSelection.ShouldConvertTerminalSpiker(
                    CurrentLevel.Configuration,
                    CurrentLevel.PendingGenericEnemyUnits,
                    tankers.Count,
                    CountActiveAndLatentFlipperTypeUnits());
            if (terminalLevel4Conversion || terminalLevel5Conversion ||
                terminalLevel6Conversion || level11Conversion || level16Conversion ||
                level20Conversion || level21Conversion || level22Conversion ||
                level23Conversion || level24Conversion || level25Conversion ||
                level26Conversion || level27Conversion || genericRomConversion)
            {
                // ROM conversion follows generic pending supply; this C# height-zero retreat
                // boundary is an approximation, not literal ROM coordinate or timing fidelity.
                ledger.ConvertActiveSpikerToTanker(spiker.OriginalSlotId);
                bool unlimitedAmmunition =
                    CurrentLevel.Configuration.UsesLevel16RomWavePolicy ||
                    CurrentLevel.Configuration.UsesLevel32RomWavePolicy ||
                    CurrentLevel.Configuration.UsesLevel18Through27RomWavePolicy;
                Tanker converted = new(spiker.EdgeIndex, spiker.OriginalSlotId,
                    climbSpeed: CurrentLevel.Configuration.UsesLevel65Through80RomWavePolicy
                        ? CurrentLevel.Configuration.TankerMovementSpeed
                        : CurrentLevel.Configuration.UsesLevel32RomWavePolicy
                        ? Level32WaveSelection.MediumFlipperTankerSpeed
                        : CurrentLevel.Configuration.UsesLevel27RomWavePolicy
                        ? Level27WaveSelection.MediumFlipperTankerSpeed
                        : CurrentLevel.Configuration.UsesLevel26RomWavePolicy
                        ? Level26WaveSelection.MediumFlipperTankerSpeed
                        : CurrentLevel.Configuration.UsesLevel25RomWavePolicy
                        ? Level25WaveSelection.MediumFlipperTankerSpeed
                        : CurrentLevel.Configuration.UsesLevel24RomWavePolicy
                        ? Level24WaveSelection.MediumFlipperTankerSpeed
                        : CurrentLevel.Configuration.UsesLevel23RomWavePolicy
                        ? Level23WaveSelection.MediumFlipperTankerSpeed
                        : CurrentLevel.Configuration.UsesLevel22RomWavePolicy
                        ? Level22WaveSelection.MediumFlipperTankerSpeed
                        : CurrentLevel.Configuration.UsesLevel21RomWavePolicy
                        ? Level21WaveSelection.MediumFlipperTankerSpeed
                        : CurrentLevel.Configuration.UsesLevel20RomWavePolicy
                        ? Level20WaveSelection.MediumFlipperTankerSpeed
                        : Tanker.DevelopmentClimbSpeed,
                    bulletAmmunition: unlimitedAmmunition ? 0 : NextRandomInclusive(1, 2),
                    bulletTimer: 16 + NextRandomInclusive(1, 64),
                    unlimitedBulletAmmunition: unlimitedAmmunition);
                tankers.Add(converted);
                developmentCollisionOrder.Add(converted);
            }
            else
                CurrentLevel.ReturnOriginalToReserve(spiker.OriginalSlotId);
        }
    }

    private void UpdateFuseballs()
    {
        for (int index = 0; index < fuseballs.Count; index++)
        {
            Fuseball fuseball = fuseballs[index];
            if (fuseball.AdvanceZapTimer())
            {
                fuseballs.RemoveAt(index--);
                developmentCollisionOrder.Remove(fuseball);
                if (CurrentLevel.UsesProductionLedger)
                {
                    if (fuseball.IsTankerCargo)
                        CurrentLevel.Level3Ledger!.MarkCargoDestroyed(fuseball.CargoUnitId);
                    else
                        CurrentLevel.Level3Ledger!.MarkOriginalDestroyed(fuseball.OriginalSlotId);
                }
                else
                    CurrentLevel.RecordEnemyDestroyed();
                int points = fuseball.KillScore;
                Score.Add(points);
                fuseballScorePopups.Add(new FuseballScorePopup(
                    fuseball.EdgeIndex, fuseball.Height, points));
                audioEvents.Play(AudioEvent.ZapResolution);
                continue;
            }

            int? pendingGenericSupply =
                (CurrentLevel.Configuration.UsesLevel11DerivedGenericPendingSupplyPolicy ||
                 CurrentLevel.Configuration.UsesLevel12RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel13RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel14RomWavePolicy ||
                 CurrentLevel.Configuration.UsesLevel16RomWavePolicy)
                    ? CurrentLevel.Level3Ledger!.PendingGenericOriginalCount
                    : null;
            fuseball.Update(CurrentLevel, Player.EdgeIndex, NextRandomInclusive, HurryUp,
                pendingGenericSupply);
        }
    }

    private void AdvancePulseClock()
    {
        if (CurrentLevel.Configuration.PulsarBehavior is not null)
        {
            AdvanceConfiguredPulsarPulseClock();
            return;
        }

        if (pulsarCycleUpdatesOverride is not null ||
            pulsarHazardUpdatesOverride is not null)
        {
            AdvanceConfiguredPulsarPulseClock();
            return;
        }

        if (productionPulsarTimingOscillator is not null)
        {
            AdvanceProductionPulsarTimingOscillator();
            return;
        }

        pulsePhase += CurrentLevel.Configuration.PulseAccumulatorStep;
        if (pulsePhase > 180)
            pulsePhase = 0;

        bool wasPulsing = Pulsing;
        bool pulseStarted = !wasPulsing &&
            pulsePhase > 70 && pulsePhase < 110;
        if (pulseStarted)
            productionPulseUpdatesRemaining = DebugController.PulsarPulseBaselineUpdates;
        else if (productionPulseUpdatesRemaining > 0)
            productionPulseUpdatesRemaining--;
        Pulsing = productionPulseUpdatesRemaining > 0;

        if (pulseStarted && pulsars.Count > 0)
            EndPulsarAudioProgramForDestructivePhase();
        else if (wasPulsing && !Pulsing && pulsars.Count > 0)
            StartPulsarAudioProgramForSafePhase();
        // Resetting after 180 makes the cycle 181 calls long; changing this to >=180 shortens it.
        float amplitude = MathF.Abs((pulsePhase % 90) - 45) / 4f;
        pulseZh = amplitude < 2 ? 0 : MathF.Min(amplitude, 12);
    }

    private void AdvanceProductionPulsarTimingOscillator()
    {
        PulsarTimingOscillator oscillator = productionPulsarTimingOscillator
            ?? throw new InvalidOperationException(
                "The production Pulsar oscillator has not been initialized.");
        bool wasDestructive = oscillator.IsDestructive;
        oscillator.AdvanceSimulationUpdate();
        pulsePhase = oscillator.PulseValue;
        Pulsing = oscillator.IsDestructive;
        if (!wasDestructive && Pulsing && pulsars.Count > 0)
            EndPulsarAudioProgramForDestructivePhase();
        else if (wasDestructive && !Pulsing && pulsars.Count > 0)
            StartPulsarAudioProgramForSafePhase();
        pulseZh = Pulsing ? 12f : 0f;
    }

    private void AdvanceConfiguredPulsarPulseClock()
    {
        if (pulsars.Count == 0)
        {
            pulsePhase = 0;
            pulsarCycleInitialized = false;
            Pulsing = false;
            pulseZh = 0;
            pulsarSafeCycleStartsNow = true;
            return;
        }

        if (!pulsarCycleInitialized)
        {
            pulsePhase = 0;
            pulsarCycleInitialized = true;
            Pulsing = false;
            pulseZh = 0;
            return;
        }

        bool wasPulsing = Pulsing;
        pulsePhase++;
        if (pulsePhase >= PulsarCycleUpdates)
            pulsePhase = 0;

        bool hazardActive = pulsePhase >= PulsarSafeUpdates;
        Pulsing = hazardActive;
        if (wasPulsing && !hazardActive)
        {
            pulsarSafeCycleStartsNow = true;
            if (pulsars.Count > 0)
                StartPulsarAudioProgramForSafePhase();
        }
        if (!wasPulsing && hazardActive)
            EndPulsarAudioProgramForDestructivePhase();

        pulseZh = ResolveConfiguredPulsarDeformation(pulsePhase);
    }

    private void StartPulsarAudioProgramForSafePhase()
    {
        if (pulsarAudioActive || pulsars.Count == 0)
            return;
        pulsarAudioActive = true;
        audioEvents.Play(AudioEvent.PulsarPulse);
    }

    private void EndPulsarAudioProgramForDestructivePhase()
    {
        pulsarAudioActive = false;
        if (pulsars.Count > 0)
            audioEvents.Play(AudioEvent.PulsarPulseStop);
    }

    private void CancelPulsarAudioIfNoPulsars()
    {
        if (pulsars.Count == 0)
            CancelPulsarAudio();
    }

    private void CancelPulsarAudio()
    {
        if (!pulsarAudioActive)
            return;
        pulsarAudioActive = false;
        audioEvents.Stop(AudioEvent.PulsarPulse);
    }

    private float ResolveConfiguredPulsarDeformation(int cycleIndex)
    {
        if (cycleIndex >= PulsarSafeUpdates)
            return 12f;

        // The safe portion has one decline, one flat/minimum region, and one rebuild.
        // The rebuild reaches full peak at hazard entry so the full 16-update hazard is
        // consistently held at peak while only Pulsar spatial movement continues normally.
        int declineEnd = (PulsarSafeUpdates * 2) / 5;
        declineEnd = Math.Clamp(declineEnd, 1, PulsarSafeUpdates);
        if (cycleIndex < declineEnd)
        {
            int declineLength = declineEnd;
            int decliningUpdate = cycleIndex + 1;
            return 12f * (declineLength - decliningUpdate) / declineLength;
        }

        int rebuildStart = (PulsarSafeUpdates * 4) / 5;
        rebuildStart = Math.Clamp(rebuildStart, declineEnd, PulsarSafeUpdates);
        if (cycleIndex < rebuildStart)
            return 0f;

        int rebuildLength = PulsarSafeUpdates - rebuildStart;
        if (rebuildLength > 0)
        {
            int rebuildIndex = cycleIndex - rebuildStart + 1;
            return 12f * rebuildIndex / rebuildLength;
        }

        return 12f;
    }

    private void UpdatePulsars()
    {
        for (int index = 0; index < pulsars.Count; index++)
        {
            Pulsar pulsar = pulsars[index];
            if (pulsar.AdvanceZapTimer())
            {
                pulsars.RemoveAt(index--);
                developmentCollisionOrder.Remove(pulsar);
                if (CurrentLevel.UsesProductionLedger)
                {
                    if (pulsar.IsTankerCargo)
                        CurrentLevel.Level3Ledger!.MarkCargoDestroyed(pulsar.CargoUnitId);
                    else
                        CurrentLevel.Level3Ledger!.MarkOriginalDestroyed(pulsar.OriginalSlotId);
                }
                else
                    CurrentLevel.RecordEnemyDestroyed();
                Score.Add(200);
                audioEvents.Play(AudioEvent.ZapResolution);
                continue;
            }

            int? pendingGenericOriginals = CurrentLevel.Level3Ledger?.PendingGenericOriginalCount;
            pulsar.Update(
                CurrentLevel, Player.EdgeIndex, NextRandomInclusive, HurryUp,
                pendingGenericOriginals,
                laneFlipInitiationBlocked:
                    (CurrentLevel.Configuration.PulsarBehavior is
                        { BlockLaneFlipInitiationDuringHazard: true } ||
                     pulsarCycleUpdatesOverride is not null ||
                     pulsarHazardUpdatesOverride is not null) &&
                    Pulsing);
        }
    }

    private void LatchHurryUp()
    {
        // Like Incitti's end-of-loop rimit decision, observe post-hatch, post-enemy-update state.
        // Only later updates see the latch; reaching the rim cannot undo same-attempt hurry-up.
        if (!HurryUp && (FuseballTest || PulsarTest) &&
            CurrentLevel.ReserveEggs == 0 && Eggs.Count == 0 &&
            (fuseballs.Any(enemy => enemy.Height < Level.Depth) ||
             pulsars.Any(enemy => enemy.Height < Level.Depth)))
            HurryUp = true;
    }

    private void CheckPulsarsAgainstPlayer()
    {
        if (State != LevelState.Playing)
            return;

        foreach (Pulsar pulsar in pulsars)
        {
            // This branch is lane-wide, not a point overlap: the source electrifies the Pulsar's
            // whole edge during the global pulse window.
            PulsarCollision collision = pulsar.CheckPlayerCollision(
                Player,
                Pulsing,
                useSharedPulseEligibility:
                    CurrentLevel.Configuration.PulsarBehavior is not null ||
                    pulsarCycleUpdatesOverride is not null ||
                    pulsarHazardUpdatesOverride is not null);
            if (collision == PulsarCollision.None)
                continue;

            if (collision == PulsarCollision.Rim)
                pulsar.BeginRimPlayerKill();
            if (KillPlayerFrom(
                    PlayerDeathCauseKind.Pulsar,
                    pulsar,
                    collision.ToString()))
                audioEvents.Play(AudioEvent.PlayerKilledByEnemy);
            return;
        }
    }

    private void CheckFuseballsAgainstPlayer()
    {
        if (State != LevelState.Playing)
            return;

        foreach (Fuseball fuseball in fuseballs)
        {
            if (!fuseball.HitsPlayer(Player))
                continue;

            if (KillPlayerFrom(
                    PlayerDeathCauseKind.Fuseball,
                    fuseball))
            {
                // Invincibility rejects the death lifecycle; do not commit the enemy to its
                // terminal kill state when ordinary Fuseball movement must continue.
                fuseball.BeginPlayerKill();
                audioEvents.Play(AudioEvent.PlayerKilledByEnemy);
            }
            return;
        }
    }

    private void UpdateTankers()
    {
        // A Tanker that climbs past the release threshold escapes its original slot (no score)
        // and hands its cargo to the field.
        for (int index = 0; index < tankers.Count; index++)
        {
            Tanker tanker = tankers[index];
            if (tanker.AdvanceZapTimer())
            {
                RecordEnemyLifetimeEnded(
                    tanker, EnemyLifetimeTerminationReason.DestroyedBySuperZapper);
                tankers.RemoveAt(index--);
                developmentCollisionOrder.Remove(tanker);
                if (!CurrentLevel.UsesProductionLedger)
                {
                    ResolveOriginalSlotDestroyed(tanker.OriginalSlotId);
                    Score.Add(200);
                }
                ReleaseTankerCargo(tanker, TankerReleaseKind.SuperZapperDestruction);
                audioEvents.Play(AudioEvent.ZapResolution);
                continue;
            }

            LevelConfiguration configuration = CurrentLevel.Configuration;
            bool levelSpecificShotCapacityAvailable =
                (!configuration.UsesLevel9RomWavePolicy &&
                 !configuration.UsesLevel14RomWavePolicy &&
                 !configuration.UsesLevel16RomWavePolicy &&
                 !configuration.UsesLevel32RomWavePolicy &&
                 !configuration.UsesLevel33RomWavePolicy &&
                 !configuration.UsesLevel34RomWavePolicy &&
                 !configuration.UsesLevel35RomWavePolicy &&
                 !configuration.UsesLevel36Through38RomWavePolicy &&
                 !configuration.UsesLevel17RomWavePolicy &&
                 !configuration.UsesLevel18Through25RomWavePolicy &&
                 !configuration.UsesLevel26RomWavePolicy &&
                 !configuration.UsesLevel27RomWavePolicy) ||
                enemyBullets.Count < configuration.MaximumActiveEnemyShots;
            bool tankerFiringEnabled =
                (enemyBulletsTest || CurrentLevel.UsesProductionLedger) &&
                levelSpecificShotCapacityAvailable;
            int shotHoldoff = configuration.UsesLevel9RomWavePolicy ||
                configuration.UsesLevel16RomWavePolicy ||
                configuration.UsesLevel32RomWavePolicy ||
                configuration.UsesLevel17RomWavePolicy ||
                configuration.UsesLevel33RomWavePolicy ||
                configuration.UsesLevel34RomWavePolicy ||
                configuration.UsesLevel35RomWavePolicy ||
                configuration.UsesLevel36Through38RomWavePolicy ||
                (configuration.UsesLevel18Through23RomWavePolicy ||
                 configuration.UsesLevel25RomWavePolicy ||
                 configuration.UsesLevel26RomWavePolicy ||
                 configuration.UsesLevel27RomWavePolicy)
                ? configuration.FlipperShotHoldoffTicks
                : Tanker.BulletTimerResetTicks;
            TankerUpdateResult result;
            EnemyBullet? bullet;
            bool level14Diagnostic = level14RomEnemyFiring &&
                configuration.DisplayedLevel == 14;
            if (level14Diagnostic)
            {
                result = tanker.UpdateForDevelopment(
                    null,
                    out bullet,
                    shotHoldoff,
                    configuration.EnemyBulletMovementSpeed);
                if (tanker.State == TankerState.Climbing &&
                    tanker.Height >= MaximumEnemyFiringHeight &&
                    tanker.Height < Tanker.BulletFiringCeiling)
                {
                    int remainingBeforeAttempt = tanker.RomShotRechargeRemaining;
                    bool rechargeReady = tanker.TryAdvanceRomShotRecharge();
                    if (rechargeReady)
                    {
                        int activeShots = enemyBullets.Count;
                        int threshold = EnemyFiringGovernor.PressureThresholdFor(activeShots);
                        int randomValue = random.Next(0, 256);
                        bool probabilityPass = randomValue >= threshold;
                        bool capacityPass = activeShots < 3;
                        bool shotCreated = false;
                        if (probabilityPass && capacityPass)
                        {
                            bullet = new EnemyBullet(
                                tanker.EdgeIndex,
                                tanker.Height,
                                configuration.EnemyBulletMovementSpeed);
                            tanker.ReloadRomShotRecharge(level14EnemyShotHoldoffUpdates);
                            shotCreated = true;
                        }

                        level14TankerFiringTelemetry.Enqueue(new Level14TankerFiringDecision(
                            simulationUpdate,
                            tanker.OriginalSlotId,
                            tanker.EdgeIndex,
                            tanker.Height,
                            activeShots,
                            level14EnemyShotHoldoffRequestedMilliseconds,
                            level14EnemyShotHoldoffUpdates,
                            remainingBeforeAttempt,
                            threshold,
                            randomValue,
                            probabilityPass,
                            capacityPass,
                            shotCreated));
                        while (level14TankerFiringTelemetry.Count > 4096)
                            level14TankerFiringTelemetry.Dequeue();
                    }
                    else
                    {
                        level14TankerFiringTelemetry.Enqueue(new Level14TankerFiringDecision(
                            simulationUpdate,
                            tanker.OriginalSlotId,
                            tanker.EdgeIndex,
                            tanker.Height,
                            enemyBullets.Count,
                            level14EnemyShotHoldoffRequestedMilliseconds,
                            level14EnemyShotHoldoffUpdates,
                            remainingBeforeAttempt,
                            EnemyFiringGovernor.PressureThresholdFor(enemyBullets.Count),
                            0,
                            false,
                            enemyBullets.Count < 3,
                            false));
                        while (level14TankerFiringTelemetry.Count > 4096)
                            level14TankerFiringTelemetry.Dequeue();
                    }
                }
            }
            else if (CurrentLevel.UsesProductionLedger)
            {
                result = tanker.UpdateForDevelopment(
                    null,
                    out bullet,
                    configuration.FlipperShotHoldoffTicks,
                    configuration.EnemyBulletMovementSpeed);
            }
            else
            {
                result = tanker.UpdateForDevelopment(
                    tankerFiringEnabled ? NextRandomInclusive : null,
                    out bullet, shotHoldoff,
                    configuration.EnemyBulletMovementSpeed);
            }
            if (bullet is not null)
            {
                // UpdateEnemyBullets already ran this tick, so a bullet created here first moves
                // next tick (same policy as Flipper bullets). It joins the insertion-ordered
                // development collision list at its creation point and lives independently of the
                // Tanker afterwards: destroying or releasing the Tanker never removes it.
                enemyBullets.Add(bullet);
                developmentCollisionOrder.Add(bullet);
                RecordEnemyFired(tanker, bullet);
                audioEvents.Play(AudioEvent.EnemyBullet);
            }

            if (result != TankerUpdateResult.NaturalCargoRelease)
                continue;

            RecordEnemyLifetimeEnded(
                tanker, EnemyLifetimeTerminationReason.NaturalCargoRelease);
            tankers.RemoveAt(index--);
            developmentCollisionOrder.Remove(tanker);
            if (!CurrentLevel.UsesProductionLedger)
                ResolveOriginalSlotEscaped(tanker.OriginalSlotId);
            ReleaseTankerCargo(tanker, TankerReleaseKind.Natural);
        }
    }

    private void ReleaseTankerCargo(Tanker tanker, TankerReleaseKind releaseKind)
    {
        // Callers remove the carrier first, so canonical Level 7 measures child capacity against
        // the same post-removal physical occupancy used by its ordinary admission policy.
        // Children are added after this tick's Flipper update, so their first update is next tick.
        TankerCargoMovementProgram tankerCargoMovementProgram =
            tanker.GetCargoMovementProgram(CurrentLevel.Configuration, releaseKind);
        TankerReleaseResult result = tanker.ReleaseCargo(
            CurrentLevel, firstSideDirection: 1, releaseKind);
        bool useLevel7ProgrammedRoute = tanker.UsesLevel7ProgrammedCargo(
            CurrentLevel.Configuration, releaseKind);
        bool useLevel5SpikeSensitiveProgram = tanker.UsesLevel5SpikeSensitiveCargo(
            CurrentLevel.Configuration, releaseKind);
        bool useLevel8ConstantFlipProgram = tanker.UsesLevel8ProgrammedCargo(
            CurrentLevel.Configuration, releaseKind);
        bool useLevel8StraightCargoProgram =
            CurrentLevel.Configuration.BelowRimFlipperProgram ==
                BelowRimFlipperProgram.Level8ConstantFlip &&
            !useLevel8ConstantFlipProgram;
        bool useLevel9SpikeSensitiveProgram =
            tankerCargoMovementProgram ==
                TankerCargoMovementProgram.Level9SpikeSensitive53;
        bool useLevel9StraightCargoProgram =
            tankerCargoMovementProgram == TankerCargoMovementProgram.Level9Straight07;

        if (CurrentLevel.UsesProductionLedger)
        {
            if (result.Cargo.Count != Tanker.CarriedCargoUnitCount)
                throw new InvalidOperationException(
                    $"Tanker {tanker.OriginalSlotId} did not release its complete cargo pair.");

            Level3WaveLedger ledger = CurrentLevel.Level3Ledger
                ?? throw new InvalidOperationException("Level 3 mixed wave has no identity ledger.");
            Level3CargoState cargoDestination = releaseKind switch
            {
                TankerReleaseKind.Natural => Level3CargoState.Active,
                TankerReleaseKind.PlayerShotDestruction => Level3CargoState.PendingShotActivation,
                TankerReleaseKind.SuperZapperDestruction => Level3CargoState.Active,
                _ => throw new ArgumentOutOfRangeException(nameof(releaseKind))
            };
            int childCapacity = PredictTankerCargoReleaseCount(tanker);
            IReadOnlyList<int> cargoIds =
                CurrentLevel.Configuration.UsesLevel7RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel33RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel34RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel35RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy ||
                CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy
                ? ledger.MaterializeCargoWithinCapacity(
                    tanker.OriginalSlotId, cargoDestination, childCapacity)
                : releaseKind switch
                {
                    TankerReleaseKind.Natural =>
                        ledger.MaterializeLiveCargo(tanker.OriginalSlotId),
                    TankerReleaseKind.PlayerShotDestruction =>
                        ledger.QueueCargoForShotActivation(tanker.OriginalSlotId),
                    TankerReleaseKind.SuperZapperDestruction =>
                        ledger.MaterializeStillbornCargo(tanker.OriginalSlotId),
                    _ => throw new ArgumentOutOfRangeException(nameof(releaseKind))
                };

            if (cargoIds.Count != Math.Min(childCapacity, result.Cargo.Count))
                throw new InvalidOperationException("Tanker cargo identities do not match released cargo.");
            if (ledger.GetTankerCargoSpecies(tanker.OriginalSlotId) != tanker.CargoSpecies)
                throw new InvalidOperationException(
                    $"Tanker {tanker.OriginalSlotId} actor species disagrees with its cargo ledger.");

            if (releaseKind == TankerReleaseKind.Natural)
                ledger.MarkOriginalEscaped(tanker.OriginalSlotId);
            else
            {
                ledger.MarkOriginalDestroyed(tanker.OriginalSlotId);
                Score.Add(200);
            }

            for (int index = 0; index < cargoIds.Count; index++)
            {
                int cargoId = cargoIds[index];
                if (useLevel7ProgrammedRoute)
                    level7DeepCargoDirections.Add(cargoId, result.Cargo[index].Direction);
                Enemy child = tanker.CargoSpecies switch
                {
                    TankerCargoSpecies.Flipper => Flipper.CreateTankerCargo(
                        CurrentLevel, result.Cargo[index], cargoId,
                        useLevel7ProgrammedRoute, useLevel5SpikeSensitiveProgram,
                        useLevel8ConstantFlipProgram, useLevel8StraightCargoProgram,
                        tankerCargoMovementProgram, useLevel9SpikeSensitiveProgram,
                        useLevel9StraightCargoProgram),
                    TankerCargoSpecies.Fuseball => Fuseball.CreateTankerCargo(
                        result.Cargo[index], cargoId),
                    TankerCargoSpecies.Pulsar => Pulsar.CreateTankerCargo(
                        result.Cargo[index], cargoId,
                        CurrentLevel.Configuration.PulsarMovement),
                    _ => throw new InvalidOperationException(
                        $"No production actor factory is defined for Tanker cargo species {tanker.CargoSpecies}.")
                };

                if (releaseKind == TankerReleaseKind.SuperZapperDestruction)
                    child.TryZap(8);

                if (releaseKind == TankerReleaseKind.PlayerShotDestruction)
                {
                    if (child is Flipper pendingFlipper)
                        shotReleasedCargoPendingActivation.Add(pendingFlipper);
                    else if (child is Fuseball pendingFuseball)
                        shotReleasedFuseballCargoPendingActivation.Add(pendingFuseball);
                    else if (child is Pulsar pendingPulsar)
                        shotReleasedPulsarCargoPendingActivation.Add(pendingPulsar);
                    else
                        throw new InvalidOperationException(
                            $"Unsupported pending Tanker cargo actor {child.GetType().Name}.");
                }
                else
                {
                    if (child is Flipper flipper)
                        flippers.Add(flipper);
                    else if (child is Fuseball fuseball)
                        fuseballs.Add(fuseball);
                    else if (child is Pulsar pulsar)
                        pulsars.Add(pulsar);
                    else
                        throw new InvalidOperationException(
                            $"Unsupported Tanker cargo actor {child.GetType().Name}.");
                    developmentCollisionOrder.Add(child);
                }
            }
            return;
        }

        foreach (TankerCargoSpawn spawn in result.Cargo)
        {
            int cargoUnitId = nextCargoUnitId++;
            unresolvedCargoUnits.Add(cargoUnitId);
            Flipper flipper = Flipper.CreateTankerCargo(
                CurrentLevel, spawn, cargoUnitId,
                tankerCargoMovementProgram: tankerCargoMovementProgram);
            if (releaseKind == TankerReleaseKind.SuperZapperDestruction)
                // Carrier expiry transfers latent units to new unresolved IDs, each with its own timer.
                flipper.TryZap(8);
            if (releaseKind == TankerReleaseKind.PlayerShotDestruction)
                // The shot that killed the Tanker is already consumed; deferring activation keeps
                // the new cargo out of the development collision list until the next update.
                shotReleasedCargoPendingActivation.Add(flipper);
            else
            {
                flippers.Add(flipper);
                developmentCollisionOrder.Add(flipper);
            }
        }
    }

    internal int PredictTankerCargoReleaseCount(
        Tanker tanker, bool tankerWillBeRemoved = false)
    {
        ArgumentNullException.ThrowIfNull(tanker);
        if (!CurrentLevel.UsesProductionLedger)
            return tanker.LatentCargoCount;

        Level3WaveLedger ledger = CurrentLevel.Level3Ledger
            ?? throw new InvalidOperationException(
                "Level 3 mixed wave has no identity ledger.");
        // Release capacity is measured after the carrier is removed by production.
        int activeUnitsIncludingPulsars =
            CountProductionActiveEnemyUnitsIncludingPulsars() -
            (tankerWillBeRemoved ? 1 : 0);
        int childCapacity = CurrentLevel.Configuration.UsesLevel7RomWavePolicy
            ? Level7WaveSelection.GetTankerCargoChildCapacity(
                CurrentLevel.Configuration, GetLevel7AdmissionSnapshot(ledger))
            : CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy
            ? Level39Through43WaveSelection.GetTankerCargoChildCapacity(
                activeUnitsIncludingPulsars)
            : CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy
            ? Level36Through38WaveSelection.GetTankerCargoChildCapacity(
                activeUnitsIncludingPulsars)
            : CurrentLevel.Configuration.UsesLevel35RomWavePolicy
            ? Level35WaveSelection.GetTankerCargoChildCapacity(
                activeUnitsIncludingPulsars)
            : CurrentLevel.Configuration.UsesLevel34RomWavePolicy
            ? Level34WaveSelection.GetTankerCargoChildCapacity(
                activeUnitsIncludingPulsars)
            : CurrentLevel.Configuration.UsesLevel33RomWavePolicy
            ? Level33WaveSelection.GetTankerCargoChildCapacity(
                activeUnitsIncludingPulsars)
            : Tanker.CarriedCargoUnitCount;
        if ((CurrentLevel.Configuration.UsesLevel33RomWavePolicy ||
             CurrentLevel.Configuration.UsesLevel34RomWavePolicy ||
             CurrentLevel.Configuration.UsesLevel35RomWavePolicy ||
             CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy ||
             CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy) &&
            tanker.CargoSpecies == TankerCargoSpecies.Fuseball)
        {
            int activeFuseballUnits =
                fuseballs.Count +
                shotReleasedFuseballCargoPendingActivation.Count;
            int maximumFuseballs =
                CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy
                    ? Level39Through43WaveSelection.MaximumFuseballs(
                        CurrentLevel.Configuration.DisplayedLevel)
                    : CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy
                    ? Level36Through38WaveSelection.MaximumFuseballs
                    : CurrentLevel.Configuration.UsesLevel35RomWavePolicy
                    ? Level35WaveSelection.MaximumFuseballs
                    : CurrentLevel.Configuration.UsesLevel34RomWavePolicy
                    ? Level34WaveSelection.MaximumFuseballs
                    : Level33WaveSelection.MaximumFuseballs;
            childCapacity = Math.Min(
                childCapacity,
                Math.Max(0, maximumFuseballs - activeFuseballUnits));
        }
        if (CurrentLevel.Configuration.UsesLevel39Through64RomWavePolicy &&
            tanker.CargoSpecies == TankerCargoSpecies.Pulsar)
        {
            int activePulsarUnits =
                pulsars.Count + shotReleasedPulsarCargoPendingActivation.Count;
            childCapacity = Math.Min(
                childCapacity,
                Math.Max(
                    0,
                    Level39Through43WaveSelection.MaximumPulsars(
                        CurrentLevel.Configuration.DisplayedLevel) -
                    activePulsarUnits));
        }
        if (CurrentLevel.Configuration.UsesLevel36Through38RomWavePolicy &&
            tanker.CargoSpecies == TankerCargoSpecies.Pulsar)
        {
            int activePulsarUnits =
                pulsars.Count + shotReleasedPulsarCargoPendingActivation.Count;
            childCapacity = Math.Min(
                childCapacity,
                Math.Max(
                    0,
                    Level36Through38WaveSelection.MaximumPulsars -
                    activePulsarUnits));
        }
        return Math.Min(Tanker.CarriedCargoUnitCount, childCapacity);
    }

    private void ResolveOriginalSlotDestroyed(int originalSlotId)
    {
        if (originalSlotId < 0 || !unresolvedOriginalSlots.Remove(originalSlotId))
            return;
        destroyedOriginalSlots.Add(originalSlotId);
    }

    private void ResolveOriginalSlotEscaped(int originalSlotId)
    {
        if (originalSlotId < 0 || !unresolvedOriginalSlots.Remove(originalSlotId))
            return;
        escapedOriginalSlots.Add(originalSlotId);
    }

    private void ResolveOriginalSlotRimCleared(int originalSlotId)
    {
        if (originalSlotId < 0 || !unresolvedOriginalSlots.Remove(originalSlotId))
            return;
        rimClearedOriginalSlots.Add(originalSlotId);
    }

    private void ResolveCargoUnit(int cargoUnitId)
    {
        level7DeepCargoDirections.Remove(cargoUnitId);
        if (unresolvedCargoUnits.Remove(cargoUnitId))
            resolvedCargoUnits.Add(cargoUnitId);
    }

    private void ResolveCargoUnitRimCleared(int cargoUnitId)
    {
        level7DeepCargoDirections.Remove(cargoUnitId);
        if (unresolvedCargoUnits.Remove(cargoUnitId))
            rimClearedCargoUnits.Add(cargoUnitId);
    }

    private void UpdateFlippers()
    {
        for (int index = 0; index < flippers.Count; index++)
        {
            Flipper flipper = flippers[index];
            if (flipper.AdvanceZapTimer())
            {
                RecordEnemyLifetimeEnded(
                    flipper, EnemyLifetimeTerminationReason.DestroyedBySuperZapper);
                flippers.RemoveAt(index--);
                developmentCollisionOrder.Remove(flipper);
                if (CurrentLevel.UsesProductionLedger)
                {
                    if (flipper.IsTankerCargo)
                    {
                        CurrentLevel.Level3Ledger!.MarkCargoDestroyed(flipper.CargoUnitId);
                        level7DeepCargoDirections.Remove(flipper.CargoUnitId);
                    }
                    else
                        CurrentLevel.Level3Ledger!.MarkOriginalDestroyed(flipper.OriginalSlotId);
                }
                else if (tankerTest)
                {
                    if (flipper.IsTankerCargo)
                        ResolveCargoUnit(flipper.CargoUnitId);
                    else
                        ResolveOriginalSlotDestroyed(flipper.OriginalSlotId);
                }
                else
                {
                    CurrentLevel.RecordEnemyDestroyed();
                }
                Score.Add(150);
                audioEvents.Play(AudioEvent.ZapResolution);
                continue;
            }

            flipper.Update(CurrentLevel, Player.EdgeIndex,
                FlipperBulletFiringEnabled || CurrentLevel.Configuration.FlipperCanFlip
                    ? NextRandomInclusive
                    : null);
        }
    }

    private void ActivateShotReleasedCargo()
    {
        foreach (Flipper flipper in shotReleasedCargoPendingActivation)
        {
            if (CurrentLevel.UsesProductionLedger)
                CurrentLevel.Level3Ledger!.ActivateShotCargo(flipper.CargoUnitId);
            flippers.Add(flipper);
            developmentCollisionOrder.Add(flipper);
        }
        foreach (Fuseball fuseball in shotReleasedFuseballCargoPendingActivation)
        {
            if (CurrentLevel.UsesProductionLedger)
                CurrentLevel.Level3Ledger!.ActivateShotCargo(fuseball.CargoUnitId);
            fuseballs.Add(fuseball);
            developmentCollisionOrder.Add(fuseball);
        }
        for (int index = 0; index < shotReleasedPulsarCargoPendingActivation.Count;)
        {
            Pulsar pulsar = shotReleasedPulsarCargoPendingActivation[index];
            if (!CanMaterializePulsar)
            {
                index++;
                continue;
            }

            if (CurrentLevel.UsesProductionLedger)
                CurrentLevel.Level3Ledger!.ActivateShotCargo(pulsar.CargoUnitId);
            pulsars.Add(pulsar);
            developmentCollisionOrder.Add(pulsar);
            shotReleasedPulsarCargoPendingActivation.RemoveAt(index);
        }
        shotReleasedCargoPendingActivation.Clear();
        shotReleasedFuseballCargoPendingActivation.Clear();
    }

    private int NextRandomInclusive(int minimum, int maximum) =>
        random.Next(minimum, maximum + 1);

    private void UpdateFlipperFiring()
    {
        if (!FlipperBulletFiringEnabled)
            return;

        LevelConfiguration configuration = CurrentLevel.Configuration;
        int shotHoldoff = configuration.FlipperShotHoldoffTicks;
        int shotCapacity = configuration.MaximumActiveEnemyShots;
        foreach (Flipper flipper in flippers)
        {
            // Preserve Flipper's delay-before-pivot-suppression rule within the shared governor.
            bool fired = EnemyFiringGovernor.TryFire(
                lifecycleEligible: true,
                height: flipper.Height,
                edgeIndex: flipper.EdgeIndex,
                advanceShotDelay: flipper.AdvanceShotDelay,
                reloadShotDelay: flipper.ReloadShotDelay,
                activeShotCount: enemyBullets.Count,
                shotCapacity: shotCapacity,
                shotHoldoffTicks: shotHoldoff,
                projectileSpeed: configuration.EnemyBulletMovementSpeed,
                nextRandom: random.Next,
                out EnemyBullet? bullet,
                out EnemyFiringGovernor.FiringAttemptOutcome outcome,
                stateEligibleAfterDelay: flipper.State != FlipperState.Flipping);
            RecordEnemyFiringAttempt(flipper, outcome);
            if (!fired)
                continue;

            EnemyBullet createdBullet = bullet
                ?? throw new InvalidOperationException(
                    "The firing governor reported a shot without a projectile.");
            enemyBullets.Add(createdBullet);
            developmentCollisionOrder.Add(createdBullet);
            RecordEnemyFired(flipper, createdBullet);
            audioEvents.Play(AudioEvent.EnemyBullet);
        }
    }

    private void UpdateEnemyBullets()
    {
        for (int bulletIndex = enemyBullets.Count - 1; bulletIndex >= 0; bulletIndex--)
        {
            EnemyBullet bullet = enemyBullets[bulletIndex];
            bullet.Advance();
            if (!bullet.IsExpired)
                continue;

            enemyBullets.RemoveAt(bulletIndex);
            developmentCollisionOrder.Remove(bullet);
        }
    }

    private void CheckEnemyBulletsAgainstPlayer()
    {
        if (State != LevelState.Playing)
            return;

        for (int bulletIndex = enemyBullets.Count - 1; bulletIndex >= 0; bulletIndex--)
        {
            EnemyBullet bullet = enemyBullets[bulletIndex];
            if (!bullet.HitsPlayer(Player))
                continue;

            enemyBullets.RemoveAt(bulletIndex);
            developmentCollisionOrder.Remove(bullet);
            if (KillPlayerFrom(
                    PlayerDeathCauseKind.EnemyProjectile,
                    detail: "Enemy projectile collision",
                    responsibleProjectile: bullet))
                audioEvents.Play(AudioEvent.PlayerKilledByBullet);
            return;
        }
    }

    private void CheckFlippersAgainstPlayer()
    {
        // CompletedIntoPlayer is raised by the Flipper both for a direct rim arrival in the occupied
        // lane and for a pivot that completes into it. It is consumed here so the Flipper never
        // touches game state. Runs after player-shot collision, so a same-tick kill saves the player.
        foreach (Flipper flipper in flippers)
        {
            if (!flipper.CompletedIntoPlayer)
                continue;

            flipper.ClearCompletedCollision();
            if (KillPlayerFrom(
                    PlayerDeathCauseKind.RimFlipper,
                    flipper))
                audioEvents.Play(AudioEvent.PlayerKilledByEnemy);
            return;
        }
    }

    private bool CheckForLevelComplete()
    {
        if (CurrentLevel.UsesProductionLedger)
        {
            if (State != LevelState.Playing)
                return false;

            Level3WaveLedger ledger = CurrentLevel.Level3Ledger
                ?? throw new InvalidOperationException("Level 3 mixed wave has no identity ledger.");
            bool mixedComplete = ledger.UnresolvedOriginalIds.Count == 0 &&
                ledger.UnresolvedCargoIds.Count == 0 &&
                CurrentLevel.ReserveEggs == 0 &&
                CurrentLevel.Level3CargoReserveEggs == 0 &&
                Eggs.Count == 0 &&
                tankers.Count == 0 &&
                flippers.Count == 0 &&
                shotReleasedCargoPendingActivation.Count == 0 &&
                shotReleasedFuseballCargoPendingActivation.Count == 0 &&
                shotReleasedPulsarCargoPendingActivation.Count == 0 &&
                spikers.Count == 0 &&
                fuseballs.Count == 0 &&
                pulsars.Count == 0;
            if (!mixedComplete)
                return false;

            ValidateLevel3WaveRepresentation();
            BeginExit();
            return true;
        }
        // Normal Level 1 uses the conservation check in Level.IsComplete. The Tanker scenario
        // has a dynamic ledger (cargo adds units), so it requires every slot and cargo unit resolved.
        if (State != LevelState.Playing)
            return false;

        bool complete = tankerTest
            ? unresolvedOriginalSlots.Count == 0 && unresolvedCargoUnits.Count == 0 &&
              CurrentLevel.ReserveEggs == 0 && Eggs.Count == 0 && tankers.Count == 0 &&
              flippers.Count == 0 && spikers.Count == 0
            : CurrentLevel.IsComplete(flippers.Count + spikers.Count + fuseballs.Count + pulsars.Count);
        if (!complete)
            return false;

        BeginExit();
        return true;
    }

    private bool TryCompleteAllRim()
    {
        if (CurrentLevel.UsesProductionLedger)
            return TryCompleteLevel3AllRim();

        if (!IsAllRimCompletionEligible(out List<Enemy> activeEnemies))
            return false;

        // Removing the enemy object also discards its pending zap timer, so it cannot earn a
        // delayed kill score after disappearing through the non-kill rim-clear path.
        foreach (Enemy enemy in activeEnemies)
        {
            developmentCollisionOrder.Remove(enemy);
            switch (enemy)
            {
                case Flipper flipper:
                    RecordEnemyLifetimeEnded(
                        flipper, EnemyLifetimeTerminationReason.ReachedRim);
                    flippers.Remove(flipper);
                    if (tankerTest)
                    {
                        if (flipper.IsTankerCargo)
                            ResolveCargoUnitRimCleared(flipper.CargoUnitId);
                        else
                            ResolveOriginalSlotRimCleared(flipper.OriginalSlotId);
                    }
                    else
                    {
                        // Rim disappearance resolves a unit without claiming it was kill-scored.
                        CurrentLevel.RecordEnemyRimCleared();
                    }
                    break;
                case Tanker tanker:
                    tankers.Remove(tanker);
                    RecordEnemyLifetimeEnded(
                        tanker, EnemyLifetimeTerminationReason.ReachedRim);
                    ResolveOriginalSlotRimCleared(tanker.OriginalSlotId);
                    break;
                case Spiker spiker:
                    spikers.Remove(spiker);
                    RecordEnemyLifetimeEnded(
                        spiker, EnemyLifetimeTerminationReason.ReachedRim);
                    CurrentLevel.RecordEnemyRimCleared();
                    break;
                case Fuseball fuseball:
                    fuseballs.Remove(fuseball);
                    CurrentLevel.RecordEnemyRimCleared();
                    break;
                case Pulsar pulsar:
                    pulsars.Remove(pulsar);
                    CurrentLevel.RecordEnemyRimCleared();
                    break;
            }
        }

        BeginExit();
        return true;
    }

    private void ValidateLevel3WaveRepresentation()
    {
        Level3WaveLedger ledger = CurrentLevel.Level3Ledger
            ?? throw new InvalidOperationException("Level 3 mixed wave has no identity ledger.");
        if (tankers.Count > 6)
            throw new InvalidOperationException("A production mixed wave cannot have more than six active Tankers.");

        List<Level3WaveRepresentation> represented = [];

        represented.AddRange(ledger.OriginalIdsInReserve()
            .Select(id => new Level3WaveRepresentation(
                new Level3Identity(Level3IdentityKind.Original, id),
                Level3RepresentationLocation.Reserve)));
        represented.AddRange(ledger.CargoIdsInReentryReserve()
            .Select(id => new Level3WaveRepresentation(
                new Level3Identity(Level3IdentityKind.Cargo, id),
                Level3RepresentationLocation.Reserve)));

        foreach (Egg egg in Eggs)
        {
            if (egg.OriginalSlotId >= 0 && egg.CargoUnitId >= 0)
                throw new InvalidOperationException("A Level 3 Egg cannot hold both identity namespaces.");
            if (egg.OriginalSlotId >= 0)
                represented.Add(new Level3WaveRepresentation(
                    new Level3Identity(Level3IdentityKind.Original, egg.OriginalSlotId),
                    Level3RepresentationLocation.Egg));
            else if (egg.CargoUnitId >= 0)
                represented.Add(new Level3WaveRepresentation(
                    new Level3Identity(Level3IdentityKind.Cargo, egg.CargoUnitId),
                    Level3RepresentationLocation.Egg));
            else
                throw new InvalidOperationException("A production Level 3 Egg has no stable identity.");
        }

        foreach (Flipper flipper in flippers)
        {
            if (flipper.IsTankerCargo)
            {
                if (flipper.OriginalSlotId >= 0)
                    throw new InvalidOperationException("A cargo Flipper cannot also represent an original.");
                if (ledger.GetCargoSpecies(flipper.CargoUnitId) != TankerCargoSpecies.Flipper)
                    throw new InvalidOperationException(
                        $"Cargo Flipper {flipper.CargoUnitId} disagrees with its typed ledger identity.");
                represented.Add(new Level3WaveRepresentation(
                    new Level3Identity(Level3IdentityKind.Cargo, flipper.CargoUnitId),
                    Level3RepresentationLocation.ActiveEnemy));
            }
            else
            {
                ledger.ValidateOriginalRuntimeType(
                    flipper.OriginalSlotId, Level3OriginalType.Flipper);
                represented.Add(new Level3WaveRepresentation(
                    new Level3Identity(Level3IdentityKind.Original, flipper.OriginalSlotId),
                    Level3RepresentationLocation.ActiveEnemy));
            }
        }

        foreach (Tanker tanker in tankers)
        {
            ledger.ValidateOriginalRuntimeType(
                tanker.OriginalSlotId, Level3OriginalType.Tanker);
            int[] ownedCargo = ledger.GetCargoIdsForOriginal(tanker.OriginalSlotId).ToArray();
            if (tanker.LatentCargoCount != Tanker.CarriedCargoUnitCount ||
                tanker.CargoReleased ||
                ownedCargo.Length != Tanker.CarriedCargoUnitCount ||
                ownedCargo.Any(id => ledger.GetCargoState(id) != Level3CargoState.Latent) ||
                ledger.GetTankerCargoSpecies(tanker.OriginalSlotId) != tanker.CargoSpecies)
                throw new InvalidOperationException(
                    $"Active Tanker {tanker.OriginalSlotId} does not own its unresolved latent cargo pair.");
            represented.Add(new Level3WaveRepresentation(
                new Level3Identity(Level3IdentityKind.Original, tanker.OriginalSlotId),
                Level3RepresentationLocation.ActiveEnemy));
        }

        foreach (Fuseball fuseball in fuseballs)
        {
            if (fuseball.IsTankerCargo)
            {
                if (fuseball.OriginalSlotId >= 0 ||
                    ledger.GetCargoSpecies(fuseball.CargoUnitId) != TankerCargoSpecies.Fuseball)
                    throw new InvalidOperationException(
                        $"Cargo Fuseball {fuseball.CargoUnitId} disagrees with its typed ledger identity.");
                represented.Add(new Level3WaveRepresentation(
                    new Level3Identity(Level3IdentityKind.Cargo, fuseball.CargoUnitId),
                    Level3RepresentationLocation.ActiveEnemy));
            }
            else
            {
                ledger.ValidateOriginalRuntimeType(
                    fuseball.OriginalSlotId, Level3OriginalType.Fuseball);
                represented.Add(new Level3WaveRepresentation(
                    new Level3Identity(Level3IdentityKind.Original, fuseball.OriginalSlotId),
                    Level3RepresentationLocation.ActiveEnemy));
            }
        }

        foreach (Spiker spiker in spikers)
        {
            ledger.ValidateOriginalRuntimeType(
                spiker.OriginalSlotId, Level3OriginalType.Spiker);
            represented.Add(new Level3WaveRepresentation(
                new Level3Identity(Level3IdentityKind.Original, spiker.OriginalSlotId),
                Level3RepresentationLocation.ActiveEnemy));
        }

        foreach (Pulsar pulsar in pulsars)
        {
            if (pulsar.IsTankerCargo)
            {
                if (pulsar.OriginalSlotId >= 0 ||
                    ledger.GetCargoSpecies(pulsar.CargoUnitId) != TankerCargoSpecies.Pulsar)
                    throw new InvalidOperationException(
                        $"Cargo Pulsar {pulsar.CargoUnitId} disagrees with its typed ledger identity.");
                represented.Add(new Level3WaveRepresentation(
                    new Level3Identity(Level3IdentityKind.Cargo, pulsar.CargoUnitId),
                    Level3RepresentationLocation.ActiveEnemy));
            }
            else
            {
                ledger.ValidateOriginalRuntimeType(
                    pulsar.OriginalSlotId, Level3OriginalType.Pulsar);
                represented.Add(new Level3WaveRepresentation(
                    new Level3Identity(Level3IdentityKind.Original, pulsar.OriginalSlotId),
                    Level3RepresentationLocation.ActiveEnemy));
            }
        }

        foreach (Flipper pending in shotReleasedCargoPendingActivation)
        {
            if (!pending.IsTankerCargo || pending.OriginalSlotId >= 0 ||
                ledger.GetCargoSpecies(pending.CargoUnitId) != TankerCargoSpecies.Flipper)
                throw new InvalidOperationException(
                    $"Pending cargo {pending.CargoUnitId} disagrees with its typed ledger identity.");
            represented.Add(new Level3WaveRepresentation(
                new Level3Identity(Level3IdentityKind.Cargo, pending.CargoUnitId),
                Level3RepresentationLocation.PendingActivation));
        }
        foreach (Pulsar pending in shotReleasedPulsarCargoPendingActivation)
        {
            if (!pending.IsTankerCargo || pending.OriginalSlotId >= 0 ||
                ledger.GetCargoSpecies(pending.CargoUnitId) != TankerCargoSpecies.Pulsar)
                throw new InvalidOperationException(
                    $"Pending cargo {pending.CargoUnitId} disagrees with its typed ledger identity.");
            represented.Add(new Level3WaveRepresentation(
                new Level3Identity(Level3IdentityKind.Cargo, pending.CargoUnitId),
                Level3RepresentationLocation.PendingActivation));
        }
        foreach (Fuseball pending in shotReleasedFuseballCargoPendingActivation)
        {
            if (!pending.IsTankerCargo || pending.OriginalSlotId >= 0 ||
                ledger.GetCargoSpecies(pending.CargoUnitId) != TankerCargoSpecies.Fuseball)
                throw new InvalidOperationException(
                    $"Pending cargo {pending.CargoUnitId} disagrees with its typed ledger identity.");
            represented.Add(new Level3WaveRepresentation(
                new Level3Identity(Level3IdentityKind.Cargo, pending.CargoUnitId),
                Level3RepresentationLocation.PendingActivation));
        }

        ledger.ValidateRuntimeRepresentations(represented);

        HashSet<Enemy> expectedTargets = [.. flippers, .. tankers, .. spikers, .. fuseballs, .. pulsars, .. enemyBullets];
        List<Enemy> orderedTargets = developmentCollisionOrder.OfType<Enemy>().ToList();
        if (orderedTargets.Count != expectedTargets.Count ||
            orderedTargets.Distinct().Count() != orderedTargets.Count ||
            !expectedTargets.SetEquals(orderedTargets))
            throw new InvalidOperationException(
                "Production runtime enemies and insertion-ordered targets do not agree.");
    }

    private bool TryCompleteLevel3AllRim()
    {
        Level3WaveLedger ledger = CurrentLevel.Level3Ledger
            ?? throw new InvalidOperationException("Level 3 mixed wave has no identity ledger.");
        if (State != LevelState.Playing ||
            CurrentLevel.ReserveEggs != 0 ||
            CurrentLevel.Level3CargoReserveEggs != 0 ||
            Eggs.Count != 0 ||
            shotReleasedCargoPendingActivation.Count != 0 ||
            shotReleasedFuseballCargoPendingActivation.Count != 0 ||
            shotReleasedPulsarCargoPendingActivation.Count != 0 ||
            ledger.HasLatentCargo ||
            ledger.HasPendingShotActivation)
            return false;

        List<Enemy> active = [.. flippers, .. tankers, .. spikers, .. fuseballs, .. pulsars];
        if (active.Count == 0 || active.Any(enemy => !(enemy.Height >= Level.Depth)))
            return false;

        HashSet<int> representedOriginals = [];
        HashSet<int> representedCargo = [];
        foreach (Enemy enemy in active)
        {
            bool added = enemy switch
            {
                Tanker tanker => representedOriginals.Add(tanker.OriginalSlotId),
                Spiker spiker => representedOriginals.Add(spiker.OriginalSlotId),
                Fuseball fuseball when fuseball.IsTankerCargo =>
                    representedCargo.Add(fuseball.CargoUnitId),
                Fuseball fuseball => representedOriginals.Add(fuseball.OriginalSlotId),
                Pulsar pulsar when pulsar.IsTankerCargo =>
                    representedCargo.Add(pulsar.CargoUnitId),
                Pulsar pulsar => representedOriginals.Add(pulsar.OriginalSlotId),
                Flipper flipper when flipper.IsTankerCargo =>
                    representedCargo.Add(flipper.CargoUnitId),
                Flipper flipper => representedOriginals.Add(flipper.OriginalSlotId),
                _ => false
            };
            if (!added)
                throw new InvalidOperationException("A Level 3 all-rim identity is missing or duplicated.");
        }

        if (!ledger.UnresolvedOriginalIds.SetEquals(representedOriginals) ||
            !ledger.UnresolvedCargoIds.SetEquals(representedCargo))
            throw new InvalidOperationException(
                "Level 3 all-rim represented identities do not match the unresolved ledger.");
        ValidateLevel3WaveRepresentation();

        foreach (Enemy enemy in active)
        {
            developmentCollisionOrder.Remove(enemy);
            switch (enemy)
            {
                case Tanker tanker:
                    tankers.Remove(tanker);
                    RecordEnemyLifetimeEnded(
                        tanker, EnemyLifetimeTerminationReason.ReachedRim);
                    ledger.MarkOriginalRimCleared(tanker.OriginalSlotId);
                    break;
                case Spiker spiker:
                    spikers.Remove(spiker);
                    RecordEnemyLifetimeEnded(
                        spiker, EnemyLifetimeTerminationReason.ReachedRim);
                    ledger.MarkOriginalRimCleared(spiker.OriginalSlotId);
                    break;
                case Fuseball fuseball:
                    fuseballs.Remove(fuseball);
                    if (fuseball.IsTankerCargo)
                        ledger.MarkCargoRimCleared(fuseball.CargoUnitId);
                    else
                        ledger.MarkOriginalRimCleared(fuseball.OriginalSlotId);
                    break;
                case Pulsar pulsar:
                    pulsars.Remove(pulsar);
                    if (pulsar.IsTankerCargo)
                        ledger.MarkCargoRimCleared(pulsar.CargoUnitId);
                    else
                        ledger.MarkOriginalRimCleared(pulsar.OriginalSlotId);
                    break;
                case Flipper flipper when flipper.IsTankerCargo:
                    RecordEnemyLifetimeEnded(
                        flipper, EnemyLifetimeTerminationReason.ReachedRim);
                    flippers.Remove(flipper);
                    ledger.MarkCargoRimCleared(flipper.CargoUnitId);
                    level7DeepCargoDirections.Remove(flipper.CargoUnitId);
                    break;
                case Flipper flipper:
                    RecordEnemyLifetimeEnded(
                        flipper, EnemyLifetimeTerminationReason.ReachedRim);
                    flippers.Remove(flipper);
                    ledger.MarkOriginalRimCleared(flipper.OriginalSlotId);
                    break;
            }
        }

        BeginExit();
        return true;
    }

    private bool IsAllRimCompletionEligible(out List<Enemy> activeEnemies)
    {
        activeEnemies = [];
        if (State != LevelState.Playing ||
            CurrentLevel.ReserveEggs != 0 ||
            Eggs.Count != 0 ||
            CurrentLevel.PendingTankerCargoEggs != 0)
            return false;

        activeEnemies.AddRange(flippers);
        activeEnemies.AddRange(tankers);
        activeEnemies.AddRange(spikers);
        activeEnemies.AddRange(fuseballs);
        activeEnemies.AddRange(pulsars);

        if (activeEnemies.Count == 0 || activeEnemies.Any(enemy => !(enemy.Height >= Level.Depth)))
            return false;

        if (tankerTest)
            return TankerUnresolvedUnitsAreRepresented(activeEnemies);

        return CurrentLevel.RemainingEnemies == activeEnemies.Count;
    }

    private bool TankerUnresolvedUnitsAreRepresented(IEnumerable<Enemy> activeEnemies)
    {
        // Distinct identities prevent a carrier/cargo disappearance from silently dropping a
        // ledger unit; latent and queued cargo remain blockers until represented by active enemies.
        if (TankerLatentCargoUnits != 0 || PendingTankerCargoUnits != 0)
            return false;

        HashSet<int> representedOriginalSlots = [];
        HashSet<int> representedCargoUnits = [];
        foreach (Enemy enemy in activeEnemies)
        {
            if (enemy is Tanker tanker)
            {
                if (!representedOriginalSlots.Add(tanker.OriginalSlotId))
                    return false;
            }
            else if (enemy is Flipper flipper && flipper.IsTankerCargo)
            {
                if (!representedCargoUnits.Add(flipper.CargoUnitId))
                    return false;
            }
            else if (enemy is Flipper originalFlipper)
            {
                if (!representedOriginalSlots.Add(originalFlipper.OriginalSlotId))
                    return false;
            }
            else
            {
                return false;
            }
        }

        return unresolvedOriginalSlots.SetEquals(representedOriginalSlots) &&
            unresolvedCargoUnits.SetEquals(representedCargoUnits);
    }

    private void BeginExit()
    {
        CancelPulsarAudio();
        CurrentLevel.State = CurrentLevel.SpikerDevelopmentWave ||
            CurrentLevel.Configuration.ExitPolicy == LevelExitPolicy.AvoidSpikes
            ? LevelState.AvoidSpikes
            : CurrentLevel.Configuration.ExitPolicy switch
            {
                LevelExitPolicy.Standard => LevelState.ExitDelay,
                _ => throw new InvalidOperationException("The configured Level exit policy is unsupported.")
            };
        exitDelayTicks = 0;
        if (CurrentLevel.Configuration.ExitPolicy != LevelExitPolicy.AvoidSpikes)
            shots.Clear();
        enemyBullets.Clear();
        developmentCollisionOrder.RemoveAll(target => target is EnemyBullet);
    }

    private void UpdateExitZoom(bool completeWhenFinished = true)
    {
        // Preserve the accepted collision/simulation travel. The camera and rendered Blaster depth
        // are derived separately from one ROM-informed normalized presentation curve.
        if (Player.Depth > 331)
            Player.AdvanceExit(3);
        else
            Player.AdvanceExit(3.2f);

        ExitZoomPresentationSample presentation =
            ExitZoomPresentationProgress.FromPlayerDepth(Player.Depth);
        Projection.K = presentation.ProjectionK;
        Projection.ZOffset = presentation.ProjectionZOffset;

        if (completeWhenFinished && Player.Depth < 10)
            CompleteSuccessfulExit();
    }

    private void CompleteSuccessfulExit()
    {
        if (startingLevelCompletionBonus?.AwardIfApplicable(
                CurrentLevel.Configuration.DisplayedLevel, Score) == true &&
            startingLevelCompletionBonus.StartingLevel > 1)
        {
            checked
            {
                Player.Lives++;
            }
            audioEvents.Play(AudioEvent.BonusLife);
        }
        // Wave clear only starts travel; production progression commits after successful travel.
        if (CurrentLevel.Configuration.IsTerminalDiagnostic)
        {
            CurrentLevel.State = LevelState.Complete;
            CurrentTransitionStarfield = null;
            RestoreProjection();
            return;
        }
        if (terminalDisplayedLevel ==
            CurrentLevel.Configuration.DisplayedLevel)
        {
            CurrentLevel.State = LevelState.Complete;
            CurrentTransitionStarfield = null;
            RestoreProjection();
            return;
        }
        if (CurrentLevel.Configuration.IsTerminalLevel99)
        {
            InitializeFreshWave(LevelConfiguration.Level99Production, beginApproach: true);
            return;
        }

        if (naturalProgressionEnabled &&
            LevelProgression.GetNextProductionLevel(CurrentLevel.Configuration) is LevelConfiguration next)
        {
            InitializeFreshWave(next, beginApproach: true);
            return;
        }

        CurrentLevel.State = LevelState.Complete;
        CurrentTransitionStarfield = null;
        RestoreProjection();
    }

    private void UpdateExitSimulation(PlayerInput input)
    {
        bool firingEnabled = State == LevelState.ExitZoom ||
            CurrentLevel.Configuration.ExitPolicy != LevelExitPolicy.AvoidSpikes;
        bool exitTravel = State == LevelState.ExitZoom;
        if (exitTravel)
        {
            float previousPlayerDepth = Player.Depth;
            UpdateExitZoom(completeWhenFinished: false);
            UpdateTransitionStarfieldForExit();
            CheckSpikesAgainstPlayer(previousPlayerDepth);
            if (State == LevelState.ReverseZoom)
            {
                CurrentTransitionStarfield = null;
                return;
            }
        }

        // ROM-backed active exits retain firing; resolve Blaster contact before moving shots.
        UpdatePlayerShots(spikesOnly: true);
        if (!exitTravel)
            CheckSpikesAgainstPlayer();
        if (State == LevelState.ReverseZoom)
            return;

        if (State == LevelState.ExitZoom && Player.Depth < 10)
        {
            shots.Clear();
            enemyBullets.Clear();
            CompleteSuccessfulExit();
            return;
        }

        UpdatePlayer(input, firingEnabled, PlayerShotCooldownTicks);
        if (State == LevelState.AvoidSpikes)
        {
            RestoreProjection();
            Player.ResetDepth();
            if (++exitDelayTicks > CurrentLevel.Configuration.AvoidSpikesWaitThreshold)
            {
                CurrentLevel.State = LevelState.ExitDelay;
                exitDelayTicks = 0;
            }
        }
        else if (State == LevelState.ExitDelay && ++exitDelayTicks > 20)
        {
            CurrentLevel.State = LevelState.ExitZoom;
            exitDelayTicks = 0;
            audioEvents.Play(AudioEvent.ZoomOut);
        }
    }

    private void CheckSpikesAgainstPlayer(float? previousPlayerDepth = null)
    {
        // Active exit and Spiker diagnostic contact use the same persistent Spike hazard.
        if ((!SpikeExitEnabled && State != LevelState.ExitZoom) ||
            DeathTicks > 0 ||
            State is not (LevelState.Playing or LevelState.AvoidSpikes or LevelState.ExitDelay or LevelState.ExitZoom))
            return;
        Spike? collidedSpike = Spikes.FirstOrDefault(spike =>
            spike.EdgeIndex == Player.EdgeIndex &&
            (spike.HitsPlayer(Player) ||
             previousPlayerDepth is float previousDepth &&
             previousDepth >= spike.Height &&
             Player.Depth <= spike.Height &&
             previousDepth > Player.Depth));
        if (collidedSpike is null)
            return;
        if (invincible)
            return;

        RecordPlayerDeathCause(
            PlayerDeathCauseKind.Spike,
            responsibleSpike: collidedSpike,
            detail: State == LevelState.ExitZoom
                ? "Exit travel crossed Spike"
                : "Spike contact");
        CancelPulsarAudio();
        DeathTicks = PlayerDeathTicks;
        audioEvents.Play(AudioEvent.PlayerKilledByEnemy);
        CurrentLevel.State = LevelState.ReverseZoom;
        exitDelayTicks = 0;
        enemyBullets.Clear();
        flippers.Clear();
        spikers.Clear();
        developmentCollisionOrder.RemoveAll(target => target is not Spike);
        // An all-rim clear is already a resolved disposition; reversing the spike exit must not
        // rebuild those enemies as Eggs when the exit is retried.
        CurrentLevel.ReturnSurvivorsToReserve();
    }

    private void UpdateReverseZoom()
    {
        Projection.K = MathF.Max(70, Projection.K - 4);
        Projection.ZOffset += 1;
        if (Projection.ZOffset > 5)
        {
            Projection.ZOffset = 5;
            Player.ResetDepth();
            exitDelayTicks++;
        }

        if (DeathTicks > 0 && --DeathTicks == 0)
        {
            Player.Lives--;
            if (Player.Lives <= 0)
            {
                BeginGameOverPresentation();
                return;
            }
        }

        // Never let a short reverse zoom cancel the established 60-tick life loss.
        if (exitDelayTicks > 20 && DeathTicks == 0)
        {
            exitDelayTicks = 0;
            RestoreProjection();
            if (CurrentLevel.IsComplete(0) && SpikeExitEnabled)
                CurrentLevel.State = LevelState.AvoidSpikes;
            else
                ResetAfterDeath();
        }
    }

    private static void RestoreProjection()
    {
        Projection.K = 70;
        Projection.ZOffset = 5;
    }
}
