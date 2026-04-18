using System;
using HarmonyLib;
using MelonLoader;
using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DucksAP;

/// <summary>
/// Re-shapes the City-scene spawn for the local player:
///
/// * The stock <c>Car.Start</c> resets all five upgrade stats to defaults on
///   every City entry and leaves <c>money</c> at the field initializer 100.
///   AP is the real progression gate, so we top money up to enough for every
///   tier in the seed and re-apply AP-earned tiers to the car. Without the
///   re-apply, players had to manually re-buy every tier they'd already
///   earned each time they re-entered the city — tedious and spammed no-op
///   location checks at the server.
/// * We also refresh the money UI text directly because the stock game only
///   rewrites it inside UpgradeFee / PayDay, so the new balance would
///   otherwise stay hidden until the player's first transaction.
/// * <see cref="SaveSystem.SaveCar"/> is called at the end so subsequent
///   time-trial scenes load the AP-derived stats instead of the stock
///   game's saved defaults.
/// </summary>
[HarmonyPatch(typeof(Car), "Start")]
internal static class CarStartPatch
{
    /// <summary>
    /// Money the car spawns with on every City entry. Seeded from
    /// <see cref="SlotSettings.DefaultStartingMoney"/> and overwritten by the
    /// server's <c>slot_data.starting_money</c> when <see cref="ApClient"/>
    /// processes the Connected packet.
    /// </summary>
    public static int StartingMoney { get; set; } = SlotSettings.DefaultStartingMoney;

    private const int CityBuildIndex = 3;

    /// <summary>Callback that returns the highest contiguous upgrade tier the
    /// player has already checked in-game for the given stat (0..5). Drives
    /// the stat-respawn logic so the player lands at exactly the tier they
    /// already bought, not at the tier their inventory would permit — those
    /// two numbers differ whenever Fill cross-places progressives.
    /// Default of 0 keeps offline dev runs benign.</summary>
    public static Func<string, int> HighestCheckedTier { get; set; } = _ => 0;

    private static void Postfix(Car __instance)
    {
        // Car.Start destroys the Rigidbody on remote players' cars and returns
        // early. Our postfix still runs; guard via PhotonView so we don't
        // overwrite a remote player's perceived stats with ours.
        var pv = __instance.GetComponent<PhotonView>();
        if (pv != null && !pv.IsMine) return;

        if (SceneManager.GetActiveScene().buildIndex != CityBuildIndex) return;

        TopUpMoney(__instance);
        ApplyApTiers(__instance);
    }

    private static void TopUpMoney(Car car)
    {
        var spent = PlayerPrefs.GetInt(SeedContext.MoneySpentKey, 0);
        var remaining = MoneyBudget.RemainingForEntry(StartingMoney, spent);

        // Overwrite whatever the prefab seeded (stock game puts $500 here on
        // every City entry); the AP option is the sole cross-session money
        // source under this policy.
        car.money = remaining;
        if (car.moneyText != null)
            car.moneyText.text = "$" + car.money.ToString("0");

        if (remaining > 0)
            Melon<Mod>.Logger.Msg(
                $"[car] city session: money set to ${remaining} (${spent} of ${StartingMoney} spent for seed '{SeedContext.SeedName}')");
        else
            Melon<Mod>.Logger.Msg(
                $"[car] money budget exhausted (${spent} of ${StartingMoney} spent for seed '{SeedContext.SeedName}')");
    }

    private static void ApplyApTiers(Car car)
    {
        var avc = car.arcadeVehicleController;
        if (avc == null) return;

        var speed = HighestCheckedTier("Speed");
        var accel = HighestCheckedTier("Acceleration");
        var offroad = HighestCheckedTier("Offroad");
        var boost = HighestCheckedTier("Boost");
        var handling = HighestCheckedTier("Handling");

        avc.onRoadSpeed = UpgradeProgressions.ValueAtTier("Speed", speed);
        avc.accelaration = UpgradeProgressions.ValueAtTier("Acceleration", accel);
        avc.offRoadMultiplier = UpgradeProgressions.ValueAtTier("Offroad", offroad);
        avc.boostForce = UpgradeProgressions.ValueAtTier("Boost", boost);
        avc.turn = UpgradeProgressions.ValueAtTier("Handling", handling);

        SaveSystem.SaveCar(avc);
        Melon<Mod>.Logger.Msg(
            $"[car] respawned at checked tiers: Speed={speed} Accel={accel} Offroad={offroad} Boost={boost} Handling={handling}");
    }
}
