using System;

namespace DucksAP;

/// <summary>
/// Mirrors the book-location ID math in the duckscandrive APWorld
/// (`locations.py`). Books sit in the `+0x200` sub-range keyed by their
/// in-game GameObject name (<c>Book1</c>..<c>Book8</c>).
/// </summary>
internal static class BookLocationIds
{
    public const long BaseId = UpgradeLocationIds.BaseId;
    public const long LocationsOffset = 0x200;
    public const int BookCount = 8;

    public static long For(int bookNumber)
    {
        if (bookNumber < 1 || bookNumber > BookCount)
            throw new ArgumentOutOfRangeException(
                nameof(bookNumber), bookNumber, $"Book number must be in 1..{BookCount}");
        return BaseId + LocationsOffset + bookNumber;
    }
}
