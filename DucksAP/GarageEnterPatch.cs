using HarmonyLib;
using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;

namespace DucksAP;

/// <summary>
/// Postfix on <c>Garage.OnTriggerEnter</c> that re-colours the five per-stat
/// tier-square rows to match the car's current stats when the player drives
/// into the garage trigger. The stock game only paints a square green inside
/// <c>Garage.UpgradeX</c>, so after <see cref="CarStartPatch"/> respawns the
/// car at earned tiers the garage UI would spawn blank.
///
/// Reaches the five private <c>Image[]</c> fields (speedUI / accelerationUI /
/// offroadUI / boostUI / handlingUI) through Harmony's <c>Traverse</c> rather
/// than reflecting manually. Green colour matches the <c>Garage.green</c> field
/// the stock code uses (<c>new Color(0f, 76f/85f, 18f/85f)</c>).
/// </summary>
[HarmonyPatch(typeof(Garage), "OnTriggerEnter")]
internal static class GarageEnterPatch
{
    private static readonly Color GarageGreen = new Color(0f, 76f / 85f, 18f / 85f);

    private static readonly (string Field, string Stat, System.Func<Car, float> Read)[] Rows =
    {
        ("speedUI",        "Speed",        c => c.arcadeVehicleController.onRoadSpeed),
        ("accelerationUI", "Acceleration", c => c.arcadeVehicleController.accelaration),
        ("offroadUI",      "Offroad",      c => c.arcadeVehicleController.offRoadMultiplier),
        ("boostUI",        "Boost",        c => c.arcadeVehicleController.boostForce),
        ("handlingUI",     "Handling",     c => c.arcadeVehicleController.turn),
    };

    private static void Postfix(Garage __instance, Collider other)
    {
        if (other == null || !other.CompareTag("Player")) return;
        var pv = other.GetComponent<PhotonView>();
        if (pv == null || !pv.IsMine) return;

        // The stock method uses __instance.localPlayer for the upgrade logic,
        // but that field might not be populated yet on the first trigger.
        // The player's Car is the triggering object, so prefer that.
        var car = other.GetComponent<Car>() ?? __instance.localPlayer;
        if (car == null || car.arcadeVehicleController == null) return;

        foreach (var row in Rows)
        {
            var count = GarageUi.GreenSquareCount(row.Stat, row.Read(car));
            PaintRow(__instance, row.Field, count);
        }
    }

    private static void PaintRow(Garage garage, string fieldName, int count)
    {
        var images = Traverse.Create(garage).Field(fieldName).GetValue<Image[]>();
        if (images == null) return;
        var limit = count < images.Length ? count : images.Length;
        for (var i = 0; i < limit; i++)
            if (images[i] != null) images[i].color = GarageGreen;
    }
}
