using Tempest.Game.Gameplay;

namespace Tempest.Game.Levels;

public static class Level81Through99WaveSelection
{
    public const int MediumOrdinaryEnemySupply = 43;
    public const int HardOrdinaryEnemySupply = 48;
    public const int MinimumFlippers = 0;
    public const int MaximumFlippers = 5;
    public const int MinimumTankers = 1;
    public const int MaximumTankers = 3;
    public const int MinimumPulsars = 1;
    public const int MaximumPulsars = 3;
    public const int MinimumFuseballs = 1;
    public const int MaximumFuseballs = 3;
    public const int MinimumSpikers = 1;
    public const int MaximumSpikers = 1;
    public const int MaximumPhysicalEnemySlots = 6;

    public const byte ShotHoldoffRaw = 0x0A;
    public const byte EnemyShotSpeedRaw = 0xC0;
    public const byte DefaultEnemyShotLastSlotIndex = 0x03;
    public const int DefaultMaximumActiveEnemyShots = 4;
    public const byte SpikerSpeedRaw = 0xD0;
    public const float MediumSpikerSpeed = 1.5f;
    public const byte PulsarThresholdRaw = 0xC0;
    public const byte PulseAccumulatorStepRaw = 0x08;
    public const int PulseAccumulatorStep = PulseAccumulatorStepRaw;
    public const float FixedPulsarMovementSpeed = 1.375f;

    public static int OrdinaryEnemySupply(int displayedLevel)
    {
        ValidateDisplayedLevel(displayedLevel);
        return MediumOrdinaryEnemySupply;
    }

    public static int HardEnemySupply(int displayedLevel)
    {
        ValidateDisplayedLevel(displayedLevel);
        return HardOrdinaryEnemySupply;
    }

    public static float MediumFlipperTankerSpeed(int effectiveLevel)
    {
        ValidateEffectiveLevel(effectiveLevel);
        return effectiveLevel % 2 == 1 ? 5.0f : 5.96875f;
    }

    public static float MediumFuseballSpeed(int effectiveLevel) =>
        MediumFlipperTankerSpeed(effectiveLevel) * 2f;

    public static float MediumEnemyBulletSpeed(int effectiveLevel) =>
        MediumFlipperTankerSpeed(effectiveLevel) + 2f;

    public static int PulsarLaneFlipIntervalTicks(int effectiveLevel)
    {
        ValidateEffectiveLevel(effectiveLevel);
        return effectiveLevel % 2 == 1 ? 10 : 20;
    }

    public static float MapPulsarThresholdToHostHeight(byte rawThreshold, float depth) =>
        Level44Through48WaveSelection.MapPulsarThresholdToHostHeight(rawThreshold, depth);

    public static IReadOnlyList<TankerCargoSpecies> SupportedTankerCargoSpecies(
        int effectiveLevel)
    {
        ValidateEffectiveLevel(effectiveLevel);
        return Level49Through64WaveSelection.SupportedTankerCargoSpecies(49);
    }

    public static TankerCargoSpecies? SelectTankerCargoSpecies(
        Func<int, int, int> randomInclusive,
        int effectiveLevel,
        int activeFlipperUnits,
        int activePulsarUnits,
        int activeFuseballUnits)
    {
        ValidateEffectiveLevel(effectiveLevel);
        return Level49Through64WaveSelection.SelectTankerCargoSpecies(
            randomInclusive,
            49,
            activeFlipperUnits,
            activePulsarUnits,
            activeFuseballUnits);
    }

    public static int SelectLevel99GameplayIdentity(Func<int, int, int> randomInclusive)
    {
        ArgumentNullException.ThrowIfNull(randomInclusive);
        return randomInclusive(81, 96);
    }

    public static int SelectLevel99CanonicalTubeIndex(Func<int, int, int> randomInclusive)
    {
        ArgumentNullException.ThrowIfNull(randomInclusive);
        return randomInclusive(0, 15);
    }

    private static void ValidateDisplayedLevel(int displayedLevel)
    {
        if (displayedLevel is < 81 or > 99)
        {
            throw new ArgumentOutOfRangeException(
                nameof(displayedLevel),
                displayedLevel,
                "Levels 81-99 are the only levels configured by this policy.");
        }
    }

    private static void ValidateEffectiveLevel(int effectiveLevel)
    {
        if (effectiveLevel is < 81 or > 96)
        {
            throw new ArgumentOutOfRangeException(
                nameof(effectiveLevel),
                effectiveLevel,
                "Levels 81-96 are the effective gameplay identities for this policy.");
        }
    }
}
