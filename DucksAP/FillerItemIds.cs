namespace DucksAP;

/// <summary>
/// Non-progressive items the APWorld places into the pool. Pinned here so
/// the log can print a readable name instead of a bare numeric id — the
/// APWorld (`items.py`) is the source of truth and any drift fails
/// <see cref="DucksAP.Tests.FillerItemIdsTests"/>.
/// </summary>
internal static class FillerItemIds
{
    public const long RubberDuck = UpgradeLocationIds.BaseId + 0x10;

    public static string? NameOf(long id) => id switch
    {
        RubberDuck => "Rubber Duck",
        _ => null,
    };
}
