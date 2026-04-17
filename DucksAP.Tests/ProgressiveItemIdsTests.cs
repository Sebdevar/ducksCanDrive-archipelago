using System;
using Xunit;

namespace DucksAP.Tests;

public class ProgressiveItemIdsTests
{
    [Theory]
    [InlineData("Speed",        0xDCD000)]
    [InlineData("Acceleration", 0xDCD001)]
    [InlineData("Offroad",      0xDCD002)]
    [InlineData("Boost",        0xDCD003)]
    [InlineData("Handling",     0xDCD004)]
    public void For_matches_apworld_formula(string stat, long expected)
    {
        Assert.Equal(expected, ProgressiveItemIds.For(stat));
    }

    [Theory]
    [InlineData(0xDCD000, "Speed")]
    [InlineData(0xDCD004, "Handling")]
    public void TryGetStat_resolves_known_ids(long itemId, string expected)
    {
        Assert.Equal(expected, ProgressiveItemIds.TryGetStat(itemId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0xDCD005)]  // just past the last progressive
    [InlineData(0xDCD100)]  // in the locations range
    public void TryGetStat_returns_null_for_unknown_ids(long itemId)
    {
        Assert.Null(ProgressiveItemIds.TryGetStat(itemId));
    }

    [Fact]
    public void For_throws_on_unknown_stat()
    {
        Assert.Throws<ArgumentException>(() => ProgressiveItemIds.For("Rocket"));
    }
}
