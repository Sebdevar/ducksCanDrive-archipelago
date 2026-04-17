using MelonLoader;

namespace DucksAP;

/// <summary>
/// Receives "something happened" events from Harmony patches and dispatches
/// location checks to the AP client. The client is optional — when it's null
/// (offline dev runs) we still log, which keeps Harmony-side debugging simple.
/// </summary>
internal static class LocationRouter
{
    public static ApClient? Client { get; set; }

    public static void OnUpgradeTier(string stat, int tier)
    {
        var id = UpgradeLocationIds.For(stat, tier);
        Melon<Mod>.Logger.Msg($"[location] Upgrade {stat} tier {tier} (id={id})");
        Client?.CheckLocation(id);
    }
}
