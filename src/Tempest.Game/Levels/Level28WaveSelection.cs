using Tempest.Game.Gameplay;

namespace Tempest.Game.Levels;

// ROM-BACKED Level 28 medium/default parameter row.  This is a configuration
// seam: existing production actors and lifecycles implement the selected species.
public static class Level28WaveSelection
{
    public const int OrdinaryEnemySupply = 29;
    public const int MaximumPhysicalEnemySlots = 7;

    public const int MinimumFlippers = 0;
    public const int MaximumFlippers = 5;
    public const int MinimumTankers = 1;
    public const int MaximumTankers = 2;
    public const int MinimumSpikers = 1;
    public const int MaximumSpikers = 1;
    public const int MinimumPulsars = 1;
    public const int MaximumPulsars = 3;
    public const int MinimumFuseballs = 1;
    public const int MaximumFuseballs = 1;

    public const byte FlipperMovementProgram = 0x19;
    public const byte FlipperSpeedRaw = 0x92;
    public const byte SpikerSpeedRaw = 0xD8;
    public const byte StartingSpikeHeightRaw = 0xA8;
    public const byte TankerCargoTypeFirst = 0x03;
    public const byte TankerCargoTypeSecond = 0x01;
    public const byte ShotHoldoffRaw = 0x14;
    public const byte EnemyShotSpeedRaw = 0xC0;
    public const byte DefaultEnemyShotLastSlotIndex = 0x02;
    public const int DefaultMaximumActiveEnemyShots = 3;
    public const float MediumFlipperTankerSpeed = 3.5f;
    public const float MediumSpikerSpeed = 1.5625f;
    public const float MediumEnemyShotSpeed = 3f;

    public const byte PulsarThresholdRaw = 0xA0;
    public const byte PulsarPulseBeatRaw = 0x04;
    public const byte PulsarFlipRateRaw = 0x14;
    public const float FixedPulsarMovementSpeed = 1.375f;
    public const float DeepSidePulsarMovementSpeed = MediumFlipperTankerSpeed;
    public const bool MediumPulsarFiringEnabled = false;
    public const byte FuseballMovementFlagRaw = 0x40;
    public const byte FuseballMovementProbabilityRaw = 0xC0;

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
        int activeSpikers,
        int activePulsars,
        int activeFuseballs,
        int activeEnemyUnits,
        int activeFlipperUnitsIncludingLatentCargo)
    {
        ArgumentNullException.ThrowIfNull(randomInclusive);
        ArgumentOutOfRangeException.ThrowIfNegative(activeTankers);
        ArgumentOutOfRangeException.ThrowIfNegative(activeSpikers);
        ArgumentOutOfRangeException.ThrowIfNegative(activePulsars);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFuseballs);
        ArgumentOutOfRangeException.ThrowIfNegative(activeEnemyUnits);
        ArgumentOutOfRangeException.ThrowIfNegative(activeFlipperUnitsIncludingLatentCargo);

        List<Level3OriginalType> required = [];
        List<Level3OriginalType> available = [];

        if (activePulsars < MinimumPulsars &&
            CanAdmitOriginalType(Level3OriginalType.Pulsar, activeEnemyUnits))
            required.Add(Level3OriginalType.Pulsar);
        if (activeTankers < MinimumTankers &&
            CanAdmitOriginalType(Level3OriginalType.Tanker, activeEnemyUnits))
            required.Add(Level3OriginalType.Tanker);
        if (activeSpikers < MinimumSpikers &&
            CanAdmitOriginalType(Level3OriginalType.Spiker, activeEnemyUnits))
            required.Add(Level3OriginalType.Spiker);
        if (activeFuseballs < MinimumFuseballs &&
            CanAdmitOriginalType(Level3OriginalType.Fuseball, activeEnemyUnits))
            required.Add(Level3OriginalType.Fuseball);

        if (activeTankers < MaximumTankers &&
            activeFlipperUnitsIncludingLatentCargo + Tanker.CarriedFlipperCount <= MaximumFlippers &&
            CanAdmitOriginalType(Level3OriginalType.Tanker, activeEnemyUnits))
            available.Add(Level3OriginalType.Tanker);
        if (activePulsars < MaximumPulsars &&
            CanAdmitOriginalType(Level3OriginalType.Pulsar, activeEnemyUnits))
            available.Add(Level3OriginalType.Pulsar);
        if (activeSpikers < MaximumSpikers &&
            CanAdmitOriginalType(Level3OriginalType.Spiker, activeEnemyUnits))
            available.Add(Level3OriginalType.Spiker);
        if (activeFuseballs < MaximumFuseballs &&
            CanAdmitOriginalType(Level3OriginalType.Fuseball, activeEnemyUnits))
            available.Add(Level3OriginalType.Fuseball);

        IReadOnlyList<Level3OriginalType> choices = required.Count > 0 ? required : available;
        if (choices.Count == 0)
            return null;
        int selected = randomInclusive(0, choices.Count - 1);
        if ((uint)selected >= (uint)choices.Count)
            throw new InvalidOperationException("The Level 28 selector received an out-of-range choice.");
        return choices[selected];
    }

    public static bool CanAdmitOriginalType(Level3OriginalType type, int activeEnemyUnits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(activeEnemyUnits);
        if (type == Level3OriginalType.Flipper)
            return false;
        int additionalSlots = type == Level3OriginalType.Tanker ? 2 : 1;
        return activeEnemyUnits + additionalSlots <= MaximumPhysicalEnemySlots;
    }

    public static bool CanAdmitCargoFlipper(int activeEnemyUnits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(activeEnemyUnits);
        return activeEnemyUnits + 1 <= MaximumPhysicalEnemySlots;
    }
}
