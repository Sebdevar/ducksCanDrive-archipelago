using HarmonyLib;
using MelonLoader;
using UnityEngine;

namespace DucksAP;

/// <summary>
/// Tracks every successful Garage purchase against the persistent
/// per-seed money-spent counter. <c>Car.UpgradeFee</c> runs once per
/// successful upgrade (the stock <c>Garage.Upgrade*</c> only calls it
/// after the money check passes, and our <see cref="UpgradePatches"/>
/// prefix has already enforced the AP gate by this point), so a postfix
/// here is 1-to-1 with real tier spends.
/// </summary>
[HarmonyPatch(typeof(Car), nameof(Car.UpgradeFee))]
internal static class UpgradeFeePatch
{
    public const int UpgradeCost = 500;

    private static void Postfix()
    {
        var key = SeedContext.MoneySpentKey;
        var spent = PlayerPrefs.GetInt(key, 0) + UpgradeCost;
        PlayerPrefs.SetInt(key, spent);
        PlayerPrefs.Save();
        Melon<Mod>.Logger.Msg(
            $"[car] spent $500 (lifetime ${spent} of ${CarStartPatch.StartingMoney} spent for seed '{SeedContext.SeedName}')");
    }
}
