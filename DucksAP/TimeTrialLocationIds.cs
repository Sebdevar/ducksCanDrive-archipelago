using System.Collections.Generic;

namespace DucksAP;

/// <summary>
/// Mirrors the time-trial tables in the duckscandrive APWorld
/// (`locations.py`). Each track has a Unity scene name, a human-readable
/// display name, and an optional par time in seconds. Finish-location ids
/// live at `+0x300 + index`; par-location ids at `+0x400 + index`. Banana
/// is the only track with no par — the par-id slot at its index is unused.
///
/// Pars use strict less-than comparison to match <c>TimeTrialCar.FinishTimeTrial</c>
/// in the stock game (e.g. <c>if (totalTimer &lt; 35f)</c>).
/// </summary>
internal static class TimeTrialLocationIds
{
    public const long BaseId = UpgradeLocationIds.BaseId;
    public const long FinishOffset = 0x300;
    public const long ParOffset = 0x400;

    public readonly struct Track
    {
        public Track(string sceneName, string display, float? parSeconds)
        {
            SceneName = sceneName;
            Display = display;
            ParSeconds = parSeconds;
        }

        public string SceneName { get; }
        public string Display { get; }
        public float? ParSeconds { get; }
    }

    public static readonly IReadOnlyList<Track> Tracks = new[]
    {
        new Track("Duck Circuit Offline",   "Duck Circuit",   35f),
        new Track("Lake Loop Offline",      "Lake Loop",      40f),
        new Track("Quack Crossing Offline", "Quack Crossing", 45f),
        new Track("Wing Circuit Offline",   "Wing Circuit",   54f),
        new Track("Blackbill Ship Offline", "Blackbill Ship", 95f),
        new Track("Bill Beach Offline",     "Bill Beach",     90f),
        new Track("Banana Offline",         "Banana",         null),
    };

    public static int IndexOfScene(string sceneName)
    {
        for (var i = 0; i < Tracks.Count; i++)
            if (Tracks[i].SceneName == sceneName) return i;
        return -1;
    }

    public static long FinishIdFor(int index) => BaseId + FinishOffset + index;
    public static long ParIdFor(int index) => BaseId + ParOffset + index;

    /// <summary>
    /// Strict less-than, matching the stock <c>TimeTrialCar.FinishTimeTrial</c>
    /// achievement checks.
    /// </summary>
    public static bool BeatsPar(float totalSeconds, float parSeconds) => totalSeconds < parSeconds;
}
