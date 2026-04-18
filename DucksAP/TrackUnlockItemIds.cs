using System;

namespace DucksAP;

/// <summary>
/// Mirrors the per-track unlock items in the duckscandrive APWorld
/// (`items.py`). Each offline time-trial scene gets exactly one unlock item
/// at <c>BaseId + ItemsOffset + track_index</c>, with 1 copy in the pool.
/// </summary>
internal static class TrackUnlockItemIds
{
    public const long BaseId = UpgradeLocationIds.BaseId;
    public const long ItemsOffset = 0x20;

    public static long For(string sceneName)
    {
        var index = TimeTrialLocationIds.IndexOfScene(sceneName);
        if (index < 0)
            throw new ArgumentException($"Unknown time-trial scene '{sceneName}'", nameof(sceneName));
        return BaseId + ItemsOffset + index;
    }

    /// <summary>
    /// Returns the Unity scene name for a given item id, or null if the id
    /// is outside the track-unlock range.
    /// </summary>
    public static string? TryGetSceneName(long itemId)
    {
        var offset = itemId - BaseId - ItemsOffset;
        if (offset < 0 || offset >= TimeTrialLocationIds.Tracks.Count) return null;
        return TimeTrialLocationIds.Tracks[(int)offset].SceneName;
    }

    /// <summary>Returns the AP display name ("&lt;Display&gt; Unlock") for a given item id,
    /// or null if it isn't a track-unlock id.</summary>
    public static string? TryGetDisplayName(long itemId)
    {
        var offset = itemId - BaseId - ItemsOffset;
        if (offset < 0 || offset >= TimeTrialLocationIds.Tracks.Count) return null;
        return TimeTrialLocationIds.Tracks[(int)offset].Display + " Unlock";
    }
}
