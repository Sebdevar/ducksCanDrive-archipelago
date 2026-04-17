using System;
using Xunit;

namespace DucksAP.Tests;

public class UpgradeLocationIdsTests
{
    // Expected values mirror worlds/duckscandrive/locations.py:
    //   DUCKS_BASE_ID + 0x100 + stat_index * 0x10 + tier
    [Theory]
    [InlineData("Speed",        1, 0xDCD101)]
    [InlineData("Speed",        5, 0xDCD105)]
    [InlineData("Acceleration", 1, 0xDCD111)]
    [InlineData("Offroad",      3, 0xDCD123)]
    [InlineData("Boost",        4, 0xDCD134)]
    [InlineData("Handling",     5, 0xDCD145)]
    public void For_matches_apworld_formula(string stat, int tier, long expected)
    {
        Assert.Equal(expected, UpgradeLocationIds.For(stat, tier));
    }

    [Fact]
    public void Unknown_stat_throws()
    {
        Assert.Throws<ArgumentException>(() => UpgradeLocationIds.For("Rocket", 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public void Out_of_range_tier_throws(int tier)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => UpgradeLocationIds.For("Speed", tier));
    }

    [Fact]
    public void All_five_stats_produce_twentyfive_unique_ids()
    {
        var seen = new System.Collections.Generic.HashSet<long>();
        foreach (var stat in UpgradeLocationIds.Stats)
            for (var tier = 1; tier <= UpgradeProgressions.MaxTier; tier++)
                Assert.True(seen.Add(UpgradeLocationIds.For(stat, tier)),
                    $"duplicate id for {stat} tier {tier}");
        Assert.Equal(25, seen.Count);
    }
}
