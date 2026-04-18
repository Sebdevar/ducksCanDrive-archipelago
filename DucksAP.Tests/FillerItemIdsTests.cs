using Xunit;

namespace DucksAP.Tests;

public class FillerItemIdsTests
{
    [Fact]
    public void RubberDuck_id_matches_apworld()
    {
        // worlds/duckscandrive/items.py: DUCKS_BASE_ID + FILLER_OFFSET, FILLER_OFFSET = 0x10
        Assert.Equal(0xDCD010, FillerItemIds.RubberDuck);
    }

    [Fact]
    public void NameOf_resolves_known_filler()
    {
        Assert.Equal("Rubber Duck", FillerItemIds.NameOf(FillerItemIds.RubberDuck));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0xDCD000)]  // Progressive Speed — not filler
    [InlineData(0xDCD201)]  // Book 1 location id — not an item at all
    public void NameOf_returns_null_for_unknown_ids(long id)
    {
        Assert.Null(FillerItemIds.NameOf(id));
    }
}
