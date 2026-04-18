namespace DucksAP;

/// <summary>
/// Pure policy for the per-seed money budget. The AP option defines a
/// lifetime cap; each City entry we overwrite <c>Car.money</c> with however
/// much of that cap is still unspent, and every Garage purchase decrements a
/// persistent spent-counter so the budget is shared across all City entries.
///
/// Deliveries still earn money in-session via <c>Car.PayDay</c>, but those
/// earnings don't carry across scene loads (stock game behaviour) and don't
/// add to the AP budget.
/// </summary>
internal static class MoneyBudget
{
    public static int RemainingForEntry(int startingMoney, int spentSoFar)
    {
        var remaining = startingMoney - spentSoFar;
        return remaining < 0 ? 0 : remaining;
    }
}
