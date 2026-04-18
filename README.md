# DucksAP — MelonLoader client for Archipelago

Client-side mod that bridges *Ducks Can Drive* (Steam app 2472840) to an
Archipelago multiworld. Ships alongside the `duckscandrive` APWorld living
in the sibling [Archipelago fork](../Archipelago/worlds/duckscandrive/).

Feature-complete for solo and multi play:

- Harmony patches on `Garage.Upgrade*`, `Book.OnTriggerEnter`,
  `TimeTrialCar.FinishTimeTrial`, `Car.Start`, `Car.UpgradeFee`,
  `Garage.OnTriggerEnter`, and `TimeTrialMenu.Load*`.
- Strict upgrade gate (N progressives = N tiers buyable).
- Single money budget per seed, set by the `starting_money` option, shared across every city entry and persistent between sessions.
- Per-track unlock gating with greyed-out menu buttons in Track Select.
- On-screen overlay for AP events (connect, item received, goal).
- Auto-reconnect with exponential backoff and `ReceivedItems` dedup so
  mid-session server hiccups don't require a game relaunch.

## Prereqs

- *Ducks Can Drive* installed (default path assumed: `E:\SteamLibrary\steamapps\common\Ducks Can Drive`)
- .NET SDK 8.x on PATH (`dotnet build` / `dotnet test`). JetBrains Rider works too.
- MelonLoader installed into the game folder (instructions below)

## Install MelonLoader into the game

1. Download **MelonLoader x64** from <https://melonwiki.xyz/> or <https://github.com/LavaGang/MelonLoader/releases> (pick the latest `MelonLoader.x64.zip`).
2. Extract the zip **into the game folder** (`E:\SteamLibrary\steamapps\common\Ducks Can Drive`) so you end up with a `MelonLoader\` folder next to `Ducks Can Drive.exe`.
3. Launch the game once — MelonLoader bootstraps itself and creates `Mods\`, `Plugins\`, and `UserData\` folders.

> If the default game path differs on your machine, set the `DUCKS_DIR` environment variable or edit `Directory.Build.props` to point at your install.

## Build & test

```bash
dotnet build DucksAP.sln          # compiles + deploys DucksAP.dll to <game>\Mods
dotnet test DucksAP.sln           # runs xUnit tests against pure-logic surface
dotnet build -p:CopyToMods=false  # skip the auto-deploy step
```

## Configure

First launch creates `<game>\UserData\DucksAP.cfg`. Edit it to point at your server:

```toml
[DucksAP]
server = "ws://localhost:38281"
slot   = "Sebdevar"
password = ""
```

Leave `server` blank to skip the WebSocket connect (useful while developing patches offline).

## Verify

1. Run the game.
2. Tab to the MelonLoader console window (opens alongside the game), or watch the top-left of the game screen for the AP event overlay.
3. Expected on a fresh connect:
   ```
   [DucksAP] [ap] connected to ws://localhost:38281
   [DucksAP] [ap] seed_name = ...
   [DucksAP] [ap] <- Connected
   [DucksAP] [ap] slot_data: starting_money = $12500
   ```
4. Drive into the city, enter the garage trigger. Expected:
   ```
   [DucksAP] [car] city session: money set to $12500 ...
   [DucksAP] [car] respawned at checked tiers: Speed=0 Accel=0 ...
   [DucksAP] [menu] refreshed Track Select button states
   ```
5. Buy an upgrade you have the progressive for — expected `[location] Upgrade ... tier N`, `LocationChecks (1)`, and a `Received ...` overlay line.

Locked upgrades log `[gate] refused ... : awaiting Progressive ... from Archipelago`. Locked tracks appear greyed out in the Track Select menu.

## Layout

```
ducks-archipelago/
├── DucksAP.sln
├── Directory.Build.props           # DucksDir / GameManagedDir / MelonDir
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
│   ├── DucksAP.Tests.csproj
│   ├── UpgradeProgressionsTests.cs
│   ├── UpgradePermissionTests.cs
│   ├── UpgradeLocationIdsTests.cs
│   ├── ProgressiveItemIdsTests.cs
│   ├── InventoryTests.cs
│   ├── BookLocationIdsTests.cs
│   ├── TimeTrialLocationIdsTests.cs
│   ├── TrackUnlockItemIdsTests.cs
│   ├── FillerItemIdsTests.cs
│   ├── GarageUiTests.cs
│   ├── CheckedLocationsTests.cs
│   ├── SlotSettingsTests.cs
│   ├── MoneyBudgetTests.cs
│   ├── MessageLogTests.cs
│   ├── ReconnectBackoffTests.cs
│   └── ReceivedItemsDedupTests.cs
└── README.md
```
