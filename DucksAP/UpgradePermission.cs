namespace DucksAP;

internal enum UpgradeRefusal
{
    None,
    UnknownStat,
    OffGridValue,
    AlreadyMaxed,
    NotEnoughProgressives,
}

/// <summary>
/// Pure gate logic: given the player's current stat value and the number of
/// `Progressive &lt;Stat&gt;` items received from the server, decides whether a
/// Garage upgrade should be allowed to proceed and, when refused, why.
///
/// Rule (matches the APWorld's access rules): receiving N `Progressive &lt;Stat&gt;`
/// items permits exactly N tier purchases of that stat — no "free" tier 1.
/// Equivalently, to advance past tier index <c>i</c> the player needs
/// <c>&gt; i</c> progressives (i.e. at least <c>i + 1</c>).
/// </summary>
internal static class UpgradePermission
{
    public static UpgradeRefusal CheckRefusal(string stat, float currentValue, int progressivesReceived)
    {
        if (!UpgradeProgressions.Tiers.TryGetValue(stat, out var ladder)) return UpgradeRefusal.UnknownStat;
        var index = IndexOf(ladder, currentValue);
        if (index < 0) return UpgradeRefusal.OffGridValue;
        if (index >= UpgradeProgressions.MaxTier) return UpgradeRefusal.AlreadyMaxed;
        if (index >= progressivesReceived) return UpgradeRefusal.NotEnoughProgressives;
        return UpgradeRefusal.None;
    }

    public static bool CanBuy(string stat, float currentValue, int progressivesReceived)
        => CheckRefusal(stat, currentValue, progressivesReceived) == UpgradeRefusal.None;

    private static int IndexOf(System.Collections.Generic.IReadOnlyList<float> list, float value)
    {
        for (var i = 0; i < list.Count; i++)
            if (list[i] == value) return i;
        return -1;
    }
}
