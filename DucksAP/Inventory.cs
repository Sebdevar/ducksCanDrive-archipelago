using System.Collections.Concurrent;

namespace DucksAP;

/// <summary>
/// Thread-safe count of items we've received from the server, keyed by stat
/// name. Websocket callbacks write to it; Harmony prefixes on the Unity main
/// thread read from it. The underlying ConcurrentDictionary handles the
/// cross-thread access.
/// </summary>
internal sealed class Inventory
{
    private readonly ConcurrentDictionary<string, int> _progressives = new();

    public int Progressives(string stat) => _progressives.TryGetValue(stat, out var value) ? value : 0;

    /// <summary>
    /// Record a received item. Items outside the progressive-upgrade range
    /// (books, time-trials, other players' items) are ignored — callers stay
    /// simple and don't need to pre-filter by id.
    /// </summary>
    public void Receive(long itemId)
    {
        var stat = ProgressiveItemIds.TryGetStat(itemId);
        if (stat is null) return;
        _progressives.AddOrUpdate(stat, 1, (_, count) => count + 1);
    }

    /// <summary>True when every upgrade ladder has been fully delivered (5 of
    /// each progressive), matching the APWorld's completion_condition.</summary>
    public bool AllUpgradesReceived
    {
        get
        {
            foreach (var stat in UpgradeLocationIds.Stats)
                if (Progressives(stat) < UpgradeProgressions.MaxTier) return false;
            return true;
        }
    }
}
