using Tempest.Game.Gameplay;

namespace Tempest.Game.Levels;

public static class Level39Through43WaveSelection
{
    public const int MaximumPhysicalEnemySlots = 7;

    public const int MinimumFlippers = 0;
    public const int MaximumFlippers = 5;
    public const int MinimumTankers = 1;
    public const int MaximumTankers = 2;
    public const int MaximumPossibleSpikers = 1;
    public const int MinimumPulsars = 1;
    public const int MinimumFuseballs = 1;

    public const byte ShotHoldoffRaw = 0x14;
    public const byte EnemyShotSpeedRaw = 0xC0;
    public const byte DefaultEnemyShotLastSlotIndex = 0x02;
    public const int DefaultMaximumActiveEnemyShots = DefaultEnemyShotLastSlotIndex + 1;

    public const byte PulsarThresholdRaw = 0xA0;
    public const byte PulsarPulseBeatRaw = 0x04;
    public const byte PulsarFlipRateRaw = 0x14;
    public const float FixedPulsarMovementSpeed = 1.375f;
    public const float MediumFlipperTankerSpeed = 3.09375f;
    public const float DeepSidePulsarMovementSpeed = MediumFlipperTankerSpeed;

    public const float StartingSpikeHeight = 20f;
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

    public static int OrdinaryEnemySupply(int displayedLevel) =>
        displayedLevel switch
        {
            39 or 40 => 31,
            41 or 42 or 43 => 35,
            44 or 45 or 46 or 47 or 48 =>
                Level44Through48WaveSelection.OrdinaryEnemySupply(displayedLevel),
            >= 49 and <= 64 =>
                Level49Through64WaveSelection.OrdinaryEnemySupply(displayedLevel),
            >= 65 and <= 80 =>
                Level65Through80WaveSelection.OrdinaryEnemySupply(displayedLevel),
            >= 81 and <= 99 =>
                Level81Through99WaveSelection.OrdinaryEnemySupply(displayedLevel),
            _ => throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Ordinary enemy supply is only configured for Levels 39-99.")
        };

    public static int MaximumPulsars(int displayedLevel) =>
        displayedLevel switch
        {
            39 => 3,
            40 or 41 or 42 or 43 => 5,
            44 or 45 or 46 or 47 or 48 =>
                Level44Through48WaveSelection.MaximumPulsars(displayedLevel),
            >= 49 and <= 64 =>
                Level49Through64WaveSelection.MaximumPulsarsForLevel(displayedLevel),
            >= 65 and <= 80 => Level65Through80WaveSelection.MaximumPulsars,
            >= 81 and <= 99 => Level81Through99WaveSelection.MaximumPulsars,
            _ => throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Pulsar maximum is only configured for Levels 39-99.")
        };

    public static int MaximumFuseballs(int displayedLevel) =>
        displayedLevel switch
        {
            39 => 5,
            40 or 41 or 42 or 43 => 3,
            44 or 45 or 46 or 47 or 48 =>
                Level44Through48WaveSelection.MaximumFuseballs(displayedLevel),
            >= 49 and <= 64 =>
                Level49Through64WaveSelection.MaximumFuseballsForLevel(displayedLevel),
            >= 65 and <= 80 => Level65Through80WaveSelection.MaximumFuseballs,
            >= 81 and <= 99 => Level81Through99WaveSelection.MaximumFuseballs,
            _ => throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Fuseball maximum is only configured for Levels 39-99.")
        };

    public static int MaximumSpikers(int displayedLevel) =>
        displayedLevel switch
        {
            39 or 40 or 41 or 42 => 0,
            43 => 1,
            44 or 45 or 46 or 47 or 48 =>
                Level44Through48WaveSelection.MaximumSpikers,
            >= 49 and <= 64 => Level49Through64WaveSelection.MaximumSpikers,
            >= 65 and <= 80 => Level65Through80WaveSelection.MaximumSpikers,
            >= 81 and <= 99 => Level81Through99WaveSelection.MaximumSpikers,
            _ => throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Spiker maximum is only configured for Levels 39-99.")
        };

    public static int MinimumSpikers(int displayedLevel) =>
        displayedLevel switch
        {
            39 or 40 or 41 or 42 => 0,
            // Level 43 reuses Level 27's required-Spiker production semantics:
            // establish a Spiker before remaining species selection.
            43 => 1,
            44 or 45 or 46 or 47 or 48 =>
                Level44Through48WaveSelection.MinimumSpikers,
            >= 49 and <= 64 => Level49Through64WaveSelection.MinimumSpikers,
            >= 65 and <= 80 => Level65Through80WaveSelection.MinimumSpikers,
            >= 81 and <= 99 => Level81Through99WaveSelection.MinimumSpikers,
            _ => throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Spiker minimum is only configured for Levels 39-99.")
        };

    public static int MaximumTankersForLevel(int displayedLevel) =>
        displayedLevel switch
        {
            39 or 40 or 41 or 42 or 43 => MaximumTankers,
            44 or 45 or 46 or 47 or 48 =>
                Level44Through48WaveSelection.MaximumTankers(displayedLevel),
            >= 49 and <= 64 =>
                Level49Through64WaveSelection.MaximumTankersForLevel(displayedLevel),
            >= 65 and <= 80 => Level65Through80WaveSelection.MaximumTankers,
            >= 81 and <= 99 => Level81Through99WaveSelection.MaximumTankers,
            _ => throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Tanker maximum is only configured for Levels 39-99.")
        };

    private static readonly IReadOnlyList<byte> Level39Cargo =
        Array.AsReadOnly(new[] { (byte)0x01, (byte)0x01, (byte)0x03, (byte)0x03 });

