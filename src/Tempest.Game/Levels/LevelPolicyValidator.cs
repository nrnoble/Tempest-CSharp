using System.Reflection;
using Tempest.Game.Gameplay;

namespace Tempest.Game.Levels;

public readonly record struct LevelPolicyCapability(
    int DisplayedLevel,
    int EffectiveGameplayParameterLevel,
    string? PrimaryRomWavePolicy,
    IReadOnlyList<string> PrimaryRomWavePolicies,
    int? EffectiveWaveSelectionLevel,
    int OrdinaryEnemySupply,
    int? MaximumActiveEnemies,
    int? MaximumPhysicalEnemySlots,
    int? MinimumFlippers,
    int? MaximumFlippers,
    int? MinimumTankers,
    int? MaximumTankers,
    int? MinimumSpikers,
    int? MaximumSpikers,
    int? MinimumPulsars,
    int? MaximumPulsars,
    int? MinimumFuseballs,
    int? MaximumFuseballs,
    IReadOnlyList<byte> TankerCargoTypes,
    IReadOnlyList<TankerCargoSpecies> TankerCargoSpecies,
    FlipperPivotGeometry FlipperPivotMode,
    BelowRimFlipperProgram BelowRimFlipperProgram,
    bool HasRomFlipperLaneAngles,
    int? RomFlipperLaneAngleCount,
    bool UsesLevel11ParameterBaseline,
    bool UsesLevel16FlipperCargoReuse,
    bool UsesGenericRomDeathReconstruction,
    bool PreservesCargoIdentityOnDeath,
    int CanonicalPresentationOwner,
    int ShapeRow,
    int PaletteCycleIndex,
    int FlipperShotHoldoffTicks,
    int MaximumActiveEnemyShots,
    float EnemyBulletMovementSpeed,
    bool IsTerminal);

public readonly record struct LevelPolicyIssue(
    int DisplayedLevel,
    string Invariant,
    string Detail);

public static class LevelPolicyValidator
{
    public static IReadOnlyList<LevelPolicyCapability> InventoryProductionCapabilities()
    {
        List<LevelPolicyCapability> capabilities = new(64);
        LevelConfiguration? current = LevelConfiguration.Level1;

        while (current is not null)
        {
            capabilities.Add(CreateCapability(current));
            current = LevelProgression.GetNextProductionLevel(current);
        }

        return capabilities;
    }

    public static IReadOnlyList<LevelPolicyIssue> ValidateProduction()
    {
        List<LevelPolicyIssue> issues = new();
        List<LevelConfiguration> configurations = new(64);
        LevelConfiguration? current = LevelConfiguration.Level1;

        while (current is not null)
        {
            configurations.Add(current);
            current = LevelProgression.GetNextProductionLevel(current);
        }

        ValidateConfigurations(configurations, issues);

        LevelConfiguration last = configurations[^1];
        if (last.DisplayedLevel != 99)
        {
            issues.Add(new LevelPolicyIssue(
                last.DisplayedLevel,
                "Production terminal boundary",
                $"Expected the candidate terminal displayed level 99, but found {last.DisplayedLevel}."));
        }

        return issues;
    }

    public static IReadOnlyList<LevelPolicyIssue> ValidateLevel(LevelConfiguration configuration)
    {
        List<LevelPolicyIssue> issues = new();
        ValidateLevel(configuration, issues);
        return issues;
    }

    public static LevelPolicyCapability Inventory(LevelConfiguration configuration) =>
        CreateCapability(configuration);

    private static void ValidateConfigurations(
        IReadOnlyList<LevelConfiguration> configurations,
        List<LevelPolicyIssue> issues)
    {
        HashSet<int> displayedLevels = new();
        for (int index = 0; index < configurations.Count; index++)
        {
            LevelConfiguration configuration = configurations[index];
            if (!displayedLevels.Add(configuration.DisplayedLevel))
            {
                issues.Add(new LevelPolicyIssue(
                    configuration.DisplayedLevel,
                    "Unique production identity",
                    "The production chain contains a duplicate displayed level."));
            }

            if (configuration.DisplayedLevel != index + 1)
            {
                issues.Add(new LevelPolicyIssue(
                    configuration.DisplayedLevel,
                    "Contiguous production identity",
                    $"Expected production position {index + 1}, but found displayed level {configuration.DisplayedLevel}."));
            }

            ValidateLevel(configuration, issues);
        }
    }

