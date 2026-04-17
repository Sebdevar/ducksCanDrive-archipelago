using System;

namespace DucksAP;

/// <summary>
/// Mirrors the location-ID math in the <c>duckscandrive</c> APWorld
/// (`worlds/duckscandrive/locations.py`). Kept as pure arithmetic + table
/// so the tests can pin every ID and any future drift against the APWorld
/// fails a test instead of silently mis-routing checks.
/// </summary>
internal static class UpgradeLocationIds
{
    public const long BaseId = 0xDCD000;
    public const long LocationsOffset = 0x100;
    public const int StatStride = 0x10;

    public static readonly string[] Stats = { "Speed", "Acceleration", "Offroad", "Boost", "Handling" };

    public static long For(string stat, int tier)
    {
        var index = Array.IndexOf(Stats, stat);
        if (index < 0) throw new ArgumentException($"Unknown upgrade stat '{stat}'", nameof(stat));
        if (tier < 1 || tier > UpgradeProgressions.MaxTier)
            throw new ArgumentOutOfRangeException(nameof(tier), tier, $"Tier must be between 1 and {UpgradeProgressions.MaxTier}.");
        return BaseId + LocationsOffset + index * StatStride + tier;
    }
}
