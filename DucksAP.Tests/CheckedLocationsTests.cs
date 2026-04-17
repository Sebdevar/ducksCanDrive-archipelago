using Xunit;

namespace DucksAP.Tests;

public class CheckedLocationsTests
{
    [Fact]
    public void Empty_set_has_zero_for_every_stat()
    {
        var checks = new CheckedLocations();
        foreach (var stat in UpgradeLocationIds.Stats)
            Assert.Equal(0, checks.MaxContiguousTier(stat));
    }

    [Fact]
    public void Contiguous_tiers_are_counted()
    {
        var checks = new CheckedLocations();
        checks.Add(UpgradeLocationIds.For("Speed", 1));
        checks.Add(UpgradeLocationIds.For("Speed", 2));
        checks.Add(UpgradeLocationIds.For("Speed", 3));
        Assert.Equal(3, checks.MaxContiguousTier("Speed"));
    }

    [Fact]
    public void Gap_stops_the_contiguous_count_before_the_gap()
    {
        var checks = new CheckedLocations();
        checks.Add(UpgradeLocationIds.For("Offroad", 1));
        checks.Add(UpgradeLocationIds.For("Offroad", 2));
        checks.Add(UpgradeLocationIds.For("Offroad", 3));
        checks.Add(UpgradeLocationIds.For("Offroad", 5)); // T4 intentionally missing
        Assert.Equal(3, checks.MaxContiguousTier("Offroad"));
    }

    [Fact]
    public void Five_contiguous_tiers_report_max()
    {
        var checks = new CheckedLocations();
        for (var tier = 1; tier <= UpgradeProgressions.MaxTier; tier++)
            checks.Add(UpgradeLocationIds.For("Handling", tier));
        Assert.Equal(UpgradeProgressions.MaxTier, checks.MaxContiguousTier("Handling"));
    }

    [Fact]
    public void AddRange_accepts_bulk_ids()
    {
        var checks = new CheckedLocations();
        checks.AddRange(new[]
        {
            UpgradeLocationIds.For("Boost", 1),
            UpgradeLocationIds.For("Boost", 2),
        });
        Assert.Equal(2, checks.MaxContiguousTier("Boost"));
        Assert.True(checks.Contains(UpgradeLocationIds.For("Boost", 1)));
    }

    [Fact]
    public void Unrelated_location_ids_do_not_affect_stat_counts()
    {
        var checks = new CheckedLocations();
        checks.Add(UpgradeLocationIds.For("Speed", 1));
        checks.Add(9999); // imaginary future book/tt id
        Assert.Equal(1, checks.MaxContiguousTier("Speed"));
        Assert.Equal(0, checks.MaxContiguousTier("Boost"));
    }
}
