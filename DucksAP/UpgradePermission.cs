namespace DucksAP;

/// <summary>
/// Pure gate logic: given the player's current stat value and the number of
/// `Progressive &lt;Stat&gt;` items received from the server, decides whether a
/// Garage upgrade should be allowed to proceed.
///
/// Rule (matches the APWorld's access rules): Tier 1 is always free (the
/// in-game starting money buys the first upgrade with no AP input); Tier N
/// for N ≥ 2 requires N-1 progressives. Expressed via current-tier index:
/// to advance past index <c>i</c>, the player needs <c>i</c> progressives.
/// </summary>
internal static class UpgradePermission
{
    public static bool CanBuy(string stat, float currentValue, int progressivesReceived)
    {
        if (!UpgradeProgressions.Tiers.TryGetValue(stat, out var ladder)) return false;
        var index = IndexOf(ladder, currentValue);
        if (index < 0) return false;
        if (index >= UpgradeProgressions.MaxTier) return false;
        return index <= progressivesReceived;
    }

    private static int IndexOf(System.Collections.Generic.IReadOnlyList<float> list, float value)
    {
        for (var i = 0; i < list.Count; i++)
            if (list[i] == value) return i;
        return -1;
    }
}
