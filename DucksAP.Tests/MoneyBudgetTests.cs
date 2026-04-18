using Xunit;

namespace DucksAP.Tests;

public class MoneyBudgetTests
{
    [Theory]
    [InlineData(3000, 0,    3000)]
    [InlineData(3000, 1000, 2000)]
    [InlineData(3000, 3000, 0)]
    [InlineData(12500, 6500, 6000)]
    public void Remaining_is_starting_minus_spent(int starting, int spent, int expected)
    {
        Assert.Equal(expected, MoneyBudget.RemainingForEntry(starting, spent));
    }

    [Theory]
    [InlineData(3000, 3500)]   // corrupt / externally-edited prefs
    [InlineData(3000, 999999)]
    public void Overspending_clamps_to_zero(int starting, int spent)
    {
        Assert.Equal(0, MoneyBudget.RemainingForEntry(starting, spent));
    }
}