    private static void ValidateLevel(
        LevelConfiguration configuration,
        List<LevelPolicyIssue> issues)
    {
        int level = configuration.DisplayedLevel;

        if (!float.IsFinite(configuration.Depth) || configuration.Depth <= 0)
        {
            issues.Add(new LevelPolicyIssue(level, "Actor tuning depth", "Depth must be positive and finite."));
        }

        if (!float.IsFinite(configuration.Flipper.ClimbSpeed) ||
            configuration.Flipper.ClimbSpeed <= 0)
        {
            issues.Add(new LevelPolicyIssue(level, "Flipper tuning", "ClimbSpeed must be positive and finite."));
        }

        try
        {
            _ = configuration.FlipperShotHoldoffTicks;
            _ = configuration.MaximumActiveEnemyShots;
        }
        catch (Exception exception) when (
            exception is InvalidOperationException or ArgumentOutOfRangeException)
        {
            issues.Add(new LevelPolicyIssue(
                level,
                "Effective gameplay tuning resolution",
                exception.Message));
        }

        string[] primaryPolicies = GetPrimaryRomWavePolicies(configuration);
        if (level is >= 7 and <= 64 && level != 15)
        {
            if (level == 28)
            {
                if (primaryPolicies.Length == 0 ||
                    primaryPolicies.Any(policy =>
                        policy is not "UsesLevel27RomWavePolicy"
                            and not "UsesLevel28RomWavePolicy"))
                {
                    issues.Add(new LevelPolicyIssue(
                        level,
                        "Primary ROM wave policy",
                        $"Level 28 requires the accepted Level 27/28 compatibility policy pair or a single policy in that pair; found: {string.Join(", ", primaryPolicies)}."));
                }
            }
            else if (primaryPolicies.Length != 1)
            {
                issues.Add(new LevelPolicyIssue(
                    level,
                    "Primary ROM wave policy",
                    primaryPolicies.Length == 0
                        ? "No primary UsesLevelNRomWavePolicy is selected."
                        : $"Multiple primary ROM wave policies are selected: {string.Join(", ", primaryPolicies)}."));
            }
        }
        else if (primaryPolicies.Length != 0 && level is < 7)
        {
            issues.Add(new LevelPolicyIssue(
                level,
                "Primary ROM wave policy",
                $"Unexpected ROM wave policy selection: {string.Join(", ", primaryPolicies)}."));
        }

        if (configuration.Definition.Continuous &&
            configuration.FlipperPivotMode == FlipperPivotGeometry.EndpointHinge &&
            HasRepeatedVertex(configuration.Definition) &&
            configuration.RomFlipperLaneAngles is null)
        {
            issues.Add(new LevelPolicyIssue(
                level,
                "Shared-center lane-angle metadata",
                "Endpoint-hinge Flipper pivot geometry requires RomFlipperLaneAngles."));
        }

        if (configuration.RomFlipperLaneAngles is not null &&
            configuration.RomFlipperLaneAngles.Count != configuration.PlayableLaneCount)
        {
            issues.Add(new LevelPolicyIssue(
                level,
                "Shared-center lane-angle metadata",
                $"RomFlipperLaneAngles count is {configuration.RomFlipperLaneAngles.Count}, but the playable lane count is {configuration.PlayableLaneCount}."));
        }
    }

