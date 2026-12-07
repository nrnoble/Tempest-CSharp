using Tempest.Game.Gameplay;

namespace Tempest.Game.Levels;

public static class Level44Through48WaveSelection
{
    public const int MaximumPhysicalEnemySlots = 7;
    public const int MinimumTankers = 1;
    public const int MaximumFlippers = 5;
    public const int MinimumPulsars = 1;
    public const int MinimumFuseballs = 1;
    public const int MaximumSpikers = 1;
    public const int MinimumSpikers = 1;

    public const byte SpikerSpeedRaw = 0xD8;
    public const float MediumSpikerSpeed = 1.5625f;

    public const byte ShotHoldoffRaw = 0x14;
    public const byte EnemyShotSpeedRaw = 0xC0;
    public const byte DefaultEnemyShotLastSlotIndex = 0x02;
    public const int DefaultMaximumActiveEnemyShots = DefaultEnemyShotLastSlotIndex + 1;

    public const byte PulsarThresholdRaw = 0xA0;
    public const float FixedPulsarMovementSpeed = 1.375f;
    public const float MediumFlipperTankerSpeed = 3.09375f;
    public const float DeepSidePulsarMovementSpeed = MediumFlipperTankerSpeed;

    public const float StartingSpikeHeight = 20f;
    public const byte PulsarRimAlongCoordinate = 0x10;
    public const byte PulsarDeepAlongCoordinate = 0xF2;

    private static readonly IReadOnlyList<byte> TankerCargo =
        Array.AsReadOnly(new[] { (byte)0x01, (byte)0x01, (byte)0x02, (byte)0x03 });

    public static int OrdinaryEnemySupply(int displayedLevel) =>
        displayedLevel switch
        {
            44 => 33,
            45 => 34,
            46 => 35,
            47 => 36,
            48 => 37,
            _ => throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Ordinary enemy supply is only configured for Levels 44-48.")
        };

    public static int HardEnemySupply(int displayedLevel) =>
        displayedLevel switch
        {
            44 => 37,
            45 => 38,
            46 => 39,
            47 => 41,
            48 => 42,
            _ => throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Hard enemy supply is only configured for Levels 44-48.")
        };

    public static int MaximumTankers(int displayedLevel) =>
        displayedLevel switch
        {
            44 => 2,
            45 or 46 or 47 or 48 => 3,
            >= 49 and <= 64 =>
                Level49Through64WaveSelection.MaximumTankersForLevel(displayedLevel),
            _ => throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Tanker maximum is only configured for Levels 44-64.")
        };

    public static int MaximumPulsars(int displayedLevel) =>
        displayedLevel is >= 49 and <= 64
            ? Level49Through64WaveSelection.MaximumPulsarsForLevel(displayedLevel)
            : displayedLevel is >= 44 and <= 48
                ? 3
                : throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Pulsar maximum is only configured for Levels 44-64.");

    public static int MaximumFuseballs(int displayedLevel) =>
        displayedLevel is >= 49 and <= 64
            ? Level49Through64WaveSelection.MaximumFuseballsForLevel(displayedLevel)
            : displayedLevel is >= 44 and <= 48
                ? 3
                : throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Fuseball maximum is only configured for Levels 44-64.");

    public static IReadOnlyList<byte> TankerCargoTypeVector(int displayedLevel) =>
        displayedLevel is >= 49 and <= 64
            ? Level49Through64WaveSelection.TankerCargoTypeVector(displayedLevel)
            : displayedLevel is >= 44 and <= 48
                ? TankerCargo
                : throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Tanker cargo is only configured for Levels 44-64.");

    public static IReadOnlyList<TankerCargoSpecies> SupportedTankerCargoSpecies(
        int displayedLevel) =>
        Array.AsReadOnly(TankerCargoTypeVector(displayedLevel)
            .Select(ResolveTankerCargoSpecies)
            .Distinct()
            .ToArray());

    public static float MapPulsarThresholdToHostHeight(byte rawThreshold, float depth)
    {
        if (!float.IsFinite(depth) || depth <= 0)
            throw new ArgumentOutOfRangeException(nameof(depth));
        if (rawThreshold < PulsarRimAlongCoordinate ||
            rawThreshold > PulsarDeepAlongCoordinate)
            throw new ArgumentOutOfRangeException(nameof(rawThreshold));

        return depth * (PulsarDeepAlongCoordinate - rawThreshold) /
            (PulsarDeepAlongCoordinate - PulsarRimAlongCoordinate);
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
        ArgumentNullException.ThrowIfNull(randomInclusive);
        ArgumentOutOfRangeException.ThrowIfNegative(activeTankers);
        ArgumentOutOfRangeException.ThrowIfNegative(activeSpikers);
        ArgumentOutOfRangeException.ThrowIfNegative(activePulsars);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFuseballUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFlipperUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activeEnemyUnits);

        int maximumPulsars = MaximumPulsars(displayedLevel);
        int maximumFuseballs = MaximumFuseballs(displayedLevel);
        List<Level3OriginalType> required = [];
        List<Level3OriginalType> available = [];

        if (activePulsars < MinimumPulsars &&
            CanAdmitOriginalType(Level3OriginalType.Pulsar, activeEnemyUnits))
            required.Add(Level3OriginalType.Pulsar);
        if (activeFuseballUnits < MinimumFuseballs &&
            activeFuseballUnits < maximumFuseballs &&
            CanAdmitOriginalType(Level3OriginalType.Fuseball, activeEnemyUnits))
            required.Add(Level3OriginalType.Fuseball);
        if (activeTankers < MinimumTankers &&
            CanSelectTankerCargo(displayedLevel, activeFlipperUnits, activePulsars, activeFuseballUnits) &&
            CanAdmitOriginalType(Level3OriginalType.Tanker, activeEnemyUnits))
            required.Add(Level3OriginalType.Tanker);
        if (activeSpikers < MinimumSpikers &&
            CanAdmitOriginalType(Level3OriginalType.Spiker, activeEnemyUnits))
            required.Add(Level3OriginalType.Spiker);

