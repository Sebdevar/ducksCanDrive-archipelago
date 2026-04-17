# DucksAP — MelonLoader client for Archipelago

Client-side mod that bridges *Ducks Can Drive* to an Archipelago multiworld. Current state:
Harmony patches on every `Garage.Upgrade*` method route clean tier advances to a
location router, and a minimal WebSocket AP client connects to a server and replies to
`RoomInfo` with `Connect`. Item handling, location sends, and the APWorld itself are
still TODO.

## Prereqs

- *Ducks Can Drive* installed (default path assumed: `E:\SteamLibrary\steamapps\common\Ducks Can Drive`)
- .NET SDK 8.x on PATH (`dotnet build` / `dotnet test`). JetBrains Rider works too.
- MelonLoader installed into the game folder (instructions below)

## Install MelonLoader into the game

1. Download **MelonLoader x64** from <https://melonwiki.xyz/> or <https://github.com/LavaGang/MelonLoader/releases> (pick the latest `MelonLoader.x64.zip`).
2. Extract the zip **into the game folder** (`E:\SteamLibrary\steamapps\common\Ducks Can Drive`) so you end up with a `MelonLoader\` folder next to `Ducks Can Drive.exe`.
3. Launch the game once — MelonLoader will bootstrap itself and create `MelonLoader\`, `Mods\`, `Plugins\`, and `UserData\` folders.

> If the default game path differs on your machine, set the `DUCKS_DIR` environment variable or edit `Directory.Build.props` to point at your install.

## Build & test

```bash
dotnet build DucksAP.sln        # compiles + deploys DucksAP.dll to <game>\Mods
dotnet test DucksAP.sln         # runs xUnit tests against pure-logic surface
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
2. Tab to the MelonLoader console window (opens alongside the game).
3. Drive into the garage in the City scene and buy any upgrade.
4. Expected log line: `[DucksAP] [location] Upgrade Speed tier 1` — once per actual tier gained, not per button click.
5. If `server` is set, also expect `[ap] connected to ...`, `[ap] <- RoomInfo`, `[ap] -> Connect (slot=...)`.

## Layout

```
ducks-archipelago/
├── DucksAP.sln
├── Directory.Build.props       # DucksDir / GameManagedDir / MelonDir
├── DucksAP/
│   ├── DucksAP.csproj
│   ├── Mod.cs                  # MelonMod entry + config + ApClient lifecycle
│   ├── UpgradePatches.cs       # Harmony patch for all 5 Garage.Upgrade*
│   ├── UpgradeProgressions.cs  # pure tier-ladder lookup (unit-tested)
│   ├── LocationRouter.cs       # routes location events (logs for now)
│   └── ApClient.cs             # WebSocket client + Connect handshake
├── DucksAP.Tests/
│   ├── DucksAP.Tests.csproj
│   └── UpgradeProgressionsTests.cs
└── README.md
```
