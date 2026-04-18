using Xunit;

namespace DucksAP.Tests;

public class ReceivedItemsDedupTests
{
    [Theory]
    // First connect: nothing received yet, every batch item is new.
    [InlineData(0, 0, 0, true)]
    [InlineData(0, 0, 3, true)]
    // Mid-session re-send: we already have 5 items; a batch that starts at 0
    // is replay, skip every item whose absolute index is below 5.
    [InlineData(5, 0, 0, false)]
    [InlineData(5, 0, 4, false)]
    [InlineData(5, 0, 5, true)]
    [InlineData(5, 0, 7, true)]
    // Partial catch-up: batch at index 3, we have 5. Positions 0..1 are dup,
    // position 2 is the first new one (absolute index 5).
    [InlineData(5, 3, 0, false)]
    [InlineData(5, 3, 1, false)]
    [InlineData(5, 3, 2, true)]
    [InlineData(5, 3, 3, true)]
    public void IsNew_marks_items_beyond_already_received(
        int alreadyReceived, int batchStart, int positionInBatch, bool expected)
    {
        Assert.Equal(expected, ReceivedItemsDedup.IsNew(alreadyReceived, batchStart, positionInBatch));
    }
}
