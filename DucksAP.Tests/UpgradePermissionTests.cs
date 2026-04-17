using Xunit;

namespace DucksAP.Tests;

public class UpgradePermissionTests
{
    [Theory]
    // Tier 1 is always free: current value = starting value, index 0, any count OK.
    [InlineData("Speed", 100f, 0, true)]
    [InlineData("Speed", 100f, 5, true)]
    // Tier 2 needs at least 1 progressive.
    [InlineData("Speed", 105f, 0, false)]
    [InlineData("Speed", 105f, 1, true)]
    [InlineData("Speed", 105f, 5, true)]
    // Tier 5 (final purchase) needs at least 4 progressives.
    [InlineData("Speed", 120f, 3, false)]
    [InlineData("Speed", 120f, 4, true)]
    // Already at max (index 5): nothing left to buy.
    [InlineData("Speed", 125f, 99, false)]
    // Other stats use the same rule against their own ladder.
    [InlineData("Offroad", 0.5f, 0, true)]
    [InlineData("Offroad", 0.9f, 3, false)]
    [InlineData("Offroad", 0.9f, 4, true)]
    public void CanBuy_matches_apworld_access_rules(string stat, float current, int received, bool expected)
    {
        Assert.Equal(expected, UpgradePermission.CanBuy(stat, current, received));
    }

    [Fact]
    public void Unknown_stat_denies()
    {
        Assert.False(UpgradePermission.CanBuy("Mystery", 100f, 99));
    }

    [Fact]
    public void Off_grid_value_denies()
    {
        Assert.False(UpgradePermission.CanBuy("Speed", 107f, 99));
    }

    // Passed as strings (parsed at runtime) rather than typed enum values so
    // xUnit's Theory discovery doesn't need to eagerly resolve every
    // transitive dependency of the declaring DucksAP assembly.
    [Theory]
    [InlineData("Speed",   100f, 0,  nameof(UpgradeRefusal.None))]
    [InlineData("Speed",   105f, 0,  nameof(UpgradeRefusal.NotEnoughProgressives))]
    [InlineData("Speed",   125f, 99, nameof(UpgradeRefusal.AlreadyMaxed))]
    [InlineData("Speed",   107f, 99, nameof(UpgradeRefusal.OffGridValue))]
    [InlineData("Mystery", 100f, 99, nameof(UpgradeRefusal.UnknownStat))]
    public void CheckRefusal_returns_specific_reason(string stat, float current, int received, string expected)
    {
        var parsed = (UpgradeRefusal)System.Enum.Parse(typeof(UpgradeRefusal), expected);
        Assert.Equal(parsed, UpgradePermission.CheckRefusal(stat, current, received));
    }
}