    private static LevelPolicyCapability CreateCapability(LevelConfiguration configuration)
    {
        string[] policies = GetPrimaryRomWavePolicies(configuration);
        IReadOnlyList<byte>? laneAngles = configuration.RomFlipperLaneAngles;
        LevelConfiguration? next = LevelProgression.GetNextProductionLevel(configuration);
        int? effectiveWaveSelectionLevel = GetEffectiveWaveSelectionLevel(configuration, policies);
        Type? waveSelectionType = effectiveWaveSelectionLevel is int waveLevel
            ? GetWaveSelectionType(waveLevel)
            : null;
        IReadOnlyList<byte> cargoTypes = effectiveWaveSelectionLevel is >= 39 and <= 64
            ? Level39Through43WaveSelection.TankerCargoTypeVector(configuration.DisplayedLevel)
                .Distinct().ToArray()
            : GetTankerCargoTypes(waveSelectionType);
        IReadOnlyList<TankerCargoSpecies> cargoSpecies =
            effectiveWaveSelectionLevel is >= 39 and <= 64
                ? Level39Through43WaveSelection.SupportedTankerCargoSpecies(configuration.DisplayedLevel)
                : GetTankerCargoSpecies(waveSelectionType);

        return new LevelPolicyCapability(
            configuration.DisplayedLevel,
            configuration.EffectiveGameplayParameterLevel,
            policies.Length == 1 ? policies[0] : null,
            Array.AsReadOnly(policies),
            effectiveWaveSelectionLevel,
            configuration.EnemySupply,
            GetNullableWaveSelectionConstant(waveSelectionType, "MaximumActiveEnemies"),
            effectiveWaveSelectionLevel is >= 39 and <= 64
                ? effectiveWaveSelectionLevel is >= 49
                    ? Level49Through64WaveSelection.MaximumPhysicalEnemySlots
                    : effectiveWaveSelectionLevel is >= 44
                        ? Level44Through48WaveSelection.MaximumPhysicalEnemySlots
                        : Level39Through43WaveSelection.MaximumPhysicalEnemySlots
                : GetNullableWaveSelectionConstant(waveSelectionType, "MaximumPhysicalEnemySlots"),
            effectiveWaveSelectionLevel is >= 39 and <= 64
                ? effectiveWaveSelectionLevel is >= 44
                    ? Level49Through64WaveSelection.MinimumFlippers
                    : Level39Through43WaveSelection.MinimumFlippers
                : GetNullableWaveSelectionConstant(waveSelectionType, "MinimumFlippers"),
            effectiveWaveSelectionLevel is >= 39 and <= 64
                ? effectiveWaveSelectionLevel is >= 44
                    ? Level49Through64WaveSelection.MaximumFlippers
                    : Level39Through43WaveSelection.MaximumFlippers
                : GetNullableWaveSelectionConstant(waveSelectionType, "MaximumFlippers"),
            effectiveWaveSelectionLevel is >= 39 and <= 64
                ? effectiveWaveSelectionLevel is >= 44
                    ? Level49Through64WaveSelection.MinimumTankers
                    : Level39Through43WaveSelection.MinimumTankers
                : GetNullableWaveSelectionConstant(waveSelectionType, "MinimumTankers"),
            effectiveWaveSelectionLevel is >= 39 and <= 64
                ? effectiveWaveSelectionLevel is >= 49
                    ? Level49Through64WaveSelection.MaximumTankers
                    : effectiveWaveSelectionLevel is >= 44
                        ? Level44Through48WaveSelection.MaximumTankers(
                        effectiveWaveSelectionLevel ?? configuration.DisplayedLevel)
                    : Level39Through43WaveSelection.MaximumTankers
                : GetNullableWaveSelectionConstant(waveSelectionType, "MaximumTankers"),
            effectiveWaveSelectionLevel is >= 39 and <= 64
                ? Level39Through43WaveSelection.MinimumSpikers(configuration.DisplayedLevel)
                : GetNullableWaveSelectionConstant(waveSelectionType, "MinimumSpikers"),
            effectiveWaveSelectionLevel is >= 39 and <= 64
                ? Level39Through43WaveSelection.MaximumSpikers(configuration.DisplayedLevel)
                : GetNullableWaveSelectionConstant(waveSelectionType, "MaximumSpikers"),
            effectiveWaveSelectionLevel is >= 39 and <= 64
                ? effectiveWaveSelectionLevel is >= 44
                    ? Level49Through64WaveSelection.MinimumPulsars
                    : Level39Through43WaveSelection.MinimumPulsars
                : GetNullableWaveSelectionConstant(waveSelectionType, "MinimumPulsars"),
            effectiveWaveSelectionLevel is >= 39 and <= 64
                ? Level39Through43WaveSelection.MaximumPulsars(configuration.DisplayedLevel)
                : GetNullableWaveSelectionConstant(waveSelectionType, "MaximumPulsars"),
            effectiveWaveSelectionLevel is >= 39 and <= 64
                ? effectiveWaveSelectionLevel is >= 44
                    ? Level49Through64WaveSelection.MinimumFuseballs
                    : Level39Through43WaveSelection.MinimumFuseballs
                : GetNullableWaveSelectionConstant(waveSelectionType, "MinimumFuseballs"),
            effectiveWaveSelectionLevel is >= 39 and <= 64
                ? Level39Through43WaveSelection.MaximumFuseballs(configuration.DisplayedLevel)
                : GetNullableWaveSelectionConstant(waveSelectionType, "MaximumFuseballs"),
            cargoTypes,
            cargoSpecies,
            configuration.FlipperPivotMode,
            configuration.BelowRimFlipperProgram,
            laneAngles is not null,
            laneAngles?.Count,
            configuration.UsesLevel11ParameterDevelopmentBaseline,
            configuration.UsesLevel16FlipperCargoReuse,
            configuration.UsesGenericRomDeathReconstruction,
            configuration.PreservesCargoIdentityOnDeath,
            RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(configuration.DisplayedLevel),
            RomTubeMappingCatalog.ResolveShapeRow(configuration.DisplayedLevel),
            RomPaletteCatalog.PaletteIndexForDisplayedLevel(configuration.DisplayedLevel),
            configuration.FlipperShotHoldoffTicks,
            configuration.MaximumActiveEnemyShots,
            configuration.EnemyBulletMovementSpeed,
            next is null);
    }

