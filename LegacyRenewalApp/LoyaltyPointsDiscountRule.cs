namespace LegacyRenewalApp
{
    public class LoyaltyPointsDiscountRule : IDiscountRule
    {
        public void Apply(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            decimal baseAmount,
            bool useLoyaltyPoints,
            DiscountCalculationResult result)
        {
            if (useLoyaltyPoints && customer.LoyaltyPoints > 0)
            {
                int pointsToUse = customer.LoyaltyPoints > 200 ? 200 : customer.LoyaltyPoints;
                result.AddDiscount(pointsToUse);
                result.AddNote($"loyalty points used: {pointsToUse}");
            }
        }
    }
}