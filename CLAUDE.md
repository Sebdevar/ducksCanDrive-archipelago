# DucksAP — Archipelago client for Ducks Can Drive

MelonLoader mod that will eventually bridge *Ducks Can Drive* (Steam app 2472840, free, by Joseph Cook, 2023) to an Archipelago multiworld. Active project, continued from work in the sibling Archipelago fork.

## Where things live

- **Mod project (this folder):** `E:\JetBrainsProjects\ducks-archipelago\`
- **Game install:** `E:\SteamLibrary\steamapps\common\Ducks Can Drive\`
- **Decompiled game source (ilspycmd 9.1 output, 58 .cs files):** `E:\JetBrainsProjects\Archipelago\.claude\decompiled\DucksCanDrive\`
- **Ilspycmd binary (net8 dotnet tool):** `E:\JetBrainsProjects\Archipelago\.claude\tools\ilspycmd\unpacked\tools\net8.0\any\ilspycmd.dll`
- **Archipelago fork (for the APWorld, not written yet):** `E:\JetBrainsProjects\Archipelago\`
- **Sibling AP project:** `E:\JetBrainsProjects\vc-archipelago\` (separate game — VC — unrelated code but same author pattern)
- **Game save:** `%LOCALAPPDATA%\..\LocalLow\Joseph Cook\Ducks Can Drive\car.dcd` (binary-serialized CarData: 5 floats)

## Confirmed facts about the game

- **Unity Mono** (not IL2CPP). `Assembly-CSharp.dll` is 73 KB — entire codebase is small.
- **`websocket-sharp.dll` already shipped** in the game's Managed folder — no extra dependency needed for AP server connection.
- **Steamworks.NET integrated.** `SetAchievement`/`GetAchievement`/`StoreStats` hooks exist.
- **Photon PUN** used for multiplayer. City (delivery) scene is Photon; time-trial scenes are fully offline.
- **Dev PDB leak:** Unity project path `C:\Users\joeyc\DuckDrive\...` → dev's Steam community handle likely "joeyc".

## Feasibility verdict: Feasible

## Content surface (fully mapped from decompile)

### Upgrades — `Garage.cs`
5 stats × 5 tiers = **25 upgrade locations**. Each tier costs $500. Button becomes `interactable=false` at tier 5 — ideal gate point.

| Stat | Values |
|---|---|
| `onRoadSpeed` | 100→105→110→115→120→125 |
| `accelaration` (sic) | 20→21→22→23→24→25 |
| `offRoadMultiplier` | 0.5→0.6→0.7→0.8→0.9→1.0 |
| `boostForce` | 50→52.5→55→57.5→60→62.5 |
| `turn` (handling) | 5→5.25→5.5→5.75→6→6.25 |

### Time-trial tracks — `TimeTrialCar.cs`
Scene names (all fully offline, no Photon):
- `Duck Circuit Offline` (par < 35s)
- `Lake Loop Offline` (par < 40s)
- `Quack Crossing Offline` (par < 45s)
- `Wing Circuit Offline` (par < 54s)
- `Blackbill Ship Offline` (par < 95s)
- `Bill Beach Offline` (par < 90s)
- `Banana Offline` (secret, no par — just finish)

### City session lifecycle — `Car.Start` (important gotcha)

Every time the car loads into scene buildIndex **3 (City)**, `Car.Start` resets **all 5 upgrade stats to their defaults** and writes them to `car.dcd`. So upgrades only persist *within* a city session and carry into time-trial scenes that load on top, but a new city entry wipes them. Money is a plain field with initializer `= 100`, never persisted. A fresh city entry therefore starts the player at 100/20/0.5/50/5 with $100 — not enough to check a single tier-1 location without grinding deliveries first.

Confirmed 2026-04-18 by reading `Car.Start` in decompile + matching `car.dcd` bytes after a session.

### Books — `Book.cs` / `BookManager.cs`
8 collectibles. GameObjects named `Book1`..`Book8`. `Book.OnTriggerEnter` sets `PlayerPrefs.SetInt(gameObject.name, 1)`. Finding all 8 unlocks all primary car colors + `ACH_BOOKS`.

### Steam achievements (14 total, all accounted for)
`ACH_UPGRADE`, `ACH_UPGRADE_ONE`, `ACH_UPGRADE_FULL`, `ACH_WINNER`, `ACH_WIN_10`, `ACH_WIN_100`, `ACH_DUCK_CIRCUIT`, `ACH_LAKE_LOOP`, `ACH_QUACK_CROSSING`, `ACH_WING_CIRCUIT`, `ACH_BLACKBILL_SHIP`, `ACH_BILL_BEACH`, `ACH_BANANA`, `ACH_BOOKS`.

### Cosmetics — `Cosmetics.cs`
9 primary colors (gated on all 8 books), gold color (`ACH_UPGRADE_FULL`), 3 duck skins + 3 hats (gated on specific TT par times), banana car (`ACH_BANANA`), penguin + supporter car (DLC-gated: 2582580 / 2546870).

### PlayerPrefs (resync surface)
- `Duck Circuit Offline`, `Lake Loop Offline`, `Quack Crossing Offline`, `Wing Circuit Offline`, `Blackbill Ship Offline`, `Bill Beach Offline`, `Banana Offline` — floats, default 6000
- `Wins`, `Seconds`, `Thirds` — aggregate medal counters (multiplayer only, not per-track)
- `Book1`..`Book8` — int, presence = found
- `Car Colour`, `Duck Skin`, `Duck Hat`, `SupporterCarChoice` — current equip

## AP scoping

Pool shape depends on the two APWorld toggles. Default (banana off, pars on) is **46 locations**:

| banana | pars | locations | items |
|:------:|:----:|:---------:|:-----:|
| off    | on   | 46        | 45    |
| on     | on   | 47        | 46    |
| off    | off  | 40        | 39    |
| on     | off  | 41        | 40    |

Breakdown: 25 upgrade tiers + 8 books + 6-or-7 TT finishes + 0-or-6 TT pars + 1 victory event. Upgrades require the multiplayer City scene, but the game supports private 1-player Photon rooms, so solo AP play works.

## BepInEx vs MelonLoader

**MelonLoader, chosen.** Installed. `MelonLoader/net35/MelonLoader.dll` + `0Harmony.dll` present. `Mods/`, `Plugins/`, `UserData/`, `UserLibs/` folders created by initial game launch.

## Patch points (all in `Mod.cs` or future patch files)

| Purpose | Target |
|---|---|
| Location check: upgrade bought | Postfix `Garage.UpgradeSpeed/Acceleration/Offroad/Boost/Handling` (already stubbed) |
| Item delivery: gate upgrade purchase | Prefix `Garage.UpgradeXxx` — skip if required AP item not received |
| Location check: TT finished / par time beaten | Postfix `TimeTrialCar.FinishTimeTrial` — `SceneManager.GetActiveScene().name` tells you which track |
| Location check: book found | Postfix `Book.OnTriggerEnter` — `gameObject.name` tells you which book |
| Item delivery: starting money / stats | Patch `Car.Start` |
| Item delivery: track unlocks | Disable TT menu buttons for tracks not yet received |
| Resync on AP connect | Read `PlayerPrefs` + `car.dcd` for completion state |

## Current status

- ✅ Feasibility assessed
- ✅ Assembly decompiled and mapped
- ✅ MelonLoader installed
- ✅ Mod project scaffolded — net472, HintPath → game folder
- ✅ Hello-World Harmony patches smoke-tested in game (2026-04-18): `DucksAP v0.0.1 loaded`, `UpgradeSpeed` postfix fires on click
- ✅ Refactor: one `UpgradePatches` class with `TargetMethods()` + `__state` prefix covers all 5 `Garage.Upgrade*` — filters money-gated no-ops via before/after diff, routes via pure `UpgradeProgressions.TierReached` → `LocationRouter`
- ✅ `DucksAP.Tests` xUnit project, 13 passing (`dotnet test`)
- ✅ `ApClient` — WebSocket (via shipped `websocket-sharp.dll`) + Newtonsoft (via MelonLoader's own copy), full Connect handshake verified against a live server (2026-04-18). Pending-checks queue buffers `LocationChecks` until `Connected` arrives. `ReceivedItems` and `ConnectionRefused` handlers in place (received items are logged; applying them to game state is next).
- ✅ `UpgradeLocationIds` / `ProgressiveItemIds` — C# mirror of the APWorld's ID math, unit-tested so drift between mod and APWorld fails loudly.
- ✅ APWorld (`E:\JetBrainsProjects\Archipelago\worlds\duckscandrive\`) — 25 upgrade locations, 25 progressive items, goal = fully upgraded car. 12 pytest tests green. `required_client_version = (0, 5, 0)`.
- ✅ Round-trip verified against live server (2026-04-18): buying an upgrade → `LocationChecks` → server `ReceivedItems` → logged client-side.
- ✅ `Inventory` + `UpgradePermission` + Harmony `Prefix` gate — strict rule (as of 2026-04-18): receiving N `Progressive <Stat>` items permits exactly N tier purchases of that stat, no free tier 1. APWorld mirrors with `required = data.tier`.
- ✅ Gate verified in-game (2026-04-18): reconnect replayed prior items into Inventory; Speed/Acceleration click at 105/21 logged `[gate] refused ...` without mutating state; Offroad Tier 2 permitted because one Progressive Offroad was already in hand; Fill had placed a Progressive Speed on Offroad Tier 2 to unblock the Speed ladder later. End-to-end AP ↔ mod ↔ game loop is solid.
- ✅ Root-caused the "car stats reset between sessions" observation: `Car.Start` explicitly resets stats on every City entry (see "City session lifecycle" above). Not a bug, a design choice.
- ✅ `CarStartPatch` — Harmony postfix, guarded by `PhotonView.IsMine`. On City entry: tops money up to $12,500, refreshes the money UI text, and **respawns the car at the highest contiguous tier the player has already checked** (per-stat, sourced from the server's `checked_locations` in the Connected packet via `CheckedLocations`). Distinct from received-count / gate logic: that still uses `Inventory`. SaveCar'd so time-trial scenes load the respawned stats.
- ✅ Garage-UI tier-square paint: `GarageEnterPatch` postfixes `Garage.OnTriggerEnter` and repaints the five private `Image[]` rows (`speedUI`/`accelerationUI`/`offroadUI`/`boostUI`/`handlingUI`) to match the car's current stats via `HarmonyLib.Traverse`. Pure helper `GarageUi.GreenSquareCount(stat, value)` is tested and feeds the paint count.
- ✅ Gate refusal messages now distinguish "already fully upgraded" from "awaiting Progressive X" (off-grid / unknown-stat cases too), driven by a new `UpgradeRefusal` enum + `UpgradePermission.CheckRefusal`.
- ✅ Seed-complete signal: `ApClient.MaybeSendGoal` sends `StatusUpdate { status: 30 (CLIENT_GOAL) }` once `Inventory.AllUpgradesReceived` flips true, and only once per session. That's the AP-level "I beat my game" notification.
- 🎉 **Solo-seed MVP complete (2026-04-18):** full AP loop — Connect → LocationChecks → ReceivedItems → in-game gate → car respawn at checked tiers → CLIENT_GOAL — verified end-to-end against a live server. Upgrade content pool (25 locations) fully exercised. Books, time-trials, and per-slot options are the next content/quality-of-life expansions.
- ✅ Books content (8 locations): `Book.OnTriggerEnter` Harmony postfix parses `gameObject.name` (Book1..Book8) and routes to `LocationRouter.OnBookFound`. APWorld extended with `Book 1`..`Book 8` locations + 8 `Rubber Duck` filler items (33 pool total). ID sub-range `0xDCD200..0xDCD208` for book locations; `0xDCD010` for the Rubber Duck filler.
- ✅ Time-trials content (13 locations): `TimeTrialCar.FinishTimeTrial` Harmony postfix reads `SceneManager.GetActiveScene().name` + `totalTimer` to fire a "Finish &lt;track&gt;" check and, when `totalTimer < par`, a "Beat par on &lt;track&gt;" check. 7 finishes (all tracks) + 6 pars (Banana has no par) = 13 new locations. Sub-ranges `0xDCD300..` finishes and `0xDCD400..` par-times.
- ✅ Per-track unlock gating: 7 new `Progressive`-classified items at `0xDCD020..0xDCD026` (one per track), each with `count=1`. `TimeTrialMenuPatches` hard-gates `TimeTrialMenu.Load*` via a Prefix-returns-false when the unlock item hasn't been received, so the stock menu buttons become no-ops until AP delivers the unlock. Banana has no menu button (loaded implicitly on 10-minute city timeout) so it's gated only by the APWorld access rule. Pool rebalanced: 25 progressives + 7 unlocks + 14 Rubber Ducks = 46 items / 46 non-victory locations.
- ✅ `starting_money` per-slot AP option: APWorld `StartingMoney` Range option (default 12,500) → `fill_slot_data` → mod's `ApClient.ApplySlotData` parses via `SlotSettings.ReadStartingMoney` and assigns to `CarStartPatch.StartingMoney`. Mutable static replaces the former const; defaults match on both sides.
- ✅ Per-seed money pool (replaces stock behaviour): `starting_money` is a lifetime budget shared across all City entries. `CarStartPatch` overwrites the prefab's stock $500 with `MoneyBudget.RemainingForEntry(starting_money, spent_so_far)`; `UpgradeFeePatch` posts every $500 spend to a `DucksAP_MoneySpent_<seed_name>` PlayerPrefs counter. Seed name comes from `RoomInfo.seed_name` via `SeedContext`. Deliveries still earn money in-session (stock `PayDay`) but don't persist — the AP option is the sole cross-session money source.
- ✅ Strict upgrade rule: `UpgradePermission.CheckRefusal` now returns `NotEnoughProgressives` whenever `index >= progressivesReceived` — receiving N Progressive &lt;Stat&gt; items permits exactly N tier purchases. APWorld's `set_rules` matches (`required = data.tier`). Tier 1 is no longer free sphere-1; Fill seeds from the 21 book + time-trial locations.
- ✅ On-screen AP event overlay (`MessageLog` + `Mod.OnGUI`): transient top-left log of connect / disconnect / item received / seed complete, max 6 lines, 8s each.
- ✅ Auto-reconnect with exponential backoff (1s → 30s cap) and `ReceivedItems` batch-index dedup so replays on reconnect don't double-count into `Inventory`.
- ✅ APWorld per-slot options: `StartingMoney` (Range, default 12,500), `IncludeBanana` (Toggle, default off — Banana is only reachable via the 10-min TT timeout in stock game), `IncludeParTimes` (Toggle, default on). All emitted via `fill_slot_data`.
- ✅ `setup_en.md` tutorial landed under `worlds/duckscandrive/docs/` — the one referenced by `DucksWeb.tutorials`.
- ⏳ **Future, not pursued:** websocket-sharp compression (`permessage-deflate`) — server warned the client will stop working in the future without it. Harmonic patch to suppress `Finish Banana` / par checks when the seed excluded them (currently the server just rejects unknown ids).

## Build / deploy

- `dotnet build DucksAP.sln` (uses the 8.0 SDK on PATH). Rider works too but is not required.
- `Directory.Build.props` holds `DucksDir` (default `E:\SteamLibrary\steamapps\common\Ducks Can Drive`); override with `DUCKS_DIR` env var or edit the file.
- `DeployToMods` MSBuild target auto-copies `DucksAP.dll` → `<game>\Mods\` after every build. Pass `-p:CopyToMods=false` to disable. Tests project opts out of deploy.
- `dotnet test DucksAP.sln` runs xUnit tests against the pure-logic surface (`UpgradeProgressions` etc.) — Unity/MelonLoader-coupled types are not exercised.

## Project layout

```
ducks-archipelago/
├── DucksAP.sln
├── Directory.Build.props      # DucksDir / GameManagedDir / MelonDir
├── DucksAP/
│   ├── DucksAP.csproj
│   ├── Mod.cs                  # MelonMod entry, MelonPreferences, ApClient lifecycle
│   ├── UpgradePatches.cs       # single Harmony patch for all 5 Garage.Upgrade* (prefix gate + postfix check)
│   ├── CarStartPatch.cs        # tops up money + respawns the car at checked-tier stats on City entry
│   ├── CheckedLocations.cs     # thread-safe set of server-confirmed checked IDs; MaxContiguousTier(stat)
│   ├── BookPatch.cs            # Book.OnTriggerEnter → LocationRouter.OnBookFound
│   ├── BookLocationIds.cs      # book-number → AP location id (unit-tested)
│   ├── TimeTrialPatch.cs       # TimeTrialCar.FinishTimeTrial → finish + par checks
│   ├── TimeTrialLocationIds.cs # track scene name ↔ display ↔ par; finish/par id math
│   ├── TimeTrialMenuPatches.cs # TimeTrialMenu.Load* prefix gate on per-track unlocks
│   ├── TimeTrialMenuButtonDisabler.cs # visual gate — greys out locked tracks in the menu
│   ├── MessageLog.cs           # transient on-screen AP event log (unit-tested)
│   ├── ReceivedItemsDedup.cs   # pure batch-index dedup for server item replays (unit-tested)
│   ├── ReconnectBackoff.cs     # exponential backoff schedule 1s → 30s cap (unit-tested)
│   ├── TrackUnlockItemIds.cs   # per-track unlock item ids + reverse lookup (unit-tested)
│   ├── FillerItemIds.cs        # Rubber Duck name lookup for the received-items log
│   ├── GarageEnterPatch.cs     # repaints the garage's per-stat tier squares on entry
│   ├── GarageUi.cs             # pure tier-index → square-count helper (unit-tested)
│   ├── SlotSettings.cs         # defensive slot_data.starting_money parse (unit-tested)
│   ├── MoneyBudget.cs          # pure lifetime-cap remaining-budget helper (unit-tested)
│   ├── UpgradeFeePatch.cs      # Car.UpgradeFee → persistent spent-counter increment
│   ├── SeedContext.cs          # seed_name-scoped PlayerPrefs key for the spent counter
│   ├── UpgradeProgressions.cs  # pure tier-ladder lookup (unit-tested)
│   ├── UpgradePermission.cs    # pure gate logic: can the player buy the next tier? (unit-tested)
│   ├── UpgradeLocationIds.cs   # mirrors the APWorld's location ID math (unit-tested)
│   ├── ProgressiveItemIds.cs   # mirrors the APWorld's item ID math + reverse lookup (unit-tested)
│   ├── Inventory.cs            # thread-safe count of received progressives, keyed by stat
│   ├── LocationRouter.cs       # dispatches location events → ApClient
│   └── ApClient.cs             # websocket-sharp + Newtonsoft, handshake + checks queue + inventory update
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

## User preferences (from memory)

- Windows + PowerShell; prefers `py` launcher for Python.
- Collaborative in-game RE workflow — does not want "should I stop?" prompts; drives when to end sessions themselves.
- Prefers concise output, not restating what was just done.
- Code quality bar: avoid code smells (no near-duplicates, no dead code, no magic constants without a named home), write xUnit tests for pure logic, keep Harmony patches thin and free of networking/parsing, keep this file + memory in sync with code changes in the same pass.
