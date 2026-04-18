using System.Runtime.CompilerServices;
using MelonLoader;

[assembly: MelonInfo(typeof(DucksAP.Mod), DucksAP.Mod.Name, DucksAP.Mod.Version, "sebdevar")]
[assembly: MelonGame("Joseph Cook", "Ducks Can Drive")]
[assembly: InternalsVisibleTo("DucksAP.Tests")]

namespace DucksAP;

public sealed class Mod : MelonMod
{
    public const string Name = "DucksAP";
    public const string Version = "0.0.1";

    private MelonPreferences_Category _prefs = null!;
    private MelonPreferences_Entry<string> _server = null!;
    private MelonPreferences_Entry<string> _slot = null!;
    private MelonPreferences_Entry<string> _password = null!;

    private ApClient? _ap;
    private Inventory? _inventory;
    private CheckedLocations? _checkedLocations;

    public override void OnInitializeMelon()
    {
        LoggerInstance.Msg($"{Name} v{Version} loaded.");

        _prefs = MelonPreferences.CreateCategory("DucksAP");
        _prefs.SetFilePath("UserData/DucksAP.cfg", autoload: true);
        _server = _prefs.CreateEntry("server", "", description: "Archipelago server URL, e.g. ws://localhost:38281");
        _slot = _prefs.CreateEntry("slot", "", description: "Slot name configured in the multiworld yaml");
        _password = _prefs.CreateEntry("password", "", description: "Optional server password");

        _inventory = new Inventory();
        _checkedLocations = new CheckedLocations();
        _ap = new ApClient(_server.Value, _slot.Value, _password.Value, _inventory, _checkedLocations, LoggerInstance);
        LocationRouter.Client = _ap;
        UpgradePatches.ReceivedCount = _inventory.Progressives;
        CarStartPatch.HighestCheckedTier = _checkedLocations.MaxContiguousTier;
        TimeTrialMenuPatches.IsTrackUnlocked = _inventory.IsTrackUnlocked;
        _ap.Start();
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        if (sceneName == TimeTrialMenuButtonDisabler.TrackSelectSceneName)
            TimeTrialMenuButtonDisabler.Apply();
    }

    public override void OnDeinitializeMelon()
    {
        LocationRouter.Client = null;
        UpgradePatches.ReceivedCount = _ => int.MaxValue;
        CarStartPatch.HighestCheckedTier = _ => 0;
        TimeTrialMenuPatches.IsTrackUnlocked = _ => true;
        _ap?.Stop();
        _ap = null;
        _inventory = null;
        _checkedLocations = null;
    }
}
