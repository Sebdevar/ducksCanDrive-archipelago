namespace DucksAP;

/// <summary>
/// Pure exponential-backoff schedule for WebSocket reconnects. Starts at
/// <see cref="InitialDelayMs"/>, doubles each retry, caps at
/// <see cref="MaxDelayMs"/>. Reset to 0 on a successful connect so the next
/// disconnect cycle starts fresh.
/// </summary>
internal static class ReconnectBackoff
{
    public const int InitialDelayMs = 1000;
    public const int MaxDelayMs = 30000;

    public static int Next(int currentDelayMs)
    {
        if (currentDelayMs <= 0) return InitialDelayMs;
        var doubled = currentDelayMs * 2;
        return doubled > MaxDelayMs ? MaxDelayMs : doubled;
    }
}
