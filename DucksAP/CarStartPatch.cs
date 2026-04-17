using HarmonyLib;
using MelonLoader;
using UnityEngine.SceneManagement;

namespace DucksAP;

/// <summary>
/// `Car.Start` in the stock game resets all five upgrade stats to their
/// defaults on every City entry (buildIndex == 3) and leaves <c>money</c> at
/// the field initializer value of 100 — far short of the $500 per upgrade.
///
/// The AP tier-gate (in <see cref="UpgradePatches"/>) handles progression,
/// so in-game money becomes sugar: we top it up to enough for every tier in
/// the seed and also refresh the money UI text, which the stock game only
/// rewrites on transactions and would otherwise display its prefab default
/// until the player's first successful purchase.
/// </summary>
[HarmonyPatch(typeof(Car), "Start")]
internal static class CarStartPatch
{
    // 25 tiers × $500 = $12,500. Enough to buy everything AP could unlock in a
    // single city session, so the game's own money-gate never blocks an AP-
    // permitted upgrade. Will move behind a per-slot AP option in a later pass.
    public const int StartingMoney = 12500;
    private const int CityBuildIndex = 3;

    private static void Postfix(Car __instance)
    {
        if (SceneManager.GetActiveScene().buildIndex != CityBuildIndex) return;
        if (__instance.money >= StartingMoney) return;
        __instance.money = StartingMoney;
        if (__instance.moneyText != null)
            __instance.moneyText.text = "$" + __instance.money.ToString("0");
        Melon<Mod>.Logger.Msg($"[car] city session: money topped up to ${StartingMoney}");
    }
}
