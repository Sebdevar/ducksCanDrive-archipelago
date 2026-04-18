using HarmonyLib;
using UnityEngine.SceneManagement;

namespace DucksAP;

/// <summary>
/// Postfix on <c>TimeTrialCar.FinishTimeTrial</c>. The method runs when the
/// player crosses the finish line of an offline time-trial scene, so a scene
/// lookup against <see cref="TimeTrialLocationIds.Tracks"/> tells us which
/// track was run and whether the time beat par.
/// Fires one location check for the finish, plus optionally a second for
/// beating par (strict less-than, matching the game's own achievement test).
/// </summary>
[HarmonyPatch(typeof(TimeTrialCar), nameof(TimeTrialCar.FinishTimeTrial))]
internal static class TimeTrialPatch
{
    private static void Postfix(TimeTrialCar __instance)
    {
        var sceneName = SceneManager.GetActiveScene().name;
        var index = TimeTrialLocationIds.IndexOfScene(sceneName);
        if (index < 0) return;

        var track = TimeTrialLocationIds.Tracks[index];
        LocationRouter.OnTimeTrialFinish(track.Display, index);

        if (track.ParSeconds.HasValue &&
            TimeTrialLocationIds.BeatsPar(__instance.totalTimer, track.ParSeconds.Value))
        {
            LocationRouter.OnTimeTrialPar(track.Display, index);
        }
    }
}
