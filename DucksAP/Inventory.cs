using System.Collections.Concurrent;

namespace DucksAP;

/// <summary>
/// Thread-safe record of the items we've received from the server:
/// progressive-upgrade counts per stat, and which time-trial scenes have
/// their unlock item. Websocket callbacks write; Harmony prefixes on the
/// Unity main thread read. ConcurrentDictionary handles the cross-thread
/// access for both collections.
/// </summary>
internal sealed class Inventory
{
    private readonly ConcurrentDictionary<string, int> _progressives = new();
    private readonly ConcurrentDictionary<string, byte> _trackUnlocks = new();

    public int Progressives(string stat) => _progressives.TryGetValue(stat, out var value) ? value : 0;

    public bool IsTrackUnlocked(string sceneName) => _trackUnlocks.ContainsKey(sceneName);

    /// <summary>
    /// Record a received item. Items outside the ranges the mod recognises
    /// (other players' items, filler that we don't act on, etc.) are
    /// ignored — callers stay simple and don't need to pre-filter by id.
    /// </summary>
    public void Receive(long itemId)
    {
        var stat = ProgressiveItemIds.TryGetStat(itemId);
        if (stat is not null)
        {
            _progressives.AddOrUpdate(stat, 1, (_, count) => count + 1);
            return;
        }

        var trackScene = TrackUnlockItemIds.TryGetSceneName(itemId);
        if (trackScene is not null)
        {
            _trackUnlocks.TryAdd(trackScene, 0);
            return;
        }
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