    private static readonly IReadOnlyList<byte> Level40Through43Cargo =
        Array.AsReadOnly(new[] { (byte)0x01, (byte)0x01, (byte)0x02, (byte)0x03 });

    public static IReadOnlyList<byte> TankerCargoTypeVector(int displayedLevel) =>
        displayedLevel switch
        {
            39 => Level39Cargo,
            40 or 41 or 42 or 43 => Level40Through43Cargo,
            44 or 45 or 46 or 47 or 48 =>
                Level44Through48WaveSelection.TankerCargoTypeVector(displayedLevel),
            >= 49 and <= 64 =>
                Level49Through64WaveSelection.TankerCargoTypeVector(displayedLevel),
            >= 65 and <= 80 =>
                Array.AsReadOnly(new byte[] { 0x01, 0x01, 0x02, 0x03 }),
            >= 81 and <= 99 =>
                Level49Through64WaveSelection.TankerCargoTypeVector(49),
            _ => throw new ArgumentOutOfRangeException(
                nameof(displayedLevel), displayedLevel,
                "Tanker cargo is only configured for Levels 39-99.")
        };

    public static IReadOnlyList<TankerCargoSpecies> SupportedTankerCargoSpecies(
        int displayedLevel) =>
        Array.AsReadOnly(TankerCargoTypeVector(displayedLevel)
            .Select(ResolveTankerCargoSpecies)
            .Distinct()
            .ToArray());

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
        if (displayedLevel is >= 49 and <= 64)
        {
            return Level49Through64WaveSelection.SelectOriginalType(
                randomInclusive,
                displayedLevel,
                activeTankers,
                activeSpikers,
                activePulsars,
                activeFuseballUnits,
                activeFlipperUnits,
                activeEnemyUnits);
        }

        if (displayedLevel is >= 44 and <= 48)
        {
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

        ArgumentNullException.ThrowIfNull(randomInclusive);
        ArgumentOutOfRangeException.ThrowIfNegative(activeTankers);
        ArgumentOutOfRangeException.ThrowIfNegative(activeSpikers);
        ArgumentOutOfRangeException.ThrowIfNegative(activePulsars);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFuseballUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFlipperUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activeEnemyUnits);

        int maximumPulsars = MaximumPulsars(displayedLevel);
        int maximumFuseballs = MaximumFuseballs(displayedLevel);
        int maximumSpikers = MaximumSpikers(displayedLevel);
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
        if (activeSpikers < MinimumSpikers(displayedLevel) &&
            CanAdmitOriginalType(Level3OriginalType.Spiker, activeEnemyUnits))
            required.Add(Level3OriginalType.Spiker);

        if (activeTankers < MaximumTankersForLevel(displayedLevel) &&
            CanSelectTankerCargo(displayedLevel, activeFlipperUnits, activePulsars, activeFuseballUnits) &&
            CanAdmitOriginalType(Level3OriginalType.Tanker, activeEnemyUnits))
            available.Add(Level3OriginalType.Tanker);
        if (activePulsars < maximumPulsars &&
            CanAdmitOriginalType(Level3OriginalType.Pulsar, activeEnemyUnits))
            available.Add(Level3OriginalType.Pulsar);
        if (activeSpikers < maximumSpikers &&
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
                "The Levels 39-43 selector received an out-of-range choice.");
        return choices[selected];
    }

    public static TankerCargoSpecies? SelectTankerCargoSpecies(
        Func<int, int, int> randomInclusive,
        int displayedLevel,
        int activeFlipperUnits,
        int activePulsarUnits,
        int activeFuseballUnits)
    {
        if (displayedLevel is >= 49 and <= 64)
        {
            return Level49Through64WaveSelection.SelectTankerCargoSpecies(
                randomInclusive,
                displayedLevel,
                activeFlipperUnits,
                activePulsarUnits,
                activeFuseballUnits);
        }

        if (displayedLevel is >= 44 and <= 48)
        {
            return Level44Through48WaveSelection.SelectTankerCargoSpecies(
                randomInclusive,
                displayedLevel,
                activeFlipperUnits,
                activePulsarUnits,
                activeFuseballUnits);
        }

        ArgumentNullException.ThrowIfNull(randomInclusive);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFlipperUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activePulsarUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFuseballUnits);

        IReadOnlyList<byte> cargo = TankerCargoTypeVector(displayedLevel);
        int firstIndex = randomInclusive(0, cargo.Count - 1);
        if ((uint)firstIndex >= (uint)cargo.Count)
            throw new InvalidOperationException(
                "The Levels 39-43 Tanker cargo selector received an out-of-range start index.");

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
        int activeFuseballUnits) =>
        species switch
        {
            TankerCargoSpecies.Flipper =>
                activeFlipperUnits + Tanker.CarriedCargoUnitCount <= MaximumFlippers,
            TankerCargoSpecies.Pulsar =>
                activePulsarUnits + Tanker.CarriedCargoUnitCount <= MaximumPulsars(displayedLevel),
            TankerCargoSpecies.Fuseball =>
                activeFuseballUnits + Tanker.CarriedCargoUnitCount <= MaximumFuseballs(displayedLevel),
            _ => throw new ArgumentOutOfRangeException(nameof(species))
        };

    private static TankerCargoSpecies ResolveTankerCargoSpecies(byte cargoType) =>
        cargoType switch
        {
            0x01 => TankerCargoSpecies.Flipper,
            0x02 => TankerCargoSpecies.Pulsar,
            0x03 => TankerCargoSpecies.Fuseball,
            _ => throw new ArgumentOutOfRangeException(
                nameof(cargoType), cargoType,
                "The Levels 39-43 cargo vector contains an unsupported species.")
        };
}
