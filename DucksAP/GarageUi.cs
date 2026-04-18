namespace DucksAP;

/// <summary>
/// Pure mapping for the garage's per-stat tier-square UI: given a stat name
/// and its current value, returns how many of the five `Image` squares should
/// be coloured green. Off-grid values (shouldn't happen during normal play)
/// and unknown stats fall back to 0 so a corrupt save never paints bogus
/// squares.
/// </summary>
internal static class GarageUi
{
    public static int GreenSquareCount(string stat, float currentValue)
    {
        if (!UpgradeProgressions.Tiers.TryGetValue(stat, out var ladder)) return 0;
        for (var i = 0; i < ladder.Count; i++)
            if (ladder[i] == currentValue) return i;
        return 0;
    }
}
