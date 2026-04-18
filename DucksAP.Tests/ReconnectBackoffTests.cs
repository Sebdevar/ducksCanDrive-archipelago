using Xunit;

namespace DucksAP.Tests;

public class ReconnectBackoffTests
{
    [Fact]
    public void First_failure_uses_initial_delay()
    {
        Assert.Equal(ReconnectBackoff.InitialDelayMs, ReconnectBackoff.Next(0));
        Assert.Equal(ReconnectBackoff.InitialDelayMs, ReconnectBackoff.Next(-100));
    }

    [Fact]
    public void Each_retry_doubles()
    {
        Assert.Equal(2000, ReconnectBackoff.Next(1000));
        Assert.Equal(4000, ReconnectBackoff.Next(2000));
        Assert.Equal(16000, ReconnectBackoff.Next(8000));
    }

    [Fact]
    public void Delay_caps_at_max()
    {
        Assert.Equal(ReconnectBackoff.MaxDelayMs, ReconnectBackoff.Next(16000));
        Assert.Equal(ReconnectBackoff.MaxDelayMs, ReconnectBackoff.Next(ReconnectBackoff.MaxDelayMs));
    }
}
