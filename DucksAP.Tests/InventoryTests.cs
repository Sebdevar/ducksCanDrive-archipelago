using Xunit;

namespace DucksAP.Tests;

public class InventoryTests
{
    [Fact]
    public void Empty_inventory_has_zero_of_each_stat()
    {
        var inv = new Inventory();
        foreach (var stat in UpgradeLocationIds.Stats)
            Assert.Equal(0, inv.Progressives(stat));
    }

    [Fact]
    public void Receive_increments_per_stat_independently()
    {
        var inv = new Inventory();
        inv.Receive(ProgressiveItemIds.For("Speed"));
        inv.Receive(ProgressiveItemIds.For("Speed"));
        inv.Receive(ProgressiveItemIds.For("Handling"));

        Assert.Equal(2, inv.Progressives("Speed"));
        Assert.Equal(1, inv.Progressives("Handling"));
        Assert.Equal(0, inv.Progressives("Offroad"));
    }

    [Fact]
    public void Unknown_item_ids_are_ignored()
    {
        var inv = new Inventory();
        inv.Receive(0xFFFFFFF);
        inv.Receive(0);
        foreach (var stat in UpgradeLocationIds.Stats)
            Assert.Equal(0, inv.Progressives(stat));
    }
}
