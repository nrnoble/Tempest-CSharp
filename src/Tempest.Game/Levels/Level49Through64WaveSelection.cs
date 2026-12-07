using Tempest.Game.Gameplay;

namespace Tempest.Game.Levels;

public static class Level49Through64WaveSelection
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
    public const int MaximumPhysicalEnemySlots =
        Level44Through48WaveSelection.MaximumPhysicalEnemySlots;

    public const byte ShotHoldoffRaw = Level44Through48WaveSelection.ShotHoldoffRaw;
    public const byte EnemyShotSpeedRaw = Level44Through48WaveSelection.EnemyShotSpeedRaw;
    public const byte DefaultEnemyShotLastSlotIndex =
        Level44Through48WaveSelection.DefaultEnemyShotLastSlotIndex;
    public const int DefaultMaximumActiveEnemyShots =
        Level44Through48WaveSelection.DefaultMaximumActiveEnemyShots;

    public const byte SpikerSpeedRaw = 0xD0;
    public const float MediumSpikerSpeed = 1.5f;

    public static int OrdinaryEnemySupply(int displayedLevel)
    {
        ValidateDisplayedLevel(displayedLevel);
        return displayedLevel - 18;
    }

    public static int HardEnemySupply(int displayedLevel)
    {
        int supply = OrdinaryEnemySupply(displayedLevel);
        return supply + (supply >> 3) + ((supply >> 2) & 1);
    }

    public static int MaximumTankersForLevel(int displayedLevel)
    {
        ValidateDisplayedLevel(displayedLevel);
        return MaximumTankers;
    }

    public static int MaximumPulsarsForLevel(int displayedLevel)
    {
        ValidateDisplayedLevel(displayedLevel);
        return MaximumPulsars;
    }

    public static int MaximumFuseballsForLevel(int displayedLevel)
    {
        ValidateDisplayedLevel(displayedLevel);
        return MaximumFuseballs;
    }

    public static IReadOnlyList<byte> TankerCargoTypeVector(int displayedLevel)
    {
        ValidateDisplayedLevel(displayedLevel);
        return Level44Through48WaveSelection.TankerCargoTypeVector(45);
    }

    public static IReadOnlyList<TankerCargoSpecies> SupportedTankerCargoSpecies(
        int displayedLevel)
    {
        ValidateDisplayedLevel(displayedLevel);
        return Level44Through48WaveSelection.SupportedTankerCargoSpecies(45);
    }

    public static Level3OriginalType? SelectOriginalType(
        Func<int, int, int> randomInclusive,
        int displayedLevel,
        int activeTankers,
        int activeSpikers,
        int activePulsars,
        int activeFuseballUnits,
        int activeFlipperUnits,
        int activeEnemyUnits)
    {
        ValidateDisplayedLevel(displayedLevel);
        return Level44Through48WaveSelection.SelectOriginalType(
            randomInclusive,
            displayedLevel,
            activeTankers,
            activeSpikers,
            activePulsars,
            activeFuseballUnits,
            activeFlipperUnits,
            activeEnemyUnits);
    }

    public static TankerCargoSpecies? SelectTankerCargoSpecies(
        Func<int, int, int> randomInclusive,
        int displayedLevel,
        int activeFlipperUnits,
        int activePulsarUnits,
        int activeFuseballUnits)
    {
        ValidateDisplayedLevel(displayedLevel);
        return Level44Through48WaveSelection.SelectTankerCargoSpecies(
            randomInclusive,
            displayedLevel,
            activeFlipperUnits,
            activePulsarUnits,
            activeFuseballUnits);
    }

    public static bool CanSelectTankerCargo(
        int displayedLevel,
        int activeFlipperUnits,
        int activePulsarUnits,
        int activeFuseballUnits)
    {
        ValidateDisplayedLevel(displayedLevel);
        return Level44Through48WaveSelection.CanSelectTankerCargo(
            45,
            activeFlipperUnits,
            activePulsarUnits,
            activeFuseballUnits);
    }

    public static bool CanAdmitOriginalType(Level3OriginalType type, int activeEnemyUnits) =>
        Level44Through48WaveSelection.CanAdmitOriginalType(type, activeEnemyUnits);

    public static bool CanAdmitCargo(int activeEnemyUnits) =>
        Level44Through48WaveSelection.CanAdmitCargo(activeEnemyUnits);

    public static int GetTankerCargoChildCapacity(int activeEnemyUnits) =>
        Level44Through48WaveSelection.GetTankerCargoChildCapacity(activeEnemyUnits);

    private static void ValidateDisplayedLevel(int displayedLevel)
    {
        if (displayedLevel is < 49 or > 64)
        {
            throw new ArgumentOutOfRangeException(
                nameof(displayedLevel),
                displayedLevel,
                "Levels 49-64 are the only levels configured by this policy.");
        }
    }
}
