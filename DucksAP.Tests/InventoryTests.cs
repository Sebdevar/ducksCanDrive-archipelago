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

    [Fact]
    public void Fresh_inventory_has_no_track_unlocks()
    {
        var inv = new Inventory();
        foreach (var track in TimeTrialLocationIds.Tracks)
            Assert.False(inv.IsTrackUnlocked(track.SceneName));
    }

    [Fact]
    public void Receive_flags_the_matching_track_as_unlocked()
    {
        var inv = new Inventory();
        inv.Receive(TrackUnlockItemIds.For("Lake Loop Offline"));
        Assert.True(inv.IsTrackUnlocked("Lake Loop Offline"));
        Assert.False(inv.IsTrackUnlocked("Duck Circuit Offline"));
    }

    [Fact]
    public void Duplicate_unlock_reception_is_idempotent()
    {
        var inv = new Inventory();
        inv.Receive(TrackUnlockItemIds.For("Banana Offline"));
        inv.Receive(TrackUnlockItemIds.For("Banana Offline"));
        Assert.True(inv.IsTrackUnlocked("Banana Offline"));
    }

    [Fact]
    public void AllUpgradesReceived_is_false_until_every_ladder_is_full()
    {
        var inv = new Inventory();
        Assert.False(inv.AllUpgradesReceived);

        foreach (var stat in UpgradeLocationIds.Stats)
            for (var i = 0; i < UpgradeProgressions.MaxTier; i++)
                inv.Receive(ProgressiveItemIds.For(stat));

        Assert.True(inv.AllUpgradesReceived);
    }

    [Fact]
    public void AllUpgradesReceived_stays_false_if_one_stat_lags()
    {
        var inv = new Inventory();
        foreach (var stat in UpgradeLocationIds.Stats)
            for (var i = 0; i < UpgradeProgressions.MaxTier; i++)
                inv.Receive(ProgressiveItemIds.For(stat));
        // Now remove one — can't actually "remove" from the inventory, so
        // simulate by only inventing a fresh one that's missing one item.
        var partial = new Inventory();
        foreach (var stat in UpgradeLocationIds.Stats)
        {
            var count = stat == "Speed" ? UpgradeProgressions.MaxTier - 1 : UpgradeProgressions.MaxTier;
            for (var i = 0; i < count; i++) partial.Receive(ProgressiveItemIds.For(stat));
        }
        Assert.False(partial.AllUpgradesReceived);
    }
}
