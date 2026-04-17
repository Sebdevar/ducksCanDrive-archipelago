using System;

namespace DucksAP;

/// <summary>
/// Mirrors the item-ID math in the duckscandrive APWorld (`items.py`). Items are
/// contiguous at `DUCKS_BASE_ID + stat_index`, so the reverse lookup is trivial.
/// </summary>
internal static class ProgressiveItemIds
{
    public const long BaseId = UpgradeLocationIds.BaseId;

    public static long For(string stat)
    {
        var index = Array.IndexOf(UpgradeLocationIds.Stats, stat);
        if (index < 0) throw new ArgumentException($"Unknown upgrade stat '{stat}'", nameof(stat));
        return BaseId + index;
    }

    /// <summary>Returns the stat name for a given item id, or null if the id
    /// is outside the progressive-upgrade range (books, TTs, other players' items).</summary>
    public static string? TryGetStat(long itemId)
    {
        var index = itemId - BaseId;
        if (index < 0 || index >= UpgradeLocationIds.Stats.Length) return null;
        return UpgradeLocationIds.Stats[index];
    }
}
