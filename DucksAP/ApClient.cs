using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using MelonLoader;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebSocketSharp;

namespace DucksAP;

/// <summary>
/// Minimal Archipelago client:
/// 1. Opens a WebSocket and auto-replies to <c>RoomInfo</c> with <c>Connect</c>.
/// 2. Queues location checks while disconnected; flushes them as soon as the
///    server's <c>Connected</c> reply lands.
/// 3. Logs <c>ReceivedItems</c> (item delivery is still TODO — the numbers are
///    visible but no game state is touched yet).
/// </summary>
internal sealed class ApClient
{
    private const string GameName = "Ducks Can Drive";
    private const int ItemsHandlingAll = 0b111;

    private readonly string _url;
    private readonly string _slot;
    private readonly string _password;
    private readonly Inventory _inventory;
    private readonly CheckedLocations _checkedLocations;
    private readonly MelonLogger.Instance _log;
    private readonly ConcurrentQueue<long> _pendingChecks = new();

    private WebSocket? _ws;
    private bool _connected;
    private bool _goalSent;
    private bool _shouldReconnect;
    private int _reconnectDelayMs;
    private int _receivedItemsCount;
    private readonly object _connectLock = new();

    private const int StatusClientGoal = 30;

    public ApClient(string url, string slot, string password,
        Inventory inventory, CheckedLocations checkedLocations, MelonLogger.Instance log)
    {
        _url = url;
        _slot = slot;
        _password = password;
        _inventory = inventory;
        _checkedLocations = checkedLocations;
        _log = log;
    }

    public void Start()
    {
        if (string.IsNullOrWhiteSpace(_url))
        {
            _log.Msg("[ap] no server URL configured; skipping connect. Set it in UserData/DucksAP.cfg.");
            return;
        }
        _shouldReconnect = true;
        _reconnectDelayMs = 0;
        OpenSocket();
    }

    public void Stop()
    {
        _shouldReconnect = false;
        lock (_connectLock)
        {
            _ws?.Close();
            _ws = null;
        }
        _connected = false;
        _goalSent = false;
        _receivedItemsCount = 0;
    }

    private void OpenSocket()
    {
        lock (_connectLock)
        {
            if (!_shouldReconnect) return;

            _ws?.Close();
            _ws = new WebSocket(_url);
            _ws.OnOpen += (_, _) =>
            {
                _log.Msg($"[ap] connected to {_url}");
                MessageLog.Post("Connected to Archipelago");
                _reconnectDelayMs = 0;
            };
            _ws.OnClose += (_, e) =>
            {
                _connected = false;
                _log.Msg($"[ap] disconnected: {e.Code} {e.Reason}");
                MessageLog.Post($"Disconnected from Archipelago ({e.Code})");
                ScheduleReconnect();
            };
            _ws.OnError += (_, e) => _log.Error($"[ap] socket error: {e.Message}");
            _ws.OnMessage += (_, e) => HandleMessage(e.Data);
            _ws.ConnectAsync();
        }
    }

    private void ScheduleReconnect()
    {
        if (!_shouldReconnect) return;
        _reconnectDelayMs = ReconnectBackoff.Next(_reconnectDelayMs);
        var delay = _reconnectDelayMs;
        _log.Msg($"[ap] reconnecting in {delay / 1000.0:0.#}s...");
        Task.Delay(delay).ContinueWith(_ =>
        {
            if (_shouldReconnect && !_connected) OpenSocket();
        });
    }

    /// <summary>
    /// Queues a location check for delivery. Safe to call before the handshake
    /// completes — pending IDs are flushed once <c>Connected</c> arrives.
    /// </summary>
    public void CheckLocation(long id)
    {
        _checkedLocations.Add(id);
        _pendingChecks.Enqueue(id);
        if (_connected) FlushChecks();
    }

    private void FlushChecks()
    {
        if (_ws is null || _pendingChecks.IsEmpty) return;

        var ids = new List<long>();
        while (_pendingChecks.TryDequeue(out var id)) ids.Add(id);
        if (ids.Count == 0) return;

        var locations = new JArray();
        foreach (var id in ids) locations.Add(id);

        var packet = new JArray
        {
            new JObject
            {
                ["cmd"] = "LocationChecks",
                ["locations"] = locations,
            },
        };
        _ws.Send(packet.ToString(Formatting.None));
        _log.Msg($"[ap] -> LocationChecks ({ids.Count})");
    }

