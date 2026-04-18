using Newtonsoft.Json.Linq;
using Xunit;

namespace DucksAP.Tests;

public class SlotSettingsTests
{
    [Fact]
    public void Default_starting_money_matches_apworld_default()
    {
        // worlds/duckscandrive/options.py StartingMoney.default
        Assert.Equal(12_500, SlotSettings.DefaultStartingMoney);
    }

    [Fact]
    public void Reads_integer_starting_money_from_slot_data()
    {
        var data = JObject.Parse("{\"starting_money\": 7500}");
        Assert.Equal(7500, SlotSettings.ReadStartingMoney(data, fallback: 12500));
    }

    [Fact]
    public void Null_slot_data_yields_fallback()
    {
        Assert.Equal(999, SlotSettings.ReadStartingMoney(null, fallback: 999));
    }

    [Fact]
    public void Missing_key_yields_fallback()
    {
        var data = JObject.Parse("{\"other_option\": 1}");
        Assert.Equal(999, SlotSettings.ReadStartingMoney(data, fallback: 999));
    }

    [Theory]
    [InlineData("\"not a number\"")]
    [InlineData("12.5")]                // float — slot_data should send int
    [InlineData("null")]
    [InlineData("true")]
    public void Non_integer_value_yields_fallback(string rawJsonValue)
    {
        var data = JObject.Parse("{\"starting_money\": " + rawJsonValue + "}");
        Assert.Equal(999, SlotSettings.ReadStartingMoney(data, fallback: 999));
    }
}
