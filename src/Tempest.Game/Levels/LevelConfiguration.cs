using Tempest.Game.Gameplay;

namespace Tempest.Game.Levels;

public enum LevelExitPolicy
{
    Standard,
    AvoidSpikes
}

public enum LevelEnemyComposition
{
    FlippersOnly,
    FlippersAndTankers,
    FlippersTankersAndSpikers
}

public enum FlipperPivotGeometry
{
    LegacyLaneTurn,
    EndpointHinge
}

public enum BelowRimFlipperProgram
{
    Existing,
    // ROM $0B: eight along advances followed by one lane turn, repeated to rim arrival.
    EightAdvanceTurn,
    // ROM Level 5 $53, translated using the live C# Spike and Flipper heights.
    Level5SpikeSensitive,
    // ROM Level 9 $53, translated using post-move live C# Spike and Flipper heights.
    Level9SpikeSensitive,
    Level7ArcadeObserved,
    Level8ConstantFlip,
    Level11Repeating24,
    // ROM Level 12 $19: flip constantly, moving on ticks between flips.
    Level12ConstantFlip,
    Level16Repeating24,
    // ROM Level 17 $07: move straight toward the rim with no below-rim flip/reversal.
    Straight07,
    // ROM Level 26 $87: player-relative flip away, then four straight advances, repeated.
    PlayerRelativeFlipAwayFourAdvance
}

// REFERENCE VERIFIED: Incitti lv=0/1 values; exact gameplay fidelity remains unverified.
public sealed record FlipperConfiguration(
    bool CanFlip,
    float ClimbSpeed,
    float TurnSpeedDegrees,
    int LanePauseTicks,
    int RimPauseTicks);

public readonly record struct PulsarMovementConfiguration(
    float? ThresholdHeight,
    float FixedSpeed,
    float DeepSideTowardRimSpeed)
{
    public static PulsarMovementConfiguration Level17Compatibility { get; } =
        new(null, 1f, 1f);
}

