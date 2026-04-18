using Newtonsoft.Json.Linq;

namespace DucksAP;

/// <summary>
/// Pure parse of the <c>slot_data</c> JObject the server sends in the
/// <c>Connected</c> packet. Typed, defensive, and unit-testable — callers
/// never have to worry about missing fields or wrong JSON types.
/// </summary>
internal static class SlotSettings
{
    public const int DefaultStartingMoney = 12500;

    /// <summary>
    /// Returns the <c>starting_money</c> value from the slot data, or
    /// <paramref name="fallback"/> if the slot data is absent, missing that
    /// key, or has it stored as a non-integer value.
    /// </summary>
    public static int ReadStartingMoney(JObject? slotData, int fallback)
    {
        if (slotData is null) return fallback;
        var token = slotData["starting_money"];
        if (token is null || token.Type != JTokenType.Integer) return fallback;
        return token.Value<int>();
    }
}
