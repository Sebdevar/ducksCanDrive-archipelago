using System.Collections.Generic;

namespace DucksAP;

/// <summary>
/// Pure mapping of each upgradable stat to its tier-value ladder, mirroring
/// the `Garage.Upgrade*` methods in the game's Assembly-CSharp. Index 0 is the
/// starting value (no upgrade); indices 1..5 are the five purchase tiers.
/// </summary>
internal static class UpgradeProgressions
{
    public const int MaxTier = 5;

    public static readonly IReadOnlyDictionary<string, IReadOnlyList<float>> Tiers =
        new Dictionary<string, IReadOnlyList<float>>
        {
            ["Speed"]        = new[] { 100f,  105f,  110f,  115f,  120f,  125f  },
            ["Acceleration"] = new[] { 20f,   21f,   22f,   23f,   24f,   25f   },
            ["Offroad"]      = new[] { 0.5f,  0.6f,  0.7f,  0.8f,  0.9f,  1.0f  },
            ["Boost"]        = new[] { 50f,   52.5f, 55f,   57.5f, 60f,   62.5f },
            ["Handling"]     = new[] { 5f,    5.25f, 5.5f,  5.75f, 6f,    6.25f },
        };

    /// <summary>
    /// Returns the game's stat value at the given tier index (0 = baseline,
    /// <see cref="MaxTier"/> = fully upgraded). Values outside [0, MaxTier] are
    /// clamped — callers pass raw AP progressive counts that may exceed the
    /// ladder in degenerate seeds.
    /// </summary>
    public static float ValueAtTier(string stat, int tier)
    {
        if (!Tiers.TryGetValue(stat, out var ladder))
            throw new System.ArgumentException($"Unknown upgrade stat '{stat}'", nameof(stat));
        var clamped = tier < 0 ? 0 : (tier > MaxTier ? MaxTier : tier);
        return ladder[clamped];
    }

    /// <summary>
    /// Returns the tier index (1..<see cref="MaxTier"/>) that was just reached by a single
    /// Garage upgrade, or <c>null</c> if the change does not correspond to a clean
    /// single-step advance (money-gated no-op, already maxed, off-grid value, etc.).
    /// </summary>
    public static int? TierReached(string stat, float before, float after)
    {
        if (!Tiers.TryGetValue(stat, out var ladder)) return null;
        var beforeIdx = IndexOf(ladder, before);
        var afterIdx = IndexOf(ladder, after);
        if (beforeIdx < 0 || afterIdx < 0) return null;
        if (afterIdx != beforeIdx + 1) return null;
        return afterIdx;
    }

    private static int IndexOf(IReadOnlyList<float> list, float value)
    {
        for (var i = 0; i < list.Count; i++)
            if (list[i] == value) return i;
        return -1;
    }
}
