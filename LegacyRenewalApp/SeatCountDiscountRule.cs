namespace LegacyRenewalApp
{
    public class SeatCountDiscountRule : IDiscountRule
    {
        public void Apply(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            decimal baseAmount,
            bool useLoyaltyPoints,
            DiscountCalculationResult result)
        {
            if (seatCount >= 50)
            {
                result.AddDiscount(baseAmount * 0.12m);
                result.AddNote("large team discount");
            }
            else if (seatCount >= 20)
            {
                result.AddDiscount(baseAmount * 0.08m);
                result.AddNote("medium team discount");
            }
            else if (seatCount >= 10)
            {
                result.AddDiscount(baseAmount * 0.04m);
                result.AddNote("small team discount");
            }
        }
    }
}