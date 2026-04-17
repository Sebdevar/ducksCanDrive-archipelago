using HarmonyLib;
using MelonLoader;
using UnityEngine.SceneManagement;

namespace DucksAP;

/// <summary>
/// `Car.Start` in the stock game does two things every time the car loads into
/// the City scene (buildIndex == 3): it resets all five upgrade stats to their
/// defaults and leaves <c>money</c> at the field initializer value of 100 —
/// far short of the $500 an upgrade costs. That makes sphere-1 impossible
/// without grinding the Photon city-delivery loop for cash.
///
/// This postfix nudges money up to <see cref="StartingMoney"/> on city entry
/// so the player can immediately exercise the AP-unlocked tier-1 checks.
/// The stat reset is left alone for now — the AP tier-gate (in
/// <see cref="UpgradePatches"/>) already makes illegal purchases a no-op, so
/// starting each session at baseline stats is consistent with the AP model.
/// </summary>
[HarmonyPatch(typeof(Car), "Start")]
internal static class CarStartPatch
{
    public const int StartingMoney = 2500; // enough for 5 tier-1 checks per city session
    private const int CityBuildIndex = 3;

    private static void Postfix(Car __instance)
    {
        if (SceneManager.GetActiveScene().buildIndex != CityBuildIndex) return;
        if (__instance.money >= StartingMoney) return;
        __instance.money = StartingMoney;
        Melon<Mod>.Logger.Msg($"[car] city session: money topped up to ${StartingMoney}");
    }
}
