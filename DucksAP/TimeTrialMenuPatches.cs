using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MelonLoader;

namespace DucksAP;

/// <summary>
/// Hard-gates each time-trial menu button: if the matching track-unlock item
/// hasn't been received from the server, the stock <c>SceneManager.LoadScene</c>
/// call is skipped via a Prefix-returns-false. Banana isn't in the menu —
/// it's the secret scene the 10-minute city timeout loads — so it's gated
/// implicitly by the access rule on the APWorld side.
/// </summary>
[HarmonyPatch]
internal static class TimeTrialMenuPatches
{
    /// <summary>Callback that returns whether a given Unity scene name's
    /// track-unlock item has been received. Default of <c>true</c> leaves
    /// the menu fully open when offline or before the handshake completes.</summary>
    public static Func<string, bool> IsTrackUnlocked { get; set; } = _ => true;

    /// <summary>Maps each <c>TimeTrialMenu.Load*</c> method name to the Unity
    /// scene it loads. Also consumed by <see cref="TimeTrialMenuButtonDisabler"/>
    /// to match menu buttons to their target scene via persistent onClick
    /// listeners.</summary>
    internal static readonly Dictionary<string, string> MethodToScene = new()
    {
        ["LoadDuckCircuit"]   = "Duck Circuit Offline",
        ["LoadLakeLoop"]      = "Lake Loop Offline",
        ["LoadQuackCrossing"] = "Quack Crossing Offline",
        ["LoadBillBeach"]     = "Bill Beach Offline",
        ["LoadShip"]          = "Blackbill Ship Offline",
        ["LoadWing"]          = "Wing Circuit Offline",
    };

    private static IEnumerable<MethodBase> TargetMethods()
    {
        foreach (var name in MethodToScene.Keys)
            yield return AccessTools.Method(typeof(TimeTrialMenu), name);
    }

    private static bool Prefix(MethodBase __originalMethod)
    {
        var scene = MethodToScene[__originalMethod.Name];
        if (IsTrackUnlocked(scene)) return true;
        Melon<Mod>.Logger.Msg($"[menu] refused '{scene}': awaiting '{scene}' unlock from Archipelago");
        return false;
    }
}
