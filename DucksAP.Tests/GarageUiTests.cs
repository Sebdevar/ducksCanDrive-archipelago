using Xunit;

namespace DucksAP.Tests;

public class GarageUiTests
{
    [Theory]
    [InlineData("Speed",        100f,   0)]
    [InlineData("Speed",        105f,   1)]
    [InlineData("Speed",        115f,   3)]
    [InlineData("Speed",        125f,   5)]
    [InlineData("Acceleration", 20f,    0)]
    [InlineData("Acceleration", 22f,    2)]
    [InlineData("Offroad",      0.5f,   0)]
    [InlineData("Offroad",      0.8f,   3)]
    [InlineData("Offroad",      1.0f,   5)]
    [InlineData("Boost",        50f,    0)]
    [InlineData("Boost",        57.5f,  3)]
    [InlineData("Boost",        62.5f,  5)]
    [InlineData("Handling",     5f,     0)]
    [InlineData("Handling",     6.25f,  5)]
    public void GreenSquareCount_returns_tier_index(string stat, float value, int expected)
    {
        Assert.Equal(expected, GarageUi.GreenSquareCount(stat, value));
    }

    [Theory]
    [InlineData("Speed", 107f)]   // off-grid
    [InlineData("Speed", -1f)]
    [InlineData("Mystery", 0f)]   // unknown stat
    public void GreenSquareCount_falls_back_to_zero(string stat, float value)
    {
        Assert.Equal(0, GarageUi.GreenSquareCount(stat, value));
    }
}
