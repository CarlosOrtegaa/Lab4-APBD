namespace LegacyRenewalApp
{
    public interface IDiscountRule
    {
        void Apply(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            decimal baseAmount,
            bool useLoyaltyPoints,
            DiscountCalculationResult result);
    }
}