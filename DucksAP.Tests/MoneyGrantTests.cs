using Xunit;

namespace DucksAP.Tests;

public class MoneyGrantTests
{
    [Fact]
    public void First_entry_tops_up_from_stock_100_to_full_starting_money()
    {
        var r = MoneyGrant.Compute(currentMoney: 100, startingMoney: 3000, grantedSoFar: 0);
        Assert.Equal(2900, r.Topup);
        Assert.Equal(2900, r.NewGranted);
    }

    [Fact]
    public void Second_entry_grants_only_the_remaining_budget()
    {
        var r = MoneyGrant.Compute(currentMoney: 100, startingMoney: 3000, grantedSoFar: 2900);
        Assert.Equal(100, r.Topup);
        Assert.Equal(3000, r.NewGranted);
    }

    [Fact]
    public void Third_entry_after_budget_exhausted_grants_nothing()
    {
        var r = MoneyGrant.Compute(currentMoney: 100, startingMoney: 3000, grantedSoFar: 3000);
        Assert.Equal(0, r.Topup);
        Assert.Equal(3000, r.NewGranted);
    }

    [Fact]
    public void Already_rich_player_gets_no_topup_even_with_budget_available()
    {
        // Player has earned money via deliveries; don't double-dip from the AP budget.
        var r = MoneyGrant.Compute(currentMoney: 5000, startingMoney: 3000, grantedSoFar: 0);
        Assert.Equal(0, r.Topup);
        Assert.Equal(0, r.NewGranted);
    }

    [Fact]
    public void Default_12500_covers_every_tier_in_a_single_grant()
    {
        var r = MoneyGrant.Compute(currentMoney: 100, startingMoney: 12500, grantedSoFar: 0);
        Assert.Equal(12400, r.Topup);
        Assert.Equal(12400, r.NewGranted);
    }

    [Fact]
    public void Granted_exceeding_starting_money_never_goes_negative()
    {
        // Shouldn't happen with the mod writing the counter itself, but guard
        // against a corrupt or externally-edited PlayerPrefs value.
        var r = MoneyGrant.Compute(currentMoney: 100, startingMoney: 3000, grantedSoFar: 5000);
        Assert.Equal(0, r.Topup);
        Assert.Equal(5000, r.NewGranted);
    }
}