/// <summary>
/// Immutable wave data. A Level owns the mutable runtime state created from this configuration.
/// </summary>
public sealed record LevelConfiguration(
    int ProgressionIndex,
    int DisplayedLevel,
    int BoardIndex,
    int PaletteIndex,
    LevelDefinition Definition,
    float Depth,
    float Position,
    int InitialPlayerLane,
    float InitialPlayerLanePosition,
    int EnemySupply,
    int InitialActiveEggCount,
    int ReserveReleaseIntervalTicks,
    int MaximumActiveEggs,
    int MaximumApproachingEggs,
    int HatchSelectionIntervalTicks,
    IReadOnlyList<int> SpawnLaneSequence,
    IReadOnlyList<int> EggDirectionSequence,
    LevelExitPolicy ExitPolicy,
    LevelEnemyComposition NormalEnemyComposition)
{
    // PROJECT TRANSLATION: round the measured high-level projectile pace to one practical,
    // shared value.
    public const float StableHighLevelEnemyBulletMovementSpeed = 5f;
    public float TankerMovementSpeed { get; init; } = Tanker.DevelopmentClimbSpeed;
    public float FuseballMovementSpeed { get; init; } = Fuseball.DevelopmentClimbSpeed;
    public int PulseAccumulatorStep { get; init; } = 1;
    // ROM-BACKED: later production ranges select the signed Pulsar accumulator beat.
    public int? ProductionPulsarPulseBeat => DisplayedLevel switch
    {
        >= 33 and <= 48 => 0x04,
        >= 49 and <= 64 => 0x06,
        >= 65 and <= 99 => 0x08,
        _ => null
    };
    public int PulsarLaneFlipIntervalTicks { get; init; } = 50;
    public bool SuppressOrdinaryTubeWireframe { get; init; }
    public bool IsTerminalLevel99 { get; init; }
    public bool IsTerminalDiagnostic { get; init; }
    public bool IsDevelopmentOnly { get; init; }
    public int? MaximumPulsars { get; init; }
    // PROJECT TRANSLATION: share Level 200's accepted behavior with production Levels 17-32.
    public PulsarBehaviorConfiguration? PulsarBehavior =>
        DisplayedLevel is >= 17 and <= 32 ||
        IsDevelopmentOnly && DisplayedLevel == 200
            ? PulsarBehaviorConfiguration.ProductionLevels17To32
            : null;
    public int? PresentationOwnerLevelOverride { get; init; }
    public int EffectivePresentationLevel =>
        PresentationOwnerLevelOverride ?? DisplayedLevel;

    public int VertexCount => Definition.VertexCount;
    public int PlayableLaneCount => Definition.PlayableLaneCount;
    // Gameplay parameter rows are independent of displayed identity and tube-table selection.
    public int? EffectiveGameplayParameterLevelOverride { get; init; }
    public int EffectiveGameplayParameterLevel =>
        EffectiveGameplayParameterLevelOverride ?? DisplayedLevel;
    // Medium/default ROM values for ordinary effective gameplay Levels 1-6.
    public int FlipperShotHoldoffTicks => EffectiveGameplayParameterLevel switch
    {
        1 => 80,
        2 => 77,
        3 => 74,
        4 => 71,
        5 => 68,
        6 => 65,
        7 or 10 => 62,
        // The Level 8 ROM holdoff is not translated directly to C# ticks; retain the
        // established C# cadence until an independently validated conversion exists.
        8 => 62,
        // PROJECT APPROXIMATION: the ROM's 56 holdoff parameter is used as the C# cadence.
        9 => 56,
        11 => 56,
        // PROJECT APPROXIMATION: the ROM's 47 holdoff parameter is used as C# ticks.
        12 => 47,
        // PROJECT APPROXIMATION: the ROM's 44 holdoff parameter is used as C# ticks.
        13 => 44,
        // PROJECT APPROXIMATION: the ROM's raw 41 holdoff is used as C# ticks.
        14 => Level14WaveSelection.ShotHoldoffRaw,
        // PROJECT APPROXIMATION: preserve the raw value as the C# tick cadence.
        16 => Level16WaveSelection.ShotHoldoffRaw,
        17 => Level17WaveSelection.ShotHoldoffRaw,
        18 => Level18WaveSelection.ShotHoldoffRaw,
        19 => Level19WaveSelection.ShotHoldoffRaw,
        20 => Level20WaveSelection.ShotHoldoffRaw,
        21 => Level21WaveSelection.ShotHoldoffRaw,
        22 => Level22WaveSelection.ShotHoldoffRaw,
        23 => Level23WaveSelection.ShotHoldoffRaw,
        24 => Level24WaveSelection.ShotHoldoffRaw,
        25 => Level25WaveSelection.ShotHoldoffRaw,
        26 => Level26WaveSelection.ShotHoldoffRaw,
        27 => Level27WaveSelection.ShotHoldoffRaw,
        28 => Level28WaveSelection.ShotHoldoffRaw,
        29 => Level29WaveSelection.ShotHoldoffRaw,
        30 => Level30WaveSelection.ShotHoldoffRaw,
        31 => Level31WaveSelection.ShotHoldoffRaw,
        32 => Level32WaveSelection.ShotHoldoffRaw,
        33 => Level33WaveSelection.ShotHoldoffRaw,
        34 => Level34WaveSelection.ShotHoldoffRaw,
        35 => Level35WaveSelection.ShotHoldoffRaw,
        36 or 37 or 38 => Level36Through38WaveSelection.ShotHoldoffRaw,
        39 or 40 or 41 or 42 or 43 => Level39Through43WaveSelection.ShotHoldoffRaw,
        44 or 45 or 46 or 47 or 48 => Level44Through48WaveSelection.ShotHoldoffRaw,
        >= 49 and <= 64 => Level49Through64WaveSelection.ShotHoldoffRaw,
        >= 65 and <= 80 => Level65Through80WaveSelection.ShotHoldoffRaw,
        >= 81 and <= 96 => Level81Through99WaveSelection.ShotHoldoffRaw,
        _ => throw new InvalidOperationException(
            $"No arcade Flipper shot holdoff is defined for effective gameplay Level {EffectiveGameplayParameterLevel}.")
    };
    public bool UsesLevel7SpikerFiringPolicy =>
        UsesLevel7RomWavePolicy;
    // PROJECT TRANSLATION / APPROXIMATION: reuse the existing Level 7 C# firing cadence;
    // the ROM's raw shot_holdoff value has no established conversion to simulation ticks.
    public int Level7SpikerShotHoldoffTicks => FlipperShotHoldoffTicks;
    public bool UsesLevel9SpikerFiringPolicy =>
        UsesLevel9RomWavePolicy;
    public int Level9SpikerShotHoldoffTicks => FlipperShotHoldoffTicks;
    public int MaximumActiveEnemyShots => EffectiveGameplayParameterLevel switch
    {
        1 or 2 or 3 => 2,
        4 => 3,
        5 => 4,
        6 => 3,
        7 or 10 => 3,
        8 => 4,
        9 => 4,
        11 => 4,
        12 => 2,
        13 => 2,
        14 => 2,
        16 => Level16WaveSelection.DefaultMaximumActiveEnemyShots,
        17 => Level17WaveSelection.DefaultMaximumActiveEnemyShots,
        18 => Level18WaveSelection.DefaultMaximumActiveEnemyShots,
        19 => Level19WaveSelection.DefaultMaximumActiveEnemyShots,
        20 => Level20WaveSelection.DefaultMaximumActiveEnemyShots,
        21 => Level21WaveSelection.DefaultMaximumActiveEnemyShots,
        22 => Level22WaveSelection.DefaultMaximumActiveEnemyShots,
        23 => Level23WaveSelection.DefaultMaximumActiveEnemyShots,
        24 => Level24WaveSelection.DefaultMaximumActiveEnemyShots,
        25 => Level25WaveSelection.DefaultMaximumActiveEnemyShots,
        26 => Level26WaveSelection.DefaultMaximumActiveEnemyShots,
        27 => Level27WaveSelection.DefaultMaximumActiveEnemyShots,
        28 => Level28WaveSelection.DefaultMaximumActiveEnemyShots,
        29 => Level29WaveSelection.DefaultMaximumActiveEnemyShots,
        30 => Level30WaveSelection.DefaultMaximumActiveEnemyShots,
        31 => Level31WaveSelection.DefaultMaximumActiveEnemyShots,
        32 => Level32WaveSelection.DefaultMaximumActiveEnemyShots,
        33 => Level33WaveSelection.DefaultMaximumActiveEnemyShots,
        34 => Level34WaveSelection.DefaultMaximumActiveEnemyShots,
        35 => Level35WaveSelection.DefaultMaximumActiveEnemyShots,
        36 or 37 or 38 => Level36Through38WaveSelection.DefaultMaximumActiveEnemyShots,
        39 or 40 or 41 or 42 or 43 => Level39Through43WaveSelection.DefaultMaximumActiveEnemyShots,
        44 or 45 or 46 or 47 or 48 => Level44Through48WaveSelection.DefaultMaximumActiveEnemyShots,
        >= 49 and <= 64 => Level49Through64WaveSelection.DefaultMaximumActiveEnemyShots,
        >= 65 and <= 80 => Level65Through80WaveSelection.DefaultMaximumActiveEnemyShots,
        >= 81 and <= 96 => Level81Through99WaveSelection.DefaultMaximumActiveEnemyShots,
        _ => throw new InvalidOperationException(
            $"No arcade enemy-shot capacity is defined for effective gameplay Level {EffectiveGameplayParameterLevel}.")
    };
    public float EnemyBulletMovementSpeed =>
        EffectiveGameplayParameterLevel is >= 65 and <= 80
            ? Level65Through80WaveSelection.MediumEnemyBulletSpeed(
                EffectiveGameplayParameterLevel)
            : EffectiveGameplayParameterLevel is >= 81 and <= 96
                ? Level81Through99WaveSelection.MediumEnemyBulletSpeed(
                    EffectiveGameplayParameterLevel)
            : EffectiveGameplayParameterLevel is >= 21 and <= 64
                ? StableHighLevelEnemyBulletMovementSpeed
                : EnemyBullet.DefaultMovementSpeed;
    public FlipperConfiguration Flipper { get; init; } = new(false, 2, 8, 21, 24);
    public bool FlipperCanFlip => Flipper.CanFlip;
    public FlipperPivotGeometry FlipperPivotMode { get; init; } = FlipperPivotGeometry.LegacyLaneTurn;
    // ROM lane-angle metadata is used only when a directed pivot meets a repeated tube vertex.
    public IReadOnlyList<byte>? RomFlipperLaneAngles { get; init; }
    public BelowRimFlipperProgram BelowRimFlipperProgram { get; init; } =
        global::Tempest.Game.Levels.BelowRimFlipperProgram.Existing;
    public bool UsesLevel7RomWavePolicy =>
        ReferenceEquals(this, Level7Production) ||
        ReferenceEquals(this, Level10Production);
    public bool UsesLevel8RomWavePolicy { get; init; }
    public bool UsesLevel9RomWavePolicy { get; init; }
    public bool UsesLevel11RomWavePolicy { get; init; }
    public bool UsesLevel12RomWavePolicy { get; init; }
    public bool UsesLevel13RomWavePolicy { get; init; }
    public bool UsesLevel14RomWavePolicy { get; init; }
    public bool UsesLevel16RomWavePolicy { get; init; }
    public bool UsesLevel17RomWavePolicy { get; init; }
    public bool UsesLevel18RomWavePolicy { get; init; }
    public bool UsesLevel19RomWavePolicy { get; init; }
    public bool UsesLevel20RomWavePolicy { get; init; }
    public bool UsesLevel21RomWavePolicy { get; init; }
    public bool UsesLevel22RomWavePolicy { get; init; }
    public bool UsesLevel23RomWavePolicy { get; init; }
    public bool UsesLevel24RomWavePolicy { get; init; }
    public bool UsesLevel25RomWavePolicy { get; init; }
    public bool UsesLevel26RomWavePolicy { get; init; }
    public bool UsesLevel27RomWavePolicy { get; init; }
    public bool UsesLevel28RomWavePolicy { get; init; }
    public bool UsesLevel29RomWavePolicy { get; init; }
    public bool UsesLevel30RomWavePolicy { get; init; }
    public bool UsesLevel31RomWavePolicy { get; init; }
    public bool UsesLevel32RomWavePolicy { get; init; }
    public bool UsesLevel33RomWavePolicy { get; init; }
    public bool UsesLevel34RomWavePolicy { get; init; }
    public bool UsesLevel35RomWavePolicy { get; init; }
    public bool UsesLevel36RomWavePolicy { get; init; }
    public bool UsesLevel37RomWavePolicy { get; init; }
    public bool UsesLevel38RomWavePolicy { get; init; }
    public bool UsesLevel39RomWavePolicy { get; init; }
    public bool UsesLevel40RomWavePolicy { get; init; }
    public bool UsesLevel41RomWavePolicy { get; init; }
    public bool UsesLevel42RomWavePolicy { get; init; }
    public bool UsesLevel43RomWavePolicy { get; init; }
    public bool UsesLevel44RomWavePolicy { get; init; }
    public bool UsesLevel45RomWavePolicy { get; init; }
    public bool UsesLevel46RomWavePolicy { get; init; }
    public bool UsesLevel47RomWavePolicy { get; init; }
    public bool UsesLevel48RomWavePolicy { get; init; }
    public bool UsesLevel49RomWavePolicy { get; init; }
    public bool UsesLevel50RomWavePolicy { get; init; }
    public bool UsesLevel51RomWavePolicy { get; init; }
    public bool UsesLevel52RomWavePolicy { get; init; }
    public bool UsesLevel53RomWavePolicy { get; init; }
    public bool UsesLevel54RomWavePolicy { get; init; }
    public bool UsesLevel55RomWavePolicy { get; init; }
    public bool UsesLevel56RomWavePolicy { get; init; }
    public bool UsesLevel57RomWavePolicy { get; init; }
    public bool UsesLevel58RomWavePolicy { get; init; }
    public bool UsesLevel59RomWavePolicy { get; init; }
    public bool UsesLevel60RomWavePolicy { get; init; }
    public bool UsesLevel61RomWavePolicy { get; init; }
    public bool UsesLevel62RomWavePolicy { get; init; }
    public bool UsesLevel63RomWavePolicy { get; init; }
    public bool UsesLevel64RomWavePolicy { get; init; }
    public bool UsesLevel65Through80RomWavePolicy { get; init; }
    public bool UsesLevel81Through96RomWavePolicy { get; init; }
    // PROJECT DECISION: Level 43 uses one sustained Spiker growth attempt until the
    // existing maximum height rather than the shared interim-growth retreat threshold.
    public bool SuppressInterimSpikerGrowthRetreat { get; init; }
    // PROJECT DECISION: after bottom retreat, the one Level 43 live Spiker identity
    // cycles through unselected lanes rather than retaining its current lane.
    public bool CycleSpikerThroughUnselectedLanes { get; init; }
    public bool UsesLevel36Through38RomWavePolicy =>
        UsesLevel36RomWavePolicy || UsesLevel37RomWavePolicy || UsesLevel38RomWavePolicy;
    public bool UsesLevel39Through43RomWavePolicy =>
        UsesLevel39RomWavePolicy || UsesLevel40RomWavePolicy ||
        UsesLevel41RomWavePolicy || UsesLevel42RomWavePolicy ||
        UsesLevel43RomWavePolicy || UsesLevel44RomWavePolicy ||
        UsesLevel45RomWavePolicy || UsesLevel46RomWavePolicy ||
        UsesLevel47RomWavePolicy || UsesLevel48RomWavePolicy;
    public bool UsesLevel44Through48RomWavePolicy =>
        UsesLevel44RomWavePolicy || UsesLevel45RomWavePolicy ||
        UsesLevel46RomWavePolicy || UsesLevel47RomWavePolicy ||
        UsesLevel48RomWavePolicy;
    public bool UsesLevel49Through64RomWavePolicy =>
        UsesLevel49RomWavePolicy || UsesLevel50RomWavePolicy ||
        UsesLevel51RomWavePolicy || UsesLevel52RomWavePolicy ||
        UsesLevel53RomWavePolicy || UsesLevel54RomWavePolicy ||
        UsesLevel55RomWavePolicy || UsesLevel56RomWavePolicy ||
        UsesLevel57RomWavePolicy || UsesLevel58RomWavePolicy ||
        UsesLevel59RomWavePolicy || UsesLevel60RomWavePolicy ||
        UsesLevel61RomWavePolicy || UsesLevel62RomWavePolicy ||
        UsesLevel63RomWavePolicy || UsesLevel64RomWavePolicy;
    public bool UsesLevel44Through64RomWavePolicy =>
        UsesLevel44Through48RomWavePolicy || UsesLevel49Through64RomWavePolicy;
    public bool UsesLevel39Through64RomWavePolicy =>
        UsesLevel39Through43RomWavePolicy ||
        UsesLevel49Through64RomWavePolicy ||
        UsesLevel65Through80RomWavePolicy ||
        UsesLevel81Through96RomWavePolicy;
    public bool UsesLevel39Through48RomWavePolicy =>
        UsesLevel39Through43RomWavePolicy || UsesLevel44Through48RomWavePolicy;
    public bool PreservesCargoIdentityOnDeath { get; init; }
    public bool UsesTypedLevel33Or34CargoPolicy =>
        UsesLevel33RomWavePolicy || UsesLevel34RomWavePolicy;
    public bool UsesTypedLevel33Through35CargoPolicy =>
        UsesTypedLevel33Or34CargoPolicy || UsesLevel35RomWavePolicy;
    public bool UsesLevel16FlipperCargoReuse { get; init; }
    public bool UsesLevel27Or28RomWavePolicy =>
        UsesLevel27RomWavePolicy || UsesLevel28RomWavePolicy;
    public bool UsesLevel18Or19RomWavePolicy =>
        UsesLevel18RomWavePolicy || UsesLevel19RomWavePolicy;
    public bool UsesLevel18Or19Or20RomWavePolicy =>
        UsesLevel18RomWavePolicy || UsesLevel19RomWavePolicy || UsesLevel20RomWavePolicy;
    public bool UsesLevel18Through21RomWavePolicy =>
        UsesLevel18Or19Or20RomWavePolicy || UsesLevel21RomWavePolicy;
    public bool UsesLevel18Through22RomWavePolicy =>
        UsesLevel18Through21RomWavePolicy || UsesLevel22RomWavePolicy;
    public bool UsesLevel18Through23RomWavePolicy =>
        UsesLevel18Through22RomWavePolicy || UsesLevel23RomWavePolicy || UsesLevel24RomWavePolicy;
    public bool UsesLevel18Through24RomWavePolicy =>
        UsesLevel18Through23RomWavePolicy || UsesLevel24RomWavePolicy;
    public bool UsesLevel18Through25RomWavePolicy =>
        UsesLevel18Through24RomWavePolicy || UsesLevel25RomWavePolicy;
    public bool UsesLevel18Through26RomWavePolicy =>
        UsesLevel18Through25RomWavePolicy || UsesLevel26RomWavePolicy;
    public bool UsesLevel18Through27RomWavePolicy =>
        UsesLevel18Through26RomWavePolicy || UsesLevel27RomWavePolicy;
    public bool UsesLevel18Through31RomWavePolicy =>
        UsesLevel18Through27RomWavePolicy || UsesLevel28RomWavePolicy ||
        UsesLevel29RomWavePolicy || UsesLevel30RomWavePolicy ||
        UsesLevel31RomWavePolicy;
    public PulsarMovementConfiguration PulsarMovement { get; init; } =
        PulsarMovementConfiguration.Level17Compatibility;
    // PROJECT DECISION: Level 15 retains the separately recovered Level 11 parameter
    // baseline; genuine Level 11 uses UsesLevel11RomWavePolicy.
    public bool UsesLevel11ParameterDevelopmentBaseline { get; init; }
    // Shared terminal actors consume pending supply for either Level-11-derived configuration.
    public bool UsesLevel11DerivedGenericPendingSupplyPolicy =>
        UsesLevel11RomWavePolicy || UsesLevel11ParameterDevelopmentBaseline;
    // PROJECT TRANSLATION / PROJECT DECISION: generic reconstruction replaces released cargo after death.
    public bool UsesGenericRomDeathReconstruction =>
        UsesLevel7RomWavePolicy || UsesLevel8RomWavePolicy ||
        UsesLevel9RomWavePolicy || UsesLevel11RomWavePolicy ||
        UsesLevel12RomWavePolicy || UsesLevel13RomWavePolicy ||
        UsesLevel14RomWavePolicy ||
        UsesLevel16RomWavePolicy ||
        UsesLevel17RomWavePolicy ||
        UsesLevel18RomWavePolicy ||
        UsesLevel19RomWavePolicy ||
        UsesLevel20RomWavePolicy ||
        UsesLevel21RomWavePolicy ||
        UsesLevel22RomWavePolicy ||
        UsesLevel23RomWavePolicy ||
        UsesLevel24RomWavePolicy ||
        UsesLevel25RomWavePolicy ||
        UsesLevel26RomWavePolicy ||
        UsesLevel27RomWavePolicy ||
        UsesLevel28RomWavePolicy ||
        UsesLevel29RomWavePolicy ||
        UsesLevel30RomWavePolicy ||
        UsesLevel31RomWavePolicy ||
        UsesLevel32RomWavePolicy ||
        UsesLevel33RomWavePolicy ||
        UsesLevel34RomWavePolicy ||
        UsesLevel35RomWavePolicy ||
        UsesLevel36Through38RomWavePolicy ||
        UsesLevel39Through43RomWavePolicy ||
        UsesLevel49Through64RomWavePolicy ||
        UsesLevel65Through80RomWavePolicy ||
        UsesLevel81Through96RomWavePolicy ||
        UsesLevel11ParameterDevelopmentBaseline ||
        ReferenceEquals(this, Level5Production) ||
        ReferenceEquals(this, Level6Production);
    // The Level 5 ROM's zero Flipper minimum excludes ordinary bottom entries, not Tanker cargo.
    public bool AllowsOrdinaryFlipperSelection { get; init; } = true;
    // Imported ROM handedness is not mapped conclusively; +1 is a reversible C# project choice.
    public int ProgrammedFlipperInitialDirection { get; init; } = 1;
    public float? StartingSpikeHeight { get; init; }
    // The exit state transitions after the counter exceeds this value.
    public int AvoidSpikesWaitThreshold { get; init; } = 150;
    // Conservative C# height cutoff; the ROM's along coordinate does not map exactly to this scale.
    public const float Level7DeepCargoMaximumHeight = 370;
    public const float Level8StartingSpikeHeight = 40f * Level.Depth / 224f;
    public const float Level9StartingSpikeHeight = 48f * Level.Depth / 224f;
    public const float Level11StartingSpikeHeight =
        (0xF0 - Level11WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f;
    public const float Level12StartingSpikeHeight =
        (0xF0 - Level12WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f;
    public const float Level13StartingSpikeHeight =
        (0xF0 - Level13WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f;
    public const float Level14StartingSpikeHeight =
        (0xF0 - Level14WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f;
    // PROJECT TRANSLATION: convert ROM along-coordinate $A0 to C# far-end-to-rim height.
    public const float Level16StartingSpikeHeight =
        (0xF0 - Level16WaveSelection.StartingSpikeHeightRaw) * Level.Depth / 224f;
    // ROM-BACKED: wave_spikeht payload, indexed by effective level modulo 16.
    // A $00 payload is dormant even if other parameter-table fields exist.
    public static IReadOnlyList<byte> RomSpikeHeightRawByCyclePosition { get; } =
        Array.AsReadOnly(new byte[]
        {
            0x00, 0x00, 0x00, 0xE0,
            0xD8, 0xD4, 0xD0, 0xC8,
            0xC0, 0xB8, 0xB0, 0xA8,
            0xA0, 0xA0, 0xA0, 0xA8
        });

    public static float? StartingSpikeHeightForDisplayedLevel(int displayedLevel)
    {
        if (displayedLevel < 1)
            throw new ArgumentOutOfRangeException(nameof(displayedLevel));

        byte rawHeight = RomSpikeHeightRawByCyclePosition[(displayedLevel - 1) % 16];
        return rawHeight == 0
            ? null
            : (0xF0 - rawHeight) * Level.Depth / 224f;
    }

    // ROM-BACKED: Level 15's wave_spikeht entry is a raw along coordinate, not a C# height.
    // PROJECT TRANSLATION: invert its $10-$F0 span into the C# far-end-to-rim depth domain.
    public const byte Level15StartingSpikeHeightRaw = 0xA0;
    public const float Level15StartingSpikeHeight =
        (0xF0 - Level15StartingSpikeHeightRaw) * Level.Depth / 224f;
    // PROJECT CALIBRATION: manually accepted relative projectile lead; not a ROM speed measurement.
    public const float Level9ProductionSpikerSpeed = 2.0f;

    public static LevelConfiguration Level1 { get; } = new(
        ProgressionIndex: 0,
        DisplayedLevel: 1,
        BoardIndex: 0,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel1(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: 10,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(new[] { 12, 4, 9, 1, 14, 6, 10, 2, 15, 7 }),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersOnly)
    {
        Flipper = new(false, 2, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge
    };

    public static LevelConfiguration Level2Square { get; } = new(
        ProgressionIndex: 1,
        DisplayedLevel: 2,
        BoardIndex: 1,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel2Square(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: 12,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(new[] { 12, 4, 9, 1, 14, 6, 10, 2, 15, 7, 3, 11 }),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersOnly)
    {
        Flipper = new(true, 2, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge
    };

    // DEVELOPMENT ONLY: this source-derived board configuration validates plus-board geometry;
    // its Flipper-only diagnostic setup is not the eventual production Level 3 composition.
    public static LevelConfiguration Level3Plus { get; } = new(
        ProgressionIndex: 2,
        DisplayedLevel: 3,
        BoardIndex: 2,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel3Plus(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: 15,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(new[] { 12, 4, 9, 1, 14, 6, 10, 2, 15, 7, 3, 11, 0, 8, 5 }),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersOnly)
    {
        Flipper = new(true, 2, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge
    };

    // Composition is REFERENCE VERIFIED; direct --level3-test access remains DEVELOPMENT ONLY.
    public static LevelConfiguration Level3Mixed { get; } = Level3Plus with
    {
        NormalEnemyComposition = LevelEnemyComposition.FlippersAndTankers
    };

    // REFERENCE VERIFIED: source Level 4 board, supply, and starting Spikes. Admission and
    // terminal conversion are accepted project translations documented in the behavior spec.
    // Natural campaign progression and --level4-test share this configuration.
    public static LevelConfiguration Level4Candidate { get; } = new(
        ProgressionIndex: 3,
        DisplayedLevel: 4,
        BoardIndex: 3,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel4Binoculars(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: 17,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.AvoidSpikes,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        Flipper = new(true, 2, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        StartingSpikeHeight = 60
    };

    // REFERENCE VERIFIED: Original Arcade Level 5 cross, supply, enemy eligibility, and Spikes.
    // Natural campaign progression reuses the accepted Level 4 production systems.
    public static LevelConfiguration Level5Production { get; } = new(
        ProgressionIndex: 4,
        DisplayedLevel: 5,
        BoardIndex: 4,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel5Cross(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: 20,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.AvoidSpikes,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        Flipper = new(true, 2, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level5SpikeSensitive,
        AllowsOrdinaryFlipperSelection = false,
        StartingSpikeHeight = 60
    };

    // ROM-backed Level 6 source data; canonical admission uses its Level-6-specific diagnostic policy.
    public static LevelConfiguration Level6Production { get; } = new(
        ProgressionIndex: 5,
        DisplayedLevel: 6,
        BoardIndex: 5,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel6Triangle(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: 22,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.AvoidSpikes,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        Flipper = new(true, 2, 9, 20, 23),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        StartingSpikeHeight = 60,
        AvoidSpikesWaitThreshold = 70
    };

    // ROM-backed supply/composition and $24 routing; direction and 60-Hz cadence remain
    // project approximations despite completed perceptual gameplay acceptance.
    public static LevelConfiguration Level7Production { get; } = new(
        ProgressionIndex: 6,
        DisplayedLevel: 7,
        BoardIndex: 6,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel7Clover(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: 20,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.AvoidSpikes,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        Flipper = new(true, 2, 9, 0, 23),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level7ArcadeObserved,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = 60,
        AvoidSpikesWaitThreshold = 30
    };

    // PROJECT TRANSLATION: preserve accepted Level-7-like gameplay, not verified arcade Level 10 gameplay.
    // The open tube has 15 lanes, so the Level 7 spawn sequence omits its unplayable lane 15.
    public static LevelConfiguration Level10Production { get; } =
        Level7Production with
        {
            ProgressionIndex = 9,
            DisplayedLevel = 10,
            BoardIndex = 9,
            Definition = LevelLoader.LoadLevel10OpenTube(),
            SpawnLaneSequence = Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
            EffectiveGameplayParameterLevelOverride = 7
        };

    // Rev 2 shape row 7 is open; the resulting geometry, placement, color, player lane,
    // and Spike presentation are manually accepted project translations.
    public static LevelConfiguration Level8Production { get; } = new(
        ProgressionIndex: 7,
        DisplayedLevel: 8,
        BoardIndex: 7,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel8OpenTube(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: 24,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        Flipper = new(true, 2, 9, 0, 23),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level8ConstantFlip,
        UsesLevel8RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        StartingSpikeHeight = Level8StartingSpikeHeight
    };

    // ROM row 13 and Level 9 composition are source-backed; visual scale, placement,
    // starting lane and simulation-tick mappings remain project translations.
    public static LevelConfiguration Level9Production { get; } = new(
        ProgressionIndex: 8,
        DisplayedLevel: 9,
        BoardIndex: 8,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel9OpenTube(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: 27,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        Flipper = new(true, 2, 9, 0, 23),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level9SpikeSensitive,
        UsesLevel9RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level9StartingSpikeHeight
    };

    // ROM-backed shape row 8 and recovered Level 11 gameplay parameter policy.
    public static LevelConfiguration Level11Production { get; } = new(
        ProgressionIndex: 10,
        DisplayedLevel: 11,
        BoardIndex: 10,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel11OpenTube(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level11WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 11,
        Flipper = new(true, 2, 9, 0, 23),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level11Repeating24,
        UsesLevel11RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level11StartingSpikeHeight
    };

    // ROM-backed shape row 12 and recovered Level 12 gameplay parameter policy.
    public static LevelConfiguration Level12Production { get; } = new(
        ProgressionIndex: 11,
        DisplayedLevel: 12,
        BoardIndex: 11,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel12ClosedTube(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level12WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 12,
        Flipper = new(true, 2, 9, 0, 23),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level12ConstantFlip,
        UsesLevel12RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = true,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level12StartingSpikeHeight
    };

    // ROM-backed shape row 14 and Level 13 wave parameters. The closed topology
    // is checked against both the production definition and ROM presentation metadata.
    public static LevelConfiguration Level13Production { get; } = new(
        ProgressionIndex: 12,
        DisplayedLevel: 13,
        BoardIndex: 12,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel13ClosedTube(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level13WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 13,
        Flipper = new(true, 2, 9, 0, 23),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        // PROJECT TRANSLATION: Level 13's ROM program $53 reuses the already implemented
        // spike-sensitive route; it is not selected for ordinary entries because min=0.
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level9SpikeSensitive,
        UsesLevel13RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level13StartingSpikeHeight
    };

    // ROM-backed open shape row 15 and Level 14 wave parameters; topology follows ROM metadata.
    public static LevelConfiguration Level14Production { get; } = new(
        ProgressionIndex: 13,
        DisplayedLevel: 14,
        BoardIndex: 13,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel14OpenTube(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level14WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 14,
        Flipper = new(true, 2, 9, 0, 23),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        // Ordinary Flippers have a zero ROM minimum; reachable Tanker cargo uses raw program $07.
        UsesLevel14RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level14StartingSpikeHeight
    };

    // Accepted Level 15 geometry with the separately documented Level 11 parameter baseline.
    public static LevelConfiguration Level15Production { get; } = new(
        ProgressionIndex: 14,
        DisplayedLevel: 15,
        BoardIndex: 14,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel15OpenTube(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: 27,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 11,
        Flipper = new(true, 2, 9, 0, 23),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level11Repeating24,
        UsesLevel11ParameterDevelopmentBaseline = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level15StartingSpikeHeight
    };

    // ROM-BACKED closed row 11. Egg pacing and basic Flipper tuning remain shared
    // C# project choices; the raw ROM parameters are recorded in Level16WaveSelection.
    public static LevelConfiguration Level16Production { get; } = new(
        ProgressionIndex: 15,
        DisplayedLevel: 16,
        BoardIndex: 15,
        PaletteIndex: 0,
        Definition: LevelLoader.LoadLevel16ClosedTube(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level16WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 16,
        Flipper = new(true, 2, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level16Repeating24,
        UsesLevel16RomWavePolicy = true,
        UsesLevel16FlipperCargoReuse = true,
        AllowsOrdinaryFlipperSelection = false,
        StartingSpikeHeight = Level16StartingSpikeHeight,
        RomFlipperLaneAngles = LevelLoader.Level16RomEvidence.Angles
    };

    // ROM-BACKED medium/default Level 17 medium data. Hard/easy differences remain deferred.
    public static LevelConfiguration Level17Production { get; } = new(
        ProgressionIndex: 16,
        DisplayedLevel: 17,
        BoardIndex: 0,
        PaletteIndex: 1,
        Definition: LevelLoader.LoadLevel1(),
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level17WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 17,
        Flipper = new(true, Level17WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Straight07,
        UsesLevel17RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = true,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(17),
        PulsarMovement = PulsarMovementConfiguration.Level17Compatibility
    };

    // DEVELOPMENT ONLY: mixed Level 17 composition using the established arena and
    // presentation owner. Pulsar timing and the 5-Pulsar diagnostic cap are Level 200 overrides.
    public static LevelConfiguration Level200PulsarDiagnostic { get; } =
        Level17Production with
        {
            ProgressionIndex = 200,
            DisplayedLevel = 200,
            BoardIndex = 0,
            PaletteIndex = 1,
            EnemySupply = Level17WaveSelection.OrdinaryEnemySupply,
            InitialActiveEggCount = 4,
            ReserveReleaseIntervalTicks = 50,
            MaximumActiveEggs = 4,
            MaximumApproachingEggs = 2,
            HatchSelectionIntervalTicks = 50,
            EffectiveGameplayParameterLevelOverride = 17,
            PresentationOwnerLevelOverride = 17,
            MaximumPulsars = 5,
            PulseAccumulatorStep = 1,
            PulsarLaneFlipIntervalTicks = 50,
            IsDevelopmentOnly = true,
            IsTerminalDiagnostic = true,
            PulsarMovement = PulsarMovementConfiguration.Level17Compatibility
        };

    // ROM-BACKED medium/default Level 18 reuses canonical Shape 2 and cycle-1 palette data.
    public static LevelConfiguration Level18Production { get; } = new(
        ProgressionIndex: 17,
        DisplayedLevel: 18,
        BoardIndex: 1,
        PaletteIndex: 1,
        Definition: Level2Square.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level18WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 18,
        Flipper = new(true, Level18WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.EightAdvanceTurn,
        UsesLevel18RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = true,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(18),
        PulsarMovement = new(
            Level18WaveSelection.MapPulsarThresholdToHostHeight(
                Level18WaveSelection.PulsarFlipRateRaw, Level.Depth),
            Level18WaveSelection.FixedPulsarMovementSpeed,
            Level18WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // ROM-BACKED medium/default Level 19 reuses canonical Shape 3 and cycle-1 palette data.
    public static LevelConfiguration Level19Production { get; } = new(
        ProgressionIndex: 18,
        DisplayedLevel: 19,
        BoardIndex: 2,
        PaletteIndex: 1,
        Definition: Level3Mixed.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level19WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 19,
        Flipper = new(true, Level19WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.EightAdvanceTurn,
        UsesLevel19RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = true,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(19),
        PulsarMovement = new(
            Level19WaveSelection.MapPulsarThresholdToHostHeight(
                Level19WaveSelection.PulsarFlipRateRaw, Level.Depth),
            Level19WaveSelection.FixedPulsarMovementSpeed,
            Level19WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // ROM-BACKED medium/default Level 20 reuses canonical Shape 4 and cycle-1 palette data.
    public static LevelConfiguration Level20Production { get; } = new(
        ProgressionIndex: 19,
        DisplayedLevel: 20,
        BoardIndex: 3,
        PaletteIndex: 1,
        Definition: Level4Candidate.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level20WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 20,
        Flipper = new(true, Level20WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Straight07,
        UsesLevel20RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(20),
        PulsarMovement = new(
            Level20WaveSelection.MapPulsarThresholdToHostHeight(
                Level20WaveSelection.PulsarFlipRateRaw, Level.Depth),
            1f,
            87f / 55f)
    };

    // ROM-BACKED medium/default Level 21 reuses canonical Shape 5 and cycle-1 palette data.
    public static LevelConfiguration Level21Production { get; } = new(
        ProgressionIndex: 20,
        DisplayedLevel: 21,
        BoardIndex: 4,
        PaletteIndex: 1,
        Definition: Level5Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level21WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 21,
        Flipper = new(true, Level21WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level5SpikeSensitive,
        UsesLevel21RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = true,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(21),
        PulsarMovement = new(
            Level21WaveSelection.MapPulsarThresholdToHostHeight(
                Level21WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level21WaveSelection.FixedPulsarMovementSpeed,
            Level21WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // ROM-BACKED medium/default Level 22 reuses canonical Shape 6 and cycle-1 palette data.
    public static LevelConfiguration Level22Production { get; } = new(
        ProgressionIndex: 21,
        DisplayedLevel: 22,
        BoardIndex: 5,
        PaletteIndex: 1,
        Definition: Level6Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level22WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 22,
        Flipper = new(true, Level22WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.EightAdvanceTurn,
        UsesLevel22RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = true,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(22),
        PulsarMovement = new(
            Level22WaveSelection.MapPulsarThresholdToHostHeight(
                Level22WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level22WaveSelection.FixedPulsarMovementSpeed,
            Level22WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // ROM-BACKED medium/default Level 23 reuses canonical Shape 7 and cycle-1 palette data.
    public static LevelConfiguration Level23Production { get; } = new(
        ProgressionIndex: 22,
        DisplayedLevel: 23,
        BoardIndex: 6,
        PaletteIndex: 1,
        Definition: Level7Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level23WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 23,
        Flipper = new(true, Level23WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        UsesLevel23RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(23),
        PulsarMovement = new(
            Level23WaveSelection.MapPulsarThresholdToHostHeight(
                Level23WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level23WaveSelection.FixedPulsarMovementSpeed,
            Level23WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // ROM-BACKED medium/default Level 24 reuses canonical Shape 8 and cycle-1 palette data.
    public static LevelConfiguration Level24Production { get; } = new(
        ProgressionIndex: 23,
        DisplayedLevel: 24,
        BoardIndex: 7,
        PaletteIndex: 1,
        Definition: Level8Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level24WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 24,
        Flipper = new(true, Level24WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level8ConstantFlip,
        UsesLevel24RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(24),
        PulsarMovement = new(
            Level24WaveSelection.MapPulsarThresholdToHostHeight(
                Level24WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level24WaveSelection.FixedPulsarMovementSpeed,
            Level24WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // ROM-BACKED medium/default Level 25 reuses canonical Shape 14 / Level 9
    // presentation and cycle-1 palette data. Ordinary $53 Flippers use the
    // Level9SpikeSensitive route; Tanker cargo uses the separate straight-$07 route.
    public static LevelConfiguration Level25Production { get; } = new(
        ProgressionIndex: 24,
        DisplayedLevel: 25,
        BoardIndex: 13,
        PaletteIndex: 1,
        Definition: Level9Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level25WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 25,
        Flipper = new(true, Level25WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level9SpikeSensitive,
        UsesLevel25RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(25),
        PulsarMovement = new(
            Level25WaveSelection.MapPulsarThresholdToHostHeight(
                Level25WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level25WaveSelection.FixedPulsarMovementSpeed,
            Level25WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // ROM-BACKED medium/default Level 26 reuses canonical Shape 10 / Level 10
    // presentation and cycle-1 palette data. Tanker cargo uses the $87
    // player-relative flip-away route; ordinary Flipper selection is disabled.
    public static LevelConfiguration Level26Production { get; } = new(
        ProgressionIndex: 25,
        DisplayedLevel: 26,
        BoardIndex: 9,
        PaletteIndex: 1,
        Definition: Level10Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level26WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 26,
        Flipper = new(true, Level26WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.PlayerRelativeFlipAwayFourAdvance,
        UsesLevel26RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(26),
        PulsarMovement = new(
            Level26WaveSelection.MapPulsarThresholdToHostHeight(
                Level26WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level26WaveSelection.FixedPulsarMovementSpeed,
            Level26WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // Level 27 reuses Level 11's accepted Flipper and canonical presentation semantics.
    public static LevelConfiguration Level27Production { get; } = new(
        ProgressionIndex: 26,
        DisplayedLevel: 27,
        BoardIndex: 10,
        PaletteIndex: 1,
        Definition: Level11Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level27WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 27,
        Flipper = new(true, Level27WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level11Repeating24,
        UsesLevel27RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(27),
        PulsarMovement = new(
            Level27WaveSelection.MapPulsarThresholdToHostHeight(
                Level27WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level27WaveSelection.FixedPulsarMovementSpeed,
            Level27WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // Level 28 reuses canonical Shape 12 / Level 12 presentation and
    // accepted Level 12 constant-flip Flipper semantics.
    public static LevelConfiguration Level28Production { get; } = new(
        ProgressionIndex: 27,
        DisplayedLevel: 28,
        BoardIndex: 11,
        PaletteIndex: 1,
        Definition: Level12Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level28WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 28,
        Flipper = new(true, Level28WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level12ConstantFlip,
        UsesLevel27RomWavePolicy = true,
        UsesLevel28RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(28),
        PulsarMovement = new(
            Level28WaveSelection.MapPulsarThresholdToHostHeight(
                Level28WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level28WaveSelection.FixedPulsarMovementSpeed,
            Level28WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // Level 29 repeats canonical Level 13 presentation and its accepted Flipper semantics.
    public static LevelConfiguration Level29Production { get; } = new(
        ProgressionIndex: 28,
        DisplayedLevel: 29,
        BoardIndex: 12,
        PaletteIndex: 1,
        Definition: Level13Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level29WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 29,
        Flipper = new(true, Level29WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = Level13Production.BelowRimFlipperProgram,
        UsesLevel29RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(29),
        PulsarMovement = new(
            Level29WaveSelection.MapPulsarThresholdToHostHeight(
                Level29WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level29WaveSelection.FixedPulsarMovementSpeed,
            Level29WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // Level 30 repeats canonical Level 14 presentation and accepted Level 14 Flipper semantics.
    public static LevelConfiguration Level30Production { get; } = new(
        ProgressionIndex: 29,
        DisplayedLevel: 30,
        BoardIndex: 13,
        PaletteIndex: 1,
        Definition: Level14Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level30WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 30,
        Flipper = new(true, Level30WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = Level14Production.BelowRimFlipperProgram,
        UsesLevel30RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(30),
        PulsarMovement = new(
            Level30WaveSelection.MapPulsarThresholdToHostHeight(
                Level30WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level30WaveSelection.FixedPulsarMovementSpeed,
            Level30WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // Level 31 repeats canonical Level 15 presentation and accepted Level 15 Flipper semantics.
    public static LevelConfiguration Level31Production { get; } = new(
        ProgressionIndex: 30,
        DisplayedLevel: 31,
        BoardIndex: 14,
        PaletteIndex: 1,
        Definition: Level15Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level31WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 31,
        Flipper = Level15Production.Flipper with
        {
            ClimbSpeed = Level31WaveSelection.MediumFlipperTankerSpeed
        },
        FlipperPivotMode = Level15Production.FlipperPivotMode,
        BelowRimFlipperProgram = Level15Production.BelowRimFlipperProgram,
        UsesLevel11ParameterDevelopmentBaseline = true,
        UsesLevel31RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(31),
        PulsarMovement = new(
            Level31WaveSelection.MapPulsarThresholdToHostHeight(
                Level31WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level31WaveSelection.FixedPulsarMovementSpeed,
            Level31WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // Level 32 repeats Level 16's accepted tube and Flipper/cargo semantics with its own ROM selector.
    public static LevelConfiguration Level32Production { get; } = new(
        ProgressionIndex: 31,
        DisplayedLevel: 32,
        BoardIndex: 15,
        PaletteIndex: 1,
        Definition: Level16Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level32WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 32,
        Flipper = Level16Production.Flipper with
        {
            ClimbSpeed = Level32WaveSelection.MediumFlipperTankerSpeed
        },
        FlipperPivotMode = Level16Production.FlipperPivotMode,
        // Shared-center pivots require the canonical angle path, not polygon-boundary clamping.
        RomFlipperLaneAngles = Level16Production.RomFlipperLaneAngles,
        BelowRimFlipperProgram = Level16Production.BelowRimFlipperProgram,
        UsesLevel11ParameterDevelopmentBaseline = true,
        UsesLevel32RomWavePolicy = true,
        UsesLevel16FlipperCargoReuse = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = StartingSpikeHeightForDisplayedLevel(32),
        PulsarMovement = new(
            Level32WaveSelection.MapPulsarThresholdToHostHeight(
                Level32WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level32WaveSelection.FixedPulsarMovementSpeed,
            Level32WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // Level 33 reuses Level 1 presentation while keeping its third-cycle policy independent.
    public static LevelConfiguration Level33Production { get; } = new(
        ProgressionIndex: 32,
        DisplayedLevel: 33,
        BoardIndex: 0,
        PaletteIndex: 2,
        Definition: Level1.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level33WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 33,
        Flipper = new(true, Level33WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Straight07,
        UsesLevel33RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level33WaveSelection.MapPulsarThresholdToHostHeight(
                Level33WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level33WaveSelection.FixedPulsarMovementSpeed,
            Level33WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // Level 34 repeats canonical Shape 2, with its own selector and cycle-2 palette.
    public static LevelConfiguration Level34Production { get; } = new(
        ProgressionIndex: 33,
        DisplayedLevel: 34,
        BoardIndex: 1,
        PaletteIndex: 2,
        Definition: Level2Square.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level34WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 34,
        Flipper = new(true, Level34WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.EightAdvanceTurn,
        UsesLevel34RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level34WaveSelection.MapPulsarThresholdToHostHeight(
                Level34WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level34WaveSelection.FixedPulsarMovementSpeed,
            Level34WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // Level 35 repeats canonical Shape 3, with its own selector and cycle-2 palette.
    public static LevelConfiguration Level35Production { get; } = new(
        ProgressionIndex: 34,
        DisplayedLevel: 35,
        BoardIndex: 2,
        PaletteIndex: 2,
        Definition: Level3Mixed.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level35WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 35,
        Flipper = new(true, Level35WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.EightAdvanceTurn,
        UsesLevel35RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level35WaveSelection.MapPulsarThresholdToHostHeight(
                Level35WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level35WaveSelection.FixedPulsarMovementSpeed,
            Level35WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // Levels 36-38 repeat the accepted Levels 4-6 presentations and movement owners.
    // Their cycle palette and selector identity remain independent of shape reuse.
    public static LevelConfiguration Level36Production { get; } = new(
        ProgressionIndex: 35,
        DisplayedLevel: 36,
        BoardIndex: 3,
        PaletteIndex: 2,
        Definition: Level4Candidate.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level36Through38WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 36,
        Flipper = new(true, Level36Through38WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Straight07,
        UsesLevel36RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = 20,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level36Through38WaveSelection.MapPulsarThresholdToHostHeight(
                Level36Through38WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level36Through38WaveSelection.FixedPulsarMovementSpeed,
            Level36Through38WaveSelection.DeepSidePulsarMovementSpeed)
    };

    public static LevelConfiguration Level37Production { get; } = new(
        ProgressionIndex: 36,
        DisplayedLevel: 37,
        BoardIndex: 4,
        PaletteIndex: 2,
        Definition: Level5Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level36Through38WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 37,
        Flipper = new(true, Level36Through38WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Existing,
        UsesLevel37RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = 20,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level36Through38WaveSelection.MapPulsarThresholdToHostHeight(
                Level36Through38WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level36Through38WaveSelection.FixedPulsarMovementSpeed,
            Level36Through38WaveSelection.DeepSidePulsarMovementSpeed)
    };

    public static LevelConfiguration Level38Production { get; } = new(
        ProgressionIndex: 37,
        DisplayedLevel: 38,
        BoardIndex: 5,
        PaletteIndex: 2,
        Definition: Level6Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level36Through38WaveSelection.OrdinaryEnemySupply,
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 38,
        Flipper = new(true, Level36Through38WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.EightAdvanceTurn,
        UsesLevel38RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = 20,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level36Through38WaveSelection.MapPulsarThresholdToHostHeight(
                Level36Through38WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level36Through38WaveSelection.FixedPulsarMovementSpeed,
            Level36Through38WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // Levels 39-43 repeat the canonical 7-11 tube families and their
    // cycle-2 presentation ownership. Configuration identity and wave bounds
    // remain independent of repeated shape and movement ownership.
    public static LevelConfiguration Level39Production { get; } = new(
        ProgressionIndex: 38,
        DisplayedLevel: 39,
        BoardIndex: 6,
        PaletteIndex: 2,
        Definition: Level7Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level39Through43WaveSelection.OrdinaryEnemySupply(39),
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 39,
        Flipper = new(true, Level39Through43WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Straight07,
        UsesLevel39RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level39Through43WaveSelection.StartingSpikeHeight,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level39Through43WaveSelection.MapPulsarThresholdToHostHeight(
                Level39Through43WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level39Through43WaveSelection.FixedPulsarMovementSpeed,
            Level39Through43WaveSelection.DeepSidePulsarMovementSpeed)
    };

    public static LevelConfiguration Level40Production { get; } = new(
        ProgressionIndex: 39,
        DisplayedLevel: 40,
        BoardIndex: 7,
        PaletteIndex: 2,
        Definition: Level8Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level39Through43WaveSelection.OrdinaryEnemySupply(40),
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 40,
        Flipper = new(true, Level39Through43WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level8ConstantFlip,
        UsesLevel40RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level39Through43WaveSelection.StartingSpikeHeight,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level39Through43WaveSelection.MapPulsarThresholdToHostHeight(
                Level39Through43WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level39Through43WaveSelection.FixedPulsarMovementSpeed,
            Level39Through43WaveSelection.DeepSidePulsarMovementSpeed)
    };

    public static LevelConfiguration Level41Production { get; } = new(
        ProgressionIndex: 40,
        DisplayedLevel: 41,
        BoardIndex: 8,
        PaletteIndex: 2,
        Definition: Level9Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level39Through43WaveSelection.OrdinaryEnemySupply(41),
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 41,
        Flipper = new(true, Level39Through43WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level9SpikeSensitive,
        UsesLevel41RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level39Through43WaveSelection.StartingSpikeHeight,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level39Through43WaveSelection.MapPulsarThresholdToHostHeight(
                Level39Through43WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level39Through43WaveSelection.FixedPulsarMovementSpeed,
            Level39Through43WaveSelection.DeepSidePulsarMovementSpeed)
    };

    public static LevelConfiguration Level42Production { get; } = new(
        ProgressionIndex: 41,
        DisplayedLevel: 42,
        BoardIndex: 9,
        PaletteIndex: 2,
        Definition: Level10Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level39Through43WaveSelection.OrdinaryEnemySupply(42),
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 42,
        Flipper = new(true, Level39Through43WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.PlayerRelativeFlipAwayFourAdvance,
        UsesLevel42RomWavePolicy = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level39Through43WaveSelection.StartingSpikeHeight,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level39Through43WaveSelection.MapPulsarThresholdToHostHeight(
                Level39Through43WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level39Through43WaveSelection.FixedPulsarMovementSpeed,
            Level39Through43WaveSelection.DeepSidePulsarMovementSpeed)
    };

    public static LevelConfiguration Level43Production { get; } = new(
        ProgressionIndex: 42,
        DisplayedLevel: 43,
        BoardIndex: 10,
        PaletteIndex: 2,
        Definition: Level11Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level39Through43WaveSelection.OrdinaryEnemySupply(43),
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 43,
        Flipper = new(true, Level39Through43WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level11Repeating24,
        UsesLevel43RomWavePolicy = true,
        SuppressInterimSpikerGrowthRetreat = true,
        CycleSpikerThroughUnselectedLanes = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level39Through43WaveSelection.StartingSpikeHeight,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level39Through43WaveSelection.MapPulsarThresholdToHostHeight(
                Level39Through43WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level39Through43WaveSelection.FixedPulsarMovementSpeed,
            Level39Through43WaveSelection.DeepSidePulsarMovementSpeed)
    };

    // Levels 44-48 use the repeating 16-shape cycle: each level explicitly reuses
    // the first cycle owner whose canonical shape is still the effective production definition.
    public static LevelConfiguration Level44Production { get; } = new(
        ProgressionIndex: 43,
        DisplayedLevel: 44,
        BoardIndex: 11,
        PaletteIndex: 2,
        Definition: Level12Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level44Through48WaveSelection.OrdinaryEnemySupply(44),
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 44,
        Flipper = new(true, Level44Through48WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level12ConstantFlip,
        UsesLevel44RomWavePolicy = true,
        SuppressInterimSpikerGrowthRetreat = true,
        CycleSpikerThroughUnselectedLanes = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level44Through48WaveSelection.StartingSpikeHeight,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level44Through48WaveSelection.MapPulsarThresholdToHostHeight(
                Level44Through48WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level44Through48WaveSelection.FixedPulsarMovementSpeed,
            Level44Through48WaveSelection.DeepSidePulsarMovementSpeed)
    };

    public static LevelConfiguration Level45Production { get; } = new(
        ProgressionIndex: 44,
        DisplayedLevel: 45,
        BoardIndex: 12,
        PaletteIndex: 2,
        Definition: Level13Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level44Through48WaveSelection.OrdinaryEnemySupply(45),
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 45,
        Flipper = new(true, Level44Through48WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level9SpikeSensitive,
        UsesLevel45RomWavePolicy = true,
        SuppressInterimSpikerGrowthRetreat = true,
        CycleSpikerThroughUnselectedLanes = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level44Through48WaveSelection.StartingSpikeHeight,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level44Through48WaveSelection.MapPulsarThresholdToHostHeight(
                Level44Through48WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level44Through48WaveSelection.FixedPulsarMovementSpeed,
            Level44Through48WaveSelection.DeepSidePulsarMovementSpeed)
    };

    public static LevelConfiguration Level46Production { get; } = new(
        ProgressionIndex: 45,
        DisplayedLevel: 46,
        BoardIndex: 13,
        PaletteIndex: 2,
        Definition: Level14Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level44Through48WaveSelection.OrdinaryEnemySupply(46),
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 46,
        Flipper = new(true, Level44Through48WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Existing,
        UsesLevel46RomWavePolicy = true,
        SuppressInterimSpikerGrowthRetreat = true,
        CycleSpikerThroughUnselectedLanes = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level44Through48WaveSelection.StartingSpikeHeight,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level44Through48WaveSelection.MapPulsarThresholdToHostHeight(
                Level44Through48WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level44Through48WaveSelection.FixedPulsarMovementSpeed,
            Level44Through48WaveSelection.DeepSidePulsarMovementSpeed)
    };

    public static LevelConfiguration Level47Production { get; } = new(
        ProgressionIndex: 46,
        DisplayedLevel: 47,
        BoardIndex: 14,
        PaletteIndex: 2,
        Definition: Level15Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level44Through48WaveSelection.OrdinaryEnemySupply(47),
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 15).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 47,
        Flipper = new(true, Level44Through48WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level11Repeating24,
        UsesLevel47RomWavePolicy = true,
        SuppressInterimSpikerGrowthRetreat = true,
        CycleSpikerThroughUnselectedLanes = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level44Through48WaveSelection.StartingSpikeHeight,
        PreservesCargoIdentityOnDeath = true,
        PulsarMovement = new(
            Level44Through48WaveSelection.MapPulsarThresholdToHostHeight(
                Level44Through48WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level44Through48WaveSelection.FixedPulsarMovementSpeed,
            Level44Through48WaveSelection.DeepSidePulsarMovementSpeed)
    };

    public static LevelConfiguration Level48Production { get; } = new(
        ProgressionIndex: 47,
        DisplayedLevel: 48,
        BoardIndex: 15,
        PaletteIndex: 2,
        Definition: Level16Production.Definition,
        Depth: Level.Depth,
        Position: Level.Position,
        InitialPlayerLane: 7,
        InitialPlayerLanePosition: 0.5f,
        EnemySupply: Level44Through48WaveSelection.OrdinaryEnemySupply(48),
        InitialActiveEggCount: 4,
        ReserveReleaseIntervalTicks: 50,
        MaximumActiveEggs: 4,
        MaximumApproachingEggs: 2,
        HatchSelectionIntervalTicks: 50,
        SpawnLaneSequence: Array.AsReadOnly(Enumerable.Range(0, 16).ToArray()),
        EggDirectionSequence: Array.AsReadOnly(new[] { 1, -1 }),
        ExitPolicy: LevelExitPolicy.Standard,
        NormalEnemyComposition: LevelEnemyComposition.FlippersTankersAndSpikers)
    {
        EffectiveGameplayParameterLevelOverride = 48,
        Flipper = new(true, Level44Through48WaveSelection.MediumFlipperTankerSpeed, 8, 21, 24),
        FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
        BelowRimFlipperProgram = BelowRimFlipperProgram.Level16Repeating24,
        UsesLevel48RomWavePolicy = true,
        SuppressInterimSpikerGrowthRetreat = true,
        CycleSpikerThroughUnselectedLanes = true,
        AllowsOrdinaryFlipperSelection = false,
        ProgrammedFlipperInitialDirection = 1,
        StartingSpikeHeight = Level44Through48WaveSelection.StartingSpikeHeight,
        PreservesCargoIdentityOnDeath = true,
        RomFlipperLaneAngles = Level16Production.RomFlipperLaneAngles,
        PulsarMovement = new(
            Level44Through48WaveSelection.MapPulsarThresholdToHostHeight(
                Level44Through48WaveSelection.PulsarThresholdRaw, Level.Depth),
            Level44Through48WaveSelection.FixedPulsarMovementSpeed,
            Level44Through48WaveSelection.DeepSidePulsarMovementSpeed)
    };

    internal static readonly IReadOnlyList<LevelConfiguration>
        Level49Through64ProductionLevels =
            Array.AsReadOnly(Enumerable.Range(49, 16)
                .Select(CreateLevel49Through64Production)
                .ToArray());

    public static LevelConfiguration Level49Production => Level49Through64ProductionLevels[0];
    public static LevelConfiguration Level50Production => Level49Through64ProductionLevels[1];
    public static LevelConfiguration Level51Production => Level49Through64ProductionLevels[2];
    public static LevelConfiguration Level52Production => Level49Through64ProductionLevels[3];
    public static LevelConfiguration Level53Production => Level49Through64ProductionLevels[4];
    public static LevelConfiguration Level54Production => Level49Through64ProductionLevels[5];
    public static LevelConfiguration Level55Production => Level49Through64ProductionLevels[6];
    public static LevelConfiguration Level56Production => Level49Through64ProductionLevels[7];
    public static LevelConfiguration Level57Production => Level49Through64ProductionLevels[8];
    public static LevelConfiguration Level58Production => Level49Through64ProductionLevels[9];
    public static LevelConfiguration Level59Production => Level49Through64ProductionLevels[10];
    public static LevelConfiguration Level60Production => Level49Through64ProductionLevels[11];
    public static LevelConfiguration Level61Production => Level49Through64ProductionLevels[12];
    public static LevelConfiguration Level62Production => Level49Through64ProductionLevels[13];
    public static LevelConfiguration Level63Production => Level49Through64ProductionLevels[14];
    public static LevelConfiguration Level64Production => Level49Through64ProductionLevels[15];

    internal static readonly IReadOnlyList<LevelConfiguration>
        Level65Through80ProductionLevels =
            Array.AsReadOnly(Enumerable.Range(65, 16)
                .Select(CreateLevel65Through80Production)
                .ToArray());

    public static LevelConfiguration Level65Production => Level65Through80ProductionLevels[0];
    public static LevelConfiguration Level66Production => Level65Through80ProductionLevels[1];
    public static LevelConfiguration Level67Production => Level65Through80ProductionLevels[2];
    public static LevelConfiguration Level68Production => Level65Through80ProductionLevels[3];
    public static LevelConfiguration Level69Production => Level65Through80ProductionLevels[4];
    public static LevelConfiguration Level70Production => Level65Through80ProductionLevels[5];
    public static LevelConfiguration Level71Production => Level65Through80ProductionLevels[6];
    public static LevelConfiguration Level72Production => Level65Through80ProductionLevels[7];
    public static LevelConfiguration Level73Production => Level65Through80ProductionLevels[8];
    public static LevelConfiguration Level74Production => Level65Through80ProductionLevels[9];
    public static LevelConfiguration Level75Production => Level65Through80ProductionLevels[10];
    public static LevelConfiguration Level76Production => Level65Through80ProductionLevels[11];
    public static LevelConfiguration Level77Production => Level65Through80ProductionLevels[12];
    public static LevelConfiguration Level78Production => Level65Through80ProductionLevels[13];
    public static LevelConfiguration Level79Production => Level65Through80ProductionLevels[14];
    public static LevelConfiguration Level80Production => Level65Through80ProductionLevels[15];

    internal static readonly IReadOnlyList<LevelConfiguration>
        Level81Through96ProductionLevels =
            Array.AsReadOnly(Enumerable.Range(81, 16)
                .Select(CreateLevel81Through96Production)
                .ToArray());

    public static LevelConfiguration Level81Production => Level81Through96ProductionLevels[0];
    public static LevelConfiguration Level82Production => Level81Through96ProductionLevels[1];
    public static LevelConfiguration Level83Production => Level81Through96ProductionLevels[2];
    public static LevelConfiguration Level84Production => Level81Through96ProductionLevels[3];
    public static LevelConfiguration Level85Production => Level81Through96ProductionLevels[4];
    public static LevelConfiguration Level86Production => Level81Through96ProductionLevels[5];
    public static LevelConfiguration Level87Production => Level81Through96ProductionLevels[6];
    public static LevelConfiguration Level88Production => Level81Through96ProductionLevels[7];
    public static LevelConfiguration Level89Production => Level81Through96ProductionLevels[8];
    public static LevelConfiguration Level90Production => Level81Through96ProductionLevels[9];
    public static LevelConfiguration Level91Production => Level81Through96ProductionLevels[10];
    public static LevelConfiguration Level92Production => Level81Through96ProductionLevels[11];
    public static LevelConfiguration Level93Production => Level81Through96ProductionLevels[12];
    public static LevelConfiguration Level94Production => Level81Through96ProductionLevels[13];
    public static LevelConfiguration Level95Production => Level81Through96ProductionLevels[14];
    public static LevelConfiguration Level96Production => Level81Through96ProductionLevels[15];

    public static LevelConfiguration Level97Production { get; } =
        Level81Production with
        {
            ProgressionIndex = 96,
            DisplayedLevel = 97,
            BoardIndex = 0,
            PaletteIndex = 5,
            EffectiveGameplayParameterLevelOverride = 81
        };

    public static LevelConfiguration Level98Production { get; } =
        Level82Production with
        {
            ProgressionIndex = 97,
            DisplayedLevel = 98,
            BoardIndex = 1,
            PaletteIndex = 5,
            EffectiveGameplayParameterLevelOverride = 82
        };

    public static LevelConfiguration Level99Production { get; } =
        Level81Production with
        {
            ProgressionIndex = 98,
            DisplayedLevel = 99,
            BoardIndex = 0,
            PaletteIndex = 5,
            EffectiveGameplayParameterLevelOverride = 81,
            IsTerminalLevel99 = true
        };

    private static LevelConfiguration CreateLevel49Through64Production(int displayedLevel)
    {
        int canonicalLevel = ((displayedLevel - 1) % 16) + 1;
        LevelConfiguration shape = canonicalLevel switch
        {
            1 => Level1,
            2 => Level2Square,
            3 => Level3Mixed,
            4 => Level4Candidate,
            5 => Level5Production,
            6 => Level6Production,
            7 => Level7Production,
            8 => Level8Production,
            9 => Level9Production,
            10 => Level10Production,
            11 => Level11Production,
            12 => Level12Production,
            13 => Level13Production,
            14 => Level14Production,
            15 => Level15Production,
            16 => Level16Production,
            _ => throw new ArgumentOutOfRangeException(nameof(displayedLevel))
        };

        return Level44Production with
        {
            ProgressionIndex = displayedLevel - 1,
            DisplayedLevel = displayedLevel,
            BoardIndex = canonicalLevel - 1,
            PaletteIndex = 3,
            Definition = shape.Definition,
            InitialPlayerLane = shape.InitialPlayerLane,
            InitialPlayerLanePosition = shape.InitialPlayerLanePosition,
            EnemySupply =
                Level49Through64WaveSelection.OrdinaryEnemySupply(displayedLevel),
            SpawnLaneSequence = shape.SpawnLaneSequence,
            EggDirectionSequence = shape.EggDirectionSequence,
            EffectiveGameplayParameterLevelOverride = displayedLevel,
            Flipper = Level44Production.Flipper,
            FlipperPivotMode = shape.FlipperPivotMode,
            RomFlipperLaneAngles = shape.RomFlipperLaneAngles,
            BelowRimFlipperProgram = shape.BelowRimFlipperProgram,
            UsesLevel44RomWavePolicy = false,
            UsesLevel49RomWavePolicy = displayedLevel == 49,
            UsesLevel50RomWavePolicy = displayedLevel == 50,
            UsesLevel51RomWavePolicy = displayedLevel == 51,
            UsesLevel52RomWavePolicy = displayedLevel == 52,
            UsesLevel53RomWavePolicy = displayedLevel == 53,
            UsesLevel54RomWavePolicy = displayedLevel == 54,
            UsesLevel55RomWavePolicy = displayedLevel == 55,
            UsesLevel56RomWavePolicy = displayedLevel == 56,
            UsesLevel57RomWavePolicy = displayedLevel == 57,
            UsesLevel58RomWavePolicy = displayedLevel == 58,
            UsesLevel59RomWavePolicy = displayedLevel == 59,
            UsesLevel60RomWavePolicy = displayedLevel == 60,
            UsesLevel61RomWavePolicy = displayedLevel == 61,
            UsesLevel62RomWavePolicy = displayedLevel == 62,
            UsesLevel63RomWavePolicy = displayedLevel == 63,
            UsesLevel64RomWavePolicy = displayedLevel == 64,
            SuppressInterimSpikerGrowthRetreat = true,
            CycleSpikerThroughUnselectedLanes = true,
            AllowsOrdinaryFlipperSelection = false,
            ProgrammedFlipperInitialDirection = 1,
            StartingSpikeHeight =
                StartingSpikeHeightForDisplayedLevel(displayedLevel),
            PreservesCargoIdentityOnDeath = true,
            PulsarMovement = new(
                Level44Through48WaveSelection.MapPulsarThresholdToHostHeight(
                    Level44Through48WaveSelection.PulsarThresholdRaw, Level.Depth),
                Level44Through48WaveSelection.FixedPulsarMovementSpeed,
                Level44Through48WaveSelection.DeepSidePulsarMovementSpeed)
        };
    }

    private static LevelConfiguration CreateLevel65Through80Production(int displayedLevel)
    {
        int canonicalLevel = ((displayedLevel - 1) % 16) + 1;
        LevelConfiguration shape = canonicalLevel switch
        {
            1 => Level1,
            2 => Level2Square,
            3 => Level3Mixed,
            4 => Level4Candidate,
            5 => Level5Production,
            6 => Level6Production,
            7 => Level7Production,
            8 => Level8Production,
            9 => Level9Production,
            10 => Level10Production,
            11 => Level11Production,
            12 => Level12Production,
            13 => Level13Production,
            14 => Level14Production,
            15 => Level15Production,
            16 => Level16Production,
            _ => throw new ArgumentOutOfRangeException(nameof(displayedLevel))
        };

        float movementSpeed =
            Level65Through80WaveSelection.MediumFlipperTankerSpeed(displayedLevel);
        float fuseballSpeed =
            Level65Through80WaveSelection.MediumFuseballSpeed(displayedLevel);

        return Level44Production with
        {
            ProgressionIndex = displayedLevel - 1,
            DisplayedLevel = displayedLevel,
            BoardIndex = canonicalLevel - 1,
            PaletteIndex = 4,
            Definition = shape.Definition,
            InitialPlayerLane = shape.InitialPlayerLane,
            InitialPlayerLanePosition = shape.InitialPlayerLanePosition,
            EnemySupply =
                Level65Through80WaveSelection.OrdinaryEnemySupply(displayedLevel),
            SpawnLaneSequence = shape.SpawnLaneSequence,
            EggDirectionSequence = shape.EggDirectionSequence,
            EffectiveGameplayParameterLevelOverride = displayedLevel,
            Flipper = new(true, movementSpeed, 8, 21, 24),
            FlipperPivotMode = shape.FlipperPivotMode,
            RomFlipperLaneAngles = shape.RomFlipperLaneAngles,
            BelowRimFlipperProgram = shape.BelowRimFlipperProgram,
            UsesLevel44RomWavePolicy = false,
            UsesLevel49RomWavePolicy = false,
            UsesLevel65Through80RomWavePolicy = true,
            SuppressInterimSpikerGrowthRetreat = true,
            CycleSpikerThroughUnselectedLanes = true,
            AllowsOrdinaryFlipperSelection = false,
            ProgrammedFlipperInitialDirection = 1,
            StartingSpikeHeight =
                StartingSpikeHeightForDisplayedLevel(displayedLevel),
            PreservesCargoIdentityOnDeath = true,
            TankerMovementSpeed = movementSpeed,
            FuseballMovementSpeed = fuseballSpeed,
            PulseAccumulatorStep =
                Level65Through80WaveSelection.PulseAccumulatorStep,
            PulsarLaneFlipIntervalTicks =
                Level65Through80WaveSelection.PulsarLaneFlipIntervalTicks(displayedLevel),
            SuppressOrdinaryTubeWireframe = true,
            PulsarMovement = new(
                Level65Through80WaveSelection.MapPulsarThresholdToHostHeight(
                    Level65Through80WaveSelection.PulsarThresholdRaw, Level.Depth),
                Level65Through80WaveSelection.FixedPulsarMovementSpeed,
                movementSpeed)
        };
    }

    private static LevelConfiguration CreateLevel81Through96Production(int displayedLevel)
    {
        int canonicalLevel = ((displayedLevel - 1) % 16) + 1;
        LevelConfiguration shape = ResolveCanonicalShape(canonicalLevel);
        float movementSpeed =
            Level81Through99WaveSelection.MediumFlipperTankerSpeed(displayedLevel);
        float fuseballSpeed =
            Level81Through99WaveSelection.MediumFuseballSpeed(displayedLevel);

        return Level44Production with
        {
            ProgressionIndex = displayedLevel - 1,
            DisplayedLevel = displayedLevel,
            BoardIndex = canonicalLevel - 1,
            PaletteIndex = 5,
            Definition = shape.Definition,
            InitialPlayerLane = shape.InitialPlayerLane,
            InitialPlayerLanePosition = shape.InitialPlayerLanePosition,
            EnemySupply =
                Level81Through99WaveSelection.OrdinaryEnemySupply(displayedLevel),
            SpawnLaneSequence = shape.SpawnLaneSequence,
            EggDirectionSequence = shape.EggDirectionSequence,
            EffectiveGameplayParameterLevelOverride = displayedLevel,
            Flipper = new(true, movementSpeed, 8, 21, 24),
            FlipperPivotMode = shape.FlipperPivotMode,
            RomFlipperLaneAngles = shape.RomFlipperLaneAngles,
            BelowRimFlipperProgram = shape.BelowRimFlipperProgram,
            UsesLevel44RomWavePolicy = false,
            UsesLevel49RomWavePolicy = false,
            UsesLevel65Through80RomWavePolicy = false,
            UsesLevel81Through96RomWavePolicy = true,
            SuppressInterimSpikerGrowthRetreat = true,
            CycleSpikerThroughUnselectedLanes = true,
            AllowsOrdinaryFlipperSelection = false,
            ProgrammedFlipperInitialDirection = 1,
            StartingSpikeHeight =
                StartingSpikeHeightForDisplayedLevel(displayedLevel),
            PreservesCargoIdentityOnDeath = true,
            TankerMovementSpeed = movementSpeed,
            FuseballMovementSpeed = fuseballSpeed,
            PulseAccumulatorStep =
                Level81Through99WaveSelection.PulseAccumulatorStep,
            PulsarLaneFlipIntervalTicks =
                Level81Through99WaveSelection.PulsarLaneFlipIntervalTicks(displayedLevel),
            SuppressOrdinaryTubeWireframe = false,
            PulsarMovement = new(
                Level81Through99WaveSelection.MapPulsarThresholdToHostHeight(
                    Level81Through99WaveSelection.PulsarThresholdRaw, Level.Depth),
                Level81Through99WaveSelection.FixedPulsarMovementSpeed,
                movementSpeed)
        };
    }

    public static LevelConfiguration ResolveLevel99Configuration(
        Func<int, int, int> randomInclusive)
    {
        ArgumentNullException.ThrowIfNull(randomInclusive);
        int effectiveLevel =
            Level81Through99WaveSelection.SelectLevel99GameplayIdentity(randomInclusive);
        int tubeIndex =
            Level81Through99WaveSelection.SelectLevel99CanonicalTubeIndex(randomInclusive);
        LevelConfiguration selected =
            Level81Through96ProductionLevels[effectiveLevel - 81];
        LevelConfiguration tube = ResolveCanonicalShape(tubeIndex + 1);

        return selected with
        {
            ProgressionIndex = 98,
            DisplayedLevel = 99,
            BoardIndex = tubeIndex,
            PaletteIndex = 5,
            Definition = tube.Definition,
            InitialPlayerLane = tube.InitialPlayerLane,
            InitialPlayerLanePosition = tube.InitialPlayerLanePosition,
            SpawnLaneSequence = tube.SpawnLaneSequence,
            EggDirectionSequence = tube.EggDirectionSequence,
            FlipperPivotMode = tube.FlipperPivotMode,
            RomFlipperLaneAngles = tube.RomFlipperLaneAngles,
            BelowRimFlipperProgram = tube.BelowRimFlipperProgram,
            EffectiveGameplayParameterLevelOverride = effectiveLevel,
            IsTerminalLevel99 = true
        };
    }

    private static LevelConfiguration ResolveCanonicalShape(int canonicalLevel) =>
        canonicalLevel switch
        {
            1 => Level1,
            2 => Level2Square,
            3 => Level3Mixed,
            4 => Level4Candidate,
            5 => Level5Production,
            6 => Level6Production,
            7 => Level7Production,
            8 => Level8Production,
            9 => Level9Production,
            10 => Level10Production,
            11 => Level11Production,
            12 => Level12Production,
            13 => Level13Production,
            14 => Level14Production,
            15 => Level15Production,
            16 => Level16Production,
            _ => throw new ArgumentOutOfRangeException(
                nameof(canonicalLevel),
                canonicalLevel,
                "Canonical tube shapes are numbered 1 through 16.")
        };

}
