namespace DucksAP;

/// <summary>
/// Carries the server's <c>seed_name</c> (from <c>RoomInfo</c>) so
/// <see cref="CarStartPatch"/> can scope its PlayerPrefs money-grant key
/// per seed — without this, switching between seeds on one installation
/// would leak the previous seed's lifetime grant counter into the new one.
/// Default is used only during offline dev runs or before RoomInfo lands.
/// </summary>
internal static class SeedContext
{
    public const string DefaultSeedName = "default";

    public static string SeedName { get; set; } = DefaultSeedName;

    public static string MoneyGrantedKey => $"DucksAP_MoneyGranted_{SeedName}";
}
