using Xunit;

namespace DucksAP.Tests;

public class UpgradeProgressionsTests
{
    [Theory]
    [InlineData("Speed",        100f,  105f,  1)]
    [InlineData("Speed",        120f,  125f,  5)]
    [InlineData("Acceleration", 22f,   23f,   3)]
    [InlineData("Offroad",      0.7f,  0.8f,  3)]
    [InlineData("Boost",        55f,   57.5f, 3)]
    [InlineData("Handling",     5.75f, 6f,    4)]
    public void Single_step_advance_returns_new_tier_index(string stat, float before, float after, int expected)
    {
        Assert.Equal(expected, UpgradeProgressions.TierReached(stat, before, after));
    }

    [Theory]
    [InlineData("Speed", 105f,  105f)]   // money-gated no-op — value unchanged
    [InlineData("Speed", 125f,  125f)]   // already at max
    [InlineData("Speed", 100f,  110f)]   // two-step — not a single Upgrade call
    [InlineData("Speed", 105f,  100f)]   // regression
    [InlineData("Speed", 107f,  110f)]   // off-grid before-value
    public void Non_advance_returns_null(string stat, float before, float after)
    {
        Assert.Null(UpgradeProgressions.TierReached(stat, before, after));
    }

    [Fact]
    public void Unknown_stat_returns_null()
    {
        Assert.Null(UpgradeProgressions.TierReached("Mystery", 1f, 2f));
    }

    [Fact]
    public void All_five_stats_have_six_tier_values_including_baseline()
    {
        foreach (var kv in UpgradeProgressions.Tiers)
            Assert.Equal(UpgradeProgressions.MaxTier + 1, kv.Value.Count);
    }
}
