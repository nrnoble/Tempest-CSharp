using Tempest.Game.Gameplay;

namespace Tempest.Game.Levels;

public static class Level36Through38WaveSelection
{
    public const int OrdinaryEnemySupply = 31;
    public const int MaximumPhysicalEnemySlots = 7;

    public const int MinimumFlippers = 0;
    public const int MaximumFlippers = 3;
    public const int MinimumTankers = 1;
    public const int MaximumTankers = 2;
    public const int MinimumSpikers = 0;
    public const int MaximumSpikers = 0;
    public const int MinimumPulsars = 1;
    public const int MaximumPulsars = 3;
    public const int MinimumFuseballs = 1;
    public const int MaximumFuseballs = 5;

    public const byte FlipperTankerSpeedRaw = 0x94;
    public const float MediumFlipperTankerSpeed = 3.09375f;
    public const byte ShotHoldoffRaw = 0x14;
    public const byte EnemyShotSpeedRaw = 0xC0;
    public const byte DefaultEnemyShotLastSlotIndex = 0x02;
    public const int DefaultMaximumActiveEnemyShots = DefaultEnemyShotLastSlotIndex + 1;

    public const byte PulsarThresholdRaw = 0xA0;
    public const byte PulsarPulseBeatRaw = 0x04;
    public const byte PulsarFlipRateRaw = 0x14;
    public const float FixedPulsarMovementSpeed = 1.375f;
    public const float DeepSidePulsarMovementSpeed = MediumFlipperTankerSpeed;
    public const bool MediumPulsarFiringEnabled = false;

    public const byte FuseballMovementFlagRaw = 0x40;
    public const byte FuseballMovementProbabilityRaw = 0xC0;

    public const byte TankerCargoTypeFirst = 0x01;
    public const byte TankerCargoTypeSecond = 0x01;
    public const byte TankerCargoTypeThird = 0x02;
    public const byte TankerCargoTypeFourth = 0x03;

    private static readonly IReadOnlyList<byte> CargoTypeVector =
        Array.AsReadOnly(new[]
        {
            TankerCargoTypeFirst,
            TankerCargoTypeSecond,
            TankerCargoTypeThird,
            TankerCargoTypeFourth
        });

    public static IReadOnlyList<byte> TankerCargoTypeVector => CargoTypeVector;

    public static IReadOnlyList<TankerCargoSpecies> SupportedTankerCargoSpecies { get; } =
        Array.AsReadOnly(CargoTypeVector
            .Select(ResolveTankerCargoSpecies)
            .Distinct()
            .ToArray());

