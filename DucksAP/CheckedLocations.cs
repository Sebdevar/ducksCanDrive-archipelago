using System.Collections.Generic;

namespace DucksAP;

/// <summary>
/// Thread-safe record of which locations the server considers completed for
/// our slot. Seeded from the <c>checked_locations</c> field of the Connected
/// packet, kept up to date locally as the mod sends <c>LocationChecks</c>.
///
/// This is distinct from <see cref="Inventory"/>: the inventory counts
/// `Progressive &lt;stat&gt;` items the server has delivered to us (which
/// controls the AP gate), whereas this set records which in-game upgrade
/// tiers we've actually bought (which controls how far along the ladder
/// <see cref="CarStartPatch"/> should re-spawn the car's stats).
///
/// The two counts diverge whenever Fill places one stat's progressive on
/// another stat's location — e.g. Progressive Speed sitting on an Offroad
/// location means we can have 2 Progressive Speed while 0 Speed locations
/// have been checked. Using received-count for auto-apply would skip
/// unchecked tiers of the receiving stat, which is the bug this fixes.
/// </summary>
internal sealed class CheckedLocations
{
    private readonly HashSet<long> _ids = new();
    private readonly object _lock = new();

    public void AddRange(IEnumerable<long> ids)
    {
        lock (_lock)
            foreach (var id in ids) _ids.Add(id);
    }

    public void Add(long id)
    {
        lock (_lock) _ids.Add(id);
    }

    public bool Contains(long id)
    {
        lock (_lock) return _ids.Contains(id);
    }

    /// <summary>
    /// Highest N such that Upgrade &lt;stat&gt; tiers 1..N are all checked.
    /// Stops at the first gap so that CarStartPatch never re-spawns the car
    /// past an unchecked tier — the player will still step through that
    /// tier in-game and fire its location check.
    /// </summary>
    public int MaxContiguousTier(string stat)
    {
        for (var tier = 1; tier <= UpgradeProgressions.MaxTier; tier++)
        {
            if (!Contains(UpgradeLocationIds.For(stat, tier))) return tier - 1;
        }
        return UpgradeProgressions.MaxTier;
    }
}