    private void HandleMessage(string json)
    {
        JArray commands;
        try { commands = JArray.Parse(json); }
        catch (JsonException ex) { _log.Error($"[ap] malformed message: {ex.Message}"); return; }

        foreach (var token in commands)
        {
            var cmd = token["cmd"]?.ToString() ?? "<unknown>";
            _log.Msg($"[ap] <- {cmd}");
            switch (cmd)
            {
                case "RoomInfo":
                    var seedName = token["seed_name"]?.ToString();
                    if (!string.IsNullOrEmpty(seedName))
                    {
                        SeedContext.SeedName = seedName!;
                        _log.Msg($"[ap] seed_name = {seedName}");
                    }
                    SendConnect();
                    break;
                case "Connected":
                    _connected = true;
                    SeedCheckedLocationsFrom(token);
                    ApplySlotData(token["slot_data"] as JObject);
                    FlushChecks();
                    break;
                case "ReceivedItems":
                    LogReceivedItems(token);
                    break;
                case "ConnectionRefused":
                    _log.Error($"[ap] connection refused: {token["errors"]}");
                    break;
            }
        }
    }

    private void SendConnect()
    {
        var packet = new JArray
        {
            new JObject
            {
                ["cmd"] = "Connect",
                ["password"] = _password,
                ["name"] = _slot,
                ["version"] = new JObject
                {
                    ["major"] = 0,
                    ["minor"] = 5,
                    ["build"] = 0,
                    ["class"] = "Version",
                },
                ["tags"] = new JArray(),
                ["items_handling"] = ItemsHandlingAll,
                ["uuid"] = Guid.NewGuid().ToString(),
                ["game"] = GameName,
                ["slot_data"] = true,
            },
        };
        _ws?.Send(packet.ToString(Formatting.None));
        _log.Msg($"[ap] -> Connect (slot={_slot})");
    }

    private void ApplySlotData(JObject? slotData)
    {
        if (slotData is null) return;
        var startingMoney = SlotSettings.ReadStartingMoney(slotData, CarStartPatch.StartingMoney);
        if (startingMoney != CarStartPatch.StartingMoney)
        {
            CarStartPatch.StartingMoney = startingMoney;
            _log.Msg($"[ap] slot_data: starting_money = ${startingMoney}");
        }
    }

    private void SeedCheckedLocationsFrom(JToken connectedPacket)
    {
        var list = connectedPacket["checked_locations"] as JArray;
        if (list is null) return;
        var ids = new List<long>(list.Count);
        foreach (var token in list)
        {
            var value = token.Value<long?>();
            if (value.HasValue) ids.Add(value.Value);
        }
        _checkedLocations.AddRange(ids);
        _log.Msg($"[ap] server reports {ids.Count} previously-checked locations for this slot.");
    }

    private void LogReceivedItems(JToken token)
    {
        var items = token["items"] as JArray;
        if (items is null) return;
        var batchStart = token["index"]?.Value<int>() ?? 0;
        for (var i = 0; i < items.Count; i++)
        {
            if (!ReceivedItemsDedup.IsNew(_receivedItemsCount, batchStart, i)) continue;

            var item = items[i];
            var itemId = item["item"]?.Value<long>();
            if (itemId is null) continue;
            var fromLocation = item["location"]?.Value<long>();
            var fromPlayer = item["player"]?.Value<int>();
            _inventory.Receive(itemId.Value);
            var label = LabelFor(itemId.Value);
            _log.Msg($"[ap] item {label} from player={fromPlayer} location={fromLocation}");
            MessageLog.Post($"Received {label}");
        }
        _receivedItemsCount = Math.Max(_receivedItemsCount, batchStart + items.Count);
        MaybeSendGoal();
    }

    private string LabelFor(long itemId)
    {
        var stat = ProgressiveItemIds.TryGetStat(itemId);
        if (stat is not null) return $"Progressive {stat} (now {_inventory.Progressives(stat)})";
        var unlock = TrackUnlockItemIds.TryGetDisplayName(itemId);
        if (unlock is not null) return unlock;
        var filler = FillerItemIds.NameOf(itemId);
        if (filler is not null) return filler;
        return $"id={itemId}";
    }

    private void MaybeSendGoal()
    {
        if (_goalSent || !_inventory.AllUpgradesReceived) return;
        var packet = new JArray
        {
            new JObject
            {
                ["cmd"] = "StatusUpdate",
                ["status"] = StatusClientGoal,
            },
        };
        _ws?.Send(packet.ToString(Formatting.None));
        _goalSent = true;
        _log.Msg("[ap] -> StatusUpdate (CLIENT_GOAL) — all 25 progressives received, seed complete!");
        MessageLog.Post("Seed complete — goal sent!");
    }
}
