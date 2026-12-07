using Tempest.Game.Gameplay;

namespace Tempest.Game.Levels;

public static class Level65Through80WaveSelection
{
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
        return displayedLevel - 30;
    }

    public static int HardEnemySupply(int displayedLevel)
    {
        int supply = OrdinaryEnemySupply(displayedLevel);
        return supply + (supply >> 3) + ((supply >> 2) & 1);
    }

    public static float MediumFlipperTankerSpeed(int displayedLevel)
    {
        ValidateDisplayedLevel(displayedLevel);
        return displayedLevel % 2 == 1 ? 5.0f : 5.96875f;
    }

    public static float MediumFuseballSpeed(int displayedLevel) =>
        MediumFlipperTankerSpeed(displayedLevel) * 2f;

    public static float MediumEnemyBulletSpeed(int displayedLevel) =>
        MediumFlipperTankerSpeed(displayedLevel) + 2f;

    public static int PulsarLaneFlipIntervalTicks(int displayedLevel)
    {
        ValidateDisplayedLevel(displayedLevel);
        return displayedLevel % 2 == 1 ? 10 : 20;
    }

    public static float MapPulsarThresholdToHostHeight(byte rawThreshold, float depth) =>
        Level44Through48WaveSelection.MapPulsarThresholdToHostHeight(rawThreshold, depth);

    public static IReadOnlyList<TankerCargoSpecies> SupportedTankerCargoSpecies(
        int displayedLevel)
    {
        ValidateDisplayedLevel(displayedLevel);
        return Level49Through64WaveSelection.SupportedTankerCargoSpecies(49);
    }

    public static TankerCargoSpecies? SelectTankerCargoSpecies(
        Func<int, int, int> randomInclusive,
        int displayedLevel,
        int activeFlipperUnits,
        int activePulsarUnits,
        int activeFuseballUnits)
    {
        ValidateDisplayedLevel(displayedLevel);
        return Level49Through64WaveSelection.SelectTankerCargoSpecies(
            randomInclusive,
            49,
            activeFlipperUnits,
            activePulsarUnits,
            activeFuseballUnits);
    }

    public static bool CanAdmitOriginalType(
        Level3OriginalType type,
        int activeEnemyUnits) =>
        Level49Through64WaveSelection.CanAdmitOriginalType(type, activeEnemyUnits);

    public static bool CanAdmitCargo(int activeEnemyUnits) =>
        Level49Through64WaveSelection.CanAdmitCargo(activeEnemyUnits);

    private static void ValidateDisplayedLevel(int displayedLevel)
    {
        if (displayedLevel is < 65 or > 80)
        {
            throw new ArgumentOutOfRangeException(
                nameof(displayedLevel),
                displayedLevel,
                "Levels 65-80 are the only levels configured by this policy.");
        }
    }
}
