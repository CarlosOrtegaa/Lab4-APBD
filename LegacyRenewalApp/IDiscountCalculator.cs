namespace LegacyRenewalApp
{
    public interface IDiscountCalculator
    {
        DiscountCalculationResult Calculate(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            decimal baseAmount,
            bool useLoyaltyPoints);
    }
}