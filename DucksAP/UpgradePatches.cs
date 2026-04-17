using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MelonLoader;

namespace DucksAP;

/// <summary>
/// Single Harmony patch class covering all five <c>Garage.Upgrade*</c> methods.
/// Prefix gates the upgrade against AP-delivered progressives (skipping the
/// original method if the player hasn't earned the right); postfix diffs the
/// stat and forwards clean tier advances to <see cref="LocationRouter"/>.
/// Money-gated no-ops, max-tier clicks, and AP-denied clicks all resolve to
/// "no location check" via the before/after diff.
/// </summary>
[HarmonyPatch]
internal static class UpgradePatches
{
    /// <summary>Callback that returns how many `Progressive &lt;stat&gt;` items
    /// we've received from the server. Default is "effectively infinite" so
    /// offline dev runs without a server behave as before (ungated).</summary>
    public static Func<string, int> ReceivedCount { get; set; } = _ => int.MaxValue;

    private readonly struct Target
    {
        public Target(string stat, Func<Car, float> read) { Stat = stat; Read = read; }
        public string Stat { get; }
        public Func<Car, float> Read { get; }
    }

    private static readonly Dictionary<string, Target> Methods = new()
    {
        ["UpgradeSpeed"]        = new("Speed",        c => c.arcadeVehicleController.onRoadSpeed),
        ["UpgradeAcceleration"] = new("Acceleration", c => c.arcadeVehicleController.accelaration),
        ["UpgradeOffroad"]      = new("Offroad",      c => c.arcadeVehicleController.offRoadMultiplier),
        ["UpgradeBoost"]        = new("Boost",        c => c.arcadeVehicleController.boostForce),
        ["UpgradeHandling"]     = new("Handling",     c => c.arcadeVehicleController.turn),
    };

    private static IEnumerable<MethodBase> TargetMethods()
    {
        foreach (var name in Methods.Keys)
            yield return AccessTools.Method(typeof(Garage), name);
    }

    private static bool Prefix(MethodBase __originalMethod, Garage __instance, out float __state)
    {
        var target = Methods[__originalMethod.Name];
        __state = target.Read(__instance.localPlayer);
        var refusal = UpgradePermission.CheckRefusal(target.Stat, __state, ReceivedCount(target.Stat));
        if (refusal == UpgradeRefusal.None) return true;

        Melon<Mod>.Logger.Msg($"[gate] refused {target.Stat}: {Describe(refusal, target.Stat)}");
        return false;
    }

    private static string Describe(UpgradeRefusal refusal, string stat) => refusal switch
    {
        UpgradeRefusal.AlreadyMaxed => "already fully upgraded",
        UpgradeRefusal.NotEnoughProgressives => $"awaiting Progressive {stat} from Archipelago",
        UpgradeRefusal.OffGridValue => "off-grid stat value (corrupt save?)",
        UpgradeRefusal.UnknownStat => "unknown stat (bug)",
        _ => "refused",
    };

    private static void Postfix(MethodBase __originalMethod, Garage __instance, float __state)
    {
        var target = Methods[__originalMethod.Name];
        var after = target.Read(__instance.localPlayer);
        var tier = UpgradeProgressions.TierReached(target.Stat, __state, after);
        if (tier is int t)
            LocationRouter.OnUpgradeTier(target.Stat, t);
    }
}
