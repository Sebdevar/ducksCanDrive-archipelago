using System;

namespace DucksAP;

/// <summary>
/// Pure logic for the lifetime-per-seed money cap. On every City entry
/// <see cref="CarStartPatch"/> asks this class how much to add to
/// <c>Car.money</c> given the AP option's <c>starting_money</c> total and
/// how much has already been granted over the seed's lifetime (persisted
/// via PlayerPrefs keyed by seed name).
///
/// Policy: aim to top <c>Car.money</c> up to <c>startingMoney</c>, but never
/// grant more than <c>startingMoney - grantedSoFar</c> in total across all
/// City entries for this seed. Once the budget is spent, the player is on
/// their own (stock Photon delivery loop).
/// </summary>
internal static class MoneyGrant
{
    public readonly struct Result
    {
        public Result(int topup, int newGranted) { Topup = topup; NewGranted = newGranted; }
        public int Topup { get; }
        public int NewGranted { get; }
    }

    public static Result Compute(int currentMoney, int startingMoney, int grantedSoFar)
    {
        if (grantedSoFar >= startingMoney) return new Result(0, grantedSoFar);
        var remainingBudget = startingMoney - grantedSoFar;
        var desired = Math.Max(0, startingMoney - currentMoney);
        var topup = Math.Min(remainingBudget, desired);
        return new Result(topup, grantedSoFar + topup);
    }
}
