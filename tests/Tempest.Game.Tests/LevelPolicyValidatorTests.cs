using Tempest.Game.Levels;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class LevelPolicyValidatorTests
{
    [Fact]
    public void EveryAcceptedProductionConfigurationPassesValidator()
    {
        IReadOnlyList<LevelPolicyIssue> issues = LevelPolicyValidator.ValidateProduction();

        Assert.Empty(issues);
        Assert.Equal(99, LevelPolicyValidator.InventoryProductionCapabilities().Count);
    }

    [Fact]
    public void MissingEndpointHingeLaneAnglesIsRejected()
    {
        LevelConfiguration invalid = LevelConfiguration.Level32Production with
        {
            FlipperPivotMode = FlipperPivotGeometry.EndpointHinge,
            RomFlipperLaneAngles = null
        };

        LevelPolicyIssue issue = Assert.Single(
            LevelPolicyValidator.ValidateLevel(invalid),
            candidate => candidate.Invariant == "Shared-center lane-angle metadata");

        Assert.Equal(32, issue.DisplayedLevel);
        Assert.Contains("RomFlipperLaneAngles", issue.Detail);
    }

    [Fact]
    public void ContradictoryPrimaryRomWavePoliciesAreRejected()
    {
        LevelConfiguration invalid = LevelConfiguration.Level32Production with
        {
            UsesLevel31RomWavePolicy = true
        };

        LevelPolicyIssue issue = Assert.Single(
            LevelPolicyValidator.ValidateLevel(invalid),
            candidate => candidate.Invariant == "Primary ROM wave policy");

        Assert.Equal(32, issue.DisplayedLevel);
        Assert.Contains("Multiple", issue.Detail);
    }

    [Fact]
    public void LevelThirtyOneAndThirtyTwoRegressionClassesRemainDetectable()
    {
        LevelConfiguration level31 = LevelConfiguration.Level31Production;
        LevelConfiguration level32 = LevelConfiguration.Level32Production;
        LevelConfiguration level33 = LevelConfiguration.Level33Production;

        Assert.Empty(LevelPolicyValidator.ValidateLevel(level31));
        Assert.Empty(LevelPolicyValidator.ValidateLevel(level32));
        Assert.Empty(LevelPolicyValidator.ValidateLevel(level33));

        LevelConfiguration level31WithoutSelector = level31 with
        {
            UsesLevel31RomWavePolicy = false
        };
        Assert.Contains(
            LevelPolicyValidator.ValidateLevel(level31WithoutSelector),
            issue => issue.Invariant == "Primary ROM wave policy");

        LevelConfiguration level32WithoutAngles = level32 with
        {
            RomFlipperLaneAngles = null
        };
        Assert.Contains(
            LevelPolicyValidator.ValidateLevel(level32WithoutAngles),
            issue => issue.Invariant == "Shared-center lane-angle metadata");

        LevelConfiguration level33WithoutSelector = level33 with
        {
            UsesLevel33RomWavePolicy = false
        };
        Assert.Contains(
            LevelPolicyValidator.ValidateLevel(level33WithoutSelector),
            issue => issue.Invariant == "Primary ROM wave policy");
    }

    [Fact]
    public void ProductionTerminalAndCapabilityInventoryAreExplicit()
    {
        IReadOnlyList<LevelPolicyCapability> inventory =
            LevelPolicyValidator.InventoryProductionCapabilities();

        LevelPolicyCapability level31 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 31);
        LevelPolicyCapability level32 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 32);
        LevelPolicyCapability level33 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 33);
        LevelPolicyCapability level34 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 34);
        LevelPolicyCapability level35 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 35);

        Assert.Equal("UsesLevel31RomWavePolicy", level31.PrimaryRomWavePolicy);
        Assert.True(level31.UsesLevel11ParameterBaseline);
        Assert.Equal("UsesLevel32RomWavePolicy", level32.PrimaryRomWavePolicy);
        Assert.True(level32.UsesLevel11ParameterBaseline);
        Assert.True(level32.HasRomFlipperLaneAngles);
        Assert.False(level32.IsTerminal);
        Assert.Equal("UsesLevel33RomWavePolicy", level33.PrimaryRomWavePolicy);
        Assert.False(level33.IsTerminal);
        Assert.Equal("UsesLevel34RomWavePolicy", level34.PrimaryRomWavePolicy);
        Assert.False(level34.IsTerminal);
        Assert.Equal("UsesLevel35RomWavePolicy", level35.PrimaryRomWavePolicy);
        Assert.False(level35.IsTerminal);
        LevelPolicyCapability level36 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 36);
        LevelPolicyCapability level37 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 37);
        LevelPolicyCapability level38 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 38);
        Assert.Equal("UsesLevel36RomWavePolicy", level36.PrimaryRomWavePolicy);
        Assert.Equal(36, level36.EffectiveWaveSelectionLevel);
        Assert.Equal(4, level36.CanonicalPresentationOwner);
        Assert.Equal(2, level36.PaletteCycleIndex);
        Assert.False(level36.IsTerminal);
        Assert.Equal("UsesLevel37RomWavePolicy", level37.PrimaryRomWavePolicy);
        Assert.Equal(5, level37.CanonicalPresentationOwner);
        Assert.False(level37.IsTerminal);
        Assert.Equal("UsesLevel38RomWavePolicy", level38.PrimaryRomWavePolicy);
        Assert.Equal(6, level38.CanonicalPresentationOwner);
        Assert.False(level38.IsTerminal);
        LevelPolicyCapability level43 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 43);
        Assert.Equal("UsesLevel43RomWavePolicy", level43.PrimaryRomWavePolicy);
        Assert.Equal(11, level43.CanonicalPresentationOwner);
        Assert.False(level43.IsTerminal);
        LevelPolicyCapability level48 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 48);
        Assert.False(level48.IsTerminal);
        LevelPolicyCapability level64 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 64);
        Assert.Equal("UsesLevel64RomWavePolicy", level64.PrimaryRomWavePolicy);
        Assert.Equal(64, level64.EffectiveWaveSelectionLevel);
        Assert.Equal(16, level64.CanonicalPresentationOwner);
        Assert.Equal(3, level64.PaletteCycleIndex);
        Assert.False(level64.IsTerminal);
        LevelPolicyCapability level81 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 81);
        Assert.Equal("UsesLevel81Through96RomWavePolicy", level81.PrimaryRomWavePolicy);
        Assert.Equal(81, level81.EffectiveWaveSelectionLevel);
        Assert.False(level81.IsTerminal);
        LevelPolicyCapability level99 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 99);
        Assert.True(level99.IsTerminal);
    }

    [Fact]
    public void CapabilityInventorySeparatesIndependentResponsibilities()
    {
        IReadOnlyList<LevelPolicyCapability> inventory =
            LevelPolicyValidator.InventoryProductionCapabilities();

        LevelPolicyCapability level15 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 15);
        Assert.True(level15.UsesLevel11ParameterBaseline);
        Assert.Empty(level15.PrimaryRomWavePolicies);
        Assert.Equal(11, level15.EffectiveGameplayParameterLevel);

        LevelPolicyCapability level28 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 28);
        Assert.Equal(
            new[] { "UsesLevel27RomWavePolicy", "UsesLevel28RomWavePolicy" },
            level28.PrimaryRomWavePolicies);
        Assert.Equal(28, level28.EffectiveWaveSelectionLevel);
        Assert.Equal(12, level28.CanonicalPresentationOwner);
        Assert.Equal(1, level28.PaletteCycleIndex);

        LevelPolicyCapability level31 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 31);
        Assert.True(level31.UsesLevel11ParameterBaseline);
        Assert.Equal(15, level31.CanonicalPresentationOwner);
        Assert.Equal(31, level31.DisplayedLevel);

        LevelPolicyCapability level32 = Assert.Single(
            inventory, capability => capability.DisplayedLevel == 32);
        Assert.True(level32.UsesLevel11ParameterBaseline);
        Assert.True(level32.UsesLevel16FlipperCargoReuse);
        Assert.Equal(16, level32.CanonicalPresentationOwner);
        Assert.Equal(1, level32.PaletteCycleIndex);
        Assert.Equal(16, level32.RomFlipperLaneAngleCount);
    }

    [Fact]
    public void CapabilityInventoryResolvesWaveAndPresentationDimensionsForAllProductionLevels()
    {
        IReadOnlyList<LevelPolicyCapability> inventory =
            LevelPolicyValidator.InventoryProductionCapabilities();

        Assert.Equal(99, inventory.Count);
        Assert.All(inventory, capability =>
        {
            Assert.InRange(capability.DisplayedLevel, 1, 99);
            Assert.InRange(capability.OrdinaryEnemySupply, 1, int.MaxValue);
            Assert.True(capability.FlipperShotHoldoffTicks > 0);
            Assert.True(capability.MaximumActiveEnemyShots > 0);
            Assert.True(capability.EnemyBulletMovementSpeed > 0);
            Assert.InRange(capability.CanonicalPresentationOwner, 1, 16);
            Assert.InRange(capability.PaletteCycleIndex, 0, 5);
        });
    }
}