    public const byte PulsarRimAlongCoordinate = 0x10;
    public const byte PulsarDeepAlongCoordinate = 0xF2;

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
        int activeTankers,
        int activePulsars,
        int activeFuseballUnits,
        int activeFlipperUnits,
        int activeEnemyUnits)
    {
        ArgumentNullException.ThrowIfNull(randomInclusive);
        ArgumentOutOfRangeException.ThrowIfNegative(activeTankers);
        ArgumentOutOfRangeException.ThrowIfNegative(activePulsars);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFuseballUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFlipperUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activeEnemyUnits);

        List<Level3OriginalType> required = [];
        List<Level3OriginalType> available = [];

        if (activePulsars < MinimumPulsars &&
            CanAdmitOriginalType(Level3OriginalType.Pulsar, activeEnemyUnits))
            required.Add(Level3OriginalType.Pulsar);
        if (activeFuseballUnits < MinimumFuseballs &&
            activeFuseballUnits < MaximumFuseballs &&
            CanAdmitOriginalType(Level3OriginalType.Fuseball, activeEnemyUnits))
            required.Add(Level3OriginalType.Fuseball);
        if (activeTankers < MinimumTankers &&
            CanSelectTankerCargo(activeFlipperUnits, activePulsars, activeFuseballUnits) &&
            CanAdmitOriginalType(Level3OriginalType.Tanker, activeEnemyUnits))
            required.Add(Level3OriginalType.Tanker);

        if (activeTankers < MaximumTankers &&
            CanSelectTankerCargo(activeFlipperUnits, activePulsars, activeFuseballUnits) &&
            CanAdmitOriginalType(Level3OriginalType.Tanker, activeEnemyUnits))
            available.Add(Level3OriginalType.Tanker);
        if (activePulsars < MaximumPulsars &&
            CanAdmitOriginalType(Level3OriginalType.Pulsar, activeEnemyUnits))
            available.Add(Level3OriginalType.Pulsar);
        if (activeFuseballUnits < MaximumFuseballs &&
            CanAdmitOriginalType(Level3OriginalType.Fuseball, activeEnemyUnits))
            available.Add(Level3OriginalType.Fuseball);

        IReadOnlyList<Level3OriginalType> choices = required.Count > 0 ? required : available;
        if (choices.Count == 0)
            return null;
        int selected = randomInclusive(0, choices.Count - 1);
        if ((uint)selected >= (uint)choices.Count)
            throw new InvalidOperationException(
                "The Levels 36-38 selector received an out-of-range choice.");
        return choices[selected];
    }

    public static TankerCargoSpecies? SelectTankerCargoSpecies(
        Func<int, int, int> randomInclusive,
        int activeFlipperUnits,
        int activePulsarUnits,
        int activeFuseballUnits)
    {
        ArgumentNullException.ThrowIfNull(randomInclusive);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFlipperUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activePulsarUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFuseballUnits);

        int firstIndex = randomInclusive(0, CargoTypeVector.Count - 1);
        if ((uint)firstIndex >= (uint)CargoTypeVector.Count)
            throw new InvalidOperationException(
                "The Levels 36-38 Tanker cargo selector received an out-of-range start index.");

        for (int offset = 0; offset < CargoTypeVector.Count; offset++)
        {
            int index = (firstIndex + offset) % CargoTypeVector.Count;
            TankerCargoSpecies species = ResolveTankerCargoSpecies(CargoTypeVector[index]);
            if (CanAdmitCargoSpecies(
                species, activeFlipperUnits, activePulsarUnits, activeFuseballUnits))
                return species;
        }

        return null;
    }

    public static bool CanSelectTankerCargo(
        int activeFlipperUnits, int activePulsarUnits, int activeFuseballUnits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(activeFlipperUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activePulsarUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFuseballUnits);
        return CanAdmitCargoSpecies(TankerCargoSpecies.Flipper,
                activeFlipperUnits, activePulsarUnits, activeFuseballUnits) ||
            CanAdmitCargoSpecies(TankerCargoSpecies.Pulsar,
                activeFlipperUnits, activePulsarUnits, activeFuseballUnits) ||
            CanAdmitCargoSpecies(TankerCargoSpecies.Fuseball,
                activeFlipperUnits, activePulsarUnits, activeFuseballUnits);
    }

    public static bool CanAdmitOriginalType(Level3OriginalType type, int activeEnemyUnits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(activeEnemyUnits);
        int additionalSlots = type switch
        {
            Level3OriginalType.Tanker => Tanker.CarriedCargoUnitCount,
            Level3OriginalType.Pulsar or Level3OriginalType.Fuseball => 1,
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
        int activeFlipperUnits,
        int activePulsarUnits,
        int activeFuseballUnits) =>
        species switch
        {
            TankerCargoSpecies.Flipper =>
                activeFlipperUnits + Tanker.CarriedCargoUnitCount <= MaximumFlippers,
            TankerCargoSpecies.Pulsar =>
                activePulsarUnits + Tanker.CarriedCargoUnitCount <= MaximumPulsars,
            TankerCargoSpecies.Fuseball =>
                activeFuseballUnits + Tanker.CarriedCargoUnitCount <= MaximumFuseballs,
            _ => throw new ArgumentOutOfRangeException(nameof(species))
        };

    private static TankerCargoSpecies ResolveTankerCargoSpecies(byte cargoType) =>
        cargoType switch
        {
            0x01 => TankerCargoSpecies.Flipper,
            0x02 => TankerCargoSpecies.Pulsar,
            0x03 => TankerCargoSpecies.Fuseball,
            _ => throw new ArgumentOutOfRangeException(nameof(cargoType), cargoType,
                "The Levels 36-38 cargo vector contains an unsupported species.")
        };
}
