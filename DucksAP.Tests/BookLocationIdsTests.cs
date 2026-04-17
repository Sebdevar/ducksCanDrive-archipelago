using System;
using Xunit;

namespace DucksAP.Tests;

public class BookLocationIdsTests
{
    // Must match worlds/duckscandrive/locations.py: base + 0x200 + n
    [Theory]
    [InlineData(1, 0xDCD201)]
    [InlineData(4, 0xDCD204)]
    [InlineData(8, 0xDCD208)]
    public void For_matches_apworld_formula(int bookNumber, long expected)
    {
        Assert.Equal(expected, BookLocationIds.For(bookNumber));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    [InlineData(-1)]
    public void Out_of_range_throws(int bookNumber)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BookLocationIds.For(bookNumber));
    }

    [Fact]
    public void All_eight_ids_are_unique_and_disjoint_from_upgrades()
    {
        var books = new System.Collections.Generic.HashSet<long>();
        for (var n = 1; n <= BookLocationIds.BookCount; n++)
            Assert.True(books.Add(BookLocationIds.For(n)));
        Assert.Equal(BookLocationIds.BookCount, books.Count);

        foreach (var stat in UpgradeLocationIds.Stats)
            for (var tier = 1; tier <= UpgradeProgressions.MaxTier; tier++)
                Assert.DoesNotContain(UpgradeLocationIds.For(stat, tier), books);
    }
}
