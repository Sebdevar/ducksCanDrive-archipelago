using System;
using System.Collections.Generic;

namespace DucksAP;

/// <summary>
/// Small transient on-screen log for Archipelago events. Thread-safe so the
/// websocket callback thread can <see cref="Post"/> while the Unity main
/// thread drains the list in <see cref="Active"/> from <c>OnGUI</c>.
/// Expired entries drop automatically the next time <see cref="Active"/>
/// is called.
/// </summary>
internal static class MessageLog
{
    public const int MaxEntries = 6;
    public const long DurationMs = 8000;

    private static readonly List<Entry> _entries = new();
    private static readonly object _lock = new();

    private readonly struct Entry
    {
        public Entry(string text, long expiresAt) { Text = text; ExpiresAt = expiresAt; }
        public string Text { get; }
        public long ExpiresAt { get; }
    }

    public static void Post(string text) => Post(text, Environment.TickCount);

    public static void Post(string text, long nowMs)
    {
        lock (_lock)
        {
            _entries.Add(new Entry(text, nowMs + DurationMs));
            while (_entries.Count > MaxEntries) _entries.RemoveAt(0);
        }
    }

    public static IReadOnlyList<string> Active() => Active(Environment.TickCount);

    public static IReadOnlyList<string> Active(long nowMs)
    {
        lock (_lock)
        {
            _entries.RemoveAll(e => e.ExpiresAt < nowMs);
            var copy = new string[_entries.Count];
            for (var i = 0; i < _entries.Count; i++) copy[i] = _entries[i].Text;
            return copy;
        }
    }

    /// <summary>Test-only reset hook; production code never clears the log.</summary>
    public static void Clear()
    {
        lock (_lock) _entries.Clear();
    }
}
