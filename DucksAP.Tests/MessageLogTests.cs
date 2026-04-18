using System;
using Xunit;

namespace DucksAP.Tests;

public class MessageLogTests : IDisposable
{
    public MessageLogTests() => MessageLog.Clear();
    public void Dispose() => MessageLog.Clear();

    [Fact]
    public void Post_adds_entries_in_insertion_order()
    {
        MessageLog.Post("first", 0);
        MessageLog.Post("second", 10);
        var active = MessageLog.Active(20);
        Assert.Equal(new[] { "first", "second" }, active);
    }

    [Fact]
    public void Entries_drop_after_the_duration()
    {
        MessageLog.Post("ghost", 0);
        Assert.Single(MessageLog.Active(MessageLog.DurationMs - 1));
        Assert.Empty(MessageLog.Active(MessageLog.DurationMs + 1));
    }

    [Fact]
    public void Cap_trims_oldest_when_exceeded()
    {
        for (var i = 0; i < MessageLog.MaxEntries + 3; i++)
            MessageLog.Post($"m{i}", 0);

        var active = MessageLog.Active(0);
        Assert.Equal(MessageLog.MaxEntries, active.Count);
        Assert.DoesNotContain("m0", active);
        Assert.Contains($"m{MessageLog.MaxEntries + 2}", active);
    }

    [Fact]
    public void Active_is_a_snapshot_safe_to_iterate()
    {
        MessageLog.Post("one", 0);
        var snap = MessageLog.Active(0);
        MessageLog.Post("two", 0);
        Assert.Single(snap);
    }
}