    private static int? GetEffectiveWaveSelectionLevel(
        LevelConfiguration configuration,
        IReadOnlyList<string> primaryPolicies)
    {
        if (primaryPolicies.Count == 0)
            return null;

        if (primaryPolicies.Any(policy =>
            policy == "UsesLevel65Through80RomWavePolicy"))
            return configuration.DisplayedLevel;
        if (primaryPolicies.Any(policy =>
            policy == "UsesLevel81Through96RomWavePolicy"))
            return configuration.EffectiveGameplayParameterLevel;

        if (primaryPolicies.Any(policy => policy == "UsesLevel28RomWavePolicy"))
            return 28;

        string? policy = primaryPolicies[0];
        const string prefix = "UsesLevel";
        const string suffix = "RomWavePolicy";
        if (!policy.StartsWith(prefix, StringComparison.Ordinal) ||
            !policy.EndsWith(suffix, StringComparison.Ordinal))
            return null;

        ReadOnlySpan<char> digits =
            policy.AsSpan(prefix.Length, policy.Length - prefix.Length - suffix.Length);
        return int.TryParse(digits, out int level) ? level : null;
    }

    private static Type? GetWaveSelectionType(int effectiveWaveSelectionLevel) =>
        effectiveWaveSelectionLevel is >= 36 and <= 38
            ? typeof(Level36Through38WaveSelection)
            : effectiveWaveSelectionLevel is >= 81 and <= 96
                ? typeof(Level81Through99WaveSelection)
            : effectiveWaveSelectionLevel is >= 65 and <= 80
                ? typeof(Level65Through80WaveSelection)
            : effectiveWaveSelectionLevel is >= 49 and <= 64
                ? typeof(Level49Through64WaveSelection)
            :             effectiveWaveSelectionLevel is >= 39 and <= 48
            ? typeof(Level39Through43WaveSelection)
            : Type.GetType(
                $"{typeof(LevelPolicyValidator).Namespace}.Level{effectiveWaveSelectionLevel}WaveSelection");

    private static IReadOnlyList<byte> GetTankerCargoTypes(Type? waveSelectionType)
    {
        if (waveSelectionType is null)
            return Array.Empty<byte>();

        FieldInfo[] fields = waveSelectionType
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field =>
                field.Name.StartsWith("TankerCargoType", StringComparison.Ordinal) &&
                field.FieldType == typeof(byte))
            .ToArray();

        return Array.AsReadOnly(fields
            .Select(field => (byte)field.GetRawConstantValue()!)
            .Distinct()
            .ToArray());
    }

    private static IReadOnlyList<TankerCargoSpecies> GetTankerCargoSpecies(
        Type? waveSelectionType)
    {
        PropertyInfo? property = waveSelectionType?.GetProperty(
            "SupportedTankerCargoSpecies",
            BindingFlags.Public | BindingFlags.Static);
        return property?.GetValue(null) is IReadOnlyList<TankerCargoSpecies> species
            ? species
            : Array.Empty<TankerCargoSpecies>();
    }

    private static int? GetNullableWaveSelectionConstant(Type? waveSelectionType, string name)
    {
        FieldInfo? field = waveSelectionType?.GetField(
            name,
            BindingFlags.Public | BindingFlags.Static);
        if (field is null || !field.IsLiteral)
            return null;

        object? value = field.GetRawConstantValue();
        return value is int intValue ? intValue : null;
    }

    private static string[] GetPrimaryRomWavePolicies(LevelConfiguration configuration)
    {
        return typeof(LevelConfiguration)
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property =>
                property.PropertyType == typeof(bool) &&
                IsPrimaryRomWavePolicyName(property.Name) &&
                property.GetValue(configuration) is true)
            .Select(property => property.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();
    }

    private static bool HasRepeatedVertex(LevelDefinition definition)
    {
        IReadOnlyList<System.Numerics.Vector2> points = definition.Points;
        for (int first = 0; first < points.Count; first++)
        {
            for (int second = first + 1; second < points.Count; second++)
            {
                if (points[first] == points[second])
                    return true;
            }
        }

        return false;
    }

    private static bool IsPrimaryRomWavePolicyName(string name)
    {
        if (name is "UsesLevel65Through80RomWavePolicy" or
            "UsesLevel81Through96RomWavePolicy")
            return true;

        const string prefix = "UsesLevel";
        const string suffix = "RomWavePolicy";
        if (!name.StartsWith(prefix, StringComparison.Ordinal) ||
            !name.EndsWith(suffix, StringComparison.Ordinal))
            return false;

        ReadOnlySpan<char> digits =
            name.AsSpan(prefix.Length, name.Length - prefix.Length - suffix.Length);
        if (digits.IsEmpty)
            return false;

        foreach (char character in digits)
        {
            if (character is < '0' or > '9')
                return false;
        }

        return true;
    }
}