        if (activeTankers < MaximumTankers(displayedLevel) &&
            CanSelectTankerCargo(displayedLevel, activeFlipperUnits, activePulsars, activeFuseballUnits) &&
            CanAdmitOriginalType(Level3OriginalType.Tanker, activeEnemyUnits))
            available.Add(Level3OriginalType.Tanker);
        if (activePulsars < maximumPulsars &&
            CanAdmitOriginalType(Level3OriginalType.Pulsar, activeEnemyUnits))
            available.Add(Level3OriginalType.Pulsar);
        if (activeSpikers < MaximumSpikers &&
            CanAdmitOriginalType(Level3OriginalType.Spiker, activeEnemyUnits))
            available.Add(Level3OriginalType.Spiker);
        if (activeFuseballUnits < maximumFuseballs &&
            CanAdmitOriginalType(Level3OriginalType.Fuseball, activeEnemyUnits))
            available.Add(Level3OriginalType.Fuseball);

        IReadOnlyList<Level3OriginalType> choices = required.Count > 0 ? required : available;
        if (choices.Count == 0)
            return null;
        int selected = randomInclusive(0, choices.Count - 1);
        if ((uint)selected >= (uint)choices.Count)
            throw new InvalidOperationException(
                "The Levels 44-64 selector received an out-of-range choice.");
        return choices[selected];
    }

    public static TankerCargoSpecies? SelectTankerCargoSpecies(
        Func<int, int, int> randomInclusive,
        int displayedLevel,
        int activeFlipperUnits,
        int activePulsarUnits,
        int activeFuseballUnits)
    {
        ArgumentNullException.ThrowIfNull(randomInclusive);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFlipperUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activePulsarUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFuseballUnits);

        IReadOnlyList<byte> cargo = TankerCargoTypeVector(displayedLevel);
        int firstIndex = randomInclusive(0, cargo.Count - 1);
        if ((uint)firstIndex >= (uint)cargo.Count)
            throw new InvalidOperationException(
                "The Levels 44-64 Tanker cargo selector received an out-of-range start index.");

        for (int offset = 0; offset < cargo.Count; offset++)
        {
            int index = (firstIndex + offset) % cargo.Count;
            TankerCargoSpecies species = ResolveTankerCargoSpecies(cargo[index]);
            if (CanAdmitCargoSpecies(
                species, displayedLevel, activeFlipperUnits,
                activePulsarUnits, activeFuseballUnits))
                return species;
        }

        return null;
    }

    public static bool CanSelectTankerCargo(
        int displayedLevel,
        int activeFlipperUnits,
        int activePulsarUnits,
        int activeFuseballUnits) =>
        CanAdmitCargoSpecies(TankerCargoSpecies.Flipper, displayedLevel,
            activeFlipperUnits, activePulsarUnits, activeFuseballUnits) ||
        CanAdmitCargoSpecies(TankerCargoSpecies.Pulsar, displayedLevel,
            activeFlipperUnits, activePulsarUnits, activeFuseballUnits) ||
        CanAdmitCargoSpecies(TankerCargoSpecies.Fuseball, displayedLevel,
            activeFlipperUnits, activePulsarUnits, activeFuseballUnits);

    public static bool CanAdmitOriginalType(Level3OriginalType type, int activeEnemyUnits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(activeEnemyUnits);
        int additionalSlots = type switch
        {
            Level3OriginalType.Tanker => Tanker.CarriedCargoUnitCount,
            Level3OriginalType.Spiker or Level3OriginalType.Pulsar or
                Level3OriginalType.Fuseball => 1,
            _ => 0
        };
        return additionalSlots > 0 &&
            activeEnemyUnits + additionalSlots <= MaximumPhysicalEnemySlots;
    }

    public static bool CanAdmitCargo(int activeEnemyUnits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(activeEnemyUnits);
        return activeEnemyUnits + 1 <= MaximumPhysicalEnemySlots;
    }

    public static int GetTankerCargoChildCapacity(int activeEnemyUnits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(activeEnemyUnits);
        return Math.Clamp(
            MaximumPhysicalEnemySlots - activeEnemyUnits,
            0,
            Tanker.CarriedCargoUnitCount);
    }

    private static bool CanAdmitCargoSpecies(
        TankerCargoSpecies species,
        int displayedLevel,
        int activeFlipperUnits,
        int activePulsarUnits,
        int activeFuseballUnits) => species switch
    {
        TankerCargoSpecies.Flipper =>
            activeFlipperUnits < MaximumFlippers,
        TankerCargoSpecies.Pulsar =>
            activePulsarUnits < MaximumPulsars(displayedLevel),
        TankerCargoSpecies.Fuseball =>
            activeFuseballUnits < MaximumFuseballs(displayedLevel),
        _ => false
    };

    private static TankerCargoSpecies ResolveTankerCargoSpecies(byte cargoType) =>
        cargoType switch
        {
            0x01 => TankerCargoSpecies.Flipper,
            0x02 => TankerCargoSpecies.Pulsar,
            0x03 => TankerCargoSpecies.Fuseball,
            _ => throw new InvalidOperationException(
                $"Unsupported Levels 44-64 Tanker cargo type $0x{cargoType:X2}.")
        };
}
