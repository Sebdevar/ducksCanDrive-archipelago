# DucksAP — MelonLoader client for Archipelago

Client-side mod that bridges *Ducks Can Drive* (Steam app 2472840) to an
Archipelago multiworld. Upgrades, books, and time-trials all send their
checks automatically once you're connected.

## Install

1. Install **MelonLoader**: download the latest `MelonLoader.x64.zip` from the [MelonLoader releases page](https://github.com/LavaGang/MelonLoader/releases) and extract it into the game folder. (You can find the folder via Steam → right-click the game → *Manage* → *Browse local files*.)
2. Launch *Ducks Can Drive* once, then close it — this lets MelonLoader create its `Mods\`, `Plugins\`, and `UserData\` subfolders.
3. Drop `DucksAP.dll` into the new `Mods\` folder.
4. Launch the game once more and close it — the mod writes a default `UserData\DucksAP.cfg` on first run.

## Connect

Edit `UserData\DucksAP.cfg`:

```toml
[DucksAP]
server   = "ws://localhost:38281"
slot     = "YourSlotName"
password = ""
```

Launch the game. A *Connected to Archipelago* message appears top-left; from that point on every in-game action feeds the multiworld — buy an upgrade (once AP has delivered the matching progressive), grab a book, finish a time-trial, and the relevant location check fires.

See the [APWorld's setup guide](../Archipelago/worlds/duckscandrive/docs/setup_en.md) for a walkthrough of the game's systems and per-slot options (`starting_money`, `include_banana`, `include_par_times`).

## Build from source (optional)

Only needed if you want to hack on the mod — a prebuilt `DucksAP.dll` is the easier path for most players. Requires the **.NET SDK 8.x** on PATH.

```bash
dotnet build DucksAP.sln          # compiles + deploys to <game>\Mods
dotnet test DucksAP.sln           # runs xUnit tests on the pure-logic surface
dotnet build -p:CopyToMods=false  # skip the auto-deploy step
```

The build's deploy target is `$(DucksDir)\Mods`. If your game isn't at the placeholder path in `Directory.Build.props`, override it via the `DUCKS_DIR` environment variable or edit that file locally.

## Layout

```
ducks-archipelago/
├── DucksAP.sln
├── Directory.Build.props
├── DucksAP/
│   ├── DucksAP.csproj
│   ├── Mod.cs                      # MelonMod entry + OnGUI overlay + lifecycle
│   ├── ApClient.cs                 # WebSocket client, handshake, reconnect loop
│   ├── Inventory.cs                # progressives + track-unlocks received
│   ├── CheckedLocations.cs         # seed-scoped set from Connected packet
│   ├── MessageLog.cs               # on-screen AP event overlay
│   ├── SeedContext.cs              # seed_name-scoped PlayerPrefs key namespace
│   ├── SlotSettings.cs             # slot_data parse (starting_money, etc.)
│   ├── MoneyBudget.cs              # pure lifetime-cap math
│   ├── ReconnectBackoff.cs         # exponential 1s → 30s schedule
│   ├── ReceivedItemsDedup.cs       # batch-index dedup for replays
│   ├── LocationRouter.cs           # dispatches location events → ApClient
│   ├── UpgradePatches.cs           # Garage.Upgrade* gate + check
│   ├── UpgradePermission.cs        # pure gate rule (N progs → N tiers)
│   ├── UpgradeProgressions.cs      # stat ladders (values per tier)
│   ├── UpgradeLocationIds.cs       # upgrade location id math
│   ├── ProgressiveItemIds.cs       # progressive item id math
│   ├── CarStartPatch.cs            # respawn stats + set money from AP pool
│   ├── UpgradeFeePatch.cs          # track $500 spends in PlayerPrefs
│   ├── GarageEnterPatch.cs         # repaint tier squares on entry
│   ├── GarageUi.cs                 # pure tier-count helper
│   ├── BookPatch.cs                # Book.OnTriggerEnter → location check
│   ├── BookLocationIds.cs          # book location id math
│   ├── TimeTrialPatch.cs           # FinishTimeTrial → finish + par checks
│   ├── TimeTrialLocationIds.cs     # track table + id math
│   ├── TimeTrialMenuPatches.cs     # Load* prefix gate on unlock
│   ├── TimeTrialMenuButtonDisabler.cs # greys out locked buttons
│   ├── TrackUnlockItemIds.cs       # track-unlock item id math
│   └── FillerItemIds.cs            # Rubber Duck name lookup
├── DucksAP.Tests/
│   └── ... (16 xUnit classes covering the pure-logic surface)
└── README.md
```
