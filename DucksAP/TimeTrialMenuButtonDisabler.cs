using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace DucksAP;

/// <summary>
/// Visible counterpart to <see cref="TimeTrialMenuPatches"/>: walks the
/// Track Select scene's Button hierarchy, matches each button's persistent
/// onClick listener (as configured in the Unity inspector) to one of the
/// <see cref="TimeTrialMenuPatches.MethodToScene"/> entries, and sets
/// <c>interactable</c> based on whether the AP unlock has been received.
///
/// Called from <see cref="Mod.OnSceneWasLoaded"/> whenever the Track
/// Select scene loads, so every menu-open gets fresh button state. Unlocks
/// received while the menu is already on-screen won't refresh mid-session —
/// the user has to leave and re-enter the menu for the buttons to update,
/// which is acceptable since this is a rare transient state.
/// </summary>
internal static class TimeTrialMenuButtonDisabler
{
    public const string TrackSelectSceneName = "Track Select";

    public static void Apply()
    {
        var menu = Object.FindObjectOfType<TimeTrialMenu>();
        if (menu == null) return;

        var buttons = menu.GetComponentsInChildren<Button>(includeInactive: true);
        foreach (var button in buttons)
        {
            if (button == null) continue;
            var scene = FindTargetScene(button);
            if (scene is null) continue;
            button.interactable = TimeTrialMenuPatches.IsTrackUnlocked(scene);
        }
        Melon<Mod>.Logger.Msg("[menu] refreshed Track Select button states");
    }

    private static string? FindTargetScene(Button button)
    {
        var events = button.onClick;
        var count = events.GetPersistentEventCount();
        for (var i = 0; i < count; i++)
        {
            var methodName = events.GetPersistentMethodName(i);
            if (methodName is null) continue;
            if (TimeTrialMenuPatches.MethodToScene.TryGetValue(methodName, out var scene))
                return scene;
        }
        return null;
    }
}
