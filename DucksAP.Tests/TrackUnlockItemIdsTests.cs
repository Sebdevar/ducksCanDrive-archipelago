using System;
using Xunit;

namespace DucksAP.Tests;

public class TrackUnlockItemIdsTests
{
    // Must match worlds/duckscandrive/items.py: DUCKS_BASE_ID + 0x20 + index
    [Theory]
    [InlineData("Duck Circuit Offline",   0xDCD020)]
    [InlineData("Lake Loop Offline",      0xDCD021)]
    [InlineData("Quack Crossing Offline", 0xDCD022)]
    [InlineData("Wing Circuit Offline",   0xDCD023)]
    [InlineData("Blackbill Ship Offline", 0xDCD024)]
    [InlineData("Bill Beach Offline",     0xDCD025)]
    [InlineData("Banana Offline",         0xDCD026)]
    public void For_matches_apworld_formula(string scene, long expected)
    {
        Assert.Equal(expected, TrackUnlockItemIds.For(scene));
    }

    [Fact]
    public void For_throws_on_unknown_scene()
    {
        Assert.Throws<ArgumentException>(() => TrackUnlockItemIds.For("Menu"));
    }

    [Theory]
    [InlineData(0xDCD020, "Duck Circuit Offline")]
    [InlineData(0xDCD026, "Banana Offline")]
    public void TryGetSceneName_resolves_known_ids(long itemId, string expected)
    {
        Assert.Equal(expected, TrackUnlockItemIds.TryGetSceneName(itemId));
    }

    [Theory]
    [InlineData(0xDCD020, "Duck Circuit Unlock")]
    [InlineData(0xDCD025, "Bill Beach Unlock")]
    public void TryGetDisplayName_resolves_known_ids(long itemId, string expected)
    {
        Assert.Equal(expected, TrackUnlockItemIds.TryGetDisplayName(itemId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0xDCD019)]  // just below the range
    [InlineData(0xDCD027)]  // just above (7 tracks = indices 0..6)
    [InlineData(0xDCD100)]  // upgrade location range
    public void TryGetSceneName_returns_null_for_unknown_ids(long itemId)
    {
        Assert.Null(TrackUnlockItemIds.TryGetSceneName(itemId));
        Assert.Null(TrackUnlockItemIds.TryGetDisplayName(itemId));
    }
}
